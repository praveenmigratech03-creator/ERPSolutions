-- ============================================================================
-- Admin: Change the registered (login) email id of ANY account
-- ----------------------------------------------------------------------------
-- * adds/ships the 'UpdateUserEmail' mode of sp_userDetails
-- * GetUsers / loadUserRoleMaster now list every AspNetUsers account (including
--   admin accounts that have no UserDetails row yet), so an Admin can pick and
--   rename the email of any user - other admins included.
--
-- Only the Admin / SuperAdmin role is allowed to call UpdateUserEmail; that is
-- enforced in SetUpController (UI + server side).
-- ============================================================================

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID('dbo.sp_userDetails') IS NOT NULL
    DROP PROCEDURE dbo.sp_userDetails;
GO

CREATE PROCEDURE [dbo].[sp_userDetails](
    @userID nvarchar(max) = null,
    @emailid nvarchar(max) = null,
    @FirstName nvarchar(200) = null,
    @LastName nvarchar(200) = null,
    @Gender nvarchar(200) = null,
    @Jobtitle nvarchar(200) = null,
    @contactNumber nvarchar(20) = null,
    @EntryBy nvarchar(max) = null,
    @Mode nvarchar(200) = null,
    @schoolid int = null,
    @Result int = NULL out,
    @roleIds nvarchar(max) = null,
    @msgOut nvarchar(100) = NULL out
)
AS
BEGIN
    SET NOCOUNT ON;

    IF(@Mode = 'userDetails')
    BEGIN
        UPDATE AspNetUsers SET EmailConfirmed = 1 WHERE Email = @emailid
        SELECT @userID = Id FROM AspNetUsers WHERE Email = @emailid
        INSERT INTO UserSetups(SchoolId, UserId) VALUES(@schoolid, @userID)
        INSERT INTO UserDetails(userID, emailid, FirstName, LastName, Gender, Jobtitle, contactNumber, EntryBy, EntryDate, schoolid)
        VALUES(@userID, @emailid, @FirstName, @LastName, @Gender, @Jobtitle, @contactNumber, @EntryBy, GETDATE(), @schoolid)
        SET @Result = SCOPE_IDENTITY()
    END

    IF(@Mode = 'EmployeeUserDetails')
    BEGIN
        UPDATE AspNetUsers SET EmailConfirmed = 1, IsEmployee = 1 WHERE Email = @emailid
        SET @Result = 1
    END

    IF(@Mode = 'loadSchoolUserData')
    BEGIN
        SELECT emailid, firstName, lastName, gender, jobtitle, contactNumber FROM UserDetails
    END

    -- Every account, not just users that already have a UserDetails row.
    IF(@Mode = 'GetUsers')
    BEGIN
        SELECT u.Id AS userID,
               COALESCE(NULLIF(LTRIM(RTRIM(ISNULL(d.FirstName, '') + ' ' + ISNULL(d.LastName, ''))), ''),
                        u.Email,
                        u.UserName) AS userName
        FROM AspNetUsers u
        LEFT JOIN UserDetails d ON d.userID = u.Id
        ORDER BY userName
    END

    IF(@Mode = 'GetUserRoles')
    BEGIN
        SELECT RoleId FROM AspNetUserRoles WHERE userID = @userID
    END

    -- Lists every account with its roles (blank when the account has no role
    -- yet), so admin accounts without a UserDetails row are visible too.
    IF(@Mode = 'loadUserRoleMaster')
    BEGIN
        SELECT u.Id AS userID,
               COALESCE(NULLIF(LTRIM(RTRIM(ISNULL(d.FirstName, '') + ' ' + ISNULL(d.LastName, ''))), ''),
                        u.Email,
                        u.UserName) AS userName,
               ISNULL(NULLIF(LTRIM(RTRIM(ISNULL(d.emailid, ''))), ''), ISNULL(u.Email, '')) AS emailid,
               ISNULL(roleNames.roleName, '') AS roleName
        FROM AspNetUsers u
        LEFT JOIN UserDetails d ON d.userID = u.Id
        OUTER APPLY (
            SELECT STRING_AGG(ISNULL(r.Name, ''), ', ') AS roleName
            FROM AspNetUserRoles ur
            INNER JOIN AspNetRoles r ON r.Id = ur.RoleId
            WHERE ur.UserId = u.Id
        ) roleNames
        ORDER BY userName
    END

    IF(@Mode = 'SaveUserRoleMaster')
    BEGIN
        DELETE FROM AspNetUserRoles WHERE UserId = @userID;
        INSERT INTO AspNetUserRoles (UserId, EnteredBy, EnteryDate, RoleId)
        SELECT @userID, @EntryBy, GETDATE(), items
        FROM dbo.Split(@roleIds, ',')
        WHERE ISNUMERIC(items) = 1;
        SET @Result = 1
        SET @msgOut = 'Role saved successfully for the selected user.'
    END

    -- ========================================================================
    -- Admin: update a user's registered (login) email id.
    -- UserName is the login key; NormalizedUserName/NormalizedEmail carry a
    -- unique index, so duplicates must be rejected before the update.
    -- UserDetails.emailid is kept in sync when that row exists.
    -- ========================================================================
    IF(@Mode = 'UpdateUserEmail')
    BEGIN
        DECLARE @NewEmail nvarchar(256) = LTRIM(RTRIM(ISNULL(@emailid, '')));
        DECLARE @NewNorm nvarchar(256) = UPPER(@NewEmail);
        DECLARE @OldEmail nvarchar(256) = NULL;
        DECLARE @CurrentUserId nvarchar(450) = @userID;

        IF (@NewEmail = '' OR @userID IS NULL OR LTRIM(RTRIM(@userID)) = '')
        BEGIN
            SET @Result = 0;
            SET @msgOut = 'User and new email id are required.';
            RETURN;
        END

        -- Email must look like an email id before it is used as the login name.
        IF (@NewEmail NOT LIKE '%_@_%._%' OR CHARINDEX(' ', @NewEmail) > 0)
        BEGIN
            SET @Result = 0;
            SET @msgOut = 'Please enter a valid email id.';
            RETURN;
        END

        SELECT @OldEmail = Email FROM dbo.AspNetUsers WHERE Id = @CurrentUserId;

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

        -- Unique index on AspNetUsers.NormalizedUserName blocks duplicates.
        IF EXISTS (SELECT 1 FROM dbo.AspNetUsers WHERE NormalizedUserName = @NewNorm AND Id <> @CurrentUserId)
        BEGIN
            SET @Result = 0;
            SET @msgOut = 'This email id is already registered with another user.';
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM dbo.AspNetUsers WHERE LOWER(Email) = LOWER(@NewEmail) AND Id <> @CurrentUserId)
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
             WHERE Id = @CurrentUserId;

            UPDATE dbo.UserDetails
               SET emailid = @NewEmail
             WHERE userID = @CurrentUserId;

            COMMIT TRAN;

            SET @Result = 1;
            SET @msgOut = 'Registered email id updated successfully. The user must log in with the new email id.';
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0 ROLLBACK TRAN;
            SET @Result = 0;
            SET @msgOut = 'Could not update email id: ' + ERROR_MESSAGE();
        END CATCH
    END
END
GO
