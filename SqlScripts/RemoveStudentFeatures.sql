/* ============================================================================
   RemoveStudentFeatures.sql
   ----------------------------------------------------------------------------
   Removes these Student Management sub-modules (frontend menu + exclusive DB):
     - RollNo Allotment     (SidebarMenu 32)
     - Section Allotment    (SidebarMenu 33)
     - Section change       (SidebarMenu 34)
     - Promotion            (SidebarMenu 35)
     - Photo Upload         (SidebarMenu 36)
     - TC/Withdrawal Request(SidebarMenu 38)
     - TC Issue             (SidebarMenu 39)

   Notes:
     - These pages only ever wrote to core student tables via the shared
       stored procedures `Admission_Crud` / `CommonBinderSetUP` (both stay
       untouched - they are used by the kept Admission module).
     - The ONLY database object exclusively owned by these features is
       `sp_SectionAllotment` (Section Allotment grid) - dropped here.
     - All 7 SidebarMenu rows are backed up to SidebarMenu_RemovedModules_Backup
       BEFORE deletion (same table used by earlier removal scripts).
     - The script aborts (THROW) if the expected menu rows are not found, so it
       can never silently delete the wrong rows.
     - Safe to re-run: every step is guarded.
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    /* ======================================================================
       1. BACKUP + DELETE SIDEBAR MENU ROWS
       ====================================================================== */
    IF OBJECT_ID('dbo.SidebarMenu_RemovedModules_Backup') IS NULL
    BEGIN
        SELECT * INTO dbo.SidebarMenu_RemovedModules_Backup FROM dbo.SidebarMenu WHERE 1 = 0;
    END

    DECLARE @menuCount INT;
    SELECT @menuCount = COUNT(*) FROM dbo.SidebarMenu WHERE Id IN (32, 33, 34, 35, 36, 38, 39);

    IF @menuCount <> 7
    BEGIN
        DECLARE @menuErr NVARCHAR(500) = 'RemoveStudentFeatures: Expected 7 SidebarMenu rows (ids 32,33,34,35,36,38,39) but found ' + CAST(@menuCount AS NVARCHAR(10)) + '. Aborting - no changes made.';
        THROW 52001, @menuErr, 1;
    END

    SET IDENTITY_INSERT dbo.SidebarMenu_RemovedModules_Backup ON;
    INSERT INTO dbo.SidebarMenu_RemovedModules_Backup (Id, MainMenu, SubMenuItem, Controller, Action, Permission, Icon, UpdatedBy, UpdatedDate, SortOrder)
    SELECT Id, MainMenu, SubMenuItem, Controller, Action, Permission, Icon, UpdatedBy, UpdatedDate, SortOrder
    FROM dbo.SidebarMenu
    WHERE Id IN (32, 33, 34, 35, 36, 38, 39)
      AND Id NOT IN (SELECT Id FROM dbo.SidebarMenu_RemovedModules_Backup);
    SET IDENTITY_INSERT dbo.SidebarMenu_RemovedModules_Backup OFF;

    DELETE FROM dbo.SidebarMenu WHERE Id IN (32, 33, 34, 35, 36, 38, 39);
    IF @@ROWCOUNT <> 7
    BEGIN
        DECLARE @menuDelErr NVARCHAR(500) = 'RemoveStudentFeatures: expected to delete 7 SidebarMenu rows but deleted ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + '. Aborting.';
        THROW 52002, @menuDelErr, 1;
    END

    /* ======================================================================
       2. DROP THE EXCLUSIVE STORED PROCEDURE (Section Allotment grid)
       ====================================================================== */
    IF OBJECT_ID('dbo.sp_SectionAllotment', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_SectionAllotment;

    COMMIT TRANSACTION;

    PRINT 'RemoveStudentFeatures: completed successfully.';
    PRINT '  - SidebarMenu rows removed (backed up): 32, 33, 34, 35, 36, 38, 39';
    PRINT '  - SP dropped: sp_SectionAllotment';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO