// using Amazon.S3;
// using ERPSolutions.DAL;
// using ERPSolutions.Models;
// using Microsoft.AspNetCore.Hosting.Server;
// using Microsoft.AspNetCore.Http;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.FileProviders;
// using Newtonsoft.Json;
// using System;
// using System.Collections.Generic;
// using System.Data;
// using System.IO;
// using System.Web.Helpers;
// using static System.Net.WebRequestMethods;
// using Amazon.S3.Transfer;

// using System.Diagnostics;
// using Microsoft.AspNetCore.Hosting;
// using NuGet.Protocol.Plugins;
// using Amazon.Runtime.Internal;
// using System.Threading;
// using System.Threading.Tasks;
// using System.Security.Claims;
// using System.Net;
// using System.Linq;
// using System.Data.OleDb;
// using ERPSolutions.Filters;

// namespace ERPSolutions.Controllers
// {
//     public class EnquiryController : Controller
//     {
        
//         private readonly IWebHostEnvironment _env;

       
//         public EnquiryController(IWebHostEnvironment env)
//         {
//             _env = env;
//         }

//         EnquiryDAL eq = new EnquiryDAL();
//         HelperDAL SchoolCode = new HelperDAL();
//         public IActionResult Index()
//         {
//             return View();
//         }
   
//         public ActionResult Enquiry()
//         {
//             return View();
//         }
//         //public ActionResult Registration()
//         //{
//         //    return View();
//         //}
//         public ActionResult EnqFollowUp(int ID = 0)
//         {
//             EnqFollowUp obj = new EnqFollowUp();
//             obj = eq.EnqFollowUp(ID);
//             ViewBag.EnqFollowUp = obj;
//             return View();
//         }

//         //public JsonResult getDataFollowUpFEnquiry(int id)
//         //{

//         //    DataTable dt = new DataTable();
//         //    EnquiryDownload obj = new EnquiryDownload();
//         //    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//         //    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//         //    string userid = claim.Value;
//         //    int SchoolID = SchoolCode.getSchoolId(userid);

//         //    dt = eq.getDataFollowUpFEnquiry(id,schoolID);
//         //    return Json(JsonConvert.SerializeObject(dt));
//         //}


//         [HttpPost]
//         public ActionResult EnqFollowUp(EnqFollowUp obj)
//         {
//             try
//             {
//                 var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//                 var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//                 string userid = claim.Value;
//                 int result = -1;
//                 string Message = "";
//                 eq.EnqFollowUp(obj, userid, out result, out Message);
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
//             return RedirectToAction("EnqFollowupFilter");
//         }

     
//         public ActionResult Enquirydownload(int ID = 0, string report = "")
//         {
//             EnquiryDownload obj = new EnquiryDownload();
//             obj = eq.Enquirydownload(ID);
//             ViewBag.EnquiryDownload = obj;
//             ViewBag.Message = report;
//             ViewBag.EnquiryDownload.SchoolLogo = obj.SchoolLogo;
//             string newimageurl = ViewBag.EnquiryDownload.SchoolLogo;
//             WebClient client = new WebClient();
//             Stream stream = client.OpenRead(newimageurl);
//             string newurl = newimageurl.Split('/').Last();
//             bool folderExists = Directory.Exists(_env.WebRootPath + "/Content/TempImage/");
//             if (!folderExists)
//                 Directory.CreateDirectory(_env.WebRootPath + "/Content/TempImage/");
//             if (!Directory.Exists(_env.WebRootPath + "/Content/TempImage/" + newurl))
//             {
//                 client.DownloadFile(new Uri(newimageurl), _env.WebRootPath + "/Content/TempImage/" + newurl);
//                 stream.Flush();
//                 stream.Close();
//                 client.Dispose();
//             }
//             ViewBag.EnquiryDownload.SchoolLogo = "../Content/TempImage/" + newurl;
//             return View();
//         }
//         public ActionResult DownloadenqPDFform(string report = "")
//         {
//             try
//             {
//                 EnquiryDownload obj = new EnquiryDownload();
//                 var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//                 var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//                 string userid = claim.Value;
//                 int SchoolID = SchoolCode.getSchoolId(userid);
//                 obj.SchoolID = SchoolID;
//                 obj = eq.DownloadenqPDFform(SchoolID);
//                 ViewBag.EnquiryDownload = obj;
//                 ViewBag.Message = report;
//                 ViewBag.EnquiryDownload.SchoolLogo = obj.SchoolLogo;
//                 string newimageurl = ViewBag.EnquiryDownload.SchoolLogo;
//                 WebClient client = new WebClient();
//                 Stream stream = client.OpenRead(newimageurl);
//                 string newurl = newimageurl.Split('/').Last();
//                 bool folderExists = Directory.Exists(_env.WebRootPath + "/Content/TempImage/");
//                 if (!folderExists)
//                     Directory.CreateDirectory(_env.WebRootPath + "/Content/TempImage/");
//                 if (!Directory.Exists(_env.WebRootPath + "/Content/TempImage/" + newurl))
//                 {
//                     client.DownloadFile(new Uri(newimageurl), _env.WebRootPath + "/Content/TempImage/" + newurl);
//                     stream.Flush();
//                     stream.Close();
//                     client.Dispose();
//                 }
//                 ViewBag.EnquiryDownload.SchoolLogo = "../Content/TempImage/" + newurl;

//             }
//             catch (Exception ex)
//             {

//             }
          
//             return View();
//         }
//         public JsonResult RemoveImages(string Img)
//         {
//             string[] Imgs = Img.Split('~');
//             foreach (string path in Imgs)
//             {
//                 var filePath = _env.WebRootPath + path;
//                 if (System.IO.File.Exists(filePath))
//                 {
//                     System.IO.File.Delete(filePath);
//                 }
//             }
//             return Json("");
//         }

//         public ActionResult DownloadAdmPDFform(string report = "")
//         {
//             DownloadAdmissionForm obj = new DownloadAdmissionForm();
//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim.Value;
//             int SchoolID = SchoolCode.getSchoolId(userid);
//             obj.SchoolID = SchoolID;
//             obj = eq.DownloadAdmPDFform(SchoolID);
//             ViewBag.AdmissionFormDownload = obj;
//             ViewBag.Message = report;

//             string newimageurl = ViewBag.AdmissionFormDownload.SchoolLogo;
//             WebClient client = new WebClient();
//             Stream stream = client.OpenRead(newimageurl);
//             string newurl = newimageurl.Split('/').Last();
//             bool folderExists = Directory.Exists(_env.WebRootPath + "/Content/TempImage/");
//             if (!folderExists)
//                 Directory.CreateDirectory(_env.WebRootPath + "/Content/TempImage/");
//             if (!Directory.Exists(_env.WebRootPath + "/Content/TempImage/" + newurl))
//             {
//                 client.DownloadFile(new Uri(newimageurl), _env.WebRootPath + "/Content/TempImage/" + newurl);
//                 stream.Flush();
//                 stream.Close();
//                 client.Dispose();
//             }
//             ViewBag.AdmissionFormDownload.SchoolLogo = "../Content/TempImage/" + newurl;
//             return View();
//         }

       
//         public ActionResult AdmissionDownload(int ID = 0, string report = "")
//         {
//             DownloadAdmissionForm obj = new DownloadAdmissionForm();
//             obj = eq.AdmissionDownload(ID);
//             ViewBag.AdmDownload = obj;
//             ViewBag.Message = report;
//             string newimageurl = ViewBag.AdmDownload.SchoolLogo;
//             WebClient client = new WebClient();
//             Stream stream = client.OpenRead(newimageurl);
//             string newurl = newimageurl.Split('/').Last();
//             bool folderExists = Directory.Exists(_env.WebRootPath + "/Content/TempImage/");
//             if (!folderExists)
//                 Directory.CreateDirectory(_env.WebRootPath + "/Content/TempImage/");
//             if (!Directory.Exists(_env.WebRootPath + "/Content/TempImage/" + newurl))
//             {
//                 client.DownloadFile(new Uri(newimageurl), _env.WebRootPath + "/Content/TempImage/" + newurl);
//                 stream.Flush();
//                 stream.Close();
//                 client.Dispose();
//             }
//             ViewBag.AdmDownload.SchoolLogo = "../Content/TempImage/" + newurl;

