/* ============================================================
   CERTIFICATE MODULE (ID cards, Transfer Certificate, Character Certificate)
   Run this once against the school database. The application also
   creates the two tables on first use, but the menu/permissions
   below must be seeded by this script.
   ============================================================ */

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
END;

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
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_CertificateIssue_School_Type')
    CREATE INDEX IX_CertificateIssue_School_Type
        ON dbo.CertificateIssue(SchoolID, DocumentType, IssueID);

/* ---------- Page permissions ---------- */
IF NOT EXISTS (SELECT 1 FROM AspNetPermissions WHERE PermissionName = 'Certificates')
    INSERT INTO AspNetPermissions (PermissionName, EnteredBy, EntryDate)
    VALUES ('Certificates', 'system', GETDATE());

IF NOT EXISTS (SELECT 1 FROM AspNetPermissions WHERE PermissionName = 'Certificates.Student ID Cards')
    INSERT INTO AspNetPermissions (PermissionName, EnteredBy, EntryDate)
    VALUES ('Certificates.Student ID Cards', 'system', GETDATE());

IF NOT EXISTS (SELECT 1 FROM AspNetPermissions WHERE PermissionName = 'Certificates.Transfer Certificate')
    INSERT INTO AspNetPermissions (PermissionName, EnteredBy, EntryDate)
    VALUES ('Certificates.Transfer Certificate', 'system', GETDATE());

IF NOT EXISTS (SELECT 1 FROM AspNetPermissions WHERE PermissionName = 'Certificates.Character Certificate')
    INSERT INTO AspNetPermissions (PermissionName, EnteredBy, EntryDate)
    VALUES ('Certificates.Character Certificate', 'system', GETDATE());

IF NOT EXISTS (SELECT 1 FROM AspNetPermissions WHERE PermissionName = 'Certificates.Design Templates')
    INSERT INTO AspNetPermissions (PermissionName, EnteredBy, EntryDate)
    VALUES ('Certificates.Design Templates', 'system', GETDATE());

/* ---------- Sidebar menu ---------- */
IF NOT EXISTS (SELECT 1 FROM SidebarMenu WHERE Controller = 'Certificates' AND Action = 'IdCards')
    INSERT INTO SidebarMenu (MainMenu, SubMenuItem, Controller, Action, Permission, Icon, UpdatedBy, UpdatedDate, SortOrder)
    SELECT 'Certificates', 'Student ID Cards', 'Certificates', 'IdCards', Id, 'fa fa-id-card', 'system', GETDATE(), 401
    FROM AspNetPermissions WHERE PermissionName = 'Certificates.Student ID Cards';

IF NOT EXISTS (SELECT 1 FROM SidebarMenu WHERE Controller = 'Certificates' AND Action = 'TransferCertificates')
    INSERT INTO SidebarMenu (MainMenu, SubMenuItem, Controller, Action, Permission, Icon, UpdatedBy, UpdatedDate, SortOrder)
    SELECT 'Certificates', 'Transfer Certificate', 'Certificates', 'TransferCertificates', Id, 'fa fa-file-text-o', 'system', GETDATE(), 402
    FROM AspNetPermissions WHERE PermissionName = 'Certificates.Transfer Certificate';

IF NOT EXISTS (SELECT 1 FROM SidebarMenu WHERE Controller = 'Certificates' AND Action = 'CharacterCertificates')
    INSERT INTO SidebarMenu (MainMenu, SubMenuItem, Controller, Action, Permission, Icon, UpdatedBy, UpdatedDate, SortOrder)
    SELECT 'Certificates', 'Character Certificate', 'Certificates', 'CharacterCertificates', Id, 'fa fa-certificate', 'system', GETDATE(), 403
    FROM AspNetPermissions WHERE PermissionName = 'Certificates.Character Certificate';

IF NOT EXISTS (SELECT 1 FROM SidebarMenu WHERE Controller = 'Certificates' AND Action = 'Design')
    INSERT INTO SidebarMenu (MainMenu, SubMenuItem, Controller, Action, Permission, Icon, UpdatedBy, UpdatedDate, SortOrder)
    SELECT 'Certificates', 'Design Templates', 'Certificates', 'Design', Id, 'fa fa-paint-brush', 'system', GETDATE(), 404
    FROM AspNetPermissions WHERE PermissionName = 'Certificates.Design Templates';

/* ---------- Role permissions ---------- */
/* Admin + Super Admin: full module, including design. */
INSERT INTO AspnetRolePermission (RoleId, PermissionId, EnteredBy, EntryDate)
SELECT r.Id, p.Id, 'system', GETDATE()
FROM AspNetRoles r
CROSS JOIN AspNetPermissions p
WHERE r.Name IN ('Admin', 'Super Admin', 'SuperAdmin')
  AND p.PermissionName IN
      ('Certificates', 'Certificates.Student ID Cards', 'Certificates.Transfer Certificate',
       'Certificates.Character Certificate', 'Certificates.Design Templates')
  AND NOT EXISTS (
      SELECT 1 FROM AspnetRolePermission rp WHERE rp.RoleId = r.Id AND rp.PermissionId = p.Id
  );

/* Staff: can print ID cards and issue TC / CC, but cannot change designs. */
INSERT INTO AspnetRolePermission (RoleId, PermissionId, EnteredBy, EntryDate)
SELECT r.Id, p.Id, 'system', GETDATE()
FROM AspNetRoles r
CROSS JOIN AspNetPermissions p
WHERE r.Name = 'Staff'
  AND p.PermissionName IN
      ('Certificates.Student ID Cards', 'Certificates.Transfer Certificate', 'Certificates.Character Certificate')
  AND NOT EXISTS (
      SELECT 1 FROM AspnetRolePermission rp WHERE rp.RoleId = r.Id AND rp.PermissionId = p.Id
  );
