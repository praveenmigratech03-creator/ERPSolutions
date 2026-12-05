SET QUOTED_IDENTIFIER ON;
GO
SET ANSI_NULLS ON;
GO
SET NOCOUNT ON;
DECLARE @id NVARCHAR(450) = 'c953e86f-9c6b-4cc8-96c8-6cff8af7838a';
IF NOT EXISTS (SELECT 1 FROM UserSetups WHERE UserId=@id AND SchoolId=1)
    INSERT INTO UserSetups (SchoolId, UserId, IsActive) VALUES (1, @id, 1);
IF NOT EXISTS (SELECT 1 FROM AspNetUserRoles WHERE UserId=@id)
    INSERT INTO AspNetUserRoles (UserId, RoleId)
    SELECT @id, ur.RoleId FROM AspNetUserRoles ur JOIN AspNetUsers u ON u.Id=ur.UserId
    WHERE u.Email='negideepika1355@gmail.com';
-- QA leave record to delete
INSERT INTO StaffLeave (SchoolID, StaffEmail, StaffName, LeaveTypeID, FromDate, ToDate, TotalDays, Reason, Status, Remarks, IsDeleted, EnteredBy, EnteredOn)
VALUES (1, 'buffy.leave@example.com', 'Buffy QA', NULL, '2026-12-01', '2026-12-02', 2, 'QA delete test', 'Approved', NULL, 0, 'buffy.leave@example.com', GETDATE());
SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewLeaveId;
GO
