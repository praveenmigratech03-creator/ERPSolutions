// using Amazon.Runtime.Internal;
// using Amazon.S3;
// using Amazon.S3.Transfer;
// using DocumentFormat.OpenXml.Office2010.Excel;
// using DocumentFormat.OpenXml.Office2013.Excel;
// using ERPSolutions.DAL;
// using ERPSolutions.Filters;
// using ERPSolutions.Models;
// using Microsoft.AspNetCore.Hosting;
// using Microsoft.AspNetCore.Hosting.Server;
// using Microsoft.AspNetCore.Http;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Mvc.Rendering;
// using Microsoft.Extensions.FileProviders;
// using Newtonsoft.Json;
// using NuGet.Protocol.Plugins;
// using System;
// using System.Collections.Generic;
// using System.Data;
// using Microsoft.Data.SqlClient;
// using DocumentFormat.OpenXml.Packaging;
// using DocumentFormat.OpenXml.Spreadsheet;
// using System.Data.OleDb;
// using System.Diagnostics;
// using System.IO;
// using System.IO.Compression;
// using System.Linq;
// using System.Net;
// using System.Runtime.InteropServices;
// using System.Security.Claims;
// using System.Threading;
// using System.Threading.Tasks;
// using System.Web.Helpers;
// using static System.Net.WebRequestMethods;
// //using Microsoft.Graph;

// namespace ERPSolutions.Controllers
// {
//     public class StudentManagementController : Controller
//     {
//         private IHostingEnvironment _env;

//         public StudentManagementController(IHostingEnvironment env)
//         {
//             _env = env;
//         }
//         HelperDAL SchoolCode = new HelperDAL();
//         StudentManagementDAL sm = new StudentManagementDAL();

//         [CheckPermission]
//         public ActionResult StudentDetail()
//         {
//             return View();
//         }


//         [HttpPost]
//         public ActionResult StudentDetail(StudentDetails obj)
//         {
//             try
//             {

//                 var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//                 var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//                 string userid = claim.Value;
//                 int SchoolID = SchoolCode.getSchoolId(userid);
//                 obj.SchoolID = SchoolID;

//                 int result = -1;
//                 string Mode = "";
//                 string Message = "";
//                 if (obj.Id == 0)
//                 {
//                     Mode = "Insert";
//                 }
//                 else
//                 {
//                     Mode = "Update";
//                 }
//                 sm.Admission(obj, userid, out result, out Message, Mode);
//                 result = result;
//                 Message = Message;
//                 if (result > 0)
//                 {
//                     TempData["Successmsg"] = Message;

//                 }
//                 else
//                 {
//                     TempData["Errormsg"] = Message;
//                 }
//             }
//             catch (Exception ex)
//             {

//             }
//             //return RedirectToAction("SchoolMaster");
//             return RedirectToAction("StudentDetail");
//         }

     

// [HttpPost]
// public JsonResult SaveAdmissionAjax(StudentDetails obj)
// {
//     try
//     {
//         var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//         var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//         string userid = claim.Value;
//         int SchoolID = SchoolCode.getSchoolId(userid);
//         obj.SchoolID = SchoolID;

//         int result = -1;
//         string Mode = "";
//         string Message = "";
//         if (obj.Id == 0)
//         {
//             Mode = "Insert";
//         }
//         else
//         {
//             Mode = "Update";
//         }
//         sm.Admission(obj, userid, out result, out Message, Mode);

//         if (result > 0 && obj.Transport && obj.TransportPickupPointId.HasValue && obj.TransportPickupPointId.Value > 0)
//         {
//             sm.SaveAdmissionTransport(result, obj.TransportRouteId, obj.TransportPickupPointId, obj.TransportFees, SchoolID, userid);
//         }

//         // ============ NEW: Save documents + collect validation errors ============
//         List<string> docErrors = new List<string>();
//         if (result > 0)
//         {
//             SaveAdmissionDocuments(obj, result, userid, out docErrors);
//         }

//         // If some documents failed validation, append that info to the message
//         // (admission itself still saves successfully - only bad documents are skipped)
//         if (docErrors.Count > 0)
//         {
//             Message = Message + " | Document issue(s): " + string.Join(" ", docErrors);
//         }
//         // ================================================================================

//         return Json(new { result = result, message = Message });
//     }
//     catch (Exception ex)
//     {
//         return Json(new { result = -1, message = ex.Message });
//     }
// }


// // ============ NEW: Helper - saves the 6 admission-form documents to disk + DB ============
// // Returns a list of validation error messages (empty list = all good)
// private void SaveAdmissionDocuments(StudentDetails obj, int admissionId, string userid, out List<string> validationErrors)
// {
//     validationErrors = new List<string>();
//     try
//     {
//         int studentId = sm.GetStudentIdByAdmissionId(admissionId);
//         if (studentId <= 0) return;

//         var docsToSave = new List<(IFormFile File, int DocumentId, string DocName)>
//         {
//             (obj.DocAadharCard,     1, "AadharCard"),
//             (obj.DocParentsAadhar,  2, "ParentsAadhar"),
//             (obj.DocPan,            3, "Pan"),
//             (obj.DocCC,             4, "CC"),
//             (obj.DocTC,             5, "TC"),
//             (obj.DocPrevResult,     6, "PrevResult"),
//         };

//         if (!docsToSave.Any(d => d.File != null && d.File.Length > 0)) return;

//         // ============ NEW: Validation settings ============
//         const long MaxFileSizeBytes = 3 * 1024 * 1024; // 3 MB
//         var allowedExtensions = new HashSet<string> { ".png", ".jpeg", ".jpg", ".pdf" }; // lowercase reference set
//         // =====================================================

//         var config = sm.GetConnection();
//         string documentFolderName = config.GetSection("DocumentSettings").GetSection("AdmissionDocumentFolder").Value;
//         if (string.IsNullOrWhiteSpace(documentFolderName)) documentFolderName = "Documents";

