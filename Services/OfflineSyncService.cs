// using System;
// using System.Collections.Generic;
// using System.Threading;
// using System.Threading.Tasks;
// using System.Linq;
// using System.Net.NetworkInformation;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.DependencyInjection;
// using Microsoft.Extensions.Hosting;
// using Microsoft.Extensions.Logging;
// using ERPSolutions.Data;
// using ERPSolutions.Models;

// namespace ERPSolutions.Services
// {
//     /// <summary>
//     /// Service that monitors internet connectivity and automatically syncs
//     /// offline-pending records to the server when connection is restored.
//     /// </summary>
//     public class OfflineSyncService : BackgroundService
//     {
//         private readonly IServiceProvider _serviceProvider;
//         private readonly ILogger<OfflineSyncService> _logger;
//         private readonly TimeSpan _checkInterval = TimeSpan.FromSeconds(30);
//         private bool _wasConnectedLastCheck = true;

//         public OfflineSyncService(IServiceProvider serviceProvider, ILogger<OfflineSyncService> logger)
//         {
//             _serviceProvider = serviceProvider;
//             _logger = logger;
//         }

//         protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//         {
//             _logger.LogInformation("OfflineSyncService started. Checking connectivity every {Interval} seconds.", _checkInterval.TotalSeconds);

//             while (!stoppingToken.IsCancellationRequested)
//             {
//                 try
//                 {
//                     bool isConnected = CheckInternetConnectivity();

//                     if (isConnected && !_wasConnectedLastCheck)
//                     {
//                         _logger.LogInformation("Internet connection restored. Triggering sync of pending offline records.");
//                         await SyncPendingRecordsAsync(stoppingToken);
//                     }
//                     else if (!isConnected)
//                     {
//                         _logger.LogDebug("Internet connection lost. Offline mode enabled.");
//                     }

//                     _wasConnectedLastCheck = isConnected;

//                     // NOTE: Task.Delay must be inside this try block so that a
//                     // cancellation during shutdown is caught below instead of
//                     // crashing the whole host.
//                     await Task.Delay(_checkInterval, stoppingToken);
//                 }
//                 catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
//                 {
//                     // Expected during application shutdown - exit quietly.
//                     _logger.LogInformation("OfflineSyncService is stopping (shutdown requested).");
//                     break;
//                 }
//                 catch (Exception ex)
//                 {
//                     // Any other unexpected error should be logged, not allowed
//                     // to bubble up and take down the host.
//                     _logger.LogError(ex, "Error in OfflineSyncService connectivity check");

//                     // Small delay to avoid a tight error loop, but still respect cancellation.
//                     try
//                     {
//                         await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
//                     }
//                     catch (OperationCanceledException)
//                     {
//                         break;
//                     }
//                 }
//             }

//             _logger.LogInformation("OfflineSyncService has stopped.");
//         }

//         /// <summary>
//         /// Checks if the device has internet connectivity.
//         /// </summary>
//         public bool CheckInternetConnectivity()
//         {
//             try
//             {
//                 // Check if any network interface is up and has internet gateway
//                 var networks = NetworkInterface.GetAllNetworkInterfaces()
//                     .Where(n => n.OperationalStatus == OperationalStatus.Up
//                         && n.NetworkInterfaceType != NetworkInterfaceType.Loopback);

//                 if (!networks.Any())
//                     return false;

//                 // Try to ping a reliable endpoint (Google DNS)
//                 using (var ping = new Ping())
//                 {
//                     var reply = ping.Send("8.8.8.8", 3000);
//                     return reply.Status == IPStatus.Success;
//                 }
//             }
//             catch
//             {
//                 return false;
//             }
//         }

//         /// <summary>
//         /// Syncs all pending offline records to the server.
//         /// Records are processed in order of creation (oldest first).
//         /// </summary>
//         public async Task SyncPendingRecordsAsync(CancellationToken cancellationToken = default)
//         {
//             using var scope = _serviceProvider.CreateScope();
//             var context = scope.ServiceProvider.GetRequiredService<OfflineDbContext>();

