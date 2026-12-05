using ERPSolutions.Models;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace ERPSolutions.DAL
{
    /// <summary>
    /// Fee Due Reminder: settings storage, due-students query and the
    /// monthly reminder email sending (used by the scheduled job and the
    /// "Send Now" button on Common Masters > Fee Due Reminder).
    /// </summary>
    public class FeeReminderDAL
    {
        public IConfigurationRoot GetConnection()
        {
            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appSettings.json").Build();
            return builder;
        }

        // ================= SETTINGS =================

        public FeeDueReminderSettingVM GetSetting()
        {
            var vm = new FeeDueReminderSettingVM();
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("SELECT TOP 1 IsEnabled, DayOfMonth, LastRunDate, LastRunSummary FROM FeeDueReminderSetting ORDER BY Id", con);
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        vm.IsEnabled = dr["IsEnabled"] != DBNull.Value && Convert.ToBoolean(dr["IsEnabled"]);
                        vm.DayOfMonth = dr["DayOfMonth"] == DBNull.Value ? 15 : Convert.ToInt32(dr["DayOfMonth"]);
                        vm.LastRunDate = dr["LastRunDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["LastRunDate"]);
                        vm.LastRunSummary = dr["LastRunSummary"] == DBNull.Value ? null : dr["LastRunSummary"].ToString();
                    }
                }
            }
            return vm;
        }

        public bool SaveSetting(FeeDueReminderSettingVM vm, string updatedBy)
        {
            try
            {
                int day = vm.DayOfMonth < 1 ? 1 : (vm.DayOfMonth > 28 ? 28 : vm.DayOfMonth);
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"
                        UPDATE FeeDueReminderSetting
                           SET IsEnabled = @enabled, DayOfMonth = @day, UpdatedBy = @by, UpdatedDate = GETDATE()", con);
                    cmd.Parameters.AddWithValue("@enabled", vm.IsEnabled);
                    cmd.Parameters.AddWithValue("@day", day);
                    cmd.Parameters.AddWithValue("@by", (object)updatedBy ?? DBNull.Value);
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                    {
                        cmd = new SqlCommand(@"
                            INSERT INTO FeeDueReminderSetting (IsEnabled, DayOfMonth, UpdatedBy, UpdatedDate)
                            VALUES (@enabled, @day, @by, GETDATE())", con);
                        cmd.Parameters.AddWithValue("@enabled", vm.IsEnabled);
                        cmd.Parameters.AddWithValue("@day", day);
                        cmd.Parameters.AddWithValue("@by", (object)updatedBy ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void MarkRan(string summary)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"
                        UPDATE FeeDueReminderSetting
                           SET LastRunDate = GETDATE(), LastRunSummary = @summary", con);
                    cmd.Parameters.AddWithValue("@summary", (object)summary ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
            catch { /* never fail the run because of bookkeeping */ }
        }

        // ================= DUE STUDENTS =================

        /// <summary>
        /// Students of one school+session whose total due (fee structure minus
        /// payments) is > 0 and who have at least one parent email.
        /// Mirrors the Dues Fees page logic, including the RTE tuition exemption.
        /// </summary>
        public List<FeeDueStudentVM> GetDueStudents(int schoolId, int sessionId)
        {
            var list = new List<FeeDueStudentVM>();
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                string sql = @"
                    WITH Struct AS (
                        SELECT d.ClassId, d.FeeTypeId, d.MonthId, SUM(d.Amount) AS Amount
                        FROM Fees_FeeStructureWizardDetail d
                        WHERE d.IsDeleted = 0 AND d.IsActive = 1
                          AND d.AcademicSessionId = @sessionId
                          AND d.SchoolId = @schoolId
                        GROUP BY d.ClassId, d.FeeTypeId, d.MonthId
                    ),
                    Paid AS (
                        SELECT p.StudentId, p.FeeTypeId, p.MonthId, SUM(p.AmountPaid) AS Paid
                        FROM Fees_StudentMonthlyPayment p
                        WHERE p.AcademicSessionId = @sessionId AND ISNULL(p.IsCancelled, 0) = 0
                        GROUP BY p.StudentId, p.FeeTypeId, p.MonthId
                    ),
                    StudentDues AS (
                        SELECT A.StudentID,
                               SUM(CASE WHEN stu.RTE_Student = 1 AND fh.HeadName LIKE '%tuition%' THEN 0
                                        ELSE ISNULL(st.Amount, 0) END) AS TotalFee,
                               SUM(CASE WHEN stu.RTE_Student = 1 AND fh.HeadName LIKE '%tuition%' THEN 0
                                        ELSE ISNULL(pd.Paid, 0) END) AS TotalPaid,
                               COUNT(DISTINCT CASE WHEN (CASE WHEN stu.RTE_Student = 1 AND fh.HeadName LIKE '%tuition%' THEN 0
                                                              ELSE ISNULL(st.Amount, 0) END) - ISNULL(pd.Paid, 0) > 0.01
                                                   THEN st.MonthId END) AS PendingMonths
                        FROM Struct st
                        INNER JOIN AdmissionDetails A ON A.Class = st.ClassId
                                                     AND A.Session = @sessionId
                                                     AND A.Status = 1
                                                     AND ISNULL(A.IsActive, 0) = 1
                                                     AND A.SchoolID = @schoolId
                        INNER JOIN StudentDetails stu ON stu.StudentID = A.StudentID
                        LEFT JOIN Paid pd ON pd.StudentId = A.StudentID AND pd.FeeTypeId = st.FeeTypeId AND pd.MonthId = st.MonthId
                        LEFT JOIN Tbl_FeeHeadDetails fh ON fh.HeadId = st.FeeTypeId
                        GROUP BY A.StudentID
                    )
                    SELECT sd.StudentID,
                           sd.TotalFee - sd.TotalPaid AS DueAmount,
                           sd.PendingMonths,
                           stu.FirstName + ' ' + ISNULL(stu.LastName, '') AS StudentName,
                           A.AdmissionNumber,
                           ISNULL(c.ClassName, '') AS ClassName,
                           ISNULL(sec.SectionName, ISNULL(c.ClassSectionName, '')) AS SectionName,
                           p.F_Email, p.M_Email
                    FROM StudentDues sd
                    INNER JOIN StudentDetails stu ON stu.StudentID = sd.StudentID
                    INNER JOIN AdmissionDetails A ON A.StudentID = sd.StudentID AND A.Session = @sessionId
                    LEFT JOIN [Class] c ON A.Class = c.ClassId
                    LEFT JOIN Section sec ON A.Section = sec.SectionId
                    LEFT JOIN ParentDetails p ON stu.ParentID = p.ParentID
                    WHERE sd.TotalFee - sd.TotalPaid > 0.01
                      AND (NULLIF(LTRIM(RTRIM(ISNULL(p.F_Email, ''))), '') IS NOT NULL
                           OR NULLIF(LTRIM(RTRIM(ISNULL(p.M_Email, ''))), '') IS NOT NULL)";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@sessionId", sessionId);
                cmd.Parameters.AddWithValue("@schoolId", schoolId);
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new FeeDueStudentVM
                        {
                            StudentId = Convert.ToInt32(dr["StudentID"]),
                            StudentName = dr["StudentName"].ToString(),
                            AdmissionNo = dr["AdmissionNumber"] == DBNull.Value ? "" : dr["AdmissionNumber"].ToString(),
                            ClassName = dr["ClassName"].ToString(),
                            SectionName = dr["SectionName"].ToString(),
                            DueAmount = dr["DueAmount"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["DueAmount"]),
                            PendingMonths = dr["PendingMonths"] == DBNull.Value ? 0 : Convert.ToInt32(dr["PendingMonths"]),
                            FatherEmail = dr["F_Email"] == DBNull.Value ? null : dr["F_Email"].ToString().Trim(),
                            MotherEmail = dr["M_Email"] == DBNull.Value ? null : dr["M_Email"].ToString().Trim()
                        });
                    }
                }
            }
            return list;
        }

        private string GetSchoolName(int schoolId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("SELECT TOP 1 SchoolName FROM SchoolMasterData WHERE schoolid = @id", con);
                    cmd.Parameters.AddWithValue("@id", schoolId);
                    con.Open();
                    object v = cmd.ExecuteScalar();
                    return v == null || v == DBNull.Value ? "School" : v.ToString();
                }
            }
            catch { return "School"; }
        }

        // ================= EMAIL SENDING =================

        private static string FormatAmount(decimal amount)
        {
            var ci = new CultureInfo("en-IN");
            return amount == decimal.Truncate(amount) ? amount.ToString("N0", ci) : amount.ToString("N2", ci);
        }

        private string BuildEmailBody(string schoolName, FeeDueStudentVM s)
        {
            var sb = new StringBuilder();
            sb.Append("<div style=\"font-family:Arial,Helvetica,sans-serif;font-size:14px;color:#333;max-width:600px;\">");
            sb.Append("<h2 style=\"color:#1a73e8;margin:0 0 4px 0;\">").Append(Esc(schoolName)).Append("</h2>");
            sb.Append("<p style=\"margin:0 0 16px 0;color:#777;\">Fee Due Reminder &ndash; ").Append(DateTime.Now.ToString("dd-MMM-yyyy")).Append("</p>");
            sb.Append("<p>Dear Parent,</p>");
            sb.Append("<p>This is a gentle reminder that the school fees of your ward are pending. The details are:</p>");
            sb.Append("<table cellpadding=\"6\" style=\"border-collapse:collapse;font-size:14px;\">");
            sb.Append("<tr><td style=\"color:#777;\">Student Name</td><td><strong>").Append(Esc(s.StudentName)).Append("</strong></td></tr>");
            if (!string.IsNullOrWhiteSpace(s.AdmissionNo))
                sb.Append("<tr><td style=\"color:#777;\">Admission No.</td><td>").Append(Esc(s.AdmissionNo)).Append("</td></tr>");
            sb.Append("<tr><td style=\"color:#777;\">Class / Section</td><td>").Append(Esc(s.ClassName))
               .Append(string.IsNullOrWhiteSpace(s.SectionName) ? "" : " / " + Esc(s.SectionName)).Append("</td></tr>");
            sb.Append("<tr><td style=\"color:#777;\">Pending Month(s)</td><td>").Append(s.PendingMonths).Append("</td></tr>");
            sb.Append("<tr><td style=\"color:#777;\">Total Due</td><td style=\"font-size:16px;\"><strong style=\"color:#d93025;\">&#8377;")
               .Append(FormatAmount(s.DueAmount)).Append("</strong></td></tr>");
            sb.Append("</table>");
            sb.Append("<p style=\"margin-top:16px;\">Kindly clear the dues at the earliest. If you have already paid, please ignore this email.</p>");
            sb.Append("<p style=\"margin-top:24px;\">Regards,<br/><strong>").Append(Esc(schoolName)).Append("</strong><br/>");
            sb.Append("<span style=\"color:#999;font-size:12px;\">(Automated message from the school fee management system)</span></p>");
            sb.Append("</div>");
            return sb.ToString();
        }

        private static string Esc(string text)
        {
            return string.IsNullOrEmpty(text) ? "" : System.Net.WebUtility.HtmlEncode(text);
        }

        /// <summary>
        /// Sends the reminder emails for every school (current session).
        /// force=true bypasses the enabled/day checks (used by "Send Now");
        /// scheduled runs only fire on the configured day and mark LastRunDate.
        /// Returns a human-readable summary.
        /// </summary>
        public string SendDueFeeReminderEmails(IEmailSender sender, bool force)
        {
            var setting = GetSetting();
            DateTime today = DateTime.Today;

            if (!force)
            {
                if (!setting.IsEnabled) return "Feature is disabled.";
                if (setting.DayOfMonth < 1 || setting.DayOfMonth > 28) return "Invalid day of month configured.";
                var target = new DateTime(today.Year, today.Month, setting.DayOfMonth);
                if (today < target) return "Not the reminder day yet (scheduled on day " + setting.DayOfMonth + ").";
                if (setting.LastRunDate.HasValue && setting.LastRunDate.Value.Date >= target)
                    return "Already sent for this month on " + setting.LastRunDate.Value.ToString("dd-MMM-yyyy HH:mm") + ".";
            }

            TransportDAL td = new TransportDAL();
            int totalSent = 0, totalSkipped = 0, totalFailed = 0;
            var errors = new List<string>();

            foreach (int schoolId in td.GetAllSchoolIds())
            {
                int sessionId = td.GetSchoolCurrentSessionId(schoolId);
                if (sessionId <= 0) continue;

                string schoolName = GetSchoolName(schoolId);
                var students = GetDueStudents(schoolId, sessionId);

                foreach (var s in students)
                {
                    var recipients = new List<string>();
                    if (!string.IsNullOrWhiteSpace(s.FatherEmail)) recipients.Add(s.FatherEmail);
                    if (!string.IsNullOrWhiteSpace(s.MotherEmail) && !recipients.Contains(s.MotherEmail, StringComparer.OrdinalIgnoreCase)) recipients.Add(s.MotherEmail);
                    if (recipients.Count == 0) { totalSkipped++; continue; }

                    string subject = "Fee Due Reminder - " + schoolName + (string.IsNullOrWhiteSpace(s.StudentName) ? "" : " (" + s.StudentName + ")");
                    string body = BuildEmailBody(schoolName, s);

                    foreach (var email in recipients)
                    {
                        try
                        {
                            sender.SendEmailAsync(email, subject, body).GetAwaiter().GetResult();
                            totalSent++;
                        }
                        catch (Exception ex)
                        {
                            totalFailed++;
                            if (errors.Count < 5) errors.Add(email + ": " + ex.Message);
                        }
                    }
                }
            }

            string summary = totalSent + " email(s) sent, " + totalSkipped + " student(s) skipped (no parent email), " + totalFailed + " failed."
                           + (errors.Count > 0 ? " Errors: " + string.Join(" | ", errors) : "");

            if (!force) MarkRan(summary);
            return summary;
        }
    }
}
