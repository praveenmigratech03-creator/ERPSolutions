// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Http;
// using Newtonsoft.Json;
// using System.Data;
// using System.IO;
// using System.Threading.Tasks;
// using ERPSolutions.DAL;
// using ERPSolutions.Models;
// using System;
// using System.Security.Claims;
// using System.Collections.Generic;

// namespace ERPSolutions.Controllers
// {
//     public class TransportController : Controller
//     {
//         TransportDAL td = new TransportDAL();
//         HelperDAL hp = new HelperDAL();
//         public IActionResult Index()
//         {
//             return View();
//         }

//         public IActionResult Route()
//         {
//             return View();
//         }

//         public IActionResult Vehicle()
//         {
//             return View();
//         }
//         // public IActionResult TransportForStudent()
//         // {
//         //     return View();
//         // }

//         public IActionResult PickupPoint()
//         {
//             return View();
//         }

//         [HttpPost]
//         public IActionResult PickupPoint(PickupPoint pp)
//         {
//             int result = -1;
//             string mode = "";
//             string message = "";
//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim.Value;
//             int schoolId = hp.getSchoolId(userid);
//             try
//             {
//                 if (pp.PickupPointId > 0)
//                 {
//                     mode = "Update";
//                     message = "Record Updated SuccessFully...";
//                 }
//                 else
//                 {
//                     mode = "Create";
//                     message = "Record saved successfully....";
//                 }
//                 result = td.SavePickupPoint(pp, mode, schoolId, userid);

//                 if (result > 0)
//                 {
//                     TempData["Successmsg"] = message;

//                     // Month-wise transport fees (April-March): every checked month
//                     // gets the fee entered next to it, stored in PickupPointFees.
//                     // Months that were checked before but are unchecked now are
//                     // removed, so the form state always matches the database.
//                     // Independent try/catch so a fee issue never fails the pickup
//                     // point save itself.
//                     try
//                     {
//                         int pickupPointId = pp.PickupPointId > 0 ? pp.PickupPointId : result;
//                         List<int> checkedList = new List<int>();
//                         string[] checkedMonths = Request.Form["FeeMonths"];
//                         if (checkedMonths != null)
//                         {
//                             foreach (string m in checkedMonths)
//                             {
//                                 int feeMonth;
//                                 if (int.TryParse(m, out feeMonth) && !checkedList.Contains(feeMonth))
//                                     checkedList.Add(feeMonth);
//                             }
//                         }

//                         // Remove fees for months that are unchecked now
//                         DataTable existingFees = td.GetPickupPointFees(pickupPointId);
//                         foreach (DataRow row in existingFees.Rows)
//                         {
//                             int existingMonth = Convert.ToInt32(row["FeeMonth"]);
//                             if (!checkedList.Contains(existingMonth))
//                                 td.DeletePickupPointFee(pickupPointId, existingMonth);
//                         }

//                         // Save the single TransportFees value for every checked month
//                         foreach (int feeMonth in checkedList)
//                         {
//                             td.SavePickupPointFee(pickupPointId, schoolId, feeMonth, pp.TransportFees, userid, "SaveFee");
//                         }
//                     }
//                     catch (Exception feeEx)
//                     {
//                         Console.WriteLine("PickupPoint fee save error: " + feeEx.Message);
//                     }
//                 }
//                 else
//                 {
//                     TempData["Errormsg"] = "Error Msg";
//                 }
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine("PickupPoint save error: " + ex.Message);
//                 TempData["Errormsg"] = "Error Msg";
//             }
//             return RedirectToAction("PickupPoint");
//         }

//         public JsonResult ListPickupPointData()
//         {
//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim.Value;
//             int schoolId = hp.getSchoolId(userid);
//             DataTable dt = new DataTable();
//             dt = td.ListPickupPoint(schoolId);
//             return Json(JsonConvert.SerializeObject(dt));
//         }

//         public JsonResult GetPickupPointData(int id)
//         {
//             DataTable dt = new DataTable();
//             dt = td.GetPickupPointData(id, "GetPickupPointData");
//             return Json(JsonConvert.SerializeObject(dt));
//         }

//         public JsonResult GetPickupPointByRoute(int routeId)
//         {
//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim.Value;
//             int schoolId = hp.getSchoolId(userid);
//             DataTable dt = td.GetPickupPointByRoute(routeId, schoolId);
//             return Json(JsonConvert.SerializeObject(dt));
//         }

//         public JsonResult GetPickupPointFees(int id)
//         {
//             DataTable dt = new DataTable();
//             dt = td.GetPickupPointFees(id);
//             return Json(JsonConvert.SerializeObject(dt));
//         }

//         public int DeletePickupPoint(int id)
//         {
//             int result = -1;
//             try
//             {
//                 td.DeletePickupPoint(id, out result);
//                 if (result > 0)
//                 {
//                     td.DeletePickupPointFees(id);
//                 }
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

//         // public ActionResult StudentSerach(string term)
//         // {
//         //     var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//         //     var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//         //     string userid = claim.Value;
//         //     int SchoolID = hp.getSchoolId(userid);
//         //     DataTable dt = new DataTable();
//         //     dt = td.GetFilteredStudent(SchoolID, term);
//         //     List<String> tags = new List<String>();
//         //     for (int a = 0; a < dt.Rows.Count; a++)
//         //     {
//         //         tags.Add(dt.Rows[a][0].ToString());
//         //     }
//         //     return Json(tags);
//         // }

//         [HttpPost]
//         public IActionResult Route(Route rt)
//         {
//             int result = -1;
//             string mode = "";
//             string message = "";
//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim.Value;
//             int SchoolID = hp.getSchoolId(userid);
//             try
//             {
//                 if (rt.RouteId > 0)
//                 {
//                     mode = "Update";
//                     message = "Record Updated SuccessFully...";
//                 }
//                 else
//                 {
//                     mode = "Create";
//                     message = "Record saved successfully....";
//                 }
//                 result = td.SaveRoute(rt, mode, userid, SchoolID);

//                 if (result > 0)
//                 {
//                     TempData["Successmsg"] = message;

//                 }
//                 else
//                 {
//                     TempData["Errormsg"] = "Error Msg";
//                 }

//             }
//             catch (Exception ex) { }
//             return RedirectToAction("Route");
//         }

//         public JsonResult ListRouteData()
//         {
//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim.Value;
//             int SchoolID = hp.getSchoolId(userid);
//             DataTable dt = new DataTable();
//             dt = td.ListRoute(SchoolID);
//             return Json(JsonConvert.SerializeObject(dt));
//         }
//         public JsonResult GetRouteData(int id)
//         {
//             DataTable dt = new DataTable();
//             dt = td.GetRouteData(id, "routevalue");
//             return Json(JsonConvert.SerializeObject(dt));
//         }
//         public int DeleteRoute(int id)
//         {
//             int result = -1;
//             try
//             {
//                 td.DeleteRoute(id, out result);
//                 result = result;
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

//         [HttpPost]
//         public async Task<IActionResult> Vehicle(Vehicle vh)
//         {
//             int result = -1;
//             string mode = "";
//             string message = "";
//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim.Value;
//             int schoolId = hp.getSchoolId(userid);

