using System;
using System.Collections.Generic;

namespace ERPSolutions.Models
{
    /// <summary>
    /// One editable design per school + document type (IDCARD / TC / CC).
    /// Admins can change every printable text block, colour, font and image.
    /// </summary>
    public class CertificateTemplate
    {
        public int TemplateID { get; set; }
        public int SchoolID { get; set; }
        public string DocumentType { get; set; }
        public string TemplateName { get; set; }

        public string SchoolNameOverride { get; set; }
        public string SchoolAddressOverride { get; set; }
        public string AffiliationNo { get; set; }

        public string LogoPath { get; set; }
        public string SignaturePath { get; set; }
        public string SignatureLabel { get; set; }

        public string Title { get; set; }
        public string SubTitle { get; set; }
        public string HeaderText { get; set; }
        public string BodyText { get; set; }
        public string FooterText { get; set; }

        public string PrimaryColor { get; set; }
        public string AccentColor { get; set; }
        public string TextColor { get; set; }
        public string FontFamily { get; set; }
        public int FontSize { get; set; }

        public string WatermarkText { get; set; }
        public bool ShowLogo { get; set; }
        public bool ShowPhoto { get; set; }
        public bool ShowSignature { get; set; }
        public bool ShowWatermark { get; set; }

        public string PaperSize { get; set; }
        public string Orientation { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }

    public class CertificateSchool
    {
        public int SchoolID { get; set; }
        public string SchoolName { get; set; }
        public string Address { get; set; }
        public string AffiliationNo { get; set; }
        public string LogoPath { get; set; }
        public string ContactNo { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
    }

    /// <summary>
    /// The admission + student + parent data used on every certificate.
    /// </summary>
    public class CertificateStudent
    {
        public int AdmissionID { get; set; }
        public int StudentID { get; set; }
        public string AdmissionNumber { get; set; }
        public string StudentName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }

        public string ClassName { get; set; }
        public string SectionName { get; set; }
        public string RollNo { get; set; }
        public string SessionName { get; set; }
        public string AdmissionDate { get; set; }
        public string DOB { get; set; }
        public string Gender { get; set; }
        public string BloodGroup { get; set; }
        public string Category { get; set; }
        public string Religion { get; set; }
        public string Nationality { get; set; }
        public string House { get; set; }

        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public string GuardianName { get; set; }
        public string ContactNo { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }

        public string AadharNo { get; set; }
        public string ApaarId { get; set; }
        public string PhotoPath { get; set; }
        public bool IsActive { get; set; }

        public string ClassSection
        {
            get
            {
                string section = (SectionName ?? "").Trim();
                string cls = (ClassName ?? "").Trim();
                if (string.IsNullOrWhiteSpace(section)) return cls;
                if (string.IsNullOrWhiteSpace(cls)) return section;
                return cls + " - " + section;
            }
        }

        public string Initials
        {
            get
            {
                string name = (StudentName ?? "").Trim();
                if (string.IsNullOrWhiteSpace(name)) return "?";
                var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 1) return parts[0].Substring(0, 1).ToUpperInvariant();
                return (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpperInvariant();
            }
        }
    }

    /// <summary>
    /// A TC / CC that has actually been issued. The student snapshot keeps a
    /// reprint identical even if the admission record is edited later.
    /// </summary>
    public class CertificateIssue
    {
        public int IssueID { get; set; }
        public int SchoolID { get; set; }
        public string DocumentType { get; set; }
        public string CertificateNo { get; set; }
        public int AdmissionID { get; set; }
        public int StudentID { get; set; }

        public DateTime? IssueDate { get; set; }
        public DateTime? DateOfApplication { get; set; }
        public DateTime? LeavingDate { get; set; }

        public string LastClassStudied { get; set; }
        public string PromotedToClass { get; set; }
        public string ReasonForLeaving { get; set; }
        public string Conduct { get; set; }
        public bool DuesCleared { get; set; }
        public string Remarks { get; set; }
        public string Nationality { get; set; }
        public string Failed { get; set; }
        public string SubjectsStudied { get; set; }
        public string GamesPlayed { get; set; }
        public string NccScout { get; set; }

        public string StudentSnapshotJson { get; set; }
        public string IssuedBy { get; set; }
        public DateTime? CreatedOn { get; set; }

        // Display-only fields, populated from the issue record / snapshot.
        public string StudentName { get; set; }
        public string AdmissionNumber { get; set; }
        public string ClassName { get; set; }
        public string SessionName { get; set; }
        public CertificateStudent Student { get; set; }
    }

    public class CertificateIssueInput
    {
        public string Type { get; set; }
        public int AdmissionId { get; set; }
        public string CertificateNo { get; set; }
        public DateTime? IssueDate { get; set; }
        public DateTime? DateOfApplication { get; set; }
        public DateTime? LeavingDate { get; set; }
        public string LastClassStudied { get; set; }
        public string PromotedToClass { get; set; }
        public string ReasonForLeaving { get; set; }
        public string Conduct { get; set; }
        public bool DuesCleared { get; set; }
        public string Remarks { get; set; }
        public string Nationality { get; set; }
        public string Failed { get; set; }
        public string SubjectsStudied { get; set; }
        public string GamesPlayed { get; set; }
        public string NccScout { get; set; }
    }

    public class CertificateLookup
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class CertificateRegisterViewModel
    {
        public string Type { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public List<CertificateIssue> Issues { get; set; } = new List<CertificateIssue>();
    }

    public class CertificateIssueFormViewModel
    {
        public string Type { get; set; }
        public string Title { get; set; }
        public CertificateStudent Student { get; set; }
        public CertificateTemplate Template { get; set; }
    }

    public class CertificateDesignViewModel
    {
        public string Type { get; set; }
        public string Title { get; set; }
        public CertificateTemplate Template { get; set; }
        public CertificateSchool School { get; set; }
    }

    public class IdCardPrintViewModel
    {
        public CertificateTemplate Template { get; set; }
        public CertificateSchool School { get; set; }
        public List<CertificateStudent> Students { get; set; } = new List<CertificateStudent>();
        public bool IncludeBack { get; set; }
        public bool IsPreview { get; set; }
        public string SessionLabel { get; set; }
    }

    public class CertificatePrintViewModel
    {
        public CertificateTemplate Template { get; set; }
        public CertificateSchool School { get; set; }
        public CertificateIssue Issue { get; set; }
        public CertificateStudent Student { get; set; }
        public bool IsPreview { get; set; }
    }
}