//             return View();
//         }



//         // [HttpPost]
//         // public ActionResult Enquiry(Enquiry obj)
//         // {
//         //     try
//         //     {
//         //         var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//         //         var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//         //         string userid = claim.Value;
//         //         int result = -1;

//         //         int SchoolID = SchoolCode.getSchoolId(userid);
//         //         obj.SchoolID = SchoolID;
//         //         string Mode = "";
//         //         string Message = "";
//         //         if (obj.ID == 0)
//         //         {
//         //             Mode = "Insert";
//         //         }
//         //         else
//         //         {
//         //             Mode = "Update";
//         //         }
//         //         eq.EnquiryForm(obj, userid, out result, out Message, Mode);
//         //         result = result;
//         //         Message = Message;
//         //         if (result > 0)
//         //         {
//         //             TempData["Successmsg"] = Message;

//         //         }
//         //         else
//         //         {
//         //             TempData["Errormsg"] = Message;
//         //         }
//         //     }
//         //     catch (Exception ex)
//         //     {

//         //     }
//         //     //return RedirectToAction("SchoolMaster");
//         //     return RedirectToAction("Enquiry");
//         // }



// [HttpPost]
// public ActionResult Enquiry(Enquiry obj)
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
//         if (obj.ID == 0)
//         {
//             Mode = "Insert";
//         }
//         else
//         {
//             Mode = "Update";
//         }
//         eq.EnquiryForm(obj, userid, out result, out Message, Mode);

//         if (result > 0)
//         {
//             TempData["Successmsg"] = Message;
//         }
//         else
//         {
//             TempData["Errormsg"] = string.IsNullOrEmpty(Message) ? "Save failed (no message returned)." : Message;
//         }
//     }
//     catch (Exception ex)
//     {
//         // TEMPORARY DEBUG LINE — real error yahan dikhega
//         // Root cause pakadne ke baad ise hata dena ya proper logging se replace karna
//         TempData["Errormsg"] = "DEBUG: " + ex.Message +
//             (ex.InnerException != null ? " | Inner: " + ex.InnerException.Message : "");
//     }
//     //return RedirectToAction("SchoolMaster");
//     return RedirectToAction("Enquiry");
// }

//         //public JsonResult getAdmissionData(int id)
//         //{
//         //    DataTable dt = new DataTable();
//         //    dt = eq.getAdmissionData(id);
//         //    return Json(JsonConvert.SerializeObject(dt));
//         //}

//         [HttpPost]
//         public string UploadDocumentFile(IFormFile MyUploader)
//         {
//             var guid = Guid.NewGuid();
//             string GuidVAl = guid.ToString();
//             string bucketName = "mybucket005";
//             string filename = MyUploader.FileName;
//             string Key = "SchoolImages/" + GuidVAl + filename;
//             string AmazonLogoUrl = "";
//             string filepath = _env.WebRootPath + "\\SchoolSetUpPhotos\\" + filename;
//             IAmazonS3 client;

//             try
//             {
//                 if (MyUploader.Length > 0)
//                 {
//                     var myUniqueFileName = Convert.ToString(Guid.NewGuid());
//                     var fileExtension = Path.GetExtension(filename);
//                     var Filepath = Directory.GetCurrentDirectory() + "\\wwwroot\\SchoolSetUpPhotos\\";
//                     List<string> uploadedFiles = new List<string>();
//                     if (!Directory.Exists(Filepath))
//                     {
//                         Directory.CreateDirectory(Path.GetDirectoryName(Filepath));
//                         //Directory.CreateDirectory(Filepath);
//                     }
//                     using (FileStream stream = new FileStream(Path.Combine(Filepath, filename), FileMode.Create))
//                     {
//                         MyUploader.CopyTo(stream);
//                         uploadedFiles.Add(filename);
//                     }
//                 }
//                 using (client = new AmazonS3Client("AKIAQSRYDQUBHVYWQ55E", "EonAbsYt/thrU8Wmmc3QPStq+arGT0aeHlJWzvz7", Amazon.RegionEndpoint.APSouth1))
//                 {
//                     var fileTransferUtility = new TransferUtility(client);

//                     var fileTransferUtilityUploadRequest = new TransferUtilityUploadRequest
//                     {
//                         BucketName = bucketName,
//                         FilePath = filepath,
//                         StorageClass = S3StorageClass.StandardInfrequentAccess,
//                         Key = Key,
//                         PartSize = 6291456,
//                         CannedACL = S3CannedACL.NoACL
//                     };
//                     fileTransferUtility.UploadAsync(fileTransferUtilityUploadRequest).GetAwaiter().GetResult();
//                     AmazonLogoUrl = GeneratePreSignedURL(bucketName, Key);
//                     new System.Threading.Thread(() =>
//                     {
//                         System.IO.File.Delete(filepath);
//                     }).Start();
//                 }
//             }
//             catch (AmazonS3Exception s3Exception)
//             {
//             }
//             return AmazonLogoUrl;

//         }

//         public static string GeneratePreSignedURL(string bucketName, string keyName)
//         {
//             string urlString = "";
//             string amazonUrl = "https://" + bucketName + ".s3.amazonaws.com";

//             try
//             {
//                 urlString = string.Format("{0}/{1}", amazonUrl, keyName);
//             }
//             catch (AmazonS3Exception amazonS3Exception)
//             {

//             }
//             catch (Exception e)
//             {
//                 //Console.WriteLine(e.Message);
//             }

//             return urlString;
//         }


//         public JsonResult loadAdmissionMasterData(int id)
//         {
//             DataSet dt = new DataSet();
//             dt = eq.loadAdmissionMasterData(id);
//             return Json(JsonConvert.SerializeObject(dt));
//         }
//         public JsonResult loadEnquiryMasterData(int id)
//         {
//             DataTable dt = new DataTable();
//             dt = eq.loadEnquiryMasterData(id);
//             return Json(JsonConvert.SerializeObject(dt));
//         }


//         public JsonResult loadEnqClass(int id)
//         {
//             DataTable dt = new DataTable();
//             dt = eq.loadEnqClass(id);
//             return Json(JsonConvert.SerializeObject(dt));
//         }

//         public JsonResult loadEnqStatus()
//         {
//             DataTable dt = new DataTable();
//             dt = eq.loadEnqStatus();
//             return Json(JsonConvert.SerializeObject(dt));
//         }
//         public JsonResult loadStatusEnqF()
//         {
//             DataTable dt = new DataTable();
//             dt = eq.loadStatusEnqF();
//             return Json(JsonConvert.SerializeObject(dt));
//         }
        
//         public JsonResult loadAdmStatus()
//         {
//             DataTable dt = new DataTable();
//             dt = eq.loadAdmStatus();
//             return Json(JsonConvert.SerializeObject(dt));
//         }
//         //public JsonResult loadWingF()
//         //{
//         //    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//         //    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//         //    string userid = claim.Value;

