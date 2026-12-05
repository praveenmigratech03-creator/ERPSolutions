// // using Amazon.Runtime.Internal;
// // using ERPSolutions.Models;
// // using Microsoft.AspNetCore.Mvc.Rendering;
// // using Microsoft.Data.SqlClient;
// // using Microsoft.Extensions.Configuration;
// // using System;
// // using System.Collections.Generic;
// // using System.Data;
// // using System.Globalization;
// // using System.IO;

// // namespace ERPSolutions.DAL
// // {
// //     public class StudentManagementDAL
// //     {
// //         CultureInfo ci = new CultureInfo("en-GB");
// //         public IConfigurationRoot GetConnection()

// //         {

// //             var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appSettings.json").Build();

// //             return builder;

// //         }

// //         /// <summary>Safe column read from DataRow - returns empty string if column missing or value is null.</summary>
// //         private string SafeCol(DataRow row, string colName)
// //         {
// //             if (!row.Table.Columns.Contains(colName)) return "";
// //             return row[colName]?.ToString().Trim() ?? "";
// //         }

// //         /// <summary>Safe int read from DataRow - returns 0 if value is not a valid integer.</summary>
// //         private int GetIntSafe(DataRow row, string colName)
// //         {
// //             string val = SafeCol(row, colName);
// //             int result;
// //             if (int.TryParse(val, out result)) return result;
// //             return 0;
// //         }

// //         public void Admission(StudentDetails eqb, string userid, out int ResultCaller, out string msgOutCaller, string mode)
// //         {
// //             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //             {
// //                 SqlCommand cmd = new SqlCommand("Admission_Crud", con);
// //                 cmd.CommandType = CommandType.StoredProcedure;

// //                 cmd.Parameters.AddWithValue("@Id", eqb.Id);
// //                 //cmd.Parameters.AddWithValue("@Title", eqb.Title);
// //                 cmd.Parameters.AddWithValue("@SchoolId", eqb.SchoolID);
// //                 cmd.Parameters.AddWithValue("@FirstName", eqb.FirstName);
// //                 cmd.Parameters.AddWithValue("@MiddleName", eqb.MiddleName);
// //                 cmd.Parameters.AddWithValue("@LastName", eqb.LastName);
// //                 cmd.Parameters.AddWithValue("@FatherTitle", eqb.FatherTitle);
// //                 cmd.Parameters.AddWithValue("@FatherName", eqb.FatherName);
// //                 cmd.Parameters.AddWithValue("@F_Qualification", eqb.FQualification);
// //                 cmd.Parameters.AddWithValue("@F_Occupation", eqb.FOccupation);
// //                 cmd.Parameters.AddWithValue("@F_ContactNo", eqb.F_ContactNo);
// //                 cmd.Parameters.AddWithValue("@F_Email", eqb.F_Email);
// //                 cmd.Parameters.AddWithValue("@MotherTitle", eqb.MotherTitle);
// //                 cmd.Parameters.AddWithValue("@MotherName", eqb.MotherName);
// //                 cmd.Parameters.AddWithValue("@M_Qualification", eqb.MQualification);
// //                 cmd.Parameters.AddWithValue("@M_Occupation", eqb.MOccupation);
// //                 cmd.Parameters.AddWithValue("@M_ContactNo", eqb.M_ContactNo);
// //                 cmd.Parameters.AddWithValue("@M_Email", eqb.M_Email);
// //                 cmd.Parameters.AddWithValue("@Per_Address", eqb.PAddress);
// //                 cmd.Parameters.AddWithValue("@Per_Post", eqb.PPost);
// //                 cmd.Parameters.AddWithValue("@Per_Pincode", eqb.PPincode);
// //                 cmd.Parameters.AddWithValue("@Per_City", eqb.PCity);
// //                 cmd.Parameters.AddWithValue("@Per_State", eqb.PState);
// //                 cmd.Parameters.AddWithValue("@Per_Country", eqb.PCountry);
// //                 cmd.Parameters.AddWithValue("@Per_Thana", eqb.PThana);
// //                 cmd.Parameters.AddWithValue("@Per_Tahsil", eqb.PTahsil);
// //                 cmd.Parameters.AddWithValue("@Cor_Address", eqb.CAddress);
// //                 cmd.Parameters.AddWithValue("@Cor_Post", eqb.CPost);
// //                 cmd.Parameters.AddWithValue("@Cor_Pincode", eqb.CPincode);
// //                 cmd.Parameters.AddWithValue("@Cor_City", eqb.CCity);
// //                 cmd.Parameters.AddWithValue("@Cor_State", eqb.CState);
// //                 cmd.Parameters.AddWithValue("@Cor_Country", eqb.CCountry);
// //                 cmd.Parameters.AddWithValue("@Cor_Thana", eqb.CThana);
// //                 cmd.Parameters.AddWithValue("@Cor_Tahsil", eqb.CTahsil);
// //                 cmd.Parameters.AddWithValue("@Stu_Mobile", eqb.StudendMobile);
// //                 cmd.Parameters.AddWithValue("@Stu_Email", eqb.StudendEmail);
// //                 cmd.Parameters.AddWithValue("@GurTitle", eqb.GTitle);
// //                 cmd.Parameters.AddWithValue("@GName", eqb.GName);
// //                 cmd.Parameters.AddWithValue("@G_Qualification", eqb.GQualification);
// //                 cmd.Parameters.AddWithValue("@G_Occupation", eqb.GOccupation);
// //                 cmd.Parameters.AddWithValue("@Gur_Mobile", eqb.GuardianMobile);
// //                 cmd.Parameters.AddWithValue("@Gur_Email", eqb.GuardianEmail);
// //                 cmd.Parameters.AddWithValue("@AadharNo", eqb.SAadharNumber);
// //                 cmd.Parameters.AddWithValue("@PanNo", eqb.SPanNumber);
// //                 cmd.Parameters.AddWithValue("@DOB", eqb.SDOB);
// //                 cmd.Parameters.AddWithValue("@Gender", eqb.Gender);
// //                 cmd.Parameters.AddWithValue("@Category", eqb.SCategory);
// //                 cmd.Parameters.AddWithValue("@SubCategory", eqb.SSubCategory);
// //                 cmd.Parameters.AddWithValue("@Religion", eqb.SReligion);
// //                 //cmd.Parameters.AddWithValue("@AccountNo", eqb.BankACNumber);
// //                 //cmd.Parameters.AddWithValue("@AccountName", eqb.BankACName);
// //                 //cmd.Parameters.AddWithValue("@IFSC_Code", eqb.IFSCCode);
// //                 //cmd.Parameters.AddWithValue("@SchoolName", eqb.LSchoolName);
// //                 //cmd.Parameters.AddWithValue("@SchoolAddress", eqb.LAddress);
// //                 //cmd.Parameters.AddWithValue("@LastClass", eqb.LastClass);
// //                 //cmd.Parameters.AddWithValue("@Year", eqb.Year);
// //                 //cmd.Parameters.AddWithValue("@MaxMark", eqb.MaxMark);
// //                 //cmd.Parameters.AddWithValue("@PassMark", eqb.PassMark);
// //                 //cmd.Parameters.AddWithValue("@Percentage", eqb.Percentage);
// //                 //cmd.Parameters.AddWithValue("@Board", eqb.Board);
// //                 DataTable LastSchoolTable = new DataTable();
// //                 LastSchoolTable.Columns.Add("LSchoolName");
// //                 LastSchoolTable.Columns.Add("LAddress");
// //                 LastSchoolTable.Columns.Add("LastClassName");
// //                 LastSchoolTable.Columns.Add("Year");
// //                 LastSchoolTable.Columns.Add("MaxMark");
// //                 LastSchoolTable.Columns.Add("PassMark");
// //                 LastSchoolTable.Columns.Add("Percentage");
// //                 LastSchoolTable.Columns.Add("BoardName");
// //                 LastSchoolTable.Columns.Add("EnteredBy");
// //                 var charSeparator1 = ",";
// //                 string[] LastSchoolDetails = { };
// //                 if (!string.IsNullOrEmpty(eqb.LastSchoolDetails) && eqb.LastSchoolDetails.ToString() != "0")
// //                 {
// //                     LastSchoolDetails = eqb.LastSchoolDetails.Split(charSeparator1, StringSplitOptions.RemoveEmptyEntries);
// //                 }

// //                 foreach (var item in LastSchoolDetails)
// //                 {
// //                     var split = "##";
// //                     var studDet = item.Split(split, StringSplitOptions.RemoveEmptyEntries);
// //                     DataRow dr = LastSchoolTable.NewRow();
// //                     dr["LSchoolName"] = studDet[0];
// //                     dr["LAddress"] = studDet[1];
// //                     dr["LastClassName"] = studDet[2];
// //                     dr["Year"] = studDet[3];
// //                     dr["MaxMark"] = studDet[4];
// //                     dr["PassMark"] = studDet[5];
// //                     dr["Percentage"] = studDet[6];
// //                     dr["BoardName"] = studDet[7];

// //                     dr["EnteredBy"] = userid;
// //                     LastSchoolTable.Rows.Add(dr);
// //                 }
// //                 cmd.Parameters.AddWithValue("@LastSchoolTable", LastSchoolTable);

// //                 // Comment 25012024
// //                 //cmd.Parameters.AddWithValue("@BirthCertificate", eqb.BirthCertificate);
// //                 //cmd.Parameters.AddWithValue("@CastCertificate", eqb.CastCertificate);
// //                 //cmd.Parameters.AddWithValue("@TC", eqb.TC);
// //                 //cmd.Parameters.AddWithValue("@MarkSheet", eqb.MarkSheet);
// //                 //cmd.Parameters.AddWithValue("@Reg_Form", eqb.RegistrationForm);
// //                 //cmd.Parameters.AddWithValue("@Stu_Photo", eqb.StuPhoto);
// //                 //cmd.Parameters.AddWithValue("@Gur_Photo", eqb.GurPhoto);
// //                 //cmd.Parameters.AddWithValue("@IncomeCertificate", eqb.IncomeCertificate);
// //                 //cmd.Parameters.AddWithValue("@DomicileCertificate", eqb.DomicileCertificate);
// //                 // Comment 25012024
// //                 cmd.Parameters.AddWithValue("@AddmissionDate", eqb.AdmissionDate);
// //                 cmd.Parameters.AddWithValue("@JoiningDate", eqb.joiningDate);

// //                 cmd.Parameters.AddWithValue("@Session", eqb.AdmSession);
// //                 cmd.Parameters.AddWithValue("@Class", eqb.AClass);
// //                 cmd.Parameters.AddWithValue("@Section", eqb.ASection);
// //                 cmd.Parameters.AddWithValue("@AdmCategory", eqb.AdmissionCategory);
// //                 cmd.Parameters.AddWithValue("@stream", eqb.AStream);
// //                 cmd.Parameters.AddWithValue("@RollNo", eqb.ARollNo);
// //                 cmd.Parameters.AddWithValue("@House", eqb.AHouse);
// //                 cmd.Parameters.AddWithValue("@SelectedSubject", eqb.ASelectedSubject);
// //                 cmd.Parameters.AddWithValue("@TransportFacility", eqb.Transport);
// //                 //cmd.Parameters.AddWithValue("@SiblingName", eqb.SiblingName);
// //                 //cmd.Parameters.AddWithValue("@SiblingClass", eqb.SClass);
// //                 //cmd.Parameters.AddWithValue("@Relation", eqb.SRelation);
// //                 DataTable SiblingTable = new DataTable();
// //                 SiblingTable.Columns.Add("SiblingName");
// //                 SiblingTable.Columns.Add("SClassName");
// //                 SiblingTable.Columns.Add("SRelationName");
// //                 SiblingTable.Columns.Add("EnteredBy");
// //                 var charSeparator = ",";
// //                 string[] siblingDetails = { };
// //                 if (!string.IsNullOrEmpty(eqb.siblingID) && eqb.siblingID.ToString() != "0")
// //                 {
// //                     siblingDetails = eqb.siblingID.Split(charSeparator, StringSplitOptions.RemoveEmptyEntries);
// //                 }
// //                 foreach (var item in siblingDetails)
// //                 {
// //                     var split = "##";
// //                     var studDet = item.Split(split, StringSplitOptions.RemoveEmptyEntries);
// //                     DataRow dr = SiblingTable.NewRow();
// //                     dr["SiblingName"] = studDet[0];
// //                     dr["SClassName"] = studDet[1];
// //                     dr["SRelationName"] = studDet[2];
// //                     dr["EnteredBy"] = userid;
// //                     SiblingTable.Rows.Add(dr);
// //                 }
// //                 cmd.Parameters.AddWithValue("@SiblingTable", SiblingTable);


// //                 cmd.Parameters.AddWithValue("@RTE_Student", eqb.RTEStudent);
// //                 cmd.Parameters.AddWithValue("@RTE_Student_Base", eqb.RTEStudentBase);
// //                 cmd.Parameters.AddWithValue("@RTE_CertificateNO", eqb.CertificateNo);
// //                 cmd.Parameters.AddWithValue("@EnteredBy", userid);
// //                 cmd.Parameters.AddWithValue("@optMode", mode);

// //                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
// //                 cmd.Parameters.Add("@Result", SqlDbType.Int);


// //                 cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
// //                 cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
// //                 con.Open();
// //                 cmd.ExecuteNonQuery();
// //                 msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();

// //                 ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
// //             }
// //         }

// //         public void SaveAdmissionTransport(int admissionId, int? routeId, int? pickupPointId, decimal? transportFees, int schoolId, string userId)
// //         {
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {
// //                     SqlCommand cmd = new SqlCommand(@"
// //                         UPDATE AdmissionDetails
// //                         SET TransportRouteId = @RouteId,
// //                             TransportPickupPointId = @PickupPointId,
// //                             TransportFees = @TransportFees
// //                         WHERE AdmissionID = @AdmissionId AND SchoolID = @SchoolId
// //                     ", con);
// //                     cmd.Parameters.AddWithValue("@AdmissionId", admissionId);
// //                     cmd.Parameters.AddWithValue("@RouteId", (object)routeId ?? DBNull.Value);
// //                     cmd.Parameters.AddWithValue("@PickupPointId", (object)pickupPointId ?? DBNull.Value);
// //                     cmd.Parameters.AddWithValue("@TransportFees", (object)transportFees ?? DBNull.Value);
// //                     cmd.Parameters.AddWithValue("@SchoolId", schoolId);
// //                     con.Open();
// //                     cmd.ExecuteNonQuery();
// //                 }
// //             }
// //             catch (Exception ex) { }
// //         }

// //         public DataTable SearchSiblingStudents(string fatherName, string fatherContact, int classId, int schoolId)
// //         {
// //             DataTable dt = new DataTable();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {
// //                     SqlCommand cmd = new SqlCommand(@"
// //                         SELECT DISTINCT s.StudentID, s.FirstName + ' ' + ISNULL(s.LastName, '') AS StudentName,
// //                                p.FatherName, p.F_ContactNo,
// //                                c.ClassName, sec.SectionName
// //                         FROM StudentDetails s
// //                         INNER JOIN ParentDetails p ON s.ParentID = p.ParentID
// //                         INNER JOIN AdmissionDetails a ON s.StudentID = a.StudentID
// //                         LEFT JOIN Class c ON c.classId = a.Class
// //                         LEFT JOIN Section sec ON sec.SectionID = a.Section
// //                         WHERE a.Status = 1 AND a.IsActive = 1
// //                           AND a.SchoolID = @SchoolId
// //                           AND LOWER(p.FatherName) LIKE '%' + LOWER(@FatherName) + '%'
// //                           AND p.F_ContactNo = @FatherContact
// //                           AND a.Class = @ClassId
// //                     ", con);
// //                     cmd.Parameters.AddWithValue("@SchoolId", schoolId);
// //                     cmd.Parameters.AddWithValue("@FatherName", fatherName);
// //                     cmd.Parameters.AddWithValue("@FatherContact", fatherContact);
// //                     cmd.Parameters.AddWithValue("@ClassId", classId);
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                 }
// //             }
// //             catch (Exception ex) { }
// //             return dt;
// //         }

// //         public DataTable GetSectionsByClass(int classId, int schoolId)
// //         {
// //             DataTable dt = new DataTable();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {
// //                     SqlCommand cmd = new SqlCommand(@"
// //                         SELECT DISTINCT sec.SectionID, sec.SectionName
// //                         FROM Section sec
// //                         INNER JOIN AdmissionDetails a ON a.Section = sec.SectionID
// //                         WHERE a.Class = @ClassId AND a.SchoolID = @SchoolId AND a.IsActive = 1
// //                         UNION
// //                         SELECT DISTINCT sec.SectionID, sec.SectionName
// //                         FROM Section sec
// //                         INNER JOIN SectionAllocation sla ON sla.SectionID = sec.SectionID
// //                         INNER JOIN SeatAllocation sa ON sa.id = sla.seatAllocationID
// //                         WHERE sa.classID = @ClassId AND sa.schoolID = @SchoolId
// //                     ", con);
// //                     cmd.Parameters.AddWithValue("@ClassId", classId);
// //                     cmd.Parameters.AddWithValue("@SchoolId", schoolId);
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                 }
// //             }
// //             catch (Exception ex) { }
// //             return dt;
// //         }

// //         public DataSet loadAdmissionData(string userid, int SchoolId, string selectedColumns)
// //         {
// //             DataSet dt = new DataSet();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {


// //                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@SchoolID", SchoolId);
// //                     cmd.Parameters.AddWithValue("@userid", userid);
// //                     cmd.Parameters.AddWithValue("@selectedColumns", selectedColumns);
// //                     cmd.Parameters.AddWithValue("@optMode", "LoadadmissionData");
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {

// //             }
// //             return dt;
// //         }

// //         public void UploadStudentListExcel(DataTable dt, string userid, int SchoolID, out int ResultCaller, out string msgOutCaller)
// //         {

// //             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //             {
// //                 try
// //                 {
// //                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;

// //                     cmd.Parameters.AddWithValue("@SchoolID", SchoolID);

// //                     cmd.Parameters.AddWithValue("@AdmissionTableType", dt);

// //                     cmd.Parameters.AddWithValue("@EnteredBy", userid);
// //                     cmd.Parameters.AddWithValue("@optMode", "UploadExcelStudentList");

// //                     cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
// //                     cmd.Parameters.Add("@Result", SqlDbType.Int);


// //                     cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
// //                     cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
// //                     con.Open();
// //                     cmd.ExecuteNonQuery();
// //                     msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();

// //                     ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
// //                 }
// //                 catch (Exception e)
// //                 {
// //                     msgOutCaller = "";
// //                     ResultCaller = -1;
// //                 }
// //             }

// //         }

// //         public object ValidateAndStageExcel(DataTable dt, string userid, int schoolId)
// //         {
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {
// //                     con.Open();

// //                     // Clear old staged data for this user
// //                     SqlCommand cmdClear = new SqlCommand("DELETE FROM AdmissionDetailsMaster WHERE EnteredBy = @EnteredBy AND SchoolID = @SchoolId", con);
// //                     cmdClear.Parameters.AddWithValue("@EnteredBy", userid);
// //                     cmdClear.Parameters.AddWithValue("@SchoolId", schoolId);
// //                     cmdClear.ExecuteNonQuery();

// //                     // Get valid classes from Class table
// //                     SqlCommand cmdClasses = new SqlCommand("SELECT classId, ClassName FROM Class", con);
// //                     DataTable validClasses = new DataTable();
// //                     new SqlDataAdapter(cmdClasses).Fill(validClasses);

// //                     // Get valid sections from Class table
// //                     SqlCommand cmdSections = new SqlCommand("SELECT DISTINCT ClassSectionName FROM Class WHERE ClassSectionName IS NOT NULL", con);
// //                     DataTable validSections = new DataTable();
// //                     new SqlDataAdapter(cmdSections).Fill(validSections);

// //                     var validClassNames = new HashSet<string>(validClasses.AsEnumerable().Select(r => r["ClassName"].ToString().Trim().ToLower()));
// //                     var validSectionNames = new HashSet<string>(validSections.AsEnumerable().Select(r => r["ClassSectionName"].ToString().Trim().ToLower()));

// //                     var validRows = new List<object>();
// //                     var invalidRows = new List<object>();

// //                     // === Normalize column names: map Excel headers to expected names ===
// //                     var colMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
// //                     {
// //                         { "First Name", "FirstName" },
// //                         { "Middle Name", "MiddleName" },
// //                         { "Last Name", "LastName" },
// //                         { "Admission No", "AdmissionNo" },
// //                         { "Admission Number", "AdmissionNo" },
// //                         { "Admission Date", "AddmissionDate" },
// //                         { "Mobile No", "Stu_Mobile" },
// //                         { "Student Mobile", "Stu_Mobile" },
// //                         { "Student Email", "Stu_Email" },
// //                         { "Father Name", "FatherName" },
// //                         { "Father Contact", "F_ContactNo" },
// //                         { "Father Contact No", "F_ContactNo" },
// //                         { "Father Email", "F_Email" },
// //                         { "Father Title", "FatherTitle" },
// //                         { "Mother Name", "MotherName" },
// //                         { "Mother Contact No", "M_ContactNo" },
// //                         { "Mother Email", "M_Email" },
// //                         { "Mother Title", "MotherTitle" },
// //                         { "Guardian Name", "GName" },
// //                         { "Guardian Mobile", "Gur_Mobile" },
// //                         { "Guardian Email", "Gur_Email" },
// //                         { "Guardian Title", "GurTitle" },
// //                         { "Aadhar No", "AadharNo" },
// //                         { "PAN No", "PanNo" },
// //                         { "Sub Category", "SubCategory" },
// //                         { "Roll No", "RollNo" },
// //                         { "RTE Student", "RTE_Student" },
// //                         { "Transport Facility", "TransportFacility" },
// //                         { "Correspondence Address", "Cor_Address" },
// //                         { "Correspondence Country", "Cor_Country" },
// //                         { "Correspondence State", "Cor_State" },
// //                         { "Correspondence City", "Cor_City" },
// //                         { "Correspondence Post Office", "Cor_Post" },
// //                         { "Correspondence Thana", "Cor_Thana" },
// //                         { "Correspondence Tahsil", "Cor_Tahsil" },
// //                         { "Correspondence Pincode", "Cor_PinCode" },
// //                         { "Permanent Address", "Per_Address" },
// //                         { "Permanent Country", "Per_Country" },
// //                         { "Permanent State", "Per_State" },
// //                         { "Permanent City", "Per_City" },
// //                         { "Permanent Post Office", "Per_Post" },
// //                         { "Permanent Thana", "Per_Thana" },
// //                         { "Permanent Tahsil", "Per_Tahsil" },
// //                         { "Permanent Pincode", "Per_PinCode" },
// //                     };
// //                     // Rename columns in-place if Excel header differs from expected name
// //                     foreach (DataColumn col in dt.Columns)
// //                     {
// //                         string trimmed = col.ColumnName.Trim();
// //                         if (colMap.ContainsKey(trimmed) && !dt.Columns.Contains(colMap[trimmed]))
// //                         {
// //                             col.ColumnName = colMap[trimmed];
// //                         }
// //                     }
// //                     // === End normalize ===

// //                     foreach (DataRow row in dt.Rows)
// //                     {
// //                         string className = SafeCol(row, "Class");
// //                         string sectionName = SafeCol(row, "Section");
// //                         string firstName = SafeCol(row, "FirstName");

// //                         // Validate required fields
// //                         var errors = new List<string>();
// //                         if (string.IsNullOrEmpty(firstName))
// //                             errors.Add("First Name is required");

// //                         // Validate class exists
// //                         if (!validClassNames.Contains(className.ToLower()))
// //                             errors.Add("Class '" + className + "' does not exist in software");

// //                         // Validate section exists for this class
// //                         if (!string.IsNullOrEmpty(sectionName) && !validSectionNames.Contains(sectionName.ToLower()))
// //                             errors.Add("Section '" + sectionName + "' does not exist in software");

// //                         bool isValid = errors.Count == 0;

// //                         // Insert into staging table
// //                         SqlCommand cmdIns = new SqlCommand(@"
// //                             INSERT INTO AdmissionDetailsMaster (
// //                                 AdmissionNo, SchoolID, FirstName, MiddleName, LastName, DOB, Gender,
// //                                 Stu_Mobile, Stu_Email, Religion, AadharNo, PanNo, Category, SubCategory,
// //                                 AddmissionDate, Class, Stream, Session, AdmCategory, TransportFacility,
// //                                 FatherTitle, FatherName, F_Qualification, F_Occupation, F_ContactNo, F_Email,
// //                                 MotherTitle, MotherName, M_Qualification, M_Occupation, M_ContactNo, M_Email,
// //                                 GurTitle, GName, G_Qualification, G_Occupation, Gur_Mobile, Gur_Email,
// //                                 Per_Address, Per_Country, Per_State, Per_City, Per_Post, Per_Thana, Per_Tahsil, Per_PinCode,
// //                                 Cor_Address, Cor_Country, Cor_State, Cor_City, Cor_Post, Cor_Thana, Cor_Tahsil, Cor_PinCode,
// //                                 EnteredBy, EnteredDate, Status, RTE_Student, Section, RollNo, House, SelectedSubject,
// //                                 IsValid, ValidationError
// //                             ) VALUES (
// //                                 @AdmissionNo, @SchoolID, @FirstName, @MiddleName, @LastName, @DOB, @Gender,
// //                                 @Stu_Mobile, @Stu_Email, @Religion, @AadharNo, @PanNo, @Category, @SubCategory,
// //                                 @AddmissionDate, @Class, @Stream, @Session, @AdmCategory, @TransportFacility,
// //                                 @FatherTitle, @FatherName, @F_Qualification, @F_Occupation, @F_ContactNo, @F_Email,
// //                                 @MotherTitle, @MotherName, @M_Qualification, @M_Occupation, @M_ContactNo, @M_Email,
// //                                 @GurTitle, @GName, @G_Qualification, @G_Occupation, @Gur_Mobile, @Gur_Email,
// //                                 @Per_Address, @Per_Country, @Per_State, @Per_City, @Per_Post, @Per_Thana, @Per_Tahsil, @Per_PinCode,
// //                                 @Cor_Address, @Cor_Country, @Cor_State, @Cor_City, @Cor_Post, @Cor_Thana, @Cor_Tahsil, @Cor_PinCode,
// //                                 @EnteredBy, GETDATE(), 1, @RTE_Student, @Section, @RollNo, @House, @SelectedSubject,
// //                                 @IsValid, @ValidationError
// //                             )
// //                         ", con);

// //                         cmdIns.Parameters.AddWithValue("@AdmissionNo", SafeCol(row, "AdmissionNo"));
// //                         cmdIns.Parameters.AddWithValue("@SchoolID", schoolId);
// //                         cmdIns.Parameters.AddWithValue("@FirstName", SafeCol(row, "FirstName"));
// //                         cmdIns.Parameters.AddWithValue("@MiddleName", SafeCol(row, "MiddleName"));
// //                         cmdIns.Parameters.AddWithValue("@LastName", SafeCol(row, "LastName"));
// //                         cmdIns.Parameters.AddWithValue("@DOB", SafeCol(row, "DOB"));
// //                         cmdIns.Parameters.AddWithValue("@Gender", SafeCol(row, "Gender"));
// //                         cmdIns.Parameters.AddWithValue("@Stu_Mobile", SafeCol(row, "Stu_Mobile"));
// //                         cmdIns.Parameters.AddWithValue("@Stu_Email", SafeCol(row, "Stu_Email"));
// //                         cmdIns.Parameters.AddWithValue("@Religion", SafeCol(row, "Religion"));
// //                         cmdIns.Parameters.AddWithValue("@AadharNo", SafeCol(row, "AadharNo"));
// //                         cmdIns.Parameters.AddWithValue("@PanNo", SafeCol(row, "PanNo"));
// //                         cmdIns.Parameters.AddWithValue("@Category", SafeCol(row, "Category"));
// //                         cmdIns.Parameters.AddWithValue("@SubCategory", SafeCol(row, "SubCategory"));
// //                         cmdIns.Parameters.AddWithValue("@AddmissionDate", SafeCol(row, "AddmissionDate"));
// //                         cmdIns.Parameters.AddWithValue("@Class", SafeCol(row, "Class"));
// //                         cmdIns.Parameters.AddWithValue("@Stream", SafeCol(row, "Stream"));
// //                         cmdIns.Parameters.AddWithValue("@Session", SafeCol(row, "Session"));
// //                         cmdIns.Parameters.AddWithValue("@AdmCategory", SafeCol(row, "AdmCategory"));
// //                         cmdIns.Parameters.AddWithValue("@TransportFacility", SafeCol(row, "TransportFacility"));
// //                         cmdIns.Parameters.AddWithValue("@FatherTitle", SafeCol(row, "FatherTitle"));
// //                         cmdIns.Parameters.AddWithValue("@FatherName", SafeCol(row, "FatherName"));
// //                         cmdIns.Parameters.AddWithValue("@F_Qualification", SafeCol(row, "F_Qualification"));
// //                         cmdIns.Parameters.AddWithValue("@F_Occupation", SafeCol(row, "F_Occupation"));
// //                         cmdIns.Parameters.AddWithValue("@F_ContactNo", SafeCol(row, "F_ContactNo"));
// //                         cmdIns.Parameters.AddWithValue("@F_Email", SafeCol(row, "F_Email"));
// //                         cmdIns.Parameters.AddWithValue("@MotherTitle", SafeCol(row, "MotherTitle"));
// //                         cmdIns.Parameters.AddWithValue("@MotherName", SafeCol(row, "MotherName"));
// //                         cmdIns.Parameters.AddWithValue("@M_Qualification", SafeCol(row, "M_Qualification"));
// //                         cmdIns.Parameters.AddWithValue("@M_Occupation", SafeCol(row, "M_Occupation"));
// //                         cmdIns.Parameters.AddWithValue("@M_ContactNo", SafeCol(row, "M_ContactNo"));
// //                         cmdIns.Parameters.AddWithValue("@M_Email", SafeCol(row, "M_Email"));
// //                         cmdIns.Parameters.AddWithValue("@GurTitle", SafeCol(row, "GurTitle"));
// //                         cmdIns.Parameters.AddWithValue("@GName", SafeCol(row, "GName"));
// //                         cmdIns.Parameters.AddWithValue("@G_Qualification", SafeCol(row, "G_Qualification"));
// //                         cmdIns.Parameters.AddWithValue("@G_Occupation", SafeCol(row, "G_Occupation"));
// //                         cmdIns.Parameters.AddWithValue("@Gur_Mobile", SafeCol(row, "Gur_Mobile"));
// //                         cmdIns.Parameters.AddWithValue("@Gur_Email", SafeCol(row, "Gur_Email"));
// //                         cmdIns.Parameters.AddWithValue("@Per_Address", SafeCol(row, "Per_Address"));
// //                         cmdIns.Parameters.AddWithValue("@Per_Country", SafeCol(row, "Per_Country"));
// //                         cmdIns.Parameters.AddWithValue("@Per_State", SafeCol(row, "Per_State"));
// //                         cmdIns.Parameters.AddWithValue("@Per_City", SafeCol(row, "Per_City"));
// //                         cmdIns.Parameters.AddWithValue("@Per_Post", SafeCol(row, "Per_Post"));
// //                         cmdIns.Parameters.AddWithValue("@Per_Thana", SafeCol(row, "Per_Thana"));
// //                         cmdIns.Parameters.AddWithValue("@Per_Tahsil", SafeCol(row, "Per_Tahsil"));
// //                         cmdIns.Parameters.AddWithValue("@Per_PinCode", SafeCol(row, "Per_PinCode"));
// //                         cmdIns.Parameters.AddWithValue("@Cor_Address", SafeCol(row, "Cor_Address"));
// //                         cmdIns.Parameters.AddWithValue("@Cor_Country", SafeCol(row, "Cor_Country"));
// //                         cmdIns.Parameters.AddWithValue("@Cor_State", SafeCol(row, "Cor_State"));
// //                         cmdIns.Parameters.AddWithValue("@Cor_City", SafeCol(row, "Cor_City"));
// //                         cmdIns.Parameters.AddWithValue("@Cor_Post", SafeCol(row, "Cor_Post"));
// //                         cmdIns.Parameters.AddWithValue("@Cor_Thana", SafeCol(row, "Cor_Thana"));
// //                         cmdIns.Parameters.AddWithValue("@Cor_Tahsil", SafeCol(row, "Cor_Tahsil"));
// //                         cmdIns.Parameters.AddWithValue("@Cor_PinCode", SafeCol(row, "Cor_PinCode"));
// //                         cmdIns.Parameters.AddWithValue("@EnteredBy", userid);
// //                         cmdIns.Parameters.AddWithValue("@RTE_Student", SafeCol(row, "RTE_Student"));
// //                         cmdIns.Parameters.AddWithValue("@Section", SafeCol(row, "Section"));
// //                         cmdIns.Parameters.AddWithValue("@RollNo", SafeCol(row, "RollNo"));
// //                         cmdIns.Parameters.AddWithValue("@House", SafeCol(row, "House"));
// //                         cmdIns.Parameters.AddWithValue("@SelectedSubject", SafeCol(row, "SelectedSubject"));
// //                         cmdIns.Parameters.AddWithValue("@IsValid", isValid ? 1 : 0);
// //                         cmdIns.Parameters.AddWithValue("@ValidationError", string.Join("; ", errors));
// //                         cmdIns.ExecuteNonQuery();

// //                         var rowData = new Dictionary<string, string>();
// //                         foreach (DataColumn col in dt.Columns)
// //                         {
// //                             rowData[col.ColumnName] = row[col].ToString();
// //                         }
// //                         rowData["_IsValid"] = isValid ? "1" : "0";
// //                         rowData["_Errors"] = string.Join("; ", errors);

// //                         if (isValid)
// //                             validRows.Add(rowData);
// //                         else
// //                             invalidRows.Add(rowData);
// //                     }

// //                     return new { validCount = validRows.Count, invalidCount = invalidRows.Count, validRows = validRows, invalidRows = invalidRows };
// //                 }
// //             }
// //             catch (Exception ex)
// //             {
// //                 return new { validCount = 0, invalidCount = 0, validRows = new List<object>(), invalidRows = new List<object>(), error = ex.Message };
// //             }
// //         }

// //         public object ConfirmBulkAdmission(string userid, int schoolId)
// //         {
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {
// //                     con.Open();

// //                     DataTable validDt = new DataTable();
// //                     SqlCommand cmdFetch = new SqlCommand(@"SELECT * FROM AdmissionDetailsMaster WHERE EnteredBy = @EnteredBy AND SchoolID = @SchoolId AND IsValid = 1", con);
// //                     cmdFetch.Parameters.AddWithValue("@EnteredBy", userid);
// //                     cmdFetch.Parameters.AddWithValue("@SchoolId", schoolId);
// //                     new SqlDataAdapter(cmdFetch).Fill(validDt);

// //                     if (validDt.Rows.Count == 0)
// //                         return new { success = false, message = "No valid records to import" };

// //                     int importedCount = 0;
// //                     foreach (DataRow row in validDt.Rows)
// //                     {
// //                         SqlCommand cmdStudent = new SqlCommand(@"INSERT INTO StudentDetails (FirstName, MiddleName, LastName, DOB, Gender, Religion, AadharNo, PanNo, Category, SubCategory, TransportFacility, RTE_Student) VALUES (@FirstName, @MiddleName, @LastName, @DOB, @Gender, @Religion, @AadharNo, @PanNo, @Category, @SubCategory, @TransportFacility, @RTE_Student); SELECT SCOPE_IDENTITY();", con);
// //                         cmdStudent.Parameters.AddWithValue("@FirstName", SafeCol(row, "FirstName"));
// //                         cmdStudent.Parameters.AddWithValue("@MiddleName", SafeCol(row, "MiddleName"));
// //                         cmdStudent.Parameters.AddWithValue("@LastName", SafeCol(row, "LastName"));
// //                         cmdStudent.Parameters.AddWithValue("@DOB", SafeCol(row, "DOB"));
// //                         cmdStudent.Parameters.AddWithValue("@Gender", SafeCol(row, "Gender"));
// //                         cmdStudent.Parameters.AddWithValue("@Religion", GetIntSafe(row, "Religion"));
// //                         cmdStudent.Parameters.AddWithValue("@AadharNo", SafeCol(row, "AadharNo"));
// //                         cmdStudent.Parameters.AddWithValue("@PanNo", SafeCol(row, "PanNo"));
// //                         cmdStudent.Parameters.AddWithValue("@Category", GetIntSafe(row, "Category"));
// //                         cmdStudent.Parameters.AddWithValue("@SubCategory", GetIntSafe(row, "SubCategory"));
// //                         cmdStudent.Parameters.AddWithValue("@TransportFacility", SafeCol(row, "TransportFacility") == "true" ? 1 : 0);
// //                         cmdStudent.Parameters.AddWithValue("@RTE_Student", SafeCol(row, "RTE_Student") == "true" ? 1 : 0);
// //                         int newStudentId = Convert.ToInt32(cmdStudent.ExecuteScalar());

// //                         SqlCommand cmdParent = new SqlCommand(@"INSERT INTO ParentDetails (FatherTitle, FatherName, F_Qualification, F_Occupation, F_ContactNo, F_Email, MotherTitle, MotherName, M_Qualification, M_Occupation, M_ContactNo, M_Email, GuardianTitle, GName, G_Qualification, G_Occupation, Gur_Mobile, Gur_Email) VALUES (@FatherTitle, @FatherName, @F_Qualification, @F_Occupation, @F_ContactNo, @F_Email, @MotherTitle, @MotherName, @M_Qualification, @M_Occupation, @M_ContactNo, @M_Email, @GuardianTitle, @GName, @G_Qualification, @G_Occupation, @Gur_Mobile, @Gur_Email); SELECT SCOPE_IDENTITY();", con);
// //                         cmdParent.Parameters.AddWithValue("@FatherTitle", SafeCol(row, "FatherTitle"));
// //                         cmdParent.Parameters.AddWithValue("@FatherName", SafeCol(row, "FatherName"));
// //                         cmdParent.Parameters.AddWithValue("@F_Qualification", GetIntSafe(row, "F_Qualification"));
// //                         cmdParent.Parameters.AddWithValue("@F_Occupation", GetIntSafe(row, "F_Occupation"));
// //                         cmdParent.Parameters.AddWithValue("@F_ContactNo", SafeCol(row, "F_ContactNo"));
// //                         cmdParent.Parameters.AddWithValue("@F_Email", SafeCol(row, "F_Email"));
// //                         cmdParent.Parameters.AddWithValue("@MotherTitle", SafeCol(row, "MotherTitle"));
// //                         cmdParent.Parameters.AddWithValue("@MotherName", SafeCol(row, "MotherName"));
// //                         cmdParent.Parameters.AddWithValue("@M_Qualification", GetIntSafe(row, "M_Qualification"));
// //                         cmdParent.Parameters.AddWithValue("@M_Occupation", GetIntSafe(row, "M_Occupation"));
// //                         cmdParent.Parameters.AddWithValue("@M_ContactNo", SafeCol(row, "M_ContactNo"));
// //                         cmdParent.Parameters.AddWithValue("@M_Email", SafeCol(row, "M_Email"));
// //                         cmdParent.Parameters.AddWithValue("@GuardianTitle", SafeCol(row, "GurTitle"));
// //                         cmdParent.Parameters.AddWithValue("@GName", SafeCol(row, "GName"));
// //                         cmdParent.Parameters.AddWithValue("@G_Qualification", GetIntSafe(row, "G_Qualification"));
// //                         cmdParent.Parameters.AddWithValue("@G_Occupation", GetIntSafe(row, "G_Occupation"));
// //                         cmdParent.Parameters.AddWithValue("@Gur_Mobile", SafeCol(row, "Gur_Mobile"));
// //                         cmdParent.Parameters.AddWithValue("@Gur_Email", SafeCol(row, "Gur_Email"));
// //                         Convert.ToInt32(cmdParent.ExecuteScalar());

// //                         SqlCommand cmdAddr = new SqlCommand(@"INSERT INTO AddressDetails (per_Address, per_Post, per_PinCode, per_City, per_State, per_Country, per_Thana, per_Tahsil, cor_Address, cor_Post, cor_PinCode, cor_City, cor_State, cor_Country, cor_Thana, cor_Tahsil) VALUES (@per_Address, @per_Post, @per_PinCode, @per_City, @per_State, @per_Country, @per_Thana, @per_Tahsil, @cor_Address, @cor_Post, @cor_PinCode, @cor_City, @cor_State, @cor_Country, @cor_Thana, @cor_Tahsil)", con);
// //                         cmdAddr.Parameters.AddWithValue("@per_Address", SafeCol(row, "Per_Address"));
// //                         cmdAddr.Parameters.AddWithValue("@per_Post", SafeCol(row, "Per_Post"));
// //                         cmdAddr.Parameters.AddWithValue("@per_PinCode", SafeCol(row, "Per_PinCode"));
// //                         cmdAddr.Parameters.AddWithValue("@per_City", GetIntSafe(row, "Per_City"));
// //                         cmdAddr.Parameters.AddWithValue("@per_State", GetIntSafe(row, "Per_State"));
// //                         cmdAddr.Parameters.AddWithValue("@per_Country", GetIntSafe(row, "Per_Country"));
// //                         cmdAddr.Parameters.AddWithValue("@per_Thana", SafeCol(row, "Per_Thana"));
// //                         cmdAddr.Parameters.AddWithValue("@per_Tahsil", SafeCol(row, "Per_Tahsil"));
// //                         cmdAddr.Parameters.AddWithValue("@cor_Address", SafeCol(row, "Cor_Address"));
// //                         cmdAddr.Parameters.AddWithValue("@cor_Post", SafeCol(row, "Cor_Post"));
// //                         cmdAddr.Parameters.AddWithValue("@cor_PinCode", SafeCol(row, "Cor_PinCode"));
// //                         cmdAddr.Parameters.AddWithValue("@cor_City", GetIntSafe(row, "Cor_City"));
// //                         cmdAddr.Parameters.AddWithValue("@cor_State", GetIntSafe(row, "Cor_State"));
// //                         cmdAddr.Parameters.AddWithValue("@cor_Country", GetIntSafe(row, "Cor_Country"));
// //                         cmdAddr.Parameters.AddWithValue("@cor_Thana", SafeCol(row, "Cor_Thana"));
// //                         cmdAddr.Parameters.AddWithValue("@cor_Tahsil", SafeCol(row, "Cor_Tahsil"));
// //                         cmdAddr.ExecuteNonQuery();

// //                         SqlCommand cmdAdmNo = new SqlCommand("SELECT ISNULL(MAX(AdmissionID),0)+1 FROM AdmissionDetails", con);
// //                         int nextNum = Convert.ToInt32(cmdAdmNo.ExecuteScalar());
// //                         string admNo = "ADM/" + schoolId.ToString("D3") + "/01/" + nextNum.ToString("D6");

// //                         SqlCommand cmdAdm = new SqlCommand(@"INSERT INTO AdmissionDetails (AdmissionNumber, SchoolID, StudentID, Session, Class, Section, House, Status, EnteredBy, EnteredDate) VALUES (@AdmissionNumber, @SchoolID, @StudentID, @Session, @Class, @Section, @House, 1, @EnteredBy, GETDATE())", con);
// //                         cmdAdm.Parameters.AddWithValue("@AdmissionNumber", admNo);
// //                         cmdAdm.Parameters.AddWithValue("@SchoolID", schoolId);
// //                         cmdAdm.Parameters.AddWithValue("@StudentID", newStudentId);
// //                         cmdAdm.Parameters.AddWithValue("@Session", SafeCol(row, "Session"));
// //                         cmdAdm.Parameters.AddWithValue("@Class", SafeCol(row, "Class"));
// //                         cmdAdm.Parameters.AddWithValue("@Section", SafeCol(row, "Section"));
// //                         cmdAdm.Parameters.AddWithValue("@House", SafeCol(row, "House"));
// //                         cmdAdm.Parameters.AddWithValue("@EnteredBy", userid);
// //                         cmdAdm.ExecuteNonQuery();
// //                         importedCount++;
// //                     }

// //                     SqlCommand cmdClear = new SqlCommand("DELETE FROM AdmissionDetailsMaster WHERE EnteredBy = @EnteredBy AND SchoolID = @SchoolId", con);
// //                     cmdClear.Parameters.AddWithValue("@EnteredBy", userid);
// //                     cmdClear.Parameters.AddWithValue("@SchoolId", schoolId);
// //                     cmdClear.ExecuteNonQuery();

// //                     return new { success = importedCount > 0, message = "Record insert successfully", count = importedCount };
// //                 }
// //             }
// //             catch (Exception ex)
// //             {
// //                 return new { success = false, message = ex.Message };
// //             }
// //         }

// //         public int saveAction(int id, string mode)
// //         {
// //             int Result;
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {
// //                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@Id", id);
// //                     cmd.Parameters.AddWithValue("@optMode", mode);
// //                     SqlParameter outputParam = cmd.Parameters.Add("@result", SqlDbType.Int);
// //                     outputParam.Direction = ParameterDirection.Output;
// //                     con.Open();
// //                     cmd.ExecuteNonQuery();
// //                     con.Close();
// //                     Result = Convert.ToInt32(outputParam.Value);
// //                 }
// //             }
// //             catch (Exception ex) { Result = 0; }
// //             return Result;
// //         }

// //         public DataTable loadsectionbind(int SchoolID, string AdmOrder, int AdmSession, int Aclass, int Asection)
// //         {
// //             DataTable dt = new DataTable();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {
// //                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@schoolID", SchoolID);
// //                     cmd.Parameters.AddWithValue("@orderby", AdmOrder);
// //                     cmd.Parameters.AddWithValue("@Session", AdmSession);
// //                     cmd.Parameters.AddWithValue("@class", Aclass);
// //                     cmd.Parameters.AddWithValue("@section", Asection);
// //                     cmd.Parameters.AddWithValue("@optMode", "RollNumberbind");
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex) { }
// //             return dt;
// //         }

// //         public DataTable loadbulksection(int AdmSession, int Aclass, int Asection, int Schoolid)
// //         {
// //             DataTable dt = new DataTable();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {
// //                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@Session", AdmSession);
// //                     cmd.Parameters.AddWithValue("@class", Aclass);
// //                     cmd.Parameters.AddWithValue("@section", Asection);
// //                     cmd.Parameters.AddWithValue("@optMode", "BulkSectionBind");
// //                     cmd.Parameters.AddWithValue("@SchoolId", Schoolid);
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {
// //             }
// //             return dt;
// //         }

// //         public int Save_RollNo(DataTable dt, int SchoolID)
// //         {
// //             int x = 0;
// //             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //             {
// //                 try
// //                 {
// //                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@studentWithRollNo", dt);
// //                     cmd.Parameters.AddWithValue("@SchoolId", SchoolID);
// //                     cmd.Parameters.AddWithValue("@optMode", "Save_RollNo");
// //                     cmd.Parameters.Add("@result", SqlDbType.Int);
// //                     cmd.Parameters["@result"].Direction = ParameterDirection.Output;
// //                     con.Open();
// //                     cmd.ExecuteNonQuery();
// //                     x = Convert.ToInt32(cmd.Parameters["@result"].Value);
// //                 }
// //                 catch (Exception ex) { x = 0; }
// //                 return x;
// //             }
// //         }

// //         public DataTable loadSectionData(int SchoolID, string FSession, int Stream, int Aclass)
// //         {
// //             DataTable dt = new DataTable();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {
// //                     SqlCommand cmd = new SqlCommand("sp_SectionAllotment", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@schoolID", SchoolID);
// //                     cmd.Parameters.AddWithValue("@SessionID", FSession);
// //                     cmd.Parameters.AddWithValue("@streamId", Stream);
// //                     cmd.Parameters.AddWithValue("@classId", Aclass);
// //                     cmd.Parameters.AddWithValue("@optMode", "sectionAllotMent");
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex) { }
// //             return dt;
// //         }

// //         public DataSet loadSectionDataGenderWise(int SchoolID, string FSession, int Stream, int Aclass, string gender)
// //         {
// //             DataSet dt = new DataSet();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {
// //                     SqlCommand cmd = new SqlCommand("sp_SectionAllotment", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@schoolID", SchoolID);
// //                     cmd.Parameters.AddWithValue("@SessionID", FSession);
// //                     cmd.Parameters.AddWithValue("@streamId", Stream);
// //                     cmd.Parameters.AddWithValue("@classId", Aclass);
// //                     cmd.Parameters.AddWithValue("@gender", gender);
// //                     cmd.Parameters.AddWithValue("@optMode", "loadSectionDataGenderWise");
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex) { }
// //             return dt;
// //         }

// //         public int saveStudentData(int SectionId, string StudentIds, int Schoolid)
// //         {
// //             int result = -1;
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {
// //                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@section", SectionId);
// //                     cmd.Parameters.AddWithValue("@studentIds", StudentIds);
// //                     cmd.Parameters.AddWithValue("@SchoolId", Schoolid);
// //                     cmd.Parameters.AddWithValue("@optMode", "UpdateSectionchange");
// //                     cmd.Parameters.Add("@Result", SqlDbType.Int);
// //                     cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
// //                     con.Open();
// //                     cmd.ExecuteNonQuery();
// //                     result = Convert.ToInt32(cmd.Parameters["@Result"].Value);
// //                 }
// //             }
// //             catch (Exception ex)
// //             {

// //             }
// //             return result;
// //         }

// //         public DataTable sessionWiseStream(int id)
// //         {
// //             DataTable dt = new DataTable();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {


// //                     SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@sessionId", id);
// //                     cmd.Parameters.AddWithValue("@mode", "getSessionWiseStream");
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {

// //             }
// //             return dt;
// //         }



// //         public DataTable classWiseSection(int id)
// //         {
// //             DataTable dt = new DataTable();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {


// //                     SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@ClassId", id);
// //                     cmd.Parameters.AddWithValue("@mode", "getClassWiseSection");
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {

// //             }
// //             return dt;
// //         }

// //         public DataTable FilterManualPromotion(int SchoolID, int MSession, int MStream, int Mclass, int Msection)
// //         {
// //             DataTable dt = new DataTable();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {


// //                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@SchoolID", SchoolID);
// //                     cmd.Parameters.AddWithValue("@Session", MSession);
// //                     cmd.Parameters.AddWithValue("@Stream", MStream);
// //                     cmd.Parameters.AddWithValue("@class", Mclass);
// //                     cmd.Parameters.AddWithValue("@section", Msection);
// //                     cmd.Parameters.AddWithValue("@optMode", "FilterManualPromotion");
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {

// //             }
// //             return dt;
// //         }

// //         public DataSet AdmFilter(string StudentType, int FSession, int FStream, int Fclass, int Fsection, int FAdmissionCategory, int FStatus, string startDate, string endDate, int Schoolid, string userid, string selectedColumns)
// //         {
// //             DataSet dt = new DataSet();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {


// //                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     //cmd.Parameters.AddWithValue("@StudentType", StudentType);
// //                     cmd.Parameters.AddWithValue("@Session", FSession);
// //                     //cmd.Parameters.AddWithValue("@Wing", FWing);
// //                     cmd.Parameters.AddWithValue("@class", Fclass);
// //                     cmd.Parameters.AddWithValue("@section", Fsection);
// //                     cmd.Parameters.AddWithValue("@Stream", FStream);
// //                     cmd.Parameters.AddWithValue("@AdmCategory", FAdmissionCategory);
// //                     cmd.Parameters.AddWithValue("@Schoolid", Schoolid);
// //                     cmd.Parameters.AddWithValue("@Status", FStatus);
// //                     cmd.Parameters.AddWithValue("@selectedColumns", selectedColumns);
// //                     cmd.Parameters.AddWithValue("@userid", userid);

// //                     if (startDate == null && endDate == null)
// //                     {
// //                         cmd.Parameters.AddWithValue("@StartDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
// //                         cmd.Parameters.AddWithValue("@EndDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
// //                     }
// //                     else if (startDate != null && endDate == null)
// //                     {
// //                         cmd.Parameters.AddWithValue("@EndDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
// //                         cmd.Parameters.AddWithValue("@StartDate", Convert.ToDateTime(startDate, ci).Date);

// //                     }
// //                     else if (startDate == null && endDate != null)
// //                     {
// //                         cmd.Parameters.AddWithValue("@StartDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
// //                         cmd.Parameters.AddWithValue("@EndDate", Convert.ToDateTime(endDate, ci).Date);

// //                     }
// //                     else
// //                     {
// //                         cmd.Parameters.AddWithValue("@StartDate", Convert.ToDateTime(startDate, ci).Date);
// //                         cmd.Parameters.AddWithValue("@EndDate", Convert.ToDateTime(endDate, ci).Date);
// //                     }
// //                     cmd.Parameters.AddWithValue("@optMode", "AdmFilter");
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {

// //             }
// //             return dt;
// //         }


// //         public int StudentPromote(string admID, string Status, int SessionTo, int StreamTo, int classTo, string userid, int SchoolID)
// //         {
// //             int Result = -1;
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {


// //                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@StudentIds", admID);
// //                     cmd.Parameters.AddWithValue("@SchoolId", SchoolID);
// //                     cmd.Parameters.AddWithValue("@Session", SessionTo);
// //                     cmd.Parameters.AddWithValue("@Stream", StreamTo);
// //                     cmd.Parameters.AddWithValue("@Class", classTo);
// //                     cmd.Parameters.AddWithValue("@PromotionStatus", Status);
// //                     cmd.Parameters.AddWithValue("@EnteredBy", userid);
// //                     cmd.Parameters.AddWithValue("@optMode", "PromoteStudent");
// //                     con.Open();

// //                     con.Close();
// //                     cmd.Parameters.Add("@result", SqlDbType.Int);
// //                     cmd.Parameters["@result"].Direction = ParameterDirection.Output;
// //                     con.Open();
// //                     cmd.ExecuteNonQuery();

// //                     Result = Convert.ToInt32(cmd.Parameters["@result"].Value);
// //                 }
// //             }
// //             catch (Exception ex)
// //             {
// //                 return Result;
// //             }
// //             return Result;
// //         }

// //         public DataTable loadPromoteGrid(int SchoolID)
// //         {
// //             DataTable dt = new DataTable();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {


// //                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@SchoolID", SchoolID);
// //                     cmd.Parameters.AddWithValue("@optMode", "LoadPromateGrid");
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {

// //             }
// //             return dt;
// //         }

// //         public int CheckAdmNo(int SchoolID, string StudentADM)
// //         {
// //             int result = 0;
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {
// //                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);

// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@SchoolID", SchoolID);
// //                     cmd.Parameters.AddWithValue("@AdmissionNo", StudentADM);
// //                     cmd.Parameters.AddWithValue("@optmode", "CheckAdmNo");
// //                     SqlParameter outputParam2 = cmd.Parameters.Add("@Result", SqlDbType.Int);
// //                     outputParam2.Direction = ParameterDirection.Output;
// //                     con.Open();
// //                     cmd.ExecuteNonQuery();
// //                     con.Close();
// //                     result = Convert.ToInt32(outputParam2.Value);

// //                 }
// //             }
// //             catch (Exception ex)
// //             {
// //             }
// //             return result;
// //         }
// //         public int UpdateStudentPhoto(int SchoolID, string StudentADM, string amazoneURL)
// //         {
// //             int result = 0;
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {
// //                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);

// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@SchoolID", SchoolID);
// //                     cmd.Parameters.AddWithValue("@AdmissionNo", StudentADM);
// //                     cmd.Parameters.AddWithValue("@studentPhoto", amazoneURL);
// //                     cmd.Parameters.AddWithValue("@optmode", "UpdateStudentPhoto");
// //                     SqlParameter outputParam2 = cmd.Parameters.Add("@Result", SqlDbType.Int);
// //                     outputParam2.Direction = ParameterDirection.Output;
// //                     con.Open();
// //                     cmd.ExecuteNonQuery();
// //                     con.Close();
// //                     result = Convert.ToInt32(outputParam2.Value);

// //                 }
// //             }
// //             catch (Exception ex)
// //             {
// //             }
// //             return result;
// //         }

// //         public DataTable loadStudentDropList(int classId, int sessionID, int sectionID, int Schoolid)
// //         {
// //             DataTable dt = new DataTable();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {


// //                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@Session", sessionID);
// //                     cmd.Parameters.AddWithValue("@class", classId);
// //                     cmd.Parameters.AddWithValue("@section", sectionID);
// //                     cmd.Parameters.AddWithValue("@optMode", "loadStudentDropList");
// //                     cmd.Parameters.AddWithValue("@SchoolId", Schoolid);
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {

// //             }
// //             return dt;
// //         }

// //         public DataTable GetFilteredStudent(int Schoolid, string term)
// //         {
// //             DataTable dt = new DataTable();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {


// //                     SqlCommand cmd = new SqlCommand("Sp_TC", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@Schoolid", Schoolid);
// //                     cmd.Parameters.AddWithValue("@term", term);
// //                     cmd.Parameters.AddWithValue("@optMode", "loadStudentDropList");
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {

// //             }
// //             return dt;
// //         }

// //         public void saveTcRequest(TcRequest tc, int Schoolid, string userid, string mode, out int ResultCaller, out string msgOutCaller)
// //         {
// //             int result = -1;
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {
// //                     SqlCommand cmd = new SqlCommand("Tc_Crud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@ClassId", tc.Fclass);
// //                     cmd.Parameters.AddWithValue("@SessionId", tc.FSession);
// //                     cmd.Parameters.AddWithValue("@SectionId", tc.Fsection);
// //                     cmd.Parameters.AddWithValue("@StudentStatus", tc.StudentStatus);
// //                     cmd.Parameters.AddWithValue("@Tcrequest", tc.Tcrequest);
// //                     cmd.Parameters.AddWithValue("@StudentId", tc.StudentId);
// //                     cmd.Parameters.AddWithValue("@RequestBy", tc.RequestBy);
// //                     cmd.Parameters.AddWithValue("@Reason", tc.Reason);
// //                     cmd.Parameters.AddWithValue("@File", tc.TcRequestFile);
// //                     cmd.Parameters.AddWithValue("@SchoolId", Schoolid);
// //                     if (mode == "Create")
// //                         cmd.Parameters.AddWithValue("@EnteredBy", userid);
// //                     else
// //                         cmd.Parameters.AddWithValue("@ModifyBy", userid);
// //                     cmd.Parameters.AddWithValue("@Mode", mode);
// //                     //cmd.Parameters.Add("@Result", SqlDbType.Int);
// //                     //cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
// //                     //con.Open();
// //                     //cmd.ExecuteNonQuery();
// //                     //result = Convert.ToInt32(cmd.Parameters["@Result"].Value);


// //                     cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
// //                     cmd.Parameters.Add("@result", SqlDbType.Int);


// //                     cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
// //                     cmd.Parameters["@result"].Direction = ParameterDirection.Output;
// //                     con.Open();
// //                     cmd.ExecuteNonQuery();
// //                     msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();

// //                     ResultCaller = Convert.ToInt32(cmd.Parameters["@result"].Value);
// //                 }
// //             }
// //             catch (Exception ex)
// //             {
// //                 ResultCaller = -1;
// //                 msgOutCaller = "";
// //             }
// //             //return result;
// //         }


// //         public DataTable loadTCRequestedData(int Schoolid)
// //         {
// //             DataTable dt = new DataTable();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {


// //                     SqlCommand cmd = new SqlCommand("Tc_Crud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@Mode", "gridTcMaster");
// //                     cmd.Parameters.AddWithValue("@SchoolId", Schoolid);
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {

// //             }
// //             return dt;
// //         }

// //         public DataTable TCRequestFilter(int FSession, int Fclass, int Fsection, string TCStatus, string RequestBy, int Reason, string RequestType, int SchoolID)
// //         {
// //             DataTable dt = new DataTable();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {


// //                     SqlCommand cmd = new SqlCommand("Tc_Crud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@SchoolID", SchoolID);
// //                     cmd.Parameters.AddWithValue("@SessionId", FSession);
// //                     cmd.Parameters.AddWithValue("@ClassId", Fclass);
// //                     cmd.Parameters.AddWithValue("@SectionId", Fsection);
// //                     cmd.Parameters.AddWithValue("@TCStatus", TCStatus);
// //                     cmd.Parameters.AddWithValue("@RequestBy", RequestBy);
// //                     cmd.Parameters.AddWithValue("@Reason", Reason);
// //                     cmd.Parameters.AddWithValue("@Tcrequest", RequestType);
// //                     cmd.Parameters.AddWithValue("@Mode", "TCRequestFilter");
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {

// //             }
// //             return dt;
// //         }

// //         public TCApproval TCApproval(int id)
// //         {
// //             TCApproval detail = new TCApproval();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {


// //                     SqlCommand cmd = new SqlCommand("Tc_Crud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@Mode", "TCApprovalData");
// //                     cmd.Parameters.AddWithValue("@TcId", id);
// //                     con.Open();
// //                     SqlDataReader row = cmd.ExecuteReader();
// //                     if (row.HasRows)
// //                     {
// //                         while (row.Read())
// //                         {
// //                             detail.TcId = Convert.ToInt32(row["ID"]);
// //                             detail.FSession = Convert.ToString(row["SessionName"]);
// //                             detail.Fclass = Convert.ToString(row["ClassName"]);
// //                             detail.Fsection = Convert.ToString(row["SectionName"]);
// //                             detail.StudentName = Convert.ToString(row["StudentName"]);
// //                             detail.FatherName = Convert.ToString(row["FatherName"]);
// //                             detail.RequestBy = Convert.ToString(row["RequestBy"]);
// //                             detail.Reason = Convert.ToString(row["Reason"]);
// //                             detail.Tcrequest = Convert.ToString(row["TcRequest"]);
// //                         }
// //                     }
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {
// //                 return detail;
// //             }
// //             return detail;
// //         }

// //         public void TCApprovalStatus(int TCID, string Remarks, string Status, string userid, out int ResultCaller)
// //         {
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {


// //                     SqlCommand cmd = new SqlCommand("Tc_Crud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;

// //                     cmd.Parameters.AddWithValue("@TCID", TCID);
// //                     cmd.Parameters.AddWithValue("@Remark", Remarks);
// //                     cmd.Parameters.AddWithValue("@TCStatus", Status);
// //                     cmd.Parameters.AddWithValue("@ModifyBy", userid);
// //                     cmd.Parameters.AddWithValue("@Mode", "TCApprovalStatus");
// //                     cmd.Parameters.Add("@Result", SqlDbType.Int);
// //                     cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
// //                     con.Open();
// //                     cmd.ExecuteNonQuery();
// //                     ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
// //                 }
// //             }
// //             catch (Exception ex)
// //             {
// //                 ResultCaller = -1;
// //             }
// //         }

// //         public TCRequestDownload TCRequestdownload(int id)
// //         {
// //             TCRequestDownload detail = new TCRequestDownload();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {


// //                     SqlCommand cmd = new SqlCommand("Tc_Crud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@Mode", "DownloadTCRequestData");
// //                     cmd.Parameters.AddWithValue("@TcId", id);
// //                     con.Open();
// //                     SqlDataReader row = cmd.ExecuteReader();
// //                     if (row.HasRows)
// //                     {
// //                         while (row.Read())
// //                         {
// //                             detail.SchoolLogo = Convert.ToString(row["schoolLogo"]);
// //                             detail.ID = Convert.ToInt32(row["ID"]);
// //                             detail.SchoolName = Convert.ToString(row["SchoolName"]);
// //                             detail.SchoolAddress1 = Convert.ToString(row["SchoolAddress1"]);
// //                             detail.SchoolAddress2 = Convert.ToString(row["SchoolAddress2"]);
// //                             detail.scity = Convert.ToString(row["SCityName"]);
// //                             detail.sstate = Convert.ToString(row["SStateName"]);
// //                             detail.scountry = Convert.ToString(row["SCountry"]);
// //                             detail.ContactNo = Convert.ToString(row["SContactNo"]);
// //                             detail.Email = Convert.ToString(row["SEmail"]);

// //                             detail.StudentName = Convert.ToString(row["StudentName"]);
// //                             detail.FatherName = Convert.ToString(row["FatherName"]);
// //                             detail.FSession = Convert.ToString(row["SessionName"]);
// //                             detail.Fclass = Convert.ToString(row["ClassName"]);
// //                             detail.Fsection = Convert.ToString(row["SectionName"]);
// //                             detail.StudentStatus = Convert.ToString(row["StudentStatus"]);
// //                             detail.TcRequestFile = Convert.ToString(row["FileURL"]);
// //                             detail.Reason = Convert.ToString(row["Reason"]);
// //                             detail.Status = Convert.ToString(row["Status"]);
// //                             detail.Tcrequest = Convert.ToString(row["TcRequest"]);
// //                             detail.RequestBy = Convert.ToString(row["RequestBy"]);
// //                             detail.Remark = Convert.ToString(row["Remark"]);

// //                         }
// //                     }
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {
// //                 return detail;
// //             }
// //             return detail;
// //         }

// //         public List<SelectListItem> GetDropdownList(string action)
// //         {
// //             List<SelectListItem> list = new();

// //             using SqlConnection con = new SqlConnection(
// //                 GetConnection().GetSection("ConnectionStrings")
// //                 .GetSection("DefaultConnection").Value);

// //             using SqlCommand cmd = new SqlCommand("SP_StudentGatePassCrud", con);
// //             cmd.CommandType = CommandType.StoredProcedure;
// //             cmd.Parameters.AddWithValue("@Action", action);

// //             con.Open();
// //             using SqlDataReader dr = cmd.ExecuteReader();

// //             while (dr.Read())
// //             {
// //                 list.Add(new SelectListItem
// //                 {
// //                     Value = dr[0].ToString(),
// //                     Text = dr[1].ToString()
// //                 });
// //             }

// //             return list;
// //         }

// //         public DataTable getStudentList(int classId, int sectionId)
// //         {
// //             DataTable dt = new DataTable();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {

// //                     SqlCommand cmd = new SqlCommand("SP_StudentGatePassCrud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@ClassId", classId);
// //                     cmd.Parameters.AddWithValue("@SectionId", sectionId);
// //                     cmd.Parameters.AddWithValue("@Action", "GetStudentsList");
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {

// //             }
// //             return dt;
// //         }



// //         public DataTable AutoSearchStudent(string term)
// //         {
// //             DataTable dt = new DataTable();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {
// //                     SqlCommand cmd = new SqlCommand("SP_StudentGatePassCrud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@SearchText", term);
// //                     cmd.Parameters.AddWithValue("@Action", "AutoSearchStudent");
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {

// //             }
// //             return dt;
// //         }

// //         public DataTable AutoSearchIssuedBy(string term)
// //         {
// //             DataTable dt = new DataTable();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {
// //                     SqlCommand cmd = new SqlCommand("SP_StudentGatePassCrud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@SearchText", term);
// //                     cmd.Parameters.AddWithValue("@Action", "AutoSearchIssuedBy");
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {

// //             }
// //             return dt;
// //         }

// //         public int SaveGatePassDetails(StudentGatePass obj, string studentDetailsJSON, string action)
// //         {
// //             try
// //             {
// //                 using SqlConnection con = new SqlConnection(
// //                     GetConnection().GetSection("ConnectionStrings")
// //                                    .GetSection("DefaultConnection").Value);

// //                 using SqlCommand cmd = new SqlCommand("SP_StudentGatePassCrud", con);
// //                 cmd.CommandType = CommandType.StoredProcedure;

// //                 cmd.Parameters.Add("@GatePassId", SqlDbType.Int).Value = obj.GatePassId;
// //                 cmd.Parameters.Add("@IssueMode", SqlDbType.NVarChar, 10).Value = obj.IssueMode ?? (object)DBNull.Value;
// //                 cmd.Parameters.Add("@StudentDetailsJson", SqlDbType.NVarChar).Value = studentDetailsJSON;
// //                 cmd.Parameters.Add("@Reason", SqlDbType.NVarChar, 250).Value = obj.Reason ?? (object)DBNull.Value;
// //                 cmd.Parameters.Add("@OutTime", SqlDbType.Time).Value = obj.OutTime ?? (object)DBNull.Value;
// //                 cmd.Parameters.Add("@IssuedBy", SqlDbType.NVarChar, 100).Value = obj.IssuedBy ?? (object)DBNull.Value;
// //                 cmd.Parameters.Add("@WhoCame", SqlDbType.NVarChar, 20).Value = obj.WhoCame ?? (object)DBNull.Value;
// //                 cmd.Parameters.Add("@SendSmsFather", SqlDbType.Bit).Value = obj.SendSmsFather;
// //                 cmd.Parameters.Add("@SendSmsMother", SqlDbType.Bit).Value = obj.SendSmsMother;
// //                 cmd.Parameters.Add("@SearchStuName", SqlDbType.NVarChar, 250).Value = obj.SearchStudentName ?? (object)DBNull.Value;
// //                 cmd.Parameters.Add("@SearchStuAdmNo", SqlDbType.NVarChar, 250).Value = obj.SearchAdmissionNumber ?? (object)DBNull.Value;
// //                 cmd.Parameters.Add("@SearchIssuedBy", SqlDbType.NVarChar, 250).Value = obj.SearchEmpName ?? (object)DBNull.Value;
// //                 cmd.Parameters.Add("@SearchStudentClassId", SqlDbType.Int).Value = obj.SearchStudentClassId;
// //                 cmd.Parameters.Add("@OtherName", SqlDbType.NVarChar, 250).Value = obj.OtherName ?? (object)DBNull.Value;
// //                 cmd.Parameters.Add("@OtherMobileNo", SqlDbType.NVarChar, 250).Value = obj.OtherMobileNo ?? (object)DBNull.Value;
// //                 cmd.Parameters.Add("@WhoCameBulk", SqlDbType.NVarChar, 250).Value = obj.WhoCameForBulk ?? (object)DBNull.Value;
// //                 cmd.Parameters.Add("@EnteredBy", SqlDbType.NVarChar, 100).Value = obj.EnteredBy;
// //                 cmd.Parameters.Add("@Action", SqlDbType.NVarChar, 20).Value = action;

// //                 cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;
// //                 cmd.Parameters.Add("@msgOut", SqlDbType.NVarChar, 250).Direction = ParameterDirection.Output;
// //                 con.Open();
// //                 cmd.ExecuteNonQuery();
// //                 con.Close();
// //                 return Convert.ToInt32(cmd.Parameters["@Result"].Value);
// //             }
// //             catch (Exception)
// //             {
// //                 return -1;
// //             }
// //         }

// //         public DataTable getStudentGatePassDetails()
// //         {
// //             DataTable dt = new DataTable();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {
// //                     SqlCommand cmd = new SqlCommand("SP_StudentGatePassCrud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@Action", "GatePassGrid");
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {

// //             }
// //             return dt;
// //         }
// //         public StudentGatePass GetGatePassDetailById(int gatePassId)
// //         {
// //             StudentGatePass model = new StudentGatePass();
// //             model.BulkStudents = new List<BulkStudentGatePass>();

// //             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //             {
// //                 using (SqlCommand cmd = new SqlCommand("SP_StudentGatePassCrud", con))
// //                 {
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@Action", "GetGatePassById");
// //                     cmd.Parameters.AddWithValue("@GatePassId", gatePassId);

// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     DataSet ds = new DataSet();

// //                     con.Open();
// //                     da.Fill(ds);
// //                     con.Close();

// //                     if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
// //                     {
// //                         DataRow r = ds.Tables[0].Rows[0];

// //                         model.GatePassId = r["GatePassId"] == DBNull.Value
// //                         ? 0
// //                             : Convert.ToInt32(r["GatePassId"]);

// //                         model.IssueMode = r["IssueMode"] == DBNull.Value
// //                             ? string.Empty
// //                             : r["IssueMode"].ToString();

// //                         model.Reason = r["Reason"] == DBNull.Value
// //                             ? string.Empty
// //                             : r["Reason"].ToString();

// //                         model.IssuedBy = r["IssuedBy"] == DBNull.Value
// //                             ? string.Empty
// //                             : r["IssuedBy"].ToString();

// //                         model.WhoCame = r["WhoCame"] == DBNull.Value
// //                             ? string.Empty
// //                             : r["WhoCame"].ToString();

// //                         model.OtherName = r["OtherName"] == DBNull.Value
// //                             ? string.Empty
// //                             : r["OtherName"].ToString();

// //                         model.OtherMobileNo = r["OtherMobileNo"] == DBNull.Value
// //                             ? string.Empty
// //                             : r["OtherMobileNo"].ToString();

// //                         model.GatePassNumber = r["GatePassNumber"] == DBNull.Value
// //                             ? string.Empty
// //                             : r["GatePassNumber"].ToString();
// //                         model.WhoCameForBulk = r["WhoCameBulk"] == DBNull.Value
// //                             ? string.Empty
// //                             : r["WhoCameBulk"].ToString();

// //                         model.OutTime = r["OutTime"] == DBNull.Value
// //                             ? (TimeSpan?)null
// //                             : (TimeSpan)r["OutTime"];

// //                         model.SendSmsFather = r["SendSmsFather"] == DBNull.Value
// //                             ? false
// //                             : Convert.ToBoolean(r["SendSmsFather"]);

// //                         model.SendSmsMother = r["SendSmsMother"] == DBNull.Value
// //                             ? false
// //                             : Convert.ToBoolean(r["SendSmsMother"]);

// //                         if (model.IssueMode == "Single")
// //                         {
// //                             model.StudentName = r["SearchStudentName"] == DBNull.Value
// //                                 ? string.Empty
// //                                 : r["SearchStudentName"].ToString();

// //                             model.SearchStudentClassId = r["SearchStudentClassId"] == DBNull.Value
// //                                 ? 0
// //                                 : Convert.ToInt32(r["SearchStudentClassId"]);

// //                             model.SearchStudentClassName = r["SearchStudentClassName"] == DBNull.Value
// //                                 ? string.Empty
// //                                 : r["SearchStudentClassName"].ToString();

// //                         }

// //                     }

// //                     if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
// //                     {
// //                         model.ClassId = ds.Tables[1].Rows[0]["ClassName"] == DBNull.Value
// //                                         ? 0
// //                                         : Convert.ToInt32(ds.Tables[1].Rows[0]["ClassId"]);

// //                         model.SectionId = ds.Tables[1].Rows[0]["SectionId"] == DBNull.Value
// //                                         ? 0
// //                                         : Convert.ToInt32(ds.Tables[1].Rows[0]["SectionId"]);

// //                         model.StudentClassName = ds.Tables[1].Rows[0]["ClassName"] == DBNull.Value
// //                             ? string.Empty
// //                             : ds.Tables[1].Rows[0]["ClassName"].ToString();


// //                         foreach (DataRow r in ds.Tables[1].Rows)
// //                         {
// //                             model.BulkStudents.Add(new BulkStudentGatePass
// //                             {
// //                                 StudentId = r["StudentId"] == DBNull.Value ? 0 : Convert.ToInt32(r["StudentId"]),
// //                                 StudentName = r["StudentName"]?.ToString(),
// //                                 AdmissionNumber = r["AdmissionNumber"]?.ToString(),
// //                                 ClassId = model.ClassId,
// //                                 SectionId = model.SectionId,
// //                                 IsSelected = true
// //                             });
// //                         }

// //                     }

// //                 }
// //             }
// //             return model;
// //         }

// //         public void deleteStudentGatePass(int id, out int ResultCaller, string userId)
// //         {
// //             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //             {
// //                 SqlCommand cmd = new SqlCommand("SP_StudentGatePassCrud", con);
// //                 cmd.CommandType = CommandType.StoredProcedure;

// //                 cmd.Parameters.AddWithValue("@GatePassId", id);
// //                 cmd.Parameters.AddWithValue("@Action", "Delete");
// //                 cmd.Parameters.AddWithValue("@EnteredBy", userId);
// //                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
// //                 cmd.Parameters.Add("@Result", SqlDbType.Int);
// //                 cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
// //                 cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
// //                 con.Open();
// //                 cmd.ExecuteNonQuery();
// //                 ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
// //             }
// //         }

// //         public DataTable geAdmDocumentUpload(int id)
// //         {
// //             DataTable dt = new DataTable();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))

// //                 {
// //                     SqlCommand cmd = new SqlCommand("Registration_Crud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@ID", id);
// //                     cmd.Parameters.AddWithValue("@optMode", "geAdmDocumentUpload");
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {

// //             }
// //             return dt;
// //         }


// //         public AdmDocumentShow AdmDocumentShow(int id)
// //         {
// //             AdmDocumentShow detail = new AdmDocumentShow();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {


// //                     SqlCommand cmd = new SqlCommand("Registration_Crud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@optMode", "getFollowupAdm");
// //                     cmd.Parameters.AddWithValue("@ID", id);
// //                     con.Open();
// //                     SqlDataReader row = cmd.ExecuteReader();
// //                     if (row.HasRows)
// //                     {
// //                         while (row.Read())
// //                         {
// //                             detail.RegID = Convert.ToInt32(row["RegID"]);
// //                             detail.AdmID = Convert.ToInt32(row["AdmID"]);
// //                             detail.AdmNo = Convert.ToString(row["AdmissionNumber"]);
// //                             detail.AdmissionCategory = Convert.ToString(row["AdmissionCategory"]);
// //                             detail.StudentName = Convert.ToString(row["StudentName"]);
// //                             detail.DOB = Convert.ToString(row["DOB"]);

// //                             // detail.RegType = Convert.ToString(row["Type"]);
// //                             detail.StudentName = Convert.ToString(row["StudentName"]);
// //                             detail.DOB = Convert.ToString(row["DOB"]);
// //                             detail.FName = Convert.ToString(row["FName"]);
// //                             detail.FNumber = Convert.ToString(row["F_ContactNo"]);
// //                             detail.FEmail = Convert.ToString(row["F_Email"]);
// //                             detail.MEmail = Convert.ToString(row["M_Email"]);

// //                         }
// //                     }
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {
// //                 return detail;
// //             }
// //             return detail;
// //         }

// //         public DataSet GetFullAdmissionData(int id)
// //         {
// //             DataSet ds = new DataSet();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {
// //                     string sql = @"
// //                         SELECT
// //                             a.AdmissionID AS ID,
// //                             a.AdmissionNumber,
// //                             a.AdmissionDate AS AddmissionDate,
// //                             a.joiningDate AS JoiningDate,
// //                             ISNULL(c.ClassName, '') AS ClassName,
// //                             ISNULL(c.ClassSectionName, '') AS SectionName,
// //                             ISNULL(st.StreamName, '') AS StreamName,
// //                             ISNULL(sm.SessionName, '') AS SessionName,
// //                             ISNULL(ac.CategoryName, '') AS AdmCategory,
// //                             a.RollNo, a.House,
// //                             s.FirstName, s.MiddleName, s.LastName, s.DOB,
// //                             ISNULL(s.Gender, '') AS Gender,
// //                             ISNULL(rm.ReligionName, '') AS ReligionName,
// //                             s.AadharNo, s.PanNo,
// //                             ISNULL(cat.CategoryName, '') AS CategoryName,
// //                             ISNULL(sc.SubCategoryname, '') AS SubCategoryName,
// //                             s.TransportFacility,
// //                             s.RTE_Student, s.RTE_CertificateNo, s.BloodGroup,
// //                             p.FatherName,
// //                             ISNULL(ft.TitleName, '') AS FatherTitle,
// //                             ISNULL(fq.QualificationName, '') AS F_QualificationName,
// //                             ISNULL(fo.OccupationName, '') AS F_OccupationName,
// //                             ISNULL(p.F_ContactNo, '') AS F_ContactNo,
// //                             ISNULL(p.F_Email, '') AS F_Email,
// //                             p.MotherName,
// //                             ISNULL(mt.TitleName, '') AS MotherTitle,
// //                             ISNULL(mq.QualificationName, '') AS M_QualificationName,
// //                             ISNULL(mo.OccupationName, '') AS M_OccupationName,
// //                             ISNULL(p.M_ContactNo, '') AS M_ContactNo,
// //                             ISNULL(p.M_Email, '') AS M_Email,
// //                             p.GName,
// //                             ISNULL(gt.TitleName, '') AS GurTitle,
// //                             ISNULL(gq.QualificationName, '') AS G_QualificationName,
// //                             ISNULL(go2.OccupationName, '') AS G_OccupationName,
// //                             ISNULL(p.Gur_Mobile, '') AS Gur_Mobile,
// //                             ISNULL(p.Gur_Email, '') AS Gur_Email,
// //                             ISNULL(ad.per_Address, '') AS Per_Address,
// //                             ISNULL(perC.CountryName, '') AS Per_Country,
// //                             ISNULL(perS.StateName, '') AS Per_State,
// //                             ISNULL(perCi.CityName, '') AS Per_City,
// //                             ISNULL(ad.per_PinCode, '') AS Per_PinCode,
// //                             ISNULL(ad.cor_Address, '') AS Cor_Address,
// //                             ISNULL(corC.CountryName, '') AS Cor_Country,
// //                             ISNULL(corS.StateName, '') AS Cor_State,
// //                             ISNULL(corCi.CityName, '') AS Cor_City,
// //                             ISNULL(ad.cor_PinCode, '') AS Cor_PinCode
// //                         FROM AdmissionDetails a
// //                         INNER JOIN StudentDetails s ON a.StudentID = s.StudentID
// //                         LEFT JOIN ParentDetails p ON s.ParentID = p.ParentID
// //                         LEFT JOIN AddressDetails ad ON s.AddressID = ad.AddressID
// //                         LEFT JOIN Class c ON a.Class = c.classId
// //                         LEFT JOIN Stream st ON TRY_CAST(a.Stream AS INT) = st.StreamID
// //                         LEFT JOIN SessionMaster sm ON TRY_CAST(a.Session AS INT) = sm.SessionID
// //                         LEFT JOIN AdmissionCategory ac ON TRY_CAST(a.AdmissionCategory AS INT) = ac.CategoryID
// //                         LEFT JOIN ReligionMaster rm ON TRY_CAST(s.Religion AS INT) = rm.ReligionID
// //                         LEFT JOIN Category cat ON TRY_CAST(s.Category AS INT) = cat.CategoryID
// //                         LEFT JOIN SubCategory sc ON TRY_CAST(s.SubCategory AS INT) = sc.SubCategoryID
// //                         LEFT JOIN TitleMaster ft ON TRY_CAST(p.FatherTitle AS INT) = ft.TitleID
// //                         LEFT JOIN TitleMaster mt ON TRY_CAST(p.MotherTitle AS INT) = mt.TitleID
// //                         LEFT JOIN TitleMaster gt ON TRY_CAST(p.GuardianTitle AS INT) = gt.TitleID
// //                         LEFT JOIN Qualification fq ON TRY_CAST(p.F_Qualification AS INT) = fq.QualificationID
// //                         LEFT JOIN Qualification mq ON TRY_CAST(p.M_Qualification AS INT) = mq.QualificationID
// //                         LEFT JOIN Qualification gq ON TRY_CAST(p.G_Qualification AS INT) = gq.QualificationID
// //                         LEFT JOIN Occupation fo ON TRY_CAST(p.F_Occupation AS INT) = fo.OccupationID
// //                         LEFT JOIN Occupation mo ON TRY_CAST(p.M_Occupation AS INT) = mo.OccupationID
// //                         LEFT JOIN Occupation go2 ON TRY_CAST(p.G_Occupation AS INT) = go2.OccupationID
// //                         LEFT JOIN Country perC ON TRY_CAST(ad.per_Country AS INT) = perC.CountryId
// //                         LEFT JOIN State perS ON TRY_CAST(ad.per_State AS INT) = perS.StateID
// //                         LEFT JOIN City perCi ON TRY_CAST(ad.per_City AS INT) = perCi.CityID
// //                         LEFT JOIN Country corC ON TRY_CAST(ad.cor_Country AS INT) = corC.CountryId
// //                         LEFT JOIN State corS ON TRY_CAST(ad.cor_State AS INT) = corS.StateID
// //                         LEFT JOIN City corCi ON TRY_CAST(ad.cor_City AS INT) = corCi.CityID
// //                         WHERE a.AdmissionID = @id
// //                     ";
// //                     SqlCommand cmd = new SqlCommand(sql, con);
// //                     cmd.Parameters.AddWithValue("@id", id);
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(ds);
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {
// //                 System.Diagnostics.Debug.WriteLine("[GetFullAdmissionData] ERROR: " + ex.Message);
// //             }
// //             return ds;
// //         }

// //         public void SaveDocumentUpload(StudentDocument model, int documentId, string fileName, string filePath, string folderPath, string FolderFilePath, string userid, string mode, out int ResultCaller, out string msgOutCaller)
// //         {
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {
// //                     SqlCommand cmd = new SqlCommand("Registration_Crud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;

// //                     cmd.Parameters.AddWithValue("@Reg_Id", model.RegistrationId);
// //                     cmd.Parameters.AddWithValue("@StudentID", model.StudentId);
// //                     cmd.Parameters.AddWithValue("@AdmissionID", model.AdmissionID);
// //                     cmd.Parameters.AddWithValue("@DocumentID", documentId);
// //                     cmd.Parameters.AddWithValue("@FileName", fileName);
// //                     cmd.Parameters.AddWithValue("@FilePath", filePath);

// //                     cmd.Parameters.AddWithValue("@folderPath", folderPath);
// //                     cmd.Parameters.AddWithValue("@FolderFilePath", FolderFilePath);

// //                     cmd.Parameters.AddWithValue("@EnteredBy", userid);
// //                     cmd.Parameters.AddWithValue("@optMode", mode);

// //                     cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
// //                     cmd.Parameters.Add("@result", SqlDbType.Int);


// //                     cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
// //                     cmd.Parameters["@result"].Direction = ParameterDirection.Output;
// //                     con.Open();
// //                     cmd.ExecuteNonQuery();
// //                     msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();

// //                     ResultCaller = Convert.ToInt32(cmd.Parameters["@result"].Value);
// //                 }

// //             }
// //             catch (Exception ex)
// //             {
// //                 ResultCaller = 0;
// //                 msgOutCaller = "";
// //             }
// //         }
// //         public DataTable AdmDocumentDownload(int id)
// //         {
// //             DataTable dt = new DataTable();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {


// //                     SqlCommand cmd = new SqlCommand("Registration_Crud", con);
// //                     cmd.CommandType = CommandType.StoredProcedure;
// //                     cmd.Parameters.AddWithValue("@ID", id);
// //                     cmd.Parameters.AddWithValue("@optMode", "AdmDocumentDownload");
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {

// //             }            return dt;
// //         }

// //         public int DeleteAdmission(int admissionId)
// //         {
// //             int result = -1;
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {
// //                     SqlCommand cmd = new SqlCommand(@"
// //                         UPDATE AdmissionDetails SET IsActive = 0 WHERE AdmissionID = @id;
// //                         UPDATE StudentDetails SET EnqID = NULL WHERE StudentID = (SELECT StudentID FROM AdmissionDetails WHERE AdmissionID = @id);
// //                     ", con);
// //                     cmd.Parameters.AddWithValue("@id", admissionId);
// //                     con.Open();
// //                     result = cmd.ExecuteNonQuery();
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {
// //                 result = -1;
// //             }
// //             return result;
// //         }

// //         public DataTable GetClassWiseFees(int classId, int session)
// //         {
// //             DataTable dt = new DataTable();
// //             try
// //             {
// //                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
// //                 {
// //                     SqlCommand cmd = new SqlCommand(@"
// //                         SELECT d.FeeTypeId, fh.HeadName AS FeeTypeName, SUM(d.Amount) AS TotalAmount
// //                         FROM Fees_FeeStructureWizardDetail d
// //                         INNER JOIN Tbl_FeeHeadDetails fh ON fh.HeadId = d.FeeTypeId
// //                         WHERE d.IsDeleted = 0 AND d.IsActive = 1
// //                           AND d.ClassId = @classId
// //                           AND d.AcademicSessionId = @session
// //                           AND fh.HeadName LIKE '%Admission%'
// //                         GROUP BY d.FeeTypeId, fh.HeadName
// //                         ORDER BY fh.HeadName
// //                     ", con);
// //                     cmd.Parameters.AddWithValue("@classId", classId);
// //                     cmd.Parameters.AddWithValue("@session", session);
// //                     con.Open();
// //                     SqlDataAdapter da = new SqlDataAdapter(cmd);
// //                     da.Fill(dt);
// //                     con.Close();
// //                 }
// //             }
// //             catch (Exception ex)
// //             {
// //             }
// //             return dt;
// //         }
// //     }

// // }




// using Amazon.Runtime.Internal;
// using ERPSolutions.Models;
// using Microsoft.AspNetCore.Mvc.Rendering;
// using Microsoft.Data.SqlClient;
// using Microsoft.Extensions.Configuration;
// using System;
using ERPSolutions.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERPSolutions.DAL
 {
     public class StudentManagementDAL
     {
         CultureInfo ci = new CultureInfo("en-GB");
         public IConfigurationRoot GetConnection()

         {

             var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appSettings.json").Build();

             return builder;

         }

         /// <summary>Safe column read from DataRow - returns empty string if column missing or value is null.</summary>
         private string SafeCol(DataRow row, string colName)
         {
             if (!row.Table.Columns.Contains(colName)) return "";
             return row[colName]?.ToString().Trim() ?? "";
         }

         /// <summary>Safe int read from DataRow - returns 0 if value is not a valid integer.</summary>
         private int GetIntSafe(DataRow row, string colName)
         {
             string val = SafeCol(row, colName);
             int result;
             if (int.TryParse(val, out result)) return result;
             return 0;
         }

         /// <summary>
         /// Resolves a title ("Mr", "Mr.", "Mrs", or an existing TitleID number) to the matching
         /// TitleMaster.TitleID. Returns DBNull when the value is empty or cannot be matched, so the
         /// ParentDetails.Title columns only ever store numeric TitleIDs (as the rest of the app expects).
         /// </summary>
         private object ResolveTitleId(string raw, SqlConnection con)
         {
             if (string.IsNullOrWhiteSpace(raw)) return DBNull.Value;
             raw = raw.Trim();
             if (int.TryParse(raw, out int directId)) return directId;

             // Normalize both sides: lowercase and drop a trailing period ("Mr." -> "mr")
             string normalized = raw.TrimEnd('.').Trim().ToLowerInvariant();
             try
             {
                 SqlCommand cmd = new SqlCommand("SELECT TOP 1 TitleID FROM TitleMaster WHERE LOWER(RTRIM(REPLACE(TitleName, '.', ''))) = @norm OR LOWER(LTRIM(RTRIM(TitleName))) = @raw OR LOWER(TitleName) LIKE @like", con);
                 cmd.Parameters.AddWithValue("@norm", normalized);
                 cmd.Parameters.AddWithValue("@raw", raw.ToLowerInvariant());
                 cmd.Parameters.AddWithValue("@like", normalized + "%");
                 object res = cmd.ExecuteScalar();
                 if (res != null && res != DBNull.Value) return Convert.ToInt32(res);
             }
             catch { }
             return DBNull.Value;
         }

         public void Admission(StudentDetails eqb, string userid, out int ResultCaller, out string msgOutCaller, string mode)
         {
             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
             {
                 SqlCommand cmd = new SqlCommand("Admission_Crud", con);
                 cmd.CommandType = CommandType.StoredProcedure;

                 cmd.Parameters.AddWithValue("@Id", eqb.Id);
                 //cmd.Parameters.AddWithValue("@Title", eqb.Title);
                 cmd.Parameters.AddWithValue("@SchoolId", eqb.SchoolID);
                 cmd.Parameters.AddWithValue("@FirstName", eqb.FirstName);
                 cmd.Parameters.AddWithValue("@MiddleName", eqb.MiddleName);
                 cmd.Parameters.AddWithValue("@LastName", eqb.LastName);
                 cmd.Parameters.AddWithValue("@FatherTitle", eqb.FatherTitle);
                 cmd.Parameters.AddWithValue("@FatherName", eqb.FatherName);
                 cmd.Parameters.AddWithValue("@F_Qualification", eqb.FQualification);
                 cmd.Parameters.AddWithValue("@F_Occupation", eqb.FOccupation);
                 cmd.Parameters.AddWithValue("@F_ContactNo", (object)eqb.F_ContactNo ?? DBNull.Value);
                 cmd.Parameters.AddWithValue("@F_AltContactNo", (object)eqb.F_AltContactNo ?? DBNull.Value);
                 cmd.Parameters.AddWithValue("@F_Email", (object)eqb.F_Email ?? DBNull.Value);
                 cmd.Parameters.AddWithValue("@MotherTitle", eqb.MotherTitle);
                 cmd.Parameters.AddWithValue("@MotherName", eqb.MotherName);
                 cmd.Parameters.AddWithValue("@M_Qualification", eqb.MQualification);
                 cmd.Parameters.AddWithValue("@M_Occupation", eqb.MOccupation);
                 cmd.Parameters.AddWithValue("@M_ContactNo", (object)eqb.M_ContactNo ?? DBNull.Value);
                 cmd.Parameters.AddWithValue("@M_AltContactNo", (object)eqb.M_AltContactNo ?? DBNull.Value);
                 cmd.Parameters.AddWithValue("@M_Email", (object)eqb.M_Email ?? DBNull.Value);
                 cmd.Parameters.AddWithValue("@Per_Address", eqb.PAddress);
                 cmd.Parameters.AddWithValue("@Per_Post", eqb.PPost);
                 cmd.Parameters.AddWithValue("@Per_Pincode", eqb.PPincode);
                 cmd.Parameters.AddWithValue("@Per_City", eqb.PCity);
                 cmd.Parameters.AddWithValue("@Per_State", eqb.PState);
                 cmd.Parameters.AddWithValue("@Per_Country", eqb.PCountry);
                 cmd.Parameters.AddWithValue("@Per_Thana", eqb.PThana);
                 cmd.Parameters.AddWithValue("@Per_Tahsil", eqb.PTahsil);
                 cmd.Parameters.AddWithValue("@Cor_Address", eqb.CAddress);
                 cmd.Parameters.AddWithValue("@Cor_Post", eqb.CPost);
                 cmd.Parameters.AddWithValue("@Cor_Pincode", eqb.CPincode);
                 cmd.Parameters.AddWithValue("@Cor_City", eqb.CCity);
                 cmd.Parameters.AddWithValue("@Cor_State", eqb.CState);
                 cmd.Parameters.AddWithValue("@Cor_Country", eqb.CCountry);
                 cmd.Parameters.AddWithValue("@Cor_Thana", eqb.CThana);
                 cmd.Parameters.AddWithValue("@Cor_Tahsil", eqb.CTahsil);
                 cmd.Parameters.AddWithValue("@Stu_Mobile", eqb.StudendMobile);
                 cmd.Parameters.AddWithValue("@Stu_Email", eqb.StudendEmail);
                 cmd.Parameters.AddWithValue("@GurTitle", eqb.GTitle);
                 cmd.Parameters.AddWithValue("@GName", eqb.GName);
                 cmd.Parameters.AddWithValue("@G_Qualification", eqb.GQualification);
                 cmd.Parameters.AddWithValue("@G_Occupation", eqb.GOccupation);
                 cmd.Parameters.AddWithValue("@Gur_Mobile", (object)eqb.GuardianMobile ?? DBNull.Value);
                 cmd.Parameters.AddWithValue("@Gur_AltMobile", (object)eqb.GuardianAltMobile ?? DBNull.Value);
                 cmd.Parameters.AddWithValue("@Gur_Email", (object)eqb.GuardianEmail ?? DBNull.Value);
                 cmd.Parameters.AddWithValue("@AadharNo", eqb.SAadharNumber);
                 cmd.Parameters.AddWithValue("@PanNo", eqb.SPanNumber);
                 cmd.Parameters.AddWithValue("@DOB", eqb.SDOB);
                 cmd.Parameters.AddWithValue("@Gender", eqb.Gender);
                 cmd.Parameters.AddWithValue("@Category", eqb.SCategory);
                 cmd.Parameters.AddWithValue("@SubCategory", eqb.SSubCategory);
                 cmd.Parameters.AddWithValue("@Religion", eqb.SReligion);
                 //cmd.Parameters.AddWithValue("@AccountNo", eqb.BankACNumber);
                 //cmd.Parameters.AddWithValue("@AccountName", eqb.BankACName);
                 //cmd.Parameters.AddWithValue("@IFSC_Code", eqb.IFSCCode);
                 //cmd.Parameters.AddWithValue("@SchoolName", eqb.LSchoolName);
                 //cmd.Parameters.AddWithValue("@SchoolAddress", eqb.LAddress);
                 //cmd.Parameters.AddWithValue("@LastClass", eqb.LastClass);
                 //cmd.Parameters.AddWithValue("@Year", eqb.Year);
                 //cmd.Parameters.AddWithValue("@MaxMark", eqb.MaxMark);
                 //cmd.Parameters.AddWithValue("@PassMark", eqb.PassMark);
                 //cmd.Parameters.AddWithValue("@Percentage", eqb.Percentage);
                 //cmd.Parameters.AddWithValue("@Board", eqb.Board);
                 DataTable LastSchoolTable = new DataTable();
                 LastSchoolTable.Columns.Add("LSchoolName");
                 LastSchoolTable.Columns.Add("LAddress");
                 LastSchoolTable.Columns.Add("LastClassName");
                 LastSchoolTable.Columns.Add("Year");
                 LastSchoolTable.Columns.Add("MaxMark");
                 LastSchoolTable.Columns.Add("PassMark");
                 LastSchoolTable.Columns.Add("Percentage");
                 LastSchoolTable.Columns.Add("BoardName");
                 LastSchoolTable.Columns.Add("EnteredBy");
                 var charSeparator1 = ",";
                 string[] LastSchoolDetails = { };
                 if (!string.IsNullOrEmpty(eqb.LastSchoolDetails) && eqb.LastSchoolDetails.ToString() != "0")
                 {
                     LastSchoolDetails = eqb.LastSchoolDetails.Split(charSeparator1, StringSplitOptions.RemoveEmptyEntries);
                 }

                 foreach (var item in LastSchoolDetails)
                 {
                     var split = "##";
                     var studDet = item.Split(split, StringSplitOptions.RemoveEmptyEntries);
                     DataRow dr = LastSchoolTable.NewRow();
                     dr["LSchoolName"] = studDet[0];
                     dr["LAddress"] = studDet[1];
                     dr["LastClassName"] = studDet[2];
                     dr["Year"] = studDet[3];
                     dr["MaxMark"] = studDet[4];
                     dr["PassMark"] = studDet[5];
                     dr["Percentage"] = studDet[6];
                     dr["BoardName"] = studDet[7];

                     dr["EnteredBy"] = userid;
                     LastSchoolTable.Rows.Add(dr);
                 }
                 cmd.Parameters.AddWithValue("@LastSchoolTable", LastSchoolTable);

                 // Comment 25012024
                 //cmd.Parameters.AddWithValue("@BirthCertificate", eqb.BirthCertificate);
                 //cmd.Parameters.AddWithValue("@CastCertificate", eqb.CastCertificate);
                 //cmd.Parameters.AddWithValue("@TC", eqb.TC);
                 //cmd.Parameters.AddWithValue("@MarkSheet", eqb.MarkSheet);
                 //cmd.Parameters.AddWithValue("@Reg_Form", eqb.RegistrationForm);
                 //cmd.Parameters.AddWithValue("@Stu_Photo", eqb.StuPhoto);
                 //cmd.Parameters.AddWithValue("@Gur_Photo", eqb.GurPhoto);
                 //cmd.Parameters.AddWithValue("@IncomeCertificate", eqb.IncomeCertificate);
                 //cmd.Parameters.AddWithValue("@DomicileCertificate", eqb.DomicileCertificate);
                 // Comment 25012024
                 cmd.Parameters.AddWithValue("@AddmissionDate", eqb.AdmissionDate);
                 cmd.Parameters.AddWithValue("@JoiningDate", eqb.joiningDate);

                 cmd.Parameters.AddWithValue("@Session", eqb.AdmSession);
                 cmd.Parameters.AddWithValue("@Class", eqb.AClass);
                 cmd.Parameters.AddWithValue("@Section", eqb.ASection);
                 cmd.Parameters.AddWithValue("@AdmCategory", eqb.AdmissionCategory);
                 cmd.Parameters.AddWithValue("@stream", eqb.AStream);
                 cmd.Parameters.AddWithValue("@RollNo", eqb.ARollNo);
                 cmd.Parameters.AddWithValue("@House", eqb.AHouse);
                 cmd.Parameters.AddWithValue("@SelectedSubject", eqb.ASelectedSubject);
                 cmd.Parameters.AddWithValue("@TransportFacility", eqb.Transport);
                 //cmd.Parameters.AddWithValue("@SiblingName", eqb.SiblingName);
                 //cmd.Parameters.AddWithValue("@SiblingClass", eqb.SClass);
                 //cmd.Parameters.AddWithValue("@Relation", eqb.SRelation);
                 DataTable SiblingTable = new DataTable();
                 SiblingTable.Columns.Add("SiblingName");
                 SiblingTable.Columns.Add("SClassName");
                 SiblingTable.Columns.Add("SRelationName");
                 SiblingTable.Columns.Add("EnteredBy");
                 var charSeparator = ",";
                 string[] siblingDetails = { };
                 if (!string.IsNullOrEmpty(eqb.siblingID) && eqb.siblingID.ToString() != "0")
                 {
                     siblingDetails = eqb.siblingID.Split(charSeparator, StringSplitOptions.RemoveEmptyEntries);
                 }
                 foreach (var item in siblingDetails)
                 {
                     var split = "##";
                     var studDet = item.Split(split, StringSplitOptions.RemoveEmptyEntries);
                     DataRow dr = SiblingTable.NewRow();
                     dr["SiblingName"] = studDet[0];
                     dr["SClassName"] = studDet[1];
                     dr["SRelationName"] = studDet[2];
                     dr["EnteredBy"] = userid;
                     SiblingTable.Rows.Add(dr);
                 }
                 cmd.Parameters.AddWithValue("@SiblingTable", SiblingTable);


                 cmd.Parameters.AddWithValue("@RTE_Student", eqb.RTEStudent);
                 cmd.Parameters.AddWithValue("@RTE_Student_Base", eqb.RTEStudentBase);
                 cmd.Parameters.AddWithValue("@RTE_CertificateNO", eqb.CertificateNo);
                 cmd.Parameters.AddWithValue("@EnteredBy", userid);
                 cmd.Parameters.AddWithValue("@optMode", mode);

                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                 cmd.Parameters.Add("@Result", SqlDbType.Int);


                 cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                 cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                 con.Open();
                 cmd.ExecuteNonQuery();
                 msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();

                 ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
             }
         }

         public void SaveAdmissionTransport(int admissionId, int? routeId, int? pickupPointId, decimal? transportFees, int schoolId, string userId)
         {
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     SqlCommand cmd = new SqlCommand(@"
                         UPDATE AdmissionDetails
                         SET TransportRouteId = @RouteId,
                             TransportPickupPointId = @PickupPointId,
                             TransportFees = @TransportFees
                         WHERE AdmissionID = @AdmissionId AND SchoolID = @SchoolId
                     ", con);
                     cmd.Parameters.AddWithValue("@AdmissionId", admissionId);
                     cmd.Parameters.AddWithValue("@RouteId", (object)routeId ?? DBNull.Value);
                     cmd.Parameters.AddWithValue("@PickupPointId", (object)pickupPointId ?? DBNull.Value);
                     cmd.Parameters.AddWithValue("@TransportFees", (object)transportFees ?? DBNull.Value);
                     cmd.Parameters.AddWithValue("@SchoolId", schoolId);
                     con.Open();
                     cmd.ExecuteNonQuery();
                 }
             }
             catch (Exception ex) { }
         }

         // ============================================================
         // APAAR ID (optional) - saved separately so the main Admission_Crud
         // stored procedure does not need a signature change. The column
         // already exists on StudentDetails (ApaarId nvarchar(200)).
         // ============================================================
         public void SaveStudentApaar(int admissionId, string apaarId)
         {
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     SqlCommand cmd = new SqlCommand(@"
                         UPDATE s
                         SET s.ApaarId = NULLIF(LTRIM(RTRIM(@ApaarId)), '')
                         FROM StudentDetails s
                         INNER JOIN AdmissionDetails a ON a.StudentID = s.StudentID
                         WHERE a.AdmissionID = @AdmissionId
                     ", con);
                     cmd.Parameters.AddWithValue("@AdmissionId", admissionId);
                     cmd.Parameters.AddWithValue("@ApaarId", (object)(apaarId ?? string.Empty));
                     con.Open();
                     cmd.ExecuteNonQuery();
                 }
             }
             catch (Exception) { }
         }

         public string GetStudentApaarId(int admissionId, int schoolId)
         {
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     SqlCommand cmd = new SqlCommand(@"
                         SELECT ISNULL(s.ApaarId, '')
                         FROM AdmissionDetails a
                         INNER JOIN StudentDetails s ON s.StudentID = a.StudentID
                         WHERE a.AdmissionID = @AdmissionId AND a.SchoolID = @SchoolID
                     ", con);
                     cmd.Parameters.AddWithValue("@AdmissionId", admissionId);
                     cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                     con.Open();
                     object val = cmd.ExecuteScalar();
                     return val == null || val == DBNull.Value ? "" : val.ToString();
                 }
             }
             catch (Exception) { return ""; }
         }

         public DataTable SearchSiblingStudents(string fatherName, string fatherContact, int classId, int schoolId)
         {
             DataTable dt = new DataTable();
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     SqlCommand cmd = new SqlCommand(@"
                         SELECT DISTINCT s.StudentID, s.FirstName + ' ' + ISNULL(s.LastName, '') AS StudentName,
                                p.FatherName, p.F_ContactNo,
                                c.ClassName, sec.SectionName
                         FROM StudentDetails s
                         INNER JOIN ParentDetails p ON s.ParentID = p.ParentID
                         INNER JOIN AdmissionDetails a ON s.StudentID = a.StudentID
                         LEFT JOIN Class c ON c.classId = a.Class
                         LEFT JOIN Section sec ON sec.SectionID = a.Section
                         WHERE a.Status = 1 AND a.IsActive = 1
                           AND a.SchoolID = @SchoolId
                           AND LOWER(p.FatherName) LIKE '%' + LOWER(@FatherName) + '%'
                           AND p.F_ContactNo = @FatherContact
                           AND a.Class = @ClassId
                     ", con);
                     cmd.Parameters.AddWithValue("@SchoolId", schoolId);
                     cmd.Parameters.AddWithValue("@FatherName", fatherName);
                     cmd.Parameters.AddWithValue("@FatherContact", fatherContact);
                     cmd.Parameters.AddWithValue("@ClassId", classId);
                     con.Open();
                     SqlDataAdapter da = new SqlDataAdapter(cmd);
                     da.Fill(dt);
                 }
             }
             catch (Exception ex) { }
             return dt;
         }

         public DataTable GetSectionsByClass(int classId, int schoolId)
         {
             DataTable dt = new DataTable();
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     SqlCommand cmd = new SqlCommand(@"
                         SELECT DISTINCT sec.SectionID, sec.SectionName
                         FROM Section sec
                         INNER JOIN AdmissionDetails a ON a.Section = sec.SectionID
                         WHERE a.Class = @ClassId AND a.SchoolID = @SchoolId AND a.IsActive = 1
                         UNION
                         SELECT DISTINCT sec.SectionID, sec.SectionName
                         FROM Section sec
                         INNER JOIN SectionAllocation sla ON sla.SectionID = sec.SectionID
                         INNER JOIN SeatAllocation sa ON sa.id = sla.seatAllocationID
                         WHERE sa.classID = @ClassId AND sa.schoolID = @SchoolId
                     ", con);
                     cmd.Parameters.AddWithValue("@ClassId", classId);
                     cmd.Parameters.AddWithValue("@SchoolId", schoolId);
                     con.Open();
                     SqlDataAdapter da = new SqlDataAdapter(cmd);
                     da.Fill(dt);
                 }
             }
             catch (Exception ex) { }
             return dt;
         }

         public DataSet loadAdmissionData(string userid, int SchoolId, string selectedColumns, int admStatus = 1,
                                          int rteFilter = -1, int includeDeleted = 0)
         {
             DataSet dt = new DataSet();
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {


                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);
                     cmd.CommandType = CommandType.StoredProcedure;
                     cmd.Parameters.AddWithValue("@SchoolID", SchoolId);
                     cmd.Parameters.AddWithValue("@userid", userid);
                     cmd.Parameters.AddWithValue("@selectedColumns", selectedColumns);
                     cmd.Parameters.AddWithValue("@IsActiveFilter", admStatus);
                     cmd.Parameters.AddWithValue("@optMode", "LoadadmissionData");
                     con.Open();
                     SqlDataAdapter da = new SqlDataAdapter(cmd);
                     da.Fill(dt);
                     con.Close();

                     // Deleted records and the RTE filter are applied here so the
                     // stored procedure keeps working unchanged.
                     ApplyStudentRowFilters(dt, SchoolId, rteFilter, includeDeleted);

                     // Post-process: Add SectionName column to Table2 (data rows)
                     // so the listing can show section names instead of IDs
                     if (dt.Tables.Count > 2 && dt.Tables[2].Rows.Count > 0)
                     {
                         DataTable dataTbl = dt.Tables[2];
                         // Check if Section column exists but SectionName doesn't
                         if (dataTbl.Columns.Contains("Section") && !dataTbl.Columns.Contains("SectionName"))
                         {
                             dataTbl.Columns.Add("SectionName", typeof(string));
                             // Load section mapping from Section table
                             DataTable secMap = new DataTable();
                             SqlCommand cmdSec = new SqlCommand("SELECT SectionID, SectionName FROM Section", con);
                             con.Open();
                             new SqlDataAdapter(cmdSec).Fill(secMap);
                             con.Close();

                             var secLookup = new Dictionary<int, string>();
                             foreach (DataRow r in secMap.Rows)
                             {
                                 int secId = Convert.ToInt32(r["SectionID"]);
                                 secLookup[secId] = r["SectionName"].ToString();
                             }

                             foreach (DataRow row in dataTbl.Rows)
                             {
                                 if (row["Section"] != DBNull.Value)
                                 {
                                     int secVal = 0;
                                     if (int.TryParse(row["Section"].ToString(), out secVal) && secLookup.ContainsKey(secVal))
                                     {
                                         row["SectionName"] = secLookup[secVal];
                                     }
                                 }
                             }
                         }
                     }
                 }
             }
             catch (Exception ex)
             {

             }
             return dt;
         }

         /// <summary>
         /// Lists INACTIVE students (IsActive = 0) of a school so they can be
         /// reactivated. SessionId <= 0 means all sessions of the school.
         /// </summary>
         public DataTable GetInactiveStudents(int schoolId, int sessionId, string searchText)
         {
             DataTable dt = new DataTable();
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     string sql = @"
                         SELECT
                             A.AdmissionID AS AdmissionID,
                             A.AdmissionNumber AS AdmissionNumber,
                             LTRIM(RTRIM(ISNULL(s.FirstName,'') + ' ' + ISNULL(s.MiddleName,'') + ' ' + ISNULL(s.LastName,''))) AS StudentName,
                             ISNULL(c.ClassName, '') AS ClassName,
                             ISNULL(sec.SectionName, ISNULL(c.ClassSectionName, '')) AS SectionName,
                             ISNULL(sm.SessionName, '') AS SessionName,
                             ISNULL(A.IsActive, 0) AS IsActive
                         FROM AdmissionDetails A
                         INNER JOIN StudentDetails s ON A.StudentID = s.StudentID
                         LEFT JOIN Class c ON A.Class = c.ClassId
                         LEFT JOIN Section sec ON A.Section = sec.SectionId
                         LEFT JOIN SessionMaster sm ON sm.SessionID = A.Session
                         WHERE A.SchoolID = @schoolId
                           AND A.Status != 3
                           AND ISNULL(A.IsActive, 0) = 0
                           AND ISNULL(A.IsDeleted, 0) = 0
                           AND (@sessionId <= 0 OR A.Session = @sessionId)
                     ";

                     using (SqlCommand cmd = new SqlCommand(sql, con))
                     {
                         cmd.Parameters.AddWithValue("@schoolId", schoolId);
                         cmd.Parameters.AddWithValue("@sessionId", sessionId);

                         if (!string.IsNullOrWhiteSpace(searchText))
                         {
                             cmd.CommandText += " AND (A.AdmissionNumber LIKE @search OR LTRIM(RTRIM(ISNULL(s.FirstName,'') + ' ' + ISNULL(s.LastName,''))) LIKE @search)";
                             cmd.Parameters.AddWithValue("@search", "%" + searchText.Trim() + "%");
                         }
                         cmd.CommandText += " ORDER BY sm.SessionName DESC, c.ClassName, StudentName";

                         con.Open();
                         SqlDataAdapter da = new SqlDataAdapter(cmd);
                         da.Fill(dt);
                         con.Close();
                     }
                 }
             }
             catch (Exception ex) { }
             return dt;
         }

         /// <summary>
         /// Toggles a student between ACTIVE and INACTIVE (student left school / rejoined).
         /// Uses Admission_Crud @optMode='UpdateStudentActiveStatus'.
         /// </summary>
         public int UpdateStudentActiveStatus(int admissionId, int schoolId, int isActive, string userid)
         {
             int result = 0;
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);
                     cmd.CommandType = CommandType.StoredProcedure;
                     cmd.Parameters.AddWithValue("@Id", admissionId);
                     cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                     cmd.Parameters.AddWithValue("@IsActiveFilter", isActive);
                     cmd.Parameters.AddWithValue("@userid", userid);
                     cmd.Parameters.AddWithValue("@optMode", "UpdateStudentActiveStatus");
                     cmd.Parameters.Add("@result", SqlDbType.Int).Direction = ParameterDirection.Output;
                     con.Open();
                     cmd.ExecuteNonQuery();
                     if (cmd.Parameters["@result"].Value != null && cmd.Parameters["@result"].Value != DBNull.Value)
                         result = Convert.ToInt32(cmd.Parameters["@result"].Value);
                     con.Close();
                 }
             }
             catch (Exception ex) { }
             return result;
         }

         public void UploadStudentListExcel(DataTable dt, string userid, int SchoolID, out int ResultCaller, out string msgOutCaller)
         {

             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
             {
                 try
                 {
                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);
                     cmd.CommandType = CommandType.StoredProcedure;

                     cmd.Parameters.AddWithValue("@SchoolID", SchoolID);

                     cmd.Parameters.AddWithValue("@AdmissionTableType", dt);

                     cmd.Parameters.AddWithValue("@EnteredBy", userid);
                     cmd.Parameters.AddWithValue("@optMode", "UploadExcelStudentList");

                     cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                     cmd.Parameters.Add("@Result", SqlDbType.Int);


                     cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                     cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                     con.Open();
                     cmd.ExecuteNonQuery();
                     msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();

                     ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
                 }
                 catch (Exception e)
                 {
                     msgOutCaller = "";
                     ResultCaller = -1;
                 }
             }

         }

         public object ValidateAndStageExcel(DataTable dt, string userid, int schoolId)
         {
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     con.Open();

                     // Clear old staged data for this user
                     SqlCommand cmdClear = new SqlCommand("DELETE FROM AdmissionDetailsMaster WHERE EnteredBy = @EnteredBy AND SchoolID = @SchoolId", con);
                     cmdClear.Parameters.AddWithValue("@EnteredBy", userid);
                     cmdClear.Parameters.AddWithValue("@SchoolId", schoolId);
                     cmdClear.ExecuteNonQuery();

                     // Classes/sections are SHARED master data (same for every school)
                     SqlCommand cmdClasses = new SqlCommand("SELECT classId, ClassName FROM Class", con);
                     DataTable validClasses = new DataTable();
                     new SqlDataAdapter(cmdClasses).Fill(validClasses);

                     SqlCommand cmdSections = new SqlCommand("SELECT DISTINCT ClassSectionName FROM Class WHERE ClassSectionName IS NOT NULL", con);
                     DataTable validSections = new DataTable();
                     new SqlDataAdapter(cmdSections).Fill(validSections);

                     var validClassNames = new HashSet<string>(validClasses.AsEnumerable().Select(r => r["ClassName"].ToString().Trim().ToLower()));
                     var validSectionNames = new HashSet<string>(validSections.AsEnumerable().Select(r => r["ClassSectionName"].ToString().Trim().ToLower()));

                     var validRows = new List<object>();
                     var invalidRows = new List<object>();

                     // === Normalize column names: map Excel headers to expected names ===
                     // Headers are matched case-insensitively after stripping spaces/punctuation, so
                     // "Father Contact No.", "Father's Name", "Date of Birth", "DOB", etc. all map to the
                     // canonical names the import code reads below. Previously any unknown header simply
                     // produced an empty value (father/mother/guardian details were silently dropped).
                     string StripHeader(string h)
                     {
                         return new string((h ?? "").Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
                     }

                     var colMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                     {
                         // Self names (canonical spellings are accepted as-is)
                         { "firstname", "FirstName" }, { "middlename", "MiddleName" }, { "lastname", "LastName" },
                         { "gender", "Gender" }, { "religion", "Religion" }, { "dob", "DOB" },
                         { "category", "Category" }, { "subcategory", "SubCategory" },
                         { "admissionno", "AdmissionNo" }, { "addmissiondate", "AddmissionDate" },
                         { "class", "Class" }, { "stream", "Stream" }, { "session", "Session" },
                         { "section", "Section" }, { "house", "House" }, { "rollno", "RollNo" },
                         { "stumobile", "Stu_Mobile" }, { "stuemail", "Stu_Email" },
                         { "aadharno", "AadharNo" }, { "panno", "PanNo" },
                         { "rtestudent", "RTE_Student" }, { "transportfacility", "TransportFacility" },
                         { "admcategory", "AdmCategory" }, { "selectedsubject", "SelectedSubject" },
                         { "fathertitle", "FatherTitle" }, { "fathername", "FatherName" },
                         { "fqualification", "F_Qualification" }, { "foccupation", "F_Occupation" },
                         { "fcontactno", "F_ContactNo" }, { "femail", "F_Email" },
                         { "mothertitle", "MotherTitle" }, { "mothername", "MotherName" },
                         { "mqualification", "M_Qualification" }, { "moccupation", "M_Occupation" },
                         { "mcontactno", "M_ContactNo" }, { "memail", "M_Email" },
                         { "gurtitle", "GurTitle" }, { "gname", "GName" },
                         { "gqualification", "G_Qualification" }, { "goccupation", "G_Occupation" },
                         { "gurmobile", "Gur_Mobile" }, { "guremail", "Gur_Email" },
                         { "coraddress", "Cor_Address" }, { "corcountry", "Cor_Country" },
                         { "corstate", "Cor_State" }, { "corcity", "Cor_City" },
                         { "corpost", "Cor_Post" }, { "corthana", "Cor_Thana" },
                         { "cortahsil", "Cor_Tahsil" }, { "corpincode", "Cor_PinCode" },
                         { "peraddress", "Per_Address" }, { "percountry", "Per_Country" },
                         { "perstate", "Per_State" }, { "percity", "Per_City" },
                         { "perpost", "Per_Post" }, { "perthana", "Per_Thana" },
                         { "pertahsil", "Per_Tahsil" }, { "perpincode", "Per_PinCode" },
                         // Student name variants
                         { "surname", "LastName" }, { "fullname", "FirstName" },
                         // Date of birth variants (sample template uses "Date of Birth")
                         { "dateofbirth", "DOB" }, { "birthdate", "DOB" }, { "studentdob", "DOB" },
                         { "dateofbirthstudent", "DOB" },
                         // Admission no / date variants
                         { "admissionnumber", "AdmissionNo" }, { "regno", "AdmissionNo" },
                         { "admissiondate", "AddmissionDate" }, { "dateofadmission", "AddmissionDate" },
                         // Student contact variants
                         { "mobileno", "Stu_Mobile" }, { "studentmobile", "Stu_Mobile" },
                         { "studentmobileno", "Stu_Mobile" }, { "studentcontact", "Stu_Mobile" },
                         { "studentphone", "Stu_Mobile" }, { "studentcontactno", "Stu_Mobile" },
                         { "studentemail", "Stu_Email" }, { "studentemailid", "Stu_Email" },
                         { "studentemailaddress", "Stu_Email" },
                         // Father variants
                         { "fathersname", "FatherName" }, { "fatherfullname", "FatherName" },
                         { "nameoffather", "FatherName" }, { "fathersname2", "FatherName" },
                         { "fatherstitle", "FatherTitle" },
                         { "fathercontact", "F_ContactNo" }, { "fathercontactno", "F_ContactNo" },
                         { "fathermobileno", "F_ContactNo" }, { "fathermobile", "F_ContactNo" },
                         { "fatherphone", "F_ContactNo" }, { "fatherphonenumber", "F_ContactNo" },
                         { "fathercontactnumber", "F_ContactNo" }, { "fathermobilenumber", "F_ContactNo" },
                         { "fathercellno", "F_ContactNo" }, { "fathersmobileno", "F_ContactNo" },
                         { "fathermobilephone", "F_ContactNo" }, { "fatherscellno", "F_ContactNo" },
                         { "fatheremail", "F_Email" }, { "fatheremailid", "F_Email" },
                         { "fathersemail", "F_Email" }, { "fatheremailaddress", "F_Email" },
                         { "fathermailid", "F_Email" },
                         { "fatherqualification", "F_Qualification" }, { "fatherqualifications", "F_Qualification" },
                         { "fatheroccupation", "F_Occupation" }, { "fatherprofession", "F_Occupation" },
                         { "fatheroccupations", "F_Occupation" },
                         // Mother variants
                         { "mothersname", "MotherName" }, { "nameofmother", "MotherName" },
                         { "motherfullname", "MotherName" }, { "motherstitle", "MotherTitle" },
                         { "mothercontact", "M_ContactNo" }, { "mothercontactno", "M_ContactNo" },
                         { "mothermobile", "M_ContactNo" }, { "mothermobileno", "M_ContactNo" },
                         { "motherphone", "M_ContactNo" }, { "motherphonenumber", "M_ContactNo" },
                         { "mothercontactnumber", "M_ContactNo" }, { "mothermobilenumber", "M_ContactNo" },
                         { "mothercellno", "M_ContactNo" }, { "mothersmobileno", "M_ContactNo" },
                         { "motheremail", "M_Email" }, { "motheremailid", "M_Email" },
                         { "mothersemail", "M_Email" }, { "motheremailaddress", "M_Email" },
                         { "motherqualification", "M_Qualification" }, { "motheroccupation", "M_Occupation" },
                         // Guardian variants (incl. common "Gurdian" misspelling)
                         { "guardianname", "GName" }, { "gurdianname", "GName" },
                         { "guardiansname", "GName" }, { "gurdiansname", "GName" },
                         { "nameofguardian", "GName" }, { "guardianfullname", "GName" },
                         { "guardiantitle", "GurTitle" }, { "gurdiantitle", "GurTitle" },
                         { "guardiancontact", "Gur_Mobile" }, { "guardiancontactno", "Gur_Mobile" },
                         { "guardianmobile", "Gur_Mobile" }, { "guardianmobileno", "Gur_Mobile" },
                         { "guardianphone", "Gur_Mobile" }, { "guardianphonenumber", "Gur_Mobile" },
                         { "guardiancontactnumber", "Gur_Mobile" }, { "guardianmobilenumber", "Gur_Mobile" },
                         { "guardiancellno", "Gur_Mobile" }, { "gurdianmobile", "Gur_Mobile" },
                         { "gurdiancontactno", "Gur_Mobile" }, { "gurdianmobileno", "Gur_Mobile" },
                         { "guardianemail", "Gur_Email" }, { "guardianemailid", "Gur_Email" },
                         { "gurdianemail", "Gur_Email" }, { "guardianemailaddress", "Gur_Email" },
                         { "guardianqualification", "G_Qualification" },
                         { "guardianoccupation", "G_Occupation" },
                         // Misc variants
                         { "aadhar", "AadharNo" }, { "aadharnumber", "AadharNo" }, { "aadharcardno", "AadharNo" },
                         { "pan", "PanNo" }, { "pannumber", "PanNo" }, { "pancardno", "PanNo" },
                         { "subcategoryname", "SubCategory" }, { "caste", "SubCategory" },
                         { "rollnumber", "RollNo" },
                         { "rte", "RTE_Student" }, { "rteeligible", "RTE_Student" },
                         { "transport", "TransportFacility" }, { "schooltransport", "TransportFacility" },
                         { "academicsession", "Session" }, { "sessionname", "Session" },
                         { "classname", "Class" }, { "sectionname", "Section" },
                         { "housename", "House" }, { "admissioncategory", "AdmCategory" },
                         // Correspondence / permanent address variants (sample template wording)
                         { "correspondenceaddress", "Cor_Address" }, { "correspondencecountry", "Cor_Country" },
                         { "correspondencestate", "Cor_State" }, { "correspondencecity", "Cor_City" },
                         { "correspondencepostoffice", "Cor_Post" }, { "correspondencethana", "Cor_Thana" },
                         { "correspondencetahsil", "Cor_Tahsil" }, { "correspondencepincode", "Cor_PinCode" },
                         { "permanentaddress", "Per_Address" }, { "permanentcountry", "Per_Country" },
                         { "permanentstate", "Per_State" }, { "permanentcity", "Per_City" },
                         { "permanentpostoffice", "Per_Post" }, { "permanentthana", "Per_Thana" },
                         { "permanenttahsil", "Per_Tahsil" }, { "permanentpincode", "Per_PinCode" },
                     };
                     // Rename columns in-place if Excel header differs from expected name
                     foreach (DataColumn col in dt.Columns)
                     {
                         string key = StripHeader(col.ColumnName);
                         if (string.IsNullOrEmpty(key)) continue;
                         string canonical;
                         if (!colMap.TryGetValue(key, out canonical)) continue;
                         // Skip if another column already carries this canonical name (avoids duplicate-name errors)
                         bool clash = dt.Columns.Cast<DataColumn>().Any(c => !ReferenceEquals(c, col) && StripHeader(c.ColumnName) == StripHeader(canonical));
                         if (clash) continue;
                         if (col.ColumnName != canonical)
                         {
                             col.ColumnName = canonical;
                         }
                     }
                     // === End normalize ===

                     Console.WriteLine("[ImportDebug] normalized cols: " + string.Join("|", dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName)));

                     foreach (DataRow row in dt.Rows)
                     {
                         string className = SafeCol(row, "Class");
                         string sectionName = SafeCol(row, "Section");
                         string firstName = SafeCol(row, "FirstName");
                         Console.WriteLine("[ImportDebug] row firstName=" + firstName + " GName=" + SafeCol(row, "GName") + " FatherName=" + SafeCol(row, "FatherName") + " MotherName=" + SafeCol(row, "MotherName") + " GurTitle=" + SafeCol(row, "GurTitle") + " F_Email=" + SafeCol(row, "F_Email"));

                         // Validate required fields
                         var errors = new List<string>();
                         if (string.IsNullOrEmpty(firstName))
                             errors.Add("First Name is required");

                         // Validate class exists
                         if (!validClassNames.Contains(className.ToLower()))
                             errors.Add("Class '" + className + "' does not exist in software");

                         // Validate section exists for this class
                         if (!string.IsNullOrEmpty(sectionName) && !validSectionNames.Contains(sectionName.ToLower()))
                             errors.Add("Section '" + sectionName + "' does not exist in software");

                         bool isValid = errors.Count == 0;

                         // Insert into staging table
                         SqlCommand cmdIns = new SqlCommand(@"
                             INSERT INTO AdmissionDetailsMaster (
                                 AdmissionNo, SchoolID, FirstName, MiddleName, LastName, DOB, Gender,
                                 Stu_Mobile, Stu_Email, Religion, AadharNo, PanNo, Category, SubCategory,
                                 AddmissionDate, Class, Stream, Session, AdmCategory, TransportFacility,
                                 FatherTitle, FatherName, F_Qualification, F_Occupation, F_ContactNo, F_Email,
                                 MotherTitle, MotherName, M_Qualification, M_Occupation, M_ContactNo, M_Email,
                                 GurTitle, GName, G_Qualification, G_Occupation, Gur_Mobile, Gur_Email,
                                 Per_Address, Per_Country, Per_State, Per_City, Per_Post, Per_Thana, Per_Tahsil, Per_PinCode,
                                 Cor_Address, Cor_Country, Cor_State, Cor_City, Cor_Post, Cor_Thana, Cor_Tahsil, Cor_PinCode,
                                 EnteredBy, EnteredDate, Status, RTE_Student, Section, RollNo, House, SelectedSubject,
                                 IsValid, ValidationError
                             ) VALUES (
                                 @AdmissionNo, @SchoolID, @FirstName, @MiddleName, @LastName, @DOB, @Gender,
                                 @Stu_Mobile, @Stu_Email, @Religion, @AadharNo, @PanNo, @Category, @SubCategory,
                                 @AddmissionDate, @Class, @Stream, @Session, @AdmCategory, @TransportFacility,
                                 @FatherTitle, @FatherName, @F_Qualification, @F_Occupation, @F_ContactNo, @F_Email,
                                 @MotherTitle, @MotherName, @M_Qualification, @M_Occupation, @M_ContactNo, @M_Email,
                                 @GurTitle, @GName, @G_Qualification, @G_Occupation, @Gur_Mobile, @Gur_Email,
                                 @Per_Address, @Per_Country, @Per_State, @Per_City, @Per_Post, @Per_Thana, @Per_Tahsil, @Per_PinCode,
                                 @Cor_Address, @Cor_Country, @Cor_State, @Cor_City, @Cor_Post, @Cor_Thana, @Cor_Tahsil, @Cor_PinCode,
                                 @EnteredBy, GETDATE(), 1, @RTE_Student, @Section, @RollNo, @House, @SelectedSubject,
                                 @IsValid, @ValidationError
                             )
                         ", con);

                         cmdIns.Parameters.AddWithValue("@AdmissionNo", SafeCol(row, "AdmissionNo"));
                         cmdIns.Parameters.AddWithValue("@SchoolID", schoolId);
                         cmdIns.Parameters.AddWithValue("@FirstName", SafeCol(row, "FirstName"));
                         cmdIns.Parameters.AddWithValue("@MiddleName", SafeCol(row, "MiddleName"));
                         cmdIns.Parameters.AddWithValue("@LastName", SafeCol(row, "LastName"));
                         cmdIns.Parameters.AddWithValue("@DOB", SafeCol(row, "DOB"));
                         cmdIns.Parameters.AddWithValue("@Gender", SafeCol(row, "Gender"));
                         cmdIns.Parameters.AddWithValue("@Stu_Mobile", SafeCol(row, "Stu_Mobile"));
                         cmdIns.Parameters.AddWithValue("@Stu_Email", SafeCol(row, "Stu_Email"));
                         cmdIns.Parameters.AddWithValue("@Religion", SafeCol(row, "Religion"));
                         cmdIns.Parameters.AddWithValue("@AadharNo", SafeCol(row, "AadharNo"));
                         cmdIns.Parameters.AddWithValue("@PanNo", SafeCol(row, "PanNo"));
                         cmdIns.Parameters.AddWithValue("@Category", SafeCol(row, "Category"));
                         cmdIns.Parameters.AddWithValue("@SubCategory", SafeCol(row, "SubCategory"));
                         cmdIns.Parameters.AddWithValue("@AddmissionDate", SafeCol(row, "AddmissionDate"));
                         cmdIns.Parameters.AddWithValue("@Class", SafeCol(row, "Class"));
                         cmdIns.Parameters.AddWithValue("@Stream", SafeCol(row, "Stream"));
                         cmdIns.Parameters.AddWithValue("@Session", SafeCol(row, "Session"));
                         cmdIns.Parameters.AddWithValue("@AdmCategory", SafeCol(row, "AdmCategory"));
                         cmdIns.Parameters.AddWithValue("@TransportFacility", SafeCol(row, "TransportFacility"));
                         cmdIns.Parameters.AddWithValue("@FatherTitle", SafeCol(row, "FatherTitle"));
                         cmdIns.Parameters.AddWithValue("@FatherName", SafeCol(row, "FatherName"));
                         cmdIns.Parameters.AddWithValue("@F_Qualification", SafeCol(row, "F_Qualification"));
                         cmdIns.Parameters.AddWithValue("@F_Occupation", SafeCol(row, "F_Occupation"));
                         cmdIns.Parameters.AddWithValue("@F_ContactNo", SafeCol(row, "F_ContactNo"));
                         cmdIns.Parameters.AddWithValue("@F_Email", SafeCol(row, "F_Email"));
                         cmdIns.Parameters.AddWithValue("@MotherTitle", SafeCol(row, "MotherTitle"));
                         cmdIns.Parameters.AddWithValue("@MotherName", SafeCol(row, "MotherName"));
                         cmdIns.Parameters.AddWithValue("@M_Qualification", SafeCol(row, "M_Qualification"));
                         cmdIns.Parameters.AddWithValue("@M_Occupation", SafeCol(row, "M_Occupation"));
                         cmdIns.Parameters.AddWithValue("@M_ContactNo", SafeCol(row, "M_ContactNo"));
                         cmdIns.Parameters.AddWithValue("@M_Email", SafeCol(row, "M_Email"));
                         cmdIns.Parameters.AddWithValue("@GurTitle", SafeCol(row, "GurTitle"));
                         cmdIns.Parameters.AddWithValue("@GName", SafeCol(row, "GName"));
                         cmdIns.Parameters.AddWithValue("@G_Qualification", SafeCol(row, "G_Qualification"));
                         cmdIns.Parameters.AddWithValue("@G_Occupation", SafeCol(row, "G_Occupation"));
                         cmdIns.Parameters.AddWithValue("@Gur_Mobile", SafeCol(row, "Gur_Mobile"));
                         cmdIns.Parameters.AddWithValue("@Gur_Email", SafeCol(row, "Gur_Email"));
                         cmdIns.Parameters.AddWithValue("@Per_Address", SafeCol(row, "Per_Address"));
                         cmdIns.Parameters.AddWithValue("@Per_Country", SafeCol(row, "Per_Country"));
                         cmdIns.Parameters.AddWithValue("@Per_State", SafeCol(row, "Per_State"));
                         cmdIns.Parameters.AddWithValue("@Per_City", SafeCol(row, "Per_City"));
                         cmdIns.Parameters.AddWithValue("@Per_Post", SafeCol(row, "Per_Post"));
                         cmdIns.Parameters.AddWithValue("@Per_Thana", SafeCol(row, "Per_Thana"));
                         cmdIns.Parameters.AddWithValue("@Per_Tahsil", SafeCol(row, "Per_Tahsil"));
                         cmdIns.Parameters.AddWithValue("@Per_PinCode", SafeCol(row, "Per_PinCode"));
                         cmdIns.Parameters.AddWithValue("@Cor_Address", SafeCol(row, "Cor_Address"));
                         cmdIns.Parameters.AddWithValue("@Cor_Country", SafeCol(row, "Cor_Country"));
                         cmdIns.Parameters.AddWithValue("@Cor_State", SafeCol(row, "Cor_State"));
                         cmdIns.Parameters.AddWithValue("@Cor_City", SafeCol(row, "Cor_City"));
                         cmdIns.Parameters.AddWithValue("@Cor_Post", SafeCol(row, "Cor_Post"));
                         cmdIns.Parameters.AddWithValue("@Cor_Thana", SafeCol(row, "Cor_Thana"));
                         cmdIns.Parameters.AddWithValue("@Cor_Tahsil", SafeCol(row, "Cor_Tahsil"));
                         cmdIns.Parameters.AddWithValue("@Cor_PinCode", SafeCol(row, "Cor_PinCode"));
                         cmdIns.Parameters.AddWithValue("@EnteredBy", userid);
                         cmdIns.Parameters.AddWithValue("@RTE_Student", SafeCol(row, "RTE_Student"));
                         cmdIns.Parameters.AddWithValue("@Section", SafeCol(row, "Section"));
                         cmdIns.Parameters.AddWithValue("@RollNo", SafeCol(row, "RollNo"));
                         cmdIns.Parameters.AddWithValue("@House", SafeCol(row, "House"));
                         cmdIns.Parameters.AddWithValue("@SelectedSubject", SafeCol(row, "SelectedSubject"));
                         cmdIns.Parameters.AddWithValue("@IsValid", isValid ? 1 : 0);
                         cmdIns.Parameters.AddWithValue("@ValidationError", string.Join("; ", errors));
                         cmdIns.ExecuteNonQuery();

                         var rowData = new Dictionary<string, string>();
                         foreach (DataColumn col in dt.Columns)
                         {
                             rowData[col.ColumnName] = row[col].ToString();
                         }
                         rowData["_IsValid"] = isValid ? "1" : "0";
                         rowData["_Errors"] = string.Join("; ", errors);

                         if (isValid)
                             validRows.Add(rowData);
                         else
                             invalidRows.Add(rowData);
                     }

                     return new { validCount = validRows.Count, invalidCount = invalidRows.Count, validRows = validRows, invalidRows = invalidRows };
                 }
             }
             catch (Exception ex)
             {
                 return new { validCount = 0, invalidCount = 0, validRows = new List<object>(), invalidRows = new List<object>(), error = ex.Message };
             }
         }

        //  public object ConfirmBulkAdmission(string userid, int schoolId)
        //  {
        //      try
        //      {
        //          using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
        //          {
        //              con.Open();

        //              DataTable validDt = new DataTable();
        //              SqlCommand cmdFetch = new SqlCommand(@"SELECT * FROM AdmissionDetailsMaster WHERE EnteredBy = @EnteredBy AND SchoolID = @SchoolId AND IsValid = 1", con);
        //              cmdFetch.Parameters.AddWithValue("@EnteredBy", userid);
        //              cmdFetch.Parameters.AddWithValue("@SchoolId", schoolId);
        //              new SqlDataAdapter(cmdFetch).Fill(validDt);

        //              if (validDt.Rows.Count == 0)
        //                  return new { success = false, message = "No valid records to import" };

        //              int importedCount = 0;
        //              foreach (DataRow row in validDt.Rows)
        //              {
        //                  SqlCommand cmdStudent = new SqlCommand(@"INSERT INTO StudentDetails (FirstName, MiddleName, LastName, DOB, Gender, Religion, AadharNo, PanNo, Category, SubCategory, TransportFacility, RTE_Student) VALUES (@FirstName, @MiddleName, @LastName, @DOB, @Gender, @Religion, @AadharNo, @PanNo, @Category, @SubCategory, @TransportFacility, @RTE_Student); SELECT SCOPE_IDENTITY();", con);
        //                  cmdStudent.Parameters.AddWithValue("@FirstName", SafeCol(row, "FirstName"));
        //                  cmdStudent.Parameters.AddWithValue("@MiddleName", SafeCol(row, "MiddleName"));
        //                  cmdStudent.Parameters.AddWithValue("@LastName", SafeCol(row, "LastName"));
        //                  cmdStudent.Parameters.AddWithValue("@DOB", SafeCol(row, "DOB"));
        //                  cmdStudent.Parameters.AddWithValue("@Gender", SafeCol(row, "Gender"));
        //                 // Resolve Religion name → ReligionID
        //                 int religionVal = -1;
        //                 string religionRaw = SafeCol(row, "Religion");
        //                 if (int.TryParse(religionRaw, out int rId)) {
        //                     religionVal = rId;
        //                 } else if (!string.IsNullOrWhiteSpace(religionRaw)) {
        //                     SqlCommand cmdRel = new SqlCommand("SELECT TOP 1 ReligionID FROM ReligionMaster WHERE ReligionName = @name", con);
        //                     cmdRel.Parameters.AddWithValue("@name", religionRaw);
        //                     object relResult = cmdRel.ExecuteScalar();
        //                     if (relResult != null) religionVal = Convert.ToInt32(relResult);
        //                 }
        //                 cmdStudent.Parameters.AddWithValue("@Religion", religionVal);
        //                 cmdStudent.Parameters.AddWithValue("@AadharNo", SafeCol(row, "AadharNo"));
        //                 cmdStudent.Parameters.AddWithValue("@PanNo", SafeCol(row, "PanNo"));
        //                 // Resolve Category name → CategoryID
        //                 int categoryVal = -1;
        //                 string categoryRaw = SafeCol(row, "Category");
        //                 if (int.TryParse(categoryRaw, out int catId)) {
        //                     categoryVal = catId;
        //                 } else if (!string.IsNullOrWhiteSpace(categoryRaw)) {
        //                     SqlCommand cmdCat = new SqlCommand("SELECT TOP 1 CategoryID FROM Category WHERE CategoryName = @name", con);
        //                     cmdCat.Parameters.AddWithValue("@name", categoryRaw);
        //                     object catResult = cmdCat.ExecuteScalar();
        //                     if (catResult != null) categoryVal = Convert.ToInt32(catResult);
        //                 }
        //                 cmdStudent.Parameters.AddWithValue("@Category", categoryVal);
        //                 // Resolve SubCategory name → SubCategoryID
        //                 int subCatVal = -1;
        //                 string subCatRaw = SafeCol(row, "SubCategory");
        //                 if (int.TryParse(subCatRaw, out int scId)) {
        //                     subCatVal = scId;
        //                 } else if (!string.IsNullOrWhiteSpace(subCatRaw)) {
        //                     SqlCommand cmdSC = new SqlCommand("SELECT TOP 1 SubCategoryID FROM SubCategory WHERE SubCategoryname = @name", con);
        //                     cmdSC.Parameters.AddWithValue("@name", subCatRaw);
        //                     object scResult = cmdSC.ExecuteScalar();
        //                     if (scResult != null) subCatVal = Convert.ToInt32(scResult);
        //                 }
        //                 cmdStudent.Parameters.AddWithValue("@SubCategory", subCatVal);
        //                  cmdStudent.Parameters.AddWithValue("@TransportFacility", SafeCol(row, "TransportFacility") == "true" ? 1 : 0);
        //                  cmdStudent.Parameters.AddWithValue("@RTE_Student", SafeCol(row, "RTE_Student") == "true" ? 1 : 0);
        //                  int newStudentId = Convert.ToInt32(cmdStudent.ExecuteScalar());

        //                  SqlCommand cmdParent = new SqlCommand(@"INSERT INTO ParentDetails (FatherTitle, FatherName, F_Qualification, F_Occupation, F_ContactNo, F_Email, MotherTitle, MotherName, M_Qualification, M_Occupation, M_ContactNo, M_Email, GuardianTitle, GName, G_Qualification, G_Occupation, Gur_Mobile, Gur_Email) VALUES (@FatherTitle, @FatherName, @F_Qualification, @F_Occupation, @F_ContactNo, @F_Email, @MotherTitle, @MotherName, @M_Qualification, @M_Occupation, @M_ContactNo, @M_Email, @GuardianTitle, @GName, @G_Qualification, @G_Occupation, @Gur_Mobile, @Gur_Email); SELECT SCOPE_IDENTITY();", con);
        //                  cmdParent.Parameters.AddWithValue("@FatherTitle", SafeCol(row, "FatherTitle"));
        //                  cmdParent.Parameters.AddWithValue("@FatherName", SafeCol(row, "FatherName"));
        //                  cmdParent.Parameters.AddWithValue("@F_Qualification", GetIntSafe(row, "F_Qualification"));
        //                  cmdParent.Parameters.AddWithValue("@F_Occupation", GetIntSafe(row, "F_Occupation"));
        //                  cmdParent.Parameters.AddWithValue("@F_ContactNo", SafeCol(row, "F_ContactNo"));
        //                  cmdParent.Parameters.AddWithValue("@F_Email", SafeCol(row, "F_Email"));
        //                  cmdParent.Parameters.AddWithValue("@MotherTitle", SafeCol(row, "MotherTitle"));
        //                  cmdParent.Parameters.AddWithValue("@MotherName", SafeCol(row, "MotherName"));
        //                  cmdParent.Parameters.AddWithValue("@M_Qualification", GetIntSafe(row, "M_Qualification"));
        //                  cmdParent.Parameters.AddWithValue("@M_Occupation", GetIntSafe(row, "M_Occupation"));
        //                  cmdParent.Parameters.AddWithValue("@M_ContactNo", SafeCol(row, "M_ContactNo"));
        //                  cmdParent.Parameters.AddWithValue("@M_Email", SafeCol(row, "M_Email"));
        //                  cmdParent.Parameters.AddWithValue("@GuardianTitle", SafeCol(row, "GurTitle"));
        //                  cmdParent.Parameters.AddWithValue("@GName", SafeCol(row, "GName"));
        //                  cmdParent.Parameters.AddWithValue("@G_Qualification", GetIntSafe(row, "G_Qualification"));
        //                  cmdParent.Parameters.AddWithValue("@G_Occupation", GetIntSafe(row, "G_Occupation"));
        //                  cmdParent.Parameters.AddWithValue("@Gur_Mobile", SafeCol(row, "Gur_Mobile"));
        //                  cmdParent.Parameters.AddWithValue("@Gur_Email", SafeCol(row, "Gur_Email"));
        //                  Convert.ToInt32(cmdParent.ExecuteScalar());

        //                  SqlCommand cmdAddr = new SqlCommand(@"INSERT INTO AddressDetails (per_Address, per_Post, per_PinCode, per_City, per_State, per_Country, per_Thana, per_Tahsil, cor_Address, cor_Post, cor_PinCode, cor_City, cor_State, cor_Country, cor_Thana, cor_Tahsil) VALUES (@per_Address, @per_Post, @per_PinCode, @per_City, @per_State, @per_Country, @per_Thana, @per_Tahsil, @cor_Address, @cor_Post, @cor_PinCode, @cor_City, @cor_State, @cor_Country, @cor_Thana, @cor_Tahsil)", con);
        //                  cmdAddr.Parameters.AddWithValue("@per_Address", SafeCol(row, "Per_Address"));
        //                  cmdAddr.Parameters.AddWithValue("@per_Post", SafeCol(row, "Per_Post"));
        //                  cmdAddr.Parameters.AddWithValue("@per_PinCode", SafeCol(row, "Per_PinCode"));
        //                  cmdAddr.Parameters.AddWithValue("@per_City", GetIntSafe(row, "Per_City"));
        //                  cmdAddr.Parameters.AddWithValue("@per_State", GetIntSafe(row, "Per_State"));
        //                  cmdAddr.Parameters.AddWithValue("@per_Country", GetIntSafe(row, "Per_Country"));
        //                  cmdAddr.Parameters.AddWithValue("@per_Thana", SafeCol(row, "Per_Thana"));
        //                  cmdAddr.Parameters.AddWithValue("@per_Tahsil", SafeCol(row, "Per_Tahsil"));
        //                  cmdAddr.Parameters.AddWithValue("@cor_Address", SafeCol(row, "Cor_Address"));
        //                  cmdAddr.Parameters.AddWithValue("@cor_Post", SafeCol(row, "Cor_Post"));
        //                  cmdAddr.Parameters.AddWithValue("@cor_PinCode", SafeCol(row, "Cor_PinCode"));
        //                  cmdAddr.Parameters.AddWithValue("@cor_City", GetIntSafe(row, "Cor_City"));
        //                  cmdAddr.Parameters.AddWithValue("@cor_State", GetIntSafe(row, "Cor_State"));
        //                  cmdAddr.Parameters.AddWithValue("@cor_Country", GetIntSafe(row, "Cor_Country"));
        //                  cmdAddr.Parameters.AddWithValue("@cor_Thana", SafeCol(row, "Cor_Thana"));
        //                  cmdAddr.Parameters.AddWithValue("@cor_Tahsil", SafeCol(row, "Cor_Tahsil"));
        //                  cmdAddr.ExecuteNonQuery();

        //                  SqlCommand cmdAdmNo = new SqlCommand("SELECT ISNULL(MAX(AdmissionID),0)+1 FROM AdmissionDetails", con);
        //                  int nextNum = Convert.ToInt32(cmdAdmNo.ExecuteScalar());
        //                  string admNo = "ADM/" + schoolId.ToString("D3") + "/01/" + nextNum.ToString("D6");

        //                 // Resolve Session name → SessionID
        //                 int sessionVal = -1;
        //                 string sessionRaw = SafeCol(row, "Session");
        //                 if (int.TryParse(sessionRaw, out int sId)) {
        //                     sessionVal = sId;
        //                 } else if (!string.IsNullOrWhiteSpace(sessionRaw)) {
        //                     SqlCommand cmdSess = new SqlCommand("SELECT TOP 1 SessionID FROM SessionMaster WHERE SessionName = @name", con);
        //                     cmdSess.Parameters.AddWithValue("@name", sessionRaw);
        //                     object sessResult = cmdSess.ExecuteScalar();
        //                     if (sessResult != null) sessionVal = Convert.ToInt32(sessResult);
        //                 }

        //                 // Resolve Class name → ClassId
        //                 int classVal = -1;
        //                 string classRaw = SafeCol(row, "Class");
        //                 if (int.TryParse(classRaw, out int cId)) {
        //                     classVal = cId;
        //                 } else if (!string.IsNullOrWhiteSpace(classRaw)) {
        //                     SqlCommand cmdCls = new SqlCommand("SELECT TOP 1 classId FROM [Class] WHERE ClassName = @name", con);
        //                     cmdCls.Parameters.AddWithValue("@name", classRaw);
        //                     object clsResult = cmdCls.ExecuteScalar();
        //                     if (clsResult != null) classVal = Convert.ToInt32(clsResult);
        //                 }

        //                 // Resolve Section name → SectionID
        //                 int sectionVal = -1;
        //                 string sectionRaw = SafeCol(row, "Section");
        //                 if (int.TryParse(sectionRaw, out int secId)) {
        //                     sectionVal = secId;
        //                 } else if (!string.IsNullOrWhiteSpace(sectionRaw)) {
        //                     SqlCommand cmdSec = new SqlCommand("SELECT TOP 1 SectionId FROM Section WHERE SectionName = @name", con);
        //                     cmdSec.Parameters.AddWithValue("@name", sectionRaw);
        //                     object secResult = cmdSec.ExecuteScalar();
        //                     if (secResult != null) sectionVal = Convert.ToInt32(secResult);
        //                 }

        //                 SqlCommand cmdAdm = new SqlCommand(@"INSERT INTO AdmissionDetails (EnqID, RegistrationID, AdmissionNumber, SchoolID, StudentID, Session, Class, Section, House, Status, EnteredBy, EnteredDate) VALUES (0, 0, @AdmissionNumber, @SchoolID, @StudentID, @Session, @Class, @Section, @House, 1, @EnteredBy, GETDATE())", con);
        //                 cmdAdm.Parameters.AddWithValue("@AdmissionNumber", admNo);
        //                 cmdAdm.Parameters.AddWithValue("@SchoolID", schoolId);
        //                 cmdAdm.Parameters.AddWithValue("@StudentID", newStudentId);
        //                 cmdAdm.Parameters.AddWithValue("@Session", sessionVal);
        //                 cmdAdm.Parameters.AddWithValue("@Class", classVal);
        //                 cmdAdm.Parameters.AddWithValue("@Section", sectionVal);
        //                 // Resolve House name → HouseID
        //                 int houseVal = -1;
        //                 string houseRaw = SafeCol(row, "House");
        //                 if (int.TryParse(houseRaw, out int hId)) {
        //                     houseVal = hId;
        //                 } else if (!string.IsNullOrWhiteSpace(houseRaw)) {
        //                     SqlCommand cmdHouse = new SqlCommand("SELECT TOP 1 HouseID FROM HouseMaster WHERE HouseName = @name", con);
        //                     cmdHouse.Parameters.AddWithValue("@name", houseRaw);
        //                     object houseResult = cmdHouse.ExecuteScalar();
        //                     if (houseResult != null) houseVal = Convert.ToInt32(houseResult);
        //                 }
        //                 cmdAdm.Parameters.AddWithValue("@House", houseVal);
        //                 cmdAdm.Parameters.AddWithValue("@EnteredBy", userid);
        //                  cmdAdm.ExecuteNonQuery();
        //                  importedCount++;
        //              }

        //              SqlCommand cmdClear = new SqlCommand("DELETE FROM AdmissionDetailsMaster WHERE EnteredBy = @EnteredBy AND SchoolID = @SchoolId", con);
        //              cmdClear.Parameters.AddWithValue("@EnteredBy", userid);
        //              cmdClear.Parameters.AddWithValue("@SchoolId", schoolId);
        //              cmdClear.ExecuteNonQuery();

        //              return new { success = importedCount > 0, message = "Record insert successfully", count = importedCount };
        //          }
        //      }
        //      catch (Exception ex)
        //      {
        //          return new { success = false, message = ex.Message };
        //      }
        //  }


        public object ConfirmBulkAdmission(string userid, int schoolId)
{
    try
    {
        using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
        {
            con.Open();

            DataTable validDt = new DataTable();
            SqlCommand cmdFetch = new SqlCommand(@"SELECT * FROM AdmissionDetailsMaster WHERE EnteredBy = @EnteredBy AND SchoolID = @SchoolId AND IsValid = 1", con);
            cmdFetch.Parameters.AddWithValue("@EnteredBy", userid);
            cmdFetch.Parameters.AddWithValue("@SchoolId", schoolId);
            new SqlDataAdapter(cmdFetch).Fill(validDt);

            if (validDt.Rows.Count == 0)
                return new { success = false, message = "No valid records to import" };

            int importedCount = 0;
            foreach (DataRow row in validDt.Rows)
            {
                Console.WriteLine("[ImportDebug] confirm row firstName=" + SafeCol(row, "FirstName") + " GName=" + SafeCol(row, "GName") + " FatherName=" + SafeCol(row, "FatherName") + " MotherName=" + SafeCol(row, "MotherName"));
                // ============ NEW: Insert ParentDetails FIRST so we get ParentID ============
                // Title columns in ParentDetails store TitleMaster.TitleID (int), but Excel carries
                // plain text ("Mr", "Mr.", "Mrs"). Resolve text -> TitleID up front, otherwise the
                // listing query (JOIN TitleMaster ON TitleID = FatherTitle) fails on the text value.
                object fatherTitleVal = ResolveTitleId(SafeCol(row, "FatherTitle"), con);
                object motherTitleVal = ResolveTitleId(SafeCol(row, "MotherTitle"), con);
                object gurTitleVal = ResolveTitleId(SafeCol(row, "GurTitle"), con);
                SqlCommand cmdParent = new SqlCommand(@"INSERT INTO ParentDetails (FatherTitle, FatherName, F_Qualification, F_Occupation, F_ContactNo, F_Email, MotherTitle, MotherName, M_Qualification, M_Occupation, M_ContactNo, M_Email, GuardianTitle, GName, G_Qualification, G_Occupation, Gur_Mobile, Gur_Email) VALUES (@FatherTitle, @FatherName, @F_Qualification, @F_Occupation, @F_ContactNo, @F_Email, @MotherTitle, @MotherName, @M_Qualification, @M_Occupation, @M_ContactNo, @M_Email, @GuardianTitle, @GName, @G_Qualification, @G_Occupation, @Gur_Mobile, @Gur_Email); SELECT SCOPE_IDENTITY();", con);
                cmdParent.Parameters.AddWithValue("@FatherTitle", fatherTitleVal);
                cmdParent.Parameters.AddWithValue("@FatherName", SafeCol(row, "FatherName"));
                cmdParent.Parameters.AddWithValue("@F_Qualification", GetIntSafe(row, "F_Qualification"));
                cmdParent.Parameters.AddWithValue("@F_Occupation", GetIntSafe(row, "F_Occupation"));
                cmdParent.Parameters.AddWithValue("@F_ContactNo", SafeCol(row, "F_ContactNo"));
                cmdParent.Parameters.AddWithValue("@F_Email", SafeCol(row, "F_Email"));
                cmdParent.Parameters.AddWithValue("@MotherTitle", motherTitleVal);
                cmdParent.Parameters.AddWithValue("@MotherName", SafeCol(row, "MotherName"));
                cmdParent.Parameters.AddWithValue("@M_Qualification", GetIntSafe(row, "M_Qualification"));
                cmdParent.Parameters.AddWithValue("@M_Occupation", GetIntSafe(row, "M_Occupation"));
                cmdParent.Parameters.AddWithValue("@M_ContactNo", SafeCol(row, "M_ContactNo"));
                cmdParent.Parameters.AddWithValue("@M_Email", SafeCol(row, "M_Email"));
                cmdParent.Parameters.AddWithValue("@GuardianTitle", gurTitleVal);
                cmdParent.Parameters.AddWithValue("@GName", SafeCol(row, "GName"));
                cmdParent.Parameters.AddWithValue("@G_Qualification", GetIntSafe(row, "G_Qualification"));
                cmdParent.Parameters.AddWithValue("@G_Occupation", GetIntSafe(row, "G_Occupation"));
                cmdParent.Parameters.AddWithValue("@Gur_Mobile", SafeCol(row, "Gur_Mobile"));
                cmdParent.Parameters.AddWithValue("@Gur_Email", SafeCol(row, "Gur_Email"));
                int newParentId = Convert.ToInt32(cmdParent.ExecuteScalar());
                // ==============================================================================

                // ============ NEW: Insert AddressDetails and capture its ID ============
                SqlCommand cmdAddr = new SqlCommand(@"INSERT INTO AddressDetails (per_Address, per_Post, per_PinCode, per_City, per_State, per_Country, per_Thana, per_Tahsil, cor_Address, cor_Post, cor_PinCode, cor_City, cor_State, cor_Country, cor_Thana, cor_Tahsil) VALUES (@per_Address, @per_Post, @per_PinCode, @per_City, @per_State, @per_Country, @per_Thana, @per_Tahsil, @cor_Address, @cor_Post, @cor_PinCode, @cor_City, @cor_State, @cor_Country, @cor_Thana, @cor_Tahsil); SELECT SCOPE_IDENTITY();", con);
                cmdAddr.Parameters.AddWithValue("@per_Address", SafeCol(row, "Per_Address"));
                cmdAddr.Parameters.AddWithValue("@per_Post", SafeCol(row, "Per_Post"));
                cmdAddr.Parameters.AddWithValue("@per_PinCode", SafeCol(row, "Per_PinCode"));
                cmdAddr.Parameters.AddWithValue("@per_City", GetIntSafe(row, "Per_City"));
                cmdAddr.Parameters.AddWithValue("@per_State", GetIntSafe(row, "Per_State"));
                cmdAddr.Parameters.AddWithValue("@per_Country", GetIntSafe(row, "Per_Country"));
                cmdAddr.Parameters.AddWithValue("@per_Thana", SafeCol(row, "Per_Thana"));
                cmdAddr.Parameters.AddWithValue("@per_Tahsil", SafeCol(row, "Per_Tahsil"));
                cmdAddr.Parameters.AddWithValue("@cor_Address", SafeCol(row, "Cor_Address"));
                cmdAddr.Parameters.AddWithValue("@cor_Post", SafeCol(row, "Cor_Post"));
                cmdAddr.Parameters.AddWithValue("@cor_PinCode", SafeCol(row, "Cor_PinCode"));
                cmdAddr.Parameters.AddWithValue("@cor_City", GetIntSafe(row, "Cor_City"));
                cmdAddr.Parameters.AddWithValue("@cor_State", GetIntSafe(row, "Cor_State"));
                cmdAddr.Parameters.AddWithValue("@cor_Country", GetIntSafe(row, "Cor_Country"));
                cmdAddr.Parameters.AddWithValue("@cor_Thana", SafeCol(row, "Cor_Thana"));
                cmdAddr.Parameters.AddWithValue("@cor_Tahsil", SafeCol(row, "Cor_Tahsil"));
                int newAddressId = Convert.ToInt32(cmdAddr.ExecuteScalar());
                // ==============================================================================

                // ============ FIX: StudentDetails INSERT ab ParentID + AddressID ke sath ============
                SqlCommand cmdStudent = new SqlCommand(@"INSERT INTO StudentDetails (FirstName, MiddleName, LastName, DOB, Gender, Religion, AadharNo, PanNo, Category, SubCategory, TransportFacility, RTE_Student, ParentID, AddressID) VALUES (@FirstName, @MiddleName, @LastName, @DOB, @Gender, @Religion, @AadharNo, @PanNo, @Category, @SubCategory, @TransportFacility, @RTE_Student, @ParentID, @AddressID); SELECT SCOPE_IDENTITY();", con);
                cmdStudent.Parameters.AddWithValue("@FirstName", SafeCol(row, "FirstName"));
                cmdStudent.Parameters.AddWithValue("@MiddleName", SafeCol(row, "MiddleName"));
                cmdStudent.Parameters.AddWithValue("@LastName", SafeCol(row, "LastName"));
                cmdStudent.Parameters.AddWithValue("@DOB", SafeCol(row, "DOB"));
                cmdStudent.Parameters.AddWithValue("@Gender", SafeCol(row, "Gender"));
                // Resolve Religion name → ReligionID
                int religionVal = -1;
                string religionRaw = SafeCol(row, "Religion");
                if (int.TryParse(religionRaw, out int rId)) {
                    religionVal = rId;
                } else if (!string.IsNullOrWhiteSpace(religionRaw)) {
                    SqlCommand cmdRel = new SqlCommand("SELECT TOP 1 ReligionID FROM ReligionMaster WHERE ReligionName = @name", con);
                    cmdRel.Parameters.AddWithValue("@name", religionRaw);
                    object relResult = cmdRel.ExecuteScalar();
                    if (relResult != null) religionVal = Convert.ToInt32(relResult);
                }
                cmdStudent.Parameters.AddWithValue("@Religion", religionVal);
                cmdStudent.Parameters.AddWithValue("@AadharNo", SafeCol(row, "AadharNo"));
                cmdStudent.Parameters.AddWithValue("@PanNo", SafeCol(row, "PanNo"));
                // Resolve Category name → CategoryID
                int categoryVal = -1;
                string categoryRaw = SafeCol(row, "Category");
                if (int.TryParse(categoryRaw, out int catId)) {
                    categoryVal = catId;
                } else if (!string.IsNullOrWhiteSpace(categoryRaw)) {
                    SqlCommand cmdCat = new SqlCommand("SELECT TOP 1 CategoryID FROM Category WHERE CategoryName = @name", con);
                    cmdCat.Parameters.AddWithValue("@name", categoryRaw);
                    object catResult = cmdCat.ExecuteScalar();
                    if (catResult != null) categoryVal = Convert.ToInt32(catResult);
                }
                cmdStudent.Parameters.AddWithValue("@Category", categoryVal);
                // Resolve SubCategory name → SubCategoryID
                int subCatVal = -1;
                string subCatRaw = SafeCol(row, "SubCategory");
                if (int.TryParse(subCatRaw, out int scId)) {
                    subCatVal = scId;
                } else if (!string.IsNullOrWhiteSpace(subCatRaw)) {
                    SqlCommand cmdSC = new SqlCommand("SELECT TOP 1 SubCategoryID FROM SubCategory WHERE SubCategoryname = @name", con);
                    cmdSC.Parameters.AddWithValue("@name", subCatRaw);
                    object scResult = cmdSC.ExecuteScalar();
                    if (scResult != null) subCatVal = Convert.ToInt32(scResult);
                }
                cmdStudent.Parameters.AddWithValue("@SubCategory", subCatVal);
                cmdStudent.Parameters.AddWithValue("@TransportFacility", SafeCol(row, "TransportFacility") == "true" ? 1 : 0);
                cmdStudent.Parameters.AddWithValue("@RTE_Student", SafeCol(row, "RTE_Student") == "true" ? 1 : 0);
                cmdStudent.Parameters.AddWithValue("@ParentID", newParentId);
                cmdStudent.Parameters.AddWithValue("@AddressID", newAddressId);
                int newStudentId = Convert.ToInt32(cmdStudent.ExecuteScalar());
                // ==============================================================================

                SqlCommand cmdAdmNo = new SqlCommand("SELECT ISNULL(MAX(AdmissionID),0)+1 FROM AdmissionDetails", con);
                int nextNum = Convert.ToInt32(cmdAdmNo.ExecuteScalar());
                string admNo = "ADM/" + schoolId.ToString("D3") + "/01/" + nextNum.ToString("D6");

                // Resolve Session name → SessionID
                int sessionVal = -1;
                string sessionRaw = SafeCol(row, "Session");
                if (int.TryParse(sessionRaw, out int sId)) {
                    sessionVal = sId;
                } else if (!string.IsNullOrWhiteSpace(sessionRaw)) {
                    SqlCommand cmdSess = new SqlCommand("SELECT TOP 1 SessionID FROM SessionMaster WHERE SessionName = @name", con);
                    cmdSess.Parameters.AddWithValue("@name", sessionRaw);
                    object sessResult = cmdSess.ExecuteScalar();
                    if (sessResult != null) sessionVal = Convert.ToInt32(sessResult);
                }

                // Resolve Class name → ClassId
                int classVal = -1;
                string classRaw = SafeCol(row, "Class");
                if (int.TryParse(classRaw, out int cId)) {
                    classVal = cId;
                } else if (!string.IsNullOrWhiteSpace(classRaw)) {
                    SqlCommand cmdCls = new SqlCommand("SELECT TOP 1 classId FROM [Class] WHERE ClassName = @name", con);
                    cmdCls.Parameters.AddWithValue("@name", classRaw);
                    object clsResult = cmdCls.ExecuteScalar();
                    if (clsResult != null) classVal = Convert.ToInt32(clsResult);
                }

                // Resolve Section name → SectionID
                int sectionVal = -1;
                string sectionRaw = SafeCol(row, "Section");
                if (int.TryParse(sectionRaw, out int secId)) {
                    sectionVal = secId;
                } else if (!string.IsNullOrWhiteSpace(sectionRaw)) {
                    SqlCommand cmdSec = new SqlCommand("SELECT TOP 1 SectionId FROM Section WHERE SectionName = @name", con);
                    cmdSec.Parameters.AddWithValue("@name", sectionRaw);
                    object secResult = cmdSec.ExecuteScalar();
                    if (secResult != null) sectionVal = Convert.ToInt32(secResult);
                }

                // ============ FIX: IsActive = 1 add kiya, warna listing (IsActive=1 filter) mein bulk students kabhi dikhte hi nahi ============
                SqlCommand cmdAdm = new SqlCommand(@"INSERT INTO AdmissionDetails (EnqID, RegistrationID, AdmissionNumber, SchoolID, StudentID, Session, Class, Section, House, Status, IsActive, EnteredBy, EnteredDate) VALUES (0, 0, @AdmissionNumber, @SchoolID, @StudentID, @Session, @Class, @Section, @House, 1, 1, @EnteredBy, GETDATE())", con);
                cmdAdm.Parameters.AddWithValue("@AdmissionNumber", admNo);
                cmdAdm.Parameters.AddWithValue("@SchoolID", schoolId);
                cmdAdm.Parameters.AddWithValue("@StudentID", newStudentId);
                cmdAdm.Parameters.AddWithValue("@Session", sessionVal);
                cmdAdm.Parameters.AddWithValue("@Class", classVal);
                cmdAdm.Parameters.AddWithValue("@Section", sectionVal);
                // Resolve House name → HouseID
                int houseVal = -1;
                string houseRaw = SafeCol(row, "House");
                if (int.TryParse(houseRaw, out int hId)) {
                    houseVal = hId;
                } else if (!string.IsNullOrWhiteSpace(houseRaw)) {
                    SqlCommand cmdHouse = new SqlCommand("SELECT TOP 1 HouseID FROM HouseMaster WHERE HouseName = @name", con);
                    cmdHouse.Parameters.AddWithValue("@name", houseRaw);
                    object houseResult = cmdHouse.ExecuteScalar();
                    if (houseResult != null) houseVal = Convert.ToInt32(houseResult);
                }
                cmdAdm.Parameters.AddWithValue("@House", houseVal);
                cmdAdm.Parameters.AddWithValue("@EnteredBy", userid);
                cmdAdm.ExecuteNonQuery();
                importedCount++;
            }

            SqlCommand cmdClear = new SqlCommand("DELETE FROM AdmissionDetailsMaster WHERE EnteredBy = @EnteredBy AND SchoolID = @SchoolId", con);
            cmdClear.Parameters.AddWithValue("@EnteredBy", userid);
            cmdClear.Parameters.AddWithValue("@SchoolId", schoolId);
            cmdClear.ExecuteNonQuery();

            return new { success = importedCount > 0, message = "Record insert successfully", count = importedCount };
        }
    }
    catch (Exception ex)
    {
        return new { success = false, message = ex.Message };
    }
}

         public int saveAction(int id, string mode)
         {
             int Result;
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);
                     cmd.CommandType = CommandType.StoredProcedure;
                     cmd.Parameters.AddWithValue("@Id", id);
                     cmd.Parameters.AddWithValue("@optMode", mode);
                     SqlParameter outputParam = cmd.Parameters.Add("@result", SqlDbType.Int);
                     outputParam.Direction = ParameterDirection.Output;
                     con.Open();
                     cmd.ExecuteNonQuery();
                     con.Close();
                     Result = Convert.ToInt32(outputParam.Value);
                 }
             }
             catch (Exception ex) { Result = 0; }
             return Result;
         }



         public DataSet AdmFilter(string StudentType, int FSession, int FStream, int Fclass, int Fsection, int FAdmissionCategory, int FStatus, string startDate, string endDate, int Schoolid, string userid, string selectedColumns, int admStatus = 1, int rteFilter = -1, int includeDeleted = 0)
         {
             DataSet dt = new DataSet();
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {


                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);
                     cmd.CommandType = CommandType.StoredProcedure;
                     //cmd.Parameters.AddWithValue("@StudentType", StudentType);
                     cmd.Parameters.AddWithValue("@Session", FSession);
                     //cmd.Parameters.AddWithValue("@Wing", FWing);
                     cmd.Parameters.AddWithValue("@class", Fclass);
                     cmd.Parameters.AddWithValue("@section", Fsection);
                     cmd.Parameters.AddWithValue("@Stream", FStream);
                     cmd.Parameters.AddWithValue("@AdmCategory", FAdmissionCategory);
                     cmd.Parameters.AddWithValue("@Schoolid", Schoolid);
                     cmd.Parameters.AddWithValue("@Status", FStatus);
                     cmd.Parameters.AddWithValue("@IsActiveFilter", admStatus);
                     cmd.Parameters.AddWithValue("@selectedColumns", selectedColumns);
                     cmd.Parameters.AddWithValue("@userid", userid);

                     if (startDate == null && endDate == null)
                     {
                         cmd.Parameters.AddWithValue("@StartDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
                         cmd.Parameters.AddWithValue("@EndDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
                     }
                     else if (startDate != null && endDate == null)
                     {
                         cmd.Parameters.AddWithValue("@EndDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
                         cmd.Parameters.AddWithValue("@StartDate", Convert.ToDateTime(startDate, ci).Date);

                     }
                     else if (startDate == null && endDate != null)
                     {
                         cmd.Parameters.AddWithValue("@StartDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
                         cmd.Parameters.AddWithValue("@EndDate", Convert.ToDateTime(endDate, ci).Date);

                     }
                     else
                     {
                         cmd.Parameters.AddWithValue("@StartDate", Convert.ToDateTime(startDate, ci).Date);
                         cmd.Parameters.AddWithValue("@EndDate", Convert.ToDateTime(endDate, ci).Date);
                     }
                     cmd.Parameters.AddWithValue("@optMode", "AdmFilter");
                     con.Open();
                     SqlDataAdapter da = new SqlDataAdapter(cmd);
                     da.Fill(dt);
                     con.Close();

                     // Deleted records and the RTE filter are applied here so the
                     // stored procedure keeps working unchanged.
                     ApplyStudentRowFilters(dt, Schoolid, rteFilter, includeDeleted);

                     // Post-process: Add SectionName column to Table2 (data rows)
                     if (dt.Tables.Count > 2 && dt.Tables[2].Rows.Count > 0)
                     {
                         DataTable dataTbl = dt.Tables[2];
                         if (dataTbl.Columns.Contains("Section") && !dataTbl.Columns.Contains("SectionName"))
                         {
                             dataTbl.Columns.Add("SectionName", typeof(string));
                             DataTable secMap = new DataTable();
                             SqlCommand cmdSec = new SqlCommand("SELECT SectionID, SectionName FROM Section", con);
                             con.Open();
                             new SqlDataAdapter(cmdSec).Fill(secMap);
                             con.Close();

                             var secLookup = new Dictionary<int, string>();
                             foreach (DataRow r in secMap.Rows)
                             {
                                 secLookup[Convert.ToInt32(r["SectionID"])] = r["SectionName"].ToString();
                             }

                             foreach (DataRow row in dataTbl.Rows)
                             {
                                 if (row["Section"] != DBNull.Value)
                                 {
                                     int secVal = 0;
                                     if (int.TryParse(row["Section"].ToString(), out secVal) && secLookup.ContainsKey(secVal))
                                         row["SectionName"] = secLookup[secVal];
                                 }
                             }
                         }
                     }
                 }
             }
             catch (Exception ex)
             {

             }
             return dt;
         }

         /// <summary>
         /// Removes soft-deleted admissions from the listing and applies the RTE
         /// filter. Deleting a record only flags AdmissionDetails.IsDeleted, so
         /// without this the deleted rows would reappear as "inactive students".
         /// </summary>
         private void ApplyStudentRowFilters(DataSet ds, int schoolId, int rteFilter, int includeDeleted)
         {
             if (ds == null || ds.Tables.Count < 3) return;
             DataTable dataTbl = ds.Tables[2];
             if (dataTbl == null || !dataTbl.Columns.Contains("AdmissionID")) return;

             HashSet<int> deletedIds = GetDeletedAdmissionIds(schoolId);

             for (int i = dataTbl.Rows.Count - 1; i >= 0; i--)
             {
                 DataRow row = dataTbl.Rows[i];
                 int admissionId = 0;
                 if (row["AdmissionID"] != DBNull.Value)
                     int.TryParse(Convert.ToString(row["AdmissionID"]), out admissionId);

                 if (includeDeleted != 1 && admissionId > 0 && deletedIds.Contains(admissionId))
                 {
                     dataTbl.Rows.RemoveAt(i);
                     continue;
                 }

                 if (rteFilter == 1 || rteFilter == 0)
                 {
                     bool isRte = false;
                     if (dataTbl.Columns.Contains("RTE_Student") && row["RTE_Student"] != DBNull.Value)
                     {
                         int flag;
                         if (int.TryParse(Convert.ToString(row["RTE_Student"]), out flag))
                             isRte = flag == 1;
                     }

                     if ((rteFilter == 1 && !isRte) || (rteFilter == 0 && isRte))
                         dataTbl.Rows.RemoveAt(i);
                 }
             }

             dataTbl.AcceptChanges();
         }

         /// <summary>Admission ids flagged as deleted for a school.</summary>
         public HashSet<int> GetDeletedAdmissionIds(int schoolId)
         {
             var ids = new HashSet<int>();
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     SqlCommand cmd = new SqlCommand(
                         "SELECT AdmissionID FROM AdmissionDetails WHERE SchoolID = @SchoolID AND ISNULL(IsDeleted, 0) = 1", con);
                     cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                     con.Open();
                     using (SqlDataReader rdr = cmd.ExecuteReader())
                     {
                         while (rdr.Read())
                         {
                             if (rdr[0] != DBNull.Value) ids.Add(Convert.ToInt32(rdr[0]));
                         }
                     }
                     con.Close();
                 }
             }
             catch (Exception ex)
             {
                 System.Diagnostics.Debug.WriteLine("[GetDeletedAdmissionIds] " + ex.Message);
             }
             return ids;
         }

         // =====================================================================
         // RTE ADMISSION APPROVAL
         // When RTE is selected in the admission form the admission is saved as
         // usual but the RTE benefit stays PENDING until a higher authority
         // (Admin / SuperAdmin / Principal) approves it.
         // =====================================================================

         /// <summary>True for Admin / SuperAdmin / Principal.</summary>
         public bool IsRteApprover(string userId)
         {
             if (string.IsNullOrWhiteSpace(userId)) return false;
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     SqlCommand cmd = new SqlCommand(@"
                         SELECT COUNT(1) FROM AspNetUserRoles ur
                         INNER JOIN AspNetRoles r ON r.Id = ur.RoleId
                         WHERE ur.UserId = @UserId AND r.Name IN ('Admin', 'SuperAdmin', 'Principal')", con);
                     cmd.Parameters.AddWithValue("@UserId", userId);
                     con.Open();
                     object value = cmd.ExecuteScalar();
                     con.Close();
                     return value != null && value != DBNull.Value && Convert.ToInt32(value) > 0;
                 }
             }
             catch (Exception ex)
             {
                 System.Diagnostics.Debug.WriteLine("[IsRteApprover] " + ex.Message);
                 return false;
             }
         }

         /// <summary>
         /// Flags an RTE admission as waiting for approval. Approvals that were
         /// already given are left untouched, and clearing the RTE flag clears
         /// the approval state.
         /// </summary>
         public void SyncRteApprovalState(int admissionId, int schoolId, bool isRte, string declaredBy)
         {
             if (admissionId <= 0) return;
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     string sql = isRte
                         ? @"UPDATE AdmissionDetails
                            SET RTEApprovalStatus = CASE WHEN RTEApprovalStatus IS NULL THEN 'Pending' ELSE RTEApprovalStatus END,
                                RTEDeclaredBy = ISNULL(RTEDeclaredBy, @DeclaredBy),
                                RTEDeclaredOn = ISNULL(RTEDeclaredOn, GETDATE())
                            WHERE AdmissionID = @AdmissionID AND SchoolID = @SchoolID"
                         : @"UPDATE AdmissionDetails
                            SET RTEApprovalStatus = NULL, RTEApprovedBy = NULL, RTEApprovedOn = NULL, RTEApprovalRemarks = NULL
                            WHERE AdmissionID = @AdmissionID AND SchoolID = @SchoolID";

                     SqlCommand cmd = new SqlCommand(sql, con);
                     cmd.Parameters.AddWithValue("@AdmissionID", admissionId);
                     cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                     if (isRte) cmd.Parameters.AddWithValue("@DeclaredBy", (object)declaredBy ?? DBNull.Value);
                     con.Open();
                     cmd.ExecuteNonQuery();
                     con.Close();
                 }
             }
             catch (Exception ex)
             {
                 System.Diagnostics.Debug.WriteLine("[SyncRteApprovalState] " + ex.Message);
             }
         }

         /// <summary>RTE admissions of a school (status: '' = all, Pending, Approved, Rejected).</summary>
         public DataTable GetRteApprovals(int schoolId, string status, string search, out string error)
         {
             DataTable dt = new DataTable();
             error = "";
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     SqlCommand cmd = new SqlCommand(@"
                         SELECT a.AdmissionID,
                                ISNULL(a.AdmissionNumber, '') AS AdmissionNumber,
                                LTRIM(RTRIM(ISNULL(s.FirstName,'') + ' ' + ISNULL(s.MiddleName,'') + ' ' + ISNULL(s.LastName,''))) AS StudentName,
                                ISNULL(c.ClassName, '') AS ClassName,
                                ISNULL(sec.SectionName, ISNULL(c.ClassSectionName, '')) AS SectionName,
                                ISNULL(ses.SessionName, '') AS SessionName,
                                ISNULL(s.RTE_Student_Base, '') AS RTEBase,
                                ISNULL(s.RTE_CertificateNo, '') AS CertificateNo,
                                ISNULL(a.RTEApprovalStatus, 'Pending') AS ApprovalStatus,
                                ISNULL(a.RTEDeclaredBy, '') AS DeclaredBy,
                                CASE WHEN a.RTEDeclaredOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), a.RTEDeclaredOn, 120) END AS DeclaredOn,
                                ISNULL(a.RTEApprovedBy, '') AS ApprovedBy,
                                CASE WHEN a.RTEApprovedOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), a.RTEApprovedOn, 120) END AS ApprovedOn,
                                ISNULL(a.RTEApprovalRemarks, '') AS ApprovalRemarks,
                                ISNULL(a.IsActive, 0) AS IsActive
                         FROM AdmissionDetails a
                         INNER JOIN StudentDetails s ON s.StudentID = a.StudentID
                         LEFT JOIN Class c ON c.classId = a.Class
                         LEFT JOIN Section sec ON sec.SectionId = a.Section
                         LEFT JOIN SessionMaster ses ON ses.SessionID = a.Session
                         WHERE a.SchoolID = @SchoolID
                           AND ISNULL(a.IsDeleted, 0) = 0
                           AND ISNULL(s.RTE_Student, 0) = 1
                           AND (@Status = '' OR ISNULL(a.RTEApprovalStatus, 'Pending') = @Status)
                           AND (@Search = '' OR a.AdmissionNumber LIKE @SearchLike
                                OR s.FirstName LIKE @SearchLike OR s.LastName LIKE @SearchLike)
                         ORDER BY CASE WHEN ISNULL(a.RTEApprovalStatus, 'Pending') = 'Pending' THEN 0 ELSE 1 END,
                                  a.AdmissionID DESC", con);
                     cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                     cmd.Parameters.AddWithValue("@Status", status ?? "");
                     cmd.Parameters.AddWithValue("@Search", search ?? "");
                     cmd.Parameters.AddWithValue("@SearchLike", "%" + (search ?? "").Trim() + "%");
                     con.Open();
                     SqlDataAdapter da = new SqlDataAdapter(cmd);
                     da.Fill(dt);
                     con.Close();
                 }
             }
             catch (Exception ex)
             {
                 System.Diagnostics.Debug.WriteLine("[GetRteApprovals] " + ex.Message);
                 error = ex.Message;
             }
             return dt;
         }

         /// <summary>Approves or rejects the RTE benefit of an admission.</summary>
         public void ReviewRteApproval(int admissionId, int schoolId, bool approve, string authorityEmail,
                                       string remarks, out int result, out string message)
         {
             result = 0;
             message = "";
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     SqlCommand cmd = new SqlCommand(@"
                         UPDATE AdmissionDetails
                         SET RTEApprovalStatus = @Status,
                             RTEApprovedBy = @ApprovedBy,
                             RTEApprovedOn = GETDATE(),
                             RTEApprovalRemarks = @Remarks
                         WHERE AdmissionID = @AdmissionID AND SchoolID = @SchoolID
                           AND ISNULL(IsDeleted, 0) = 0", con);
                     cmd.Parameters.AddWithValue("@Status", approve ? "Approved" : "Rejected");
                     cmd.Parameters.AddWithValue("@ApprovedBy", (object)authorityEmail ?? DBNull.Value);
                     cmd.Parameters.AddWithValue("@Remarks", string.IsNullOrWhiteSpace(remarks) ? (object)DBNull.Value : remarks.Trim());
                     cmd.Parameters.AddWithValue("@AdmissionID", admissionId);
                     cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                     con.Open();
                     result = cmd.ExecuteNonQuery();
                     con.Close();

                     message = result > 0
                         ? (approve ? "RTE admission approved." : "RTE admission rejected.")
                         : "This RTE admission was not found.";
                 }
             }
             catch (Exception ex)
             {
                 result = 0;
                 message = "Unable to save the RTE decision: " + ex.Message;
             }
         }

         /// <summary>Number of RTE admissions still waiting for approval.</summary>
         public int CountPendingRteApprovals(int schoolId)
         {
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     SqlCommand cmd = new SqlCommand(@"
                         SELECT COUNT(1)
                         FROM AdmissionDetails a
                         INNER JOIN StudentDetails s ON s.StudentID = a.StudentID
                         WHERE a.SchoolID = @SchoolID
                           AND ISNULL(a.IsDeleted, 0) = 0
                           AND ISNULL(s.RTE_Student, 0) = 1
                           AND ISNULL(a.RTEApprovalStatus, 'Pending') = 'Pending'", con);
                     cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                     con.Open();
                     object value = cmd.ExecuteScalar();
                     con.Close();
                     return value == null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
                 }
             }
             catch (Exception ex)
             {
                 System.Diagnostics.Debug.WriteLine("[CountPendingRteApprovals] " + ex.Message);
                 return 0;
             }
         }

         public int CheckAdmNo(int SchoolID, string StudentADM)
         {
             int result = 0;
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);

                     cmd.CommandType = CommandType.StoredProcedure;
                     cmd.Parameters.AddWithValue("@SchoolID", SchoolID);
                     cmd.Parameters.AddWithValue("@AdmissionNo", StudentADM);
                     cmd.Parameters.AddWithValue("@optmode", "CheckAdmNo");
                     SqlParameter outputParam2 = cmd.Parameters.Add("@Result", SqlDbType.Int);
                     outputParam2.Direction = ParameterDirection.Output;
                     con.Open();
                     cmd.ExecuteNonQuery();
                     con.Close();
                     result = Convert.ToInt32(outputParam2.Value);

                 }
             }
             catch (Exception ex)
             {
             }
             return result;
         }

         public List<SelectListItem> GetDropdownList(string action)
         {
             List<SelectListItem> list = new();

             using SqlConnection con = new SqlConnection(
                 GetConnection().GetSection("ConnectionStrings")
                 .GetSection("DefaultConnection").Value);

             using SqlCommand cmd = new SqlCommand("SP_StudentGatePassCrud", con);
             cmd.CommandType = CommandType.StoredProcedure;
             cmd.Parameters.AddWithValue("@Action", action);

             con.Open();
             using SqlDataReader dr = cmd.ExecuteReader();

             while (dr.Read())
             {
                 list.Add(new SelectListItem
                 {
                     Value = dr[0].ToString(),
                     Text = dr[1].ToString()
                 });
             }

             return list;
         }

         public DataTable getStudentList(int classId, int sectionId)
         {
             DataTable dt = new DataTable();
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {

                     SqlCommand cmd = new SqlCommand("SP_StudentGatePassCrud", con);
                     cmd.CommandType = CommandType.StoredProcedure;
                     cmd.Parameters.AddWithValue("@ClassId", classId);
                     cmd.Parameters.AddWithValue("@SectionId", sectionId);
                     cmd.Parameters.AddWithValue("@Action", "GetStudentsList");
                     con.Open();
                     SqlDataAdapter da = new SqlDataAdapter(cmd);
                     da.Fill(dt);
                     con.Close();
                 }
             }
             catch (Exception ex)
             {

             }
             return dt;
         }



         public DataTable AutoSearchStudent(string term)
         {
             DataTable dt = new DataTable();
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     SqlCommand cmd = new SqlCommand("SP_StudentGatePassCrud", con);
                     cmd.CommandType = CommandType.StoredProcedure;
                     cmd.Parameters.AddWithValue("@SearchText", term);
                     cmd.Parameters.AddWithValue("@Action", "AutoSearchStudent");
                     con.Open();
                     SqlDataAdapter da = new SqlDataAdapter(cmd);
                     da.Fill(dt);
                     con.Close();
                 }
             }
             catch (Exception ex)
             {

             }
             return dt;
         }

         public DataTable AutoSearchIssuedBy(string term)
         {
             DataTable dt = new DataTable();
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     SqlCommand cmd = new SqlCommand("SP_StudentGatePassCrud", con);
                     cmd.CommandType = CommandType.StoredProcedure;
                     cmd.Parameters.AddWithValue("@SearchText", term);
                     cmd.Parameters.AddWithValue("@Action", "AutoSearchIssuedBy");
                     con.Open();
                     SqlDataAdapter da = new SqlDataAdapter(cmd);
                     da.Fill(dt);
                     con.Close();
                 }
             }
             catch (Exception ex)
             {

             }
             return dt;
         }

         public int SaveGatePassDetails(StudentGatePass obj, string studentDetailsJSON, string action)
         {
             try
             {
                 using SqlConnection con = new SqlConnection(
                     GetConnection().GetSection("ConnectionStrings")
                                    .GetSection("DefaultConnection").Value);

                 using SqlCommand cmd = new SqlCommand("SP_StudentGatePassCrud", con);
                 cmd.CommandType = CommandType.StoredProcedure;

                 cmd.Parameters.Add("@GatePassId", SqlDbType.Int).Value = obj.GatePassId;
                 cmd.Parameters.Add("@IssueMode", SqlDbType.NVarChar, 10).Value = obj.IssueMode ?? (object)DBNull.Value;
                 cmd.Parameters.Add("@StudentDetailsJson", SqlDbType.NVarChar).Value = studentDetailsJSON;
                 cmd.Parameters.Add("@Reason", SqlDbType.NVarChar, 250).Value = obj.Reason ?? (object)DBNull.Value;
                 cmd.Parameters.Add("@OutTime", SqlDbType.Time).Value = obj.OutTime ?? (object)DBNull.Value;
                 cmd.Parameters.Add("@IssuedBy", SqlDbType.NVarChar, 100).Value = obj.IssuedBy ?? (object)DBNull.Value;
                 cmd.Parameters.Add("@WhoCame", SqlDbType.NVarChar, 20).Value = obj.WhoCame ?? (object)DBNull.Value;
                 cmd.Parameters.Add("@SendSmsFather", SqlDbType.Bit).Value = obj.SendSmsFather;
                 cmd.Parameters.Add("@SendSmsMother", SqlDbType.Bit).Value = obj.SendSmsMother;
                 cmd.Parameters.Add("@SearchStuName", SqlDbType.NVarChar, 250).Value = obj.SearchStudentName ?? (object)DBNull.Value;
                 cmd.Parameters.Add("@SearchStuAdmNo", SqlDbType.NVarChar, 250).Value = obj.SearchAdmissionNumber ?? (object)DBNull.Value;
                 cmd.Parameters.Add("@SearchIssuedBy", SqlDbType.NVarChar, 250).Value = obj.SearchEmpName ?? (object)DBNull.Value;
                 cmd.Parameters.Add("@SearchStudentClassId", SqlDbType.Int).Value = obj.SearchStudentClassId;
                 cmd.Parameters.Add("@OtherName", SqlDbType.NVarChar, 250).Value = obj.OtherName ?? (object)DBNull.Value;
                 cmd.Parameters.Add("@OtherMobileNo", SqlDbType.NVarChar, 250).Value = obj.OtherMobileNo ?? (object)DBNull.Value;
                 cmd.Parameters.Add("@WhoCameBulk", SqlDbType.NVarChar, 250).Value = obj.WhoCameForBulk ?? (object)DBNull.Value;
                 cmd.Parameters.Add("@EnteredBy", SqlDbType.NVarChar, 100).Value = obj.EnteredBy;
                 cmd.Parameters.Add("@Action", SqlDbType.NVarChar, 20).Value = action;

                 cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;
                 cmd.Parameters.Add("@msgOut", SqlDbType.NVarChar, 250).Direction = ParameterDirection.Output;
                 con.Open();
                 cmd.ExecuteNonQuery();
                 con.Close();
                 return Convert.ToInt32(cmd.Parameters["@Result"].Value);
             }
             catch (Exception)
             {
                 return -1;
             }
         }

         public DataTable getStudentGatePassDetails()
         {
             DataTable dt = new DataTable();
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     SqlCommand cmd = new SqlCommand("SP_StudentGatePassCrud", con);
                     cmd.CommandType = CommandType.StoredProcedure;
                     cmd.Parameters.AddWithValue("@Action", "GatePassGrid");
                     con.Open();
                     SqlDataAdapter da = new SqlDataAdapter(cmd);
                     da.Fill(dt);
                     con.Close();
                 }
             }
             catch (Exception ex)
             {

             }
             return dt;
         }
         public StudentGatePass GetGatePassDetailById(int gatePassId)
         {
             StudentGatePass model = new StudentGatePass();
             model.BulkStudents = new List<BulkStudentGatePass>();

             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
             {
                 using (SqlCommand cmd = new SqlCommand("SP_StudentGatePassCrud", con))
                 {
                     cmd.CommandType = CommandType.StoredProcedure;
                     cmd.Parameters.AddWithValue("@Action", "GetGatePassById");
                     cmd.Parameters.AddWithValue("@GatePassId", gatePassId);

                     SqlDataAdapter da = new SqlDataAdapter(cmd);
                     DataSet ds = new DataSet();

                     con.Open();
                     da.Fill(ds);
                     con.Close();

                     if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                     {
                         DataRow r = ds.Tables[0].Rows[0];

                         model.GatePassId = r["GatePassId"] == DBNull.Value
                         ? 0
                             : Convert.ToInt32(r["GatePassId"]);

                         model.IssueMode = r["IssueMode"] == DBNull.Value
                             ? string.Empty
                             : r["IssueMode"].ToString();

                         model.Reason = r["Reason"] == DBNull.Value
                             ? string.Empty
                             : r["Reason"].ToString();

                         model.IssuedBy = r["IssuedBy"] == DBNull.Value
                             ? string.Empty
                             : r["IssuedBy"].ToString();

                         model.WhoCame = r["WhoCame"] == DBNull.Value
                             ? string.Empty
                             : r["WhoCame"].ToString();

                         model.OtherName = r["OtherName"] == DBNull.Value
                             ? string.Empty
                             : r["OtherName"].ToString();

                         model.OtherMobileNo = r["OtherMobileNo"] == DBNull.Value
                             ? string.Empty
                             : r["OtherMobileNo"].ToString();

                         model.GatePassNumber = r["GatePassNumber"] == DBNull.Value
                             ? string.Empty
                             : r["GatePassNumber"].ToString();
                         model.WhoCameForBulk = r["WhoCameBulk"] == DBNull.Value
                             ? string.Empty
                             : r["WhoCameBulk"].ToString();

                         model.OutTime = r["OutTime"] == DBNull.Value
                             ? (TimeSpan?)null
                             : (TimeSpan)r["OutTime"];

                         model.SendSmsFather = r["SendSmsFather"] == DBNull.Value
                             ? false
                             : Convert.ToBoolean(r["SendSmsFather"]);

                         model.SendSmsMother = r["SendSmsMother"] == DBNull.Value
                             ? false
                             : Convert.ToBoolean(r["SendSmsMother"]);

                         if (model.IssueMode == "Single")
                         {
                             model.StudentName = r["SearchStudentName"] == DBNull.Value
                                 ? string.Empty
                                 : r["SearchStudentName"].ToString();

                             model.SearchStudentClassId = r["SearchStudentClassId"] == DBNull.Value
                                 ? 0
                                 : Convert.ToInt32(r["SearchStudentClassId"]);

                             model.SearchStudentClassName = r["SearchStudentClassName"] == DBNull.Value
                                 ? string.Empty
                                 : r["SearchStudentClassName"].ToString();

                         }

                     }

                     if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                     {
                         model.ClassId = ds.Tables[1].Rows[0]["ClassName"] == DBNull.Value
                                         ? 0
                                         : Convert.ToInt32(ds.Tables[1].Rows[0]["ClassId"]);

                         model.SectionId = ds.Tables[1].Rows[0]["SectionId"] == DBNull.Value
                                         ? 0
                                         : Convert.ToInt32(ds.Tables[1].Rows[0]["SectionId"]);

                         model.StudentClassName = ds.Tables[1].Rows[0]["ClassName"] == DBNull.Value
                             ? string.Empty
                             : ds.Tables[1].Rows[0]["ClassName"].ToString();


                         foreach (DataRow r in ds.Tables[1].Rows)
                         {
                             model.BulkStudents.Add(new BulkStudentGatePass
                             {
                                 StudentId = r["StudentId"] == DBNull.Value ? 0 : Convert.ToInt32(r["StudentId"]),
                                 StudentName = r["StudentName"]?.ToString(),
                                 AdmissionNumber = r["AdmissionNumber"]?.ToString(),
                                 ClassId = model.ClassId,
                                 SectionId = model.SectionId,
                                 IsSelected = true
                             });
                         }

                     }

                 }
             }
             return model;
         }

         public void deleteStudentGatePass(int id, out int ResultCaller, string userId)
         {
             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
             {
                 SqlCommand cmd = new SqlCommand("SP_StudentGatePassCrud", con);
                 cmd.CommandType = CommandType.StoredProcedure;

                 cmd.Parameters.AddWithValue("@GatePassId", id);
                 cmd.Parameters.AddWithValue("@Action", "Delete");
                 cmd.Parameters.AddWithValue("@EnteredBy", userId);
                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                 cmd.Parameters.Add("@Result", SqlDbType.Int);
                 cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                 cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                 con.Open();
                 cmd.ExecuteNonQuery();
                 ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
             }
         }

         public DataTable geAdmDocumentUpload(int id)
         {
             DataTable dt = new DataTable();
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))

                 {
                     SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                     cmd.CommandType = CommandType.StoredProcedure;
                     cmd.Parameters.AddWithValue("@ID", id);
                     cmd.Parameters.AddWithValue("@optMode", "geAdmDocumentUpload");
                     con.Open();
                     SqlDataAdapter da = new SqlDataAdapter(cmd);
                     da.Fill(dt);
                     con.Close();
                 }
             }
             catch (Exception ex)
             {

             }
             return dt;
         }


         public AdmDocumentShow AdmDocumentShow(int id)
         {
             AdmDocumentShow detail = new AdmDocumentShow();
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {


                     SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                     cmd.CommandType = CommandType.StoredProcedure;
                     cmd.Parameters.AddWithValue("@optMode", "getFollowupAdm");
                     cmd.Parameters.AddWithValue("@ID", id);
                     con.Open();
                     SqlDataReader row = cmd.ExecuteReader();
                     if (row.HasRows)
                     {
                         while (row.Read())
                         {
                             detail.RegID = Convert.ToInt32(row["RegID"]);
                             detail.AdmID = Convert.ToInt32(row["AdmID"]);
                             detail.AdmNo = Convert.ToString(row["AdmissionNumber"]);
                             detail.AdmissionCategory = Convert.ToString(row["AdmissionCategory"]);
                             detail.StudentName = Convert.ToString(row["StudentName"]);
                             detail.DOB = Convert.ToString(row["DOB"]);

                             // detail.RegType = Convert.ToString(row["Type"]);
                             detail.StudentName = Convert.ToString(row["StudentName"]);
                             detail.DOB = Convert.ToString(row["DOB"]);
                             detail.FName = Convert.ToString(row["FName"]);
                             detail.FNumber = Convert.ToString(row["F_ContactNo"]);
                             detail.FEmail = Convert.ToString(row["F_Email"]);
                             detail.MEmail = Convert.ToString(row["M_Email"]);

                         }
                     }
                     con.Close();
                 }
             }
             catch (Exception ex)
             {
                 return detail;
             }
             return detail;
         }

         public DataSet GetFullAdmissionData(int id)
         {
             DataSet ds = new DataSet();
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     string sql = @"
                         SELECT
                             a.AdmissionID AS ID,
                             a.AdmissionNumber,
                             a.AdmissionDate AS AddmissionDate,
                             a.joiningDate AS JoiningDate,
                             ISNULL(c.ClassName, '') AS ClassName,
                             ISNULL(c.ClassSectionName, '') AS SectionName,
                             ISNULL(st.StreamName, '') AS StreamName,
                             ISNULL(sm.SessionName, '') AS SessionName,
                             ISNULL(ac.CategoryName, '') AS AdmCategory,
                             a.RollNo, a.House,
                             s.FirstName, s.MiddleName, s.LastName, s.DOB,
                             ISNULL(s.Gender, '') AS Gender,
                             ISNULL(rm.ReligionName, '') AS ReligionName,
                             s.AadharNo, s.PanNo,
                             ISNULL(cat.CategoryName, '') AS CategoryName,
                             ISNULL(sc.SubCategoryname, '') AS SubCategoryName,
                             s.TransportFacility,
                             s.RTE_Student, s.RTE_CertificateNo, s.BloodGroup,
                             p.FatherName,
                             ISNULL(ft.TitleName, '') AS FatherTitle,
                             ISNULL(fq.QualificationName, '') AS F_QualificationName,
                             ISNULL(fo.OccupationName, '') AS F_OccupationName,
                             ISNULL(p.F_ContactNo, '') AS F_ContactNo,
                             ISNULL(p.F_Email, '') AS F_Email,
                             p.MotherName,
                             ISNULL(mt.TitleName, '') AS MotherTitle,
                             ISNULL(mq.QualificationName, '') AS M_QualificationName,
                             ISNULL(mo.OccupationName, '') AS M_OccupationName,
                             ISNULL(p.M_ContactNo, '') AS M_ContactNo,
                             ISNULL(p.M_Email, '') AS M_Email,
                             p.GName,
                             ISNULL(gt.TitleName, '') AS GurTitle,
                             ISNULL(gq.QualificationName, '') AS G_QualificationName,
                             ISNULL(go2.OccupationName, '') AS G_OccupationName,
                             ISNULL(p.Gur_Mobile, '') AS Gur_Mobile,
                             ISNULL(p.Gur_Email, '') AS Gur_Email,
                             ISNULL(ad.per_Address, '') AS Per_Address,
                             ISNULL(perC.CountryName, '') AS Per_Country,
                             ISNULL(perS.StateName, '') AS Per_State,
                             ISNULL(perCi.CityName, '') AS Per_City,
                             ISNULL(ad.per_PinCode, '') AS Per_PinCode,
                             ISNULL(ad.cor_Address, '') AS Cor_Address,
                             ISNULL(corC.CountryName, '') AS Cor_Country,
                             ISNULL(corS.StateName, '') AS Cor_State,
                             ISNULL(corCi.CityName, '') AS Cor_City,
                             ISNULL(ad.cor_PinCode, '') AS Cor_PinCode
                         FROM AdmissionDetails a
                         INNER JOIN StudentDetails s ON a.StudentID = s.StudentID
                         LEFT JOIN ParentDetails p ON s.ParentID = p.ParentID
                         LEFT JOIN AddressDetails ad ON s.AddressID = ad.AddressID
                         LEFT JOIN Class c ON a.Class = c.classId
                         LEFT JOIN Stream st ON TRY_CAST(a.Stream AS INT) = st.StreamID
                         LEFT JOIN SessionMaster sm ON TRY_CAST(a.Session AS INT) = sm.SessionID
                         LEFT JOIN AdmissionCategory ac ON TRY_CAST(a.AdmissionCategory AS INT) = ac.CategoryID
                         LEFT JOIN ReligionMaster rm ON TRY_CAST(s.Religion AS INT) = rm.ReligionID
                         LEFT JOIN Category cat ON TRY_CAST(s.Category AS INT) = cat.CategoryID
                         LEFT JOIN SubCategory sc ON TRY_CAST(s.SubCategory AS INT) = sc.SubCategoryID
                         LEFT JOIN TitleMaster ft ON TRY_CAST(p.FatherTitle AS INT) = ft.TitleID
                         LEFT JOIN TitleMaster mt ON TRY_CAST(p.MotherTitle AS INT) = mt.TitleID
                         LEFT JOIN TitleMaster gt ON TRY_CAST(p.GuardianTitle AS INT) = gt.TitleID
                         LEFT JOIN Qualification fq ON TRY_CAST(p.F_Qualification AS INT) = fq.QualificationID
                         LEFT JOIN Qualification mq ON TRY_CAST(p.M_Qualification AS INT) = mq.QualificationID
                         LEFT JOIN Qualification gq ON TRY_CAST(p.G_Qualification AS INT) = gq.QualificationID
                         LEFT JOIN Occupation fo ON TRY_CAST(p.F_Occupation AS INT) = fo.OccupationID
                         LEFT JOIN Occupation mo ON TRY_CAST(p.M_Occupation AS INT) = mo.OccupationID
                         LEFT JOIN Occupation go2 ON TRY_CAST(p.G_Occupation AS INT) = go2.OccupationID
                         LEFT JOIN Country perC ON TRY_CAST(ad.per_Country AS INT) = perC.CountryId
                         LEFT JOIN State perS ON TRY_CAST(ad.per_State AS INT) = perS.StateID
                         LEFT JOIN City perCi ON TRY_CAST(ad.per_City AS INT) = perCi.CityID
                         LEFT JOIN Country corC ON TRY_CAST(ad.cor_Country AS INT) = corC.CountryId
                         LEFT JOIN State corS ON TRY_CAST(ad.cor_State AS INT) = corS.StateID
                         LEFT JOIN City corCi ON TRY_CAST(ad.cor_City AS INT) = corCi.CityID
                         WHERE a.AdmissionID = @id
                     ";
                     SqlCommand cmd = new SqlCommand(sql, con);
                     cmd.Parameters.AddWithValue("@id", id);
                     con.Open();
                     SqlDataAdapter da = new SqlDataAdapter(cmd);
                     da.Fill(ds);
                     con.Close();
                 }
             }
             catch (Exception ex)
             {
             }
             return ds;
         }

         // ============ NEW: Get StudentID from an AdmissionID ============
         // Needed after an Insert/Update via Admission_Crud, since @Result only
         // returns the AdmissionID -- document upload requires the StudentID.
         public int GetStudentIdByAdmissionId(int admissionId)
         {
             int studentId = 0;
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     SqlCommand cmd = new SqlCommand("SELECT StudentID FROM AdmissionDetails WHERE AdmissionID = @AdmissionId", con);
                     cmd.Parameters.AddWithValue("@AdmissionId", admissionId);
                     con.Open();
                     object result = cmd.ExecuteScalar();
                     if (result != null && result != DBNull.Value)
                         studentId = Convert.ToInt32(result);
                 }
             }
             catch (Exception ex) { }
             return studentId;
         }
         // ===================================================================

         public void SaveDocumentUpload(StudentDocument model, int documentId, string fileName, string filePath, string folderPath, string FolderFilePath, string userid, string mode, out int ResultCaller, out string msgOutCaller)
         {
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                     cmd.CommandType = CommandType.StoredProcedure;

                     cmd.Parameters.AddWithValue("@Reg_Id", model.RegistrationId);
                     cmd.Parameters.AddWithValue("@StudentID", model.StudentId);
                     cmd.Parameters.AddWithValue("@AdmissionID", model.AdmissionID);
                     cmd.Parameters.AddWithValue("@DocumentID", documentId);
                     cmd.Parameters.AddWithValue("@FileName", fileName);
                     cmd.Parameters.AddWithValue("@FilePath", filePath);

                     cmd.Parameters.AddWithValue("@folderPath", folderPath);
                     cmd.Parameters.AddWithValue("@FolderFilePath", FolderFilePath);

                     cmd.Parameters.AddWithValue("@EnteredBy", userid);
                     cmd.Parameters.AddWithValue("@optMode", mode);

                     cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                     cmd.Parameters.Add("@result", SqlDbType.Int);


                     cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                     cmd.Parameters["@result"].Direction = ParameterDirection.Output;
                     con.Open();
                     cmd.ExecuteNonQuery();
                     msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();

                     ResultCaller = Convert.ToInt32(cmd.Parameters["@result"].Value);
                 }

             }
             catch (Exception ex)
             {
                 ResultCaller = 0;
                 msgOutCaller = "";
             }
         }
         public DataTable AdmDocumentDownload(int id)
         {
             DataTable dt = new DataTable();
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {


                     SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                     cmd.CommandType = CommandType.StoredProcedure;
                     cmd.Parameters.AddWithValue("@ID", id);
                     cmd.Parameters.AddWithValue("@optMode", "AdmDocumentDownload");
                     con.Open();
                     SqlDataAdapter da = new SqlDataAdapter(cmd);
                     da.Fill(dt);
                     con.Close();
                 }
             }
             catch (Exception ex)
             {

             }            return dt;
         }

         public int DeleteAdmission(int admissionId)
         {
             int result = -1;
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     SqlCommand cmd = new SqlCommand(@"
                         UPDATE AdmissionDetails SET IsActive = 0 WHERE AdmissionID = @id;
                         UPDATE StudentDetails SET EnqID = NULL WHERE StudentID = (SELECT StudentID FROM AdmissionDetails WHERE AdmissionID = @id);
                     ", con);
                     cmd.Parameters.AddWithValue("@id", admissionId);
                     con.Open();
                     result = cmd.ExecuteNonQuery();
                     con.Close();
                 }
             }
             catch (Exception ex)
             {
                 result = -1;
             }
             return result;
         }

         public DataTable GetClassWiseFees(int classId, int session, int schoolId)
         {
             DataTable dt = new DataTable();
             try
             {
                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                 {
                     SqlCommand cmd = new SqlCommand(@"
                         SELECT d.FeeTypeId, fh.HeadName AS FeeTypeName, SUM(d.Amount) AS TotalAmount
                         FROM Fees_FeeStructureWizardDetail d
                         INNER JOIN Tbl_FeeHeadDetails fh ON fh.HeadId = d.FeeTypeId
                         WHERE d.IsDeleted = 0 AND d.IsActive = 1
                           AND d.ClassId = @classId
                           AND d.AcademicSessionId = @session
                           AND d.SchoolId = @schoolId
                           AND fh.HeadName LIKE '%Admission%'
                         GROUP BY d.FeeTypeId, fh.HeadName
                         ORDER BY fh.HeadName
                     ", con);
                     cmd.Parameters.AddWithValue("@classId", classId);
                     cmd.Parameters.AddWithValue("@session", session);
                     cmd.Parameters.AddWithValue("@schoolId", schoolId);
                     con.Open();
                     SqlDataAdapter da = new SqlDataAdapter(cmd);
                     da.Fill(dt);
                     con.Close();
                 }
             }
             catch (Exception ex)
             {
             }
             return dt;
         }
     }

 }



