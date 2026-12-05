-- ============================================================================
-- Staff Role Enquiry Permissions
-- Purpose: Configure the Staff role to see only Enquiry Form and Enquiry Followup,
--          but NOT the Enquiry Deletion Log menu.
--          Admin/SuperAdmin will still have access to all three.
-- ============================================================================

-- ============================================
-- 1) Ensure page-level permissions exist
-- ============================================
IF NOT EXISTS (SELECT 1 FROM dbo.AspNetPermissions WHERE PermissionName = N'Enquiry.Enquiry Form')
    INSERT INTO dbo.AspNetPermissions (PermissionName, EnteredBy, EntryDate) VALUES (N'Enquiry.Enquiry Form', N'system', GETDATE());
IF NOT EXISTS (SELECT 1 FROM dbo.AspNetPermissions WHERE PermissionName = N'Enquiry.Enquiry Followup')
    INSERT INTO dbo.AspNetPermissions (PermissionName, EnteredBy, EntryDate) VALUES (N'Enquiry.Enquiry Followup', N'system', GETDATE());
IF NOT EXISTS (SELECT 1 FROM dbo.AspNetPermissions WHERE PermissionName = N'Enquiry.Enquiry Deletion Log')
    INSERT INTO dbo.AspNetPermissions (PermissionName, EnteredBy, EntryDate) VALUES (N'Enquiry.Enquiry Deletion Log', N'system', GETDATE);
