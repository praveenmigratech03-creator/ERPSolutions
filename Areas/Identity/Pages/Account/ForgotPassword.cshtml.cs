// using System;
// using System.Collections.Generic;
// using System.ComponentModel.DataAnnotations;
// using System.Text.Encodings.Web;
// using System.Text;
// using System.Threading.Tasks;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Identity;
// using Microsoft.AspNetCore.Identity.UI.Services;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Mvc.RazorPages;
// using Microsoft.AspNetCore.WebUtilities;

// namespace ERPSolutions.Areas.Identity.Pages.Account
// {
//     [AllowAnonymous]
//     public class ForgotPasswordModel : PageModel
//     {
//         private readonly UserManager<IdentityUser> _userManager;
//         private readonly IEmailSender _emailSender;

//         public ForgotPasswordModel(UserManager<IdentityUser> userManager, IEmailSender emailSender)
//         {
//             _userManager = userManager;
//             _emailSender = emailSender;
//         }

//         [BindProperty]
//         public InputModel Input { get; set; }

//         public class InputModel
//         {
//             [Required]
//             [EmailAddress]
//             public string Email { get; set; }
//         }

//         public async Task<IActionResult> OnPostAsync()
//         {
//             if (ModelState.IsValid)
//             {
//                 var user = await _userManager.FindByEmailAsync(Input.Email);
//                 if (user == null)
//                 {
//                     // Don't reveal that the user does not exist
//                     return RedirectToPage("./ForgotPasswordConfirmation");
//                 }

//                 // For more information on how to enable account confirmation and password reset please 
//                 // visit https://go.microsoft.com/fwlink/?LinkID=532713
//                 var code = await _userManager.GeneratePasswordResetTokenAsync(user);
//                 code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
//                 var callbackUrl = Url.Page(
//                     "/Account/ResetPassword",
//                     pageHandler: null,
//                     values: new { area = "Identity", code },
//                     protocol: Request.Scheme);

//                 await _emailSender.SendEmailAsync(
//                     Input.Email,
//                     "Reset Password",
//                     $"Please reset your password by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");

//                 return RedirectToPage("./ForgotPasswordConfirmation");
//             }

//             return Page();
//         }
//     }
// }




using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;

namespace ERPSolutions.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ForgotPasswordModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<ForgotPasswordModel> _logger;

        public ForgotPasswordModel(UserManager<IdentityUser> userManager, IEmailSender emailSender, ILogger<ForgotPasswordModel> logger)
        {
            _userManager = userManager;
            _emailSender = emailSender;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(Input.Email);
                if (user == null)
                {
                    // Don't reveal that the user does not exist
                    return RedirectToPage("./ForgotPasswordConfirmation");
                }

                // For more information on how to enable account confirmation and password reset please 
                // visit https://go.microsoft.com/fwlink/?LinkID=532713
                var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

                // NOTE: email is now included in the link so the Reset Password page
                // can auto-fill it (hidden field) instead of asking the user to type
                // it again — matches the "only new password + confirm" flow requested.
                var callbackUrl = Url.Page(
                    "/Account/ResetPassword",
                    pageHandler: null,
                    values: new { area = "Identity", code, email = Input.Email },
                    protocol: Request.Scheme);

                // Sending can fail (SMTP credentials revoked, mailbox rejected, network down).
                // Never let that surface as an unhandled exception page: log it and tell the
                // user plainly that the mail could not be sent.
                try
                {
                    await _emailSender.SendEmailAsync(
                        Input.Email,
                        "Reset Password",
                        $"Please reset your password by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send password reset email to {Email}", Input.Email);
                    ModelState.AddModelError(string.Empty,
                        "Sorry, we could not send the reset email right now. Please try again in a few minutes or contact the school administrator.");
                    return Page();
                }

                return RedirectToPage("./ForgotPasswordConfirmation");
            }

            return Page();
        }
    }
}