/* ============================================================================
   Soft delete for login accounts.

   Deleting a user never removes the account or its history. The account is
   marked IsDeleted = 1 and can no longer sign in; it disappears from every
   user list (School User, User Role Master, User Setup). The UserDetails row,
   activity log and fee/history records stay exactly as they were.

   Safe to re-run: columns are added only when missing and the procedure is
   CREATE OR ALTER.
   ============================================================================ */
SET NOCOUNT ON;

-- Stored procedures keep the SET options that were active when they were
-- created. Without QUOTED_IDENTIFIER ON, the UPDATE statements below fail
-- against AspNetUsers (it has filtered/computed indexes).
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF COL_LENGTH('dbo.AspNetUsers', 'IsDeleted') IS NULL
    ALTER TABLE dbo.AspNetUsers ADD IsDeleted BIT NOT NULL CONSTRAINT DF_AspNetUsers_IsDeleted DEFAULT (0);
GO

IF COL_LENGTH('dbo.AspNetUsers', 'DeletedBy') IS NULL
    ALTER TABLE dbo.AspNetUsers ADD DeletedBy NVARCHAR(256) NULL;
GO

IF COL_LENGTH('dbo.AspNetUsers', 'DeletedOn') IS NULL
    ALTER TABLE dbo.AspNetUsers ADD DeletedOn DATETIME NULL;
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_userDetails](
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
        SELECT u.Id AS userID,
               d.firstName,
               d.lastName,
               COALESCE(NULLIF(LTRIM(RTRIM(ISNULL(d.emailid, ''))), ''), u.Email) AS emailid,
               d.contactNumber,
               d.gender,
               d.jobtitle
        FROM AspNetUsers u
        OUTER APPLY (SELECT TOP 1 * FROM UserDetails x WHERE x.userID = u.Id ORDER BY x.id) d
        WHERE ISNULL(u.IsDeleted, 0) = 0
        ORDER BY d.firstName, u.Email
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
        WHERE ISNULL(u.IsDeleted, 0) = 0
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
        WHERE ISNULL(u.IsDeleted, 0) = 0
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
    -- Soft delete an account. It can no longer sign in and it disappears from
    -- every user list, but nothing is physically removed.
    -- ========================================================================
    IF(@Mode = 'DeleteUser')
    BEGIN
        IF (@userID IS NULL OR LTRIM(RTRIM(@userID)) = '')
        BEGIN
            SET @Result = 0;
            SET @msgOut = 'Please select the user to delete.';
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.AspNetUsers WHERE Id = @userID)
        BEGIN
            SET @Result = 0;
            SET @msgOut = 'User not found.';
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM dbo.AspNetUsers WHERE Id = @userID AND ISNULL(IsDeleted, 0) = 1)
        BEGIN
            SET @Result = 0;
            SET @msgOut = 'This user is already deleted.';
            RETURN;
        END

        BEGIN TRY
            BEGIN TRAN;

            UPDATE dbo.AspNetUsers
               SET IsDeleted     = 1,
                   DeletedBy     = @EntryBy,
                   DeletedOn     = GETDATE(),
                   SecurityStamp = NEWID(),          -- invalidates any existing sign-in
                   LockoutEnabled = 1,
                   LockoutEnd    = '9999-12-31T23:59:59'
             WHERE Id = @userID;

            -- Remove the school mapping so the account is not offered again in
            -- User Setup. UserDetails / roles / activity are kept for history.
            DELETE FROM dbo.UserSetups WHERE UserId = @userID;

            COMMIT TRAN;

            SET @Result = 1;
            SET @msgOut = 'User deleted. The account can no longer sign in.';
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0 ROLLBACK TRAN;
            SET @Result = 0;
            SET @msgOut = 'Could not delete the user.';
        END CATCH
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

PRINT 'Soft delete for users is ready.';
GO
