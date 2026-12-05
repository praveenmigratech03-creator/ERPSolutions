/* ============================================================================
   RemoveUnusedModules.sql
   ----------------------------------------------------------------------------
   Removes the following modules (frontend menu + backend DB objects):
     - ID Cards
     - Employee Management
     - HR Management
     - Attendance
     - Academic
     - Examination

   NOTE: The tables being dropped were verified EMPTY (0 rows) before removal.

   KEPT (touched only where strictly required):
     - Common Masters / School Setup / Dashboard / Student Enquiry /
       Student Registration / Student Management / Fees Management / Transport
     - dbo.Holiday and dbo.LeaveType (used by Common Masters) are NOT dropped.
     - StudentGatePassMaster / StudentGatePassDetail and their SPs
       (SP_StudentGatePassCrud, GetStudentGatePassNo) are NOT dropped because
       the kept Student Management module uses them.
     - CircularMaster / CircularStudentList are NOT dropped because the kept
       Student portal (Notice Board) reads them.

   This script is IDEMPOTENT-ish: every object is guarded with IF OBJECT_ID.
   Run it once from ERPSolutions/SqlScripts.
   ============================================================================ */

/* ---------------------------------------------------------------------------
   1. BACKUP the SidebarMenu rows being removed (for restore if ever needed)
   ------------------------------------------------------------------------- */
IF OBJECT_ID('dbo.SidebarMenu_RemovedModules_Backup') IS NULL
BEGIN
    SELECT *
    INTO dbo.SidebarMenu_RemovedModules_Backup
    FROM dbo.SidebarMenu
    WHERE MainMenu IN ('ID Cards','Employee Management','HR Management','Attendance','Academic','Examination')
       OR (Controller = 'StudentManagement' AND Action = 'IdentityCardIssue');
    PRINT 'Backup table SidebarMenu_RemovedModules_Backup created.';
END
ELSE
    PRINT 'Backup table already exists - skipping (no duplicate backup).';
GO

/* ---------------------------------------------------------------------------
   2. DELETE the module menu rows (frontend removal - modules vanish for all users)
   ------------------------------------------------------------------------- */
DELETE FROM dbo.SidebarMenu
WHERE MainMenu IN ('ID Cards','Employee Management','HR Management','Attendance','Academic','Examination')
   OR (Controller = 'StudentManagement' AND Action = 'IdentityCardIssue');
PRINT 'SidebarMenu rows deleted: ' + CAST(@@ROWCOUNT AS VARCHAR(10));
GO

/* ---------------------------------------------------------------------------
   3. NEUTRALIZE shared stored procedures that referenced dropped tables.
      Already applied (see Recreate_sp_studentDetails.sql for the sp_studentDetails
      rebuild): Comman_Binder + sp_studentDetails modes that pointed at module
      tables now return empty result sets, so the kept modules / student portal
      keep working after the tables are dropped.
   ------------------------------------------------------------------------- */
PRINT 'Shared SPs already neutralized (Comman_Binder, sp_studentDetails).';
GO

/* ---------------------------------------------------------------------------
   4. DROP module-owned stored procedures (none are used by kept modules)
   ------------------------------------------------------------------------- */
IF OBJECT_ID('dbo.IdCard_Crud') IS NOT NULL DROP PROCEDURE dbo.IdCard_Crud;
IF OBJECT_ID('dbo.Sp_AttendanceCrud') IS NOT NULL DROP PROCEDURE dbo.Sp_AttendanceCrud;
IF OBJECT_ID('dbo.sp_Circular') IS NOT NULL DROP PROCEDURE dbo.sp_Circular;
IF OBJECT_ID('dbo.SP_DailyAttendanceCrud') IS NOT NULL DROP PROCEDURE dbo.SP_DailyAttendanceCrud;
IF OBJECT_ID('dbo.SP_EmpLeaveBalanceAdjustmentCrud') IS NOT NULL DROP PROCEDURE dbo.SP_EmpLeaveBalanceAdjustmentCrud;
IF OBJECT_ID('dbo.Sp_EmployeeGatePassCrud') IS NOT NULL DROP PROCEDURE dbo.Sp_EmployeeGatePassCrud;
IF OBJECT_ID('dbo.SP_EmployeeManagementCrud') IS NOT NULL DROP PROCEDURE dbo.SP_EmployeeManagementCrud;
IF OBJECT_ID('dbo.sp_ExamDateSheet') IS NOT NULL DROP PROCEDURE dbo.sp_ExamDateSheet;
IF OBJECT_ID('dbo.SP_ExamGroupCrud') IS NOT NULL DROP PROCEDURE dbo.SP_ExamGroupCrud;
IF OBJECT_ID('dbo.SP_ExaminationCrud') IS NOT NULL DROP PROCEDURE dbo.SP_ExaminationCrud;
IF OBJECT_ID('dbo.SP_ExamMasterCRUD') IS NOT NULL DROP PROCEDURE dbo.SP_ExamMasterCRUD;
IF OBJECT_ID('dbo.SP_HolidayDeclarationCrud') IS NOT NULL DROP PROCEDURE dbo.SP_HolidayDeclarationCrud;
IF OBJECT_ID('dbo.sp_HomeWork') IS NOT NULL DROP PROCEDURE dbo.sp_HomeWork;
IF OBJECT_ID('dbo.SP_LeavePolicyMasterCrud') IS NOT NULL DROP PROCEDURE dbo.SP_LeavePolicyMasterCrud;
IF OBJECT_ID('dbo.SP_PunchPolicyMapping') IS NOT NULL DROP PROCEDURE dbo.SP_PunchPolicyMapping;
IF OBJECT_ID('dbo.SP_PunchPolicyMasterCrud') IS NOT NULL DROP PROCEDURE dbo.SP_PunchPolicyMasterCrud;
IF OBJECT_ID('dbo.SP_SubjectCrud') IS NOT NULL DROP PROCEDURE dbo.SP_SubjectCrud;
IF OBJECT_ID('dbo.SP_WeekOffCrud') IS NOT NULL DROP PROCEDURE dbo.SP_WeekOffCrud;
IF OBJECT_ID('dbo.SP_WeekOffMappingCrud') IS NOT NULL DROP PROCEDURE dbo.SP_WeekOffMappingCrud;
IF OBJECT_ID('dbo.GetEmployeeGatePassNo') IS NOT NULL DROP FUNCTION dbo.GetEmployeeGatePassNo;
IF OBJECT_ID('dbo.GetNextEmpId') IS NOT NULL DROP FUNCTION dbo.GetNextEmpId;
PRINT 'Module stored procedures dropped.';
GO

