-- ============================================================================
-- Admin: Change User's Registered (Login) Email ID
-- Adds 'UpdateUserEmail' mode to sp_userDetails.
-- Updates AspNetUsers (UserName, Email, NormalizedUserName, NormalizedEmail,
-- EmailConfirmed) and UserDetails.emailid in one transaction.
-- Usage (from SetUp > User Role Master):
--   EXEC sp_userDetails @Mode='UpdateUserEmail', @userID='<AspNetUsers.Id>',
--        @emailid='new@email.com', @EntryBy='<admin email>', @Result OUTPUT, @msgOut OUTPUT
-- ============================================================================

IF OBJECT_ID('dbo.sp_userDetails') IS NOT NULL
    DROP PROCEDURE dbo.sp_userDetails;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

CREATE Proc [dbo].[sp_userDetails](
@userID nvarchar(max) = null,
@emailid nvarchar(max) = null,
@FirstName nvarchar(200) = null,
@LastName nvarchar(200) = null,
@Gender nvarchar(200) = null,
@Jobtitle nvarchar(200) = null,
@contactNumber nvarchar(20) = null,
@EntryBy nvarchar(max) = null,
@Mode nvarchar(200)=null,
@schoolid int = null,
@Result int = NULL out,
@roleIds  nvarchar(max) = null,
@msgOut  nvarchar(100) = NULL out
)
AS
BEGIN
SET NOCOUNT ON;

if(@Mode='userDetails')
BEGIN
        update AspNetUsers set  EmailConfirmed=1 where Email=@emailid
        select @userID=Id from  AspNetUsers where Email=@emailid
        insert into UserSetups(SchoolId,UserId) values(@schoolid,@userID)
        insert into UserDetails(userID,emailid,FirstName,LastName,Gender,Jobtitle,contactNumber,EntryBy,EntryDate,schoolid)
                           values(@userID,@emailid,@FirstName,@LastName,@Gender,@Jobtitle,@contactNumber,@EntryBy,GETDATE(),@schoolid)
                           SEt @Result = SCOPE_IDENTITY()

END
if(@Mode='EmployeeUserDetails')
BEGIN
        update AspNetUsers set  EmailConfirmed=1,IsEmployee=1 where Email=@emailid
         SEt @Result = 1

END

if(@Mode='loadSchoolUserData')
BEGIN
        select emailid ,firstName,lastName,gender,jobtitle,contactNumber from  UserDetails
END
if(@Mode='GetUsers')
BEGIN
        select userID,firstName + ' ' + lastName as userName from  UserDetails
END
if(@Mode='GetUserRoles')
BEGIN
        select RoleId from  AspNetUserRoles where userID=@userID
END
if(@Mode='loadUserRoleMaster')
BEGIN
        select  DISTINCT  T2.userID, isnull(T2.firstName,'') + ' ' +  isnull(T2.lastName,'') as userName,isnull(t2.emailid,'') emailid,STRING_AGG(ISNULL(T3.Name, ''), ', ') AS roleName from  AspNetUserRoles T1
        join UserDetails T2 on T1.UserId=t2.userID
        join AspNetRoles T3 on T1.RoleId=T3.Id GROUP BY    T2.userID, ISNULL(T2.firstName, '') + ' ' + ISNULL(T2.lastName, ''),    ISNULL(T2.emailid, '')
END
if(@Mode='SaveUserRoleMaster')
BEGIN
         DELETE FROM AspNetUserRoles WHERE UserId = @userID;
     INSERT INTO AspNetUserRoles (UserId,EnteredBy,EnteryDate, RoleId)
    SELECT  @userID,@EntryBy,GetDate(),  items  FROM dbo.Split(@roleIds, ',') WHERE ISNUMERIC(items) = 1;
    set @Result =1
    set @msgOut = 'Role saved successfully for the selected user.'
END

-- ========================================================================
-- Admin: update a user's registered (login) email id
-- Updates AspNetUsers.UserName/Email + normalized copies (login is keyed on
-- UserName; NormalizedUserName has a unique index so dupes must be checked),
-- plus UserDetails.emailid, in one transaction.
-- ========================================================================
if(@Mode='UpdateUserEmail')
BEGIN
    DECLARE @NewEmail nvarchar(256) = LTRIM(RTRIM(ISNULL(@emailid, '')));
    DECLARE @NewNorm  nvarchar(256) = UPPER(@NewEmail);
    DECLARE @OldEmail nvarchar(256) = NULL;

    IF (@NewEmail = '' OR @userID IS NULL OR LTRIM(RTRIM(@userID)) = '')
    BEGIN
        SET @Result = 0;
        SET @msgOut = 'User and new email id are required.';
        RETURN;
    END

    SELECT @OldEmail = Email FROM dbo.AspNetUsers WHERE Id = @userID;

    IF (@OldEmail IS NULL)
    BEGIN
        SET @Result = 0;
        SET @msgOut = 'User not found.';
        RETURN;
    END

    IF (@NewNorm = UPPER(@OldEmail))
    BEGIN
        SET @Result = 1;
        SET @msgOut = 'Email id unchanged.';
        RETURN;
    END

    -- Unique index on AspNetUsers.NormalizedUserName blocks duplicates
    IF EXISTS (SELECT 1 FROM dbo.AspNetUsers WHERE NormalizedUserName = @NewNorm AND Id <> @userID)
    BEGIN
        SET @Result = 0;
        SET @msgOut = 'This email id is already registered with another user.';
        RETURN;
    END

    BEGIN TRY
        BEGIN TRAN;

        UPDATE dbo.AspNetUsers
           SET UserName           = @NewEmail,
               Email              = @NewEmail,
               NormalizedUserName = @NewNorm,
               NormalizedEmail    = @NewNorm,
               EmailConfirmed     = 1
         WHERE Id = @userID;

        UPDATE dbo.UserDetails
           SET emailid = @NewEmail
         WHERE userID = @userID;

        COMMIT TRAN;

        SET @Result = 1;
        SET @msgOut = 'Registered email id updated successfully.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        SET @Result = 0;
        SET @msgOut = 'Could not update email id: ' + ERROR_MESSAGE();
    END CATCH
END
END
GO
