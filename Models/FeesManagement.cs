// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Mvc.Rendering; // Ensure this using directive is present
// using System;
// using System.Collections.Generic;
// using System.ComponentModel.DataAnnotations;
// using System.Web.WebPages.Html;

// namespace ERPSolutions.Models
// {
//     public class FeesManagement
//     {
//         public FeeHead FeeHead { get; set; } = new FeeHead();
        
//         // Change the type of HeadCategories and HeadTypes to use Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
//         public IEnumerable<HeadCategoriesList> HeadCategories { get; set; }
//         public IEnumerable<HeadTypeList> HeadTypes { get; set; }
//         public FeeType FeeType { get; set; } = new FeeType();
        
//         // These must be non-null when view renders
//         public IEnumerable<SessionMaster> SessionMasters { get; set; } = new List<SessionMaster>();
//         public IEnumerable<InstallmentList> InstallmentLists { get; set; } = new List<InstallmentList>();
        



//     }

//     public class HeadCategoriesList
//     {
//         public int CategoryId { get; set; }
//         public string CategoryName { get; set; }
//     }

//     public class HeadTypeList
//     {
//         public int TypeId { get; set; }
//         public string TypeName { get; set; }
//     }
//     public class Streams
//     {
//         public int streamId { get; set; }
//         public string StreamName { get; set; }
//     }
//     public class FeeHead
//     {
//         [Key]
//         public int FeeHeadId { get; set; }

//         [Required(ErrorMessage = "Head Name is required")]
//         [StringLength(200)]
//         [Display(Name = "Head Name")]
//         public string HeadName { get; set; }

//         [Required(ErrorMessage = "Head Print Name is required")]
//         [StringLength(200)]
//         [Display(Name = "Head Print Name")]
//         public string HeadPrintName { get; set; }

//         [Required(ErrorMessage = "Priority No is required")]
//         [Display(Name = "Priority No.")]
//         public int? PriorityNo { get; set; }

//         [Required(ErrorMessage = "Head Category is required")]
//         [Display(Name = "Head Category")]
//         public int? CategoryId { get; set; }


//         [Required(ErrorMessage = "Head Type is required")]
//         [Display(Name = "Head Type")]
//         public int? TypeId { get; set; }

//         [StringLength(1000)]
//         public string Remark { get; set; }

//         [Display(Name = "Concession Applicable")]
//         public bool IsConcessionApplicable { get; set; }

//         [Display(Name = "Fine Applicable")]
//         public bool IsFineApplicable { get; set; }

//         public bool ITR { get; set; }

//         [Display(Name = "Late Admission Waiver")]
//         public bool IsLateAdmissionWaiver { get; set; }

//         public bool IsActive { get; set; } = true;

//         public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

//         public DateTime? ModifiedDate { get; set; }
//         public IEnumerable<HeadCategoriesList> HeadCategories { get; set; }
//         public IEnumerable<HeadTypeList> HeadTypes { get; set; }
//     }

//     public class FeeType
//     {
//         [Key]
//         public int FeeTypeId { get; set; }

        
//         [Required(ErrorMessage = "Academic Session is required")]
       
//         [Display(Name = "Academic Session")]
//         public int? AcademicSessionId { get; set; }

        
//         [Required(ErrorMessage = "Fee Type is required")]
//         [StringLength(100, ErrorMessage = "Fee Type cannot exceed 100 characters")]
//         [RegularExpression(
//             @"^[a-zA-Z0-9\s\-\&\(\)\.]+$",
//             ErrorMessage = "Fee Type contains invalid characters"
//         )]
//         [Display(Name = "Fee Type")]
//         public string FeeTypeName { get; set; }


//         [Required(ErrorMessage = "Installment Type is required")]
        
//         [Display(Name = "Installment Type")]
//         public int? InstallmentTypeId { get; set; }
//         [DataType(DataType.Date)]
//         public DateTime? DueDate { get; set; }

//         [DataType(DataType.Date)]
//         public DateTime? InvoiceDate { get; set; }

//         public bool IsActive { get; set; } = true;     // default active
//         public bool IsDeleted { get; set; } = false;   // soft delete

     
//         public int? CreatedBy { get; set; }
//         public DateTime CreatedDate { get; set; } = DateTime.Now;

//         public int? UpdatedBy { get; set; }
//         public DateTime? UpdatedDate { get; set; }
//         public IEnumerable<SessionMaster>? SessionMasters { get; set; }

//         // If you need Installment lists too
//         public IEnumerable<InstallmentTypeList>? InstallmentTypeLists { get; set; }

//         public List<FeeTypeInstallment> Installments { get; set; }
//     }
//     public class FeeTypeInstallment
//     {
//         public int Installid { get; set; }

//         public int InstallType { get; set; }


//         [Required]
//         public string InstallName { get; set; }

//         [DataType(DataType.Date)]
//         public DateTime? DueDate { get; set; }

//         [DataType(DataType.Date)]
//         public DateTime? InvoiceDate { get; set; }

//         public int? AcademicSessionId { get; set; }

//         public int? InstallmentTypeId { get; set; }
//         public int FeeTypeId { get; set; }
//     }
//     public class InstallmentTypeList
//     {
//         public int InstallmentTypeId { get; set; }
//         public string InstallmentTypeName { get; set; }
//     }

//     public class InstallmentList
//     {
//         public int Installid { get; set; }
//         public string InstallName { get; set; }
//     }

//     public class SessionMaster
//     {
//         public int SessionID { get; set; }
//         public string SessionName { get; set; }
//     }
    
//         public class FeeTypesMaster
//     {
//         public int FeeTypeId { get; set; }
//         public string FeeTypeName { get; set; }
//     }
//     public class FeeHeadMaster
//     {
//         public int FeeHeadId { get; set; }
//         public string FeeHead { get; set; }
//     }

//     public class SchoolMaster
//     {
//         public int SchoolId { get; set; }
//         public string SchoolName { get; set; }
//     }

//     public class AdmCategory
//     {
//         public int CategoryID { get; set; }
//         public string CategoryName { get; set; }
//     }
    
//     public class Wing
//     {
//         public int id { get; set; }
//         public string wingName { get; set; }
//     }
//     public enum PurposeType
//         {
//             SchoolFees = 1,
//             Transport = 2,
//             Optional = 3
//     }

//     public class FeeStructure
//     {
//         [Display(Name = "Fee Structure ID")]
//         public int FeeStructureId { get; set; }

//         [Required(ErrorMessage = "Session is required")]
//         [Display(Name = "Academic Session")]
//         public int? AcademicSessionId { get; set; }

//         [Required(ErrorMessage = "School is required")]
//         [Display(Name = "School")]
//         public int? SchoolId { get; set; }

//         [Required(ErrorMessage = "Fee Type is required")]
//         [Display(Name = "Fee Type")]
//         public int? FeeTypeId { get; set; }

//         [Required(ErrorMessage = "Structure Name is required")]
//         [StringLength(200)]
//         [Display(Name = "Structure Name")]
//         public string StructureName { get; set; }

//         [Required(ErrorMessage = "Fee Head is required")]
//         [Display(Name = "Fee Head")]
//         public int? FeeHeadId { get; set; }

//         [Display(Name = "Apply in All Installments")]
//         public bool InAllInstallments { get; set; }

//         [Display(Name = "Apply in Particular Installment")]
//         public bool InParticularInstallment { get; set; }

//         [Required(ErrorMessage = "Purpose is required")]
//         [Display(Name = "Purpose Type")]
//         public PurposeType Purpose { get; set; }

//         // dropdown lists (no display needed usually)
//         public IEnumerable<SessionMaster> SessionMasters { get; set; }
//         public IEnumerable<SchoolMaster> Schools { get; set; }
//         public IEnumerable<FeeTypesMaster> FeeTypes { get; set; }
//         public IEnumerable<FeeHeadMaster> FeeHeads { get; set; }
//         public IEnumerable<InstallmentList> Installments { get; set; }
//         public IEnumerable<FeeInstallAmountVM> FeeInstallAmount { get; set; }
//     }


//     public class FeeInstallAmountVM
//     {
//         public int FeeTypeId { get; set; }
//         public List<int?> FeeStructureDetailIds { get; set; }
//         public List<int> FeeHeadId { get; set; }

//         public bool IsAllInstallments { get; set; } = false;

