/* ============================================================================
   RemoveCommonMasters.sql
   ----------------------------------------------------------------------------
   Removes 9 Common Masters pages/objects (frontend menu + backend DB) that are
   NOT referenced by any other module:
     - Department Master      (SidebarMenu 8,  table Department)
     - Designation Master     (SidebarMenu 9,  table Designation)
     - Income Group Master    (SidebarMenu 10, table IncomeGroup)
     - Profession Master      (SidebarMenu 13, table Profession)
     - Nationality Master     (SidebarMenu 16, table Nationality)
     - Reason Master          (SidebarMenu 20, table Reason)
     - Holiday Master         (SidebarMenu 21, table Holiday)
     - Leave Master           (SidebarMenu 22, table LeaveType)
     - Relation Master        (SidebarMenu 25, table RelationMaster)

   Safety:
     - All 9 SidebarMenu rows are backed up to SidebarMenu_RemovedModules_Backup
       BEFORE deletion (same table used by the earlier module-removal script).
     - Table data (Department, IncomeGroup) is backed up to *_Removed_Backup
       tables before the tables are dropped.
     - The script aborts (THROW) if the expected menu rows are not found,
       so it can never silently delete the wrong rows.
     - Safe to re-run: each step is guarded by IF EXISTS.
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
    SELECT @menuCount = COUNT(*) FROM dbo.SidebarMenu WHERE Id IN (8, 9, 10, 13, 16, 20, 21, 22, 25);

    IF @menuCount <> 9
    BEGIN
        DECLARE @menuErr NVARCHAR(500) = 'RemoveCommonMasters: Expected 9 SidebarMenu rows (ids 8,9,10,13,16,20,21,22,25) but found ' + CAST(@menuCount AS NVARCHAR(10)) + '. Aborting - no changes made.';
        THROW 51001, @menuErr, 1;
    END

    SET IDENTITY_INSERT dbo.SidebarMenu_RemovedModules_Backup ON;
    INSERT INTO dbo.SidebarMenu_RemovedModules_Backup (Id, MainMenu, SubMenuItem, Controller, Action, Permission, Icon, UpdatedBy, UpdatedDate, SortOrder)
    SELECT Id, MainMenu, SubMenuItem, Controller, Action, Permission, Icon, UpdatedBy, UpdatedDate, SortOrder
    FROM dbo.SidebarMenu
    WHERE Id IN (8, 9, 10, 13, 16, 20, 21, 22, 25)
      AND Id NOT IN (SELECT Id FROM dbo.SidebarMenu_RemovedModules_Backup);
    SET IDENTITY_INSERT dbo.SidebarMenu_RemovedModules_Backup OFF;

    DELETE FROM dbo.SidebarMenu WHERE Id IN (8, 9, 10, 13, 16, 20, 21, 22, 25);
    IF @@ROWCOUNT <> 9
    BEGIN
        DECLARE @menuDelErr NVARCHAR(500) = 'RemoveCommonMasters: expected to delete 9 SidebarMenu rows but deleted ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + '. Aborting.';
        THROW 51002, @menuDelErr, 1;
    END

    /* ======================================================================
       2. BACKUP TABLE DATA (SELECT INTO, one-time snapshot before drop)
       ====================================================================== */
    IF OBJECT_ID('dbo.Department_Removed_Backup') IS NULL
        SELECT * INTO dbo.Department_Removed_Backup FROM dbo.Department;

    IF OBJECT_ID('dbo.IncomeGroup_Removed_Backup') IS NULL
        SELECT * INTO dbo.IncomeGroup_Removed_Backup FROM dbo.IncomeGroup;

    /* ======================================================================
       3. DROP THE 9 MASTER CRUD STORED PROCEDURES
       ====================================================================== */
    IF OBJECT_ID('dbo.Department_Crud', 'P') IS NOT NULL DROP PROCEDURE dbo.Department_Crud;
    IF OBJECT_ID('dbo.Designation_Crud', 'P') IS NOT NULL DROP PROCEDURE dbo.Designation_Crud;
    IF OBJECT_ID('dbo.IncomeGroup_Crud', 'P') IS NOT NULL DROP PROCEDURE dbo.IncomeGroup_Crud;
    IF OBJECT_ID('dbo.Profession_Crud', 'P') IS NOT NULL DROP PROCEDURE dbo.Profession_Crud;
    IF OBJECT_ID('dbo.Nationality_Crud', 'P') IS NOT NULL DROP PROCEDURE dbo.Nationality_Crud;
    IF OBJECT_ID('dbo.cmspReason_Crud', 'P') IS NOT NULL DROP PROCEDURE dbo.cmspReason_Crud;
    IF OBJECT_ID('dbo.Holiday_Crud', 'P') IS NOT NULL DROP PROCEDURE dbo.Holiday_Crud;
    IF OBJECT_ID('dbo.LeaveType_Crud', 'P') IS NOT NULL DROP PROCEDURE dbo.LeaveType_Crud;
    IF OBJECT_ID('dbo.cmspRelationMaster_Crud', 'P') IS NOT NULL DROP PROCEDURE dbo.cmspRelationMaster_Crud;

    /* ======================================================================
       4. DROP THE 9 MASTER TABLES
       ====================================================================== */
    IF OBJECT_ID('dbo.Department') IS NOT NULL DROP TABLE dbo.Department;
    IF OBJECT_ID('dbo.Designation') IS NOT NULL DROP TABLE dbo.Designation;
    IF OBJECT_ID('dbo.IncomeGroup') IS NOT NULL DROP TABLE dbo.IncomeGroup;
    IF OBJECT_ID('dbo.Profession') IS NOT NULL DROP TABLE dbo.Profession;
    IF OBJECT_ID('dbo.Nationality') IS NOT NULL DROP TABLE dbo.Nationality;
    IF OBJECT_ID('dbo.Reason') IS NOT NULL DROP TABLE dbo.Reason;
    IF OBJECT_ID('dbo.Holiday') IS NOT NULL DROP TABLE dbo.Holiday;
    IF OBJECT_ID('dbo.LeaveType') IS NOT NULL DROP TABLE dbo.LeaveType;
    IF OBJECT_ID('dbo.RelationMaster') IS NOT NULL DROP TABLE dbo.RelationMaster;

    COMMIT TRANSACTION;

    PRINT 'RemoveCommonMasters: completed successfully.';
    PRINT '  - SidebarMenu rows removed (backed up): 8, 9, 10, 13, 16, 20, 21, 22, 25';
    PRINT '  - SPs dropped: Department_Crud, Designation_Crud, IncomeGroup_Crud, Profession_Crud, Nationality_Crud, cmspReason_Crud, Holiday_Crud, LeaveType_Crud, cmspRelationMaster_Crud';
    PRINT '  - Tables dropped: Department, Designation, IncomeGroup, Profession, Nationality, Reason, Holiday, LeaveType, RelationMaster';
    PRINT '  - Data backups: Department_Removed_Backup, IncomeGroup_Removed_Backup';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO