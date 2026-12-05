// using Amazon.S3.Model.Internal.MarshallTransformations;
// using DocumentFormat.OpenXml.Bibliography;
// using DocumentFormat.OpenXml.Office2010.Excel;
// using ERPSolutions.DAL;
// using ERPSolutions.Filters;
// using ERPSolutions.Models;
// using Microsoft.AspNetCore.Http;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Data.SqlClient;
// using Microsoft.Extensions.Configuration;
// using Microsoft.IdentityModel.Tokens;
// using Newtonsoft.Json;
// using System;
// using System.Collections.Generic;
// using System.Data;
// using System.Drawing;
// using System.Globalization;
// using System.IO;
// using System.Linq;
// using System.Security.Claims;
// using System.Threading.Tasks;
// using System.Web.WebPages.Html;
// using static ERPSolutions.DAL.HelperDAL;

// namespace ERPSolutions.Controllers
// {
//     public class FeesManagementController : Controller
//     {
//         private readonly IConfiguration _configuration;
//         FeesDal td = new FeesDal();
//         HelperDAL hp = new HelperDAL();
//         public FeesManagementController(IConfiguration configuration)
//         {
//             _configuration = configuration;
//         {
//             vm.HeadCategories = GetHeadCategories();
//             vm.HeadTypes = GetHeadTypes();

//             if (!ModelState.IsValid)
//             {
//                 TempData["Errormsg"] = "Please fix validation errors.";
//                 return View(vm);
//             }

//             var mode = FormCommand == "Update" ? "Update" : "Create";
//             var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "system";
//             var schoolId = 1;

//             string errorMsg;
//             int result = td.SaveFeeHead(vm, mode, userId, schoolId, out errorMsg);

//             if (result > 0)
//             {
//                 TempData["Successmsg"] = "Fee head " + mode + " successfully.";
//                 return RedirectToAction("FeeHead");
//             }
//             else
//             {
//                 TempData["Errormsg"] = "Save failed: " + errorMsg;
//                 return View(vm);
//             }
//         }
//         private IEnumerable<HeadCategoriesList> GetHeadCategories()
//         {
//             var list = new List<HeadCategoriesList>();
//             DataTable dt = td.GetHeadCategories("GetHeadCategories");
//             if (dt != null && dt.Rows.Count > 0)
//             {
//                 foreach (DataRow r in dt.Rows)
//                 {
//                     list.Add(new HeadCategoriesList
//                     {
//                         CategoryId = Convert.ToInt32(r["CategoryId"]),
//                         CategoryName = r["CategoryName"].ToString()
//                     });
//                 }
//             }
//             return list;
//         }
//         private IEnumerable<PolicyTypeMaster> GetPolicyType()
//         {
//             var list = new List<PolicyTypeMaster>();
//             DataTable dt = td.GetDropdownlist("PolicyType");
//             if (dt != null && dt.Rows.Count > 0)
//             {
//                 foreach (DataRow r in dt.Rows)
//                 {
//                     list.Add(new PolicyTypeMaster
//                     {
//                         PolicyTypeId = Convert.ToInt32(r["PolicyTypeId"]),
//                         PolicyTypeName = r["PolicyTypeName"].ToString()
//                     });
//                 }
//             }
//             return list;
//         }

//         private IEnumerable<HeadTypeList> GetHeadTypes()
//         {
//             var list = new List<HeadTypeList>();
//             DataTable dt = td.GetHeadTypes("GetHeadTypes");
//             if (dt != null && dt.Rows.Count > 0)
//             {
//                 foreach (DataRow r in dt.Rows)
//                 {
//                     list.Add(new HeadTypeList
//                     {
//                         TypeId = Convert.ToInt32(r["TypeId"]),
//                         TypeName = r["TypeName"].ToString()
//                     });
//                 }
//             }
//             return list;
//         }

//         private IEnumerable<InstallmentTypeList> GetInstallmentTypeList()
//         {
//             var list = new List<InstallmentTypeList>();
//             DataTable dt = td.GetDropdownlist("InstallmentType");
//             if (dt != null && dt.Rows.Count > 0)
//             {
//                 foreach (DataRow r in dt.Rows)
//                 {
//                     list.Add(new InstallmentTypeList
//                     {
//                         InstallmentTypeId = Convert.ToInt32(r["InstallmentTypeId"]),
//                         InstallmentTypeName = r["InstallmentTypeName"].ToString()
//                     });
//                 }
//             }
//             return list;
//         }
//         private IEnumerable<Paymode> GetPaymodeList()
//         {
//             var list = new List<Paymode>();
//             DataTable dt = td.GetDropdownlist("Paymode");
//             if (dt != null && dt.Rows.Count > 0)
//             {
//                 foreach (DataRow r in dt.Rows)
//                 {
//                     list.Add(new Paymode
//                     {
//                         ID = Convert.ToInt32(r["id"]),
//                         PaymentType = r["PaymentType"].ToString()
//                     });
//                 }
//             }
//             return list;
//         }
//         private IEnumerable<Streams> GetStreamList()
//         {
//             var list = new List<Streams>();
//             DataTable dt = td.GetDropdownlist("Stream");
//             if (dt != null && dt.Rows.Count > 0)
//             {
//                 foreach (DataRow r in dt.Rows)
//                 {
//                     list.Add(new Streams
//                     {
//                         streamId = Convert.ToInt32(r["streamId"]),
//                         StreamName = r["StreamName"].ToString()
//                     });
//                 }
//             }
//             return list;
//         }
//         private IEnumerable<AdmCategory> GetAdmissionCategoryeList()
//         {
//             var list = new List<AdmCategory>();
//             DataTable dt = td.GetDropdownlist("AdmissionCategory");
//             if (dt != null && dt.Rows.Count > 0)
//             {
//                 foreach (DataRow r in dt.Rows)
//                 {
//                     list.Add(new AdmCategory
//                     {
//                         CategoryID = Convert.ToInt32(r["CategoryID"]),
//                         CategoryName = r["CategoryName"].ToString()
//                     });
//                 }
//             }
//             return list;
//         }



//         private IEnumerable<SessionMaster> GetSessionList()
//         {
//             var list = new List<SessionMaster>();
//             DataTable dt = td.GetDropdownlist("Session");
//             if (dt != null && dt.Rows.Count > 0)
//             {
//                 foreach (DataRow r in dt.Rows)
//                 {
//                     list.Add(new SessionMaster
//                     {
//                         SessionID = Convert.ToInt32(r["SessionID"]),
//                         SessionName = r["SessionName"].ToString()
//                     });
//                 }
//             }
//             return list;
//         }
//         private IEnumerable<SchoolMaster> GetSchoolList()
//         {
//             var list = new List<SchoolMaster>();
//             DataTable dt = td.GetDropdownlist("School");
//             if (dt != null && dt.Rows.Count > 0)
//             {
//                 foreach (DataRow r in dt.Rows)
//                 {
//                     list.Add(new SchoolMaster
//                     {
//                         SchoolId = Convert.ToInt32(r["schoolid"]),
//                         SchoolName = r["SchoolName"].ToString()
//                     });
//                 }
//             }
//             return list;
//         }

//         private IEnumerable<ClassFeeMappingVM> GetClassList()
//         {
//             var list = new List<ClassFeeMappingVM>();
//             DataTable dt = td.GetDropdownlist("Class");
//             if (dt != null && dt.Rows.Count > 0)
//             {
//                 foreach (DataRow r in dt.Rows)
//                 {
//                     list.Add(new ClassFeeMappingVM
//                     {
//                         ClassId = Convert.ToInt32(r["classId"]),
//                         ClassName = r["ClassName"].ToString()
//                     });
//                 }
//             }
//             return list;
//         }
//         private IEnumerable<SectionMaster> GetSecList()
//         {
//             var list = new List<SectionMaster>();
//             DataTable dt = td.GetDropdownlist("Section");
//             if (dt != null && dt.Rows.Count > 0)
//             {
//                 foreach (DataRow r in dt.Rows)
//                 {
//                     list.Add(new SectionMaster
//                     {
//                         SectionID = Convert.ToInt32(r["SectionID"]),
//                         SectionName = r["SectionName"].ToString()
//                     });
//                 }
//             }
//             return list;
//         }


//         [HttpGet]
//         public JsonResult GetWingsBySchool(int schoolId)
//         {
//             DataTable dt = td.GetDropdownlist("Wing", 0, schoolId);

//             var list = new List<object>();
//             if (dt != null && dt.Rows.Count > 0)
//             {
//                 foreach (DataRow r in dt.Rows)
//                 {
//                     list.Add(new wing
//                     {
//                         wingId = Convert.ToInt32(r["id"]),
//                         WingName = r["wingName"]?.ToString(),

//                     });
//                 }
//             }

//             return Json(new { success = true, data = list });
//         }


//         [HttpGet]
//         public JsonResult GetFeeStructureListAjax(int? sessionId, int? SchoolId)
//         {
//             try
//             {
//                 var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//                 var claim = claimsIdentity?.FindFirst(System.Security.Claims.ClaimTypes.Email);
//                 string userid = claim?.Value ?? "";
//                 int SchoolID = hp.getSchoolId(userid);

//                 DataTable dt = td.GetDropdownlist("FeeStructure", sessionId, SchoolId);

//                 var list = new List<object>();
//                 if (dt != null && dt.Rows.Count > 0)
//                 {
//                     foreach (DataRow r in dt.Rows)
//                     {
//                         list.Add(new FeeStructure
//                         {
//                             FeeStructureId = Convert.ToInt32(r["StructureId"]),
//                             StructureName = r["StructureName"]?.ToString(),

//                         });
//                     }
//                 }

//                 return Json(new { success = true, data = list });
//             }
//             catch (Exception ex)
//             {
//                 return Json(new { success = false, message = ex.Message });
//             }
//         }
//         private IEnumerable<FeeTypesMaster> GetFeeTypeList()
//         {
//             var list = new List<FeeTypesMaster>();
//             DataTable dt = td.GetDropdownlist("FeeType");
//             if (dt != null && dt.Rows.Count > 0)
//             {
//                 foreach (DataRow r in dt.Rows)
//                 {
//                     list.Add(new FeeTypesMaster
//                     {
//                         FeeTypeId = Convert.ToInt32(r["FeeTypeId"]),
//                         FeeTypeName = r["FeeTypeName"].ToString()
//                     });
//                 }
//             }
//             return list;
//         }

//         // Reuses the SAME stored procedure (FeesHead_Crud) that the working
//         // Fee Head Master listing page already uses, instead of the
//         // Fee_Dropdownlist SP (which had no matching @Mode='FeeHead' data).
//         private IEnumerable<FeeHeadMaster> GetFeeHeadList()
//         {
//             var list = new List<FeeHeadMaster>();
//             DataTable dt = td.FeeHead_Crud_Query("List");
//             if (dt != null && dt.Rows.Count > 0)
//             {
//                 foreach (DataRow r in dt.Rows)
//                 {
//                     list.Add(new FeeHeadMaster
//                     {
//                         FeeHeadId = Convert.ToInt32(r["HeadId"]),
//                         FeeHead = r["HeadName"].ToString()
//                     });
//                 }
//             }
//             return list;
//         }

//         // NEW: single shared helper — resolves the current active academic
//         // session the SAME way everywhere (latest SessionID). Used by the
//         // Fee Type wizard Save/Update/List/Edit/Delete flows so they never
//         // drift out of sync with each other again.
//         private int GetActiveSessionId()
//         {
//             return GetSessionList()?
//                 .OrderByDescending(s => s.SessionID)
//                 .FirstOrDefault()?.SessionID ?? 0;
//         }

//         public JsonResult GetFeeHeads()
//         {

//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim.Value;
//             int SchoolID = hp.getSchoolId(userid);
//             DataTable dt = new DataTable();
//             dt = td.FeeHead_Crud_Query("List", SchoolID);
//             return Json(JsonConvert.SerializeObject(dt));
//         }

//         public JsonResult GetFeeHead(int id)
//         {

//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim.Value;
//             int SchoolID = hp.getSchoolId(userid);
//             DataTable dt = new DataTable();
//             dt = td.FeeHead_Crud_Query("Get", SchoolID, id);
//             return Json(JsonConvert.SerializeObject(dt));
//         }


//         public int DeleteFeeHead(int id)
//         {
//             int result = -1;
//             try
//             {
//                 result = td.DeleteFeeHead(id);

//                 if (result > 0)
//                 {
//                     TempData["Successmsg"] = "Delete Record succeessFully";

//                 }
//                 else
//                 {
//                     TempData["Errormsg"] = "something went Wrong";
//                 }
//             }
//             catch (Exception err)
//             {
//                 Console.WriteLine(err);
//             }

//             return result;
//         }

//         /// <summary>
//         /// //// Fee Type
//         /// </summary>
//         /// <returns></returns>
//         [HttpGet]
//         [CheckPermission]
//         public IActionResult FeeType()
//         {
//             var model = new FeeType();
//             model.SessionMasters = GetSessionList();
//             model.InstallmentTypeLists = GetInstallmentTypeList();
//             model.Installments = new List<FeeTypeInstallment>();

//             // "Select fee type" dropdown ab Fee Heads dikhayega (Registration, Tuition, etc.)
//             model.FeeTypeMasterList = GetFeeHeadList()
//                 .Select(h => new FeeTypesMaster
//                 {
//                     FeeTypeId = h.FeeHeadId,
//                     FeeTypeName = h.FeeHead
//                 });

//             // Step 3 "Applicable classes" ke liye
//             model.ClassMasterList = GetClassList();

//             return View(model);
//         }