//         //    int SchoolID = SchoolCode.getSchoolId(userid);
//         //    DataTable dt = new DataTable();
//         //    dt = eq.loadWingF(SchoolID);
//         //    return Json(JsonConvert.SerializeObject(dt));
//         //}
//         public JsonResult loadStream()
//         {
//             DataTable dt = new DataTable();
//             dt = eq.loadStream();
//             return Json(JsonConvert.SerializeObject(dt));
//         }
//         public JsonResult loadAdmissionCategory()
//         {
//             DataTable dt = new DataTable();
//             dt = eq.loadAdmissionCategory();
//             return Json(JsonConvert.SerializeObject(dt));
//         }

//         public JsonResult GetEnquiryGrid()
//         {
//             List<ColumnGridMaster> list = new List<ColumnGridMaster>();
//             try
//             {
//                 var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//                 var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//                 string userid = claim.Value;
//                 list = eq.GetEnquiryGrid(userid, "GetEnquiryGrid");
//             }

//             catch (Exception ex)
//             {

//             }
//             return Json(list);

//         }

//         public JsonResult loadEnquiryData(string selectedColumns)
//         {
//             DataSet dt = new DataSet();
//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim.Value;

//             int SchoolID = SchoolCode.getSchoolId(userid);

//             dt = eq.loadEnquiryData(userid,SchoolID, selectedColumns);
//             return Json(JsonConvert.SerializeObject(dt));
//         }
//         public JsonResult loadFollowUpFEnquiry()
//         {
//             DataTable dt = new DataTable();
//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim.Value;

//             int SchoolID = SchoolCode.getSchoolId(userid);
//             dt = eq.loadFollowUpFEnquiry(SchoolID);
//             return Json(JsonConvert.SerializeObject(dt));
//         }

//         public JsonResult loadEnqFollowUpGrid(int id)
//         {
//             DataTable dt = new DataTable();
//             dt = eq.loadEnqFollowUpGrid(id);
//             return Json(JsonConvert.SerializeObject(dt));
//         }
      
//         public JsonResult loadPaymentMode()
//         {
//             DataTable dt = new DataTable();
//             dt = eq.loadPaymentMode();
//             return Json(JsonConvert.SerializeObject(dt));
//         }
//         public JsonResult loadOccupation()
//         {
//             DataTable dt = new DataTable();
//             dt = eq.loadOccupation();
//             return Json(JsonConvert.SerializeObject(dt));
//         }
//         public JsonResult loadQualification()
//         {
//             DataTable dt = new DataTable();
//             dt = eq.loadQualification();
//             return Json(JsonConvert.SerializeObject(dt));
//         }
//         public JsonResult getStatusData(int id)
//         {
//             DataTable dt = new DataTable();
//             dt = eq.getENQStatusData(id);
//             return Json(JsonConvert.SerializeObject(dt));
//         }
        
//         public JsonResult getAdmData(int id)
//         {
//             DataTable dt = new DataTable();
//             dt = eq.getAdmData(id);
//             return Json(JsonConvert.SerializeObject(dt));
//         }
//         public JsonResult loadEnqUsers()
//         {
//             DataTable dt = new DataTable();
//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim.Value;

//             int SchoolID = SchoolCode.getSchoolId(userid);
//             dt = eq.loadEnqUsers(SchoolID);
//             return Json(JsonConvert.SerializeObject(dt));
//         }

//         public int saveStatus(int Enq_status, int ID, string Enq_Remarks)
//         {

//             int result = -1;
//             try
//             {

//                 eq.saveStatus(Enq_status, ID, Enq_Remarks);
//                 result = result;
//                 if (result > 0)
//                 {
//                     return result;

//                 }
//             }
//             catch (Exception ex)
//             {
//                 return result = -1;
//             }
//             return result;

//         }
      


//         public JsonResult EnquiryFilter(int FSession, int FStream, int Fclass, int Fstatus, string Source, string SubSource, string startDate, string endDate, string FEnqType,string selectedColumns)
//         {
//             DataSet dt = new DataSet();
//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim.Value;
//             int SchoolID = SchoolCode.getSchoolId(userid);
//             dt = eq.EnquiryFilter(FSession, FStream, Fclass, Fstatus, Source, SubSource, startDate, endDate, FEnqType, SchoolID,userid, selectedColumns);
//             return Json(JsonConvert.SerializeObject(dt));
//         }
       
   

//         public JsonResult FilterFollowupEnq(int Fclass, int FStream, string startDate, string endDate)
//         {
//             DataTable dt = new DataTable();
//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim.Value;
//             int SchoolID = SchoolCode.getSchoolId(userid);
//             dt = eq.FilterFollowupEnq(Fclass, FStream, startDate, endDate, SchoolID);
//             return Json(JsonConvert.SerializeObject(dt));
//         }
  

//         public int saveActiondata(int ids)
//         {
//             int result;
//             try
//             {
//                 result = eq.saveAction(ids, "copyEnqdata");
//                 if (result > 0)
//                 {
//                     return result;

//                 }
//             }
//             catch (Exception ex)
//             {
//                 return result = -1;
//             }
//             return result;

//         }

//         public ActionResult EnqFollowupFilter()
//         {
//             return View();
//         }

//         [HttpPost]
//         public IActionResult UploadExcel(IFormFile uploadFile)
//         {
//             //string constring = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + uploadFile.FileName + ";Extended Properties=\"Excel 12.0;HDR=YES;\"";
//             try
//             {
//                 if (uploadFile == null || uploadFile.Length == 0)
//                     return Json(new { success = false, message = "No File Selected" });


//                 string errorMessage;
//                 DataTable dt = StudentHelper.ReadExcelFile(uploadFile, out errorMessage);

//                 if (dt == null)
//                 {
//                     return Json(new { success = false, message = errorMessage });
//                 }

//                 //if (!dt.Columns.Contains("STUDENT NAME"))
//                 //{
//                 //    return Json(new { success = false, message = "Invalid Column Name: STUDENT NAME" });
//                 //}


//                 List<string> expectedColumns = new List<string>()
//         {
//             "SNO","ADMN_NO","Registration_No","STUDENT_NAME","Gender",
//             "ADMISSION_SESSION","CLASS_NAME","SECTION","STREAM",
//             "SOCIAL_CATEGORY","CLASS_ROLLNO","BloodGroup",
//             "DATE_OF_BIRTH","DATE_OF_ADMISSION","DATE_OF_Joining",
//             "HOUSE","ApaarID","AadharNO","PENNo","Admission_Category",
//             "FATHER_NAME","FATHER_CONTACTNO","FATHER_EMAILID",
//             "Father_Qualification","Father_Occupation",
//             "MOTHER_NAME","MOTHER_CONTACTNO","Mother_EMAILID",
//             "Mother_Qualification","Mother_Occupation",
//             "Corresponding_Address","Pincode",
//             "COUNTRY","STATE","CITY",
//             "PERMANENT_ADDRESS","CPINCODE","CCOUNTRY","CSTATE","CCITY",
//             "Sibling_StudentID"
//         };

//                 List<string> excelColumns = dt.Columns
//                     .Cast<DataColumn>()
//                     .Select(c => c.ColumnName.Trim())
//                     .ToList();

//                 var missingColumns = expectedColumns
//                     .Where(col => !excelColumns
//                         .Any(ec => ec.Equals(col, StringComparison.OrdinalIgnoreCase)))
//                     .ToList();

