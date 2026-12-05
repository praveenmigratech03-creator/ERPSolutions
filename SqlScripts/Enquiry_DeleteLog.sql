/*
===============================================================================
 Enquiry_DeleteLog.sql
 Purpose : Adds the admin "Enquiry Deletion Log" page to the menu and grants
           it to the Admin / SuperAdmin roles.

           The log itself is read from EnquiryDeleteRequests (created by
           Enquiry_DeleteRequests.sql), which stores who asked for the
           deletion, who gave the permission and the reason.

 Idempotent : safe to run multiple times.
===============================================================================
*/

SET NOCOUNT ON;
GO

/* 1) Page level permission */
IF NOT EXISTS (SELECT 1 FROM dbo.AspNetPermissions WHERE PermissionName = 'Enquiry.Deletion Log')
    INSERT INTO dbo.AspNetPermissions (PermissionName, EnteredBy, EntryDate)
    VALUES ('Enquiry.Deletion Log', 'system', GETDATE());
GO

DECLARE @PermissionId BIGINT =
    (SELECT Id FROM dbo.AspNetPermissions WHERE PermissionName = 'Enquiry.Deletion Log');

/* 2) Grant to Admin / SuperAdmin */
INSERT INTO dbo.AspnetRolePermission (RoleId, PermissionId, EnteredBy, EntryDate)
SELECT r.Id, @PermissionId, 'system', GETDATE()
FROM dbo.AspNetRoles r
WHERE r.Name IN ('Admin', 'SuperAdmin')
  AND NOT EXISTS (SELECT 1 FROM dbo.AspnetRolePermission rp
                  WHERE rp.RoleId = r.Id AND rp.PermissionId = @PermissionId);
GO

/* 3) Sidebar: Student Enquiry -> Enquiry Deletion Log */
DECLARE @PermissionId BIGINT =
    (SELECT Id FROM dbo.AspNetPermissions WHERE PermissionName = 'Enquiry.Deletion Log');

IF NOT EXISTS (SELECT 1 FROM dbo.SidebarMenu WHERE Controller = 'Enquiry' AND Action = 'EnquiryDeleteLog')
    INSERT INTO dbo.SidebarMenu (MainMenu, SubMenuItem, Controller, Action, Permission, Icon, UpdatedBy, UpdatedDate, SortOrder)
    VALUES ('Student Enquiry', 'Enquiry Deletion Log', 'Enquiry', 'EnquiryDeleteLog', @PermissionId, 'fa fa-history', 'system', GETDATE(), 29);
GO

PRINT 'Enquiry deletion log setup complete.';
GO
