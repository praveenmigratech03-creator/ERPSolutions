-- ============================================================================
-- StudentAltMobile_AdmissionCrud.sql
-- Alternate Mobile No for Father / Mother / Guardian on the Student Detail
-- (admission) form:
--   1) ParentDetails: F_AltContactNo, M_AltContactNo, Gur_AltMobile
--   2) Admission_Crud: new params, stored in Insert/Update (both branches),
--      returned by getadmissionData so the form re-fills them on edit
-- Safe to re-run (column adds are guarded; SP is recreated whole).
-- ============================================================================

SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.ParentDetails') AND name = 'F_AltContactNo')
    ALTER TABLE dbo.ParentDetails ADD F_AltContactNo NVARCHAR(80) NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.ParentDetails') AND name = 'M_AltContactNo')
    ALTER TABLE dbo.ParentDetails ADD M_AltContactNo NVARCHAR(80) NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.ParentDetails') AND name = 'Gur_AltMobile')
    ALTER TABLE dbo.ParentDetails ADD Gur_AltMobile NVARCHAR(80) NULL;
GO
IF OBJECT_ID('dbo.Admission_Crud') IS NOT NULL
    DROP PROCEDURE dbo.Admission_Crud;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
CREATE PROCEDURE [dbo].[Admission_Crud](
@Id int = NULL,
@optMode nvarchar(100)=NULL,
@RegNo nvarchar(100)=NULL,
@result int=NULL out,
@Remark nvarchar(100)=null,
@Reg_Id int = null,
@RegType nvarchar(100) = null,
@StudentName nvarchar(100) = null,
@cStatus nvarchar(100) = null,
    @EnqID INT = NULL,
    @EnquiryNo NVARCHAR(MAX) = NULL,
    @RegistrationNo NVARCHAR(MAX) = NULL,
	 @AdmissionNo NVARCHAR(MAX) = NULL,
    @SchoolID INT = NULL,
    @FirstName NVARCHAR(255) = NULL,
    @MiddleName NVARCHAR(255) = NULL,
    @LastName NVARCHAR(255) = NULL,
    @DOB NVARCHAR(255) = NULL,
    @Gender NVARCHAR(10) = NULL,
    @Stu_Mobile NVARCHAR(20) = NULL,
    @Stu_Email NVARCHAR(255) = NULL,
    @Religion INT = NULL,
    @AadharNo NVARCHAR(20) = NULL,
    @PanNo NVARCHAR(100) = NULL,
    @Category NVARCHAR(100) = NULL,
    @SubCategory NVARCHAR(100) = NULL,
    @AddmissionDate NVARCHAR(255) = NULL,
	@JoiningDate NVARCHAR(255) = NULL,
    @Class NVARCHAR(50) = NULL,
    @Stream NVARCHAR(50) = NULL,
    @Session NVARCHAR(50) = NULL,
    @AdmCategory NVARCHAR(50) = NULL,
    @TransportFacility BIT = NULL,
    @FatherTitle NVARCHAR(10) = NULL,
    @FatherName NVARCHAR(255) = NULL,
    @F_Qualification NVARCHAR(255) = NULL,
    @F_Occupation NVARCHAR(255) = NULL,
    @F_ContactNo NVARCHAR(20) = NULL,
    @F_AltContactNo NVARCHAR(20) = NULL,
    @F_Email NVARCHAR(255) = NULL,
    @MotherTitle NVARCHAR(10) = NULL,
    @MotherName NVARCHAR(255) = NULL,
    @M_Qualification NVARCHAR(255) = NULL,
    @M_Occupation NVARCHAR(255) = NULL,
    @M_ContactNo NVARCHAR(20) = NULL,
    @M_AltContactNo NVARCHAR(20) = NULL,
    @M_Email NVARCHAR(255) = NULL,
    @GurTitle NVARCHAR(10) = NULL,
    @GName NVARCHAR(255) = NULL,
    @G_Qualification NVARCHAR(255) = NULL,
    @G_Occupation NVARCHAR(255) = NULL,
    @Gur_Mobile NVARCHAR(20) = NULL,
    @Gur_AltMobile NVARCHAR(20) = NULL,
    @Gur_Email NVARCHAR(255) = NULL,

	@Section [nvarchar](50)= NULL,
	@RollNo [nvarchar](50)= NULL,
	@House [nvarchar](50)= NULL,
	@SelectedSubject [nvarchar](50)= NULL,

   
    @Per_Address NVARCHAR(255) = NULL,
    @Per_Country int = NULL,
    @Per_State int = NULL,
    @Per_City int = NULL,
    @Per_Post NVARCHAR(20) = NULL,
    @Per_Thana NVARCHAR(50) = NULL,
    @Per_Tahsil NVARCHAR(50) = NULL,
    @Per_PinCode NVARCHAR(10) = NULL,
    @Cor_Address NVARCHAR(255) = NULL,
    @Cor_Country int = NULL,
    @Cor_State int = NULL,
    @Cor_City int = NULL,
    @Cor_Post NVARCHAR(20) = NULL,
    @Cor_Thana NVARCHAR(50) = NULL,
    @Cor_Tahsil NVARCHAR(50) = NULL,
    @Cor_PinCode NVARCHAR(10) = NULL,
    @EnteredBy NVARCHAR(100) = NULL,
    @UpdatedBy NVARCHAR(100) = NULL,
    @Status INT = NULL,
    @Remarks NVARCHAR(100) = NULL,
	@RTE_Student bit = NULL,
	@RTE_Student_Base NVARCHAR(100) = NULL,
		@RTE_CertificateNO NVARCHAR(100) = NULL,

	@LastSchoolTable LastSchoolDataDT readonly,
	@SiblingTable SiblingDataDT readonly,
	@msgOut nvarchar(100) =Null out,

	@FollowDate Date = NULL,
@CommunicationType nvarchar(200) = NULL,
@CommunicatedBy nvarchar(200) = NULL,
@Comments nvarchar(max ) = NULL,
@ScheduleNC bit = NULL,
@Purpose nvarchar(200) = NULL,
@AssignTo nvarchar(200) = NULL,
@SNCDate Date = Null,
@SNCTime Time = NULL,
@startdate Date=null,
@endDate Date=null,
@Type nvarchar(200)=null,
@query nvarchar(max)=null,
@studentIds nvarchar(max)=null,
@orderby nvarchar(200)=null,
@studentWithRollNo studentWithRollNo readonly,
@PromotionStatus nvarchar(100)=null,

@studentPhoto nvarchar(max)=null,
	@AdmissionTableType AdmissionTableType readonly,


	@ExtraCol1 NVARCHAR(MAX)=null,
@ExtraCol2 NVARCHAR(MAX)=null,
@ExtraCol3 NVARCHAR(MAX)=null,
@ExtraCol4 NVARCHAR(MAX)=null,
@ExtraCol5 NVARCHAR(MAX)=null,
@ExtraCol6 NVARCHAR(MAX)=null,
@ExtraCol7 NVARCHAR(MAX)=null,
@ExtraCol8 NVARCHAR(MAX)=null,
@ExtraCol9 NVARCHAR(MAX)=null,
@ExtraCol10 NVARCHAR(MAX)=null,
@AddressID INT=NULL,
@ParentID INT=NULL,
@StudentID int = null,
@selectedColumns NVARCHAR(MAX)=null,
@userid nvarchar(100) = null,
@NextRegNum nvarchar(200)='',

	@IsActiveFilter INT = 1  -- 1 = active only, 0 = inactive only (used by student list Active/Inactive toggle)
)
AS 
BEGIN
IF(@optMode='Insert')
BEGIN

				   --    select @AdmissionNo=  'ADM/' + right('00'+ cast(@SchoolID as nvarchar(10)),3) +'/'+cast(right(@Session,2) as nvarchar(10))+'/'+	 
					  --right('00000'+cast(isnull(max(right(AdmissionNo,6)),0)+1 as nvarchar(20)),6) from AdmissionDetailsMaster where schoolid=@SchoolID and Session=@Session
					  		
	BEGIN TRY
        BEGIN TRANSACTION;

					       SET @AdmissionNo = dbo.GetNextAdmissionNo(@SchoolID, @Session);

					  INSERT INTO ParentDetails (
        FatherTitle, FatherName, F_Qualification, F_Occupation, F_ContactNo, F_AltContactNo, F_Email,
        MotherTitle, MotherName, M_Qualification, M_Occupation, M_ContactNo, M_AltContactNo, M_Email,
        GuardianTitle, GName, G_Qualification, G_Occupation, Gur_Mobile, Gur_AltMobile, Gur_Email
    )
    VALUES (
        @FatherTitle, @FatherName, @F_Qualification, @F_Occupation, @F_ContactNo, @F_AltContactNo, @F_Email,
        @MotherTitle, @MotherName, @M_Qualification, @M_Occupation, @M_ContactNo, @M_AltContactNo, @M_Email,
       @GurTitle, @GName,@G_Qualification, @G_Occupation, @Gur_Mobile, @Gur_AltMobile, @Gur_Email
    );
	set @ParentID = SCOPE_IDENTITY();

	  -- 3. Insert into AddressDetails
    INSERT INTO AddressDetails (
        cor_Address, cor_Country, cor_State, cor_City, cor_Post, cor_Thana, cor_Tahsil, cor_PinCode,
        per_Address, per_Country, per_State, per_City, per_Post, per_Thana, per_Tahsil, per_PinCode
    )
    VALUES (
        @Cor_Address, @Cor_Country, @Cor_State, @Cor_City, @Cor_Post, @Cor_Thana, @Cor_Tahsil, @Cor_PinCode,
        @Per_Address, @Per_Country, @Per_State, @Per_City, @Per_Post, @Per_Thana, @Per_Tahsil, @Per_PinCode
    );
    set @AddressID  = SCOPE_IDENTITY();


	

	 INSERT INTO StudentDetails (FirstName, MiddleName, LastName, DOB, Gender, Stu_Mobile, Stu_Email,Religion,
                                    AadharNo,PanNo, Category, SubCategory, TransportFacility,
                                    ParentID, AddressID,RTE_Student,RTE_Student_Base,RTE_CertificateNo)
        VALUES (@FirstName, @MiddleName, @LastName, @DOB, @Gender, @Stu_Mobile, @Stu_Email,@Religion,
                @AadharNo,@PanNo, @Category, @SubCategory, @TransportFacility,
                @ParentID, @AddressID,@RTE_Student,@RTE_Student_Base,@RTE_CertificateNO);
		 set @StudentID  = SCOPE_IDENTITY();

		  -- ============================================================
		  -- FIX APPLIED: Added IsActive, Section, RollNo
		  -- columns to the INSERT below. Previously IsActive was NOT
		  -- being set on insert, so it defaulted to NULL, and the
		  -- listing query (LoadadmissionData / AdmFilter) filters on
		  -- "IsActive = 1" -- meaning newly saved students never showed
		  -- up in the grid even though the save succeeded.
		  -- ============================================================
        INSERT INTO AdmissionDetails (EnqID,RegistrationID,AdmissionNumber, SchoolID, StudentID, AdmissionDate,joiningDate, Session,AdmissionCategory, Class, Stream,House,
                                    Status, IsActive, Section, RollNo, Remarks, EnteredBy, EnteredDate)
        VALUES (0,0,@AdmissionNo, @SchoolID, @StudentID, @AddmissionDate,@joiningDate, @Session,@AdmCategory, @Class, @Stream,@House,
                1, 1, @Section, @RollNo, @Remarks, @EnteredBy, GETDATE());
         
			set @Result=Scope_identity();
			set @msgOut = 'Record Inserted Successfully'


			insert into LastSchoolData(studentID,LSchoolName,LAddress,LastClassName,Year,MaxMark,PassMark,Percentage,BoardName,EnteredBy,EnteredDate)
			           select @StudentID,LSchoolName,LAddress,LastClassName,Year,MaxMark,PassMark,Percentage,BoardName,EnteredBy,GETDATE() from @LastSchoolTable

			insert into SiblingData(StudentID,SiblingName,SClassName,SRelationName,EnteredBy,EnteredDate)
			          select  @StudentID,SiblingName,SClassName,SRelationName,EnteredBy,GETDATE() from  @SiblingTable

			Exec Fees_SaveStudentInvoice @studentID=@StudentID
			 COMMIT TRANSACTION;

		    END TRY
    BEGIN CATCH
        -- ? Rollback if any error
        ROLLBACK TRANSACTION;

        -- Optionally return error info
        SET @msgOut = 'Error: ' + ERROR_MESSAGE();
        SET @result = 0;
    END CATCH