//                 if (missingColumns.Any())
//                 {
//                     return Json(new
//                     {
//                         success = false,
//                         message = "Missing Columns: " + string.Join(", ", missingColumns)
//                     });
//                 }



//                 var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//                     var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//                     string userid = claim.Value;
//                     int SchoolID = SchoolCode.getSchoolId(userid);
//                     eq.UploadExcel(dt, userid, SchoolID, out int result, out string Message);
//                     result = result;
//                     Message = Message;
//                     if (result > 0)
//                     {
//                         TempData["Successmsg"] = Message;

//                     }
//                     else
//                     {
//                         TempData["Errormsg"] = Message;
//                     }
                
//             }
//             catch (Exception ex)
//             {

//             }
//             return RedirectToAction("Enquiry");
//         }


//         [HttpPost]
//         public IActionResult UploadAdmissionExcel(IFormFile uploadFile)
//         {
//             //string constring = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + uploadFile.FileName + ";Extended Properties=\"Excel 12.0;HDR=YES;\"";
//             try
//             {
//                 if (uploadFile == null || uploadFile.Length == 0)
//                     return Json(new { success = false, message = "No File Selected" });


//                 string errorMessage;
//                 DataTable dt = StudentHelper.ReadExcelFile(uploadFile, out errorMessage);

//                 if (dt == null)
//                 {
//                     return Json(new { success = false, message = errorMessage });
//                 }

//                 //if (!dt.Columns.Contains("STUDENT NAME"))
//                 //{
//                 //    return Json(new { success = false, message = "Invalid Column Name: STUDENT NAME" });
//                 //}


//                 List<string> expectedColumns = new List<string>()
//         {
//             "SNO","ADMN_NO","Registration_No","STUDENT_NAME","Student_Email","Student_CONTACTNO","Gender","Current_Session",
//             "ADMISSION_SESSION","CLASS_NAME","SECTION","STREAM",
//             "SOCIAL_CATEGORY","CLASS_ROLLNO","BloodGroup",
//             "DATE_OF_BIRTH","DATE_OF_ADMISSION","DATE_OF_Joining",
//             "HOUSE","ApaarID","AadharNO","PENNo","Admission_Category",
//             "FATHER_NAME","FATHER_CONTACTNO","FATHER_EMAILID",
//             "Father_Qualification","Father_Occupation",
//             "MOTHER_NAME","MOTHER_CONTACTNO","Mother_EMAILID",
//             "Mother_Qualification","Mother_Occupation",
//             "Corresponding_Address","Pincode",
//             "COUNTRY","STATE","CITY",
//             "PERMANENT_ADDRESS","CPINCODE","CCOUNTRY","CSTATE","CCITY",
//             "Sibling_StudentID"
//         };

//                 List<string> excelColumns = dt.Columns
//                     .Cast<DataColumn>()
//                     .Select(c => c.ColumnName.Trim())
//                     .ToList();

//                 var missingColumns = expectedColumns
//                     .Where(col => !excelColumns
//                         .Any(ec => ec.Equals(col, StringComparison.OrdinalIgnoreCase)))
//                     .ToList();

//                 if (missingColumns.Any())
//                 {
//                     return Json(new
//                     {
//                         success = false,
//                         message = "Missing Columns: " + string.Join(", ", missingColumns)
//                     });
//                 }

//                 var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//                 var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//                 string userid = claim.Value;
//                 int SchoolID = SchoolCode.getSchoolId(userid);
//                 eq.UploadExcel(dt, userid, SchoolID, out int result, out string Message);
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
//             return RedirectToAction("Enquiry");
//         }



//     }
// }










using Amazon.S3;
using ERPSolutions.DAL;
using ERPSolutions.Models;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web.Helpers;
using static System.Net.WebRequestMethods;
using Amazon.S3.Transfer;

using System.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using NuGet.Protocol.Plugins;
using Amazon.Runtime.Internal;
using System.Threading;
using System.Threading.Tasks;
using System.Security.Claims;
using System.Net;
using System.Linq;
using System.Data.OleDb;
using ERPSolutions.Filters;
using ERPSolutions.Services;

namespace ERPSolutions.Controllers
{
    public class EnquiryController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly IAdminNotificationService _adminNotifier;

        public EnquiryController(IWebHostEnvironment env, IAdminNotificationService adminNotifier)
        {
            _env = env;
            _adminNotifier = adminNotifier;
        }

        EnquiryDAL eq = new EnquiryDAL();
        HelperDAL SchoolCode = new HelperDAL();

