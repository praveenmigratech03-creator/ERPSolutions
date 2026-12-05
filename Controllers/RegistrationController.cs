using DocumentFormat.OpenXml.Office2010.Excel;
using ERPSolutions.DAL;
using ERPSolutions.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Security.Claims;

namespace ERPSolutions.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly IWebHostEnvironment _env;


        public RegistrationController(IWebHostEnvironment env)
        {
            _env = env;
        }

        RegistrationDAL reg = new RegistrationDAL();
        HelperDAL SchoolCode = new HelperDAL();
        public IActionResult Index(int regId = 0)
        {
            // Deletion needs a reason and an admin's permission: only admins get
            // the permission controls, everyone can follow his own requests.
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            ViewBag.IsDeleteAdmin = new DeleteRequestDAL().IsDeleteAdmin(userId);
            // Only Admin / Super Admin may maintain the class-wise registration fee.
            ViewBag.IsFeeAdmin = new EnquiryDAL().IsEnquiryAdmin(userId);
            // Set when an enquiry is shared to registration: open that record's form.
            ViewBag.OpenRegId = regId > 0 ? regId : 0;
            return View(new Registration());
        }

        public ActionResult RegFollowupFilter()
        {
            return View();
        }

        [HttpPost]
        // public ActionResult Registration(Registration obj)
        // {
        //     try
        //     {
        //         var claimsIdentity = (ClaimsIdentity)this.User.Identity;
        //         var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
        //         string userid = claim.Value;
        //         int result = -1;

        //         int SchoolID = SchoolCode.getSchoolId(userid);
        //         obj.SchoolID = SchoolID;
        //         string Mode = "";
        //         string Message = "";

        //         if (obj.Id == 0)
        //         {
        //             Mode = "InsertRegistration";
        //         }
        //         else
        //         {
        //             Mode = "Update";
        //         }
        //         reg.RegistrationMaster(obj, userid, out result, out Message, Mode);
        //         result = result;
        //         Message = Message;
        //         if (result > 0)
        //         {
        //             TempData["Successmsg"] = Message;

        //         }
        //         else
        //         {
        //             TempData["Errormsg"] = Message;
        //         }
        //     }
        //     catch (Exception ex)
        //     {

        //     }
        //     //  return RedirectToAction("Registration");
        //     return RedirectToAction("Index");
        // }




        [HttpPost]
