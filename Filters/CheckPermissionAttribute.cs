using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ERPSolutions.Filters
{
    public class CheckPermissionAttribute : Attribute, IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var httpContext = context.HttpContext;
            var user = httpContext.User;

            if (!user.Identity?.IsAuthenticated ?? true)
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            // Extract UserId from Claims (or session)
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var controllerName = context.RouteData.Values["controller"]?.ToString();
            var actionName = context.RouteData.Values["action"]?.ToString();

            // Resolve config/connection
            var config = httpContext.RequestServices.GetService(typeof(IConfiguration)) as IConfiguration;
            string connectionString = config.GetConnectionString("DefaultConnection");

            // Call DB procedure to check permission
            bool hasPermission = await CheckUserPermissionAsync(connectionString, userId, controllerName, actionName);

            if (!hasPermission)
            {
                context.Result = new RedirectToActionResult("AccessDenied", "Home", null);
                return;
            }

            await next(); // Continue to action
        }

        private async Task<bool> CheckUserPermissionAsync(string connectionString, string userId, string controller, string action)
        {
            using var conn = new SqlConnection(connectionString);
            using var cmd = new SqlCommand("sp_CheckUserPermission", conn); // your stored procedure name
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@Controller", controller);
            cmd.Parameters.AddWithValue("@Action", action);

            await conn.OpenAsync();
            var result = await cmd.ExecuteScalarAsync();

            return result != null && Convert.ToInt32(result) == 1; // assuming SP returns 1 if allowed, else 0
        }

    }
}
