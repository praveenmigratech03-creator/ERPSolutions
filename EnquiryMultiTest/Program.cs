using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TestEnquiry
{
    public class ChildEnquiry
    {
        public string Stu_FName { get; set; }
        public string Stu_MName { get; set; }
        public string stu_LName { get; set; }
        public string Gender { get; set; }
        public string Stu_DOB { get; set; }
        public string Stu_AdharNo { get; set; }
        public string Enqclass { get; set; }
        public string Stream { get; set; }
    }

    public class Enquiry
    {
        public int SchoolID { get; set; }
        public string EnqNo { get; set; }
        public int ID { get; set; }
        public string Stu_FName { get; set; }
        public string Stu_MName { get; set; }
        public string stu_LName { get; set; }
        public string Gender { get; set; }
        public string Stu_DOB { get; set; }
        public string Stream { get; set; }
        public string Enqclass { get; set; }
        public string Stu_MobileNo { get; set; }
        public string StudendEmail { get; set; }
        public string Stu_AdharNo { get; set; }
        public string FatherTitle { get; set; }
        public string FatherName { get; set; }
        public string FQualification { get; set; }
        public string FOccupation { get; set; }
        public string F_ContactNo { get; set; }
        public string F_Email { get; set; }
        public string MotherTitle { get; set; }
        public string MotherName { get; set; }
        public string MQualification { get; set; }
        public string MOccupation { get; set; }
        public string M_ContactNo { get; set; }
        public string M_Email { get; set; }
        public string CAddress { get; set; }
        public string CPost { get; set; }
        public string CPincode { get; set; }
        public string CCity { get; set; }
        public string CState { get; set; }
        public string CCountry { get; set; }
        public string CThana { get; set; }
        public string CTahsil { get; set; }
        public string Source { get; set; }
        public string SubSource { get; set; }
        public bool Transport { get; set; }
        public string SessionId { get; set; }
        public int Enq_status { get; set; }
        public string Enq_Remarks { get; set; }
        public string FollowUpDate { get; set; }
        public List<ChildEnquiry> Children { get; set; } = new List<ChildEnquiry>();
    }

    class Program
    {
        static void Main()
        {
            var eh = new Enquiry
            {
                SchoolID = 1,
                ID = 0,
                Enqclass = "N/A",
                Stream = "N/A",
                StU_FName = null,
                StU_MName = null,
                Stu_LName = null,
                Gender = null,
                Stu_DOB = null,
                Stu_AdharNo = null,
                Stu_MobileNo = "1234567890",
                StudendEmail = "a@b.com",
                FatherTitle = "Mr",
                FatherName = "Test",
                FQualification = "B.A",
                FOccupation = "Teacher",
                F_ContactNo = "9876543210",
                F_Email = "father@test.com",
                MotherTitle = "Mrs",
                MotherName = "Test",
                MQualification = "B.A",
                MOccupation = "Teacher",
                M_ContactNo = "9876543210",
                M_Email = "mother@test.com",
                CAddress = "123 Main St",
                CPost = "123",
                CPincode = "123456",
                CCity = "City",
                CState = "CA",
                CCountry = "India",
                CThana = "Kamalpuri",
                CTahsil = "Kamalpuri",
                Source = "Walk-in",
                SubSource = "Test",
                Transport = false,
                SessionId = "2026",
                Enq_status = 1,
                Enq_Remarks = "",
                FollowUpDate = "01/01/2027",
                Children = new List<ChildEnquiry>
                {
                    new ChildEnquiry { Stu_FName = "Rahul", Stu_LName = "Sharma", Enqclass = "10", Stream = "Science", Gender = "male", Stu_DOB = "01/01/2010", Stu_AdharNo = "123456789012" },
                    new ChildEnquiry { Stu_FName = "Priya", Stu_LName = "Sharma", Enqclass = "9", Stream = "Arts", Gender = "female", Stu_DOB = "02/02/2011", Stu_AdharNo = "123456789013" }
                }
            };

            Console.WriteLine("Children count: " + eh.Children.Count);
            foreach (var c in eh.Children)
            {
                Console.WriteLine($"{c.Stu_FName} -> Class {c.Enqclass}, Stream {c.Stream}");
            }
        }
    }
}
