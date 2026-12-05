-- ============================================================================
-- RolePermission_UserMenus.sql
-- Lets the Role Permission screen grant MENU / SUB-MENU access to
--   (a) a specific ROLE, and
--   (b) a specific USER (individual override).
--
-- USE CASE: two teachers share the same "Teacher" role. Teacher A must see
-- Student Enquiry > Enquiry Form AND Enquiry FollowUp, Teacher B only
-- Enquiry Form. Role level can't express that, so a user level table is added.
-- A user who has at least one row in AspNetUserPermission uses ONLY those
-- permissions (explicit override); users without rows keep inheriting from
-- their roles exactly as before.
--
-- Safe to re-run. Run against the app database (e.g. EduStringsDemo).
-- ============================================================================

SET NOCOUNT ON;
GO

PRINT '=== 1) AspNetUserPermission table ===';
GO
IF OBJECT_ID('dbo.AspNetUserPermission') IS NULL
BEGIN
    CREATE TABLE dbo.AspNetUserPermission
    (
        UserId       NVARCHAR(450) NOT NULL,
        PermissionId BIGINT        NOT NULL,
        EnteredBy    NVARCHAR(100) NULL,
        EntryDate    DATETIME      NULL CONSTRAINT DF_AspNetUserPermission_EntryDate DEFAULT (GETDATE()),
        -- NONCLUSTERED: 450 + 8 bytes exceeds the 900 byte clustered key limit
        CONSTRAINT PK_AspNetUserPermission PRIMARY KEY NONCLUSTERED (UserId, PermissionId)
    );
    PRINT 'Created dbo.AspNetUserPermission';
END
ELSE
    PRINT 'dbo.AspNetUserPermission already exists';
GO

PRINT '=== 2) cmspPermissionMaster_Crud (add menu tree + user modes) ===';
GO
CREATE OR ALTER PROC [dbo].[cmspPermissionMaster_Crud](
@RoleID nvarchar(450)  = NULL,
@PermissionID bigint  = NULL,
@PermissionName nvarchar(500) = NULL,
@EnteredBy nvarchar(100) = NULL,
@optMode nvarchar(max) = NULL,
@msgOut  nvarchar(100) = NULL out,
@Result int = NULL out,
@PermissionIds nvarchar(max)=null,
@controller  nvarchar(200) = NULL,
@Action nvarchar(200) = NULL,
@SubMenuId int = NULL,
@MainMenuName nvarchar(200) = NULL,
@SubMenuName nvarchar(200) = NULL,
@EnquiryColumnID  nvarchar(max)=null,
@TypeID int=null,
@UserId nvarchar(450) = NULL
)
AS
BEGIN
IF(@optMode='GetAllPermission')
BEGIN
      SELECT  Id,PermissionName  FROM AspnetPermissions ORDER BY Id;
END
IF(@optMode='GetRolePermission')
BEGIN
      SELECT  PermissionId  FROM AspnetRolePermission where RoleId = @RoleId;
END
IF(@optMode='GetUserPermission')
BEGIN
      SELECT  PermissionId  FROM AspNetUserPermission where UserId = @UserId;
END
IF(@optMode='GetMenuTree')
BEGIN
      -- Every sidebar entry with the page level permission that guards it.
      -- The UI groups these by MainMenu and saves only the sub-menu ids.
      SELECT  sm.Id          AS MenuId,
              sm.MainMenu    AS MainMenu,
              ISNULL(sm.SubMenuItem, '') AS SubMenu,
              sm.Controller  AS Controller,
              sm.Action      AS Action,
              ISNULL(sm.Permission, 0)   AS PermissionId
      FROM SidebarMenu sm
      ORDER BY sm.MainMenu, ISNULL(sm.SortOrder, sm.Id), sm.Id;
END
IF(@optMode='GetLoginUsers')
BEGIN
      SELECT  u.Id AS UserID,
              u.UserName AS Email,
              LTRIM(RTRIM(ISNULL(d.firstName,'') + ' ' + ISNULL(d.lastName,''))) AS UserName
      FROM AspNetUsers u
      LEFT JOIN UserDetails d ON d.userID = u.Id
      ORDER BY UserName, u.UserName;
