// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Mvc.Filters;
// using Microsoft.Extensions.DependencyInjection;
// using Microsoft.Extensions.Logging;
// using ERPSolutions.Data;
// using ERPSolutions.Models;
// using System.Text.Json;

// namespace ERPSolutions.Services
// {
//     /// <summary>
//     /// Action filter that intercepts form submissions when the internet is down.
//     /// Instead of failing, it saves the data locally and shows a success message.
//     /// The data will be synced automatically when connection is restored.
//     /// </summary>
//     public class OfflineSubmissionFilter : IAsyncActionFilter
//     {
//         private readonly ILogger<OfflineSubmissionFilter> _logger;

//         public OfflineSubmissionFilter(ILogger<OfflineSubmissionFilter> logger)
//         {
//             _logger = logger;
//         }

//         public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
//         {
//             // Check if we're in offline mode
//             bool isOffline = IsOfflineMode();

//             if (!isOffline)
//             {
//                 // Normal execution - proceed to controller action
//                 await next();
//                 return;
//             }

//             // We're offline - intercept the submission
//             _logger.LogInformation("Offline mode detected - intercepting form submission");

//             var httpContext = context.HttpContext;
//             var request = httpContext.Request;

//             // Extract form data
//             var formData = new Dictionary<string, string>();
//             if (request.HasFormContentType)
//             {
//                 var form = await request.ReadFormAsync();
//                 foreach (var key in form.Keys)
//                 {
//                     formData[key] = form[key].ToString();
//                 }
//             }

//             // Get user info
//             var userEmail = httpContext.User?.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "unknown";
//             var schoolId = GetSchoolIdFromContext(httpContext);

//             // Build endpoint URL
//             var endpoint = $"{request.Path.Value}";

//             // Create offline record
//             var offlineRecord = new OfflineDataModel
//             {
//                 Endpoint = endpoint,
//                 HttpMethod = "POST",
//                 Payload = JsonSerializer.Serialize(formData),
//                 DataType = DetermineDataType(context.ActionDescriptor.DisplayName ?? ""),
//                 UserEmail = userEmail,
//                 SchoolId = schoolId,
//                 SyncStatus = "Pending",
//                 SavedAt = DateTime.Now
//             };

//             // Save to local SQLite DB
//             try
//             {
//                 using var scope = httpContext.RequestServices.CreateScope();
//                 var contextDb = scope.ServiceProvider.GetRequiredService<OfflineDbContext>();
//                 contextDb.OfflineRecords.Add(offlineRecord);
//                 await contextDb.SaveChangesAsync();

//                 _logger.LogInformation("Saved form data offline. RecordId: {Id}, DataType: {DataType}", 
//                     offlineRecord.Id, offlineRecord.DataType);

//                 // Add success message to TempData so UI shows "Saved offline - will sync when connected"
//                 context.Result = new RedirectToActionResult(
//                     context.ActionDescriptor.RouteValues["action"]?.ToString() ?? "Index",
//                     context.ActionDescriptor.RouteValues["controller"]?.ToString() ?? "Home",
//                     null);

//                 httpContext.Items["OfflineSavedRecordId"] = offlineRecord.Id;
//                 httpContext.Items["OfflineSavedMessage"] = $"Data saved offline. Will sync automatically when internet is restored. (Record ID: {offlineRecord.Id})";
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to save offline record");
//                 // Even if local save fails, we still need to respond - return error
//                 context.Result = new BadRequestObjectResult(new { error = "Unable to save data. Please try again." });
//             }
//         }

//         private bool IsOfflineMode()
//         {
//             try
//             {
//                 using var ping = new System.Net.NetworkInformation.Ping();
//                 var reply = ping.SendPingAsync("8.8.8.8", 2000).Result;
//                 return reply.Status != System.Net.NetworkInformation.IPStatus.Success;
//             }
//             catch
//             {
//                 return true; // Conservative: assume offline on error
//             }
//         }

//         private int? GetSchoolIdFromContext(Microsoft.AspNetCore.Http.HttpContext context)
//         {
//             // Try to extract school ID from various sources
//             var schoolIdClaim = context.User?.FindFirst("SchoolId")?.Value;
//             if (int.TryParse(schoolIdClaim, out int schoolId))
//                 return schoolId;

//             var schoolIdCookie = context.Request.Cookies["SchoolId"];
//             if (int.TryParse(schoolIdCookie, out schoolId))
//                 return schoolId;

//             return null;
//         }

