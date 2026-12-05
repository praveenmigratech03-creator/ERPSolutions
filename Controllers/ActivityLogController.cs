using ERPSolutions.DAL;
using ERPSolutions.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ERPSolutions.Controllers
{
    [Authorize]
    public class ActivityLogController : Controller
    {
        private readonly ActivityLogDAL _activityLog = new ActivityLogDAL();
        private readonly HelperDAL _schoolCode = new HelperDAL();
        private readonly IAdminNotificationService _adminNotifier;

        public ActivityLogController(IAdminNotificationService adminNotifier)
        {
            _adminNotifier = adminNotifier;
        }

        private string CurrentEmail =>
            User?.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;

        private int CurrentSchoolId => _schoolCode.getSchoolId(CurrentEmail);

        private string CurrentRole
        {
            get
            {
                if (User.IsInRole("SuperAdmin") || User.IsInRole("Admin")) return "Admin";
                if (User.IsInRole("Staff")) return "Staff";
                var identity = User.Identity as ClaimsIdentity;
                var role = identity?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
                return string.IsNullOrWhiteSpace(role) ? "User" : role;
            }
        }

        private bool IsAdmin => User.IsInRole("SuperAdmin") || User.IsInRole("Admin");

        private bool CanApproveInactive => IsAdmin || User.IsInRole("Staff");

        // ============================================================
        // Admin activity log
        // ============================================================
        public IActionResult Index()
        {
            if (!IsAdmin) return RedirectToAction("AccessDenied", "Home");
            return View();
        }

        [HttpGet]
        public JsonResult GetLogs(string search = "", string actionType = "", string fromDate = "", string toDate = "", int take = 500)
        {
            if (!IsAdmin) return Json(new List<object>());

            try
            {
                DataTable dt = _activityLog.GetLogs(CurrentSchoolId, search, actionType, fromDate, toDate, take);
                var rows = dt.AsEnumerable()
                    .Select(r => dt.Columns.Cast<DataColumn>()
                        .ToDictionary(c => c.ColumnName, c => r[c] == DBNull.Value ? null : r[c].ToString()))
                    .ToList();
                return Json(rows);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ============================================================
        // Pending deactivation approvals (visible to every role)
        // ============================================================
        public IActionResult InactiveApprovals()
        {
            if (!CanApproveInactive) return RedirectToAction("AccessDenied", "Home");
            return View();
        }

        [HttpGet]
        public JsonResult GetPendingInactiveRequests()
        {
            if (!CanApproveInactive) return Json(new { success = false, message = "You are not allowed to confirm student deactivations." });
            try
            {
                DataTable dt = _activityLog.GetPendingInactiveRequests(CurrentSchoolId);
                var rows = dt.AsEnumerable()
                    .Select(r => dt.Columns.Cast<DataColumn>()
                        .ToDictionary(c => c.ColumnName, c => r[c] == DBNull.Value ? null : r[c].ToString()))
                    .ToList();
                return Json(new { success = true, data = rows, currentRole = CurrentRole });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> ReviewInactiveRequest(int requestId, bool approve, string remarks = "")
        {
            if (!CanApproveInactive) return Json(new { success = false, message = "You are not allowed to confirm student deactivations." });
            try
            {
                int schoolId = CurrentSchoolId;
                string email = CurrentEmail;
                string role = CurrentRole;
                string ip = ActivityLogDAL.GetClientIp(HttpContext);

                var request = _activityLog.GetInactiveRequest(requestId, schoolId);
                if (request == null)
                    return Json(new { success = false, message = "The deactivation request was not found." });

                int admissionId = Convert.ToInt32(request["AdmissionID"]);

                bool ok = _activityLog.ReviewInactiveRequest(requestId, schoolId, approve,
                    email, role, ip, remarks, out string message);

                if (ok)
                {
                    ActivityLogDAL.Write(HttpContext, schoolId, "Student Management",
                        approve ? "Inactive Approved" : "Inactive Rejected",
                        "Student", admissionId.ToString(),
                        $"Deactivation request #{requestId} was {(approve ? "confirmed" : "rejected")} by {email} ({role})." +
                        (string.IsNullOrWhiteSpace(remarks) ? "" : " Remarks: " + remarks));

                    await _adminNotifier.SendApprovalDecisionAsync(schoolId, "Student Deactivation Confirmation", approve,
                        "Deactivation request #" + requestId + " for student (Admission ID " + admissionId + ")." +
                        (string.IsNullOrWhiteSpace(remarks) ? "" : " Remarks: " + System.Net.WebUtility.HtmlEncode(remarks)),
                        email);
                }

                return Json(new { success = ok, message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
