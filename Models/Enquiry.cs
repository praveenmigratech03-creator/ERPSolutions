// using Microsoft.AspNetCore.Http;
// using System.Collections.Generic;
// using System.Diagnostics;

// namespace ERPSolutions.Models
// {
//     public class StudentDetails
//     {
//         public long Id { get; set;

//         public int SchoolID { get; set;

//         public string Title { get; set;

//         public string Gender { get; set;

//         public string FirstName { get; set;

//         public string MiddleName { get; set;

//         public string LastName { get; set;

//         public string FatherTitle { get; set;

//         public string FatherName { get; set;

//         public string FQualification { get; set;

//         public string FOccupation { get; set;

//         public string F_ContactNo { get; set;

//         public string F_Email { get; set;

//         public string MotherTitle { get; set;

//         public string MotherName { get; set;

//         public string MQualification { get; set;

//         public string MOccupation { get; set;

//         public string M_ContactNo { get; set;

//         public string M_Email { get; set;

//         public string PAddress { get; set;

//         public string PPost { get; set;

//         public string PPincode { get; set;

//         public string PCity { get; set;

//         public string PState { get; set;

//         public string PCountry { get; set;

//         public string PThana { get; set;

//         public string PTahsil { get; set;

//         public string CAddress { get; set;

//         public string CPost { get; set;

//         public string CPincode { get; set;

//         public string CCity { get; set;

//         public string CState { get; set;

//         public string CCountry { get; set;

//         public string CThana { get; set;

//         public string CTahsil { get; set;

//         public string StudendMobile { get; set;

//         public string StudendEmail { get; set;

//         public string GTitle { get; set;

//         public string GName { get; set;

//         public string GQualification { get; set;

//         public string GOccupation { get; set;

//         public string GuardianMobile { get; set;

//         public string GuardianEmail { get; set;

//         public string SAadharNumber { get; set;

//         public string SPanNumber { get; set;

//         public string SDOB { get; set;

//         public string SCategory { get; set;

//         public string SSubCategory { get; set;

//         public string SReligion { get; set;


//         public string BloodGroup { get; set;

//         //Bank Detail
//         //public string BankACNumber { get; set;

//         //public string BankACName { get; set;

//         //public string IFSCCode { get; set;


//         //Last School Detail
//         public string LastSchoolDetails { get; set;

//         //public string LSchoolName { get; set;

//         //public string LAddress { get; set;

//         //public string LastClass { get; set;

//         //public string Year { get; set;

//         //public string MaxMark { get; set;

//         //public string PassMark { get; set;

//         //public string Percentage { get; set;

//         //public string Board { get; set;




//         //Admitted in
//         public string AdmissionDate { get; set;

//         public string joiningDate { get; set;


//         public string AdmSession { get; set;

//         public string AStream { get; set;

//         public string AClass { get; set;

//         public string ASection { get; set;

//         public string AdmissionCategory { get; set;

//         public string ARollNo { get; set;


//         public string AHouse { get; set;

//         public string ASelectedSubject { get; set;

//         public bool Transport { get; set;

//         public int? TransportRouteId { get; set;

//         public int? TransportPickupPointId { get; set;

//         public decimal? TransportFees { get; set;


//         //Sibling Detail
//         public string siblingID { get; set;

//         //public string SiblingName { get; set;

//         //public string SClass { get; set;

//         //public string SRelation { get; set;


//         //RTE Student
//         public bool RTEStudent { get; set;

//         public string RTEStudentBase { get; set;

//         public string CertificateNo { get; set;



//         public string BirthCertificate { get; set;

//         public string CastCertificate { get; set;

//         public string TC { get; set;

//         public string MarkSheet { get; set;

//         public string RegistrationForm { get; set;

//         public string StuPhoto { get; set;

//         public string GurPhoto { get; set;

//         public string IncomeCertificate { get; set;

//         public string DomicileCertificate { get; set;


//         public bool SStatus { get; set;


//         public string Remark { get; set;


//         // ============ NEW: Document upload fields from Admission Form ============
//         // These map to the <input type="file" name="..."> fields in the
//         // Admission Form view (StudentDetail.cshtml) under "Upload Documents".
//         // Model binder auto-binds them since the form uses enctype="multipart/form-data".
//         public IFormFile? DocAadharCard { get; set;

//         public IFormFile? DocParentsAadhar { get; set;

//         public IFormFile? DocPan { get; set;

//         public IFormFile? DocCC { get; set;

//         public IFormFile? DocTC { get; set;

//         public IFormFile? DocPrevResult { get; set;

//         // ============================================================================

//    


//     public class Enquiry
//     {
//         public int SchoolID { get; set;

//         public string EnqNo {get;set;}
//         public int ID { get; set;

//         public string Stu_FName { get; set;

//         public string Stu_MName { get; set;

//         public string stu_LName { get; set;

//         public string Gender { get; set;

//         public string Stu_DOB { get; set;

//         public string Stream { get; set;

//         public string Enqclass { get; set;

//         public string Stu_MobileNo { get; set;

//         public string StudendEmail { get; set;

//         public string Stu_AdharNo { get; set;

//         public string FatherTitle { get; set;

//         public string FatherName { get; set;

//         public string FQualification { get; set;

//         public string FOccupation { get; set;

//         public string F_ContactNo { get; set;

//         public string F_Email { get; set;

//         public string MotherTitle { get; set;

//         public string MotherName { get; set;

//         public string MQualification { get; set;

//         public string MOccupation { get; set;

//         public string M_ContactNo { get; set;

//         public string M_Email { get; set;


//         public string CAddress { get; set;

//         public string CPost { get; set;

//         public string CPincode { get; set;

//         public string CCity { get; set;

//         public string CState { get; set;

