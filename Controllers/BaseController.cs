using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Claims;

namespace ERPSolutions.Controllers
{
    public class BaseController : Controller
    {
        private IConfiguration configuration;

        

        // Lazy-resolved Configuration property:
        // - If the DI container has IConfiguration available, it's retrieved from RequestServices.
        // - Otherwise falls back to building IConfigurationRoot from appsettings.json.
        // Child controllers no longer need to declare constructors that accept IConfiguration.
        protected IConfiguration Configuration
        {
            get
            {
                if (configuration != null) return configuration;

                // Try to get IConfiguration from the request services (registered by the host)
                var cfgFromServices = HttpContext?.RequestServices?.GetService(typeof(IConfiguration)) as IConfiguration;
                if (cfgFromServices != null)
                {
                    configuration = cfgFromServices;
                    return configuration;
                }

                // Fallback: build configuration from appsettings.json (useful for design-time or tests)
                var builder = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

                configuration = builder.Build();
                return configuration;
            }
        }

        // Keep GetConnection if other code expects it; returns IConfigurationRoot built from appsettings.json
        public IConfigurationRoot GetConnection()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

            return builder.Build();
        }

        // Example user-defined function: Get current user's email
        public string GetCurrentUserEmail()
        {
            return User?.FindFirstValue(ClaimTypes.Email);
        }

        public string GetCurrentUserId()
        {
            return User?.FindFirstValue(ClaimTypes.NameIdentifier);
        }
    }
}