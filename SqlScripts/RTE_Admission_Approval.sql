-- ============================================================================
-- RTE admission approval
-- ----------------------------------------------------------------------------
-- When RTE is selected in the admission form the admission is saved but the
-- RTE benefit stays PENDING until a higher authority (Admin / SuperAdmin /
-- Principal) approves it. Approval is recorded on AdmissionDetails so the
-- admission itself is never blocked or deleted.
--
-- Existing RTE admissions are treated as already approved, so nobody loses a
-- benefit they were already receiving.
-- ============================================================================

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF COL_LENGTH('dbo.AdmissionDetails', 'RTEApprovalStatus') IS NULL
    ALTER TABLE dbo.AdmissionDetails ADD RTEApprovalStatus NVARCHAR(20) NULL;
GO
IF COL_LENGTH('dbo.AdmissionDetails', 'RTEApprovedBy') IS NULL
    ALTER TABLE dbo.AdmissionDetails ADD RTEApprovedBy NVARCHAR(200) NULL;
GO
IF COL_LENGTH('dbo.AdmissionDetails', 'RTEApprovedOn') IS NULL
    ALTER TABLE dbo.AdmissionDetails ADD RTEApprovedOn DATETIME NULL;
GO
IF COL_LENGTH('dbo.AdmissionDetails', 'RTEApprovalRemarks') IS NULL
    ALTER TABLE dbo.AdmissionDetails ADD RTEApprovalRemarks NVARCHAR(500) NULL;
GO
IF COL_LENGTH('dbo.AdmissionDetails', 'RTEDeclaredBy') IS NULL
    ALTER TABLE dbo.AdmissionDetails ADD RTEDeclaredBy NVARCHAR(200) NULL;
GO
IF COL_LENGTH('dbo.AdmissionDetails', 'RTEDeclaredOn') IS NULL
    ALTER TABLE dbo.AdmissionDetails ADD RTEDeclaredOn DATETIME NULL;
GO

-- Existing RTE admissions keep their benefit: mark them approved.
UPDATE a
SET a.RTEApprovalStatus  = 'Approved',
    a.RTEApprovedBy      = 'system-upgrade',
    a.RTEApprovedOn      = GETDATE(),
    a.RTEApprovalRemarks = 'Existing RTE admission (auto-approved on upgrade).'
FROM dbo.AdmissionDetails a
INNER JOIN dbo.StudentDetails s ON s.StudentID = a.StudentID
WHERE a.RTEApprovalStatus IS NULL
  AND ISNULL(s.RTE_Student, 0) = 1;
GO

-- ---------------------------------------------------------------------------
-- Permission + sidebar entry for the RTE approval queue
-- ---------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.AspNetPermissions WHERE PermissionName = 'Student Management.RTE Approvals')
    INSERT INTO dbo.AspNetPermissions (PermissionName, EnteredBy, EntryDate)
    VALUES ('Student Management.RTE Approvals', 'system-upgrade', GETDATE());
GO

INSERT INTO dbo.AspnetRolePermission (RoleId, PermissionId, EnteredBy, EntryDate)
SELECT r.Id, p.Id, 'system-upgrade', GETDATE()
FROM dbo.AspNetRoles r
CROSS JOIN dbo.AspNetPermissions p
WHERE r.Name IN ('Admin', 'SuperAdmin', 'Principal')
  AND p.PermissionName = 'Student Management.RTE Approvals'
  AND NOT EXISTS (SELECT 1 FROM dbo.AspnetRolePermission rp
                  WHERE rp.RoleId = r.Id AND rp.PermissionId = p.Id);
GO

DECLARE @RtePermission INT = (SELECT TOP 1 Id FROM dbo.AspNetPermissions
                              WHERE PermissionName = 'Student Management.RTE Approvals');

IF NOT EXISTS (SELECT 1 FROM dbo.SidebarMenu WHERE Controller = 'StudentManagement' AND Action = 'RTEApprovals')
    INSERT INTO dbo.SidebarMenu (MainMenu, SubMenuItem, Controller, Action, Permission, Icon, UpdatedBy, UpdatedDate, SortOrder)
    VALUES ('Student Management', 'RTE Approvals', 'StudentManagement', 'RTEApprovals', @RtePermission, NULL, 'system-upgrade', GETDATE(), 993);
GO