//         public string CCountry { get; set;

//         public string CThana { get; set;

//         public string CTahsil { get; set;



//         public string Source { get; set;

//         public string SubSource { get; set;

//         public bool Transport { get; set;


//         public string SessionId { get; set;

//         public int Enq_status { get; set;

//         public string Enq_Remarks { get; set;


//          public string FollowUpDate { get; set;

//    

//     public class EnquiryDownload
//     {
//         public string SchoolLogo { get; set;

//         public int SchoolID { get; set;

//         public string EnqNo { get; set;

//         public int ID { get; set;

//         public string SchoolName { get;set;}
//         public string Stu_MobileNo { get; set;

//         public string SchoolAddress1 { get; set;

//         public string SchoolAddress2 { get; set;

//         public string ContactNo { get; set;

//         public string Email { get; set;

//         public string scountry { get; set;

//         public string scity { get; set;

//         public string sstate { get; set;

//         public string Stu_FName { get; set;

//         public string Stu_MName { get; set;

//         public string stu_LName { get; set;

//         public string Gender { get; set;

//         public string Stu_DOB { get; set;

//         public string StudentEmail { get; set;


//         public string Session { get; set;

//         public string Stream { get; set;

//         public string Class { get; set;

//         public string Stu_AdharNo { get; set;

//         public string FatherTitle { get; set;

//         public string FatherName { get; set;

//         public string FQualification { get; set;

//         public string FOccupation { get; set;

//         public string F_ContactNo { get; set;

//         public string F_Email { get; set;

//         public string MotherTitle { get; set;

//         public string MotherName { get; set;

//         public string MQualification { get; set;

//         public string MOccupation { get; set;

//         public string M_ContactNo { get; set;

//         public string M_Email { get; set;


//         public string CAddress { get; set;

//         public string CPost { get; set;

//         public string CPincode { get; set;

//         public string CCity { get; set;

//         public string CState { get; set;

//         public string CCountry { get; set;

//         public string CThana { get; set;

//         public string CTahsil { get; set;



//         public string Source { get; set;

//         public string SubSource { get; set;

//         public bool Transport { get; set;

//         public int Enq_status { get; set;

//         public string Enq_Remarks { get; set;

//    


//     public class Registration
//     {
//         public int SchoolID { get; set;

//         public string RegistrationNumber { get; set;

//         public long Id { get; set;

//         public string Title { get; set;

//         public string Gender { get; set;

//         public string FirstName { get; set;

//         public string MiddleName { get; set;

//         public string LastName { get; set;

//         public string StudentName { get; set;

//         public string FatherTitle { get; set;

//         public string FatherName { get; set;

//         public string FQualification { get; set;

//         public string FOccupation { get; set;

//         public string F_ContactNo { get; set;

//         public string F_Email { get; set;

//         public string MotherTitle { get; set;

//         public string MotherName { get; set;

//         public string MQualification { get; set;

//         public string MOccupation { get; set;

//         public string M_ContactNo { get; set;

//         public string M_Email { get; set;

//         public string PAddress { get; set;

//         public string PPost { get; set;

//         public string PPincode { get; set;

//         public string PCity { get; set;

//         public string PState { get; set;

//         public string PCountry { get; set;

//         public string PThana { get; set;

//         public string PTahsil { get; set;

//         public string CAddress { get; set;

//         public string CPost { get; set;

//         public string CPincode { get; set;

//         public string CCity { get; set;

//         public string CState { get; set;

//         public string CCountry { get; set;

//         public string CThana { get; set;

//         public string CTahsil { get; set;

//         public string StudendMobile { get; set;

//         public string StudendEmail { get; set;

//         public string GTitle { get; set;

//         public string GName { get; set;

//         public string GQualification { get; set;

//         public string GOccupation { get; set;

//         public string GuardianMobile { get; set;

//         public string GuardianEmail { get; set;

//         public string SAadharNumber { get; set;

//         public string SPanNumber { get; set;

//         public string SDOB { get; set;

//         public string SCategory { get; set;

//         public string SSubCategory { get; set;

//         public string SReligion { get; set;


//         //Bank Detail
//         //public string BankACNumber { get; set;

//         //public string BankACName { get; set;

//         //public string IFSCCode { get; set;


//         //Last School Detail
//         //public string LSchoolName { get; set;

//         //public string LAddress { get; set;

//         //public string LastClass { get; set;

//         //public string Year { get; set;

//         //public string MaxMark { get; set;

//         //public string PassMark { get; set;

//         //public string Percentage { get; set;

//         //public string Board { get; set;


//         public string LastSchoolDetails { get; set;


//         // Simplified single-entry Previous School (used by the redesigned Registration form)
//         public string PrevSchoolName { get; set;

//         public string PrevClass { get; set;




//         //Admitted in
//         //public string AdmissionDate { get; set;

//         public string AClass { get; set;

//         public string SessionId { get; set;

//         public string AdmissionCategory { get; set;

//         public string AStream { get; set;

//         public bool Transport { get; set;


//         //Sibling Detail
//         //public string SiblingName { get; set;

//         //public string SClass { get; set;

//         //public string SRelation { get; set;


//         public string siblingID { get; set;


//         //RTE Student
//         public bool RTEStudent { get; set;

//         public string RTEStudentBase { get; set;

//         public string CertificateNo { get; set;



//         public string SStatus { get; set;


//         public string Remark { get; set;



//         public string RAdmissionNo { get; set;

//         public string RAdmissionRemark { get; set;



//           //Registration Fee (NAYA ADDED)
//         public decimal? FeeAmount { get; set;

//         public string PaymentMode { get; set;

//         public string FeeRemarks { get; set;


//    


//     public class RegistrationFormDownload
//     {
//         public string SchoolLogo { get; set;