//         string rootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
//         string folderPath = Path.Combine(documentFolderName, studentId.ToString());
//         string basePath = Path.Combine(rootPath, folderPath);

//         StudentDocument docModel = new StudentDocument
//         {
//             RegistrationId = 0,
//             StudentId = studentId,
//             AdmissionID = admissionId
//         };

//         foreach (var doc in docsToSave)
//         {
//             if (doc.File == null || doc.File.Length == 0) continue;

//             string extension = Path.GetExtension(doc.File.FileName)?.ToLowerInvariant() ?? "";

//             // ============ NEW: Format validation (case-insensitive) ============
//             if (!allowedExtensions.Contains(extension))
//             {
//                 validationErrors.Add($"{doc.DocName}: Only PNG, JPEG, JPG, PDF files are allowed.");
//                 continue; // skip saving this file
//             }

//             // ============ NEW: Size validation ============
//             if (doc.File.Length > MaxFileSizeBytes)
//             {
//                 double sizeMB = Math.Round(doc.File.Length / (1024.0 * 1024.0), 2);
//                 validationErrors.Add($"{doc.DocName}: File size is {sizeMB} MB. Maximum allowed size is 3 MB.");
//                 continue; // skip saving this file
//             }

//             // File passed validation - now save it
//             if (!Directory.Exists(basePath))
//                 Directory.CreateDirectory(basePath);

//             string baseName = $"{doc.DocumentId}_{doc.DocName}";

//             var existingFiles = Directory.GetFiles(basePath, baseName + ".*");
//             foreach (var existingFile in existingFiles)
//             {
//                 System.IO.File.Delete(existingFile);
//             }

//             string fileName = baseName + extension;
//             string filePath = Path.Combine(basePath, fileName);
//             string FolderFilePath = Path.Combine(folderPath, fileName);

//             using (var stream = new FileStream(filePath, FileMode.Create))
//             {
//                 doc.File.CopyTo(stream);
//             }

//             sm.SaveDocumentUpload(docModel, doc.DocumentId, fileName, filePath, folderPath, FolderFilePath,
//                 userid, "SaveDocumentUploadAdm", out int docResult, out string docMsg);
//         }
//     }
//     catch (Exception ex)
//     {
//         validationErrors.Add("Unexpected error while saving documents: " + ex.Message);
//     }
// }



using Amazon.Runtime.Internal;
using Amazon.S3;
using Amazon.S3.Transfer;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Office2013.Excel;
using ERPSolutions.DAL;
using ERPSolutions.Filters;
using ERPSolutions.Models;
using ERPSolutions.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NuGet.Protocol.Plugins;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Data.OleDb;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Helpers;
using static System.Net.WebRequestMethods;
//using Microsoft.Graph;

namespace ERPSolutions.Controllers
{
    public class StudentManagementController : Controller
    {
        private IHostingEnvironment _env;
        private readonly ParentAccountService _parentAccounts;
        private readonly IAdminNotificationService _adminNotifier;
        private readonly ILogger<StudentManagementController> _logger;

        public StudentManagementController(IHostingEnvironment env, ParentAccountService parentAccounts,
            IAdminNotificationService adminNotifier, ILogger<StudentManagementController> logger)
        {
            _env = env;
            _parentAccounts = parentAccounts;
            _adminNotifier = adminNotifier;
            _logger = logger;
        }
        HelperDAL SchoolCode = new HelperDAL();
        StudentManagementDAL sm = new StudentManagementDAL();

        [CheckPermission]
        public ActionResult StudentDetail()
        {
            // Admission deletion goes through the shared delete-request flow:
            // only admins may give the permission.
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            ViewBag.IsDeleteAdmin = new DeleteRequestDAL().IsDeleteAdmin(userId);
            // RTE admissions need approval from a higher authority.
            ViewBag.IsRteApprover = sm.IsRteApprover(userId);
            ViewBag.PendingRteApprovals = sm.CountPendingRteApprovals(CurrentSchoolId());
            return View();
        }

        private int CurrentSchoolId()
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value ?? "";
            return SchoolCode.getSchoolId(email);
        }

