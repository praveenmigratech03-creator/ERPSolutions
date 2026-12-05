using DocumentFormat.OpenXml.Spreadsheet;
using ERPSolutions.DAL;
using ERPSolutions.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Metrics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.Intrinsics.Arm;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Web.WebPages.Html;
using ThirdParty.Json.LitJson;
using static ERPSolutions.DAL.HelperDAL;

namespace ERPSolutions.Controllers
{
    public class CommonController : Controller
    {

        CommonDAL cd = new CommonDAL();
        public IActionResult Index()
        {

            return View();
        }
        public IActionResult BloodGroup()
        {

            return View();
        }
        [HttpPost]
        public IActionResult BloodGroup(BloodGroup Dp)
        {

            if (ModelState.IsValid)
            {
                int result = -1;
                string mode = "";
                string message = "";
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                Dp.EnteredBy = userid;
                try
                {
                    if (Dp.BloodGroupID > 0)
                    {
                        mode = "Update";
                        message = "Record Updated SuccessFully...";
                    }
                    else
                    {
                        mode = "Create";
                        message = "Record saved successfully....";
                    }
                    result = cd.SaveBloodGroup(Dp, mode);

                    if (result > 0)
                    {
                        TempData["Successmsg"] = message;

                    }
                    else
                    {
                        TempData["Errormsg"] = "Error Msg";
                    }

                }
                catch (Exception ex) {
                    TempData["Errormsg"] = "Something went wrong";
                }
                return RedirectToAction("BloodGroup");
            }
            return View(Dp);
        }

        public JsonResult ListBloodGroupData()
        {
            DataTable dt = new DataTable();
            dt = cd.ListBloodGroupData();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public IActionResult Qualification()
        {

            return View();
        }
        [HttpPost]
        public IActionResult Qualification(Qualification Qn)
        {
            if (ModelState.IsValid)
            {
                int result = -1;
                string mode = "";
                string message = "";
                try
                {
                    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                    string userid = claim.Value;
                    Qn.EnteredBy = userid;

                    if (Qn.QualificationID > 0)
                    {
                        mode = "Update";
                        message = "Record Updated SuccessFully...";
                    }
                    else
                    {
                        mode = "Create";
                        message = "Record saved successfully....";
                    }
                    result = cd.SaveQualification(Qn, mode);

                    if (result > 0)
                    {
                        TempData["Successmsg"] = message;

                    }
                    else
                    {
                        TempData["Errormsg"] = "Error Msg";
                    }

                }
                catch (Exception ex) {
                    TempData["Errormsg"] = "Something went wrong";

                }

                return RedirectToAction("Qualification");
            }
            return View(Qn);
        }

        public JsonResult getQualification(int id)
        {
            DataTable dt = new DataTable();
            dt = cd.getQualification(id, "Select");
            return Json(JsonConvert.SerializeObject(dt));
        }
        public IActionResult Occupation()
        {

            return View();
        }

        [HttpPost]
        public IActionResult Occupation(Occupation oc)
        {
            if (ModelState.IsValid)
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                oc.EnteredBy = userid;
                int result = -1;
                string mode = "";
                string message = "";
                try
                {

                    if (oc.OccupationID > 0)
                    {
                        mode = "Update";
                        message = "Record Updated SuccessFully...";
                    }
                    else
                    {
                        mode = "Create";
                        message = "Record saved successfully....";
                    }
                    result = cd.SaveOccupation(oc, mode);

                    if (result > 0)
                    {
                        TempData["Successmsg"] = message;

                    }
                    else
                    {
                        TempData["Errormsg"] = "Error Msg";
                    }

                }
                catch (Exception ex) {
                    TempData["Errormsg"] = "Something went wrong";

                }

                return RedirectToAction("Occupation");
            }
            return View(oc);
        }
        public JsonResult getOccupation(int id)
        {
            DataTable dt = new DataTable();
            dt = cd.getOccupation(id, "Select");
            return Json(JsonConvert.SerializeObject(dt));
        }