//         // NOTE: The grid (Fee Type List — columns Fee Type, APR..MAR) is fed by the
//         // WIZARD save (FeeStructure_Wizard_CRUD -> Fees_FeeStructureWizardDetail),
//         // NOT by the old single-fee-type FeeType_CRUD SP. Listing must therefore
//         // call the SAME SP that Save uses, or saved rows will never show up here.
//         //
//         // FIX: now passes the active AcademicSessionId into GetFeeTypeWizardList().
//         // Previously this was called with NO session filter, so the SP's List
//         // query (which only grouped by ClassId+FeeTypeId, not AcademicSessionId)
//         // could merge months from DIFFERENT sessions into a single grid row.
//         // The SP itself has also been fixed (AcademicSessionId added to its
//         // GROUP BY) — both changes are needed together.
//         public JsonResult GetFeeType()
//         {
//             int sessionId = GetActiveSessionId();

//             DataTable dt = td.GetFeeTypeWizardList(sessionId);

//             // ClassId -> ClassName (always resolve, overwrite whatever the SP sent,
//             // because the SP's own "ClassName" column currently holds the raw ClassId)
//             var classMap = GetClassList()?
//                 .ToDictionary(c => c.ClassId, c => c.ClassName)
//                 ?? new Dictionary<int, string>();

//             if (dt.Columns.Contains("ClassId"))
//             {
//                 if (!dt.Columns.Contains("ClassName"))
//                     dt.Columns.Add("ClassName", typeof(string));

//                 foreach (DataRow row in dt.Rows)
//                 {
//                     int classId = row["ClassId"] == DBNull.Value ? 0 : Convert.ToInt32(row["ClassId"]);
//                     row["ClassName"] = classMap.TryGetValue(classId, out var cName) ? cName : "";
//                 }
//             }

//             // FeeTypeId in the wizard is actually a FeeHeadId (Step 1 dropdown is
//             // built from GetFeeHeadList(), not a separate Fee Type master) — resolve
//             // the name from there whenever the SP itself sent back null/blank.
//             var headMap = GetFeeHeadList()?
//                 .ToDictionary(h => h.FeeHeadId, h => h.FeeHead)
//                 ?? new Dictionary<int, string>();

//             if (dt.Columns.Contains("FeeTypeId") && dt.Columns.Contains("FeeTypeName"))
//             {
//                 foreach (DataRow row in dt.Rows)
//                 {
//                     var existing = row["FeeTypeName"] == DBNull.Value ? null : row["FeeTypeName"].ToString();
//                     if (string.IsNullOrWhiteSpace(existing))
//                     {
//                         int feeTypeId = row["FeeTypeId"] == DBNull.Value ? 0 : Convert.ToInt32(row["FeeTypeId"]);
//                         row["FeeTypeName"] = headMap.TryGetValue(feeTypeId, out var fName) ? fName : "";
//                     }
//                 }
//             }

//             return Json(JsonConvert.SerializeObject(dt));
//         }

//         // ===================================================
//         // Single FeeType+Class row lookup used by Edit.
//         // Re-uses the same wizard List SP output (GetFeeTypeWizardList) and
//         // just filters down to the row that matches — no new SP mode needed.
//         // Also derives which months have a value > 0 and the (first non-zero)
//         // amount, so the edit form's month-buttons/amount can be pre-filled.
//         //
//         // FIX: now passes the active AcademicSessionId into GetFeeTypeWizardList(),
//         // same as GetFeeType() above. This was the actual cause of "wrong months
//         // getting checked on Edit" — without the session filter, months from a
//         // different academic session (same FeeType+Class) were being merged into
//         // this row by the SP's GROUP BY, and this method would then pick them up
//         // as if they belonged to the current session's row.
//         // ===================================================
//         [HttpGet]
//         public JsonResult GetFeeTypeWizardById(int feeTypeId, int classId)
//         {
//             try
//             {
//                 int sessionId = GetActiveSessionId();

//                 DataTable dt = td.GetFeeTypeWizardList(sessionId);

//                 var monthCols = new[] { "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC", "JAN", "FEB", "MAR" };
//                 var monthNumbers = new Dictionary<string, int>
//                 {
//                     {"APR",4},{"MAY",5},{"JUN",6},{"JUL",7},{"AUG",8},{"SEP",9},
//                     {"OCT",10},{"NOV",11},{"DEC",12},{"JAN",1},{"FEB",2},{"MAR",3}
//                 };

//                 DataRow match = dt.AsEnumerable().FirstOrDefault(r =>
//                     r["FeeTypeId"] != DBNull.Value && r["ClassId"] != DBNull.Value &&
//                     Convert.ToInt32(r["FeeTypeId"]) == feeTypeId &&
//                     Convert.ToInt32(r["ClassId"]) == classId);

//                 if (match == null)
//                     return Json(new { success = false, message = "Record not found" });

//                 decimal amount = 0;
//                 var months = new List<int>();
//                 foreach (var col in monthCols)
//                 {
//                     if (match.Table.Columns.Contains(col) && match[col] != DBNull.Value)
//                     {
//                         var val = Convert.ToDecimal(match[col]);
//                         if (val > 0)
//                         {
//                             months.Add(monthNumbers[col]);
//                             if (amount == 0) amount = val;
//                         }
//                     }
//                 }

//                 return Json(new
//                 {
//                     success = true,
//                     data = new
//                     {
//                         feeTypeId = feeTypeId,
//                         classId = classId,
//                         amount = amount,
//                         months = months,
//                         academicSessionId = sessionId
//                     }
//                 });
//             }
//             catch (Exception ex)
//             {
//                 return Json(new { success = false, message = ex.Message });
//             }
//         }

//         // ===================================================
//         // Deletes ONE FeeType+Class row from the wizard grid.
//         // Calls FeeStructure_Wizard_CRUD @Mode='DeleteRow'.
//         // The SP also matches on AcademicSessionId in its WHERE clause,
//         // so this accepts (and passes through) academicSessionId. If the
//         // caller doesn't send one, it falls back to the same active-session
//         // resolution used everywhere else in this controller (GetActiveSessionId).
//         // ===================================================
//         [HttpPost]
//         public JsonResult DeleteFeeTypeWizard(int feeTypeId, int classId, int? academicSessionId)
//         {
//             try
//             {
//                 int sessionId = academicSessionId ?? GetActiveSessionId();

//                 if (sessionId == 0)
//                     return Json(new { success = false, message = "Active academic session not found." });

//                 string errorMsg;
//                 int result = td.DeleteFeeTypeWizardRow(feeTypeId, classId, sessionId, out errorMsg);

//                 if (result > 0)
//                     return Json(new { success = true });

//                 return Json(new { success = false, message = string.IsNullOrEmpty(errorMsg) ? "Delete failed" : errorMsg });
//             }
//             catch (Exception ex)
//             {
//                 return Json(new { success = false, message = ex.Message });
//             }
//         }


//         public JsonResult GetFeeTypeById(int id)
//         {

//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim.Value;
//             int SchoolID = hp.getSchoolId(userid);
//             DataTable dt = new DataTable();
//             dt = td.GetFeeTypeDetail("GETBYID", SchoolID, id);
//             return Json(JsonConvert.SerializeObject(dt));
//         }

//         [HttpGet]
//         public JsonResult GetInstallmentsForType(int installmentTypeId, int FeeTypeId)
//         {
//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim.Value;
//             int SchoolID = hp.getSchoolId(userid);
//             DataTable dt = new DataTable();
//             dt = td.GetInstallmentsForType("TypeWiseInstallment", SchoolID, installmentTypeId, FeeTypeId);
//             return Json(JsonConvert.SerializeObject(dt));
//         }

//         // ===================================================
//         // POST FeeType — WIZARD VERSION
//         // The view (FeeType.cshtml) posts: FeeAmounts[], SelectedMonths[],
//         // SelectedClasses[] — NOT FeeTypeName/AcademicSessionId/InstallmentTypeId
//         // (those belonged to the old single-fee-type form). This action
//         // validates + saves using the wizard shape via SaveFeeTypeWizard().
//         // ===================================================
//         [HttpPost]
//         public IActionResult FeeType(FeeType model, string FormCommand)
//         {
//             // Always repopulate dropdowns first, so the page never renders empty
//             // regardless of whether validation passes or fails.
//             model.SessionMasters = GetSessionList();
//             model.InstallmentTypeLists = GetInstallmentTypeList();
//             model.FeeTypeMasterList = GetFeeHeadList()
//                 .Select(h => new FeeTypesMaster
//                 {
//                     FeeTypeId = h.FeeHeadId,
//                     FeeTypeName = h.FeeHead
//                 });
//             model.ClassMasterList = GetClassList();

//             // These fields belong to the OLD single-fee-type form and are not
//             // part of the current wizard UI — remove them from ModelState so
//             // they don't block validation.
//             ModelState.Remove(nameof(model.FeeTypeName));
//             ModelState.Remove(nameof(model.AcademicSessionId));
//             ModelState.Remove(nameof(model.InstallmentTypeId));

//             // Wizard-specific validation
//             if (model.FeeAmounts == null || !model.FeeAmounts.Any(x => x.FeeTypeId.HasValue && x.Amount.HasValue))
//             {
//                 TempData["Errormsg"] = "Please select at least one fee type with an amount.";
//                 return View(model);
//             }
//             if (model.SelectedMonths == null || !model.SelectedMonths.Any())
//             {
//                 TempData["Errormsg"] = "Please select at least one month.";
//                 return View(model);
//             }
//             if (model.SelectedClasses == null || !model.SelectedClasses.Any())
//             {
//                 TempData["Errormsg"] = "Please select at least one applicable class.";
//                 return View(model);
//             }

//             try
//             {
//                 var dal = new ERPSolutions.DAL.FeesDal();
//                 var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
//                              ?? User?.Identity?.Name ?? "system";

//                 // Use the ACTUAL logged-in user's SchoolId (same pattern as GetFeeType/GetFeeHeads),
//                 // not a hardcoded 1 — otherwise Save and List end up looking at different schools
//                 // and the grid shows "No data found" even though the save succeeded.
//                 var claimsIdentityForSchool = (ClaimsIdentity)this.User.Identity;
//                 var emailClaimForSchool = claimsIdentityForSchool?.FindFirst(System.Security.Claims.ClaimTypes.Email);
//                 string useridForSchool = emailClaimForSchool?.Value ?? "";
//                 int schoolId = hp.getSchoolId(useridForSchool);

//                 // Wizard form doesn't collect AcademicSessionId — default to current active session
//                 // (OrderByDescending ensures the LATEST session is picked, not a random one)
//                 if (!model.AcademicSessionId.HasValue || model.AcademicSessionId.Value == 0)
//                 {
//                     model.AcademicSessionId = GetActiveSessionId();
//                 }

//                 if (!model.AcademicSessionId.HasValue || model.AcademicSessionId.Value == 0)
//                 {
//                     TempData["Errormsg"] = "No active academic session found. Please configure a session first.";
//                     return View(model);
//                 }

//                 // Was hardcoded to "Save" — the Update button (FormCommand=Update) now
//                 // actually triggers an Update instead of always inserting a new row.
//                 var mode = FormCommand == "Update" ? "Update" : "Save";

//                 string errorMsg;
//                 int result = dal.SaveFeeTypeWizard(model, mode, userId, schoolId, out errorMsg);

//                 if (result > 0)
//                 {
//                     TempData["Successmsg"] = mode == "Update" ? "Updated successfully" : "Saved successfully";
//                 }
//                 else
//                 {
//                     TempData["Errormsg"] = (mode == "Update" ? "Update failed: " : "Save failed: ") + errorMsg;
//                     return View(model);
//                 }
//             }
//             catch (Exception ex)
//             {
//                 TempData["Errormsg"] = "Operation failed: " + ex.Message;
//                 return View(model);
//             }

//             return RedirectToAction("FeeType");
//         }


//         public int DeleteFeeType(int id)
//         {
//             int result = -1;
//             try
//             {
//                 result = td.DeleteFeeType(id);

//                 if (result > 0)
//                 {
//                     TempData["Successmsg"] = "Delete Record succeessFully";

//                 }
//                 else
//                 {
//                     TempData["Errormsg"] = "something went Wrong";
//                 }
//             }
//             catch (Exception err)
//             {
//                 Console.WriteLine(err);
//             }

//             return result;
//         }


//         [HttpGet]
//         public IActionResult GetFeeTypeForView(int feeTypeId)
//         {
//             var dt = td.GetFeeTypeViewData("View", feeTypeId);

//             var result = new
//             {
//                 session = dt.Rows[0]["SessionName"],
//                 feeTypeName = dt.Rows[0]["FeeTypeName"],
//                 installmentType = dt.Rows[0]["InstallmentType"],
//                 installments = dt.AsEnumerable().Select(x => new
//                 {
//                     InstallmentName = x["InstallName"],
//                     DueDate = x["DueDate"] == DBNull.Value ? "-" : Convert.ToDateTime(x["DueDate"]).ToString("dd-MMM-yyyy"),
//                     InvoiceDate = x["InvoiceDate"] == DBNull.Value ? "-" : Convert.ToDateTime(x["InvoiceDate"]).ToString("dd-MMM-yyyy")
//                 }).ToList()
//             };

//             return Json(result);
//         }


//         /// <summary>
//         /// ////////////Structure //////////////////////////////////////
//         /// </summary>
//         /// <returns></returns>
//         [HttpGet]
//         [CheckPermission]
//         public IActionResult FeeStructure()
//         {

//             var model = new FeeStructure();
//             model.SessionMasters = GetSessionList();
//             model.Schools = GetSchoolList();
//             model.FeeTypes = GetFeeTypeList();
//             model.FeeHeads = GetFeeHeadList();
//             return View(model);
//         }
//         [HttpGet]
//         public JsonResult GetInstallmentsForAll(int feeTypeId, int structureId)
//         {
//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim.Value;
//             int SchoolID = hp.getSchoolId(userid);
//             DataTable dt = new DataTable();


//             dt = td.GetInstallmentByFeeTypeID("Installment", feeTypeId, structureId);
//             return Json(JsonConvert.SerializeObject(dt));
//         }
//         [HttpGet]
//         public JsonResult GetInstallments(int feeTypeId, int structureId)
//         {
//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim.Value;
//             int SchoolID = hp.getSchoolId(userid);
//             DataTable dt = new DataTable();


