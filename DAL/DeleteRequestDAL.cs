using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using System.Globalization;
using System.IO;

namespace ERPSolutions.DAL
{
    /// <summary>
    /// Deletion requests for records that must never be hard deleted
    /// (Enquiry, Registration, Admission).
    ///
    /// A user can only ASK for the deletion and has to give a reason. An admin
    /// gives the permission; approval performs a soft delete (IsDeleted = 1,
    /// IsActive = 0) so the record stays readable in the deletion log together
    /// with who asked, who allowed it and why. Rows are never removed.
    /// </summary>
    public class DeleteRequestDAL
    {
        public const string ModuleEnquiry = "Enquiry";
        public const string ModuleRegistration = "Registration";
        public const string ModuleAdmission = "Admission";

        private readonly CultureInfo ci = new CultureInfo("en-GB");

        public IConfigurationRoot GetConnection()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appSettings.json")
                .Build();

            return builder;
        }

        private string ConnectionString =>
            GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value;

        /// <summary>Normalises / validates the module name coming from the UI.</summary>
        public static string NormalizeModule(string module)
        {
            if (string.Equals(module, ModuleRegistration, StringComparison.OrdinalIgnoreCase)) return ModuleRegistration;
            if (string.Equals(module, ModuleAdmission, StringComparison.OrdinalIgnoreCase)) return ModuleAdmission;
            return ModuleEnquiry;
        }