//         // All Installments
//         public List<int> InstallmentIds { get; set; }
//         public List<decimal> Amounts { get; set; }

//         // Particular Installment
//         public List<int> ParticularInstallmentId { get; set; }
//         public List<decimal> ParticularAmount { get; set; }
//     }
//     public class FeeStructureAssignmentVM
//     {
//         public int AssignmentId { get; set; }
//         public int SchoolId { get; set; }
//         public int AcademicSessionId { get; set; }
//         public int AdmissionCategoryId { get; set; }
//         public int StreamId { get; set; }
//         public int WingId { get; set; }
//         [Required(ErrorMessage = "Please select fee structure")]
//         public int FeeStructureId { get; set; }

//         public bool IsAllInstallment { get; set; }


//         // Dropdown lists
//         public IEnumerable<SchoolMaster> Schools { get; set; } = new List<SchoolMaster>();
//         public IEnumerable<SessionMaster> SessionMasters { get; set; } = new List<SessionMaster>();
//         public IEnumerable<Streams> Stream { get; set; } = new List<Streams>();
//         public IEnumerable<Wing> Wing { get; set; } = new List<Wing>();
//         public IEnumerable<AdmCategory> AdmissionCategory { get; set; } = new List<AdmCategory>();
//         public IEnumerable<FeeStructure> FeeStructures { get; set; } = new List<FeeStructure>();

//         public List<ClassFeeMappingVM> ClassList { get; set; } = new();
//         public List<FeeStructureAssignmentGridVM> AssignmentList { get; set; } = new();
//     }

//     public class FeeStructureAssignmentGridVM
//     {
//         public int AssignmentId { get; set; }
//         public string SchoolName { get; set; }
//         public string SessionName { get; set; }
//         public string StreamName { get; set; }
//         public string WingName { get; set; }
//         public string StructureName { get; set; }
//         public string FeeTypeName { get; set; }
//         public string Amount { get; set; }
//     }

//     public class ClassFeeMappingVM
//     {
//         public int ClassId { get; set; }
//         public string ClassName { get; set; }

//         public bool IsForNewStudents { get; set; }
//         public bool IsForOldStudents { get; set; }
//     }
//     public class SectionMaster
//     {
//         public int SectionID { get; set; }
//         public string SectionName { get; set; }

//         public bool IsForNewStudents { get; set; }
//         public bool IsForOldStudents { get; set; }
//     }
//     public class ConcessionPolicyFilter
//     {
//         public int ConcessionPolicyId { get; set; }
//         public int SessionId { get; set; }
//         public int SchoolId { get; set; }
//         public int PolicyTypeid { get; set; }
//         public string SearchText { get; set; }
//         public string PolicyName { get; set; }
//         public DateTime? FromDate { get; set; }
//         public DateTime? ToDate { get; set; }
//         // Add these so the view's tag helpers can bind to them
//         public IEnumerable<SessionMaster> Sessions { get; set; } = new List<SessionMaster>();
//         public IEnumerable<SchoolMaster> Schools { get; set; } = new List<SchoolMaster>();
//         public IEnumerable<PolicyTypeMaster> PolicyTypes { get; set; } = new List<PolicyTypeMaster>();

//         // Data for table
//         public List<ConcessionPolicyItem> PolicyList { get; set; } = new List<ConcessionPolicyItem>();
//         public List<FeeHeadPolicyVM> FeeHeadList { get; set; }
//     }
//     public class PolicyTypeMaster
//     {
//           public int PolicyTypeId { get; set; }
//         public string PolicyTypeName { get; set; }
//     }

//     public class Paymode
//     {
//         public int ID { get; set; }
//         public string PaymentType { get; set; }
//     }

//     public class ConcessionPolicyItem
//     {
//         public int ConcessionPolicyId { get; set; }

//         public string SessionName { get; set; }
//         public string SchoolName { get; set; }
//         public string PolicyType { get; set; }
//         public string PolicyName { get; set; }
//         public string FromDate { get; set; }
//         public string ToDate { get; set; }
//     }
//     public class FeeHeadPolicyVM
//     {
//         public int FromMonth { get; set; }
//         public int ToMonth { get; set; }
//         public int FeeHeadID { get; set; }
//         public string FeeHead { get; set; }
//         public decimal? FromPercent { get; set; }
//         public decimal? ToPercent { get; set; }

//         public decimal? MaxUpToAmount { get; set; }
//         public bool IsSelect { get; set; }
//     }

   
//     public class StudentFeeERPViewModel
//     {
//         public StudentSearchModel Search { get; set; }
//         public StudentDetailsModel StudentDetails { get; set; }
//         public FeeSummaryModel FeeSummary { get; set; }
//         public IEnumerable<SessionMaster> Sessions { get; set; } = new List<SessionMaster>();
//         public IEnumerable<ClassFeeMappingVM> ClassList { get; set; } = new List<ClassFeeMappingVM>();
//         public IEnumerable<SectionMaster> SecList { get; set; } = new List<SectionMaster>();
//         public List<InstallmentInvoiceModel> InstallmentInvoices { get; set; }
//         public List<Paymode> PaymodeList { get; set; }
//         public int? ClassId { get; set; }
//         public int? SectionId { get; set; }
//         public int? SessionId { get; set; }
//         public int? PaymodeId { get; set; }
//     }
//     public class PaymodeSaveVM
//     {
//         public int PaymodeId { get; set; }
//         public string Remark { get; set; }

//         // Cheque
//         public string ChequeNo { get; set; }
//         public string ChequeMicr { get; set; }
//         public DateTime? ChequeDate { get; set; }
//         public int? ChequeBankId { get; set; }
//         public string ChequeBranch { get; set; }

//         // DD
//         public string DDNo { get; set; }
//         public string DDMicr { get; set; }
//         public DateTime? DDDate { get; set; }
//         public int? DDBankId { get; set; }
//         public string DDBranch { get; set; }

//         // Card / UPI
//         public string CardType { get; set; }
//         public int? CardBankId { get; set; }
//         public string CardInvoice { get; set; }

//         // NEFT
//         public string NeftRef { get; set; }
//     }

//     public class StudentSearchModel
//     {
//         public string AdmissionNoOrName { get; set; }
//         public int? ClassId { get; set; }
//         public int? SectionId { get; set; }
//         public string AcademicYear { get; set; }
//     }
//     public class StudentDetailsModel
//     {
//         public int StudentId { get; set; }
//         public string StudentName { get; set; }
//         public string AdmissionNo { get; set; }
//         public string ClassSection { get; set; }
//         public string FatherName { get; set; }
//         public string Category { get; set; }
//         public string Status { get; set; }
//         public string label { get; set; }
//         public string value { get; set; }
//     }
//     public class FeeSummaryModel
//     {
//         public decimal TotalFees { get; set; }
//         public decimal Discount { get; set; }
//         public decimal PaidAmount { get; set; }
//         public decimal DueAmount { get; set; }
//     }
//     public class InstallmentInvoiceModel
//     {
//         public int InvoiceId { get; set; }
//         public string InvoiceNo { get; set; }
//         public DateTime InvoiceDate { get; set; }

//         public decimal TotalAmount { get; set; }
//         public decimal WaiveOffAmount { get; set; }
//         public decimal PaidAmount { get; set; }
//         public decimal DueAmount { get; set; }

//         public string Status { get; set; }   // OPEN / PAID / PARTIAL
//         public bool IsSelected { get; set; } // Checkbox
//     }
//     public class InvoiceItemViewModel
//     {
//         public string InvoiceNo { get; set; }
//         public int FeeHeadId { get; set; }      // optional: for reference

//         public int Invoicedetailid { get; set; }
//         public string FeeHead { get; set; }     // e.g., "Tuition"
//         public decimal Amount { get; set; }     // e.g., 1000.00 
//         public decimal WaiveOffAmount { get; set; }
//         public int StudentId { get; set; }
//     }
//     public class PaySelectedInvoicesVM
//     {
//         public int StudentId { get; set; }
//         public decimal TotalDueAmount { get; set; }

//         public List<InvoicePayItemVM> InvoiceList { get; set; }

//         public int PaymodeId { get; set; }
//         public string Remark { get; set; }

//         public string ChequeNo { get; set; }
//         public string ChequeMicr { get; set; }
//         public DateTime? ChequeDate { get; set; }
//         public string ChequeBank { get; set; }
//         public string ChequeBranch { get; set; }