//             dt = td.GetInstallmentByFeeTypeID("Installmentddl", feeTypeId, structureId);
//             return Json(JsonConvert.SerializeObject(dt));
//         }


//         [HttpPost]
//         public IActionResult SaveFeeStructure(FeeStructure model, string FormCommand, [FromForm] string FeeInstallAmountJson)
//         {
//             if (model.FeeTypeId == 0 || model.FeeHeadId == 0)
//             {
//                 ModelState.AddModelError("", "Fee Type and Fee Head required");
//                 return View(model);
//             }
//             if (!string.IsNullOrWhiteSpace(FeeInstallAmountJson))
//             {
//                 try
//                 {
//                     var items = JsonConvert.DeserializeObject<List<ERPSolutions.Models.FeeInstallAmountVM>>(FeeInstallAmountJson);
//                     model.FeeInstallAmount = items;
//                 }
//                 catch (Exception ex)
//                 {
//                     TempData["Errormsg"] = "Invalid fee items: " + ex.Message;
//                     return View(model);
//                 }
//             }
//             var dal = new ERPSolutions.DAL.FeesDal();
//             var userId = User?.Identity?.Name ?? "system";

//             try
//             {
//                 if (FormCommand == "Save" && model.FeeInstallAmount != null)
//                 {
//                     foreach (var item in model.FeeInstallAmount)
//                     {
//                         if (item.InstallmentIds != null && item.Amounts != null)
//                         {
//                             for (int i = 0; i < item.InstallmentIds.Count; i++)
//                             {
//                                 dal.ExecuteSave(
//                                     model,
//                                     item.InstallmentIds[i],
//                                     item.Amounts[i],
//                                     item.FeeHeadId[i],
//                                     item.FeeStructureDetailIds[i],
//                                     userId, "Create"
//                                 );
//                             }
//                         }


//                     }

//                     TempData["Successmsg"] = "Saved successfully";
//                 }
//                 else if (FormCommand == "Update" && model.FeeInstallAmount != null)
//                 {

//                     foreach (var item in model.FeeInstallAmount)
//                     {
//                         if (item.InstallmentIds != null && item.Amounts != null)
//                         {
//                             for (int i = 0; i < item.InstallmentIds.Count; i++)
//                             {
//                                 dal.ExecuteSave(
//                                     model,
//                                     item.InstallmentIds[i],
//                                     item.Amounts[i],
//                                     item.FeeHeadId[i], item.FeeStructureDetailIds[i],
//                                     userId,
//                                     "Update"
//                                 );
//                             }
//                         }

//                     }

//                     TempData["Successmsg"] = "Updated successfully";
//                 }
//             }
//             catch (Exception ex)
//             {
//                 TempData["Errormsg"] = "Operation failed: " + ex.Message;
//             }

//             return RedirectToAction("FeeStructure");
//         }

//         public JsonResult GetFeeStructure()
//         {

//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim.Value;
//             int SchoolID = hp.getSchoolId(userid);
//             DataTable dt = new DataTable();
//             dt = td.GetFeeStructureDetail("List", SchoolID);
//             return Json(JsonConvert.SerializeObject(dt));
//         }
//         public int DeleteStructure(int id)
//         {
//             int result = -1;
//             try
//             {
//                 result = td.DeleteStructure(id);

//                 if (result > 0)
//                 {
//                     TempData["Successmsg"] = "Delete Record succeessFully";

//                 }
//                 else
//                 {
//                     TempData["Errormsg"] = "something went Wrong";
//                 }
//             }
//             catch (Exception err)
//             {
//                 Console.WriteLine(err);
//             }

//             return result;
//         }
//         [HttpGet]
//         public ActionResult GetFeeStructureDetails(int structureId)
//         {


//             var dt = td.GetFeeStructureViewData("View", structureId);

//             var result = new
//             {
//                 session = dt.Rows[0]["SessionName"],
//                 school = dt.Rows[0]["SchoolName"],
//                 structureName = dt.Rows[0]["StructureName"],
//                 feeType = dt.Rows[0]["FeeTypeName"],
//                 purpose = dt.Rows[0]["PurposeTypeName"],
//                 Head = dt.Rows[0]["HeadName"],

//                 FeeInstallAmount = dt.AsEnumerable().Select(x => new
//                 {
//                     InstallmentName = x["InstallName"],
//                     Amount = x["Amount"],
//                 }).ToList()
//             };

//             return Json(result);

//         }
//         public JsonResult GetFeeStructureById(int structureId)
//         {

//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim.Value;
//             int SchoolID = hp.getSchoolId(userid);
//             DataTable dt = new DataTable();
//             dt = td.GetFeeStructureDetailById("GETBYID", SchoolID, structureId);
//             return Json(JsonConvert.SerializeObject(dt));
//         }
//         /// <summary>
//         /// ////////////////////////FeeStructureMapping/////////////////////////////
//         /// </summary>
//         /// <returns></returns>
//         [HttpGet]
//         [CheckPermission]
//         public IActionResult FeeStructureMapping()
//         {
//             var dal = new FeesDal();
//             var model = new FeeStructureAssignmentVM
//             {
//                 AssignmentList = dal.GetAssignmentGrid("view") ?? new List<FeeStructureAssignmentGridVM>(),
//                 Schools = GetSchoolList()?.ToList() ?? new List<SchoolMaster>(),
//                 SessionMasters = GetSessionList()?.ToList() ?? new List<SessionMaster>(),
//                 Stream = GetStreamList()?.ToList() ?? new List<Streams>(),

//                 AdmissionCategory = GetAdmissionCategoryeList()?.ToList() ?? new List<AdmCategory>(),
//                 ClassList = GetClassList()?.ToList() ?? new List<ClassFeeMappingVM>()
//             };

//             return View(model);
//         }



//         [HttpPost]
//         //[ValidateAntiForgeryToken]
//         public IActionResult SaveFeeStructureAssignment(
//     FeeStructureAssignmentVM model,
//     string FormCommand)
//         {
//             var dal = new ERPSolutions.DAL.FeesDal();
//             var userId = User?.Identity?.Name ?? "system";

//             if (FormCommand == "Assign")
//             {
//                 if (!model.ClassList.Any(x => x.IsForNewStudents || x.IsForOldStudents))
//                 {
//                     TempData["Errormsg"] = "Select at least one class";
//                     return View(model);
//                 }

//                 int assignmentId = dal.SaveAssignmentHeader(model, "Assign", userId);


//                 TempData["Successmsg"] = "Fee Structure Assigned Successfully";

//             }

//             return RedirectToAction("FeeStructureMapping");
//         }

//         [HttpGet]
//         public JsonResult GetAssignmentById(int id)
//         {
//             var dal = new FeesDal();
//             DataTable dt = new DataTable();
//             DataSet ds = dal.GetAssignmentById(id);
//             dt = ds.Tables[0];
//             if (dt == null || dt.Rows.Count == 0)
//                 return Json(new { success = false, message = "Assignment not found." });

//             var assignment = new FeeStructureAssignmentVM
//             {
//                 AssignmentId = Convert.ToInt32(dt.Rows[0]["AssignmentId"]),
//                 SchoolId = Convert.ToInt32(dt.Rows[0]["SchoolId"]),
//                 AcademicSessionId = Convert.ToInt32(dt.Rows[0]["AcademicSessionId"]),
//                 AdmissionCategoryId = Convert.ToInt32(dt.Rows[0]["AdmissionCategoryId"]),
//                 StreamId = Convert.ToInt32(dt.Rows[0]["StreamId"]),
//                 WingId = Convert.ToInt32(dt.Rows[0]["WingId"]),
//                 FeeStructureId = Convert.ToInt32(dt.Rows[0]["FeeStructureId"]),
//                 ClassList = new List<ClassFeeMappingVM>()
//             };

//             DataTable classDt = ds.Tables[1];
//             if (classDt != null && classDt.Rows.Count > 0)
//             {
//                 foreach (DataRow r in classDt.Rows)
//                 {
//                     assignment.ClassList.Add(new ClassFeeMappingVM
//                     {
//                         ClassId = Convert.ToInt32(r["ClassId"]),
//                         IsForNewStudents = Convert.ToBoolean(r["IsForNewStudents"]),
//                         IsForOldStudents = Convert.ToBoolean(r["IsForOldStudents"])
//                     });
//                 }
//             }

//             return Json(assignment);
//         }

//         public int DeleteAssignment(int id)
//         {
//             int result = -1;
//             try
//             {
//                 result = td.DeleteAssignment(id);

//                 if (result > 0)
//                 {
//                     TempData["Successmsg"] = "Delete Record succeessFully";

//                 }
//                 else
//                 {
//                     TempData["Errormsg"] = "something went Wrong";
//                 }
//             }
//             catch (Exception err)
//             {
//                 Console.WriteLine(err);
//             }

//             return result;
//         }
//         ////////////////********** ConcessionPolicy*****
//         [HttpGet]
//         public IActionResult ConcessionPolicy()
//         {
//             var dal = new FeesDal();
//             var model = new ConcessionPolicyFilter
//             {
//                 PolicyList = dal.GetPolicyGrid("view") ?? new List<ConcessionPolicyItem>(),

//                 Schools = GetSchoolList()?.ToList() ?? new List<SchoolMaster>(),
//                 Sessions = GetSessionList()?.ToList() ?? new List<SessionMaster>(),

//                 PolicyTypes = GetPolicyType()?.ToList() ?? new List<PolicyTypeMaster>(),

//             };

//             return View(model);
//         }

//         [HttpPost]
//         public IActionResult SaveConcessionPolicy(
//     ConcessionPolicyFilter model,
//     string FormCommand)
//         {
//             var dal = new ERPSolutions.DAL.FeesDal();
//             var userId = User?.Identity?.Name ?? "0";

//             if (FormCommand == "Save")
//             {
//                 DateTime? fromDate = model.FromDate;
//                 DateTime? toDate = model.ToDate;


//                 int toMonth = 0;
//                 int fromMonth = 0;
//                 if (model.ToDate.HasValue)
//                 {
//                     toMonth = model.ToDate.Value.Month;
//                 }

//                 if (model.FromDate.HasValue)
//                 {
//                     fromMonth = model.FromDate.Value.Month;
//                 }
//                 var detailList = model.FeeHeadList
//                     .Where(x => x.IsSelect)
//                     .Select(x => new FeeHeadPolicyVM
//                     {
//                         FeeHeadID = x.FeeHeadID,
//                         FromPercent = x.FromPercent,
//                         ToPercent = x.ToPercent,
//                         MaxUpToAmount = x.MaxUpToAmount,
//                         IsSelect = x.IsSelect,

//                         FromMonth = fromMonth,
//                         ToMonth = toMonth
//                     }).ToList();


//                 int concessionPolicyId = dal.SaveConcessionPolicy(model, detailList, "Save", userId);

//                 if (model.ConcessionPolicyId == 0)
//                     TempData["Successmsg"] = "Concession Policy Save Successfully";
//                 else
//                     TempData["Successmsg"] = "Concession Policy Update Successfully";
//             }

//             return RedirectToAction("ConcessionPolicy");
//         }

//         [HttpGet]
//         public JsonResult GetConcessionPolicyById(int id)
//         {
//             var dal = new FeesDal();

//             var policyList = dal.GetPolicyGridById("PolicyById", id);

//             if (policyList == null || policyList.Count == 0)
//             {
//                 return Json(new { success = false, message = "Policy not found." });
//             }

//             return Json(new
//             {
//                 success = true,
//                 data = policyList
//             });
//         }
//         public int DeletePolicy(int id)
//         {
//             int result = -1;
//             try
//             {
//                 result = td.DeletePolicy(id);


//                 TempData["Successmsg"] = "Delete Record succeessFully";


//             }
//             catch (Exception err)
//             {
//                 Console.WriteLine(err);
//             }

//             return result;
//         }
//         [HttpGet]
//         public IActionResult FilterConcessionPolicy(int? sessionId, int? schoolId, int? policyTypeId, string searchText)
//         {
//             var dal = new FeesDal();

//             var list = dal.GetConcessionPolicyList(
//                 sessionId,
//                 schoolId,
//                 policyTypeId,
//                 searchText, "Filter"
//             );

//             return Json(new
//             {
//                 success = true,
//                 data = list
//             });
//         }



//         /////////////////////**************Fee Receipt********////////////////

//         [HttpGet]
//         public IActionResult FeeReceipt()
//         {
//             var dal = new FeesDal();
//             var model = new StudentFeeERPViewModel
//             {
//                 SecList = GetSecList()?.ToList() ?? new List<SectionMaster>(),
//                 Sessions = GetSessionList()?.ToList() ?? new List<SessionMaster>(),
//                 PaymodeList = GetPaymodeList()?.ToList() ?? new List<Paymode>(),

//             };

//             return View(model);
//         }
//         public IActionResult GetStudentById(int studentId, int classId, int sectionId, int sessionId)
//         {
//             var dal = new FeesDal();
//             DataSet ds = dal.GetStudentDetail(studentId, classId, sectionId, sessionId);
//             DataTable dt = ds.Tables[0];
//             var student = new StudentDetailsModel
//             {
//                 StudentId = Convert.ToInt32(dt.Rows[0]["StudentId"]),
//                 StudentName = dt.Rows[0]["StudentName"].ToString(),
//                 AdmissionNo = dt.Rows[0]["AdmissionNumber"].ToString(),
//                 ClassSection = dt.Rows[0]["ClassSection"].ToString(),
//                 FatherName = dt.Rows[0]["FatherName"].ToString(),
//                 Category = dt.Rows[0]["CategoryName"].ToString(),
//                 Status = dt.Rows[0]["Status"].ToString()

//             };
//             return Json(student);
//         }
//         [HttpGet]
//         public IActionResult GetStudentDetails(string searchText)
//         {
//             var dal = new FeesDal();
//             DataTable dt = new DataTable();
//             DataSet ds = dal.GetsearchStudentDetails(searchText, "Search");
//             dt = ds.Tables[0];
//             if (dt == null || dt.Rows.Count == 0)
//                 return Json(new { success = false, message = "Student not found." });

