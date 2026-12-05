-- ============================================================================
-- Fix_SidebarMenu_ModulePermissions.sql
-- Fixes role-based sidebar when a role is granted MODULE-level permissions.
--
-- ROOT CAUSE:
--   AspNetPermissions contains two kinds of rows:
--     - Module-level  : StudentEnquiry(3), StudentRegistration(4), StudentManagement(5),
--                       CommonMasters(2), Transport(7), FeesManagement(10/15)
--     - Page-level    : Student Enquiry.Enquiry Form(44), Student Management.Student Detail(45), ...
--   The Role Permission screen lets you tick either kind, but GetSidebarMenuByUser
--   only joined SidebarMenu.Permission (page-level) to the role's permissions.
--   So a role granted only "StudentEnquiry" got ZERO sidebar menus, even though
--   the dashboard rendered (EmployeeDashboard is guarded by [Authorize(Roles=...)]).
--
-- FIX:
--   A menu item is now visible to the user when their role has EITHER
--     1) the page-level permission linked on SidebarMenu.Permission, OR
--     2) a module-level permission whose name equals the menu's MainMenu
--        (spaces ignored: "Student Enquiry" == "StudentEnquiry").
--
--   sp_CheckUserPermission is aligned the same way, and its ELSE branch no longer
--   returns "allowed" (it accidentally granted access to everyone).
--   Pages with no SidebarMenu row remain open (not permission-managed).
--
-- Safe to re-run. Run against the app database (e.g. EduStringsDemo).
-- ============================================================================

SET NOCOUNT ON;
GO

PRINT '=== Fixing GetSidebarMenuByUser (support module-level permissions) ===';
GO
CREATE OR ALTER PROCEDURE [dbo].[GetSidebarMenuByUser]
    @UserId NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    -- 1) Menus whose page-level permission is granted to one of the user's roles
    SELECT DISTINCT
        sm.Id, sm.MainMenu, sm.SubMenuItem, sm.Controller, sm.Action,
        sm.Permission, sm.Icon,
        ISNULL(sm.SortOrder, sm.Id) AS SortKey
    FROM SidebarMenu sm
    INNER JOIN AspNetPermissions pm ON pm.Id = sm.Permission
    INNER JOIN AspnetRolePermission rp ON rp.PermissionId = pm.Id
    INNER JOIN AspNetUserRoles up ON up.RoleId = rp.RoleId
    INNER JOIN AspNetUsers asp ON asp.Id = up.UserId
    WHERE asp.Id = @UserId

    UNION

    -- 2) Menus belonging to a MODULE that is granted to one of the user's roles
    --    (module permission name matches SidebarMenu.MainMenu, ignoring spaces)
    SELECT DISTINCT
        sm.Id, sm.MainMenu, sm.SubMenuItem, sm.Controller, sm.Action,
        sm.Permission, sm.Icon,
        ISNULL(sm.SortOrder, sm.Id) AS SortKey
    FROM SidebarMenu sm
    INNER JOIN AspNetPermissions pmod
        ON REPLACE(pmod.PermissionName, ' ', '') = REPLACE(sm.MainMenu, ' ', '')
    INNER JOIN AspnetRolePermission rp ON rp.PermissionId = pmod.Id
    INNER JOIN AspNetUserRoles up ON up.RoleId = rp.RoleId
    INNER JOIN AspNetUsers asp ON asp.Id = up.UserId
    WHERE asp.Id = @UserId

    ORDER BY SortKey;
END
GO

PRINT '=== Fixing sp_CheckUserPermission (honor modules, fix permissive ELSE) ===';
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_CheckUserPermission]
    @UserId NVARCHAR(450),
    @Controller NVARCHAR(256),
    @Action NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;

    -- The page is not permission-managed (no SidebarMenu row) -> allow.
    IF NOT EXISTS (SELECT 1 FROM SidebarMenu
                   WHERE Controller = @Controller AND Action = @Action)
    BEGIN
        SELECT 1;
        RETURN;
    END

    -- Allowed when a role of the user has the page-level permission OR the module-level permission.
    IF EXISTS (
        SELECT 1
        FROM SidebarMenu sm
        INNER JOIN AspNetPermissions ap ON ap.Id = sm.Permission
        INNER JOIN AspnetRolePermission rp ON rp.PermissionId = ap.Id
        INNER JOIN AspNetUserRoles ur ON ur.RoleId = rp.RoleId
        WHERE ur.UserId = @UserId
          AND sm.Controller = @Controller AND sm.Action = @Action
    )
    OR EXISTS (
        SELECT 1
        FROM SidebarMenu sm
        INNER JOIN AspNetPermissions pmod
            ON REPLACE(pmod.PermissionName, ' ', '') = REPLACE(sm.MainMenu, ' ', '')
        INNER JOIN AspnetRolePermission rp ON rp.PermissionId = pmod.Id
        INNER JOIN AspNetUserRoles ur ON ur.RoleId = rp.RoleId
        WHERE ur.UserId = @UserId
          AND sm.Controller = @Controller AND sm.Action = @Action
    )
    BEGIN
        SELECT 1; -- Has permission
    END
    ELSE
    BEGIN
        SELECT 0; -- Does NOT have permission (was incorrectly SELECT 1 before)
    END
END
GO

PRINT '=== Done ===';
GO
