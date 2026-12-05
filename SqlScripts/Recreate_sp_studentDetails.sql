CREATE Proc [dbo].[sp_studentDetails](
@mode nvarchar(100)=null,
	@homework_scopeID int=null,
	@IsActive bit = null,
	@ReferredBy int = null,
	@homeworkID int = null,
	@studentID  int = null,
	   @SchoolID INT= NULL,	
	     @Description NVARCHAR(MAX)= NULL,
		   @DocumentPath NVARCHAR(155)= NULL,
		      @Result INT =null OUTPUT,
    @MsgOut NVARCHAR(500) =null OUTPUT,
	@ID int = null,
	@SessionID INT= null,
	@ClassID INT= null,
	@StreamID INT= null,  
	@SectionID INT= null
)
AS
BEGIN

  if(@mode='GetSchoolData')
BEGIN
      select SchoolName,schoolLogo from SchoolMasterData where schoolid=@SchoolID
END

  if(@mode='loadHomeWorkStudent')
BEGIN
      -- Homework module removed: return empty set (same shape as before)
      select cast(NULL as int) HomeWorkID,
             cast(NULL as int) ID,
             cast(NULL as nvarchar(255)) title,
             cast(NULL as bit) IsSubmitted,
             cast(NULL as datetime) active_to,
             cast(NULL as nvarchar(255)) is_submission_required,
             cast(NULL as bit) logRead
      where 1=0
END

  if(@mode='LoadHomeworkDetails')
BEGIN
      -- Homework module removed: return empty set (same shape as before)
      select cast(NULL as int) HomeWorkID,
             cast(NULL as int) ID,
             cast(NULL as nvarchar(255)) title,
             cast(NULL as bit) IsSubmitted,
             cast(NULL as datetime) active_to,
             cast(NULL as nvarchar(max)) description,
             cast(NULL as nvarchar(255)) is_submission_required,
             cast(NULL as varchar(500)) FileLink
      where 1=0
END

if(@mode='SubmitHomeWork')
BEGIN
        BEGIN TRY
            SET @Result = 0;
            SET @MsgOut = 'Homework module is not available';
        END TRY
        BEGIN CATCH
            SET @Result = -1;
            SET @MsgOut = ERROR_MESSAGE();
        END CATCH
END

  if(@mode='LoadNoticeData')
BEGIN
           select CL.CircularID,CL.ID,Title,C.ToDate,logRead from CircularStudentList CL
		   join  CircularMaster C on CL.CircularID=C.CircularID where CL.studentID=@studentID and C.SchoolID=@SchoolID and C.IsActive=1
END

  if(@mode='LoadNoticeDetails')
BEGIN
           if not exists(select 1 from CircularStudentList where logRead=1 and  ID=@homeworkID)
		   BEGIN
		                      update CircularStudentList set logRead=1,ReadTime=GETDATE() where ID=@ID
		   END
           select CL.CircularID,CL.ID,Title,C.ToDate,C.description,
		   '/' + REPLACE(C.DocumentPath, '\', '/') AS FileLink from CircularStudentList CL
		   join  CircularMaster C on CL.CircularID=C.CircularID where CL.studentID=@studentID and C.SchoolID=@SchoolID and  CL.ID=@ID
END

  if(@mode='LoadExams')
BEGIN
      -- Examination module removed: return empty set (same shape as before)
      select cast(NULL as int) examID,
             cast(NULL as nvarchar(255)) exam_name,
             cast(NULL as nvarchar(255)) subjectName,
             cast(NULL as datetime) subjectDate,
             cast(NULL as datetime) active_from,
             cast(NULL as datetime) active_to
      where 1=0
END

if(@mode = 'LoadFeesLatest')
begin
	select distinct id as InvoiceId,invoiceno as InvoiceNo,min(installdate )InvoiceDate,b.TotalAmount TotalAmount,a.headId,
sum(a.Amount)-(sum(isnull(c.Amount,0))+sum(isnull(wf.WaiveOffAmount,0))) TotalDue,case when 
b.TotalAmount =0 then 'Closed' else 'Open' end Status

 from Invoice_Detail a

 join Invoice_Master b on a.InvoiceId=b.id 

 left join ReceiptDetail  c on c.InvoiceDetailId = a.RecordId

 left join InvoiceWaiveOff wf on wf.InvoiceDetailId=a.RecordId and a.HeadId=wf.headid

 where a.StudentId=@studentID and c.FeeReceiptDetailId is null 

group by b.id,InvoiceNo,b.TotalAmount,a.headId

end

END
