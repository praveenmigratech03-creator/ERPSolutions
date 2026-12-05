using ERPSolutions.DAL;
using ERPSolutions.Models;
using ERPSolutions.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;

namespace ERPSolutions.Controllers
{
    public class CertificatesController : Controller
    {
        private readonly CertificateDAL _certificates;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<CertificatesController> _logger;
        private readonly HelperDAL _helper = new HelperDAL();

        private static readonly string[] AllowedImageExtensions = { ".png", ".jpg", ".jpeg", ".webp" };
        private const long MaxImageBytes = 2 * 1024 * 1024; // 2 MB

        public CertificatesController(IConfiguration configuration, IWebHostEnvironment environment,
            ILogger<CertificatesController> logger)
        {
            _certificates = new CertificateDAL(configuration);
            _environment = environment;
            _logger = logger;
            _certificates.EnsureSchema();
        }

        private int CurrentSchoolId()
        {
            string email = User?.FindFirst(ClaimTypes.Email)?.Value ?? "";
            return _helper.getSchoolId(email);
        }

        private string CurrentUserEmail()
        {
            return User?.FindFirst(ClaimTypes.Email)?.Value ?? "";
        }

        private bool IsCertificateAdmin()
        {
            return User.IsInRole("Admin") || User.IsInRole("Super Admin") || User.IsInRole("SuperAdmin");
        }

        // ====================================================================
        // ID CARDS
        // ====================================================================
        public IActionResult IdCards()
        {
            int schoolId = CurrentSchoolId();
            ViewBag.Sessions = _certificates.GetSessions(schoolId);
            ViewBag.Classes = _certificates.GetClasses(schoolId);
            ViewBag.Sections = _certificates.GetSections();
            return View();
        }

        [HttpGet]
        public JsonResult GetIdCardStudents(int sessionId = 0, int classId = 0, int sectionId = 0, string search = "")
        {
            try
            {
                int schoolId = CurrentSchoolId();
                var students = _certificates.GetStudents(schoolId, sessionId, classId, sectionId, search, true);
                var rows = students.Select(s => new
                {
                    admissionId = s.AdmissionID,
                    studentName = s.StudentName,
                    admissionNumber = s.AdmissionNumber,
                    className = s.ClassName,
                    sectionName = s.SectionName,
                    classSection = s.ClassSection,
                    rollNo = s.RollNo,
                    sessionName = s.SessionName,
                    dob = CertificateRenderer.FormatDate(s.DOB),
                    fatherName = s.FatherName,
                    contactNo = s.ContactNo,
                    photoPath = s.PhotoPath,
                    isActive = s.IsActive
                }).ToList();
                return Json(new { success = true, data = rows });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Unable to load ID card students");
                return Json(new { success = false, message = ex.Message, data = new List<object>() });
            }
        }

        [HttpGet]
        public IActionResult PrintIdCards(string ids, bool back = false, bool preview = false)
        {
            try
            {
                int schoolId = CurrentSchoolId();
                var selectedIds = ParseIds(ids);
                List<CertificateStudent> students;

                if (preview)
                {
                    students = _certificates.GetStudents(schoolId, 0, 0, 0, "", true).Take(1).ToList();
                    if (students.Count == 0)
                        students.Add(SampleStudent());
                }
                else
                {
                    if (selectedIds.Count == 0)
                    {
                        TempData["Errormsg"] = "Please select at least one student.";
                        return RedirectToAction(nameof(IdCards));
                    }
                    students = _certificates.GetStudents(schoolId, 0, 0, 0, "", true, selectedIds);
                }

                if (students.Count == 0)
                {
                    TempData["Errormsg"] = "No matching students were found.";
                    return RedirectToAction(nameof(IdCards));
                }

                var model = new IdCardPrintViewModel
                {
                    Template = _certificates.GetTemplate(schoolId, CertificateRenderer.IdCard),
                    School = _certificates.GetSchool(schoolId),
                    Students = students,
                    IncludeBack = back,
                    IsPreview = preview,
                    SessionLabel = CertificateRenderer.SessionValidity(students[0].SessionName)
                };
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to build ID cards");
                TempData["Errormsg"] = "Unable to generate ID cards. Please try again.";
                return RedirectToAction(nameof(IdCards));
            }
        }

        // ====================================================================
        // TRANSFER / CHARACTER CERTIFICATES
        // ====================================================================
        public IActionResult TransferCertificates()
        {
            return IssueList(CertificateRenderer.TransferCertificate);
        }

        public IActionResult CharacterCertificates()
        {
            return IssueList(CertificateRenderer.CharacterCertificate);
        }