//             var assignment = new StudentDetailsModel
//             {
//                 StudentId = Convert.ToInt32(dt.Rows[0]["StudentId"]),
//                 StudentName = dt.Rows[0]["StudentName"].ToString(),
//                 AdmissionNo = dt.Rows[0]["AdmissionNumber"].ToString(),
//                 ClassSection = dt.Rows[0]["ClassSection"].ToString(),
//                 FatherName = dt.Rows[0]["FatherName"].ToString(),
//                 Category = dt.Rows[0]["CategoryName"].ToString(),
//                 Status = dt.Rows[0]["Status"].ToString()

//             };
//             return Json(assignment);
//         }
//         [HttpGet]
//         public IActionResult StudentAutoComplete(string term)
//         {
//             var dal = new FeesDal();
//             DataSet ds = dal.GetStudentAutoComplete(term, "Autocomplete");

//             var list = new List<object>();

//             if (ds != null && ds.Tables.Count > 0)
//             {
//                 foreach (DataRow dr in ds.Tables[0].Rows)
//                 {
//                     list.Add(new
//                     {
//                         studentId = Convert.ToInt32(dr["StudentId"]),
//                         studentName = dr["StudentName"].ToString(),
//                         admissionNo = dr["AdmissionNumber"].ToString(),
//                         classSection = dr["ClassSection"].ToString(),
//                         fatherName = dr["FatherName"].ToString(),
//                         category = dr["CategoryName"].ToString(),
//                         status = dr["Status"].ToString(),
//                         session = dr["session"].ToString(),
//                         SessionID = Convert.ToInt32(dr["SessionID"]),
//                         ClassName = dr["ClassName"].ToString(),
//                         SectionName = dr["SectionName"].ToString(),
//                         StreamName = dr["StreamName"].ToString(),
//                         photo = ""
//                     });
//                 }
//             }

//             return Json(list);
//         }

//         [HttpGet]
//         public IActionResult GetStudentInvoicesJson(int studentId)
//         {
//             var dal = new FeesDal();
//             var invoices = dal.GetInstallmentInvoices(studentId);

//             return Json(invoices);
//         }
//         [HttpGet]
//         public IActionResult GetfeeSummary(int studentId)
//         {
//             var dal = new FeesDal();
//             DataTable dt = new DataTable();
//             dt = dal.GetfeeSummary(studentId);

//             return Json(JsonConvert.SerializeObject(dt));
//         }
//         [HttpGet]

//         public IActionResult GetFeeHeadsByPolicyType(int policyTypeId, int schoolId)
//         {
//             var dal = new FeesDal();
//             var data = dal.GetHeadDetailList(policyTypeId);
//             return Json(data);
//         }

//         [HttpGet]
//         public IActionResult GetStudentsByClassSectionSession(int? classId, int? sectionId, int? sessionId)
//         {
//             var dal = new FeesDal();
//             DataSet ds = dal.GetStudentsByClassSectionSession(classId, sectionId, sessionId);

//             if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
//                 return Json(new List<object>());

//             var list = ds.Tables[0].AsEnumerable().Select(dr => new
//             {
//                 StudentId = dr["StudentId"],
//                 StudentName = dr["StudentName"].ToString(),
//                 AdmissionNo = dr["AdmissionNumber"].ToString(),
//                 ClassName = dr["ClassName"].ToString(),
//                 ClassId = dr["classId"].ToString(),

//             }).ToList();

//             return Json(list);
//         }
//         [HttpGet]
//         public JsonResult GetInvoicewisehead(int invoiceId)
//         {
//             var dal = new FeesDal();

//             var policyList = dal.GetGetInvoicewiseheadId("Invoicewisehead", invoiceId);

//             if (policyList == null || policyList.Count == 0)
//             {
//                 return Json(new { success = false, message = "Policy not found." });
//             }

//             return Json(new
//             {
//                 success = true,
//                 data = policyList
//             });
//         }
//         [HttpPost]
//         public JsonResult PaySelectedInvoices([FromBody] PaySelectedInvoicesVM model)
//         {
//             var userId = User?.Identity?.Name ?? "0";

//             var dal = new FeesDal();
//             if (model == null)
//                 return Json(new { success = false, message = "Model is null" });

//             if (model.InvoiceList == null || !model.InvoiceList.Any())
//                 return Json(new { success = false, message = "No invoices received" });

//             string sqlMessage = "";
//             sqlMessage = dal.PaySelectedInvoices(
//                model.StudentId,
//                userId,
//                model.TotalDueAmount,
//                model.InvoiceList, model
//            );
//             return Json(new
//             {
//                 success = true,
//                 message = sqlMessage
//             });
//         }
//         public string GetReceipt(string receiptNo)
//         {
//             var dal = new FeesDal();
//             DataTable dt = new DataTable();
//             dt = dal.GetReceiptData(receiptNo);
//             if (dt.Rows.Count == 0)
//                 return null;
//             string json = JsonConvert.SerializeObject(dt);
//             return json;
//         }
//         public string PrintInvoice(int invoiceId)
//         {
//             var dal = new FeesDal();
//             DataTable dt = new DataTable();
//             dt = dal.GetPrintInvoice(invoiceId);
//             if (dt.Rows.Count == 0)
//                 return null;
//             string json = JsonConvert.SerializeObject(dt);
//             return json;
//         }
//         [HttpPost]
//         public IActionResult SaveWaiveOff([FromBody] InvoiceWaiveOffSaveVM model)
//         {
//             var dal = new FeesDal();
//             var userId = User?.Identity?.Name ?? "0";

//             dal.SaveWaiveOff(model.Items, userId);

//             return Ok(new { status = true, message = "Saved successfully" });
//         }
//         [HttpGet]
//         public IActionResult GetPreviousReceipts(int studentId)
//         {
//             var dal = new FeesDal();
//             DataTable dt = dal.GetPreviousReceipts(studentId);

//             if (dt == null || dt.Rows.Count == 0)
//                 return Ok(new List<object>());

//             return Ok(dt);
//         }
//         [HttpGet]
//         public IActionResult GetConcessionPolicies(int studentid)
//         {
//             var dal = new FeesDal();
//             DataSet dt = new DataSet();
//             dt = dal.GetConcessionPolicies(studentid);

//             return Json(JsonConvert.SerializeObject(dt));
//         }
//         [HttpPost]
//         public IActionResult SaveConcessionMapping(
//     int StudentId,
//     int ConcessionPolicyId,
//     int AcademicYearId)
//         {
//             var dal = new ERPSolutions.DAL.FeesDal();
//             var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "system";

//             try
//             {

//                 int concessionPolicyId = dal.SaveConcessionMapping(StudentId, ConcessionPolicyId, AcademicYearId, userId);
//                 return Json(new { success = true, message = "Concession saved successfully" });
//             }
//             catch (Exception ex)
//             {
//                 return Json(new
//                 {
//                     success = false,
//                     message = ex.Message
//                 });
//             }
//         }


//         /////////////////////**************ApplyConcessionPolicy********////////////////

//         [HttpGet]
//         public async Task<IActionResult> ApplyConcessionPolicy()
//         {
//             var dal = new FeesDal();
//             var list = await dal.GetStudentConcessionsAsync();
//             var model = new ConcessionViewModel
//             {
//                 SecList = GetSecList()?.ToList() ?? new List<SectionMaster>(),
//                 Sessions = GetSessionList()?.ToList() ?? new List<SessionMaster>(),
//                 Streams = GetStreamList()?.ToList() ?? new List<Streams>(),
//                 Concessions = list,
//                 NewConcession = new StudentConcession()
//             };

//             return View("_AppliedConcessions", model);

//         }

//         [HttpGet]
//         public IActionResult GetStudentDetailByClassSectionSession(int? classId, int? sectionId, int? sessionId,int? StreamId)
//         {
//             var dal = new FeesDal();
//             DataSet ds = dal.GetStudentDetailByClassSectionSession(classId, sectionId, sessionId, StreamId);

//             if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
//                 return Json(new List<object>());
//             var list = new List<object>();

//             if (ds != null && ds.Tables.Count > 0)
//             {

//                 foreach (DataRow dr in ds.Tables[0].Rows)
//             {
//                 list.Add(new
//                 {
//                     studentId = dr.Field<int>("StudentId"),
//                     studentName = dr.Field<string>("StudentName") ?? "",
//                     admissionNo = dr.Field<string>("AdmissionNumber") ?? "",
//                     className = dr.Field<string>("Class") ?? "",
//                     section = dr.Field<string>("Section") ?? "",
//                     session = dr.Field<string>("Session") ?? "",
//                     photo = ""
//                 });
//                 }
//             }


//             return Json(list);
//         }

//         [HttpPost]
//         [ValidateAntiForgeryToken]
//         public IActionResult Apply([FromForm] int[] SelectedStudentIds, [FromForm] int SelectedPolicyId, [FromForm] int SessionId)
//         {
            
//             try
//             {
//                 var dal = new FeesDal();
//                 var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "system";

//                 int appliedCount = 0;

//                 foreach (var studentId in SelectedStudentIds)
//                 {
//                     dal.SaveConcessionMapping(studentId, SelectedPolicyId, SessionId, userId);
//                     appliedCount++;
//                 }

//                 TempData["Successmsg"] = $"{appliedCount} concession(s) applied successfully.";
//             }
//             catch (Exception ex)
//             {
//                 TempData["Errormsg"] = "Failed to apply concessions: " + ex.Message;
//             }

//             return RedirectToAction("ApplyConcessionPolicy");
//         }

//         [HttpPost]
//         [ValidateAntiForgeryToken]
//         public JsonResult DeactivateConcession(int studentId, int policyId, DateTime? removedDate, string remark)
//         {
//             try
//             {
//                 var dal = new FeesDal();
//                 var userId = User?.Identity?.Name ?? "0";
//                 var dateToUse = removedDate ?? DateTime.UtcNow;

//                 int result = dal.DeactivateStudentConcession(studentId, policyId, dateToUse, remark, userId);

//                 if (result >= 0)
//                     return Json(new { success = true, message = "Concession deactivated." });

//                 return Json(new { success = false, message = "Deactivate returned no rows." });
//             }
//             catch (Exception ex)
//             {
//                 return Json(new { success = false, message = ex.Message });
//             }
//         }

//         [HttpGet]
//         public IActionResult GetConcessionPolicy(int id)
//         {
//             try
//             {
//                 var dal = new FeesDal();
//                DataTable dt = dal.GetConcessionPolicyDetail(id);

//                 if (dt == null || dt.Rows.Count == 0)
//                     return Ok(new List<object>());

//                 return Json(JsonConvert.SerializeObject(dt));

//             }
//             catch (Exception ex)
//             {
//                 return Json(new { success = false, message = ex.Message });
//             }
//         }


//         [HttpGet]
//         public async Task<IActionResult> waveoff()
//         {
//             var dal = new FeesDal();
//             var list = await dal.GetWaveoffAsync();
//             var model = new waveofViewModel
//             {
//                 Sessions = GetSessionList()?.ToList() ?? new List<SessionMaster>(),

//                 Concessions = list,
//             };

//             return View("Waveoff", model);

//         }

//         [HttpGet]
//         public IActionResult GetWaveDetailByClassSectionSession(int sessionId, int Studentid)
//         {
//             var dal = new FeesDal();
//             DataTable dt = dal.GetWaveDetailByClassSectionSession(sessionId, Studentid);

//             if (dt == null || dt.Rows.Count == 0)
//                 return Ok(new List<object>());

//             return Json(JsonConvert.SerializeObject(dt));
//         }
//         [HttpPost]
//         public IActionResult SaveWaveOff([FromBody] List<WaveOffSaveVM> model)
//         {
//             var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "system";

//             var dal = new FeesDal();
//             dal.SaveWaveOff(model, userId);
//             TempData["Successmsg"] = "Saved successfully";
//             return Ok("Success");

//         }
//         [HttpPost]
//         public IActionResult CancelWaveOff(int waveId)
//         {
//             try
//             {
//                 FeesDal dal = new FeesDal();
//                 dal.CancelWaveOff(waveId);

//                 return Ok("Wave Off Cancelled Successfully");
//             }
//             catch (Exception ex)
//             {
//                 return BadRequest(ex.Message);
//             }
//         }

//         [HttpGet]
//         public async Task<IActionResult> CancelFeeReceipt()
//         {
//             var dal = new FeesDal();
//             List<StudentReceiptVM> list = await dal.GetCancelFeeReceiptAsync();


//             return View("CancelFeeReceipt", list);

//         }
//         [HttpGet]
//         public IActionResult CancelAutoComplete(string term)
//         {
//             var dal = new FeesDal();
//             DataSet ds = dal.GetCancelRecAutoComplete(term, "CancelAutocomplete");

//             var list = new List<object>();

//             if (ds != null && ds.Tables.Count > 0)
//             {
//                 foreach (DataRow dr in ds.Tables[0].Rows)
//                 {
//                     list.Add(new
//                     {
//                         studentId = Convert.ToInt32(dr["StudentId"]),
//                         studentName = dr["StudentName"].ToString(),
//                         admissionNo = dr["AdmissionNumber"].ToString(),
//                         fatherName = dr["FatherName"].ToString(),
//                         category = dr["CategoryName"].ToString(),
//                         status = dr["Status"].ToString(),
//                         session = dr["session"].ToString(),
//                         ClassName = dr["ClassName"].ToString(),
//                         SectionName = dr["SectionName"].ToString(),
//                         StreamName = dr["StreamName"].ToString(),
//                         photo = "",
//                         FeeReceiptNo = dr["FeeReceiptNo"].ToString(),
//                         ReceiptDate = dr["ReceiptDate"].ToString(),
//                         classSection = dr["ClassSection"].ToString(),

//                     });
//                 }
//             }

