-- ============================================================================
-- Leave Management (Admin managed)
--   * HolidayMaster    - school holidays shown in the leave calendar
--   * LeaveTypeMaster  - leave types (Casual, Sick, ...) used by staff leaves
--   * StaffLeave       - leave records entered/approved by an administrator
--
-- Nothing in these tables is ever hard deleted: rows are flagged IsDeleted so
-- the admin can still open the record and see who removed it and why.
--
-- Also adds the "Leave Management" menu (Holiday Master, Leave Types and
-- Staff Leaves) for the Admin role.
-- ============================================================================

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- ---------------------------------------------------------------------------
-- HolidayMaster
-- ---------------------------------------------------------------------------
IF OBJECT_ID('dbo.HolidayMaster') IS NULL
BEGIN
    CREATE TABLE dbo.HolidayMaster
    (
        HolidayID     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_HolidayMaster PRIMARY KEY,
        SchoolID      INT               NOT NULL,
        HolidayName   NVARCHAR(200)     NOT NULL,
        HolidayDate   DATE              NOT NULL,
        HolidayType   NVARCHAR(50)      NULL,
        Description   NVARCHAR(500)     NULL,
        IsDeleted     BIT               NOT NULL CONSTRAINT DF_HolidayMaster_IsDeleted DEFAULT (0),
        DeletedBy     NVARCHAR(200)     NULL,
        DeletedOn     DATETIME          NULL,
        EnteredBy     NVARCHAR(200)     NULL,
        EnteredOn     DATETIME          NOT NULL CONSTRAINT DF_HolidayMaster_EnteredOn DEFAULT (GETDATE()),
        UpdatedBy     NVARCHAR(200)     NULL,
        UpdatedOn     DATETIME          NULL
    );

    CREATE INDEX IX_HolidayMaster_School_Date ON dbo.HolidayMaster (SchoolID, HolidayDate);
END
GO

-- ---------------------------------------------------------------------------
-- LeaveTypeMaster
-- ---------------------------------------------------------------------------
IF OBJECT_ID('dbo.LeaveTypeMaster') IS NULL
BEGIN
    CREATE TABLE dbo.LeaveTypeMaster
    (
        LeaveTypeID    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_LeaveTypeMaster PRIMARY KEY,
        SchoolID       INT               NOT NULL,
        LeaveTypeName  NVARCHAR(100)     NOT NULL,
        IsPaid         BIT               NOT NULL CONSTRAINT DF_LeaveTypeMaster_IsPaid DEFAULT (1),
        MaxPerYear     INT               NULL,
        IsDeleted      BIT               NOT NULL CONSTRAINT DF_LeaveTypeMaster_IsDeleted DEFAULT (0),
        DeletedBy      NVARCHAR(200)     NULL,
        DeletedOn      DATETIME          NULL,
        EnteredBy      NVARCHAR(200)     NULL,
        EnteredOn      DATETIME          NOT NULL CONSTRAINT DF_LeaveTypeMaster_EnteredOn DEFAULT (GETDATE()),
        UpdatedBy      NVARCHAR(200)     NULL,
        UpdatedOn      DATETIME          NULL
    );

    CREATE INDEX IX_LeaveTypeMaster_School ON dbo.LeaveTypeMaster (SchoolID, LeaveTypeName);
END
GO

-- ---------------------------------------------------------------------------
-- StaffLeave
-- ---------------------------------------------------------------------------
IF OBJECT_ID('dbo.StaffLeave') IS NULL
BEGIN
    CREATE TABLE dbo.StaffLeave
    (
        LeaveID       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StaffLeave PRIMARY KEY,
        SchoolID      INT               NOT NULL,
        StaffEmail    NVARCHAR(256)     NULL,
        StaffName     NVARCHAR(200)     NOT NULL,
        LeaveTypeID   INT               NULL,
        FromDate      DATE              NOT NULL,
        ToDate        DATE              NOT NULL,
        TotalDays     INT               NOT NULL CONSTRAINT DF_StaffLeave_TotalDays DEFAULT (1),
        Reason        NVARCHAR(500)     NULL,
        Status        NVARCHAR(20)      NOT NULL CONSTRAINT DF_StaffLeave_Status DEFAULT ('Approved'),
        Remarks       NVARCHAR(500)     NULL,
        IsDeleted     BIT               NOT NULL CONSTRAINT DF_StaffLeave_IsDeleted DEFAULT (0),
        DeletedBy     NVARCHAR(200)     NULL,
        DeletedOn     DATETIME          NULL,
        EnteredBy     NVARCHAR(200)     NULL,
        EnteredOn     DATETIME          NOT NULL CONSTRAINT DF_StaffLeave_EnteredOn DEFAULT (GETDATE()),
        UpdatedBy     NVARCHAR(200)     NULL,
        UpdatedOn     DATETIME          NULL
    );

    CREATE INDEX IX_StaffLeave_School_Dates ON dbo.StaffLeave (SchoolID, FromDate, ToDate);