END
if(@optMode='loadRolePermissionMaster')
BEGIN
        select  T3.Name AS RoleName,STRING_AGG(ISNULL(T2.PermissionName, ''), ', ') AS PermissionName from  AspnetRolePermission T1
        join AspNetPermissions T2 on T1.PermissionId=t2.Id
        join AspNetRoles T3 on T1.RoleId=T3.Id  GROUP BY T3.Name
END
if(@optMode='loadUserPermissionMaster')
BEGIN
        select  ISNULL(u.UserName, '') AS Email,
                LTRIM(RTRIM(ISNULL(d.firstName,'') + ' ' + ISNULL(d.lastName,''))) AS UserName,
                STRING_AGG(ISNULL(p.PermissionName, ''), ', ') AS PermissionName
        from AspNetUserPermission x
        join AspNetUsers u on u.Id = x.UserId
        left join UserDetails d on d.userID = u.Id
        join AspNetPermissions p on p.Id = x.PermissionId
        group by u.UserName, d.firstName, d.lastName
END


IF(@optMode='SavePermissionsWithRole')
BEGIN
    DELETE FROM AspnetRolePermission WHERE RoleId = @RoleId;

    INSERT INTO AspnetRolePermission (RoleId,EnteredBy, PermissionId)
    SELECT  @RoleId,@EnteredBy,  CAST(items AS BIGINT)  FROM dbo.Split(@PermissionIds, ',') WHERE ISNUMERIC(items) = 1;
    set @Result = 1
    set @msgOut = 'Permissions saved successfully for the selected role.'
END

IF(@optMode='SavePermissionsWithUser')
BEGIN
    DELETE FROM AspNetUserPermission WHERE UserId = @UserId;

    INSERT INTO AspNetUserPermission (UserId,EnteredBy, PermissionId, EntryDate)
    SELECT  @UserId,@EnteredBy,  CAST(items AS BIGINT), GETDATE()  FROM dbo.Split(@PermissionIds, ',') WHERE ISNUMERIC(items) = 1;
    set @Result = 1
    set @msgOut = 'Permissions saved successfully for the selected user.'
END

IF(@optMode='ClearUserPermissions')
BEGIN
    DELETE FROM AspNetUserPermission WHERE UserId = @UserId;
    set @Result = 1
    set @msgOut = 'User specific permissions cleared. The user now inherits the role permissions.'
END

IF(@optMode='insert')
BEGIN
        INSERT INTO AspnetPermissions(PermissionName,EnteredBy,EntryDate)
        VALUES(@PermissionName,@EnteredBy,GETDATE())
        SET @Result = SCOPE_IDENTITY()
        SET @msgOut ='Record saved successfully....'

END
IF(@optMode='Update')
BEGIN
        update AspnetPermissions set PermissionName=@PermissionName,UpdatedBy=@EnteredBy,UpdatedDate=GETDATE() where Id=@PermissionID
        SET @Result = @PermissionID
        SET @msgOut ='Record UPDATE successfully....'
END
IF(@optMode='getPermissionData')
BEGIN
      SELECT  Id,PermissionName  FROM AspnetPermissions where Id=@PermissionID;
END
IF(@optMode='deletePermission')
BEGIN
      delete FROM AspnetPermissions where Id=@PermissionID;
      SET @Result=1
        SET @msgOut='Record Deleted successfully'
END
IF(@optMode='GetMainMenus')
BEGIN
      SELECT  distinct MainMenu,Controller  FROM SidebarMenu
END
IF(@optMode='GetSubMainMenu')
BEGIN
      SELECT Id,Controller,Action,SubMenuItem  FROM SidebarMenu where controller=@controller
END

IF(@optMode='UpdateSideBarPermission')
BEGIN

IF NOT EXISTS (SELECT 1 FROM SidebarMenu WHERE Controller = @controller)
BEGIN
    SET @msgOut = 'Controller name not found'
     SET @Result = -1
END

-- Check if Action exists
IF NOT EXISTS (SELECT 1 FROM SidebarMenu WHERE Action = @Action)
BEGIN
    SET @msgOut = 'Action name not found'
     SET @Result = -1
END

-- Check if SubMenuId exists
IF NOT EXISTS (SELECT 1 FROM SidebarMenu WHERE Id = @SubMenuId)
BEGIN
    SET @msgOut = 'SubMenuId not found'
     SET @Result = -1