//         private string DetermineDataType(string actionDisplayName)
//         {
//             // Map controller/action to data type
//             var parts = actionDisplayName.Split('.');
//             if (parts.Length >= 2)
//             {
//                 var controller = parts[parts.Length - 2];
//                 var action = parts[parts.Length - 1];

//                 return (controller, action) switch
//                 {
//                     ("StudentManagement", "StudentDetail") => "StudentAdmission",
//                     ("StudentManagement", "SaveAdmissionAjax") => "StudentAdmission",
//                     ("FeesManagement", "FeeType") => "FeeStructure",
//                     ("FeesManagement", "SaveFees") => "FeesPayment",
//                     ("FeesManagement", "FeesCollection") => "FeesCollection",
//                     ("Registration", "Registration") => "StudentRegistration",
//                     _ => "General"
//                 };
//             }
//             return "General";
//         }
//     }

//     /// <summary>
//     /// Service for programmatically saving data offline (used when needed).
//     /// </summary>
//     public class OfflineDataHandler
//     {
//         private readonly IServiceProvider _serviceProvider;
//         private readonly ILogger<OfflineDataHandler> _logger;

//         public OfflineDataHandler(IServiceProvider serviceProvider, ILogger<OfflineDataHandler> logger)
//         {
//             _serviceProvider = serviceProvider;
//             _logger = logger;
//         }

//         /// <summary>
//         /// Saves data to local offline storage.
//         /// </summary>
//         public async Task<OfflineDataModel> SaveOfflineAsync(string endpoint, string httpMethod, object data, string dataType, string userEmail, int? schoolId = null, int? sessionId = null)
//         {
//             var payload = JsonSerializer.Serialize(data);

//             var record = new OfflineDataModel
//             {
//                 Endpoint = endpoint,
//                 HttpMethod = httpMethod,
//                 Payload = payload,
//                 DataType = dataType,
//                 UserEmail = userEmail,
//                 SchoolId = schoolId,
//                 SessionId = sessionId,
//                 SyncStatus = "Pending",
//                 SavedAt = DateTime.Now
//             };

//             using var scope = _serviceProvider.CreateScope();
//             var contextDb = scope.ServiceProvider.GetRequiredService<OfflineDbContext>();
//             contextDb.OfflineRecords.Add(record);
//             await contextDb.SaveChangesAsync();

//             _logger.LogInformation("Saved offline record {Id} for {DataType}", record.Id, dataType);

//             return record;
//         }

//         /// <summary>
//         /// Gets pending offline records count.
//         /// </summary>
//         public async Task<int> GetPendingCountAsync()
//         {
//             using var scope = _serviceProvider.CreateScope();
//             var contextDb = scope.ServiceProvider.GetRequiredService<OfflineDbContext>();
//             return await contextDb.OfflineRecords.CountAsync(r => !r.IsSynced);
//         }

//         /// <summary>
//         /// Gets pending offline records.
//         /// </summary>
//         public async Task<List<OfflineDataModel>> GetPendingRecordsAsync()
//         {
//             using var scope = _serviceProvider.CreateScope();
//             var contextDb = scope.ServiceProvider.GetRequiredService<OfflineDbContext>();
//             return await contextDb.OfflineRecords
//                 .Where(r => !r.IsSynced)
//                 .OrderByDescending(r => r.SavedAt)
//                 .ToListAsync();
//         }
//     }
// }



using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ERPSolutions.Data;
using ERPSolutions.Models;
using System.Text.Json;

namespace ERPSolutions.Services
{
    /// <summary>
    /// Action filter that intercepts form submissions when the internet is down.
    /// Instead of failing, it saves the data locally and shows a success message.
    /// The data will be synced automatically when connection is restored.
    /// </summary>
    public class OfflineSubmissionFilter : IAsyncActionFilter
    {
        private readonly ILogger<OfflineSubmissionFilter> _logger;

        // Marker key used on TempData/route so a redirected GET request is never
        // re-intercepted by this same filter (belt-and-braces on top of the
        // method check below).
        private const string OfflineRedirectMarker = "__OfflineSaved";

        // Offline interception is limited to the main data-entry forms.
        // Everything else (AJAX filter calls, delete actions, status updates,
        // autocomplete binders, ...) must fail fast when offline instead of
        // being silently queued into SQLite and replayed later - replaying a
        // filter POST or a DELETE would corrupt data / produce junk records.
        // Keys are "controller/action" (case-insensitive).
        private static readonly HashSet<string> OfflineInterceptWhitelist = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Enquiry/Enquiry",
            "Registration/Registration",
            "StudentManagement/StudentDetail"
        };

