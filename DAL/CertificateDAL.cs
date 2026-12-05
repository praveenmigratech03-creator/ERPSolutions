using ERPSolutions.Models;
using ERPSolutions.Services;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace ERPSolutions.DAL
{
    public class CertificateDAL
    {
        private readonly string _connectionString;
        private static readonly object SchemaLock = new object();
        private static bool _schemaReady;

        public CertificateDAL(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private SqlConnection OpenConnection()
        {
            var con = new SqlConnection(_connectionString);
            con.Open();
            return con;
        }

        /// <summary>
        /// Creates the two certificate tables on first use. The SQL script is
        /// also kept in SqlScripts for deployments that prefer to run it by hand.
        /// </summary>
        public void EnsureSchema()
        {
            if (_schemaReady) return;
            lock (SchemaLock)
            {
                if (_schemaReady) return;
                try
                {
                    using var con = OpenConnection();
                    using var cmd = new SqlCommand(@"
IF OBJECT_ID('dbo.CertificateTemplate', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CertificateTemplate
    (
        TemplateID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        SchoolID INT NOT NULL,
        DocumentType VARCHAR(10) NOT NULL,
        TemplateName NVARCHAR(150) NULL,
        SchoolNameOverride NVARCHAR(250) NULL,
        SchoolAddressOverride NVARCHAR(500) NULL,
        AffiliationNo NVARCHAR(100) NULL,
        LogoPath NVARCHAR(500) NULL,
        SignaturePath NVARCHAR(500) NULL,
        SignatureLabel NVARCHAR(150) NULL,
        Title NVARCHAR(200) NULL,
        SubTitle NVARCHAR(300) NULL,
        HeaderText NVARCHAR(500) NULL,
        BodyText NVARCHAR(MAX) NULL,
        FooterText NVARCHAR(500) NULL,
        PrimaryColor VARCHAR(20) NULL,
        AccentColor VARCHAR(20) NULL,
        TextColor VARCHAR(20) NULL,
        FontFamily VARCHAR(100) NULL,
        FontSize INT NULL,
        WatermarkText NVARCHAR(200) NULL,
        ShowLogo BIT NULL,
        ShowPhoto BIT NULL,
        ShowSignature BIT NULL,
        ShowWatermark BIT NULL,
        PaperSize VARCHAR(20) NULL,
        Orientation VARCHAR(20) NULL,
        UpdatedBy NVARCHAR(200) NULL,
        UpdatedOn DATETIME NULL
    );
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_CertificateTemplate_School_Type')
    CREATE UNIQUE INDEX UX_CertificateTemplate_School_Type
        ON dbo.CertificateTemplate(SchoolID, DocumentType);

IF OBJECT_ID('dbo.CertificateIssue', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CertificateIssue
    (
        IssueID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        SchoolID INT NOT NULL,
        DocumentType VARCHAR(10) NOT NULL,
        CertificateNo NVARCHAR(60) NULL,
        AdmissionID INT NOT NULL,
        StudentID INT NULL,
        StudentName NVARCHAR(250) NULL,
        AdmissionNumber NVARCHAR(100) NULL,
        ClassName NVARCHAR(150) NULL,
        SessionName NVARCHAR(100) NULL,
        IssueDate DATE NULL,
        DateOfApplication DATE NULL,
        LeavingDate DATE NULL,
        LastClassStudied NVARCHAR(100) NULL,
        PromotedToClass NVARCHAR(100) NULL,
        ReasonForLeaving NVARCHAR(500) NULL,
        Conduct NVARCHAR(100) NULL,
        DuesCleared BIT NULL,
        Remarks NVARCHAR(1000) NULL,
        Nationality NVARCHAR(100) NULL,
        Failed NVARCHAR(20) NULL,
        SubjectsStudied NVARCHAR(500) NULL,
        GamesPlayed NVARCHAR(250) NULL,
        NccScout NVARCHAR(250) NULL,
        StudentSnapshotJson NVARCHAR(MAX) NULL,
        IssuedBy NVARCHAR(200) NULL,
        CreatedOn DATETIME NULL
    );
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_CertificateIssue_School_Type')
    CREATE INDEX IX_CertificateIssue_School_Type
        ON dbo.CertificateIssue(SchoolID, DocumentType, IssueID);
", con);
                    cmd.ExecuteNonQuery();
                    _schemaReady = true;
                }
                catch
                {
                    // Restricted deployments may not allow CREATE TABLE from the
                    // application login. SqlScripts/Certificate_Module.sql can be
                    // run by a DBA; the rest of the module still works then.
                }
            }
        }

        public CertificateSchool GetSchool(int schoolId)
        {
            var school = new CertificateSchool { SchoolID = schoolId };
            using var con = OpenConnection();
            using var cmd = new SqlCommand(@"
SELECT TOP 1 schoolid, SchoolName, SchoolAddress1, SchoolAddress2, PinCode,
       ContactNo, Email, Website, AffNo, schoolLogo
FROM SchoolMasterData
WHERE schoolid = @SchoolID", con);
            cmd.Parameters.AddWithValue("@SchoolID", schoolId);
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                school.SchoolName = Text(r, "SchoolName");
                string line1 = Text(r, "SchoolAddress1");
                string line2 = Text(r, "SchoolAddress2");
                string pin = Text(r, "PinCode");
                school.Address = string.Join(", ", new[] { line1, line2, pin }.Where(x => !string.IsNullOrWhiteSpace(x)));
                school.AffiliationNo = Text(r, "AffNo");
                school.LogoPath = Text(r, "schoolLogo");
                school.ContactNo = Text(r, "ContactNo");
                school.Email = Text(r, "Email");
                school.Website = Text(r, "Website");
            }
            return school;
        }

        public CertificateTemplate GetTemplate(int schoolId, string documentType)
        {
            documentType = CertificateRenderer.NormalizeType(documentType);
            using var con = OpenConnection();
            using var cmd = new SqlCommand(@"
SELECT TOP 1 * FROM CertificateTemplate
WHERE SchoolID = @SchoolID AND DocumentType = @DocumentType", con);
            cmd.Parameters.AddWithValue("@SchoolID", schoolId);
            cmd.Parameters.AddWithValue("@DocumentType", documentType);
            using var r = cmd.ExecuteReader();
            if (!r.Read())
                return CertificateRenderer.CreateDefaultTemplate(schoolId, documentType);

            return new CertificateTemplate
            {
                TemplateID = Int(r, "TemplateID"),
                SchoolID = Int(r, "SchoolID"),
                DocumentType = Text(r, "DocumentType"),
                TemplateName = Text(r, "TemplateName"),
                SchoolNameOverride = Text(r, "SchoolNameOverride"),
                SchoolAddressOverride = Text(r, "SchoolAddressOverride"),
                AffiliationNo = Text(r, "AffiliationNo"),
                LogoPath = Text(r, "LogoPath"),
                SignaturePath = Text(r, "SignaturePath"),
                SignatureLabel = Text(r, "SignatureLabel"),
                Title = Text(r, "Title"),
                SubTitle = Text(r, "SubTitle"),
                HeaderText = Text(r, "HeaderText"),
                BodyText = Text(r, "BodyText"),
                FooterText = Text(r, "FooterText"),
                PrimaryColor = Text(r, "PrimaryColor"),
                AccentColor = Text(r, "AccentColor"),
                TextColor = Text(r, "TextColor"),
                FontFamily = Text(r, "FontFamily"),
                FontSize = Int(r, "FontSize"),
                WatermarkText = Text(r, "WatermarkText"),
                ShowLogo = Bool(r, "ShowLogo"),
                ShowPhoto = Bool(r, "ShowPhoto"),
                ShowSignature = Bool(r, "ShowSignature"),
                ShowWatermark = Bool(r, "ShowWatermark"),
                PaperSize = Text(r, "PaperSize"),
                Orientation = Text(r, "Orientation"),
                UpdatedBy = Text(r, "UpdatedBy"),
                UpdatedOn = Date(r, "UpdatedOn")
            };
        }

        public int SaveTemplate(CertificateTemplate template)
        {
            template.DocumentType = CertificateRenderer.NormalizeType(template.DocumentType);
            using var con = OpenConnection();
            using var cmd = new SqlCommand(@"
IF EXISTS (SELECT 1 FROM CertificateTemplate WHERE SchoolID=@SchoolID AND DocumentType=@DocumentType)
BEGIN
    UPDATE CertificateTemplate SET
        TemplateName=@TemplateName, SchoolNameOverride=@SchoolNameOverride,
        SchoolAddressOverride=@SchoolAddressOverride, AffiliationNo=@AffiliationNo,
        LogoPath=@LogoPath, SignaturePath=@SignaturePath, SignatureLabel=@SignatureLabel,
        Title=@Title, SubTitle=@SubTitle, HeaderText=@HeaderText, BodyText=@BodyText,
        FooterText=@FooterText, PrimaryColor=@PrimaryColor, AccentColor=@AccentColor,
        TextColor=@TextColor, FontFamily=@FontFamily, FontSize=@FontSize,
        WatermarkText=@WatermarkText, ShowLogo=@ShowLogo, ShowPhoto=@ShowPhoto,
        ShowSignature=@ShowSignature, ShowWatermark=@ShowWatermark,
        PaperSize=@PaperSize, Orientation=@Orientation,
        UpdatedBy=@UpdatedBy, UpdatedOn=GETDATE()
    WHERE SchoolID=@SchoolID AND DocumentType=@DocumentType;
    SELECT TemplateID FROM CertificateTemplate WHERE SchoolID=@SchoolID AND DocumentType=@DocumentType;
END
ELSE
BEGIN
    INSERT INTO CertificateTemplate
    (SchoolID, DocumentType, TemplateName, SchoolNameOverride, SchoolAddressOverride,
     AffiliationNo, LogoPath, SignaturePath, SignatureLabel, Title, SubTitle, HeaderText,
     BodyText, FooterText, PrimaryColor, AccentColor, TextColor, FontFamily, FontSize,
     WatermarkText, ShowLogo, ShowPhoto, ShowSignature, ShowWatermark, PaperSize,
     Orientation, UpdatedBy, UpdatedOn)
    VALUES
    (@SchoolID, @DocumentType, @TemplateName, @SchoolNameOverride, @SchoolAddressOverride,
     @AffiliationNo, @LogoPath, @SignaturePath, @SignatureLabel, @Title, @SubTitle, @HeaderText,
     @BodyText, @FooterText, @PrimaryColor, @AccentColor, @TextColor, @FontFamily, @FontSize,
     @WatermarkText, @ShowLogo, @ShowPhoto, @ShowSignature, @ShowWatermark, @PaperSize,
     @Orientation, @UpdatedBy, GETDATE());
    SELECT CAST(SCOPE_IDENTITY() AS INT);
END", con);
            cmd.Parameters.AddWithValue("@SchoolID", template.SchoolID);
            cmd.Parameters.AddWithValue("@DocumentType", template.DocumentType);
            cmd.Parameters.AddWithValue("@TemplateName", Val(template.TemplateName));
            cmd.Parameters.AddWithValue("@SchoolNameOverride", Val(template.SchoolNameOverride));
            cmd.Parameters.AddWithValue("@SchoolAddressOverride", Val(template.SchoolAddressOverride));
            cmd.Parameters.AddWithValue("@AffiliationNo", Val(template.AffiliationNo));
            cmd.Parameters.AddWithValue("@LogoPath", Val(template.LogoPath));
            cmd.Parameters.AddWithValue("@SignaturePath", Val(template.SignaturePath));
            cmd.Parameters.AddWithValue("@SignatureLabel", Val(template.SignatureLabel));
            cmd.Parameters.AddWithValue("@Title", Val(template.Title));
            cmd.Parameters.AddWithValue("@SubTitle", Val(template.SubTitle));
            cmd.Parameters.AddWithValue("@HeaderText", Val(template.HeaderText));
            cmd.Parameters.AddWithValue("@BodyText", Val(template.BodyText));
            cmd.Parameters.AddWithValue("@FooterText", Val(template.FooterText));
            cmd.Parameters.AddWithValue("@PrimaryColor", Val(template.PrimaryColor));
            cmd.Parameters.AddWithValue("@AccentColor", Val(template.AccentColor));
            cmd.Parameters.AddWithValue("@TextColor", Val(template.TextColor));
            cmd.Parameters.AddWithValue("@FontFamily", Val(template.FontFamily));
            cmd.Parameters.AddWithValue("@FontSize", template.FontSize <= 0 ? 12 : template.FontSize);
            cmd.Parameters.AddWithValue("@WatermarkText", Val(template.WatermarkText));
            cmd.Parameters.AddWithValue("@ShowLogo", template.ShowLogo);
            cmd.Parameters.AddWithValue("@ShowPhoto", template.ShowPhoto);
            cmd.Parameters.AddWithValue("@ShowSignature", template.ShowSignature);
            cmd.Parameters.AddWithValue("@ShowWatermark", template.ShowWatermark);
            cmd.Parameters.AddWithValue("@PaperSize", Val(template.PaperSize));
            cmd.Parameters.AddWithValue("@Orientation", Val(template.Orientation));
            cmd.Parameters.AddWithValue("@UpdatedBy", Val(template.UpdatedBy));

            object result = cmd.ExecuteScalar();
            return result == null ? 0 : Convert.ToInt32(result, CultureInfo.InvariantCulture);
        }

        public List<CertificateLookup> GetSessions(int schoolId)
        {
            return Lookup("SELECT SessionID AS Id, SessionName AS Name FROM SessionMaster WHERE SchoolID=@SchoolID ORDER BY SessionID DESC", schoolId);
        }

        public List<CertificateLookup> GetClasses(int schoolId)
        {
            return Lookup("SELECT classId AS Id, ClassName AS Name FROM Class WHERE SchoolID=@SchoolID ORDER BY ISNULL(OrderNo, 9999), ClassName", schoolId);
        }

        public List<CertificateLookup> GetSections()
        {
            return Lookup("SELECT SectionID AS Id, SectionName AS Name FROM Section ORDER BY ISNULL(OrderNo, 9999), SectionName", 0);
        }

        private List<CertificateLookup> Lookup(string sql, int schoolId)
        {
            var list = new List<CertificateLookup>();
            using var con = OpenConnection();
            using var cmd = new SqlCommand(sql, con);
            if (sql.Contains("@SchoolID"))
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new CertificateLookup
                {
                    Id = Int(r, "Id"),
                    Name = Text(r, "Name")
                });
            }
            return list;
        }

        public List<CertificateStudent> GetStudents(int schoolId, int sessionId, int classId, int sectionId,
            string search, bool activeOnly, List<int> admissionIds = null)
        {
            var list = new List<CertificateStudent>();
            using var con = OpenConnection();
            using var cmd = new SqlCommand(StudentSelectSql + @"
WHERE a.SchoolID = @SchoolID
  AND ISNULL(a.IsDeleted, 0) = 0
  AND (@SessionID = 0 OR a.Session = @SessionID)
  AND (@ClassID = 0 OR a.Class = @ClassID)
  AND (@SectionID = 0 OR a.Section = @SectionID)
  AND (@ActiveOnly = 0 OR ISNULL(a.IsActive, 1) = 1)
  AND (@Search = '' OR a.AdmissionNumber LIKE @Like OR s.FirstName LIKE @Like
       OR s.MiddleName LIKE @Like OR s.LastName LIKE @Like
       OR (ISNULL(s.FirstName,'') + ' ' + ISNULL(s.MiddleName,'') + ' ' + ISNULL(s.LastName,'')) LIKE @Like)
  AND (@IdFilter = '' OR a.AdmissionID IN (SELECT value FROM STRING_SPLIT(@IdFilter, ',')))
ORDER BY c.ClassName, sec.SectionName, s.FirstName, s.LastName", con);
            cmd.Parameters.AddWithValue("@SchoolID", schoolId);
            cmd.Parameters.AddWithValue("@SessionID", sessionId);
            cmd.Parameters.AddWithValue("@ClassID", classId);
            cmd.Parameters.AddWithValue("@SectionID", sectionId);
            cmd.Parameters.AddWithValue("@ActiveOnly", activeOnly ? 1 : 0);
            cmd.Parameters.AddWithValue("@Search", (search ?? "").Trim());
            cmd.Parameters.AddWithValue("@Like", "%" + (search ?? "").Trim() + "%");
            cmd.Parameters.AddWithValue("@IdFilter", admissionIds == null || admissionIds.Count == 0
                ? ""
                : string.Join(",", admissionIds.Where(x => x > 0).Distinct()));

            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(MapStudent(r));
            return list;
        }

        public CertificateStudent GetStudent(int schoolId, int admissionId)
        {
            using var con = OpenConnection();
            using var cmd = new SqlCommand(StudentSelectSql + @"
WHERE a.SchoolID = @SchoolID AND a.AdmissionID = @AdmissionID AND ISNULL(a.IsDeleted,0)=0", con);
            cmd.Parameters.AddWithValue("@SchoolID", schoolId);
            cmd.Parameters.AddWithValue("@AdmissionID", admissionId);
            using var r = cmd.ExecuteReader();
            return r.Read() ? MapStudent(r) : null;
        }

        private const string StudentSelectSql = @"
SELECT a.AdmissionID, a.StudentID, a.AdmissionNumber, a.RollNo,
       LTRIM(RTRIM(ISNULL(s.FirstName,'') + ' ' + ISNULL(s.MiddleName,'') + ' ' + ISNULL(s.LastName,''))) AS StudentName,
       s.FirstName, s.MiddleName, s.LastName, s.DOB, s.Gender,
       c.ClassName, sec.SectionName, ses.SessionName,
       CONVERT(VARCHAR(10), a.AdmissionDate, 103) AS AdmissionDate,
       ISNULL(bg.BloodGroupName,'') AS BloodGroup,
       ISNULL(cat.CategoryName,'') AS Category,
       ISNULL(rel.ReligionName,'') AS Religion,
       '' AS Nationality,
       ISNULL(h.HouseName,'') AS HouseName,
       ISNULL(p.FatherName,'') AS FatherName,
       ISNULL(p.MotherName,'') AS MotherName,
       ISNULL(p.GName,'') AS GuardianName,
       COALESCE(NULLIF(p.F_ContactNo,''), NULLIF(p.M_ContactNo,''), NULLIF(s.Stu_Mobile,''), '') AS ContactNo,
       COALESCE(NULLIF(p.F_Email,''), NULLIF(p.M_Email,''), NULLIF(s.Stu_Email,''), '') AS Email,
       ad.cor_Address AS AddressLine, ad.cor_Post AS AddressPost,
       cy.CityName AS AddressCity, st.StateName AS AddressState,
       ad.cor_PinCode AS AddressPin,
       s.AadharNo, s.ApaarId,
       COALESCE(NULLIF(a.StudentPhoto,''),
           (SELECT TOP 1 sd.FolderFilePath FROM StudentDocuments sd
            WHERE sd.AdmissionID = a.AdmissionID AND sd.DocumentID = 7 ORDER BY sd.Id DESC),
           (SELECT TOP 1 sd.FolderFilePath FROM StudentDocuments sd
            WHERE sd.StudentID = a.StudentID AND sd.DocumentID = 7 ORDER BY sd.Id DESC)) AS PhotoPath,
       CAST(ISNULL(a.IsActive,1) AS BIT) AS IsActive
FROM AdmissionDetails a
INNER JOIN StudentDetails s ON s.StudentID = a.StudentID
LEFT JOIN Class c ON c.classId = a.Class
LEFT JOIN Section sec ON sec.SectionID = a.Section
LEFT JOIN SessionMaster ses ON ses.SessionID = a.Session
LEFT JOIN ParentDetails p ON p.ParentID = s.ParentID
LEFT JOIN AddressDetails ad ON ad.AddressID = s.AddressID
LEFT JOIN City cy ON cy.CityID = ad.cor_City
LEFT JOIN State st ON st.StateID = ad.cor_State
LEFT JOIN BloodGroup bg ON bg.BloodGroupID = s.BloodGroup
LEFT JOIN Category cat ON cat.CategoryID = s.Category
LEFT JOIN ReligionMaster rel ON rel.ReligionID = s.Religion
LEFT JOIN HouseMaster h ON h.HouseID = a.House
";

        private static CertificateStudent MapStudent(SqlDataReader r)
        {
            var addressParts = new[]
            {
                Text(r, "AddressLine"), Text(r, "AddressPost"), Text(r, "AddressCity"),
                Text(r, "AddressState"), Text(r, "AddressPin")
            }.Where(x => !string.IsNullOrWhiteSpace(x) && x != "0").Distinct();

            string photo = Text(r, "PhotoPath");
            if (!string.IsNullOrWhiteSpace(photo))
                photo = "/" + photo.TrimStart('~', '/', '\\').Replace('\\', '/');

            return new CertificateStudent
            {
                AdmissionID = Int(r, "AdmissionID"),
                StudentID = Int(r, "StudentID"),
                AdmissionNumber = Text(r, "AdmissionNumber"),
                StudentName = Text(r, "StudentName"),
                FirstName = Text(r, "FirstName"),
                MiddleName = Text(r, "MiddleName"),
                LastName = Text(r, "LastName"),
                ClassName = Text(r, "ClassName"),
                SectionName = Text(r, "SectionName"),
                RollNo = Text(r, "RollNo"),
                SessionName = Text(r, "SessionName"),
                AdmissionDate = Text(r, "AdmissionDate"),
                DOB = Text(r, "DOB"),
                Gender = Text(r, "Gender"),
                BloodGroup = Text(r, "BloodGroup"),
                Category = Text(r, "Category"),
                Religion = Text(r, "Religion"),
                Nationality = Text(r, "Nationality"),
                House = Text(r, "HouseName"),
                FatherName = Text(r, "FatherName"),
                MotherName = Text(r, "MotherName"),
                GuardianName = Text(r, "GuardianName"),
                ContactNo = Text(r, "ContactNo"),
                Email = Text(r, "Email"),
                Address = string.Join(", ", addressParts),
                AadharNo = Text(r, "AadharNo"),
                ApaarId = Text(r, "ApaarId"),
                PhotoPath = photo,
                IsActive = Bool(r, "IsActive")
            };
        }

        public bool HasIssued(int schoolId, int admissionId, string documentType)
        {
            using var con = OpenConnection();
            using var cmd = new SqlCommand(@"
SELECT COUNT(1) FROM CertificateIssue
WHERE SchoolID=@SchoolID AND AdmissionID=@AdmissionID AND DocumentType=@Type", con);
            cmd.Parameters.AddWithValue("@SchoolID", schoolId);
            cmd.Parameters.AddWithValue("@AdmissionID", admissionId);
            cmd.Parameters.AddWithValue("@Type", CertificateRenderer.NormalizeType(documentType));
            return Convert.ToInt32(cmd.ExecuteScalar() ?? 0, CultureInfo.InvariantCulture) > 0;
        }

        public bool CertificateNoExists(int schoolId, string documentType, string certificateNo, int excludeIssueId)
        {
            if (string.IsNullOrWhiteSpace(certificateNo)) return false;
            using var con = OpenConnection();
            using var cmd = new SqlCommand(@"
SELECT COUNT(1) FROM CertificateIssue
WHERE SchoolID=@SchoolID AND DocumentType=@Type AND CertificateNo=@CertificateNo
  AND IssueID <> @ExcludeIssueID", con);
            cmd.Parameters.AddWithValue("@SchoolID", schoolId);
            cmd.Parameters.AddWithValue("@Type", CertificateRenderer.NormalizeType(documentType));
            cmd.Parameters.AddWithValue("@CertificateNo", certificateNo.Trim());
            cmd.Parameters.AddWithValue("@ExcludeIssueID", excludeIssueId);
            return Convert.ToInt32(cmd.ExecuteScalar() ?? 0, CultureInfo.InvariantCulture) > 0;
        }

        public int SaveIssue(CertificateIssue issue, out string error)
        {
            error = null;
            try
            {
                using var con = OpenConnection();
                using var tx = con.BeginTransaction();
                using var cmd = new SqlCommand(@"
INSERT INTO CertificateIssue
(SchoolID, DocumentType, CertificateNo, AdmissionID, StudentID, StudentName, AdmissionNumber,
 ClassName, SessionName, IssueDate, DateOfApplication, LeavingDate, LastClassStudied,
 PromotedToClass, ReasonForLeaving, Conduct, DuesCleared, Remarks, Nationality, Failed,
 SubjectsStudied, GamesPlayed, NccScout, StudentSnapshotJson, IssuedBy, CreatedOn)
VALUES
(@SchoolID, @DocumentType, @CertificateNo, @AdmissionID, @StudentID, @StudentName, @AdmissionNumber,
 @ClassName, @SessionName, @IssueDate, @DateOfApplication, @LeavingDate, @LastClassStudied,
 @PromotedToClass, @ReasonForLeaving, @Conduct, @DuesCleared, @Remarks, @Nationality, @Failed,
 @SubjectsStudied, @GamesPlayed, @NccScout, @StudentSnapshotJson, @IssuedBy, GETDATE());
SELECT CAST(SCOPE_IDENTITY() AS INT);", con, tx);

                cmd.Parameters.AddWithValue("@SchoolID", issue.SchoolID);
                cmd.Parameters.AddWithValue("@DocumentType", issue.DocumentType);
                cmd.Parameters.AddWithValue("@CertificateNo", Val(issue.CertificateNo));
                cmd.Parameters.AddWithValue("@AdmissionID", issue.AdmissionID);
                cmd.Parameters.AddWithValue("@StudentID", issue.StudentID);
                cmd.Parameters.AddWithValue("@StudentName", Val(issue.StudentName));
                cmd.Parameters.AddWithValue("@AdmissionNumber", Val(issue.AdmissionNumber));
                cmd.Parameters.AddWithValue("@ClassName", Val(issue.ClassName));
                cmd.Parameters.AddWithValue("@SessionName", Val(issue.SessionName));
                cmd.Parameters.AddWithValue("@IssueDate", (object)issue.IssueDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DateOfApplication", (object)issue.DateOfApplication ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LeavingDate", (object)issue.LeavingDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastClassStudied", Val(issue.LastClassStudied));
                cmd.Parameters.AddWithValue("@PromotedToClass", Val(issue.PromotedToClass));
                cmd.Parameters.AddWithValue("@ReasonForLeaving", Val(issue.ReasonForLeaving));
                cmd.Parameters.AddWithValue("@Conduct", Val(issue.Conduct));
                cmd.Parameters.AddWithValue("@DuesCleared", issue.DuesCleared);
                cmd.Parameters.AddWithValue("@Remarks", Val(issue.Remarks));
                cmd.Parameters.AddWithValue("@Nationality", Val(issue.Nationality));
                cmd.Parameters.AddWithValue("@Failed", Val(issue.Failed));
                cmd.Parameters.AddWithValue("@SubjectsStudied", Val(issue.SubjectsStudied));
                cmd.Parameters.AddWithValue("@GamesPlayed", Val(issue.GamesPlayed));
                cmd.Parameters.AddWithValue("@NccScout", Val(issue.NccScout));
                cmd.Parameters.AddWithValue("@StudentSnapshotJson", Val(issue.StudentSnapshotJson));
                cmd.Parameters.AddWithValue("@IssuedBy", Val(issue.IssuedBy));

                int issueId = Convert.ToInt32(cmd.ExecuteScalar(), CultureInfo.InvariantCulture);

                if (string.IsNullOrWhiteSpace(issue.CertificateNo))
                {
                    string prefix = issue.DocumentType == CertificateRenderer.CharacterCertificate ? "CC" : "TC";
                    string year = (issue.IssueDate ?? DateTime.Today).Year.ToString(CultureInfo.InvariantCulture);
                    string number = prefix + "/" + year + "/" + issueId.ToString("D4", CultureInfo.InvariantCulture);
                    using var update = new SqlCommand("UPDATE CertificateIssue SET CertificateNo=@No WHERE IssueID=@Id", con, tx);
                    update.Parameters.AddWithValue("@No", number);
                    update.Parameters.AddWithValue("@Id", issueId);
                    update.ExecuteNonQuery();
                    issue.CertificateNo = number;
                }

                tx.Commit();
                issue.IssueID = issueId;
                return issueId;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return 0;
            }
        }

        public List<CertificateIssue> GetIssues(int schoolId, string documentType)
        {
            var list = new List<CertificateIssue>();
            using var con = OpenConnection();
            using var cmd = new SqlCommand(@"
SELECT * FROM CertificateIssue
WHERE SchoolID=@SchoolID AND DocumentType=@Type
ORDER BY IssueID DESC", con);
            cmd.Parameters.AddWithValue("@SchoolID", schoolId);
            cmd.Parameters.AddWithValue("@Type", CertificateRenderer.NormalizeType(documentType));
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(MapIssue(r));
            return list;
        }

        public CertificateIssue GetIssue(int schoolId, int issueId)
        {
            using var con = OpenConnection();
            using var cmd = new SqlCommand(@"
SELECT * FROM CertificateIssue WHERE SchoolID=@SchoolID AND IssueID=@IssueID", con);
            cmd.Parameters.AddWithValue("@SchoolID", schoolId);
            cmd.Parameters.AddWithValue("@IssueID", issueId);
            CertificateIssue issue = null;
            using (var r = cmd.ExecuteReader())
            {
                if (r.Read())
                    issue = MapIssue(r);
            }
            if (issue == null) return null;

            if (!string.IsNullOrWhiteSpace(issue.StudentSnapshotJson))
            {
                try
                {
                    issue.Student = JsonConvert.DeserializeObject<CertificateStudent>(issue.StudentSnapshotJson);
                }
                catch { }
            }
            if (issue.Student == null)
                issue.Student = GetStudent(schoolId, issue.AdmissionID);
            return issue;
        }

        private static CertificateIssue MapIssue(SqlDataReader r)
        {
            return new CertificateIssue
            {
                IssueID = Int(r, "IssueID"),
                SchoolID = Int(r, "SchoolID"),
                DocumentType = Text(r, "DocumentType"),
                CertificateNo = Text(r, "CertificateNo"),
                AdmissionID = Int(r, "AdmissionID"),
                StudentID = Int(r, "StudentID"),
                StudentName = Text(r, "StudentName"),
                AdmissionNumber = Text(r, "AdmissionNumber"),
                ClassName = Text(r, "ClassName"),
                SessionName = Text(r, "SessionName"),
                IssueDate = Date(r, "IssueDate"),
                DateOfApplication = Date(r, "DateOfApplication"),
                LeavingDate = Date(r, "LeavingDate"),
                LastClassStudied = Text(r, "LastClassStudied"),
                PromotedToClass = Text(r, "PromotedToClass"),
                ReasonForLeaving = Text(r, "ReasonForLeaving"),
                Conduct = Text(r, "Conduct"),
                DuesCleared = Bool(r, "DuesCleared"),
                Remarks = Text(r, "Remarks"),
                Nationality = Text(r, "Nationality"),
                Failed = Text(r, "Failed"),
                SubjectsStudied = Text(r, "SubjectsStudied"),
                GamesPlayed = Text(r, "GamesPlayed"),
                NccScout = Text(r, "NccScout"),
                StudentSnapshotJson = Text(r, "StudentSnapshotJson"),
                IssuedBy = Text(r, "IssuedBy"),
                CreatedOn = Date(r, "CreatedOn")
            };
        }

        private static object Val(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        private static string Text(SqlDataReader r, string column)
        {
            try
            {
                int i = r.GetOrdinal(column);
                return r.IsDBNull(i) ? "" : Convert.ToString(r.GetValue(i), CultureInfo.InvariantCulture).Trim();
            }
            catch { return ""; }
        }

        private static int Int(SqlDataReader r, string column)
        {
            int i = r.GetOrdinal(column);
            return r.IsDBNull(i) ? 0 : Convert.ToInt32(r.GetValue(i), CultureInfo.InvariantCulture);
        }

        private static bool Bool(SqlDataReader r, string column)
        {
            int i = r.GetOrdinal(column);
            if (r.IsDBNull(i)) return false;
            object value = r.GetValue(i);
            if (value is bool b) return b;
            return Convert.ToInt32(value, CultureInfo.InvariantCulture) != 0;
        }

        private static DateTime? Date(SqlDataReader r, string column)
        {
            int i = r.GetOrdinal(column);
            return r.IsDBNull(i) ? (DateTime?)null : Convert.ToDateTime(r.GetValue(i), CultureInfo.InvariantCulture);
        }
    }
}
