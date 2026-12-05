using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Claims;

namespace ERPSolutions.DAL
{
    /// <summary>
    /// Stores and reads audit/activity entries, and manages the two-step
    /// student deactivation (inactive) approval workflow.
    /// </summary>
    public class ActivityLogDAL
    {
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

        /// <summary>
        /// Best-effort write of an activity log row. Logging failures must never
        /// break the business action, so every exception is swallowed.
        /// </summary>
        public static void Write(HttpContext context, int schoolId, string module, string actionType,
                                 string entityName, string entityId, string description)
        {
            string email = context?.User?.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
            var identity = context?.User?.Identity as ClaimsIdentity;
            string roles = identity == null
                ? string.Empty
                : string.Join(", ", identity.FindAll(ClaimTypes.Role).Select(c => c.Value).Distinct());

            WriteForUser(context, schoolId, email, roles, module, actionType, entityName, entityId, description);
        }

        /// <summary>
        /// Same as <see cref="Write"/>, but with an explicit user. Used by the
        /// login / logout pages, where the identity cookie is not available yet
        /// (login) or is already gone (logout).
        /// </summary>
        public static void WriteForUser(HttpContext context, int schoolId, string userEmail, string userRoles,
                                        string module, string actionType,
                                        string entityName, string entityId, string description)
        {
            try
            {
                string email = userEmail ?? string.Empty;
                string roles = userRoles ?? string.Empty;
                if (roles.Length > 200) roles = roles.Substring(0, 200);

                string ip = GetClientIp(context);
                string browser = context?.Request?.Headers["User-Agent"].ToString() ?? string.Empty;
                if (browser.Length > 300) browser = browser.Substring(0, 300);
                if (description != null && description.Length > 1000) description = description.Substring(0, 1000);

                var builder = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appSettings.json")
                    .Build();
                string connectionString = builder.GetConnectionString("DefaultConnection");

                using var con = new SqlConnection(connectionString);
                using var cmd = new SqlCommand(@"
                    INSERT INTO ActivityLog
                        (SchoolID, UserEmail, UserRole, Module, ActionType, EntityName, EntityId, Description, IPAddress, BrowserInfo, CreatedDate)
                    VALUES
                        (@SchoolID, @UserEmail, @UserRole, @Module, @ActionType, @EntityName, @EntityId, @Description, @IPAddress, @BrowserInfo, GETDATE())", con);
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                cmd.Parameters.AddWithValue("@UserEmail", email);
                cmd.Parameters.AddWithValue("@UserRole", roles);
                cmd.Parameters.AddWithValue("@Module", (object)module ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ActionType", (object)actionType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EntityName", (object)entityName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EntityId", (object)entityId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", (object)description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IPAddress", (object)ip ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@BrowserInfo", (object)browser ?? DBNull.Value);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch
            {
                // Audit logging is best-effort only.
            }
        }

        public static string GetClientIp(HttpContext context)
        {
            try
            {
                if (context == null) return string.Empty;

                string forwarded = context.Request?.Headers["X-Forwarded-For"].ToString();
                if (!string.IsNullOrWhiteSpace(forwarded))
                {
                    // X-Forwarded-For can contain a chain: client, proxy1, proxy2
                    return forwarded.Split(',')[0].Trim();
                }

                string realIp = context.Request?.Headers["X-Real-IP"].ToString();
                if (!string.IsNullOrWhiteSpace(realIp)) return realIp.Trim();

                return context.Connection?.RemoteIpAddress?.ToString() ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        public DataTable GetLogs(int schoolId, string search, string actionType, string fromDate, string toDate, int take)
        {
            var dt = new DataTable();
            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(@"
                    SELECT TOP (@Take)
                        Id, UserEmail, UserRole, Module, ActionType, EntityName, EntityId,
                        Description, IPAddress, BrowserInfo,
                        CONVERT(VARCHAR(19), CreatedDate, 120) AS CreatedDate
                    FROM ActivityLog
                    WHERE SchoolID = @SchoolID
                      AND (@Search = '' OR UserEmail LIKE '%' + @Search + '%'
                           OR Description LIKE '%' + @Search + '%'
                           OR IPAddress LIKE '%' + @Search + '%'
                           OR EntityName LIKE '%' + @Search + '%')
                      AND (@ActionType = '' OR ActionType = @ActionType)
                      AND (@FromDate IS NULL OR CreatedDate >= @FromDate)
                      AND (@ToDate IS NULL OR CreatedDate < DATEADD(DAY, 1, @ToDate))
                    ORDER BY Id DESC", con);
                cmd.Parameters.AddWithValue("@Take", take <= 0 ? 500 : Math.Min(take, 2000));
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                cmd.Parameters.AddWithValue("@Search", (object)(search ?? string.Empty));
                cmd.Parameters.AddWithValue("@ActionType", (object)(actionType ?? string.Empty));
                var fromParam = cmd.Parameters.Add("@FromDate", SqlDbType.DateTime);
                fromParam.Value = ParseDate(fromDate);
                var toParam = cmd.Parameters.Add("@ToDate", SqlDbType.DateTime);
                toParam.Value = ParseDate(toDate);
                con.Open();
                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch
            {
                // Return empty table on failure; page will show "no records".
            }
            return dt;
        }

        private static object ParseDate(string value)
        {
            if (DateTime.TryParse(value, out DateTime parsed)) return parsed.Date;
            return DBNull.Value;
        }

        // ============================================================
        // Student inactive request / approval
        // ============================================================

        public int CreateInactiveRequest(int admissionId, int schoolId, string reason, string authorityName,
                                         string authorityDesignation, string requestedBy, string requestedRole, string ip)
        {
            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(@"
                    IF EXISTS (SELECT 1 FROM StudentInactiveRequest
                               WHERE AdmissionID = @AdmissionID AND SchoolID = @SchoolID AND Status = 'Pending')
                    BEGIN
                        SELECT 0;
                        RETURN;
                    END

                    INSERT INTO StudentInactiveRequest
                        (AdmissionID, SchoolID, Reason, AuthorityName, AuthorityDesignation,
                         RequestedBy, RequestedRole, RequestedIP, RequestedDate, Status)
                    VALUES
                        (@AdmissionID, @SchoolID, @Reason, @AuthorityName, @AuthorityDesignation,
                         @RequestedBy, @RequestedRole, @RequestedIP, GETDATE(), 'Pending');

                    SELECT CAST(SCOPE_IDENTITY() AS INT);", con);
                cmd.Parameters.AddWithValue("@AdmissionID", admissionId);
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                cmd.Parameters.AddWithValue("@Reason", (object)reason ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AuthorityName", (object)authorityName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AuthorityDesignation", (object)authorityDesignation ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RequestedBy", (object)requestedBy ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RequestedRole", (object)requestedRole ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RequestedIP", (object)ip ?? DBNull.Value);
                con.Open();
                object result = cmd.ExecuteScalar();
                return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
            }
            catch
            {
                return -1;
            }
        }

        public DataTable GetPendingInactiveRequests(int schoolId)
        {
            var dt = new DataTable();
            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(@"
                    SELECT
                        r.Id, r.AdmissionID, r.Reason, r.AuthorityName, r.AuthorityDesignation,
                        r.RequestedBy, r.RequestedRole, r.RequestedIP,
                        CONVERT(VARCHAR(19), r.RequestedDate, 120) AS RequestedDate,
                        a.AdmissionNumber,
                        LTRIM(RTRIM(ISNULL(s.FirstName, '') + ' ' + ISNULL(s.MiddleName, '') + ' ' + ISNULL(s.LastName, ''))) AS StudentName,
                        ISNULL(c.ClassName, '') AS ClassName,
                        ISNULL(sec.SectionName, '') AS SectionName
                    FROM StudentInactiveRequest r
                    LEFT JOIN AdmissionDetails a ON a.AdmissionID = r.AdmissionID
                    LEFT JOIN StudentDetails s ON s.StudentID = a.StudentID
                    LEFT JOIN Class c ON c.classId = a.Class
                    LEFT JOIN Section sec ON sec.SectionID = a.Section
                    WHERE r.SchoolID = @SchoolID AND r.Status = 'Pending'
                    ORDER BY r.Id DESC", con);
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                con.Open();
                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch { }
            return dt;
        }

        public DataRow GetInactiveRequest(int requestId, int schoolId)
        {
            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(@"
                    SELECT TOP 1 *
                    FROM StudentInactiveRequest
                    WHERE Id = @Id AND SchoolID = @SchoolID", con);
                cmd.Parameters.AddWithValue("@Id", requestId);
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                var dt = new DataTable();
                con.Open();
                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
            catch
            {
                return null;
            }
        }

        public int GetPendingInactiveCount(int schoolId)
        {
            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(@"
                    SELECT COUNT(*) FROM StudentInactiveRequest
                    WHERE SchoolID = @SchoolID AND Status = 'Pending'", con);
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch { return 0; }
        }

        /// <summary>
        /// Approves or rejects a pending request. Approval also marks the student
        /// inactive. Returns false when the request is missing, already handled,
        /// or when the reviewer has the same role as the requester.
        /// </summary>
        public bool ReviewInactiveRequest(int requestId, int schoolId, bool approve,
                                          string reviewedBy, string reviewedRole, string ip,
                                          string remarks, out string message)
        {
            message = string.Empty;
            try
            {
                using var con = new SqlConnection(ConnectionString);
                con.Open();

                int admissionId = 0;
                string requesterRole = string.Empty;
                string status = string.Empty;

                using (var get = new SqlCommand(@"
                    SELECT AdmissionID, ISNULL(RequestedRole, ''), Status
                    FROM StudentInactiveRequest
                    WHERE Id = @Id AND SchoolID = @SchoolID", con))
                {
                    get.Parameters.AddWithValue("@Id", requestId);
                    get.Parameters.AddWithValue("@SchoolID", schoolId);
                    using var reader = get.ExecuteReader();
                    if (!reader.Read())
                    {
                        message = "The deactivation request was not found.";
                        return false;
                    }
                    admissionId = Convert.ToInt32(reader[0]);
                    requesterRole = reader[1]?.ToString() ?? string.Empty;
                    status = reader[2]?.ToString() ?? string.Empty;
                }

                if (!string.Equals(status, "Pending", StringComparison.OrdinalIgnoreCase))
                {
                    message = "This request has already been reviewed.";
                    return false;
                }

                if (string.Equals(requesterRole, reviewedRole, StringComparison.OrdinalIgnoreCase))
                {
                    message = "A user from a different role must confirm this deactivation request.";
                    return false;
                }

                using var tx = con.BeginTransaction();
                try
                {
                    using (var cmd = new SqlCommand(@"
                        UPDATE StudentInactiveRequest
                        SET Status = @Status,
                            ReviewedBy = @ReviewedBy,
                            ReviewedRole = @ReviewedRole,
                            ReviewedIP = @ReviewedIP,
                            ReviewedDate = GETDATE(),
                            ReviewRemarks = @ReviewRemarks
                        WHERE Id = @Id AND SchoolID = @SchoolID AND Status = 'Pending'", con, tx))
                    {
                        cmd.Parameters.AddWithValue("@Status", approve ? "Approved" : "Rejected");
                        cmd.Parameters.AddWithValue("@ReviewedBy", (object)reviewedBy ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ReviewedRole", (object)reviewedRole ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ReviewedIP", (object)ip ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ReviewRemarks", (object)remarks ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Id", requestId);
                        cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            tx.Rollback();
                            message = "This request has already been reviewed.";
                            return false;
                        }
                    }

                    if (approve)
                    {
                        using var upd = new SqlCommand(@"
                            UPDATE AdmissionDetails
                            SET IsActive = 0,
                                Status = 0,
                                UpdatedBy = @ReviewedBy,
                                UpdatedDate = GETDATE()
                            WHERE AdmissionID = @AdmissionID AND SchoolID = @SchoolID", con, tx);
                        upd.Parameters.AddWithValue("@AdmissionID", admissionId);
                        upd.Parameters.AddWithValue("@SchoolID", schoolId);
                        upd.Parameters.AddWithValue("@ReviewedBy", (object)reviewedBy ?? DBNull.Value);
                        upd.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }

                message = approve
                    ? "Deactivation confirmed. The student is now inactive."
                    : "Deactivation request rejected. The student remains active.";
                return true;
            }
            catch (Exception ex)
            {
                message = "Unable to review the request: " + ex.Message;
                return false;
            }
        }

        public void CancelPendingRequestsForStudent(int admissionId, int schoolId, string user)
        {
            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(@"
                    UPDATE StudentInactiveRequest
                    SET Status = 'Cancelled',
                        ReviewedBy = @User,
                        ReviewedDate = GETDATE(),
                        ReviewRemarks = 'Student was re-activated.'
                    WHERE AdmissionID = @AdmissionID AND SchoolID = @SchoolID AND Status = 'Pending'", con);
                cmd.Parameters.AddWithValue("@AdmissionID", admissionId);
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                cmd.Parameters.AddWithValue("@User", (object)user ?? DBNull.Value);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch { }
        }
    }
}
