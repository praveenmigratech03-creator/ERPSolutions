using ERPSolutions.DAL;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ERPSolutions.Services
{
    /// <summary>
    /// Sends the monthly "Fee Due Reminder" emails on the day configured in
    /// FeeDueReminderSetting (default: the 15th of every month) to the parents
    /// of students with pending fees.
    ///
    /// The job checks once every hour; on the configured day it runs exactly
    /// once (LastRunDate guard), so restarts during the day do not resend.
    /// If the app is not running on the configured day, the reminder goes out
    /// on the first day the app is running afterwards.
    ///
    /// Enable/disable + day-of-month are managed on
    /// Common Masters > Fee Due Reminder (FeeDueReminderSetting table).
    /// </summary>
    public class FeeDueReminderJob : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<FeeDueReminderJob> _logger;
        private readonly TimeSpan _interval = TimeSpan.FromHours(1);
        private bool _running = false;

        public FeeDueReminderJob(
            IServiceScopeFactory scopeFactory,
            ILogger<FeeDueReminderJob> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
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
                    await RunIfDue(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Fee due reminder pass failed.");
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

        private async Task RunIfDue(CancellationToken cancellationToken)
        {
            if (_running)
                return; // never overlap runs
            _running = true;
            try
            {
                var dal = new FeeReminderDAL();
                var setting = dal.GetSetting();

                if (!setting.IsEnabled)
                    return;

                DateTime today = DateTime.Today;
                if (setting.DayOfMonth < 1 || setting.DayOfMonth > 28)
                    return;

                var target = new DateTime(today.Year, today.Month, setting.DayOfMonth);
                if (today < target)
                    return; // not the reminder day yet
                if (setting.LastRunDate.HasValue && setting.LastRunDate.Value.Date >= target)
                    return; // already sent this month

                _logger.LogInformation("Fee due reminder: sending monthly emails (day {Day}).", setting.DayOfMonth);

                using (var scope = _scopeFactory.CreateScope())
                {
                    var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();
                    string summary = await Task.Run(() => dal.SendDueFeeReminderEmails(emailSender, force: false), cancellationToken);
                    _logger.LogInformation("Fee due reminder done. {Summary}", summary);
                }
            }
            finally
            {
                _running = false;
            }
        }
    }
}