END
IF(@optMode='Update')
BEGIN
	          SELECT  @StudentID = r.StudentID,  @ParentID = s.ParentID,  @AddressID = s.AddressID FROM AdmissionDetails r
              left JOIN StudentDetails s ON r.StudentID = s.StudentID
              WHERE r.AdmissionID = @Id;
		IF EXISTS (SELECT 1 FROM ParentDetails WHERE ParentID = @ParentID)
		BEGIN
            UPDATE ParentDetails
			SET 
			    FatherTitle = @FatherTitle,
			    FatherName = @FatherName,
			    F_Qualification = @F_Qualification,
			    F_Occupation = @F_Occupation,
			    F_ContactNo = @F_ContactNo,
			    F_AltContactNo = @F_AltContactNo,
			    F_Email = @F_Email,
			    MotherTitle = @MotherTitle,
			    MotherName = @MotherName,
			    M_Qualification = @M_Qualification,
			    M_Occupation = @M_Occupation,
			    M_ContactNo = @M_ContactNo,
			    M_AltContactNo = @M_AltContactNo,
			    M_Email = @M_Email,
			    GuardianTitle = @GurTitle,
			    GName = @GName,
			    G_Qualification = @G_Qualification,
			    G_Occupation = @G_Occupation,
			    Gur_Mobile = @Gur_Mobile,
			    Gur_AltMobile = @Gur_AltMobile,
			    Gur_Email = @Gur_Email
			WHERE ParentID = @ParentID;
END
		ELSE
		BEGIN

        INSERT INTO ParentDetails (
        FatherTitle, FatherName, F_Qualification, F_Occupation, F_ContactNo, F_AltContactNo, F_Email,
        MotherTitle, MotherName, M_Qualification, M_Occupation, M_ContactNo, M_AltContactNo, M_Email,
        GuardianTitle, GName, G_Qualification, G_Occupation, Gur_Mobile, Gur_AltMobile, Gur_Email
    )
    VALUES (
        @FatherTitle, @FatherName, @F_Qualification, @F_Occupation, @F_ContactNo, @F_AltContactNo, @F_Email,
        @MotherTitle, @MotherName, @M_Qualification, @M_Occupation, @M_ContactNo, @M_AltContactNo, @M_Email,
       @GurTitle, @GName,@G_Qualification, @G_Occupation, @Gur_Mobile, @Gur_AltMobile, @Gur_Email
    );
	set @ParentID = SCOPE_IDENTITY();
END
		
		IF EXISTS (SELECT 1 FROM AddressDetails WHERE AddressID = @AddressID)
