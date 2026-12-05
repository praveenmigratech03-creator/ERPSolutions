using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ERPSolutions.Services
{
    /// <summary>
    /// Creates the parent portal login when a new admission is saved and emails
    /// the auto-generated password to the father's email id (or the mother's
    /// when the father has no email id). The login username is that email id.
    /// </summary>
    public class ParentAccountService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ParentAccountService> _logger;

        public ParentAccountService(UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager, IEmailSender emailSender,
            IConfiguration configuration, ILogger<ParentAccountService> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _emailSender = emailSender;
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// Creates the parent account if it does not exist yet and mails the
        /// password. Returns null on success, otherwise a human readable reason.
        /// Never throws: a mail/login problem must not undo a saved admission.
        /// </summary>
        public async Task<string> CreateAndNotifyAsync(int schoolId, string fatherName, string fatherEmail,
            string motherName, string motherEmail, string studentName, string admissionNumber)
        {
            string email = FirstValid(fatherEmail, motherEmail);
            if (string.IsNullOrEmpty(email))
                return "No father/mother email id is available for this admission.";

            if (!IsEmail(email))
                return "The parent email id '" + email + "' is not valid.";

            try
            {
                var existing = await _userManager.FindByEmailAsync(email);
                if (existing == null)
                {
                    string password = GeneratePassword();
                    var user = new IdentityUser
                    {
                        UserName = email,
                        Email = email,
                        EmailConfirmed = true
                    };

                    var result = await _userManager.CreateAsync(user, password);
                    if (!result.Succeeded)
                    {
                        string errors = string.Join(" ", result.Errors.Select(e => e.Description));
                        _logger.LogWarning("Could not create parent login for {Email}: {Errors}", email, errors);
                        return "The parent login could not be created: " + errors;
                    }

                    await EnsureStudentRoleAsync(user);
                    EnsureSchoolLink(user.Id, schoolId);

                    await SendCredentialsEmailAsync(schoolId, email, fatherName, motherName, studentName,
                        admissionNumber, password);

                    return null;
                }

                // The account already exists (e.g. a sibling was admitted earlier).
                // Do not reset or resend a password for it.
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Parent account creation failed for admission {AdmissionNumber} ({Email}).",
                    admissionNumber, email);
                return "The parent account could not be prepared. Please check the email settings.";
            }
        }

        private async Task EnsureStudentRoleAsync(IdentityUser user)
        {
            // "Student" is the portal role used by the login screen for parents/students.
            if (!await _roleManager.RoleExistsAsync("Student"))
                await _roleManager.CreateAsync(new IdentityRole("Student"));

            if (!await _userManager.IsInRoleAsync(user, "Student"))
                await _userManager.AddToRoleAsync(user, "Student");
        }

        private void EnsureSchoolLink(string userId, int schoolId)
        {
            try
            {
                string connStr = _configuration.GetSection("ConnectionStrings")["DefaultConnection"];
                using (var con = new SqlConnection(connStr))
                {
                    using (var cmd = new SqlCommand(@"
                        IF NOT EXISTS (SELECT 1 FROM dbo.UserSetups WHERE UserId = @UserId AND SchoolId = @SchoolId)
                            INSERT INTO dbo.UserSetups (SchoolId, UserId, isActive) VALUES (@SchoolId, @UserId, 1)", con))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        cmd.Parameters.AddWithValue("@SchoolId", schoolId);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not link parent user {UserId} to school {SchoolId}.", userId, schoolId);
            }
        }

        private async Task SendCredentialsEmailAsync(int schoolId, string email, string fatherName,
            string motherName, string studentName, string admissionNumber, string password)
        {
            string schoolName = GetSchoolName(schoolId);
            string appBaseUrl = (_configuration["AppBaseUrl"] ?? "").TrimEnd('/');
            string loginUrl = string.IsNullOrEmpty(appBaseUrl)
                ? "/Identity/Account/Login"
                : appBaseUrl + "/Identity/Account/Login";

            string greeting = !string.IsNullOrWhiteSpace(fatherName) ? fatherName
                           : (!string.IsNullOrWhiteSpace(motherName) ? motherName : "Parent");

            var sb = new StringBuilder();
            sb.Append("<div style=\"font-family:Arial,Helvetica,sans-serif;font-size:14px;color:#333;max-width:600px;\">");
            sb.Append("<h2 style=\"color:#1a73e8;margin:0 0 4px 0;\">").Append(Esc(schoolName)).Append("</h2>");
            sb.Append("<p style=\"margin:0 0 16px 0;color:#777;\">Parent Portal Login Details</p>");
            sb.Append("<p>Dear ").Append(Esc(greeting)).Append(",</p>");
            sb.Append("<p>Admission has been confirmed").Append(string.IsNullOrWhiteSpace(studentName) ? "" : " for <strong>" + Esc(studentName) + "</strong>")
              .Append(string.IsNullOrWhiteSpace(admissionNumber) ? "" : " (Admission No. <strong>" + Esc(admissionNumber) + "</strong>)")
              .Append(". Your parent portal account has been created with the details below.</p>");
            sb.Append("<table cellpadding=\"8\" style=\"border-collapse:collapse;font-size:14px;background:#f8f9fc;border-radius:8px;\">");
            sb.Append("<tr><td style=\"color:#777;\">Username (Email)</td><td><strong>").Append(Esc(email)).Append("</strong></td></tr>");
            sb.Append("<tr><td style=\"color:#777;\">Temporary Password</td><td><strong style=\"font-size:16px;color:#d93025;\">")
              .Append(Esc(password)).Append("</strong></td></tr>");
            sb.Append("</table>");
            sb.Append("<p style=\"margin-top:16px;\">Please sign in at <a href=\"").Append(Esc(loginUrl))
              .Append("\">").Append(Esc(loginUrl)).Append("</a> using the <strong>Student</strong> login option, ")
              .Append("then open <strong>Edit Profile &rarr; Password</strong> to change this temporary password.</p>");
            sb.Append("<p style=\"color:#999;font-size:12px;\">For your security, please do not share this password with anyone.</p>");
            sb.Append("<p style=\"margin-top:24px;\">Regards,<br/><strong>").Append(Esc(schoolName)).Append("</strong></p>");
            sb.Append("</div>");

            await _emailSender.SendEmailAsync(email, "Parent Portal Login - " + schoolName, sb.ToString());
        }

        private string GetSchoolName(int schoolId)
        {
            try
            {
                string connStr = _configuration.GetSection("ConnectionStrings")["DefaultConnection"];
                using (var con = new SqlConnection(connStr))
                {
                    using (var cmd = new SqlCommand("SELECT TOP 1 SchoolName FROM SchoolMasterData WHERE schoolid = @id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", schoolId);
                        con.Open();
                        object value = cmd.ExecuteScalar();
                        return value == null || value == DBNull.Value ? "School" : value.ToString();
                    }
                }
            }
            catch
            {
                return "School";
            }
        }

        private static string FirstValid(params string[] values)
        {
            foreach (string value in values)
            {
                if (!string.IsNullOrWhiteSpace(value))
                    return value.Trim();
            }
            return "";
        }

        private static bool IsEmail(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Contains(" ")) return false;
            try
            {
                var addr = new System.Net.Mail.MailAddress(value);
                return string.Equals(addr.Address, value, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 10 characters that satisfy the Identity policy (lowercase letter,
        /// digit and a special character, minimum length 8).
        /// </summary>
        private static string GeneratePassword()
        {
            const string lower = "abcdefghijkmnopqrstuvwxyz";
            const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
            const string digits = "23456789";
            const string special = "@#$%&*!";
            const string all = lower + upper + digits;

            var random = new Random();
            var chars = new List<char>
            {
                lower[random.Next(lower.Length)],
                digits[random.Next(digits.Length)],
                special[random.Next(special.Length)]
            };

            while (chars.Count < 10)
                chars.Add(all[random.Next(all.Length)]);

            return new string(chars.OrderBy(_ => random.Next()).ToArray());
        }

        private static string Esc(string text)
        {
            return string.IsNullOrEmpty(text) ? "" : System.Net.WebUtility.HtmlEncode(text);
        }
    }
}