//         public string DDNo { get; set; }
//         public string DDMicr { get; set; }
//         public DateTime? DDDate { get; set; }
//         public string DDBankId { get; set; }
//         public string DDBranch { get; set; }

//         public string CardType { get; set; }
//         public string CardBank { get; set; }
//         public string CardInvoice { get; set; }

//         public string NeftRef { get; set; }
//     }



//     public class InvoicePayItemVM
//     {
//         public int InvoiceId { get; set; }
//         public decimal DueAmount { get; set; }
//     }
//     public class InvoiceWaiveOffVM
//     {
//         public int StudentId { get; set; }
//         public int InvoiceDetailId { get; set; }
//         public decimal Amount { get; set; }
//         public decimal WaiveOffAmount { get; set; }
//         public int HeadId { get; set; }

//     }
//     public class InvoiceWaiveOffSaveVM
//     {
//         public string EnteredBy { get; set; }
//         public List<InvoiceWaiveOffVM> Items { get; set; }
//     }


//     public class FeeReport
//     {
//         public long SchoolId { get; set; }
//         public string SessionId { get; set; }
//         public string SectionId { get; set; }
//         public string ClassId { get; set; }
//         public string FromDate { get; set; }
//         public string Todate { get; set; }
//     }
//     public class StudentConcession
//     {
//         public int StudentId { get; set; }
//         public string Session { get; set; }
//         public string CreatedBy { get; set; }
//         public bool IsActive { get; set; }
       
//         public string StudentName { get; set; }
//         public string AdmissionNumber { get; set; }
//         public string Class { get; set; }
//         public string Section { get; set; }
//         public string StreamName { get; set; }
//         public string PolicyName { get; set; }
//         public DateTime? CreatedOn { get; set; }
//         public string Remark { get; set; }
//         public string PolicyId { get; set; }
//         public DateTime? DeletedDate { get; set; }
//     }

//     public class ConcessionViewModel
//     {
//         public string SearchText { get; set; }
//         public int? SessionId { get; set; }
//         public int? ClassId { get; set; }
//         public int? StreamId { get; set; }
//         public int? SectionId { get; set; }

//         public int SelectedPolicyId { get; set; }
//         public List<int> SelectedStudentIds { get; set; } = new();
//         public IEnumerable<SessionMaster> Sessions { get; set; } = new List<SessionMaster>();
//         public IEnumerable<ClassFeeMappingVM> ClassList { get; set; } = new List<ClassFeeMappingVM>();
//         public IEnumerable<SectionMaster> SecList { get; set; } = new List<SectionMaster>();
//         public IEnumerable<Streams> Streams { get; set; } = new List<Streams>();
//         public List<StudentConcession> Concessions { get; set; } = new();
//         public StudentConcession NewConcession { get; set; }
//     }
//     public class waveofViewModel
//     {
//         public List<WaveOffListVM> Concessions { get; set; } = new();

//         public IEnumerable<SessionMaster> Sessions { get; set; } = new List<SessionMaster>();

//         public int SessionId { get; set; }
//         public int ClassId { get; set; }
//         public int SectionId { get; set; }
//         public int StreamId { get; set; }
//     }

  
  
//     public class WaveOffSaveVM
//     {

//         public int Studentid { get; set; }
//         public int InvoiceDetailId { get; set; }
//         public decimal Amount { get; set; }
//         public decimal WaiveOffAmount { get; set; }
//         public decimal Adjustment { get; set; }
//         public string Remark { get; set; }
//         public string Reason { get; set; }
//         public int Headid { get; set; }
//         public string ApprovedBY { get; set; }
//     }
  
//     public class WaveOffListVM
//     {
//         public int WaveId { get; set; }

//         public int StudentId { get; set; }
//         public string AdmissionNumber { get; set; }
//         public string StudentName { get; set; }

//         public string DueSession { get; set; }
//         public string InvoiceNo { get; set; }
//         public string HeadName { get; set; }

//         public decimal WaveAmount { get; set; }
//         public decimal AdjustmentAmount { get; set; }

//         public string Reason { get; set; }

//         public bool IsCancel { get; set; }
//         public string ApprovedBy { get; set; }
//         public DateTime? ApprovedDate { get; set; }

//         public string Status { get; set; }
//     }
//     public class CancelFeeReceiptRequest
//     {
//         public List<CancelStudentItem> Students { get; set; } = new();
//         public string Remark { get; set; }
//     }

//     public class CancelStudentItem
//     {
//         public int StudentId { get; set; }
//         public string ReceiptNo { get; set; }
//         }
//     public class StudentReceiptVM
//     {
//         public string StudentName { get; set; }
//         public string AdmissionNumber { get; set; }
//         public string ClassName { get; set; }
//         public string SectionName { get; set; }
//         public string StreamName { get; set; }
//         public string ReceiptNo { get; set; }
//     }
// }

// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Mvc.Rendering; // Ensure this using directive is present
// using System;
// using System.Collections.Generic;
// using System.ComponentModel.DataAnnotations;
// using System.Web.WebPages.Html;

// namespace ERPSolutions.Models
// {
//     public class FeesManagement
//     {
//         public FeeHead FeeHead { get; set; } = new FeeHead();

//         // Change the type of HeadCategories and HeadTypes to use Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
//         public IEnumerable<HeadCategoriesList> HeadCategories { get; set; }
//         public IEnumerable<HeadTypeList> HeadTypes { get; set; }
//         public FeeType FeeType { get; set; } = new FeeType();

//         // These must be non-null when view renders
//         public IEnumerable<SessionMaster> SessionMasters { get; set; } = new List<SessionMaster>();
//         public IEnumerable<InstallmentList> InstallmentLists { get; set; } = new List<InstallmentList>();

//     }

//     public class HeadCategoriesList
//     {
//         public int CategoryId { get; set; }
//         public string CategoryName { get; set; }
//     }

//     public class HeadTypeList
//     {
//         public int TypeId { get; set; }
//         public string TypeName { get; set; }
//     }
//     public class Streams
//     {
//         public int streamId { get; set; }
//         public string StreamName { get; set; }
//     }
//     public class FeeHead
//     {
//         [Key]
//         public int FeeHeadId { get; set; }

//         [Required(ErrorMessage = "Fee Head Name is required")]
//         [StringLength(200)]
//         [Display(Name = "Fee Head Name")]
//         public string HeadName { get; set; }

//         [StringLength(200)]
//         [Display(Name = "Head Print Name")]
//         public string HeadPrintName { get; set; }

//         [Display(Name = "Priority No.")]
//         public int? PriorityNo { get; set; }

//         // [Display(Name = "Head Category")]
//         // public int? CategoryId { get; set; }

//         // [Display(Name = "Head Type")]
//         // public int? TypeId { get; set; }

//         [StringLength(1000)]
//         public string Remark { get; set; }

//         [Display(Name = "Concession Applicable")]
//         public bool IsConcessionApplicable { get; set; }

//         [Display(Name = "Fine Applicable")]
//         public bool IsFineApplicable { get; set; }

//         public bool ITR { get; set; }

//         [Display(Name = "Late Admission Waiver")]
//         public bool IsLateAdmissionWaiver { get; set; }

//         public bool IsActive { get; set; } = true;

//         public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

//         public DateTime? ModifiedDate { get; set; }
//         // public IEnumerable<HeadCategoriesList> HeadCategories { get; set; }
//         // public IEnumerable<HeadTypeList> HeadTypes { get; set; }
//     }

//     public class FeeType
//     {
//         [Key]
//         public int FeeTypeId { get; set; }

//         [Required(ErrorMessage = "Academic Session is required")]
//         [Display(Name = "Academic Session")]
//         public int? AcademicSessionId { get; set; }

//         [Required(ErrorMessage = "Fee Type is required")]
//         [StringLength(100, ErrorMessage = "Fee Type cannot exceed 100 characters")]
//         [RegularExpression(
//             @"^[a-zA-Z0-9\s\-\&\(\)\.]+$",
//             ErrorMessage = "Fee Type contains invalid characters"
//         )]
//         [Display(Name = "Fee Type")]
//         public string FeeTypeName { get; set; }

//         [Required(ErrorMessage = "Installment Type is required")]
//         [Display(Name = "Installment Type")]
//         public int? InstallmentTypeId { get; set; }

//         [DataType(DataType.Date)]
//         public DateTime? DueDate { get; set; }

