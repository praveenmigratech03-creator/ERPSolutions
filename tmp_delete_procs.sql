proc_name                                                                                                                        definition                                                                                                                                                                                                                                                      
-------------------------------------------------------------------------------------------------------------------------------- ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Admission_Crud                                                                                                                   
CREATE   Proc [dbo].[Admission_Crud](
@Id int = NULL,
@optMode nvarchar(100)=NULL,
@RegNo nvarchar(100)=NULL,
@result int=NULL out,
@Remark nvarchar(100)=null,
@Reg_Id int = null,
@RegType nvarchar(100) = null,
@StudentName nvarchar(100) = null,
@cStatus 
BloodGroup_Crud                                                                                                                  Create PROC [dbo].[BloodGroup_Crud](
@BloodGroupID int  = NULL,
@BloodGroupName nvarchar(500) = NULL,
@EnteredBy nvarchar(100) = NULL,
@UpdatedBy nvarchar(100) = NULL,
@IpAddress nvarchar(100) = NULL,
@McAddress nvarchar(100) = NULL,
@HostName nvarc
Category_Crud                                                                                                                    CREATE PROC [dbo].[Category_Crud](
@CategoryID  int  = NULL,
@CategoryName    nvarchar(500) = NULL,
@EnteredBy nvarchar(100) = NULL,
@UpdatedBy nvarchar(100) = NULL,
@IpAddress nvarchar(100) = NULL,
@McAddress nvarchar(100) = NULL,
@HostName nvarcha
City_Crud                                                                                                                        
CREATE PROC [dbo].[City_Crud](
@CityID int=NULL,
@StateId int  = NULL,
@CityName nvarchar(500) = NULL,
@EnteredBy nvarchar(100) = NULL,
@UpdatedBy nvarchar(100) = NULL,
@IpAddress nvarchar(100) = NULL,
@McAddress nvarchar(100) = NULL,
@HostName n
cmspAdmissionCategory_Crud                                                                                                       CREATE PROC [dbo].[cmspAdmissionCategory_Crud](
@CategoryID int  = NULL,
@CategoryName nvarchar(500) = NULL,
@EnteredBy nvarchar(100) = NULL,
@optMode nvarchar(100) = NULL,
@msgOut  nvarchar(100) = NULL out,
@Result int = NULL out
)
AS 
BEGIN
IF(
cmspBoard_Crud                                                                                                                   CREATE PROC [dbo].[cmspBoard_Crud](
@BoardID int  = NULL,
@Board nvarchar(500) = NULL,
@BoardCode nvarchar(100) = NULL,
@EnteredBy nvarchar(100) = NULL,
@optMode nvarchar(100) = NULL,
@msgOut  nvarchar(100) = NULL out,
@Result int = NULL out
)
AS 
cmspClass_Crud                                                                                                                   CREATE  PROC [dbo].[cmspClass_Crud](
@classId int  = NULL,
@Class nvarchar(500) = NULL,
@OrderNo int = NULL,
@EnteredBy nvarchar(100) = NULL,
@optMode nvarchar(100) = NULL,
@msgOut  nvarchar(100) = NULL out,
@Result int = NULL out,@SchoolID int = NU
cmspHouseMaster_Crud                                                                                                             CREATE PROC [dbo].[cmspHouseMaster_Crud](
@HouseID int  = NULL,
@HouseName nvarchar(500) = NULL,
@EnteredBy nvarchar(100) = NULL,
@UpdatedBy nvarchar(100) = NULL,
@IpAddress nvarchar(100) = NULL,
@McAddress nvarchar(100) = NULL,
@HostName nvarchar(1
cmspPermissionMaster_Crud                                                                                                        CREATE   PROC [dbo].[cmspPermissionMaster_Crud](
@RoleID nvarchar(450)  = NULL,         -- was int; AspNetRoles.Id is a GUID string
@PermissionID bigint  = NULL,          -- AspnetPermissions.Id is bigint
@PermissionName nvarchar(500) = NULL,
@EnteredBy nv
cmspReligionMaster_Crud                                                                                                          CREATE PROC [dbo].[cmspReligionMaster_Crud](
@ReligionID int  = NULL,
@ReligionName nvarchar(500) = NULL,
@EnteredBy nvarchar(100) = NULL,
@UpdatedBy nvarchar(100) = NULL,
@IpAddress nvarchar(100) = NULL,
@McAddress nvarchar(100) = NULL,
@HostName n
cmspRoleMaster_Crud                                                                                                              CREATE   PROC [dbo].[cmspRoleMaster_Crud](
@RoleID nvarchar(450) = NULL,          -- was int; AspNetRoles.Id is a GUID string
@roleName nvarchar(500) = NULL,
@EnteredBy nvarchar(100) = NULL,
@optMode nvarchar(100) = NULL,
@msgOut  nvarchar(100) = NULL out,
cmspSection_Crud                                                                                                                 CREATE PROC [dbo].[cmspSection_Crud](
@SectionID int  = NULL,
@SectionName nvarchar(500) = NULL,
@OrderNo int = NULL,
@EnteredBy nvarchar(100) = NULL,
@optMode nvarchar(100) = NULL,
@msgOut  nvarchar(100) = NULL out,
@Result int = NULL out
)
AS 

cmspSessionMaster_Crud                                                                                                           CREATE  PROC [dbo].[cmspSessionMaster_Crud](
@SessionID int  = NULL,
@SessionName nvarchar(500) = NULL,
@EnteredBy nvarchar(100) = NULL,
@optMode nvarchar(100) = NULL,
@SchoolID int = NULL,
@msgOut  nvarchar(100) = NULL out,
@Result int = NULL out

cmspStream_Crud                                                                                                                  CREATE PROC [dbo].[cmspStream_Crud](
@streamId int  = NULL,
@StreamName nvarchar(500) = NULL,
@EnteredBy nvarchar(100) = NULL,
@optMode nvarchar(100) = NULL,
@msgOut  nvarchar(100) = NULL out,
@Result int = NULL out
)
AS 
BEGIN
IF(@optMode='inser
cmspTitleMaster_Crud                                                                                                             CREATE PROC [dbo].[cmspTitleMaster_Crud](
@TitleID int  = NULL,
@TitleName nvarchar(500) = NULL,
@EnteredBy nvarchar(100) = NULL,
@UpdatedBy nvarchar(100) = NULL,
@IpAddress nvarchar(100) = NULL,
@McAddress nvarchar(100) = NULL,
@HostName nvarchar(1
Country_Crud                                                                                                                     CREATE PROC [dbo].[Country_Crud](
@CountryId int  = NULL,
@CountryName nvarchar(500) = NULL,
@EnteredBy nvarchar(100) = NULL,
@UpdatedBy nvarchar(100) = NULL,
@IpAddress nvarchar(100) = NULL,
@McAddress nvarchar(100) = NULL,
@HostName nvarchar(100) 
DocumentType_Crud                                                                                                                
CREATE PROC [dbo].[DocumentType_Crud](
@DocumentTypeID  int  = NULL,
@DocumentTypeName    nvarchar(500) = NULL,
@DocumentTypeCode    nvarchar(500) = NULL,
@ForStaff bit = NULL,
@ForStudent bit = NULL,
@EnteredBy nvarchar(100) = NULL,
@UpdatedBy nv
Fee_Waveoff_CRUD                                                                                                                 CREATE proc [dbo].[Fee_Waveoff_CRUD]
@mode nvarchar(100)='',
@Studentid int=0,
@sessionId int=0,
 @InvoiceDetailId INT = 0,
 @Amount DECIMAL(18,2) = 0,
 @WaiveOffAmount DECIMAL(18,2) = 0,
 @Adjustment DECIMAL(18,2) = 0,
 @Remark NVARCHAR(500) = '',
Occupation_Crud                                                                                                                  CREATE PROC [dbo].[Occupation_Crud](
@OccupationID int  = NULL,
@OccupationName nvarchar(500) = NULL,
@EnteredBy nvarchar(100) = NULL,
@UpdatedBy nvarchar(100) = NULL,
@IpAddress nvarchar(100) = NULL,
@McAddress nvarchar(100) = NULL,
@HostName nvarc
PickupPoint_Crud                                                                                                                 
/* ---------- 1. PickupPoint_Crud ---------- */
CREATE PROCEDURE dbo.PickupPoint_Crud
    @PickupPointId INT = NULL,
    @RouteId INT = NULL,
    @PickupPointName NVARCHAR(400) = NULL,
    @VehicleId INT = NULL,
    @Distance DECIMAL(18, 2) = NULL,
    @T
PickupPointFees_Crud                                                                                                             
/* ---------- 3. PickupPointFees_Crud ---------- */
CREATE PROCEDURE dbo.PickupPointFees_Crud
    @PickupPointFeeId INT = NULL,
    @PickupPointId INT = NULL,
    @SchoolId INT = NULL,
    @FeeMonth INT = NULL,
    @TransportFees DECIMAL(18, 2) = NULL,
  
Qualification_Crud                                                                                                               Create PROC [dbo].[Qualification_Crud](
@QualificationID   int  = NULL,
@QualificationName   nvarchar(500) = NULL,
@ForEmp  nvarchar(500) = NULL,
@EnteredBy nvarchar(100) = NULL,
@UpdatedBy nvarchar(100) = NULL,
@IpAddress nvarchar(100) = NULL,
@McA
Registration_Crud                                                                                                                
CREATE   PROC [dbo].[Registration_Crud](
@Id int = NULL,
@optMode nvarchar(100)=NULL,
@RegNo nvarchar(100)=NULL,
@result int=NULL out,
@Remark nvarchar(100)=null,
@Reg_Id int = null,
@RegType nvarchar(100) = null,
@StudentName nvarchar(100) = null
Route_Crud                                                                                                                                 
CREATE PROCEDURE [dbo].[Route_Crud] (              
 @RouteId int = null,            
    @RouteName NVARCHAR(100) = null,              
    @SchoolId int = null,              
    @EnteredBy NVARCHAR(256) = null,              
    @Mode N
sp_SaveFeeStructureAssignment                                                                                                    

CREATE PROCEDURE [dbo].[sp_SaveFeeStructureAssignment]
(  
    @AssId int=0,
    @SchoolId INT=0,
    @AcademicSessionId INT=0,
    @AdmissionCategoryId INT=0,
    @StreamId INT=0,
    @WingId INT=0,
    @FeeStructureId INT=0,
    @mode nvarch
SP_seatAllocation                                                                                                                CREATE proc [dbo].[SP_seatAllocation](
@seatAllocationId int  = null,
@schoolID int = null,
@wingId int = null,
@sessionId nvarchar(100) = null,
@streamID nvarchar(100) = null,
@classID nvarchar(100) = null,
@capacity nvarchar(max) = null,
@Registr
sp_userDetails                                                                                                                   
CREATE PROCEDURE [dbo].[sp_userDetails](
    @userID nvarchar(max) = null,
    @emailid nvarchar(max) = null,
    @FirstName nvarchar(200) = null,
    @LastName nvarchar(200) = null,
    @Gender nvarchar(200) = null,
    @Jobtitle nvarchar(200) = null,
  
State_Crud                                                                                                                       CREATE PROC [dbo].[State_Crud](
@StateID int=NULL,
@CountryId int  = NULL,
@StateName nvarchar(500) = NULL,
@EnteredBy nvarchar(100) = NULL,
@UpdatedBy nvarchar(100) = NULL,
@IpAddress nvarchar(100) = NULL,
@McAddress nvarchar(100) = NULL,
@HostNam
TransportStop_Crud                                                                                                               

CREATE procedure [dbo].[TransportStop_Crud](        
@Schoolid int = null,        
@RouteId int = null,        
@StopId int = null,        
@term nvarchar(100) = null,        
@StopName nvarchar(100) = null,        
@PickupTime nvarchar(100) = nu
TransportStop_Crud_13022026                                                                                                      

Create procedure [dbo].[TransportStop_Crud_13022026](        
@Schoolid int = null,        
@RouteId int = null,        
@StopId int = null,        
@term nvarchar(100) = null,        
@StopName nvarchar(100) = null,        
@PickupTime nvarchar(
usp_CRUDConcessionPolicy                                                                                                         CREATE PROCEDURE [dbo].[usp_CRUDConcessionPolicy]
(
    @ConcessionPolicyId INT = 8,
    @SessionId INT=0,
    @SchoolId INT=0,
    @PolicyTypeId INT=0,
    @PolicyName VARCHAR(150)=0,
    @FromDate DATE='',
    @ToDate DATE='',
    @CreatedBy VAR
Vehicle_Crud                                                                                                                     
CREATE   PROCEDURE [dbo].[Vehicle_Crud](
    @Mode nvarchar(20) = null,
    @SchoolId int = null,
    @VehicleId int = null,

    @VehicleNo varchar(30) = null,
    @BusName varchar(50) = null,
    @VehicleModel varchar(50) = null,
    @YearModel varchar(
Vehicle_Crud_bkold                                                                                                               
CREATE procedure [dbo].[Vehicle_Crud_bkold](          
 @Mode nvarchar(20) = null,          
 @SchoolId int = null,          
 @VehicleId int = null,        
 @VehicleName varchar(50) = null,        
 @VehicleType varchar(50) = null,        
 @Vehi
VehicleDocument_Crud                                                                                                             
CREATE PROCEDURE dbo.VehicleDocument_Crud
    @VehicleDocumentId INT = NULL,
    @VehicleId INT = NULL,
    @SchoolId INT = NULL,
    @AcademicSessionId INT = NULL,
    @DocumentType NVARCHAR(100) = NULL,
    @DocumentName NVARCHAR(255) = NULL,
    @FileP
wingCrud                                                                                                                         CREATE proc [dbo].[wingCrud](

@wingName nvarchar(200) = null,
@BoardId nvarchar(200)	= null,
@wingId int = null,
@EnteredBy nvarchar(200)	= null,
@mode nvarchar(200)	= null,
@msgOut nvarchar(200)	= null out,
@Result int = null out,
@Session int =
