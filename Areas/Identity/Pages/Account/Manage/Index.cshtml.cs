using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ERPSolutions.Areas.Identity.Pages.Account.Manage
{
    public partial class IndexModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly IWebHostEnvironment _env;

        public IndexModel(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            IWebHostEnvironment env)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _env = env;
        }

        public string Username { get; set; }
        public string DisplayName { get; set; }
        public string ProfilePhotoUrl { get; set; }

        [TempData]
        public string StatusMessage { get; set; }

        [BindProperty]
        public InputModel Input { get; set; }

        [BindProperty]
        public IFormFile PhotoFile { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "Username is required")]
            [Display(Name = "Username")]
            [StringLength(50, MinimumLength = 2, ErrorMessage = "Username must be between 2 and 50 characters")]
            [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Username can only contain letters and spaces. No email or special characters allowed.")]
            public string UserName { get; set; }

            [Phone]
            [Display(Name = "Phone number")]
            public string PhoneNumber { get; set; }
        }

        private async Task LoadAsync(IdentityUser user)
        {
            var email = await _userManager.GetUserNameAsync(user);
            var phoneNumber = await _userManager.GetPhoneNumberAsync(user);

            Username = email;

            // Get display name from claims
            var nameClaim = ((ClaimsPrincipal)User).FindFirst("DisplayName");
            DisplayName = nameClaim?.Value ?? email.Split('@')[0];

            var photoClaim = ((ClaimsPrincipal)User).FindFirst("ProfilePhoto");
            ProfilePhotoUrl = photoClaim?.Value ?? "";

            Input = new InputModel
            {
                UserName = DisplayName,
                PhoneNumber = phoneNumber
            };
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            await LoadAsync(user);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            if (!ModelState.IsValid)
            {
                await LoadAsync(user);
                return Page();
            }

            // Save display name as claim (not Identity username)
            var oldNameClaim = ((ClaimsPrincipal)User).FindFirst("DisplayName");
            if (oldNameClaim != null)
                await _userManager.RemoveClaimAsync(user, oldNameClaim);

            await _userManager.AddClaimAsync(user, new Claim("DisplayName", Input.UserName));

            // Update phone number if changed
            var phoneNumber = await _userManager.GetPhoneNumberAsync(user);
            if (Input.PhoneNumber != phoneNumber)
            {
                var setPhoneResult = await _userManager.SetPhoneNumberAsync(user, Input.PhoneNumber);
                if (!setPhoneResult.Succeeded)
                {
                    StatusMessage = "Error: Unexpected error when trying to set phone number.";
                    return RedirectToPage();
                }
            }

            // Handle profile photo upload
            if (PhotoFile != null && PhotoFile.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                var ext = Path.GetExtension(PhotoFile.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(ext))
                {
                    StatusMessage = "Error: Only JPG, JPEG, and PNG files are allowed.";
                    return RedirectToPage();
                }

                if (PhotoFile.Length > 3 * 1024 * 1024)
                {
                    StatusMessage = "Error: File size cannot exceed 3MB.";
                    return RedirectToPage();
                }

                var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "profile-photos");
                if (!Directory.Exists(uploadsDir))
                    Directory.CreateDirectory(uploadsDir);

                var fileName = $"profile_{user.Id}_{DateTime.Now:yyyyMMddHHmmss}{ext}";
                var filePath = Path.Combine(uploadsDir, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await PhotoFile.CopyToAsync(stream);
                }

                var photoUrl = $"/uploads/profile-photos/{fileName}";

                var oldPhotoClaim = ((ClaimsPrincipal)User).FindFirst("ProfilePhoto");
                if (oldPhotoClaim != null)
                    await _userManager.RemoveClaimAsync(user, oldPhotoClaim);

                await _userManager.AddClaimAsync(user, new Claim("ProfilePhoto", photoUrl));
            }

            await _signInManager.RefreshSignInAsync(user);
            StatusMessage = "Your profile has been updated";
            return RedirectToPage();
        }
    }
}