//         public string SchoolName { get; set;

//         public string SchoolAddress1 { get; set;

//         public string SchoolAddress2 { get; set;

//         public string ContactNo { get; set;

//         public string Email { get; set;

//         public string scountry { get; set;

//         public string scity { get; set;

//         public string sstate { get; set;

//         public int SchoolID { get; set;

//         public string RegistrationNumber { get; set;

//         public long Id { get; set;

//         public string Title { get; set;

//         public string Gender { get; set;

//         public string FirstName { get; set;

//         public string MiddleName { get; set;

//         public string LastName { get; set;

//         public string StudentName { get; set;

//         public string FatherTitle { get; set;

//         public string FatherName { get; set;

//         public string FQualification { get; set;

//         public string FOccupation { get; set;

//         public string F_ContactNo { get; set;

//         public string F_Email { get; set;

//         public string MotherTitle { get; set;

//         public string MotherName { get; set;

//         public string MQualification { get; set;

//         public string MOccupation { get; set;

//         public string M_ContactNo { get; set;

//         public string M_Email { get; set;

//         public string PAddress { get; set;

//         public string PPost { get; set;

//         public string PPincode { get; set;

//         public string PCity { get; set;

//         public string PState { get; set;

//         public string PCountry { get; set;

//         public string PThana { get; set;

//         public string PTahsil { get; set;

//         public string CAddress { get; set;

//         public string CPost { get; set;

//         public string CPincode { get; set;

//         public string CCity { get; set;

//         public string CState { get; set;

//         public string CCountry { get; set;

//         public string CThana { get; set;

//         public string CTahsil { get; set;

//         public string StudendMobile { get; set;

//         public string StudendEmail { get; set;

//         public string GTitle { get; set;

//         public string GName { get; set;

//         public string GQualification { get; set;

//         public string GOccupation { get; set;

//         public string GuardianMobile { get; set;

//         public string GuardianEmail { get; set;

//         public string SAadharNumber { get; set;

//         public string SPanNumber { get; set;

//         public string SDOB { get; set;

//         public string SCategory { get; set;

//         public string SSubCategory { get; set;

//         public string SReligion { get; set;


//         //Bank Detail
//         //public string BankACNumber { get; set;

//         //public string BankACName { get; set;

//         //public string IFSCCode { get; set;


//         //Last School Detail
//         //public string LSchoolName { get; set;

//         //public string LAddress { get; set;

//         //public string LastClass { get; set;

//         //public string Year { get; set;

//         //public string MaxMark { get; set;

//         //public string PassMark { get; set;

//         //public string Percentage { get; set;

//         //public string Board { get; set;




//         //Admitted in
//         //public string AdmissionDate { get; set;

//         public string ASession { get; set;

//         public string AStream { get; set;

//         public string AClass { get; set;

//         public string ACategory { get; set;

//         public bool ATransportFacility { get; set;


//         //Sibling Detail
//         //public string SiblingName { get; set;

//         //public string SClass { get; set;

//         //public string SRelation { get; set;


//         //RTE Student
//         public bool RTEStudent { get; set;

//         public string RTEStudentBase { get; set;

//         public string CertificateNo { get; set;



//         public bool SStatus { get; set;


//         public string Remark { get; set;

//         public List<DownloadLastSchoolDetails> DownloadLastSchoolDetails { get; set;

//         public List<DownloadSiblingDetails> DownloadSiblingDetails { get; set;

//    

//     public class DownloadLastSchoolDetails
//     {
//         public string LSchoolName { get; set;

//         public string LAddress { get; set;

//         public string LastClass { get; set;

//         public string Year { get; set;

//         public string MaxMark { get; set;

//         public string PassMark { get; set;

//         public string Percentage { get; set;

//         public string Board { get; set;

//    

//     public class DownloadSiblingDetails
//     {
//         public string SiblingName { get; set;

//         public string SClass { get; set;

//         public string SRelation { get; set;

//    

//     public class DownloadAdmissionForm
//     {
//         public string SchoolLogo { get; set;

//         public string SchoolName { get; set;

//         public string SchoolAddress1 { get; set;

//         public string SchoolAddress2 { get; set;

//         public string ContactNo { get; set;

//         public string Email { get; set;

//         public string scountry { get; set;

//         public string scity { get; set;

//         public string sstate { get; set;

//         public string AdmissionNo { get; set;

//         public int SchoolID { get; set;

//         public long Id { get; set;

//         public string Title { get; set;

//         public string Gender { get; set;

//         public string FirstName { get; set;

//         public string MiddleName { get; set;

//         public string LastName { get; set;

//         public string FatherTitle { get; set;

//         public string FatherName { get; set;

//         public string FQualification { get; set;

//         public string FOccupation { get; set;

//         public string F_ContactNo { get; set;

//         public string F_Email { get; set;

//         public string MotherTitle { get; set;

//         public string MotherName { get; set;

//         public string MQualification { get; set;

//         public string MOccupation { get; set;

//         public string M_ContactNo { get; set;

//         public string M_Email { get; set;

//         public string PAddress { get; set;

//         public string PPost { get; set;

//         public string PPincode { get; set;

//         public string PCity { get; set;

//         public string PState { get; set;

//         public string PCountry { get; set;

//         public string PThana { get; set;

//         public string PTahsil { get; set;

//         public string CAddress { get; set;

//         public string CPost { get; set;

//         public string CPincode { get; set;

//         public string CCity { get; set;

//         public string CState { get; set;

//         public string CCountry { get; set;

//         public string CThana { get; set;

//         public string CTahsil { get; set;

//         public string StudendMobile { get; set;

//         public string StudendEmail { get; set;

//         public string GTitle { get; set;

//         public string GName { get; set;

//         public string GQualification { get; set;

//         public string GOccupation { get; set;

//         public string GuardianMobile { get; set;

//         public string GuardianEmail { get; set;

//         public string SAadharNumber { get; set;

//         public string SPanNumber { get; set;

//         public string SDOB { get; set;

//         public string SCategory { get; set;

//         public string SSubCategory { get; set;

//         public string SReligion { get; set;


//         //Bank Detail
//         //public string BankACNumber { get; set;

//         //public string BankACName { get; set;

//         //public string IFSCCode { get; set;


//         //Last School Detail
//         //public string LSchoolName { get; set;

//         //public string LAddress { get; set;

//         //public string LastClass { get; set;

//         //public string Year { get; set;

//         //public string MaxMark { get; set;

//         //public string PassMark { get; set;

//         //public string Percentage { get; set;

//         //public string Board { get; set;




//         //Admitted in
//         public string AdmissionDate { get; set;

//         public string AdmSession { get; set;

//         public string AStream { get; set;

//         public string AClass { get; set;

//         public string ASection { get; set;

//         public string AdmissionCategory { get; set;

//         public string ARollNo { get; set;


//         public string AHouse { get; set;

//         public string ASelectedSubject { get; set;

//         public bool Transport { get; set;


//         //Sibling Detail
//         //public string SiblingName { get; set;

//         //public string SClass { get; set;

//         //public string SRelation { get; set;


//         //RTE Student
//         public bool RTEStudent { get; set;

//         public string RTEStudentBase { get; set;

//         public string CertificateNo { get; set;



//         public string BirthCertificate { get; set;

//         public string CastCertificate { get; set;

//         public string TC { get; set;

//         public string MarkSheet { get; set;

//         public string RegistrationForm { get; set;

//         public string StuPhoto { get; set;

//         public string GurPhoto { get; set;

//         public string IncomeCertificate { get; set;

//         public string DomicileCertificate { get; set;


//         public bool SStatus { get; set;


//         public string Remark { get; set;


//         public List<DownloadLastSchoolDetails> DownloadLastSchoolDetails { get; set;

//         public List<DownloadSiblingDetails> DownloadSiblingDetails { get; set;


//    


//     public class RegFees
//     {
//         public int Id { get; set;

//         public string Reg_Id { get; set;

//         public string RegistrationNo { get; set;

//         public string F_ContactNo { get; set;

//         public string StudentName { get; set;

//         public string AClass { get; set;

//         public string FatherName { get; set;

//         public double MinAmnt { get; set;

//         public double AmntReceived { get; set;

//         public double Paid { get; set;

//         public double Unpaid { get; set;


//         public string PaymentMode { get; set;

//         public string Remark { get; set;

//         public string TrnaxID { get; set;

//    

//     public class RegAdvFees
//     {
//         public int Id { get; set;

//         public string Reg_Id { get; set;

//         public string RegistrationNo { get; set;

//         public string F_ContactNo { get; set;

//         public string StudentName { get; set;

//         public string AClass { get; set;

//         public string FatherName { get; set;

//         public double AmntReceived { get; set;


//         public string PaymentMode { get; set;

//         public string Remark { get; set;

//         public string TrnaxID { get; set;

//    

//     public class EnqFollowUp
//     {
//         public int ID { get; set;

//         public int EnqID { get; set;

//         public string EnqNo { get; set;

//         public string EnqType { get; set;

//         public string StudentName { get; set;

//         public string DOB { get; set;

//         public string FName { get; set;

//         public string FNumber { get; set;

//         public string FEmail { get; set;

//         public string MEmail { get; set;

//         public string Address { get; set;

//         public string cStatus { get; set;

//         public string FollowUpDate { get; set;

//         public string CommunicationType { get; set;

//         public string Comments { get; set;

//         public bool ScheduleNC { get; set;

//         public string Purpose { get; set;

//         public string AssignTo { get; set;

//         public string Date { get; set;

//         public string Time { get; set;

//    

//     public class RegFollowUp
//     {
//         public int SchoolID { get; set;

//         public int ID { get; set;

//         public int RegID { get; set;

//         public string RegNo { get; set;

//         public string RegType { get; set;

//         public string StudentName { get; set;

//         public string DOB { get; set;

//         public string FName { get; set;

//         public string FNumber { get; set;

//         public string FEmail { get; set;

//         public string MEmail { get; set;

//         public string Address { get; set;

//         public string cStatus { get; set;

//         public string FollowUpDate { get; set;

//         public string CommunicationType { get; set;

//         public string Comments { get; set;

//         public bool ScheduleNC { get; set;

//         public string Purpose { get; set;

//         public string AssignTo { get; set;

//         public string Date { get; set;

//         public string Time { get; set;

//    


//     public class RegDocumentShow
//     {
//         public int SchoolID { get; set;

//         public int ID { get; set;

//         public int RegID { get; set;

//         public int StudentID { get; set;

//         public string RegNo { get; set;

//         public string RegType { get; set;

//         public string StudentName { get; set;

//         public string DOB { get; set;

//         public string FName { get; set;

//         public string FNumber { get; set;

//         public string FEmail { get; set;

//         public string MEmail { get; set;

//         public string Address { get; set;

//         public string cStatus { get; set;


//    



//     public class AdmDocumentShow
//     {
//         public int SchoolID { get; set;

//         public int ID { get; set;

//         public int RegID { get; set;

//         public int AdmID { get; set;


//         public int StudentID { get; set;

//         public string AdmNo { get; set;


//         public string AdmissionCategory { get; set;

//         public string StudentName { get; set;

//         public string DOB { get; set;

//         public string FName { get; set;

//         public string FNumber { get; set;

//         public string FEmail { get; set;

