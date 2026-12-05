-- =========================================================
-- Enquiry : Previous School (per student entry)
-- =========================================================
-- Enquiry form par har student ka apna "Previous School
-- Details" block hai. Single parent ke multiple students
-- (multi-child enquiry) ki har entry ALAG rehti hai - ek
-- student ka school doosre student par reflect nahi hota.
--
-- Kya change hota hai:
--   1) Enquiry_Crud ke Insert / Update modes ko do naye
--      params: @PrevSchoolName, @PrevClass
--   2) Insert : StudentDetails insert hone ke baad us
--      student ki Previous School row LastSchoolData me
--      alag entry ban ke save hoti hai (key = studentID).
--   3) Update : usi student ki LastSchoolData row update
--      hoti hai (doosre students par koi asar nahi).
--   4) LoadEnqData : PrevSchoolName / PrevClass return
--      karta hai, taaki Edit par wapas load ho.
--
-- Safe to re-run (koi column add nahi, sirf ALTER PROCEDURE).
-- LastSchoolData wahi table hai jo Registration / Admission
-- SPs (Registration_Crud, Admission_Crud) use karte hain.
-- =========================================================
ALTER   PROCEDURE [dbo].[Enquiry_Crud](
@Id int=null,
@EnqNo  nvarchar(200)  = NULL,
@SchoolID int = NULL,
@Stu_FName nvarchar(200) = NULL,
@Stu_MName nvarchar(200) = NULL,
@stu_LName nvarchar(200) = NULL,
@Stu_DOB nvarchar(200) = NULL,
@Stu_MobileNo nvarchar(200) = NULL,
@Stu_AltMobile nvarchar(200) = NULL,
@PrevSchoolName nvarchar(255) = NULL,
@PrevClass nvarchar(100) = NULL,
@Gender nvarchar(50) = NULL,
@Stu_AdharNo nvarchar(200) = NULL,
@Session nvarchar(100) = NULL,
@Stream nvarchar(100) = NULL,
@Class nvarchar(100) = NULL,

 -- Father / Mother / Guardian
    @FatherTitle NVARCHAR(20) = NULL,
    @FatherName NVARCHAR(200) = NULL,
    @F_Qualification NVARCHAR(200) = NULL,
    @F_Occupation NVARCHAR(200) = NULL,
    @F_ContactNo NVARCHAR(40) = NULL,
    @F_Email NVARCHAR(200) = NULL,
    @MotherTitle NVARCHAR(20) = NULL,
    @MotherName NVARCHAR(200) = NULL,
    @M_Qualification NVARCHAR(200) = NULL,
    @M_Occupation NVARCHAR(200) = NULL,
    @M_ContactNo NVARCHAR(40) = NULL,
    @M_Email NVARCHAR(200) = NULL,

@F_FName nvarchar(200) = NULL,
@F_MName nvarchar(200) = NULL,
@F_LName nvarchar(200) = NULL,
@M_FName nvarchar(200) = NULL,
@M_MName nvarchar(200) = NULL,
@M_LName nvarchar(200) = NULL,
@Cor_Address nvarchar(200) = NULL,
@Cor_Country nvarchar(200) = NULL,
@Cor_State nvarchar(200) = NULL,
@Cor_City nvarchar(200) = NULL,
@Cor_Post nvarchar(200) = NULL,
@Cor_Thana nvarchar(200) = NULL,
@Cor_Tahsil nvarchar(200) = NULL,
@Cor_Pincode nvarchar(200) = NULL,
@Source nvarchar(200) = NULL,
@SubSource nvarchar(200) = NULL,
@Transport bit = NULL,
@EnteredBy nvarchar(200) = NULL,
@optMode   nvarchar(200) = NULL,
@msgOut nvarchar(200) = NULL out,
@result int  = NULL out,
@userid nvarchar(max)=null,

@EnqID int = NULL,
@EnquiryType nvarchar(200) = NULL,
@StudentName nvarchar(300) = NULL,
@cStatus nvarchar(200) = NULL,
@FollowDate Date = NULL,
@CommunicationType nvarchar(200) = NULL,
@CommunicatedBy nvarchar(200) = NULL,
@Comments nvarchar(max ) = NULL,
@ScheduleNC bit = NULL,
@Purpose nvarchar(200) = NULL,
@AssignTo nvarchar(200) = NULL,
@SNCDate Date = Null,
@SNCTime Time = NULL,
@Remarks nvarchar(300) = NULL,
@Status int=NULL,
@startdate Date=null,
@endDate Date=null,
@Type nvarchar(200)=null,
@query nvarchar(max)='',
@EnquiryDataTable EnquiryMasterDT readonly,
@selectedColumns nvarchar(max)=null,
@Stu_Email nvarchar(100)=null,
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
@StudentID int = null

)
AS 
BEGIN
if(@optMode='Insert')
BEGIN
   BEGIN TRY
      BEGIN TRANSACTION;
    SET @EnqNo = dbo.GetNextEnquirynNo(@SchoolID, @Session);

      -- Insert Parent
    INSERT INTO ParentDetails (FatherTitle, FatherName, F_Qualification, F_Occupation, F_ContactNo, F_Email,
                               MotherTitle, MotherName, M_Qualification, M_Occupation, M_ContactNo, M_Email)
    VALUES (@FatherTitle, @FatherName, @F_Qualification, @F_Occupation, @F_ContactNo, @F_Email,
            @MotherTitle, @MotherName, @M_Qualification, @M_Occupation, @M_ContactNo, @M_Email);

    set @ParentID  = SCOPE_IDENTITY();

     -- Insert Address
     INSERT INTO AddressDetails (cor_Address, cor_Post, cor_PinCode, cor_City, cor_State, cor_Country, cor_Thana, cor_Tahsil)
     VALUES (@Cor_Address, @Cor_Post, @Cor_PinCode, @Cor_City, @Cor_State, @Cor_Country, @Cor_Thana, @Cor_Tahsil);

     set @AddressID = SCOPE_IDENTITY();

     
     -- Insert Enquiry
     INSERT INTO EnquiryDetails (EnquiryNo, SchoolID,  Session, Class, Stream,
                                 Status, Remarks, EnteredBy, EnteredDate, Type, Source, SubSource)
     VALUES (@EnqNo, @SchoolID,  @Session, @Class, @Stream,
             1, @Source, @EnteredBy, GETDATE(), 'ONLINE', @Source, @SubSource);

     SET @result = SCOPE_IDENTITY();

      -- Insert Student
     INSERT INTO StudentDetails (FirstName, MiddleName, LastName, DOB, Gender, Stu_Mobile, Stu_AltMobile, Stu_Email,
                                 AadharNo, Category, SubCategory, TransportFacility,
                                 ParentID, AddressID,EnqID)
     VALUES (@Stu_FName, @Stu_MName, @Stu_LName, @Stu_DOB, @Gender, @Stu_MobileNo, @Stu_AltMobile, @Stu_Email,
             @Stu_AdharNo, NULL, NULL, @Transport,
             @ParentID, @AddressID,@result);