        /// <summary>
        /// True when the signed-in user may approve/reject enquiry discounts
        /// (Admin or Super Admin). The role is stored as "Super Admin" in this
        /// database; both spellings are accepted by EnquiryDAL.IsEnquiryAdmin.
        /// </summary>
        private bool CanApproveEnquiryDiscount()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return eq.IsEnquiryAdmin(userId);
        }

        public IActionResult Index()
        {
            return View();
        }

        public ActionResult Enquiry()
        {
            // The delete-request queue is an admin screen: show the verification
            // controls only to users holding the Admin/SuperAdmin role.
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            ViewBag.IsEnquiryAdmin = eq.IsEnquiryAdmin(userId);
            return View();
        }

        public ActionResult EnqFollowUp(int ID = 0)
        {
            EnqFollowUp obj = new EnqFollowUp();
            obj = eq.EnqFollowUp(ID);
            ViewBag.EnqFollowUp = obj;
            return View();
        }

        [HttpPost]
        public ActionResult EnqFollowUp(EnqFollowUp obj)
        {
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                int result = -1;
                string Message = "";
                eq.EnqFollowUp(obj, userid, out result, out Message);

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
                TempData["Errormsg"] = "DEBUG: " + ex.Message +
                    (ex.InnerException != null ? " | Inner: " + ex.InnerException.Message : "");
            }
            return RedirectToAction("EnqFollowupFilter");
        }

        public ActionResult Enquirydownload(int ID = 0, string report = "")
        {
            EnquiryDownload obj = new EnquiryDownload();
            obj = eq.Enquirydownload(ID);
            ViewBag.EnquiryDownload = obj;
            ViewBag.Message = report;
            ViewBag.EnquiryDownload.SchoolLogo = obj.SchoolLogo;
            string newimageurl = ViewBag.EnquiryDownload.SchoolLogo;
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
            ViewBag.EnquiryDownload.SchoolLogo = "../Content/TempImage/" + newurl;
            return View();
        }

        public ActionResult DownloadenqPDFform(string report = "")
        {
            try
            {
                EnquiryDownload obj = new EnquiryDownload();
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                int SchoolID = SchoolCode.getSchoolId(userid);
                obj.SchoolID = SchoolID;
                obj = eq.DownloadenqPDFform(SchoolID);
                ViewBag.EnquiryDownload = obj;
                ViewBag.Message = report;
                ViewBag.EnquiryDownload.SchoolLogo = obj.SchoolLogo;
                string newimageurl = ViewBag.EnquiryDownload.SchoolLogo;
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
                ViewBag.EnquiryDownload.SchoolLogo = "../Content/TempImage/" + newurl;
            }
            catch (Exception ex)
            {
            }
            return View();
        }

        public JsonResult RemoveImages(string Img)
        {
            string[] Imgs = Img.Split('~');
            foreach (string path in Imgs)
            {
                var filePath = _env.WebRootPath + path;
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
            return Json("");
        }

        public ActionResult DownloadAdmPDFform(string report = "")
        {
            DownloadAdmissionForm obj = new DownloadAdmissionForm();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            obj.SchoolID = SchoolID;
            obj = eq.DownloadAdmPDFform(SchoolID);
            ViewBag.AdmissionFormDownload = obj;
            ViewBag.Message = report;

            string newimageurl = ViewBag.AdmissionFormDownload.SchoolLogo;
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
            ViewBag.AdmissionFormDownload.SchoolLogo = "../Content/TempImage/" + newurl;
            return View();
        }

        public ActionResult AdmissionDownload(int ID = 0, string report = "")
        {
            DownloadAdmissionForm obj = new DownloadAdmissionForm();
            obj = eq.AdmissionDownload(ID);
            ViewBag.AdmDownload = obj;
            ViewBag.Message = report;
            string newimageurl = ViewBag.AdmDownload.SchoolLogo;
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
            ViewBag.AdmDownload.SchoolLogo = "../Content/TempImage/" + newurl;

            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Enquiry(Enquiry obj)
        {
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                int result = -1;

                int SchoolID = SchoolCode.getSchoolId(userid);
                obj.SchoolID = SchoolID;
                string Mode = "";
                string Message = "";
                if (obj.ID == 0)
                {
                    Mode = "Insert";
                }
                else
                {
                    Mode = "Update";
                }
                eq.EnquiryForm(obj, userid, out result, out Message, Mode);

                if (result > 0)
                {
                    // Save the enquiry discount. An Admin / Super Admin saving the
                    // enquiry approves it immediately; anyone else's discount goes
                    // to the approval queue as Pending.
                    int discountResult;
                    string discountMessage;
                    string discountStatus;
                    bool canApprove = CanApproveEnquiryDiscount();
                    eq.SaveEnquiryDiscount(result, SchoolID, obj.DiscountAllowed, obj.DiscountAmount,
                        obj.DiscountReason, userid, canApprove, out discountResult, out discountMessage, out discountStatus);

                    if (discountResult > 0 && string.Equals(discountStatus, "Pending", StringComparison.OrdinalIgnoreCase))
                    {
                        await _adminNotifier.SendApprovalRequestAsync(SchoolID, "Enquiry Discount Approval",
                            "A discount of <strong>" + System.Net.WebUtility.HtmlEncode(Convert.ToString(obj.DiscountAmount)) +
                            "</strong> was requested for enquiry #" + result + ". Reason: " +
                            System.Net.WebUtility.HtmlEncode(obj.DiscountReason ?? "") + ".", userid);
                    }

                    TempData["Successmsg"] = discountResult > 0
                        ? Message + " " + discountMessage
                        : Message;
                }
                else
                {
                    TempData["Errormsg"] = string.IsNullOrEmpty(Message) ? "Save failed (no message returned)." : Message;
                }
            }
            catch (Exception ex)
            {
                // TEMPORARY DEBUG LINE — root cause pakadne ke baad hata dena
                TempData["Errormsg"] = "DEBUG: " + ex.Message +
                    (ex.InnerException != null ? " | Inner: " + ex.InnerException.Message : "");
            }
            return RedirectToAction("Enquiry");
        }

        // ============================================================
        // Multiple-children enquiry save.
        // A single parent with more than one child posts ONE list where
        // each element is a full Enquiry (student + its own Class/Stream)
        // and the parent/address/follow-up fields are shared (repeated by
        // the client). Each child is saved as its own enquiry record so the
        // parent only fills the form once. Works for children in the same
        // class as well as different classes.
        // ============================================================
        [HttpPost]
        public async Task<ActionResult> EnquiryMulti(List<Enquiry> children)
        {
            try
            {
                if (children == null || children.Count == 0)
                {
                    string noChildMsg = "No child details received. Please add at least one child.";
                    TempData["Errormsg"] = noChildMsg;
                    return Json(new { success = false, saved = 0, message = noChildMsg });
                }

                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                int SchoolID = SchoolCode.getSchoolId(userid);

                int saved = 0;
                var errors = new List<string>();

                foreach (var child in children)
                {
                    if (child == null) continue;

                    // Skip rows where the child has no name at all (defensive).
                    if (string.IsNullOrWhiteSpace(child.Stu_FName) &&
                        string.IsNullOrWhiteSpace(child.Stu_MName) &&
                        string.IsNullOrWhiteSpace(child.stu_LName))
                    {
                        continue;
                    }

                    child.SchoolID = SchoolID;

                    int result = -1;
                    string Message = "";
                    // Multi-child submission always creates NEW enquiry records.
                    eq.EnquiryForm(child, userid, out result, out Message, "Insert");

                    if (result > 0)
                    {
                        int discountResult;
                        string discountMessage;
                        string discountStatus;
                        eq.SaveEnquiryDiscount(result, SchoolID, child.DiscountAllowed, child.DiscountAmount,
                            child.DiscountReason, userid, CanApproveEnquiryDiscount(),
                            out discountResult, out discountMessage, out discountStatus);

                        if (discountResult > 0 && string.Equals(discountStatus, "Pending", StringComparison.OrdinalIgnoreCase))
                        {
                            await _adminNotifier.SendApprovalRequestAsync(SchoolID, "Enquiry Discount Approval",
                                "A discount of <strong>" + System.Net.WebUtility.HtmlEncode(Convert.ToString(child.DiscountAmount)) +
                                "</strong> was requested for enquiry #" + result + ". Reason: " +
                                System.Net.WebUtility.HtmlEncode(child.DiscountReason ?? "") + ".", userid);
                        }
                        saved++;
                    }
                    else
                    {
                        string childName = string.Join(" ",
                            new[] { child.Stu_FName, child.Stu_MName, child.stu_LName }
                                .Where(s => !string.IsNullOrWhiteSpace(s)));
                        errors.Add((string.IsNullOrWhiteSpace(childName) ? "A child" : childName) +
                                   ": " + (string.IsNullOrEmpty(Message) ? "save failed" : Message));
                    }
                }

                // The caller is an AJAX post, so return the outcome as JSON: a redirect
                // would be followed silently by the XHR and swallow the TempData message,
                // leaving the user with no confirmation at all.
                if (saved > 0 && errors.Count == 0)
                {
                    string okMsg = saved == 1
                        ? "Enquiry saved successfully."
                        : "All " + saved + " children saved successfully.";
                    TempData["Successmsg"] = okMsg;
                    return Json(new { success = true, saved = saved, message = okMsg });
                }
                else if (saved > 0)
                {
                    string partMsg = saved + " saved, but some failed — " + string.Join(" | ", errors);
                    TempData["Errormsg"] = partMsg;
                    return Json(new { success = false, saved = saved, message = partMsg });
                }
                else
                {
                    string failMsg = "No records saved — " + string.Join(" | ", errors);
                    TempData["Errormsg"] = failMsg;
                    return Json(new { success = false, saved = 0, message = failMsg });
                }
            }
            catch (Exception ex)
            {
                string dbgMsg = "DEBUG: " + ex.Message +
                    (ex.InnerException != null ? " | Inner: " + ex.InnerException.Message : "");
                TempData["Errormsg"] = dbgMsg;
                return Json(new { success = false, saved = 0, message = dbgMsg });
            }
        }

        // ============================================================
        // Enquiry discount queue (Admin / Super Admin).
        // A discount entered by enquiry staff is Pending until one of them
        // approves it here. The enquiry itself is never blocked. 
        // ============================================================

        [HttpGet]
        public JsonResult GetEnquiryDiscount(int id)
        {
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                string userid = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "";
                int SchoolID = SchoolCode.getSchoolId(userid);
                DataTable dt = eq.GetEnquiryDiscount(id, SchoolID);
                if (dt == null || dt.Rows.Count == 0)
                    return Json(new { success = true, discount = (object)null });

                DataRow r = dt.Rows[0];
                return Json(new
                {
                    success = true,
                    discount = new
                    {
                        allowDiscount = Convert.ToInt32(r["AllowDiscount"]) == 1,
                        amount = Convert.ToDecimal(r["DiscountAmount"]),
                        reason = Convert.ToString(r["Reason"]),
                        status = Convert.ToString(r["Status"]),
                        requestedBy = Convert.ToString(r["RequestedBy"]),
                        approvedBy = Convert.ToString(r["ApprovedBy"]),
                        approvalRemarks = Convert.ToString(r["ApprovalRemarks"])
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Unable to load the discount." });
            }
        }

        [HttpGet]
        public JsonResult GetEnquiryDiscountRequests()
        {
            try
            {
                if (!CanApproveEnquiryDiscount())
                {
                    return new JsonResult(new { success = false, message = "Only an Admin or Super Admin can view discount requests.", requests = new List<Dictionary<string, object>>() })
                    {
                        StatusCode = StatusCodes.Status403Forbidden
                    };
                }

                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                string userid = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "";
                int SchoolID = SchoolCode.getSchoolId(userid);
                DataTable dt = eq.GetPendingEnquiryDiscounts(SchoolID);

                return Json(new { success = true, requests = DataTableToRows(dt) });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Unable to load discount requests.", requests = new List<Dictionary<string, object>>() });
            }
        }

        [HttpPost]
        public async Task<JsonResult> ReviewEnquiryDiscount(int id, bool approve, string remarks)
        {
            try
            {
                if (!CanApproveEnquiryDiscount())
                {
                    return new JsonResult(new { success = false, message = "Only an Admin or Super Admin can confirm an enquiry discount." })
                    {
                        StatusCode = StatusCodes.Status403Forbidden
                    };
                }

                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                string userid = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "";
                int SchoolID = SchoolCode.getSchoolId(userid);

                int result;
                string message;
                eq.ReviewEnquiryDiscount(id, SchoolID, approve, userid, remarks, out result, out message);

                if (result > 0)
                {
                    ActivityLogDAL.Write(HttpContext, SchoolID, "Enquiry Discount",
                        approve ? "Discount Approved" : "Discount Rejected", "Enquiry", id.ToString(),
                        (approve ? "Discount confirmed for enquiry #" : "Discount refused for enquiry #") + id +
                        (string.IsNullOrWhiteSpace(remarks) ? "." : ". Remarks: " + remarks));

                    await _adminNotifier.SendApprovalDecisionAsync(SchoolID, "Enquiry Discount Approval", approve,
                        "Discount request for enquiry #" + id + "." +
                        (string.IsNullOrWhiteSpace(remarks) ? "" : " Remarks: " + System.Net.WebUtility.HtmlEncode(remarks)),
                        userid);
                }

                return Json(new { success = result > 0, message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Something went wrong while processing the discount." });
            }
        }

        // ============================================================
        // Enquiry delete-request workflow.
        // An enquiry can no longer be deleted directly: the user supplies a
        // mandatory reason, the request reaches the admin, and only an admin
        // approval removes the enquiry.
        // ============================================================

        // Every module writes to the shared DeleteRequests table.
        readonly DeleteRequestDAL deleteReq = new DeleteRequestDAL();

        [HttpGet]
        public JsonResult GetEnquiryDeleteInfo(int id)
        {
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                string userid = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "";
                int SchoolID = SchoolCode.getSchoolId(userid);

                string error;
                DataTable dt = deleteReq.GetDeleteInfo(DeleteRequestDAL.ModuleEnquiry, id, SchoolID, out error);
                if (!string.IsNullOrEmpty(error))
                {
                    return Json(new { success = false, message = error });
                }
                if (dt == null || dt.Rows.Count == 0)
                {
                    return Json(new { success = false, message = "This enquiry was not found." });
                }

                DataRow r = dt.Rows[0];
                return Json(new
                {
                    success = true,
                    enquiryId = Convert.ToInt32(r["RecordID"]),
                    enqNo = Convert.ToString(r["RecordNo"]),
                    studentName = Convert.ToString(r["StudentName"]),
                    hasPendingRequest = Convert.ToInt32(r["HasPendingRequest"]) == 1
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Unable to load the enquiry details." });
            }
        }

        [HttpPost]
        public JsonResult RequestEnquiryDelete(int id, string reason)
        {
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                string userid = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "";
                string userId = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
                int SchoolID = SchoolCode.getSchoolId(userid);

                int result;
                string message;
                deleteReq.CreateDeleteRequest(DeleteRequestDAL.ModuleEnquiry, id, SchoolID, userId, userid, reason, out result, out message);

                if (result > 0)
                {
                    ActivityLogDAL.Write(HttpContext, SchoolID, "Deletion Request", "Delete Request", "Enquiry", id.ToString(),
                        "Deletion requested for enquiry #" + id + ". Reason: " + reason);
                }

                return Json(new { success = result > 0, message = message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Something went wrong while sending the delete request." });
            }
        }

        /// <summary>
        /// Delete requests for the current school. Admins get every request;
        /// other users only get the requests they raised themselves.
        /// </summary>
        [HttpGet]
        public JsonResult GetEnquiryDeleteRequests()
        {
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                string userid = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "";
                string userId = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
                int SchoolID = SchoolCode.getSchoolId(userid);

                bool isAdmin = deleteReq.IsDeleteAdmin(userId);
                string error;
                DataTable dt = deleteReq.GetDeleteRequests(DeleteRequestDAL.ModuleEnquiry, SchoolID, userid, isAdmin, out error);
                if (!string.IsNullOrEmpty(error))
                {
                    return Json(new { success = false, message = error, isAdmin = isAdmin, requests = new List<Dictionary<string, object>>() });
                }

                return Json(new { success = true, isAdmin = isAdmin, requests = DataTableToRows(dt) });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Unable to load the delete requests.", requests = new List<Dictionary<string, object>>() });
            }
        }

        /// <summary>
        /// Admin verification of a pending request. Approving soft-deletes the
        /// enquiry; rejecting leaves it untouched. Everybody else is refused.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> ReviewEnquiryDeleteRequest(int requestId, bool approve, string remarks)
        {
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                string userid = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "";
                string userId = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";

                if (!deleteReq.IsDeleteAdmin(userId))
                {
                    return new JsonResult(new { success = false, message = "Only an admin can verify or reject a delete request." })
                    {
                        StatusCode = StatusCodes.Status403Forbidden
                    };
                }

                int SchoolID = SchoolCode.getSchoolId(userid);
                int result;
                string message;
                deleteReq.ReviewDeleteRequest(requestId, approve, userid, remarks, SchoolID, out result, out message);

                if (result > 0)
                {
                    ActivityLogDAL.Write(HttpContext, SchoolID, "Deletion Request", approve ? "Delete Approved" : "Delete Rejected",
                        "DeleteRequest", requestId.ToString(),
                        approve
                            ? "Permission granted for deletion. Remarks: " + remarks
                            : "Deletion permission refused, record kept. Remarks: " + remarks);

                    await _adminNotifier.SendApprovalDecisionAsync(SchoolID, "Delete Request", approve,
                        "Deletion request #" + requestId +
                        (string.IsNullOrWhiteSpace(remarks) ? "." : ". Remarks: " + System.Net.WebUtility.HtmlEncode(remarks)),
                        userid);
                }

                return Json(new { success = result > 0, message = message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Something went wrong while processing the delete request." });
            }
        }

        // ============================================================
        // Enquiry deletion log (admin). Shows every deletion request with the
        // user who asked, the authority who approved / rejected it and the
        // reason. Deleted enquiries are only marked inactive, so their details
        // can still be inspected here afterwards.
        // ============================================================

        [HttpGet]
        public IActionResult EnquiryDeleteLog()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!eq.IsEnquiryAdmin(userId))
            {
                TempData["Errormsg"] = "Only an administrator can open the enquiry deletion log.";
                return RedirectToAction("EnqFollowupFilter");
            }
            return View();
        }

        [HttpGet]
        public JsonResult GetEnquiryDeleteLog(string module, string status, string fromDate, string toDate, string search)
        {
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                string userid = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "";
                string userId = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";

                if (!deleteReq.IsDeleteAdmin(userId))
                {
                    return new JsonResult(new { success = false, message = "Only an administrator can view the deletion log." })
                    {
                        StatusCode = StatusCodes.Status403Forbidden
                    };
                }

                int SchoolID = SchoolCode.getSchoolId(userid);
                string error;
                DataTable dt = deleteReq.GetDeleteLog(SchoolID, module, status, fromDate, toDate, search, out error);
                if (!string.IsNullOrEmpty(error))
                {
                    return Json(new { success = false, message = error, requests = new List<Dictionary<string, object>>() });
                }
                return Json(new { success = true, requests = DataTableToRows(dt) });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Unable to load the deletion log.", requests = new List<Dictionary<string, object>>() });
            }
        }

        /// <summary>
        /// Details of a deleted record (Enquiry / Registration / Admission) as it
        /// was when the deletion was requested. The IsActive flag is ignored on
        /// purpose so the record stays readable.
        /// </summary>
        [HttpGet]
        public JsonResult GetArchivedEnquiryDetail(string module, int id)
        {
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                string userid = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "";
                string userId = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";

                if (!deleteReq.IsDeleteAdmin(userId))
                {
                    return new JsonResult(new { success = false, message = "Only an administrator can open archived records." })
                    {
                        StatusCode = StatusCodes.Status403Forbidden
                    };
                }

                int SchoolID = SchoolCode.getSchoolId(userid);
                string error;
                DataTable dt = deleteReq.GetArchivedRecord(module, id, SchoolID, out error);
                if (!string.IsNullOrEmpty(error) || dt == null || dt.Rows.Count == 0)
                {
                    return Json(new { success = false, message = string.IsNullOrEmpty(error) ? "This record was not found." : error });
                }

                DataRow r = dt.Rows[0];
                var detail = new Dictionary<string, object>();
                foreach (DataColumn c in dt.Columns)
                {
                    detail[c.ColumnName] = r[c] == DBNull.Value ? "" : r[c];
                }
                return Json(new { success = true, detail = detail });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Unable to load the archived record details." });
            }
        }

        private List<Dictionary<string, object>> DataTableToRows(DataTable dt)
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

        [HttpPost]
        public string UploadDocumentFile(IFormFile MyUploader)
        {
            var guid = Guid.NewGuid();
            string GuidVAl = guid.ToString();
            string bucketName = "mybucket005";
            string filename = MyUploader.FileName;
            string Key = "SchoolImages/" + GuidVAl + filename;
            string AmazonLogoUrl = "";
            string filepath = _env.WebRootPath + "\\SchoolSetUpPhotos\\" + filename;
            IAmazonS3 client;

            try
            {
                if (MyUploader.Length > 0)
                {
                    var myUniqueFileName = Convert.ToString(Guid.NewGuid());
                    var fileExtension = Path.GetExtension(filename);
                    var Filepath = Directory.GetCurrentDirectory() + "\\wwwroot\\SchoolSetUpPhotos\\";
                    List<string> uploadedFiles = new List<string>();
                    if (!Directory.Exists(Filepath))
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(Filepath));
                    }
                    using (FileStream stream = new FileStream(Path.Combine(Filepath, filename), FileMode.Create))
                    {
                        MyUploader.CopyTo(stream);
                        uploadedFiles.Add(filename);
                    }
                }
                using (client = new AmazonS3Client("AKIAQSRYDQUBHVYWQ55E", "EonAbsYt/thrU8Wmmc3QPStq+arGT0aeHlJWzvz7", Amazon.RegionEndpoint.APSouth1))
                {
                    var fileTransferUtility = new TransferUtility(client);

                    var fileTransferUtilityUploadRequest = new TransferUtilityUploadRequest
                    {
                        BucketName = bucketName,
                        FilePath = filepath,
                        StorageClass = S3StorageClass.StandardInfrequentAccess,
                        Key = Key,
                        PartSize = 6291456,
                        CannedACL = S3CannedACL.NoACL
                    };
                    fileTransferUtility.UploadAsync(fileTransferUtilityUploadRequest).GetAwaiter().GetResult();
                    AmazonLogoUrl = GeneratePreSignedURL(bucketName, Key);
                    new System.Threading.Thread(() =>
                    {
                        System.IO.File.Delete(filepath);
                    }).Start();
                }
            }
            catch (AmazonS3Exception s3Exception)
            {
            }
            return AmazonLogoUrl;
        }

        public static string GeneratePreSignedURL(string bucketName, string keyName)
        {
            string urlString = "";
            string amazonUrl = "https://" + bucketName + ".s3.amazonaws.com";

            try
            {
                urlString = string.Format("{0}/{1}", amazonUrl, keyName);
            }
            catch (AmazonS3Exception amazonS3Exception)
            {
            }
            catch (Exception e)
            {
            }

            return urlString;
        }

        public JsonResult loadAdmissionMasterData(int id)
        {
            DataSet dt = new DataSet();
            dt = eq.loadAdmissionMasterData(id);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadEnquiryMasterData(int id)
        {
            DataTable dt = new DataTable();
            dt = eq.loadEnquiryMasterData(id);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadEnqClass(int id)
        {
            DataTable dt = new DataTable();
            dt = eq.loadEnqClass(id);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadEnqStatus()
        {
            DataTable dt = new DataTable();
            dt = eq.loadEnqStatus();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadStatusEnqF()
        {
            DataTable dt = new DataTable();
            dt = eq.loadStatusEnqF();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadAdmStatus()
        {
            DataTable dt = new DataTable();
            dt = eq.loadAdmStatus();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadStream()
        {
            DataTable dt = new DataTable();
            dt = eq.loadStream();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadAdmissionCategory()
        {
            DataTable dt = new DataTable();
            dt = eq.loadAdmissionCategory();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult GetEnquiryGrid()
        {
            List<ColumnGridMaster> list = new List<ColumnGridMaster>();
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                list = eq.GetEnquiryGrid(userid, "GetEnquiryGrid");
            }
            catch (Exception ex)
            {
            }
            return Json(list);
        }

        // public JsonResult loadEnquiryData(string selectedColumns)
        // {
        //     DataSet dt = new DataSet();
        //     var claimsIdentity = (ClaimsIdentity)this.User.Identity;
        //     var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
        //     string userid = claim.Value;

        //     int SchoolID = SchoolCode.getSchoolId(userid);

        //     dt = eq.loadEnquiryData(userid, SchoolID, selectedColumns);
        //     return Json(JsonConvert.SerializeObject(dt));
        // }


public JsonResult loadEnquiryData(string selectedColumns)
{
    DataSet dt = new DataSet();
    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
    string userid = claim.Value;

    int SchoolID = SchoolCode.getSchoolId(userid);

    string debugError = "";
    dt = eq.loadEnquiryData(userid, SchoolID, selectedColumns, out debugError);

    if (!string.IsNullOrEmpty(debugError))
        return Json(new { error = debugError });

    return Json(JsonConvert.SerializeObject(dt));
}

        public JsonResult loadFollowUpFEnquiry()
        {
            DataTable dt = new DataTable();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;

            int SchoolID = SchoolCode.getSchoolId(userid);
            dt = eq.loadFollowUpFEnquiry(SchoolID);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadEnqFollowUpGrid(int id)
        {
            DataTable dt = new DataTable();
            dt = eq.loadEnqFollowUpGrid(id);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadPaymentMode()
        {
            DataTable dt = new DataTable();
            dt = eq.loadPaymentMode();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadOccupation()
        {
            DataTable dt = new DataTable();
            dt = eq.loadOccupation();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadQualification()
        {
            DataTable dt = new DataTable();
            dt = eq.loadQualification();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult getStatusData(int id)
        {
            DataTable dt = new DataTable();
            dt = eq.getENQStatusData(id);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult getAdmData(int id)
        {
            DataTable dt = new DataTable();
            dt = eq.getAdmData(id);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadEnqUsers()
        {
            DataTable dt = new DataTable();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;

            int SchoolID = SchoolCode.getSchoolId(userid);
            dt = eq.loadEnqUsers(SchoolID);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public int saveStatus(int Enq_status, int ID, string Enq_Remarks)
        {
            int result = -1;
            try
            {
                eq.saveStatus(Enq_status, ID, Enq_Remarks);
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

        public JsonResult EnquiryFilter(int FSession, int FStream, int Fclass, int Fstatus, string Source, string SubSource, string startDate, string endDate, string FEnqType, string selectedColumns)
        {
            DataSet dt = new DataSet();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            dt = eq.EnquiryFilter(FSession, FStream, Fclass, Fstatus, Source, SubSource, startDate, endDate, FEnqType, SchoolID, userid, selectedColumns);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult FilterFollowupEnq(int Fclass, int FStream, string startDate, string endDate)
        {
            DataTable dt = new DataTable();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            dt = eq.FilterFollowupEnq(Fclass, FStream, startDate, endDate, SchoolID);
            return Json(JsonConvert.SerializeObject(dt));
        }




        // public int saveActiondata(int ids)
        // {
        //     int result;
        //     try
        //     {
        //         result = eq.saveAction(ids, "copyEnqdata");
        //         if (result > 0)
        //         {
        //             return result;
        //         }
        //     }
        //     catch (Exception ex)
        //     {
        //         return result = -1;
        //     }
        //     return result;
        // }



public JsonResult saveActiondata(int ids)
{
    int result = -1;
    string errorMsg = "";
    try
    {
        result = eq.saveAction(ids, "copyEnqdata");
    }
    catch (Exception ex)
    {
        result = -1;
        errorMsg = ex.Message + (ex.InnerException != null ? " | Inner: " + ex.InnerException.Message : "");
    }
    return Json(new { result = result, error = errorMsg });
}

        public ActionResult EnqFollowupFilter()
        {
            // An enquiry can only be deleted through a reasoned request that an
            // admin approves: show the verification controls to admins only.
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            ViewBag.IsEnquiryAdmin = eq.IsEnquiryAdmin(userId);
            return View();
        }

        [HttpPost]
        public IActionResult UploadExcel(IFormFile uploadFile)
        {
            try
            {
                if (uploadFile == null || uploadFile.Length == 0)
                    return Json(new { success = false, message = "No File Selected" });

                string errorMessage;
                DataTable dt = StudentHelper.ReadExcelFile(uploadFile, out errorMessage);

                if (dt == null)
                {
                    return Json(new { success = false, message = errorMessage });
                }

                List<string> expectedColumns = new List<string>()
                {
                    "SNO","ADMN_NO","Registration_No","STUDENT_NAME","Gender",
                    "ADMISSION_SESSION","CLASS_NAME","SECTION","STREAM",
                    "SOCIAL_CATEGORY","CLASS_ROLLNO","BloodGroup",
                    "DATE_OF_BIRTH","DATE_OF_ADMISSION","DATE_OF_Joining",
                    "HOUSE","ApaarID","AadharNO","PENNo","Admission_Category",
                    "FATHER_NAME","FATHER_CONTACTNO","FATHER_EMAILID",
                    "Father_Qualification","Father_Occupation",
                    "MOTHER_NAME","MOTHER_CONTACTNO","Mother_EMAILID",
                    "Mother_Qualification","Mother_Occupation",
                    "Corresponding_Address","Pincode",
                    "COUNTRY","STATE","CITY",
                    "PERMANENT_ADDRESS","CPINCODE","CCOUNTRY","CSTATE","CCITY",
                    "Sibling_StudentID"
                };

                List<string> excelColumns = dt.Columns
                    .Cast<DataColumn>()
                    .Select(c => c.ColumnName.Trim())
                    .ToList();

                var missingColumns = expectedColumns
                    .Where(col => !excelColumns
                        .Any(ec => ec.Equals(col, StringComparison.OrdinalIgnoreCase)))
                    .ToList();

                if (missingColumns.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "Missing Columns: " + string.Join(", ", missingColumns)
                    });
                }

                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                int SchoolID = SchoolCode.getSchoolId(userid);
                eq.UploadExcel(dt, userid, SchoolID, out int result, out string Message);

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
            return RedirectToAction("Enquiry");
        }

        [HttpPost]
        public IActionResult UploadAdmissionExcel(IFormFile uploadFile)
        {
            try
            {
                if (uploadFile == null || uploadFile.Length == 0)
                    return Json(new { success = false, message = "No File Selected" });

                string errorMessage;
                DataTable dt = StudentHelper.ReadExcelFile(uploadFile, out errorMessage);

                if (dt == null)
                {
                    return Json(new { success = false, message = errorMessage });
                }

                List<string> expectedColumns = new List<string>()
                {
                    "SNO","ADMN_NO","Registration_No","STUDENT_NAME","Student_Email","Student_CONTACTNO","Gender","Current_Session",
                    "ADMISSION_SESSION","CLASS_NAME","SECTION","STREAM",
                    "SOCIAL_CATEGORY","CLASS_ROLLNO","BloodGroup",
                    "DATE_OF_BIRTH","DATE_OF_ADMISSION","DATE_OF_Joining",
                    "HOUSE","ApaarID","AadharNO","PENNo","Admission_Category",
                    "FATHER_NAME","FATHER_CONTACTNO","FATHER_EMAILID",
                    "Father_Qualification","Father_Occupation",
                    "MOTHER_NAME","MOTHER_CONTACTNO","Mother_EMAILID",
                    "Mother_Qualification","Mother_Occupation",
                    "Corresponding_Address","Pincode",
                    "COUNTRY","STATE","CITY",
                    "PERMANENT_ADDRESS","CPINCODE","CCOUNTRY","CSTATE","CCITY",
                    "Sibling_StudentID"
                };

                List<string> excelColumns = dt.Columns
                    .Cast<DataColumn>()
                    .Select(c => c.ColumnName.Trim())
                    .ToList();

                var missingColumns = expectedColumns
                    .Where(col => !excelColumns
                        .Any(ec => ec.Equals(col, StringComparison.OrdinalIgnoreCase)))
                    .ToList();

                if (missingColumns.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "Missing Columns: " + string.Join(", ", missingColumns)
                    });
                }

                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                int SchoolID = SchoolCode.getSchoolId(userid);
                eq.UploadExcel(dt, userid, SchoolID, out int result, out string Message);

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
            return RedirectToAction("Enquiry");
        }
    }
}