        /// <summary>The admission form posts RTEStudent as "0" / "1".</summary>
        private static bool IsRteSelected(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            value = value.Trim();
            return value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase)
                                || value.Equals("on", StringComparison.OrdinalIgnoreCase)
                                || value.Equals("yes", StringComparison.OrdinalIgnoreCase);
        }


        [HttpPost]
        public async Task<ActionResult> StudentDetail(StudentDetails obj)
        {
            try
            {

                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                int SchoolID = SchoolCode.getSchoolId(userid);
                obj.SchoolID = SchoolID;

                int result = -1;
                string Mode = "";
                string Message = "";
                if (obj.Id == 0)
                {
                    Mode = "Insert";
                }
                else
                {
                    Mode = "Update";
                }
                sm.Admission(obj, userid, out result, out Message, Mode);
                result = result;
                Message = Message;
                if (result > 0)
                {
                    // RTE selected -> the benefit waits for a higher authority.
                    sm.SyncRteApprovalState(result, SchoolID, IsRteSelected(obj.RTEStudent), userid);
                    sm.SaveStudentApaar(result, obj.ApaarId);
                    ActivityLogDAL.Write(HttpContext, SchoolID, "Student Management",
                        Mode == "Insert" ? "Create" : "Update", "Student", result.ToString(),
                        DescribeStudentAction(obj, Mode, result));
                    TempData["Successmsg"] = Message;

                    if (Mode == "Insert")
                    {
                        await AfterAdmissionCreatedAsync(obj, result, SchoolID, userid);
                    }
                }
                else
                {
                    TempData["Errormsg"] = Message;
                }
            }
            catch (Exception ex)
            {

            }
            //return RedirectToAction("SchoolMaster");
            return RedirectToAction("StudentDetail");
        }

        /// <summary>
        /// Post-admission side effects: the RTE benefit is queued for admin
        /// approval and the parent portal login is created + mailed.
        /// </summary>
        private async Task AfterAdmissionCreatedAsync(StudentDetails obj, int admissionId, int schoolId, string userid)
        {
            string studentName = StudentName(obj);

            if (IsRteSelected(obj.RTEStudent))
            {
                await _adminNotifier.SendApprovalRequestAsync(schoolId, "RTE Admission Approval",
                    "RTE benefit declared for <strong>" + System.Net.WebUtility.HtmlEncode(studentName) +
                    "</strong> (Admission ID " + admissionId + ").", userid);
            }

            string error = await _parentAccounts.CreateAndNotifyAsync(schoolId, obj.FatherName, obj.F_Email,
                obj.MotherName, obj.M_Email, studentName, null);
            if (!string.IsNullOrEmpty(error))
                _logger.LogWarning("Parent login for admission {AdmissionId}: {Error}", admissionId, error);
        }

        private static string StudentName(StudentDetails obj)
        {
            string name = string.Join(" ", new[] { obj.FirstName, obj.MiddleName, obj.LastName }
                .Where(p => !string.IsNullOrWhiteSpace(p)));
            return string.IsNullOrWhiteSpace(name) ? "Student" : name;
        }

        [HttpPost]
        public async Task<JsonResult> SaveAdmissionAjax(StudentDetails obj)
        {
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                int SchoolID = SchoolCode.getSchoolId(userid);
                obj.SchoolID = SchoolID;

                int result = -1;
                string Mode = "";
                string Message = "";
                if (obj.Id == 0)
                {
                    Mode = "Insert";
                }
                else
                {
                    Mode = "Update";
                }
                sm.Admission(obj, userid, out result, out Message, Mode);

                if (result > 0)
                {
                    // RTE selected -> the benefit waits for a higher authority.
                    sm.SyncRteApprovalState(result, SchoolID, IsRteSelected(obj.RTEStudent), userid);
                    sm.SaveStudentApaar(result, obj.ApaarId);
                    ActivityLogDAL.Write(HttpContext, SchoolID, "Student Management",
                        Mode == "Insert" ? "Create" : "Update", "Student", result.ToString(),
                        DescribeStudentAction(obj, Mode, result));

                    if (Mode == "Insert")
                    {
                        await AfterAdmissionCreatedAsync(obj, result, SchoolID, userid);
                    }
                }

                if (result > 0 && (obj.Transport == "true" || obj.Transport == "True" || obj.Transport == "1") && obj.TransportPickupPointId.HasValue && obj.TransportPickupPointId.Value > 0)
                {
                    sm.SaveAdmissionTransport(result, obj.TransportRouteId, obj.TransportPickupPointId, obj.TransportFees, SchoolID, userid);
                }

                // ============ NEW: Save documents + student photo, collect validation errors ============
                List<string> docErrors = new List<string>();
                if (result > 0)
                {
                    SaveAdmissionDocuments(obj, result, userid, out docErrors);
                }

                if (docErrors.Count > 0)
                {
                    Message = Message + " | Document issue(s): " + string.Join(" ", docErrors);
                }
                // ==========================================================================================

                return Json(new { result = result, message = Message });
            }
            catch (Exception ex)
            {
                return Json(new { result = -1, message = ex.Message });
            }
        }

        // ============ NEW: Helper - saves the 6 admission documents + student photo to disk + DB ============
        private void SaveAdmissionDocuments(StudentDetails obj, int admissionId, string userid, out List<string> validationErrors)
        {
            validationErrors = new List<string>();
            try
            {
                int studentId = sm.GetStudentIdByAdmissionId(admissionId);
                if (studentId <= 0) return;

                // documentId values confirmed from dbo.DocumentType table:
                // 1=Aadhar Card, 2=Parents Aadhar Card, 3=PAN Card, 4=Cast Certificate,
                // 5=Transfer Certificate, 6=Previous Result, 7=Student Photo
                var allowedDocsExt = new HashSet<string> { ".png", ".jpeg", ".jpg", ".pdf" };
                var allowedPhotoExt = new HashSet<string> { ".png", ".jpeg", ".jpg" }; // no PDF for photo

                var itemsToSave = new List<(IFormFile File, int DocumentId, string DocName, HashSet<string> AllowedExt)>
                {
                    (obj.DocAadharCard,     1, "AadharCard",        allowedDocsExt),
                    (obj.DocParentsAadhar,  2, "ParentsAadhar",     allowedDocsExt),
                    (obj.DocPan,            3, "Pan",               allowedDocsExt),
                    (obj.DocCC,             4, "CC",                allowedDocsExt),
                    (obj.DocTC,             5, "TC",                allowedDocsExt),
                    (obj.DocPrevResult,     6, "PrevResult",        allowedDocsExt),
                    (obj.StudentPhoto,      7, "StudentPhoto",      allowedPhotoExt),
                };

                if (!itemsToSave.Any(d => d.File != null && d.File.Length > 0)) return;

                const long MaxFileSizeBytes = 3 * 1024 * 1024; // 3 MB — applies to all, including photo

                var config = sm.GetConnection();
                string documentFolderName = config.GetSection("DocumentSettings").GetSection("AdmissionDocumentFolder").Value;
                if (string.IsNullOrWhiteSpace(documentFolderName)) documentFolderName = "Documents";

                string rootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                string folderPath = Path.Combine(documentFolderName, studentId.ToString());
                string basePath = Path.Combine(rootPath, folderPath);

                StudentDocument docModel = new StudentDocument
                {
                    RegistrationId = 0,
                    StudentId = studentId,
                    AdmissionID = admissionId
                };

                foreach (var item in itemsToSave)
                {
                    if (item.File == null || item.File.Length == 0) continue;

                    string extension = Path.GetExtension(item.File.FileName)?.ToLowerInvariant() ?? "";

                    if (!item.AllowedExt.Contains(extension))
                    {
                        string allowedList = string.Join("/", item.AllowedExt).Replace(".", "").ToUpper();
                        validationErrors.Add($"{item.DocName}: Only {allowedList} files are allowed.");
                        continue;
                    }

                    if (item.File.Length > MaxFileSizeBytes)
                    {
                        double sizeMB = Math.Round(item.File.Length / (1024.0 * 1024.0), 2);
                        validationErrors.Add($"{item.DocName}: File size is {sizeMB} MB. Maximum allowed size is 3 MB.");
                        continue;
                    }

                    if (!Directory.Exists(basePath))
                        Directory.CreateDirectory(basePath);

                    string baseName = $"{item.DocumentId}_{item.DocName}";

                    var existingFiles = Directory.GetFiles(basePath, baseName + ".*");
                    foreach (var existingFile in existingFiles)
                    {
                        System.IO.File.Delete(existingFile);
                    }

                    string fileName = baseName + extension;
                    string filePath = Path.Combine(basePath, fileName);
                    string FolderFilePath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        item.File.CopyTo(stream);
                    }

                    sm.SaveDocumentUpload(docModel, item.DocumentId, fileName, filePath, folderPath, FolderFilePath,
                        userid, "SaveDocumentUploadAdm", out int docResult, out string docMsg);
                }
            }
            catch (Exception ex)
            {
                validationErrors.Add("Unexpected error while saving documents: " + ex.Message);
            }
        }
        // ========================================================================================================

        private static string DescribeStudentAction(StudentDetails obj, string mode, int admissionId)
        {
            string name = string.Join(" ", new[] { obj.FirstName, obj.MiddleName, obj.LastName }
                .Where(p => !string.IsNullOrWhiteSpace(p)));
            if (string.IsNullOrWhiteSpace(name)) name = "Student";
            string action = string.Equals(mode, "Insert", StringComparison.OrdinalIgnoreCase) ? "created" : "updated";
            return $"Student admission {action}: {name} (Admission ID {admissionId}).";
        }

        /// <summary>
        /// Returns the optional APAAR ID saved for a student. Kept in a small
        /// endpoint because getadmissionData predates this column.
        /// </summary>
        [HttpGet]
        public JsonResult GetStudentApaarId(int admissionId)
        {
            try
            {
                int schoolId = SchoolCode.getSchoolId(GetCurrentUserEmailSafe());
                string apaarId = sm.GetStudentApaarId(admissionId, schoolId);
                return Json(new { success = true, apaarId });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, apaarId = "", message = ex.Message });
            }
        }