//         public string MEmail { get; set;


//    


//     public class StudentDocument
//     {
//         public int RegistrationId { get; set;

//         public int StudentId { get; set;

//         public int AdmissionID { get; set;


//         public List<IFormFile> Files { get; set;

//         public List<int> DocumentIds { get; set;

//         public List<string> DocumentNames { get; set;


//    


//







// using Microsoft.AspNetCore.Http;
// using System.Collections.Generic;
// using System.Diagnostics;

// namespace ERPSolutions.Models
// {
//     public class StudentDetails
//     {
//         public long Id { get; set;

//         public int SchoolID { get; set;

//         public string Title { get; set;

//         public string Gender { get; set;

//         public string FirstName { get; set;

//         public string MiddleName { get; set;

//         public string LastName { get; set;

//         public string FatherTitle { get; set;

//         public string FatherName { get; set;

//         public string FQualification { get; set;

//         public string FOccupation { get; set;

//         public string F_ContactNo { get; set;

//         public string F_Email { get; set;

//         public string MotherTitle { get; set;

//         public string MotherName { get; set;

//         public string MQualification { get; set;

//         public string MOccupation { get; set;

//         public string M_ContactNo { get; set;

//         public string M_Email { get; set;

//         public string PAddress { get; set;

//         public string PPost { get; set;

//         public string PPincode { get; set;

//         public string PCity { get; set;

//         public string PState { get; set;

//         public string PCountry { get; set;

//         public string PThana { get; set;

//         public string PTahsil { get; set;

//         public string CAddress { get; set;

//         public string CPost { get; set;

//         public string CPincode { get; set;

//         public string CCity { get; set;

//         public string CState { get; set;

//         public string CCountry { get; set;

//         public string CThana { get; set;

//         public string CTahsil { get; set;

//         public string StudendMobile { get; set;

//         public string StudendEmail { get; set;

//         public string GTitle { get; set;

//         public string GName { get; set;

//         public string GQualification { get; set;

//         public string GOccupation { get; set;

//         public string GuardianMobile { get; set;

//         public string GuardianEmail { get; set;

//         public string SAadharNumber { get; set;

//         public string SPanNumber { get; set;

//         public string SDOB { get; set;

//         public string SCategory { get; set;

//         public string SSubCategory { get; set;

//         public string SReligion { get; set;


//         public string BloodGroup { get; set;

//         //Bank Detail
//         //public string BankACNumber { get; set;

//         //public string BankACName { get; set;

//         //public string IFSCCode { get; set;


//         //Last School Detail
//         public string LastSchoolDetails { get; set;

//         //public string LSchoolName { get; set;

//         //public string LAddress { get; set;

//         //public string LastClass { get; set;

//         //public string Year { get; set;

//         //public string MaxMark { get; set;

//         //public string PassMark { get; set;

//         //public string Percentage { get; set;

//         //public string Board { get; set;




//         //Admitted in
//         public string AdmissionDate { get; set;

//         public string joiningDate { get; set;


//         public string AdmSession { get; set;

//         public string AStream { get; set;

//         public string AClass { get; set;

//         public string ASection { get; set;

//         public string AdmissionCategory { get; set;

//         public string ARollNo { get; set;


//         public string AHouse { get; set;

//         public string ASelectedSubject { get; set;

//         public bool Transport { get; set;

//         public int? TransportRouteId { get; set;

//         public int? TransportPickupPointId { get; set;

//         public decimal? TransportFees { get; set;


//         //Sibling Detail
//         public string siblingID { get; set;

//         //public string SiblingName { get; set;

//         //public string SClass { get; set;

//         //public string SRelation { get; set;


//         //RTE Student
//         public bool RTEStudent { get; set;

//         public string RTEStudentBase { get; set;

//         public string CertificateNo { get; set;



//         public string BirthCertificate { get; set;

//         public string CastCertificate { get; set;

//         public string TC { get; set;

//         public string MarkSheet { get; set;

//         public string RegistrationForm { get; set;

//         public string StuPhoto { get; set;

//         public string GurPhoto { get; set;

//         public string IncomeCertificate { get; set;

//         public string DomicileCertificate { get; set;


//         public bool SStatus { get; set;


//         public string Remark { get; set;


//    


//     public class Enquiry
//     {
//         public int SchoolID { get; set;

//         public string EnqNo {get;set;}
//         public int ID { get; set;

//         public string Stu_FName { get; set;

//         public string Stu_MName { get; set;

//         public string stu_LName { get; set;

//         public string Gender { get; set;

//         public string Stu_DOB { get; set;

//         public string Stream { get; set;

//         public string Enqclass { get; set;

//         public string Stu_MobileNo { get; set;

//         public string StudendEmail { get; set;

//         public string Stu_AdharNo { get; set;

//         public string FatherTitle { get; set;

//         public string FatherName { get; set;

//         public string FQualification { get; set;

//         public string FOccupation { get; set;

//         public string F_ContactNo { get; set;

//         public string F_Email { get; set;

//         public string MotherTitle { get; set;

//         public string MotherName { get; set;

//         public string MQualification { get; set;

//         public string MOccupation { get; set;

//         public string M_ContactNo { get; set;

//         public string M_Email { get; set;


//         public string CAddress { get; set;

//         public string CPost { get; set;

//         public string CPincode { get; set;

//         public string CCity { get; set;

//         public string CState { get; set;

//         public string CCountry { get; set;

//         public string CThana { get; set;

//         public string CTahsil { get; set;



//         public string Source { get; set;

//         public string SubSource { get; set;

//         public bool Transport { get; set;


//         public string SessionId { get; set;

//         public int Enq_status { get; set;

//         public string Enq_Remarks { get; set;


//          public string FollowUpDate { get; set;