//         [DataType(DataType.Date)]
//         public DateTime? InvoiceDate { get; set; }

//         public bool IsActive { get; set; } = true;     // default active
//         public bool IsDeleted { get; set; } = false;   // soft delete

//         public int? CreatedBy { get; set; }
//         public DateTime CreatedDate { get; set; } = DateTime.Now;

//         public int? UpdatedBy { get; set; }
//         public DateTime? UpdatedDate { get; set; }
//         public IEnumerable<SessionMaster>? SessionMasters { get; set; }

//         // If you need Installment lists too
//         public IEnumerable<InstallmentTypeList>? InstallmentTypeLists { get; set; }

//         public List<FeeTypeInstallment> Installments { get; set; }

//         // ===================================================
//         // NEW: Fee wizard fields (Step 1 / Step 2 / Step 3)
//         // ===================================================

//         // Step 1 — dropdown source for "select fee type"
//         public IEnumerable<FeeTypesMaster>? FeeTypeMasterList { get; set; }

//         // Step 1 — repeating fee type + amount rows
//         public List<FeeAmountRow> FeeAmounts { get; set; } = new List<FeeAmountRow>();

//         // Step 2 — selected months (1=Apr ... 12=Mar)
//         public List<int> SelectedMonths { get; set; } = new List<int>();

//         // Step 3 — dropdown source for applicable classes
//         public IEnumerable<ClassFeeMappingVM>? ClassMasterList { get; set; }

//         // Step 3 — selected class ids
//         public List<int> SelectedClasses { get; set; } = new List<int>();
//     }

//     // NEW: supporting class for Step 1 repeating rows
//     public class FeeAmountRow
//     {
//         [Required(ErrorMessage = "Fee Type is required")]
//         public int? FeeTypeId { get; set; }

//         [Required(ErrorMessage = "Amount is required")]
//         [Range(0, double.MaxValue, ErrorMessage = "Amount must be positive")]
//         public decimal? Amount { get; set; }
//     }

//     public class FeeTypeInstallment
//     {
//         public int Installid { get; set; }

//         public int InstallType { get; set; }

//         [Required]
//         public string InstallName { get; set; }

//         [DataType(DataType.Date)]
//         public DateTime? DueDate { get; set; }

//         [DataType(DataType.Date)]
//         public DateTime? InvoiceDate { get; set; }

//         public int? AcademicSessionId { get; set; }

//         public int? InstallmentTypeId { get; set; }
//         public int FeeTypeId { get; set; }
//     }
//     public class InstallmentTypeList
//     {
//         public int InstallmentTypeId { get; set; }
//         public string InstallmentTypeName { get; set; }
//     }

//     public class InstallmentList
//     {
//         public int Installid { get; set; }
//         public string InstallName { get; set; }
//     }

//     public class SessionMaster
//     {
//         public int SessionID { get; set; }
//         public string SessionName { get; set; }
//     }

//     public class FeeTypesMaster
//     {
//         public int FeeTypeId { get; set; }
//         public string FeeTypeName { get; set; }
//     }
//     public class FeeHeadMaster
//     {
//         public int FeeHeadId { get; set; }
//         public string FeeHead { get; set; }
//     }

//     public class SchoolMaster
//     {
//         public int SchoolId { get; set; }
//         public string SchoolName { get; set; }
//     }

//     public class AdmCategory
//     {
//         public int CategoryID { get; set; }
//         public string CategoryName { get; set; }
//     }

//     public class Wing
//     {
//         public int id { get; set; }
//         public string wingName { get; set; }
//     }
//     public enum PurposeType
//     {
//         SchoolFees = 1,
//         Transport = 2,
//         Optional = 3
//     }

//     public class FeeStructure
//     {
//         [Display(Name = "Fee Structure ID")]
//         public int FeeStructureId { get; set; }

//         [Required(ErrorMessage = "Session is required")]
//         [Display(Name = "Academic Session")]
//         public int? AcademicSessionId { get; set; }

//         [Required(ErrorMessage = "School is required")]
//         [Display(Name = "School")]
//         public int? SchoolId { get; set; }

//         [Required(ErrorMessage = "Fee Type is required")]
//         [Display(Name = "Fee Type")]
//         public int? FeeTypeId { get; set; }

//         [Required(ErrorMessage = "Structure Name is required")]
//         [StringLength(200)]
//         [Display(Name = "Structure Name")]
//         public string StructureName { get; set; }

//         [Required(ErrorMessage = "Fee Head is required")]
//         [Display(Name = "Fee Head")]
//         public int? FeeHeadId { get; set; }

//         [Display(Name = "Apply in All Installments")]
//         public bool InAllInstallments { get; set; }

//         [Display(Name = "Apply in Particular Installment")]
//         public bool InParticularInstallment { get; set; }

//         [Required(ErrorMessage = "Purpose is required")]
//         [Display(Name = "Purpose Type")]
//         public PurposeType Purpose { get; set; }

//         // dropdown lists (no display needed usually)
//         public IEnumerable<SessionMaster> SessionMasters { get; set; }
//         public IEnumerable<SchoolMaster> Schools { get; set; }
//         public IEnumerable<FeeTypesMaster> FeeTypes { get; set; }
//         public IEnumerable<FeeHeadMaster> FeeHeads { get; set; }
//         public IEnumerable<InstallmentList> Installments { get; set; }
//         public IEnumerable<FeeInstallAmountVM> FeeInstallAmount { get; set; }
//     }

//     public class FeeInstallAmountVM
//     {
//         public int FeeTypeId { get; set; }
//         public List<int?> FeeStructureDetailIds { get; set; }
//         public List<int> FeeHeadId { get; set; }

//         public bool IsAllInstallments { get; set; } = false;

//         // All Installments
//         public List<int> InstallmentIds { get; set; }
//         public List<decimal> Amounts { get; set; }

//         // Particular Installment
//         public List<int> ParticularInstallmentId { get; set; }
//         public List<decimal> ParticularAmount { get; set; }
//     }
//     public class FeeStructureAssignmentVM
//     {
//         public int AssignmentId { get; set; }
//         public int SchoolId { get; set; }
//         public int AcademicSessionId { get; set; }
//         public int AdmissionCategoryId { get; set; }
//         public int StreamId { get; set; }
//         public int WingId { get; set; }
//         [Required(ErrorMessage = "Please select fee structure")]
//         public int FeeStructureId { get; set; }

//         public bool IsAllInstallment { get; set; }

//         // Dropdown lists
//         public IEnumerable<SchoolMaster> Schools { get; set; } = new List<SchoolMaster>();
//         public IEnumerable<SessionMaster> SessionMasters { get; set; } = new List<SessionMaster>();
//         public IEnumerable<Streams> Stream { get; set; } = new List<Streams>();
//         public IEnumerable<Wing> Wing { get; set; } = new List<Wing>();
//         public IEnumerable<AdmCategory> AdmissionCategory { get; set; } = new List<AdmCategory>();
//         public IEnumerable<FeeStructure> FeeStructures { get; set; } = new List<FeeStructure>();

//         public List<ClassFeeMappingVM> ClassList { get; set; } = new();
//         public List<FeeStructureAssignmentGridVM> AssignmentList { get; set; } = new();
//     }

//     public class FeeStructureAssignmentGridVM
//     {
//         public int AssignmentId { get; set; }
//         public string SchoolName { get; set; }
//         public string SessionName { get; set; }
//         public string StreamName { get; set; }
//         public string WingName { get; set; }
//         public string StructureName { get; set; }
//         public string FeeTypeName { get; set; }
//         public string Amount { get; set; }
//     }

//     public class ClassFeeMappingVM
//     {
//         public int ClassId { get; set; }
//         public string ClassName { get; set; }

//         public bool IsForNewStudents { get; set; }
//         public bool IsForOldStudents { get; set; }
//     }
//     public class SectionMaster
//     {
//         public int SectionID { get; set; }
//         public string SectionName { get; set; }

//         public bool IsForNewStudents { get; set; }
//         public bool IsForOldStudents { get; set; }
//     }
//     public class ConcessionPolicyFilter
//     {
//         public int ConcessionPolicyId { get; set; }
//         public int SessionId { get; set; }
//         public int SchoolId { get; set; }
//         public int PolicyTypeid { get; set; }
//         public string SearchText { get; set; }
//         public string PolicyName { get; set; }
//         public DateTime? FromDate { get; set; }
//         public DateTime? ToDate { get; set; }
//         // Add these so the view's tag helpers can bind to them
//         public IEnumerable<SessionMaster> Sessions { get; set; } = new List<SessionMaster>();
//         public IEnumerable<SchoolMaster> Schools { get; set; } = new List<SchoolMaster>();
//         public IEnumerable<PolicyTypeMaster> PolicyTypes { get; set; } = new List<PolicyTypeMaster>();

