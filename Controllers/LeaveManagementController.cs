using ERPSolutions.DAL;
using ERPSolutions.Filters;
using ERPSolutions.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;

namespace ERPSolutions.Controllers
{
    /// <summary>
    /// Leave Management (admin): holiday master, leave types and staff leaves.
    ///
    /// Leaves are recorded by the administrator for a staff member. Deleting a
    /// holiday / leave type / leave only flags it as deleted so the record and
    /// the deletion details remain visible in the "Deleted records" filter.
    /// </summary>
    public class LeaveManagementController : BaseController
    {
        readonly LeaveManagementDAL lm = new LeaveManagementDAL();
        readonly HelperDAL SchoolCode = new HelperDAL();

        // ====================================================================
        // Pages
        // ====================================================================
        [CheckPermission]
        public IActionResult Index()
        {
            ViewBag.CanManage = lm.IsLeaveAdmin(GetCurrentUserId());
            ViewBag.LeaveTypes = lm.GetLeaveTypes(CurrentSchoolId(), 0, out _);
            return View();
        }

        [CheckPermission]
        public IActionResult Holidays()
        {
            ViewBag.CanManage = lm.IsLeaveAdmin(GetCurrentUserId());
            return View();
        }

        [CheckPermission]
        public IActionResult LeaveTypes()
        {
            ViewBag.CanManage = lm.IsLeaveAdmin(GetCurrentUserId());
            return View();
        }

        // ====================================================================
        // Holidays
        // ====================================================================
        [HttpGet]
        public JsonResult LoadHolidays(int year = 0, int month = 0, string search = "", int showDeleted = 0)
        {
            string error;
            DataTable dt = lm.GetHolidays(CurrentSchoolId(), year, month, search, showDeleted, out error);
            if (!string.IsNullOrEmpty(error))
                return Json(new { success = false, message = error, data = new List<object>() });
            return Json(new { success = true, data = Rows(dt) });
        }

        [HttpPost]
        public JsonResult SaveHoliday(HolidayMaster model)
        {
            if (!lm.IsLeaveAdmin(GetCurrentUserId()))
                return Json(new { success = false, message = "Only an administrator can manage holidays." });

            int result;
            string message;
            lm.SaveHoliday(model?.HolidayID ?? 0, CurrentSchoolId(), model?.HolidayName, model?.HolidayDate,
                           model?.HolidayType, model?.Description, CurrentUserEmail, out result, out message);

            if (result > 0)
            {
                ActivityLogDAL.Write(HttpContext, CurrentSchoolId(), "Leave Management",
                    model != null && model.HolidayID > 0 ? "Update" : "Create", "Holiday",
                    result.ToString(), $"Holiday '{model?.HolidayName}' saved for {model?.HolidayDate}. {message}");
            }
            return Json(new { success = result > 0, message });
        }

        [HttpPost]
        public JsonResult DeleteHoliday(int id)
        {
            if (!lm.IsLeaveAdmin(GetCurrentUserId()))
                return Json(new { success = false, message = "Only an administrator can delete a holiday." });

            int result;
            string message;
            lm.DeleteHoliday(id, CurrentSchoolId(), CurrentUserEmail, out result, out message);
            if (result > 0)
            {
                ActivityLogDAL.Write(HttpContext, CurrentSchoolId(), "Leave Management", "Delete",
                    "Holiday", id.ToString(), "Holiday soft deleted (record kept for the deleted records view).");
            }
            return Json(new { success = result > 0, message });
        }

        // ====================================================================
        // Leave types
        // ====================================================================
        [HttpGet]
        public JsonResult LoadLeaveTypes(int showDeleted = 0)
        {
            string error;
            DataTable dt = lm.GetLeaveTypes(CurrentSchoolId(), showDeleted, out error);
            if (!string.IsNullOrEmpty(error))
                return Json(new { success = false, message = error, data = new List<object>() });
            return Json(new { success = true, data = Rows(dt) });
        }

        [HttpPost]
        public JsonResult SaveLeaveType(LeaveTypeMaster model)
        {
            if (!lm.IsLeaveAdmin(GetCurrentUserId()))
                return Json(new { success = false, message = "Only an administrator can manage leave types." });

            int result;
            string message;
            lm.SaveLeaveType(model?.LeaveTypeID ?? 0, CurrentSchoolId(), model?.LeaveTypeName,
                             model != null && model.IsPaid, model?.MaxPerYear, CurrentUserEmail,
                             out result, out message);

            if (result > 0)
            {
                ActivityLogDAL.Write(HttpContext, CurrentSchoolId(), "Leave Management",
                    model != null && model.LeaveTypeID > 0 ? "Update" : "Create", "LeaveType",
                    result.ToString(), $"Leave type '{model?.LeaveTypeName}' saved. {message}");
            }
            return Json(new { success = result > 0, message });
        }