//             try
//             {
//                 // Capture the certificate form values BEFORE the legacy pass-through
//                 // below overwrites the posted hidden paths / expiry dates.
//                 int pollutionDocId = GetFormInt("PollutionDocumentId");
//                 int fitnessDocId = GetFormInt("FitnessDocumentId");
//                 int insuranceDocId = GetFormInt("InsuranceDocumentId");
//                 string pollutionDocPath = Convert.ToString(Request.Form["PollutionCertificatePath"]);
//                 string fitnessDocPath = Convert.ToString(Request.Form["FitnessCertificatePath"]);
//                 string insuranceDocPath = Convert.ToString(Request.Form["InsuranceCertificatePath"]);
//                 DateTime? pollutionExpiry = vh.PollutionExpiryDate;
//                 DateTime? fitnessExpiry = vh.FitnessExpiryDate;
//                 DateTime? insuranceExpiry = vh.InsuranceExpiryDate;

//                 string uploadRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "vehicles");
//                 if (!Directory.Exists(uploadRoot))
//                     Directory.CreateDirectory(uploadRoot);

//                 vh.VehiclePhotoPath = await SaveFile(vh.VehiclePhotoFile, uploadRoot, vh.VehiclePhotoPath);
//                 vh.DriverAadharPath = await SaveFile(vh.DriverAadharFile, uploadRoot, vh.DriverAadharPath);
//                 vh.HelperAadharPath = await SaveFile(vh.HelperAadharFile, uploadRoot, vh.HelperAadharPath);

//                 // VehicleDocuments is the single source of truth for document
//                 // expiry and uploaded files. The legacy certificate columns on
//                 // VehicleMaster are left untouched: on update we read the
//                 // existing legacy values and pass them back unchanged (never
//                 // NULL) so Vehicle_Crud writes the same values back.
//                 if (vh.VehicleId > 0)
//                 {
//                     DataTable existingVehicle = td.GetVehicleData(vh.VehicleId, "GetVehicleData");
//                     if (existingVehicle.Rows.Count > 0)
//                     {
//                         DataRow row = existingVehicle.Rows[0];
//                         vh.PollutionCertificatePath = GetStringColumn(row, existingVehicle, "PollutionCertificate", "PollutionCertificatePath");
//                         vh.PollutionExpiryDate = GetDateColumn(row, existingVehicle, "PollutionExpiryDate", "PollutionExpiryDatePath");
//                         vh.FitnessCertificatePath = GetStringColumn(row, existingVehicle, "FitnessCertificate", "FitnessCertificatePath");
//                         vh.FitnessExpiryDate = GetDateColumn(row, existingVehicle, "FitnessExpiryDate", "FitnessExpiryDatePath");
//                         vh.InsuranceCertificatePath = GetStringColumn(row, existingVehicle, "InsuranceCertificate", "InsuranceCertificatePath");
//                         vh.InsuranceExpiryDate = GetDateColumn(row, existingVehicle, "InsuranceExpiryDate", "InsuranceExpiryDatePath");
//                     }
//                 }

//                 if (vh.VehicleId > 0)
//                 {
//                     mode = "Update";
//                     message = "Record Updated SuccessFully...";
//                 }
//                 else
//                 {
//                     mode = "Create";
//                     message = "Record saved successfully....";
//                 }
//                 result = td.SaveVehicle(vh, mode, schoolId, userid);

//                 if (result > 0)
//                 {
//                     TempData["Successmsg"] = message;

//                     // Certificates are stored in VehicleDocuments (the single
//                     // source of truth for document expiry and uploaded files).
//                     // On Create the stored procedure returns the new VehicleId
//                     // (SCOPE_IDENTITY()); on Update the model carries it.
//                     int vehicleIdForDocs = vh.VehicleId > 0 ? vh.VehicleId : result;

//                     if (vehicleIdForDocs > 0)
//                     {
//                         await SaveFormCertificates(
//                             vh,
//                             pollutionDocId, fitnessDocId, insuranceDocId,
//                             pollutionDocPath, fitnessDocPath, insuranceDocPath,
//                             pollutionExpiry, fitnessExpiry, insuranceExpiry,
//                             vehicleIdForDocs, schoolId, userid);
//                     }
//                 }
//                 else
//                 {
//                     TempData["Errormsg"] = "Error Msg";
//                 }

//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine("Vehicle save error: " + ex.Message);
//                 TempData["Errormsg"] = "Error Msg";
//             }
//             return RedirectToAction("Vehicle");
//         }

//         private async Task<string> SaveFile(IFormFile file, string uploadRoot, string existingPath)
//         {
//             if (file == null || file.Length == 0)
//                 return existingPath; // naya file nahi mila, purana path retain karo

//             string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
//             string fullPath = Path.Combine(uploadRoot, fileName);
//             using (var stream = new FileStream(fullPath, FileMode.Create))
//             {
//                 await file.CopyToAsync(stream);
//             }
//             return "/uploads/vehicles/" + fileName;
//         }

//         public JsonResult ListVehicleData()
//         {
//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim.Value;
//             int schoolId = hp.getSchoolId(userid);
//             DataTable dt = new DataTable();
//             dt = td.ListVehicle(schoolId);
//             return Json(JsonConvert.SerializeObject(dt));
//         }

//         public JsonResult GetVehicleData(int id)
//         {
//             DataTable dt = new DataTable();
//             dt = td.GetVehicleData(id, "GetVehicleData");
//             return Json(JsonConvert.SerializeObject(dt));
//         }

//         public int DeleteVehicle(int id)
//         {
//             int result = -1;
//             try
//             {
//                 td.DeleteVehicle(id, out result);
//                 result = result;
//                 if (result > 0)
//                 {
//                     TempData["Successmsg"] = "Delete Record succeessFully";

//                 }
//                 else
//                 {
//                     TempData["Errormsg"] = "something went Wrong";
//                 }
//             }
//             catch
//             {

//             }

//             return result;

//         }

//         /* ===================== VEHICLE DOCUMENTS ===================== */

//         // Allowed uploads follow the project file-storage convention
//         // (files under wwwroot, web path stored in the database).
//         private static readonly string[] AllowedDocumentExtensions = new[]
//         {
//             ".pdf", ".jpg", ".jpeg", ".png", ".doc", ".docx", ".xls", ".xlsx"
//         };
//         private const int MaxDocumentSizeBytes = 5 * 1024 * 1024; // 5 MB

//         public JsonResult ListVehicleDocuments(int vehicleId)
//         {
//             DataTable dt = new DataTable();
//             dt = td.ListVehicleDocumentsByVehicle(vehicleId);
//             return Json(JsonConvert.SerializeObject(dt));
//         }

//         // School-wide document list - used by the vehicle listing to show each
//         // vehicle's document status from VehicleDocuments (single source of truth).
//         public JsonResult ListAllVehicleDocuments()
//         {
//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim != null ? claim.Value : "";
//             int schoolId = hp.getSchoolId(userid);
//             DataTable dt = new DataTable();
//             dt = td.ListVehicleDocuments(schoolId);
//             return Json(JsonConvert.SerializeObject(dt));
//         }

