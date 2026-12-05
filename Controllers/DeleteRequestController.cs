using ERPSolutions.DAL;
using ERPSolutions.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ERPSolutions.Controllers
{
    /// <summary>
    /// Shared deletion-request workflow used by the Enquiry, Registration and
    /// Admission screens.
    ///
    /// Nobody deletes a record directly: a reason is mandatory and the request
    /// stays Pending until an Admin gives the permission. Approval only marks
    /// the record inactive, so the details remain readable in the deletion log.
    /// </summary>
    public class DeleteRequestController : Controller
    {
        readonly DeleteRequestDAL dr = new DeleteRequestDAL();
        readonly HelperDAL SchoolCode = new HelperDAL();
        private readonly IAdminNotificationService _adminNotifier;

        public DeleteRequestController(IAdminNotificationService adminNotifier)
        {
            _adminNotifier = adminNotifier;
        }

        private string UserEmail =>
            ((ClaimsIdentity)User.Identity).FindFirst(ClaimTypes.Email)?.Value ?? "";

        private string UserId =>
            ((ClaimsIdentity)User.Identity).FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";

        /// <summary>Record number + student name for the "reason" modal.</summary>
        [HttpGet]
        public JsonResult Info(string module, int id)
        {
            try
            {
                int schoolId = SchoolCode.getSchoolId(UserEmail);
                string error;
                DataTable dt = dr.GetDeleteInfo(module, id, schoolId, out error);
                if (!string.IsNullOrEmpty(error))
                    return Json(new { success = false, message = error });

                if (dt == null || dt.Rows.Count == 0)
                    return Json(new { success = false, message = "This record was not found - it may already be deleted." });

                DataRow r = dt.Rows[0];
                return Json(new
                {
                    success = true,
                    module = Convert.ToString(r["Module"]),
                    recordId = Convert.ToInt32(r["RecordID"]),
                    recordNo = Convert.ToString(r["RecordNo"]),
                    studentName = Convert.ToString(r["StudentName"]),
                    hasPendingRequest = Convert.ToInt32(r["HasPendingRequest"]) == 1
                });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Unable to load the record details." });
            }
        }

        /// <summary>Saves the reasoned delete request for the admin.</summary>
        [HttpPost]
        public async Task<JsonResult> Request(string module, int id, string reason)
        {
            try
            {
                int schoolId = SchoolCode.getSchoolId(UserEmail);
                int result;
                string message;
                dr.CreateDeleteRequest(module, id, schoolId, UserId, UserEmail, reason, out result, out message);

                if (result > 0)
                {
                    string normalizedModule = DeleteRequestDAL.NormalizeModule(module);
                    ActivityLogDAL.Write(HttpContext, schoolId, "Deletion Request", "Delete Request",
                        normalizedModule, id.ToString(),
                        $"Deletion requested for {normalizedModule} record #{id}. Reason: {reason}");

                    await _adminNotifier.SendApprovalRequestAsync(schoolId,
                        "Delete Request - " + normalizedModule,
                        BuildDeleteSummary(module, id, schoolId, reason), UserEmail);
                }

                return Json(new { success = result > 0, message });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Something went wrong while sending the delete request." });
            }
        }

        /// <summary>Requests of one module ('' = all). Admins see everything.</summary>
        [HttpGet]
        public JsonResult List(string module)
        {
            try
            {
                int schoolId = SchoolCode.getSchoolId(UserEmail);
                bool isAdmin = dr.IsDeleteAdmin(UserId);
                string error;
                DataTable dt = dr.GetDeleteRequests(module, schoolId, UserEmail, isAdmin, out error);
                if (!string.IsNullOrEmpty(error))
                    return Json(new { success = false, message = error, isAdmin, requests = new List<Dictionary<string, object>>() });

                return Json(new { success = true, isAdmin, requests = DataTableToRows(dt) });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Unable to load the delete requests.", requests = new List<Dictionary<string, object>>() });
            }
        }

        /// <summary>Admin permission step: approve (soft delete) or reject.</summary>
        [HttpPost]
        public async Task<ActionResult> Review(int requestId, bool approve, string remarks)
        {
            try
            {
                if (!dr.IsDeleteAdmin(UserId))
                {
                    return new JsonResult(new { success = false, message = "Only an admin can give permission to delete a record." })
                    {
                        StatusCode = StatusCodes.Status403Forbidden
                    };
                }

                int schoolId = SchoolCode.getSchoolId(UserEmail);
                int result;
                string message;
                dr.ReviewDeleteRequest(requestId, approve, UserEmail, remarks, schoolId, out result, out message);

                if (result > 0)
                {
                    ActivityLogDAL.Write(HttpContext, schoolId, "Deletion Request", approve ? "Delete Approved" : "Delete Rejected",
                        "DeleteRequest", requestId.ToString(),
                        approve
                            ? $"Permission granted: the record was removed from the active list. Remarks: {remarks}"
                            : $"Permission refused, the record stays active. Remarks: {remarks}");

                    await _adminNotifier.SendApprovalDecisionAsync(schoolId, "Delete Request", approve,
                        "Deletion request #" + requestId +
                        (string.IsNullOrWhiteSpace(remarks) ? "." : ". Remarks: " + System.Net.WebUtility.HtmlEncode(remarks)),
                        UserEmail);
                }

                return Json(new { success = result > 0, message });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Something went wrong while processing the delete request." });
            }
        }

        /// <summary>Deletion log across modules (admin only).</summary>
        [HttpGet]
        public JsonResult Log(string module, string status, string fromDate, string toDate, string search)
        {
            try
            {
                if (!dr.IsDeleteAdmin(UserId))
                {
                    return new JsonResult(new { success = false, message = "Only an administrator can view the deletion log." })
                    {
                        StatusCode = StatusCodes.Status403Forbidden
                    };
                }

                int schoolId = SchoolCode.getSchoolId(UserEmail);
                string error;
                DataTable dt = dr.GetDeleteLog(schoolId, module, status, fromDate, toDate, search, out error);
                if (!string.IsNullOrEmpty(error))
                    return Json(new { success = false, message = error, requests = new List<Dictionary<string, object>>() });

                return Json(new { success = true, requests = DataTableToRows(dt) });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Unable to load the deletion log.", requests = new List<Dictionary<string, object>>() });
            }
        }

        /// <summary>
        /// Soft-deleted records (all modules or one). Nothing was hard deleted,
        /// so the admin can still read every deleted record with the reason, who
        /// deleted it and when.
        /// </summary>
        [HttpGet]
        public JsonResult Deleted(string module, string search)
        {
            try
            {
                if (!dr.IsDeleteAdmin(UserId))
                {
                    return new JsonResult(new { success = false, message = "Only an administrator can view deleted records." })
                    {
                        StatusCode = StatusCodes.Status403Forbidden
                    };
                }

                int schoolId = SchoolCode.getSchoolId(UserEmail);
                string error;
                DataTable dt = dr.GetDeletedRecords(module, schoolId, search, out error);
                if (!string.IsNullOrEmpty(error))
                    return Json(new { success = false, message = error, records = new List<Dictionary<string, object>>() });

                return Json(new { success = true, records = DataTableToRows(dt) });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Unable to load the deleted records.", records = new List<Dictionary<string, object>>() });
            }
        }

        /// <summary>Archived record details, readable even after the delete.</summary>
        [HttpGet]
        public JsonResult Archived(string module, int id)
        {
            try
            {
                if (!dr.IsDeleteAdmin(UserId))
                {
                    return new JsonResult(new { success = false, message = "Only an administrator can open archived records." })
                    {
                        StatusCode = StatusCodes.Status403Forbidden
                    };
                }

                int schoolId = SchoolCode.getSchoolId(UserEmail);
                string error;
                bool isCore = string.Equals(module, DeleteRequestDAL.ModuleAdmission, StringComparison.OrdinalIgnoreCase)
                           || string.Equals(module, DeleteRequestDAL.ModuleRegistration, StringComparison.OrdinalIgnoreCase)
                           || string.Equals(module, DeleteRequestDAL.ModuleEnquiry, StringComparison.OrdinalIgnoreCase);

                DataTable dt = isCore
                    ? dr.GetArchivedRecord(module, id, schoolId, out error)
                    : dr.GetArchivedArchiveRecord(module, id.ToString(), schoolId, out error);

                if (!string.IsNullOrEmpty(error) || dt == null || dt.Rows.Count == 0)
                    return Json(new { success = false, message = string.IsNullOrEmpty(error) ? "This record was not found." : error });

                return Json(new { success = true, detail = DataTableToRows(dt)[0] });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Unable to load the archived record details." });
            }
        }

        /// <summary>Module names available in the retained deletion archive.</summary>
        [HttpGet]
        public JsonResult Modules()
        {
            try
            {
                if (!dr.IsDeleteAdmin(UserId))
                {
                    return new JsonResult(new { success = false, message = "Only an administrator can view deleted records." })
                    {
                        StatusCode = StatusCodes.Status403Forbidden
                    };
                }

                string error;
                DataTable dt = dr.GetArchivedModules(out error);
                if (!string.IsNullOrEmpty(error))
                    return Json(new { success = false, message = error, modules = new List<string>() });

                var modules = new List<string>();
                foreach (DataRow r in dt.Rows)
                    modules.Add(Convert.ToString(r["Module"]));

                return Json(new { success = true, modules });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Unable to load the module list.", modules = new List<string>() });
            }
        }

        private string BuildDeleteSummary(string module, int id, int schoolId, string reason)
        {
            string summary = "Record #" + id + " of module <strong>" +
                             System.Net.WebUtility.HtmlEncode(DeleteRequestDAL.NormalizeModule(module)) + "</strong>.";
            try
            {
                DataTable dt = dr.GetDeleteInfo(module, id, schoolId, out string error);
                if (string.IsNullOrEmpty(error) && dt != null && dt.Rows.Count > 0)
                {
                    string recordNo = Convert.ToString(dt.Rows[0]["RecordNo"]);
                    string studentName = Convert.ToString(dt.Rows[0]["StudentName"]);
                    if (!string.IsNullOrWhiteSpace(recordNo))
                        summary = "Record <strong>" + System.Net.WebUtility.HtmlEncode(recordNo) + "</strong> of module <strong>" +
                                  System.Net.WebUtility.HtmlEncode(DeleteRequestDAL.NormalizeModule(module)) + "</strong>.";
                    if (!string.IsNullOrWhiteSpace(studentName))
                        summary += " Student: <strong>" + System.Net.WebUtility.HtmlEncode(studentName) + "</strong>.";
                }
            }
            catch { /* the summary is informative only */ }

            if (!string.IsNullOrWhiteSpace(reason))
                summary += " Reason: " + System.Net.WebUtility.HtmlEncode(reason);
            return summary;
        }

        private static List<Dictionary<string, object>> DataTableToRows(DataTable dt)
        {
            var rows = new List<Dictionary<string, object>>();
            if (dt == null) return rows;

            foreach (DataRow r in dt.Rows)
            {
                var row = new Dictionary<string, object>();
                foreach (DataColumn c in dt.Columns)
                {
                    row[c.ColumnName] = r[c] == DBNull.Value ? null : r[c];
                }
                rows.Add(row);
            }
            return rows;
        }
    }
}
