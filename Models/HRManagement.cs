using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace ERPSolutions.Models
{
    public class HRManagement
    {
    }

    public class HRYearMaster
    {
        public int SchoolId { get; set; }
        public int HRYearId { get; set; }
        [Required(ErrorMessage = "Please Enter HR Year Name")]
        public string HRYearName { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public int StartDate { get; set; }
        public int Status { get; set; }
        public int SchoolID { get; set; }
        public string userid { get; set; }
    }

    public class LeavePolicyMaster
    {
        public int LeavePolicyId { get; set; }
        [Required(ErrorMessage = "Please Enter Leave Policy Name")]

        public string LeavePolicyName { get; set; }

        public DateTime? EffectiveFrom { get; set; }
        public int LeaveTypeId { get; set; }

        public int MaxLeavePerYear { get; set; }
        public bool IsPaid { get; set; }
        public int ApplyBeforeDays { get; set; }

        public int MaxLeaveAtOnce { get; set; }
        public int MaxContinuousLeave { get; set; }

        public string CreditFrequency { get; set; }
        public int CreditValue { get; set; }
        public int EligibleAfterMonths { get; set; }

        public bool CarryForward { get; set; }
        public bool Encashment { get; set; }
        public bool MedicalProofRequired { get; set; }
        public bool SpecificGender { get; set; }
        public string? Gender { get; set; }
        public string Remarks { get; set; }
        public List<SelectListItem> SchoolList { get; set; } = new();
        public List<SelectListItem> DepartmentList { get; set; } = new();
        public List<SelectListItem> LeaveTypeList { get; set; } = new();
        public List<int> SelectedSchoolIds { get; set; } = new();
        public List<int> SelectedDepartmentIds { get; set; } = new();
    }

    public class PunchPolicyMaster
    {
        public int PunchPolicyId { get; set; }
        [Required(ErrorMessage = "Please Enter Punch Policy Name")]
        public string PunchPolicyName { get; set; }

        public List<int> SelectedSchoolIds { get; set; }
        public List<SelectListItem> SchoolList { get; set; }
        public int LeaveTypeId { get; set; }
        public List<SelectListItem> LeaveTypeList { get; set; }

        public TimeSpan? ShiftStart { get; set; }
        public TimeSpan? ShiftEnd { get; set; }
        public DateTime? EffectiveFrom { get; set; }
        public int LateGraceMinutes { get; set; }
        public int LateHalfDayMinutes { get; set; }
        public int LateAbsentMinutes { get; set; }
        public int LateCountPerMonth { get; set; }
        public string HalfDayCutFrom { get; set; }
    }

    public class PunchPolicyMapping
    {
        public int PunchPolicyMappingId { get; set; }
        public int PunchPolicyId { get; set; }
        public List<SelectListItem> PolicyList { get; set; }
        public int HRYearId { get; set; }
        public List<SelectListItem> HRYearList { get; set; }
        public string EffectiveMonth { get; set; }
        public int DepartmentId { get; set; }
        public List<SelectListItem> DepartmentList { get; set; }
        public string Gender { get; set; }
        public string StaffType { get; set; }
        public string EmployeeIds { get; set; } 
        public List<int> SelectedEmployeeIds { get; set; } 

    }


    public class LeaveBalanceAdjustment
    {
        public int LeaveAdjustmentId { get; set; }
        public Guid? AdjustmentBatchId { get; set; }
        public string AdjustmentMode { get; set; }  
        public int? EmployeeId { get; set; }       
        public string EmployeeIds { get; set; }    

        public int? DepartmentId { get; set; }
        public List<SelectListItem> DepartmentList { get; set; } = new();
        public int? EmpId { get; set; }
        public List<SelectListItem> EmployeeList { get; set; } = new();
        public string Gender { get; set; }

        [Required(ErrorMessage = "Reason is required")]
        public string Reason { get; set; }
        public bool IsNegativeAllowed { get; set; }
        public bool IsCasual { get; set; }
        public decimal? CasualValue { get; set; }
        public bool IsSick { get; set; }
        public decimal? SickValue { get; set; }
        public bool IsEarned { get; set; }
        public decimal? EarnedValue { get; set; }
        public bool IsLWP { get; set; }
        public decimal? LWPValue { get; set; }

    }

}