set @StudentID  = SCOPE_IDENTITY();

                 -- Previous School entry of THIS student (separate row per child)
                 IF (ISNULL(@PrevSchoolName, '') <> '' OR ISNULL(@PrevClass, '') <> '')
                 BEGIN
                     INSERT INTO LastSchoolData (studentID, LSchoolName, LastClassName, EnteredBy, EnteredDate)
                     VALUES (@StudentID, NULLIF(@PrevSchoolName, ''), NULLIF(@PrevClass, ''), @EnteredBy, GETDATE());
                 END

                 -- FIX #5: Auto-create Next Communication FollowUp entry if FollowDate given
                 IF @FollowDate IS NOT NULL
                 BEGIN
                     INSERT INTO EnquiryFollowUp
                         (EnqID, EnqNo, EnqType, StudentName, DOB, FName, FNumber, FEmail, MEmail, Address, cStatus,
                          FollowDate, CommunicationType, CommunicatedBy, Comments, ScheduleNC, Purpose, AssignTo,
                          Date, Time, EnteredBy, EnteredDate)
                     VALUES
                         (@result, @EnqNo, 'ONLINE',
                          CONCAT(@Stu_FName, ' ', @Stu_MName, ' ', @stu_LName), @Stu_DOB,
                          @FatherName, @F_ContactNo, @F_Email, @M_Email, @Cor_Address, NULL,
                          @FollowDate, NULL, @EnteredBy, 'Initial enquiry - next communication scheduled', 1, NULL, NULL,
                          @FollowDate, NULL, @EnteredBy, GETDATE());
                 END

         set @msgOut = 'Record insert successfully';

          -- Commit if all succeeded
     COMMIT TRANSACTION;

        SET @msgOut = 'Record inserted successfully';
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SET @msgOut = 'Error: ' + ERROR_MESSAGE();
        SET @result = 0;
    END CATCH
    END
if(@optMode = 'Update')
BEGIN

    SELECT 
        @StudentID = StudentID
    FROM StudentDetails 
    WHERE EnqID = @Id;

    SELECT 
        @ParentID = ParentID,
        @AddressID = AddressID
    FROM StudentDetails 
    WHERE StudentID = @StudentID;

    UPDATE ParentDetails
    SET FatherTitle = @FatherTitle,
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
        M_Email = @M_Email
    WHERE ParentID = @ParentID;

    UPDATE AddressDetails
    SET cor_Address = @Cor_Address,
        cor_Post = @Cor_Post,
        cor_PinCode = @Cor_PinCode,
        cor_City = @Cor_City,
        cor_State = @Cor_State,
        cor_Country = @Cor_Country,
        cor_Thana = @Cor_Thana,
        cor_Tahsil = @Cor_Tahsil
    WHERE AddressID = @AddressID;

    UPDATE StudentDetails
    SET FirstName = @Stu_FName,
        MiddleName = @Stu_MName,
        LastName = @Stu_LName,
        DOB = @Stu_DOB,
        Gender = @Gender,
        Stu_Mobile = @Stu_MobileNo,
        Stu_AltMobile = @Stu_AltMobile,
        Stu_Email = @Stu_Email,
        AadharNo = @Stu_AdharNo,
        TransportFacility = @Transport
    WHERE StudentID = @StudentID;

    -- Previous School : sirf IS student ki entry update / insert hoti hai,
    -- baaki students ki entries untouched rehte hain.
    IF (ISNULL(@PrevSchoolName, '') <> '' OR ISNULL(@PrevClass, '') <> '')
    BEGIN
        IF EXISTS (SELECT 1 FROM LastSchoolData WHERE studentID = @StudentID)
            UPDATE TOP (1) LastSchoolData
            SET LSchoolName = NULLIF(@PrevSchoolName, ''),
                LastClassName = NULLIF(@PrevClass, ''),
                UpdatedBy = @EnteredBy,
                UpdatedDate = GETDATE()
            WHERE studentID = @StudentID;
        ELSE
            INSERT INTO LastSchoolData (studentID, LSchoolName, LastClassName, EnteredBy, EnteredDate)
            VALUES (@StudentID, NULLIF(@PrevSchoolName, ''), NULLIF(@PrevClass, ''), @EnteredBy, GETDATE());
    END

    UPDATE EnquiryDetails
    SET Class = @Class,
        Stream = @Stream,
        Session = @Session,
        Remarks = @Source,
        UpdatedBy = @EnteredBy,
        UpdatedDate = GETDATE()
    WHERE EnquiryID = @Id;

    -- FollowUp entry insert karo agar FollowDate diya gaya hai
    IF @FollowDate IS NOT NULL
    BEGIN
        DECLARE @UpdStuFName NVARCHAR(200), @UpdStuMName NVARCHAR(200), @UpdStuLName NVARCHAR(200), @UpdStuDOB DATE;
        DECLARE @UpdFatherName NVARCHAR(200), @UpdFContactNo NVARCHAR(40), @UpdFEmail NVARCHAR(200), @UpdMEmail NVARCHAR(200);
        DECLARE @UpdCorAddress NVARCHAR(200), @UpdEnqNo NVARCHAR(200);

        SELECT @UpdStuFName = FirstName, @UpdStuMName = MiddleName, @UpdStuLName = LastName, @UpdStuDOB = DOB
        FROM StudentDetails WHERE StudentID = @StudentID;

        SELECT @UpdFatherName = FatherName, @UpdFContactNo = F_ContactNo, @UpdFEmail = F_Email, @UpdMEmail = M_Email
        FROM ParentDetails WHERE ParentID = @ParentID;

        SELECT @UpdCorAddress = Cor_Address FROM AddressDetails WHERE AddressID = @AddressID;

        SELECT @UpdEnqNo = EnquiryNo FROM EnquiryDetails WHERE EnquiryID = @Id;

        INSERT INTO EnquiryFollowUp
            (EnqID, EnqNo, EnqType, StudentName, DOB, FName, FNumber, FEmail, MEmail, Address, cStatus,
             FollowDate, CommunicationType, CommunicatedBy, Comments, ScheduleNC, Purpose, AssignTo,
             Date, Time, EnteredBy, EnteredDate)
        VALUES
            (@Id, @UpdEnqNo, 'ONLINE',
             CONCAT(@UpdStuFName, ' ', @UpdStuMName, ' ', @UpdStuLName), @UpdStuDOB,
             @UpdFatherName, @UpdFContactNo, @UpdFEmail, @UpdMEmail, @UpdCorAddress, NULL,
             @FollowDate, NULL, @EnteredBy, 'Updated - next communication scheduled', 1, NULL, NULL,
             @FollowDate, NULL, @EnteredBy, GETDATE());
    END

    SET @result = @Id;
    SET @msgOut = 'Enquiry and related details updated successfully';