//         // Data for table
//         public List<ConcessionPolicyItem> PolicyList { get; set; } = new List<ConcessionPolicyItem>();
//         public List<FeeHeadPolicyVM> FeeHeadList { get; set; }
//     }
//     public class PolicyTypeMaster
//     {
//         public int PolicyTypeId { get; set; }
//         public string PolicyTypeName { get; set; }
//     }

//     public class Paymode
//     {
//         public int ID { get; set; }
//         public string PaymentType { get; set; }
//     }

//     public class ConcessionPolicyItem
//     {
//         public int ConcessionPolicyId { get; set; }

//         public string SessionName { get; set; }
//         public string SchoolName { get; set; }
//         public string PolicyType { get; set; }
//         public string PolicyName { get; set; }
//         public string FromDate { get; set; }
//         public string ToDate { get; set; }
//     }
//     public class FeeHeadPolicyVM
//     {
//         public int FromMonth { get; set; }
//         public int ToMonth { get; set; }
//         public int FeeHeadID { get; set; }
//         public string FeeHead { get; set; }
//         public decimal? FromPercent { get; set; }
//         public decimal? ToPercent { get; set; }

//         public decimal? MaxUpToAmount { get; set; }
//         public bool IsSelect { get; set; }
//     }

//     public class StudentFeeERPViewModel
//     {
//         public StudentSearchModel Search { get; set; }
//         public StudentDetailsModel StudentDetails { get; set; }
//         public FeeSummaryModel FeeSummary { get; set; }
//         public IEnumerable<SessionMaster> Sessions { get; set; } = new List<SessionMaster>();
//         public IEnumerable<ClassFeeMappingVM> ClassList { get; set; } = new List<ClassFeeMappingVM>();
//         public IEnumerable<SectionMaster> SecList { get; set; } = new List<SectionMaster>();
//         public List<InstallmentInvoiceModel> InstallmentInvoices { get; set; }
//         public List<Paymode> PaymodeList { get; set; }
//         public int? ClassId { get; set; }
//         public int? SectionId { get; set; }
//         public int? SessionId { get; set; }
//         public int? PaymodeId { get; set; }
//     }
//     public class PaymodeSaveVM
//     {
//         public int PaymodeId { get; set; }
//         public string Remark { get; set; }

//         // Cheque
//         public string ChequeNo { get; set; }
//         public string ChequeMicr { get; set; }
//         public DateTime? ChequeDate { get; set; }
//         public int? ChequeBankId { get; set; }
//         public string ChequeBranch { get; set; }

//         // DD
//         public string DDNo { get; set; }
//         public string DDMicr { get; set; }
//         public DateTime? DDDate { get; set; }
//         public int? DDBankId { get; set; }
//         public string DDBranch { get; set; }

//         // Card / UPI
//         public string CardType { get; set; }
//         public int? CardBankId { get; set; }
//         public string CardInvoice { get; set; }

//         // NEFT
//         public string NeftRef { get; set; }
//     }

//     public class StudentSearchModel
//     {
//         public string AdmissionNoOrName { get; set; }
//         public int? ClassId { get; set; }
//         public int? SectionId { get; set; }
//         public string AcademicYear { get; set; }
//     }
//     public class StudentDetailsModel
//     {
//         public int StudentId { get; set; }
//         public string StudentName { get; set; }
//         public string AdmissionNo { get; set; }
//         public string ClassSection { get; set; }
//         public string FatherName { get; set; }
//         public string Category { get; set; }
//         public string Status { get; set; }
//         public string label { get; set; }
//         public string value { get; set; }
//     }
//     public class FeeSummaryModel
//     {
//         public decimal TotalFees { get; set; }
//         public decimal Discount { get; set; }
//         public decimal PaidAmount { get; set; }
//         public decimal DueAmount { get; set; }
//     }
//     public class InstallmentInvoiceModel
//     {
//         public int InvoiceId { get; set; }
//         public string InvoiceNo { get; set; }
//         public DateTime InvoiceDate { get; set; }

//         public decimal TotalAmount { get; set; }
//         public decimal WaiveOffAmount { get; set; }
//         public decimal PaidAmount { get; set; }
//         public decimal DueAmount { get; set; }

//         public string Status { get; set; }   // OPEN / PAID / PARTIAL
//         public bool IsSelected { get; set; } // Checkbox
//     }
//     public class InvoiceItemViewModel
//     {
//         public string InvoiceNo { get; set; }
//         public int FeeHeadId { get; set; }      // optional: for reference

//         public int Invoicedetailid { get; set; }
//         public string FeeHead { get; set; }     // e.g., "Tuition"
//         public decimal Amount { get; set; }     // e.g., 1000.00 
//         public decimal WaiveOffAmount { get; set; }
//         public int StudentId { get; set; }
//     }
//     public class PaySelectedInvoicesVM
//     {
//         public int StudentId { get; set; }
//         public decimal TotalDueAmount { get; set; }

//         public List<InvoicePayItemVM> InvoiceList { get; set; }

//         public int PaymodeId { get; set; }
//         public string Remark { get; set; }

//         public string ChequeNo { get; set; }
//         public string ChequeMicr { get; set; }
//         public DateTime? ChequeDate { get; set; }
//         public string ChequeBank { get; set; }
//         public string ChequeBranch { get; set; }

//         public string DDNo { get; set; }
//         public string DDMicr { get; set; }
//         public DateTime? DDDate { get; set; }
//         public string DDBankId { get; set; }
//         public string DDBranch { get; set; }

//         public string CardType { get; set; }
//         public string CardBank { get; set; }
//         public string CardInvoice { get; set; }

//         public string NeftRef { get; set; }
//     }

//     public class InvoicePayItemVM
//     {
//         public int InvoiceId { get; set; }
//         public decimal DueAmount { get; set; }
//     }
//     public class InvoiceWaiveOffVM
//     {
//         public int StudentId { get; set; }
//         public int InvoiceDetailId { get; set; }
//         public decimal Amount { get; set; }
//         public decimal WaiveOffAmount { get; set; }
//         public int HeadId { get; set; }

//     }
//     public class InvoiceWaiveOffSaveVM
//     {
//         public string EnteredBy { get; set; }
//         public List<InvoiceWaiveOffVM> Items { get; set; }
//     }

//     public class FeeReport
//     {
//         public long SchoolId { get; set; }
//         public string SessionId { get; set; }
//         public string SectionId { get; set; }
//         public string ClassId { get; set; }
//         public string FromDate { get; set; }
//         public string Todate { get; set; }
//     }
//     public class StudentConcession
//     {
//         public int StudentId { get; set; }
//         public string Session { get; set; }
//         public string CreatedBy { get; set; }
//         public bool IsActive { get; set; }

//         public string StudentName { get; set; }
//         public string AdmissionNumber { get; set; }
//         public string Class { get; set; }
//         public string Section { get; set; }
//         public string StreamName { get; set; }
//         public string PolicyName { get; set; }
//         public DateTime? CreatedOn { get; set; }
//         public string Remark { get; set; }
//         public string PolicyId { get; set; }
//         public DateTime? DeletedDate { get; set; }
//     }

//     public class ConcessionViewModel
//     {
//         public string SearchText { get; set; }
//         public int? SessionId { get; set; }
//         public int? ClassId { get; set; }
//         public int? StreamId { get; set; }
//         public int? SectionId { get; set; }

//         public int SelectedPolicyId { get; set; }
//         public List<int> SelectedStudentIds { get; set; } = new();
//         public IEnumerable<SessionMaster> Sessions { get; set; } = new List<SessionMaster>();
//         public IEnumerable<ClassFeeMappingVM> ClassList { get; set; } = new List<ClassFeeMappingVM>();
//         public IEnumerable<SectionMaster> SecList { get; set; } = new List<SectionMaster>();
//         public IEnumerable<Streams> Streams { get; set; } = new List<Streams>();
//         public List<StudentConcession> Concessions { get; set; } = new();
//         public StudentConcession NewConcession { get; set; }
//     }
//     public class waveofViewModel
//     {
//         public List<WaveOffListVM> Concessions { get; set; } = new();

