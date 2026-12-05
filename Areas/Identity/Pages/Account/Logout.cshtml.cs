using System;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using ERPSolutions.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ERPSolutions.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LogoutModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ILogger<LogoutModel> _logger;
        private readonly IConfiguration _configuration;

        public LogoutModel(SignInManager<IdentityUser> signInManager, ILogger<LogoutModel> logger, IConfiguration configuration)
        {
            _signInManager = signInManager;
            _logger = logger;
            _configuration = configuration;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPost(string returnUrl = null)
        {
            // Get user email before signing out
            var userEmail = User.FindFirstValue(ClaimTypes.Email);

            // Record the logout in the activity log before the identity is gone.
            if (!string.IsNullOrEmpty(userEmail))
            {
                string roles = string.Join(", ", User.FindAll(ClaimTypes.Role).Select(c => c.Value).Distinct());
                int schoolId = 0;
                try { schoolId = new HelperDAL().getSchoolId(userEmail); } catch { }
                ActivityLogDAL.WriteForUser(HttpContext, schoolId, userEmail, roles, "Account", "Logout", "User", null,
                    "User signed out from IP " + ActivityLogDAL.GetClientIp(HttpContext) + ".");
            }

            await _signInManager.SignOutAsync();
            _logger.LogInformation("User logged out.");

            // Log logout time
            if (!string.IsNullOrEmpty(userEmail))
            {
                LogLogout(userEmail);
            }

            return Redirect("/Identity/Account/Login");
        }

        private void LogLogout(string email)
        {
            try
            {
                var connStr = _configuration.GetSection("ConnectionStrings")["DefaultConnection"];
                using (var con = new SqlConnection(connStr))
                {
                    con.Open();
                    // Update the most recent login record with logout time
                    var cmd = new SqlCommand(@"
                        UPDATE TOP (1) LoginAudit
                        SET LogoutTime = GETDATE(), Status = 'Logout'
                        WHERE UserEmail = @email AND LogoutTime IS NULL
                        ORDER BY LoginTime DESC", con);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to log logout for {Email}", email);
            }
        }
    }
}