END
    if(@optMode='loadgridEnquiry')
    BEGIN
          select  ColumnID,DisplayName from EnquiryColumns  T1
  left join EnquiryRoleColumnMap T2 on T1.ColumnID=t2.EnquiryColumnID
  left join AspNetUserRoles T3 on T2.RoleId=T3.RoleId
  left join AspNetUsers T4 on T3.UserId=T4.Id where  T4.Email=@userid and  ISNULL(T1.IsShow, 1) = 1 and ISNULL(T1.Type, 0)=1 
ORDER BY T1.DisplayOrder;


      select  ColumnID,ColumnName,DisplayName from EnquiryColumns  T1
  left join EnquiryRoleColumnMap T2 on T1.ColumnID=t2.EnquiryColumnID
  left join AspNetUserRoles T3 on T2.RoleId=T3.RoleId
  left join AspNetUsers T4 on T3.UserId=T4.Id where  T4.Email=@userid and ISNULL(T1.Type, 0)=1  AND ISNULL(T1.IsShow, 1) = 1
  AND (
        @selectedColumns IS NULL  -- if no selection, return all columns
        OR T1.ColumnID IN (SELECT value FROM STRING_SPLIT(@selectedColumns, ','))
      )
ORDER BY T1.DisplayOrder;

      select e.EnquiryID,e.EnquiryID  as ID,ISNULL(e.EnquiryNo, '') AS EnqNo,EnteredDate as DateOfEnquiry,s.SessionName as Session,
      ISNULL(Stream.StreamName, '') AS Stream,ISNULL(c.ClassName, '') AS Class,isnull(e.section,'') section, ISNULL(e.Source, '') AS Source,  ISNULL(e.SubSource, '') AS SubSource,
    ISNULL(esm.Status, '') AS Status,  ISNULL(e.Type, '') AS Type, ISNULL(e.Remarks, '') AS Remarks,

    -- Student Info
             CONCAT(stu.FirstName, '', stu.MiddleName, '', stu.LastName)  AS StudentName, stu.DOB AS DOB,  ISNULL(stu.Stu_Mobile, '') AS Stu_Mobile,  ISNULL(stu.Gender, '') AS Gender, 
    ISNULL(rm.ReligionName, '') AS Religion, ISNULL(stu.AadharNo, '') AS Stu_AdharNo,ISNULL(stu.PanNo, '') AS PanNo,ISNULL(category.CategoryName, '') AS Category,ISNULL(subcategory.SubCategoryname, '') AS SubCategory,
    ISNULL(stu.TransportFacility, 0) AS TransportFacility, ISNULL(stu.RTE_Student, 0) AS RTE_Student,ISNULL(stu.RTE_Student_Base, '') AS RTE_Student_Base,ISNULL(stu.RTE_CertificateNo, '') AS RTE_CertificateNo,isnull(stu.ApaarId, '') AS ApaarId,isnull(stu.UID, '') AS UID,
    -- Father Info
    isnull(fTitleMaster.TitleName,'') FatherTitle,isnull(FatherName,'') FatherName,  ISNULL(fqualification.QualificationName, '') AS FQualification,ISNULL(foccupation.OccupationName, '') AS FOccupation, ISNULL(p.F_ContactNo, '') AS F_ContactNo, ISNULL(p.F_Email, '') AS F_Email,
    -- Mother Info
    isnull(mTitleMaster.TitleName,'') MotherTitle,isnull(MotherName,'') MotherName,  ISNULL(mqualification.QualificationName, '') AS MQualification,ISNULL(moccupation.OccupationName, '') AS MOccupation, ISNULL(p.M_ContactNo, '') AS M_ContactNo, ISNULL(p.M_Email, '') AS M_Email,

    -- Correspondence Address
    ISNULL(addr.Cor_Address, '') AS Cor_Address, ISNULL(coun.CountryName, '') AS Cor_Country, ISNULL(State.StateName, '') AS Cor_State,  ISNULL(City.CityName, '') AS Cor_City, ISNULL(addr.Cor_Post, '') AS Cor_Post, ISNULL(addr.Cor_Thana, '') AS Cor_Thana, ISNULL(addr.Cor_Tahsil, '') AS Cor_Tahsil,ISNULL(addr.Cor_Pincode, '') AS Cor_Pincode
    FROM EnquiryDetails e
    LEFT JOIN StudentDetails stu ON stu.EnqID = e.EnquiryID
    LEFT JOIN ParentDetails p ON p.ParentID = stu.ParentID
    LEFT JOIN AddressDetails addr ON addr.AddressID = stu.AddressID
    left join SessionMaster s on s.SessionID=e.Session 
      left join Class c on c.classId=e.Class
      left join EnquiryStatusMaster esm on esm.id = e.status
      left join Stream on Stream.streamId=e.Stream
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
       left join City  on City.CityID=addr.Cor_City
       left join State  on State.StateID = addr.Cor_State
       left join Country coun on coun.CountryID =  addr.Cor_Country

    WHERE e.SchoolID = @SchoolID
      AND e.Status != 3 and e.IsActive=1 order by e.EnquiryID desc;

    END
    if(@optMode='LoadStatus')
    begin
             select ID,Status from EnquiryStatusMaster 
    end
    if(@optMode='LoadEnqData')
    begin
