SET NOCOUNT ON;
SELECT name, is_disabled FROM sys.triggers WHERE parent_id = OBJECT_ID('dbo.StaffLeave');
BEGIN TRAN;
UPDATE StaffLeave SET IsDeleted=1, DeletedBy='qa@test', DeletedOn=GETDATE(), Remarks=ISNULL(Remarks+' | ','')+'Deleted: test' WHERE LeaveID=1 AND SchoolID=1 AND IsDeleted=0;
SELECT @@ROWCOUNT AS Affected;
ROLLBACK;
