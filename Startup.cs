// using ERPSolutions.Services;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.Extensions.Logging;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Builder;
// using Microsoft.AspNetCore.Hosting;
// using Microsoft.AspNetCore.HttpsPolicy;
// using Microsoft.AspNetCore.Identity;
// using Microsoft.AspNetCore.Identity.UI;
// using Microsoft.AspNetCore.Identity.UI.Services;
// using Microsoft.AspNetCore.Mvc.Authorization;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.Configuration;
// using Microsoft.Extensions.DependencyInjection;
// using Microsoft.Extensions.Hosting;
// using Microsoft.AspNetCore.DataProtection;
// using Microsoft.AspNetCore.Http;
// using Microsoft.AspNetCore.ResponseCompression;
// using System;
// using System.Collections.Generic;
// using System.IO;
// using System.Linq;
// using System.Threading.Tasks;

// namespace ERPSolutions
// {
//     public class Startup
//     {
//         private readonly IWebHostEnvironment _env;

//         private readonly ILogger<Startup> _logger;

//         public Startup(IConfiguration configuration, IWebHostEnvironment env, ILogger<Startup> logger = null)
//         {
//             Configuration = configuration;
//             _env = env;
//             _logger = logger;
//         }

//         public IConfiguration Configuration { get; }

//         // This method gets called by the runtime. Use this method to add services to the container.
//         public void ConfigureServices(IServiceCollection services)
//         {
//             string con = Configuration.GetConnectionString("DefaultConnection");
//             services.AddMvc(options =>
//             {
//                 options.EnableEndpointRouting = false;
//                 var policy = new AuthorizationPolicyBuilder()
//                     .RequireAuthenticatedUser()
//                     .Build();
//                 options.Filters.Add(new AuthorizeFilter(policy));
//             });

//             // Persist data-protection keys to disk so cookies remain valid across restarts / deployments.
//             // Adjust path to a secure, shared location in production (network share, Redis, database, etc.)
//             var keysFolder = Path.Combine(_env.ContentRootPath, "DataProtection-Keys");
//             Directory.CreateDirectory(keysFolder);
//             services.AddDataProtection()
//                     .PersistKeysToFileSystem(new DirectoryInfo(keysFolder))
//                     .SetApplicationName("ERPSolutions");

//             // Configure Identity cookie lifetime (3 minutes idle timeout) and sliding expiration.
//             services.ConfigureApplicationCookie(options =>
//             {
//                 options.ExpireTimeSpan = TimeSpan.FromMinutes(5);
//                 options.SlidingExpiration = true;
//                 options.LoginPath = "/Identity/Account/Login";
//                 options.AccessDeniedPath = "/Identity/Account/AccessDenied";
//                 options.Cookie.HttpOnly = true;
//                 options.Cookie.Name = "ERPAuthCookie";
//                 // options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // enable if using HTTPS in production

//                 // After a session expires, Identity redirects to the login page with the
//                 // originally-requested URL as ReturnUrl (e.g. ?ReturnUrl=%2FStudentManagement%2F...).
//                 // For session-expiry specifically we redirect to a clean /Identity/Account/Login
//                 // (no ReturnUrl) so users don't keep landing on a URL carrying the expired target.
//                 options.Events.OnRedirectToLogin = context =>
//                 {
//                     var authCookie = context.Request.Cookies.TryGetValue(options.Cookie.Name, out var _);
//                     // A leftover/expired auth cookie means the session timed out; strip ReturnUrl.
//                     if (authCookie)
//                     {
//                         context.Response.Redirect("/Identity/Account/Login");
//                         return Task.CompletedTask;
//                     }

//                     // Genuinely unauthenticated access: preserve ReturnUrl so the user lands
//                     // back on the page they were trying to reach after logging in.
//                     var returnUrl = context.RedirectUri;
//                     if (!string.IsNullOrEmpty(returnUrl))
//                     {
//                         var loginPath = options.LoginPath.ToString().Split('?')[0];
//                         var encoded = Uri.EscapeDataString(returnUrl);
//                         context.Response.Redirect($"{loginPath}?ReturnUrl={encoded}");
//                     }
//                     else
//                     {
//                         context.Response.Redirect(options.LoginPath);
//                     }
//                     return Task.CompletedTask;
//                 };
//             });

//             // Align the SecurityStamp validator interval with the cookie lifetime to avoid unexpected revalidation.
//             services.Configure<SecurityStampValidatorOptions>(options =>
//             {
//                 options.ValidationInterval = TimeSpan.FromMinutes(300);
//             });

