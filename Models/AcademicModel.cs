using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Graph;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERPSolutions.Models
{
    public class AcademicModel
    {
    }

    public class CircularModel
    {
        public int CircularId { get; set; }
        public int SchoolID { get; set; }
        public int AppliedFor { get; set; }

        public int? EmployeeType { get; set; }

        public int? ClassId { get; set; }
        public int? SessionId { get; set; }
        public int? StreamId { get; set; }
        public int? AdmissionCategoryId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public IFormFile Document { get; set; }

        public string DocumentPath { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }

        public string EnteredBy { get; set; }
    }
    public class HomeworkModel
    {
        public int HomeworkId { get; set; }
        public int SchoolID { get; set; }
        public int AppliedFor { get; set; }

        public int? EmployeeType { get; set; }

        public int? ClassId { get; set; }
        public int? SessionId { get; set; }
        public int? StreamId { get; set; }
        public int? ReferredBy { get; set; }
        public List<int> Section { get; set; }
        public int? Subject { get; set; }
        public int? GroupName { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public IFormFile Document { get; set; }
        public bool IsRequiredSubmission { get; set; }
        public string SelectedStudentIds { get; set; }
        public bool IsActive { get; set; }

        public string Type { get; set; }

        public string DocumentPath { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }

        public string EnteredBy { get; set; }
    }

    public class ExamDateSheetModel
    {
        public int ExamDateSheetID { get; set; }
        public int SchoolID { get; set; }

        [NotEmptyOrDefault("-1", ErrorMessage = "Please select at least one Class")]

        public int? ClassId { get; set; }
        [NotEmptyOrDefault("-1", ErrorMessage = "Please select at least one Session")]
        public int? SessionId { get; set; }
        [NotEmptyOrDefault("-1", ErrorMessage = "Please select at least one Stream")]
        public int? StreamId { get; set; }

        [NotEmptyOrDefault("-1", ErrorMessage = "Please select at least one Section")]
        public List<int> Section { get; set; }
        [Required]
        public string ExamName { get; set; }
        [Required]
        public string FromDate { get; set; }
        [Required]
        public string ToDate { get; set; }
        public string EnteredBy { get; set; }
    }
    public class ImageGalleryModel
    {
        public int ImageGalleryId { get; set; }
        public int SessionId { get; set; }
        public List<SelectListItem> SessionList { get; set; } = new();
        public int ClassId { get; set; }
        public List<SelectListItem> ClassList { get; set; } = new();
        public string FolderName { get; set; }
        public string ImagePath { get; set; }
        public List<IFormFile> AttachmentFile { get; set; }
        public List<string> ExistingImages { get; set; } = new();
        public string ApplicableFor { get; set; } = "Student";
        public bool ForStudent { get; set; }
        public bool ForStaff { get; set; }
        public string EmployeeType { get; set; }
        public string EnteredBy { get; set; }
        public int SchoolId { get; set; }
        public string SessionName { get; set; }
        public string ClassName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string DeletedImages { get; set; }

    }

}
