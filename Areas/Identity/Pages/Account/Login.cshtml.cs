using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using System.Security.Claims;
using ERPSolutions.DAL;

namespace ERPSolutions.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ILogger<LoginModel> _logger;
        private readonly IConfiguration _configuration;

        public LoginModel(SignInManager<IdentityUser> signInManager, 
            ILogger<LoginModel> logger,
            UserManager<IdentityUser> userManager,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _configuration = configuration;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        [BindProperty]
        public string SelectedRole { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Display(Name = "Remember me?")]
            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            returnUrl ??= Url.Content("~/");

            // Clear the existing external cookie to ensure a clean login process
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        
            if (ModelState.IsValid)
            {
                // A deleted (soft-deleted) account must never be allowed back in,
                // even though its email and password still exist in AspNetUsers.
                var deletedCheckUser = await _userManager.FindByEmailAsync(Input.Email);
                if (deletedCheckUser != null && IsUserDeleted(deletedCheckUser.Id))
                {
                    LogLoginAudit(Input.Email, "Failed", "Deleted account");
                    ModelState.AddModelError(string.Empty, "This account has been deleted. Please contact the administrator.");
                    return Page();
                }

                // This doesn't count login failures towards account lockout
                // To enable password failures to trigger account lockout, set lockoutOnFailure: true
                var result = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: false);
                if (result.Succeeded)
                {
                    _logger.LogInformation("User logged in.");
                    var user = await _userManager.FindByEmailAsync(Input.Email);

                    // Validate that user has the selected role
                    if (!string.IsNullOrEmpty(SelectedRole))
                    {
                        bool hasRole = await _userManager.IsInRoleAsync(user, SelectedRole);
                        if (!hasRole)
                        {
                            // User doesn't have the selected role - log them out and show error
                            await _signInManager.SignOutAsync();
                            LogLoginAudit(Input.Email, "Failed", "Role mismatch: " + SelectedRole);
                            ActivityLogDAL.WriteForUser(HttpContext, new HelperDAL().getSchoolId(Input.Email), Input.Email,
                                SelectedRole, "Account", "Login Failed", "User", user?.Id,
                                "Sign-in refused: the account does not have the selected role '" + SelectedRole + "'.");
                            ModelState.AddModelError(string.Empty, $"You do not have '{SelectedRole}' access. Please select the correct role.");
                            return Page();
                        }
                    }

                    var claims = await _userManager.GetClaimsAsync(user);
                    var oldClaim = claims.FirstOrDefault(c => c.Type == "SchoolName");
                    if (oldClaim != null)
                        await _userManager.RemoveClaimAsync(user, oldClaim);

                    HelperDAL helper = new HelperDAL();
                    string schoolName = helper.getSchoolName(Input.Email);
                    await _userManager.AddClaimAsync(user,
                        new Claim("SchoolName", schoolName));

                    await _signInManager.RefreshSignInAsync(user);

                    // Log successful login with IP and time
                    LogLoginAudit(Input.Email, "Login");

                    // Also record it in the Activity Log so logins / logouts can be
                    // reviewed and filtered there like any other activity.
                    var userRoles = await _userManager.GetRolesAsync(user);
                    ActivityLogDAL.WriteForUser(HttpContext, helper.getSchoolId(Input.Email), Input.Email,
                        string.Join(", ", userRoles), "Account", "Login", "User", user?.Id,
                        "User signed in successfully from IP " + ActivityLogDAL.GetClientIp(HttpContext) + ".");

                    return LocalRedirect(returnUrl);
                }
                if (result.RequiresTwoFactor)
                {
                    return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = Input.RememberMe });
                }
                if (result.IsLockedOut)
                {
                    _logger.LogWarning("User account locked out.");
                    return RedirectToPage("./Lockout");
                }
                else
                {
                    LogLoginAudit(Input.Email, "Failed", "Invalid credentials");
                    ActivityLogDAL.WriteForUser(HttpContext, new HelperDAL().getSchoolId(Input.Email), Input.Email, "",
                        "Account", "Login Failed", "User", null,
                        "Sign-in failed: invalid credentials for " + Input.Email + ".");
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return Page();
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return Page();
            }
            // If we got this far, something failed, redisplay form
            return Page();
        }

        /// <summary>
        /// True when the account was soft deleted from User Setup. Such an account
        /// keeps its history but can no longer sign in.
        /// </summary>
        private bool IsUserDeleted(string userId)
        {
            if (string.IsNullOrEmpty(userId)) return false;
            try
            {
                var connStr = _configuration.GetSection("ConnectionStrings")["DefaultConnection"];
                using (var con = new SqlConnection(connStr))
                {
                    con.Open();
                    using (var cmd = new SqlCommand(
                        "SELECT ISNULL(IsDeleted, 0) FROM AspNetUsers WHERE Id = @id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", userId);
                        var value = cmd.ExecuteScalar();
                        return value != null && value != DBNull.Value && Convert.ToInt32(value) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to check deleted state for user {UserId}", userId);
                return false;
            }
        }

        private void LogLoginAudit(string email, string status, string browserInfo = null)
        {
            try
            {
                var ipAddress = HttpContext.Connection?.RemoteIpAddress?.ToString() ?? "Unknown";
                if (ipAddress == "::1") ipAddress = "127.0.0.1"; // localhost

                var userAgent = HttpContext.Request.Headers["User-Agent"].ToString();
                if (string.IsNullOrEmpty(userAgent)) userAgent = browserInfo;

                var connStr = _configuration.GetSection("ConnectionStrings")["DefaultConnection"];
                using (var con = new SqlConnection(connStr))
                {
                    con.Open();
                    var cmd = new SqlCommand(@"
                        INSERT INTO LoginAudit (UserEmail, IPAddress, LoginTime, BrowserInfo, Status)
                        VALUES (@email, @ip, GETDATE(), @browser, @status)", con);
                    cmd.Parameters.AddWithValue("@email", email ?? "");
                    cmd.Parameters.AddWithValue("@ip", ipAddress);
                    cmd.Parameters.AddWithValue("@browser", (object)userAgent ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to log login audit for {Email}", email);
            }
        }
    }
}
