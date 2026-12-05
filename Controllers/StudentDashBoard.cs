using ERPSolutions.DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using static ERPSolutions.DAL.HelperDAL;

namespace ERPSolutions.Controllers
{
    public class StudentDashBoard : Controller
    {
        HelperDAL SchoolCode = new HelperDAL();
        StudentDashBoardDAL studentDashBoardDAL = new StudentDashBoardDAL();
        public IActionResult Index()
        {
            string SchoolName = "Student DashBoard";
            string SchoolLogo = "https://www.logodesign.net/logo/torch-inside-the-book-268ld.png";
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;

                int SchoolID = SchoolCode.getSchoolId(userid);
                //int studentID = SchoolCode.getStudentId(userid);
                DataTable SchoolDT = new DataTable();
                SchoolDT = studentDashBoardDAL.loadHomeWorkData(SchoolID, "GetSchoolData", 0);
                if (SchoolDT.Rows.Count > 0)
                {
                    SchoolName = SchoolDT.Rows[0]["SchoolName"].ToString();
                    SchoolLogo = SchoolDT.Rows[0]["schoolLogo"].ToString();
                }
                

            }
            catch(Exception Ex)
            {

            }
            ViewBag.SchoolName = SchoolName;
            ViewBag.LogoPath = SchoolLogo;
            return View();
        }

