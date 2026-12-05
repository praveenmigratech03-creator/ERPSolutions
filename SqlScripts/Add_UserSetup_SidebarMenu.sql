-- ============================================================================
-- Add_UserSetup_SidebarMenu.sql
-- ----------------------------------------------------------------------------
-- Adds a "User Setup" section to the (DB driven) left navigation:
--   * User Setup > User Role Master  (SetUp/UserRoleMaster)
--       Assign roles to an account and change its registered (login) email id.
--   * User Setup > School User       (SetUp/SchoolUser)
--       List the school users and change an account's registered email id.
--
-- Both pages are admin only. The "Registered Email ID (Login Email)" field on
-- User Role Master and the ChangeUserEmail endpoint are gated on the
-- Admin / Super Admin role, so the permissions are granted to those two roles
-- only (Staff / Student keep the current behaviour).
--
-- Note: adding the SidebarMenu rows also makes the two pages permission
-- managed - before this, sp_CheckUserPermission allowed every signed in user
-- to open them because no SidebarMenu row existed for those controller/action
-- pairs.
--
-- Safe to re-run (all inserts are guarded).
-- ============================================================================

SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
GO

PRINT '=== 1) Permissions ===';
GO
-- Module permission: the name (spaces removed) has to match the sidebar
-- section name "User Setup", that is how GetSidebarMenuByUser and
-- sp_CheckUserPermission resolve module level access.
IF NOT EXISTS (SELECT 1 FROM AspNetPermissions WHERE PermissionName = N'UserSetup')
    INSERT INTO AspNetPermissions (PermissionName, EnteredBy, EntryDate)
    VALUES (N'UserSetup', N'system', GETDATE());
GO

-- Page level permissions, named "<MainMenu>.<SubMenuItem>" like the rest.
IF NOT EXISTS (SELECT 1 FROM AspNetPermissions WHERE PermissionName = N'User Setup.User Role Master')
    INSERT INTO AspNetPermissions (PermissionName, EnteredBy, EntryDate)
    VALUES (N'User Setup.User Role Master', N'system', GETDATE());
GO
IF NOT EXISTS (SELECT 1 FROM AspNetPermissions WHERE PermissionName = N'User Setup.School User')
    INSERT INTO AspNetPermissions (PermissionName, EnteredBy, EntryDate)
    VALUES (N'User Setup.School User', N'system', GETDATE());
GO

PRINT '=== 2) Sidebar menu entries ===';
GO
DECLARE @permRoleMaster BIGINT, @permSchoolUser BIGINT;
SELECT @permRoleMaster = Id FROM AspNetPermissions WHERE PermissionName = N'User Setup.User Role Master';
SELECT @permSchoolUser  = Id FROM AspNetPermissions WHERE PermissionName = N'User Setup.School User';

IF NOT EXISTS (SELECT 1 FROM SidebarMenu WHERE Controller = 'SetUp' AND Action = 'UserRoleMaster')
    INSERT INTO SidebarMenu (MainMenu, SubMenuItem, Controller, Action, Permission, Icon, SortOrder, UpdatedBy, UpdatedDate)
    SELECT N'User Setup', N'User Role Master', 'SetUp', 'UserRoleMaster', @permRoleMaster, N'fa fa-user-cog',
           ISNULL(MAX(SortOrder), 0) + 1, N'system', GETDATE()
    FROM SidebarMenu;
GO

DECLARE @permRoleMaster BIGINT, @permSchoolUser BIGINT;
SELECT @permRoleMaster = Id FROM AspNetPermissions WHERE PermissionName = N'User Setup.User Role Master';
SELECT @permSchoolUser  = Id FROM AspNetPermissions WHERE PermissionName = N'User Setup.School User';

IF NOT EXISTS (SELECT 1 FROM SidebarMenu WHERE Controller = 'SetUp' AND Action = 'SchoolUser')
    INSERT INTO SidebarMenu (MainMenu, SubMenuItem, Controller, Action, Permission, Icon, SortOrder, UpdatedBy, UpdatedDate)
    SELECT N'User Setup', N'School User', 'SetUp', 'SchoolUser', @permSchoolUser, N'fa fa-users',
           ISNULL(MAX(SortOrder), 0) + 1, N'system', GETDATE()
    FROM SidebarMenu;
GO

PRINT '=== 3) Grant the new permissions to the admin roles ===';
GO
INSERT INTO AspnetRolePermission (RoleId, PermissionId, EnteredBy, EntryDate)
SELECT r.Id, p.Id, N'system', GETDATE()
FROM AspNetRoles r
CROSS JOIN AspNetPermissions p
WHERE r.Name IN (N'Admin', N'Super Admin')
  AND p.PermissionName IN (N'UserSetup', N'User Setup.User Role Master', N'User Setup.School User')
  AND NOT EXISTS (SELECT 1 FROM AspnetRolePermission x
                  WHERE x.RoleId = r.Id AND x.PermissionId = p.Id);
GO

PRINT '=== 4) Result ===';
GO
SELECT sm.Id, sm.MainMenu, sm.SubMenuItem, sm.Controller, sm.Action, sm.Permission, p.PermissionName, sm.Icon
FROM SidebarMenu sm
LEFT JOIN AspNetPermissions p ON p.Id = sm.Permission
WHERE sm.MainMenu = N'User Setup'
ORDER BY sm.Id;
GO
