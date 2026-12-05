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
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.WebUtilities;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Identity;
using System.Linq;
using Microsoft.Data.SqlClient;
using System.Reflection.PortableExecutable;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERPSolutions.Controllers
{

    public class SetUpController : Controller
    {
        private IHostingEnvironment _env;
        private readonly UserManager<IdentityUser> _userManager;

        public SetUpController(IHostingEnvironment env, UserManager<IdentityUser> userManager)
        {
            _env = env;
            _userManager = userManager;

        }

        SetUpDAL sd = new SetUpDAL();
        HelperDAL SchoolCode = new HelperDAL();

        // The role is stored in AspNetRoles as "Super Admin" (with a space), so
        // IsInRole("SuperAdmin") never matches - both spellings are accepted.
        private bool IsSuperAdmin =>
            User.IsInRole("Super Admin") || User.IsInRole("SuperAdmin");

        private bool CanManageRegisteredEmail =>
            User.IsInRole("Admin") || IsSuperAdmin;

        public IActionResult Index()
        {
            return View();
        }
        public ActionResult SchoolMaster()
        {
            return View();
        }
        public ActionResult schoolsetupExtra(int id = 0)
        {
            schoolsetupExtra obj = new schoolsetupExtra();
            obj = sd.getSchoolMasterExtraDetails(id);
            ViewBag.schoolDetails = obj;
            return View();
        }
        public JsonResult loadSchoolMasterData(int id)
        {
            DataTable dt = new DataTable();
            dt = sd.loadSchoolMasterData(id);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public int deletewingData(int id)
        {
            int result = 0;
            result = sd.deletewingData(id);
            return result;
        }
        public JsonResult getwingData(int id)
        {
            DataTable dt = new DataTable();
            dt = sd.getwingData(id);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadAcademicDetails(int schoolid)
        {
            DataTable dt = new DataTable();
            dt = sd.loadAcademicDetails(schoolid);
            return Json(JsonConvert.SerializeObject(dt));
        }

        // public JsonResult loadsession()
        // {
        //     DataTable dt = new DataTable();
        //     dt = sd.loadsession();
        //     return Json(JsonConvert.SerializeObject(dt));
        // }


public JsonResult loadsession()
{
    var userid = User.Identity.Name;
    var schoolId = SchoolCode.getSchoolId(userid);

    DataTable dt = sd.loadsession(schoolId);

    return Json(JsonConvert.SerializeObject(dt));
}
        public JsonResult getSchoolWithBranch()
        {
            DataTable dt = new DataTable();
            dt = sd.getSchoolWithBranch();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadWing(int schoolid)
        {
            DataTable dt = new DataTable();
            dt = sd.loadWing(schoolid);
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult loadStream()
        {
            DataTable dt = new DataTable();
            dt = sd.loadStream();
            return Json(JsonConvert.SerializeObject(dt));
        }
       
        public JsonResult getWing(int schoolid)
        {
            DataTable dt = new DataTable();
            dt = sd.getWing(schoolid);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult getAllSchoolLogoAndImage()
        {
            DataTable dt = new DataTable();
            dt = sd.getAllSchoolLogoAndImage();
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult getAllSchoolLogoAndImagewithSchoolWise(int id)
        {
            DataTable dt = new DataTable();
            dt = sd.getAllSchoolLogoAndImagewithSchoolWise(id);
            return Json(JsonConvert.SerializeObject(dt));
        }


        public JsonResult loadSchoolData()
        {
            DataTable dt = new DataTable();
            dt = sd.loadSchoolData();
            // Attach IsActive so the grid can show which school is currently
            // activated for this user and offer an Activate button for the rest.
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userEmail = claim != null ? claim.Value : "";
                var userSchools = SchoolCode.GetSchools(userEmail);
                dt.Columns.Add("IsActive", typeof(bool));
                foreach (DataRow row in dt.Rows)
                {
                    int sid = Convert.ToInt32(row["schoolid"]);
                    var match = userSchools.FirstOrDefault(x => x.SchoolId == sid);
                    row["IsActive"] = match != null && match.IsActive;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[loadSchoolData] " + ex.Message);
            }
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult loadBoardData()
        {
            DataTable dt = new DataTable();
            dt = sd.loadBoardmaterData();
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult loadAcademicSessionData()
        {
            DataTable dt = new DataTable();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            dt = sd.loadAcademicSessionData(SchoolID);
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult loadRoleData()
        {
            DataTable dt = new DataTable();
            dt = sd.loadRoleData();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadPermissionData()
        {
            DataTable dt = new DataTable();
            dt = sd.loadPermissionData();
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult loadSideBarPermissionData()
        {
            DataTable dt = new DataTable();
            dt = sd.SideBarPermissionData();
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult loadSchoolUserData()
        {
            DataTable dt = new DataTable();
            dt = sd.loadSchoolUserData();
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult loadUserRoleMaster()
        {
            DataTable dt = new DataTable();
            dt = sd.loadUserRoleMaster();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadRolePermissionMaster()
        {
            DataTable dt = new DataTable();
            dt = sd.loadRolePermissionMaster();
            return Json(JsonConvert.SerializeObject(dt));
        }


        public JsonResult loadRoleEnqColMaster()
        {
            DataTable dt = new DataTable();
            dt = sd.loadRoleEnqColMaster();
            return Json(JsonConvert.SerializeObject(dt));
        }


        public JsonResult AllRoleList()
        {
            List<RoleMaster> list = new List<RoleMaster>();
            try
            {
                list = sd.LoadRoleMaster("loadRoleData");
            }

            catch (Exception ex)
            {

            }
            return Json(list);

        }

        public JsonResult AllTypeList()
        {
            List<GridTypeMaster> list = new List<GridTypeMaster>();
            try
            {
                list = sd.LoadGridType("LoadGridType");
            }

            catch (Exception ex)
            {

            }
            return Json(list);

        }

        public JsonResult AllPermissionList()
        {
            List<PermissionMaster> list = new List<PermissionMaster>();
            try
            {
                list = sd.AllPermissionList("GetAllPermission");
            }

            catch (Exception ex)
            {

            }
            return Json(list);

        }

        public JsonResult AllEnquiryColumnList(int selectedTypeID)
        {
            List<ColumnGridMaster> list = new List<ColumnGridMaster>();
            try
            {
                list = sd.AllEnquiryColumnList(selectedTypeID,"GetAllEnqColumn");
            }

            catch (Exception ex)
            {

            }
            return Json(list);

        }

        public JsonResult loadClassData()
        {
            DataTable dt = new DataTable();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            dt = sd.loadClassData(SchoolID);
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult loadsectioData()
        {
            DataTable dt = new DataTable();
            dt = sd.loadsectioData();
            return Json(JsonConvert.SerializeObject(dt));
        }


        public JsonResult admissioncategoryData()
        {
            DataTable dt = new DataTable();

            dt = sd.admissioncategoryData();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadStreameData()
        {
            DataTable dt = new DataTable();
            dt = sd.loadStreameData();
            return Json(JsonConvert.SerializeObject(dt));
        }

        [HttpPost]

        public ActionResult SaveWing(wing obj)
        {
            int id = obj.schoolId;
            try
            {
                int result = -1;
                string Mode = "";
                string Message = "";
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                Mode = obj.wingId > 0 ? "update" : "insert";
                sd.SaveWing(obj, userid, out result, out Message, Mode);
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
            return RedirectToAction("schoolsetupExtra", new { id = id });

        }

        // public IActionResult SaveSchoolMaster(SchoolSetup obj, IFormFile uploadFile, IFormFile uploadFile2)
        [HttpPost]
        public ActionResult saveSchoolMaster(SchoolSetup obj)
        {
                try
                {
                    int result = -1;
                    string Mode = "";
                    string Message = "";
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity != null ? claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email) : null;
                string userid = claim != null ? claim.Value : "";
                obj.EnteredBy = userid;
                if (obj.SchoolId == 0)
                    {
                        Mode = "Insert";
                    }
                    else
                    {
                        Mode = "Update";
                    }
                    sd.SchoolMaster(obj, out result, out Message, Mode);
                    result = result;
                    Message = Message;
                    // When a brand-new school is created, automatically link the
                    // current user to it so it appears in the School Change modal
                    // and can be activated. This keeps each school's data isolated
                    // per school ID (the user can then Activate it and only that
                    // school's data is shown everywhere).
                    if (Mode == "Insert" && result > 0)
                    {
                        sd.LinkSchoolToUser(result, userid);
                    }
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
                    TempData["Errormsg"] = "Error saving school: " + ex.Message;
                    System.Diagnostics.Debug.WriteLine("[saveSchoolMaster] " + ex.ToString());
                }
                return RedirectToAction("SchoolMaster");
          

        }

        //if (uploadFile != null)
        //{
        //    if (uploadFile.Length > 0)
        //    {

        //        //Getting FileName
        //        var fileName = Path.GetFileName(uploadFile.FileName);

        //        //Assigning Unique Filename (Guid)
        //        var myUniqueFileName = Convert.ToString(Guid.NewGuid());

        //        //Getting file Extension
        //        var fileExtension = Path.GetExtension(fileName);

        //        // Combines two strings into a path.
        //        var filepath = Directory.GetCurrentDirectory() + "\\wwwroot\\SchoolSetUpPhotos\\";
        //        // new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "SchoolSetUpPhotos")).Root + $@"\{fileName}";


        //        List<string> uploadedFiles = new List<string>();
        //        using (FileStream stream = new FileStream(Path.Combine(filepath, fileName), FileMode.Create))
        //        {
        //            uploadFile.CopyTo(stream);
        //            uploadedFiles.Add(fileName);
        //        }
        //        obj.Image = filepath + fileName;

        //        var fileName1 = Path.GetFileName(uploadFile2.FileName);

        //        //Assigning Unique Filename (Guid)
        //        var myUniqueFileName1 = Convert.ToString(Guid.NewGuid());

        //        //Getting file Extension
        //        var fileExtension1 = Path.GetExtension(fileName1);

        //        // Combines two strings into a path.
        //        var filepath1 = Directory.GetCurrentDirectory() + "\\wwwroot\\SchoolSetUpPhotos\\";
        //        // new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "SchoolSetUpPhotos")).Root + $@"\{fileName}";


        //        List<string> uploadedFiles1 = new List<string>();
        //        using (FileStream stream = new FileStream(Path.Combine(filepath1, fileName1), FileMode.Create))
        //        {
        //            uploadFile2.CopyTo(stream);
        //            uploadedFiles1.Add(fileName);
        //        }
        //        obj.schoolImage = filepath1 + fileName1;
        //    }
        //}





        public JsonResult LoadALLState()
        {
            List<state> list = new List<state>();
            try
            {
                list = sd.LoadALLState("getAllState");
            }

            catch (Exception ex)
            {

            }
            return Json(list);

        }
        public JsonResult LoadALLCity()
        {
            List<City> list = new List<City>();
            try
            {
                list = sd.LoadALLCity("getAllCity");
            }

            catch (Exception ex)
            {

            }
            return Json(list);

        }

        public JsonResult LoadCountry()
        {
            List<Country> list = new List<Country>();
            try
            {
                list = sd.LoadCountry("getCountry");
            }

            catch (Exception ex)
            {

            }
            return Json(list);

        }

        public JsonResult LoadState(int id)
        {
            List<state> list = new List<state>();
            try
            {
                list = sd.LoadState(id, "getState");
            }

            catch (Exception ex)
            {

            }
            return Json(list);

        }
        public JsonResult LoadCity(int id)
        {
            List<City> list = new List<City>();
            try
            {
                list = sd.LoadCity(id, "getCity");
            }

            catch (Exception ex)
            {

            }
            return Json(list);

        }


        public ActionResult SectionMaster()
        {

            return View();
        }
        [HttpPost]
        public ActionResult SectionMaster(SectionName obj)
        {
            if (ModelState.IsValid)
            {
                try
                {

                    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                    string userid = claim.Value;
                    obj.UserId = userid;

                    int result = -1;
                    string Mode = "";
                    string Message = "";
                    if (obj.sectionIds == 0)
                    {
                        Mode = "insert";
                    }
                    else
                    {
                        Mode = "update";
                    }
                    sd.SectionMaster(obj, out result, out Message, Mode);
                    result = result;
                    Message = Message;
                    //int result = -1;
                    //string Message = "";
                    //sd.SectionMaster(obj, out result, out Message);
                    //result = result;
                    //Message = Message;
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
                return RedirectToAction("SectionMaster");

            }
            return View(obj);


        }


        public ActionResult StreamMaster()
        {
            return View();
        }
        [HttpPost]
        public ActionResult StreamMaster(StreamName obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                    string userid = claim.Value;
                    obj.UserId = userid;

                    int result = -1;
                    string Mode = "";
                    string Message = "";
                    if (obj.StreamIds == 0)
                    {
                        Mode = "insert";
                    }
                    else
                    {
                        Mode = "update";
                    }
                    sd.StreamMaster(obj, out result, out Message, Mode);
                    result = result;
                    Message = Message;
                    //int result = -1;
                    //string Message = "";
                    //sd.StreamMaster(obj, out result, out Message);
                    //result = result;
                    //Message = Message;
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
                return RedirectToAction("StreamMaster");
            }
            return View(obj);
        }


        public ActionResult ClassMaster()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ClassMaster(Class obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                    string userid = claim.Value;
                    obj.UserId = userid;
                    int SchoolID = SchoolCode.getSchoolId(userid);
                    int result = -1;
                    string Mode = "";
                    string Message = "";
                    if (obj.ClassId == 0)
                    {
                        Mode = "Insert";
                    }
                    else
                    {
                        Mode = "Update";
                    }
                    sd.ClassMaster(obj, SchoolID, out result, out Message, Mode);
                    result = result;
                    Message = Message;
                    if (result > 0)
                    {
                        ActivityLogDAL.Write(HttpContext, SchoolID, "School Setup",
                            Mode == "Insert" ? "Create" : "Update", "Class", result.ToString(),
                            $"Class '{obj.ClassName}' (Section '{obj.SectionName}') was {(Mode == "Insert" ? "created" : "updated")}.");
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
                return RedirectToAction("ClassMaster");
            }
            return View(obj);

        }

        public ActionResult AcademicSessionMaster()
        {
            return View();
        }
        // [HttpPost]
        // public ActionResult AcademicSessionMaster(AcademicSession obj)
        // {
        //     if (ModelState.IsValid)
        //     {
        //         try
        //         {
        //             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
        //             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
        //             string userid = claim.Value;
        //             //int SchoolID = SchoolCode.getSchoolId(userid);
        //             obj.UserId = userid;
        //             int result = -1;
        //             string Mode = "";
        //             string Message = "";
        //             if (obj.SessionId == 0)
        //             {
        //                 Mode = "insert";
        //             }
        //             else
        //             {
        //                 Mode = "update";
        //             }
        //             sd.AcademicSessionMaster(obj, out result, out Message, Mode);
        //             result = result;
        //             Message = Message;
        //             //int result = -1;
        //             //string Message = "";
        //             //sd.AcademicSessionMaster(obj, out result, out Message);
        //             //result = result;
        //             //Message = Message;
        //             if (result > 0)
        //             {
        //                 TempData["Successmsg"] = Message;

        //             }
        //             else
        //             {
        //                 TempData["Errormsg"] = Message;
        //             }
        //         }
        //         catch (Exception ex)
        //         {

        //         }
        //         return RedirectToAction("AcademicSessionMaster");
        //     }
        //     return View(obj);

        // }
        // public ActionResult admissionCategory()
        // {
        //     return View();
        // }


        [HttpPost]
public ActionResult AcademicSessionMaster(AcademicSession obj)
{
    if (ModelState.IsValid)
    {
        try
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);   // uncomment + use kiya
            obj.UserId = userid;
            int result = -1;
            string Mode = "";
            string Message = "";
            if (obj.SessionId == 0)
            {
                Mode = "insert";
            }
            else
            {
                Mode = "update";
            }
            sd.AcademicSessionMaster(obj, SchoolID, out result, out Message, Mode);   // SchoolID pass kiya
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
        return RedirectToAction("AcademicSessionMaster");
    }
    return View(obj);
}

        public ActionResult BoardMaster()
        {
            return View();
        }
        [HttpPost]
        public ActionResult BoardMaster(Board obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                    string userid = claim.Value;
                    obj.UserId = userid;
                    int result = -1;
                    string Mode = "";
                    string Message = "";
                    if (obj.BoardId == 0)
                    {
                        Mode = "insert";
                    }
                    else
                    {
                        Mode = "update";
                    }
                    sd.BoardMaster(obj, out result, out Message, Mode);
                    result = result;
                    Message = Message;
                    //int result = -1;
                    //string Message = "";
                    //sd.BoardMaster(obj, out result, out Message);
                    //result = result;
                    //Message = Message;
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
                return RedirectToAction("BoardMaster");
            }
            return View(obj);
        }

        [HttpPost]
        public string UploadLogoFile(IFormFile MyUploader)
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
                        Directory.CreateDirectory(Filepath);
                    }
                    using (FileStream stream = new FileStream(Path.Combine(Filepath, filename), FileMode.Create))
                    {
                        MyUploader.CopyTo(stream);
                        uploadedFiles.Add(filename);
                    }
                }
                using (client = new AmazonS3Client("DUMMY_ACCESS_KEY",
    "DUMMY_SECRET_KEY", Amazon.RegionEndpoint.APSouth1))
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
                //Console.WriteLine(e.Message);
            }

            return urlString;
        }

        public JsonResult getClassData(int id)
        {
            DataTable dt = new DataTable();
            dt = sd.getClassData(id, "getClassData");
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult getStreamData(int id)
        {
            DataTable dt = new DataTable();
            dt = sd.getStreamData(id, "getStreamData");
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult getSessionData(int id)
        {
            DataTable dt = new DataTable();
            dt = sd.getSessionData(id, "getsessionData");
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult getRoleData(string id)
        {
            DataTable dt = new DataTable();
            dt = sd.getRoleData(id, "getRoleData");
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult getPermissionData(int id)
        {
            DataTable dt = new DataTable();
            dt = sd.getPermissionData(id, "getPermissionData");
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult getBoardData(int id)
        {
            DataTable dt = new DataTable();
            dt = sd.getBoardData(id, "getboardData");
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult getSectionData(int id)
        {
            DataTable dt = new DataTable();
            dt = sd.getSectionData(id, "getSectionData");
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult GetAdmCatRegList(int admCatAllocationId)
        {
            DataTable dt = new DataTable();
            dt = sd.getSectionData(admCatAllocationId, "GetAdmCatRegData");
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult GetSectionAllocList(int seatAllocationId)
        {
            DataTable dt = new DataTable();
            dt = sd.getSectionData(seatAllocationId, "GetSectionAllocData");
            return Json(JsonConvert.SerializeObject(dt));
        }

        //public JsonResult SaveSectionAllocation()
        //{
        //    if (model.ID == 0)
        //    {
        //        db.SectionAllocation.Add(model);
        //    }
        //    else
        //    {
        //        var obj = db.SectionAllocation.Find(model.ID);
        //        obj.SectionID = model.SectionID;
        //        obj.SectionCapacity = model.SectionCapacity;
        //    }

        //    db.SaveChanges();

        //    return Json(new { message = "Saved Successfully" });
        //}


        [HttpPost]
        public IActionResult SaveSectionAllocation(SectionAllocation model)
        {
            int result = -1;
            string message = "";
            string mode = "";
            try
            {
                if (model.SectionAllocationId <= 0)
                {
                    mode = "sectionSeatAllocation";
                }
                else
                {
                    mode = "UpdatesectionSeatAllocation";
                }
                result = sd.SaveSectionAllocation(model.SectionAllocationId,model.SeatAllocationID,model.SectionID,model.SectionCapacity,mode,out message);

                           }
            catch (Exception ex)
            {
                message = "Something went wrong. Please try again.";
                result = -1;
            }
            return Json(new { result = result, message = message });
        }


        [HttpPost]
        public IActionResult SaveAdmCatRegfeeAlloocation(SectionAllocation model)
        {
            int result = -1;
            string message = "";
            string mode = "";
            try
            {
               
                mode = "UpdateAdmCatRegfeeAllocation";
                result = sd.SaveAdmCatRegfeeAlloocation(model.SeatAllocationID, model.AdmCategoryID, model.RegistrationFees, mode, out message);

            }
            catch (Exception ex)
            {
                message = "Something went wrong. Please try again.";
                result = -1;
            }
            return Json(new { result = result, message = message });
        }

        public JsonResult DeleteSectionAllocation(int id)
        {
            int result = sd.deleteSectionCapacityAllocation(id, "deleteSectionCapacityAllocation");

            return Json(new { message = "Deleted Successfully" });
        }

        public int deleteClassData(int id)
        {

            int result = -1;
            string Message = "";
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim != null ? claim.Value : "";
                int schoolId = SchoolCode.getSchoolId(userid);

                // Read the class name before deleting so the audit trail is readable.
                string className = "Class #" + id;
                try
                {
                    DataTable classData = sd.getClassData(id, "getClassData");
                    if (classData != null && classData.Rows.Count > 0)
                    {
                        string sectionName = classData.Rows[0]["SectionName"]?.ToString() ?? "";
                        className = classData.Rows[0]["ClassName"]?.ToString() ?? className;
                        if (!string.IsNullOrWhiteSpace(sectionName))
                            className += " (Section " + sectionName + ")";
                    }
                }
                catch { }

                sd.deleteClassData(id, out result, out Message);

                if (result > 0)
                {
                    ActivityLogDAL.Write(HttpContext, schoolId, "School Setup", "Delete",
                        "Class", id.ToString(), $"Class '{className}' was deleted.");
                }
            }
            catch (Exception ex)
            {

            }
            return result;

        }

        public int deleteboardData(int id)
        {

            int result = -1;
            string Message = "";
            try
            {
                sd.deleteboardData(id, out result, out Message);
            }
            catch (Exception ex)
            {

            }
            return result;

        }

        public int deleteStreameData(int id)
        {

            int result = -1;
            string Message = "";
            try
            {

                sd.deleteStreameData(id, out result, out Message);
            }
            catch (Exception ex)
            {

            }
            return result;

        }
        public int deleteSessionData(int id)
        {
            int result = -1;
            string Message = "";
            try
            {
                sd.deleteSessionData(id, out result, out Message);
            }
            catch(Exception ex)
            {

            }
            return result;

        }
        public int deleteRoleData(string id)
        {
            int result = -1;
            string Message = "";
            try
            {
                sd.deleteRoleData(id, out result, out Message);
            }
            catch (Exception ex)
            {

            }
            return result;

        }

        public int deletePermissionData(int id)
        {
            int result = -1;
            string Message = "";
            try
            {
                sd.deletePermissionData(id, out result, out Message);
            }
            catch (Exception ex)
            {

            }
            return result;

        }

        public int deleteSectionData(int id)
        {

            int result = -1;
            string Message = "";
            try
            {

                sd.deleteSectionData(id, out result, out Message);
            }
            catch (Exception ex)
            {

            }
            return result;

        }

        public ActionResult wingSetUp(int Id = 0,int schoolId=0)
        {
            wingSetup obj = new wingSetup();
           
            obj = sd.getWinSetupdetails(Id);
            if (schoolId != 0)
            {
                obj.schoolId = schoolId;
            }
            DataTable dtSession = sd.GetAllSessions();
            ViewBag.SessionList = dtSession.AsEnumerable()
                                            .Select(r => new SelectListItem
                                            {
                                                Value = r["SessionId"].ToString(),  Text = r["SessionName"].ToString(),  Selected = (obj.Session.ToString() == r["SessionId"].ToString())
                                            }).ToList();
            ViewBag.Wingsetup = obj;
            return View(obj);
        }
        [HttpPost]
        public ActionResult wingSetUp(wingSetup obj)
        {
            try
            {
                int result = -1;
                string Mode = "";
                string Message = "";
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                sd.SavewingSetUp(obj, userid, out result, out Message);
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
            return RedirectToAction("schoolsetupExtra", new { id = obj.schoolId });
        }
     
        [HttpPost]
        public ActionResult SeatAllocation(wing obj)
        {
            try
            {
                int result = -1;
                string Mode = "";
                string Message = "";
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                Mode = obj.seatallocationId == 0 ? "saveWingSetup" : "UpdateWingSetup";
                sd.SeatAllocation(obj, userid, out result, out Message, Mode);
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
            return RedirectToAction("schoolsetupExtra", new { id = obj.schoolId });
        }

        public JsonResult loadSeatAllocation(int schoolid)
        {
            DataTable dt = new DataTable();
            dt = sd.loadSeatAllocation(schoolid);
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult getSeatAllocation(int seatAllocationID)
        {
            DataTable dt = new DataTable();
            dt = sd.getSeatAllocation(seatAllocationID);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public int deleteSeatAllocation(int seatAllocationID)
        {
            int result = 0;
            result = sd.deleteSeatAllocation(seatAllocationID);
            return result;
        }
        
        public ActionResult userSetUp(int id = 0)
        {
            ViewBag.SchoolId = id;
            List<UserSetup> obj = new List<UserSetup>();
            obj = sd.getAllUsers();
            return View(obj);
        }
       
        public int saveUserSetup(int SchoolId, string Userids)
        {
            int result = -1;
            try
            {
                result = sd.saveUserSetup(SchoolId, Userids);
            }
            catch (Exception ex)
            {

            }
            return result;
        }
        public string getallUserID(int SchoolId)
        {
            string result = "";
            try
            {
                result = sd.getallUserID(SchoolId);
            }
            catch (Exception ex)
            {

            }
            return result;
        }
        public string getgetAllRemainUsers()
        {
            string result = "";
            try
            {
                result = sd.getgetAllRemainUsers();
            }
            catch (Exception ex)
            {

            }
            return result;
        }

        public ActionResult SchoolUser()
        {
            // Only Admin / Super Admin may change an account's registered email.
            ViewBag.CanChangeEmail = CanManageRegisteredEmail;
            return View();
        }

        /// <summary>
        /// Admin / SuperAdmin: change the registered (login) email of any account
        /// from the School User list. The account keeps its password and roles.
        /// </summary>
        [HttpPost]
        public JsonResult ChangeUserEmail(string userId, string newEmail)
        {
            if (!CanManageRegisteredEmail)
                return Json(new { success = false, message = "Only an Administrator or Super Admin can change a registered email id." });

            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(newEmail))
                return Json(new { success = false, message = "Please select an account and enter the new email id." });

            string entryBy = User.FindFirst(ClaimsIdentity.DefaultNameClaimType)?.Value
                             ?? User.FindFirst(ClaimTypes.Email)?.Value ?? "";
            if (string.IsNullOrWhiteSpace(entryBy))
                entryBy = User.Identity?.Name ?? "";

            int result;
            string message;
            sd.UpdateUserEmail(userId.Trim(), newEmail.Trim(), entryBy, out result, out message);

            if (result > 0)
            {
                ActivityLogDAL.Write(HttpContext, SchoolCode.getSchoolId(entryBy), "User Setup", "Update Email",
                    "User", userId, $"Registered email id changed to {newEmail.Trim()}.");
            }

            return Json(new { success = result > 0, message });
        }

        /// <summary>
        /// Admin / Super Admin: soft delete a login account from the School User
        /// list. The account is deactivated, its history is kept, and only a
        /// Super Admin can delete another Super Admin (nobody can delete himself).
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> DeleteUser(string userId)
        {
            if (!CanManageRegisteredEmail)
                return Json(new { success = false, message = "Only an Administrator or Super Admin can delete a user." });

            if (string.IsNullOrWhiteSpace(userId))
                return Json(new { success = false, message = "Please select the user to delete." });

            string currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
            if (!string.IsNullOrEmpty(currentUserId) &&
                string.Equals(userId.Trim(), currentUserId, StringComparison.OrdinalIgnoreCase))
                return Json(new { success = false, message = "You cannot delete your own account." });

            var target = await _userManager.FindByIdAsync(userId.Trim());
            if (target == null)
                return Json(new { success = false, message = "User not found." });

            bool targetIsSuperAdmin = await _userManager.IsInRoleAsync(target, "Super Admin")
                                      || await _userManager.IsInRoleAsync(target, "SuperAdmin");
            if (targetIsSuperAdmin && !IsSuperAdmin)
                return Json(new { success = false, message = "Only a Super Admin can delete a Super Admin account." });

            string entryBy = User.FindFirst(ClaimsIdentity.DefaultNameClaimType)?.Value
                             ?? User.FindFirst(ClaimTypes.Email)?.Value ?? "";
            if (string.IsNullOrWhiteSpace(entryBy))
                entryBy = User.Identity?.Name ?? "";

            int result;
            string message;
            sd.DeleteUser(userId.Trim(), entryBy, out result, out message);

            if (result > 0)
            {
                ActivityLogDAL.Write(HttpContext, SchoolCode.getSchoolId(entryBy), "User Setup", "Delete User",
                    "User", userId, $"User account {target.Email} was soft deleted (login disabled).");
            }

            return Json(new { success = result > 0, message });
        }
        // [HttpPost]
        // public async Task<ActionResult> SchoolUserAsync(SchoolUser schoolUser)
        // {
        //     if (ModelState.IsValid)
        //     {
        //         try
        //         {
        //             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
        //             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
        //             string userid = claim.Value;
        //             int schoolid = SchoolCode.getSchoolId(userid);

        //             var user = new IdentityUser { UserName = schoolUser.Email, Email = schoolUser.Email };
                   

        //             UserDetailsDAL obj = new UserDetailsDAL();
        //             var result = await _userManager.CreateAsync(user, schoolUser.Password);
        //             if (result.Succeeded)
        //             {
        //                 int res = obj.userDetails(schoolUser, userid, schoolid);
        //                 TempData["Successmsg"] =  "User created a new account with password.";
        //             }
        //             foreach (var error in result.Errors)
        //             {
        //                 TempData["Errormsg"] = error.Description;
        //             }
        //         }
        //         catch (Exception ex)
        //         {

        //         }
        //         return RedirectToAction("SchoolUser");
        //     }
        //     return View(schoolUser);

        // }



        [HttpPost]
public async Task<ActionResult> SchoolUserAsync(SchoolUser schoolUser)
{
    if (ModelState.IsValid)
    {
        try
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int schoolid = SchoolCode.getSchoolId(userid);

            var user = new IdentityUser { UserName = schoolUser.Email, Email = schoolUser.Email };

            UserDetailsDAL obj = new UserDetailsDAL();
            var result = await _userManager.CreateAsync(user, schoolUser.Password);
            if (result.Succeeded)
            {
                int res = obj.userDetails(schoolUser, userid, schoolid);

                // ---- NEW: current admin ki roles copy karo naye user ko ----
                var currentAdminUser = await _userManager.FindByEmailAsync(userid);
                if (currentAdminUser != null)
                {
                    var adminRoles = sd.GetUserRoles(currentAdminUser.Id, "GetUserRoles");
                    if (adminRoles != null && adminRoles.Count > 0)
                    {
                        string roleIdsCsv = string.Join(",", adminRoles.Select(r => r.RoleID));

                        int roleResult = -1;
                        string roleMessage = "";
                        sd.SaveUserRoleMaster(user.Id, roleIdsCsv, userid, out roleResult, out roleMessage);
                    }
                }
                // ---------------------------------------------------------

                TempData["Successmsg"] = "User created a new account with password.";
            }
            foreach (var error in result.Errors)
            {
                TempData["Errormsg"] = error.Description;
            }
        }
        catch (Exception ex)
        {

        }
        return RedirectToAction("SchoolUser");
    }
    return View(schoolUser);
}
        public ActionResult RoleMaster()
        {
            return View();
        }
        [HttpPost]
        public ActionResult RoleMaster(RoleMaster obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                    string userid = claim.Value;
                    obj.UserId = userid;
                    int result = -1;
                    string Mode = "";
                    string Message = "";
                    if (string.IsNullOrEmpty(obj.RoleID))
                    {
                        Mode = "Insert";
                    }
                    else
                    {
                        Mode = "Update";
                    }
                    sd.RoleMaster(obj, out result, out Message, Mode);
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
                return RedirectToAction("RoleMaster");
            }
            return View(obj);

        }


        public ActionResult PermissionMaster()
        {
            return View();
        }
        [HttpPost]
        public ActionResult PermissionMaster(PermissionMaster obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                    string userid = claim.Value;
                    obj.UserId = userid;
                    int result = -1;
                    string Mode = "";
                    string Message = "";
                    if (obj.PermissionID == 0)
                    {
                        Mode = "Insert";
                    }
                    else
                    {
                        Mode = "Update";
                    }
                    sd.PermissionMaster(obj, out result, out Message, Mode);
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
                return RedirectToAction("PermissionMaster");
            }
            return View(obj);

        }
        public ActionResult RolePermissionMaster()
        {
            return View();
        }

        // Save the checked MENU / SUB-MENU ids for a ROLE.
        [HttpPost]
        public ActionResult RolePermissionMaster(string roleId, string permissionIds)
        {
            try
            {
                int result = -1;
                string Message = "";
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim != null ? claim.Value : "";
                sd.SaveRolePermissions(roleId, permissionIds ?? "", userid, out result, out Message);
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
                TempData["Errormsg"] = "Something went wrong.";
            }
            return RedirectToAction("RolePermissionMaster");
        }

        // Save the checked MENU / SUB-MENU ids for one specific USER.
        // These override the role permissions for that account only, which is
        // what lets two teachers share a role yet see different menus.
        [HttpPost]
        public ActionResult SaveUserPermissionMaster(string userId, string permissionIds)
        {
            try
            {
                int result = -1;
                string Message = "";
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim != null ? claim.Value : "";

                if (string.IsNullOrWhiteSpace(userId))
                {
                    TempData["Errormsg"] = "Please select a user.";
                    return RedirectToAction("RolePermissionMaster");
                }

                if (string.IsNullOrWhiteSpace(permissionIds))
                    sd.ClearUserPermissions(userId, userid, out result, out Message);
                else
                    sd.SaveUserPermissions(userId, permissionIds, userid, out result, out Message);

                if (result > 0)
                    TempData["Successmsg"] = Message;
                else
                    TempData["Errormsg"] = Message;
            }
            catch (Exception ex)
            {
                TempData["Errormsg"] = "Something went wrong.";
            }
            return RedirectToAction("RolePermissionMaster");
        }

        public JsonResult loadUserPermissionMaster()
        {
            DataTable dt = sd.loadUserPermissionMaster();
            return Json(JsonConvert.SerializeObject(dt));
        }

        // Menu tree (SidebarMenu rows) used to render the checkboxes.
        public JsonResult GetMenuPermissionTree()
        {
            List<MenuPermissionItem> list = sd.GetMenuPermissions();
            return Json(list);
        }

        public JsonResult GetRolePermission(string roleId)
        {
            List<int> ids = sd.GetRolePermissionIds(roleId);
            return Json(ids);
        }

        public JsonResult GetUserPermission(string userId)
        {
            List<int> ids = sd.GetUserPermissionIds(userId);
            return Json(ids);
        }

        public JsonResult AllLoginUsers()
        {
            List<LoginUser> list = sd.GetLoginUsers();
            return Json(list);
        }

        public ActionResult EnquiryGridMaster()
        {
            return View();
        }
        [HttpPost]
        public ActionResult EnquiryGridMaster(string roleId, int typeID, string enquiryColumnIds)
        {
            try
            {
                int result = -1;
                string Message = "";
                SetUpDAL setUpDAL = new SetUpDAL();
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                sd.SaveEnquiryColumnWithRole(roleId, typeID, enquiryColumnIds, userid, out result, out Message);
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
                TempData["Errormsg"] = "Something went wrong.";
            }
            return RedirectToAction("EnquiryGridMaster");


        }

        public ActionResult UserRoleMaster()
        {
            // Only Admin / Super Admin may change a user's registered (login) email.
            ViewBag.CanChangeEmail = CanManageRegisteredEmail;
            return View();
        }
        [HttpPost]
        public ActionResult UserRoleMaster(string userID, string roleID, string emailID)
        {
            try
            {
                int result = -1;
                string Message = "";
                SetUpDAL setUpDAL = new SetUpDAL();
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string EntryBy = claim.Value;

                // Admin: change the user's registered (login) email id (optional field).
                // Any account can be renamed - other admins included - but only an
                // Admin / SuperAdmin may do it.
                if (!string.IsNullOrWhiteSpace(emailID))
                {
                    if (!CanManageRegisteredEmail)
                    {
                        TempData["Errormsg"] = "Only an Administrator can change a registered email id.";
                        return RedirectToAction("UserRoleMaster");
                    }

                    int emailResult = -1;
                    string emailMessage = "";
                    setUpDAL.UpdateUserEmail(userID, emailID.Trim(), EntryBy, out emailResult, out emailMessage);
                    if (emailResult > 0)
                    {
                        TempData["Successmsg"] = emailMessage;
                        ActivityLogDAL.Write(HttpContext, SchoolCode.getSchoolId(EntryBy), "User Setup", "Update Email",
                            "User", userID, $"Registered email id changed to {emailID.Trim()}.");
                    }
                    else
                    {
                        TempData["Errormsg"] = emailMessage;
                        return RedirectToAction("UserRoleMaster");
                    }
                }

                // Saving the email must never wipe the existing roles.
                if (!string.IsNullOrWhiteSpace(roleID))
                {
                    sd.SaveUserRoleMaster(userID, roleID, EntryBy, out result, out Message);
                    if (result > 0)
                    {
                        TempData["Successmsg"] = Message;

                    }
                    else
                    {
                        TempData["Errormsg"] = Message;
                    }
                }
                else if (string.IsNullOrWhiteSpace(emailID))
                {
                    TempData["Errormsg"] = "Please select at least one role or enter a new email id.";
                }
            }
            catch (Exception ex)
            {
                TempData["Errormsg"] = "Something went wrong.";
            }
            return RedirectToAction("UserRoleMaster");
        }

        
        [HttpPost]
        public JsonResult SaveUserRoles(SaveUserRolesRequest request)
        {
            try
            {
                int result = -1;
                string message = "";
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim != null ? claim.Value : "";
                sd.SaveUserRoleMaster(userid, string.Join(",", request.RoleIDs), userid, out result, out message);
                return Json(new { result = result > 0, message });
            }
            catch (Exception ex)
            {
                return Json(new { result = -1, message = "Something went wrong." });
            }
        }

        [HttpGet]
        public JsonResult GetUsers()
        {
            List<UserSetup> list = new List<UserSetup>();
            try
            {
                list = sd.GetUsers("GetUsers");
            }

            catch (Exception ex)
            {

            }
            return Json(list);

        }
        [HttpGet]
        public JsonResult GetUserRoles(string userId)
        {
            List<RoleMaster> list = new List<RoleMaster>();
            try
            {
                list = sd.GetUserRoles(userId, "GetUserRoles");
            }
            catch (Exception ex)
            {

            }
            return Json(list);

        }

        [HttpGet]
        public JsonResult GetRoleEnqColumn(string roleID,string typeID)
        {
            List<ColumnGridMaster> list = new List<ColumnGridMaster>();
            try
            {
                list = sd.GetRoleEnqColumn(roleID,  typeID, "GetRoleEnqColumn");
            }
            catch (Exception ex)
            {

            }
            return Json(list);

        }

        public ActionResult SideBarPermission()
        {
            return View();
        }

        public JsonResult GetMainMenus()
        {
            List<MainMenuModel> list = new List<MainMenuModel>();
            try
            {
                list = sd.GetMainMenus("GetMainMenus");
            }

            catch (Exception ex)
            {

            }
            return Json(list);

        }

        public JsonResult GetSubMainMenu(string controller)
        {
            List<SubMainMenuModel> list = new List<SubMainMenuModel>();
            try
            {
                list = sd.GetSubMainMenu(controller, "GetSubMainMenu");
            }

            catch (Exception ex)
            {

            }
            return Json(list);

        }

        [HttpPost]
        public ActionResult SideBarPermission(SidebarPermissionModel obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                    string userid = claim.Value;
                    obj.UserId = userid;
                    int result = -1;
                    string Mode = "";
                    string Message = "";
                    
                    sd.SideBarPermission(obj, out result, out Message, "UpdateSideBarPermission");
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
                return RedirectToAction("SideBarPermission");
            }
            return View(obj);
        }
    }
}

        public class SaveUserRolesRequest
        {
            public string UserID { get; set; }
            public List<string> RoleIDs { get; set; }
        }