//             return Json(list);
//         }

//         [HttpPost]
//         public IActionResult SaveCancelFeeReceipt([FromBody] ERPSolutions.Models.CancelFeeReceiptRequest model)
//         {
//             try
//             {
//                 if (model == null || model.Students == null || !model.Students.Any())
//                     return Json(new { success = false, message = "No students received." });

//                 var dal = new FeesDal();
//                 var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
//                              ?? User?.Identity?.Name ?? "system";

//                 int affected = dal.SaveCancelFeeReceipt(model.Students, model.Remark, userId);

//                 if (affected > 0)
//                     return Json(new { success = true, message = $"{affected} receipt(s) cancelled." });

//                 return Json(new { success = false, message = "No records updated." });
//             }
//             catch (Exception ex)
//             {
//                 return Json(new { success = false, message = ex.Message });
//             }
//         }


//         // ===================================================
//         // Fees Collection page (grid)
//         // ===================================================

//         /// <summary>
//         /// //// Fees Collection
//         /// </summary>
//         [HttpGet]
//         [CheckPermission]
//         public IActionResult FeesCollection()
//         {
//             var sessions = GetSessionList()?.ToList() ?? new List<SessionMaster>();

//             var model = new FeesCollectionPageVM
//             {
//                 ClassList = GetClassList()?.ToList() ?? new List<ClassFeeMappingVM>(),
//                 SecList = GetSecList()?.ToList() ?? new List<SectionMaster>(),
//                 SessionMasters = sessions,
//                 CurrentSessionId = sessions.FirstOrDefault()?.SessionID ?? 0
//             };

//             return View(model);
//         }

//         [HttpGet]
//         public JsonResult GetFeesCollectionList(int? sessionId, int? classId, int? sectionId, string searchText)
//         {
//             try
//             {
//                 int activeSessionId = sessionId ?? GetSessionList()?.FirstOrDefault()?.SessionID ?? 0;

//                 var dal = new FeesDal();
//                 var list = dal.GetFeesCollectionList(activeSessionId, classId, sectionId, searchText);

//                 return Json(new { success = true, data = list });
//             }
//             catch (Exception ex)
//             {
//                 return Json(new { success = false, message = ex.Message });
//             }












            
//         }


        
//     }







    
// }



using Amazon.S3.Model.Internal.MarshallTransformations;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2010.Excel;
using ERPSolutions.DAL;
using ERPSolutions.Filters;
using ERPSolutions.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.WebPages.Html;
using static ERPSolutions.DAL.HelperDAL;

namespace ERPSolutions.Controllers
{
    public class FeesManagementController : Controller
    {
        private readonly IConfiguration _configuration;
        FeesDal td = new FeesDal();
        HelperDAL hp = new HelperDAL();
        public FeesManagementController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            return View("Feescollection");
        }

        [HttpGet]
        public IActionResult FeeHead()
        {
            return View(new FeeHead());
        }