//             var pendingRecords = await context.OfflineRecords
//                 .Where(r => r.SyncStatus == "Pending" || r.SyncStatus == "Failed")
//                 .OrderBy(r => r.SavedAt)
//                 .ToListAsync(cancellationToken);

//             if (!pendingRecords.Any())
//             {
//                 _logger.LogDebug("No pending offline records to sync.");
//                 return;
//             }

//             _logger.LogInformation("Found {Count} pending offline records to sync.", pendingRecords.Count);

//             foreach (var record in pendingRecords)
//             {
//                 if (cancellationToken.IsCancellationRequested)
//                 {
//                     _logger.LogInformation("Sync loop stopping early due to cancellation.");
//                     break;
//                 }

//                 try
//                 {
//                     record.SyncStatus = "Syncing";
//                     record.SyncAttempts += 1;
//                     record.LastSyncAttempt = DateTime.Now;
//                     await context.SaveChangesAsync(cancellationToken);

//                     // Attempt to submit to server
//                     bool success = await SubmitRecordToServerAsync(record);

//                     if (success)
//                     {
//                         record.SyncStatus = "Synced";
//                         record.IsSynced = true;
//                         record.LastError = string.Empty;
//                         _logger.LogInformation("Successfully synced offline record {Id} (DataType: {DataType})", record.Id, record.DataType);
//                     }
//                     else
//                     {
//                         record.SyncStatus = "Failed";
//                         record.LastError = "Failed to submit to server";
//                         _logger.LogWarning("Failed to sync offline record {Id} (DataType: {DataType})", record.Id, record.DataType);
//                     }
//                 }
//                 catch (Exception ex)
//                 {
//                     record.SyncStatus = "Failed";
//                     record.LastError = ex.Message;
//                     _logger.LogError(ex, "Error syncing offline record {Id}", record.Id);
//                 }

//                 await context.SaveChangesAsync(cancellationToken);
//             }

//             var syncedCount = pendingRecords.Count(r => r.SyncStatus == "Synced");
//             _logger.LogInformation("Sync completed: {SyncedCount}/{TotalCount} records synced successfully.", syncedCount, pendingRecords.Count);
//         }

//         /// <summary>
//         /// Submits a single offline record to the server via HTTP POST.
//         /// </summary>
//         private async Task<bool> SubmitRecordToServerAsync(OfflineDataModel record)
//         {
//             try
//             {
//                 using var httpClient = new System.Net.Http.HttpClient();
//                 httpClient.Timeout = TimeSpan.FromSeconds(30);

//                 // record.Endpoint is now stored as a full absolute URL
//                 // (scheme + host + path) at the time it was saved offline -
//                 // see OfflineSubmissionFilter. Using PostAsync with a relative
//                 // path here (the old behavior) throws InvalidOperationException
//                 // for every single record, which is why sync was always 0/N.
//                 using var requestMessage = new System.Net.Http.HttpRequestMessage(
//                     System.Net.Http.HttpMethod.Post, record.Endpoint);

//                 // Replay the original user's auth cookie so this internal POST
//                 // is treated as an authenticated request by [Authorize]-protected
//                 // controllers. Without this, the request would be rejected /
//                 // redirected to the login page and silently fail even with a
//                 // correct, absolute URL.
//                 if (!string.IsNullOrEmpty(record.AuthCookieHeader))
//                 {
//                     requestMessage.Headers.TryAddWithoutValidation("Cookie", record.AuthCookieHeader);
//                 }

//                 requestMessage.Content = new System.Net.Http.StringContent(
//                     record.Payload, System.Text.Encoding.UTF8, "application/json");

//                 var response = await httpClient.SendAsync(requestMessage);

//                 return response.IsSuccessStatusCode;
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "HTTP submission failed for record {Id}", record.Id);
//                 return false;
//             }
//         }

