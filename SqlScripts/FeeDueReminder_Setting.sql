-- ============================================================================
-- FeeDueReminder_Setting.sql
-- Adds the "Fee Due Reminder" feature:
--   1) FeeDueReminderSetting table (enable/disable + day-of-month + last run)
--   2) Sidebar menu entry under Common Masters (with its own permission)
--   3) Grants the new permission to every role that already has the
--      'CommonMasters' module permission, so it appears for admins
--
-- Safe to re-run (all inserts are guarded).
-- ============================================================================

SET NOCOUNT ON;
GO

PRINT '=== Creating FeeDueReminderSetting table ===';
GO
CREATE TABLE FeeDueReminderSetting
(
    Id             INT IDENTITY(1,1) PRIMARY KEY,
    IsEnabled      BIT           NOT NULL DEFAULT 0,
    DayOfMonth     INT           NOT NULL DEFAULT 15,   -- 1..28
    LastRunDate    DATETIME      NULL,
    LastRunSummary NVARCHAR(500) NULL,
    UpdatedBy      NVARCHAR(100) NULL,
    UpdatedDate    DATETIME      NULL
);
GO
IF NOT EXISTS (SELECT 1 FROM FeeDueReminderSetting)
    INSERT INTO FeeDueReminderSetting (IsEnabled, DayOfMonth, UpdatedBy, UpdatedDate)
    VALUES (0, 15, N'system', GETDATE());
GO

PRINT '=== Adding Common Masters > Fee Due Reminder menu ===';
GO
DECLARE @permId BIGINT;

IF NOT EXISTS (SELECT 1 FROM AspNetPermissions WHERE PermissionName = N'Common Masters.Fee Due Reminder')
    INSERT INTO AspNetPermissions (PermissionName, EnteredBy, EntryDate)
    VALUES (N'Common Masters.Fee Due Reminder', N'system', GETDATE());

SELECT @permId = Id FROM AspNetPermissions WHERE PermissionName = N'Common Masters.Fee Due Reminder';

IF NOT EXISTS (SELECT 1 FROM SidebarMenu WHERE Controller = 'Common' AND Action = 'FeeDueReminder')
    INSERT INTO SidebarMenu (MainMenu, SubMenuItem, Controller, Action, Permission, Icon, SortOrder, UpdatedBy, UpdatedDate)
    SELECT N'Common Masters', N'Fee Due Reminder', 'Common', 'FeeDueReminder', @permId, N'fa fa-envelope',
           ISNULL(MAX(SortOrder), 0) + 1, N'system', GETDATE()
    FROM SidebarMenu;

-- Every role that can see the other Common Masters menus gets this one too
INSERT INTO AspnetRolePermission (RoleId, PermissionId, EnteredBy, EntryDate)
SELECT rp.RoleId, @permId, N'system', GETDATE()
FROM AspnetRolePermission rp
WHERE rp.PermissionId = 2   -- 'CommonMasters' module permission
  AND NOT EXISTS (SELECT 1 FROM AspnetRolePermission x
                  WHERE x.RoleId = rp.RoleId AND x.PermissionId = @permId);
GO

PRINT '=== Done ===';
GO
