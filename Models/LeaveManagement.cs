namespace ERPSolutions.Models
{
    /// <summary>A school holiday shown in the leave calendar.</summary>
    public class HolidayMaster
    {
        public int HolidayID { get; set; }
        public int SchoolID { get; set; }
        public string HolidayName { get; set; }
        public string HolidayDate { get; set; }
        public string HolidayType { get; set; }
        public string Description { get; set; }
        public bool IsDeleted { get; set; }
        public string DeletedBy { get; set; }
        public string DeletedOn { get; set; }
        public string EnteredBy { get; set; }
        public string EnteredOn { get; set; }
    }

    /// <summary>A leave type (Casual, Sick, ...) available to staff.</summary>
    public class LeaveTypeMaster
    {
        public int LeaveTypeID { get; set; }
        public int SchoolID { get; set; }
        public string LeaveTypeName { get; set; }
        public bool IsPaid { get; set; }
        public int? MaxPerYear { get; set; }
        public bool IsDeleted { get; set; }
        public string DeletedBy { get; set; }
        public string DeletedOn { get; set; }
        public string EnteredBy { get; set; }
        public string EnteredOn { get; set; }
    }

    /// <summary>
    /// A staff leave record. Leaves are entered by an administrator, so a saved
    /// record is already approved; the Status column is kept for cancelled /
    /// rejected records and is never hard deleted.
    /// </summary>
    public class StaffLeave
    {
        public int LeaveID { get; set; }
        public int SchoolID { get; set; }
        public string StaffEmail { get; set; }
        public string StaffName { get; set; }
        public int? LeaveTypeID { get; set; }
        public string LeaveTypeName { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public int TotalDays { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public string Remarks { get; set; }
        public bool IsDeleted { get; set; }
        public string DeletedBy { get; set; }
        public string DeletedOn { get; set; }
        public string EnteredBy { get; set; }
        public string EnteredOn { get; set; }
    }
}