SELECT 
    e.EnquiryID AS ID,
      ISNULL(e.Session, -1) AS Session, ISNULL(e.Class, -1) AS Class, ISNULL(e.Stream, -1) AS Stream,isnull(e.Section,'') Section, isnull(e.Remarks,'') Remarks, isnull(e.Type,'') Type, isnull(e.Source,'') Source, isnull(e.SubSource,'') SubSource,

    ISNULL(stu.FirstName, '') AS Stu_FName,
    ISNULL(stu.MiddleName, '') AS Stu_MName,
    ISNULL(stu.LastName, '') AS Stu_LName,
    isnull(stu.DOB,'') DOB,
     ISNULL(stu.Gender, -1) AS Gender,
    isnull(stu.Stu_Mobile,'') Stu_Mobile,
 isnull(stu.Stu_AltMobile,'') Stu_AltMobile,
 isnull(stu.Stu_Email,'') Stu_Email,
 isnull(Religion,-1) Religion,
    isnull(stu.AadharNo,'') as AadharNo,
  isnull(stu.PanNo,'') as PanNo,
 isnull(stu.Category,-1) as Category,
  isnull(stu.SubCategory,-1) as SubCategory,
 isnull(stu.TransportFacility,0) as Transport,
 isnull(stu.RTE_Student,0) as RTE_Student,
 isnull(stu.RTE_Student_Base,'') as RTE_Student_Base,
      isnull(stu.RTE_CertificateNo,'') as RTE_CertificateNo,
     isnull(stu.ApaarId,'') as ApaarId,
       isnull(stu.UID,'') as UID,

 ISNULL(p.FatherTitle, '') AS FatherTitle, ISNULL(p.FatherName, '') AS FatherName,ISNULL(p.F_Qualification, -1) AS F_Qualification, ISNULL(p.F_Occupation, -1) AS F_Occupation,ISNULL(p.F_ContactNo, '') AS F_ContactNo, ISNULL(p.F_Email, '') AS F_Email,

    ISNULL(p.MotherTitle, '') AS MotherTitle, ISNULL(p.MotherName, '') AS MotherName,ISNULL(p.M_Qualification, '') AS M_Qualification, ISNULL(p.M_Occupation, '') AS M_Occupation, ISNULL(p.M_ContactNo, '') AS M_ContactNo, ISNULL(p.M_Email, '') AS M_Email,    ISNULL(addr.Cor_Address, '') AS Cor_Address, ISNULL(addr.Cor_Country, -1) AS Cor_Country, ISNULL(addr.Cor_State, -1) AS Cor_State,  ISNULL(addr.Cor_City, -1) AS Cor_City, addr.Cor_Post, addr.Cor_Thana,addr.Cor_Tahsil, addr.Cor_Pincode,

    -- Previous School of THIS student (separate entry per child)
    ISNULL(ls.LSchoolName, '') AS PrevSchoolName, ISNULL(ls.LastClassName, '') AS PrevClass

FROM EnquiryDetails e
LEFT JOIN StudentDetails stu ON e.EnquiryID = stu.EnqID
LEFT JOIN ParentDetails p ON stu.ParentID = p.ParentID
LEFT JOIN AddressDetails addr ON stu.AddressID = addr.AddressID
OUTER APPLY (SELECT TOP 1 LSchoolName, LastClassName
             FROM LastSchoolData lsd
             WHERE lsd.studentID = stu.StudentID
             ORDER BY lsd.EnteredDate DESC, lsd.LastSchoolID DESC) ls
