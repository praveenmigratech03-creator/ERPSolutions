using ERPSolutions.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;

namespace ERPSolutions.Services
{
    /// <summary>
    /// Builds the default CBSE-style wording and replaces the {Placeholders}
    /// used by an admin-edited certificate design.
    /// </summary>
    public static class CertificateRenderer
    {
        public const string IdCard = "IDCARD";
        public const string TransferCertificate = "TC";
        public const string CharacterCertificate = "CC";

        public static readonly string[] Types = { IdCard, TransferCertificate, CharacterCertificate };

        public static string NormalizeType(string type)
        {
            string value = (type ?? "").Trim().ToUpperInvariant();
            if (value == "ID" || value == "IDCARD" || value == "ID-CARD") return IdCard;
            if (value == "TC" || value == "TRANSFER" || value == "TRANSFERCERTIFICATE") return TransferCertificate;
            if (value == "CC" || value == "CHARACTER" || value == "CHARACTERCERTIFICATE") return CharacterCertificate;
            return IdCard;
        }

        public static string TypeLabel(string type)
        {
            switch (NormalizeType(type))
            {
                case TransferCertificate: return "Transfer Certificate";
                case CharacterCertificate: return "Character Certificate";
                default: return "Student ID Card";
            }
        }

        public static CertificateTemplate CreateDefaultTemplate(int schoolId, string type)
        {
            type = NormalizeType(type);
            var template = new CertificateTemplate
            {
                SchoolID = schoolId,
                DocumentType = type,
                TemplateName = TypeLabel(type) + " - Default",
                Title = TypeLabel(type).ToUpperInvariant(),
                SubTitle = "",
                HeaderText = "",
                FooterText = "This document is issued from the school records and is valid only with the Principal's signature and the school seal.",
                SignatureLabel = "Principal",
                PrimaryColor = "#0d3b66",
                AccentColor = "#c8a24a",
                TextColor = "#1f2937",
                FontFamily = "Arial",
                FontSize = type == IdCard ? 9 : 13,
                ShowLogo = true,
                ShowPhoto = true,
                ShowSignature = true,
                ShowWatermark = false,
                WatermarkText = "",
                PaperSize = "A4",
                Orientation = "Portrait"
            };

            if (type == TransferCertificate)
            {
                template.Title = "TRANSFER CERTIFICATE";
                template.SubTitle = "Issued as per the records maintained by the school";
                template.BodyText =
                    "This is to certify that {StudentName}, {SonDaughter} of Shri {FatherName} and Smt. {MotherName}, " +
                    "was admitted to this school on {AdmissionDate} in class {ClassName} and studied up to class {LastClassStudied} " +
                    "during the academic session {Session}.\r\n\r\n" +
                    "{HeShe} was born on {DOB} and belongs to the {Category} category. " +
                    "{HeShe} has paid all dues payable to the school up to the date of leaving: {DuesStatus}.\r\n\r\n" +
                    "During the period of study, {his/her} conduct and character were found to be {Conduct}. " +
                    "{HeShe} is being promoted to class {PromotedToClass}. " +
                    "The certificate is issued on {IssueDate} on the written request of the parent/guardian.\r\n\r\n" +
                    "Reason for leaving: {ReasonForLeaving}.";
            }
            else if (type == CharacterCertificate)
            {
                template.Title = "CHARACTER CERTIFICATE";
                template.SubTitle = "Issued as per the records maintained by the school";
                template.BodyText =
                    "This is to certify that {StudentName}, {SonDaughter} of Shri {FatherName} and Smt. {MotherName}, " +
                    "was a bona fide student of this school from {AdmissionDate} to {LeavingDate} and studied in class {LastClassStudied} " +
                    "during the academic session {Session}.\r\n\r\n" +
                    "During {his/her} stay in the school, {his/her} conduct and character were found to be {Conduct}. " +
                    "{HeShe} bears a good moral character and was not involved in any act of indiscipline.\r\n\r\n" +
                    "We wish {him/her} all the best in future endeavours.";
            }
            else
            {
                template.Title = "STUDENT IDENTITY CARD";
                template.SubTitle = "Academic Session {Session}";
                template.BodyText =
                    "1. This identity card is the property of the school and is not transferable.\r\n" +
                    "2. It must be carried by the student every day and produced on demand.\r\n" +
                    "3. Loss of this card must be reported to the school office immediately.\r\n" +
                    "4. If found, please return it to the school office.";
                template.FooterText = "If found, please return to the school office.";
                template.SignatureLabel = "Principal";
            }

            return template;
        }

        public static string SchoolName(CertificateTemplate template, CertificateSchool school)
        {
            if (template != null && !string.IsNullOrWhiteSpace(template.SchoolNameOverride))
                return template.SchoolNameOverride.Trim();
            return school?.SchoolName ?? "";
        }

        public static string SchoolAddress(CertificateTemplate template, CertificateSchool school)
        {
            if (template != null && !string.IsNullOrWhiteSpace(template.SchoolAddressOverride))
                return template.SchoolAddressOverride.Trim();
            return school?.Address ?? "";
        }

