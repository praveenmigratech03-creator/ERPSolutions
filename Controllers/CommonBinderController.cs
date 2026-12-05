using ERPSolutions.DAL;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Data;
using System.Security.Claims;

namespace ERPSolutions.Controllers
{
    public class CommonBinderController : Controller
    {
        private IHostingEnvironment _env;
        public CommonBinderController(IHostingEnvironment env)
        {
            _env = env;
        }







        CommanBinderDAL cb = new CommanBinderDAL();



        HelperDAL SchoolCode = new HelperDAL();
        public IActionResult Index()
        {
            return View();
        }

        public JsonResult loadSchoolWiseSession()
        {
            DataTable dt = new DataTable();
            // Academic sessions are SHARED master data — the same list is shown for every school.
            dt = cb.loadSchoolWiseSession();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult GetCurrentSession()
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            int currentId = SchoolCode.getCurrentSession(SchoolID);
            return Json(new { currentSessionId = currentId });
        }

        //public JsonResult loadSchoolSessionWiseStream(int id)
        //{
        //    DataTable dt = new DataTable();
        //    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
        //    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
        //    string userid = claim.Value;
        //    int SchoolID = SchoolCode.getSchoolId(userid);
        //    dt = cb.loadSchoolSessionWiseStream(SchoolID,id);
        //    return Json(JsonConvert.SerializeObject(dt));
        //}
        public JsonResult loadSchoolSessionWiseClass(int id)
        {
            DataTable dt = new DataTable();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            dt = cb.loadSchoolSessionWiseClass(SchoolID, id);
            return Json(JsonConvert.SerializeObject(dt));
        }


        public JsonResult loadSchoolWiseClassData()
        {
            DataTable dt = new DataTable();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            dt = cb.loadSchoolWiseClassData(SchoolID);
            return Json(JsonConvert.SerializeObject(dt));
        }

        //public JsonResult loadStreamWiseClass(int streamid, int sessionID)
        //{
        //    DataTable dt = new DataTable();
        //    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
        //    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
        //    string userid = claim.Value;
        //    int SchoolID = SchoolCode.getSchoolId(userid);
        //    dt = cb.loadStreamWiseClass(SchoolID, streamid, sessionID);
        //    return Json(JsonConvert.SerializeObject(dt));
        //}
        public JsonResult loadClassWiseStream(int classId, int sessionID)
        {
            DataTable dt = new DataTable();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            dt = cb.loadClassWiseStream(SchoolID, classId, sessionID);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadClassWiseSection(int classId, int sessionID)
        {
            DataTable dt = new DataTable();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            dt = cb.loadClassWiseSection(SchoolID, classId, sessionID);
            return Json(JsonConvert.SerializeObject(dt));
        }

        //public JsonResult loadSchoolWiseStream()
        //{
        //    DataTable dt = new DataTable();
        //    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
        //    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
        //    string userid = claim.Value;
        //    int SchoolID = SchoolCode.getSchoolId(userid);
        //    dt = cb.loadSchoolWiseStream(SchoolID);
        //    return Json(JsonConvert.SerializeObject(dt));
        //}

        public JsonResult loadClassWiseStreamData(int id)
        {
            DataTable dt = new DataTable();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            dt = cb.loadSchoolstreamWiseClass(SchoolID, id);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadAllStudent()
        {
            DataTable dt = new DataTable();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            dt = cb.loadAllStudent(SchoolID);
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult loadReasonData()
        {
            DataTable dt = new DataTable();
            dt = cb.loadReasonData();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadRoute()
        {
            DataTable dt = new DataTable();
            dt = cb.loadRoute();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadStaopData(int RouteID)
        {
            DataTable dt = new DataTable();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            dt = cb.loadStaopData(SchoolID, RouteID);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadEmployeeType()
        {
            DataTable dt = new DataTable();
            dt = cb.loadEmployeeType();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadDocuments(int ApplicableFor)
        {
            DataTable dt = new DataTable();
            dt = cb.loadDocuments(ApplicableFor);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadSubjectMaster()
        {
            DataTable dt = new DataTable();
            dt = cb.loadSubjectMaster();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadReferredByMaster()
        {
            DataTable dt = new DataTable();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            dt = cb.loadReferredByMaster(SchoolID);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadGroupMaster()
        {
            DataTable dt = new DataTable();
            dt = cb.loadGroupMaster();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult LoadStudent(int SessionId=0,int ClassId=0,int StreamId=0, List<int> SectionId = null)
        {
            DataTable dt = new DataTable();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = SchoolCode.getSchoolId(userid);
            dt = cb.LoadStudent(SchoolID, SessionId, ClassId, StreamId, SectionId);
            return Json(JsonConvert.SerializeObject(dt));
        }
    }
}
