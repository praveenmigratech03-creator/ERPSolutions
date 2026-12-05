using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using static ERPSolutions.Areas.Identity.Pages.Account.ExternalLoginModel;

namespace ERPSolutions.Models
{
    public class SchoolSetup
    {
        [BindProperty]
        public InputModel Input { get; set; }
        CultureInfo ci = new CultureInfo("en-GB");
        public SchoolSetup()
        {
            //YearofEst = Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy"), ci).Date;
            BornBefore = Convert.ToDateTime("01/01/1900", ci);
            SectionOrderNo = 0;
            SessionId = -1;
        }
        public bool agecriteriatype { get; set; }
        public string fromtype { get; set; }
        public string fromvalue { get; set; }
        public string totype { get; set; }
        public string tovalue { get; set; }

        public int SchoolId { get; set; }
        public int SessionId { get; set; }


        public string SessionName { get; set; }
        public int WingId { get; set; }
        public string WingName { get; set; }

        public int BoardId { get; set; }

        public string board { get; set; }


        public string BoardCode { get; set; }
        public string EnteredBy { get; set; }
        public int Class { get; set; }
        public int Capacity { get; set; }
        public int sectionIds { get; set; }


        public string Section { get; set; }
        public string Password { get; set; }




        public int SectionOrderNo { get; set; }
        public string optMode { get; set; }
        public long RecordId { get; set; }

        public string SchoolName { get; set; }
        public string Address { get; set; }

       
        public string ContactNo { get; set; }
        public string WebSite { get; set; }
        public Int64 ImageId { get; set; }
        public string Image { get; set; }
        public string schoolImage { get; set; }

        public string SchoolAddress1 { get; set; }
        public string SchoolAddress2 { get; set; }

        public int ddlCountry { get; set; }
        public int ddlState { get; set; }
        public int ddlCity { get; set; }
        public string PinCode { get; set; }
        public string Email { get; set; }
        public string ContactName { get; set; }

        public string FacebookID { get; set; }
       // public string PSchoolCode { get; set; }
        public string SchoolCode { get; set; }
        public int YearofEst { get; set; }

        public string IpAddress { get; set; }
        public string McAddress { get; set; }
        public string HostName { get; set; }

        public string logoimage { get; set; }



        //newproperty

        public int YearOfAffPearson { get; set; }
        public int yearofestablishment { get; set; }
        public string NocNo { get; set; }
        public string NocIssuingDate { get; set; }
        public string StatusOfAff { get; set; }
        public string AffNo { get; set; }
        public string AffWithBoard { get; set; }
        public string ExtOfAffUpTo { get; set; }
        public string NameOfTrust { get; set; }
        public string PeriodUpTo { get; set; }
        //end
        public int StreamId { get; set; }
        public DateTime BornBefore { get; set; }
        public bool isQuota { get; set; }
        public int CategoryId { get; set; }
        public decimal MinAmtForReg { get; set; }
        public decimal MinAmtForAdm { get; set; }
        public int SectionId { get; set; }
        public long delRecordId { get; set; }
        public string UserId { get; set; }

        public string Stream { get; set; }
        public int StreamIds { get; set; }
        public string UserName { get; set; }
        public string UnchkPermissionData { get; set; }
        public string chkPermissionData { get; set; }
        public string BranchName { get; set; }
        public string BranchCode { get; set; }
        public string SocietyID { get; set; }
        public int ClassId { get; set; }


        public string ClassName { get; set; }


        public int ClassOrderNo { get; set; }
    }


    public class AcademicSession
    {
        public int SessionId { get; set; }
        [Required(ErrorMessage = "Please Enter Session Name")]
        public string SessionName { get; set; }
        public string UserId { get; set; }
    }

    public class RoleMaster
    {
        // AspNetRoles.Id is an nvarchar GUID (ASP.NET Identity), not an int
        public string RoleID { get; set; }
        [Required(ErrorMessage = "Please Enter Role Name")]
        public string RoleName { get; set; }
        public string UserId { get; set; }
    }

    public class GridTypeMaster
    {
        public int GridTypeID { get; set; }
        public string GridTypeName { get; set; }
    }

    // One row of the Role/User permission tree: a sidebar sub-menu entry and
    // the page level permission that guards it.
    public class MenuPermissionItem
    {
        public int MenuId { get; set; }
        public string MainMenu { get; set; }
        public string SubMenu { get; set; }
        public string Controller { get; set; }
        public string Action { get; set; }
        public int PermissionId { get; set; }
    }

    public class LoginUser
    {
        public string UserID { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
    }
    public class Board
    {
        public string UserId { get; set; }
        public int BoardId { get; set; }

        [Required(ErrorMessage = "Please Enter Board Name")]
        public string board { get; set; }
        public string BoardCode { get; set; }
    }
    public class Class
    {
        public string UserId { get; set; }
        public int ClassId { get; set; }
        [Required(ErrorMessage = "Please Enter Class Name")]
        public string ClassName { get; set; }
        [Required(ErrorMessage = "Please Enter Section Name")]
        public string SectionName { get; set; }