// ============================================================================================
// ============================================================================================
// ============================================================================================

        [HttpPost]
        public JsonResult SearchSiblingStudents(string fatherName, string fatherContact, int classId)
        {
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                int SchoolID = SchoolCode.getSchoolId(userid);
                DataTable dt = sm.SearchSiblingStudents(fatherName, fatherContact, classId, SchoolID);
                return Json(JsonConvert.SerializeObject(dt));
            }
            catch (Exception ex)
            {
                return Json(JsonConvert.SerializeObject(new DataTable()));
            }
        }

        [HttpGet]
        public JsonResult GetSectionsByClass(int classId)
        {
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                int SchoolID = SchoolCode.getSchoolId(userid);
                DataTable dt = sm.GetSectionsByClass(classId, SchoolID);
                return Json(JsonConvert.SerializeObject(dt));
            }
            catch (Exception ex)
            {
                return Json(JsonConvert.SerializeObject(new DataTable()));
            }
        }

        [HttpPost]
        public JsonResult UploadAdmissionExcelPreview(IFormFile uploadFile)
        {
            try
            {
                if (uploadFile == null || uploadFile.Length == 0)
                    return Json(new { success = false, message = "Please select a file" });

                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                int SchoolID = SchoolCode.getSchoolId(userid);

                string fileExtension = Path.GetExtension(uploadFile.FileName);
                if (fileExtension != ".xlsx" && fileExtension != ".xls")
                    return Json(new { success = false, message = "Only .xls and .xlsx files are supported" });

                // Use OpenXml SDK to read Excel (free, no license needed)
                DataTable dt = new DataTable();
                using (var stream = uploadFile.OpenReadStream())
                {
                    dt = ReadExcelToDataTable(stream);
                }

                // Debug: return column info in response
                var colNames = dt.Columns.Count > 0
                    ? string.Join(", ", dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName))
                    : "(none)";
                var rowCount = dt.Rows.Count;

                if (dt == null || dt.Columns.Count == 0)
                    return Json(new { success = false, message = "No data found in the Excel file. Columns: 0" });

                if (dt.Rows.Count == 0)
                    return Json(new { success = false, message = "Excel has headers but no data rows. Columns found: [" + colNames + "]" });

                // Validate each row
                var result = sm.ValidateAndStageExcel(dt, userid, SchoolID);

                // Check for errors returned from validation
                var resultDict = result as IDictionary<string, object>;
                if (resultDict != null && resultDict.ContainsKey("error"))
                {
                    string errorMsg = resultDict["error"]?.ToString();
                    if (!string.IsNullOrEmpty(errorMsg))
                        return Json(new { success = false, message = "Validation error: " + errorMsg });
                }

                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult ConfirmBulkAdmission()
        {
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                int SchoolID = SchoolCode.getSchoolId(userid);

                var result = sm.ConfirmBulkAdmission(userid, SchoolID);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult UploadAdmissionExcel(IFormFile uploadFile)
        {
            try
            {
                DataTable dt = new DataTable();
                string fileExtension = "";
                if (uploadFile.Length > 0)
                {
                    fileExtension = Path.GetExtension(uploadFile.FileName);

                    // Use OpenXml SDK to read Excel (free, no license needed)
                    using (var stream = uploadFile.OpenReadStream())
                    {
                        dt = ReadExcelToDataTable(stream);
                    }
                    if (dt == null || dt.Columns.Count == 0)
                    {
                        TempData["Errormsg"] = "No data found in the Excel file";
                        return RedirectToAction("StudentDetail");
                    }


                    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                    string userid = claim.Value;
                    int SchoolID = SchoolCode.getSchoolId(userid);


                    sm.UploadStudentListExcel(dt, userid, SchoolID, out int result, out string Message);
                    result = result;
                    Message = Message;
                    if (result > 0)
                    {
                        TempData["Successmsg"] = Message;

                    }
                    else
                    {
                        TempData["Errormsg"] = Message;
                    }

                }
            }
            catch (Exception ex)
            {

            }
            return RedirectToAction("StudentDetail");

        }

        public int RevertAdmtoReg(int ids)
        {
            int result;
            try
            {
                result = sm.saveAction(ids, "RevertAdmtoReg");
                if (result > 0)
                {
                    return result;

                }
            }
            catch (Exception ex)
            {
                return result = -1;
            }
            return result;

        }
        public JsonResult loadAdmissionData(string selectedColumns, int admStatus = 1, int rteFilter = -1, int includeDeleted = 0)
        {
            DataSet dt = new DataSet();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;

            int SchoolID = SchoolCode.getSchoolId(userid);

            // Convert empty string to null so SP receives NULL for default behavior
            if (string.IsNullOrWhiteSpace(selectedColumns)) selectedColumns = null;

            dt = sm.loadAdmissionData(userid, SchoolID, selectedColumns, admStatus, rteFilter, includeDeleted);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public IActionResult Dashboard()
        {
            return View();
        }
        public JsonResult AdmFilter(string StudentType, int FSession, int FStream, int Fclass, int Fsection, int FAdmissionCategory, int FStatus, string startDate, string endDate, string selectedColumns, int admStatus = 1, int rteFilter = -1, int includeDeleted = 0)
        {
            DataSet dt = new DataSet();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);

            if (string.IsNullOrWhiteSpace(selectedColumns)) selectedColumns = null;

            dt = sm.AdmFilter(StudentType, FSession, FStream, Fclass, Fsection, FAdmissionCategory, FStatus, startDate, endDate, SchoolID, userid, selectedColumns, admStatus, rteFilter, includeDeleted);
            return Json(JsonConvert.SerializeObject(dt));
        }

        // ===================================================
        // RTE ADMISSION APPROVALS
        // An admission saved with RTE selected stays PENDING until an Admin,
        // SuperAdmin or Principal approves it. Nothing is ever deleted.
        // ===================================================
        [CheckPermission]
        public IActionResult RTEApprovals()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            ViewBag.CanApprove = sm.IsRteApprover(userId);
            return View();
        }

        [HttpGet]
        public JsonResult GetRteApprovalList(string status = "Pending", string search = "")
        {
            try
            {
                DataTable dt = sm.GetRteApprovals(CurrentSchoolId(), status ?? "", search ?? "", out string error);
                if (!string.IsNullOrEmpty(error))
                    return Json(new { success = false, message = error, data = new List<object>() });

                var rows = dt.AsEnumerable()
                    .Select(r => dt.Columns.Cast<DataColumn>()
                        .ToDictionary(c => c.ColumnName, c => r[c] == DBNull.Value ? null : r[c].ToString()))
                    .ToList();

                return Json(new { success = true, data = rows });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message, data = new List<object>() });
            }
        }

        [HttpPost]
        public async Task<JsonResult> ReviewRteApproval(int admissionId, bool approve, string remarks)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!sm.IsRteApprover(userId))
                {
                    return new JsonResult(new { success = false, message = "Only an Admin, SuperAdmin or Principal can approve an RTE admission." })
                    {
                        StatusCode = StatusCodes.Status403Forbidden
                    };
                }

                string email = GetCurrentUserEmailSafe();
                int schoolId = CurrentSchoolId();
                sm.ReviewRteApproval(admissionId, schoolId, approve, email, remarks, out int result, out string message);

                if (result > 0)
                {
                    ActivityLogDAL.Write(HttpContext, schoolId, "Student Management",
                        approve ? "RTE Approved" : "RTE Rejected", "Admission", admissionId.ToString(),
                        (approve ? "RTE benefit approved." : "RTE benefit rejected.") +
                        (string.IsNullOrWhiteSpace(remarks) ? "" : " Remarks: " + remarks));

                    await _adminNotifier.SendApprovalDecisionAsync(schoolId, "RTE Admission Approval", approve,
                        "RTE benefit for admission ID " + admissionId + "." +
                        (string.IsNullOrWhiteSpace(remarks) ? "" : " Remarks: " + System.Net.WebUtility.HtmlEncode(remarks)),
                        email);
                }

                return Json(new { success = result > 0, message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ===================================================
        // Toggle a student ACTIVE / INACTIVE
        // (student left the school -> Inactive; rejoined -> Active)
        // ===================================================
        [HttpPost]
        public async Task<JsonResult> SetStudentActiveStatus(int admissionId, int isActive, string authorityName = null,
                                                 string authorityDesignation = null, string reason = null)
        {
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim != null ? claim.Value : "";
                int schoolId = SchoolCode.getSchoolId(userid);
                string currentRole = GetCurrentRole();
                string ip = ActivityLogDAL.GetClientIp(HttpContext);

                if (admissionId <= 0)
                    return Json(new { success = false, message = "Invalid student record." });

                // Making a student INACTIVE is a two-step action: the staff member
                // records who authorised it, then a user from another role confirms.
                if (isActive != 1)
                {
                    if (string.IsNullOrWhiteSpace(authorityName))
                        return Json(new { success = false, message = "Please enter the name/designation of the authority who approved this deactivation." });
                    if (string.IsNullOrWhiteSpace(reason))
                        return Json(new { success = false, message = "Please enter the reason for making this student inactive." });

                    int requestId = _activityLog.CreateInactiveRequest(admissionId, schoolId, reason,
                        authorityName, authorityDesignation, userid, currentRole, ip);

                    if (requestId == 0)
                        return Json(new { success = false, message = "A deactivation request for this student is already pending confirmation." });
                    if (requestId < 0)
                        return Json(new { success = false, message = "Unable to create the deactivation request. Please try again." });

                    ActivityLogDAL.Write(HttpContext, schoolId, "Student Management", "Inactive Request",
                        "Student", admissionId.ToString(),
                        $"Requested to mark student inactive. Authority: {authorityName}. Reason: {reason}.");

                    await _adminNotifier.SendApprovalRequestAsync(schoolId, "Student Deactivation Confirmation",
                        "Request to mark student (Admission ID " + admissionId + ") inactive. Authority: <strong>" +
                        System.Net.WebUtility.HtmlEncode(authorityName ?? "") + "</strong>. Reason: " +
                        System.Net.WebUtility.HtmlEncode(reason ?? "") + ". Requested by " +
                        System.Net.WebUtility.HtmlEncode(userid) + " (" + System.Net.WebUtility.HtmlEncode(currentRole) + ").",
                        userid);

                    return Json(new
                    {
                        success = true,
                        pending = true,
                        message = "Deactivation request submitted. A staff member from another role must confirm it before the student becomes inactive."
                    });
                }

                int affected = sm.UpdateStudentActiveStatus(admissionId, schoolId, 1, userid);
                if (affected > 0)
                {
                    // Re-activating a student makes any pending deactivation request obsolete.
                    _activityLog.CancelPendingRequestsForStudent(admissionId, schoolId, userid);
                    ActivityLogDAL.Write(HttpContext, schoolId, "Student Management", "Reactivate",
                        "Student", admissionId.ToString(), "Student was marked Active (rejoined school).");
                    return Json(new { success = true, message = "Student marked as Active." });
                }

                return Json(new { success = false, message = "No record updated. Please try again." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private readonly ActivityLogDAL _activityLog = new ActivityLogDAL();

        private string GetCurrentUserEmailSafe()
        {
            return User?.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
        }

        private string GetCurrentRole()
        {
            if (User.IsInRole("SuperAdmin") || User.IsInRole("Admin")) return "Admin";
            if (User.IsInRole("Staff")) return "Staff";
            var identity = User.Identity as ClaimsIdentity;
            var role = identity?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            return string.IsNullOrWhiteSpace(role) ? "User" : role;
        }

        // ===================================================
        // REACTIVATE STUDENT page — lists students currently marked
        // Inactive (IsActive = 0) and lets the school put them back to
        // Active when they rejoin.
        // ===================================================
        public IActionResult ReactivateStudent()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetInactiveStudentList(int sessionId = 0, string searchText = "")
        {
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim != null ? claim.Value : "";
                int schoolId = SchoolCode.getSchoolId(userid);

                DataTable dt = sm.GetInactiveStudents(schoolId, sessionId, searchText ?? "");
                var rows = dt.AsEnumerable()
                    .Select(r => dt.Columns.Cast<DataColumn>()
                        .ToDictionary(c => c.ColumnName, c => r[c] == DBNull.Value ? null : r[c].ToString()))
                    .ToList();

                return Json(new { success = true, data = rows });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public IActionResult TC()
        {
            return View();
        }


        public IActionResult StudentGatePass(int? id)
        {
            StudentGatePass studentGatePass = new StudentGatePass();
            if (id.HasValue)
            {
                studentGatePass = sm.GetGatePassDetailById(id.Value);
                ModelState.Clear();
            }
            else
            {
                studentGatePass = new StudentGatePass();
            }
            studentGatePass.ClassName = sm.GetDropdownList("ClassList");
            studentGatePass.SectionName = sm.GetDropdownList("SectionList");
            return View(studentGatePass);
        }
        [HttpGet]
        public JsonResult GetStudents(int classId, int sectionId)
        {
            DataTable dt = new DataTable();
            dt = sm.getStudentList(classId, sectionId);
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult AutoSearchStudent(string term)
        {
            DataTable dt = sm.AutoSearchStudent(term);

            bool isNameSearch = !string.IsNullOrEmpty(term) && char.IsLetter(term[0]);

            var list = new List<object>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new
                {
                    label = row["AdmissionNumber"] + " - " + row["StudentName"] + "(" + row["ClassName"] + ")",

                    value = isNameSearch
                                ? row["StudentName"].ToString()
                                : row["AdmissionNumber"].ToString(),
                    studentId = row["StudentId"],
                    admissionNo = row["AdmissionNumber"],
                    studentclassId = row["ClassId"],
                    studentName = row["StudentName"].ToString().Length == 0 ? row["AdmissionNumber"].ToString() : row["StudentName"].ToString(),
                });
            }

            return Json(list);
        }

        public JsonResult AutoSearchIssuedBy(string term)
        {
            DataTable dt = sm.AutoSearchIssuedBy(term);

            var list = new List<object>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new
                {
                    label = row["EmployeeName"] + "(" + row["EmployeeNumber"] + ")",

                    value = row["EmployeeName"].ToString().Length == 0 ? row["EmployeeNumber"].ToString() : row["EmployeeName"].ToString(),
                    empName = row["EmployeeName"],
                    empNo = row["EmployeeNumber"]

                });
            }

            return Json(list);
        }

        [HttpPost]
        public IActionResult GatePassSubmission(StudentGatePass studentGatePass)
        {

            try
            {
                var claimsIdentity = (ClaimsIdentity)User.Identity;
                var claim = claimsIdentity.FindFirst(ClaimTypes.Email);
                studentGatePass.EnteredBy = claim?.Value;

                string action = "Create";
                string message = "Record Saved Successfully...";

                int result = 0;

                if (studentGatePass.IssueMode == "Bulk")
                {

                    var selectedStudents = studentGatePass.BulkStudents?
                        .Where(x => x.IsSelected)
                        .Select(s => new
                        {
                            s.StudentId,
                            s.AdmissionNumber,
                            s.StudentName,
                            ClassId = s.ClassId,
                            SectionId = s.SectionId
                        })
                        .ToList();

                    if (selectedStudents == null || !selectedStudents.Any())
                    {
                        TempData["Errormsg"] = "Please select at least one student.";
                        return RedirectToAction("StudentGatePass");
                    }

                    string jsonDetails = JsonConvert.SerializeObject(selectedStudents);

                    result = sm.SaveGatePassDetails(studentGatePass, jsonDetails, action);
                }
                else
                {
                    var singleStudent = new[]
                    {
                new
                {
                    StudentId = studentGatePass.StudentID,
                    AdmissionNumber = studentGatePass.AdmissionNumber ?? "",
                    StudentName = studentGatePass.StudentName ?? "",
                    ClassId = studentGatePass.ClassId,
                    SectionId = studentGatePass.SectionId
                }
            };

                    string jsonDetails = JsonConvert.SerializeObject(singleStudent);

                    result = sm.SaveGatePassDetails(studentGatePass, jsonDetails, action);
                }

                TempData[result > 0 ? "Successmsg" : "Errormsg"] =
                    result > 0 ? message : "Record already exists";
            }
            catch (Exception ex)
            {
                TempData["Errormsg"] = "Something went wrong.";
            }

            return RedirectToAction("StudentGatePass");
        }


        public IActionResult PrintGatePass(int? id)
        {
            StudentGatePass model = new StudentGatePass();

            if (id.HasValue && id.Value > 0)
            {
                model = sm.GetGatePassDetailById(id.Value);
            }

            return View(model);
        }
        [HttpPost]
        public int DeleteStudentGatePass(int id)
        {
            int result = -1;
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.Email);
                sm.deleteStudentGatePass(id, out result, userId);
                if (result > 0)
                {
                    TempData["Successmsg"] = "Delete Record succeessFully";

                }
                else
                {
                    TempData["Errormsg"] = "something went Wrong";
                }
            }
            catch
            {

            }
            return result;

        }


        [HttpGet]
        public JsonResult StudentGatePassDetails()
        {
            DataTable dt = new DataTable();
            dt = sm.getStudentGatePassDetails();
            return Json(JsonConvert.SerializeObject(dt));
        }


        public JsonResult getAdmDocumentUpload(int id)
        {
            DataTable dt = new DataTable();
            dt = sm.geAdmDocumentUpload(id);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public ActionResult AdmDocumentShow(int ID = 0)
        {
            AdmDocumentShow obj = new AdmDocumentShow();
            obj = sm.AdmDocumentShow(ID);
            ViewBag.AdmDocumentShow = obj;

            // Fetch full admission details using existing SP
            DataSet fullData = sm.GetFullAdmissionData(ID);
            ViewBag.FullAdmissionData = fullData;

            return View();
        }

        public JsonResult AdmDocumentDownload(int id)
        {
            DataTable dt = new DataTable();
            dt = sm.AdmDocumentDownload(id);
            return Json(JsonConvert.SerializeObject(dt));
        }

        [HttpPost]
        public IActionResult UploadDocuments(StudentDocument model)
        {
            if (model.Files == null || model.Files.Count == 0)
            {
                return Json(new { success = false, message = "No files uploaded" });
            }
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                string rootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                string folderPath = Path.Combine("Documents", model.StudentId.ToString());
                string basePath = Path.Combine(rootPath, folderPath);

                if (!Directory.Exists(basePath))
                    Directory.CreateDirectory(basePath);

                for (int i = 0; i < model.Files.Count; i++)
                {
                    IFormFile file = model.Files[i];
                    int documentId = model.DocumentIds[i];
                    string docName = model.DocumentNames[i];

                    string extension = Path.GetExtension(file.FileName);

                    string baseName = $"{documentId}_{docName}";
                    var existingFiles = Directory.GetFiles(basePath, baseName + ".*");

                    foreach (var existingFile in existingFiles)
                    {
                        System.IO.File.Delete(existingFile);
                    }
                    string fileName = baseName + extension;
                    string filePath = Path.Combine(basePath, fileName);

                    string FolderFilePath = Path.Combine(folderPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    int result = 0;
                    string Message = "";
                    sm.SaveDocumentUpload(model, documentId, fileName, filePath, folderPath, FolderFilePath, userid, "SaveDocumentUploadAdm", out result, out Message);
                }
                return Json(new { success = true, message = "Documents uploaded successfully" });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error uploading documents: " + ex.Message });

            }

        }

        [HttpPost]
        public int DeleteAdmission(int id)
        {
            int result = -1;
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                int schoolId = SchoolCode.getSchoolId(userid);
                result = sm.DeleteAdmission(id);
                if (result > 0)
                {
                    ActivityLogDAL.Write(HttpContext, schoolId, "Student Management", "Delete",
                        "Student", id.ToString(), $"Student admission record (Admission ID {id}) was deleted.");
                }
            }
            catch (Exception ex)
            {
                result = -1;
            }
            return result;
        }

        public JsonResult GetClassWiseFees(int classId, int session)
        {
            DataTable dt = new DataTable();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            dt = sm.GetClassWiseFees(classId, session, SchoolID);
            return Json(JsonConvert.SerializeObject(dt));
        }

        /// <summary>
        /// Reads an Excel (.xlsx) stream into a DataTable using OpenXml SDK (free, no license needed).
        /// Handles SharedString, InlineString, Number, and Boolean cell types.
        /// Rows and cells are sorted by their Excel position (RowIndex / ColumnIndex).
        /// </summary>
        private DataTable ReadExcelToDataTable(Stream stream)
        {
            DataTable dt = new DataTable();
            using (SpreadsheetDocument doc = SpreadsheetDocument.Open(stream, false))
            {
                WorkbookPart workbookPart = doc.WorkbookPart;
                if (workbookPart == null) return dt;

                // Build shared strings lookup
                List<string> sharedStrings = new List<string>();
                if (workbookPart.SharedStringTablePart != null)
                {
                    foreach (var si in workbookPart.SharedStringTablePart.SharedStringTable.Elements<SharedStringItem>())
                    {
                        sharedStrings.Add(si.InnerText ?? "");
                    }
                }

                // The bulk-upload template has an "Instructions" sheet whose package part can come
                // BEFORE the real "Admission Data" sheet, so never trust WorksheetParts.First() here.
                // Prefer the sheet named "Admission Data"; otherwise pick whichever worksheet actually
                // has a "First Name" header; fall back to the first worksheet part.
                WorksheetPart worksheetPart = null;
                var sheetList = workbookPart.Workbook.Sheets?.Elements<Sheet>().ToList() ?? new List<Sheet>();
                var namedSheet = sheetList.FirstOrDefault(s => string.Equals((s.Name?.Value ?? "").Trim(), "Admission Data", StringComparison.OrdinalIgnoreCase));
                if (namedSheet != null && namedSheet.Id != null)
                {
                    worksheetPart = workbookPart.GetPartById(namedSheet.Id.Value) as WorksheetPart;
                }
                if (worksheetPart == null)
                {
                    foreach (var part in workbookPart.WorksheetParts)
                    {
                        if (SheetHasAdmissionHeader(part, sharedStrings))
                        {
                            worksheetPart = part;
                            break;
                        }
                    }
                }
                if (worksheetPart == null)
                {
                    worksheetPart = workbookPart.WorksheetParts.FirstOrDefault();
                }
                if (worksheetPart == null) return dt;

                SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();
                if (sheetData == null) return dt;

                // Sort rows by RowIndex to handle non-sequential rows
                List<Row> rows = sheetData.Elements<Row>()
                    .OrderBy(r => r.RowIndex != null ? r.RowIndex.Value : 0)
                    .ToList();
                if (rows.Count == 0) return dt;

                // Helper: convert column letter to 0-based index
                string ColRefToIndex(string cellRef)
                {
                    string letters = "";
                    foreach (char c in cellRef)
                        if (char.IsLetter(c)) letters += c;
                    return letters;
                }
                int LetterToIndex(string letters)
                {
                    int result = 0;
                    foreach (char c in letters.ToUpper())
                        result = result * 26 + (c - 'A' + 1);
                    return result - 1;
                }

                // First row = headers
                Row headerRow = rows[0];
                var headerCells = headerRow.Elements<Cell>()
                    .OrderBy(c => LetterToIndex(ColRefToIndex(c.CellReference?.ToString() ?? "A")))
                    .ToList();
                foreach (Cell cell in headerCells)
                {
                    string headerText = GetCellValue(cell, sharedStrings);
                    dt.Columns.Add(string.IsNullOrWhiteSpace(headerText) ? "Column" + dt.Columns.Count : headerText.Trim(), typeof(string));
                }

                Console.WriteLine("[ImportDebug] sheet=" + worksheetPart.Uri + " colCount=" + dt.Columns.Count + " headers=" + string.Join("|", dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName)));

                // Data rows (row 2 onwards)
                for (int i = 1; i < rows.Count; i++)
                {
                    DataRow dr = dt.NewRow();
                    var dataCells = rows[i].Elements<Cell>()
                        .OrderBy(c => LetterToIndex(ColRefToIndex(c.CellReference?.ToString() ?? "A")))
                        .ToList();
                    foreach (Cell cell in dataCells)
                    {
                        string cellRef = cell.CellReference?.ToString() ?? "";
                        string colLetters = ColRefToIndex(cellRef);
                        int colIndex = LetterToIndex(colLetters);
                        if (colIndex < dt.Columns.Count)
                        {
                            dr[colIndex] = GetCellValue(cell, sharedStrings);
                        }
                    }
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        /// <summary>True when the given worksheet's first row contains a "First Name" header cell.</summary>
        private bool SheetHasAdmissionHeader(WorksheetPart part, List<string> sharedStrings)
        {
            try
            {
                var sd = part.Worksheet.GetFirstChild<SheetData>();
                if (sd == null) return false;
                var firstRow = sd.Elements<Row>().FirstOrDefault();
                if (firstRow == null) return false;
                foreach (var cell in firstRow.Elements<Cell>())
                {
                    string v = GetCellValue(cell, sharedStrings).Trim();
                    if (v.Equals("First Name", StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }
            catch { }
            return false;
        }

        private string GetCellValue(Cell cell, List<string> sharedStrings)
        {
            string cellValue = cell.InnerText ?? "";

            // Handle different cell data types
            if (cell.DataType != null)
            {
                switch (cell.DataType.Value)
                {
                    case CellValues.SharedString:
                        int idx;
                        if (int.TryParse(cellValue, out idx) && idx < sharedStrings.Count)
                            return sharedStrings[idx];
                        return cellValue;

                    case CellValues.InlineString:
                        // Inline strings are stored in the cell's inner Text element
                        var textEl = cell.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.Text>();
                        return textEl?.Text ?? cellValue;

                    case CellValues.Boolean:
                        return cellValue == "1" ? "TRUE" : "FALSE";

                    default:
                        return cellValue;
                }
            }
            return cellValue;
        }

    }

}