public ActionResult Registration(Registration obj)
{
    try
    {
        var claimsIdentity = (ClaimsIdentity)this.User.Identity;
        var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
        string userid = claim.Value;
        int result = -1;

        int SchoolID = SchoolCode.getSchoolId(userid);
        obj.SchoolID = SchoolID;

        // Class is mandatory on the form; the dropdown posts "-1" when nothing is selected
        if (string.IsNullOrEmpty(obj.AClass) || obj.AClass == "-1")
        {
            TempData["Errormsg"] = "Please select a Class before saving.";
            return RedirectToAction("Index");
        }

        // The Registration form has no session field, so default to the latest session for this school
        if (string.IsNullOrEmpty(obj.SessionId))
        {
            int currentSession = SchoolCode.getCurrentSession(SchoolID);
            obj.SessionId = currentSession > 0 ? currentSession.ToString() : null;
        }

        string Mode = "";
        string Message = "";
        bool isNew = (obj.Id == 0);
        string autoAdmissionNo = null;

        Mode = isNew ? "InsertRegistration" : "Update";

        reg.RegistrationMaster(obj, userid, out result, out Message, Mode);

        // Save fee only if user actually entered a fee amount. This also runs on
        // update, so a registration shared from an enquiry can take its fee from
        // the same form.
        if (result > 0 && obj.FeeAmount.HasValue && obj.FeeAmount.Value > 0)
        {
            RegFees feeObj = reg.getRegFees(result);

            feeObj.Reg_Id = result.ToString();
            double typedAmount = (double)obj.FeeAmount.Value;
            feeObj.AmntReceived = typedAmount.ToString();
            // The receipt must be allowed to take up to the class fee (minus an
            // approved enquiry discount); otherwise insertRegFees rejects it.
            decimal payable = GetRegistrationPayable(result, SchoolID);
            if (payable > 0)
            {
                feeObj.MinAmnt = (double)payable;
            }
            else if (feeObj.MinAmnt <= 0)
            {
                feeObj.MinAmnt = typedAmount;
            }
            feeObj.PaymentMode = obj.PaymentMode;
            feeObj.Remark = obj.FeeRemarks;
            feeObj.OtherDetails = obj.OtherDetails;

            int feeResult = -1;
            string feeMsg = "";
            reg.RegReceiptMaster(feeObj, userid, out feeResult, out feeMsg, "insertRegFees");

            // The registration goes to admission on its own once the class fee
            // (minus an approved enquiry discount) has been paid in full.
            autoAdmissionNo = reg.AutoCreateAdmissionIfFullyPaid(result, SchoolID, userid);
        }

        if (result > 0)
        {
            TempData["Successmsg"] = string.IsNullOrEmpty(autoAdmissionNo)
                ? Message
                : Message + " Admission No. " + autoAdmissionNo + " created automatically (registration fee fully paid).";
        }
        else
        {
            TempData["Errormsg"] = Message;
        }
    }
    catch (Exception ex)
    {

    }
    return RedirectToAction("Index");
}





        // Class registration fee minus the approved enquiry discount. Returns 0
        // when the class has no fee configured.
        private decimal GetRegistrationPayable(int regId, int schoolId)
        {
            try
            {
                if (regId <= 0) return 0;
                DataTable info = reg.GetRegistrationDiscount(regId);
                if (info.Rows.Count == 0) return 0;
                int classId = Convert.ToInt32(info.Rows[0]["ClassID"]);
                int sessionId = Convert.ToInt32(info.Rows[0]["SessionID"]);
                decimal fee = reg.ResolveRegistrationFee(schoolId, sessionId, classId);
                decimal discount = 0;
                if (Convert.ToInt32(info.Rows[0]["AllowDiscount"]) == 1 &&
                    string.Equals(Convert.ToString(info.Rows[0]["Status"]), "Approved", StringComparison.OrdinalIgnoreCase))
                {
                    discount = Convert.ToDecimal(info.Rows[0]["DiscountAmount"]);
                }
                decimal payable = fee - discount;
                return payable > 0 ? payable : 0;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public ActionResult RegReceipt(int ID = 0)
        {
            RegFees obj = new RegFees();
            obj = reg.getRegFees(ID);
            if (ID > 0)
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                int SchoolID = SchoolCode.getSchoolId(claim.Value);
                DataTable info = reg.GetRegistrationDiscount(ID);
                if (info.Rows.Count > 0)
                {
                    ViewBag.RegFeeDiscount = info.Rows[0];
                }
                decimal payable = GetRegistrationPayable(ID, SchoolID);
                if (payable > 0)
                {
                    decimal paid = reg.GetRegistrationPaidAmount(ID);
                    obj.MinAmnt = (double)payable;
                    obj.Paid = (double)paid;
                    obj.Unpaid = (double)(payable - paid > 0 ? payable - paid : 0);
                }
                ViewBag.RegFeePayable = obj.MinAmnt;
                ViewBag.RegFeeHasAdmission = reg.HasAdmissionForRegistration(ID);
            }
            ViewBag.RegFees = obj;
            return View();
        }


        [HttpPost]
        public ActionResult RegReceipt(RegFees obj)
        {
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                int result = -1;
                string Mode = "insertRegFees";
                string Message = "";
                int SchoolID = SchoolCode.getSchoolId(userid);
                int regId = 0;
                int.TryParse(obj.Reg_Id, out regId);
                decimal payable = GetRegistrationPayable(regId, SchoolID);
                if (payable > 0)
                {
                    obj.MinAmnt = (double)payable;
                }
                reg.RegReceiptMaster(obj, userid, out result, out Message, Mode);
                string admissionNo = null;
                if (result > 0)
                {
                    admissionNo = reg.AutoCreateAdmissionIfFullyPaid(regId, SchoolID, userid);
                }
                result = result;
                Message = Message;
                if (result > 0)
                {
                    TempData["Successmsg"] = string.IsNullOrEmpty(admissionNo)
                        ? Message
                        : Message + " Admission No. " + admissionNo + " created automatically (registration fee fully paid).";

                }
                else
                {
                    TempData["Errormsg"] = Message;
                }
            }
            catch (Exception ex)
            {

            }
            // return RedirectToAction("Registration");
            return RedirectToAction("Index");
        }

        public ActionResult RegAdvancedReceipt(int ID = 0)
        {
            RegAdvFees obj = new RegAdvFees();
            obj = reg.getRegAdvFees(ID);
            ViewBag.RegAdvFees = obj;
            return View();
        }

        [HttpPost]
        public ActionResult RegAdvancedReceipt(RegAdvFees obj)
        {
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                int result = -1;
                string Mode = "insertRegAdvncdFees";
                string Message = "";
                reg.RegAdvancedReceiptMaster(obj, userid, out result, out Message, Mode);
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
            catch (Exception ex)
            {

            }
            //  return RedirectToAction("Registration");
            return RedirectToAction("Index");
        }


        public ActionResult RegFollowUp(int ID = 0)
        {
            RegFollowUp obj = new RegFollowUp();
            obj = reg.RegFollowUp(ID);
            ViewBag.RegFollowUp = obj;
            return View();
        }


        [HttpPost]
        public ActionResult RegFollowUp(RegFollowUp obj)
        {
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                int result = -1;
                string Message = "";
                reg.RegFollowUp(obj, userid, out result, out Message);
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


            catch (Exception ex)
            {

            }
            //  return RedirectToAction("Registration");
            return RedirectToAction("Index");
        }


        public ActionResult RegDocumentShow(int ID = 0)
        {
            RegDocumentShow obj = new RegDocumentShow();
            obj = reg.RegDocumentShow(ID);
            ViewBag.RegDocumentShow = obj;
            return View();
        }

        public ActionResult DownloadRegPDFform(string report = "")
        {
            RegistrationFormDownload obj = new RegistrationFormDownload();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            obj = reg.DownloadRegPDFform(SchoolID);
            ViewBag.RegistrationFormDownload = obj;
            ViewBag.Message = report;
            ViewBag.RegistrationFormDownload.SchoolLogo = obj.SchoolLogo;
            string newimageurl = ViewBag.RegistrationFormDownload.SchoolLogo;
            WebClient client = new WebClient();
            Stream stream = client.OpenRead(newimageurl);
            string newurl = newimageurl.Split('/').Last();
            bool folderExists = Directory.Exists(_env.WebRootPath + "/Content/TempImage/");
            if (!folderExists)
                Directory.CreateDirectory(_env.WebRootPath + "/Content/TempImage/");
            if (!Directory.Exists(_env.WebRootPath + "/Content/TempImage/" + newurl))
            {
                client.DownloadFile(new Uri(newimageurl), _env.WebRootPath + "/Content/TempImage/" + newurl);
                stream.Flush();
                stream.Close();
                client.Dispose();
            }
            ViewBag.RegistrationFormDownload.SchoolLogo = "../Content/TempImage/" + newurl;
            return View();
        }

        public ActionResult RegistrationDownload(int ID = 0, string report = "")
        {
            RegistrationFormDownload obj = new RegistrationFormDownload();
            obj = reg.RegistrationDownload(ID);
            ViewBag.RegDownload = obj;
            ViewBag.Message = report;

            ViewBag.RegDownload.SchoolLogo = obj.SchoolLogo;
            string newimageurl = ViewBag.RegDownload.SchoolLogo;
            WebClient client = new WebClient();
            Stream stream = client.OpenRead(newimageurl);
            string newurl = newimageurl.Split('/').Last();
            bool folderExists = Directory.Exists(_env.WebRootPath + "/Content/TempImage/");
            if (!folderExists)
                Directory.CreateDirectory(_env.WebRootPath + "/Content/TempImage/");
            if (!Directory.Exists(_env.WebRootPath + "/Content/TempImage/" + newurl))
            {
                client.DownloadFile(new Uri(newimageurl), _env.WebRootPath + "/Content/TempImage/" + newurl);
                stream.Flush();
                stream.Close();
                client.Dispose();
            }
            ViewBag.RegDownload.SchoolLogo = "../Content/TempImage/" + newurl;

            return View();
        }

        public JsonResult loadRegistration(string selectedColumns)
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;

            int SchoolID = SchoolCode.getSchoolId(userid);
            DataSet dt = new DataSet();
            dt = reg.loadRegistration(userid, SchoolID, selectedColumns);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult GetRegFeesStatus()
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            DataTable dt = reg.GetRegFeesStatus(SchoolID);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadRegistrationData(int id)
        {
            DataSet dt = new DataSet();
            dt = reg.loadRegistrationData(id);
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult loadRegistrationConfirm(int id)
        {
            DataTable dt = new DataTable();
            dt = reg.loadRegistrationConfirm(id);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadFollowUpFRegistration()
        {
            DataTable dt = new DataTable();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;

            int SchoolID = SchoolCode.getSchoolId(userid);
            dt = reg.loadFollowUpFRegistration(SchoolID);
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult loadRegReceipt(int id)
        {
            DataTable dt = new DataTable();
            dt = reg.loadRegReceipt(id);
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult loadRegAdvReceipt(int id)
        {
            DataTable dt = new DataTable();
            dt = reg.loadRegAdvReceipt(id);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadRegFollowUpGrid(int id)
        {
            DataTable dt = new DataTable();
            dt = reg.loadRegFollowUpGrid(id);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult getRegStatusData(int id)
        {
            DataTable dt = new DataTable();
            dt = reg.getRegStatusData(id);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult getRegDocumentUpload(int id)
        {
            DataTable dt = new DataTable();
            dt = reg.getRegDocumentUpload(id);
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult getRegData(int id)
        {
            DataTable dt = new DataTable();
            dt = reg.getRegData(id);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public int SaveRegStatus(int Reg_status, int ID, string Reg_Remarks)
        {

            int result = -1;
            try
            {

                result = reg.SaveRegStatus(Reg_status, ID, Reg_Remarks);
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

        public int RegConfirmData(int ID, string RAdmissionNo, string RAdmissionRemark)
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int result = -1;

            int SchoolID = SchoolCode.getSchoolId(userid);
            try
            {

                result = reg.RegConfirmData(ID, RAdmissionNo, RAdmissionRemark, SchoolID);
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
        public JsonResult RegFilter(int FSession, int FStream, int Fclass, int FAdmissionCategory, string startDate, string endDate, string FRegType, string selectedColumns)
        {
            DataSet dt = new DataSet();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            dt = reg.RegFilter(FSession, FStream, Fclass, FAdmissionCategory, startDate, endDate, FRegType, SchoolID, userid, selectedColumns);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult FilterFollowupReg(int Fclass, int FStream, string startDate, string endDate)
        {
            DataTable dt = new DataTable();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            dt = reg.FilterFollowupReg(Fclass, FStream, startDate, endDate, SchoolID);
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult loadRegStatus()
        {
            DataTable dt = new DataTable();
            dt = reg.loadRegStatus();
            return Json(JsonConvert.SerializeObject(dt));
        }
        public int RevertRegistrationtoenquiry(int ids)
        {
            int result;
            try
            {
                result = reg.saveAction(ids, "RevertRegistrationtoenquiry");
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

        public int CancelRegReceipt(int id)
        {

            int result = -1;
            string Message = "";
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;

                reg.CancelRegReceipt(id, userid, "CancelRegReceipt", out result, out Message);
            }
            catch (Exception ex)
            {

            }
            return result;

        }

        public int CancelRegAdvancedReceipt(int id)
        {

            int result = -1;
            string Message = "";
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;

                reg.CancelRegReceipt(id, userid, "CancelRegAdvancedReceipt", out result, out Message);
            }
            catch (Exception ex)
            {

            }
            return result;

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
                    reg.SaveDocumentUpload(model, documentId,fileName, filePath, folderPath, FolderFilePath, userid, "SaveDocumentUpload", out result, out Message);
                }
                return Json(new { success = true, message = "Documents uploaded successfully" });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error uploading documents: " + ex.Message });

            }
            
        }

        public JsonResult RegDocumentDownload(int id)
        {
            DataTable dt = new DataTable();
            dt = reg.RegDocumentDownload(id);
            //string rootPath = Directory.GetCurrentDirectory();

            //foreach (DataRow row in dt.Rows)
            //{
            //    if (row["FolderFilePath"] != DBNull.Value)
            //    {
            //        string relativePath = row["FolderFilePath"].ToString();

            //        // Combine root + relative path
            //        string fullPath = Path.Combine(rootPath, relativePath);

            //        // Replace backslashes for frontend
            //        row["FolderFilePath"] = fullPath;
            //    }
            //}
            return Json(JsonConvert.SerializeObject(dt));
        }


        [HttpPost]
        public IActionResult DownloadAll([FromBody] List<string> paths)
        {
            if (paths == null || paths.Count == 0)
                return BadRequest();

            string wwwRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            using (var memoryStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    foreach (var path in paths)
                    {
                        // path = /Documents/32/1_Photo.jpg
                        string relativePath = path.TrimStart('/');
                        string fullPath = Path.Combine(wwwRoot, relativePath);

                        if (!System.IO.File.Exists(fullPath))
                            continue;

                        var entry = archive.CreateEntry(Path.GetFileName(fullPath));

                        using (var entryStream = entry.Open())
                        using (var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                        {
                            fileStream.CopyTo(entryStream);
                        }
                    }
                }

                return File(
                    memoryStream.ToArray(),
                    "application/zip",
                    "Documents.zip"
                );
            }
        }



//         public JsonResult GetClassWiseFees(int classId, int sessionId, int admCategoryId)
// {
//     var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//     var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//     string userid = claim.Value;
//     int SchoolID = SchoolCode.getSchoolId(userid);

//     decimal fee = reg.GetClassWiseFees(classId, sessionId, admCategoryId, SchoolID);
//     return Json(new { fee = fee });
// }


public JsonResult GetClassWiseFees(int classId, int sessionId, int streamId)
{
    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
    string userid = claim.Value;
    int SchoolID = SchoolCode.getSchoolId(userid);

    decimal fee = reg.GetClassWiseFees(classId, sessionId, streamId, SchoolID);
    return Json(new { fee = fee });
    // return Json(new { fee = fee, debugSchoolID = SchoolID, debugUserId = userid });
}

        public JsonResult GetRegClassWiseFees(int classId)
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            DataTable dt = reg.GetRegClassWiseFees(classId, SchoolID);
            return Json(JsonConvert.SerializeObject(dt));
        }

        // ============================================================
        // Class-wise registration fee master (Admin / Super Admin).
        // ============================================================

        public IActionResult RegistrationFeeSetup()
        {
            var adminUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!new EnquiryDAL().IsEnquiryAdmin(adminUserId))
            {
                TempData["Errormsg"] = "Only Admin / Super Admin can manage the registration fee.";
                return RedirectToAction("Index");
            }
            return View();
        }

        public JsonResult GetRegistrationFeeClassList()
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            int sessionId = SchoolCode.getCurrentSession(SchoolID);
            DataTable dt = reg.GetRegistrationFeeClassList(SchoolID, sessionId);
            return Json(JsonConvert.SerializeObject(dt));
        }

        [HttpPost]
        public JsonResult SaveRegistrationFeeClass(int classId, string amount)
        {
            var adminUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!new EnquiryDAL().IsEnquiryAdmin(adminUserId))
            {
                return Json(new { success = false, message = "Only Admin / Super Admin can change the registration fee." });
            }
            decimal parsedAmount;
            if (!decimal.TryParse(amount, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out parsedAmount)
                && !decimal.TryParse(amount, out parsedAmount))
            {
                return Json(new { success = false, message = "Please enter a valid fee amount." });
            }
            if (parsedAmount < 0)
            {
                return Json(new { success = false, message = "Fee amount cannot be negative." });
            }

            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            int sessionId = SchoolCode.getCurrentSession(SchoolID);
            int rows = reg.SaveRegistrationFeeClass(SchoolID, sessionId, classId, parsedAmount, userid);
            return Json(new { success = rows > 0, message = rows > 0 ? "Registration fee saved." : "Could not save the registration fee." });
        }

        // Class fee, the enquiry discount attached to a registration and the
        // amount still payable. Used by the registration form and its receipt page.
        public JsonResult GetRegistrationFeeQuote(int classId, int regId = 0)
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            int sessionId = SchoolCode.getCurrentSession(SchoolID);

            decimal fee = classId > 0 ? reg.ResolveRegistrationFee(SchoolID, sessionId, classId) : 0;
            decimal discountRequested = 0;
            decimal discount = 0;
            string status = "None";
            int enqId = 0;
            decimal paid = 0;

            if (regId > 0)
            {
                paid = reg.GetRegistrationPaidAmount(regId);
                DataTable dt = reg.GetRegistrationDiscount(regId);
                if (dt.Rows.Count > 0)
                {
                    enqId = Convert.ToInt32(dt.Rows[0]["EnqID"]);
                    if (Convert.ToInt32(dt.Rows[0]["AllowDiscount"]) == 1)
                    {
                        discountRequested = Convert.ToDecimal(dt.Rows[0]["DiscountAmount"]);
                    }
                    status = Convert.ToString(dt.Rows[0]["Status"]);
                    if (string.Equals(status, "Approved", StringComparison.OrdinalIgnoreCase))
                    {
                        discount = discountRequested;
                    }
                }
            }

            decimal payable = fee - discount;
            if (payable < 0) payable = 0;
            decimal balance = payable - paid;
            if (balance < 0) balance = 0;

            return Json(new
            {
                fee = fee,
                discountRequested = discountRequested,
                discount = discount,
                discountStatus = status,
                enqId = enqId,
                paid = paid,
                payable = payable,
                balance = balance,
                admissionCreated = regId > 0 && reg.HasAdmissionForRegistration(regId)
            });
        }

        // Enquiries that can still be shared to registration.
        public JsonResult GetShareableEnquiries()
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            DataTable dt = reg.GetShareableEnquiries(SchoolID);
            return Json(JsonConvert.SerializeObject(dt));
        }

        // Direct share: enquiry data goes to the registration form in one click.
        [HttpPost]
        public JsonResult ShareEnquiry(int enqId)
        {
            int result = -1;
            string error = "";
            try
            {
                if (enqId <= 0)
                {
                    return Json(new { result = -1, regId = 0, error = "Invalid enquiry." });
                }
                result = reg.GetRegistrationIdByEnquiry(enqId);
                if (result <= 0)
                {
                    result = reg.saveAction(enqId, "copyEnqdata");
                }
                if (result <= 0)
                {
                    error = "Could not share this enquiry to registration.";
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            return Json(new { result = result, regId = result, error = error });
        }

        public JsonResult loadPaymentMode()
        {
            DataTable dt = reg.loadPaymentMode();
            return Json(JsonConvert.SerializeObject(dt));
        }

        // Auto-generated registration number (e.g. Reg001) for the current user's school/session
        public JsonResult GetNextRegNo()
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;

            int SchoolID = SchoolCode.getSchoolId(userid);
            int session = SchoolCode.getCurrentSession(SchoolID);
            string nextNo = SchoolCode.getNextRegistrationNo(SchoolID, session);
            return Json(new { registrationNo = nextNo });
        }

        [HttpPost]
        public JsonResult DeleteRegistration(int id)
        {
            int result = -1;
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                int SchoolID = SchoolCode.getSchoolId(userid);
                result = reg.DeleteRegistration(id, SchoolID);
            }
            catch (Exception ex)
            {
                result = -1;
            }
            return Json(result);
        }



    }
}
