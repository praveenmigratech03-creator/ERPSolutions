-- ============================================================================
-- RegistrationFees_AddOtherDetails.sql
-- Adds Transaction/Other-details support to Registration Fees.
--
-- Transaction Details:
--   RegistrationFees.TrnaxID + @TranxID param already existed; the Registration
--   form simply never sent it. No DB change needed for it.
--
-- Other Details:
--   1) New column RegistrationFees.OtherDetails NVARCHAR(500) NULL
--   2) Registration_Crud: new @OtherDetails param, stored by insertRegFees,
--      returned by loadregdata.
--
-- Safe to re-run (guarded ALTER TABLE; CREATE OR ALTER for the proc).
-- ============================================================================

SET NOCOUNT ON;
GO

IF COL_LENGTH('dbo.RegistrationFees','OtherDetails') IS NULL
    ALTER TABLE dbo.RegistrationFees ADD OtherDetails NVARCHAR(500) NULL;
GO

PRINT '=== Updating Registration_Crud (add @OtherDetails) ===';
GO

CREATE OR ALTER PROC [dbo].[Registration_Crud](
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
    @F_Email NVARCHAR(255) = NULL,
    @MotherTitle NVARCHAR(10) = NULL,
    @MotherName NVARCHAR(255) = NULL,
    @M_Qualification NVARCHAR(255) = NULL,
    @M_Occupation NVARCHAR(255) = NULL,
    @M_ContactNo NVARCHAR(20) = NULL,
    @M_Email NVARCHAR(255) = NULL,
    @GurTitle NVARCHAR(10) = NULL,
    @GName NVARCHAR(255) = NULL,
    @G_Qualification NVARCHAR(255) = NULL,
    @G_Occupation NVARCHAR(255) = NULL,
    @Gur_Mobile NVARCHAR(20) = NULL,
    @Gur_Email NVARCHAR(255) = NULL,
    
    @Per_Address NVARCHAR(255) = NULL,
    @Per_Country Int = NULL,
    @Per_State Int = NULL,
    @Per_City Int = NULL,
    @Per_Post NVARCHAR(20) = NULL,
    @Per_Thana NVARCHAR(50) = NULL,
    @Per_Tahsil NVARCHAR(50) = NULL,
    @Per_PinCode NVARCHAR(10) = NULL,
    @Cor_Address NVARCHAR(255) = NULL,
    @Cor_Country Int = NULL,
    @Cor_State Int = NULL,
    @Cor_City Int = NULL,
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
@query nvarchar(max)='',
@RegistrationFees int=null,
@AmountRecived float = null,
@AdvAmountRecived DECIMAL(18,2) = null,
@MinAmount float=null,
@PaymentMode nvarchar(100)=null,
@TranxID nvarchar(100)=null,
@OtherDetails nvarchar(500)=null,
@ReceiptNo nvarchar(max)=null,
@Paid float=null,
@Unpaid float=null,
@AdmissionNo nvarchar(max)=null,
@GenAdmissionNo nvarchar(max)=null,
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
@FilePath NVARCHAR(500)=null,
 @FileName NVARCHAR(255)=null,
 @DocumentID int=null,
 @AdmissionID int=null,
 @folderPath  NVARCHAR(500)=null,
 @FolderFilePath NVARCHAR(500)=null,
 @FeesHeadWise bit = null,
 @regAdvFeesID int = null,
 @HeadWiseFeesAmount HeadWiseFeesAmount readonly
)
AS 
BEGIN
IF(@optMode='copyEnqdata')
BEGIN
	BEGIN TRY
        BEGIN TRANSACTION;

		select @SchoolID=SchoolID,@Session =Session from EnquiryDetails where EnquiryID=@Id
		   --select @RegNo=  'REG/' + right('00'+ cast(@SchoolID as nvarchar(10)),3) +'/'+cast(right(@Session,2) as nvarchar(10))+'/'+	 
					--  right('00000'+cast(isnull(max(right(RegistrationNo,6)),0)+1 as nvarchar(20)),6) from RegistrationDetails WITH (TABLOCKX, HOLDLOCK) where schoolid=@SchoolID and Session=@Session
					SET @RegNo = dbo.GetNextRegistrationNo(@SchoolID, @Session);
					
					      INSERT INTO RegistrationDetails (EnqID,RegistrationNo, SchoolID,
											 Session, Class,  Stream, Section, Status,  Remarks,   EnteredBy, EnteredDate)
							SELECT   e.EnquiryID,@RegNo, e.SchoolID,  
											e.Session,  e.Class,  e.Stream,  e.Section,    1, e.Remarks,  e.EnteredBy, GETDATE()
							FROM EnquiryDetails e WHERE EnquiryID = @Id;
						   select @result=SCOPE_IDENTITY()

							update  StudentDetails set RegID=@result where EnqID=@Id;
					

					  update RegistrationDetails set RegistrationNo=@RegNo where RegistrationID=@result
					  update EnquiryDetails set Status=3 where EnquiryID=@Id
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

IF(@optMode='RevertRegistrationtoenquiry')
BEGIN

	BEGIN TRY
        BEGIN TRANSACTION;
		select @EnqID=EnqID from RegistrationDetails where RegistrationID=@Id
		print @EnqID;
					  update  StudentDetails set RegID=Null where EnqID=@EnqID;	
					  update RegistrationDetails set IsActive=0 where RegistrationID=@Id
					  update EnquiryDetails set Status=2,Remarks='Revert Data' where EnquiryID=@EnqID
					   SET @result = @Id;
					   		print 'COnfirm';
               COMMIT TRANSACTION;
		    END TRY
    BEGIN CATCH
        -- ? Rollback if any error
        ROLLBACK TRANSACTION;
		    DECLARE @ErrorMessage NVARCHAR(4000),
            @ErrorSeverity INT,
            @ErrorState INT,
            @ErrorLine INT,
            @ErrorProcedure NVARCHAR(200);

    SELECT 
        @ErrorMessage = ERROR_MESSAGE(),
        @ErrorSeverity = ERROR_SEVERITY(),
        @ErrorState = ERROR_STATE(),
        @ErrorLine = ERROR_LINE(),
        @ErrorProcedure = ERROR_PROCEDURE();

    PRINT '? ERROR OCCURRED';
    PRINT 'Message: ' + @ErrorMessage;
    PRINT 'Line: ' + CAST(@ErrorLine AS NVARCHAR(10));
    PRINT 'Procedure: ' + ISNULL(@ErrorProcedure, 'N/A');
        -- Optionally return error info
        SET @result = 0;
							   		print 'catch';
    END CATCH