//         public IEnumerable<SessionMaster> Sessions { get; set; } = new List<SessionMaster>();

//         public int SessionId { get; set; }
//         public int ClassId { get; set; }
//         public int SectionId { get; set; }
//         public int StreamId { get; set; }
//     }

//     public class WaveOffSaveVM
//     {
//         public int Studentid { get; set; }
//         public int InvoiceDetailId { get; set; }
//         public decimal Amount { get; set; }
//         public decimal WaiveOffAmount { get; set; }
//         public decimal Adjustment { get; set; }
//         public string Remark { get; set; }
//         public string Reason { get; set; }
//         public int Headid { get; set; }
//         public string ApprovedBY { get; set; }
//     }

//     public class WaveOffListVM
//     {
//         public int WaveId { get; set; }

//         public int StudentId { get; set; }
//         public string AdmissionNumber { get; set; }
//         public string StudentName { get; set; }

//         public string DueSession { get; set; }
//         public string InvoiceNo { get; set; }
//         public string HeadName { get; set; }

//         public decimal WaveAmount { get; set; }
//         public decimal AdjustmentAmount { get; set; }

//         public string Reason { get; set; }

//         public bool IsCancel { get; set; }
//         public string ApprovedBy { get; set; }
//         public DateTime? ApprovedDate { get; set; }

//         public string Status { get; set; }
//     }
//     public class CancelFeeReceiptRequest
//     {
//         public List<CancelStudentItem> Students { get; set; } = new();
//         public string Remark { get; set; }
//     }

//     public class CancelStudentItem
//     {
//         public int StudentId { get; set; }
//         public string ReceiptNo { get; set; }
//     }
//     public class StudentReceiptVM
//     {
//         public string StudentName { get; set; }
//         public string AdmissionNumber { get; set; }
//         public string ClassName { get; set; }
//         public string SectionName { get; set; }
//         public string StreamName { get; set; }
//         public string ReceiptNo { get; set; }
//     }


//     // ===================================================
// // NEW: Fees Collection page (FeesCollection.cshtml)
// // Paste these two classes inside the ERPSolutions.Models namespace
// // (same place as StudentFeeERPViewModel / ClassFeeMappingVM etc.)
// // ===================================================

// public class FeesCollectionPageVM
// {
//     public IEnumerable<ClassFeeMappingVM> ClassList { get; set; } = new List<ClassFeeMappingVM>();
//     public IEnumerable<SectionMaster> SecList { get; set; } = new List<SectionMaster>();

//     public int? ClassId { get; set; }
//     public int? SectionId { get; set; }
//     public string SearchText { get; set; }


//     // NEW — Session dropdown ke liye
//     public List<SessionMaster> SessionMasters { get; set; }
//     public int CurrentSessionId { get; set; }

// }

// public class FeesCollectionRowVM
// {
//     public int StudentId { get; set; }
//     public string AdmissionNo { get; set; }
//     public string StudentName { get; set; }
//     public string ClassName { get; set; }
//     public string SectionName { get; set; }

//     // e.g. "Up to date", "2 paid · Jun half-paid · 2 pending", "5 pending"
//     public string StatusText { get; set; }

//     // "success" | "warning" | "danger" -> drives badge color in the view
//     public string StatusType { get; set; }
// }
// }












using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; // Ensure this using directive is present
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.WebPages.Html;

namespace ERPSolutions.Models
{
    public class FeesManagement
    {
        public FeeHead FeeHead { get; set; } = new FeeHead();

        // Change the type of HeadCategories and HeadTypes to use Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
        public IEnumerable<HeadCategoriesList> HeadCategories { get; set; }
        public IEnumerable<HeadTypeList> HeadTypes { get; set; }
        public FeeType FeeType { get; set; } = new FeeType();

        // These must be non-null when view renders
        public IEnumerable<SessionMaster> SessionMasters { get; set; } = new List<SessionMaster>();
        public IEnumerable<InstallmentList> InstallmentLists { get; set; } = new List<InstallmentList>();

    }