//         /// <summary>
//         /// Gets count of pending (unsynced) records.
//         /// </summary>
//         public async Task<int> GetPendingCountAsync()
//         {
//             using var scope = _serviceProvider.CreateScope();
//             var context = scope.ServiceProvider.GetRequiredService<OfflineDbContext>();
//             return await context.OfflineRecords.CountAsync(r => !r.IsSynced);
//         }

//         /// <summary>
//         /// Gets all pending records for display in UI.
//         /// </summary>
//         public async Task<List<OfflineDataModel>> GetPendingRecordsAsync()
//         {
//             using var scope = _serviceProvider.CreateScope();
//             var context = scope.ServiceProvider.GetRequiredService<OfflineDbContext>();
//             return await context.OfflineRecords
//                 .Where(r => !r.IsSynced)
//                 .OrderByDescending(r => r.SavedAt)
//                 .ToListAsync();
//         }

//         /// <summary>
//         /// Manually triggers a sync (can be called from UI button).
//         /// </summary>
//         public async Task ForceSyncAsync()
//         {
//             if (CheckInternetConnectivity())
//             {
//                 await SyncPendingRecordsAsync();
//             }
//         }
//     }
// }




using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using System.Net.NetworkInformation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ERPSolutions.Data;
using ERPSolutions.Models;
using Newtonsoft.Json.Linq;

namespace ERPSolutions.Services
{
    /// <summary>
    /// Service that monitors internet connectivity and automatically syncs
    /// offline-pending records to the server when connection is restored.
    /// </summary>
    public class OfflineSyncService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<OfflineSyncService> _logger;
        private readonly TimeSpan _checkInterval = TimeSpan.FromSeconds(30);
        private bool _wasConnectedLastCheck = true;

        // Serializes sync runs. SyncPendingRecordsAsync is reachable from two
        // entry points at once - the background connectivity watcher and the
        // manual "Sync Now" button (OfflineStatusController.SyncNow). Without
        // this lock both flows could pick the same "Pending" record
        // simultaneously and POST it to the server twice = duplicate rows in
        // SQL Server. With the lock, the second caller simply waits and then
        // finds no pending records left.
        private static readonly SemaphoreSlim _syncLock = new SemaphoreSlim(1, 1);