        [HttpPost]
        public JsonResult DeleteLeaveType(int id)
        {
            if (!lm.IsLeaveAdmin(GetCurrentUserId()))
                return Json(new { success = false, message = "Only an administrator can delete a leave type." });

            int result;
            string message;
            lm.DeleteLeaveType(id, CurrentSchoolId(), CurrentUserEmail, out result, out message);
            if (result > 0)
            {
                ActivityLogDAL.Write(HttpContext, CurrentSchoolId(), "Leave Management", "Delete",
                    "LeaveType", id.ToString(), "Leave type soft deleted (record kept).");
            }
            return Json(new { success = result > 0, message });
        }

        // ====================================================================
        // Staff leaves
        // ====================================================================
        [HttpGet]
        public JsonResult LoadLeaves(string fromDate = "", string toDate = "", string status = "",
                                     string search = "", int showDeleted = 0)
        {
            string error;
            DataTable dt = lm.GetLeaves(CurrentSchoolId(), fromDate, toDate, status, search, showDeleted, out error);
            if (!string.IsNullOrEmpty(error))
                return Json(new { success = false, message = error, data = new List<object>() });
            return Json(new { success = true, data = Rows(dt) });
        }

        [HttpPost]
        public JsonResult SaveLeave(StaffLeave model)
        {
            if (!lm.IsLeaveAdmin(GetCurrentUserId()))
                return Json(new { success = false, message = "Only an administrator can record leaves." });

            int result;
            string message;
            lm.SaveLeave(model?.LeaveID ?? 0, CurrentSchoolId(), model?.StaffEmail, model?.StaffName,
                         model?.LeaveTypeID, model?.FromDate, model?.ToDate, model?.Reason,
                         model?.Status, model?.Remarks, CurrentUserEmail, out result, out message);

            if (result > 0)
            {
                ActivityLogDAL.Write(HttpContext, CurrentSchoolId(), "Leave Management",
                    model != null && model.LeaveID > 0 ? "Update" : "Create", "StaffLeave",
                    result.ToString(), $"Leave recorded for {model?.StaffName} ({model?.FromDate} to {model?.ToDate}).");
            }
            return Json(new { success = result > 0, message });
        }

        [HttpPost]
        public JsonResult DeleteLeave(int id, string reason)
        {
            try
            {
                if (!lm.IsLeaveAdmin(GetCurrentUserId()))
                    return Json(new { success = false, message = "Only an administrator can delete a leave record." });

                if (id <= 0)
                    return Json(new { success = false, message = "Please pick a leave record to delete." });

                int result;
                string message;
                lm.DeleteLeave(id, CurrentSchoolId(), CurrentUserEmail, reason, out result, out message);
                if (result > 0)
                {
                    // The leave is already deleted at this point - a failure while
                    // writing the audit trail must not turn the request into a 500.
                    try
                    {
                        ActivityLogDAL.Write(HttpContext, CurrentSchoolId(), "Leave Management", "Delete",
                            "StaffLeave", id.ToString(),
                            "Leave record soft deleted. Reason: " + (reason ?? ""));
                    }
                    catch (Exception logEx)
                    {
                        System.Diagnostics.Debug.WriteLine("[DeleteLeave] Activity log failed: " + logEx.Message);
                    }
                }
                return Json(new { success = result > 0, message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Unable to delete the leave record. " + ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetStaff()
        {
            string error;
            DataTable dt = lm.GetStaff(CurrentSchoolId(), out error);
            if (!string.IsNullOrEmpty(error))
                return Json(new { success = false, message = error, data = new List<object>() });
            return Json(new { success = true, data = Rows(dt) });
        }

        // ====================================================================
        // Helpers
        // ====================================================================
        private int CurrentSchoolId()
        {
            return SchoolCode.getSchoolId(CurrentUserEmail ?? "");
        }

        private string CurrentUserEmail => User?.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "";

        private static List<Dictionary<string, object>> Rows(DataTable dt)
        {
            var rows = new List<Dictionary<string, object>>();
            if (dt == null) return rows;
            foreach (DataRow r in dt.Rows)
            {
                var row = new Dictionary<string, object>();
                foreach (DataColumn c in dt.Columns)
                    row[c.ColumnName] = r[c] == DBNull.Value ? null : r[c];
                rows.Add(row);
            }
            return rows;
        }
    }
}
