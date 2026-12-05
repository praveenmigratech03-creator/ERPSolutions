/* ============================================================================
   OFFLINE FEATURE - TEMPORARILY DISABLED

   The whole offline status controller is commented out until the offline mode
   is enabled again. To re-enable: uncomment this file, the offline service
   registrations in Startup.cs, and the OfflineSync.js include in _Layout.cshtml.
   ============================================================================
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ERPSolutions.Services;
using ERPSolutions.Models;
using System.Net.NetworkInformation;

namespace ERPSolutions.Controllers
{
    /// <summary>
    /// Controller to display offline sync status and allow manual sync triggers.
    /// </summary>
    public class OfflineStatusController : Controller
    {
        private readonly OfflineDataHandler _offlineHandler;
        private readonly OfflineSyncService _syncService;
        private readonly ILogger<OfflineStatusController> _logger;

        public OfflineStatusController(
            OfflineDataHandler offlineHandler,
            OfflineSyncService syncService,
            ILogger<OfflineStatusController> logger)
        {
            _offlineHandler = offlineHandler;
            _syncService = syncService;
            _logger = logger;
        }

        /// <summary>
        /// Shows the offline sync queue page.
        /// </summary>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Returns JSON with current connectivity status and pending record count.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetStatus()
        {
            bool isConnected = CheckInternetConnectivity();
            int pendingCount = await _offlineHandler.GetPendingCountAsync();

            return Json(new
            {
                isConnected,
                isOfflineMode = !isConnected,
                pendingCount,
                status = isConnected ? "Online" : "Offline"
            });
        }

        /// <summary>
        /// Returns list of pending offline records.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetPendingRecords()
        {
            var records = await _offlineHandler.GetPendingRecordsAsync();
            return Json(records);
        }

        /// <summary>
        /// Manually triggers sync of pending records.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SyncNow()
        {
            if (!CheckInternetConnectivity())
            {
                return Json(new { success = false, message = "No internet connection. Cannot sync." });
            }

            try
            {
                await _syncService.ForceSyncAsync();
                int remaining = await _offlineHandler.GetPendingCountAsync();

                return Json(new
                {
                    success = true,
                    message = remaining == 0 
                        ? "All offline records synced successfully!" 
                        : $"{remaining} records still pending sync.",
                    remainingCount = remaining
                });
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Manual sync failed");
                return Json(new { success = false, message = "Sync failed: " + ex.Message });
            }
        }

        /// <summary>
        /// Checks internet connectivity (can be polled from UI).
        /// </summary>
        [HttpGet]
        public IActionResult CheckConnection()
        {
            bool isConnected = CheckInternetConnectivity();
            return Json(new { isConnected, status = isConnected ? "Online" : "Offline" });
        }

        private bool CheckInternetConnectivity()
        {
            try
            {
                using var ping = new Ping();
                var reply = ping.SendPingAsync("8.8.8.8", 2000).Result;
                return reply.Status == System.Net.NetworkInformation.IPStatus.Success;
            }
            catch
            {
                return false;
            }
        }
    }
}

*/