//         public JsonResult GetVehicleDocument(int id)
//         {
//             DataTable dt = new DataTable();
//             dt = td.GetVehicleDocument(id);
//             return Json(JsonConvert.SerializeObject(dt));
//         }

//         [HttpPost]
//         public async Task<JsonResult> SaveVehicleDocument(VehicleDocument doc)
//         {
//             var claimsIdentity = (ClaimsIdentity)this.User.Identity;
//             var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//             string userid = claim != null ? claim.Value : "";
//             int schoolId = hp.getSchoolId(userid);

//             try
//             {
//                 var (ok, msg) = await SaveDocumentFile(doc, schoolId, userid);
//                 return Json(new { success = ok, message = msg });
//             }
//             catch (Exception ex)
//             {
//                 return Json(new { success = false, message = "Unable to save the document: " + ex.Message });
//             }
//         }

//         // Shared document save (used by the modal endpoint and the vehicle form):
//         // validation -> real file upload -> VehicleDocument_Crud.
//         // allowFilelessCreate lets the vehicle form's certificate sections create
//         // a document with only an expiry date (no file yet) so expiry tracking
//         // works even before the physical file is uploaded.
//         private async Task<(bool Success, string Message)> SaveDocumentFile(VehicleDocument doc, int schoolId, string userId, bool allowFilelessCreate = false)
//         {
//             if (doc.VehicleId <= 0)
//                 return (false, "Please select a vehicle first.");

//             if (string.IsNullOrWhiteSpace(doc.DocumentType))
//                 return (false, "Document type is required.");

//             // File is required on create; optional on update (keep existing file).
//             if (doc.File == null || doc.File.Length == 0)
//             {
//                 if (doc.VehicleDocumentId <= 0 && string.IsNullOrWhiteSpace(doc.FilePath) && !allowFilelessCreate)
//                     return (false, "Please choose a file to upload.");
//             }
//             else
//             {
//                 string ext = Path.GetExtension(doc.File.FileName).ToLowerInvariant();
//                 if (Array.IndexOf(AllowedDocumentExtensions, ext) < 0)
//                     return (false, "Invalid file type. Allowed: PDF, JPG, PNG, DOC, DOCX, XLS, XLSX.");
//                 if (doc.File.Length > MaxDocumentSizeBytes)
//                     return (false, "File size must be 5 MB or less.");
//             }

//             if (doc.IssueDate.HasValue && doc.ExpiryDate.HasValue && doc.ExpiryDate < doc.IssueDate)
//                 return (false, "Expiry date cannot be before the issue date.");

//             string mode = doc.VehicleDocumentId > 0 ? "Update" : "Create";

//             // Upload the real file (never store a fake path).
//             if (doc.File != null && doc.File.Length > 0)
//             {
//                 string uploadRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "vehicle-documents");
//                 if (!Directory.Exists(uploadRoot))
//                     Directory.CreateDirectory(uploadRoot);

//                 string fileName = Guid.NewGuid().ToString() + Path.GetExtension(doc.File.FileName);
//                 string fullPath = Path.Combine(uploadRoot, fileName);
//                 using (var stream = new FileStream(fullPath, FileMode.Create))
//                 {
//                     await doc.File.CopyToAsync(stream);
//                 }

//                 // Remove the previous physical file when replacing a document.
//                 if (doc.VehicleDocumentId > 0 && !string.IsNullOrWhiteSpace(doc.FilePath))
//                 {
//                     DeleteStoredFile(doc.FilePath);
//                 }
//                 doc.FilePath = "/uploads/vehicle-documents/" + fileName;
//             }

//             int result = td.SaveVehicleDocument(doc, mode, schoolId, userId);
//             if (result > 0)
//                 return (true, mode == "Create" ? "Document uploaded successfully." : "Document updated successfully.");

//             return (false, "Unable to save the document. Please try again.");
//         }

//         // The three certificate sections on the vehicle form write to
//         // VehicleDocuments (single source of truth) - never to the legacy
//         // VehicleMaster certificate columns.
//         private async Task SaveFormCertificates(
//             Vehicle vh,
//             int pollutionDocId, int fitnessDocId, int insuranceDocId,
//             string pollutionDocPath, string fitnessDocPath, string insuranceDocPath,
//             DateTime? pollutionExpiry, DateTime? fitnessExpiry, DateTime? insuranceExpiry,
//             int vehicleId, int schoolId, string userId)
//         {
//             await SaveCertificateDocument("Pollution Certificate", vh.PollutionCertificateFile, pollutionExpiry, pollutionDocId, pollutionDocPath, vehicleId, schoolId, userId);
//             await SaveCertificateDocument("Fitness Certificate", vh.FitnessCertificateFile, fitnessExpiry, fitnessDocId, fitnessDocPath, vehicleId, schoolId, userId);
//             await SaveCertificateDocument("Insurance Certificate", vh.InsuranceCertificateFile, insuranceExpiry, insuranceDocId, insuranceDocPath, vehicleId, schoolId, userId);
//         }

//         private async Task SaveCertificateDocument(
//             string documentType, IFormFile file, DateTime? expiryDate, int docId,
//             string existingPath, int vehicleId, int schoolId, string userId)
//         {
//             try
//             {
//                 // Only touch the document when the user actually provided something.
//                 if (docId <= 0 && (file == null || file.Length == 0) && !expiryDate.HasValue && string.IsNullOrWhiteSpace(existingPath))
//                     return;

//                 var doc = new VehicleDocument
//                 {
//                     VehicleDocumentId = docId,
//                     VehicleId = vehicleId,
//                     DocumentType = documentType,
//                     DocumentName = null,
//                     FilePath = existingPath,
//                     IssueDate = null,
//                     ExpiryDate = expiryDate,
//                     File = file
//                 };

//                 // Preserve the existing issue date when only expiry/file change.
//                 if (docId > 0)
//                 {
//                     DataTable existing = td.GetVehicleDocument(docId);
//                     if (existing.Rows.Count > 0 && existing.Columns.Contains("IssueDate") && existing.Rows[0]["IssueDate"] != DBNull.Value)
//                         doc.IssueDate = Convert.ToDateTime(existing.Rows[0]["IssueDate"]);
//                 }

//                 await SaveDocumentFile(doc, schoolId, userId, allowFilelessCreate: true);
//             }
//             catch (Exception ex)
//             {
//             }
//         }

//         private int GetFormInt(string key)
//         {
//             int value = 0;
//             int.TryParse(Convert.ToString(Request.Form[key]), out value);
//             return value;
//         }

//         [HttpPost]
//         public JsonResult DeleteVehicleDocument(int id)
//         {
//             try
//             {
//                 // Delete the physical file before removing the database record.
//                 DataTable dt = td.GetVehicleDocument(id);
//                 if (dt.Rows.Count > 0)
//                 {
//                     string filePath = Convert.ToString(dt.Rows[0]["FilePath"]);
//                     if (!string.IsNullOrWhiteSpace(filePath))
//                         DeleteStoredFile(filePath);
//                 }

//                 int result = -1;
//                 td.DeleteVehicleDocument(id, out result);
//                 return Json(new { success = result > 0, message = result > 0 ? "Document deleted successfully." : "Document not found." });
//             }
//             catch (Exception ex)
//             {
//                 return Json(new { success = false, message = "Unable to delete the document: " + ex.Message });
//             }
//         }

