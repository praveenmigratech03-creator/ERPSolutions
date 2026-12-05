using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using ERPSolutions.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ERPSolutions.Areas.Identity.Pages.Account.Manage
{
    public class ChangePasswordModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ILogger<ChangePasswordModel> _logger;
        private readonly SmtpSettings _smtpSettings;

        public ChangePasswordModel(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            ILogger<ChangePasswordModel> logger,
            IOptions<SmtpSettings> smtpSettings)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _smtpSettings = smtpSettings.Value;
        }

        [BindProperty]
        public EmailInputModel EmailInput { get; set; }

        [BindProperty(Name = "CodeInput")]
        public CodeInputModel CodeInput { get; set; }

        [BindProperty(Name = "NewPasswordInput")]
        public NewPasswordInputModel NewPasswordInput { get; set; }

        public int CurrentStep { get; set; } = 1;
        public string UserEmail { get; set; }
        public string StatusMessage { get; set; }

        public class EmailInputModel
        {
            [Display(Name = "Registered Email")]
            public string Email { get; set; }
        }

        public class CodeInputModel
        {
            [Display(Name = "Verification Code")]
            public string Code { get; set; }
        }

        public class NewPasswordInputModel
        {
            [StringLength(100, ErrorMessage = "Password must be at least {2} and max {1} characters", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "New Password")]
            public string NewPassword { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "Confirm New Password")]
            [Compare("NewPassword", ErrorMessage = "Passwords do not match")]
            public string ConfirmPassword { get; set; }
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            CurrentStep = 1;
            return Page();
        }

        // Step 1: Verify email
        public async Task<IActionResult> OnPostVerifyEmailAsync()
        {
            // Manual validation for email only
            if (string.IsNullOrWhiteSpace(EmailInput?.Email))
            {
                ModelState.AddModelError("EmailInput.Email", "Please enter your registered email address");
                CurrentStep = 1;
                return Page();
            }

            if (!System.ComponentModel.DataAnnotations.Validator.TryValidateObject(
                EmailInput, new System.ComponentModel.DataAnnotations.ValidationContext(EmailInput),
                new System.Collections.Generic.List<System.ComponentModel.DataAnnotations.ValidationResult>(), true))
            {
                CurrentStep = 1;
                return Page();
            }

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return NotFound();
            }

            var currentUserEmail = await _userManager.GetUserNameAsync(currentUser);

            // Check if entered email matches the logged-in user's email
            if (!string.Equals(EmailInput.Email.Trim(), currentUserEmail, StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(string.Empty, "This email is not your registered email address.");
                CurrentStep = 1;
                return Page();
            }

            // Generate random 6-digit code
            var random = new Random();
            var code = random.Next(100000, 999999).ToString();

            // Store code in TempData (valid for this session)
            TempData["PasswordResetCode"] = code;
            TempData["PasswordResetEmail"] = currentUserEmail;
            TempData["PasswordResetExpiry"] = DateTime.Now.AddMinutes(10).ToString("o");

            // Send email
            try
            {
                System.Diagnostics.Debug.WriteLine($"[ChangePassword] Sending email to: {currentUserEmail}, Code: {code}");
                System.Diagnostics.Debug.WriteLine($"[ChangePassword] SMTP: {_smtpSettings.Host}:{_smtpSettings.Port}, User: {_smtpSettings.Username}, Pass empty: {string.IsNullOrEmpty(_smtpSettings.Password)}");
                await SendVerificationEmail(currentUserEmail, code);
                StatusMessage = $"A verification code has been sent to {currentUserEmail}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send verification email");
                System.Diagnostics.Debug.WriteLine($"[ChangePassword] EMAIL ERROR: {ex.Message}");
                ModelState.AddModelError(string.Empty, $"Failed to send email. Check SMTP settings. Error: {ex.Message}");
                CurrentStep = 1;
                return Page();
            }

            UserEmail = currentUserEmail;
            CurrentStep = 2;
            return Page();
        }

        // Step 2: Verify code
        public IActionResult OnPostVerifyCodeAsync()
        {
            // Manual validation for code only
            if (string.IsNullOrWhiteSpace(CodeInput?.Code))
            {
                ModelState.AddModelError("CodeInput.Code", "Please enter the verification code");
            }

            if (!ModelState.IsValid)
            {
                CurrentStep = 2;
                UserEmail = TempData["PasswordResetEmail"]?.ToString();
                return Page();
            }

            var storedCode = TempData["PasswordResetCode"]?.ToString();
            var expiryStr = TempData["PasswordResetExpiry"]?.ToString();

            if (string.IsNullOrEmpty(storedCode) || string.IsNullOrEmpty(expiryStr))
            {
                ModelState.AddModelError(string.Empty, "Verification session expired. Please start again.");
                CurrentStep = 1;
                return Page();
            }

            var expiry = DateTime.Parse(expiryStr);
            if (DateTime.Now > expiry)
            {
                ModelState.AddModelError(string.Empty, "Verification code has expired. Please request a new one.");
                CurrentStep = 1;
                return Page();
            }

            if (CodeInput.Code.Trim() != storedCode.Trim())
            {
                ModelState.AddModelError(string.Empty, "Invalid verification code. Please try again.");
                CurrentStep = 2;
                UserEmail = TempData["PasswordResetEmail"]?.ToString();
                return Page();
            }

            // Code verified - keep data for step 3
            TempData.Keep("PasswordResetCode");
            TempData.Keep("PasswordResetEmail");
            TempData.Keep("PasswordResetExpiry");

            UserEmail = TempData["PasswordResetEmail"]?.ToString();
            StatusMessage = "Code verified! You can now set your new password.";
            CurrentStep = 3;
            return Page();
        }

        // Step 3: Set new password
        public async Task<IActionResult> OnPostSetNewPasswordAsync()
        {
            // Manual validation for new password only
            if (string.IsNullOrWhiteSpace(NewPasswordInput?.NewPassword))
            {
                ModelState.AddModelError("NewPasswordInput.NewPassword", "Please enter a new password");
            }
            else if (NewPasswordInput.NewPassword.Length < 6)
            {
                ModelState.AddModelError("NewPasswordInput.NewPassword", "Password must be at least 6 characters");
            }

            if (string.IsNullOrWhiteSpace(NewPasswordInput?.ConfirmPassword))
            {
                ModelState.AddModelError("NewPasswordInput.ConfirmPassword", "Please confirm your new password");
            }
            else if (NewPasswordInput.NewPassword != NewPasswordInput.ConfirmPassword)
            {
                ModelState.AddModelError("NewPasswordInput.ConfirmPassword", "Passwords do not match");
            }

            if (!ModelState.IsValid)
            {
                CurrentStep = 3;
                UserEmail = TempData["PasswordResetEmail"]?.ToString();
                return Page();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }

            // Remove the old password first
            var hasPassword = await _userManager.HasPasswordAsync(user);
            if (hasPassword)
            {
                // We need the old password to remove it, so use ResetPasswordAsync instead
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var resetResult = await _userManager.ResetPasswordAsync(user, token, NewPasswordInput.NewPassword);

                if (!resetResult.Succeeded)
                {
                    foreach (var error in resetResult.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    CurrentStep = 3;
                    UserEmail = TempData["PasswordResetEmail"]?.ToString();
                    return Page();
                }
            }
            else
            {
                var addPasswordResult = await _userManager.AddPasswordAsync(user, NewPasswordInput.NewPassword);
                if (!addPasswordResult.Succeeded)
                {
                    foreach (var error in addPasswordResult.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    CurrentStep = 3;
                    return Page();
                }
            }

            await _signInManager.RefreshSignInAsync(user);
            _logger.LogInformation("User changed their password successfully via verification code.");

            // Clear temp data
            TempData.Remove("PasswordResetCode");
            TempData.Remove("PasswordResetEmail");
            TempData.Remove("PasswordResetExpiry");

            StatusMessage = "Your password has been changed successfully!";
            return RedirectToPage();
        }

        // Resend code
        public async Task<IActionResult> OnPostResendCodeAsync()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return NotFound();
            }

            var currentUserEmail = await _userManager.GetUserNameAsync(currentUser);
            var random = new Random();
            var code = random.Next(100000, 999999).ToString();

            TempData["PasswordResetCode"] = code;
            TempData["PasswordResetEmail"] = currentUserEmail;
            TempData["PasswordResetExpiry"] = DateTime.Now.AddMinutes(10).ToString("o");

            try
            {
                await SendVerificationEmail(currentUserEmail, code);
                StatusMessage = $"A new verification code has been sent to {currentUserEmail}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to resend verification email");
                ModelState.AddModelError(string.Empty, "Failed to send verification email. Please try again.");
            }

            UserEmail = currentUserEmail;
            CurrentStep = 2;
            return Page();
        }

        private async Task SendVerificationEmail(string email, string code)
        {
            var subject = "Password Reset Verification Code";
            var body = $@"
                <div style='font-family:Segoe UI,Arial,sans-serif; max-width:400px; margin:0 auto; padding:20px;'>
                    <div style='background:linear-gradient(135deg,#667eea,#764ba2); border-radius:12px; padding:24px; text-align:center;'>
                        <h2 style='color:#fff; margin:0;'>Password Reset</h2>
                    </div>
                    <div style='padding:24px; background:#f8f9fc; border-radius:0 0 12px 12px;'>
                        <p style='color:#4a5568; font-size:14px;'>Your verification code is:</p>
                        <div style='background:#fff; border:2px dashed #667eea; border-radius:8px; padding:16px; text-align:center; margin:16px 0;'>
                            <span style='font-size:28px; font-weight:700; color:#667eea; letter-spacing:6px;'>{code}</span>
                        </div>
                        <p style='color:#8395a7; font-size:12px;'>This code expires in 10 minutes. If you didn't request this, please ignore this email.</p>
                    </div>
                </div>";

            using var message = new MailMessage();
            message.To.Add(email);
            message.Subject = subject;
            message.Body = body;
            message.IsBodyHtml = true;
            message.From = new MailAddress(_smtpSettings.FromEmail, "ERP Solutions");

            using var client = new SmtpClient(_smtpSettings.Host, _smtpSettings.Port)
            {
                Credentials = new NetworkCredential(_smtpSettings.Username, _smtpSettings.Password),
                EnableSsl = true
            };

            await client.SendMailAsync(message);
        }
    }

}
