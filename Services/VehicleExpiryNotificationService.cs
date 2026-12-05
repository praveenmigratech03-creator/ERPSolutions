using ERPSolutions.DAL;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Data;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ERPSolutions.Services
{
    /// <summary>
    /// Scans every school's vehicle documents on a schedule and emails the
    /// school users when a document will expire within the next 30 days.
    ///
    /// Deduplication: the VehicleDocument_Crud 'GetExpiring' mode only returns
    /// documents whose Notified flag is 0. After the email is sent the document
    /// is flagged via 'MarkNotified', so each document is emailed once. If the
    /// document is later replaced/renewed with a new expiry date, the Update
    /// mode resets the flag so a fresh reminder can be sent.
    ///
    /// Already-expired documents are intentionally NOT emailed - they are shown
    /// separately in the UI (vehicle page + topbar notifications).
    /// </summary>
    public class VehicleExpiryNotificationService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<VehicleExpiryNotificationService> _logger;
        private readonly IConfiguration _configuration;
        private readonly TimeSpan _interval = TimeSpan.FromHours(12);
        private bool _running = false;

        public VehicleExpiryNotificationService(
            IServiceScopeFactory scopeFactory,
            ILogger<VehicleExpiryNotificationService> logger,
            IConfiguration configuration)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _configuration = configuration;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Small initial delay so the host finishes starting up.
            try
            {
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessExpiringDocuments(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Vehicle expiry notification pass failed.");
                }

                try
                {
                    await Task.Delay(_interval, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }

        private async Task ProcessExpiringDocuments(CancellationToken cancellationToken)
        {
            if (_running)
                return; // never overlap runs
            _running = true;
            try
            {
                TransportDAL td = new TransportDAL();

                using (var scope = _scopeFactory.CreateScope())
                {
                    var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();

                    foreach (int schoolId in td.GetAllSchoolIds())
                    {
                        cancellationToken.ThrowIfCancellationRequested();

                        // Only remind about documents belonging to the school's
                        // current session - old-session documents must not keep
                        // triggering expiry emails.
                        int currentSessionId = td.GetSchoolCurrentSessionId(schoolId);
                        DataTable expiring = currentSessionId > 0
                            ? td.GetExpiringVehicleDocuments(schoolId, currentSessionId)
                            : td.GetExpiringVehicleDocuments(schoolId);
                        if (expiring.Rows.Count == 0)
                            continue;

                        var recipients = td.GetSchoolUserEmails(schoolId);
                        if (recipients == null || recipients.Count == 0)
                            continue; // no users linked to this school - leave Notified = 0

                        var builder = new StringBuilder();
                        builder.Append("<p>Dear Team,</p>");
                        builder.Append("<p>The following vehicle documents will expire within the next 30 days. Please renew them before the expiry date:</p>");
                        builder.Append("<table border='1' cellpadding='6' cellspacing='0' style='border-collapse:collapse;'>");
                        builder.Append("<tr style='background:#f2f2f2;'><th>Vehicle</th><th>Document</th><th>Expiry Date</th><th>Days Left</th></tr>");

                        foreach (DataRow row in expiring.Rows)
                        {
                            string vehicleName = Convert.ToString(row["BusName"]);
                            string docType = Convert.ToString(row["DocumentType"]);
                            string docName = Convert.ToString(row["DocumentName"]);
                            DateTime expiry = Convert.ToDateTime(row["ExpiryDate"]);
                            int days = Convert.ToInt32(row["DaysToExpiry"]);

                            builder.Append("<tr>");
                            builder.Append($"<td>{vehicleName}</td>");
                            builder.Append($"<td>{docType}{(string.IsNullOrWhiteSpace(docName) ? "" : " - " + docName)}</td>");
                            builder.Append($"<td>{expiry:dd MMM yyyy}</td>");
                            builder.Append($"<td>{days}</td>");
                            builder.Append("</tr>");
                        }

                        builder.Append("</table>");
                        string baseUrl = (_configuration["AppBaseUrl"] ?? "").TrimEnd('/');
                        if (string.IsNullOrWhiteSpace(baseUrl))
                            baseUrl = "https://localhost:5001";
                        builder.Append($"<p>You can review and renew the documents from the <a href='{baseUrl}/Transport/Vehicle'>Vehicle Master</a> page.</p>");
                        builder.Append("<p>Regards,<br/>ERP Solutions</p>");

                        string subject = "Vehicle Document Expiry Reminder";
                        bool sentAny = false;
                        foreach (string email in recipients)
                        {
                            try
                            {
                                await emailSender.SendEmailAsync(email, subject, builder.ToString());
                                sentAny = true;
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "Failed to send expiry email to {Email}", email);
                            }
                        }

                        // Mark the documents as notified once at least one email
                        // went through, so we do not re-notify on every run.
                        if (sentAny)
                        {
                            foreach (DataRow row in expiring.Rows)
                            {
                                td.MarkVehicleDocumentNotified(Convert.ToInt32(row["VehicleDocumentId"]));
                            }
                            _logger.LogInformation("Sent {Count} vehicle expiry reminders for school {SchoolId}.", expiring.Rows.Count, schoolId);
                        }
                    }
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Vehicle expiry notification pass failed.");
            }
            finally
            {
                _running = false;
            }
        }
    }
}