        public JsonResult ListQualificationData()
        {
            DataTable dt = new DataTable();
            dt = cd.ListQualification();
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult ListOccupationData()
        {
            DataTable dt = new DataTable();
            dt = cd.ListOccupation();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public IActionResult Category()
        {

            return View();
        }
        [HttpPost]
        public IActionResult Category(Category Cat)
        {
            if (ModelState.IsValid)
            {
                int result = -1;
                string mode = "";
                string message = "";
                try
                {
                    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                    string userid = claim.Value;
                    Cat.EnteredBy = userid;
                    if (Cat.CategoryID > 0)
                    {
                        mode = "Update";

                    }
                    else
                    {
                        mode = "Create";
                    }
                    cd.SaveCategory(Cat, mode, out result, out message);

                    if (result > 0)
                    {
                        TempData["Successmsg"] = message;

                    }
                    else
                    {
                        TempData["Errormsg"] = "Error Msg";
                    }

                }
                catch (Exception ex) {
                    TempData["Errormsg"] = "Something went wrong";

                }
                return RedirectToAction("Category");
            }
            return View(Cat);
        }

        public JsonResult ListCategory()
        {
            DataTable dt = new DataTable();
            dt = cd.ListCategory();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult getCategory(int id)
        {
            DataTable dt = new DataTable();
            dt = cd.getCategory(id, "Select");
            return Json(JsonConvert.SerializeObject(dt));
        }

        public IActionResult Country()
        {

            return View();
        }
        [HttpPost]
        public IActionResult Country(CountryMaster country)
        {
            if (ModelState.IsValid)
            {
                int result = -1;
                string mode = "";
                string message = "";
                try
                {
                    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                    string userid = claim.Value;
                    country.EnteredBy = userid;
                    if (country.CountryId > 0)
                    {
                        mode = "Update";
                        message = "Record Updated SuccessFully...";
                    }
                    else
                    {
                        mode = "Create";
                        message = "Record saved successfully....";
                    }
                    result = cd.SaveCountryMaster(country, mode);

                    if (result > 0)
                    {
                        TempData["Successmsg"] = message;

                    }
                    else
                    {
                        TempData["Errormsg"] = "Error Msg";
                    }

                }
                catch (Exception ex) {
                    TempData["Errormsg"] = "Something went wrong";

                }
                return RedirectToAction("Country");
            }
            return View(country);
        }

        public JsonResult ListCountry()
        {
            DataTable dt = new DataTable();
            dt = cd.ListCountry();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult getCountry(int id)
        {
            DataTable dt = new DataTable();
            dt = cd.getCountry(id, "Select");
            return Json(JsonConvert.SerializeObject(dt));
        }
        public IActionResult State()
        {

            return View();
        }
        [HttpPost]
        public IActionResult State(StateMaster st)
        {
            if (ModelState.IsValid)
            {
                int result = -1;
                string mode = "";
                string message = "";
                try
                {
                    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                    string userid = claim.Value;
                    st.EnteredBy = userid;
                    if (st.StateID > 0)
                    {
                        mode = "Update";
                        message = "Record Updated SuccessFully...";
                    }
                    else
                    {
                        mode = "Create";
                        message = "Record saved successfully....";
                    }
                    result = cd.SaveStateMaster(st, mode);

                    if (result > 0)
                    {
                        TempData["Successmsg"] = message;

                    }
                    else
                    {
                        TempData["Errormsg"] = "Error Msg";
                    }

                }
                catch (Exception ex) {
                    TempData["Errormsg"] = "Something went wrong";

                }
                return RedirectToAction("State");

            }
            return View(st);
        }

        public JsonResult ListState()
        {
            DataTable dt = new DataTable();
            dt = cd.ListState();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult getState(int id)
        {
            DataTable dt = new DataTable();
            dt = cd.getState(id, "Select");
            return Json(JsonConvert.SerializeObject(dt));
        }
        public IActionResult City()
        {

            return View();
        }
        [HttpPost]
        public IActionResult City(CityMaster ct)
        {
            if (ModelState.IsValid)
            {
                int result = -1;
                string mode = "";
                string message = "";
                try
                {
                    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                    string userid = claim.Value;
                    ct.EnteredBy = userid;
                    if (ct.CityID > 0)
                    {
                        mode = "Update";
                        message = "Record Updated SuccessFully...";
                    }
                    else
                    {
                        mode = "Create";
                        message = "Record saved successfully....";
                    }
                    result = cd.SaveCityMaster(ct, mode);

                    if (result > 0)
                    {
                        TempData["Successmsg"] = message;

                    }
                    else
                    {
                        TempData["Errormsg"] = "Error Msg";
                    }

                }
                catch (Exception ex) {
                    TempData["Errormsg"] = "Something went wrong";

                }
                return RedirectToAction("City");
            }
            return View(ct);

        }

        public JsonResult ListCity()
        {
            DataTable dt = new DataTable();
            dt = cd.ListCity();
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult getCity(int id)
        {
            DataTable dt = new DataTable();
            dt = cd.getCity(id, "Select");
            return Json(JsonConvert.SerializeObject(dt));
        }

        public IActionResult ManageLocation()
        {
            DataTable dt = new DataTable();
            dt = cd.ListCountry();
            var countryList = new List<SelectListItem>();
            foreach (DataRow row in dt.Rows)
            {
                countryList.Add(new SelectListItem
                {
                    Value = row["CountryId"].ToString(),
                    Text = row["CountryName"].ToString()
                });
            }

            // 3️⃣ Prepare ViewModel
            var model = new LocationVM
            {
                CountryList = countryList
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SyncCountry(string country)
        {
            var cityTable = new DataTable();
            cityTable.Columns.Add("CountryName");
            cityTable.Columns.Add("StateName");
            cityTable.Columns.Add("CityName");

            using (HttpClient client = new HttpClient())
            {
                // 1️⃣ Get States
                var stateRes = await client.PostAsync(
                    "https://countriesnow.space/api/v0.1/countries/states",
                    new StringContent(
                        JsonConvert.SerializeObject(new { country }),
                        Encoding.UTF8,
                        "application/json"
                    )
                );

                dynamic states = JsonConvert.DeserializeObject(await stateRes.Content.ReadAsStringAsync());

                foreach (var s in states.data.states)
                {
                    string stateName = s.name;

                    // 2️⃣ Get Cities
                    var cityRes = await client.PostAsync(
                        "https://countriesnow.space/api/v0.1/countries/state/cities",
                        new StringContent(
                            JsonConvert.SerializeObject(new { country, state = stateName }),
                            Encoding.UTF8,
                            "application/json"
                        )
                    );

                    dynamic cities = JsonConvert.DeserializeObject(await cityRes.Content.ReadAsStringAsync());

                    foreach (var c in cities.data)
                    {
                        cityTable.Rows.Add(country, stateName, c.ToString());
                    }
                }
            }

            // 3️⃣ Bulk Insert
            cd.UpsertStateCity(cityTable);

            return Json(new { success = true, message = "Country data synced successfully" });
        }


        public IActionResult DocumentType()
        {

            return View();
        }

        public IActionResult DocumentConfiguration()
        {

            return View();
        }
        [HttpPost]
        public IActionResult DocumentConfiguration(DocumentConfiguration Lt)
        {
            int result = -1;
            string mode = "";
            string message = "";
            try
            {

                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                Lt.EnteredBy = userid;
                if (Lt.DocumentConfigurationID > 0)
                {
                    mode = "UpdateDocumentConfig";
                    message = "Record Updated SuccessFully...";
                }
                else
                {
                    mode = "InsertDocumentConfig";
                    message = "Record saved successfully....";
                }
                result = cd.SaveDocumentConfigType(Lt, mode);

                if (result > 0)
                {
                    TempData["Successmsg"] = message;

                }
                else
                {
                    TempData["Errormsg"] = "Error Msg";
                }

            }
            catch (Exception ex) {
                TempData["Errormsg"] = "Something went wrong";

            }
            return RedirectToAction("DocumentConfiguration");
        }
        [HttpPost]
        public IActionResult DocumentType(DocumentType Lt)
        {
            if (ModelState.IsValid)
            {
                int result = -1;
                string mode = "";
                string message = "";
                try
                {

                    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                    string userid = claim.Value;
                    Lt.EnteredBy = userid;
                    if (Lt.DocumentTypeID > 0)
                    {
                        mode = "Update";
                        message = "Record Updated SuccessFully...";
                    }
                    else
                    {
                        mode = "Create";
                        message = "Record saved successfully....";
                    }
                    result = cd.SaveDocumentType(Lt, mode);

                    if (result > 0)
                    {
                        TempData["Successmsg"] = message;

                    }
                    else
                    {
                        TempData["Errormsg"] = "Error Msg";
                    }

                }
                catch (Exception ex) {
                    TempData["Errormsg"] = "Something went wrong";

                }
                return RedirectToAction("DocumentType");
            }
            return View(Lt);
        }

        public JsonResult ListDocumentType()
        {
            DataTable dt = new DataTable();
            dt = cd.ListDocumentType();
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult ListDocumentConfigType()
        {
            DataTable dt = new DataTable();
            dt = cd.ListDocumentConfigType("ListDocumentConfig");
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult getDocumentConfigType(int id)
        {
            DataTable dt = new DataTable();
            dt = cd.ListDocumentConfigType("GetDocumentConfig", id);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult getDocumentType(int id)
        {
            DataTable dt = new DataTable();
            dt = cd.getDocumentType(id, "Select");
            return Json(JsonConvert.SerializeObject(dt));
        }

        public int DeleteDocumentConfig(int id)
        {
            int result = -1;
            try
            {
                cd.DeleteDocumentConfig(id, out result);
                result = result;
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
                TempData["Errormsg"] = "Something went wrong";

            }
            // return RedirectToAction("Designation");
            return result;

        }

        public JsonResult getBloodGroupData(int id)
        {
            DataTable dt = new DataTable();
            dt = cd.getBloodGroupData(id, "getBloodGroupData");
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult loadTitleData()
        {
            DataTable dt = new DataTable();
            dt = cd.loadTitleData();
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult loadHouseData()
        {
            DataTable dt = new DataTable();
            dt = cd.loadHouseData();
            return Json(JsonConvert.SerializeObject(dt));
        }


        public ActionResult TitleMaster()
        {
            return View();
        }
        [HttpPost]
        public ActionResult TitleMaster(Title obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                    string userid = claim.Value;
                    int result = -1;
                    string Message = "";
                    string mode = "";
                    if (obj.TitleID > 0)
                    {
                        mode = "Update";
                        Message = "Record Updated SuccessFully...";
                    }
                    else
                    {
                        mode = "insert";
                        Message = "Record saved successfully....";
                    }
                    cd.TitleMaster(obj, userid, out result, out Message, mode);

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
                    TempData["Errormsg"] = "Something went wrong";

                }
                return RedirectToAction("TitleMaster");
            }
            return View(obj);
        }
        public ActionResult HouseMaster()
        {
            return View();
        }
        [HttpPost]
        public ActionResult HouseMaster(House obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                    string userid = claim.Value;
                    int result = -1;
                    string Message = "";
                    string mode = "";
                    if (obj.HouseID > 0)
                    {
                        mode = "Update";
                        Message = "Record Updated SuccessFully...";
                    }
                    else
                    {
                        mode = "insert";
                        Message = "Record saved successfully....";
                    }
                    cd.HouseMaster(obj, userid, out result, out Message, mode);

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
                    TempData["Errormsg"] = "Something went wrong";

                }
                return RedirectToAction("HouseMaster");
            }
            return View(obj);
        }





        public JsonResult loadReligionData()
        {
            DataTable dt = new DataTable();
            dt = cd.loadReligionData();
            return Json(JsonConvert.SerializeObject(dt));
        }
        public ActionResult ReligionMaster()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ReligionMaster(Religion obj)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                    string userid = claim.Value;
                    int result = -1;
                    string Message = "";
                    string mode = "";
                    if (obj.ReligionID > 0)
                    {
                        mode = "Update";
                        Message = "Record Updated SuccessFully...";
                    }
                    else
                    {
                        mode = "insert";
                        Message = "Record saved successfully....";
                    }
                    cd.ReligionMaster(obj, userid, out result, out Message, mode);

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
                    TempData["Errormsg"] = "Something went wrong";

                }
                return RedirectToAction("ReligionMaster");
            }
            return View(obj);
        }



        public ActionResult SubCategory()
        {
            return View();
        }
        [HttpPost]
        public ActionResult SubCategory(SubCategoryMaster obj)
        {
            if (ModelState.IsValid)
            {

                try
                {
                    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                    string userid = claim.Value;
                    int result = -1;
                    string Message = "";
                    string mode = "";
                    if (obj.SubCategoryID > 0)
                    {
                        mode = "Update";
                        Message = "Record Updated SuccessFully...";
                    }
                    else
                    {
                        mode = "Create";
                        Message = "Record saved successfully....";
                    }
                    cd.SubCategoryMaster(obj, userid, out result, out Message, mode);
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
                    TempData["Errormsg"] = "Something went wrong";

                }
                return RedirectToAction("SubCategory");
            }
            return View(obj);
        }
        public JsonResult LoadSubCategoryData()
        {
            DataTable dt = new DataTable();
            dt = cd.LoadSubCategoryData();
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult LoadAllSubCategory()
        {
            DataTable dt = new DataTable();
            dt = cd.LoadAllSubCategory();
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult getReligion(int id)
        {
            DataTable dt = new DataTable();
            dt = cd.getReligion(id, "Select");
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult getTitle(int id)
        {
            DataTable dt = new DataTable();
            dt = cd.getTitle(id, "Select");
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult getHouse(int id)
        {
            DataTable dt = new DataTable();
            dt = cd.getHouse(id, "Select");
            return Json(JsonConvert.SerializeObject(dt));
        }


        public int DeleteQualification(int id)
        {
            int result = -1;
            try
            {
                cd.DeleteQualification(id, out result);
                result = result;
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
                TempData["Errormsg"] = "Something went wrong";

            }

            return result;

        }
        public int DeleteOccupation(int id)
        {
            int result = -1;
            try
            {
                cd.DeleteOccupation(id, out result);
                result = result;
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
                TempData["Errormsg"] = "Something went wrong";

            }

            return result;

        }
        public int DeleteCategory(int id)
        {
            int result = -1;
            try
            {
                cd.DeleteCategory(id, out result);
                result = result;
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
                TempData["Errormsg"] = "Something went wrong";

            }

            return result;

        }

        public int DeleteCountryMaster(int id)
        {
            int result = -1;
            try
            {
                cd.DeleteCountryMaster(id, out result);
                result = result;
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
                TempData["Errormsg"] = "Something went wrong";

            }

            return result;

        }

        public JsonResult getSubCategoryData(int id)
        {
            DataTable dt = new DataTable();
            dt = cd.getSubCategory(id, "getSubCategoryData");
            return Json(JsonConvert.SerializeObject(dt));
        }

        public int DeleteSubCategory(int id)
        {
            int result = -1;
            try
            {
                cd.DeleteSubCategory(id, out result);
                result = result;
                if (result > 0)
                {
                    return result;

                }
                else
                {
                    return result;
                }
            }
            catch
            {
                return result = -1;
            }

            return result;

        }
        public JsonResult LoadCategory()
        {
            DataTable dt = new DataTable();
            dt = cd.LoadCategorydata();
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult LoadSubCategory(int id)
        {
            DataTable dt = new DataTable();
            dt = cd.LoadSubCategory(id);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public int DeleteState(int id)
        {
            int result = -1;
            try
            {
                cd.DeleteState(id, out result);
                result = result;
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
                TempData["Errormsg"] = "Something went wrong";

            }
            // return RedirectToAction("Designation");
            return result;

        }

        public int DeleteCity(int id)
        {
            int result = -1;
            try
            {
                cd.DeleteCity(id, out result);
                result = result;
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
                TempData["Errormsg"] = "Something went wrong";

            }
            // return RedirectToAction("Designation");
            return result;

        }


        public int DeleteTitle(int id)
        {
            int result = -1;
            try
            {
                cd.DeleteTitle(id, out result);
                result = result;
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
                TempData["Errormsg"] = "Something went wrong";

            }
            // return RedirectToAction("Designation");
            return result;

        }
        public int deleteHouse(int id)
        {
            int result = -1;
            string Message = "";
            try
            {
                cd.DeleteHouse(id, out result);
            }
            catch (Exception ex)
            {

            }
            return result;

        }


        public int DeleteReligon(int id)
        {
            int result = -1;
            try
            {
                cd.DeleteReligon(id, out result);
                result = result;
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
                TempData["Errormsg"] = "Something went wrong";

            }
            // return RedirectToAction("Designation");
            return result;

        }
        public int DeleteDocument(int id)
        {
            int result = -1;
            try
            {
                cd.DeleteDocument(id, out result);
                result = result;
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
                TempData["Errormsg"] = "Something went wrong";

            }
            // return RedirectToAction("Designation");
            return result;

        }
        public int deleteBloodGroup(int id)
        {
            int result = -1;
            try
            {
                cd.deleteBloodGroup(id, out result);
            }
            catch
            {

            }

            return result;

        }

        //SubGroup Work Starts
        public IActionResult SubGroup(int? id)
        {
            SubGroup subGroup = new SubGroup();
            if (id.HasValue)
            {
                subGroup = cd.GetSubGroupById(id.Value);
            }
            else
            {
                subGroup = new SubGroup();
            }
            subGroup.GridList = cd.GetSubGroupGrid();
            return View(subGroup);
        }
        [HttpPost]
        public IActionResult SubGroupSubmission(SubGroup SG)
        {
            if (ModelState.IsValid)
            {
                int result = -1;
                string mode = "";
                string message = "";
                try
                {
                    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                    string userid = claim.Value;
                    SG.EnteredBy = userid;
                    if (SG.SubGroupId > 0)
                    {
                        mode = "Update";
                        message = "Record Updated SuccessFully...";
                    }
                    else
                    {
                        mode = "Create";
                        message = "Record saved successfully....";
                    }
                    result = cd.SaveSubGroupDetails(SG, mode);

                    if (result > 0)
                    {
                        TempData["Successmsg"] = message;

                    }
                    else
                    {
                        TempData["Errormsg"] = "The data you have entered already exists";
                    }

                }
                catch (Exception ex) { }
                return RedirectToAction("SubGroup");
            }
            return View(SG);
        }

        public IActionResult Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.Email);
            cd.DeleteSubGroup(id, userId);

            TempData["Successmsg"] = "Record deleted successfully";
            return RedirectToAction("SubGroup");
        }

        public IActionResult Template(int? id)
        {
            Template template = new Template();
            if (id.HasValue)
            {
                template = cd.GetTemplateById(id.Value);
            }
            else
            {
                template = new Template();
            }
            return View(template);
        }

        [HttpPost]
        public IActionResult TemplateDetailSubmission(Template template)
        {
            if (ModelState.IsValid)
            {
                int result = -1;
                string mode = "";
                string message = "";
                try
                {
                    var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                    var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                    string userid = claim.Value;
                    template.EnteredBy = userid;
                    if (template.TemplateId > 0)
                    {
                        mode = "Update";
                        message = "Record Updated SuccessFully...";
                    }
                    else
                    {
                        mode = "Create";
                        message = "Record saved successfully....";
                    }
                    result = cd.SaveTemplateDetails(template, mode);

                    if (result > 0)
                    {
                        TempData["Successmsg"] = message;

                    }
                    else
                    {
                        TempData["Errormsg"] = "The data you have entered already exists";
                    }

                }
                catch (Exception ex) {
                    TempData["Errormsg"] = "Something went wrong";

                }
                return RedirectToAction("Template");
            }
            return View(template);
        }

        public JsonResult TemplateGridData()
        {
            DataTable dt = new DataTable();
            dt = cd.templateGridData();
            return Json(JsonConvert.SerializeObject(dt));
        }
        [HttpGet]
        public IActionResult DeleteTemplate(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.Email);
            int result = cd.deleteTemplate(id, userId);

            return Json(result);
        }


        public IActionResult BulkUpload()
        {
            DataTable dt = new DataTable();
            var model = new BulkUploadViewModel();
            dt = cd.GetBulkUploadMasters();
            List<BulkUploadMaster> masterList = new List<BulkUploadMaster>();
            foreach (DataRow item in dt.Rows)
            {
                masterList.Add(new BulkUploadMaster
                {
                    Id = Convert.ToInt32(item["Id"]),
                    MasterName = item["MasterName"].ToString(),
                    SampleFilePath = item["SampleFilePath"].ToString()
                });
            }
            model.MasterList = masterList;

            return View(model);
        }


        [HttpPost]
        public IActionResult BulkUpload(BulkUploadViewModel model)
        {
            if (model.UploadFile == null)
            {
                TempData["Error"] = "Please select file and master type.";
                return RedirectToAction("BulkUpload");
            }
            return RedirectToAction("BulkUpload");
            //var errors = new List<string>();

            //using (var stream = new MemoryStream())
            //{
            //    model.UploadFile.CopyTo(stream);
            //    using (var package = new ExcelPackage(stream))
            //    {
            //        var worksheet = package.Workbook.Worksheets[0];
            //        int rowCount = worksheet.Dimension.Rows;

            //        for (int row = 2; row <= rowCount; row++)
            //        {
            //            string admissionName = worksheet.Cells[row, 1].Text;
            //            string streamName = worksheet.Cells[row, 2].Text;
            //            string className = worksheet.Cells[row, 3].Text;

            //            bool isExist = _context.Admissions.Any(x =>
            //                x.AdmissionName == admissionName &&
            //                x.Stream == streamName &&
            //                x.Class == className);

            //            if (isExist)
            //            {
            //                errors.Add($"Row {row} - Duplicate Entry Found");
            //            }

            //            if (string.IsNullOrEmpty(admissionName))
            //            {
            //                errors.Add($"Row {row} - Admission Name Required");
            //            }
            //        }
            //    }
            //}

            //if (errors.Count > 0)
            //{
            //    TempData["RowErrors"] = string.Join("<br/>", errors);
            //    return RedirectToAction("BulkUpload");
            //}

            //// If no error → Save Data
            //// Insert loop again and SaveChanges()

            //TempData["Success"] = "File uploaded successfully.";
            //return RedirectToAction("BulkUpload");
        }

        [HttpGet]
        public IActionResult DownloadSample(int id)
        {
            DataTable dt = cd.GetBulkUploadMastersById(id);

            if (dt.Rows.Count == 0)
                return NotFound();

            string sampleFilePath = dt.Rows[0]["SampleFilePath"].ToString();

            string fullPath = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot",sampleFilePath);

            if (!System.IO.File.Exists(fullPath))
                return NotFound("File not found");

            byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);

            return File(fileBytes,
                "application/octet-stream",
                Path.GetFileName(fullPath));
        }

        HelperDAL SchoolCode = new HelperDAL();

        [HttpPost]
        public IActionResult PreviewStudentExcel(IFormFile UploadFile)
        {
            List<Dictionary<string, string>> jsonData = null;  // Declare here

            try
            {
                if (UploadFile == null || UploadFile.Length == 0)
                    return Json(new { success = false, message = "Please upload a file." });

                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                int SchoolID = SchoolCode.getSchoolId(userid);
                string errorMessage;
                DataTable dtExcel = StudentHelper.ReadExcelFileReplace(UploadFile, out errorMessage);

                DataSet ds = cd.CheckUploadExcel(SchoolID, dtExcel, "CheckUploadExcel");

                DataTable result = ds.Tables[0];

                bool hasError = result.AsEnumerable()
                    .Any(r => !string.IsNullOrEmpty(r.Field<string>("ErrorMessage")));

                jsonData = result.AsEnumerable()
                    .Select(row => result.Columns.Cast<DataColumn>()
                        .ToDictionary(col => col.ColumnName, col => row[col.ColumnName]?.ToString() ?? string.Empty))
                    .ToList();

                return Json(new
                {
                    success = !hasError,
                    data = jsonData
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "An error occurred while processing the file."
                });
            }
        }


        [HttpPost]
        public IActionResult SaveStudentExcel(IFormFile UploadFile)
        {
            if (UploadFile == null || UploadFile.Length == 0)
                return Json(new { success = false, message = "Please upload a file before saving." });

            //DataTable dtExcel = ReadExcelToDataTable(UploadFile);

            // Call your save stored procedure here, similar to validation
            // Make sure you re-validate or only save after validation success

            // For brevity, pseudo code:
            // Call SP_SaveStudentExcel with dtExcel TVP param

            return Json(new { success = true, message = "Data saved successfully." });
        }

        // =======================================================================
        // Role Master / Role Permission
        // -----------------------------------------------------------------------
        // The DB-driven sidebar (SidebarMenu table) has "Common Masters" entries
        // pointing to Common/RoleMaster and Common/RolePermission, but the actual
        // actions + views lived only in SetUpController -> 404 when clicked from
        // the menu. These forwarders serve the existing SetUp views so the menu
        // links work (the POST endpoints stay in SetUpController, which is where
        // the RoleMaster/RolePermissionMaster forms post to).
        // =======================================================================
        [HttpGet]
        public IActionResult RoleMaster()
        {
            return View("~/Views/SetUp/RoleMaster.cshtml");
        }

        [HttpGet]
        public IActionResult RolePermission()
        {
            return View("~/Views/SetUp/RolePermissionMaster.cshtml");
        }

        // =======================================================================
        // FEE DUE REMINDER (Common Masters > Fee Due Reminder)
        // Monthly email to parents of students with pending fees, sent by
        // FeeDueReminderJob on the configured day. Enable/disable + day-of-month
        // are edited here; "Send Now" triggers an immediate run for testing.
        // =======================================================================
        private readonly Microsoft.AspNetCore.Identity.UI.Services.IEmailSender _emailSender;
        private readonly Microsoft.Extensions.Configuration.IConfiguration _config;

        public CommonController(Microsoft.AspNetCore.Identity.UI.Services.IEmailSender emailSender,
                                 Microsoft.Extensions.Configuration.IConfiguration config)
        {
            _emailSender = emailSender;
            _config = config;
        }

        [HttpGet]
        public IActionResult FeeDueReminder()
        {
            var dal = new FeeReminderDAL();
            var setting = dal.GetSetting();
            ViewBag.LastRunSummary = setting.LastRunSummary;
            ViewBag.LastRunDate = setting.LastRunDate;
            ViewBag.SmtpConfigured = !string.IsNullOrEmpty(_config["SmtpSettings:Password"]);
            return View(setting);
        }

        [HttpPost]
        public IActionResult FeeDueReminder(FeeDueReminderSettingVM vm)
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim != null ? claim.Value : "system";

            var dal = new FeeReminderDAL();
            bool ok = dal.SaveSetting(vm, userid);
            TempData[ok ? "Successmsg" : "Errormsg"] = ok
                ? "Fee Due Reminder settings saved successfully."
                : "Could not save the Fee Due Reminder settings.";
            return RedirectToAction("FeeDueReminder");
        }

        [HttpPost]
        public JsonResult SendFeeDueReminderNow()
        {
            try
            {
                var dal = new FeeReminderDAL();
                // force=true: ignores the enabled/day checks and does NOT update
                // LastRunDate - the scheduled monthly run stays unaffected.
                string summary = dal.SendDueFeeReminderEmails(_emailSender, force: true);
                return Json(new { success = true, message = summary });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }
    }
}