        private static bool IsWhitelistedOfflineEndpoint(Microsoft.AspNetCore.Http.HttpContext httpContext)
        {
            var controller = httpContext.Request.RouteValues["controller"]?.ToString() ?? string.Empty;
            var action = httpContext.Request.RouteValues["action"]?.ToString() ?? string.Empty;
            if (string.IsNullOrEmpty(controller) || string.IsNullOrEmpty(action))
                return false;
            return OfflineInterceptWhitelist.Contains(controller + "/" + action);
        }

        public OfflineSubmissionFilter(ILogger<OfflineSubmissionFilter> logger)
        {
            _logger = logger;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var httpContext = context.HttpContext;
            var request = httpContext.Request;

            // ===== CRITICAL FIX =====
            // This filter is registered GLOBALLY (MvcOptions.Filters), so without
            // a method check it was running on EVERY request - including the GET
            // request produced by its own RedirectToActionResult below.
            //
            // Previously: POST (offline) -> save + redirect(302) to same action (GET)
            //             -> browser follows redirect -> GET hits this filter again
            //             -> still offline -> treated as another "submission" ->
            //             saves an empty record -> redirects again -> forever.
            //             => ERR_TOO_MANY_REDIRECTS in the browser.
            //
            // Fix: only ever intercept actual form POSTs. GET/HEAD (including the
            // redirect target) always proceed normally to the controller action.
            if (!HttpMethods.IsPost(request.Method))
            {
                await next();
                return;
            }

            // Check if we're in offline mode
            bool isOffline = IsOfflineMode();

            if (!isOffline)
            {
                // Normal execution - proceed to controller action
                await next();
                return;
            }

            // We're offline - only the whitelisted data-entry forms are stored
            // locally; every other POST proceeds normally (it will simply fail
            // if it truly needs the network).
            if (!IsWhitelistedOfflineEndpoint(httpContext))
            {
                await next();
                return;
            }

            _logger.LogInformation("Offline mode detected - intercepting form submission");

            // Extract form data
            var formData = new Dictionary<string, string>();
            if (request.HasFormContentType)
            {
                var form = await request.ReadFormAsync();
                foreach (var key in form.Keys)
                {
                    formData[key] = form[key].ToString();
                }
            }

            // Get user info
            var userEmail = httpContext.User?.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "unknown";
            var schoolId = GetSchoolIdFromContext(httpContext);

            // Build endpoint URL - MUST be a full absolute URL (scheme + host + path),
            // not just the relative path. HttpClient.PostAsync() throws
            // "An invalid request URI was provided" if given a relative path with
            // no BaseAddress configured, which is exactly what was happening before
            // (every single offline record failed to sync because of this).
            var endpoint = $"{request.Scheme}://{request.Host}{request.Path.Value}";

            // Capture the request's auth cookie so that when we replay this POST
            // later (from OfflineSyncService, running with no browser session of
            // its own), the server still recognizes the user as logged in. Without
            // this, [Authorize]-protected actions will reject/redirect the replayed
            // request and the sync will silently fail even with a valid URL.
            var cookieHeader = request.Headers["Cookie"].ToString();

            // Create offline record
            var offlineRecord = new OfflineDataModel
            {
                Endpoint = endpoint,
                HttpMethod = "POST",
                Payload = JsonSerializer.Serialize(formData),
                DataType = DetermineDataType(context.ActionDescriptor.DisplayName ?? ""),
                UserEmail = userEmail,
                SchoolId = schoolId,
                AuthCookieHeader = cookieHeader,
                SyncStatus = "Pending",
                SavedAt = DateTime.Now
            };

            // Save to local SQLite DB
            try
            {
                using var scope = httpContext.RequestServices.CreateScope();
                var contextDb = scope.ServiceProvider.GetRequiredService<OfflineDbContext>();
                contextDb.OfflineRecords.Add(offlineRecord);
                await contextDb.SaveChangesAsync();

                _logger.LogInformation("Saved form data offline. RecordId: {Id}, DataType: {DataType}",
                    offlineRecord.Id, offlineRecord.DataType);

                // Add success message to TempData so UI shows "Saved offline - will sync when connected"
                context.Result = new RedirectToActionResult(
                    context.ActionDescriptor.RouteValues["action"]?.ToString() ?? "Index",
                    context.ActionDescriptor.RouteValues["controller"]?.ToString() ?? "Home",
                    null);

                httpContext.Items["OfflineSavedRecordId"] = offlineRecord.Id;
                httpContext.Items["OfflineSavedMessage"] = $"Data saved offline. Will sync automatically when internet is restored. (Record ID: {offlineRecord.Id})";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save offline record");
                // Even if local save fails, we still need to respond - return error
                context.Result = new BadRequestObjectResult(new { error = "Unable to save data. Please try again." });
            }
        }