END

IF(@optMode='loadRegistrationData')
BEGIN
   --         select r.ID,RegistrationNo RegistrationNumber,EnteredDate DateOfReg,s.SessionName SessionName,Concat(FirstName,' ',MiddleName,' ',LastName) StudentName,c.ClassName ClassName,FatherName,MotherName,Stu_Mobile,esm.Status Status from RegistrationMaster r
			--left join SessionMaster s on s.SessionID=r.Session 
			--   left join Class c on c.classId=r.Class
			--   left join EnquiryStatusMaster esm on esm.id = r.status
			--   where r.SchoolID=@SchoolID   and r.Status != 3


			  select ColumnID, DisplayName from (values
				(1,'Registration No.'),
				(2,'Student Name'),
				(3,'Class'),
				(4,'Session'),
				(5,'Father Name'),
				(6,'Father Contact'),
				(7,'Mother Name'),
				(8,'Mother Contact'),
				(9,'Status'),
				(10,'Registration Date')
			  ) v(ColumnID, DisplayName)


			   select ColumnID, ColumnName, DisplayName from (values
				(1,'RegistrationNo','Registration No.'),
				(2,'StudentName','Student Name'),
				(3,'Class','Class'),
				(4,'Session','Session'),
				(5,'FatherName','Father Name'),
				(6,'F_ContactNo','Father Contact'),
				(7,'MotherName','Mother Name'),
				(8,'M_ContactNo','Mother Contact'),
				(9,'Status','Status'),
				(10,'EnteredDate','Registration Date')
			  ) v(ColumnID, ColumnName, DisplayName)

	select r.RegistrationID ID,isnull(r.EnqID,0) as EnqID,RegistrationNo RegistrationNo,
			isnull(Concat(stu.FirstName,' ',stu.MiddleName,' ',stu.LastName),'') StudentName, r.EnteredDate EnteredDate,
			s.SessionName as Session,isnull(admCat.CategoryName ,'') AdmissionCategory,ISNULL(c.ClassName, '') AS Class, ISNULL(Stream.StreamName, '') AS Stream,
			Section,RollNo,House,SelectedSubject, ISNULL(esm.Status, '') AS Status,Remarks,
						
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
				FROM RegistrationDetails r
				LEFT JOIN StudentDetails stu ON stu.RegID = r.RegistrationID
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

				WHERE r.SchoolID = @SchoolID and IsActive=1
				  AND r.Status != 3 order by RegistrationID desc;

END

