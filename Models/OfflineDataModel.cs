// using System;
// using System.ComponentModel.DataAnnotations;

// namespace ERPSolutions.Models
// {
//     /// <summary>
//     /// Represents a record saved offline when internet is unavailable.
//     /// These records are stored locally and synced to server when connection is restored.
//     /// </summary>
//     public class OfflineDataModel
//     {
//         [Key]
//         public int Id { get; set; }

//         /// <summary>
//         /// The controller/action endpoint where this data should be submitted
//         /// </summary>
//         public string Endpoint { get; set; } = string.Empty;

//         /// <summary>
//         /// The HTTP method (POST, PUT, etc.)
//         /// </summary>
//         public string HttpMethod { get; set; } = "POST";

//         /// <summary>
//         /// JSON-serialized form data that would have been posted to server
//         /// </summary>
//         public string Payload { get; set; } = string.Empty;

//         /// <summary>
//         /// Type of data (e.g., "StudentAdmission", "FeesPayment", "FeeStructure")
//         /// </summary>
//         public string DataType { get; set; } = string.Empty;

//         /// <summary>
//         /// Additional metadata as JSON (e.g., studentId, admissionNo, etc.)
//         /// </summary>
//         public string Metadata { get; set; } = string.Empty;

//         /// <summary>
//         /// Timestamp when record was saved offline
//         /// </summary>
//         public DateTime SavedAt { get; set; } = DateTime.Now;

//         /// <summary>
//         /// User email who created this record
//         /// </summary>
//         public string UserEmail { get; set; } = string.Empty;

//         /// <summary>
//         /// School ID associated with this record
//         /// </summary>
//         public int? SchoolId { get; set; }

//         /// <summary>
//         /// Session ID if applicable
//         /// </summary>
//         public int? SessionId { get; set; }

//         /// <summary>
//         /// Sync status: Pending, Syncing, Synced, Failed
//         /// </summary>
//         public string SyncStatus { get; set; } = "Pending";

//         /// <summary>
//         /// Number of sync attempts
//         /// </summary>
//         public int SyncAttempts { get; set; } = 0;

//         /// <summary>
//         /// Last sync attempt timestamp
//         /// </summary>
//         public DateTime? LastSyncAttempt { get; set; }

//         /// <summary>
//         /// Error message from last sync attempt (if failed)
//         /// </summary>
//         public string LastError { get; set; } = string.Empty;

//         /// <summary>
//         /// Unique identifier for this offline record (GUID)
//         /// </summary>
//         public string OfflineRecordId { get; set; } = Guid.NewGuid().ToString();

//         /// <summary>
//         /// Whether this record has been successfully synced to server
//         /// </summary>
//         public bool IsSynced { get; set; } = false;

//         /// <summary>
//         /// Server record ID after successful sync (if applicable)
//         /// </summary>
//         public int? ServerRecordId { get; set; }
//     }
// }

using System;
using System.ComponentModel.DataAnnotations;

namespace ERPSolutions.Models
{
    /// <summary>
    /// Represents a record saved offline when internet is unavailable.
    /// These records are stored locally and synced to server when connection is restored.
    /// </summary>
    public class OfflineDataModel
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// The controller/action endpoint where this data should be submitted
        /// </summary>
        public string Endpoint { get; set; } = string.Empty;

        /// <summary>
        /// The HTTP method (POST, PUT, etc.)
        /// </summary>
        public string HttpMethod { get; set; } = "POST";

        /// <summary>
        /// JSON-serialized form data that would have been posted to server
        /// </summary>
        public string Payload { get; set; } = string.Empty;

        /// <summary>
        /// Type of data (e.g., "StudentAdmission", "FeesPayment", "FeeStructure")
        /// </summary>
        public string DataType { get; set; } = string.Empty;

        /// <summary>
        /// Additional metadata as JSON (e.g., studentId, admissionNo, etc.)
        /// </summary>
        public string Metadata { get; set; } = string.Empty;

        /// <summary>
        /// Timestamp when record was saved offline
        /// </summary>
        public DateTime SavedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// User email who created this record
        /// </summary>
        public string UserEmail { get; set; } = string.Empty;

        /// <summary>
        /// School ID associated with this record
        /// </summary>
        public int? SchoolId { get; set; }

        /// <summary>
        /// Session ID if applicable
        /// </summary>
        public int? SessionId { get; set; }

        /// <summary>
        /// Sync status: Pending, Syncing, Synced, Failed
        /// </summary>
        public string SyncStatus { get; set; } = "Pending";

        /// <summary>
        /// Number of sync attempts
        /// </summary>
        public int SyncAttempts { get; set; } = 0;

        /// <summary>
        /// Last sync attempt timestamp
        /// </summary>
        public DateTime? LastSyncAttempt { get; set; }

        /// <summary>
        /// Error message from last sync attempt (if failed)
        /// </summary>
        public string LastError { get; set; } = string.Empty;

        /// <summary>
        /// Unique identifier for this offline record (GUID)
        /// </summary>
        public string OfflineRecordId { get; set; } = Guid.NewGuid().ToString();

        /// <summary>
        /// Whether this record has been successfully synced to server
        /// </summary>
        public bool IsSynced { get; set; } = false;

        /// <summary>
        /// Server record ID after successful sync (if applicable)
        /// </summary>
        public int? ServerRecordId { get; set; }

        /// <summary>
        /// The requesting user's auth cookie header, captured at the moment the
        /// record was saved offline. OfflineSyncService replays this when it
        /// resubmits the request to the server, so [Authorize]-protected
        /// controllers accept it as an authenticated request from the original
        /// user (rather than rejecting/redirecting an anonymous internal call).
        /// </summary>
        public string AuthCookieHeader { get; set; } = string.Empty;
    }
}