//             // Global Identity password policy: exactly 8 characters, must include a
//             // letter, a digit, and a special character. NOTE: Identity's built-in
//             // options only enforce a MINIMUM length (RequiredLength) — there is no
//             // built-in "max length" setting. The exact-8 upper bound is enforced by
//             // the [StringLength(8, MinimumLength = 8)] attribute on ResetPasswordModel
//             // (and should be added the same way anywhere else passwords are set,
//             // e.g. SetPassword.cshtml.cs / ChangePassword.cshtml.cs, if those exist).
//             services.Configure<IdentityOptions>(options =>
//             {
//                 options.Password.RequiredLength = 8;
//                 options.Password.RequireDigit = true;
//                 options.Password.RequireLowercase = true;
//                 options.Password.RequireUppercase = false;
//                 options.Password.RequireNonAlphanumeric = true;
//                 options.Password.RequiredUniqueChars = 1;
//             });

//             services.AddRazorPages();
//             services.AddControllersWithViews();
//             services.AddControllersWithViews().AddRazorRuntimeCompilation();
//             services.AddScoped<ISidebarMenuService, SidebarMenuService>();

//             // ===== Performance: gzip + brotli compression for HTML, JSON, CSS and JS =====
//             // The theme ships ~2.4 MB of static assets per page and every listing page
//             // returns large DataTable JSON payloads - all of it is served uncompressed.
//             // Brotli is tried first (smaller), Gzip as a fallback for older clients.
//             services.AddResponseCompression(options =>
//             {
//                 options.EnableForHttps = true; // localhost dev cert is HTTPS
//                 options.Providers.Add<BrotliCompressionProvider>();
//                 options.Providers.Add<GzipCompressionProvider>();
//             });
//             services.Configure<BrotliCompressionProviderOptions>(o => o.Level = System.IO.Compression.CompressionLevel.Fastest);
//             services.Configure<GzipCompressionProviderOptions>(o => o.Level = System.IO.Compression.CompressionLevel.Fastest);

//             // Register EmailSender for Forgot Password functionality
//             services.Configure<SmtpSettings>(Configuration.GetSection("SmtpSettings"));
//             services.AddTransient<IEmailSender, EmailSender>();

//             // Scheduled email reminders for vehicle documents expiring within 30 days.
//             services.AddHostedService<VehicleExpiryNotificationService>();

//             // ===== Offline Mode Support =====
//             // SQLite local database for storing form data when internet is unavailable.
//             // Records are automatically synced to SQL Server when connectivity is restored.
//             services.AddDbContext<Data.OfflineDbContext>(options =>
//             {
//                 var offlineDbPath = Path.Combine(_env.ContentRootPath, "OfflineData.db");
//                 options.UseSqlite($"Data Source={offlineDbPath}");
//             });

//             // Background service that monitors connectivity and auto-syncs pending records
//             services.AddHostedService<OfflineSyncService>();

//             // Register OfflineDataHandler for programmatic offline save support
//             services.AddScoped<OfflineDataHandler>();

//             // Action filter that intercepts POSTs when offline and saves locally
//             services.AddScoped<OfflineSubmissionFilter>();

//             // Apply the offline submission filter globally to all POST actions
//             services.Configure<MvcOptions>(options =>
//             {
//                 options.Filters.Add<OfflineSubmissionFilter>();
//             });
//         }

//         // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
//         public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
//         {
//             if (env.IsDevelopment())
//             {
//                 app.UseDeveloperExceptionPage();
//                 app.UseMigrationsEndPoint();
//             }
//             else
//             {
//                 app.UseExceptionHandler("/Home/Error");
//                 app.UseHsts();
//             }
//             app.UseResponseCompression(); // must run before anything writes a response
//             app.UseHttpsRedirection();

//             // Static files get a 1-day cache header so the 2.4 MB of theme CSS/JS is not
//             // re-downloaded on every page navigation (browser revalidates at most daily).
//             app.UseStaticFiles(new StaticFileOptions
//             {
//                 OnPrepareResponse = ctx =>
//                 {
//                     // Only cache static files (css/js/img/fonts) - never HTML responses.
//                     ctx.Context.Response.Headers.Append("Cache-Control", "public, max-age=86400");
//                 }
//             });

//             app.UseRouting();

//             app.UseAuthentication();
//             app.UseAuthorization();