//    

//     public class EnquiryDownload
//     {
//         public string SchoolLogo { get; set;

//         public int SchoolID { get; set;

//         public string EnqNo { get; set;

//         public int ID { get; set;

//         public string SchoolName { get;set;}
//         public string Stu_MobileNo { get; set;

//         public string SchoolAddress1 { get; set;

//         public string SchoolAddress2 { get; set;

//         public string ContactNo { get; set;

//         public string Email { get; set;

//         public string scountry { get; set;

//         public string scity { get; set;

//         public string sstate { get; set;

//         public string Stu_FName { get; set;

//         public string Stu_MName { get; set;

//         public string stu_LName { get; set;

//         public string Gender { get; set;

//         public string Stu_DOB { get; set;

//         public string StudentEmail { get; set;


//         public string Session { get; set;

//         public string Stream { get; set;

//         public string Class { get; set;

//         public string Stu_AdharNo { get; set;

//         public string FatherTitle { get; set;

//         public string FatherName { get; set;

//         public string FQualification { get; set;

//         public string FOccupation { get; set;

//         public string F_ContactNo { get; set;

//         public string F_Email { get; set;

//         public string MotherTitle { get; set;

//         public string MotherName { get; set;

//         public string MQualification { get; set;

//         public string MOccupation { get; set;

//         public string M_ContactNo { get; set;

//         public string M_Email { get; set;


//         public string CAddress { get; set;

//         public string CPost { get; set;

//         public string CPincode { get; set;

//         public string CCity { get; set;

//         public string CState { get; set;

//         public string CCountry { get; set;

//         public string CThana { get; set;

//         public string CTahsil { get; set;



//         public string Source { get; set;

//         public string SubSource { get; set;

//         public bool Transport { get; set;

//         public int Enq_status { get; set;

//         public string Enq_Remarks { get; set;

//    


//     public class Registration
//     {
//         public int SchoolID { get; set;

//         public string RegistrationNumber { get; set;

//         public long Id { get; set;

//         public string Title { get; set;

//         public string Gender { get; set;

//         public string FirstName { get; set;

//         public string MiddleName { get; set;

//         public string LastName { get; set;

//         public string StudentName { get; set;

//         public string FatherTitle { get; set;

//         public string FatherName { get; set;

//         public string FQualification { get; set;

//         public string FOccupation { get; set;

//         public string F_ContactNo { get; set;

//         public string F_Email { get; set;

//         public string MotherTitle { get; set;

//         public string MotherName { get; set;

//         public string MQualification { get; set;

//         public string MOccupation { get; set;

//         public string M_ContactNo { get; set;

//         public string M_Email { get; set;

//         public string PAddress { get; set;

//         public string PPost { get; set;

//         public string PPincode { get; set;

//         public string PCity { get; set;

//         public string PState { get; set;

//         public string PCountry { get; set;

//         public string PThana { get; set;

//         public string PTahsil { get; set;

//         public string CAddress { get; set;

//         public string CPost { get; set;

//         public string CPincode { get; set;

//         public string CCity { get; set;

//         public string CState { get; set;

//         public string CCountry { get; set;

//         public string CThana { get; set;

//         public string CTahsil { get; set;

//         public string StudendMobile { get; set;

//         public string StudendEmail { get; set;

//         public string GTitle { get; set;

//         public string GName { get; set;

//         public string GQualification { get; set;

//         public string GOccupation { get; set;

//         public string GuardianMobile { get; set;

//         public string GuardianEmail { get; set;

//         public string SAadharNumber { get; set;

//         public string SPanNumber { get; set;

//         public string SDOB { get; set;

//         public string SCategory { get; set;

//         public string SSubCategory { get; set;

//         public string SReligion { get; set;


//         //Bank Detail
//         //public string BankACNumber { get; set;

//         //public string BankACName { get; set;

//         //public string IFSCCode { get; set;


//         //Last School Detail
//         //public string LSchoolName { get; set;

//         //public string LAddress { get; set;

//         //public string LastClass { get; set;

//         //public string Year { get; set;

//         //public string MaxMark { get; set;

//         //public string PassMark { get; set;

//         //public string Percentage { get; set;

//         //public string Board { get; set;


//         public string LastSchoolDetails { get; set;


//         // Simplified single-entry Previous School (used by the redesigned Registration form)
//         public string PrevSchoolName { get; set;

//         public string PrevClass { get; set;




//         //Admitted in
//         //public string AdmissionDate { get; set;

//         public string AClass { get; set;

//         public string SessionId { get; set;

//         public string AdmissionCategory { get; set;

//         public string AStream { get; set;

//         public bool Transport { get; set;


//         //Sibling Detail
//         //public string SiblingName { get; set;

//         //public string SClass { get; set;

//         //public string SRelation { get; set;


//         public string siblingID { get; set;


//         //RTE Student
//         public bool RTEStudent { get; set;

//         public string RTEStudentBase { get; set;

//         public string CertificateNo { get; set;



//         public string SStatus { get; set;


//         public string Remark { get; set;



//         public string RAdmissionNo { get; set;

//         public string RAdmissionRemark { get; set;



//           //Registration Fee (NAYA ADDED)
//         public decimal? FeeAmount { get; set;

//         public string PaymentMode { get; set;

//         public string FeeRemarks { get; set;


//    


//     public class RegistrationFormDownload
//     {
//         public string SchoolLogo { get; set;

//         public string SchoolName { get; set;

//         public string SchoolAddress1 { get; set;

//         public string SchoolAddress2 { get; set;

//         public string ContactNo { get; set;

//         public string Email { get; set;

//         public string scountry { get; set;

//         public string scity { get; set;

//         public string sstate { get; set;

//         public int SchoolID { get; set;

