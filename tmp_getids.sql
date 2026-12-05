
CREATE proc [dbo].[GetIDs](
@optMode nvarchar(100)=null,
@userid  nvarchar(100)=null,
@result int = null out,
@userName nvarchar(100) = null,
@schoolName nvarchar(200)=null out,
@schoolID int = null
)
AS
begin
if(@optMode = 'getSchoolId')
begin
     select @result = SchoolId from UserSetups where UserId = (select Id from  AspNetUsers where UserName = @userid) and isActive=1 
end
if(@optMode = 'getStudentId')
begin
     select @result = StudentID from StudentDetails where Stu_Email = (select Email from  AspNetUsers where UserName = @userid and IsStudent=1 and EmailConfirmed=1) 
end
if(@optMode='setSchoolId')
BEGIN 
       select @userid = Id from  AspNetUsers where UserName = @userName
       if not exists (select 1 from UserSetups where UserId = @userid and isActive=1)
	   BEGIN
	   	          update UserSetups set isActive=1 where ID= (  select top 1 Id  from UserSetups  where UserId = @userid);
	   END
		   select @schoolName=SchoolName from SchoolMasterData where schoolId = ( select Top 1 SchoolId from UserSetups where UserId = @userid and isActive=1)
END
if(@optMode = 'getAllSchool')
begin
     select T1.schoolID,T1.SchoolName,isnull(T2.IsActive,0) IsActive from SchoolMasterData T1
	 join UserSetups T2 on T1.schoolid=T2.SchoolId where   UserId = (select Id from  AspNetUsers where UserName = @userName) 
end
if(@optMode = 'SetActiveSchool')
begin
        if exists(select 1 from UserSetups where SchoolId=@schoolID and  UserId = (select Id from  AspNetUsers where UserName = @userName) )
		BEGIN
		      update UserSetups set isActive=0 where UserId in ( select Id from  AspNetUsers where UserName = @userName);
			  update UserSetups set isActive=1 where SchoolId=@schoolID and UserId in ( select Id from  AspNetUsers where UserName = @userName);
		END
end
end