IF(@optMode='InsertRegistration')
BEGIN
	BEGIN TRY
        BEGIN TRANSACTION;

				   --    select @RegNo=  'REG/' + right('00'+ cast(@SchoolID as nvarchar(10)),3) +'/'+cast(right(@Session,2) as nvarchar(10))+'/'+	 
					  --right('00000'+cast(isnull(max(right(RegistrationNo,6)),0)+1 as nvarchar(20)),6) from RegistrationDetails where schoolid=@SchoolID and Session=@Session
					  SET @RegNo = dbo.GetNextRegistrationNo(@SchoolID, @Session);

					  INSERT INTO ParentDetails (
        FatherTitle, FatherName, F_Qualification, F_Occupation, F_ContactNo, F_Email,
        MotherTitle, MotherName, M_Qualification, M_Occupation, M_ContactNo, M_Email,
        GuardianTitle, GName, G_Qualification, G_Occupation, Gur_Mobile, Gur_Email
    )
    VALUES (
        @FatherTitle, @FatherName, @F_Qualification, @F_Occupation, @F_ContactNo, @F_Email,
        @MotherTitle, @MotherName, @M_Qualification, @M_Occupation, @M_ContactNo, @M_Email,
       @GurTitle, @GName,@G_Qualification, @G_Occupation, @Gur_Mobile, @Gur_Email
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


	


		  -- Insert Enquiry
        INSERT INTO RegistrationDetails (EnqID,RegistrationNo, SchoolID, Session,AdmissionCategory, Class, Stream,
                                    Status, Remarks, EnteredBy, EnteredDate)
        VALUES (0,@RegNo, @SchoolID, @Session,@AdmCategory, @Class, @Stream,
                1, @Remarks, @EnteredBy, GETDATE());
			set @Result=Scope_identity();

			 INSERT INTO StudentDetails (FirstName, MiddleName, LastName, DOB, Gender, Stu_Mobile, Stu_Email,Religion,
                                    AadharNo,PanNo, Category, SubCategory, TransportFacility,
                                    ParentID, AddressID,RTE_Student,RTE_Student_Base,RTE_CertificateNo,RegID)
        VALUES (@FirstName, @MiddleName, @LastName, @DOB, @Gender, @Stu_Mobile, @Stu_Email,@Religion,
                @AadharNo,@PanNo, @Category, @SubCategory, @TransportFacility,
                @ParentID, @AddressID,@RTE_Student,@RTE_Student_Base,@RTE_CertificateNO,@Result);
		 set @StudentID  = SCOPE_IDENTITY();


			set @msgOut = 'Record Inserted Successfully'


			insert into LastSchoolData(studentID,LSchoolName,LAddress,LastClassName,Year,MaxMark,PassMark,Percentage,BoardName,EnteredBy,EnteredDate)
			           select @StudentID,LSchoolName,LAddress,LastClassName,Year,MaxMark,PassMark,Percentage,BoardName,EnteredBy,GETDATE() from @LastSchoolTable

			insert into SiblingData(StudentID,SiblingName,SClassName,SRelationName,EnteredBy,EnteredDate)
			          select  @StudentID,SiblingName,SClassName,SRelationName,EnteredBy,GETDATE() from  @SiblingTable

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
	   SELECT  @StudentID = s.StudentID,  @ParentID = s.ParentID,  @AddressID = s.AddressID FROM RegistrationDetails r
              left JOIN StudentDetails s ON r.RegistrationID = s.RegID
              WHERE r.RegistrationID = @Id;


IF EXISTS (SELECT 1 FROM ParentDetails WHERE ParentID = @ParentID)
BEGIN
            UPDATE ParentDetails
			SET 
			    FatherTitle = @FatherTitle,
			    FatherName = @FatherName,
			    F_Qualification = @F_Qualification,
			    F_Occupation = @F_Occupation,
			    F_ContactNo = @F_ContactNo,
			    F_Email = @F_Email,
			    MotherTitle = @MotherTitle,
			    MotherName = @MotherName,
			    M_Qualification = @M_Qualification,
			    M_Occupation = @M_Occupation,
			    M_ContactNo = @M_ContactNo,
			    M_Email = @M_Email,
			    GuardianTitle = @GurTitle,
			    GName = @GName,
			    G_Qualification = @G_Qualification,
			    G_Occupation = @G_Occupation,
			    Gur_Mobile = @Gur_Mobile,
			    Gur_Email = @Gur_Email
			WHERE ParentID = @ParentID;
END
ELSE
BEGIN

        INSERT INTO ParentDetails (
        FatherTitle, FatherName, F_Qualification, F_Occupation, F_ContactNo, F_Email,
        MotherTitle, MotherName, M_Qualification, M_Occupation, M_ContactNo, M_Email,
        GuardianTitle, GName, G_Qualification, G_Occupation, Gur_Mobile, Gur_Email
    )
    VALUES (
        @FatherTitle, @FatherName, @F_Qualification, @F_Occupation, @F_ContactNo, @F_Email,
        @MotherTitle, @MotherName, @M_Qualification, @M_Occupation, @M_ContactNo, @M_Email,
       @GurTitle, @GName,@G_Qualification, @G_Occupation, @Gur_Mobile, @Gur_Email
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
                                    ParentID, AddressID,RTE_Student,RTE_Student_Base,RTE_CertificateNo,RegID)
        VALUES (@FirstName, @MiddleName, @LastName, @DOB, @Gender, @Stu_Mobile, @Stu_Email,@Religion,
                @AadharNo,@PanNo, @Category, @SubCategory, @TransportFacility,
                @ParentID, @AddressID,@RTE_Student,@RTE_Student_Base,@RTE_CertificateNO,@Id);
		 set @StudentID  = SCOPE_IDENTITY();
END

  

UPDATE RegistrationDetails
SET 
    SchoolID = @SchoolID,
    Session = @Session,
    AdmissionCategory = @AdmCategory,
    Class = @Class,
    Stream = @Stream,
    Remarks = @Remarks,
    UpdatedBy = @EnteredBy,
    UpdatedDate = GETDATE()
WHERE RegistrationID = @Id;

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

	   IF(@optMode='getRegistrationData')
	   BEGIN
		             SELECT
    r.RegistrationID ID,
    isnull(r.RegistrationNo,'') RegistrationNo,
    isnull(r.SchoolID,-1) SchoolID,
    isnull(s.StudentID,-1) StudentID,
    isnull(r.Session,-1) Session,
    isnull(r.AdmissionCategory,-1) AdmCategory,
    isnull(r.Class,-1) Class,
    isnull(r.Stream,-1) Stream,
    isnull(r.Status,-1) Status,
    isnull(r.Remarks,'') Remarks,
	 ISNULL(r.EnteredBy, '') AS EnteredBy,
    ISNULL(r.EnteredDate, '') AS EnteredDate,
    ISNULL(r.UpdatedBy, '') AS UpdatedBy,
    ISNULL(r.UpdatedDate, '') AS UpdatedDate,


	-- Student
    isnull(s.FirstName,'') FirstName,
    isnull(s.MiddleName,'') MiddleName,
    isnull(s.LastName,'') LastName,
    isnull(s.DOB,'') DOB,
    isnull(s.Gender,'') Gender,
    isnull(s.Stu_Mobile,'') Stu_Mobile,
    isnull(s.Stu_Email,'') Stu_Email,
    isnull(s.Religion,-1) Religion,
    isnull(s.AadharNo,'') AadharNo,
    isnull(s.PanNo,'') PanNo,
    isnull(s.Category,-1) Category,
    isnull(s.SubCategory,-1) SubCategory,
    isnull(s.TransportFacility,0)  TransportFacility,
    isnull(s.RTE_Student,0) RTE_Student,
    isnull(s.RTE_Student_Base,'') RTE_Student_Base,
    isnull(s.RTE_CertificateNo,'') RTE_CertificateNo,
-- Parent
ISNULL(p.FatherTitle, -1)        AS FatherTitle,
ISNULL(p.FatherName, '')         AS FatherName,
ISNULL(p.F_Qualification, -1)    AS F_Qualification,
ISNULL(p.F_Occupation, -1)       AS F_Occupation,
ISNULL(p.F_ContactNo, '')        AS F_ContactNo,
ISNULL(p.F_Email, '')            AS F_Email,

ISNULL(p.MotherTitle, -1)        AS MotherTitle,
ISNULL(p.MotherName, '')         AS MotherName,
ISNULL(p.M_Qualification, -1)    AS M_Qualification,
ISNULL(p.M_Occupation, -1)       AS M_Occupation,
ISNULL(p.M_ContactNo, '')        AS M_ContactNo,
ISNULL(p.M_Email, '')            AS M_Email,

ISNULL(p.GuardianTitle, -1)      AS GurTitle,
ISNULL(p.GName, '')              AS GName,
ISNULL(p.G_Qualification, -1)    AS G_Qualification,
ISNULL(p.G_Occupation, -1)       AS G_Occupation,
ISNULL(p.Gur_Mobile, '')         AS Gur_Mobile,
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
ISNULL(a.per_PinCode, '')        AS Per_PinCode

FROM RegistrationDetails r
LEFT JOIN StudentDetails s ON r.RegistrationID = s.RegID
LEFT JOIN ParentDetails p ON s.ParentID = p.ParentID
LEFT JOIN AddressDetails a ON s.AddressID = a.AddressID
WHERE r.RegistrationID = @Id

	select LSchoolName,LAddress,LastClassName,Year,MaxMark,PassMark,Percentage,BoardName from LastSchoolData where StudentID=(select top 1 StudentID from StudentDetails where RegID=@Id)
	select SiblingName,SClassName,SRelationName from SiblingData where StudentID=(select top 1 StudentID from StudentDetails where RegID=@Id)

	   END

	   IF(@optMode='getRegistrationdownloadData')
	   BEGIN
	                             SELECT
						  schoolLogo,SchoolName,SchoolAddress1,SchoolAddress2,scity.CityName as SCityName,sState.StateName SStateName,scoun.CountryName SCountry,ContactNo SContactNo,Email SEmail,
    r.RegistrationID ID,
	r.RegistrationNo RegistrationNumber,
    ISNULL(class.ClassName,'') ClassName,
    ISNULL(stream.StreamName,'') StreamName,
    ISNULL(session.SessionName,'') SessionName,
    ISNULL(ACategory.CategoryName, '') AS ACategoryName,
    ISNULL(Status, 0) AS Status,
    ISNULL(Remarks, '') AS Remarks,
	----Student Data
    ISNULL(s.FirstName, '') AS FirstName,
    ISNULL(s.MiddleName, '') AS MiddleName,
    ISNULL(s.LastName, '') AS LastName,
    ISNULL(s.DOB, '') AS DOB,
    ISNULL(s.Gender, -1) AS Gender,
    ISNULL(s.Stu_Mobile, '') AS Stu_Mobile,
    ISNULL(s.Stu_Email, '') AS Stu_Email,
    ISNULL(ReligionMaster.ReligionName, -1) AS Religion,
    ISNULL(s.AadharNo, '') AS AadharNo,
    ISNULL(s.PanNo, '') AS PanNo,
    ISNULL(Category.CategoryName, '') AS CategoryName,
    ISNULL(SubCategory.SubCategoryname, '') AS SubCategoryname,
	 ISNULL(s.TransportFacility, 0) AS TransportFacility,
	     ISNULL(s.RTE_Student_Base, '') AS RTE_Student_Base,
    ISNULL(s.RTE_Student, 0) AS RTE_Student,
    ISNULL(s.RTE_CertificateNO, '') AS RTE_CertificateNO,


	----ParentData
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


	---Address 
	
    ISNULL(Per_Address, '') AS Per_Address,
	ISNULL(pce.CityName,'') as Per_City,
	ISNULL(pse.StateName,'') Per_State,
	ISNULL(pcoune.CountryName,'') Per_Country,
    ISNULL(Per_Post, '') AS Per_Post,
    ISNULL(Per_Thana, '') AS Per_Thana,
    ISNULL(Per_Tahsil, '') AS Per_Tahsil,
    ISNULL(Per_PinCode, '') AS Per_PinCode,
    ISNULL(Cor_Address, '') AS Cor_Address,
	ISNULL(ce.CityName,'') as Cor_City,
	ISNULL(se.StateName,'') Cor_State,
	ISNULL(coune.CountryName,'') Cor_Country,
    ISNULL(Cor_Post, '') AS Cor_Post,
    ISNULL(Cor_Thana, '') AS Cor_Thana,
    ISNULL(Cor_Tahsil, '') AS Cor_Tahsil,
    ISNULL(Cor_PinCode, '') AS Cor_PinCode


FROM
     RegistrationDetails r
LEFT JOIN StudentDetails s ON r.RegistrationID = s.RegID
LEFT JOIN ParentDetails p ON s.ParentID = p.ParentID
LEFT JOIN AddressDetails a ON s.AddressID = a.AddressID
	left join SchoolMasterData smd on smd.schoolid=r.schoolid		
	   left join City scity on scity.CityID=smd.CityId
				   left join State sState on sState.StateID = smd.StateId
				   left join Country scoun on scoun.CountryId = smd.CountryId
				   left join SessionMaster session on session.SessionID = r.Session
				   left join Stream stream on stream.streamId=r.Stream
				   left join Class class on class.classId=r.Class
				   left join ReligionMaster on ReligionMaster.ReligionID=s.Religion

				   		   left join City pce on pce.CityID=a.Per_City
				   left join State pse on pse.StateID = a.Per_State
				   left join Country pcoune on pcoune.CountryID = a.Per_Country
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
				   left join TitleMaster fTitle on fTitle.TitleID = p.FatherTitle
				   left join TitleMaster mtitle on mtitle.TitleID = p.MotherTitle
				   left join TitleMaster gtitle on gtitle.TitleID = p.GuardianTitle
        where RegistrationID=@Id and r.IsActive=1;

	select LSchoolName,LAddress,LastClassName,Year,MaxMark,PassMark,Percentage,BoardName from LastSchoolData where studentID = (select top 1 StudentID from studentdetails where RegID=@Id)
	select SiblingName,SClassName,SRelationName from SiblingData where  studentID = (select top 1 StudentID from studentdetails where RegID=@Id)
	   END

	   if(@optMode='getRegStatusData')
	   begin
	         select RegistrationID ID,Status,isnull(Remarks,'') Remark from RegistrationDetails where RegistrationID=@Id and IsActive=1
	   end
	   if(@optMode='LoadStatus')
	   BEGIN
	             select ID,Status from EnquiryStatusMaster
	   END
	   if(@optMode='SaveRegStatus')
	   begin
	                update RegistrationDetails set Status=@Status,Remarks=@Remark where RegistrationID=@Id
	   end
	    if(@optMode='getFollowupReg')
		  begin
		         select E.RegistrationID ID,e.RegistrationNo RegistrationNumber,Concat(FirstName,' ',MiddleName,' ',LastName) StudentName,DOB,Concat(T1.TitleName,' ',FatherName) FatherName,F_ContactNo,F_Email,M_Email,Cor_Address,ES.Status 
				 from RegistrationDetails E  LEFT JOIN EnquiryStatusMaster ES ON E.Status=ES.ID
				 LEFT JOIN StudentDetails stu ON e.RegistrationID = stu.RegID
				LEFT JOIN ParentDetails p ON stu.ParentID = p.ParentID
				LEFT JOIN AddressDetails addr ON stu.AddressID = addr.AddressID
				 left join TitleMaster T1 on T1.TitleID=p.FatherTitle where E.RegistrationID=@Id and IsActive=1
		  end
		 

	    if(@optMode='InsertRegFollowUp')
		  BEGIN
		            insert into RegistrationFollowUp(RegID,RegistrationNumber,Type,StudentName,DOB,FatherName,F_ContactNo,F_Email,M_Email,Cor_Address,Status,FollowDate,
					CommunicationType,CommunicatedBy,Comments,ScheduleNC,Purpose,AssignTo,Date,Time,EnteredBy,EnteredDate)
					values(@Reg_Id,@RegNo,@RegType,@StudentName,@DOB,@FatherName,@F_ContactNo,@F_Email,@M_Email,@Cor_Address,@cStatus,@FollowDate,
					@CommunicationType,@CommunicatedBy,@Comments,@ScheduleNC,@Purpose,@AssignTo,@SNCDate,@SNCTime,@EnteredBy,GETDATE())

					set @result = SCOPE_IDENTITY();
					 set @msgOut = 'Record updated successfully';
		  END
		 if(@optMode='gridRegFollowUp')
		  BEGIN
		            select CommunicationType,Comments,FollowDate, CommunicatedBy,ScheduleNC,Purpose,a.UserName AssignTo, CONCAT(Date ,' ',Time  ) DateAndTime  from RegistrationFollowUp ef
					left join AspNetUsers a on a.ID=ef.AssignTo where RegID=@Id
		  END
		  if(@optMode='RegFollowUP')
		  begin
				select e.RegistrationID ID,efu.RegistrationNumber RegistrationNo,Concat(FirstName,' ',MiddleName,' ',LastName) StudentName,stu.DOB SDOB,stu.Stu_Mobile,SessionName,StreamName,ClassName,efu.FollowDate,a.UserName AssignTo,Purpose,CONCAT(efu.Date ,' ',efu.Time  )  SNCDate from RegistrationFollowUp efu
				left join RegistrationDetails e on efu.RegID=e.RegistrationID 
				 LEFT JOIN StudentDetails stu ON e.RegistrationID = stu.RegID
				left join SessionMaster session on session.SessionID = e.Session
				left join Stream stream on stream.streamId=e.Stream
				left join Class class on class.classId=e.Class
				left join AspNetUsers a on a.ID=efu.AssignTo  where e.schoolid=@SchoolID and e.IsActive=1
		  end
		  IF(@optMode='RegFilter')
		  BEGIN
			  select ColumnID, DisplayName from (values
				(1,'Registration No.'),
				(2,'Student Name'),
				(3,'Class'),
				(4,'Session'),
				(5,'Father Name'),
				(6,'Father Contact'),
				(7,'Mother Name'),
				(8,'Mother Contact'),
				(9,'Status'),
				(10,'Registration Date')
			  ) v(ColumnID, DisplayName)


			   select ColumnID, ColumnName, DisplayName from (values
				(1,'RegistrationNo','Registration No.'),
				(2,'StudentName','Student Name'),
				(3,'Class','Class'),
				(4,'Session','Session'),
				(5,'FatherName','Father Name'),
				(6,'F_ContactNo','Father Contact'),
				(7,'MotherName','Mother Name'),
				(8,'M_ContactNo','Mother Contact'),
				(9,'Status','Status'),
				(10,'EnteredDate','Registration Date')
			  ) v(ColumnID, ColumnName, DisplayName)
		               set @query = 'select r.RegistrationID ID,isnull(r.EnqID,0) as EnqID,RegistrationNo RegistrationNo
            ,s.SessionName as Session,isnull(admCat.CategoryName ,'''') AdmissionCategory,ISNULL(c.ClassName, '''') AS Class, ISNULL(Stream.StreamName, '''') AS Stream,
			Section,RollNo,House,SelectedSubject, ISNULL(esm.Status, '''') AS Status,Remarks,
						
			

			 -- Student Info
            isnull(stu.FirstName,'''') FirstName, isnull(stu.MiddleName, '''') MiddleName,isnull(stu.LastName,'''')  AS LastName, stu.DOB AS DOB,  ISNULL(stu.Stu_Mobile, '''') AS Stu_Mobile,  ISNULL(stu.Gender, '''') AS Gender, isnull(Stu_Email,'''') Stu_Email,
			 ISNULL(rm.ReligionName,'''') AS Religion, ISNULL(stu.AadharNo,'''') AS AadharNo,ISNULL(stu.PanNo,'''') AS PanNo,ISNULL(category.CategoryName,'''') AS Category,ISNULL(subcategory.SubCategoryname,'''') AS SubCategory,
			 ISNULL(stu.TransportFacility, 0) AS TransportFacility, ISNULL(stu.RTE_Student, 0) AS RTE_Student,ISNULL(stu.RTE_Student_Base,'''') AS RTE_Student_Base,ISNULL(stu.RTE_CertificateNo,'''') AS RTE_CertificateNo,isnull(stu.ApaarId,'''') AS ApaarId,isnull(stu.UID,'''') AS UID,
			 -- Father Info
			 isnull(fTitleMaster.TitleName,'''') FatherTitle,isnull(FatherName,'''') FatherName,  ISNULL(fqualification.QualificationName,'''') AS FQualification,ISNULL(foccupation.OccupationName,'''') AS FOccupation, ISNULL(p.F_ContactNo,'''') AS F_ContactNo, ISNULL(p.F_Email,'''') AS F_Email,
			 -- Mother Info
			 isnull(mTitleMaster.TitleName,'''') MotherTitle,isnull(MotherName,'''') MotherName,  ISNULL(mqualification.QualificationName,'''') AS MQualification,ISNULL(moccupation.OccupationName,'''') AS MOccupation, ISNULL(p.M_ContactNo,'''') AS M_ContactNo, ISNULL(p.M_Email,'''') AS M_Email,
			 -- Guardian Title Info
			 isnull(gTitleMaster.TitleName,'''') GuardianTitle,isnull(GName,'''') GName,  ISNULL(gqualification.QualificationName,'''') AS G_Qualification,ISNULL(goccupation.OccupationName,'''') AS G_Occupation, ISNULL(p.Gur_Mobile,'''') AS Gur_Mobile, ISNULL(p.Gur_Email,'''') AS Gur_Email,

			 -- Correspondence Address
			 ISNULL(addr.Cor_Address,'''') AS Cor_Address, ISNULL(pcoun.CountryName,'''') AS per_Country, ISNULL(State.StateName,'''') AS Cor_State,  ISNULL(City.CityName,'''') AS Cor_City, ISNULL(addr.Cor_Post,'''') AS Cor_Post, ISNULL(addr.Cor_Thana,'''') AS Cor_Thana, ISNULL(addr.Cor_Tahsil,'''') AS Cor_Tahsil,ISNULL(addr.Cor_Pincode,'''') AS Cor_Pincode,
			 			 ISNULL(addr.per_Address,'''') AS per_Address, ISNULL(coun.CountryName,'''') AS Cor_Country, ISNULL(pstate.StateName,'''') AS per_State,  ISNULL(pcity.CityName,'''') AS per_City, ISNULL(addr.per_Post,'''') AS per_Post, ISNULL(addr.per_Thana,'''') AS per_Thana, ISNULL(addr.per_Tahsil,'''') AS per_Tahsil,ISNULL(addr.per_PinCode,'''') AS per_PinCode
				FROM RegistrationDetails r
				LEFT JOIN StudentDetails stu ON stu.RegID = r.RegistrationID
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
			   where r.IsActive=1 and r.SchoolID=' + cast(@SchoolID as varchar(4)) + 'and r.session =' + cast(@Session as varchar(4))
				
					if(@class is not null and @class!='' and @class!= -1)
				BEGIN
				         set @query = @query + ' and r.class=' + cast(@class as varchar(4))  + ''
				END
				if(@stream is not null and @stream!='' and @stream != -1)
				BEGIN
				         set @query = @query + ' and r.stream =' + cast(@stream as varchar(4))  + ''
				END
				if(@AdmCategory is not null and @AdmCategory!='' and @AdmCategory != -1)
				BEGIN
				         set @query = @query + ' and r.AdmissionCategory =' + cast(@AdmCategory as varchar(4))  + ''
				END
				--if(@Type is not null and @Type!='')
				--BEGIN
				--         set @query = @query + ' and r.Type =''' + @Type  + ''''
				--END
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

					SET @query = @query + ' ORDER BY r.RegistrationID desc';
				print(@query)
				exec(@query)

		  END
          if(@optMode='RegFollowUpFilter')
		  BEGIN
		             set @query = 'select e.RegistrationID ID,efu.RegistrationNumber RegistrationNo,Concat(FirstName,'' '',MiddleName,'' '',LastName) StudentName,stu.DOB SDOB,stu.Stu_Mobile,SessionName,StreamName,ClassName,efu.FollowDate FollowDatee,a.UserName AssignTo,Purpose,CONCAT(efu.Date ,'' '',efu.Time  )  SNCDatee from RegistrationFollowUp efu
					left join RegistrationDetails e on efu.RegID=e.RegistrationID 
				 LEFT JOIN StudentDetails stu ON e.RegistrationID = stu.RegID
				LEFT JOIN ParentDetails p ON stu.ParentID = p.ParentID
				LEFT JOIN AddressDetails addr ON stu.AddressID = addr.AddressID
				left join SessionMaster session on session.SessionID = e.Session
				left join Stream stream on stream.streamId=e.Stream
				left join Class class on class.classId=e.Class
				left join AspNetUsers a on a.ID=efu.AssignTo where schoolid= ' + cast(@SchoolID as varchar(4))
				
				if(@class is not null and @class!='' AND @class!= -1)
				BEGIN
				         set @query = @query + 'and e.class=' + cast(@class as varchar(4))  + ''
				END
				if(@stream is not null and @stream!=''  and @stream!= -1)
				BEGIN
				         set @query = @query + 'and e.stream =' + cast(@stream as varchar(4))  + ''
				END
				if(@startDate !='01/01/1990' and @endDate !='01/01/1990')
				BEGIN
                              SET @query = @query + ' AND efu.Date BETWEEN ''' + CONVERT(VARCHAR, @startDate, 23) + ''' AND ''' + CONVERT(VARCHAR, @endDate, 23) + '''';
				END
				IF(@startDate!='01/01/1990' and @endDate='01/01/1990')
				BEGIN
				    SET @query = @query + ' AND efu.FollowDate = ''' + CONVERT(VARCHAR, @startDate, 23) + '''';
				
				 
				END
				 IF (@endDate!='01/01/1990' and @startDate='01/01/1990')
				    BEGIN
				        SET @query = @query + ' AND efu.FollowDate = ''' + CONVERT(VARCHAR, @endDate, 23) + '''';
				    END
				print(@query)
				exec(@query)
				
		
		  END
		  IF(@optMode='getRegFees')
		  BEGIN
		            
		         select @Class=Class,@Session=Session,@SchoolID=SchoolID,@AdmCategory=AdmissionCategory from RegistrationDetails where RegistrationID=@Id
		       select @RegistrationFees=ac.RegistrationFees from seatAllocation s
			   join AcadmeiCategoryWiseFees ac on s.id=ac.SeatAllocationID where ac.AdmissionCategory=@AdmCategory and classID=@Class and sessionId=@Session and s.schoolID=@SchoolID
			     select @Paid=isnull(Sum(AmntReceived),0) from RegistrationFees where Reg_Id=@Id and isnull(IsDelete,0)!=1
				 			     select @Unpaid=@RegistrationFees-isnull(@Paid,0)

		       
				   select r.RegistrationID ID,r.RegistrationNo RegistrationNumber,F_ContactNo,Concat(FirstName,' ',MiddleName,' ',LastName) StudentName,ClassName,FatherName,
				   @RegistrationFees RegistrationFees,isnull(@Paid,0) paid,isnull(@Unpaid,0) unpaid  from 
				   RegistrationDetails r
				   	 LEFT JOIN StudentDetails stu ON r.RegistrationID = stu.RegID
				LEFT JOIN ParentDetails p ON stu.ParentID = p.ParentID
								left join Class class on class.classId=r.Class where RegistrationID=@Id and IsActive=1

		  END
		  IF(@optMode='insertRegFees')
		  BEGIN
		           select @SchoolID=schoolid,@Session=Session from RegistrationDetails where RegistrationID=@Reg_Id
		         select @ReceiptNo=  'Reg/Rec/' + right('00'+ cast(@SchoolID as nvarchar(10)),3) +'/'+cast(right(@Session,2) as nvarchar(10))+'/'+	 
					  right('00000'+cast(isnull(max(right(ReceiptNo,6)),0)+1 as nvarchar(20)),6) from RegistrationFees where Reg_Id=@Reg_Id

		        select  @RegistrationFees = Sum(isnull(AmntReceived,0)) from RegistrationFees where Reg_Id=@Reg_Id and isnull(IsDelete,0)!=1
				set @RegistrationFees=isnull(@RegistrationFees,0)+@AmountRecived;
				if(@RegistrationFees <= @MinAmount)
				BEGIN
				          insert into RegistrationFees(ReceiptNo,Reg_Id,F_ContactNo,StudentName,Class,FatherName,MinAmnt,AmntReceived,PaymentMode,Remark,TrnaxID,OtherDetails,EnteredBy,EntryDate,Status)
							Values(@ReceiptNo,@Reg_Id,@F_ContactNo,@StudentName,@Class,@FatherName,@MinAmount,@AmountRecived,@PaymentMode,@Remarks,@TranxID,@OtherDetails,@EnteredBy,GETDATE(),'Fees Paid')
							set @msgOut = 'Record Inserted successfully';
							set @Result = SCOPE_IDENTITY()
				END
		        ELSE
				BEGIN
				         set @msgOut = 'Registration fees amount is greater';
							set @Result = -1
				END
		END
		if(@optMode='loadregdata')
		BEGIN
		        select rf.ID,ReceiptNo,Reg_Id,EntryDate date,AmntReceived AmountRecived,p.PaymentType PaymentType,TrnaxID TranxID,isnull(OtherDetails,'') OtherDetails,isnull(Status,'') Status from RegistrationFees rf
				left join PaymentMode p on rf.PaymentMode=p.ID where Reg_Id=@Id order by rf.ID desc
		END
		IF(@optMode='getRegAdvFees')
		  BEGIN
		       select r.RegistrationID ID,r.RegistrationNo RegistrationNumber,F_ContactNo,Concat(FirstName,' ',MiddleName,' ',LastName) StudentName,
								  ClassName,FatherName from RegistrationDetails r
								  	 LEFT JOIN StudentDetails stu ON r.RegistrationID = stu.RegID
				LEFT JOIN ParentDetails p ON stu.ParentID = p.ParentID
								left join Class class on class.classId=r.Class where RegistrationID=@Id and IsActive=1

		  END
		  		  IF(@optMode='insertRegAdvncdFees')
		  BEGIN
		           select @SchoolID=schoolid,@Session=Session from RegistrationDetails where RegistrationID=@Reg_Id
		         select @ReceiptNo=  'Reg/AdvRec/' + right('00'+ cast(@SchoolID as nvarchar(10)),3) +'/'+cast(right(@Session,2) as nvarchar(10))+'/'+	 
					  right('00000'+cast(isnull(max(right(ReceiptNo,6)),0)+1 as nvarchar(20)),6) from RegistrationFees where Reg_Id=@Reg_Id

				
				          insert into RegistrationAdvancedFees(ReceiptNo,Reg_Id,F_ContactNo,StudentName,Class,FatherName,AmntReceived,PaymentMode,Remark,TrnaxID,EnteredBy,EntryDate,Status,FeesHeadWise)
							Values(@ReceiptNo,@Reg_Id,@F_ContactNo,@StudentName,@Class,@FatherName,@AdvAmountRecived,@PaymentMode,@Remarks,@TranxID,@EnteredBy,GETDATE(),'Fees Paid',@FeesHeadWise)
							set @Result = SCOPE_IDENTITY()

							insert into RegHeadAdvancedFees (RegAdvFee_ID,Reg_Id,HeadID,HeadAmnt,EnteredBy,EntryDate)
							select @Result,@Reg_Id,HeadID,HeadAmount,@EnteredBy,GETDATE()   from @HeadWiseFeesAmount
							
							
							set @msgOut = 'Record Inserted successfully';
		END

		if(@optMode='getRegAdvReceiptDownload')
		BEGIN

		             SELECT  schoolLogo,SchoolName,SchoolAddress1,SchoolAddress2,scity.CityName as SCityName,sState.StateName SStateName,scoun.CountryName SCountry,
					 ContactNo SContactNo,Email SEmail,r.RegistrationID ID,r.RegistrationNo RegistrationNumber,p.F_ContactNo,p.FatherName ,
					 Concat(FirstName,' ',MiddleName,' ',LastName) StudentName, ClassName,raf.ReceiptNo,
					 raf.FeesHeadWise,raf.AmntReceived,pm.PaymentType,raf.Remark FROM  RegistrationDetails r
					inner  join RegistrationAdvancedFees raf on raf.Reg_Id = r.RegistrationID
					LEFT JOIN StudentDetails stu ON r.RegistrationID = stu.RegID
					LEFT JOIN ParentDetails p ON stu.ParentID = p.ParentID
					left join PaymentMode pm on raf.PaymentMode=pm.ID
					left join SchoolMasterData smd on smd.schoolid=r.schoolid		
					  left join City scity on scity.CityID=smd.CityId
				   left join State sState on sState.StateID = smd.StateId
				   left join Country scoun on scoun.CountryId = smd.CountryId
				   left join SessionMaster session on session.SessionID = r.Session
				   left join Stream stream on stream.streamId=r.Stream
				   left join Class class on class.classId=r.Class
				 where raf.ID=@ID and r.IsActive=1;


				select T2.HeadName,HeadAmnt from RegHeadAdvancedFees T1 left join  Tbl_FeeHeadDetails T2 on T1.headID=T2.HeadId where T1.RegAdvFee_ID=@ID
		END

		IF(@optMode='loadregAdvdata')
		  BEGIN

		           select rf.ID,ReceiptNo,Reg_Id,EntryDate date,AmntReceived AmountRecived,p.PaymentType PaymentType,TrnaxID TranxID,isnull(Status,'') Status,
						HeadAmnt,isnull(FeesHeadWise,0) FeesHeadWise from
					RegistrationAdvancedFees rf left join PaymentMode p on rf.PaymentMode=p.ID
				
					OUTER APPLY ( SELECT STRING_AGG(   fh.HeadName + ' (' + CAST(rh.HeadAmnt AS VARCHAR(20)) + ')',  ', '   ) AS HeadAmnt
					FROM RegHeadAdvancedFees rh LEFT JOIN Tbl_FeeHeadDetails fh    ON fh.HeadId = rh.HeadID  WHERE rh.Reg_Id = @Id and rh.RegAdvFee_ID=rf.ID) catAgg
					where Reg_Id=@Id and isnull(IsDelete,0) = 0  

		  END
		  IF(@optMode='CancelRegReceipt')
		  BEGIN 
		            update RegistrationFees set IsDelete=1,Status='Cancel',UpdatedBy=@EnteredBy,UpdatedDate=GETDATE() where ID=@Id
					set @result=1;
					set @msgOut='Registration receipt cancel'
		  END
		   IF(@optMode='CancelRegAdvancedReceipt')
		  BEGIN 
		            update RegistrationAdvancedFees set IsDelete=1,Status='Cancel',UpdatedBy=@EnteredBy,UpdatedDate=GETDATE() where ID=@Id
					set @result=1;
					set @msgOut='Registration receipt cancel'
		  END
		  IF(@optMode='loadRegConfirmData')
		  BEGIN
		              select @Session=Session,@SchoolID=SchoolID,@Class=Class,@AdmCategory=AdmissionCategory from RegistrationDetails where RegistrationID=@Id
		               select Top 1 @AdmissionNo=AdmissionNumber from AdmissionDetails where SchoolID=@SchoolID and Session=@Session order by AdmissionID desc

			  


       --              select @GenAdmissionNo=  'ADM/' + right('00'+ cast(@SchoolID as nvarchar(10)),3) +'/'+cast(right(@Session,2) as nvarchar(10))+'/'+	 
					  --right('00000'+cast(isnull(max(right(AdmissionNo,6)),0)+1 as nvarchar(20)),6) from AdmissionDetailsMaster where schoolid=@SchoolID and Session=@Session
					  					       SET @GenAdmissionNo = dbo.GetNextAdmissionNo(@SchoolID, @Session);

		  select @RegistrationFees=ac.RegistrationFees from seatAllocation s
			   join AcadmeiCategoryWiseFees ac on s.id=ac.SeatAllocationID where ac.AdmissionCategory=@AdmCategory and classID=@Class and sessionId=@Session and s.schoolID=@SchoolID
			 
		
		
		select @Paid=isnull(Sum(AmntReceived),0) from RegistrationFees where Reg_Id=@Id and isnull(IsDelete,0)!=1

		        	  select RegistrationID ID,  isnull(@AdmissionNo,'') AdmissionNo,ISNULL(@GenAdmissionNo,'') GenAdmissionNo,RegistrationNo  RegistrationNumber,StreamName,
					 Concat(FirstName,' ',MiddleName,' ',LastName) StudentName,ClassName,Category.CategoryName  CategoryName, case when @RegistrationFees=@Paid then 1 else 0 end as RegFeesPaid 
					 from  RegistrationDetails r
								  	 LEFT JOIN StudentDetails stu ON r.RegistrationID = stu.RegID
				LEFT JOIN ParentDetails p ON stu.ParentID = p.ParentID
					left join Stream stream on stream.streamId=r.Stream
					 left join Class class on class.classId=r.Class
					  left join AdmissionCategory Category on Category.CategoryID=r.AdmissionCategory where RegistrationID=@Id and IsActive=1
		  END
		  if(@optMode='getRegDocumentUpload')
		  BEGIN
		        select @StudentID=StudentID from studentdetails where RegID = @ID
		         select @AdmCategory=AdmissionCategory  from RegistrationDetails where RegistrationID=@ID
				 select @AdmissionID=AdmissionID from admissionDetails where RegistrationID=@ID
				 select @StudentID as studentID,@ID as RegistrationID,isnull(@AdmissionID,0) as AdmissionID,DT.DocumentTypeName as DocumentName,DT.DocumentTypeID as DocumentID,isnull(dc.RequirementType,0) IsRequired from DocumentConfigDocumentMap dcm
				 join DocumentConfig  dc on dcm.DocumentConfigID=dc.DocumentConfigID
				 JOIN DocumentType DT   ON DCM.DocumentTypeID = DT.DocumentTypeID where (@AdmCategory is null or dc.AdmissionCategory=@AdmCategory)
		  END
		  if(@optMode='geAdmDocumentUpload')
		  BEGIN
		        select @StudentID=StudentID,@AdmCategory=AdmissionCategory from admissionDetails where AdmissionID = @ID
				 select @StudentID as studentID,isnull(@AdmissionID,0) as AdmissionID,DT.DocumentTypeName as DocumentName,DT.DocumentTypeID as DocumentID,
				 isnull(dc.RequirementType,0) IsRequired ,
				 CASE  WHEN EXISTS ( SELECT 1 FROM StudentDocuments SD   WHERE SD.StudentID = @StudentID AND SD.DocumentID = DT.DocumentTypeID AND SD.AdmissionID = @AdmissionID ) THEN 1 ELSE 0 END AS IsUploaded
				 from DocumentConfigDocumentMap dcm
				 join DocumentConfig  dc on dcm.DocumentConfigID=dc.DocumentConfigID
				 JOIN DocumentType DT   ON DCM.DocumentTypeID = DT.DocumentTypeID where (@AdmCategory is null or dc.AdmissionCategory=@AdmCategory)
		  END
		  if(@optMode='SaveDocumentUploadAdm')
		  BEGIN
		        if not exists(select 1 from StudentDocuments where StudentID=@StudentID and DocumentID=@DocumentID)
				BEGIN
				                 insert into StudentDocuments(StudentID,admissionID,DocumentID,FilePath,FileName,folderPath,FolderFilePath,EnteredBy)
				                   values(@StudentID,@AdmissionID,@DocumentID,@FilePath,@FileName,@folderPath,@FolderFilePath,@EnteredBy)
								   set @result=1;
					           set @msgOut='Documents uploaded successfully'
				END
				ELSE
				BEGIN
				         update StudentDocuments set FilePath=@FilePath,AdmissionID=@AdmissionID,FileName=@FileName,UpdatedBy=@EnteredBy,UpdatedDate=GetDate(),folderPath=@folderPath,FolderFilePath=@FolderFilePath where StudentID=@StudentID and DocumentID=@DocumentID
				                set @result=1;
					           set @msgOut='Documents uploaded successfully'
				END
		
		  END

		  if(@optMode='SaveDocumentUpload')
		  BEGIN
		        if not exists(select 1 from StudentDocuments where StudentID=@StudentID and DocumentID=@DocumentID)
				BEGIN
				                 insert into StudentDocuments(StudentID,RegistrationID,DocumentID,FilePath,FileName,folderPath,FolderFilePath,EnteredBy)
				                   values(@StudentID,@Reg_Id,@DocumentID,@FilePath,@FileName,@folderPath,@FolderFilePath,@EnteredBy)
								   set @result=1;
					           set @msgOut='Documents uploaded successfully'
				END
				ELSE
				BEGIN
				         update StudentDocuments set FilePath=@FilePath,FileName=@FileName,UpdatedBy=@EnteredBy,UpdatedDate=GetDate(),folderPath=@folderPath,FolderFilePath=@FolderFilePath where StudentID=@StudentID and DocumentID=@DocumentID
				                set @result=1;
					           set @msgOut='Documents uploaded successfully'
				END
		
		  END
		  	  if(@optMode='RegDocumentDownload')
		  BEGIN
				 select DT.DocumentTypeName as DocumentName,'/' + REPLACE(FolderFilePath, '\', '/') AS FolderFilePath from StudentDocuments dcm
				 JOIN DocumentType DT   ON DCM.documentID = DT.DocumentTypeID where RegistrationID=@ID
		  END
		    	  if(@optMode='AdmDocumentDownload')
		  BEGIN
				 select DT.DocumentTypeName as DocumentName,'/' + REPLACE(FolderFilePath, '\', '/') AS FolderFilePath from StudentDocuments dcm
				 JOIN DocumentType DT   ON DCM.documentID = DT.DocumentTypeID where AdmissionID=@ID
		  END
		  if(@optMode='getFollowupAdm')
		  BEGIN
		            select ad.RegistrationID as RegID,ad.schoolID,ad.AdmissionNumber,AdmissionID AdmID,
					admCat.CategoryName AdmissionCategory,concat(stu.FirstName,' ' ,MiddleName,' ',LastName) StudentName,DOB,
					concat(FatherTitle,' ' ,FatherName) FName,F_ContactNo FNumber,F_Email,M_Email
					from admissionDetails ad
					LEFT JOIN StudentDetails stu ON stu.studentID = ad.StudentID
				LEFT JOIN ParentDetails p ON p.ParentID = stu.ParentID
				LEFT JOIN AddressDetails addr ON addr.AddressID = stu.AddressID
					left join AdmissionCategory admCat on admCat.CategoryID=ad.AdmissionCategory
					where AdmissionID=@Id
		  END
END

GO

PRINT '=== Done ===';
GO