        public OfflineSyncService(IServiceProvider serviceProvider, ILogger<OfflineSyncService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("OfflineSyncService started. Checking connectivity every {Interval} seconds.", _checkInterval.TotalSeconds);

            // IMPORTANT: yield before doing any synchronous work. The initial
            // startup sync below touches SQLite (through EF, which runs
            // synchronously for SQLite) and can take a long time when there is
            // a backlog of pending records. Without this yield the whole first
            // pass executes inline on the host startup thread, so Kestrel does
            // not report "Now listening" until it finishes - the app looks
            // hung / "unable to run" for a minute or more.
            await Task.Yield();

            // Attempt initial sync on startup if there are pending records and we're online.
            // Guarded so that a failure here can never stop the connectivity watcher below.
            try
            {
                if (CheckInternetConnectivity())
                {
                    _logger.LogInformation("Online at startup - checking for pending offline records to sync.");
                    await SyncPendingRecordsAsync(stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Startup offline sync failed - continuing with the periodic connectivity watcher.");
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    bool isConnected = CheckInternetConnectivity();

                    if (isConnected && !_wasConnectedLastCheck)
                    {
                        _logger.LogInformation("Internet connection restored. Triggering sync of pending offline records.");
                        await SyncPendingRecordsAsync(stoppingToken);
                    }
                    else if (!isConnected)
                    {
                        _logger.LogDebug("Internet connection lost. Offline mode enabled.");
                    }

                    _wasConnectedLastCheck = isConnected;

                    // NOTE: Task.Delay must be inside this try block so that a
                    // cancellation during shutdown is caught below instead of
                    // crashing the whole host.
                    await Task.Delay(_checkInterval, stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    // Expected during application shutdown - exit quietly.
                    _logger.LogInformation("OfflineSyncService is stopping (shutdown requested).");
                    break;
                }
                catch (Exception ex)
                {
                    // Any other unexpected error should be logged, not allowed
                    // to bubble up and take down the host.
                    _logger.LogError(ex, "Error in OfflineSyncService connectivity check");

                    // Small delay to avoid a tight error loop, but still respect cancellation.
                    try
                    {
                        await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                }
            }

            _logger.LogInformation("OfflineSyncService has stopped.");
        }

        private static readonly System.Net.Http.HttpClient _connectivityClient = new System.Net.Http.HttpClient
        {
            Timeout = TimeSpan.FromSeconds(3)
        };

        /// <summary>
        /// Checks if the device has internet connectivity.
        /// </summary>
        public bool CheckInternetConnectivity()
        {
            // NOTE: previously used ICMP ping to 8.8.8.8, which many networks/
            // firewalls block even when internet access works fine over HTTP -
            // causing this to always report "offline" incorrectly. A lightweight
            // HTTPS request is a much more reliable signal (port 443 is almost
            // never blocked).
            try
            {
                using var response = _connectivityClient
                    .GetAsync("https://www.google.com/generate_204")
                    .GetAwaiter().GetResult();
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Syncs all pending offline records to the server.
        /// Records are processed in order of creation (oldest first).
        /// </summary>
        public async Task SyncPendingRecordsAsync(CancellationToken cancellationToken = default)
        {
            // One sync at a time (see _syncLock comment above).
            if (!await _syncLock.WaitAsync(0, cancellationToken))
            {
                _logger.LogDebug("Sync already in progress - skipping this trigger.");
                return;
            }
            try
            {
                await SyncPendingRecordsCoreAsync(cancellationToken);
            }
            finally
            {
                _syncLock.Release();
            }
        }

        private async Task SyncPendingRecordsCoreAsync(CancellationToken cancellationToken = default)
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<OfflineDbContext>();

            var pendingRecords = await context.OfflineRecords
                .Where(r => r.SyncStatus == "Pending" || r.SyncStatus == "Failed")
                .OrderBy(r => r.SavedAt)
                .ToListAsync(cancellationToken);

            if (!pendingRecords.Any())
            {
                _logger.LogDebug("No pending offline records to sync.");
                return;
            }

            _logger.LogInformation("Found {Count} pending offline records to sync.", pendingRecords.Count);

            int skippedNoEndpoint = 0;

            foreach (var record in pendingRecords)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    _logger.LogInformation("Sync loop stopping early due to cancellation.");
                    break;
                }

                // Records captured before Endpoint was persisted have an empty
                // value. HttpRequestMessage rejects those with
                // InvalidOperationException("An invalid request URI was
                // provided...") for every record, which flooded the log with
                // hundreds of stack traces on every startup. They can never
                // sync, so fail them once with a clear reason and move on.
                if (string.IsNullOrWhiteSpace(record.Endpoint) ||
                    !Uri.TryCreate(record.Endpoint, UriKind.Absolute, out _))
                {
                    skippedNoEndpoint++;
                    record.SyncStatus = "Failed";
                    record.LastError = "Missing or invalid endpoint - this record was saved before the endpoint was captured and cannot be replayed.";
                    continue;
                }

                try
                {
                    record.SyncStatus = "Syncing";
                    record.SyncAttempts += 1;
                    record.LastSyncAttempt = DateTime.Now;
                    await context.SaveChangesAsync(cancellationToken);

                    // Attempt to submit to server
                    bool success = await SubmitRecordToServerAsync(record);

                    if (success)
                    {
                        record.SyncStatus = "Synced";
                        record.IsSynced = true;
                        record.LastError = string.Empty;
                        _logger.LogInformation("Successfully synced offline record {Id} (DataType: {DataType})", record.Id, record.DataType);
                    }
                    else
                    {
                        record.SyncStatus = "Failed";
                        record.LastError = "Failed to submit to server";
                        _logger.LogWarning("Failed to sync offline record {Id} (DataType: {DataType})", record.Id, record.DataType);
                    }
                }
                catch (Exception ex)
                {
                    record.SyncStatus = "Failed";
                    record.LastError = ex.Message;
                    _logger.LogError(ex, "Error syncing offline record {Id}", record.Id);
                }

                await context.SaveChangesAsync(cancellationToken);
            }

            if (skippedNoEndpoint > 0)
            {
                _logger.LogWarning("Skipped {Count} offline record(s) with a missing/invalid endpoint.", skippedNoEndpoint);
                await context.SaveChangesAsync(cancellationToken);
            }

            var syncedCount = pendingRecords.Count(r => r.SyncStatus == "Synced");
            _logger.LogInformation("Sync completed: {SyncedCount}/{TotalCount} records synced successfully.", syncedCount, pendingRecords.Count);
        }

        // Reused across calls: creating a new HttpClient per request (the old
        // code did `using var httpClient = new HttpClient()` inside the loop)
        // is a well-known anti-pattern that can exhaust sockets under load.
        // AllowAutoRedirect = false is the actual fix for the 0/675 failure:
        // EnquiryController.Enquiry(...) (and most POST actions in this app)
        // always end with `return RedirectToAction(...)`, i.e. a 302 response,
        // on both success AND failure. HttpClient follows redirects
        // automatically by default, so every sync POST was also triggering a
        // second GET request using the same replayed auth cookie. That second
        // request either hung (slow/unreachable) or bounced between the page
        // and a login redirect, and the whole chain didn't resolve before the
        // 30-second HttpClient.Timeout fired - producing the
        // TaskCompletionSourceWithCancellation / RedirectHandler exception
        // seen in the logs for every record. We only care whether the
        // original POST was accepted; the page it redirects to afterward is
        // irrelevant to sync success, so we stop the client from chasing it.
        private static readonly System.Net.Http.HttpClient _syncHttpClient = new System.Net.Http.HttpClient(
            new System.Net.Http.HttpClientHandler { AllowAutoRedirect = false })
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        /// <summary>
        /// Submits a single offline record to the server via HTTP POST.
        /// </summary>
        private async Task<bool> SubmitRecordToServerAsync(OfflineDataModel record)
        {
            try
            {
                // record.Endpoint is stored as a full absolute URL
                // (scheme + host + path) at the time it was saved offline -
                // see OfflineSubmissionFilter. Using PostAsync with a relative
                // path here throws InvalidOperationException for every record.
                using var requestMessage = new System.Net.Http.HttpRequestMessage(
                    System.Net.Http.HttpMethod.Post, record.Endpoint);

                // Replay the original user's auth cookie so this internal POST
                // is treated as an authenticated request by [Authorize]-protected
                // controllers. Without this, the request would be rejected /
                // redirected to the login page and silently fail even with a
                // correct, absolute URL.
                if (!string.IsNullOrEmpty(record.AuthCookieHeader))
                {
                    requestMessage.Headers.TryAddWithoutValidation("Cookie", record.AuthCookieHeader);
                }

                // record.Payload was captured as JSON (e.g. from the form's
                // serialized data at the time it was saved offline). The target
                // controller actions (e.g. EnquiryController.Enquiry(Enquiry obj))
                // are plain MVC actions with no [FromBody] attribute - they rely
                // on the default model binder, which reads
                // application/x-www-form-urlencoded (or multipart) bodies, NOT
                // raw JSON. Sending JSON here silently binds every property to
                // its default value (obj.ID = 0, etc.), which was the real cause
                // of "empty" records appearing after sync. Convert back to
                // form-encoded pairs before sending.
                requestMessage.Content = BuildFormContentFromJsonPayload(record.Payload);

                var response = await _syncHttpClient.SendAsync(requestMessage);

                // With AllowAutoRedirect = false, a successful POST-then-redirect
                // action (the normal pattern in this codebase) comes back as a
                // 3xx here instead of being silently followed. Treat 2xx AND
                // 3xx as success; only 4xx/5xx mean the server actually
                // rejected the request (auth failure, validation error, etc.).
                bool isRedirect = (int)response.StatusCode >= 300 && (int)response.StatusCode < 400;
                bool succeeded = response.IsSuccessStatusCode || isRedirect;

                if (!succeeded)
                {
                    var body = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning(
                        "Sync POST to {Endpoint} returned {StatusCode}. Body: {Body}",
                        record.Endpoint, (int)response.StatusCode, body);
                }
                else if (isRedirect)
                {
                    _logger.LogInformation(
                        "Sync POST to {Endpoint} returned redirect {StatusCode} to {Location} - treating as success.",
                        record.Endpoint, (int)response.StatusCode, response.Headers.Location);
                }

                return succeeded;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "HTTP submission failed for record {Id}", record.Id);
                return false;
            }
        }

        /// <summary>
        /// Converts a flat (or shallow) JSON payload into
        /// application/x-www-form-urlencoded content, matching what a standard
        /// MVC form POST would send. Handles simple string/number/bool values
        /// as well as JSON arrays (e.g. multi-select fields), which are emitted
        /// as repeated key=value pairs - the same shape ASP.NET Core's model
        /// binder expects for a bound List&lt;string&gt;/array property or for
        /// multiple checkboxes sharing the same "name".
        /// </summary>
        private System.Net.Http.FormUrlEncodedContent BuildFormContentFromJsonPayload(string jsonPayload)
        {
            var pairs = new List<KeyValuePair<string, string>>();

            if (string.IsNullOrWhiteSpace(jsonPayload))
            {
                return new System.Net.Http.FormUrlEncodedContent(pairs);
            }

            JToken token;
            try
            {
                token = JToken.Parse(jsonPayload);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to parse stored offline payload as JSON. Sending empty form body.");
                return new System.Net.Http.FormUrlEncodedContent(pairs);
            }

            if (token is JObject obj)
            {
                foreach (var prop in obj.Properties())
                {
                    AddTokenAsFormPairs(prop.Name, prop.Value, pairs);
                }
            }
            else
            {
                _logger.LogWarning("Stored offline payload was not a JSON object (was {TokenType}); sending empty form body.", token.Type);
            }

            return new System.Net.Http.FormUrlEncodedContent(pairs);
        }

        private void AddTokenAsFormPairs(string key, JToken value, List<KeyValuePair<string, string>> pairs)
        {
            switch (value.Type)
            {
                case JTokenType.Array:
                    foreach (var item in (JArray)value)
                    {
                        AddTokenAsFormPairs(key, item, pairs);
                    }
                    break;

                case JTokenType.Null:
                case JTokenType.Undefined:
                    // Skip nulls - form binder treats a missing key the same as
                    // null for most types, and sending the literal string "null"
                    // would incorrectly populate string fields with "null".
                    break;

                case JTokenType.Object:
                    // Nested object under a flat form payload is unexpected for
                    // these endpoints; skip rather than guessing a binding
                    // convention that might silently produce wrong data.
                    _logger.LogWarning("Skipping nested object payload key '{Key}' - not expected for form-encoded resubmission.", key);
                    break;

                default:
                    pairs.Add(new KeyValuePair<string, string>(key, value.ToString()));
                    break;
            }
        }

        /// <summary>
        /// Gets count of pending (unsynced) records.
        /// </summary>
        public async Task<int> GetPendingCountAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<OfflineDbContext>();
            return await context.OfflineRecords.CountAsync(r => !r.IsSynced);
        }

        /// <summary>
        /// Gets all pending records for display in UI.
        /// </summary>
        public async Task<List<OfflineDataModel>> GetPendingRecordsAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<OfflineDbContext>();
            return await context.OfflineRecords
                .Where(r => !r.IsSynced)
                .OrderByDescending(r => r.SavedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Manually triggers a sync (can be called from UI button).
        /// </summary>
        public async Task ForceSyncAsync()
        {
            if (CheckInternetConnectivity())
            {
                await SyncPendingRecordsAsync();
            }
        }
    }
}