WHERE e.EnquiryID = @Id and e.IsActive=1;

    end
    if(@optMode='getFollowupenq')
    begin
           select e.EnquiryID  as ID,ISNULL(e.EnquiryNo, '') AS EnqNo,ISNULL(e.Type, '') AS Type,Concat(stu.FirstName, ' ',stu.MiddleName, ' ' , stu.LastName )  AS StudentName,
     stu.DOB AS DOB, ConCat(fTitleMaster.TitleName ,' ', FatherName) FatherName ,ISNULL(p.F_ContactNo, '') AS F_ContactNo, ISNULL(p.F_Email, '') AS F_Email,ISNULL(p.M_Email, '') AS M_Email,
     ISNULL(addr.Cor_Address, '') AS Cor_Address,ISNULL(esm.Status, '''') AS Status
    FROM EnquiryDetails e
    LEFT JOIN StudentDetails stu ON e.EnquiryID = stu.EnqID
    LEFT JOIN ParentDetails p ON stu.ParentID = p.ParentID
    LEFT JOIN AddressDetails addr ON stu.AddressID = addr.AddressID
       left join TitleMaster fTitleMaster on fTitleMaster.TitleID=p.FatherTitle
    left join EnquiryStatusMaster esm on esm.id = e.status where E.EnquiryID=@Id and e.IsActive=1
    end
    if(@optMode='InsertEnqFollowUp')
    BEGIN
              insert into EnquiryFollowUp(EnqID,EnqNo,EnqType,StudentName,DOB,FName,FNumber,FEmail,MEmail,Address,cStatus,FollowDate,
     CommunicationType,CommunicatedBy,Comments,ScheduleNC,Purpose,AssignTo,Date,Time,EnteredBy,EnteredDate)
     values(@EnqID,@EnqNo,@EnquiryType,@StudentName,@Stu_DOB,@FatherName,@F_ContactNo,@F_Email,@M_Email,@Cor_Address,@cStatus,@FollowDate,
     @CommunicationType,@CommunicatedBy,@Comments,@ScheduleNC,@Purpose,@AssignTo,@SNCDate,@SNCTime,@EnteredBy,GETDATE())

     set @result = SCOPE_IDENTITY();
      set @msgOut = 'Record updated successfully';
    END
    if(@optMode='gridEnqFollowUp')
    BEGIN
              select CommunicationType,Comments,FollowDate, CommunicatedBy,ScheduleNC,Purpose,a.UserName AssignTo, CONCAT(Date ,' ',Time  ) DateAndTime  from EnquiryFollowUp ef
     left join AspNetUsers a on a.ID=ef.AssignTo where EnqID=@Id
    END
    if(@optMode='SaveStatus')
    BEGIN
              update EnquiryDetails set Remarks=@Remarks ,Status=@Status where EnquiryID=@Id and IsActive=1
     set @Result = @Id;
    END
    if(@optMode='getEnqStatusData')
    BEGIN
              select EnquiryID ID,Status,Remarks from EnquiryDetails where EnquiryID=@Id and IsActive=1
    END
    if(@optMode='getEnquirydownloadData')
    BEGIN
                  SELECT schoolLogo,SchoolName,SchoolAddress1,SchoolAddress2,scity.CityName as SCityName,sstate.StateName SStateName,scoun.CountryName SCountry,ContactNo SContactNo,Email SEmail,
               e.EnquiryID  as ID,ISNULL(e.EnquiryNo, '') AS EnqNo,e.EnteredDate as DateOfEnquiry,s.SessionName as Session,
      ISNULL(Stream.StreamName, '') AS Stream,ISNULL(c.ClassName, '') AS Class,isnull(e.section,'') section, ISNULL(e.Source, '') AS Source,  ISNULL(e.SubSource, '') AS SubSource,
    ISNULL(esm.Status, '') AS Status,  ISNULL(e.Type, '') AS Type, ISNULL(e.Remarks, '') AS Remarks,

             ISnull(stu.FirstName, ' ') FirstName, ISnull(stu.MiddleName, ' ') MiddleName, Isnull(stu.LastName,'')   AS LastName, stu.DOB AS DOB,  ISNULL(stu.Stu_Mobile, '') AS Stu_Mobile, ISNULL(stu.Gender, '') AS Gender, Isnull(Stu_Email,'') Stu_Email,

    ISNULL(rm.ReligionName, '') AS Religion, ISNULL(stu.AadharNo, '') AS Stu_AdharNo,ISNULL(stu.PanNo, '') AS PanNo,ISNULL(category.CategoryName, '') AS Category,ISNULL(subcategory.SubCategoryname, '') AS SubCategory,
    ISNULL(stu.TransportFacility, 0) AS TransportFacility, ISNULL(stu.RTE_Student, 0) AS RTE_Student,ISNULL(stu.RTE_Student_Base, '') AS RTE_Student_Base,ISNULL(stu.RTE_CertificateNo, '') AS RTE_CertificateNo,isnull(stu.ApaarId, '') AS ApaarId,isnull(stu.UID, '') AS UID,
    isnull(fTitleMaster.TitleName,'') FatherTitle,isnull(FatherName,'') FatherName,  ISNULL(fqualification.QualificationName, '') AS FQualification,ISNULL(foccupation.OccupationName, '') AS FOccupation, ISNULL(p.F_ContactNo, '') AS F_ContactNo, ISNULL(p.F_Email, '') AS F_Email,
    isnull(mTitleMaster.TitleName,'') MotherTitle,isnull(MotherName,'') MotherName,  ISNULL(mqualification.QualificationName, '') AS MQualification,ISNULL(moccupation.OccupationName, '') AS MOccupation, ISNULL(p.M_ContactNo, '') AS M_ContactNo, ISNULL(p.M_Email, '') AS M_Email,

    ISNULL(addr.Cor_Address, '') AS Cor_Address, ISNULL(coun.CountryName, '') AS Cor_Country, ISNULL(State.StateName, '') AS Cor_State,  ISNULL(City.CityName, '') AS Cor_City, ISNULL(addr.Cor_Post, '') AS Cor_Post, ISNULL(addr.Cor_Thana, '') AS Cor_Thana, ISNULL(addr.Cor_Tahsil, '') AS Cor_Tahsil,ISNULL(addr.Cor_Pincode, '') AS Cor_Pincode
      FROM EnquiryDetails e
      left join SchoolMasterData smd on smd.schoolid=e.schoolid        
       left join City scity on scity.CityID=smd.CityId
       left join State sstate on sstate.StateID = smd.StateId
       left join Country scoun on scoun.CountryID = smd.CountryId
               LEFT JOIN StudentDetails stu ON e.EnquiryID = stu.EnqID
               LEFT JOIN ParentDetails p ON stu.ParentID = p.ParentID
               LEFT JOIN AddressDetails addr ON stu.AddressID = addr.AddressID
      left join SessionMaster s on s.SessionID=e.Session 
      left join Class c on c.classId=e.Class
      left join EnquiryStatusMaster esm on esm.id = e.status
      left join Stream on Stream.streamId=e.Stream
      left join religionMaster rm on rm.ReligionID=stu.Religion
      left join category on category.CategoryID=stu.Category
      left join subcategory on subcategory.SubCategoryID=stu.SubCategory
      left join TitleMaster fTitleMaster on fTitleMaster.TitleID=p.FatherTitle
    left join TitleMaster mTitleMaster on mTitleMaster.TitleID=p.MotherTitle
      left join Qualification fqualification on fqualification.QualificationID=p.F_Qualification
      left join Qualification mqualification on mqualification.QualificationID=p.M_Qualification
      left join Qualification gqualification on gqualification.QualificationID=p.G_Qualification
    left join Occupation foccupation on foccupation.OccupationID = p.F_Occupation
    left join Occupation moccupation on moccupation.OccupationID = p.M_Occupation
    left join Occupation goccupation on goccupation.OccupationID = p.G_Occupation

       left join City  on City.CityID=addr.Cor_City
       left join State  on State.StateID = addr.Cor_State
       left join Country coun on coun.CountryID =  addr.Cor_Country
       where e.EnquiryID=@Id and e.IsActive=1    
    END
    if(@optMode='EnqFollowUP')
    begin
     -- FIX: sort by EnteredDate (insert time) instead of FollowDate (communication date)
     WITH LatestFollowUp AS ( SELECT  efu.*, ROW_NUMBER() OVER (PARTITION BY efu.EnqID ORDER BY efu.EnteredDate DESC, efu.ID DESC) AS rn FROM   EnquiryFollowUp efu)
 
    select  e.EnquiryID  ID,efu.EnqNo EnquiryNo,Concat(stu.FirstName,' ',stu.MiddleName,' ',stu.LastName) StudentName,stu.DOB SDOB,isnull(stu.Stu_Mobile,'') Stu_MobileNo,SessionName,StreamName,ClassName,
      efu.FollowDate,a.UserName AssignTo,Purpose,CONCAT(efu.Date ,' ',efu.Time  )  SNCDate from 
      EnquiryDetails e
    right JOIN   LatestFollowUp efu ON e.EnquiryID = efu.EnqID  AND efu.rn = 1
     LEFT JOIN StudentDetails stu ON e.EnquiryID = stu.EnqID
    LEFT JOIN ParentDetails p ON stu.ParentID = p.ParentID
    LEFT JOIN AddressDetails addr ON stu.AddressID = addr.AddressID
    left join SessionMaster session on session.SessionID = e.Session
    left join Stream stream on stream.streamId=e.Stream
    left join Class class on class.classId=e.Class
    left join AspNetUsers a on a.ID=efu.AssignTo where e.SchoolID=@SchoolID and e.IsActive=1 order by efu.FollowDate desc
    end
    if(@optMode='EnquiryFollowUpFilter')
    BEGIN
    -- FIX: removed stray "and" right after "where" which caused a syntax error
    -- FIX: schoolid -> e.schoolid (ambiguous with SessionMaster.SchoolID)
    set @query = 'select e.EnquiryID  ID,efu.EnqNo EnquiryNo,Concat(stu.FirstName,'' '',stu.MiddleName,'' '', stu.LastName) StudentName,stu.DOB SDOB,isnull(stu.Stu_Mobile,'''') Stu_MobileNo,SessionName,StreamName,ClassName,
    efu.FollowDate FollowDatee,a.UserName AssignTo,Purpose,CONCAT(efu.Date ,'' '',efu.Time  )  SNCDatee from EnquiryFollowUp efu
    left join EnquiryDetails e on efu.EnqID=e.EnquiryID 
    LEFT JOIN StudentDetails stu ON e.EnquiryID = stu.EnqID
    LEFT JOIN ParentDetails p ON stu.ParentID = p.ParentID
    LEFT JOIN AddressDetails addr ON stu.AddressID = addr.AddressID
    left join SessionMaster session on session.SessionID = e.Session
    left join Stream stream on stream.streamId=e.Stream
    left join Class class on class.classId=e.Class
    left join AspNetUsers a on a.ID=efu.AssignTo where e.IsActive=1 and e.schoolid= ' + cast(@SchoolID as varchar(4))
    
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
    if(@optMode='LoadAllStatus')
    begin
            select ID,Status from EnquiryStatusMaster
    end
    if(@optMode='EnquiryFilter')
    BEGIN
                  select  ColumnID,DisplayName from EnquiryColumns  T1
  left join EnquiryRoleColumnMap T2 on T1.ColumnID=t2.EnquiryColumnID
  left join AspNetUserRoles T3 on T2.RoleId=T3.RoleId
  left join AspNetUsers T4 on T3.UserId=T4.Id where  T4.Email=@userid and ISNULL(T1.Type, 0)=1  AND ISNULL(T1.IsShow, 1) = 1
ORDER BY T1.DisplayOrder;


      select  ColumnID,ColumnName,DisplayName from EnquiryColumns  T1
  left join EnquiryRoleColumnMap T2 on T1.ColumnID=t2.EnquiryColumnID
  left join AspNetUserRoles T3 on T2.RoleId=T3.RoleId
  left join AspNetUsers T4 on T3.UserId=T4.Id where  T4.Email=@userid and ISNULL(T1.Type, 0)=1  AND ISNULL(T1.IsShow, 1) = 1
  AND (
        @selectedColumns IS NULL  -- if no selection, return all columns
        OR T1.ColumnID IN (SELECT value FROM STRING_SPLIT(@selectedColumns, ','))
      )
ORDER BY T1.DisplayOrder;


        set @query = ' select e.EnquiryID,e.EnquiryID  as ID,ISNULL(e.EnquiryNo, '''') AS EnqNo,EnteredDate as DateOfEnquiry,s.SessionName as Session,
      ISNULL(Stream.StreamName, '''') AS Stream,ISNULL(c.ClassName, '''') AS Class,isnull(e.section,'''') section, ISNULL(e.Source, '''') AS Source,  ISNULL(e.SubSource, '''') AS SubSource,
    ISNULL(esm.Status, '''') AS Status,  ISNULL(e.Type, '''') AS Type, ISNULL(e.Remarks, '''') AS Remarks,

             CONCAT(stu.FirstName, '' '', stu.MiddleName, '' '', stu.LastName)  AS StudentName, stu.DOB AS DOB,  ISNULL(stu.Stu_Mobile, '''') AS Stu_Mobile,  ISNULL(stu.Gender, '''') AS Gender, 
    ISNULL(rm.ReligionName, '''') AS Religion, ISNULL(stu.AadharNo, '''') AS Stu_AdharNo,ISNULL(stu.PanNo, '''') AS PanNo,ISNULL(category.CategoryName, '''') AS Category,ISNULL(subcategory.SubCategoryname, '''') AS SubCategory,
    ISNULL(stu.TransportFacility, 0) AS TransportFacility, ISNULL(stu.RTE_Student, 0) AS RTE_Student,ISNULL(stu.RTE_Student_Base, '''') AS RTE_Student_Base,ISNULL(stu.RTE_CertificateNo, '''') AS RTE_CertificateNo,isnull(stu.ApaarId, '''') AS ApaarId,isnull(stu.UID, '''') AS UID,
    isnull(FatherTitle,'''') FatherTitle,isnull(FatherName,'''') FatherName,  ISNULL(fqualification.QualificationName, '''') AS FQualification,ISNULL(foccupation.OccupationName, '''') AS FOccupation, ISNULL(p.F_ContactNo, '''') AS F_ContactNo, ISNULL(p.F_Email, '''') AS F_Email,
    isnull(MotherTitle,'''') MotherTitle,isnull(MotherName,'''') MotherName,  ISNULL(mqualification.QualificationName, '''') AS MQualification,ISNULL(moccupation.OccupationName, '''') AS MOccupation, ISNULL(p.M_ContactNo, '''') AS M_ContactNo, ISNULL(p.M_Email, '''') AS M_Email,

    ISNULL(addr.Cor_Address, '''') AS Cor_Address, ISNULL(coun.CountryName, '''') AS Cor_Country, ISNULL(State.StateName, '''') AS Cor_State,  ISNULL(City.CityName, '''') AS Cor_City, ISNULL(addr.Cor_Post, '''') AS Cor_Post, ISNULL(addr.Cor_Thana, '''') AS Cor_Thana, ISNULL(addr.Cor_Tahsil, '''') AS Cor_Tahsil,ISNULL(addr.Cor_Pincode, '''') AS Cor_Pincode
      FROM EnquiryDetails e
               LEFT JOIN StudentDetails stu ON e.EnquiryID = stu.EnqID
               LEFT JOIN ParentDetails p ON stu.ParentID = p.ParentID
               LEFT JOIN AddressDetails addr ON stu.AddressID = addr.AddressID
      left join SessionMaster s on s.SessionID=e.Session 
      left join Class c on c.classId=e.Class
      left join EnquiryStatusMaster esm on esm.id = e.status
      left join Stream on Stream.streamId=e.Stream
      left join religionMaster rm on rm.ReligionID=stu.Religion
      left join category on category.CategoryID=stu.Category
      left join subcategory on subcategory.SubCategoryID=stu.SubCategory
      left join Qualification fqualification on fqualification.QualificationID=p.F_Qualification
      left join Qualification mqualification on mqualification.QualificationID=p.M_Qualification
      left join Qualification gqualification on gqualification.QualificationID=p.G_Qualification
    left join Occupation foccupation on foccupation.OccupationID = p.F_Occupation
    left join Occupation moccupation on moccupation.OccupationID = p.M_Occupation
    left join Occupation goccupation on goccupation.OccupationID = p.G_Occupation

       left join City  on City.CityID=addr.Cor_City
       left join State  on State.StateID = addr.Cor_State
       left join Country coun on coun.CountryID =  addr.Cor_Country
      where  e.IsActive=1 and e.SchoolID= ' + cast(@SchoolID as varchar(4)) + ' and e.session =' + cast(@Session as varchar(4))
     
     if(@class is not null and @class!='' and @class!= -1)
    BEGIN
             set @query = @query + ' and e.class=' + cast(@class as varchar(4))  + ''
    END
    if(@stream is not null and @stream!='' and @stream != -1)
    BEGIN
             set @query = @query + ' and e.stream =' + cast(@stream as varchar(4))  + ''
    END
    if(@Status is not null and @Status!='' and @Status != -1)
    BEGIN
             set @query = @query + ' and e.status =' + cast(@Status as varchar(4))  + ''
    END
    if(@Source is not null and @Source!='')
    BEGIN
             set @query = @query + ' and e.source =''' + @Source  + ''''
    END
    if(@SubSource is not null and @SubSource!='')
    BEGIN
             set @query = @query + ' and e.subsource =''' + @SubSource  + ''''
    END
    if(@Type is not null and @Type!='')
    BEGIN
             set @query = @query + ' and e.Type =''' + @Type  + ''''
    END
       if(@startDate !='01/01/1990' and @endDate !='01/01/1990')
    BEGIN
                              SET @query = @query + ' AND e.EnteredDate BETWEEN ''' + CONVERT(VARCHAR, @startDate, 23) + ''' AND ''' + CONVERT(VARCHAR, @endDate, 23) + '''';
    END
    IF(@startDate!='01/01/1990' and @endDate='01/01/1990')
    BEGIN
        SET @query = @query + ' AND e.EnteredDate = ''' + CONVERT(VARCHAR, @startDate, 23) + '''';
     
      
    END
     IF (@endDate!='01/01/1990' and @startDate='01/01/1990')
        BEGIN
            SET @query = @query + ' AND e.EnteredDate = ''' + CONVERT(VARCHAR, @endDate, 23) + '''';
        END
    print(@query)
    exec(@query)
     
   
    END

  IF (@optMode = 'UploadEnquiryExcel')
BEGIN
DECLARE @cur_EnquiryID INT;

DECLARE 
    @cur_EnqNo NVARCHAR(500),
    @cur_Stu_FName NVARCHAR(200),
    @cur_Stu_MName NVARCHAR(200),
    @cur_Stu_LName NVARCHAR(200),
    @cur_Gender NVARCHAR(50),
    @cur_Stu_DOB DATE,
    @cur_Stream NVARCHAR(200),
    @cur_Class NVARCHAR(200),
    @cur_Stu_AdharNo NVARCHAR(200),
    @cur_F_FName NVARCHAR(200),
    @cur_F_MName NVARCHAR(200),
    @cur_F_LName NVARCHAR(200),
    @cur_F_ContactNo NVARCHAR(200),
    @cur_F_Email NVARCHAR(200),
    @cur_M_FName NVARCHAR(200),
    @cur_M_MName NVARCHAR(200),
    @cur_M_LName NVARCHAR(200),
    @cur_M_ContactNo NVARCHAR(200),
    @cur_M_Email NVARCHAR(200),
    @cur_Source NVARCHAR(200),
    @cur_SubSource NVARCHAR(200),
    @cur_Transport BIT,
    @cur_Cor_Address NVARCHAR(200),
    @cur_Cor_Post NVARCHAR(200),
    @cur_Cor_Pincode NVARCHAR(200),
    @cur_Cor_City NVARCHAR(200),
    @cur_Cor_State NVARCHAR(200),
    @cur_Cor_Country NVARCHAR(200),
    @cur_Cor_Thana NVARCHAR(200),
    @cur_Cor_Tahsil NVARCHAR(200),
    @cur_Session NVARCHAR(200),
    @cur_Stu_MobileNo NVARCHAR(200);

DECLARE EnqCursor CURSOR FOR
    SELECT *
    FROM @EnquiryDataTable;

OPEN EnqCursor;
FETCH NEXT FROM EnqCursor INTO 
    @cur_EnqNo, @cur_Stu_FName, @cur_Stu_MName, @cur_Stu_LName, @cur_Gender, @cur_Stu_DOB, 
    @cur_Stream, @cur_Class, @cur_Stu_AdharNo,
    @cur_F_FName, @cur_F_MName, @cur_F_LName, @cur_F_ContactNo, @cur_F_Email,
    @cur_M_FName, @cur_M_MName, @cur_M_LName, @cur_M_ContactNo, @cur_M_Email,
    @cur_Source, @cur_SubSource, @cur_Transport,
    @cur_Cor_Address, @cur_Cor_Post, @cur_Cor_Pincode, @cur_Cor_City, @cur_Cor_State, @cur_Cor_Country, @cur_Cor_Thana, @cur_Cor_Tahsil,
    @cur_Session, @cur_Stu_MobileNo;

WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE @SessionID INT = (SELECT TOP 1 SessionID FROM SessionMaster WHERE SessionName = @cur_Session);
    DECLARE @StreamID INT = (SELECT TOP 1 StreamID FROM Stream WHERE StreamName = @cur_Stream);
    DECLARE @ClassID INT = (SELECT TOP 1 ClassID FROM Class WHERE ClassName = @cur_Class);

    DECLARE @Cor_CountryID INT = (SELECT TOP 1 CountryID FROM Country WHERE CountryName = @cur_Cor_Country);
    DECLARE @Cor_StateID INT = (SELECT TOP 1 StateID FROM State WHERE StateName = @cur_Cor_State);
    DECLARE @Cor_CityID INT = (SELECT TOP 1 CityID FROM City WHERE CityName = @cur_Cor_City);

  SET @EnqNo = dbo.GetNextEnquirynNo(@SchoolID, @Session);

    INSERT INTO ParentDetails (
        FatherTitle, FatherName, F_Qualification, F_Occupation, F_ContactNo, F_Email,
        MotherTitle, MotherName, M_Qualification, M_Occupation, M_ContactNo, M_Email
    )
    VALUES (
        NULL, @cur_F_FName, NULL, NULL, @cur_F_ContactNo, @cur_F_Email,
        NULL, @cur_M_FName, NULL, NULL, @cur_M_ContactNo, @cur_M_Email
    );
    set  @ParentID  = SCOPE_IDENTITY();

    INSERT INTO AddressDetails (
        Cor_Address, Cor_Post, Cor_PinCode, Cor_City, Cor_State, Cor_Country, Cor_Thana, Cor_Tahsil
    )
    VALUES (
        @cur_Cor_Address, @cur_Cor_Post, @cur_Cor_Pincode, @Cor_CityID, @Cor_StateID, @Cor_CountryID, @cur_Cor_Thana, @cur_Cor_Tahsil
    );
   set  @AddressID  = SCOPE_IDENTITY();

    INSERT INTO EnquiryDetails (
        EnquiryNo, SchoolID,  Session, Class, Stream,
        Status, Remarks, EnteredBy, EnteredDate, Type, Source, SubSource
    )
    VALUES (
        @EnqNo, @SchoolID,  @SessionID, @ClassID, @StreamID,
        1, NULL, @EnteredBy, GETDATE(), 'ONLINE', @cur_Source, @cur_SubSource
    );
 set @result= SCOPE_IDENTITY();
    INSERT INTO StudentDetails (
        FirstName, MiddleName, LastName, DOB, Gender, Stu_Mobile, Stu_Email, AadharNo, 
        Category, SubCategory, TransportFacility, ParentID, AddressID,EnqID
    )
    VALUES (
        @cur_Stu_FName, @cur_Stu_MName, @cur_Stu_LName, @cur_Stu_DOB, @cur_Gender, @cur_Stu_MobileNo, NULL, @cur_Stu_AdharNo,
        NULL, NULL, @cur_Transport, @ParentID, @AddressID,@result
    );
   set  @StudentID  = SCOPE_IDENTITY();


    FETCH NEXT FROM EnqCursor INTO 
        @cur_EnqNo, @cur_Stu_FName, @cur_Stu_MName, @cur_Stu_LName, @cur_Gender, @cur_Stu_DOB, 
        @cur_Stream, @cur_Class, @cur_Stu_AdharNo,
        @cur_F_FName, @cur_F_MName, @cur_F_LName, @cur_F_ContactNo, @cur_F_Email,
        @cur_M_FName, @cur_M_MName, @cur_M_LName, @cur_M_ContactNo, @cur_M_Email,
        @cur_Source, @cur_SubSource, @cur_Transport,
        @cur_Cor_Address, @cur_Cor_Post, @cur_Cor_Pincode, @cur_Cor_City, @cur_Cor_State, @cur_Cor_Country, @cur_Cor_Thana, @cur_Cor_Tahsil,
        @cur_Session, @cur_Stu_MobileNo;
END

CLOSE EnqCursor;
DEALLOCATE EnqCursor;

SET @msgOut = 'Bulk insert completed successfully.';

END


if(@optMode = 'GetEnquiryGrid')
BEGIN
       select  ColumnID,DisplayName from EnquiryColumns  T1
  left join EnquiryRoleColumnMap T2 on T1.ColumnID=t2.EnquiryColumnID
  left join AspNetUserRoles T3 on T2.RoleId=T3.RoleId
  left join AspNetUsers T4 on T3.UserId=T4.Id where  T4.Email=@userid and isnull(IsShow,1)=1  and ISNULL(T1.Type, 0)=1 
END


END

