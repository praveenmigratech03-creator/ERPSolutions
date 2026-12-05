/* ============================================================================
   Activity Log + Student Inactive Approval workflow
   ----------------------------------------------------------------------------
   Run this against the application database (e.g. EduStringsDemo).

   Creates:
     1. ActivityLog             - audit trail (who / what / when / IP address)
     2. StudentInactiveRequest  - deactivation requests that need confirmation
                                  from a user of a different role
   Adds sidebar menu entries & permissions:
     - School Setup       -> Activity Log              (Admin)
     - Student Management -> Inactive Approvals        (Admin, Staff)

   SAFE TO RE-RUN.
   ============================================================================ */

SET NOCOUNT ON;
GO

/* --------------------------------------------------------------------------
   1) Activity log
   -------------------------------------------------------------------------- */
IF OBJECT_ID('dbo.ActivityLog', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ActivityLog
    (
        Id            BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ActivityLog PRIMARY KEY,
        SchoolID      INT               NOT NULL,
        UserEmail     NVARCHAR(256)     NULL,
        UserRole      NVARCHAR(200)     NULL,
        Module        NVARCHAR(100)     NULL,
        ActionType    NVARCHAR(50)      NULL,
        EntityName    NVARCHAR(100)     NULL,
        EntityId      NVARCHAR(50)      NULL,
        Description   NVARCHAR(1000)    NULL,
        IPAddress     NVARCHAR(64)      NULL,
        BrowserInfo   NVARCHAR(300)     NULL,
        CreatedDate   DATETIME          NOT NULL CONSTRAINT DF_ActivityLog_CreatedDate DEFAULT (GETDATE())
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_ActivityLog_School_Created' AND object_id = OBJECT_ID('dbo.ActivityLog'))
    CREATE INDEX IX_ActivityLog_School_Created ON dbo.ActivityLog (SchoolID, CreatedDate DESC);
GO


/* --------------------------------------------------------------------------
   2) Student inactive request / approval
   -------------------------------------------------------------------------- */
IF OBJECT_ID('dbo.StudentInactiveRequest', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.StudentInactiveRequest
    (
        Id                    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StudentInactiveRequest PRIMARY KEY,
        AdmissionID           INT             NOT NULL,
        SchoolID              INT             NOT NULL,
        Reason                NVARCHAR(500)   NULL,
        AuthorityName         NVARCHAR(200)   NULL,
        AuthorityDesignation  NVARCHAR(200)   NULL,
        RequestedBy           NVARCHAR(256)   NULL,
        RequestedRole         NVARCHAR(100)   NULL,
        RequestedIP           NVARCHAR(64)    NULL,
        RequestedDate         DATETIME        NOT NULL CONSTRAINT DF_StudentInactiveRequest_RequestedDate DEFAULT (GETDATE()),
        Status                NVARCHAR(20)    NOT NULL CONSTRAINT DF_StudentInactiveRequest_Status DEFAULT ('Pending'),
        ReviewedBy            NVARCHAR(256)   NULL,
        ReviewedRole          NVARCHAR(100)   NULL,
        ReviewedIP            NVARCHAR(64)    NULL,
        ReviewedDate          DATETIME        NULL,
        ReviewRemarks         NVARCHAR(500)   NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_StudentInactiveRequest_Pending' AND object_id = OBJECT_ID('dbo.StudentInactiveRequest'))
    CREATE INDEX IX_StudentInactiveRequest_Pending ON dbo.StudentInactiveRequest (SchoolID, Status, AdmissionID);
GO


/* --------------------------------------------------------------------------
   3) Optional APAAR ID column (already present on most databases)
   -------------------------------------------------------------------------- */
IF COL_LENGTH('dbo.StudentDetails', 'ApaarId') IS NULL
    ALTER TABLE dbo.StudentDetails ADD ApaarId NVARCHAR(200) NULL;
GO


/* --------------------------------------------------------------------------
   4) Permissions + sidebar menus
   -------------------------------------------------------------------------- */
DECLARE @ActivityLogPermissionId BIGINT;
DECLARE @InactiveApprovalPermissionId BIGINT;

IF NOT EXISTS (SELECT 1 FROM dbo.AspNetPermissions WHERE PermissionName = 'School Setup.Activity Log')
    INSERT INTO dbo.AspNetPermissions (PermissionName, EnteredBy, EntryDate)
    VALUES ('School Setup.Activity Log', 'system', GETDATE());

SELECT @ActivityLogPermissionId = Id FROM dbo.AspNetPermissions WHERE PermissionName = 'School Setup.Activity Log';

IF NOT EXISTS (SELECT 1 FROM dbo.AspNetPermissions WHERE PermissionName = 'Student Management.Inactive Approvals')
    INSERT INTO dbo.AspNetPermissions (PermissionName, EnteredBy, EntryDate)
    VALUES ('Student Management.Inactive Approvals', 'system', GETDATE());

SELECT @InactiveApprovalPermissionId = Id FROM dbo.AspNetPermissions WHERE PermissionName = 'Student Management.Inactive Approvals';

-- Sidebar: School Setup -> Activity Log (Admin only)
IF NOT EXISTS (SELECT 1 FROM dbo.SidebarMenu WHERE Controller = 'ActivityLog' AND Action = 'Index')
    INSERT INTO dbo.SidebarMenu (MainMenu, SubMenuItem, Controller, Action, Permission, Icon, UpdatedBy, UpdatedDate, SortOrder)
    VALUES ('School Setup', 'Activity Log', 'ActivityLog', 'Index', @ActivityLogPermissionId, 'fa fa-university', 'system', GETDATE(), 990);

-- Sidebar: Student Management -> Inactive Approvals
IF NOT EXISTS (SELECT 1 FROM dbo.SidebarMenu WHERE Controller = 'ActivityLog' AND Action = 'InactiveApprovals')
    INSERT INTO dbo.SidebarMenu (MainMenu, SubMenuItem, Controller, Action, Permission, Icon, UpdatedBy, UpdatedDate, SortOrder)
    VALUES ('Student Management', 'Inactive Approvals', 'ActivityLog', 'InactiveApprovals', @InactiveApprovalPermissionId, 'fa fa-graduation-cap', 'system', GETDATE(), 991);

-- Grant page permissions
INSERT INTO dbo.AspnetRolePermission (RoleId, PermissionId, EnteredBy, EntryDate)
SELECT r.Id, @ActivityLogPermissionId, 'system', GETDATE()
FROM dbo.AspNetRoles r
WHERE r.Name IN ('Admin', 'SuperAdmin')
  AND NOT EXISTS (SELECT 1 FROM dbo.AspnetRolePermission rp WHERE rp.RoleId = r.Id AND rp.PermissionId = @ActivityLogPermissionId);

INSERT INTO dbo.AspnetRolePermission (RoleId, PermissionId, EnteredBy, EntryDate)
SELECT r.Id, @InactiveApprovalPermissionId, 'system', GETDATE()
FROM dbo.AspNetRoles r
WHERE r.Name IN ('Admin', 'SuperAdmin', 'Staff')
  AND NOT EXISTS (SELECT 1 FROM dbo.AspnetRolePermission rp WHERE rp.RoleId = r.Id AND rp.PermissionId = @InactiveApprovalPermissionId);
GO

PRINT 'ActivityLog + StudentInactiveRequest setup complete.';
GO