        /// <summary>True when the user holds the Admin (or SuperAdmin) role.</summary>
        public bool IsDeleteAdmin(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId)) return false;
            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(@"
                    SELECT COUNT(1)
                    FROM AspNetUserRoles ur
                    INNER JOIN AspNetRoles r ON r.Id = ur.RoleId
                    WHERE ur.UserId = @UserId AND r.Name IN ('Admin', 'SuperAdmin')", con);
                cmd.Parameters.AddWithValue("@UserId", userId);
                con.Open();
                object value = cmd.ExecuteScalar();
                return value != null && value != DBNull.Value && Convert.ToInt32(value) > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[IsDeleteAdmin] " + ex.Message);
                return false;
            }
        }

        private static string ActiveRecordSql(string module)
        {
            switch (module)
            {
                case ModuleRegistration:
                    return "SELECT COUNT(1) FROM RegistrationDetails WHERE RegistrationID = @RecordID AND SchoolID = @SchoolID AND ISNULL(IsDeleted, 0) = 0 AND ISNULL(IsActive, 1) = 1";
                case ModuleAdmission:
                    return "SELECT COUNT(1) FROM AdmissionDetails WHERE AdmissionID = @RecordID AND SchoolID = @SchoolID AND ISNULL(IsDeleted, 0) = 0 AND ISNULL(IsActive, 1) = 1";
                default:
                    return "SELECT COUNT(1) FROM EnquiryDetails WHERE EnquiryID = @RecordID AND SchoolID = @SchoolID AND ISNULL(IsDeleted, 0) = 0 AND ISNULL(IsActive, 1) = 1";
            }
        }

        /// <summary>
        /// Soft delete statements for the module (never a hard delete). The row
        /// is flagged IsDeleted and keeps who deleted it, when and why, so the
        /// record can still be opened from the deleted-records views.
        /// </summary>
        private static string SoftDeleteSql(string module)
        {
            switch (module)
            {
                case ModuleRegistration:
                    return @"UPDATE RegistrationDetails
                             SET IsActive = 0, IsDeleted = 1, DeletedBy = @DeletedBy, DeletedOn = GETDATE(), DeleteReason = @DeleteReason
                             WHERE RegistrationID = @RecordID AND SchoolID = @SchoolID;";
                case ModuleAdmission:
                    return @"UPDATE AdmissionDetails
                             SET IsActive = 0, IsDeleted = 1, DeletedBy = @DeletedBy, DeletedOn = GETDATE(), DeleteReason = @DeleteReason
                             WHERE AdmissionID = @RecordID AND SchoolID = @SchoolID;
                             UPDATE StudentDetails SET EnqID = NULL
                             WHERE StudentID = (SELECT StudentID FROM AdmissionDetails WHERE AdmissionID = @RecordID);";
                default:
                    return @"UPDATE EnquiryDetails
                             SET IsActive = 0, IsDeleted = 1, DeletedBy = @DeletedBy, DeletedOn = GETDATE(), DeleteReason = @DeleteReason
                             WHERE EnquiryID = @RecordID AND SchoolID = @SchoolID;";
            }
        }

        /// <summary>
        /// Minimal record info for the "reason for deletion" modal, plus a flag
        /// telling whether a request is already pending for this record.
        /// </summary>
        public DataTable GetDeleteInfo(string module, int recordId, int schoolId, out string error)
        {
            DataTable dt = new DataTable();
            error = "";
            module = NormalizeModule(module);

            string sql;
            switch (module)
            {
                case ModuleRegistration:
                    sql = @"
                        SELECT r.RegistrationID AS RecordID,
                               'Registration' AS Module,
                               ISNULL(r.RegistrationNo, '') AS RecordNo,
                               ISNULL(LTRIM(RTRIM(CONCAT(stu.FirstName, ' ', stu.MiddleName, ' ', stu.LastName))), '') AS StudentName,
                               CASE WHEN EXISTS (SELECT 1 FROM DeleteRequests dr
                                                 WHERE dr.Module = 'Registration' AND dr.RecordID = r.RegistrationID AND dr.Status = 'Pending')
                                    THEN 1 ELSE 0 END AS HasPendingRequest
                        FROM RegistrationDetails r
                        OUTER APPLY (
                            SELECT TOP 1 s.FirstName, s.MiddleName, s.LastName
                            FROM StudentDetails s WHERE s.RegID = r.RegistrationID ORDER BY s.StudentID
                        ) stu
                        WHERE r.RegistrationID = @RecordID AND r.SchoolID = @SchoolID
                          AND ISNULL(r.IsDeleted, 0) = 0 AND ISNULL(r.IsActive, 1) = 1";
                    break;
                case ModuleAdmission:
                    sql = @"
                        SELECT a.AdmissionID AS RecordID,
                               'Admission' AS Module,
                               ISNULL(a.AdmissionNumber, '') AS RecordNo,
                               ISNULL(LTRIM(RTRIM(CONCAT(stu.FirstName, ' ', stu.MiddleName, ' ', stu.LastName))), '') AS StudentName,
                               CASE WHEN EXISTS (SELECT 1 FROM DeleteRequests dr
                                                 WHERE dr.Module = 'Admission' AND dr.RecordID = a.AdmissionID AND dr.Status = 'Pending')
                                    THEN 1 ELSE 0 END AS HasPendingRequest
                        FROM AdmissionDetails a
                        LEFT JOIN StudentDetails stu ON stu.StudentID = a.StudentID
                        WHERE a.AdmissionID = @RecordID AND a.SchoolID = @SchoolID
                          AND ISNULL(a.IsDeleted, 0) = 0 AND ISNULL(a.IsActive, 1) = 1";
                    break;
                default:
                    sql = @"
                        SELECT e.EnquiryID AS RecordID,
                               'Enquiry' AS Module,
                               ISNULL(e.EnquiryNo, '') AS RecordNo,
                               ISNULL(LTRIM(RTRIM(CONCAT(stu.FirstName, ' ', stu.MiddleName, ' ', stu.LastName))), '') AS StudentName,
                               CASE WHEN EXISTS (SELECT 1 FROM DeleteRequests dr
                                                 WHERE dr.Module = 'Enquiry' AND dr.RecordID = e.EnquiryID AND dr.Status = 'Pending')
                                    THEN 1 ELSE 0 END AS HasPendingRequest
                        FROM EnquiryDetails e
                        OUTER APPLY (
                            SELECT TOP 1 s.FirstName, s.MiddleName, s.LastName
                            FROM StudentDetails s WHERE s.EnqID = e.EnquiryID ORDER BY s.StudentID
                        ) stu
                        WHERE e.EnquiryID = @RecordID AND e.SchoolID = @SchoolID
                          AND ISNULL(e.IsDeleted, 0) = 0 AND ISNULL(e.IsActive, 1) = 1";
                    break;
            }

            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@RecordID", recordId);
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[GetDeleteInfo] " + ex.Message);
                error = DescribeError(ex);
            }
            return dt;
        }

        /// <summary>
        /// Stores a reasoned delete request. The reason is mandatory and the
        /// record must still be active inside the caller's school.
        /// </summary>
        public void CreateDeleteRequest(string module, int recordId, int schoolId, string requestedByUserId,
                                        string requestedByEmail, string reason, out int result, out string message)
        {
            result = 0;
            message = "";
            module = NormalizeModule(module);

            reason = (reason ?? "").Trim();
            if (reason.Length < 10)
            {
                message = "Please enter a specific reason (at least 10 characters).";
                return;
            }
            if (reason.Length > 1000) reason = reason.Substring(0, 1000);
            if (string.IsNullOrWhiteSpace(requestedByEmail))
            {
                message = "Unable to identify the logged-in user.";
                return;
            }

            try
            {
                using var con = new SqlConnection(ConnectionString);
                con.Open();
                using var tran = con.BeginTransaction();

                using (var cmd = new SqlCommand(ActiveRecordSql(module), con, tran))
                {
                    cmd.Parameters.AddWithValue("@RecordID", recordId);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                    {
                        tran.Rollback();
                        message = "This record was not found - it may already be deleted.";
                        return;
                    }
                }

                using (var cmd = new SqlCommand(
                    "SELECT COUNT(1) FROM DeleteRequests WHERE Module = @Module AND RecordID = @RecordID AND Status = 'Pending'", con, tran))
                {
                    cmd.Parameters.AddWithValue("@Module", module);
                    cmd.Parameters.AddWithValue("@RecordID", recordId);
                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    {
                        tran.Rollback();
                        message = "A delete request for this record is already pending with the admin.";
                        return;
                    }
                }

                using (var cmd = new SqlCommand(@"
                    INSERT INTO DeleteRequests
                        (Module, RecordID, SchoolID, RequestedByUserId, RequestedByEmail, Reason, Status, RequestedOn)
                    VALUES
                        (@Module, @RecordID, @SchoolID, @RequestedByUserId, @RequestedByEmail, @Reason, 'Pending', GETDATE())", con, tran))
                {
                    cmd.Parameters.AddWithValue("@Module", module);
                    cmd.Parameters.AddWithValue("@RecordID", recordId);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    cmd.Parameters.AddWithValue("@RequestedByUserId", (object)requestedByUserId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@RequestedByEmail", requestedByEmail);
                    cmd.Parameters.AddWithValue("@Reason", reason);
                    cmd.ExecuteNonQuery();
                }

                tran.Commit();
                result = 1;
                message = "Delete request sent to the admin for permission.";
            }
            catch (Exception ex)
            {
                result = 0;
                message = "Unable to send the delete request. " + DescribeError(ex);
            }
        }

        private const string RequestSelectSql = @"
            SELECT dr.RequestID,
                   dr.Module,
                   dr.RecordID,
                   COALESCE(e.EnquiryNo, r.RegistrationNo, a.AdmissionNumber, '') AS RecordNo,
                   ISNULL(LTRIM(RTRIM(CONCAT(stu.FirstName, ' ', stu.MiddleName, ' ', stu.LastName))), '') AS StudentName,
                   ISNULL(cls.ClassName, '') AS ClassName,
                   ISNULL(dr.RequestedByEmail, '') AS RequestedByEmail,
                   ISNULL(dr.Reason, '') AS Reason,
                   dr.Status,
                   CONVERT(VARCHAR(19), dr.RequestedOn, 120) AS RequestedOn,
                   ISNULL(dr.ReviewedByEmail, '') AS ReviewedByEmail,
                   CASE WHEN dr.ReviewedOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), dr.ReviewedOn, 120) END AS ReviewedOn,
                   ISNULL(dr.ReviewRemarks, '') AS ReviewRemarks
            FROM DeleteRequests dr
            LEFT JOIN EnquiryDetails e      ON dr.Module = 'Enquiry'      AND e.EnquiryID = dr.RecordID
            LEFT JOIN RegistrationDetails r ON dr.Module = 'Registration' AND r.RegistrationID = dr.RecordID
            LEFT JOIN AdmissionDetails a    ON dr.Module = 'Admission'    AND a.AdmissionID = dr.RecordID
            LEFT JOIN Class cls ON cls.classId = CASE
                                        WHEN dr.Module = 'Enquiry' THEN e.Class
                                        WHEN dr.Module = 'Registration' THEN r.Class
                                        ELSE a.Class END
            OUTER APPLY (
                SELECT TOP 1 s.FirstName, s.MiddleName, s.LastName
                FROM StudentDetails s
                WHERE (dr.Module = 'Enquiry'      AND s.EnqID = dr.RecordID)
                   OR (dr.Module = 'Registration' AND s.RegID = dr.RecordID)
                   OR (dr.Module = 'Admission'    AND s.StudentID = a.StudentID)
                ORDER BY s.StudentID
            ) stu
            WHERE dr.SchoolID = @SchoolID
              AND (@Module = '' OR dr.Module = @Module)";

        /// <summary>
        /// Requests of one module ('' = all modules). Admins get everything,
        /// other users only the requests they raised themselves.
        /// </summary>
        public DataTable GetDeleteRequests(string module, int schoolId, string userEmail, bool isAdmin, out string error)
        {
            DataTable dt = new DataTable();
            error = "";
            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(RequestSelectSql + @"
                      AND (@IsAdmin = 1 OR dr.RequestedByEmail = @UserEmail)
                    ORDER BY CASE WHEN dr.Status = 'Pending' THEN 0 ELSE 1 END, dr.RequestedOn DESC", con);
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                cmd.Parameters.AddWithValue("@Module", string.IsNullOrWhiteSpace(module) ? "" : NormalizeModule(module));
                cmd.Parameters.AddWithValue("@IsAdmin", isAdmin ? 1 : 0);
                cmd.Parameters.AddWithValue("@UserEmail", userEmail ?? "");
                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[GetDeleteRequests] " + ex.Message);
                error = DescribeError(ex);
            }
            return dt;
        }

        /// <summary>
        /// Deletion log: every request with who asked, who gave the permission
        /// and why. Optional module / status / date / free text filters.
        /// </summary>
        public DataTable GetDeleteLog(int schoolId, string module, string status, string fromDate, string toDate,
                                      string search, out string error)
        {
            DataTable dt = new DataTable();
            error = "";

            DateTime parsed;
            object fromValue = DateTime.TryParse(fromDate, ci, DateTimeStyles.None, out parsed) ? (object)parsed.Date : DBNull.Value;
            object toValue = DateTime.TryParse(toDate, ci, DateTimeStyles.None, out parsed) ? (object)parsed.Date : DBNull.Value;

            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(RequestSelectSql + @"
                      AND (@Status = '' OR dr.Status = @Status)
                      AND (@From IS NULL OR dr.RequestedOn >= @From)
                      AND (@To IS NULL OR dr.RequestedOn < DATEADD(DAY, 1, @To))
                      AND (@Search = ''
                           OR COALESCE(e.EnquiryNo, r.RegistrationNo, a.AdmissionNumber, '') LIKE @Like
                           OR ISNULL(stu.FirstName, '') LIKE @Like
                           OR ISNULL(stu.LastName, '') LIKE @Like
                           OR ISNULL(dr.RequestedByEmail, '') LIKE @Like
                           OR ISNULL(dr.ReviewedByEmail, '') LIKE @Like
                           OR ISNULL(dr.Reason, '') LIKE @Like)
                    ORDER BY CASE WHEN dr.Status = 'Pending' THEN 0 ELSE 1 END, dr.RequestedOn DESC", con);
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                cmd.Parameters.AddWithValue("@Module", string.IsNullOrWhiteSpace(module) ? "" : NormalizeModule(module));
                cmd.Parameters.AddWithValue("@Status", string.IsNullOrWhiteSpace(status) ? "" : status.Trim());
                cmd.Parameters.Add("@From", SqlDbType.DateTime).Value = fromValue;
                cmd.Parameters.Add("@To", SqlDbType.DateTime).Value = toValue;
                cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? "" : search.Trim());
                cmd.Parameters.AddWithValue("@Like", "%" + (search ?? "").Trim() + "%");
                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[GetDeleteLog] " + ex.Message);
                error = DescribeError(ex);
            }
            return dt;
        }

        /// <summary>
        /// Admin permission step. approve = true soft-deletes the record and
        /// closes the request as Approved; false only closes it as Rejected.
        /// Only a Pending request of the admin's own school is touched.
        /// </summary>
        public void ReviewDeleteRequest(int requestId, bool approve, string reviewerEmail, string reviewRemarks,
                                        int schoolId, out int result, out string message)
        {
            result = 0;
            message = "";
            reviewRemarks = (reviewRemarks ?? "").Trim();
            if (reviewRemarks.Length > 500) reviewRemarks = reviewRemarks.Substring(0, 500);

            try
            {
                using var con = new SqlConnection(ConnectionString);
                con.Open();
                using var tran = con.BeginTransaction();

                string module = "";
                int recordId = 0;
                string status = "";
                string requestReason = "";

                using (var cmd = new SqlCommand(
                    "SELECT Module, RecordID, Status, ISNULL(Reason, '') AS Reason FROM DeleteRequests WITH (UPDLOCK, ROWLOCK) WHERE RequestID = @RequestID AND SchoolID = @SchoolID",
                    con, tran))
                {
                    cmd.Parameters.AddWithValue("@RequestID", requestId);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    using var rdr = cmd.ExecuteReader();
                    if (!rdr.Read())
                    {
                        tran.Rollback();
                        message = "This delete request was not found.";
                        return;
                    }
                    module = Convert.ToString(rdr["Module"]);
                    recordId = Convert.ToInt32(rdr["RecordID"]);
                    status = Convert.ToString(rdr["Status"]);
                    requestReason = Convert.ToString(rdr["Reason"]);
                }

                if (!string.Equals(status, "Pending", StringComparison.OrdinalIgnoreCase))
                {
                    tran.Rollback();
                    message = "This delete request has already been " + status + " by the admin.";
                    return;
                }

                module = NormalizeModule(module);

                if (approve)
                {
                    using var cmd = new SqlCommand(SoftDeleteSql(module), con, tran);
                    cmd.Parameters.AddWithValue("@RecordID", recordId);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    cmd.Parameters.AddWithValue("@DeletedBy", (object)reviewerEmail ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DeleteReason",
                        requestReason.Length == 0 ? (object)DBNull.Value : requestReason);
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new SqlCommand(@"
                    UPDATE DeleteRequests
                    SET Status = @Status,
                        ReviewedByEmail = @ReviewedByEmail,
                        ReviewedOn = GETDATE(),
                        ReviewRemarks = @ReviewRemarks
                    WHERE RequestID = @RequestID", con, tran))
                {
                    cmd.Parameters.AddWithValue("@Status", approve ? "Approved" : "Rejected");
                    cmd.Parameters.AddWithValue("@ReviewedByEmail", reviewerEmail ?? "");
                    cmd.Parameters.AddWithValue("@ReviewRemarks", reviewRemarks.Length == 0 ? (object)DBNull.Value : reviewRemarks);
                    cmd.Parameters.AddWithValue("@RequestID", requestId);
                    cmd.ExecuteNonQuery();
                }

                tran.Commit();
                result = 1;
                message = approve
                    ? "Permission granted - the record has been removed from the active list."
                    : "Request rejected. The record was not touched.";
            }
            catch (Exception ex)
            {
                result = 0;
                message = "Unable to process the delete request. " + DescribeError(ex);
            }
        }

        /// <summary>
        /// Archived record details for the deletion log. The IsActive filter is
        /// ignored on purpose, so a deleted record stays readable for ever.
        /// </summary>
        public DataTable GetArchivedRecord(string module, int recordId, int schoolId, out string error)
        {
            DataTable dt = new DataTable();
            error = "";
            module = NormalizeModule(module);

            string sql;
            switch (module)
            {
                case ModuleRegistration:
                    sql = @"
                        SELECT 'Registration' AS Module,
                               ISNULL(r.RegistrationNo, '') AS RecordNo,
                               CASE WHEN ISNULL(r.IsActive, 1) = 1 THEN 'Active' ELSE 'Deleted' END AS State,
                               ISNULL(session.SessionName, '') AS SessionName,
                               ISNULL(ssl.ClassName, '') AS ClassName,
                               ISNULL(stream.StreamName, '') AS StreamName,
                               CONVERT(VARCHAR(20), r.Status) AS RecordStatus,
                               ISNULL(r.Remarks, '') AS Remarks,
                               ISNULL(r.EnteredBy, '') AS EnteredBy,
                               CASE WHEN r.EnteredDate IS NULL THEN '' ELSE CONVERT(VARCHAR(19), r.EnteredDate, 120) END AS EnteredDate,
                               ISNULL(LTRIM(RTRIM(CONCAT(stu.FirstName, ' ', stu.MiddleName, ' ', stu.LastName))), '') AS StudentName,
                               CASE WHEN stu.DOB IS NULL THEN '' ELSE CONVERT(VARCHAR(10), stu.DOB, 105) END AS DOB,
                               ISNULL(stu.Gender, '') AS Gender,
                               ISNULL(stu.Stu_Mobile, '') AS Mobile,
                               ISNULL(stu.Stu_Email, '') AS Email,
                               ISNULL(stu.AadharNo, '') AS AadharNo,
                               ISNULL(p.FatherName, '') AS FatherName,
                               ISNULL(p.F_ContactNo, '') AS FatherContact,
                               ISNULL(p.F_Email, '') AS FatherEmail,
                               ISNULL(p.MotherName, '') AS MotherName,
                               ISNULL(p.M_ContactNo, '') AS MotherContact,
                               ISNULL(p.M_Email, '') AS MotherEmail,
                               ISNULL(dr.RequestedByEmail, '') AS DeletedRequestedBy,
                               CASE WHEN dr.RequestedOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), dr.RequestedOn, 120) END AS DeleteRequestedOn,
                               ISNULL(dr.ReviewedByEmail, '') AS PermissionGivenBy,
                               CASE WHEN dr.ReviewedOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), dr.ReviewedOn, 120) END AS PermissionGivenOn,
                               ISNULL(dr.Reason, '') AS DeleteReason,
                               ISNULL(dr.ReviewRemarks, '') AS ReviewRemarks,
                               ISNULL(dr.Status, '') AS DeleteStatus
                        FROM RegistrationDetails r
                        LEFT JOIN SessionMaster session ON session.SessionID = r.Session
                        LEFT JOIN Class ssl ON ssl.classId = r.Class
                        LEFT JOIN Stream stream ON stream.streamId = r.Stream
                        OUTER APPLY (
                            SELECT TOP 1 s.StudentID, s.FirstName, s.MiddleName, s.LastName, s.DOB, s.Gender,
                                         s.Stu_Mobile, s.Stu_Email, s.AadharNo, s.ParentID
                            FROM StudentDetails s WHERE s.RegID = r.RegistrationID ORDER BY s.StudentID
                        ) stu
                        LEFT JOIN ParentDetails p ON p.ParentID = stu.ParentID
                        OUTER APPLY (
                            SELECT TOP 1 x.RequestedByEmail, x.Reason, x.Status, x.RequestedOn,
                                         x.ReviewedByEmail, x.ReviewedOn, x.ReviewRemarks
                            FROM DeleteRequests x
                            WHERE x.Module = 'Registration' AND x.RecordID = r.RegistrationID
                            ORDER BY x.RequestID DESC
                        ) dr
                        WHERE r.RegistrationID = @RecordID AND r.SchoolID = @SchoolID";
                    break;
                case ModuleAdmission:
                    sql = @"
                        SELECT 'Admission' AS Module,
                               ISNULL(a.AdmissionNumber, '') AS RecordNo,
                               CASE WHEN ISNULL(a.IsActive, 1) = 1 THEN 'Active' ELSE 'Deleted' END AS State,
                               ISNULL(session.SessionName, '') AS SessionName,
                               ISNULL(ssl.ClassName, '') AS ClassName,
                               ISNULL(stream.StreamName, '') AS StreamName,
                               CONVERT(VARCHAR(20), a.Status) AS RecordStatus,
                               ISNULL(a.Remarks, '') AS Remarks,
                               ISNULL(a.EnteredBy, '') AS EnteredBy,
                               CASE WHEN a.EnteredDate IS NULL THEN '' ELSE CONVERT(VARCHAR(19), a.EnteredDate, 120) END AS EnteredDate,
                               ISNULL(LTRIM(RTRIM(CONCAT(stu.FirstName, ' ', stu.MiddleName, ' ', stu.LastName))), '') AS StudentName,
                               CASE WHEN stu.DOB IS NULL THEN '' ELSE CONVERT(VARCHAR(10), stu.DOB, 105) END AS DOB,
                               ISNULL(stu.Gender, '') AS Gender,
                               ISNULL(stu.Stu_Mobile, '') AS Mobile,
                               ISNULL(stu.Stu_Email, '') AS Email,
                               ISNULL(stu.AadharNo, '') AS AadharNo,
                               ISNULL(p.FatherName, '') AS FatherName,
                               ISNULL(p.F_ContactNo, '') AS FatherContact,
                               ISNULL(p.F_Email, '') AS FatherEmail,
                               ISNULL(p.MotherName, '') AS MotherName,
                               ISNULL(p.M_ContactNo, '') AS MotherContact,
                               ISNULL(p.M_Email, '') AS MotherEmail,
                               ISNULL(dr.RequestedByEmail, '') AS DeletedRequestedBy,
                               CASE WHEN dr.RequestedOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), dr.RequestedOn, 120) END AS DeleteRequestedOn,
                               ISNULL(dr.ReviewedByEmail, '') AS PermissionGivenBy,
                               CASE WHEN dr.ReviewedOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), dr.ReviewedOn, 120) END AS PermissionGivenOn,
                               ISNULL(dr.Reason, '') AS DeleteReason,
                               ISNULL(dr.ReviewRemarks, '') AS ReviewRemarks,
                               ISNULL(dr.Status, '') AS DeleteStatus
                        FROM AdmissionDetails a
                        LEFT JOIN SessionMaster session ON session.SessionID = a.Session
                        LEFT JOIN Class ssl ON ssl.classId = a.Class
                        LEFT JOIN Stream stream ON stream.streamId = a.Stream
                        LEFT JOIN StudentDetails stu ON stu.StudentID = a.StudentID
                        LEFT JOIN ParentDetails p ON p.ParentID = stu.ParentID
                        OUTER APPLY (
                            SELECT TOP 1 x.RequestedByEmail, x.Reason, x.Status, x.RequestedOn,
                                         x.ReviewedByEmail, x.ReviewedOn, x.ReviewRemarks
                            FROM DeleteRequests x
                            WHERE x.Module = 'Admission' AND x.RecordID = a.AdmissionID
                            ORDER BY x.RequestID DESC
                        ) dr
                        WHERE a.AdmissionID = @RecordID AND a.SchoolID = @SchoolID";
                    break;
                default:
                    sql = @"
                        SELECT 'Enquiry' AS Module,
                               ISNULL(e.EnquiryNo, '') AS RecordNo,
                               CASE WHEN ISNULL(e.IsActive, 1) = 1 THEN 'Active' ELSE 'Deleted' END AS State,
                               ISNULL(session.SessionName, '') AS SessionName,
                               ISNULL(ssl.ClassName, '') AS ClassName,
                               ISNULL(stream.StreamName, '') AS StreamName,
                               CONVERT(VARCHAR(20), e.Status) AS RecordStatus,
                               ISNULL(e.Remarks, '') AS Remarks,
                               ISNULL(e.EnteredBy, '') AS EnteredBy,
                               CASE WHEN e.EnteredDate IS NULL THEN '' ELSE CONVERT(VARCHAR(19), e.EnteredDate, 120) END AS EnteredDate,
                               ISNULL(LTRIM(RTRIM(CONCAT(stu.FirstName, ' ', stu.MiddleName, ' ', stu.LastName))), '') AS StudentName,
                               CASE WHEN stu.DOB IS NULL THEN '' ELSE CONVERT(VARCHAR(10), stu.DOB, 105) END AS DOB,
                               ISNULL(stu.Gender, '') AS Gender,
                               ISNULL(stu.Stu_Mobile, '') AS Mobile,
                               ISNULL(stu.Stu_Email, '') AS Email,
                               ISNULL(stu.AadharNo, '') AS AadharNo,
                               ISNULL(p.FatherName, '') AS FatherName,
                               ISNULL(p.F_ContactNo, '') AS FatherContact,
                               ISNULL(p.F_Email, '') AS FatherEmail,
                               ISNULL(p.MotherName, '') AS MotherName,
                               ISNULL(p.M_ContactNo, '') AS MotherContact,
                               ISNULL(p.M_Email, '') AS MotherEmail,
                               ISNULL(dr.RequestedByEmail, '') AS DeletedRequestedBy,
                               CASE WHEN dr.RequestedOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), dr.RequestedOn, 120) END AS DeleteRequestedOn,
                               ISNULL(dr.ReviewedByEmail, '') AS PermissionGivenBy,
                               CASE WHEN dr.ReviewedOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), dr.ReviewedOn, 120) END AS PermissionGivenOn,
                               ISNULL(dr.Reason, '') AS DeleteReason,
                               ISNULL(dr.ReviewRemarks, '') AS ReviewRemarks,
                               ISNULL(dr.Status, '') AS DeleteStatus
                        FROM EnquiryDetails e
                        LEFT JOIN SessionMaster session ON session.SessionID = e.Session
                        LEFT JOIN Class ssl ON ssl.classId = e.Class
                        LEFT JOIN Stream stream ON stream.streamId = e.Stream
                        OUTER APPLY (
                            SELECT TOP 1 s.StudentID, s.FirstName, s.MiddleName, s.LastName, s.DOB, s.Gender,
                                         s.Stu_Mobile, s.Stu_Email, s.AadharNo, s.ParentID
                            FROM StudentDetails s WHERE s.EnqID = e.EnquiryID ORDER BY s.StudentID
                        ) stu
                        LEFT JOIN ParentDetails p ON p.ParentID = stu.ParentID
                        OUTER APPLY (
                            SELECT TOP 1 x.RequestedByEmail, x.Reason, x.Status, x.RequestedOn,
                                         x.ReviewedByEmail, x.ReviewedOn, x.ReviewRemarks
                            FROM DeleteRequests x
                            WHERE x.Module = 'Enquiry' AND x.RecordID = e.EnquiryID
                            ORDER BY x.RequestID DESC
                        ) dr
                        WHERE e.EnquiryID = @RecordID AND e.SchoolID = @SchoolID";
                    break;
            }

            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@RecordID", recordId);
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[GetArchivedRecord] " + ex.Message);
                error = "Unable to load the archived record details.";
            }
            return dt;
        }

        /// <summary>
        /// Soft-deleted records of one module ('' = every module) for the
        /// "Deleted records" view. The row itself still exists, so the admin can
        /// read the record together with who deleted it, when and why.
        /// </summary>
        public DataTable GetDeletedRecords(string module, int schoolId, string search, out string error)
        {
            DataTable dt = new DataTable();
            error = "";
            module = string.IsNullOrWhiteSpace(module) ? "" : module.Trim();
            search = (search ?? "").Trim();

            const string sql = @"
                SELECT * FROM (
                    SELECT 'Admission' AS Module,
                           a.AdmissionID AS RecordID,
                           ISNULL(a.AdmissionNumber, '') AS RecordNo,
                           ISNULL(LTRIM(RTRIM(CONCAT(stu.FirstName, ' ', stu.MiddleName, ' ', stu.LastName))), '') AS StudentName,
                           ISNULL(cls.ClassName, '') AS ClassName,
                           ISNULL(sess.SessionName, '') AS SessionName,
                           ISNULL(a.DeletedBy, '') AS DeletedBy,
                           CASE WHEN a.DeletedOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), a.DeletedOn, 120) END AS DeletedOn,
                           ISNULL(a.DeleteReason, ISNULL(dr.Reason, '')) AS DeleteReason,
                           ISNULL(dr.ReviewedByEmail, '') AS PermissionGivenBy,
                           CASE WHEN dr.ReviewedOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), dr.ReviewedOn, 120) END AS PermissionGivenOn,
                           CAST(NULL AS NVARCHAR(MAX)) AS RecordJson
                    FROM AdmissionDetails a
                    LEFT JOIN StudentDetails stu ON stu.StudentID = a.StudentID
                    LEFT JOIN Class cls ON cls.classId = a.Class
                    LEFT JOIN SessionMaster sess ON sess.SessionID = a.Session
                    OUTER APPLY (SELECT TOP 1 x.Reason, x.ReviewedByEmail, x.ReviewedOn FROM DeleteRequests x
                                 WHERE x.Module = 'Admission' AND x.RecordID = a.AdmissionID AND x.Status = 'Approved'
                                 ORDER BY x.RequestID DESC) dr
                    WHERE a.SchoolID = @SchoolID AND ISNULL(a.IsDeleted, 0) = 1

                    UNION ALL

                    SELECT 'Registration' AS Module,
                           r.RegistrationID AS RecordID,
                           ISNULL(r.RegistrationNo, '') AS RecordNo,
                           ISNULL(LTRIM(RTRIM(CONCAT(stu.FirstName, ' ', stu.MiddleName, ' ', stu.LastName))), '') AS StudentName,
                           ISNULL(cls.ClassName, '') AS ClassName,
                           ISNULL(sess.SessionName, '') AS SessionName,
                           ISNULL(r.DeletedBy, '') AS DeletedBy,
                           CASE WHEN r.DeletedOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), r.DeletedOn, 120) END AS DeletedOn,
                           ISNULL(r.DeleteReason, ISNULL(dr.Reason, '')) AS DeleteReason,
                           ISNULL(dr.ReviewedByEmail, '') AS PermissionGivenBy,
                           CASE WHEN dr.ReviewedOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), dr.ReviewedOn, 120) END AS PermissionGivenOn,
                           CAST(NULL AS NVARCHAR(MAX)) AS RecordJson
                    FROM RegistrationDetails r
                    OUTER APPLY (SELECT TOP 1 s.FirstName, s.MiddleName, s.LastName FROM StudentDetails s
                                 WHERE s.RegID = r.RegistrationID ORDER BY s.StudentID) stu
                    LEFT JOIN Class cls ON cls.classId = r.Class
                    LEFT JOIN SessionMaster sess ON sess.SessionID = r.Session
                    OUTER APPLY (SELECT TOP 1 x.Reason, x.ReviewedByEmail, x.ReviewedOn FROM DeleteRequests x
                                 WHERE x.Module = 'Registration' AND x.RecordID = r.RegistrationID AND x.Status = 'Approved'
                                 ORDER BY x.RequestID DESC) dr
                    WHERE r.SchoolID = @SchoolID AND ISNULL(r.IsDeleted, 0) = 1

                    UNION ALL

                    SELECT 'Enquiry' AS Module,
                           e.EnquiryID AS RecordID,
                           ISNULL(e.EnquiryNo, '') AS RecordNo,
                           ISNULL(LTRIM(RTRIM(CONCAT(stu.FirstName, ' ', stu.MiddleName, ' ', stu.LastName))), '') AS StudentName,
                           ISNULL(cls.ClassName, '') AS ClassName,
                           ISNULL(sess.SessionName, '') AS SessionName,
                           ISNULL(e.DeletedBy, '') AS DeletedBy,
                           CASE WHEN e.DeletedOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), e.DeletedOn, 120) END AS DeletedOn,
                           ISNULL(e.DeleteReason, ISNULL(dr.Reason, '')) AS DeleteReason,
                           ISNULL(dr.ReviewedByEmail, '') AS PermissionGivenBy,
                           CASE WHEN dr.ReviewedOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), dr.ReviewedOn, 120) END AS PermissionGivenOn,
                           CAST(NULL AS NVARCHAR(MAX)) AS RecordJson
                    FROM EnquiryDetails e
                    OUTER APPLY (SELECT TOP 1 s.FirstName, s.MiddleName, s.LastName FROM StudentDetails s
                                 WHERE s.EnqID = e.EnquiryID ORDER BY s.StudentID) stu
                    LEFT JOIN Class cls ON cls.classId = e.Class
                    LEFT JOIN SessionMaster sess ON sess.SessionID = e.Session
                    OUTER APPLY (SELECT TOP 1 x.Reason, x.ReviewedByEmail, x.ReviewedOn FROM DeleteRequests x
                                 WHERE x.Module = 'Enquiry' AND x.RecordID = e.EnquiryID AND x.Status = 'Approved'
                                 ORDER BY x.RequestID DESC) dr
                    WHERE e.SchoolID = @SchoolID AND ISNULL(e.IsDeleted, 0) = 1

                    UNION ALL

                    -- Records removed from masters / setup / transport. The
                    -- DELETE triggers keep the complete row here, so the admin
                    -- can still read every deleted entry and its full detail.
                    SELECT ra.Module,
                           TRY_CONVERT(INT, ra.RecordID) AS RecordID,
                           ISNULL(ra.RecordID, '') AS RecordNo,
                           ISNULL(ra.RecordLabel, '') AS StudentName,
                           '' AS ClassName,
                           '' AS SessionName,
                           ISNULL(ra.DeletedBy, '') AS DeletedBy,
                           CONVERT(VARCHAR(19), ra.DeletedOn, 120) AS DeletedOn,
                           ISNULL(ra.DeleteReason, '') AS DeleteReason,
                           '' AS PermissionGivenBy,
                           '' AS PermissionGivenOn,
                           ra.RecordJson
                    FROM RecordArchive ra
                    WHERE (@Module = '' OR ra.Module = @Module)
                      AND (@SchoolID <= 0 OR ra.SchoolID IS NULL OR ra.SchoolID = @SchoolID)
                ) deleted
                WHERE (@Module = '' OR deleted.Module = @Module)
                  AND (@Search = '' OR deleted.RecordNo LIKE @SearchLike
                       OR deleted.StudentName LIKE @SearchLike
                       OR deleted.DeleteReason LIKE @SearchLike
                       OR deleted.DeletedBy LIKE @SearchLike
                       OR deleted.Module LIKE @SearchLike)
                ORDER BY deleted.DeletedOn DESC";

            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                cmd.Parameters.AddWithValue("@Module", module);
                cmd.Parameters.AddWithValue("@Search", search);
                cmd.Parameters.AddWithValue("@SearchLike", "%" + search + "%");
                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[GetDeletedRecords] " + ex.Message);
                error = DescribeError(ex);
            }
            return dt;
        }

        /// <summary>Distinct modules present in the retained deletion archive.</summary>
        public DataTable GetArchivedModules(out string error)
        {
            DataTable dt = new DataTable();
            error = "";
            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(@"
                    SELECT DISTINCT Module FROM RecordArchive
                    WHERE Module IS NOT NULL AND LTRIM(RTRIM(Module)) <> ''
                    ORDER BY Module", con);
                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[GetArchivedModules] " + ex.Message);
                error = DescribeError(ex);
            }
            return dt;
        }

        /// <summary>Full archived row (as JSON) for a master/setup/transport delete.</summary>
        public DataTable GetArchivedArchiveRecord(string module, string recordId, int schoolId, out string error)
        {
            DataTable dt = new DataTable();
            error = "";
            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(@"
                    SELECT TOP 1 Module, RecordID, RecordLabel, DeletedBy,
                           CONVERT(VARCHAR(19), DeletedOn, 120) AS DeletedOn,
                           ISNULL(DeleteReason, '') AS DeleteReason,
                           ISNULL(RecordJson, '') AS RecordJson
                    FROM RecordArchive
                    WHERE Module = @Module
                      AND (@RecordID = '' OR RecordID = @RecordID)
                      AND (@SchoolID <= 0 OR SchoolID IS NULL OR SchoolID = @SchoolID)
                    ORDER BY ArchiveID DESC", con);
                cmd.Parameters.AddWithValue("@Module", (module ?? "").Trim());
                cmd.Parameters.AddWithValue("@RecordID", (recordId ?? "").Trim());
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[GetArchivedArchiveRecord] " + ex.Message);
                error = DescribeError(ex);
            }
            return dt;
        }

        /// <summary>Turns a low level SQL failure into an actionable message.</summary>
        private static string DescribeError(Exception ex)
        {
            if (ex is SqlException sqlEx)
            {
                if (sqlEx.Number == 208)
                    return "The DeleteRequests table is missing. Please run SqlScripts/DeleteRequests_AllModules.sql on the database."
                        + " | " + sqlEx.Message;
                if (sqlEx.Number == 2601 || sqlEx.Number == 2627)
                    return "A delete request for this record is already pending with the admin.";
            }
            string inner = ex.InnerException != null ? " | Inner: " + ex.InnerException.Message : "";
            return ex.Message + inner;
        }
    }
}