//             // Seed Identity roles on application startup
//             using (var scope = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope())
//             {
//                 RoleSeeder.SeedRolesAsync(scope.ServiceProvider).Wait();

//                 // Initialize offline SQLite database (create tables if not exists)
//                 try
//                 {
//                     var offlineContext = scope.ServiceProvider.GetRequiredService<Data.OfflineDbContext>();
//                     offlineContext.Database.EnsureCreated();
//                     _logger.LogInformation("Offline SQLite database initialized at {Path}", 
//                         Path.Combine(_env.ContentRootPath, "OfflineData.db"));
//                 }
//                 catch (Exception ex)
//                 {
//                     _logger.LogError(ex, "Failed to initialize offline database");
//                 }
//             }

//             app.UseEndpoints(endpoints =>
//             {
//                 endpoints.MapAreaControllerRoute(
//                                     name: "Identity",
//                                     areaName: "Identity",
//                                     pattern: "Identity/{controller=Account}/{action=Login}");
//                 endpoints.MapControllerRoute(
//                     name: "default",
//                     pattern: "{controller=Home}/{action=Index}");
//                 endpoints.MapRazorPages();
//             });

//         }
//     }
// }



using ERPSolutions.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.ResponseCompression;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ERPSolutions
{
    public class Startup
    {
        private readonly IWebHostEnvironment _env;

        // NOTE: We intentionally no longer rely on a constructor-injected
        // ILogger<Startup> for logging inside Configure(). The Startup class
        // is instantiated by the host very early - before ConfigureServices
        // has fully wired up the DI container - so ILogger<Startup> can
        // legitimately fail to resolve at that point. Because the constructor
        // parameter had a "= null" default, DI silently passed null instead
        // of throwing, and later calls like _logger.LogInformation(...) threw
        // ArgumentNullException and crashed the whole app on startup.
        //
        // Instead, we resolve a logger from app.ApplicationServices inside
        // Configure(), which is the FULLY-BUILT container (after
        // ConfigureServices has run), so it is guaranteed to be non-null.

        public Startup(IConfiguration configuration, IWebHostEnvironment env)
        {
            Configuration = configuration;
            _env = env;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy.WithOrigins(
                            "http://localhost:5173",
                            "http://localhost:3000",
                            "https://your-frontend.vercel.app"
                          )
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            string con = Configuration.GetConnectionString("DefaultConnection");
            services.AddMvc(options =>
            {
                options.EnableEndpointRouting = false;
                var policy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();
                options.Filters.Add(new AuthorizeFilter(policy));
            });

            // Persist data-protection keys to disk so cookies remain valid across restarts / deployments.
            // Adjust path to a secure, shared location in production (network share, Redis, database, etc.)
            var keysFolder = Path.Combine(_env.ContentRootPath, "DataProtection-Keys");
            Directory.CreateDirectory(keysFolder);
            services.AddDataProtection()
                    .PersistKeysToFileSystem(new DirectoryInfo(keysFolder))
                    .SetApplicationName("ERPSolutions");

            // Configure Identity cookie lifetime (3 minutes idle timeout) and sliding expiration.
            services.ConfigureApplicationCookie(options =>
            {
                options.ExpireTimeSpan = TimeSpan.FromMinutes(10);
                options.SlidingExpiration = true;
                options.LoginPath = "/Identity/Account/Login";
                options.AccessDeniedPath = "/Identity/Account/AccessDenied";
                options.Cookie.HttpOnly = true;
                options.Cookie.Name = "ERPAuthCookie";
                // options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // enable if using HTTPS in production

                // After a session expires, Identity redirects to the login page with the
                // originally-requested URL as ReturnUrl (e.g. ?ReturnUrl=%2FStudentManagement%2F...).
                // For session-expiry specifically we redirect to a clean /Identity/Account/Login
                // (no ReturnUrl) so users don't keep landing on a URL carrying the expired target.
                options.Events.OnRedirectToLogin = context =>
                {
                    var authCookie = context.Request.Cookies.TryGetValue(options.Cookie.Name, out var _);
                    // A leftover/expired auth cookie means the session timed out; strip ReturnUrl.
                    if (authCookie)
                    {
                        context.Response.Redirect("/Identity/Account/Login");
                        return Task.CompletedTask;
                    }

                    // Genuinely unauthenticated access: preserve ReturnUrl so the user lands
                    // back on the page they were trying to reach after logging in.
                    //
                    // IMPORTANT: context.RedirectUri is the FULL absolute URL (scheme + host +
                    // Identity's own "?ReturnUrl=..." query) that Identity was already about to
                    // redirect to. Using it directly here doubly-wraps an absolute, host-qualified
                    // URL inside our own ReturnUrl parameter. Later, Login.cshtml.cs calls
                    // LocalRedirect(ReturnUrl), which throws InvalidOperationException because an
                    // absolute URL with a host is never considered "local".
                    //
                    // What we actually want is just the ORIGINAL request's own relative
                    // path + query string (e.g. "/StudentManagement/Index?id=5"), which is
                    // always local and safe to pass to LocalRedirect.
                    var returnUrl = context.Request.Path + context.Request.QueryString;
                    if (!string.IsNullOrEmpty(returnUrl) && returnUrl != "/")
                    {
                        var loginPath = options.LoginPath.ToString().Split('?')[0];
                        var encoded = Uri.EscapeDataString(returnUrl);
                        context.Response.Redirect($"{loginPath}?ReturnUrl={encoded}");
                    }
                    else
                    {
                        context.Response.Redirect(options.LoginPath);
                    }
                    return Task.CompletedTask;
                };
            });

            // Align the SecurityStamp validator interval with the cookie lifetime to avoid unexpected revalidation.
            services.Configure<SecurityStampValidatorOptions>(options =>
            {
                options.ValidationInterval = TimeSpan.FromMinutes(300);
            });

            // Global Identity password policy: exactly 8 characters, must include a
            // letter, a digit, and a special character. NOTE: Identity's built-in
            // options only enforce a MINIMUM length (RequiredLength) — there is no
            // built-in "max length" setting. The exact-8 upper bound is enforced by
            // the [StringLength(8, MinimumLength = 8)] attribute on ResetPasswordModel
            // (and should be added the same way anywhere else passwords are set,
            // e.g. SetPassword.cshtml.cs / ChangePassword.cshtml.cs, if those exist).
            services.Configure<IdentityOptions>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequiredUniqueChars = 1;
            });

            services.AddRazorPages();
            services.AddControllersWithViews();
            services.AddControllersWithViews().AddRazorRuntimeCompilation();
            services.AddScoped<ISidebarMenuService, SidebarMenuService>();

            // ===== Performance: gzip + brotli compression for HTML, JSON, CSS and JS =====
            // The theme ships ~2.4 MB of static assets per page and every listing page
            // returns large DataTable JSON payloads - all of it is served uncompressed.
            // Brotli is tried first (smaller), Gzip as a fallback for older clients.
            services.AddResponseCompression(options =>
            {
                options.EnableForHttps = true; // localhost dev cert is HTTPS
                options.Providers.Add<BrotliCompressionProvider>();
                options.Providers.Add<GzipCompressionProvider>();
            });
            services.Configure<BrotliCompressionProviderOptions>(o => o.Level = System.IO.Compression.CompressionLevel.Fastest);
            services.Configure<GzipCompressionProviderOptions>(o => o.Level = System.IO.Compression.CompressionLevel.Fastest);

            // Register EmailSender for Forgot Password functionality
            services.Configure<SmtpSettings>(Configuration.GetSection("SmtpSettings"));
            services.AddTransient<IEmailSender, EmailSender>();

            // Approval workflow emails to the school admins (delete requests, RTE, ...)
            services.AddScoped<IAdminNotificationService, AdminNotificationService>();

            // Creates the parent portal login on admission and emails the auto-generated password
            services.AddScoped<ParentAccountService>();

            // Scheduled email reminders for vehicle documents expiring within 30 days.
            services.AddHostedService<VehicleExpiryNotificationService>();

            // Monthly fee-due reminder emails (day configurable via Common Masters > Fee Due Reminder).
            services.AddHostedService<FeeDueReminderJob>();

            // =================================================================
            // OFFLINE FEATURE - TEMPORARILY DISABLED
            // Keep this block commented until the offline mode is ready to be
            // enabled again. The implementation files (OfflineDbContext,
            // OfflineSyncService, OfflineDataHandler, OfflineSubmissionFilter,
            // OfflineSync.js and OfflineStatusController) are intentionally
            // left in the project so re-enabling is just uncommenting this.
            // =================================================================
            //// ===== Offline Mode Support =====
            //// SQLite local database for storing form data when internet is unavailable.
            //// Records are automatically synced to SQL Server when connectivity is restored.
            //services.AddDbContext<Data.OfflineDbContext>(options =>
            //{
            //    var offlineDbPath = Path.Combine(_env.ContentRootPath, "OfflineData.db");
            //    options.UseSqlite($"Data Source={offlineDbPath}");
            //});

            //// Background service that monitors connectivity and auto-syncs pending records.
            //// Register the concrete class FIRST so OfflineStatusController (and anything
            //// else) can inject OfflineSyncService directly - AddHostedService alone only
            //// registers IHostedService, which made every /OfflineStatus/* endpoint fail
            //// DI activation with "Unable to resolve service for type OfflineSyncService"
            //// (HTTP 500). Both registrations below resolve to the SAME singleton instance.
            //services.AddSingleton<OfflineSyncService>();
            //services.AddHostedService(sp => sp.GetRequiredService<OfflineSyncService>());

            //// Register OfflineDataHandler for programmatic offline save support
            //services.AddScoped<OfflineDataHandler>();

            //// Action filter that intercepts POSTs when offline and saves locally
            //services.AddScoped<OfflineSubmissionFilter>();

            //// Apply the offline submission filter globally to all POST actions
            //services.Configure<MvcOptions>(options =>
            //{
            //    options.Filters.Add<OfflineSubmissionFilter>();
            //});
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // Resolve the logger here, from the fully-built application service
            // provider, instead of a constructor-injected field. This is always
            // non-null by this point, unlike injecting ILogger<Startup> into the
            // Startup constructor itself (see comment above the constructor).
            var logger = app.ApplicationServices.GetRequiredService<ILogger<Startup>>();

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            app.UseResponseCompression(); // must run before anything writes a response
            app.UseHttpsRedirection();

            // Static files get a 1-day cache header so the 2.4 MB of theme CSS/JS is not
            // re-downloaded on every page navigation (browser revalidates at most daily).
            app.UseStaticFiles(new StaticFileOptions
            {
                OnPrepareResponse = ctx =>
                {
                    // Only cache static files (css/js/img/fonts) - never HTML responses.
                    ctx.Context.Response.Headers.Append("Cache-Control", "public, max-age=86400");
                }
            });

            app.UseRouting();

            app.UseCors("AllowFrontend");

            app.UseAuthentication();
            app.UseAuthorization();

            // Seed Identity roles on application startup
            using (var scope = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope())
            {
                RoleSeeder.SeedRolesAsync(scope.ServiceProvider).Wait();

                // OFFLINE FEATURE - TEMPORARILY DISABLED (see the commented block
                // in ConfigureServices). Uncomment this together with it.
                //// Initialize offline SQLite database (create tables if not exists)
                //try
                //{
                //    var offlineContext = scope.ServiceProvider.GetRequiredService<Data.OfflineDbContext>();
                //    offlineContext.Database.EnsureCreated();

                //    // EnsureCreated() only creates the table the FIRST time the
                //    // database file doesn't exist at all - it does NOT add new
                //    // columns to an already-existing table when the model changes
                //    // later (that normally needs a proper EF Core migration).
                //    // Since this is a lightweight local SQLite file rather than a
                //    // fully migration-managed database, we patch it here instead:
                //    // try to add the column, and if it already exists SQLite will
                //    // throw "duplicate column name", which we simply ignore.
                //    // This means the app self-heals on startup instead of
                //    // requiring anyone to manually delete OfflineData.db whenever
                //    // OfflineDataModel gains a new property.
                //    try
                //    {
                //        offlineContext.Database.ExecuteSqlRaw(
                //            "ALTER TABLE OfflineRecords ADD COLUMN AuthCookieHeader TEXT NOT NULL DEFAULT ''");
                //        logger.LogInformation("Added missing AuthCookieHeader column to OfflineRecords table.");
                //    }
                //    catch (Exception)
                //    {
                //        // Column already exists - nothing to do.
                //    }

                //    logger.LogInformation("Offline SQLite database initialized at {Path}",
                //        Path.Combine(_env.ContentRootPath, "OfflineData.db"));
                //}
                //catch (Exception ex)
                //{
                //    logger.LogError(ex, "Failed to initialize offline database");
                //}
            }

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapAreaControllerRoute(
                                    name: "Identity",
                                    areaName: "Identity",
                                    pattern: "Identity/{controller=Account}/{action=Login}");
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}");
                endpoints.MapRazorPages();
            });

        }
    }
}