        [HttpGet]
        public async Task<JsonResult> LoadHomework()
        {
            DataTable dt = new DataTable();
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;

                int SchoolID = SchoolCode.getSchoolId(userid);
                int studentID = SchoolCode.getStudentId(userid);
                dt = await Task.Run(() => studentDashBoardDAL.loadHomeWorkData(SchoolID, "loadHomeWorkStudent", studentID));

                var homeworkList = dt.AsEnumerable().Select(row => new
                {
                    ID = row.Field<int>("ID"),
                    Title = row.Field<string>("Title"),
                    ActiveTo = row.Field<DateTime>("active_to").ToString("dd MMM yyyy"),
                    IsSubmitted = row.Field<bool>("IsSubmitted"),
                    is_submission_required = row.Field<bool>("is_submission_required"),
                    readlog = row.Field<bool>("logRead")
                }).ToList();

                return Json(new { data = homeworkList });
            }
            catch(Exception ex)
            {
                return Json(new { data = new List<object>() });
            }

        }

        [HttpGet]
        public async Task<JsonResult> LoadHomeworkDetails(int homeworkID)
        {
            DataTable dt = new DataTable();
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;

                int SchoolID = SchoolCode.getSchoolId(userid);
                int studentID = SchoolCode.getStudentId(userid);

                dt = await Task.Run(() => studentDashBoardDAL.loadHomeWorkData(SchoolID, "LoadHomeworkDetails", studentID, homeworkID));
                var homeworkList = dt.AsEnumerable().Select(row => new
                {
                    ID = row.Field<int>("ID"),
                    Title = row.Field<string>("Title"),
                    description = row.Field<string>("description"),
                    FileLink = row.Field<string>("FileLink"),
                    ActiveTo = row.Field<DateTime>("active_to").ToString("dd MMM yyyy"),
                    IsSubmitted = row.Field<bool>("IsSubmitted"),
                    is_submission_required = row.Field<bool>("is_submission_required")

                }).ToList();

                return Json(new { data = homeworkList });
            }
            catch (Exception ex)
            {
                return Json(new { data = new List<object>() });
            }

        }

        [HttpPost]
        public async Task<JsonResult> SubmitHomework(int homeworkID, string description, List<IFormFile> files)
        {
            try
            {
                int result = 0;
                string message = "";
                if (homeworkID <= 0)
                    return Json(new { success = false, message = "Invalid Homework ID" });

                if (string.IsNullOrEmpty(description) && (files == null || files.Count == 0))
                    return Json(new { success = false, message = "Please provide description or files" });

                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;

                int SchoolID = SchoolCode.getSchoolId(userid);
                int studentID = SchoolCode.getStudentId(userid);
                string rootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                string folderPath = Path.Combine("HomeworkFiles", studentID.ToString());
                string basePath = Path.Combine(rootPath, folderPath);

                if (!Directory.Exists(basePath))
                    Directory.CreateDirectory(basePath);

                List<string> savedFiles = new List<string>();

                if (files != null && files.Count > 0)
                {
                    foreach (var file in files)
                    {
                        if (file.Length > 0)
                        {
                            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                            string filePath = Path.Combine(basePath, fileName);
                            string folderFilePath = Path.Combine(folderPath, fileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            savedFiles.Add(folderFilePath); 
                        }
                    }
                }
                await Task.Run(() => studentDashBoardDAL.SubmitHomework( homeworkID,description, studentID, string.Join(";", savedFiles), "SubmitHomeWork", out message, out result  )  );

                if (result == 1)
                    return Json(new { success = true, message = message });
                else
                    return Json(new { success = false, message = message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while submitting homework:"});
            }
         
        }


        [HttpGet]
        public async Task<JsonResult> LoadNoticeData()
        {
            DataTable dt = new DataTable();
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;

                int SchoolID = SchoolCode.getSchoolId(userid);
                int studentID = SchoolCode.getStudentId(userid);

                dt = await Task.Run(() => studentDashBoardDAL.loadHomeWorkData(SchoolID, "LoadNoticeData", studentID));

                var NoticeList = dt.AsEnumerable().Select(row => new
                {
                    ID = row.Field<int>("ID"),
                    Title = row.Field<string>("Title"),
                    ActiveTo = row.Field<DateTime>("ToDate").ToString("dd MMM yyyy"),
                    readlog = row.Field<bool>("logRead")
                }).ToList();

                return Json(new { data = NoticeList });
            }
            catch (Exception ex)
            {
                return Json(new { data = new List<object>() });
            }

        }
        [HttpGet]
        public async Task<JsonResult> LoadNoticeDetails(int noticeID)
        {
            DataTable dt = new DataTable();
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;

                int SchoolID = SchoolCode.getSchoolId(userid);
                int studentID = SchoolCode.getStudentId(userid);

                dt = await Task.Run(() => studentDashBoardDAL.loadHomeWorkData(SchoolID, "LoadNoticeDetails", studentID, noticeID));


                var NoticeList = dt.AsEnumerable().Select(row => new
                {
                    ID = row.Field<int>("ID"),
                    Title = row.Field<string>("Title"),
                    description = row.Field<string>("description"),
                    FileLink = row.Field<string>("FileLink"),
                    ActiveTo = row.Field<DateTime>("ToDate").ToString("dd MMM yyyy")
                }).ToList();

                return Json(new { data = NoticeList });
            }
            catch (Exception ex)
            {
                return Json(new { data = new List<object>() });
            }

        }

        [HttpGet]
        public async Task<JsonResult> LoadExams()
        {
            DataTable dt = new DataTable();
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;

                int SchoolID = SchoolCode.getSchoolId(userid);
                int studentID = SchoolCode.getStudentId(userid);

                dt = await Task.Run(() => studentDashBoardDAL.loadHomeWorkData(SchoolID, "LoadExams", studentID));

                var ExamsList = dt.AsEnumerable().GroupBy(row => new
                                    {
                                        ExamID = row.Field<int>("examID"),
                                        ExamName = row.Field<string>("exam_name"),
                                        ActiveFrom = row.Field<DateTime>("active_from"),
                                        ActiveTo = row.Field<DateTime>("active_to")
                                    })
                                    .Select(g => new
                                    {
                                        examID = g.Key.ExamID,
                                        examName = g.Key.ExamName,
                                        activeFrom = g.Key.ActiveFrom.ToString("yyyy-MM-dd"),
                                        activeTo = g.Key.ActiveTo.ToString("yyyy-MM-dd"),
                                        subjects = g.Select(s => new
                                        {
                                            name = s.Field<string>("subjectName") ?? "",
                                            date = s.Field<DateTime?>("subjectDate")?.ToString("yyyy-MM-dd") ?? ""
                                        }).ToList()
                                    })
                                    .ToList();

                return Json(new { data = ExamsList });
            }
            catch (Exception ex)
            {
                return Json(new { data = new List<object>() });
            }

        }
        [HttpGet]
        public async Task<JsonResult> getFeesDetails()
        {
            DataTable dt = new DataTable();
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;

                int SchoolID = SchoolCode.getSchoolId(userid);
                int studentID = SchoolCode.getStudentId(userid);

                dt = await Task.Run(() => studentDashBoardDAL.getFeesDetails(SchoolID, "LoadFeesLatest", studentID));

                var FeeList = dt.AsEnumerable().Select(row => new
                {
                    InvoiceID = row.Field<int>("InvoiceId"),
                    InstallmentDate = row.Field<DateTime>("InvoiceDate"),
                    Amount = row.Field<decimal>("TotalDue")
                }).ToList();

                return Json(new { data = FeeList });
            }
            catch (Exception ex)
            {
                return Json(new { data = new List<object>() });
            }

        }
    }
}