        [Required]
        public int ClassOrderNo { get; set; }
    }
    public class SectionName
    {
        public string UserId { get; set; }
        public int sectionIds { get; set; }
        [Required(ErrorMessage = "Please Enter Section")]
        public string Section { get; set; }
        [Required(ErrorMessage = "Please Enter Section Oredr No")]
        public int SectionOrderNo { get; set; }
    }
    public class StreamName
    {
        public string UserId { get; set; }

        [Required(ErrorMessage = "Please Enter Stream Name")]
        public string Stream { get; set; }
        public int StreamIds { get; set; }
    }

    public class Country
    {
        public int CountryID { get; set; }
        public string CountryName { get; set; }
    }

    public class wing
    {
        //[Required(ErrorMessage = "Please Enter Wing Name")]
        public string WingName { get; set; }
        public int schoolId { get; set; }
        public int seatallocationId { get; set; }
        public int wingId { get; set; }
        //[Required(ErrorMessage = "Please select Board")]
        public string Board { get; set; }
        public string SessionId { get; set; }
        public string Section { get; set; }
        public string Stream { get; set; }
        public string Class { get; set; }
        public string capacity { get; set; }
        public string AdmissionCategory { get; set; }
        public string hdnAdmissionCategory { get; set; }
        public float RegistrationFees { get; set; }
    }
    public class wingSetup
    {
        public int  wingSetupId { get; set; }
        public int schoolId { get; set; }
        public int  wingId { get; set; }
        public string WingName { get; set; }
        public string Session { get; set; }
        public string EnquiryStartDate { get; set; }
        public string RegistrationStartDate { get; set; }
        public string AcademicSessionStartDate { get; set; }
        public string AdmissionStartDate { get; set; }
        public string EnquiryEndDate { get; set; }
        public string RegistrationEndDate { get; set; }
        public string AcademicSessionEndDate { get; set; }
        public string AdmissionEndDate { get; set; }
    }
    


    public class schoolsetupExtra
    {
        public int schoolId { get; set; }
        public string SchoolName { get; set; }
        public string BrnachName { get; set; }
    }

    public class City
    {
        public int cityID { get; set; }
        public string CityName { get; set; }
    }
    public class state
    {
        public int stateID { get; set; }
        public string stateName { get; set; }
    }

    public class UserSetup
    {
        public int id { get; set; }
        public int schoolId { get; set; }
        public string userId { get; set; }
        public string userName { get; set; }
    }


    public class SchoolUser
    {
        public int userID { get; set; }

        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required]
        [Display(Name = "Gender")]
        public string Gender { get; set; }

        [Required]
        [Display(Name = "Job Title")]
        public string jobTitle { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Contact number is required.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Contact number must be exactly 10 digits.")]
        [Display(Name = "Contact Number")]
        public string ContactNumber { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
    }

    public class RolePermissionWise
    {
        public List<Permission> permission { get; set; } = new List<Permission>();
        public List<int> assignedIds { get; set; } = new List<int>();
    }
    public class Permission
    {
        public int Id { get; set; }
        public string MainMenu { get; set; }
        public string Submenu { get; set; }
    }

    public class RolePermission
    {
        public int RoleId { get; set; }
        public int PermissionId { get; set; }
    }

    public class PermissionMaster
    {
        public int PermissionID { get; set; }
        [Required(ErrorMessage = "Please Enter Permission Name")]
        public string PermissionName { get; set; }
        public string UserId { get; set; }
    }
    public class ColumnGridMaster
    {
        public int ColumnID { get; set; }
        public string ColumnName { get; set; }
    }
    public class MenuUpdateModel
    {
        public int MainMenuId { get; set; }
        public int SubMenuId { get; set; }
        public string MainMenuName { get; set; }
        public string Action { get; set; }
        public int PermissionId { get; set; }
    }

    public class MainMenuModel
    {
        public string name { get; set; }
        public string controller { get; set; }
    }

    public class SubMainMenuModel
    {
        public int id { get; set; }
        public string name { get; set; }
        public string action { get; set; }
        public string controller { get; set; }
    }

    public class SidebarPermissionModel
    {
        public string ControlName { get; set; }
        public string MainMenuName { get; set; }

        public int SubMenuId { get; set; }
        public string Action { get; set; }


        public string ActionName { get; set; }
        public int PermissionId { get; set; }
        public string UserId { get; set; }

    }
    public class SectionAllocation
    {
        public int SectionAllocationId { get; set; }
        public int SchoolId { get; set; }
        public int SeatAllocationID { get; set; }
        public int SectionID { get; set; }
        public int SectionCapacity { get; set; }

        public int AdmCategoryID { get; set; }
        public float RegistrationFees { get; set; }

    }
    public class ClassMaster
    {
        public long ClassID { get; set; }
        public string ClassName { get; set; }
    }
    public class GroupMaster
    {
        public long GroupID { get; set; }
        public string GRoupName { get; set; }
    }
    public class SMSMaster
    {
        public string ClassIds { get; set; }
        public string GroupIds { get; set; }
        public string ParentType { get; set; }
        public string Message { get; set; }
        public string UserId { get; set; }
        public long SchoolID { get; set; }
        public string Subject { get; set; }
        public string OptMode { get; set; }
    }
}