//         public string RegistrationNumber { get; set;

//         public long Id { get; set;

//         public string Title { get; set;

//         public string Gender { get; set;

//         public string FirstName { get; set;

//         public string MiddleName { get; set;

//         public string LastName { get; set;

//         public string StudentName { get; set;

//         public string FatherTitle { get; set;

//         public string FatherName { get; set;

//         public string FQualification { get; set;

//         public string FOccupation { get; set;

//         public string F_ContactNo { get; set;

//         public string F_Email { get; set;

//         public string MotherTitle { get; set;

//         public string MotherName { get; set;

//         public string MQualification { get; set;

//         public string MOccupation { get; set;

//         public string M_ContactNo { get; set;

//         public string M_Email { get; set;

//         public string PAddress { get; set;

//         public string PPost { get; set;

//         public string PPincode { get; set;

//         public string PCity { get; set;

//         public string PState { get; set;

//         public string PCountry { get; set;

//         public string PThana { get; set;

//         public string PTahsil { get; set;

//         public string CAddress { get; set;

//         public string CPost { get; set;

//         public string CPincode { get; set;

//         public string CCity { get; set;

//         public string CState { get; set;

//         public string CCountry { get; set;

//         public string CThana { get; set;

//         public string CTahsil { get; set;

//         public string StudendMobile { get; set;

//         public string StudendEmail { get; set;

//         public string GTitle { get; set;

//         public string GName { get; set;

//         public string GQualification { get; set;

//         public string GOccupation { get; set;

//         public string GuardianMobile { get; set;

//         public string GuardianEmail { get; set;

//         public string SAadharNumber { get; set;

//         public string SPanNumber { get; set;

//         public string SDOB { get; set;

//         public string SCategory { get; set;

//         public string SSubCategory { get; set;

//         public string SReligion { get; set;


//         //Bank Detail
//         //public string BankACNumber { get; set;

//         //public string BankACName { get; set;

//         //public string IFSCCode { get; set;


//         //Last School Detail
//         //public string LSchoolName { get; set;

//         //public string LAddress { get; set;

//         //public string LastClass { get; set;

//         //public string Year { get; set;

//         //public string MaxMark { get; set;

//         //public string PassMark { get; set;

//         //public string Percentage { get; set;

//         //public string Board { get; set;




//         //Admitted in
//         //public string AdmissionDate { get; set;

//         public string ASession { get; set;

//         public string AStream { get; set;

//         public string AClass { get; set;

//         public string ACategory { get; set;

//         public bool ATransportFacility { get; set;


//         //Sibling Detail
//         //public string SiblingName { get; set;

//         //public string SClass { get; set;

//         //public string SRelation { get; set;


//         //RTE Student
//         public bool RTEStudent { get; set;

//         public string RTEStudentBase { get; set;

//         public string CertificateNo { get; set;



//         public bool SStatus { get; set;


//         public string Remark { get; set;

//         public List<DownloadLastSchoolDetails> DownloadLastSchoolDetails { get; set;

//         public List<DownloadSiblingDetails> DownloadSiblingDetails { get; set;

//    

//     public class DownloadLastSchoolDetails
//     {
//         public string LSchoolName { get; set;

//         public string LAddress { get; set;

//         public string LastClass { get; set;

//         public string Year { get; set;

//         public string MaxMark { get; set;

//         public string PassMark { get; set;

//         public string Percentage { get; set;

//         public string Board { get; set;

//    

//     public class DownloadSiblingDetails
//     {
//         public string SiblingName { get; set;

//         public string SClass { get; set;

//         public string SRelation { get; set;

//    

//     public class DownloadAdmissionForm
//     {
//         public string SchoolLogo { get; set;

//         public string SchoolName { get; set;

//         public string SchoolAddress1 { get; set;

//         public string SchoolAddress2 { get; set;

//         public string ContactNo { get; set;

//         public string Email { get; set;

//         public string scountry { get; set;

//         public string scity { get; set;

//         public string sstate { get; set;

//         public string AdmissionNo { get; set;

//         public int SchoolID { get; set;

//         public long Id { get; set;

//         public string Title { get; set;

//         public string Gender { get; set;

//         public string FirstName { get; set;

//         public string MiddleName { get; set;

//         public string LastName { get; set;

//         public string FatherTitle { get; set;

//         public string FatherName { get; set;

//         public string FQualification { get; set;

//         public string FOccupation { get; set;

//         public string F_ContactNo { get; set;

//         public string F_Email { get; set;

//         public string MotherTitle { get; set;

//         public string MotherName { get; set;

//         public string MQualification { get; set;

//         public string MOccupation { get; set;

//         public string M_ContactNo { get; set;

//         public string M_Email { get; set;

//         public string PAddress { get; set;

//         public string PPost { get; set;

//         public string PPincode { get; set;

//         public string PCity { get; set;

//         public string PState { get; set;

//         public string PCountry { get; set;

//         public string PThana { get; set;

//         public string PTahsil { get; set;

//         public string CAddress { get; set;

//         public string CPost { get; set;

//         public string CPincode { get; set;

//         public string CCity { get; set;

//         public string CState { get; set;

//         public string CCountry { get; set;

//         public string CThana { get; set;

//         public string CTahsil { get; set;

//         public string StudendMobile { get; set;

//         public string StudendEmail { get; set;

//         public string GTitle { get; set;

//         public string GName { get; set;

//         public string GQualification { get; set;

//         public string GOccupation { get; set;

//         public string GuardianMobile { get; set;

//         public string GuardianEmail { get; set;

//         public string SAadharNumber { get; set;

//         public string SPanNumber { get; set;

//         public string SDOB { get; set;

//         public string SCategory { get; set;

//         public string SSubCategory { get; set;

