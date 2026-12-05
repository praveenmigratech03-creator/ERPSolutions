using System;

namespace ERPSolutions.Models
{
    /// <summary>
    /// Settings for the monthly "Fee Due Reminder" email job
    /// (edited on the Common Masters > Fee Due Reminder page).
    /// </summary>
    public class FeeDueReminderSettingVM
    {
        public bool IsEnabled { get; set; }

        /// <summary>Day of month the reminder is sent (default 15, valid 1..28).</summary>
        public int DayOfMonth { get; set; } = 15;

        public DateTime? LastRunDate { get; set; }
        public string LastRunSummary { get; set; }
    }

    /// <summary>One student (with pending fees) to email.</summary>
    public class FeeDueStudentVM
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string AdmissionNo { get; set; }
        public string ClassName { get; set; }
        public string SectionName { get; set; }
        public decimal DueAmount { get; set; }
        public int PendingMonths { get; set; }
        public string FatherEmail { get; set; }
        public string MotherEmail { get; set; }
    }
}