//         public IActionResult DownloadVehicleDocument(int id)
//         {
//             try
//             {
//                 DataTable dt = td.GetVehicleDocument(id);
//                 if (dt.Rows.Count == 0)
//                     return NotFound();

//                 string filePath = Convert.ToString(dt.Rows[0]["FilePath"]);
//                 string documentType = Convert.ToString(dt.Rows[0]["DocumentType"]);
//                 string physicalPath = GetStoredFilePath(filePath);
//                 if (string.IsNullOrEmpty(physicalPath) || !System.IO.File.Exists(physicalPath))
//                     return NotFound();

//                 string downloadName = (string.IsNullOrWhiteSpace(documentType) ? "VehicleDocument" : documentType.Replace(" ", "_")) + Path.GetExtension(physicalPath);
//                 return PhysicalFile(physicalPath, "application/octet-stream", downloadName);
//             }
//             catch (Exception ex)
//             {
//                 return NotFound();
//             }
//         }

//         private void DeleteStoredFile(string webPath)
//         {
//             try
//             {
//                 string physicalPath = GetStoredFilePath(webPath);
//                 if (!string.IsNullOrEmpty(physicalPath) && System.IO.File.Exists(physicalPath))
//                     System.IO.File.Delete(physicalPath);
//             }
//             catch (Exception ex)
//             {
//             }
//         }

//         private string GetStoredFilePath(string webPath)
//         {
//             if (string.IsNullOrWhiteSpace(webPath))
//                 return string.Empty;
//             string relative = webPath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString());
//             return Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relative);
//         }

//         // Reads a legacy certificate value from the Vehicle_Crud result,
//         // tolerating both the real column name and the 'Path' suffixed name.
//         private static string GetStringColumn(DataRow row, DataTable table, string primary, string alternate)
//         {
//             string name = table.Columns.Contains(primary) ? primary : (table.Columns.Contains(alternate) ? alternate : null);
//             return name == null || row[name] == DBNull.Value ? null : Convert.ToString(row[name]);
//         }

//         private static DateTime? GetDateColumn(DataRow row, DataTable table, string primary, string alternate)
//         {
//             string name = table.Columns.Contains(primary) ? primary : (table.Columns.Contains(alternate) ? alternate : null);
//             return name == null || row[name] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row[name]);
//         }

//     }

// }




using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using ERPSolutions.DAL;
using ERPSolutions.Models;
using ERPSolutions.Services;
using System;
using System.Globalization;
using System.Security.Claims;
using System.Collections.Generic;

namespace ERPSolutions.Controllers
{
    public class TransportController : Controller
    {
        TransportDAL td = new TransportDAL();
        HelperDAL hp = new HelperDAL();
        private readonly IConfiguration _configuration;

