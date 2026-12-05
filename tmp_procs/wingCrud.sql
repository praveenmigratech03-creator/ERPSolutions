CREATE proc [dbo].[wingCrud](

@wingName nvarchar(200) = null,
@BoardId nvarchar(200)	= null,
@wingId int = null,
@EnteredBy nvarchar(200)	= null,
@mode nvarchar(200)	= null,
@msgOut nvarchar(200)	= null out,
@Result int = null out,
@Session int = null,
@EnquiryStartDate DateTime=null,
@EnquiryEndDate	datetime = null,
@RegistrationStartDate	datetime  = null,
@RegistrationEndDate	datetime = null,
@AcademicSessionStartDate	datetime = null,
@AcademicSessionEndDate	datetime = null,
@AdmissionStartDate	datetime = null,
@AdmissionEndDate	datetime = null,
@schoolid int = null   -- NOTE: neeche kai jagah lowercase @schoolid use ho raha hai, isliye ye bhi add kiya (dekho niche wali note)
)
AS
BEGIN
IF(@mode = 'insert')
BEGIN
          insert into Wing(wingName,BoardId,SchoolID,EnteredBy,EnteredDate)
		  values(@wingName,@BoardId,@SchoolID,@EnteredBy,GETDATE())
		  set @Result=SCOPE_IDENTITY()
		  		SET @msgOut ='Record saved successfully....'

END
IF(@mode = 'update')
BEGIN
            update Wing set wingName=@wingName,BoardId=@BoardId,SchoolID=@SchoolID,UpdatedBy=@EnteredBy,UpdatedDate=GETDATE() where id=@wingId
			  set @Result=@wingId
		     SET @msgOut ='Record UPDATE successfully....'
END
if(@Mode = 'loadWing')
BEGIN
       select id,wingName from Wing where schoolID = @SchoolID

END
if(@mode = 'getWingData')
BEGIN
            select id,wingName, board from Wing w
			join Board b on b.BoardID=w.BoardID where schoolID = @SchoolID
END
if(@mode='getWing')
BEGIN
      select id,wingName,boardID from Wing where id = @wingId
END
if(@mode='DeleteWing')
BEGIN
         if exists(select 1 from WingSetUp where wingid=@wingId)
		 BEGIN
				delete	from WingSetUp where wingid=@wingId
		 END
			delete from Wing where id = @wingId
			set @Result=1
END
if(@mode = 'loadSession')
begin
     select SessionID,SessionName from SessionMaster 
     where SchoolID = @SchoolID OR SchoolID IS NULL   -- FIX: schoolwise filter add kiya, NULL wali common sessions bhi included
end
if(@mode='Stream')
begin
     select StreamID,StreamName from Stream

end
if(@mode='GetWingSetupDetails')
BEGIN
              select T1.id,T1.schoolId,T1.wingName,isnull(T2.sessionID,-1) Session,EnquiryStartDate,EnquiryEndDate,
			  RegistrationStartDate,RegistrationEndDate,AdmissionStartDate,AdmissionEndDate,AcademicSessionStartDate,AcademicSessionEndDate
			  from Wing T1
			  Left join  WingSetUp T2 on T1.id=t2.wingID where T1.id=@wingId
END
if(@mode='saveWingSetup')
Begin
        if exists(select 1 from WingSetUp where wingID=@wingId)
		BEGIN
		          update WingSetUp set sessionID=@Session,EnquiryStartDate=@EnquiryStartDate,EnquiryEndDate  = @EnquiryEndDate,
												RegistrationStartDate = @RegistrationStartDate,RegistrationEndDate = @RegistrationEndDate,
												AcademicSessionStartDate = @AcademicSessionStartDate,AcademicSessionEndDate = @AcademicSessionEndDate,
												AdmissionStartDate = @AdmissionStartDate,AdmissionEndDate = @AdmissionEndDate,updatedBy=@enteredBy,UpdatedDate=GetDate() where wingID=@wingId
		        set @Result=@wingId
		       SET @msgOut ='Record UPDATE successfully....'
		
		END
		ELSE
		BEGIN
		          insert into WingSetUp(wingid,sessionID,EnquiryStartDate,EnquiryEndDate,RegistrationStartDate,RegistrationEndDate,AcademicSessionStartDate,AcademicSessionEndDate,AdmissionStartDate,AdmissionEndDate,EnteredBy,EnteredDate)
				  values (@wingId,@Session,@EnquiryStartDate,@EnquiryEndDate,@RegistrationStartDate,@RegistrationEndDate,@AcademicSessionStartDate,@AcademicSessionEndDate,@AdmissionStartDate,@AdmissionEndDate,@EnteredBy,GETDATE())
	             set @Result=SCOPE_IDENTITY()
		  		SET @msgOut ='Record saved successfully....'
	END
End
if(@mode='AcademicDetails')
BEGIN
         select T1.id id,T1.wingName wingName,T2.sessionID,isnull(sm.SessionName,'') session,Concat(EnquiryStartDate, ' - ', EnquiryEndDate) EnquiryStartEndDate,
			  Concat(RegistrationStartDate, ' - ' , RegistrationEndDate) RegistrationStartEndDate,
			  Concat(AdmissionStartDate, ' - ' ,AdmissionEndDate) AdmissionStartEndDate,Concat(AcademicSessionStartDate,  ' - '  , AcademicSessionEndDate) AcademicSessionStartEndDate
			  from Wing T1
			  Left join  WingSetUp T2 on T1.id=t2.wingID
			  Left join SessionMaster sm on T2.sessionID=sm.SessionID 
			  where T1.SchoolID=@SchoolID   -- FIX: T1. prefix add kiya, ambiguous column error fix
END
 IF (@Mode = 'GetAllSessions')
    BEGIN 
			SELECT   SessionId,  SessionName FROM SessionMaster
    END
END