        private IActionResult IssueList(string type)
        {
            int schoolId = CurrentSchoolId();
            type = CertificateRenderer.NormalizeType(type);
            var model = new CertificateRegisterViewModel
            {
                Type = type,
                Title = CertificateRenderer.TypeLabel(type) + " Register",
                Description = type == CertificateRenderer.TransferCertificate
                    ? "Issue and reprint transfer certificates with a permanent TC number."
                    : "Issue and reprint character certificates with a permanent certificate number.",
                Issues = _certificates.GetIssues(schoolId, type)
            };
            return View("IssueList", model);
        }

        [HttpGet]
        public JsonResult SearchStudents(string term, string mode = "TC")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(term) || term.Trim().Length < 2)
                    return Json(new { success = true, data = new List<object>() });

                int schoolId = CurrentSchoolId();
                var students = _certificates.GetStudents(schoolId, 0, 0, 0, term.Trim(), false).Take(25);
                var rows = students.Select(s => new
                {
                    admissionId = s.AdmissionID,
                    studentName = s.StudentName,
                    admissionNumber = s.AdmissionNumber,
                    classSection = s.ClassSection,
                    sessionName = s.SessionName,
                    fatherName = s.FatherName,
                    isActive = s.IsActive
                }).ToList();
                return Json(new { success = true, data = rows });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message, data = new List<object>() });
            }
        }

        [HttpGet]
        public IActionResult IssueCertificate(string type, int admissionId)
        {
            type = CertificateRenderer.NormalizeType(type);
            if (type == CertificateRenderer.IdCard)
                return RedirectToAction(nameof(IdCards));

            int schoolId = CurrentSchoolId();
            var student = _certificates.GetStudent(schoolId, admissionId);
            if (student == null)
            {
                TempData["Errormsg"] = "Student record not found.";
                return RedirectToAction(type == CertificateRenderer.TransferCertificate
                    ? nameof(TransferCertificates) : nameof(CharacterCertificates));
            }

            var existing = _certificates.GetIssues(schoolId, type)
                .FirstOrDefault(i => i.AdmissionID == admissionId);
            if (existing != null)
            {
                TempData["Successmsg"] = "A " + CertificateRenderer.TypeLabel(type) +
                    " has already been issued for this student. You can reprint it below.";
                return RedirectToAction(nameof(PrintCertificate), new { id = existing.IssueID });
            }

            var model = new CertificateIssueFormViewModel
            {
                Type = type,
                Title = "Issue " + CertificateRenderer.TypeLabel(type),
                Student = student,
                Template = _certificates.GetTemplate(schoolId, type)
            };
            return View("IssueCertificate", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveCertificate(CertificateIssueInput input)
        {
            string type = CertificateRenderer.NormalizeType(input.Type);
            if (type == CertificateRenderer.IdCard)
                return RedirectToAction(nameof(IdCards));

            int schoolId = CurrentSchoolId();
            var student = _certificates.GetStudent(schoolId, input.AdmissionId);
            if (student == null)
            {
                TempData["Errormsg"] = "Student record not found.";
                return RedirectToAction(type == CertificateRenderer.TransferCertificate
                    ? nameof(TransferCertificates) : nameof(CharacterCertificates));
            }

            if (_certificates.HasIssued(schoolId, input.AdmissionId, type))
            {
                TempData["Errormsg"] = "A " + CertificateRenderer.TypeLabel(type) + " is already issued for this student.";
                return RedirectToAction(type == CertificateRenderer.TransferCertificate
                    ? nameof(TransferCertificates) : nameof(CharacterCertificates));
            }

            if (type == CertificateRenderer.TransferCertificate && string.IsNullOrWhiteSpace(input.ReasonForLeaving))
                ModelState.AddModelError("ReasonForLeaving", "Please enter the reason for leaving.");

            if (string.IsNullOrWhiteSpace(input.LastClassStudied))
                input.LastClassStudied = student.ClassName;

            if (string.IsNullOrWhiteSpace(input.Conduct))
                input.Conduct = "Good";

            if (string.IsNullOrWhiteSpace(input.Nationality))
                input.Nationality = "Indian";

            if (string.IsNullOrWhiteSpace(input.Failed))
                input.Failed = "No";

            if (!input.IssueDate.HasValue)
                input.IssueDate = DateTime.Today;

            string certificateNo = (input.CertificateNo ?? "").Trim();
            if (!string.IsNullOrWhiteSpace(certificateNo) &&
                _certificates.CertificateNoExists(schoolId, type, certificateNo, 0))
            {
                ModelState.AddModelError("CertificateNo", "This certificate number is already used. Leave it blank to generate one automatically.");
            }

            if (!ModelState.IsValid)
            {
                var vm = new CertificateIssueFormViewModel
                {
                    Type = type,
                    Title = "Issue " + CertificateRenderer.TypeLabel(type),
                    Student = student,
                    Template = _certificates.GetTemplate(schoolId, type)
                };
                return View("IssueCertificate", vm);
            }

            var issue = new CertificateIssue
            {
                SchoolID = schoolId,
                DocumentType = type,
                CertificateNo = certificateNo,
                AdmissionID = student.AdmissionID,
                StudentID = student.StudentID,
                StudentName = student.StudentName,
                AdmissionNumber = student.AdmissionNumber,
                ClassName = student.ClassSection,
                SessionName = student.SessionName,
                IssueDate = input.IssueDate,
                DateOfApplication = input.DateOfApplication,
                LeavingDate = input.LeavingDate,
                LastClassStudied = input.LastClassStudied,
                PromotedToClass = input.PromotedToClass,
                ReasonForLeaving = input.ReasonForLeaving,
                Conduct = input.Conduct,
                DuesCleared = input.DuesCleared,
                Remarks = input.Remarks,
                Nationality = input.Nationality,
                Failed = input.Failed,
                SubjectsStudied = input.SubjectsStudied,
                GamesPlayed = input.GamesPlayed,
                NccScout = input.NccScout,
                StudentSnapshotJson = JsonConvert.SerializeObject(student),
                IssuedBy = CurrentUserEmail()
            };

            int issueId = _certificates.SaveIssue(issue, out string error);
            if (issueId <= 0)
            {
                _logger.LogError("Unable to save certificate: {Error}", error);
                TempData["Errormsg"] = "Unable to save the certificate. Please try again.";
                return RedirectToAction(nameof(IssueCertificate), new { type, admissionId = input.AdmissionId });
            }

            TempData["Successmsg"] = CertificateRenderer.TypeLabel(type) + " " + issue.CertificateNo + " issued successfully.";
            return RedirectToAction(nameof(PrintCertificate), new { id = issueId });
        }

        [HttpGet]
        public IActionResult PrintCertificate(int id, bool preview = false)
        {
            int schoolId = CurrentSchoolId();
            var issue = _certificates.GetIssue(schoolId, id);
            if (issue == null)
            {
                TempData["Errormsg"] = "Certificate record not found.";
                return RedirectToAction(nameof(TransferCertificates));
            }

            var model = new CertificatePrintViewModel
            {
                Template = _certificates.GetTemplate(schoolId, issue.DocumentType),
                School = _certificates.GetSchool(schoolId),
                Issue = issue,
                Student = issue.Student ?? _certificates.GetStudent(schoolId, issue.AdmissionID),
                IsPreview = preview
            };
            return View(model);
        }

        // ====================================================================
        // DESIGN EDITOR (ADMIN ONLY)
        // ====================================================================
        [HttpGet]
        public IActionResult Design(string type = "IDCARD")
        {
            if (!IsCertificateAdmin())
                return RedirectToAction("AccessDenied", "Home");

            type = CertificateRenderer.NormalizeType(type);
            int schoolId = CurrentSchoolId();
            var model = new CertificateDesignViewModel
            {
                Type = type,
                Title = "Design " + CertificateRenderer.TypeLabel(type),
                Template = _certificates.GetTemplate(schoolId, type),
                School = _certificates.GetSchool(schoolId)
            };
            ViewBag.Placeholders = CertificateRenderer.PlaceholderList();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Design(CertificateTemplate template, IFormFile logoFile, IFormFile signatureFile,
            bool removeLogo = false, bool removeSignature = false)
        {
            if (!IsCertificateAdmin())
                return RedirectToAction("AccessDenied", "Home");

            int schoolId = CurrentSchoolId();
            string type = CertificateRenderer.NormalizeType(template.DocumentType);
            template.SchoolID = schoolId;
            template.DocumentType = type;
            template.UpdatedBy = CurrentUserEmail();

            var existing = _certificates.GetTemplate(schoolId, type);
            string warning = "";

            // A blank saved design should still get the default body text if the
            // admin never typed one, instead of printing an empty certificate.
            if (string.IsNullOrWhiteSpace(template.Title))
                template.Title = existing.Title;
            if (string.IsNullOrWhiteSpace(template.BodyText))
                template.BodyText = existing.BodyText;

            if (removeLogo)
            {
                template.LogoPath = "";
            }
            else if (logoFile != null && logoFile.Length > 0)
            {
                template.LogoPath = SaveDesignImage(logoFile, "logo", ref warning) ?? existing.LogoPath;
            }
            else
            {
                template.LogoPath = existing.LogoPath;
            }

            if (removeSignature)
            {
                template.SignaturePath = "";
            }
            else if (signatureFile != null && signatureFile.Length > 0)
            {
                template.SignaturePath = SaveDesignImage(signatureFile, "signature", ref warning) ?? existing.SignaturePath;
            }
            else
            {
                template.SignaturePath = existing.SignaturePath;
            }

            if (template.FontSize <= 0)
                template.FontSize = existing.FontSize > 0 ? existing.FontSize : 12;

            int result = _certificates.SaveTemplate(template);
            if (result <= 0)
                TempData["Errormsg"] = "Unable to save the design. Please try again.";
            else if (!string.IsNullOrWhiteSpace(warning))
                TempData["Errormsg"] = warning;
            else
                TempData["Successmsg"] = CertificateRenderer.TypeLabel(type) + " design saved successfully.";

            return RedirectToAction(nameof(Design), new { type });
        }

        [HttpGet]
        public IActionResult DesignPreview(string type = "IDCARD")
        {
            if (!IsCertificateAdmin())
                return RedirectToAction("AccessDenied", "Home");

            type = CertificateRenderer.NormalizeType(type);
            int schoolId = CurrentSchoolId();
            var template = _certificates.GetTemplate(schoolId, type);
            var school = _certificates.GetSchool(schoolId);
            var student = _certificates.GetStudents(schoolId, 0, 0, 0, "", true).FirstOrDefault() ?? SampleStudent();

            if (type == CertificateRenderer.IdCard)
            {
                return View("PrintIdCards", new IdCardPrintViewModel
                {
                    Template = template,
                    School = school,
                    Students = new List<CertificateStudent> { student },
                    IncludeBack = true,
                    IsPreview = true,
                    SessionLabel = CertificateRenderer.SessionValidity(student.SessionName)
                });
            }

            var issue = new CertificateIssue
            {
                SchoolID = schoolId,
                DocumentType = type,
                CertificateNo = type == CertificateRenderer.TransferCertificate ? "TC/2026/0001" : "CC/2026/0001",
                AdmissionID = student.AdmissionID,
                StudentID = student.StudentID,
                StudentName = student.StudentName,
                AdmissionNumber = student.AdmissionNumber,
                ClassName = student.ClassSection,
                SessionName = student.SessionName,
                IssueDate = DateTime.Today,
                DateOfApplication = DateTime.Today,
                LeavingDate = DateTime.Today,
                LastClassStudied = student.ClassName,
                PromotedToClass = "Next Class",
                ReasonForLeaving = "Parent's request / relocation",
                Conduct = "Good",
                DuesCleared = true,
                Remarks = "",
                Nationality = "Indian",
                Failed = "No",
                SubjectsStudied = "English, Hindi, Mathematics, Science, Social Science",
                GamesPlayed = "Football, Athletics",
                NccScout = "No",
                Student = student,
                IssuedBy = CurrentUserEmail()
            };

            return View("PrintCertificate", new CertificatePrintViewModel
            {
                Template = template,
                School = school,
                Issue = issue,
                Student = student,
                IsPreview = true
            });
        }

        private string SaveDesignImage(IFormFile file, string prefix, ref string warning)
        {
            string extension = Path.GetExtension(file.FileName ?? "").ToLowerInvariant();
            if (!AllowedImageExtensions.Contains(extension))
            {
                warning = "The " + prefix + " was not saved. Allowed formats: PNG, JPG, JPEG, WEBP.";
                return null;
            }
            if (file.Length > MaxImageBytes)
            {
                warning = "The " + prefix + " was not saved. Maximum size is 2 MB.";
                return null;
            }

            string folder = Path.Combine(_environment.WebRootPath, "uploads", "certificate-designs");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string fileName = prefix + "-" + Guid.NewGuid().ToString("N") + extension;
            string physical = Path.Combine(folder, fileName);
            using (var stream = new FileStream(physical, FileMode.Create))
            {
                file.CopyTo(stream);
            }
            return "/uploads/certificate-designs/" + fileName;
        }

        private static List<int> ParseIds(string ids)
        {
            var result = new List<int>();
            if (string.IsNullOrWhiteSpace(ids)) return result;
            foreach (string part in ids.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (int.TryParse(part, out int id) && id > 0 && !result.Contains(id))
                    result.Add(id);
            }
            return result;
        }

        private static CertificateStudent SampleStudent()
        {
            return new CertificateStudent
            {
                AdmissionID = 0,
                StudentID = 0,
                AdmissionNumber = "ADM/2026/0001",
                StudentName = "Aarav Sharma",
                FirstName = "Aarav",
                LastName = "Sharma",
                ClassName = "Class X",
                SectionName = "A",
                RollNo = "12",
                SessionName = "2026-2027",
                AdmissionDate = "01/04/2022",
                DOB = "12/05/2010",
                Gender = "Male",
                BloodGroup = "B+",
                Category = "General",
                Religion = "Hindu",
                Nationality = "Indian",
                FatherName = "Rohit Sharma",
                MotherName = "Priya Sharma",
                ContactNo = "9876543210",
                Email = "parent@example.com",
                Address = "123, MG Road, New Delhi - 110001",
                IsActive = true
            };
        }
    }
}