END

      update SidebarMenu set MainMenu=@MainMenuName, SubMenuItem = @SubMenuName, Permission = @PermissionID,UpdatedBy=@EnteredBy , UpdatedDate=GETDATE() where Controller=@controller and Action=@Action and id=@SubMenuId
     update SidebarMenu set  MainMenu=@MainMenuName where Controller=@controller
     SET @Result = @SubMenuId
        SET @msgOut ='Record UPDATE successfully....'
END
If(@optMode='SideBarPermissionData')
BEGIN
         select T1.MainMenu,T1.SubMenuItem,T1.Controller,T1.Action,T2.PermissionName from SidebarMenu T1
         left Join AspNetPermissions T2 on T1.Permission=T2.Id
END

IF(@optMode='SaveEnquiryColumnWithRole')
BEGIN
    DELETE FROM EnquiryRoleColumnMap WHERE RoleId = @RoleId and TypeID=@TypeID;

    INSERT INTO EnquiryRoleColumnMap (RoleId,TypeID,EnteredBy, EnquiryColumnID)
    SELECT  @RoleId,@TypeID,@EnteredBy,  CAST(items AS INT)  FROM dbo.Split(@EnquiryColumnID, ',') WHERE ISNUMERIC(items) = 1;
    set @Result = 1
    set @msgOut = 'Enquiry Column saved successfully for the selected role.'
END
IF(@optMode='GetAllEnqColumn')
BEGIN
      SELECT  ColumnID,DisplayName  FROM EnquiryColumns where isnull(IsShow,1)=1 and Type=@TypeID;
END
IF(@optMode='LoadGridType')
BEGIN
      SELECT  ID,TypeName  FROM GridType;
END
IF(@optMode='GetRoleEnqColumn')
BEGIN
      SELECT  EnquiryColumnID  FROM EnquiryRoleColumnMap where RoleId = @RoleId and TypeID=@TypeID;
END
if(@optMode='loadRoleEnqColMaster')
BEGIN
        select  T3.Name AS RoleName,T4.TypeName,STRING_AGG(ISNULL(T2.DisplayName, ''), ', ') AS DisplayName from EnquiryRoleColumnMap  T1
        join EnquiryColumns T2 on T1.EnquiryColumnID=t2.ColumnID
        join AspNetRoles T3 on T1.RoleId=T3.Id
        join GridType T4  on T1.TypeID=T4.Id  where isnull(IsShow,1)=1 GROUP BY T3.Name, T4.TypeName
END

END
GO

PRINT '=== 3) GetSidebarMenuByUser (honour user level override) ===';
GO
CREATE OR ALTER PROCEDURE [dbo].[GetSidebarMenuByUser]
    @UserId NVARCHAR(450)
AS
BEGIN
    SET NOCOUNT ON;

    -- 0) Explicit user level permissions override the role permissions.
    IF EXISTS (SELECT 1 FROM AspNetUserPermission WHERE UserId = @UserId)
    BEGIN
        SELECT DISTINCT
            sm.Id, sm.MainMenu, sm.SubMenuItem, sm.Controller, sm.Action,
            sm.Permission, sm.Icon,
            ISNULL(sm.SortOrder, sm.Id) AS SortKey
        FROM SidebarMenu sm
        INNER JOIN AspNetUserPermission up ON up.PermissionId = sm.Permission
        WHERE up.UserId = @UserId

        UNION

        SELECT DISTINCT
            sm.Id, sm.MainMenu, sm.SubMenuItem, sm.Controller, sm.Action,
            sm.Permission, sm.Icon,
            ISNULL(sm.SortOrder, sm.Id) AS SortKey
        FROM SidebarMenu sm
        INNER JOIN AspNetPermissions pmod
            ON REPLACE(pmod.PermissionName, ' ', '') = REPLACE(sm.MainMenu, ' ', '')
        INNER JOIN AspNetUserPermission up ON up.PermissionId = pmod.Id
        WHERE up.UserId = @UserId

        ORDER BY SortKey;
        RETURN;
    END

    -- 1) Menus whose page-level permission is granted to one of the user's roles
    SELECT DISTINCT
        sm.Id, sm.MainMenu, sm.SubMenuItem, sm.Controller, sm.Action,
        sm.Permission, sm.Icon,
        ISNULL(sm.SortOrder, sm.Id) AS SortKey
    FROM SidebarMenu sm
    INNER JOIN AspNetPermissions pm ON pm.Id = sm.Permission
    INNER JOIN AspnetRolePermission rp ON rp.PermissionId = pm.Id
    INNER JOIN AspNetUserRoles up ON up.RoleId = rp.RoleId
    WHERE up.UserId = @UserId

    UNION

    -- 2) Menus belonging to a MODULE granted to one of the user's roles
    SELECT DISTINCT
        sm.Id, sm.MainMenu, sm.SubMenuItem, sm.Controller, sm.Action,
        sm.Permission, sm.Icon,
        ISNULL(sm.SortOrder, sm.Id) AS SortKey
    FROM SidebarMenu sm
    INNER JOIN AspNetPermissions pmod
        ON REPLACE(pmod.PermissionName, ' ', '') = REPLACE(sm.MainMenu, ' ', '')
    INNER JOIN AspnetRolePermission rp ON rp.PermissionId = pmod.Id
    INNER JOIN AspNetUserRoles up ON up.RoleId = rp.RoleId
    WHERE up.UserId = @UserId

    ORDER BY SortKey;