        public static string AffiliationNo(CertificateTemplate template, CertificateSchool school)
        {
            if (template != null && !string.IsNullOrWhiteSpace(template.AffiliationNo))
                return template.AffiliationNo.Trim();
            return school?.AffiliationNo ?? "";
        }

        public static string FormatDate(DateTime? date)
        {
            return date.HasValue ? date.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) : "";
        }

        /// <summary>DOB is stored as text in the legacy admission table.</summary>
        public static string FormatDate(string raw)
        {
            DateTime parsed;
            if (TryParseDate(raw, out parsed))
                return parsed.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            return (raw ?? "").Trim();
        }

        /// <summary>
        /// Date of birth in words, required on the CBSE transfer certificate
        /// (e.g. "Thirty First July Two Thousand Ten").
        /// </summary>
        public static string DateInWords(string raw)
        {
            DateTime parsed;
            if (!TryParseDate(raw, out parsed)) return "";
            return NumberToWords(parsed.Day) + " " + parsed.ToString("MMMM", CultureInfo.InvariantCulture) +
                   " " + NumberToWords(parsed.Year);
        }

        private static bool TryParseDate(string raw, out DateTime parsed)
        {
            parsed = default(DateTime);
            if (string.IsNullOrWhiteSpace(raw)) return false;
            string value = raw.Trim();
            string[] formats =
            {
                "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy",
                "yyyy-MM-dd", "yyyy/MM/dd", "MM/dd/yyyy", "M/d/yyyy",
                "dd MMM yyyy", "d MMM yyyy", "dd MMMM yyyy", "d MMMM yyyy"
            };
            return DateTime.TryParseExact(value, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed)
                || DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed);
        }

        private static string NumberToWords(int number)
        {
            if (number <= 0) return "Zero";
            string[] ones =
            {
                "", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine",
                "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen",
                "Seventeen", "Eighteen", "Nineteen"
            };
            string[] tens =
            {
                "", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety"
            };

            if (number < 20) return ones[number];
            if (number < 100)
                return tens[number / 10] + (number % 10 > 0 ? " " + ones[number % 10] : "");
            if (number < 1000)
                return ones[number / 100] + " Hundred" +
                       (number % 100 > 0 ? " " + NumberToWords(number % 100) : "");
            return NumberToWords(number / 1000) + " Thousand" +
                   (number % 1000 > 0 ? " " + NumberToWords(number % 1000) : "");
        }

        public static string RenderText(string text, CertificateStudent student, CertificateIssue issue,
            CertificateTemplate template, CertificateSchool school)
        {
            if (string.IsNullOrEmpty(text)) return "";
            var values = BuildValues(student, issue, template, school);

            // Encode the admin-authored template first so a design can never
            // inject markup; placeholders are then replaced with encoded values.
            string html = WebUtility.HtmlEncode(text);
            html = Regex.Replace(html, "\\{([A-Za-z0-9/]+)\\}", match =>
            {
                string key = match.Groups[1].Value;
                return values.TryGetValue(key, out string value) ? WebUtility.HtmlEncode(value ?? "") : "";
            }, RegexOptions.IgnoreCase);

            return html.Replace("\r\n", "\n").Replace("\n", "<br />");
        }

        public static string RenderInline(string text, CertificateStudent student, CertificateIssue issue,
            CertificateTemplate template, CertificateSchool school)
        {
            if (string.IsNullOrEmpty(text)) return "";
            var values = BuildValues(student, issue, template, school);
            string html = WebUtility.HtmlEncode(text);
            return Regex.Replace(html, "\\{([A-Za-z0-9/]+)\\}", match =>
            {
                string key = match.Groups[1].Value;
                return values.TryGetValue(key, out string value) ? WebUtility.HtmlEncode(value ?? "") : "";
            }, RegexOptions.IgnoreCase);
        }

        public static Dictionary<string, string> BuildValues(CertificateStudent student, CertificateIssue issue,
            CertificateTemplate template, CertificateSchool school)
        {
            student = student ?? new CertificateStudent();
            issue = issue ?? new CertificateIssue();
            template = template ?? new CertificateTemplate();
            school = school ?? new CertificateSchool();

            bool female = string.Equals((student.Gender ?? "").Trim(), "female", StringComparison.OrdinalIgnoreCase)
                          || string.Equals((student.Gender ?? "").Trim(), "f", StringComparison.OrdinalIgnoreCase);

            string heShe = female ? "She" : "He";
            string hisHer = female ? "her" : "his";
            string himHer = female ? "her" : "him";
            string sonDaughter = female ? "daughter" : "son";
            string lastClass = string.IsNullOrWhiteSpace(issue.LastClassStudied) ? student.ClassName : issue.LastClassStudied;
            string leavingDate = FormatDate(issue.LeavingDate);
            string issueDate = FormatDate(issue.IssueDate);

            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "StudentName", student.StudentName ?? "" },
                { "FirstName", student.FirstName ?? "" },
                { "MiddleName", student.MiddleName ?? "" },
                { "LastName", student.LastName ?? "" },
                { "FatherName", student.FatherName ?? "" },
                { "MotherName", student.MotherName ?? "" },
                { "GuardianName", student.GuardianName ?? "" },
                { "AdmissionNo", student.AdmissionNumber ?? "" },
                { "AdmissionNumber", student.AdmissionNumber ?? "" },
                { "AdmissionDate", FormatDate(student.AdmissionDate) },
                { "DOB", FormatDate(student.DOB) },
                { "DateOfBirth", FormatDate(student.DOB) },
                { "DOBWords", DateInWords(student.DOB) },
                { "Class", student.ClassName ?? "" },
                { "ClassName", student.ClassName ?? "" },
                { "Section", student.SectionName ?? "" },
                { "ClassSection", student.ClassSection ?? "" },
                { "RollNo", student.RollNo ?? "" },
                { "Session", student.SessionName ?? "" },
                { "Gender", student.Gender ?? "" },
                { "BloodGroup", student.BloodGroup ?? "" },
                { "Category", student.Category ?? "" },
                { "Religion", student.Religion ?? "" },
                { "Nationality", string.IsNullOrWhiteSpace(issue.Nationality) ? (student.Nationality ?? "") : issue.Nationality },
                { "Address", student.Address ?? "" },
                { "ContactNo", student.ContactNo ?? "" },
                { "Email", student.Email ?? "" },
                { "AadharNo", student.AadharNo ?? "" },
                { "APAARId", student.ApaarId ?? "" },
                { "House", student.House ?? "" },
                { "IssueDate", issueDate },
                { "LeavingDate", leavingDate },
                { "DateOfApplication", FormatDate(issue.DateOfApplication) },
                { "CertificateNo", issue.CertificateNo ?? "" },
                { "TCNo", issue.CertificateNo ?? "" },
                { "LastClassStudied", lastClass ?? "" },
                { "PromotedToClass", issue.PromotedToClass ?? "" },
                { "ReasonForLeaving", issue.ReasonForLeaving ?? "" },
                { "Conduct", issue.Conduct ?? "" },
                { "Remarks", issue.Remarks ?? "" },
                { "DuesStatus", issue.DuesCleared ? "Yes" : "No" },
                { "DuesCleared", issue.DuesCleared ? "Yes" : "No" },
                { "Failed", issue.Failed ?? "No" },
                { "SubjectsStudied", issue.SubjectsStudied ?? "" },
                { "GamesPlayed", issue.GamesPlayed ?? "" },
                { "NCCScout", issue.NccScout ?? "" },
                { "SchoolName", SchoolName(template, school) },
                { "SchoolAddress", SchoolAddress(template, school) },
                { "AffiliationNo", AffiliationNo(template, school) },
                { "SchoolPhone", school.ContactNo ?? "" },
                { "SchoolEmail", school.Email ?? "" },
                { "SchoolWebsite", school.Website ?? "" },
                { "HeShe", heShe },
                { "he/she", heShe.ToLowerInvariant() },
                { "his/her", hisHer },
                { "him/her", himHer },
                { "SonDaughter", sonDaughter },
                { "son/daughter", sonDaughter },
                { "SignatureLabel", template.SignatureLabel ?? "Principal" },
                { "SessionLabel", SessionValidity(student.SessionName) }
            };
        }

        public static string SessionValidity(string sessionName)
        {
            string session = (sessionName ?? "").Trim();
            if (string.IsNullOrEmpty(session)) return "";
            var years = Regex.Matches(session, "\\d{4}");
            if (years.Count >= 2)
                return "01/04/" + years[0].Value + " to 31/03/" + years[years.Count - 1].Value;
            if (years.Count == 1)
                return "Academic session " + session;
            return session;
        }

        public static IEnumerable<string> PlaceholderList()
        {
            return new[]
            {
                "{StudentName}", "{FirstName}", "{LastName}", "{FatherName}", "{MotherName}",
                "{AdmissionNo}", "{AdmissionDate}", "{DOB}", "{DOBWords}", "{Class}", "{Section}", "{ClassSection}",
                "{RollNo}", "{Session}", "{Gender}", "{BloodGroup}", "{Category}", "{Religion}",
                "{Nationality}", "{Address}", "{ContactNo}", "{Email}", "{AadharNo}", "{APAARId}", "{House}",
                "{HeShe}", "{his/her}", "{him/her}", "{SonDaughter}",
                "{IssueDate}", "{LeavingDate}", "{DateOfApplication}", "{CertificateNo}", "{TCNo}",
                "{LastClassStudied}", "{PromotedToClass}", "{ReasonForLeaving}", "{Conduct}",
                "{DuesStatus}", "{Failed}", "{SubjectsStudied}", "{GamesPlayed}", "{NCCScout}", "{Remarks}",
                "{SchoolName}", "{SchoolAddress}", "{AffiliationNo}", "{SessionLabel}", "{SignatureLabel}"
            };
        }
    }
}
