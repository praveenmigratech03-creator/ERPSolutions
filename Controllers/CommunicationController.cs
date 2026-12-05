using ERPSolutions.DAL;
using ERPSolutions.Filters;
using ERPSolutions.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Net.Mail;


namespace ERPSolutions.Controllers
{
    public class CommunicationController : BaseController
    {
        CommunicationDAL sd = new CommunicationDAL();
        HelperDAL SchoolCode = new HelperDAL();

        [CheckPermission]
        public IActionResult StudentSMSCommunication()
        {
            return View();
        }
        [CheckPermission]
        public IActionResult StudentEmailCommunication()
        {
            return View();
        }

        public JsonResult GetAllClass()
        {
            List<ClassMaster> list = new List<ClassMaster>();
            try
            {
                list = sd.GetAllClass("GetAllClass");
            }

            catch (Exception ex)
            {

            }
            return Json(list);

        }
        public JsonResult GetAllGroup()
        {
            List<GroupMaster> list = new List<GroupMaster>();
            try
            {
                list = sd.GetAllGroup("GetAllGroup");
            }

            catch (Exception ex)
            {

            }
            return Json(list);

        }
        [HttpPost]
        public JsonResult SendSMS([FromBody] SMSMaster obj)
        {
            try
            {
                string userid = GetCurrentUserEmail();
                obj.UserId = userid;
                obj.SchoolID = SchoolCode.getSchoolId(userid);

                obj.OptMode = "SendSMS";

                CommunicationDAL dal = new CommunicationDAL();
                DataTable dt = new DataTable();
                dt = dal.SendSMS(obj);
                //var credentials = Credentials.FromApiKeyAndSecret(
                //"8ddea6f5",
                //"8Wd4SQbw3F@g0Zl5gI19uQh"
                //);

                //var VonageClient = new VonageClient(credentials);
                var status = string.Empty;
                foreach (DataRow row in dt.Rows)
                {
                    string mobileNo = row["MobileNo"]?.ToString();

                    if (!string.IsNullOrEmpty(mobileNo))
                    {
                        //var response = VonageClient.SmsClient.SendAnSmsAsync(
                        //new SendSmsRequest
                        //{
                        //    To = mobileNo,
                        //    From = "Vonage APIs",
                        //    Text = obj.Message
                        //}).Result;


                        // Optional: check status
                        status = "";//response.Messages[0].StatusCode.ToString();
                        
                    }
                }
                return Json(new { success = true, message = status });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        [HttpPost]
        public JsonResult SendEmail([FromBody] SMSMaster obj)
        {
            try
            {
                string userid = GetCurrentUserEmail();
                obj.UserId = userid;
                obj.SchoolID = SchoolCode.getSchoolId(userid);

                obj.OptMode = "SendEmail";

                CommunicationDAL dal = new CommunicationDAL();
                DataTable dt = new DataTable();
                dt = dal.SendEmail(obj);
                
               
                var status = string.Empty;

                string fromEmail = "team.edustring@gmail.com";
                string appPassword = "EduStrings@12345";

                foreach (DataRow row in dt.Rows)
                {
                    string email = row["Email"]?.ToString();

                    if (!string.IsNullOrWhiteSpace(email))
                    {
                        try
                        {
                            MailMessage mail = new MailMessage();
                            mail.From = new MailAddress(fromEmail);
                            mail.To.Add(email);
                            mail.Subject = obj.Subject;   // assuming subject is coming from obj
                            mail.Body = obj.Message;      // assuming message/body is coming from obj
                            mail.IsBodyHtml = true;

                            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                            smtp.Credentials = new NetworkCredential(fromEmail, appPassword);
                            smtp.EnableSsl = true;

                            smtp.Send(mail);
                        }
                        catch (Exception ex)
                        {
                            // optional: log error for this email
                            Console.WriteLine($"Failed for {email}: {ex.Message}");
                        }
                    }
                }
                return Json(new { success = true, message = status });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
