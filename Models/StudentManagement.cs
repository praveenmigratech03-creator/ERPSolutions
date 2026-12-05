using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace ERPSolutions.Models
{
    public class StudentManagement
    {
        public long Id { get; set; }
        public int StudentType { get; set; }
        public int AcademicSession { get; set; }
        public int Wing { get; set; }
        public int Class { get; set; }
        public int Section { get; set; }
        public string StudentName { get; set; }
        public int AdmissionCategory { get; set; }
        public int AdmissionNo { get; set; }
        public int GuardianName { get; set; }
        public int ContactNo { get; set; }
        public int Status { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
    public class StudentGatePass
    {
        public int GatePassId { get; set; }

        public string IssueMode { get; set; }
        public string AdmissionNumber { get; set; }

        public int StudentID { get; set; }
        public string StudentName { get; set; }
        public List<SelectListItem> ClassName { get; set; }

        public int ClassId { get; set; }
        public List<SelectListItem> SectionName { get; set; }
        public int SectionId { get; set; }

        public string Reason { get; set; }
        public TimeSpan? OutTime { get; set; }
        public string IssuedBy { get; set; }

        public string WhoCame { get; set; }
        public string WhoCameForBulk { get; set; }
        public string OtherName { get; set; }
        public string OtherMobileNo { get; set; }
        public string SearchAdmissionNumber { get; set; }
        public string SearchStudentName { get; set; }
        public int SearchStudentClassId { get; set; }
        public string SearchStudentClassName { get; set; }
        public string StudentClassName { get; set; }
        public string SearchEmpNo { get; set; }
        public string SearchEmpName { get; set; }

        public bool SendSmsFather { get; set; }
        public bool SendSmsMother { get; set; }
        public List<BulkStudentGatePass> BulkStudents { get; set; } = new List<BulkStudentGatePass>();


        public List<string> SelectedStudentIds { get; set; }
        public List<int> SelectedClassIds { get; set; }
        public List<int> SelectedSectionIds { get; set; }

        public List<string> SelectedStudentName { get; set; }
        public string EnteredBy { get; set; }
        public string GatePassNumber { get; set; }
    }
    public class BulkStudentGatePass
    {
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        public int SectionId { get; set; }
        public string StudentName { get; set; }
        public string AdmissionNumber { get; set; }
        public bool IsSelected { get; set; }
    }



}