BEGIN
        UPDATE AddressDetails
		SET 
		    Cor_Address = @Cor_Address,
		    Cor_Country = @Cor_Country,
		    Cor_State = @Cor_State,
		    Cor_City = @Cor_City,
		    Cor_Post = @Cor_Post,
		    Cor_Thana = @Cor_Thana,
		    Cor_Tahsil = @Cor_Tahsil,
		    Cor_PinCode = @Cor_PinCode,
		    Per_Address = @Per_Address,
		    Per_Country = @Per_Country,
		    Per_State = @Per_State,
		    Per_City = @Per_City,
		    Per_Post = @Per_Post,
		    Per_Thana = @Per_Thana,
		    Per_Tahsil = @Per_Tahsil,
		    Per_PinCode = @Per_PinCode
		WHERE AddressID = @AddressID
END
ELSE
BEGIN
           INSERT INTO AddressDetails (
        cor_Address, cor_Country, cor_State, cor_City, cor_Post, cor_Thana, cor_Tahsil, cor_PinCode,
        per_Address, per_Country, per_State, per_City, per_Post, per_Thana, per_Tahsil, per_PinCode
		)
		VALUES (
		    @Cor_Address, @Cor_Country, @Cor_State, @Cor_City, @Cor_Post, @Cor_Thana, @Cor_Tahsil, @Cor_PinCode,
		    @Per_Address, @Per_Country, @Per_State, @Per_City, @Per_Post, @Per_Thana, @Per_Tahsil, @Per_PinCode
		);
		set @AddressID  = SCOPE_IDENTITY();
END
		
		
		
		IF EXISTS (SELECT 1 FROM StudentDetails WHERE  StudentID = @StudentID)
BEGIN
        UPDATE StudentDetails
	SET 
	ParentID = @ParentID,
	AddressID = @AddressID,
    FirstName = @FirstName,
    MiddleName = @MiddleName,
    LastName = @LastName,
    DOB = @DOB,
    Gender = @Gender,
    Stu_Mobile = @Stu_Mobile,
    Stu_Email = @Stu_Email,
    Religion = @Religion,
    AadharNo = @AadharNo,
    PanNo = @PanNo,
    Category = @Category,
    SubCategory = @SubCategory,
    TransportFacility = @TransportFacility,
    RTE_Student = @RTE_Student,
    RTE_Student_Base = @RTE_Student_Base,
    RTE_CertificateNo = @RTE_CertificateNO
WHERE StudentID = @StudentID;
END
ELSE
BEGIN
INSERT INTO StudentDetails (FirstName, MiddleName, LastName, DOB, Gender, Stu_Mobile, Stu_Email,Religion,
                                    AadharNo,PanNo, Category, SubCategory, TransportFacility,
                                    ParentID, AddressID,RTE_Student,RTE_Student_Base,RTE_CertificateNo)
        VALUES (@FirstName, @MiddleName, @LastName, @DOB, @Gender, @Stu_Mobile, @Stu_Email,@Religion,
                @AadharNo,@PanNo, @Category, @SubCategory, @TransportFacility,
                @ParentID, @AddressID,@RTE_Student,@RTE_Student_Base,@RTE_CertificateNO);
		 set @StudentID  = SCOPE_IDENTITY();

 
END
		UPDATE AdmissionDetails
SET 
    SchoolID = @SchoolID,
    AdmissionDate = @AddmissionDate,
	joiningDate = @JoiningDate,
    Session = @Session,
    AdmissionCategory = @AdmCategory,
    Class = @Class,
    Stream = @Stream,
	House = @House,
	Section = @Section,
	RollNo = @RollNo,
	IsActive = 1,
    Remarks = @Remarks,
    UpdatedBy = @EnteredBy,
    UpdatedDate = GETDATE()
WHERE AdmissionID = @Id;

			select @Result=@Id;
			select @msgOut = 'Record Updated Successfully';
			
			if exists(select 1 from LastSchoolData where  studentID= @StudentID)
			BEGIN
			   			delete from LastSchoolData where studentID=@StudentID
			END
			if exists(select 1 from SiblingData where studentID= @StudentID)
			BEGIN
						delete from SiblingData where studentID= @StudentID;
			END

			insert into LastSchoolData(studentID,LSchoolName,LAddress,LastClassName,Year,MaxMark,PassMark,Percentage,BoardName,EnteredBy,EnteredDate)
			            select @StudentID,LSchoolName,LAddress,LastClassName,Year,MaxMark,PassMark,Percentage,BoardName,EnteredBy,GETDATE() from @LastSchoolTable

			insert into SiblingData(studentID,SiblingName,SClassName,SRelationName,EnteredBy,EnteredDate)
			           select  @StudentID,SiblingName,SClassName,SRelationName,EnteredBy,GETDATE() from  @SiblingTable

	   END