        public TransportController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Shared across every vehicle-related upload (photo, aadhar, certificates,
        // and the documents modal): 3 MB max, PNG/JPG/JPEG/PDF only - matches the
        // client-side validation in Vehicle.cshtml / Transport.js.
        private static readonly string[] AllowedDocumentExtensions = new[]
        {
            ".png", ".jpg", ".jpeg", ".pdf"
        };
        private const int MaxFileSizeBytes = 3 * 1024 * 1024; // 3 MB

        // Root folder for every Transport upload, e.g. wwwroot/Documents/Vehicles
        // and wwwroot/Documents/VehicleDocuments - mirrors the Admission module's
        // use of DocumentSettings:AdmissionDocumentFolder in appsettings.json.
        private string GetTransportFolderName()
        {
            return _configuration["DocumentSettings:TransportDocumentFolder"] ?? "Documents";
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Route()
        {
            return View();
        }

        public IActionResult Vehicle()
        {
            return View();
        }

        public IActionResult PickupPoint()
        {
            return View();
        }

        [HttpPost]
        public IActionResult PickupPoint(PickupPoint pp)
        {
            int result = -1;
            string mode = "";
            string message = "";
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int schoolId = hp.getSchoolId(userid);
            try
            {
                if (pp.PickupPointId > 0)
                {
                    mode = "Update";
                    message = "Record Updated SuccessFully...";
                }
                else
                {
                    mode = "Create";
                    message = "Record saved successfully....";
                }

                // Transport Fees follows the school's per km charges: when the
                // admin leaves the fee blank it is calculated as
                // Distance (Km) x Rate per Km (Transport -> Per Km Charges).
                if (pp.TransportFees <= 0 && pp.Distance > 0)
                {
                    decimal ratePerKm = td.GetPerKmRate(schoolId);
                    if (ratePerKm > 0)
                    {
                        pp.TransportFees = Math.Round(pp.Distance * ratePerKm, 2);
                    }
                }

                result = td.SavePickupPoint(pp, mode, schoolId, userid);

                if (result > 0)
                {
                    TempData["Successmsg"] = message;

                    // Month-wise transport fees (April-March): every checked month
                    // gets the fee entered next to it, stored in PickupPointFees.
                    // Months that were checked before but are unchecked now are
                    // removed, so the form state always matches the database.
                    // Independent try/catch so a fee issue never fails the pickup
                    // point save itself.
                    try
                    {
                        int pickupPointId = pp.PickupPointId > 0 ? pp.PickupPointId : result;
                        List<int> checkedList = new List<int>();
                        string[] checkedMonths = Request.Form["FeeMonths"];
                        if (checkedMonths != null)
                        {
                            foreach (string m in checkedMonths)
                            {
                                int feeMonth;
                                if (int.TryParse(m, out feeMonth) && !checkedList.Contains(feeMonth))
                                    checkedList.Add(feeMonth);
                            }
                        }

                        // Remove fees for months that are unchecked now
                        DataTable existingFees = td.GetPickupPointFees(pickupPointId);
                        foreach (DataRow row in existingFees.Rows)
                        {
                            int existingMonth = Convert.ToInt32(row["FeeMonth"]);
                            if (!checkedList.Contains(existingMonth))
                                td.DeletePickupPointFee(pickupPointId, existingMonth);
                        }

                        // Save the single TransportFees value for every checked month
                        foreach (int feeMonth in checkedList)
                        {
                            td.SavePickupPointFee(pickupPointId, schoolId, feeMonth, pp.TransportFees, userid, "SaveFee");
                        }
                    }
                    catch (Exception feeEx)
                    {
                        Console.WriteLine("PickupPoint fee save error: " + feeEx.Message);
                    }
                }
                else
                {
                    TempData["Errormsg"] = "Error Msg";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("PickupPoint save error: " + ex.Message);
                TempData["Errormsg"] = "Error Msg";
            }
            return RedirectToAction("PickupPoint");
        }

        public JsonResult ListPickupPointData()
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int schoolId = hp.getSchoolId(userid);
            DataTable dt = new DataTable();
            dt = td.ListPickupPoint(schoolId);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult GetPickupPointData(int id)
        {
            DataTable dt = new DataTable();
            dt = td.GetPickupPointData(id, "GetPickupPointData");
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult GetPickupPointByRoute(int routeId)
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int schoolId = hp.getSchoolId(userid);
            DataTable dt = td.GetPickupPointByRoute(routeId, schoolId);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult GetPickupPointFees(int id)
        {
            DataTable dt = new DataTable();
            dt = td.GetPickupPointFees(id);
            return Json(JsonConvert.SerializeObject(dt));
        }

        // ============================================================
        // Transport -> Per Km Charges
        // The admin sets one rate per km for the school; Pickup Point Master
        // then calculates: Transport Fees = Distance (Km) x Rate per Km.
        // ============================================================
        private bool IsTransportAdmin =>
            User.IsInRole("SuperAdmin") || User.IsInRole("Admin");

        public IActionResult KmRate()
        {
            if (!IsTransportAdmin) return RedirectToAction("AccessDenied", "Home");
            return View();
        }

        // Current rate for the school. Returns a JSON array (0 rows = not set yet),
        // the same shape the other Transport endpoints use.
        [HttpGet]
        public JsonResult GetPerKmRate()
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim != null ? claim.Value : "";
            int schoolId = hp.getSchoolId(userid);
            DataTable dt = td.GetPerKmRateInfo(schoolId);
            return Json(JsonConvert.SerializeObject(dt));
        }

        // Save (insert or update) the school's rate per km. Admin only.
        [HttpPost]
        public JsonResult SavePerKmRate(decimal ratePerKm)
        {
            if (!IsTransportAdmin)
                return Json(new { success = false, message = "Only an administrator can change the per-kilometer charges." });

            if (ratePerKm < 0)
                return Json(new { success = false, message = "Rate per km cannot be negative." });

            if (ratePerKm > 100000)
                return Json(new { success = false, message = "Rate per km looks too high. Please enter a realistic value." });

            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim != null ? claim.Value : "";
                int schoolId = hp.getSchoolId(userid);

                int result = td.SavePerKmRate(schoolId, ratePerKm, userid);
                if (result > 0)
                {
                    // Recalculate transport fees for all pickup points using the new rate
                    td.RecalculateAllPickupPointFees(schoolId, ratePerKm, userid);

                    ActivityLogDAL.Write(HttpContext, schoolId, "Transport", "Per Km Rate Save",
                        "TransportPerKmRate", schoolId.ToString(),
                        $"Per-kilometer transport charge set to {ratePerKm} per km by {userid}.");

                    return Json(new { success = true, rate = ratePerKm, message = "Rate per km saved successfully." });
                }
                return Json(new { success = false, message = "Unable to save the rate per km. Please try again." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ============================================================
        // Transport origin (school address) + free distance calculation
        // Nominatim geocodes the addresses, OSRM returns the driving distance.
        // ============================================================

        [HttpGet]
        public JsonResult GetTransportOrigin()
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(ClaimTypes.Email);
            string userid = claim != null ? claim.Value : "";
            int schoolId = hp.getSchoolId(userid);
            DataTable dt = td.GetTransportOrigin(schoolId);
            return Json(JsonConvert.SerializeObject(dt));
        }

        [HttpPost]
        public async Task<JsonResult> SaveTransportOrigin(string address)
        {
            if (!IsTransportAdmin)
                return Json(new { success = false, message = "Only an administrator can set the school transport origin." });
            if (string.IsNullOrWhiteSpace(address))
                return Json(new { success = false, message = "Please enter the school address." });

            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(ClaimTypes.Email);
                string userid = claim != null ? claim.Value : "";
                int schoolId = hp.getSchoolId(userid);

                var point = await TransportDistanceService.GeocodeAsync(address);
                int result = td.SaveTransportOrigin(schoolId, address.Trim(),
                    (decimal)point.Latitude, (decimal)point.Longitude, userid);

                if (result <= 0)
                    return Json(new { success = false, message = "Unable to save the school origin address. Please try again." });

                ActivityLogDAL.Write(HttpContext, schoolId, "Transport", "Origin Address Save",
                    "TransportOrigin", schoolId.ToString(),
                    $"Transport origin address set to '{address.Trim()}' ({point.DisplayName}).");

                return Json(new
                {
                    success = true,
                    address = address.Trim(),
                    displayName = point.DisplayName,
                    latitude = point.Latitude,
                    longitude = point.Longitude,
                    message = "School origin address saved. Pickup points can now calculate their distance."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Calculates the driving distance from the school origin to a pickup
        /// point. Pass latitude/longitude when already geocoded, otherwise the
        /// address is geocoded first. Returns km + the fee at the current rate.
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> CalculateDistance(string pickupAddress, decimal? latitude, decimal? longitude)
        {
            if (!IsTransportAdmin)
                return Json(new { success = false, message = "Only an administrator can calculate the transport distance." });

            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(ClaimTypes.Email);
                string userid = claim != null ? claim.Value : "";
                int schoolId = hp.getSchoolId(userid);

                DataTable origin = td.GetTransportOrigin(schoolId);
                if (origin.Rows.Count == 0 || origin.Rows[0]["Latitude"] == DBNull.Value || origin.Rows[0]["Longitude"] == DBNull.Value)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Please set the school origin address in Transport -> Per Km Charges first."
                    });
                }

                double originLat = Convert.ToDouble(origin.Rows[0]["Latitude"], CultureInfo.InvariantCulture);
                double originLon = Convert.ToDouble(origin.Rows[0]["Longitude"], CultureInfo.InvariantCulture);

                double pickupLat;
                double pickupLon;
                string resolvedAddress;

                if (latitude.HasValue && longitude.HasValue && latitude.Value != 0 && longitude.Value != 0)
                {
                    pickupLat = (double)latitude.Value;
                    pickupLon = (double)longitude.Value;
                    resolvedAddress = (pickupAddress ?? "").Trim();
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(pickupAddress))
                        return Json(new { success = false, message = "Please enter the pickup point address." });

                    var point = await TransportDistanceService.GeocodeAsync(pickupAddress);
                    pickupLat = point.Latitude;
                    pickupLon = point.Longitude;
                    resolvedAddress = point.DisplayName;
                }

                double km = await TransportDistanceService.DrivingDistanceKmAsync(originLat, originLon, pickupLat, pickupLon);
                decimal rate = td.GetPerKmRate(schoolId);
                decimal fee = rate > 0 ? Math.Round((decimal)km * rate, 2) : 0;

                return Json(new
                {
                    success = true,
                    distanceKm = km,
                    ratePerKm = rate,
                    transportFees = fee,
                    latitude = pickupLat,
                    longitude = pickupLon,
                    resolvedAddress = resolvedAddress,
                    message = $"Driving distance from the school: {km} km."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public int DeletePickupPoint(int id)
        {
            int result = -1;
            try
            {
                td.DeletePickupPoint(id, out result);
                if (result > 0)
                {
                    td.DeletePickupPointFees(id);
                }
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

        [HttpPost]
        public IActionResult Route(Route rt)
        {
            int result = -1;
            string mode = "";
            string message = "";
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = hp.getSchoolId(userid);
            try
            {
                if (rt.RouteId > 0)
                {
                    mode = "Update";
                    message = "Record Updated SuccessFully...";
                }
                else
                {
                    mode = "Create";
                    message = "Record saved successfully....";
                }
                result = td.SaveRoute(rt, mode, userid, SchoolID);

                if (result > 0)
                {
                    TempData["Successmsg"] = message;

                }
                else
                {
                    TempData["Errormsg"] = "Error Msg";
                }

            }
            catch (Exception ex) { }
            return RedirectToAction("Route");
        }

        public JsonResult ListRouteData()
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int SchoolID = hp.getSchoolId(userid);
            DataTable dt = new DataTable();
            dt = td.ListRoute(SchoolID);
            return Json(JsonConvert.SerializeObject(dt));
        }
        public JsonResult GetRouteData(int id)
        {
            DataTable dt = new DataTable();
            dt = td.GetRouteData(id, "routevalue");
            return Json(JsonConvert.SerializeObject(dt));
        }
        public int DeleteRoute(int id)
        {
            int result = -1;
            try
            {
                td.DeleteRoute(id, out result);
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
            catch (Exception err)
            {
                Console.WriteLine(err);
            }

            return result;

        }

        [HttpPost]
        public async Task<IActionResult> Vehicle(Vehicle vh)
        {
            int result = -1;
            string mode = "";
            string message = "";
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int schoolId = hp.getSchoolId(userid);

            try
            {
                // Capture the certificate form values BEFORE the legacy pass-through
                // below overwrites the posted hidden paths / expiry dates.
                int pollutionDocId = GetFormInt("PollutionDocumentId");
                int fitnessDocId = GetFormInt("FitnessDocumentId");
                int insuranceDocId = GetFormInt("InsuranceDocumentId");
                string pollutionDocPath = Convert.ToString(Request.Form["PollutionCertificatePath"]);
                string fitnessDocPath = Convert.ToString(Request.Form["FitnessCertificatePath"]);
                string insuranceDocPath = Convert.ToString(Request.Form["InsuranceCertificatePath"]);
                DateTime? pollutionExpiry = vh.PollutionExpiryDate;
                DateTime? fitnessExpiry = vh.FitnessExpiryDate;
                DateTime? insuranceExpiry = vh.InsuranceExpiryDate;

                // Documents folder comes from appsettings.json (DocumentSettings:TransportDocumentFolder),
                // same convention as the Admission module - files land in
                // wwwroot/Documents/Vehicles/ instead of the old wwwroot/uploads/vehicles/.
                string transportFolder = GetTransportFolderName();
                string uploadRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", transportFolder, "Vehicles");
                if (!Directory.Exists(uploadRoot))
                    Directory.CreateDirectory(uploadRoot);
                string webFolderPath = "/" + transportFolder + "/Vehicles/";

                try
                {
                    vh.VehiclePhotoPath = await SaveFile(vh.VehiclePhotoFile, uploadRoot, vh.VehiclePhotoPath, webFolderPath, "Vehicle Photo");
                    vh.DriverAadharPath = await SaveFile(vh.DriverAadharFile, uploadRoot, vh.DriverAadharPath, webFolderPath, "Driver Aadhar Card");
                    vh.HelperAadharPath = await SaveFile(vh.HelperAadharFile, uploadRoot, vh.HelperAadharPath, webFolderPath, "Helper Aadhar Card");
                    vh.DriverLicenceDocPath = await SaveFile(vh.DriverLicenceFile, uploadRoot, vh.DriverLicenceDocPath, webFolderPath, "Driver Licence");
                }
                catch (InvalidOperationException fileEx)
                {
                    // File type / size validation failed - stop here, don't save the vehicle.
                    TempData["Errormsg"] = fileEx.Message;
                    return RedirectToAction("Vehicle");
                }

                // VehicleDocuments is the single source of truth for document
                // expiry and uploaded files. On update, only use legacy values
                // if the user hasn't provided new expiry dates in the form.
                if (vh.VehicleId > 0)
                {
                    DataTable existingVehicle = td.GetVehicleData(vh.VehicleId, "GetVehicleData");
                    if (existingVehicle.Rows.Count > 0)
                    {
                        DataRow row = existingVehicle.Rows[0];
                        // Only use legacy certificate paths if user didn't provide new ones
                        if (string.IsNullOrWhiteSpace(Convert.ToString(Request.Form["PollutionCertificatePath"])))
                            vh.PollutionCertificatePath = GetStringColumn(row, existingVehicle, "PollutionCertificate", "PollutionCertificatePath");
                        if (string.IsNullOrWhiteSpace(Convert.ToString(Request.Form["FitnessCertificatePath"])))
                            vh.FitnessCertificatePath = GetStringColumn(row, existingVehicle, "FitnessCertificate", "FitnessCertificatePath");
                        if (string.IsNullOrWhiteSpace(Convert.ToString(Request.Form["InsuranceCertificatePath"])))
                            vh.InsuranceCertificatePath = GetStringColumn(row, existingVehicle, "InsuranceCertificate", "InsuranceCertificatePath");
                        // Only use legacy expiry dates if user didn't provide new ones
                        if (!vh.PollutionExpiryDate.HasValue && pollutionExpiry.HasValue)
                            vh.PollutionExpiryDate = GetDateColumn(row, existingVehicle, "PollutionExpiryDate", "PollutionExpiryDatePath");
                        if (!vh.FitnessExpiryDate.HasValue && fitnessExpiry.HasValue)
                            vh.FitnessExpiryDate = GetDateColumn(row, existingVehicle, "FitnessExpiryDate", "FitnessExpiryDatePath");
                        if (!vh.InsuranceExpiryDate.HasValue && insuranceExpiry.HasValue)
                            vh.InsuranceExpiryDate = GetDateColumn(row, existingVehicle, "InsuranceExpiryDate", "InsuranceExpiryDatePath");
                    }
                }

                if (vh.VehicleId > 0)
                {
                    mode = "Update";
                    message = "Record Updated SuccessFully...";
                }
                else
                {
                    mode = "Create";
                    message = "Record saved successfully....";
                }

                // Draft workflow: when documents are not proper (licence document
                // missing, or a certificate missing/expired) the vehicle is saved
                // as a draft. Admin can clear it from Transport > Draft Vehicles.
                string draftReason = BuildDraftReason(vh, pollutionExpiry, fitnessExpiry, insuranceExpiry);
                vh.IsDraft = draftReason.Length > 0;
                vh.DraftReason = draftReason.Length > 0 ? draftReason : null;

                result = td.SaveVehicle(vh, mode, schoolId, userid);

                if (result > 0)
                {
                    TempData["Successmsg"] = vh.IsDraft
                        ? "Vehicle saved as DRAFT - documents are not proper: " + draftReason + " Admin can review it under Transport > Draft Vehicles."
                        : message;

                    // Certificates are stored in VehicleDocuments (the single
                    // source of truth for document expiry and uploaded files).
                    // On Create the stored procedure returns the new VehicleId
                    // (SCOPE_IDENTITY()); on Update the model carries it.
                    int vehicleIdForDocs = vh.VehicleId > 0 ? vh.VehicleId : result;

                    if (vehicleIdForDocs > 0)
                    {
                        await SaveFormCertificates(
                            vh,
                            pollutionDocId, fitnessDocId, insuranceDocId,
                            pollutionDocPath, fitnessDocPath, insuranceDocPath,
                            pollutionExpiry, fitnessExpiry, insuranceExpiry,
                            vehicleIdForDocs, schoolId, userid);
                    }
                }
                else
                {
                    TempData["Errormsg"] = "Error Msg";
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Vehicle save error: " + ex.Message);
                TempData["Errormsg"] = "Error Msg";
            }
            return RedirectToAction("Vehicle");
        }

        // Shared by VehiclePhoto / DriverAadhar / HelperAadhar: validates type + size
        // (3 MB max, PNG/JPG/JPEG/PDF only) before writing the file to disk.
        private async Task<string> SaveFile(IFormFile file, string uploadRoot, string existingPath, string webFolderPath, string label)
        {
            if (file == null || file.Length == 0)
                return existingPath; // naya file nahi mila, purana path retain karo

            string ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (Array.IndexOf(AllowedDocumentExtensions, ext) < 0)
                throw new InvalidOperationException(label + ": Only PNG, JPG, JPEG, and PDF files are allowed.");

            if (file.Length > MaxFileSizeBytes)
                throw new InvalidOperationException(label + ": File size must be 3 MB or less. Please select a smaller file.");

            string fileName = Guid.NewGuid().ToString() + ext;
            string fullPath = Path.Combine(uploadRoot, fileName);
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return webFolderPath + fileName;
        }

        // Draft rule: documents are NOT proper when the driver licence document is
        // missing (while a driver is assigned), or a provided Pollution / Fitness /
        // Insurance certificate has already expired. Certificates not provided at
        // all are treated as "not yet added" and do not force a draft.
        // Returns "" when everything is fine, otherwise a human-readable reason.
        private string BuildDraftReason(Vehicle vh, DateTime? pollutionExpiry, DateTime? fitnessExpiry, DateTime? insuranceExpiry)
        {
            var reasons = new List<string>();
            DateTime today = DateTime.Today;

            // Driver licence document (PNG/JPG/PDF upload) is mandatory for a
            // proper record whenever a driver is assigned to the vehicle.
            bool hasDriver = !string.IsNullOrWhiteSpace(vh.DriverName);
            bool hasLicenceDoc = !string.IsNullOrWhiteSpace(vh.DriverLicenceDocPath);
            if (hasDriver && !hasLicenceDoc)
                reasons.Add("Driver Licence document not uploaded");

            if (pollutionExpiry.HasValue && pollutionExpiry.Value.Date < today)
                reasons.Add("Pollution Certificate expired on " + pollutionExpiry.Value.ToString("dd-MM-yyyy"));
            if (fitnessExpiry.HasValue && fitnessExpiry.Value.Date < today)
                reasons.Add("Fitness Certificate expired on " + fitnessExpiry.Value.ToString("dd-MM-yyyy"));
            if (insuranceExpiry.HasValue && insuranceExpiry.Value.Date < today)
                reasons.Add("Insurance Certificate expired on " + insuranceExpiry.Value.ToString("dd-MM-yyyy"));

            return string.Join("; ", reasons);
        }

        /* ===================== DRAFT VEHICLES (admin) ===================== */

        // Transport > Draft Vehicles: vehicles saved with improper documents
        [Authorize(Roles = "SuperAdmin,Admin")]
        public IActionResult DraftVehicles()
        {            return View();
        }

        [HttpGet]
        public JsonResult ListDraftVehicleData()
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int schoolId = hp.getSchoolId(userid);
            DataTable dt = new DataTable();
            dt = td.ListDraftVehicles(schoolId);
            return Json(JsonConvert.SerializeObject(dt));
        }

        // Admin authority: remove a vehicle from draft (clears IsDraft/DraftReason;
        // the record then shows everywhere as a normal vehicle)
        [HttpPost]
        public int RemoveFromDraft(int id)
        {
            int result = -1;
            try
            {
                var claimsIdentity = (ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim.Value;
                td.RemoveVehicleFromDraft(id, userid, out result);
                if (result > 0)
                    TempData["Successmsg"] = "Vehicle removed from draft successfully";
                else
                    TempData["Errormsg"] = "Vehicle not found in draft";
            }
            catch (Exception ex)
            {
            }
            return result;
        }

        public JsonResult ListVehicleData()
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim.Value;
            int schoolId = hp.getSchoolId(userid);
            DataTable dt = new DataTable();
            dt = td.ListVehicle(schoolId);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult GetVehicleData(int id)
        {
            DataTable dt = new DataTable();
            dt = td.GetVehicleData(id, "GetVehicleData");
            return Json(JsonConvert.SerializeObject(dt));
        }

        public int DeleteVehicle(int id)
        {
            int result = -1;
            try
            {
                td.DeleteVehicle(id, out result);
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

            }

            return result;

        }

        /* ===================== VEHICLE DOCUMENTS ===================== */

        public JsonResult ListVehicleDocuments(int vehicleId)
        {
            DataTable dt = new DataTable();
            dt = td.ListVehicleDocumentsByVehicle(vehicleId);
            return Json(JsonConvert.SerializeObject(dt));
        }

        // School-wide document list - used by the vehicle listing to show each
        // vehicle's document status from VehicleDocuments (single source of truth).
        public JsonResult ListAllVehicleDocuments()
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim != null ? claim.Value : "";
            int schoolId = hp.getSchoolId(userid);
            DataTable dt = new DataTable();
            dt = td.ListVehicleDocuments(schoolId);
            return Json(JsonConvert.SerializeObject(dt));
        }

        public JsonResult GetVehicleDocument(int id)
        {
            DataTable dt = new DataTable();
            dt = td.GetVehicleDocument(id);
            return Json(JsonConvert.SerializeObject(dt));
        }

        [HttpPost]
        public async Task<JsonResult> SaveVehicleDocument(VehicleDocument doc)
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;
            var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
            string userid = claim != null ? claim.Value : "";
            int schoolId = hp.getSchoolId(userid);

            try
            {
                var (ok, msg) = await SaveDocumentFile(doc, schoolId, userid);
                return Json(new { success = ok, message = msg });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Unable to save the document: " + ex.Message });
            }
        }

        // Shared document save (used by the modal endpoint and the vehicle form):
        // validation -> real file upload -> VehicleDocument_Crud.
        // allowFilelessCreate lets the vehicle form's certificate sections create
        // a document with only an expiry date (no file yet) so expiry tracking
        // works even before the physical file is uploaded.
        private async Task<(bool Success, string Message)> SaveDocumentFile(VehicleDocument doc, int schoolId, string userId, bool allowFilelessCreate = false)
        {
            if (doc.VehicleId <= 0)
                return (false, "Please select a vehicle first.");

            if (string.IsNullOrWhiteSpace(doc.DocumentType))
                return (false, "Document type is required.");

            // File is required on create; optional on update (keep existing file).
            if (doc.File == null || doc.File.Length == 0)
            {
                if (doc.VehicleDocumentId <= 0 && string.IsNullOrWhiteSpace(doc.FilePath) && !allowFilelessCreate)
                    return (false, "Please choose a file to upload.");
            }
            else
            {
                string ext = Path.GetExtension(doc.File.FileName).ToLowerInvariant();
                if (Array.IndexOf(AllowedDocumentExtensions, ext) < 0)
                    return (false, "Invalid file type. Only PNG, JPG, JPEG, and PDF files are allowed.");
                if (doc.File.Length > MaxFileSizeBytes)
                    return (false, "File size must be 3 MB or less. Please select a smaller file.");
            }

            if (doc.IssueDate.HasValue && doc.ExpiryDate.HasValue && doc.ExpiryDate < doc.IssueDate)
                return (false, "Expiry date cannot be before the issue date.");

            string mode = doc.VehicleDocumentId > 0 ? "Update" : "Create";

            // Upload the real file (never store a fake path).
            if (doc.File != null && doc.File.Length > 0)
            {
                string transportFolder = GetTransportFolderName();
                string uploadRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", transportFolder, "VehicleDocuments");
                if (!Directory.Exists(uploadRoot))
                    Directory.CreateDirectory(uploadRoot);

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(doc.File.FileName);
                string fullPath = Path.Combine(uploadRoot, fileName);
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await doc.File.CopyToAsync(stream);
                }

                // Remove the previous physical file when replacing a document.
                if (doc.VehicleDocumentId > 0 && !string.IsNullOrWhiteSpace(doc.FilePath))
                {
                    DeleteStoredFile(doc.FilePath);
                }
                doc.FilePath = "/" + transportFolder + "/VehicleDocuments/" + fileName;
            }

            // Stamp the document with the academic session selected in the topbar
            // (cookie), so the topbar bell shows it only under that session.
            int academicSessionId = 0;
            string sessionCookie = Request.Cookies["SelectedSessionId"];
            if (!string.IsNullOrEmpty(sessionCookie))
                int.TryParse(sessionCookie, out academicSessionId);
            if (academicSessionId <= 0)
                academicSessionId = hp.getCurrentSession(schoolId);

            int result = td.SaveVehicleDocument(doc, mode, schoolId, userId, academicSessionId);
            if (result > 0)
                return (true, mode == "Create" ? "Document uploaded successfully." : "Document updated successfully.");

            return (false, "Unable to save the document. Please try again.");
        }

        // The three certificate sections on the vehicle form write to
        // VehicleDocuments (single source of truth) - never to the legacy
        // VehicleMaster certificate columns.
        private async Task SaveFormCertificates(
            Vehicle vh,
            int pollutionDocId, int fitnessDocId, int insuranceDocId,
            string pollutionDocPath, string fitnessDocPath, string insuranceDocPath,
            DateTime? pollutionExpiry, DateTime? fitnessExpiry, DateTime? insuranceExpiry,
            int vehicleId, int schoolId, string userId)
        {
            await SaveCertificateDocument("Pollution Certificate", vh.PollutionCertificateFile, pollutionExpiry, pollutionDocId, pollutionDocPath, vehicleId, schoolId, userId);
            await SaveCertificateDocument("Fitness Certificate", vh.FitnessCertificateFile, fitnessExpiry, fitnessDocId, fitnessDocPath, vehicleId, schoolId, userId);
            await SaveCertificateDocument("Insurance Certificate", vh.InsuranceCertificateFile, insuranceExpiry, insuranceDocId, insuranceDocPath, vehicleId, schoolId, userId);
        }

        private async Task SaveCertificateDocument(
            string documentType, IFormFile file, DateTime? expiryDate, int docId,
            string existingPath, int vehicleId, int schoolId, string userId)
        {
            try
            {
                // Only touch the document when the user actually provided something.
                if (docId <= 0 && (file == null || file.Length == 0) && !expiryDate.HasValue && string.IsNullOrWhiteSpace(existingPath))
                    return;

                var doc = new VehicleDocument
                {
                    VehicleDocumentId = docId,
                    VehicleId = vehicleId,
                    DocumentType = documentType,
                    DocumentName = null,
                    FilePath = existingPath,
                    IssueDate = null,
                    ExpiryDate = expiryDate,
                    File = file
                };

                // Preserve the existing issue date when only expiry/file change.
                if (docId > 0)
                {
                    DataTable existing = td.GetVehicleDocument(docId);
                    if (existing.Rows.Count > 0 && existing.Columns.Contains("IssueDate") && existing.Rows[0]["IssueDate"] != DBNull.Value)
                        doc.IssueDate = Convert.ToDateTime(existing.Rows[0]["IssueDate"]);
                }

                await SaveDocumentFile(doc, schoolId, userId, allowFilelessCreate: true);
            }
            catch (Exception ex)
            {
            }
        }

        private int GetFormInt(string key)
        {
            int value = 0;
            int.TryParse(Convert.ToString(Request.Form[key]), out value);
            return value;
        }

        [HttpPost]
        public JsonResult DeleteVehicleDocument(int id)
        {
            try
            {
                // Delete the physical file before removing the database record.
                DataTable dt = td.GetVehicleDocument(id);
                if (dt.Rows.Count > 0)
                {
                    string filePath = Convert.ToString(dt.Rows[0]["FilePath"]);
                    if (!string.IsNullOrWhiteSpace(filePath))
                        DeleteStoredFile(filePath);
                }

                int result = -1;
                td.DeleteVehicleDocument(id, out result);
                return Json(new { success = result > 0, message = result > 0 ? "Document deleted successfully." : "Document not found." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Unable to delete the document: " + ex.Message });
            }
        }

        public IActionResult DownloadVehicleDocument(int id)
        {
            try
            {
                DataTable dt = td.GetVehicleDocument(id);
                if (dt.Rows.Count == 0)
                    return NotFound();

                string filePath = Convert.ToString(dt.Rows[0]["FilePath"]);
                string documentType = Convert.ToString(dt.Rows[0]["DocumentType"]);
                string physicalPath = GetStoredFilePath(filePath);
                if (string.IsNullOrEmpty(physicalPath) || !System.IO.File.Exists(physicalPath))
                    return NotFound();

                string downloadName = (string.IsNullOrWhiteSpace(documentType) ? "VehicleDocument" : documentType.Replace(" ", "_")) + Path.GetExtension(physicalPath);
                return PhysicalFile(physicalPath, "application/octet-stream", downloadName);
            }
            catch (Exception ex)
            {
                return NotFound();
            }
        }

        private void DeleteStoredFile(string webPath)
        {
            try
            {
                string physicalPath = GetStoredFilePath(webPath);
                if (!string.IsNullOrEmpty(physicalPath) && System.IO.File.Exists(physicalPath))
                    System.IO.File.Delete(physicalPath);
            }
            catch (Exception ex)
            {
            }
        }

        private string GetStoredFilePath(string webPath)
        {
            if (string.IsNullOrWhiteSpace(webPath))
                return string.Empty;
            string relative = webPath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString());
            return Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relative);
        }

        // Reads a legacy certificate value from the Vehicle_Crud result,
        // tolerating both the real column name and the 'Path' suffixed name.
        private static string GetStringColumn(DataRow row, DataTable table, string primary, string alternate)
        {
            string name = table.Columns.Contains(primary) ? primary : (table.Columns.Contains(alternate) ? alternate : null);
            return name == null || row[name] == DBNull.Value ? null : Convert.ToString(row[name]);
        }

        private static DateTime? GetDateColumn(DataRow row, DataTable table, string primary, string alternate)
        {
            string name = table.Columns.Contains(primary) ? primary : (table.Columns.Contains(alternate) ? alternate : null);
            return name == null || row[name] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row[name]);
        }

    }

}