END
GO

-- ---------------------------------------------------------------------------
-- Permissions for the new module and its pages
-- ---------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.AspNetPermissions WHERE PermissionName = 'Leave Management')
    INSERT INTO dbo.AspNetPermissions (PermissionName, EnteredBy, EntryDate)
    VALUES ('Leave Management', 'system-upgrade', GETDATE());

IF NOT EXISTS (SELECT 1 FROM dbo.AspNetPermissions WHERE PermissionName = 'Leave Management.Holiday Master')
    INSERT INTO dbo.AspNetPermissions (PermissionName, EnteredBy, EntryDate)
    VALUES ('Leave Management.Holiday Master', 'system-upgrade', GETDATE());

IF NOT EXISTS (SELECT 1 FROM dbo.AspNetPermissions WHERE PermissionName = 'Leave Management.Leave Types')
    INSERT INTO dbo.AspNetPermissions (PermissionName, EnteredBy, EntryDate)
    VALUES ('Leave Management.Leave Types', 'system-upgrade', GETDATE());

IF NOT EXISTS (SELECT 1 FROM dbo.AspNetPermissions WHERE PermissionName = 'Leave Management.Staff Leaves')
    INSERT INTO dbo.AspNetPermissions (PermissionName, EnteredBy, EntryDate)
    VALUES ('Leave Management.Staff Leaves', 'system-upgrade', GETDATE());
GO

-- Grant the whole module (and its pages) to Admin / SuperAdmin / Principal
INSERT INTO dbo.AspnetRolePermission (RoleId, PermissionId, EnteredBy, EntryDate)
SELECT r.Id, p.Id, 'system-upgrade', GETDATE()
FROM dbo.AspNetRoles r
CROSS JOIN dbo.AspNetPermissions p
WHERE r.Name IN ('Admin', 'SuperAdmin', 'Principal')
  AND p.PermissionName IN
      ('Leave Management',
       'Leave Management.Holiday Master',
       'Leave Management.Leave Types',
       'Leave Management.Staff Leaves')
  AND NOT EXISTS (SELECT 1 FROM dbo.AspnetRolePermission rp
                  WHERE rp.RoleId = r.Id AND rp.PermissionId = p.Id);
GO

-- ---------------------------------------------------------------------------
-- Sidebar menu
-- ---------------------------------------------------------------------------
DECLARE @HolidayPermission INT = (SELECT TOP 1 Id FROM dbo.AspNetPermissions
                                  WHERE PermissionName = 'Leave Management.Holiday Master');
DECLARE @LeaveTypePermission INT = (SELECT TOP 1 Id FROM dbo.AspNetPermissions
                                    WHERE PermissionName = 'Leave Management.Leave Types');
DECLARE @StaffLeavePermission INT = (SELECT TOP 1 Id FROM dbo.AspNetPermissions
                                     WHERE PermissionName = 'Leave Management.Staff Leaves');

IF NOT EXISTS (SELECT 1 FROM dbo.SidebarMenu WHERE Controller = 'LeaveManagement' AND Action = 'Holidays')
    INSERT INTO dbo.SidebarMenu (MainMenu, SubMenuItem, Controller, Action, Permission, Icon, UpdatedBy, UpdatedDate, SortOrder)
    VALUES ('Leave Management', 'Holiday Master', 'LeaveManagement', 'Holidays', @HolidayPermission, 'fa fa-calendar-alt', 'system-upgrade', GETDATE(), 200);

IF NOT EXISTS (SELECT 1 FROM dbo.SidebarMenu WHERE Controller = 'LeaveManagement' AND Action = 'LeaveTypes')
    INSERT INTO dbo.SidebarMenu (MainMenu, SubMenuItem, Controller, Action, Permission, Icon, UpdatedBy, UpdatedDate, SortOrder)
    VALUES ('Leave Management', 'Leave Types', 'LeaveManagement', 'LeaveTypes', @LeaveTypePermission, 'fa fa-calendar-alt', 'system-upgrade', GETDATE(), 201);

IF NOT EXISTS (SELECT 1 FROM dbo.SidebarMenu WHERE Controller = 'LeaveManagement' AND Action = 'Index')
    INSERT INTO dbo.SidebarMenu (MainMenu, SubMenuItem, Controller, Action, Permission, Icon, UpdatedBy, UpdatedDate, SortOrder)
    VALUES ('Leave Management', 'Staff Leaves', 'LeaveManagement', 'Index', @StaffLeavePermission, 'fa fa-calendar-alt', 'system-upgrade', GETDATE(), 202);

-- Make sure the module always shows a calendar icon in the side bar
-- (older installs were created without an icon).
UPDATE dbo.SidebarMenu
SET Icon = 'fa fa-calendar-alt', UpdatedBy = 'system-upgrade', UpdatedDate = GETDATE()
WHERE MainMenu = 'Leave Management' AND (Icon IS NULL OR LTRIM(RTRIM(Icon)) = '');
GO