IF(@optMode='LoadadmissionData')
BEGIN
		  select  ColumnID,DisplayName from EnquiryColumns  T1
		left join EnquiryRoleColumnMap T2 on T1.ColumnID=t2.EnquiryColumnID
		left join AspNetUserRoles T3 on T2.RoleId=T3.RoleId
		left join AspNetUsers T4 on T3.UserId=T4.Id where  T4.Email=@userid and  ISNULL(T1.IsShow, 1) = 1 and ISNULL(T1.Type, 0)=3


			   select  ColumnID,ColumnName,DisplayName from EnquiryColumns  T1
		left join EnquiryRoleColumnMap T2 on T1.ColumnID=t2.EnquiryColumnID
		left join AspNetUserRoles T3 on T2.RoleId=T3.RoleId
		left join AspNetUsers T4 on T3.UserId=T4.Id where  T4.Email=@userid and ISNULL(T1.Type, 0)=3  AND ISNULL(T1.IsShow, 1) = 1
  AND (
        @selectedColumns IS NULL  -- if no selection, return all columns
        OR T1.ColumnID IN (SELECT value FROM STRING_SPLIT(@selectedColumns, ','))
      );

	select r.AdmissionID AdmissionID,isnull(r.EnqID,0) as EnqID,isnull(r.RegistrationID,0) as RegistrationID,AdmissionNumber AdmissionNumber,AdmissionDate,JoiningDate
            ,s.SessionName as Session,isnull(admCat.CategoryName ,'') AdmissionCategory,ISNULL(c.ClassName, '') AS Class, ISNULL(Stream.StreamName, '') AS Stream,
			Section,RollNo,hm.HouseName as House, ISNULL(esm.Status, '') AS Status,Remarks,r.enteredBy EnteredBy,r.EnteredDate,
						
			 -- Student Info
            isnull(stu.FirstName,'') FirstName, isnull(stu.MiddleName, '') MiddleName,isnull(stu.LastName,'')  AS LastName, stu.DOB AS DOB,  ISNULL(stu.Stu_Mobile, '') AS Stu_Mobile,  ISNULL(stu.Gender, '') AS Gender, isnull(Stu_Email,'') Stu_Email,
			 ISNULL(rm.ReligionName, '') AS Religion, ISNULL(stu.AadharNo, '') AS AadharNo,ISNULL(stu.PanNo, '') AS PanNo,ISNULL(category.CategoryName, '') AS Category,ISNULL(subcategory.SubCategoryname, '') AS SubCategory,
			 ISNULL(stu.TransportFacility, 0) AS TransportFacility, ISNULL(stu.RTE_Student, 0) AS RTE_Student,ISNULL(stu.RTE_Student_Base, '') AS RTE_Student_Base,ISNULL(stu.RTE_CertificateNo, '') AS RTE_CertificateNo,isnull(stu.ApaarId, '') AS ApaarId,isnull(stu.UID, '') AS UID,
			 -- Father Info
			 isnull(fTitleMaster.TitleName,'') FatherTitle,isnull(FatherName,'') FatherName,  ISNULL(fqualification.QualificationName, '') AS FQualification,ISNULL(foccupation.OccupationName, '') AS FOccupation, ISNULL(p.F_ContactNo, '') AS F_ContactNo, ISNULL(p.F_Email, '') AS F_Email,
			 -- Mother Info
			 isnull(mTitleMaster.TitleName,'') MotherTitle,isnull(MotherName,'') MotherName,  ISNULL(mqualification.QualificationName, '') AS MQualification,ISNULL(moccupation.OccupationName, '') AS MOccupation, ISNULL(p.M_ContactNo, '') AS M_ContactNo, ISNULL(p.M_Email, '') AS M_Email,
			 -- Guardian Title Info
			 isnull(gTitleMaster.TitleName,'') GuardianTitle,isnull(GName,'') GName,  ISNULL(gqualification.QualificationName, '') AS G_Qualification,ISNULL(goccupation.OccupationName, '') AS G_Occupation, ISNULL(p.Gur_Mobile, '') AS Gur_Mobile, ISNULL(p.Gur_Email, '') AS Gur_Email,

			 -- Correspondence Address
			 ISNULL(addr.Cor_Address, '') AS Cor_Address, ISNULL(pcoun.CountryName, '') AS per_Country, ISNULL(State.StateName, '') AS Cor_State,  ISNULL(City.CityName, '') AS Cor_City, ISNULL(addr.Cor_Post, '') AS Cor_Post, ISNULL(addr.Cor_Thana, '') AS Cor_Thana, ISNULL(addr.Cor_Tahsil, '') AS Cor_Tahsil,ISNULL(addr.Cor_Pincode, '') AS Cor_Pincode,
			 			 ISNULL(addr.per_Address, '') AS per_Address, ISNULL(coun.CountryName, '') AS Cor_Country, ISNULL(pstate.StateName, '') AS per_State,  ISNULL(pcity.CityName, '') AS per_City, ISNULL(addr.per_Post, '') AS per_Post, ISNULL(addr.per_Thana, '') AS per_Thana, ISNULL(addr.per_Tahsil, '') AS per_Tahsil,ISNULL(addr.per_PinCode, '') AS per_PinCode
				FROM AdmissionDetails r
				LEFT JOIN StudentDetails stu ON stu.StudentID = r.StudentID
				left join houseMaster hm on House = hm.HouseID 
				LEFT JOIN ParentDetails p ON p.ParentID = stu.ParentID
				LEFT JOIN AddressDetails addr ON addr.AddressID = stu.AddressID
				left join SessionMaster s on s.SessionID=r.Session 
			   left join Class c on c.classId=r.Class
			   left join EnquiryStatusMaster esm on esm.id = r.status
			   left join Stream on Stream.streamId=r.Stream
			   left join religionMaster rm on rm.ReligionID=stu.Religion
			   left join category on category.CategoryID=stu.Category
			   left join subcategory on subcategory.SubCategoryID=stu.SubCategory
			   left join Qualification fqualification on fqualification.QualificationID=p.F_Qualification
			   left join Qualification mqualification on mqualification.QualificationID=p.M_Qualification
			   left join Qualification gqualification on gqualification.QualificationID=p.G_Qualification
				left join Occupation foccupation on foccupation.OccupationID = p.F_Occupation
				left join Occupation moccupation on moccupation.OccupationID = p.M_Occupation
				left join Occupation goccupation on goccupation.OccupationID = p.G_Occupation
				left join TitleMaster fTitleMaster on fTitleMaster.TitleID=p.FatherTitle
				left join TitleMaster mTitleMaster on mTitleMaster.TitleID=p.MotherTitle
				left join TitleMaster gTitleMaster on gTitleMaster.TitleID=p.GuardianTitle
				left join AdmissionCategory admCat on admCat.CategoryID=r.AdmissionCategory
			    left join City  on City.CityID=addr.Cor_City
				   left join State  on State.StateID = addr.Cor_State
				   left join Country coun on coun.CountryID =  addr.Cor_Country

				   	    left join City pcity  on pcity.CityID=addr.per_City
				   left join State pstate on pstate.StateID = addr.per_State
				   left join Country pcoun on pcoun.CountryID =  addr.per_Country

				WHERE r.SchoolID = @SchoolID and IsActive=@IsActiveFilter
				  AND r.Status != 3 order by r.AdmissionID desc;

	   END
IF(@optMode='getadmissionData')
BEGIN
SELECT
    AdmissionID ID,
    ISNULL(SchoolID, 0) AS SchoolID,
    ISNULL(FirstName, '') AS FirstName,
    ISNULL(MiddleName, '') AS MiddleName,
    ISNULL(LastName, '') AS LastName,
    ISNULL(DOB, '') AS DOB,
    ISNULL(Gender, -1) AS Gender,
    ISNULL(Stu_Mobile, '') AS Stu_Mobile,
    ISNULL(Stu_Email, '') AS Stu_Email,
    ISNULL(Religion, -1) AS Religion,
    ISNULL(AadharNo, '') AS AadharNo,
    ISNULL(PanNo, '') AS PanNo,
    ISNULL(Category, -1) AS Category,
    ISNULL(SubCategory, -1) AS SubCategory,

    ISNULL(AdmissionDate, '') AS AddmissionDate,
	ISNULL(JoiningDate,'') AS JoiningDate,
	 ISNULL(Section, -1) AS Section,
	  ISNULL(RollNo,-1) AS RollNo,
	   ISNULL(House, -1) AS House,

    ISNULL(Class, -1) AS Class,
    ISNULL(Stream, -1) AS Stream,
    ISNULL(Session, -1) AS Session,
    ISNULL(AdmissionCategory, -1) AS AdmCategory,
    ISNULL(TransportFacility, 0) AS TransportFacility,

	-- Parent
ISNULL(p.FatherTitle, -1)        AS FatherTitle,
ISNULL(p.FatherName, '')         AS FatherName,
ISNULL(p.F_Qualification, -1)    AS F_Qualification,
ISNULL(p.F_Occupation, -1)       AS F_Occupation,
ISNULL(p.F_ContactNo, '')        AS F_ContactNo,
ISNULL(p.F_AltContactNo, '')     AS F_AltContactNo,
ISNULL(p.F_Email, '')            AS F_Email,

ISNULL(p.MotherTitle, -1)        AS MotherTitle,
ISNULL(p.MotherName, '')         AS MotherName,
ISNULL(p.M_Qualification, -1)    AS M_Qualification,
ISNULL(p.M_Occupation, -1)       AS M_Occupation,
ISNULL(p.M_ContactNo, '')        AS M_ContactNo,
ISNULL(p.M_AltContactNo, '')     AS M_AltContactNo,
ISNULL(p.M_Email, '')            AS M_Email,

ISNULL(p.GuardianTitle, -1)      AS GurTitle,
ISNULL(p.GName, '')              AS GName,
ISNULL(p.G_Qualification, -1)    AS G_Qualification,
ISNULL(p.G_Occupation, -1)       AS G_Occupation,
ISNULL(p.Gur_Mobile, '')         AS Gur_Mobile,
ISNULL(p.Gur_AltMobile, '')      AS Gur_AltMobile,
ISNULL(p.Gur_Email, '')          AS Gur_Email,
   
   -- Address
ISNULL(a.cor_Address, '')        AS Cor_Address,
ISNULL(a.cor_Country, -1)        AS Cor_Country,
ISNULL(a.cor_State, -1)          AS Cor_State,
ISNULL(a.cor_City, -1)           AS Cor_City,
ISNULL(a.cor_Post, '')           AS Cor_Post,
ISNULL(a.cor_Thana, '')          AS Cor_Thana,
ISNULL(a.cor_Tahsil, '')         AS Cor_Tahsil,
ISNULL(a.cor_PinCode, '')        AS Cor_Pincode,

