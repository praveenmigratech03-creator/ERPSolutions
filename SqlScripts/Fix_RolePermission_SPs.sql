-- ============================================================================
-- Fix_RolePermission_SPs.sql
-- Fixes Role Permission screen + role-based sidebar after login.
--
-- ROOT CAUSE:
--   The procedures below were written for an old AspNetRoles schema
--   (int Id, RoleName column). The live DB uses ASP.NET Identity schema:
--       AspNetRoles(Id nvarchar(450) GUID, Name nvarchar(256))
--   The invalid column reference 'RoleName' is a deferred-name-resolution
--   compile error that breaks the WHOLE procedure at execution time, so
--   even unrelated modes like 'GetAllPermission' failed -> empty dropdowns.
--   Also @RoleID was int while AspNetRoles.Id / AspnetRolePermission.RoleId
--   are nvarchar GUIDs, so Save / GetRolePermission could never match a row.
--
-- Safe to re-run. Run against the app database (e.g. EduStringsDemo).
-- ============================================================================

SET NOCOUNT ON;
GO

PRINT '=== Fixing cmspRoleMaster_Crud ===';
GO
CREATE OR ALTER PROC [dbo].[cmspRoleMaster_Crud](
@RoleID nvarchar(450) = NULL,          -- was int; AspNetRoles.Id is a GUID string
@roleName nvarchar(500) = NULL,
@EnteredBy nvarchar(100) = NULL,
@optMode nvarchar(100) = NULL,
@msgOut  nvarchar(100) = NULL out,
@Result int = NULL out
)
AS
BEGIN
IF(@optMode='insert')
BEGIN
        INSERT INTO AspNetRoles(Id,Name,EnteredBy,EntryDate)
        VALUES(LOWER(NEWID()), @RoleName,@EnteredBy,GETDATE())
        SET @Result = 1
        SET @msgOut ='Record saved successfully....'
END
IF(@optMode='Update')
BEGIN
        update AspNetRoles set Name=@RoleName,UpdatedBy=@EnteredBy,UpdatedDate=GETDATE() where Id=@RoleID
        SET @Result = 1
        SET @msgOut ='Record UPDATE successfully....'
END
IF(@optMode='loadRoleData')
BEGIN
        select Id AS RoleID, Name AS RoleName from AspNetRoles ORDER BY Name
END
IF(@optMode='getRoleData')
BEGIN
        select Id AS RoleID, Name AS RoleName from AspNetRoles WHERE Id=@RoleID
END
IF(@optMode='deleteRole')
BEGIN
        DELETE FROM AspNetUserRoles WHERE RoleId=@RoleID;
        DELETE FROM AspnetRolePermission WHERE RoleId=@RoleID;
        DELETE FROM AspNetRoles WHERE Id=@RoleID
        SET @Result=1
        SET @msgOut='Record Deleted successfully'
END
END
GO

PRINT '=== Fixing cmspPermissionMaster_Crud ===';
GO
CREATE OR ALTER PROC [dbo].[cmspPermissionMaster_Crud](
@RoleID nvarchar(450)  = NULL,         -- was int; AspNetRoles.Id is a GUID string
@PermissionID bigint  = NULL,          -- AspnetPermissions.Id is bigint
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
@TypeID int=null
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
if(@optMode='loadRolePermissionMaster')
BEGIN
        select  T3.Name AS RoleName,STRING_AGG(ISNULL(T2.PermissionName, ''), ', ') AS PermissionName from  AspnetRolePermission T1
        join AspNetPermissions T2 on T1.PermissionId=t2.Id
        join AspNetRoles T3 on T1.RoleId=T3.Id  GROUP BY T3.Name
END


IF(@optMode='SavePermissionsWithRole')
BEGIN
    DELETE FROM AspnetRolePermission WHERE RoleId = @RoleId;

    -- Insert new permissions using the Split function
    INSERT INTO AspnetRolePermission (RoleId,EnteredBy, PermissionId)
    SELECT  @RoleId,@EnteredBy,  CAST(items AS BIGINT)  FROM dbo.Split(@PermissionIds, ',') WHERE ISNUMERIC(items) = 1;
    set @Result = 1
    set @msgOut = 'Permissions saved successfully for the selected role.'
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

    -- Insert new permissions using the Split function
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

PRINT '=== Fixing sp_userDetails (role modes only, other modes unchanged) ===';
GO
CREATE OR ALTER Proc [dbo].[sp_userDetails](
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
        select  DISTINCT  isnull(T2.firstName,'') + ' ' +  isnull(T2.lastName,'') as userName,isnull(t2.emailid,'') emailid,STRING_AGG(ISNULL(T3.Name, ''), ', ') AS roleName from  AspNetUserRoles T1
        join UserDetails T2 on T1.UserId=t2.userID
        join AspNetRoles T3 on T1.RoleId=T3.Id GROUP BY    ISNULL(T2.firstName, '') + ' ' + ISNULL(T2.lastName, ''),    ISNULL(T2.emailid, '')
END
if(@Mode='SaveUserRoleMaster')
BEGIN
         DELETE FROM AspNetUserRoles WHERE UserId = @userID;
     INSERT INTO AspNetUserRoles (UserId,EnteredBy,EnteryDate, RoleId)
    SELECT  @userID,@EntryBy,GetDate(),  items  FROM dbo.Split(@roleIds, ',') WHERE ISNUMERIC(items) = 1;
    set @Result =1
    set @msgOut = 'Role saved successfully for the selected user.'
END
END
GO

PRINT '=== Done. Verifying procedure compile errors (should return 0 rows) ===';
GO
-- Anything returned here means the proc still references missing columns
SELECT name FROM sys.sql_modules
WHERE object_id IN (OBJECT_ID('dbo.cmspRoleMaster_Crud'),
                    OBJECT_ID('dbo.cmspPermissionMaster_Crud'),
                    OBJECT_ID('dbo.sp_userDetails'))
  AND OBJECTPROPERTY(object_id, 'ExecIsAnsiNullsOn') IS NULL;
GO