        private static readonly System.Net.Http.HttpClient _connectivityClient = new System.Net.Http.HttpClient
        {
            Timeout = TimeSpan.FromSeconds(3)
        };

        private bool IsOfflineMode()
        {
            // NOTE: We used to ping 8.8.8.8 (ICMP) to detect connectivity. Many
            // networks, routers, and the Windows Firewall block ICMP even when
            // internet access works completely fine over HTTP/HTTPS in the
            // browser. That caused this check to ALWAYS report "offline" - so
            // every single form submission (even with a perfectly good internet
            // connection) was being redirected into local SQLite storage instead
            // of the real database, which is why saved data never showed up
            // anywhere. A lightweight HTTPS request is a far more reliable signal
            // of real connectivity, since port 443 is essentially never blocked.
            try
            {
                using var response = _connectivityClient
                    .GetAsync("https://www.google.com/generate_204")
                    .GetAwaiter().GetResult();
                return !response.IsSuccessStatusCode;
            }
            catch
            {
                return true; // Conservative: assume offline on error
            }
        }

        private int? GetSchoolIdFromContext(Microsoft.AspNetCore.Http.HttpContext context)
        {
            // Try to extract school ID from various sources
            var schoolIdClaim = context.User?.FindFirst("SchoolId")?.Value;
            if (int.TryParse(schoolIdClaim, out int schoolId))
                return schoolId;

            var schoolIdCookie = context.Request.Cookies["SchoolId"];
            if (int.TryParse(schoolIdCookie, out schoolId))
                return schoolId;

            return null;
        }

        private string DetermineDataType(string actionDisplayName)
        {
            // Map controller/action to data type
            var parts = actionDisplayName.Split('.');
            if (parts.Length >= 2)
            {
                var controller = parts[parts.Length - 2];
                var action = parts[parts.Length - 1];

                return (controller, action) switch
                {
                    ("StudentManagement", "StudentDetail") => "StudentAdmission",
                    ("StudentManagement", "SaveAdmissionAjax") => "StudentAdmission",
                    ("Enquiry", "Enquiry") => "StudentEnquiry",
                    ("Registration", "Registration") => "StudentRegistration",
                    _ => "General"
                };
            }
            return "General";
        }
    }

    /// <summary>
    /// Service for programmatically saving data offline (used when needed).
    /// </summary>
    public class OfflineDataHandler
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<OfflineDataHandler> _logger;

        public OfflineDataHandler(IServiceProvider serviceProvider, ILogger<OfflineDataHandler> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        /// <summary>
        /// Saves data to local offline storage.
        /// </summary>
        public async Task<OfflineDataModel> SaveOfflineAsync(string endpoint, string httpMethod, object data, string dataType, string userEmail, int? schoolId = null, int? sessionId = null)
        {
            var payload = JsonSerializer.Serialize(data);

            var record = new OfflineDataModel
            {
                Endpoint = endpoint,
                HttpMethod = httpMethod,
                Payload = payload,
                DataType = dataType,
                UserEmail = userEmail,
                SchoolId = schoolId,
                SessionId = sessionId,
                SyncStatus = "Pending",
                SavedAt = DateTime.Now
            };

            using var scope = _serviceProvider.CreateScope();
            var contextDb = scope.ServiceProvider.GetRequiredService<OfflineDbContext>();
            contextDb.OfflineRecords.Add(record);
            await contextDb.SaveChangesAsync();

            _logger.LogInformation("Saved offline record {Id} for {DataType}", record.Id, dataType);

            return record;
        }

        /// <summary>
        /// Gets pending offline records count.
        /// </summary>
        public async Task<int> GetPendingCountAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var contextDb = scope.ServiceProvider.GetRequiredService<OfflineDbContext>();
            return await contextDb.OfflineRecords.CountAsync(r => !r.IsSynced);
        }

        /// <summary>
        /// Gets pending offline records.
        /// </summary>
        public async Task<List<OfflineDataModel>> GetPendingRecordsAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var contextDb = scope.ServiceProvider.GetRequiredService<OfflineDbContext>();
            return await contextDb.OfflineRecords
                .Where(r => !r.IsSynced)
                .OrderByDescending(r => r.SavedAt)
                .ToListAsync();
        }
    }
}