ISNULL(a.per_Address, '')        AS Per_Address,
ISNULL(a.per_Country, -1)        AS Per_Country,
ISNULL(a.per_State, -1)          AS Per_State,
ISNULL(a.per_City, -1)           AS Per_City,
ISNULL(a.per_Post, '')           AS Per_Post,
ISNULL(a.per_Thana, '')          AS Per_Thana,
ISNULL(a.per_Tahsil, '')         AS Per_Tahsil,
ISNULL(a.per_PinCode, '')        AS Per_PinCode,

    ISNULL(EnteredBy, '') AS EnteredBy,
    ISNULL(EnteredDate, '') AS EnteredDate,
    ISNULL(UpdatedBy, '') AS UpdatedBy,
    ISNULL(UpdatedDate, '') AS UpdatedDate,
    ISNULL(Status, -1) AS Status,
    ISNULL(Remarks, '') AS Remarks,
    ISNULL(RTE_Student_Base, '') AS RTE_Student_Base,
    ISNULL(RTE_Student, 0) AS RTE_Student,
    ISNULL(RTE_CertificateNO, '') AS RTE_CertificateNO

	FROM AdmissionDetails r
LEFT JOIN StudentDetails s ON r.StudentID = s.StudentID
LEFT JOIN ParentDetails p ON s.ParentID = p.ParentID
LEFT JOIN AddressDetails a ON s.AddressID = a.AddressID

WHERE r.AdmissionID = @Id

	select LSchoolName,LAddress,LastClassName,Year,MaxMark,PassMark,Percentage,BoardName from LastSchoolData where StudentID=(select top 1 StudentID from AdmissionDetails where AdmissionID=@Id)
	select SiblingName,SClassName,SRelationName from SiblingData where StudentID=(select top 1 StudentID from AdmissionDetails where AdmissionID=@Id)
END
IF(@optMode='RevertAdmtoReg')
BEGIN
	BEGIN TRY
        BEGIN TRANSACTION;
						select @Reg_Id=RegistrationID from AdmissionDetails where AdmissionID=@Id
					  update AdmissionDetails set IsActive=0 where AdmissionID=@Id
					  update RegistrationDetails set Status=2,Remarks='Revert Data' where RegistrationID=@Reg_Id
					   SET @result = @Id;
               COMMIT TRANSACTION;
		    END TRY
    BEGIN CATCH
        -- ? Rollback if any error
        ROLLBACK TRANSACTION;

        -- Optionally return error info
        SET @result = 0;
    END CATCH

END

IF(@optMode='getAdmissiondownloadData')
BEGIN
	                      SELECT
						  schoolLogo,SchoolName,SchoolAddress1,SchoolAddress2,c.CityName as SCityName,state.StateName SStateName,coun.CountryName SCountry,ContactNo SContactNo,Email SEmail,
    r.AdmissionID ID,
	r.AdmissionNumber AdmissionNo,
    ISNULL(FirstName, '') AS FirstName,
    ISNULL(MiddleName, '') AS MiddleName,
    ISNULL(LastName, '') AS LastName,
    ISNULL(DOB, '') AS DOB,
    ISNULL(Gender, '') AS Gender,
    ISNULL(Stu_Mobile, '') AS Stu_Mobile,
    ISNULL(Stu_Email, '') AS Stu_Email,
    ISNULL(rm.ReligionName, '') AS Religion,
    ISNULL(AadharNo, '') AS AadharNo,
    ISNULL(PanNo, '') AS PanNo,
    ISNULL(Category.CategoryName, '') AS CategoryName,
    ISNULL(SubCategory.SubCategoryname, '') AS SubCategoryname,

    ISNULL(AdmissionDate, '') AS AddmissionDate,
	ISNULL(JoiningDate,'') AS JoiningDate,
	ISNULL(sc.SectionName,'') SectionName,
	ISNULL(r.RollNo,'') RollNo,
	ISNULL(r.House,'') House,

    ISNULL(class.ClassName,'') ClassName,
    ISNULL(stream.StreamName,'') StreamName,
    ISNULL(session.SessionName,'') SessionName,
    ISNULL(ACategory.CategoryName, '') AS AdmCategoryName,
    ISNULL(TransportFacility, 0) AS TransportFacility,


    ISNULL(fTitle.TitleName, '') AS FatherTitle,
    ISNULL(FatherName, '') AS FatherName,
    ISNULL(fqualification.QualificationName, '') AS F_Qualification,
    ISNULL(foccupation.OccupationName, '') AS F_Occupation,
    ISNULL(F_ContactNo, '') AS F_ContactNo,
    ISNULL(F_Email, '') AS F_Email,
    ISNULL(mTitle.TitleName, '') AS MotherTitle,
    ISNULL(MotherName, '') AS MotherName,
    ISNULL(mqualification.QualificationName, '') AS M_Qualification,
    ISNULL(moccupation.OccupationName, '') AS M_Occupation,
    ISNULL(M_ContactNo, '') AS M_ContactNo,
    ISNULL(M_Email, '') AS M_Email,
    ISNULL(gtitle.TitleName, '') AS GurTitle,
    ISNULL(GName, '') AS GName,
    ISNULL(gqualification.QualificationName, '') AS G_Qualification,
    ISNULL(goccupation.OccupationName, '') AS G_Occupation,
    ISNULL(Gur_Mobile, '') AS Gur_Mobile,
    ISNULL(Gur_Email, '') AS Gur_Email,
    ISNULL(Per_Address, '') AS Per_Address,
	ISNULL(pce.CityName,'') as Per_City,
	ISNULL(pse.StateName,'') Per_State,
	ISNULL(pcoune.CountryName,'') Per_Country,

    ISNULL(Per_Post, '') AS Per_Post,
    ISNULL(Per_Thana, '') AS Per_Thana,
    ISNULL(Per_Tahsil, '') AS Per_Tahsil,
    ISNULL(Per_PinCode, '') AS Per_PinCode,
    ISNULL(Cor_Address, '') AS Cor_Address,
	ISNULL(pce.CityName,'') as Cor_City,
	ISNULL(pse.StateName,'') Cor_State,
	ISNULL(pcoune.CountryName,'') Cor_Country,
    --ISNULL(Cor_Country, '') AS Cor_Country,
    --ISNULL(Cor_State, '') AS Cor_State,
    --ISNULL(Cor_City, '') AS Cor_City,
    ISNULL(Cor_Post, '') AS Cor_Post,
    ISNULL(Cor_Thana, '') AS Cor_Thana,
    ISNULL(Cor_Tahsil, '') AS Cor_Tahsil,
    ISNULL(Cor_PinCode, '') AS Cor_PinCode,
    ISNULL(Status, 0) AS Status,
    ISNULL(Remarks, '') AS Remarks,
    ISNULL(RTE_Student_Base, '') AS RTE_Student_Base,
    ISNULL(RTE_Student, 0) AS RTE_Student,
    ISNULL(RTE_CertificateNO, '') AS RTE_CertificateNO
