using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.WebPages.Html;

namespace ERPSolutions.Models
{
    public class CommonModel
    {
    }

    public class BloodGroup
    {
        public int BloodGroupID { get; set; }
        [Required(ErrorMessage = "Please Enter BloodGroup Name")]
        public string BloodGroupName { get; set; }
        public string EnteredBy { get; set; }
        public string ModifyBy { get; set; }
        public string IpAddress { get; set; }
        public string McAddress { get; set; }
        public string HostName { get; set; }
    }
    public class Qualification
    {
        public int QualificationID { get; set; }
        [Required(ErrorMessage = "Please Enter Qualification Name")]
        public string QualificationName { get; set; }
        public string EnteredBy { get; set; }
        public string ModifyBy { get; set; }
        public string IpAddress { get; set; }
        public string McAddress { get; set; }
        public string HostName { get; set; }
        public bool ForEmp { get; set; }
    }
    public class Occupation
    {
       
        public int OccupationID { get; set; }
        [Required(ErrorMessage = "Please Enter Occupation Name")]
        public string OccupationName { get; set; }
        public string EnteredBy { get; set; }
        public string ModifyBy { get; set; }
        public string IpAddress { get; set; }
        public string McAddress { get; set; }
        public string HostName { get; set; }
    }


    public class Category
    {
        public int CategoryID { get; set; }
        [Required(ErrorMessage = "Please Enter Category Name")]
        public string CategoryName { get; set; }
        public string EnteredBy { get; set; }
        public string ModifyBy { get; set; }
        public string IpAddress { get; set; }
        public string McAddress { get; set; }
        public string HostName { get; set; }
    }


    public class DocumentType
    {
        public int DocumentTypeID { get; set; }
        [Required(ErrorMessage = "Please Enter Document Type Name")]
        public string DocumentTypeName { get; set; }
        public string DocumentTypeCode { get; set; }

        public bool ForStaff { get; set; }
        public bool ForStudent { get; set; }
        public string EnteredBy { get; set; }
        public string ModifyBy { get; set; }
        public string IpAddress { get; set; }
        public string McAddress { get; set; }
        public string HostName { get; set; }

    }
    public class DocumentConfiguration
    {
        public int DocumentConfigurationID { get; set; }
        //[Required(ErrorMessage = "Please Enter Document Type Name")]
        public int[] DocumentTypeIds { get; set; }
        public int AdmissionCategory { get; set; }
        public int EmployeeType { get; set; }
        public string ApplicableFor { get; set; }
        public bool RequirementType { get; set; }

        public string EnteredBy { get; set; }

    }
    public class CountryMaster
    {
        public int CountryId { get; set; }
        [Required(ErrorMessage = "Please Enter Country Name")]
        public string CountryName { get; set; }
        public string EnteredBy { get; set; }
        public string ModifyBy { get; set; }
        public string IpAddress { get; set; }
        public string McAddress { get; set; }
        public string HostName { get; set; }
    }

    public class StateMaster
    {
        public int StateID { get; set; }
        [Range(0, 10000, ErrorMessage = "Please Select Country.")]
        public int CountryID { get; set; }
        [Required(ErrorMessage = "Please Enter State Name")]
        public string StateName { get; set; }
        public string EnteredBy { get; set; }
        public string ModifyBy { get; set; }
        public string IpAddress { get; set; }
        public string McAddress { get; set; }
        public string HostName { get; set; }
    }

    public class CityMaster
    {
        public int CityID { get; set; }
        [Range(0, 10000, ErrorMessage = "Please Select State.")]
        public int StateId { get; set; }
        [Range(0, 10000, ErrorMessage = "Please Select Country.")]
        public int CountryID { get; set; }
        [Required(ErrorMessage = "Please Enter City Name")]
        public string CityName { get; set; }
        public string EnteredBy { get; set; }
        public string ModifyBy { get; set; }
        public string IpAddress { get; set; }
        public string McAddress { get; set; }
        public string HostName { get; set; }
    }
    public class LocationVM
    {
        public int CountryId { get; set; }
        public string CountryName { get; set; }
        public string StateName { get; set; }
        public string CityName { get; set; }

        public List<SelectListItem> CountryList { get; set; } = new List<SelectListItem>();
    }

    public class SubCategoryMaster
    {
        public int SubCategoryID  { get; set; }
        [Range(0,1000, ErrorMessage = "Please Select Category.")]
        //[Required(ErrorMessage = "Please Enter Category Name")]
        public int CategoryId { get; set; }
        [Required(ErrorMessage = "Please Enter SubCategory Name")]
        public string SubCategoryName { get; set; }
        public string EnteredBy { get; set; }

        public string ModifyBy { get; set; }
        public string IpAddress { get; set; }
        public string McAddress { get; set; }
        public string HostName { get; set; }
    }
    
    public class Religion
    {
        public int ReligionID { get; set; }
        [Required(ErrorMessage = "Please Enter Religion Name")]
        public string ReligionName { get; set; }
        public string ModifyBy { get; set; }
        public string IpAddress { get; set; }
        public string McAddress { get; set; }
        public string HostName { get; set; }


    }
    public class Title
    {
        public int TitleID { get; set; }

        [Required(ErrorMessage = "Please Enter Title Name")]
        public string TitleName { get; set; }
        public string ModifyBy { get; set; }
        public string IpAddress { get; set; }
        public string McAddress { get; set; }
        public string HostName { get; set; }

    }

    public class House
    {
        public int HouseID { get; set; }

        [Required(ErrorMessage = "Please Enter House Name")]
        public string HouseName { get; set; }
        public string ModifyBy { get; set; }
        public string IpAddress { get; set; }
        public string McAddress { get; set; }
        public string HostName { get; set; }


    }



    //SubGroup 
    public class SubGroup
    {
        public int SubGroupId { get; set; }
        [Required(ErrorMessage = "Please Enter SubGroupName Name")]
        public string SubGroupName { get; set; }
        [Required(ErrorMessage = "Please select SubGroup Type")]
        public string SubGroupType { get; set; }
        public string EnteredBy { get; set; }
        public List<SubGroupGrid> GridList { get; set; }

    }
    public class SubGroupGrid
    {
        public int SubGroupId { get; set; }
        public string SubGroupName { get; set; }
        public string SubGroupType { get; set; }
    }

    public class Template
    {
        public int TemplateId { get; set; }
        [Required(ErrorMessage = "Please Enter Template Name")]
        public string TemplateName { get; set; }
        public string TemplateBody { get; set; }
        public bool TStatus { get; set; }
        public string EnteredBy { get; set; }

    }


    public class BulkUploadMaster
    {
        public int Id { get; set; }
        public string MasterName { get; set; }
        public string SampleFilePath { get; set; }
    }
    public class BulkUploadViewModel
    {
        public int MasterId { get; set; }
        public IFormFile UploadFile { get; set; }

        public List<BulkUploadMaster> MasterList { get; set; }
    }
}