END
GO

PRINT '=== 4) sp_CheckUserPermission (honour user level override) ===';
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_CheckUserPermission]
    @UserId NVARCHAR(450),
    @Controller NVARCHAR(256),
    @Action NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;

    -- The page is not permission-managed (no SidebarMenu row) -> allow.
    IF NOT EXISTS (SELECT 1 FROM SidebarMenu
                   WHERE Controller = @Controller AND Action = @Action)
    BEGIN
        SELECT 1;
        RETURN;
    END

    -- Explicit user level permissions win over role permissions.
    IF EXISTS (SELECT 1 FROM AspNetUserPermission WHERE UserId = @UserId)
    BEGIN
        IF EXISTS (
            SELECT 1
            FROM SidebarMenu sm
            INNER JOIN AspNetPermissions ap ON ap.Id = sm.Permission
            INNER JOIN AspNetUserPermission up ON up.PermissionId = ap.Id
            WHERE up.UserId = @UserId
              AND sm.Controller = @Controller AND sm.Action = @Action
        )
        OR EXISTS (
            SELECT 1
            FROM SidebarMenu sm
            INNER JOIN AspNetPermissions pmod
                ON REPLACE(pmod.PermissionName, ' ', '') = REPLACE(sm.MainMenu, ' ', '')
            INNER JOIN AspNetUserPermission up ON up.PermissionId = pmod.Id
            WHERE up.UserId = @UserId
              AND sm.Controller = @Controller AND sm.Action = @Action
        )
        BEGIN
            SELECT 1;
        END
        ELSE
        BEGIN
            SELECT 0;
        END
        RETURN;
    END

    -- Allowed when a role of the user has the page-level permission OR the module-level permission.
    IF EXISTS (
        SELECT 1
        FROM SidebarMenu sm
        INNER JOIN AspNetPermissions ap ON ap.Id = sm.Permission
        INNER JOIN AspnetRolePermission rp ON rp.PermissionId = ap.Id
        INNER JOIN AspNetUserRoles ur ON ur.RoleId = rp.RoleId
        WHERE ur.UserId = @UserId
          AND sm.Controller = @Controller AND sm.Action = @Action
    )
    OR EXISTS (
        SELECT 1
        FROM SidebarMenu sm
        INNER JOIN AspNetPermissions pmod
            ON REPLACE(pmod.PermissionName, ' ', '') = REPLACE(sm.MainMenu, ' ', '')
        INNER JOIN AspnetRolePermission rp ON rp.PermissionId = pmod.Id
        INNER JOIN AspNetUserRoles ur ON ur.RoleId = rp.RoleId
        WHERE ur.UserId = @UserId
          AND sm.Controller = @Controller AND sm.Action = @Action
    )
    BEGIN
        SELECT 1;
    END
    ELSE
    BEGIN
        SELECT 0;
    END
END
GO

PRINT '=== Done ===';
GO