FROM  AdmissionDetails r
LEFT JOIN StudentDetails s ON r.StudentID = s.StudentID
LEFT JOIN ParentDetails p ON s.ParentID = p.ParentID
LEFT JOIN AddressDetails a ON s.AddressID = a.AddressID
	left join SchoolMasterData smd on smd.schoolid=r.SchoolID		
	   left join City c on c.CityID=smd.CityId
				   left join State state on state.StateID = smd.StateId
				   left join Country coun on coun.CountryID = smd.CountryId
				   left join SessionMaster session on session.SessionID = r.Session
				   left join Stream stream on stream.streamId=r.Stream
				   left join Class class on class.classId=r.Class
				    left join City ce on ce.CityID=a.Cor_City
				   left join State se on se.StateID = a.Cor_State
				   left join Country coune on coune.CountryID = a.Cor_Country
				   left join Category on Category.CategoryID=s.Category
				   left join SubCategory on SubCategory.SubCategoryID=s.SubCategory
				   left join AdmissionCategory acategory on acategory.CategoryID = r.AdmissionCategory
				   left join Qualification fqualification on fqualification.QualificationID=p.F_Qualification
				   left join Qualification mqualification on mqualification.QualificationID=p.M_Qualification
				 left join Qualification gqualification on gqualification.QualificationID=p.G_Qualification

				 left join Occupation foccupation on foccupation.OccupationID = p.F_Occupation
				 				 left join Occupation moccupation on moccupation.OccupationID = p.M_Occupation
				 left join Occupation goccupation on goccupation.OccupationID = p.G_Occupation

				   left join City pce on Pce.CityID=a.Per_City
				   left join State pse on Pse.StateID = a.Per_State
				   left join Country pcoune on Pcoune.CountryID = a.Per_Country
				   left join TitleMaster fTitle on fTitle.TitleID = p.FatherTitle
				   left join TitleMaster mtitle on mtitle.TitleID = p.MotherTitle
				   left join TitleMaster gtitle on gtitle.TitleID = p.GuardianTitle
				   left join ReligionMaster rm on rm.ReligionID = s.Religion

				   left join Section sc on sc.SectionID = r.Section
        where AdmissionID=@Id;

	--select LSchoolName,LAddress,LastClassName,Year,MaxMark,PassMark,Percentage,BoardName from LastSchoolData where AdmissionID=@Id
	--select SiblingName,SClassName,SRelationName from SiblingData where AdmissionID=@Id
	   END
	   IF(@optMode='UpdateSectionchange')
	   BEGIN
	              update AdmissionDetails set Section=@section where AdmissionID in (SELECT Value FROM dbo.SplitStringToIntTable(@studentIds, ',')) and SchoolId=@SchoolId
				  set @Result=1
	   END
	   if(@optMode='RollNumberbind')
	   begin 
	        set @query = 'select AdmissionID ID,AdmissionNumber AdmissionNo,Concat(FirstName,'' '',MiddleName,'' '',LastName) StudentName,F_ContactNo,F_Email,RollNo 
			from	AdmissionDetails a left join studentdetails s on a.StudentID=s.StudentID left join ParentDetails p on p.ParentID=s.ParentID
			where  IsActive=1 and schoolID=' + cast(@SchoolID as varchar(4)) + ' and Session=' + cast(@session as varchar(4)) + ' and Class= ' + cast(@Class as varchar(4)) + ' and Section= ' + cast(@section as varchar(4))

			if(@orderby is not null and @orderby!='')
				BEGIN
				         set @query = @query + 'order by ' + @orderby
				END
					print(@query)
				exec(@query)
	   END
	   if(@optMode='Save_RollNo')
	   BEGIN
	          update T1 SET T1.RollNo=T2.RollNo from AdmissionDetails T1 
			  left join @studentWithRollNo	T2 on t1.AdmissionID=t2.StudentID where T1.SchoolID=@SchoolID    
			  
			  set @result=1
	   END
	   if(@optMode='BulkSectionBind')
	   begin
	         select AdmissionID ID,AdmissionNumber AdmissionNo,Concat(FirstName,' ',MiddleName,' ',LastName) StudentName,F_ContactNo,F_Email,RollNo 
			 from AdmissionDetails a left join studentdetails s on a.StudentID=s.StudentID left join ParentDetails p on p.ParentID=s.ParentID
			where schoolID=@SchoolID and Session=@Session and Class=@Class and Section=@Section and  IsActive=1
	   end
	   if(@optMode='copyRegdata')
	   BEGIN
					BEGIN TRY
        BEGIN TRANSACTION;

		select @SchoolID=SchoolID,@Session =Session from RegistrationDetails where RegistrationID=@Id
					SET @AdmissionNo = dbo.GetNextAdmissionNo(@SchoolID, @Session);
										select @StudentID=StudentID from StudentDetails where RegID= @Id
		INSERT INTO AdmissionDetails(EnqID,RegistrationID, SchoolID,AdmissionNumber,StudentID,
											 Session, Class,  Stream, Section, Status,  Remarks,   EnteredBy, EnteredDate)
							SELECT   e.EnqID,e.RegistrationID, e.SchoolID,   @AdmissionNo,@StudentID,
											e.Session,  e.Class,  e.Stream,  e.Section,    1, e.Remarks,  e.EnteredBy, GETDATE()
						FROM RegistrationDetails e WHERE  RegistrationID = @Id;

                      select @result=SCOPE_IDENTITY()
							
					select @StudentID=StudentID from StudentDetails where RegID= @Id
					  update RegistrationDetails set Status=3 where RegistrationID=@Id

					  			Exec Fees_SaveStudentInvoice @studentID=@result

			 COMMIT TRANSACTION;
		    END TRY
    BEGIN CATCH
        -- ? Rollback if any error
		IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        -- Optionally return error info
        SET @result = 0;
    END CATCH

	END
	if(@optMode='FilterManualPromotion')
	BEGIN
	                 set @query = '   SELECT AdmissionID ID,AdmissionNumber AdmissionNo,Concat(FirstName,'' '',MiddleName,'' '',LastName) StudentName,ClassName,SectionName
					 FROM AdmissionDetails R left join studentdetails s on r.StudentID=s.StudentID
					  left join Section sd on sd.SectionID=r.Section 
			   left join Class c on c.classId=r.Class
			   where  IsActive=1 and r.SchoolID=' + cast(@SchoolID as varchar(4)) + ' and r.session =' + cast(@Session as varchar(4))

			   	if(@class is not null and @class!='' and @class!= -1)
				BEGIN
				         set @query = @query + ' and r.class=' + cast(@class as varchar(4))  + ''
				END
				if(@stream is not null and @stream!='' and @stream != -1)
				BEGIN
				         set @query = @query + ' and r.stream =' + cast(@stream as varchar(4))  + ''
				END
				if(@section is not null and @section!='' and @section != -1)
				BEGIN
				         set @query = @query + ' and r.Section =' + cast(@section as varchar(4))  + ''
				END
					print(@query)
				exec(@query)
	END
	if(@optMode='PromoteStudent')
	BEGIN
	              insert into StudentPromoteHistory(SchoolID,StudentID,StudentName,PreviousSession,PreviousStream,PreviousClass,PreviousSection,PromotionStatus,NewSession,NewStream,NewClass,EnteredBy,EnteredDate)
				  select SchoolID,T2.Value,Concat(FirstName,'',MiddleName,'',LastName) StudentName,Session,Stream,Class,Section,@PromotionStatus,@Session,@Stream,@Class,@EnteredBy,GETDATE() from AdmissionDetails T1 left join studentdetails s on T1.StudentID=s.StudentID
				  inner join (SELECT Value FROM dbo.SplitStringToIntTable(@studentIds, ','))t2 on t1.AdmissionID=cast(t2.Value as bigint) and IsActive=1
				

	            update AdmissionDetails set Session=@Session,Stream=@Stream,Class=@Class,PromotionStatus=@PromotionStatus,UpdatedBy=@EnteredBy,UpdatedDate=GETDATE()  where AdmissionID in (SELECT Value FROM dbo.SplitStringToIntTable(@studentIds, ',')) and SchoolID=@SchoolID
				set @result=1
	END
	if(@optMode='LoadPromateGrid')
	BEGIN
	;with cte as(
		select ROW_NUMBER() over (partition by Studentid order by EnteredDate desc) rn,* from StudentPromoteHistory
	 )
	            SELECT StudentName,pc.ClassName PClassName,s.SectionName PSectionName,nc.ClassName NClassName FROM cte R
					  left join Section s on s.SectionID=r.PreviousSection
			   left join Class pc on pc.classId=r.PreviousClass
			   			   left join Class nc on nc.classId=r.NewClass where r.schoolid=@SchoolID and rn=1 
	END
	if(@optMode='loadStudentDropList')
	begin
	             select AdmissionID ID,Concat(FirstName,'',MiddleName,'',LastName) StudentName 
				 from AdmissionDetails r  left join studentdetails s on r.StudentID=s.StudentID  where SchoolID=@SchoolID and Session=@Section and Class=@Class and Section=@Section and IsActive=1
	end
	if(@optMode='AdmFilter')
	BEGIN
			    select  ColumnID,DisplayName from EnquiryColumns  T1
				left join EnquiryRoleColumnMap T2 on T1.ColumnID=t2.EnquiryColumnID
				left join AspNetUserRoles T3 on T2.RoleId=T3.RoleId
				left join AspNetUsers T4 on T3.UserId=T4.Id where  T4.Email=@userid and ISNULL(T1.Type, 0)=3 AND ISNULL(T1.IsShow, 1) = 1
		
		
					   select  ColumnID,ColumnName,DisplayName from EnquiryColumns  T1
				left join EnquiryRoleColumnMap T2 on T1.ColumnID=t2.EnquiryColumnID
				left join AspNetUserRoles T3 on T2.RoleId=T3.RoleId
				left join AspNetUsers T4 on T3.UserId=T4.Id where  T4.Email=@userid and ISNULL(T1.Type, 0)=3  AND ISNULL(T1.IsShow, 1) = 1
		  AND (
		        @selectedColumns IS NULL  -- if no selection, return all columns
		        OR T1.ColumnID IN (SELECT value FROM STRING_SPLIT(@selectedColumns, ','))
		      );

	                 -- ============================================================
	                 -- FIX APPLIED (AdmFilter block):
	                 -- 1) Space bug fixed: '...cast(@SchoolID as varchar(4)) + 'and...'
	                 --    could concatenate into an invalid token like "5and" -> removed
	                 --    the unconditional session clause from here.
	                 -- 2) Session filter was UNCONDITIONAL before (always forced
	                 --    "AND r.session = @Session"). Since the UI sends FSession = -1
	                 --    by default, this always produced "AND r.session = -1", which
	                 --    never matches any real SessionID -> grid was always empty.
	                 --    Now Session is wrapped in the same -1/blank check used by
	                 --    Class/Stream/Section/AdmCategory below, so it is skipped
	                 --    when the caller passes -1 (meaning "all sessions").
	                 -- ============================================================
	                 set @query = 'select r.AdmissionID AdmissionID,isnull(r.EnqID,0) as EnqID,isnull(r.RegistrationID,0) as RegistrationID,AdmissionNumber AdmissionNumber,AdmissionDate,JoiningDate
            ,s.SessionName as Session,isnull(admCat.CategoryName ,'''') AdmissionCategory,ISNULL(c.ClassName, '''') AS Class, ISNULL(Stream.StreamName, '''') AS Stream,
			Section,RollNo,hm.HouseName as House, ISNULL(esm.Status, '''') AS Status,Remarks,
						
			 -- Student Info
            isnull(stu.FirstName,'''') FirstName, isnull(stu.MiddleName, '''') MiddleName,isnull(stu.LastName,'''')  AS LastName, stu.DOB AS DOB,  ISNULL(stu.Stu_Mobile, '''') AS Stu_Mobile,  ISNULL(stu.Gender, '''') AS Gender, isnull(Stu_Email,'''') Stu_Email,
			 ISNULL(rm.ReligionName,'''') AS Religion, ISNULL(stu.AadharNo,'''') AS AadharNo,ISNULL(stu.PanNo,'''') AS PanNo,ISNULL(category.CategoryName,'''') AS Category,ISNULL(subcategory.SubCategoryname,'''') AS SubCategory,
			 ISNULL(stu.TransportFacility, 0) AS TransportFacility, ISNULL(stu.RTE_Student, 0) AS RTE_Student,ISNULL(stu.RTE_Student_Base,'''') AS RTE_Student_Base,ISNULL(stu.RTE_CertificateNo,'''') AS RTE_CertificateNo,isnull(stu.ApaarId,'''') AS ApaarId,isnull(stu.UID,'''') AS UID,isnull(r.EnteredBy,'''') EnteredBy,
			 -- Father Info
			 isnull(fTitleMaster.TitleName,'''') FatherTitle,isnull(FatherName,'''') FatherName,  ISNULL(fqualification.QualificationName,'''') AS FQualification,ISNULL(foccupation.OccupationName,'''') AS FOccupation, ISNULL(p.F_ContactNo,'''') AS F_ContactNo, ISNULL(p.F_Email,'''') AS F_Email,
			 -- Mother Info
			 isnull(mTitleMaster.TitleName,'''') MotherTitle,isnull(MotherName,'''') MotherName,  ISNULL(mqualification.QualificationName,'''') AS MQualification,ISNULL(moccupation.OccupationName,'''') AS MOccupation, ISNULL(p.M_ContactNo,'''') AS M_ContactNo, ISNULL(p.M_Email,'''') AS M_Email,
			 -- Guardian Title Info
			 isnull(gTitleMaster.TitleName,'''') GuardianTitle,isnull(GName,'''') GName,  ISNULL(gqualification.QualificationName,'''') AS G_Qualification,ISNULL(goccupation.OccupationName,'''') AS G_Occupation, ISNULL(p.Gur_Mobile,'''') AS Gur_Mobile, ISNULL(p.Gur_Email,'''') AS Gur_Email,

			 -- Correspondence Address
			 ISNULL(addr.Cor_Address,'''') AS Cor_Address, ISNULL(pcoun.CountryName,'''') AS per_Country, ISNULL(State.StateName,'''') AS Cor_State,  ISNULL(City.CityName,'''') AS Cor_City, ISNULL(addr.Cor_Post,'''') AS Cor_Post, ISNULL(addr.Cor_Thana,'''') AS Cor_Thana, ISNULL(addr.Cor_Tahsil,'''') AS Cor_Tahsil,ISNULL(addr.Cor_Pincode,'''') AS Cor_Pincode,
			 			 ISNULL(addr.per_Address,'''') AS per_Address, ISNULL(coun.CountryName,'''') AS Cor_Country, ISNULL(pstate.StateName,'''') AS per_State,  ISNULL(pcity.CityName,'''') AS per_City, ISNULL(addr.per_Post,'''') AS per_Post, ISNULL(addr.per_Thana,'''') AS per_Thana, ISNULL(addr.per_Tahsil,'''') AS per_Tahsil,ISNULL(addr.per_PinCode,'''') AS per_PinCode
				FROM AdmissionDetails r
				LEFT JOIN StudentDetails stu ON stu.StudentID = r.StudentID
				left join houseMaster hm on House = hm.HouseID 
				LEFT JOIN ParentDetails p ON p.ParentID = stu.ParentID
				LEFT JOIN AddressDetails addr ON addr.AddressID = stu.AddressID
				left join SessionMaster s on s.SessionID=r.Session 
			   left join Class c on c.classId=r.Class
			   left join EnquiryStatusMaster esm on esm.id = r.status
			   left join Stream on Stream.streamId=r.Stream
			   left join religionMaster rm on rm.ReligionID=stu.Religion
			   left join category on category.CategoryID=stu.Category
			   left join subcategory on subcategory.SubCategoryID=stu.SubCategory
			   left join Qualification fqualification on fqualification.QualificationID=p.F_Qualification
			   left join Qualification mqualification on mqualification.QualificationID=p.M_Qualification
			   left join Qualification gqualification on gqualification.QualificationID=p.G_Qualification
				left join Occupation foccupation on foccupation.OccupationID = p.F_Occupation
				left join Occupation moccupation on moccupation.OccupationID = p.M_Occupation
				left join Occupation goccupation on goccupation.OccupationID = p.G_Occupation
				left join TitleMaster fTitleMaster on fTitleMaster.TitleID=p.FatherTitle
				left join TitleMaster mTitleMaster on mTitleMaster.TitleID=p.MotherTitle
				left join TitleMaster gTitleMaster on gTitleMaster.TitleID=p.GuardianTitle
				left join AdmissionCategory admCat on admCat.CategoryID=r.AdmissionCategory
			    left join City  on City.CityID=addr.Cor_City
				   left join State  on State.StateID = addr.Cor_State
				   left join Country coun on coun.CountryID =  addr.Cor_Country

				   	    left join City pcity  on pcity.CityID=addr.per_City
				   left join State pstate on pstate.StateID = addr.per_State
				   left join Country pcoun on pcoun.CountryID =  addr.per_Country
			   where r.IsActive=' + cast(@IsActiveFilter as varchar(4)) + ' and r.SchoolID=' + cast(@SchoolID as varchar(4))

				if(@Session is not null and @Session!='' and @Session != -1)
				BEGIN
				         set @query = @query + ' and r.session =' + cast(@Session as varchar(4))  + ''
				END

			   	if(@class is not null and @class!='' and @class!= -1)
				BEGIN
				         set @query = @query + ' and r.class=' + cast(@class as varchar(4))  + ''
				END
				if(@stream is not null and @stream!='' and @stream != -1)
				BEGIN
				         set @query = @query + ' and r.stream =' + cast(@stream as varchar(4))  + ''
				END
				if(@section is not null and @section!='' and @section != -1)
				BEGIN
				         set @query = @query + ' and r.section =' + cast(@section as varchar(4))  + ''
				END
					if(@AdmCategory is not null and @AdmCategory!='' and @AdmCategory != -1)
				BEGIN
				         set @query = @query + ' and r.AdmissionCategory =' + cast(@AdmCategory as varchar(4))  + ''
				END
					    if(@startDate !='01/01/1990' and @endDate !='01/01/1990')
				BEGIN
                              SET @query = @query + ' AND r.EnteredDate BETWEEN ''' + CONVERT(VARCHAR, @startDate, 23) + ''' AND ''' + CONVERT(VARCHAR, @endDate, 23) + '''';
				END
				IF(@startDate!='01/01/1990' and @endDate='01/01/1990')
				BEGIN
				    SET @query = @query + ' AND r.EnteredDate = ''' + CONVERT(VARCHAR, @startDate, 23) + '''';
				
				 
				END
				 IF (@endDate!='01/01/1990' and @startDate='01/01/1990')
				    BEGIN
				        SET @query = @query + ' AND r.EnteredDate = ''' + CONVERT(VARCHAR, @endDate, 23) + '''';
				    END
					print(@query)
				exec(@query)
	END
	if(@optMode='CheckAdmNo')
	BEGIN
	               if exists(select 1 from  AdmissionDetails where schoolid=@SchoolID and AdmissionNumber=@AdmissionNo)
				   BEGIN 
				            select  @result=1
				   END
				   Else 
				   BEGIN
				         select   @result=0
				   END
	END
		if(@optMode='UpdateStudentPhoto')
	BEGIN
	              if exists(select 1 from  AdmissionDetails where schoolid=@SchoolID and AdmissionNumber=@AdmissionNo)
				   BEGIN 
				           update AdmissionDetails set StudentPhoto=@studentPhoto where schoolid=@SchoolID and AdmissionNumber=@AdmissionNo
						   select   @result=1
				   END
				   Else 
				   BEGIN
				         select   @result=0
				   END
	END
	     if(@optMode='UploadExcelStudentList')
		  BEGIN
		  
					 INSERT INTO AdmissionDetailsMaster ( AdmissionNo, SchoolID,
            FirstName, MiddleName, LastName, DOB, Gender,
            Stu_Mobile, Stu_Email, Religion, AadharNo, PanNo,
            Category, SubCategory, AddmissionDate, Class, Stream,
            Session, AdmCategory, TransportFacility, FatherTitle,
            FatherName, F_Qualification, F_Occupation, F_ContactNo,
            F_Email, MotherTitle, MotherName, M_Qualification,
            M_Occupation, M_ContactNo, M_Email, GurTitle, GName,
            G_Qualification, G_Occupation, Gur_Mobile, Gur_Email,
            AccountNo, AccountName, IFSC_Code, Per_Address,
            Per_Country, Per_State, Per_City, Per_Post, Per_Thana,
            Per_Tahsil, Per_PinCode, Cor_Address, Cor_Country,
            Cor_State, Cor_City, Cor_Post, Cor_Thana, Cor_Tahsil,
            Cor_PinCode, EnteredBy, EnteredDate, Status,RTE_Student,RTE_Student_Base,RTE_CertificateNO,Section,RollNo,House,SelectedSubject
        )
						 select  AdmissionNo, @SchoolID,
            FirstName, MiddleName, LastName, DOB, Gender,
            Stu_Mobile, Stu_Email, rm.ReligionID, AadharNo, PanNo,
            Category.CategoryID, SubCategory.SubCategoryID, AddmissionDate, Class.classId, stream.streamId,
            session.SessionID, acategory.CategoryID, TransportFacility, fTitle.TitleID,
            FatherName, fqualification.QualificationID, foccupation.OccupationID, F_ContactNo,
            F_Email, mTitle.TitleID, MotherName, mqualification.QualificationID,
            moccupation.OccupationID, M_ContactNo, M_Email, gtitle.TitleID, GName,
           gqualification.QualificationID, goccupation.OccupationID, Gur_Mobile, Gur_Email,
            AccountNo, AccountName, IFSC_Code, Per_Address,
            Pcoune.CountryId, Pse.StateID, Pce.CityID, Per_Post, Per_Thana,
            Per_Tahsil, Per_PinCode, Cor_Address, coune.CountryId, se.StateID, ce.CityID, Cor_Post, Cor_Thana, Cor_Tahsil,
            Cor_PinCode, @UpdatedBy, GETDATE(), 1,RTE_Student,RTE_Student_Base,RTE_CertificateNO,sc.SectionName,RollNo,House,SelectedSubject 
					 from @AdmissionTableType a
				  
				   left join SessionMaster session on session.SessionName = a.Session
				   left join Stream stream on stream.StreamName=a.Stream
				   left join Class class on class.ClassName=a.Class
		            

				    left join City ce on ce.CityName=a.Cor_City
				   left join State se on se.StateName = a.Cor_State
				   left join Country coune on coune.CountryName = a.Cor_Country
				   left join Category on Category.CategoryName=a.Category
				   left join SubCategory on SubCategory.SubCategoryname=a.SubCategory
				   left join AdmissionCategory acategory on acategory.CategoryName = a.AdmCategory
				   left join Qualification fqualification on fqualification.QualificationName=a.F_Qualification
				   left join Qualification mqualification on mqualification.QualificationName=a.M_Qualification
				 left join Qualification gqualification on gqualification.QualificationName=a.G_Qualification

				 left join Occupation foccupation on foccupation.OccupationName = a.F_Occupation
				 				 left join Occupation moccupation on moccupation.OccupationName = a.M_Occupation
				 left join Occupation goccupation on goccupation.OccupationName = a.G_Occupation

				   left join City pce on Pce.CityName=a.Per_City
				   left join State pse on Pse.StateName = a.Per_State
				   left join Country pcoune on Pcoune.CountryName = a.Per_Country
				   left join TitleMaster fTitle on fTitle.TitleName = a.FatherTitle
				   left join TitleMaster mtitle on mtitle.TitleName = a.MotherTitle
				   left join TitleMaster gtitle on gtitle.TitleName = a.GurTitle
				   left join ReligionMaster rm on rm.ReligionName = a.Religion
				   left join Section sc on sc.SectionName = a.Section
		  set @result = SCOPE_IDENTITY();
					 set @msgOut = 'Record insert successfully';
		  END
END