//         public string SReligion { get; set;


//         //Bank Detail
//         //public string BankACNumber { get; set;

//         //public string BankACName { get; set;

//         //public string IFSCCode { get; set;


//         //Last School Detail
//         //public string LSchoolName { get; set;

//         //public string LAddress { get; set;

//         //public string LastClass { get; set;

//         //public string Year { get; set;

//         //public string MaxMark { get; set;

//         //public string PassMark { get; set;

//         //public string Percentage { get; set;

//         //public string Board { get; set;




//         //Admitted in
//         public string AdmissionDate { get; set;

//         public string AdmSession { get; set;

//         public string AStream { get; set;

//         public string AClass { get; set;

//         public string ASection { get; set;

//         public string AdmissionCategory { get; set;

//         public string ARollNo { get; set;


//         public string AHouse { get; set;

//         public string ASelectedSubject { get; set;

//         public bool Transport { get; set;


//         //Sibling Detail
//         //public string SiblingName { get; set;

//         //public string SClass { get; set;

//         //public string SRelation { get; set;


//         //RTE Student
//         public bool RTEStudent { get; set;

//         public string RTEStudentBase { get; set;

//         public string CertificateNo { get; set;



//         public string BirthCertificate { get; set;

//         public string CastCertificate { get; set;

//         public string TC { get; set;

//         public string MarkSheet { get; set;

//         public string RegistrationForm { get; set;

//         public string StuPhoto { get; set;

//         public string GurPhoto { get; set;

//         public string IncomeCertificate { get; set;

//         public string DomicileCertificate { get; set;


//         public bool SStatus { get; set;


//         public string Remark { get; set;


//         public List<DownloadLastSchoolDetails> DownloadLastSchoolDetails { get; set;

//         public List<DownloadSiblingDetails> DownloadSiblingDetails { get; set;


//    


//     public class RegFees
//     {
//         public int Id { get; set;

//         public string Reg_Id { get; set;

//         public string RegistrationNo { get; set;

//         public string F_ContactNo { get; set;

//         public string StudentName { get; set;

//         public string AClass { get; set;

//         public string FatherName { get; set;

//         public double MinAmnt { get; set;

//         public double AmntReceived { get; set;

//         public double Paid { get; set;

//         public double Unpaid { get; set;


//         public string PaymentMode { get; set;

//         public string Remark { get; set;

//         public string TrnaxID { get; set;

//    

//     public class RegAdvFees
//     {
//         public int Id { get; set;

//         public string Reg_Id { get; set;

//         public string RegistrationNo { get; set;

//         public string F_ContactNo { get; set;

//         public string StudentName { get; set;

//         public string AClass { get; set;

//         public string FatherName { get; set;

//         public double AmntReceived { get; set;


//         public string PaymentMode { get; set;

//         public string Remark { get; set;

//         public string TrnaxID { get; set;

//    

//     public class EnqFollowUp
//     {
//         public int ID { get; set;

//         public int EnqID { get; set;

//         public string EnqNo { get; set;

//         public string EnqType { get; set;

//         public string StudentName { get; set;

//         public string DOB { get; set;

//         public string FName { get; set;

//         public string FNumber { get; set;

//         public string FEmail { get; set;

//         public string MEmail { get; set;

//         public string Address { get; set;

//         public string cStatus { get; set;

//         public string FollowUpDate { get; set;

//         public string CommunicationType { get; set;

//         public string Comments { get; set;

//         public bool ScheduleNC { get; set;

//         public string Purpose { get; set;

//         public string AssignTo { get; set;

//         public string Date { get; set;

//         public string Time { get; set;

//    

//     public class RegFollowUp
//     {
//         public int SchoolID { get; set;

//         public int ID { get; set;

//         public int RegID { get; set;

//         public string RegNo { get; set;

//         public string RegType { get; set;

//         public string StudentName { get; set;

//         public string DOB { get; set;

//         public string FName { get; set;

//         public string FNumber { get; set;

//         public string FEmail { get; set;

//         public string MEmail { get; set;

//         public string Address { get; set;

//         public string cStatus { get; set;

//         public string FollowUpDate { get; set;

//         public string CommunicationType { get; set;

//         public string Comments { get; set;

//         public bool ScheduleNC { get; set;

//         public string Purpose { get; set;

//         public string AssignTo { get; set;

//         public string Date { get; set;

//         public string Time { get; set;

//    


//     public class RegDocumentShow
//     {
//         public int SchoolID { get; set;

//         public int ID { get; set;

//         public int RegID { get; set;

//         public int StudentID { get; set;

//         public string RegNo { get; set;

//         public string RegType { get; set;

//         public string StudentName { get; set;

//         public string DOB { get; set;

//         public string FName { get; set;

//         public string FNumber { get; set;

//         public string FEmail { get; set;

//         public string MEmail { get; set;

//         public string Address { get; set;

//         public string cStatus { get; set;


//    



//     public class AdmDocumentShow
//     {
//         public int SchoolID { get; set;

//         public int ID { get; set;

//         public int RegID { get; set;

//         public int AdmID { get; set;


//         public int StudentID { get; set;

//         public string AdmNo { get; set;


//         public string AdmissionCategory { get; set;

//         public string StudentName { get; set;

//         public string DOB { get; set;

//         public string FName { get; set;

//         public string FNumber { get; set;

//         public string FEmail { get; set;

//         public string MEmail { get; set;


//    


//     public class StudentDocument
//     {
//         public int RegistrationId { get; set;

//         public int StudentId { get; set;

//         public int AdmissionID { get; set;


//         public List<IFormFile> Files { get; set;

//         public List<int> DocumentIds { get; set;

//         public List<string> DocumentNames { get; set;


//    


//




