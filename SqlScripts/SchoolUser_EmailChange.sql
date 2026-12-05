-- School User list: expose the account Id and the real login email so an
-- administrator can change it from the School User screen.
-- Run this once on an existing database (safe to run again).
SET NOCOUNT ON;
GO

DECLARE @def nvarchar(max) = OBJECT_DEFINITION(OBJECT_ID('dbo.sp_userDetails'));
DECLARE @old nvarchar(max) = N'    IF(@Mode = ''loadSchoolUserData'')
    BEGIN
        SELECT emailid, firstName, lastName, gender, jobtitle, contactNumber FROM UserDetails
    END';
DECLARE @new nvarchar(max) = N'    IF(@Mode = ''loadSchoolUserData'')
    BEGIN
        SELECT u.Id AS userID,
               d.firstName,
               d.lastName,
               COALESCE(NULLIF(LTRIM(RTRIM(ISNULL(d.emailid, ''''))), ''''), u.Email) AS emailid,
               d.contactNumber,
               d.gender,
               d.jobtitle
        FROM AspNetUsers u
        OUTER APPLY (SELECT TOP 1 * FROM UserDetails x WHERE x.userID = u.Id ORDER BY x.id) d
        ORDER BY d.firstName, u.Email
    END';

IF @def IS NULL
BEGIN
    RAISERROR('sp_userDetails was not found.', 16, 1);
    RETURN;
END

IF CHARINDEX(@old, @def) > 0
    SET @def = REPLACE(@def, @old, @new);

SET @def = REPLACE(@def, N'CREATE PROCEDURE', N'ALTER PROCEDURE');
-- Keep the original SET options: the procedure updates tables that need them.
-- They must be set in this batch; sp_executesql then creates the proc in a
-- fresh batch that inherits them.
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
EXEC sp_executesql @def;
PRINT 'sp_userDetails.loadSchoolUserData updated.';
GO
