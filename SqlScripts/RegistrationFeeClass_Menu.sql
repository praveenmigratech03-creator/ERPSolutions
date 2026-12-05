/* ============================================================================
   "Registration Fee by Class" page in the (DB driven) sidebar.

   Puts the class-wise registration fee maintenance screen under
   Student Registration and grants it to Admin / Super Admin only.

   Safe to re-run.
   ============================================================================ */
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
GO

IF NOT EXISTS (SELECT 1 FROM AspNetPermissions WHERE PermissionName = N'Student Registration.Registration Fee by Class')
    INSERT INTO AspNetPermissions (PermissionName, EnteredBy, EntryDate)
    VALUES (N'Student Registration.Registration Fee by Class', N'system', GETDATE());
GO

DECLARE @perm BIGINT;
SELECT @perm = Id FROM AspNetPermissions WHERE PermissionName = N'Student Registration.Registration Fee by Class';

IF NOT EXISTS (SELECT 1 FROM SidebarMenu WHERE Controller = 'Registration' AND Action = 'RegistrationFeeSetup')
BEGIN
    INSERT INTO SidebarMenu (MainMenu, SubMenuItem, Controller, Action, Permission, Icon, SortOrder, UpdatedBy, UpdatedDate)
    SELECT N'Student Registration', N'Registration Fee by Class', 'Registration', 'RegistrationFeeSetup',
           @perm, N'fa fa-money-check', 3, N'system', GETDATE();
END
GO

INSERT INTO AspnetRolePermission (RoleId, PermissionId, EnteredBy, EntryDate)
SELECT r.Id, p.Id, N'system', GETDATE()
FROM AspNetRoles r
CROSS JOIN AspNetPermissions p
WHERE r.Name IN (N'Admin', N'Super Admin', N'SuperAdmin')
  AND p.PermissionName = N'Student Registration.Registration Fee by Class'
  AND NOT EXISTS (SELECT 1 FROM AspnetRolePermission x
                  WHERE x.RoleId = r.Id AND x.PermissionId = p.Id);
GO

SELECT sm.Id, sm.MainMenu, sm.SubMenuItem, sm.Controller, sm.Action, p.PermissionName
FROM SidebarMenu sm
LEFT JOIN AspNetPermissions p ON p.Id = sm.Permission
WHERE sm.Controller = 'Registration' AND sm.Action = 'RegistrationFeeSetup';
GO