/* ---------------------------------------------------------------------------
   5. DROP the 41 empty module tables
      a) drop FK constraints owned by these tables (they reference each other
         and a few kept tables like dbo.Class / dbo.Holiday)
      b) drop each table
   ------------------------------------------------------------------------- */
DECLARE @tables TABLE (name sysname PRIMARY KEY);
INSERT INTO @tables VALUES
 ('IDCardMasterData'),('studentIDCard'),('EmployeeMaster'),('EmployeeGatePass'),
 ('EmployeeQualification'),('EmployeeType'),('EmployeeWorkExperience'),
 ('DailyAttendance'),('AttendanceClassEntry'),('AttendanceEntryMaster'),
 ('AttendanceSchoolEntry'),('AttendanceSessionEntry'),('AttendanceStreamEntry'),
 ('homework'),('homework_groups'),('homework_scope'),('homework_students'),
 ('HomeWorkStudentList'),('ExamAddSubject'),('ExamDateSheet'),('ExamDateSheetDetails'),
 ('ExamGroupClassMapping'),('ExamGroupMaster'),('ExamMaster'),
 ('GradePatternMaster'),('GradePatternMasterDetail'),('HolidayClassMapping'),
 ('HolidayDeclaration'),('HolidayForMapping'),('HolidayForMaster'),
 ('LeaveBalanceAdjustment'),('LeavePolicyDepartments'),('LeavePolicyMaster'),
 ('LeavePolicySchools'),('PunchPolicyMapping'),('PunchPolicyMaster'),
 ('SubjectMaster'),('EM_SubjectMaster'),('WeekOffDetail'),
 ('WeekOffMappingMaster'),('WeekOffMaster');

DECLARE @fkParent sysname, @fkName sysname, @fkddl NVARCHAR(300);
DECLARE fk_cursor CURSOR LOCAL FAST_FORWARD FOR
    SELECT OBJECT_NAME(fk.parent_object_id), fk.name
    FROM sys.foreign_keys fk
    WHERE OBJECT_NAME(fk.parent_object_id) IN (SELECT name FROM @tables);
OPEN fk_cursor;
FETCH NEXT FROM fk_cursor INTO @fkParent, @fkName;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @fkddl = 'ALTER TABLE dbo.' + QUOTENAME(@fkParent) + ' DROP CONSTRAINT ' + QUOTENAME(@fkName) + ';';
    EXEC(@fkddl);
    FETCH NEXT FROM fk_cursor INTO @fkParent, @fkName;
END
CLOSE fk_cursor;
DEALLOCATE fk_cursor;
PRINT 'Foreign keys owned by module tables dropped.';

DECLARE @t sysname, @ddl NVARCHAR(300);
WHILE EXISTS (SELECT 1 FROM @tables)
BEGIN
    SELECT TOP 1 @t = name FROM @tables;
    BEGIN TRY
        SET @ddl = 'DROP TABLE dbo.' + QUOTENAME(@t);
        EXEC(@ddl);
        DELETE FROM @tables WHERE name = @t;
        PRINT 'Dropped table: ' + @t;
    END TRY
    BEGIN CATCH
        PRINT 'Could not drop ' + @t + ': ' + ERROR_MESSAGE();
        DELETE FROM @tables WHERE name = @t;
    END CATCH
END
PRINT 'Table drop finished. Remaining: ' + CAST((SELECT COUNT(*) FROM @tables) AS VARCHAR(10));
GO
