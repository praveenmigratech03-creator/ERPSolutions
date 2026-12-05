using System;
using ERPSolutions.Areas.Identity.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

[assembly: HostingStartup(typeof(ERPSolutions.Areas.Identity.IdentityHostingStartup))]
namespace ERPSolutions.Areas.Identity
{
    public class IdentityHostingStartup : IHostingStartup
    {
        public void Configure(IWebHostBuilder builder)
        {
            builder.ConfigureServices((context, services) =>
            {
                services.AddDbContext<ERPSolutionsIdentityDbContext>(options =>
      options.UseSqlServer(
              context.Configuration.GetConnectionString("DefaultConnection")));

                services.AddDefaultIdentity<IdentityUser>(options => 
                {
                    options.SignIn.RequireConfirmedAccount = false; // Set to false so forgot password works without email confirmation
                })
                    .AddRoles<IdentityRole>()
                    .AddEntityFrameworkStores<ERPSolutionsIdentityDbContext>();
            });
        }
    }
}