    public class HeadCategoriesList
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
    }

    public class HeadTypeList
    {
        public int TypeId { get; set; }
        public string TypeName { get; set; }
    }
    public class Streams
    {
        public int streamId { get; set; }
        public string StreamName { get; set; }
    }
    public class FeeHead
    {
        [Key]
        public int FeeHeadId { get; set; }

        [Required(ErrorMessage = "Fee Head Name is required")]
        [StringLength(200)]
        [Display(Name = "Fee Head Name")]
        public string HeadName { get; set; }

        [StringLength(200)]
        [Display(Name = "Head Print Name")]
        public string HeadPrintName { get; set; }

        [Display(Name = "Priority No.")]
        public int? PriorityNo { get; set; }

        // [Display(Name = "Head Category")]
        // public int? CategoryId { get; set; }

        // [Display(Name = "Head Type")]
        // public int? TypeId { get; set; }

        [StringLength(1000)]
        public string Remark { get; set; }

        [Display(Name = "Concession Applicable")]
        public bool IsConcessionApplicable { get; set; }

        [Display(Name = "Fine Applicable")]
        public bool IsFineApplicable { get; set; }

        public bool ITR { get; set; }

        [Display(Name = "Late Admission Waiver")]
        public bool IsLateAdmissionWaiver { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime? ModifiedDate { get; set; }

        public IEnumerable<HeadCategoriesList> HeadCategories { get; set; }
        public IEnumerable<HeadTypeList> HeadTypes { get; set; }
    }

    public class FeeType
    {
        [Key]
        public int FeeTypeId { get; set; }

        [Required(ErrorMessage = "Academic Session is required")]
        [Display(Name = "Academic Session")]
        public int? AcademicSessionId { get; set; }

        [Required(ErrorMessage = "Fee Type is required")]
        [StringLength(100, ErrorMessage = "Fee Type cannot exceed 100 characters")]
        [RegularExpression(
            @"^[a-zA-Z0-9\s\-\&\(\)\.]+$",
            ErrorMessage = "Fee Type contains invalid characters"
        )]
        [Display(Name = "Fee Type")]
        public string FeeTypeName { get; set; }

        [Required(ErrorMessage = "Installment Type is required")]
        [Display(Name = "Installment Type")]
        public int? InstallmentTypeId { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? InvoiceDate { get; set; }

        public bool IsActive { get; set; } = true;     // default active
        public bool IsDeleted { get; set; } = false;   // soft delete

        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public IEnumerable<SessionMaster>? SessionMasters { get; set; }

        // If you need Installment lists too
        public IEnumerable<InstallmentTypeList>? InstallmentTypeLists { get; set; }

        public List<FeeTypeInstallment> Installments { get; set; }

        // ===================================================
        // NEW: Fee wizard fields (Step 1 / Step 2 / Step 3)
        // ===================================================

        // Step 1 — dropdown source for "select fee type"
        public IEnumerable<FeeTypesMaster>? FeeTypeMasterList { get; set; }

        // Step 1 — repeating fee type + amount rows
        public List<FeeAmountRow> FeeAmounts { get; set; } = new List<FeeAmountRow>();

        // Step 2 — selected months (1=Apr ... 12=Mar)
        public List<int> SelectedMonths { get; set; } = new List<int>();

        // Step 3 — dropdown source for applicable classes
        public IEnumerable<ClassFeeMappingVM>? ClassMasterList { get; set; }

        // Step 3 — selected class ids
        public List<int> SelectedClasses { get; set; } = new List<int>();
    }

    // NEW: supporting class for Step 1 repeating rows
    public class FeeAmountRow
    {
        [Required(ErrorMessage = "Fee Type is required")]
        public int? FeeTypeId { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        [Range(0, double.MaxValue, ErrorMessage = "Amount must be positive")]
        public decimal? Amount { get; set; }
    }

    public class FeeTypeInstallment
    {
        public int Installid { get; set; }

        public int InstallType { get; set; }

        [Required]
        public string InstallName { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? InvoiceDate { get; set; }

        public int? AcademicSessionId { get; set; }

        public int? InstallmentTypeId { get; set; }
        public int FeeTypeId { get; set; }
    }
    public class InstallmentTypeList
    {
        public int InstallmentTypeId { get; set; }
        public string InstallmentTypeName { get; set; }
    }

    public class InstallmentList
    {
        public int Installid { get; set; }
        public string InstallName { get; set; }
    }

    public class SessionMaster
    {
        public int SessionID { get; set; }
        public string SessionName { get; set; }
    }

    public class FeeTypesMaster
    {
        public int FeeTypeId { get; set; }
        public string FeeTypeName { get; set; }
    }
    public class FeeHeadMaster
    {
        public int FeeHeadId { get; set; }
        public string FeeHead { get; set; }
    }

    public class SchoolMaster
    {
        public int SchoolId { get; set; }
        public string SchoolName { get; set; }
    }

    public class AdmCategory
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
    }

    public class Wing
    {
        public int id { get; set; }
        public string wingName { get; set; }
    }
    public enum PurposeType
    {
        SchoolFees = 1,
        Transport = 2,
        Optional = 3
    }

    public class FeeStructure
    {
        [Display(Name = "Fee Structure ID")]
        public int FeeStructureId { get; set; }

        [Required(ErrorMessage = "Session is required")]
        [Display(Name = "Academic Session")]
        public int? AcademicSessionId { get; set; }

        [Required(ErrorMessage = "School is required")]
        [Display(Name = "School")]
        public int? SchoolId { get; set; }

        [Required(ErrorMessage = "Fee Type is required")]
        [Display(Name = "Fee Type")]
        public int? FeeTypeId { get; set; }

        [Required(ErrorMessage = "Structure Name is required")]
        [StringLength(200)]
        [Display(Name = "Structure Name")]
        public string StructureName { get; set; }

        [Required(ErrorMessage = "Fee Head is required")]
        [Display(Name = "Fee Head")]
        public int? FeeHeadId { get; set; }

        [Display(Name = "Apply in All Installments")]
        public bool InAllInstallments { get; set; }

        [Display(Name = "Apply in Particular Installment")]
        public bool InParticularInstallment { get; set; }

        [Required(ErrorMessage = "Purpose is required")]
        [Display(Name = "Purpose Type")]
        public PurposeType Purpose { get; set; }

        // dropdown lists (no display needed usually)
        public IEnumerable<SessionMaster> SessionMasters { get; set; }
        public IEnumerable<SchoolMaster> Schools { get; set; }
        public IEnumerable<FeeTypesMaster> FeeTypes { get; set; }
        public IEnumerable<FeeHeadMaster> FeeHeads { get; set; }
        public IEnumerable<InstallmentList> Installments { get; set; }
        public IEnumerable<FeeInstallAmountVM> FeeInstallAmount { get; set; }
    }

    public class FeeInstallAmountVM
    {
        public int FeeTypeId { get; set; }
        public List<int?> FeeStructureDetailIds { get; set; }
        public List<int> FeeHeadId { get; set; }

        public bool IsAllInstallments { get; set; } = false;

        // All Installments
        public List<int> InstallmentIds { get; set; }
        public List<decimal> Amounts { get; set; }

        // Particular Installment
        public List<int> ParticularInstallmentId { get; set; }
        public List<decimal> ParticularAmount { get; set; }
    }
    public class FeeStructureAssignmentVM
    {
        public int AssignmentId { get; set; }
        public int SchoolId { get; set; }
        public int AcademicSessionId { get; set; }
        public int AdmissionCategoryId { get; set; }
        public int StreamId { get; set; }
        public int WingId { get; set; }
        [Required(ErrorMessage = "Please select fee structure")]
        public int FeeStructureId { get; set; }

        public bool IsAllInstallment { get; set; }

        // Dropdown lists
        public IEnumerable<SchoolMaster> Schools { get; set; } = new List<SchoolMaster>();
        public IEnumerable<SessionMaster> SessionMasters { get; set; } = new List<SessionMaster>();
        public IEnumerable<Streams> Stream { get; set; } = new List<Streams>();
        public IEnumerable<Wing> Wing { get; set; } = new List<Wing>();
        public IEnumerable<AdmCategory> AdmissionCategory { get; set; } = new List<AdmCategory>();
        public IEnumerable<FeeStructure> FeeStructures { get; set; } = new List<FeeStructure>();

        public List<ClassFeeMappingVM> ClassList { get; set; } = new();
        public List<FeeStructureAssignmentGridVM> AssignmentList { get; set; } = new();
    }

    public class FeeStructureAssignmentGridVM
    {
        public int AssignmentId { get; set; }
        public string SchoolName { get; set; }
        public string SessionName { get; set; }
        public string StreamName { get; set; }
        public string WingName { get; set; }
        public string StructureName { get; set; }
        public string FeeTypeName { get; set; }
        public string Amount { get; set; }
    }

    public class ClassFeeMappingVM
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; }

        public bool IsForNewStudents { get; set; }
        public bool IsForOldStudents { get; set; }
    }
    public class SectionMaster
    {
        public int SectionID { get; set; }
        public string SectionName { get; set; }

        public bool IsForNewStudents { get; set; }
        public bool IsForOldStudents { get; set; }
    }
    public class ConcessionPolicyFilter
    {
        public int ConcessionPolicyId { get; set; }
        public int SessionId { get; set; }
        public int SchoolId { get; set; }
        public int PolicyTypeid { get; set; }
        public string SearchText { get; set; }
        public string PolicyName { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        // Add these so the view's tag helpers can bind to them
        public IEnumerable<SessionMaster> Sessions { get; set; } = new List<SessionMaster>();
        public IEnumerable<SchoolMaster> Schools { get; set; } = new List<SchoolMaster>();
        public IEnumerable<PolicyTypeMaster> PolicyTypes { get; set; } = new List<PolicyTypeMaster>();

        // Data for table
        public List<ConcessionPolicyItem> PolicyList { get; set; } = new List<ConcessionPolicyItem>();
        public List<FeeHeadPolicyVM> FeeHeadList { get; set; }
    }
    public class PolicyTypeMaster
    {
        public int PolicyTypeId { get; set; }
        public string PolicyTypeName { get; set; }
    }

    public class Paymode
    {
        public int ID { get; set; }
        public string PaymentType { get; set; }
    }

    public class ConcessionPolicyItem
    {
        public int ConcessionPolicyId { get; set; }

        public string SessionName { get; set; }
        public string SchoolName { get; set; }
        public string PolicyType { get; set; }
        public string PolicyName { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }
    public class FeeHeadPolicyVM
    {
        public int FromMonth { get; set; }
        public int ToMonth { get; set; }
        public int FeeHeadID { get; set; }
        public string FeeHead { get; set; }
        public decimal? FromPercent { get; set; }
        public decimal? ToPercent { get; set; }

        public decimal? MaxUpToAmount { get; set; }
        public bool IsSelect { get; set; }
    }

    public class StudentFeeERPViewModel
    {
        public StudentSearchModel Search { get; set; }
        public StudentDetailsModel StudentDetails { get; set; }
        public FeeSummaryModel FeeSummary { get; set; }
        public IEnumerable<SessionMaster> Sessions { get; set; } = new List<SessionMaster>();
        public IEnumerable<ClassFeeMappingVM> ClassList { get; set; } = new List<ClassFeeMappingVM>();
        public IEnumerable<SectionMaster> SecList { get; set; } = new List<SectionMaster>();
        public List<InstallmentInvoiceModel> InstallmentInvoices { get; set; }
        public List<Paymode> PaymodeList { get; set; }
        public int? ClassId { get; set; }
        public int? SectionId { get; set; }
        public int? SessionId { get; set; }
        public int? PaymodeId { get; set; }
    }
    public class PaymodeSaveVM
    {
        public int PaymodeId { get; set; }
        public string Remark { get; set; }

        // Cheque
        public string ChequeNo { get; set; }
        public string ChequeMicr { get; set; }
        public DateTime? ChequeDate { get; set; }
        public int? ChequeBankId { get; set; }
        public string ChequeBranch { get; set; }

        // DD
        public string DDNo { get; set; }
        public string DDMicr { get; set; }
        public DateTime? DDDate { get; set; }
        public int? DDBankId { get; set; }
        public string DDBranch { get; set; }

        // Card / UPI
        public string CardType { get; set; }
        public int? CardBankId { get; set; }
        public string CardInvoice { get; set; }

        // NEFT
        public string NeftRef { get; set; }
    }

    public class StudentSearchModel
    {
        public string AdmissionNoOrName { get; set; }
        public int? ClassId { get; set; }
        public int? SectionId { get; set; }
        public string AcademicYear { get; set; }
    }
    public class StudentDetailsModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string AdmissionNo { get; set; }
        public string ClassSection { get; set; }
        public string FatherName { get; set; }
        public string Category { get; set; }
        public string Status { get; set; }
        public string label { get; set; }
        public string value { get; set; }
    }
    public class FeeSummaryModel
    {
        public decimal TotalFees { get; set; }
        public decimal Discount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal DueAmount { get; set; }
    }
    public class InstallmentInvoiceModel
    {
        public int InvoiceId { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal WaiveOffAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal DueAmount { get; set; }

        public string Status { get; set; }   // OPEN / PAID / PARTIAL
        public bool IsSelected { get; set; } // Checkbox
    }
    public class InvoiceItemViewModel
    {
        public string InvoiceNo { get; set; }
        public int FeeHeadId { get; set; }      // optional: for reference

        public int Invoicedetailid { get; set; }
        public string FeeHead { get; set; }     // e.g., "Tuition"
        public decimal Amount { get; set; }     // e.g., 1000.00 
        public decimal WaiveOffAmount { get; set; }
        public int StudentId { get; set; }
    }
    public class PaySelectedInvoicesVM
    {
        public int StudentId { get; set; }
        public decimal TotalDueAmount { get; set; }

        public List<InvoicePayItemVM> InvoiceList { get; set; }

        public int PaymodeId { get; set; }
        public string Remark { get; set; }

        public string ChequeNo { get; set; }
        public string ChequeMicr { get; set; }
        public DateTime? ChequeDate { get; set; }
        public string ChequeBank { get; set; }
        public string ChequeBranch { get; set; }

        public string DDNo { get; set; }
        public string DDMicr { get; set; }
        public DateTime? DDDate { get; set; }
        public string DDBankId { get; set; }
        public string DDBranch { get; set; }

        public string CardType { get; set; }
        public string CardBank { get; set; }
        public string CardInvoice { get; set; }

        public string NeftRef { get; set; }
    }

    public class InvoicePayItemVM
    {
        public int InvoiceId { get; set; }
        public decimal DueAmount { get; set; }
    }
    public class InvoiceWaiveOffVM
    {
        public int StudentId { get; set; }
        public int InvoiceDetailId { get; set; }
        public decimal Amount { get; set; }
        public decimal WaiveOffAmount { get; set; }
        public int HeadId { get; set; }

    }
    public class InvoiceWaiveOffSaveVM
    {
        public string EnteredBy { get; set; }
        public List<InvoiceWaiveOffVM> Items { get; set; }
    }

    public class FeeReport
    {
        public long SchoolId { get; set; }
        public string SessionId { get; set; }
        public string SectionId { get; set; }
        public string ClassId { get; set; }
        public string FromDate { get; set; }
        public string Todate { get; set; }
    }
    public class StudentConcession
    {
        public int StudentId { get; set; }
        public string Session { get; set; }
        public string CreatedBy { get; set; }
        public bool IsActive { get; set; }

        public string StudentName { get; set; }
        public string AdmissionNumber { get; set; }
        public string Class { get; set; }
        public string Section { get; set; }
        public string StreamName { get; set; }
        public string PolicyName { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string Remark { get; set; }
        public string PolicyId { get; set; }
        public DateTime? DeletedDate { get; set; }
    }

    public class ConcessionViewModel
    {
        public string SearchText { get; set; }
        public int? SessionId { get; set; }
        public int? ClassId { get; set; }
        public int? StreamId { get; set; }
        public int? SectionId { get; set; }

        public int SelectedPolicyId { get; set; }
        public List<int> SelectedStudentIds { get; set; } = new();
        public IEnumerable<SessionMaster> Sessions { get; set; } = new List<SessionMaster>();
        public IEnumerable<ClassFeeMappingVM> ClassList { get; set; } = new List<ClassFeeMappingVM>();
        public IEnumerable<SectionMaster> SecList { get; set; } = new List<SectionMaster>();
        public IEnumerable<Streams> Streams { get; set; } = new List<Streams>();
        public List<StudentConcession> Concessions { get; set; } = new();
        public StudentConcession NewConcession { get; set; }
    }
    public class waveofViewModel
    {
        public List<WaveOffListVM> Concessions { get; set; } = new();

        public IEnumerable<SessionMaster> Sessions { get; set; } = new List<SessionMaster>();

        public int SessionId { get; set; }
        public int ClassId { get; set; }
        public int SectionId { get; set; }
        public int StreamId { get; set; }
    }

    public class WaveOffSaveVM
    {
        public int Studentid { get; set; }
        public int InvoiceDetailId { get; set; }
        public decimal Amount { get; set; }
        public decimal WaiveOffAmount { get; set; }
        public decimal Adjustment { get; set; }
        public string Remark { get; set; }
        public string Reason { get; set; }
        public int Headid { get; set; }
        public string ApprovedBY { get; set; }
    }

    public class WaveOffListVM
    {
        public int WaveId { get; set; }

        public int StudentId { get; set; }
        public string AdmissionNumber { get; set; }
        public string StudentName { get; set; }

        public string DueSession { get; set; }
        public string InvoiceNo { get; set; }
        public string HeadName { get; set; }

        public decimal WaveAmount { get; set; }
        public decimal AdjustmentAmount { get; set; }

        public string Reason { get; set; }

        public bool IsCancel { get; set; }
        public string ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }

        public string Status { get; set; }
    }
    public class CancelFeeReceiptRequest
    {
        public List<CancelStudentItem> Students { get; set; } = new();
        public string Remark { get; set; }
    }

    public class CancelStudentItem
    {
        public int StudentId { get; set; }
        public string ReceiptNo { get; set; }
    }
    public class StudentReceiptVM
    {
        public string StudentName { get; set; }
        public string AdmissionNumber { get; set; }
        public string ClassName { get; set; }
        public string SectionName { get; set; }
        public string StreamName { get; set; }
        public string ReceiptNo { get; set; }
    }


    // ===================================================
// NEW: Fees Collection page (FeesCollection.cshtml)
// Paste these two classes inside the ERPSolutions.Models namespace
// (same place as StudentFeeERPViewModel / ClassFeeMappingVM etc.)
// ===================================================

public class FeesCollectionPageVM
{
    public IEnumerable<ClassFeeMappingVM> ClassList { get; set; } = new List<ClassFeeMappingVM>();
    public IEnumerable<SectionMaster> SecList { get; set; } = new List<SectionMaster>();

    public int? ClassId { get; set; }
    public int? SectionId { get; set; }
    public string SearchText { get; set; }


    // NEW — Session dropdown ke liye
    public List<SessionMaster> SessionMasters { get; set; }
    public int CurrentSessionId { get; set; }

}






public class CollectFeesCollectionPaymentVM
{
    public int StudentId { get; set; }
    public int SessionId { get; set; }
    public List<int> MonthNos { get; set; }
    public string PaymentMethod { get; set; }
    public string TransactionId { get; set; }
    public string Remarks { get; set; }

    // Months where the student did not use transport. Their transport fee is
    // removed for that month only and recorded in Fees_TransportExemption.
    public List<int> SkipTransportMonths { get; set; }

    // Head-wise amounts entered at the counter: "Rs 1,000 of tuition" while the
    // remaining Rs 500 of transport stays pending. When empty the old behaviour
    // (collect the full month) is used.
    public List<FeeHeadAllocationVM> Allocations { get; set; }

    // Discount granted in this collection and who authorized it (shown in reports).
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string DiscountAuthorizedById { get; set; }
    public string DiscountAuthorizedBy { get; set; }
    public string DiscountMonthsLabel { get; set; }
}

public class FeeHeadAllocationVM
{
    public int MonthId { get; set; }
    public int FeeTypeId { get; set; }
    public decimal Amount { get; set; }
}

public class FeesCollectionRowVM
{
    public int StudentId { get; set; }
    public string AdmissionNo { get; set; }
    public string StudentName { get; set; }
    public string ClassName { get; set; }
    public string SectionName { get; set; }

    // Whether this admission row is active (currently studying).
    public bool IsActive { get; set; }

    // e.g. "Up to date", "2 paid · Jun half-paid · 2 pending", "5 pending"
    public string StatusText { get; set; }

    // "success" | "warning" | "danger" -> drives badge color in the view
    public string StatusType { get; set; }
}
}