using ERPSolutions.DAL;
using ERPSolutions.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;

namespace ERPSolutions.Controllers
{
    public class FeeReportsController : Controller
    {
        private readonly IConfiguration _configuration;
        HelperDAL hp = new HelperDAL();
        FeesDal td = new FeesDal();
        public IActionResult HeadWiseCollectionReport()
        {
            var dal = new FeesDal();
            var model = new StudentFeeERPViewModel
            {
                ClassList = GetClassList()?.ToList() ?? new List<ClassFeeMappingVM>(),
                SecList = GetSecList()?.ToList() ?? new List<SectionMaster>(),
                Sessions = GetSessionList()?.ToList() ?? new List<SessionMaster>()

            };

            return View(model);
        }
        private int GetCurrentSchoolId()
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity?.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim?.Value ?? "";
            return hp.getSchoolId(userid);
        }

        private IEnumerable<SessionMaster> GetSessionList()
        {
            var list = new List<SessionMaster>();
            // Academic sessions are SHARED master data (same for every school)
            DataTable dt = td.GetDropdownlist("Session", null, 0);
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new SessionMaster
                    {
                        SessionID = Convert.ToInt32(r["SessionID"]),
                        SessionName = r["SessionName"].ToString()
                    });
                }
            }
            return list;
        }
        private IEnumerable<ClassFeeMappingVM> GetClassList()
        {
            var list = new List<ClassFeeMappingVM>();
            // Classes are SHARED master data (same for every school)
            DataTable dt = td.GetDropdownlist("Class", null, 0);
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new ClassFeeMappingVM
                    {
                        ClassId = Convert.ToInt32(r["classId"]),
                        ClassName = r["ClassName"].ToString()
                    });
                }
            }
            return list;
        }
        private IEnumerable<SectionMaster> GetSecList()
        {
            var list = new List<SectionMaster>();
            DataTable dt = td.GetDropdownlist("Section");
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new SectionMaster
                    {
                        SectionID = Convert.ToInt32(r["SectionID"]),
                        SectionName = r["SectionName"].ToString()
                    });
                }
            }
            return list;
        }

        public JsonResult GetHeadWiseCollectionReport(string SesisonId = "",string ClassId = "",string SectionId = "",string FromDate = "",string ToDate = "")
        {
            FeeReport Fee=  new FeeReport();
            FeeReportsDAL FDAL = new FeeReportsDAL();
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity?.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim?.Value ?? "";
            Fee.SchoolId = hp.getSchoolId(userid);
            Fee.SessionId = SesisonId;
            Fee.SectionId = SectionId;
            Fee.ClassId = ClassId;
            Fee.FromDate = FromDate;    
            Fee.Todate = ToDate;
            DataSet ds = FDAL.GetHeadWiseCollectionReport(Fee);

            var data = JsonConvert.SerializeObject(ds);
            return new JsonResult(data);

        }
    }
}
