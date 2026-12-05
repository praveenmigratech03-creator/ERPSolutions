using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ERPSolutions.Services
{
    /// <summary>
    /// Emails the school admins whenever a workflow needs their approval
    /// (delete request, RTE admission, student deactivation, ...) and when a
    /// decision has been taken.
    /// </summary>
    public interface IAdminNotificationService
    {
        Task SendApprovalRequestAsync(int schoolId, string workflow, string summary, string requestedBy);
        Task SendApprovalDecisionAsync(int schoolId, string workflow, bool approved, string summary, string decidedBy);
    }

    public class AdminNotificationService : IAdminNotificationService
    {
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AdminNotificationService> _logger;

        public AdminNotificationService(IEmailSender emailSender, IConfiguration configuration,
            ILogger<AdminNotificationService> logger)
        {
            _emailSender = emailSender;
            _configuration = configuration;
            _logger = logger;
        }

        public Task SendApprovalRequestAsync(int schoolId, string workflow, string summary, string requestedBy)
        {
            string subject = "[Approval Required] " + workflow;
            string body = BuildBody(schoolId, workflow, summary, requestedBy, null);
            return NotifyAdminsAsync(schoolId, subject, body);
        }

        public Task SendApprovalDecisionAsync(int schoolId, string workflow, bool approved, string summary, string decidedBy)
        {
            string subject = "[Approval " + (approved ? "Granted" : "Rejected") + "] " + workflow;
            string body = BuildBody(schoolId, workflow, summary, null, (approved, decidedBy));
            return NotifyAdminsAsync(schoolId, subject, body);
        }

        private string BuildBody(int schoolId, string workflow, string summary, string requestedBy,
            (bool approved, string decidedBy)? decision)
        {
            string schoolName = GetSchoolName(schoolId);
            var sb = new StringBuilder();
            sb.Append("<div style=\"font-family:Arial,Helvetica,sans-serif;font-size:14px;color:#333;max-width:600px;\">");
            sb.Append("<h2 style=\"color:#1a73e8;margin:0 0 4px 0;\">").Append(Esc(schoolName)).Append("</h2>");
            sb.Append("<p style=\"margin:0 0 16px 0;color:#777;\">").Append(Esc(workflow)).Append(" &ndash; ")
              .Append(DateTime.Now.ToString("dd-MMM-yyyy HH:mm")).Append("</p>");
            sb.Append("<table cellpadding=\"6\" style=\"border-collapse:collapse;font-size:14px;\">");
            sb.Append("<tr><td style=\"color:#777;vertical-align:top;\">Workflow</td><td><strong>")
              .Append(Esc(workflow)).Append("</strong></td></tr>");
            sb.Append("<tr><td style=\"color:#777;vertical-align:top;\">Details</td><td>")
              .Append(summary ?? "").Append("</td></tr>");
            if (!string.IsNullOrWhiteSpace(requestedBy))
                sb.Append("<tr><td style=\"color:#777;\">Requested by</td><td>").Append(Esc(requestedBy)).Append("</td></tr>");
            if (decision.HasValue)
            {
                sb.Append("<tr><td style=\"color:#777;\">Decision</td><td><strong style=\"color:")
                  .Append(decision.Value.approved ? "#188038" : "#d93025").Append(";\">")
                  .Append(decision.Value.approved ? "Approved" : "Rejected").Append("</strong></td></tr>");
                if (!string.IsNullOrWhiteSpace(decision.Value.decidedBy))
                    sb.Append("<tr><td style=\"color:#777;\">Decided by</td><td>")
                      .Append(Esc(decision.Value.decidedBy)).Append("</td></tr>");
            }
            sb.Append("</table>");
            sb.Append("<p style=\"margin-top:16px;\">")
              .Append(decision.HasValue ? "This is a confirmation of the decision taken in the ERP." : "Please open the ERP to review and confirm this request.")
              .Append("</p>");
            sb.Append("<p style=\"margin-top:24px;\">Regards,<br/><strong>").Append(Esc(schoolName)).Append("</strong><br/>");
            sb.Append("<span style=\"color:#999;font-size:12px;\">(Automated message from the school ERP system)</span></p>");
            sb.Append("</div>");
            return sb.ToString();
        }

        private async Task NotifyAdminsAsync(int schoolId, string subject, string body)
        {
            var recipients = GetAdminEmails(schoolId);
            if (recipients.Count == 0)
            {
                _logger.LogWarning("No admin email found for school {SchoolId}; '{Subject}' was not sent.", schoolId, subject);
                return;
            }

            foreach (string email in recipients)
            {
                try
                {
                    await _emailSender.SendEmailAsync(email, subject, body);
                }
                catch (Exception ex)
                {
                    // A mail failure must never break the approval workflow itself.
                    _logger.LogWarning(ex, "Could not send '{Subject}' to admin {Email}.", subject, email);
                }
            }
        }

        /// <summary>
        /// Admin/Super Admin/Principal accounts, plus an optional extra address
        /// from AdminSettings:NotificationEmail (semicolon or comma separated).
        /// </summary>
        private List<string> GetAdminEmails(int schoolId)
        {
            var emails = new List<string>();

            try
            {
                string connStr = _configuration.GetSection("ConnectionStrings")["DefaultConnection"];
                using (var con = new SqlConnection(connStr))
                {
                    con.Open();
                    using (var cmd = new SqlCommand(@"
                        SELECT DISTINCT LTRIM(RTRIM(u.Email)) AS Email
                        FROM dbo.AspNetUsers u
                        INNER JOIN dbo.AspNetUserRoles ur ON ur.UserId = u.Id
                        INNER JOIN dbo.AspNetRoles r ON r.Id = ur.RoleId
                        WHERE r.Name IN ('Admin', 'Super Admin', 'SuperAdmin', 'Principal')
                          AND ISNULL(u.IsDeleted, 0) = 0
                          AND NULLIF(LTRIM(RTRIM(ISNULL(u.Email, ''))), '') IS NOT NULL
                          AND (NOT EXISTS (SELECT 1 FROM dbo.UserSetups s WHERE s.UserId = u.Id)
                               OR EXISTS (SELECT 1 FROM dbo.UserSetups s
                                          WHERE s.UserId = u.Id AND s.SchoolId = @SchoolId AND ISNULL(s.isActive, 1) = 1))", con))
                    {
                        cmd.Parameters.AddWithValue("@SchoolId", schoolId);
                        using (var dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                string email = Convert.ToString(dr["Email"]);
                                if (!string.IsNullOrWhiteSpace(email)
                                    && !emails.Contains(email, StringComparer.OrdinalIgnoreCase))
                                    emails.Add(email);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not load admin email ids for school {SchoolId}.", schoolId);
            }

            string configured = _configuration.GetSection("AdminSettings")["NotificationEmail"];
            if (!string.IsNullOrWhiteSpace(configured))
            {
                foreach (string email in configured.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    string clean = email.Trim();
                    if (clean.Length > 0 && !emails.Contains(clean, StringComparer.OrdinalIgnoreCase))
                        emails.Add(clean);
                }
            }

            return emails;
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

        private static string Esc(string text)
        {
            return string.IsNullOrEmpty(text) ? "" : System.Net.WebUtility.HtmlEncode(text);
        }
    }
}