        [HttpPost]
        public IActionResult FeeHead(FeeHead vm, string FormCommand)
        {
            vm.HeadCategories = GetHeadCategories();
            vm.HeadTypes = GetHeadTypes();

            if (!ModelState.IsValid)
            {
                TempData["Errormsg"] = "Please fix validation errors.";
                return View(vm);
            }

            var mode = FormCommand == "Update" ? "Update" : "Create";
            var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "system";
            var schoolId = 1;

            // Auto-assign PriorityNo based on fee type name
            var name = (vm.HeadName ?? "").Trim().ToLower();
            if (name.Contains("registration")) vm.PriorityNo = 1;
            else if (name.Contains("admission")) vm.PriorityNo = 2;
            else if (name.Contains("tuition") || name.Contains("tution")) vm.PriorityNo = 3;
            else if (name.Contains("examination") || name.Contains("exam")) vm.PriorityNo = 4;
            else if (name.Contains("transport")) vm.PriorityNo = 5;
            else if (name.Contains("hostel")) vm.PriorityNo = 6;
            else if (name.Contains("sport")) vm.PriorityNo = 99;
            else vm.PriorityNo = 7;

            string errorMsg;
            int result = td.SaveFeeHead(vm, mode, userId, schoolId, out errorMsg);

            if (result > 0)
            {
                TempData["Successmsg"] = "Fee head " + mode + " successfully.";
                return RedirectToAction("FeeHead");
            }
            else
            {
                TempData["Errormsg"] = "Save failed: " + errorMsg;
                return View(vm);
            }
        }
        private IEnumerable<HeadCategoriesList> GetHeadCategories()
        {
            var list = new List<HeadCategoriesList>();
            DataTable dt = td.GetHeadCategories("GetHeadCategories");
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new HeadCategoriesList
                    {
                        CategoryId = Convert.ToInt32(r["CategoryId"]),
                        CategoryName = r["CategoryName"].ToString()
                    });
                }
            }
            return list;
        }
        private IEnumerable<PolicyTypeMaster> GetPolicyType()
        {
            var list = new List<PolicyTypeMaster>();
            DataTable dt = td.GetDropdownlist("PolicyType");
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new PolicyTypeMaster
                    {
                        PolicyTypeId = Convert.ToInt32(r["PolicyTypeId"]),
                        PolicyTypeName = r["PolicyTypeName"].ToString()
                    });
                }
            }
            return list;
        }

        private IEnumerable<HeadTypeList> GetHeadTypes()
        {
            var list = new List<HeadTypeList>();
            DataTable dt = td.GetHeadTypes("GetHeadTypes");
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new HeadTypeList
                    {
                        TypeId = Convert.ToInt32(r["TypeId"]),
                        TypeName = r["TypeName"].ToString()
                    });
                }
            }
            return list;
        }

        private IEnumerable<InstallmentTypeList> GetInstallmentTypeList()
        {
            var list = new List<InstallmentTypeList>();
            DataTable dt = td.GetDropdownlist("InstallmentType");
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new InstallmentTypeList
                    {
                        InstallmentTypeId = Convert.ToInt32(r["InstallmentTypeId"]),
                        InstallmentTypeName = r["InstallmentTypeName"].ToString()
                    });
                }
            }
            return list;
        }
        private IEnumerable<Paymode> GetPaymodeList()
        {
            var list = new List<Paymode>();
            DataTable dt = td.GetDropdownlist("Paymode");
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new Paymode
                    {
                        ID = Convert.ToInt32(r["id"]),
                        PaymentType = r["PaymentType"].ToString()
                    });
                }
            }
            return list;
        }
        private IEnumerable<Streams> GetStreamList()
        {
            var list = new List<Streams>();
            DataTable dt = td.GetDropdownlist("Stream");
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new Streams
                    {
                        streamId = Convert.ToInt32(r["streamId"]),
                        StreamName = r["StreamName"].ToString()
                    });
                }
            }
            return list;
        }
        private IEnumerable<AdmCategory> GetAdmissionCategoryeList()
        {
            var list = new List<AdmCategory>();
            DataTable dt = td.GetDropdownlist("AdmissionCategory");
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new AdmCategory
                    {
                        CategoryID = Convert.ToInt32(r["CategoryID"]),
                        CategoryName = r["CategoryName"].ToString()
                    });
                }
            }
            return list;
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
        private IEnumerable<SchoolMaster> GetSchoolList()
        {
            var list = new List<SchoolMaster>();
            DataTable dt = td.GetDropdownlist("School");
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new SchoolMaster
                    {
                        SchoolId = Convert.ToInt32(r["schoolid"]),
                        SchoolName = r["SchoolName"].ToString()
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


        [HttpGet]
        public JsonResult GetWingsBySchool(int schoolId)
        {
            DataTable dt = td.GetDropdownlist("Wing", 0, schoolId);

            var list = new List<object>();
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new wing
                    {
                        wingId = Convert.ToInt32(r["id"]),
                        WingName = r["wingName"]?.ToString(),

                    });
                }
            }

            return Json(new { success = true, data = list });
        }


        [HttpGet]
        public JsonResult GetFeeStructureListAjax(int? sessionId, int? SchoolId)
        {
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity?.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim?.Value ?? "";
                int SchoolID = hp.getSchoolId(userid);

                DataTable dt = td.GetDropdownlist("FeeStructure", sessionId, SchoolId);

                var list = new List<object>();
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow r in dt.Rows)
                    {
                        list.Add(new FeeStructure
                        {
                            FeeStructureId = Convert.ToInt32(r["StructureId"]),
                            StructureName = r["StructureName"]?.ToString(),

                        });
                    }
                }

                return Json(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        private IEnumerable<FeeTypesMaster> GetFeeTypeList()
        {
            var list = new List<FeeTypesMaster>();
            DataTable dt = td.GetDropdownlist("FeeType");
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new FeeTypesMaster
                    {
                        FeeTypeId = Convert.ToInt32(r["FeeTypeId"]),
                        FeeTypeName = r["FeeTypeName"].ToString()
                    });
                }
            }
            return list;
        }

        // Reuses the SAME stored procedure (FeesHead_Crud) that the working
        // Fee Head Master listing page already uses, instead of the
        // Fee_Dropdownlist SP (which had no matching @Mode='FeeHead' data).
        private IEnumerable<FeeHeadMaster> GetFeeHeadList()
        {
            var list = new List<FeeHeadMaster>();
            // Fee heads/types are SHARED master data (same for every school, never session-filtered)
            DataTable dt = td.FeeHead_Crud_Query("List", null);
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new FeeHeadMaster
                    {
                        FeeHeadId = Convert.ToInt32(r["HeadId"]),
                        FeeHead = r["HeadName"].ToString()
                    });
                }
            }
            return list;
        }

        // NEW: single shared helper — resolves the current active academic
        // session the SAME way everywhere (latest SessionID). Used by the
        // Fee Type wizard Save/Update/List/Edit/Delete flows so they never
        // drift out of sync with each other again.
        private int GetActiveSessionId()
        {
            return GetSessionList()?
                .OrderByDescending(s => s.SessionID)
                .FirstOrDefault()?.SessionID ?? 0;
        }

        public JsonResult GetFeeHeads()
        {
            DataTable dt = new DataTable();
            dt = td.FeeHead_Crud_Query("List", null);
            // Sort by PriorityNo ascending so display order is automatic
            if (dt != null && dt.Columns.Contains("PriorityNo"))
            {
                dt.DefaultView.Sort = "PriorityNo ASC, HeadId ASC";
                dt = dt.DefaultView.ToTable();
            }
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult GetFeeHead(int id)
        {
            DataTable dt = new DataTable();
            dt = td.FeeHead_Crud_Query("Get", null, id);
            return Json(JsonConvert.SerializeObject(dt));
        }


        public int DeleteFeeHead(int id)
        {
            int result = -1;
            try
            {
                result = td.DeleteFeeHead(id);

                if (result > 0)
                {
                    TempData["Successmsg"] = "Delete Record succeessFully";

                }
                else
                {
                    TempData["Errormsg"] = "something went Wrong";
                }
            }
            catch (Exception err)
            {
                Console.WriteLine(err);
            }

            return result;
        }

        /// <summary>
        /// //// Fee Type
        /// </summary>
        /// <returns></returns>
        // [HttpGet]
        // [CheckPermission]
        // public IActionResult FeeType()
        // {
        //     var model = new FeeType();
        //     model.SessionMasters = GetSessionList();
        //     model.InstallmentTypeLists = GetInstallmentTypeList();
        //     model.Installments = new List<FeeTypeInstallment>();

        //     // "Select fee type" dropdown ab Fee Heads dikhayega (Registration, Tuition, etc.)
        //     model.FeeTypeMasterList = GetFeeHeadList()
        //         .Select(h => new FeeTypesMaster
        //         {
        //             FeeTypeId = h.FeeHeadId,
        //             FeeTypeName = h.FeeHead
        //         });

        //     // Step 3 "Applicable classes" ke liye
        //     model.ClassMasterList = GetClassList();

        //     return View(model);
        // }



        [HttpGet]
[CheckPermission]
public IActionResult FeeType()
{
    var model = new FeeType();
    model.SessionMasters = GetSessionList();
    model.AcademicSessionId = GetActiveSessionId();   // NEW: default selection
    model.InstallmentTypeLists = GetInstallmentTypeList();
    model.Installments = new List<FeeTypeInstallment>();

    model.FeeTypeMasterList = GetFeeHeadList()
        .Select(h => new FeeTypesMaster
        {
            FeeTypeId = h.FeeHeadId,
            FeeTypeName = h.FeeHead
        });

    model.ClassMasterList = GetClassList();

    return View(model);
}


public JsonResult GetFeeType(int? sessionId)
{
    int activeSessionId = sessionId ?? GetActiveSessionId();   // CHANGED

    DataTable dt = td.GetFeeTypeWizardList(activeSessionId, GetCurrentSchoolId());   // CHANGED

    var classMap = GetClassList()?
        .ToDictionary(c => c.ClassId, c => c.ClassName)
        ?? new Dictionary<int, string>();

    if (dt.Columns.Contains("ClassId"))
    {
        if (!dt.Columns.Contains("ClassName"))
            dt.Columns.Add("ClassName", typeof(string));

        foreach (DataRow row in dt.Rows)
        {
            int classId = row["ClassId"] == DBNull.Value ? 0 : Convert.ToInt32(row["ClassId"]);
            row["ClassName"] = classMap.TryGetValue(classId, out var cName) ? cName : "";
        }
    }

    var headMap = GetFeeHeadList()?
        .ToDictionary(h => h.FeeHeadId, h => h.FeeHead)
        ?? new Dictionary<int, string>();

    if (dt.Columns.Contains("FeeTypeId") && dt.Columns.Contains("FeeTypeName"))
    {
        foreach (DataRow row in dt.Rows)
        {
            var existing = row["FeeTypeName"] == DBNull.Value ? null : row["FeeTypeName"].ToString();
            if (string.IsNullOrWhiteSpace(existing))
            {
                int feeTypeId = row["FeeTypeId"] == DBNull.Value ? 0 : Convert.ToInt32(row["FeeTypeId"]);
                row["FeeTypeName"] = headMap.TryGetValue(feeTypeId, out var fName) ? fName : "";
            }
        }
    }

    return Json(JsonConvert.SerializeObject(dt));
}
        // ===================================================
        // Single FeeType+Class row lookup used by Edit.
        // Re-uses the same wizard List SP output (GetFeeTypeWizardList) and
        // just filters down to the row that matches — no new SP mode needed.
        // Also derives which months have a value > 0 and the (first non-zero)
        // amount, so the edit form's month-buttons/amount can be pre-filled.
        //
        // FIX: now passes the active AcademicSessionId into GetFeeTypeWizardList(),
        // same as GetFeeType() above. This was the actual cause of "wrong months
        // getting checked on Edit" — without the session filter, months from a
        // different academic session (same FeeType+Class) were being merged into
        // this row by the SP's GROUP BY, and this method would then pick them up
        // as if they belonged to the current session's row.
        // ===================================================
  

  [HttpGet]
public JsonResult GetFeeTypeWizardById(int feeTypeId, int classId, int? academicSessionId)
{
    try
    {
        int sessionId = academicSessionId ?? GetActiveSessionId();   // CHANGED

        DataTable dt = td.GetFeeTypeWizardList(sessionId, GetCurrentSchoolId());

        var monthCols = new[] { "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC", "JAN", "FEB", "MAR" };
        var monthNumbers = new Dictionary<string, int>
        {
            {"APR",4},{"MAY",5},{"JUN",6},{"JUL",7},{"AUG",8},{"SEP",9},
            {"OCT",10},{"NOV",11},{"DEC",12},{"JAN",1},{"FEB",2},{"MAR",3}
        };

        DataRow match = dt.AsEnumerable().FirstOrDefault(r =>
            r["FeeTypeId"] != DBNull.Value && r["ClassId"] != DBNull.Value &&
            Convert.ToInt32(r["FeeTypeId"]) == feeTypeId &&
            Convert.ToInt32(r["ClassId"]) == classId);

        if (match == null)
            return Json(new { success = false, message = "Record not found" });

        decimal amount = 0;
        var months = new List<int>();
        foreach (var col in monthCols)
        {
            if (match.Table.Columns.Contains(col) && match[col] != DBNull.Value)
            {
                var val = Convert.ToDecimal(match[col]);
                if (val > 0)
                {
                    months.Add(monthNumbers[col]);
                    if (amount == 0) amount = val;
                }
            }
        }

        return Json(new
        {
            success = true,
            data = new
            {
                feeTypeId = feeTypeId,
                classId = classId,
                amount = amount,
                months = months,
                academicSessionId = sessionId
            }
        });
    }
    catch (Exception ex)
    {
        return Json(new { success = false, message = ex.Message });
    }
}
        // ===================================================
        // Deletes ONE FeeType+Class row from the wizard grid.
        // Calls FeeStructure_Wizard_CRUD @Mode='DeleteRow'.
        // The SP also matches on AcademicSessionId in its WHERE clause,
        // so this accepts (and passes through) academicSessionId. If the
        // caller doesn't send one, it falls back to the same active-session
        // resolution used everywhere else in this controller (GetActiveSessionId).
        // ===================================================
        [HttpPost]
        public JsonResult DeleteFeeTypeWizard(int feeTypeId, int classId, int? academicSessionId)
        {
            try
            {
                int sessionId = academicSessionId ?? GetActiveSessionId();

                if (sessionId == 0)
                    return Json(new { success = false, message = "Active academic session not found." });

                string errorMsg;
                int result = td.DeleteFeeTypeWizardRow(feeTypeId, classId, sessionId, GetCurrentSchoolId(), out errorMsg);

                if (result > 0)
                    return Json(new { success = true });

                return Json(new { success = false, message = string.IsNullOrEmpty(errorMsg) ? "Delete failed" : errorMsg });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        public JsonResult GetFeeTypeById(int id)
        {

            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = hp.getSchoolId(userid);
            DataTable dt = new DataTable();
            dt = td.GetFeeTypeDetail("GETBYID", SchoolID, id);
            return Json(JsonConvert.SerializeObject(dt));
        }

        [HttpGet]
        public JsonResult GetInstallmentsForType(int installmentTypeId, int FeeTypeId)
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = hp.getSchoolId(userid);
            DataTable dt = new DataTable();
            dt = td.GetInstallmentsForType("TypeWiseInstallment", SchoolID, installmentTypeId, FeeTypeId);
            return Json(JsonConvert.SerializeObject(dt));
        }

        // ===================================================
        // POST FeeType — WIZARD VERSION
        // The view (FeeType.cshtml) posts: FeeAmounts[], SelectedMonths[],
        // SelectedClasses[] — NOT FeeTypeName/AcademicSessionId/InstallmentTypeId
        // (those belonged to the old single-fee-type form). This action
        // validates + saves using the wizard shape via SaveFeeTypeWizard().
        // ===================================================
     
     [HttpPost]
public IActionResult FeeType(FeeType model, string FormCommand)
{
    model.SessionMasters = GetSessionList();
    model.InstallmentTypeLists = GetInstallmentTypeList();
    model.FeeTypeMasterList = GetFeeHeadList()
        .Select(h => new FeeTypesMaster
        {
            FeeTypeId = h.FeeHeadId,
            FeeTypeName = h.FeeHead
        });
    model.ClassMasterList = GetClassList();

    // Ye do fields ab bhi wizard mein use nahi hote
    ModelState.Remove(nameof(model.FeeTypeName));
    ModelState.Remove(nameof(model.InstallmentTypeId));
    // NOTE: AcademicSessionId ModelState se REMOVE nahi karna — ab ye real,
    // user-selected field hai (Step 0 dropdown se aata hai)

    if (model.FeeAmounts == null || !model.FeeAmounts.Any(x => x.FeeTypeId.HasValue && x.Amount.HasValue))
    {
        TempData["Errormsg"] = "Please select at least one fee type with an amount.";
        return View(model);
    }
    if (model.SelectedMonths == null || !model.SelectedMonths.Any())
    {
        TempData["Errormsg"] = "Please select at least one month.";
        return View(model);
    }
    if (model.SelectedClasses == null || !model.SelectedClasses.Any())
    {
        TempData["Errormsg"] = "Please select at least one applicable class.";
        return View(model);
    }

    // CHANGED: ab silently latest session assign nahi hoga — user se hi lena hai
    if (!model.AcademicSessionId.HasValue || model.AcademicSessionId.Value == 0)
    {
        TempData["Errormsg"] = "Please select an academic session.";
        return View(model);
    }

    try
    {
        var dal = new ERPSolutions.DAL.FeesDal();
        var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                     ?? User?.Identity?.Name ?? "system";

        var claimsIdentityForSchool = (ClaimsIdentity)this.User.Identity;
        var emailClaimForSchool = claimsIdentityForSchool?.FindFirst(System.Security.Claims.ClaimTypes.Email);
        string useridForSchool = emailClaimForSchool?.Value ?? "";
        int schoolId = hp.getSchoolId(useridForSchool);

        var mode = FormCommand == "Update" ? "Update" : "Save";

        string errorMsg;
        int result = dal.SaveFeeTypeWizard(model, mode, userId, schoolId, out errorMsg);

        if (result > 0)
        {
            TempData["Successmsg"] = mode == "Update" ? "Updated successfully" : "Saved successfully";
        }
        else
        {
            TempData["Errormsg"] = (mode == "Update" ? "Update failed: " : "Save failed: ") + errorMsg;
            return View(model);
        }
    }
    catch (Exception ex)
    {
        TempData["Errormsg"] = "Operation failed: " + ex.Message;
        return View(model);
    }

    return RedirectToAction("FeeType");
}


        public int DeleteFeeType(int id)
        {
            int result = -1;
            try
            {
                result = td.DeleteFeeType(id);

                if (result > 0)
                {
                    TempData["Successmsg"] = "Delete Record succeessFully";

                }
                else
                {
                    TempData["Errormsg"] = "something went Wrong";
                }
            }
            catch (Exception err)
            {
                Console.WriteLine(err);
            }

            return result;
        }


        [HttpGet]
        public IActionResult GetFeeTypeForView(int feeTypeId)
        {
            var dt = td.GetFeeTypeViewData("View", feeTypeId);

            var result = new
            {
                session = dt.Rows[0]["SessionName"],
                feeTypeName = dt.Rows[0]["FeeTypeName"],
                installmentType = dt.Rows[0]["InstallmentType"],
                installments = dt.AsEnumerable().Select(x => new
                {
                    InstallmentName = x["InstallName"],
                    DueDate = x["DueDate"] == DBNull.Value ? "-" : Convert.ToDateTime(x["DueDate"]).ToString("dd-MMM-yyyy"),
                    InvoiceDate = x["InvoiceDate"] == DBNull.Value ? "-" : Convert.ToDateTime(x["InvoiceDate"]).ToString("dd-MMM-yyyy")
                }).ToList()
            };

            return Json(result);
        }


        /// <summary>
        /// ////////////Structure //////////////////////////////////////
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission]
        public IActionResult FeeStructure()
        {

            var model = new FeeStructure();
            model.SessionMasters = GetSessionList();
            model.Schools = GetSchoolList();
            model.FeeTypes = GetFeeTypeList();
            model.FeeHeads = GetFeeHeadList();
            return View(model);
        }
        [HttpGet]
        public JsonResult GetInstallmentsForAll(int feeTypeId, int structureId)
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = hp.getSchoolId(userid);
            DataTable dt = new DataTable();


            dt = td.GetInstallmentByFeeTypeID("Installment", feeTypeId, structureId);
            return Json(JsonConvert.SerializeObject(dt));
        }
        [HttpGet]
        public JsonResult GetInstallments(int feeTypeId, int structureId)
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = hp.getSchoolId(userid);
            DataTable dt = new DataTable();


            dt = td.GetInstallmentByFeeTypeID("Installmentddl", feeTypeId, structureId);
            return Json(JsonConvert.SerializeObject(dt));
        }


        [HttpPost]
        public IActionResult SaveFeeStructure(FeeStructure model, string FormCommand, [FromForm] string FeeInstallAmountJson)
        {
            if (model.FeeTypeId == 0 || model.FeeHeadId == 0)
            {
                ModelState.AddModelError("", "Fee Type and Fee Head required");
                return View(model);
            }
            if (!string.IsNullOrWhiteSpace(FeeInstallAmountJson))
            {
                try
                {
                    var items = JsonConvert.DeserializeObject<List<ERPSolutions.Models.FeeInstallAmountVM>>(FeeInstallAmountJson);
                    model.FeeInstallAmount = items;
                }
                catch (Exception ex)
                {
                    TempData["Errormsg"] = "Invalid fee items: " + ex.Message;
                    return View(model);
                }
            }
            var dal = new ERPSolutions.DAL.FeesDal();
            var userId = User?.Identity?.Name ?? "system";

            try
            {
                if (FormCommand == "Save" && model.FeeInstallAmount != null)
                {
                    foreach (var item in model.FeeInstallAmount)
                    {
                        if (item.InstallmentIds != null && item.Amounts != null)
                        {
                            for (int i = 0; i < item.InstallmentIds.Count; i++)
                            {
                                dal.ExecuteSave(
                                    model,
                                    item.InstallmentIds[i],
                                    item.Amounts[i],
                                    item.FeeHeadId[i],
                                    item.FeeStructureDetailIds[i],
                                    userId, "Create"
                                );
                            }
                        }


                    }

                    TempData["Successmsg"] = "Saved successfully";
                }
                else if (FormCommand == "Update" && model.FeeInstallAmount != null)
                {

                    foreach (var item in model.FeeInstallAmount)
                    {
                        if (item.InstallmentIds != null && item.Amounts != null)
                        {
                            for (int i = 0; i < item.InstallmentIds.Count; i++)
                            {
                                dal.ExecuteSave(
                                    model,
                                    item.InstallmentIds[i],
                                    item.Amounts[i],
                                    item.FeeHeadId[i], item.FeeStructureDetailIds[i],
                                    userId,
                                    "Update"
                                );
                            }
                        }

                    }

                    TempData["Successmsg"] = "Updated successfully";
                }
            }
            catch (Exception ex)
            {
                TempData["Errormsg"] = "Operation failed: " + ex.Message;
            }

            return RedirectToAction("FeeStructure");
        }

        public JsonResult GetFeeStructure()
        {

            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = hp.getSchoolId(userid);
            DataTable dt = new DataTable();
            dt = td.GetFeeStructureDetail("List", SchoolID);
            return Json(JsonConvert.SerializeObject(dt));
        }
        public int DeleteStructure(int id)
        {
            int result = -1;
            try
            {
                result = td.DeleteStructure(id);

                if (result > 0)
                {
                    TempData["Successmsg"] = "Delete Record succeessFully";

                }
                else
                {
                    TempData["Errormsg"] = "something went Wrong";
                }
            }
            catch (Exception err)
            {
                Console.WriteLine(err);
            }

            return result;
        }
        [HttpGet]
        public ActionResult GetFeeStructureDetails(int structureId)
        {


            var dt = td.GetFeeStructureViewData("View", structureId);

            var result = new
            {
                session = dt.Rows[0]["SessionName"],
                school = dt.Rows[0]["SchoolName"],
                structureName = dt.Rows[0]["StructureName"],
                feeType = dt.Rows[0]["FeeTypeName"],
                purpose = dt.Rows[0]["PurposeTypeName"],
                Head = dt.Rows[0]["HeadName"],

                FeeInstallAmount = dt.AsEnumerable().Select(x => new
                {
                    InstallmentName = x["InstallName"],
                    Amount = x["Amount"],
                }).ToList()
            };

            return Json(result);

        }
        public JsonResult GetFeeStructureById(int structureId)
        {

            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = hp.getSchoolId(userid);
            DataTable dt = new DataTable();
            dt = td.GetFeeStructureDetailById("GETBYID", SchoolID, structureId);
            return Json(JsonConvert.SerializeObject(dt));
        }
        /// <summary>
        /// ////////////////////////FeeStructureMapping/////////////////////////////
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission]
        public IActionResult FeeStructureMapping()
        {
            var dal = new FeesDal();
            var model = new FeeStructureAssignmentVM
            {
                AssignmentList = dal.GetAssignmentGrid("view") ?? new List<FeeStructureAssignmentGridVM>(),
                Schools = GetSchoolList()?.ToList() ?? new List<SchoolMaster>(),
                SessionMasters = GetSessionList()?.ToList() ?? new List<SessionMaster>(),
                Stream = GetStreamList()?.ToList() ?? new List<Streams>(),

                AdmissionCategory = GetAdmissionCategoryeList()?.ToList() ?? new List<AdmCategory>(),
                ClassList = GetClassList()?.ToList() ?? new List<ClassFeeMappingVM>()
            };

            return View(model);
        }



        [HttpPost]
        //[ValidateAntiForgeryToken]
        public IActionResult SaveFeeStructureAssignment(
    FeeStructureAssignmentVM model,
    string FormCommand)
        {
            var dal = new ERPSolutions.DAL.FeesDal();
            var userId = User?.Identity?.Name ?? "system";

            if (FormCommand == "Assign")
            {
                if (!model.ClassList.Any(x => x.IsForNewStudents || x.IsForOldStudents))
                {
                    TempData["Errormsg"] = "Select at least one class";
                    return View(model);
                }

                int assignmentId = dal.SaveAssignmentHeader(model, "Assign", userId);


                TempData["Successmsg"] = "Fee Structure Assigned Successfully";

            }

            return RedirectToAction("FeeStructureMapping");
        }

        [HttpGet]
        public JsonResult GetAssignmentById(int id)
        {
            var dal = new FeesDal();
            DataTable dt = new DataTable();
            DataSet ds = dal.GetAssignmentById(id);
            dt = ds.Tables[0];
            if (dt == null || dt.Rows.Count == 0)
                return Json(new { success = false, message = "Assignment not found." });

            var assignment = new FeeStructureAssignmentVM
            {
                AssignmentId = Convert.ToInt32(dt.Rows[0]["AssignmentId"]),
                SchoolId = Convert.ToInt32(dt.Rows[0]["SchoolId"]),
                AcademicSessionId = Convert.ToInt32(dt.Rows[0]["AcademicSessionId"]),
                AdmissionCategoryId = Convert.ToInt32(dt.Rows[0]["AdmissionCategoryId"]),
                StreamId = Convert.ToInt32(dt.Rows[0]["StreamId"]),
                WingId = Convert.ToInt32(dt.Rows[0]["WingId"]),
                FeeStructureId = Convert.ToInt32(dt.Rows[0]["FeeStructureId"]),
                ClassList = new List<ClassFeeMappingVM>()
            };

            DataTable classDt = ds.Tables[1];
            if (classDt != null && classDt.Rows.Count > 0)
            {
                foreach (DataRow r in classDt.Rows)
                {
                    assignment.ClassList.Add(new ClassFeeMappingVM
                    {
                        ClassId = Convert.ToInt32(r["ClassId"]),
                        IsForNewStudents = Convert.ToBoolean(r["IsForNewStudents"]),
                        IsForOldStudents = Convert.ToBoolean(r["IsForOldStudents"])
                    });
                }
            }

            return Json(assignment);
        }

        public int DeleteAssignment(int id)
        {
            int result = -1;
            try
            {
                result = td.DeleteAssignment(id);

                if (result > 0)
                {
                    TempData["Successmsg"] = "Delete Record succeessFully";

                }
                else
                {
                    TempData["Errormsg"] = "something went Wrong";
                }
            }
            catch (Exception err)
            {
                Console.WriteLine(err);
            }

            return result;
        }
        ////////////////********** ConcessionPolicy*****
        [HttpGet]
        public IActionResult ConcessionPolicy()
        {
            var dal = new FeesDal();
            var model = new ConcessionPolicyFilter
            {
                PolicyList = dal.GetPolicyGrid("view") ?? new List<ConcessionPolicyItem>(),

                Schools = GetSchoolList()?.ToList() ?? new List<SchoolMaster>(),
                Sessions = GetSessionList()?.ToList() ?? new List<SessionMaster>(),

                PolicyTypes = GetPolicyType()?.ToList() ?? new List<PolicyTypeMaster>(),

            };

            return View(model);
        }

        [HttpPost]
        public IActionResult SaveConcessionPolicy(
    ConcessionPolicyFilter model,
    string FormCommand)
        {
            var dal = new ERPSolutions.DAL.FeesDal();
            var userId = User?.Identity?.Name ?? "0";

            if (FormCommand == "Save")
            {
                DateTime? fromDate = model.FromDate;
                DateTime? toDate = model.ToDate;


                int toMonth = 0;
                int fromMonth = 0;
                if (model.ToDate.HasValue)
                {
                    toMonth = model.ToDate.Value.Month;
                }

                if (model.FromDate.HasValue)
                {
                    fromMonth = model.FromDate.Value.Month;
                }
                var detailList = model.FeeHeadList
                    .Where(x => x.IsSelect)
                    .Select(x => new FeeHeadPolicyVM
                    {
                        FeeHeadID = x.FeeHeadID,
                        FromPercent = x.FromPercent,
                        ToPercent = x.ToPercent,
                        MaxUpToAmount = x.MaxUpToAmount,
                        IsSelect = x.IsSelect,

                        FromMonth = fromMonth,
                        ToMonth = toMonth
                    }).ToList();


                int concessionPolicyId = dal.SaveConcessionPolicy(model, detailList, "Save", userId);

                if (model.ConcessionPolicyId == 0)
                    TempData["Successmsg"] = "Concession Policy Save Successfully";
                else
                    TempData["Successmsg"] = "Concession Policy Update Successfully";
            }

            return RedirectToAction("ConcessionPolicy");
        }

        [HttpGet]
        public JsonResult GetConcessionPolicyById(int id)
        {
            var dal = new FeesDal();

            var policyList = dal.GetPolicyGridById("PolicyById", id);

            if (policyList == null || policyList.Count == 0)
            {
                return Json(new { success = false, message = "Policy not found." });
            }

            return Json(new
            {
                success = true,
                data = policyList
            });
        }
        public int DeletePolicy(int id)
        {
            int result = -1;
            try
            {
                result = td.DeletePolicy(id);


                TempData["Successmsg"] = "Delete Record succeessFully";


            }
            catch (Exception err)
            {
                Console.WriteLine(err);
            }

            return result;
        }
        [HttpGet]
        public IActionResult FilterConcessionPolicy(int? sessionId, int? schoolId, int? policyTypeId, string searchText)
        {
            var dal = new FeesDal();

            var list = dal.GetConcessionPolicyList(
                sessionId,
                schoolId,
                policyTypeId,
                searchText, "Filter"
            );

            return Json(new
            {
                success = true,
                data = list
            });
        }



        /////////////////////**************Fee Receipt********////////////////

        [HttpGet]
        public IActionResult FeeReceipt()
        {
            var dal = new FeesDal();
            var model = new StudentFeeERPViewModel
            {
                SecList = GetSecList()?.ToList() ?? new List<SectionMaster>(),
                Sessions = GetSessionList()?.ToList() ?? new List<SessionMaster>(),
                PaymodeList = GetPaymodeList()?.ToList() ?? new List<Paymode>(),

            };

            return View(model);
        }
        public IActionResult GetStudentById(int studentId, int classId, int sectionId, int sessionId)
        {
            var dal = new FeesDal();
            DataSet ds = dal.GetStudentDetail(studentId, classId, sectionId, sessionId);
            DataTable dt = ds.Tables[0];
            var student = new StudentDetailsModel
            {
                StudentId = Convert.ToInt32(dt.Rows[0]["StudentId"]),
                StudentName = dt.Rows[0]["StudentName"].ToString(),
                AdmissionNo = dt.Rows[0]["AdmissionNumber"].ToString(),
                ClassSection = dt.Rows[0]["ClassSection"].ToString(),
                FatherName = dt.Rows[0]["FatherName"].ToString(),
                Category = dt.Rows[0]["CategoryName"].ToString(),
                Status = dt.Rows[0]["Status"].ToString()

            };
            return Json(student);
        }
        [HttpGet]
        public IActionResult GetStudentDetails(string searchText)
        {
            var dal = new FeesDal();
            DataTable dt = new DataTable();
            DataSet ds = dal.GetsearchStudentDetails(searchText, "Search");
            dt = ds.Tables[0];
            if (dt == null || dt.Rows.Count == 0)
                return Json(new { success = false, message = "Student not found." });

            var assignment = new StudentDetailsModel
            {
                StudentId = Convert.ToInt32(dt.Rows[0]["StudentId"]),
                StudentName = dt.Rows[0]["StudentName"].ToString(),
                AdmissionNo = dt.Rows[0]["AdmissionNumber"].ToString(),
                ClassSection = dt.Rows[0]["ClassSection"].ToString(),
                FatherName = dt.Rows[0]["FatherName"].ToString(),
                Category = dt.Rows[0]["CategoryName"].ToString(),
                Status = dt.Rows[0]["Status"].ToString()

            };
            return Json(assignment);
        }
        [HttpGet]
        public IActionResult StudentAutoComplete(string term)
        {
            var dal = new FeesDal();
            DataSet ds = dal.GetStudentAutoComplete(term, "Autocomplete");

            var list = new List<object>();

            if (ds != null && ds.Tables.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    list.Add(new
                    {
                        studentId = Convert.ToInt32(dr["StudentId"]),
                        studentName = dr["StudentName"].ToString(),
                        admissionNo = dr["AdmissionNumber"].ToString(),
                        classSection = dr["ClassSection"].ToString(),
                        fatherName = dr["FatherName"].ToString(),
                        category = dr["CategoryName"].ToString(),
                        status = dr["Status"].ToString(),
                        session = dr["session"].ToString(),
                        SessionID = Convert.ToInt32(dr["SessionID"]),
                        ClassName = dr["ClassName"].ToString(),
                        SectionName = dr["SectionName"].ToString(),
                        StreamName = dr["StreamName"].ToString(),
                        photo = ""
                    });
                }
            }

            return Json(list);
        }

        [HttpGet]
        public IActionResult GetStudentInvoicesJson(int studentId)
        {
            var dal = new FeesDal();
            var invoices = dal.GetInstallmentInvoices(studentId);

            return Json(invoices);
        }
        [HttpGet]
        public IActionResult GetfeeSummary(int studentId)
        {
            var dal = new FeesDal();
            DataTable dt = new DataTable();
            dt = dal.GetfeeSummary(studentId);

            return Json(JsonConvert.SerializeObject(dt));
        }
        [HttpGet]

        public IActionResult GetFeeHeadsByPolicyType(int policyTypeId, int schoolId)
        {
            var dal = new FeesDal();
            var data = dal.GetHeadDetailList(policyTypeId);
            return Json(data);
        }

        [HttpGet]
        public IActionResult GetStudentsByClassSectionSession(int? classId, int? sectionId, int? sessionId)
        {
            var dal = new FeesDal();
            DataSet ds = dal.GetStudentsByClassSectionSession(classId, sectionId, sessionId);

            if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                return Json(new List<object>());

            var list = ds.Tables[0].AsEnumerable().Select(dr => new
            {
                StudentId = dr["StudentId"],
                StudentName = dr["StudentName"].ToString(),
                AdmissionNo = dr["AdmissionNumber"].ToString(),
                ClassName = dr["ClassName"].ToString(),
                ClassId = dr["classId"].ToString(),

            }).ToList();

            return Json(list);
        }
        [HttpGet]
        public JsonResult GetInvoicewisehead(int invoiceId)
        {
            var dal = new FeesDal();

            var policyList = dal.GetGetInvoicewiseheadId("Invoicewisehead", invoiceId);

            if (policyList == null || policyList.Count == 0)
            {
                return Json(new { success = false, message = "Policy not found." });
            }

            return Json(new
            {
                success = true,
                data = policyList
            });
        }
        [HttpPost]
        public JsonResult PaySelectedInvoices([FromBody] PaySelectedInvoicesVM model)
        {
            var userId = User?.Identity?.Name ?? "0";

            var dal = new FeesDal();
            if (model == null)
                return Json(new { success = false, message = "Model is null" });

            if (model.InvoiceList == null || !model.InvoiceList.Any())
                return Json(new { success = false, message = "No invoices received" });

            string sqlMessage = "";
            sqlMessage = dal.PaySelectedInvoices(
               model.StudentId,
               userId,
               model.TotalDueAmount,
               model.InvoiceList, model
           );
            return Json(new
            {
                success = true,
                message = sqlMessage
            });
        }
        public string GetReceipt(string receiptNo)
        {
            var dal = new FeesDal();
            DataTable dt = new DataTable();
            dt = dal.GetReceiptData(receiptNo);
            if (dt.Rows.Count == 0)
                return null;
            string json = JsonConvert.SerializeObject(dt);
            return json;
        }
        public string PrintInvoice(int invoiceId)
        {
            var dal = new FeesDal();
            DataTable dt = new DataTable();
            dt = dal.GetPrintInvoice(invoiceId);
            if (dt.Rows.Count == 0)
                return null;
            string json = JsonConvert.SerializeObject(dt);
            return json;
        }
        [HttpPost]
        public IActionResult SaveWaiveOff([FromBody] InvoiceWaiveOffSaveVM model)
        {
            var dal = new FeesDal();
            var userId = User?.Identity?.Name ?? "0";

            dal.SaveWaiveOff(model.Items, userId);

            return Ok(new { status = true, message = "Saved successfully" });
        }
        [HttpGet]
        public IActionResult GetPreviousReceipts(int studentId)
        {
            var dal = new FeesDal();
            DataTable dt = dal.GetPreviousReceipts(studentId);

            if (dt == null || dt.Rows.Count == 0)
                return Ok(new List<object>());

            return Ok(dt);
        }
        [HttpGet]
        public IActionResult GetConcessionPolicies(int studentid)
        {
            var dal = new FeesDal();
            DataSet dt = new DataSet();
            dt = dal.GetConcessionPolicies(studentid);

            return Json(JsonConvert.SerializeObject(dt));
        }
        [HttpPost]
        public IActionResult SaveConcessionMapping(
    int StudentId,
    int ConcessionPolicyId,
    int AcademicYearId)
        {
            var dal = new ERPSolutions.DAL.FeesDal();
            var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "system";

            try
            {

                int concessionPolicyId = dal.SaveConcessionMapping(StudentId, ConcessionPolicyId, AcademicYearId, userId);
                return Json(new { success = true, message = "Concession saved successfully" });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }


        /////////////////////**************ApplyConcessionPolicy********////////////////

        [HttpGet]
        public async Task<IActionResult> ApplyConcessionPolicy()
        {
            var dal = new FeesDal();
            var list = await dal.GetStudentConcessionsAsync();
            var model = new ConcessionViewModel
            {
                SecList = GetSecList()?.ToList() ?? new List<SectionMaster>(),
                Sessions = GetSessionList()?.ToList() ?? new List<SessionMaster>(),
                Streams = GetStreamList()?.ToList() ?? new List<Streams>(),
                Concessions = list,
                NewConcession = new StudentConcession()
            };

            return View("_AppliedConcessions", model);

        }

        [HttpGet]
        public IActionResult GetStudentDetailByClassSectionSession(int? classId, int? sectionId, int? sessionId,int? StreamId)
        {
            var dal = new FeesDal();
            DataSet ds = dal.GetStudentDetailByClassSectionSession(classId, sectionId, sessionId, StreamId);

            if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                return Json(new List<object>());
            var list = new List<object>();

            if (ds != null && ds.Tables.Count > 0)
            {

                foreach (DataRow dr in ds.Tables[0].Rows)
            {
                list.Add(new
                {
                    studentId = dr.Field<int>("StudentId"),
                    studentName = dr.Field<string>("StudentName") ?? "",
                    admissionNo = dr.Field<string>("AdmissionNumber") ?? "",
                    className = dr.Field<string>("Class") ?? "",
                    section = dr.Field<string>("Section") ?? "",
                    session = dr.Field<string>("Session") ?? "",
                    photo = ""
                });
                }
            }


            return Json(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Apply([FromForm] int[] SelectedStudentIds, [FromForm] int SelectedPolicyId, [FromForm] int SessionId)
        {
            
            try
            {
                var dal = new FeesDal();
                var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "system";

                int appliedCount = 0;

                foreach (var studentId in SelectedStudentIds)
                {
                    dal.SaveConcessionMapping(studentId, SelectedPolicyId, SessionId, userId);
                    appliedCount++;
                }

                TempData["Successmsg"] = $"{appliedCount} concession(s) applied successfully.";
            }
            catch (Exception ex)
            {
                TempData["Errormsg"] = "Failed to apply concessions: " + ex.Message;
            }

            return RedirectToAction("ApplyConcessionPolicy");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult DeactivateConcession(int studentId, int policyId, DateTime? removedDate, string remark)
        {
            try
            {
                var dal = new FeesDal();
                var userId = User?.Identity?.Name ?? "0";
                var dateToUse = removedDate ?? DateTime.UtcNow;

                int result = dal.DeactivateStudentConcession(studentId, policyId, dateToUse, remark, userId);

                if (result >= 0)
                    return Json(new { success = true, message = "Concession deactivated." });

                return Json(new { success = false, message = "Deactivate returned no rows." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult GetConcessionPolicy(int id)
        {
            try
            {
                var dal = new FeesDal();
               DataTable dt = dal.GetConcessionPolicyDetail(id);

                if (dt == null || dt.Rows.Count == 0)
                    return Ok(new List<object>());

                return Json(JsonConvert.SerializeObject(dt));

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        [HttpGet]
        public async Task<IActionResult> waveoff()
        {
            var dal = new FeesDal();
            var list = await dal.GetWaveoffAsync();
            var model = new waveofViewModel
            {
                Sessions = GetSessionList()?.ToList() ?? new List<SessionMaster>(),

                Concessions = list,
            };

            return View("Waveoff", model);

        }

        [HttpGet]
        public IActionResult GetWaveDetailByClassSectionSession(int sessionId, int Studentid)
        {
            var dal = new FeesDal();
            DataTable dt = dal.GetWaveDetailByClassSectionSession(sessionId, Studentid);

            if (dt == null || dt.Rows.Count == 0)
                return Ok(new List<object>());

            return Json(JsonConvert.SerializeObject(dt));
        }
        [HttpPost]
        public IActionResult SaveWaveOff([FromBody] List<WaveOffSaveVM> model)
        {
            var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "system";

            var dal = new FeesDal();
            dal.SaveWaveOff(model, userId);
            TempData["Successmsg"] = "Saved successfully";
            return Ok("Success");

        }
        [HttpPost]
        public IActionResult CancelWaveOff(int waveId)
        {
            try
            {
                FeesDal dal = new FeesDal();
                dal.CancelWaveOff(waveId);

                return Ok("Wave Off Cancelled Successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        // ===================================================
        // Fees Collection page (grid)
        // ===================================================

        /// <summary>
        /// //// Fees Collection
        /// </summary>
        [HttpGet]
        [CheckPermission]
        // public IActionResult FeesCollection()
        // {
        //     var sessions = GetSessionList()?.ToList() ?? new List<SessionMaster>();

        //     var model = new FeesCollectionPageVM
        //     {
        //         ClassList = GetClassList()?.ToList() ?? new List<ClassFeeMappingVM>(),
        //         SecList = GetSecList()?.ToList() ?? new List<SectionMaster>(),
        //         SessionMasters = sessions,
        //         CurrentSessionId = sessions.FirstOrDefault()?.SessionID ?? 0
        //     };

        //     var model = new FeesCollectionPageVM


        //     return View(model);
        // }


        public IActionResult FeesCollection()
{
    var sessions = GetSessionList()?.ToList() ?? new List<SessionMaster>();

    var model = new FeesCollectionPageVM
    {
        ClassList = GetClassList()?.ToList() ?? new List<ClassFeeMappingVM>(),
        SecList = GetSecList()?.ToList() ?? new List<SectionMaster>(),
        SessionMasters = sessions,
        CurrentSessionId = sessions.OrderByDescending(s => s.SessionID).FirstOrDefault()?.SessionID ?? 0
    };

    return View(model);
}

        [HttpGet]
        public JsonResult GetFeesCollectionList(int? sessionId, int? classId, int? sectionId, string searchText, int studentStatus = 1)
        {
            try
            {
                int activeSessionId = sessionId ?? GetSessionList()?.FirstOrDefault()?.SessionID ?? 0;

                var dal = new FeesDal();
                var list = dal.GetFeesCollectionList(activeSessionId, classId, sectionId, searchText, GetCurrentSchoolId(), studentStatus);

                return Json(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ===================================================
        // NEW: Fees Collection DETAIL — feeds collectionDetailModal
        // in FeesCollection.cshtml (student header + month-wise
        // TotalFees/Paid/TotalDue/Status). Calls Fees_Collection_CRUD
        // @Mode='Detail' (see FeesCollection_Detail_Setup.sql).
        // ===================================================
        [HttpGet]
        public JsonResult GetFeesCollectionDetail(int studentId, int? sessionId)
        {
            try
            {
                int activeSessionId = sessionId ?? GetActiveSessionId();

                var dal = new FeesDal();
                var data = dal.GetFeesCollectionDetail(studentId, activeSessionId);

                if (data == null)
                    return Json(new { success = false, message = "Student not found." });

                return Json(new { success = true, data = data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ===================================================
        // NEW: Collect Payment for selected month(s) — feeds
        // collectPaymentModal's "Confirm & Collect" button.
        // Calls Fees_Collection_CRUD @Mode='CollectPayment'.
        // ===================================================
        [HttpPost]
        public JsonResult CollectFeesCollectionPayment([FromBody] CollectFeesCollectionPaymentVM model)
        {
            try
            {
                if (model == null || model.MonthNos == null || !model.MonthNos.Any())
                    return Json(new { success = false, message = "No months received." });

                var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                             ?? User?.Identity?.Name ?? "system";

                var dal = new FeesDal();
                string message;

                // Head-wise amounts: only send what the counter actually collected.
                // OPENJSON paths in the procedure are camelCase, so project
                // explicitly instead of relying on C# property casing.
                string allocationsJson = null;
                if (model.Allocations != null && model.Allocations.Any(a => a.Amount > 0))
                {
                    allocationsJson = JsonConvert.SerializeObject(model.Allocations
                        .Where(a => a.Amount > 0)
                        .Select(a => new { monthId = a.MonthId, feeTypeId = a.FeeTypeId, amount = a.Amount }));
                }

                bool ok = dal.CollectFeesCollectionPayment(
                    model.StudentId,
                    model.SessionId,
                    model.MonthNos,
                    model.PaymentMethod,
                    model.Remarks,
                    model.TransactionId,
                    userId,
                    model.SkipTransportMonths,
                    out message,
                    allocationsJson,
                    model.DiscountAmount,
                    model.DiscountAuthorizedBy,
                    model.DiscountAuthorizedById,
                    model.DiscountMonthsLabel);

                return Json(new { success = ok, message = ok ? "Payment collected successfully" : message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ===================================================
        // Discount authorizers — Admin / Super Admin users of the school,
        // shown in the "Authorized By" dropdown of the discount panel so the
        // discount report can name who approved it.
        // ===================================================
        [HttpGet]
        public JsonResult GetDiscountAuthorizers()
        {
            try
            {
                var email = User?.FindFirst(ClaimTypes.Email)?.Value;
                int schoolId = new HelperDAL().getSchoolId(email);

                var list = new List<object>();
                using (var con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    con.Open();
                    using (var cmd = new SqlCommand(@"
                        SELECT DISTINCT u.Id, u.Email, ISNULL(u.UserName, u.Email) AS DisplayName
                        FROM AspNetUsers u
                        INNER JOIN AspNetUserRoles ur ON ur.UserId = u.Id
                        INNER JOIN AspNetRoles r ON r.Id = ur.RoleId
                        WHERE r.Name IN ('Admin', 'SuperAdmin', 'Super Admin')
                          AND (u.Id IN (SELECT UserId FROM UserSetups WHERE SchoolId = @sid AND IsActive = 1)
                               OR u.Email = @email)
                        ORDER BY u.Email", con))
                    {
                        cmd.Parameters.AddWithValue("@sid", schoolId);
                        cmd.Parameters.AddWithValue("@email", (object)email ?? DBNull.Value);
                        using (var rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                list.Add(new
                                {
                                    id = rdr["Id"].ToString(),
                                    name = rdr["DisplayName"].ToString(),
                                    email = rdr["Email"].ToString()
                                });
                            }
                        }
                    }
                }
                return Json(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message, data = new List<object>() });
            }
        }

        // ===================================================
        // NEW: Payment History — feeds paymentHistoryModal.
        // Calls Fees_Collection_CRUD @Mode='PaymentHistory'.
        // ===================================================
        [HttpGet]
        public JsonResult GetFeesCollectionPaymentHistory(int studentId, int? sessionId)
        {
            try
            {
                int activeSessionId = sessionId ?? GetActiveSessionId();

                var dal = new FeesDal();
                var list = dal.GetFeesCollectionPaymentHistory(studentId, activeSessionId);

                return Json(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        // ===================================================
        // Dues Fees Collection page
        // ===================================================
        [HttpGet]
        [CheckPermission]
        public IActionResult DuesFees()
        {
            var sessions = GetSessionList()?.ToList() ?? new List<SessionMaster>();
            ViewBag.SessionList = sessions;
            ViewBag.CurrentSessionId = sessions.OrderByDescending(s => s.SessionID).FirstOrDefault()?.SessionID ?? 0;
            return View();
        }

        // ===================================================
        // Get Dues Fees List — students with unpaid months,
        // class/section wise, sequential payment logic.
        // ===================================================
        [HttpGet]
        public JsonResult GetDuesFeesList(int? sessionId, int? classId, int? sectionId, int studentStatus = 1)
        {
            try
            {
                int activeSessionId = sessionId ?? GetActiveSessionId();

                var dal = new FeesDal();
                var data = dal.GetDuesFeesList(activeSessionId, classId, sectionId, GetCurrentSchoolId(), studentStatus);

                return Json(new { success = true, data = data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
[CheckPermission]
public IActionResult FeesReport()
{
    var sessions = GetSessionList()?.ToList() ?? new List<SessionMaster>();
    ViewBag.SessionList = sessions;
    ViewBag.CurrentSessionId = sessions.OrderByDescending(s => s.SessionID).FirstOrDefault()?.SessionID ?? 0;
    return View();
}

        // ===================================================
        // Fees Report — Get real report data with all filters
        // ===================================================
        [HttpGet]
        public JsonResult GetFeesReportData(int? sessionId, int? classId, int? sectionId,
            string feeType, string status, string period,
            string quarter, string halfYear, int? month,
            string startDate, string endDate, string studentSearch, string reportType,
            int studentStatus = 1)
        {
            try
            {
                int activeSessionId = sessionId ?? GetActiveSessionId();

                var dal = new FeesDal();
                var data = dal.GetFeesReportData(activeSessionId, classId, sectionId,
                    feeType, status, period, quarter, halfYear, month,
                    startDate, endDate, studentSearch, reportType, GetCurrentSchoolId(), studentStatus);

                return Json(new { success = true, data = data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ===================================================
        // Fees Report — Get Fee Type list for dropdown
        // ===================================================
        [HttpGet]
        public JsonResult GetFeeTypeListForReport()
        {
            try
            {
                var dal = new FeesDal();
                var list = dal.GetFeeTypeListForReport();
                return Json(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}