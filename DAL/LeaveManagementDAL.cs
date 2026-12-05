using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using System.Globalization;
using System.IO;

namespace ERPSolutions.DAL
{
    /// <summary>
    /// Leave management data access: holidays, leave types and staff leaves.
    ///
    /// Every delete is a soft delete (IsDeleted = 1) so the administrator can
    /// still open the record and see who removed it and when. Nothing in these
    /// tables is ever physically removed.
    /// </summary>
    public class LeaveManagementDAL
    {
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

        /// <summary>True when the user holds the Admin, SuperAdmin or Principal role.</summary>
        public bool IsLeaveAdmin(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId)) return false;
            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(@"
                    SELECT COUNT(1)
                    FROM AspNetUserRoles ur
                    INNER JOIN AspNetRoles r ON r.Id = ur.RoleId
                    WHERE ur.UserId = @UserId AND r.Name IN ('Admin', 'SuperAdmin', 'Principal')", con);
                cmd.Parameters.AddWithValue("@UserId", userId);
                con.Open();
                object value = cmd.ExecuteScalar();
                return value != null && value != DBNull.Value && Convert.ToInt32(value) > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[IsLeaveAdmin] " + ex.Message);
                return false;
            }
        }

        private static string DescribeError(Exception ex)
        {
            if (ex is SqlException sqlEx && sqlEx.Number == 208)
                return "The leave management tables are missing. Please run SqlScripts/LeaveManagement_Setup.sql on the database.";
            string inner = ex.InnerException != null ? " | Inner: " + ex.InnerException.Message : "";
            return ex.Message + inner;
        }

        // ====================================================================
        // Holidays
        // ====================================================================
        public DataTable GetHolidays(int schoolId, int year, int month, string search, int showDeleted, out string error)
        {
            DataTable dt = new DataTable();
            error = "";
            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(@"
                    SELECT HolidayID, HolidayName,
                           CONVERT(VARCHAR(10), HolidayDate, 105) AS HolidayDate,
                           CONVERT(VARCHAR(10), HolidayDate, 23)  AS HolidayDateISO,
                           ISNULL(HolidayType, '') AS HolidayType,
                           ISNULL(Description, '') AS Description,
                           CASE WHEN IsDeleted = 1 THEN 'Deleted' ELSE 'Active' END AS RecordState,
                           ISNULL(DeletedBy, '') AS DeletedBy,
                           CASE WHEN DeletedOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), DeletedOn, 120) END AS DeletedOn,
                           ISNULL(EnteredBy, '') AS EnteredBy,
                           CONVERT(VARCHAR(19), EnteredOn, 120) AS EnteredOn,
                           ISNULL(UpdatedBy, '') AS UpdatedBy,
                           CASE WHEN UpdatedOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), UpdatedOn, 120) END AS UpdatedOn
                    FROM HolidayMaster
                    WHERE SchoolID = @SchoolID
                      AND (@ShowDeleted = -1 OR IsDeleted = @ShowDeleted)
                      AND (@Year = 0 OR YEAR(HolidayDate) = @Year)
                      AND (@Month = 0 OR MONTH(HolidayDate) = @Month)
                      AND (@Search = '' OR HolidayName LIKE @Like OR ISNULL(Description, '') LIKE @Like)
                    ORDER BY HolidayDate DESC", con);
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                cmd.Parameters.AddWithValue("@Year", year);
                cmd.Parameters.AddWithValue("@Month", month);
                cmd.Parameters.AddWithValue("@ShowDeleted", showDeleted);
                cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? "" : search.Trim());
                cmd.Parameters.AddWithValue("@Like", "%" + (search ?? "").Trim() + "%");
                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[GetHolidays] " + ex.Message);
                error = DescribeError(ex);
            }
            return dt;
        }

        public void SaveHoliday(int holidayId, int schoolId, string name, string holidayDate, string holidayType,
                                string description, string userEmail, out int result, out string message)
        {
            result = 0;
            message = "";
            name = (name ?? "").Trim();
            if (name.Length == 0)
            {
                message = "Please enter the holiday name.";
                return;
            }
            if (name.Length > 200) name = name.Substring(0, 200);

            if (!DateTime.TryParse(holidayDate, ci, DateTimeStyles.None, out DateTime date))
            {
                message = "Please select a valid holiday date.";
                return;
            }

            description = (description ?? "").Trim();
            if (description.Length > 500) description = description.Substring(0, 500);
            holidayType = (holidayType ?? "").Trim();
            if (holidayType.Length > 50) holidayType = holidayType.Substring(0, 50);

            try
            {
                using var con = new SqlConnection(ConnectionString);
                con.Open();

                if (holidayId > 0)
                {
                    using var cmd = new SqlCommand(@"
                        UPDATE HolidayMaster
                        SET HolidayName = @Name, HolidayDate = @Date, HolidayType = @Type,
                            Description = @Description, UpdatedBy = @User, UpdatedOn = GETDATE()
                        WHERE HolidayID = @Id AND SchoolID = @SchoolID AND IsDeleted = 0", con);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Date", date.Date);
                    cmd.Parameters.AddWithValue("@Type", holidayType.Length == 0 ? (object)DBNull.Value : holidayType);
                    cmd.Parameters.AddWithValue("@Description", description.Length == 0 ? (object)DBNull.Value : description);
                    cmd.Parameters.AddWithValue("@User", (object)userEmail ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Id", holidayId);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        message = "This holiday was not found - it may already be deleted.";
                        return;
                    }
                    result = 1;
                    message = "Holiday updated successfully.";
                }
                else
                {
                    using var cmd = new SqlCommand(@"
                        INSERT INTO HolidayMaster
                            (SchoolID, HolidayName, HolidayDate, HolidayType, Description, IsDeleted, EnteredBy, EnteredOn)
                        VALUES
                            (@SchoolID, @Name, @Date, @Type, @Description, 0, @User, GETDATE());
                        SELECT CAST(SCOPE_IDENTITY() AS INT);", con);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Date", date.Date);
                    cmd.Parameters.AddWithValue("@Type", holidayType.Length == 0 ? (object)DBNull.Value : holidayType);
                    cmd.Parameters.AddWithValue("@Description", description.Length == 0 ? (object)DBNull.Value : description);
                    cmd.Parameters.AddWithValue("@User", (object)userEmail ?? DBNull.Value);
                    result = Convert.ToInt32(cmd.ExecuteScalar());
                    message = "Holiday saved successfully.";
                }
            }
            catch (Exception ex)
            {
                result = 0;
                message = "Unable to save the holiday. " + DescribeError(ex);
            }
        }

        /// <summary>Soft delete: the holiday is only flagged, never removed.</summary>
        public void DeleteHoliday(int holidayId, int schoolId, string userEmail, out int result, out string message)
        {
            result = 0;
            message = "";
            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(@"
                    UPDATE HolidayMaster
                    SET IsDeleted = 1, DeletedBy = @User, DeletedOn = GETDATE()
                    WHERE HolidayID = @Id AND SchoolID = @SchoolID AND IsDeleted = 0", con);
                cmd.Parameters.AddWithValue("@Id", holidayId);
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                cmd.Parameters.AddWithValue("@User", (object)userEmail ?? DBNull.Value);
                con.Open();
                if (cmd.ExecuteNonQuery() == 0)
                {
                    message = "This holiday was not found - it may already be deleted.";
                    return;
                }
                result = 1;
                message = "Holiday removed from the calendar. It stays available in the deleted records view.";
            }
            catch (Exception ex)
            {
                message = "Unable to delete the holiday. " + DescribeError(ex);
            }
        }

        // ====================================================================
        // Leave types
        // ====================================================================
        public DataTable GetLeaveTypes(int schoolId, int showDeleted, out string error)
        {
            DataTable dt = new DataTable();
            error = "";
            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(@"
                    SELECT lt.LeaveTypeID, lt.LeaveTypeName, lt.IsPaid,
                           ISNULL(lt.MaxPerYear, 0) AS MaxPerYear,
                           CASE WHEN lt.IsDeleted = 1 THEN 'Deleted' ELSE 'Active' END AS RecordState,
                           ISNULL(lt.DeletedBy, '') AS DeletedBy,
                           CASE WHEN lt.DeletedOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), lt.DeletedOn, 120) END AS DeletedOn,
                           ISNULL(lt.EnteredBy, '') AS EnteredBy,
                           CONVERT(VARCHAR(19), lt.EnteredOn, 120) AS EnteredOn,
                           (SELECT COUNT(1) FROM StaffLeave sl
                             WHERE sl.LeaveTypeID = lt.LeaveTypeID AND sl.IsDeleted = 0) AS UsedCount
                    FROM LeaveTypeMaster lt
                    WHERE lt.SchoolID = @SchoolID
                      AND (@ShowDeleted = -1 OR lt.IsDeleted = @ShowDeleted)
                    ORDER BY lt.LeaveTypeName", con);
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                cmd.Parameters.AddWithValue("@ShowDeleted", showDeleted);
                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[GetLeaveTypes] " + ex.Message);
                error = DescribeError(ex);
            }
            return dt;
        }

        public void SaveLeaveType(int leaveTypeId, int schoolId, string name, bool isPaid, int? maxPerYear,
                                  string userEmail, out int result, out string message)
        {
            result = 0;
            message = "";
            name = (name ?? "").Trim();
            if (name.Length == 0)
            {
                message = "Please enter the leave type name.";
                return;
            }
            if (name.Length > 100) name = name.Substring(0, 100);
            if (maxPerYear.HasValue && maxPerYear.Value < 0)
            {
                message = "Maximum leaves per year cannot be negative.";
                return;
            }

            try
            {
                using var con = new SqlConnection(ConnectionString);
                con.Open();

                // Names must stay unique among the active leave types of a school.
                using (var dup = new SqlCommand(@"
                    SELECT COUNT(1) FROM LeaveTypeMaster
                    WHERE SchoolID = @SchoolID AND IsDeleted = 0
                      AND LOWER(LTRIM(RTRIM(LeaveTypeName))) = LOWER(@Name)
                      AND (@Id = 0 OR LeaveTypeID <> @Id)", con))
                {
                    dup.Parameters.AddWithValue("@SchoolID", schoolId);
                    dup.Parameters.AddWithValue("@Name", name);
                    dup.Parameters.AddWithValue("@Id", leaveTypeId);
                    if (Convert.ToInt32(dup.ExecuteScalar()) > 0)
                    {
                        message = "A leave type with this name already exists.";
                        return;
                    }
                }

                if (leaveTypeId > 0)
                {
                    using var cmd = new SqlCommand(@"
                        UPDATE LeaveTypeMaster
                        SET LeaveTypeName = @Name, IsPaid = @IsPaid, MaxPerYear = @MaxPerYear,
                            UpdatedBy = @User, UpdatedOn = GETDATE()
                        WHERE LeaveTypeID = @Id AND SchoolID = @SchoolID AND IsDeleted = 0", con);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@IsPaid", isPaid);
                    cmd.Parameters.AddWithValue("@MaxPerYear", (object)maxPerYear ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@User", (object)userEmail ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Id", leaveTypeId);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        message = "This leave type was not found - it may already be deleted.";
                        return;
                    }
                    result = 1;
                    message = "Leave type updated successfully.";
                }
                else
                {
                    using var cmd = new SqlCommand(@"
                        INSERT INTO LeaveTypeMaster
                            (SchoolID, LeaveTypeName, IsPaid, MaxPerYear, IsDeleted, EnteredBy, EnteredOn)
                        VALUES
                            (@SchoolID, @Name, @IsPaid, @MaxPerYear, 0, @User, GETDATE());
                        SELECT CAST(SCOPE_IDENTITY() AS INT);", con);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@IsPaid", isPaid);
                    cmd.Parameters.AddWithValue("@MaxPerYear", (object)maxPerYear ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@User", (object)userEmail ?? DBNull.Value);
                    result = Convert.ToInt32(cmd.ExecuteScalar());
                    message = "Leave type saved successfully.";
                }
            }
            catch (Exception ex)
            {
                result = 0;
                message = "Unable to save the leave type. " + DescribeError(ex);
            }
        }

        public void DeleteLeaveType(int leaveTypeId, int schoolId, string userEmail, out int result, out string message)
        {
            result = 0;
            message = "";
            try
            {
                using var con = new SqlConnection(ConnectionString);
                con.Open();

                using (var used = new SqlCommand(@"
                    SELECT COUNT(1) FROM StaffLeave
                    WHERE LeaveTypeID = @Id AND SchoolID = @SchoolID AND IsDeleted = 0", con))
                {
                    used.Parameters.AddWithValue("@Id", leaveTypeId);
                    used.Parameters.AddWithValue("@SchoolID", schoolId);
                    if (Convert.ToInt32(used.ExecuteScalar()) > 0)
                    {
                        message = "This leave type is used by existing leave records and cannot be removed.";
                        return;
                    }
                }

                using var cmd = new SqlCommand(@"
                    UPDATE LeaveTypeMaster
                    SET IsDeleted = 1, DeletedBy = @User, DeletedOn = GETDATE()
                    WHERE LeaveTypeID = @Id AND SchoolID = @SchoolID AND IsDeleted = 0", con);
                cmd.Parameters.AddWithValue("@Id", leaveTypeId);
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                cmd.Parameters.AddWithValue("@User", (object)userEmail ?? DBNull.Value);
                if (cmd.ExecuteNonQuery() == 0)
                {
                    message = "This leave type was not found - it may already be deleted.";
                    return;
                }
                result = 1;
                message = "Leave type removed. It stays available in the deleted records view.";
            }
            catch (Exception ex)
            {
                message = "Unable to delete the leave type. " + DescribeError(ex);
            }
        }

        // ====================================================================
        // Staff leaves
        // ====================================================================
        public DataTable GetLeaves(int schoolId, string fromDate, string toDate, string status,
                                   string search, int showDeleted, out string error)
        {
            DataTable dt = new DataTable();
            error = "";

            object fromValue = DateTime.TryParse(fromDate, ci, DateTimeStyles.None, out DateTime parsedFrom)
                ? (object)parsedFrom.Date : DBNull.Value;
            object toValue = DateTime.TryParse(toDate, ci, DateTimeStyles.None, out DateTime parsedTo)
                ? (object)parsedTo.Date : DBNull.Value;

            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(@"
                    SELECT sl.LeaveID,
                           ISNULL(sl.StaffEmail, '') AS StaffEmail,
                           sl.StaffName,
                           ISNULL(sl.LeaveTypeID, 0) AS LeaveTypeID,
                           ISNULL(lt.LeaveTypeName, '') AS LeaveTypeName,
                           CONVERT(VARCHAR(10), sl.FromDate, 105) AS FromDate,
                           CONVERT(VARCHAR(10), sl.ToDate, 105)    AS ToDate,
                           CONVERT(VARCHAR(10), sl.FromDate, 23)   AS FromDateISO,
                           CONVERT(VARCHAR(10), sl.ToDate, 23)     AS ToDateISO,
                           sl.TotalDays,
                           ISNULL(sl.Reason, '') AS Reason,
                           ISNULL(sl.Status, '') AS Status,
                           ISNULL(sl.Remarks, '') AS Remarks,
                           CASE WHEN sl.IsDeleted = 1 THEN 'Deleted' ELSE 'Active' END AS RecordState,
                           ISNULL(sl.DeletedBy, '') AS DeletedBy,
                           CASE WHEN sl.DeletedOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), sl.DeletedOn, 120) END AS DeletedOn,
                           ISNULL(sl.EnteredBy, '') AS EnteredBy,
                           CONVERT(VARCHAR(19), sl.EnteredOn, 120) AS EnteredOn
                    FROM StaffLeave sl
                    LEFT JOIN LeaveTypeMaster lt ON lt.LeaveTypeID = sl.LeaveTypeID
                    WHERE sl.SchoolID = @SchoolID
                      AND (@ShowDeleted = -1 OR sl.IsDeleted = @ShowDeleted)
                      AND (@From IS NULL OR sl.ToDate >= @From)
                      AND (@To IS NULL OR sl.FromDate <= @To)
                      AND (@Status = '' OR sl.Status = @Status)
                      AND (@Search = ''
                           OR sl.StaffName LIKE @Like
                           OR ISNULL(sl.StaffEmail, '') LIKE @Like
                           OR ISNULL(sl.Reason, '') LIKE @Like
                           OR ISNULL(lt.LeaveTypeName, '') LIKE @Like)
                    ORDER BY sl.FromDate DESC, sl.LeaveID DESC", con);
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                cmd.Parameters.Add("@From", SqlDbType.DateTime).Value = fromValue;
                cmd.Parameters.Add("@To", SqlDbType.DateTime).Value = toValue;
                cmd.Parameters.AddWithValue("@Status", string.IsNullOrWhiteSpace(status) ? "" : status.Trim());
                cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? "" : search.Trim());
                cmd.Parameters.AddWithValue("@Like", "%" + (search ?? "").Trim() + "%");
                cmd.Parameters.AddWithValue("@ShowDeleted", showDeleted);
                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[GetLeaves] " + ex.Message);
                error = DescribeError(ex);
            }
            return dt;
        }

        public void SaveLeave(int leaveId, int schoolId, string staffEmail, string staffName, int? leaveTypeId,
                              string fromDate, string toDate, string reason, string status, string remarks,
                              string userEmail, out int result, out string message)
        {
            result = 0;
            message = "";
            staffName = (staffName ?? "").Trim();
            if (staffName.Length == 0)
            {
                message = "Please select or enter the staff member.";
                return;
            }
            if (staffName.Length > 200) staffName = staffName.Substring(0, 200);

            if (!DateTime.TryParse(fromDate, ci, DateTimeStyles.None, out DateTime from))
            {
                message = "Please select a valid leave start date.";
                return;
            }
            if (!DateTime.TryParse(toDate, ci, DateTimeStyles.None, out DateTime to))
            {
                message = "Please select a valid leave end date.";
                return;
            }
            if (to.Date < from.Date)
            {
                message = "The leave end date cannot be before the start date.";
                return;
            }

            int totalDays = (to.Date - from.Date).Days + 1;

            reason = (reason ?? "").Trim();
            if (reason.Length > 500) reason = reason.Substring(0, 500);
            remarks = (remarks ?? "").Trim();
            if (remarks.Length > 500) remarks = remarks.Substring(0, 500);
            status = string.IsNullOrWhiteSpace(status) ? "Approved" : status.Trim();
            if (status.Length > 20) status = status.Substring(0, 20);

            try
            {
                using var con = new SqlConnection(ConnectionString);
                con.Open();

                // Two active leave records for the same staff member may not overlap.
                using (var overlap = new SqlCommand(@"
                    SELECT COUNT(1) FROM StaffLeave
                    WHERE SchoolID = @SchoolID AND IsDeleted = 0
                      AND (StaffEmail = @StaffEmail OR LOWER(StaffName) = LOWER(@StaffName))
                      AND (@Id = 0 OR LeaveID <> @Id)
                      AND FromDate <= @ToDate AND ToDate >= @FromDate", con))
                {
                    overlap.Parameters.AddWithValue("@SchoolID", schoolId);
                    overlap.Parameters.AddWithValue("@StaffEmail", string.IsNullOrWhiteSpace(staffEmail) ? "" : staffEmail.Trim());
                    overlap.Parameters.AddWithValue("@StaffName", staffName);
                    overlap.Parameters.AddWithValue("@Id", leaveId);
                    overlap.Parameters.AddWithValue("@FromDate", from.Date);
                    overlap.Parameters.AddWithValue("@ToDate", to.Date);
                    if (Convert.ToInt32(overlap.ExecuteScalar()) > 0)
                    {
                        message = "This staff member already has a leave record that overlaps these dates.";
                        return;
                    }
                }

                if (leaveId > 0)
                {
                    using var cmd = new SqlCommand(@"
                        UPDATE StaffLeave
                        SET StaffEmail = @StaffEmail, StaffName = @StaffName, LeaveTypeID = @LeaveTypeID,
                            FromDate = @FromDate, ToDate = @ToDate, TotalDays = @TotalDays,
                            Reason = @Reason, Status = @Status, Remarks = @Remarks,
                            UpdatedBy = @User, UpdatedOn = GETDATE()
                        WHERE LeaveID = @Id AND SchoolID = @SchoolID AND IsDeleted = 0", con);
                    BindLeave(cmd, schoolId, staffEmail, staffName, leaveTypeId, from, to, totalDays,
                              reason, status, remarks, userEmail);
                    cmd.Parameters.AddWithValue("@Id", leaveId);
                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        message = "This leave record was not found - it may already be deleted.";
                        return;
                    }
                    result = 1;
                    message = "Leave record updated successfully.";
                }
                else
                {
                    using var cmd = new SqlCommand(@"
                        INSERT INTO StaffLeave
                            (SchoolID, StaffEmail, StaffName, LeaveTypeID, FromDate, ToDate, TotalDays,
                             Reason, Status, Remarks, IsDeleted, EnteredBy, EnteredOn)
                        VALUES
                            (@SchoolID, @StaffEmail, @StaffName, @LeaveTypeID, @FromDate, @ToDate, @TotalDays,
                             @Reason, @Status, @Remarks, 0, @User, GETDATE());
                        SELECT CAST(SCOPE_IDENTITY() AS INT);", con);
                    BindLeave(cmd, schoolId, staffEmail, staffName, leaveTypeId, from, to, totalDays,
                              reason, status, remarks, userEmail);
                    result = Convert.ToInt32(cmd.ExecuteScalar());
                    message = "Leave record saved successfully.";
                }
            }
            catch (Exception ex)
            {
                result = 0;
                message = "Unable to save the leave record. " + DescribeError(ex);
            }
        }

        private static void BindLeave(SqlCommand cmd, int schoolId, string staffEmail, string staffName,
                                      int? leaveTypeId, DateTime from, DateTime to, int totalDays,
                                      string reason, string status, string remarks, string userEmail)
        {
            cmd.Parameters.AddWithValue("@SchoolID", schoolId);
            cmd.Parameters.AddWithValue("@StaffEmail", string.IsNullOrWhiteSpace(staffEmail) ? (object)DBNull.Value : staffEmail.Trim());
            cmd.Parameters.AddWithValue("@StaffName", staffName);
            cmd.Parameters.AddWithValue("@LeaveTypeID", (object)leaveTypeId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FromDate", from.Date);
            cmd.Parameters.AddWithValue("@ToDate", to.Date);
            cmd.Parameters.AddWithValue("@TotalDays", totalDays);
            cmd.Parameters.AddWithValue("@Reason", reason.Length == 0 ? (object)DBNull.Value : reason);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@Remarks", remarks.Length == 0 ? (object)DBNull.Value : remarks);
            cmd.Parameters.AddWithValue("@User", (object)userEmail ?? DBNull.Value);
        }

        public void DeleteLeave(int leaveId, int schoolId, string userEmail, string reason,
                                out int result, out string message)
        {
            result = 0;
            message = "";
            reason = (reason ?? "").Trim();
            if (reason.Length > 500) reason = reason.Substring(0, 500);

            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(@"
                    UPDATE StaffLeave
                    SET IsDeleted = 1,
                        DeletedBy = @User,
                        DeletedOn = GETDATE(),
                        Remarks = CASE WHEN @Reason = '' THEN Remarks
                                       ELSE ISNULL(Remarks + ' | ', '') + 'Deleted: ' + @Reason END
                    WHERE LeaveID = @Id AND SchoolID = @SchoolID AND IsDeleted = 0", con);
                cmd.Parameters.AddWithValue("@Id", leaveId);
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                cmd.Parameters.AddWithValue("@User", (object)userEmail ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Reason", reason);
                con.Open();
                if (cmd.ExecuteNonQuery() == 0)
                {
                    message = "This leave record was not found - it may already be deleted.";
                    return;
                }
                result = 1;
                message = "Leave record removed. It stays available in the deleted records view.";
            }
            catch (Exception ex)
            {
                message = "Unable to delete the leave record. " + DescribeError(ex);
            }
        }

        /// <summary>Staff names for the leave form (any account linked to the school).</summary>
        public DataTable GetStaff(int schoolId, out string error)
        {
            DataTable dt = new DataTable();
            error = "";
            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(@"
                    SELECT DISTINCT
                           u.Id AS StaffId,
                           u.Email AS StaffEmail,
                           COALESCE(NULLIF(LTRIM(RTRIM(ISNULL(d.FirstName, '') + ' ' + ISNULL(d.LastName, ''))), ''),
                                    u.Email, u.UserName) AS StaffName
                    FROM AspNetUsers u
                    LEFT JOIN UserDetails d ON d.userID = u.Id
                    LEFT JOIN UserSetups us ON us.UserId = u.Id
                    WHERE (us.SchoolId = @SchoolID OR EXISTS (SELECT 1 FROM UserSetups x WHERE x.UserId = u.Id AND x.SchoolId = @SchoolID))
                    ORDER BY StaffName", con);
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[GetStaff] " + ex.Message);
                error = DescribeError(ex);
            }
            return dt;
        }

        /// <summary>
        /// Holiday events for the dashboard calendar. Staff leaves are kept off the
        /// dashboard on purpose - they are listed on the Staff Leaves page instead.
        /// eventType stays in the result so the UI can keep styling events.
        /// </summary>
        public DataTable GetCalendarEvents(int schoolId, int year, int month, out string error)
        {
            DataTable dt = new DataTable();
            error = "";
            try
            {
                using var con = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(@"
                    SELECT CONVERT(VARCHAR(10), HolidayDate, 23) AS eventDate,
                           HolidayName AS eventTitle,
                           'Holiday' AS eventType,
                           ISNULL(HolidayType, '') AS eventDetail
                    FROM HolidayMaster
                    WHERE SchoolID = @SchoolID AND IsDeleted = 0
                      AND YEAR(HolidayDate) = @Year AND MONTH(HolidayDate) = @Month

                    ORDER BY eventDate", con);
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                cmd.Parameters.AddWithValue("@Year", year);
                cmd.Parameters.AddWithValue("@Month", month);
                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[GetCalendarEvents] " + ex.Message);
                error = DescribeError(ex);
            }
            return dt;
        }
    }
}
