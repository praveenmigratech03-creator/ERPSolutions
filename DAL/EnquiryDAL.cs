// using ERPSolutions.Models;
// using Microsoft.AspNetCore.Http;
// using Microsoft.Data.SqlClient;
// using Microsoft.Extensions.Configuration;
// using OfficeOpenXml;
// using System;
// using System.Collections.Generic;
// using System.Data;
// using System.Globalization;
// using System.IO;
// using System.Web.WebPages;

// namespace ERPSolutions.DAL
// {
//     public class EnquiryDAL
//     {
//         CultureInfo ci = new CultureInfo("en-GB");
//         public IConfigurationRoot GetConnection()

//         {

//             var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appSettings.json").Build();

//             return builder;

//         }


//         // public void EnquiryForm(Enquiry eqb, string userid, out int ResultCaller, out string msgOutCaller, string mode)
//         // {
//         //     using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//         //     {
//         //         SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
//         //         cmd.CommandType = CommandType.StoredProcedure;

//         //         cmd.Parameters.AddWithValue("@Id", eqb.ID);
//         //         cmd.Parameters.AddWithValue("@SchoolID", eqb.SchoolID);
//         //         cmd.Parameters.AddWithValue("@Stu_FName", eqb.Stu_FName);
//         //         cmd.Parameters.AddWithValue("@Stu_MName", eqb.Stu_MName);
//         //         cmd.Parameters.AddWithValue("@stu_LName", eqb.stu_LName);
//         //         cmd.Parameters.AddWithValue("@Gender", eqb.Gender);
//         //         cmd.Parameters.AddWithValue("@Stu_DOB", eqb.Stu_DOB);
//         //         cmd.Parameters.AddWithValue("@Stu_MobileNo", eqb.Stu_MobileNo);
//         //         cmd.Parameters.AddWithValue("@Stu_Email", eqb.StudendEmail);
//         //         cmd.Parameters.AddWithValue("@Stream", eqb.Stream);
//         //         cmd.Parameters.AddWithValue("@Class", eqb.Enqclass);
//         //         cmd.Parameters.AddWithValue("@Stu_AdharNo", eqb.Stu_AdharNo);
//         //         cmd.Parameters.AddWithValue("@FatherTitle", eqb.FatherTitle);
//         //         cmd.Parameters.AddWithValue("@FatherName", eqb.FatherName);
//         //         cmd.Parameters.AddWithValue("@F_Qualification", eqb.FQualification);
//         //         cmd.Parameters.AddWithValue("@F_Occupation", eqb.FOccupation);
//         //         cmd.Parameters.AddWithValue("@F_ContactNo", eqb.F_ContactNo);
//         //         cmd.Parameters.AddWithValue("@F_Email", eqb.F_Email);
//         //         cmd.Parameters.AddWithValue("@MotherTitle", eqb.MotherTitle);
//         //         cmd.Parameters.AddWithValue("@MotherName", eqb.MotherName);
//         //         cmd.Parameters.AddWithValue("@M_Qualification", eqb.MQualification);
//         //         cmd.Parameters.AddWithValue("@M_Occupation", eqb.MOccupation);
//         //         cmd.Parameters.AddWithValue("@M_Email", eqb.M_Email);

//         //         cmd.Parameters.AddWithValue("@M_ContactNo", eqb.M_ContactNo);
//         //         cmd.Parameters.AddWithValue("@Cor_Address", eqb.CAddress);
//         //         cmd.Parameters.AddWithValue("@Cor_Post", eqb.CPost);
//         //         cmd.Parameters.AddWithValue("@Cor_Pincode", eqb.CPincode);
//         //         cmd.Parameters.AddWithValue("@Cor_City", eqb.CCity);
//         //         cmd.Parameters.AddWithValue("@Cor_State", eqb.CState);
//         //         cmd.Parameters.AddWithValue("@Cor_Country", eqb.CCountry);
//         //         cmd.Parameters.AddWithValue("@Cor_Thana", eqb.CThana);
//         //         cmd.Parameters.AddWithValue("@Cor_Tahsil", eqb.CTahsil);

//         //         cmd.Parameters.AddWithValue("@Source", eqb.Source);
//         //         cmd.Parameters.AddWithValue("@SubSource", eqb.SubSource);
//         //         cmd.Parameters.AddWithValue("@Transport", eqb.Transport);
//         //         cmd.Parameters.AddWithValue("@Session", eqb.SessionId);

//         //         cmd.Parameters.AddWithValue("@EnteredBy", userid);
//         //         cmd.Parameters.AddWithValue("@optMode", mode);

//         //         cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
//         //         cmd.Parameters.Add("@result", SqlDbType.Int);


//         //         cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
//         //         cmd.Parameters["@result"].Direction = ParameterDirection.Output;
//         //         con.Open();
//         //         cmd.ExecuteNonQuery();
//         //         msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();

//         //         ResultCaller = Convert.ToInt32(cmd.Parameters["@result"].Value);
//         //     }
//         // }

//         // public void EnqFollowUp(EnqFollowUp eqb, string userid, out int ResultCaller, out string msgOutCaller)
//         // {
//         //     using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//         //     {
//         //         SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
//         //         cmd.CommandType = CommandType.StoredProcedure;

//         //         cmd.Parameters.AddWithValue("@EnqID", eqb.EnqID);
//         //         cmd.Parameters.AddWithValue("@EnqNo", eqb.EnqNo);
//         //         cmd.Parameters.AddWithValue("@EnquiryType", eqb.EnqType);
//         //         cmd.Parameters.AddWithValue("@StudentName", eqb.StudentName);
//         //         cmd.Parameters.AddWithValue("@Stu_DOB", eqb.DOB);
//         //         cmd.Parameters.AddWithValue("@FatherName", eqb.FName);
//         //         cmd.Parameters.AddWithValue("@F_ContactNo", eqb.FNumber);
//         //         cmd.Parameters.AddWithValue("@F_Email", eqb.FEmail);
//         //         cmd.Parameters.AddWithValue("@M_Email", eqb.MEmail);
//         //         cmd.Parameters.AddWithValue("@Cor_Address", eqb.Address);
//         //         cmd.Parameters.AddWithValue("@cStatus", eqb.cStatus);

//         //         cmd.Parameters.AddWithValue("@FollowDate", Convert.ToDateTime(eqb.FollowUpDate == null ? "01/01/1990" : eqb.FollowUpDate, ci).Date);
//         //         cmd.Parameters.AddWithValue("@CommunicationType", eqb.CommunicationType);
//         //         cmd.Parameters.AddWithValue("@CommunicatedBy", userid);
//         //         cmd.Parameters.AddWithValue("@Comments", eqb.Comments);
//         //         cmd.Parameters.AddWithValue("@ScheduleNC", eqb.ScheduleNC);
//         //         cmd.Parameters.AddWithValue("@Purpose", eqb.Purpose);
//         //         cmd.Parameters.AddWithValue("@AssignTo", eqb.AssignTo);
//         //         cmd.Parameters.AddWithValue("@SNCDate", Convert.ToDateTime(eqb.Date == null ? "01/01/1990" : eqb.Date, ci).Date);
//         //         cmd.Parameters.AddWithValue("@SNCTime", eqb.Time);

//         //         cmd.Parameters.AddWithValue("@EnteredBy", userid);
//         //         cmd.Parameters.AddWithValue("@optMode", "InsertEnqFollowUp");

//         //         cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
//         //         cmd.Parameters.Add("@result", SqlDbType.Int);


//         //         cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
//         //         cmd.Parameters["@result"].Direction = ParameterDirection.Output;
//         //         con.Open();
//         //         cmd.ExecuteNonQuery();
//         //         msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();

//         //         ResultCaller = Convert.ToInt32(cmd.Parameters["@result"].Value);
//         //     }
//         // }



//         public void EnquiryForm(Enquiry eqb, string userid, out int ResultCaller, out string msgOutCaller, string mode)
// {
//     ResultCaller = -1;
//     msgOutCaller = "";

//     try
//     {
//         using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//         {
//             SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
//             cmd.CommandType = CommandType.StoredProcedure;

//             cmd.Parameters.AddWithValue("@Id", eqb.ID);
//             cmd.Parameters.AddWithValue("@SchoolID", eqb.SchoolID);
//             cmd.Parameters.AddWithValue("@Stu_FName", eqb.Stu_FName);
//             cmd.Parameters.AddWithValue("@Stu_MName", eqb.Stu_MName);
//             cmd.Parameters.AddWithValue("@stu_LName", eqb.stu_LName);
//             cmd.Parameters.AddWithValue("@Gender", eqb.Gender);

//             // DOB — agar khaali/null hai to DBNull.Value bhejo, warna SqlDbType.Date conversion fail ho sakta hai
//             if (string.IsNullOrWhiteSpace(eqb.Stu_DOB))
//                 cmd.Parameters.AddWithValue("@Stu_DOB", DBNull.Value);
//             else
//                 cmd.Parameters.AddWithValue("@Stu_DOB", eqb.Stu_DOB);

//             cmd.Parameters.AddWithValue("@Stu_MobileNo", eqb.Stu_MobileNo);
//             cmd.Parameters.AddWithValue("@Stu_Email", eqb.StudendEmail);
//             cmd.Parameters.AddWithValue("@Stream", eqb.Stream);
//             cmd.Parameters.AddWithValue("@Class", eqb.Enqclass);
//             cmd.Parameters.AddWithValue("@Stu_AdharNo", eqb.Stu_AdharNo);
//             cmd.Parameters.AddWithValue("@FatherTitle", eqb.FatherTitle);
//             cmd.Parameters.AddWithValue("@FatherName", eqb.FatherName);
//             cmd.Parameters.AddWithValue("@F_Qualification", eqb.FQualification);
//             cmd.Parameters.AddWithValue("@F_Occupation", eqb.FOccupation);
//             cmd.Parameters.AddWithValue("@F_ContactNo", eqb.F_ContactNo);
//             cmd.Parameters.AddWithValue("@F_Email", eqb.F_Email);
//             cmd.Parameters.AddWithValue("@MotherTitle", eqb.MotherTitle);
//             cmd.Parameters.AddWithValue("@MotherName", eqb.MotherName);
//             cmd.Parameters.AddWithValue("@M_Qualification", eqb.MQualification);
//             cmd.Parameters.AddWithValue("@M_Occupation", eqb.MOccupation);
//             cmd.Parameters.AddWithValue("@M_Email", eqb.M_Email);

//             cmd.Parameters.AddWithValue("@M_ContactNo", eqb.M_ContactNo);
//             cmd.Parameters.AddWithValue("@Cor_Address", eqb.CAddress);
//             cmd.Parameters.AddWithValue("@Cor_Post", eqb.CPost);
//             cmd.Parameters.AddWithValue("@Cor_Pincode", eqb.CPincode);
//             cmd.Parameters.AddWithValue("@Cor_City", eqb.CCity);
//             cmd.Parameters.AddWithValue("@Cor_State", eqb.CState);
//             cmd.Parameters.AddWithValue("@Cor_Country", eqb.CCountry);
//             cmd.Parameters.AddWithValue("@Cor_Thana", eqb.CThana);
//             cmd.Parameters.AddWithValue("@Cor_Tahsil", eqb.CTahsil);

//             cmd.Parameters.AddWithValue("@Source", eqb.Source);
//             cmd.Parameters.AddWithValue("@SubSource", eqb.SubSource);
//             cmd.Parameters.AddWithValue("@Transport", eqb.Transport);
//             cmd.Parameters.AddWithValue("@Session", eqb.SessionId);

//             cmd.Parameters.AddWithValue("@EnteredBy", userid);
//             cmd.Parameters.AddWithValue("@optMode", mode);

//             cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
//             cmd.Parameters.Add("@result", SqlDbType.Int);

//             cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
//             cmd.Parameters["@result"].Direction = ParameterDirection.Output;

//             con.Open();
//             cmd.ExecuteNonQuery();

//             msgOutCaller = cmd.Parameters["@msgOut"].Value?.ToString() ?? "";
//             ResultCaller = cmd.Parameters["@result"].Value != DBNull.Value
//                 ? Convert.ToInt32(cmd.Parameters["@result"].Value)
//                 : -1;
//         }
//     }
//     catch (Exception ex)
//     {
//         // Ab exception yahan bhi capture hoti hai, controller tak propagate nahi hogi silently
//         ResultCaller = -1;
//         msgOutCaller = "DAL Exception: " + ex.Message;
//     }
// }


//         public DataSet loadAdmissionMasterData(int id)
//         {
//             DataSet dt = new DataSet();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {


//                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@ID", id);
//                     cmd.Parameters.AddWithValue("@optMode", "getadmissionData");
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {

//             }
//             return dt;
//         }
//         public DataTable loadEnquiryMasterData(int id)
//         {
//             DataTable dt = new DataTable();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {


//                     SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@ID", id);
//                     cmd.Parameters.AddWithValue("@optMode", "LoadEnqData");
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {

//             }
//             return dt;
//         }

//         public DataTable loadEnqClass(int id)
//         {
//             DataTable dt = new DataTable();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {


//                     SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@StreamID", id);
//                     cmd.Parameters.AddWithValue("@mode", "getenqclass");
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {

//             }
//             return dt;
//         }


//         public DataTable getENQStatusData(int id)
//         {
//             DataTable dt = new DataTable();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {


//                     SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@ID", id);
//                     cmd.Parameters.AddWithValue("@optMode", "getEnqStatusData");
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {

//             }
//             return dt;
//         }
        
//         public DataTable getAdmData(int id)
//         {
//             DataTable dt = new DataTable();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {


//                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@ID", id);
//                     cmd.Parameters.AddWithValue("@optMode", "getAdm");
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {

//             }
//             return dt;
//         }



//         public DataTable loadEnqStatus()
//         {
//             DataTable dt = new DataTable();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {


//                     SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@optMode", "LoadStatus");
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {

//             }
//             return dt;
//         }
//         public DataTable loadStatusEnqF()
//         {
//             DataTable dt = new DataTable();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {


//                     SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@optMode", "LoadAllStatus");
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {

//             }
//             return dt;
//         }

//         public DataTable loadEnqUsers(int SchoolID)
//         {
//             DataTable dt = new DataTable();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {


//                     SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@schoolid", SchoolID);
//                     cmd.Parameters.AddWithValue("@mode", "getSchoolUsers");
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {

//             }
//             return dt;
//         }
//         public DataTable loadAdmStatus()
//         {
//             DataTable dt = new DataTable();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {


//                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@optMode", "LoadStatus");
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {

//             }
//             return dt;
//         }
//         //public DataTable loadWingF(int schoolid)
//         //{
//         //    DataTable dt = new DataTable();
//         //    try
//         //    {
//         //        using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//         //        {


//         //            SqlCommand cmd = new SqlCommand("wingCrud", con);
//         //            cmd.CommandType = CommandType.StoredProcedure;
//         //            cmd.Parameters.AddWithValue("@Mode", "getWingData");
//         //            cmd.Parameters.AddWithValue("@schoolid", schoolid);
//         //            con.Open();
//         //            SqlDataAdapter da = new SqlDataAdapter(cmd);
//         //            da.Fill(dt);
//         //            con.Close();
//         //        }
//         //    }
//         //    catch (Exception ex)
//         //    {

//         //    }
//         //    return dt;
//         //}
//         public DataTable loadStream()
//         {
//             DataTable dt = new DataTable();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {


//                     SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@mode", "getStream");
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {

//             }
//             return dt;
//         }
//         public DataTable loadAdmissionCategory()
//         {
//             DataTable dt = new DataTable();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {


//                     SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@mode", "getAdmissionCategory");
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {

//             }
//             return dt;
//         }

//         public List<ColumnGridMaster> GetEnquiryGrid(string userid,string Mode)
//         {
//             List<ColumnGridMaster> mlst = new List<ColumnGridMaster>();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {
//                     SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@userid", userid);
//                     cmd.Parameters.AddWithValue("@optMode", Mode);
//                     con.Open();
//                     SqlDataReader row = cmd.ExecuteReader();
//                     if (row.HasRows)
//                     {
//                         while (row.Read())
//                         {
//                             ColumnGridMaster detail = new ColumnGridMaster();
//                             detail.ColumnID = Convert.ToInt32(row["ColumnID"]);
//                             detail.ColumnName = Convert.ToString(row["DisplayName"]);
//                             mlst.Add(detail);
//                         }
//                     }
//                     con.Close();
//                 }
//                 return mlst;
//             }
//             catch (Exception ex)
//             {
//                 return mlst;
//             }

//         }

//         public DataSet loadEnquiryData(string userid,int SchoolID,string selectedColumns)
//         {
//             DataSet dt = new DataSet();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {
//                     SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@userid", userid);
//                     cmd.Parameters.AddWithValue("@selectedColumns", selectedColumns);

//                     cmd.Parameters.AddWithValue("@SchoolID", SchoolID);
//                     cmd.Parameters.AddWithValue("@optMode", "loadgridEnquiry");
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {

//             }
//             return dt;
//         }
//         public DataTable loadFollowUpFEnquiry(int SchoolID)
//         {
//             DataTable dt = new DataTable();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {
//                     SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@SchoolID", SchoolID);
//                     cmd.Parameters.AddWithValue("@optMode", "EnqFollowUP");
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {

//             }
//             return dt;
//         }
//         public DataTable loadEnqFollowUpGrid(int id)
//         {
//             DataTable dt = new DataTable();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {
//                     SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@ID", id);
//                     cmd.Parameters.AddWithValue("@optMode", "gridEnqFollowUp");
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {

//             }
//             return dt;
//         }
//         public DataTable loadPaymentMode()
//         {
//             DataTable dt = new DataTable();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {


//                     SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@mode", "getPaymentMode");
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {

//             }
//             return dt;
//         }
//         public DataTable loadOccupation()
//         {
//             DataTable dt = new DataTable();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {


//                     SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@mode", "getOccupation");
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {

//             }
//             return dt;
//         }
//         public DataTable loadQualification()
//         {
//             DataTable dt = new DataTable();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {


//                     SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@mode", "getQualification");
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {

//             }
//             return dt;
//         }

//         public int saveStatus(int Enq_status, int ID, string Enq_Remarks)
//         {
//             int Result;
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {
//                     SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;

//                     cmd.Parameters.AddWithValue("@Id", ID);
//                     cmd.Parameters.AddWithValue("@Status", Enq_status);
//                     cmd.Parameters.AddWithValue("@Remarks", Enq_Remarks);
//                     cmd.Parameters.AddWithValue("@optMode", "SaveStatus");
//                     SqlParameter outputParam = cmd.Parameters.Add("@Result", SqlDbType.Int);
//                     outputParam.Direction = ParameterDirection.Output;
//                     con.Open();
//                     cmd.ExecuteNonQuery();
//                     con.Close();
//                     Result = Convert.ToInt32(outputParam.Value);

//                 }
//             }
//             catch (Exception ex)
//             {
//                 Result = 0;
//             }
//             return Result;
//         }

    

//         public int saveAction(int id,string mode)
//         {
//             int Result;
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {
//                     SqlCommand cmd = new SqlCommand("Registration_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;

//                     cmd.Parameters.AddWithValue("@Id", id);
//                     cmd.Parameters.AddWithValue("@optMode", mode);
//                     SqlParameter outputParam = cmd.Parameters.Add("@result", SqlDbType.Int);
//                     outputParam.Direction = ParameterDirection.Output;
//                     con.Open();
//                     cmd.ExecuteNonQuery();
//                     con.Close();
//                     Result = Convert.ToInt32(outputParam.Value);

//                 }
//             }
//             catch (Exception ex)
//             {
//                 Result = 0;
//             }
//             return Result;
//         }


//         public EnquiryDownload Enquirydownload(int id)
//         {
//             EnquiryDownload detail = new EnquiryDownload();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {


//                     SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@optMode", "getEnquirydownloadData");
//                     cmd.Parameters.AddWithValue("@ID", id);
//                     con.Open();
//                     SqlDataReader row = cmd.ExecuteReader();
//                     if (row.HasRows)
//                     {
//                         while (row.Read())
//                         {
//                             detail.SchoolLogo = Convert.ToString(row["schoolLogo"]);
//                             detail.ID = Convert.ToInt32(row["ID"]);
//                             detail.EnqNo = Convert.ToString(row["EnqNo"]);
//                             detail.SchoolName = Convert.ToString(row["SchoolName"]);
//                             detail.SchoolAddress1 = Convert.ToString(row["SchoolAddress1"]);
//                             detail.SchoolAddress2 = Convert.ToString(row["SchoolAddress2"]);
//                             detail.scity = Convert.ToString(row["SCityName"]);
//                             detail.sstate = Convert.ToString(row["SStateName"]);
//                             detail.scountry = Convert.ToString(row["SCountry"]);
//                             detail.ContactNo = Convert.ToString(row["SContactNo"]);
//                             detail.StudentEmail = Convert.ToString(row["SEmail"]);

//                             detail.Stu_FName = Convert.ToString(row["FirstName"]);
//                             detail.Stu_MName = Convert.ToString(row["MiddleName"]);
//                             detail.stu_LName = Convert.ToString(row["LastName"]);
//                             detail.Gender = Convert.ToString(row["Gender"]);
//                             detail.Stu_DOB = Convert.ToString(row["DOB"]);
//                             detail.Stu_AdharNo = Convert.ToString(row["Stu_AdharNo"]);
//                             detail.Session = Convert.ToString(row["Session"]);
//                             detail.Stream = Convert.ToString(row["Stream"]);
//                             detail.Class = Convert.ToString(row["Class"]);
//                             detail.Stu_MobileNo = Convert.ToString(row["Stu_Mobile"]);
//                             detail.Email = Convert.ToString(row["Stu_Email"]);

                        
//                             detail.FatherTitle = Convert.ToString(row["FatherTitle"]);
//                             detail.FatherName = Convert.ToString(row["FatherName"]);
//                             detail.FQualification = Convert.ToString(row["FQualification"]);
//                             detail.FOccupation = Convert.ToString(row["FOccupation"]);
//                             detail.F_ContactNo = Convert.ToString(row["F_ContactNo"]);
//                             detail.F_Email = Convert.ToString(row["F_Email"]);

//                             detail.MotherTitle = Convert.ToString(row["MotherTitle"]);
//                             detail.MotherName = Convert.ToString(row["MotherName"]);
//                             detail.MQualification = Convert.ToString(row["MQualification"]);
//                             detail.MOccupation = Convert.ToString(row["MOccupation"]);
//                             detail.M_ContactNo = Convert.ToString(row["M_ContactNo"]);
//                             detail.M_Email = Convert.ToString(row["M_Email"]);

//                             detail.CAddress = Convert.ToString(row["Cor_Address"]);
//                             detail.CCountry = Convert.ToString(row["Cor_Country"]);
//                             detail.CState = Convert.ToString(row["Cor_State"]);
//                             detail.CCity = Convert.ToString(row["Cor_City"]);
//                             detail.CPost = Convert.ToString(row["Cor_Post"]);
//                             detail.CThana = Convert.ToString(row["Cor_Thana"]);
//                             detail.CTahsil = Convert.ToString(row["Cor_Tahsil"]);
//                             detail.CPincode = Convert.ToString(row["Cor_Pincode"]);

//                             detail.Source = Convert.ToString(row["Source"]);
//                             detail.SubSource = Convert.ToString(row["SubSource"]);
//                             detail.Transport = Convert.ToBoolean(row["TransportFacility"]);
                    

//                         }
//                     }
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {
//                 return detail;
//             }
//             return detail;
//         }

//         public EnquiryDownload DownloadenqPDFform(int id)
//         {
//             EnquiryDownload detail = new EnquiryDownload();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {


//                     SqlCommand cmd = new SqlCommand("DownloadPdfForm", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@optMode", "headerPdfForm");
//                     cmd.Parameters.AddWithValue("@ID", id);
//                     con.Open();
//                     SqlDataReader row = cmd.ExecuteReader();
//                     if (row.HasRows)
//                     {
//                         while (row.Read())
//                         {
//                             detail.SchoolLogo = Convert.ToString(row["schoolLogo"]);
//                             detail.SchoolName = Convert.ToString(row["SchoolName"]);
//                             detail.SchoolAddress1 = Convert.ToString(row["SchoolAddress1"]);
//                             detail.SchoolAddress2 = Convert.ToString(row["SchoolAddress2"]);
//                             detail.scity = Convert.ToString(row["SCityName"]);
//                             detail.sstate = Convert.ToString(row["SStateName"]);
//                             detail.scountry = Convert.ToString(row["SCountry"]);
//                             detail.ContactNo = Convert.ToString(row["SContactNo"]);
//                             detail.Email = Convert.ToString(row["SEmail"]);

//                         }
//                     }
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {
//                 return detail;
//             }
//             return detail;
//         }

//         public DownloadAdmissionForm DownloadAdmPDFform(int id)
//         {
//             DownloadAdmissionForm detail = new DownloadAdmissionForm();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {


//                     SqlCommand cmd = new SqlCommand("DownloadPdfForm", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@optMode", "headerPdfForm");
//                     cmd.Parameters.AddWithValue("@ID", id);
//                     con.Open();
//                     SqlDataReader row = cmd.ExecuteReader();
//                     if (row.HasRows)
//                     {
//                         while (row.Read())
//                         {
//                             detail.SchoolLogo = Convert.ToString(row["schoolLogo"]);
//                             detail.SchoolName = Convert.ToString(row["SchoolName"]);
//                             detail.SchoolAddress1 = Convert.ToString(row["SchoolAddress1"]);
//                             detail.SchoolAddress2 = Convert.ToString(row["SchoolAddress2"]);
//                             detail.scity = Convert.ToString(row["SCityName"]);
//                             detail.sstate = Convert.ToString(row["SStateName"]);
//                             detail.scountry = Convert.ToString(row["SCountry"]);
//                             detail.ContactNo = Convert.ToString(row["SContactNo"]);
//                             detail.Email = Convert.ToString(row["SEmail"]);

//                         }
//                     }
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {
//                 return detail;
//             }
//             return detail;
//         }


//         public EnqFollowUp EnqFollowUp(int id)
//         {
//             EnqFollowUp detail = new EnqFollowUp();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {


//                     SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@optMode", "getFollowupenq");
//                     cmd.Parameters.AddWithValue("@ID", id);
//                     con.Open();
//                     SqlDataReader row = cmd.ExecuteReader();
//                     if (row.HasRows)
//                     {
//                         while (row.Read())
//                         {
//                             detail.EnqID = Convert.ToInt32(row["ID"]);
//                             detail.EnqNo = Convert.ToString(row["EnqNo"]);
//                             detail.EnqType = Convert.ToString(row["Type"]);
//                             detail.StudentName = Convert.ToString(row["StudentName"]);
//                             detail.DOB = Convert.ToString(row["DOB"]);
//                             detail.FName = Convert.ToString(row["FatherName"]);
//                             detail.FNumber = Convert.ToString(row["F_ContactNo"]);
//                             detail.FEmail = Convert.ToString(row["F_Email"]);
//                             detail.MEmail = Convert.ToString(row["M_Email"]);
//                             detail.Address = Convert.ToString(row["Cor_Address"]);
//                             detail.cStatus = Convert.ToString(row["Status"]);

//                         }
//                     }
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {
//                 return detail;
//             }
//             return detail;
//         }

//         // public DataTable getDataFollowUpFEnquiry(int id,int SchoolId)
//         //{
//         //    DataTable dt = new DataTable();
//         //    try
//         //    {
//         //        using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//         //        {


//         //            SqlCommand cmd = new SqlCommand("Registration_Crud", con);
//         //            cmd.CommandType = CommandType.StoredProcedure;
//         //            cmd.Parameters.AddWithValue("@id", id);
//         //            cmd.Parameters.AddWithValue("@SchoolId", SchoolId);
//         //            cmd.Parameters.AddWithValue("@optMode", "RegFilter");
//         //            con.Open();
//         //            SqlDataAdapter da = new SqlDataAdapter(cmd);
//         //            da.Fill(dt);
//         //            con.Close();
//         //        }
//         //    }
//         //    catch (Exception ex)
//         //    {
//         //    }
//         //    return dt;
//         //}

 

//         public DownloadAdmissionForm AdmissionDownload(int id)
//         {
//             DownloadAdmissionForm detail = new DownloadAdmissionForm();
//             List<DownloadLastSchoolDetails> DownloadlastSchoolDetails = new List<DownloadLastSchoolDetails>();
//             List<DownloadSiblingDetails> DownloadsiblingDetails = new List<DownloadSiblingDetails>();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {

//                     DataSet admDownload = new DataSet();
//                     DataTable AdmissionTable = new DataTable();
//                     DataTable lastSchoolTable = new DataTable();
//                     DataTable siblingTable = new DataTable();

//                     SqlCommand cmd = new SqlCommand("Admission_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@optMode", "getAdmissiondownloadData");
//                     cmd.Parameters.AddWithValue("@ID", id);
//                     con.Open();

//                     //SqlDataReader row = cmd.ExecuteReader();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(admDownload);
//                     //con.Close();
//                     AdmissionTable = admDownload.Tables[0];
//                     lastSchoolTable = admDownload.Tables[1];
//                     siblingTable = admDownload.Tables[2];


//                     if (admDownload.Tables.Count > 0)
//                     {
//                         foreach (DataRow row in AdmissionTable.Rows)
//                         {
//                             detail.SchoolLogo = Convert.ToString(row["schoolLogo"]);
//                             detail.Id = Convert.ToInt32(row["ID"]);
//                             detail.AdmissionNo = Convert.ToString(row["AdmissionNo"]);
//                             detail.SchoolName = Convert.ToString(row["SchoolName"]);
//                             detail.SchoolAddress1 = Convert.ToString(row["SchoolAddress1"]);
//                             detail.SchoolAddress2 = Convert.ToString(row["SchoolAddress2"]);
//                             detail.scity = Convert.ToString(row["SCityName"]);
//                             detail.sstate = Convert.ToString(row["SStateName"]);
//                             detail.scountry = Convert.ToString(row["SCountry"]);
//                             detail.ContactNo = Convert.ToString(row["SContactNo"]);
//                             detail.Email = Convert.ToString(row["SEmail"]);

//                             detail.FirstName = Convert.ToString(row["FirstName"]);
//                             detail.MiddleName = Convert.ToString(row["MiddleName"]);
//                             detail.LastName = Convert.ToString(row["LastName"]);
//                             detail.SDOB = Convert.ToString(row["DOB"]);
//                             detail.Gender = Convert.ToString(row["Gender"]);
//                             detail.StudendMobile = Convert.ToString(row["Stu_Mobile"]);
//                             detail.StudendEmail = Convert.ToString(row["Stu_Email"]);
//                             detail.SReligion = Convert.ToString(row["Religion"]);
//                             detail.SAadharNumber = Convert.ToString(row["AadharNo"]);
//                             detail.SPanNumber = Convert.ToString(row["PanNo"]);
//                             detail.SCategory = Convert.ToString(row["CategoryName"]);
//                             detail.SSubCategory = Convert.ToString(row["SubCategoryname"]);
//                             detail.AdmissionDate = Convert.ToString(row["AddmissionDate"]);
//                             detail.AdmSession = Convert.ToString(row["SessionName"]);
//                             detail.AStream = Convert.ToString(row["StreamName"]);
//                             detail.AClass = Convert.ToString(row["ClassName"]);
//                             detail.AdmissionCategory = Convert.ToString(row["AdmCategoryName"]);
//                             detail.ASection = Convert.ToString(row["SectionName"]);
//                             detail.ARollNo = Convert.ToString(row["RollNo"]);
//                             detail.AHouse = Convert.ToString(row["House"]);
//                             detail.ASelectedSubject = Convert.ToString(row["SelectedSubject"]);
//                             detail.Transport = Convert.ToBoolean(row["TransportFacility"]);
//                             detail.FatherTitle = Convert.ToString(row["FatherTitle"]);
//                             detail.FatherName = Convert.ToString(row["FatherName"]);
//                             detail.FQualification = Convert.ToString(row["F_Qualification"]);
//                             detail.FOccupation = Convert.ToString(row["F_Occupation"]);
//                             detail.F_ContactNo = Convert.ToString(row["F_ContactNo"]);
//                             detail.F_Email = Convert.ToString(row["F_Email"]);
//                             detail.MotherTitle = Convert.ToString(row["MotherTitle"]);
//                             detail.MotherName = Convert.ToString(row["MotherName"]);
//                             detail.MQualification = Convert.ToString(row["M_Qualification"]);
//                             detail.MOccupation = Convert.ToString(row["M_Occupation"]);
//                             detail.M_ContactNo = Convert.ToString(row["M_ContactNo"]);
//                             detail.M_Email = Convert.ToString(row["M_Email"]);
//                             detail.GTitle = Convert.ToString(row["GURTitle"]);
//                             detail.GName = Convert.ToString(row["GName"]);
//                             detail.GQualification = Convert.ToString(row["G_Qualification"]);
//                             detail.GOccupation = Convert.ToString(row["G_Occupation"]);
//                             detail.GuardianMobile = Convert.ToString(row["Gur_Mobile"]);
//                             detail.GuardianEmail = Convert.ToString(row["Gur_Email"]);
//                             detail.PAddress = Convert.ToString(row["Per_Address"]);
//                             detail.PPost = Convert.ToString(row["Per_Post"]);
//                             detail.PPincode = Convert.ToString(row["Per_Pincode"]);
//                             detail.PCity = Convert.ToString(row["Per_City"]);
//                             detail.PState = Convert.ToString(row["Per_State"]);
//                             detail.PCountry = Convert.ToString(row["Per_Country"]);
//                             detail.PThana = Convert.ToString(row["Per_Thana"]);
//                             detail.PTahsil = Convert.ToString(row["Per_Tahsil"]);
//                             detail.CAddress = Convert.ToString(row["Cor_Address"]);
//                             detail.CPost = Convert.ToString(row["Cor_Post"]);
//                             detail.CPincode = Convert.ToString(row["Cor_Pincode"]);
//                             detail.CCity = Convert.ToString(row["Cor_City"]);
//                             detail.CState = Convert.ToString(row["Cor_State"]);
//                             detail.CCountry = Convert.ToString(row["Cor_Country"]);
//                             detail.CThana = Convert.ToString(row["Cor_Thana"]);
//                             detail.CTahsil = Convert.ToString(row["Cor_Tahsil"]);
//                             //detail.BankACNumber = Convert.ToString(row["AccountNo"]);
//                             //detail.BankACName = Convert.ToString(row["AccountName"]);
//                             //detail.IFSCCode = Convert.ToString(row["IFSC_Code"]);
//                             //detail.LSchoolName = Convert.ToString(row["SchoolName"]);
//                             //detail.LAddress = Convert.ToString(row["SchoolAddress"]);
//                             //detail.LastClass = Convert.ToString(row["LastClass"]);
//                             //detail.Year = Convert.ToString(row["Year"]);
//                             //detail.MaxMark = Convert.ToString(row["MaxMark"]);
//                             //detail.PassMark = Convert.ToString(row["PassMark"]);
//                             //detail.Percentage = Convert.ToString(row["Percentage"]);
//                             //detail.Board = Convert.ToString(row["Board"]);
//                             //detail.SiblingName = Convert.ToString(row["SiblingName"]);
//                             //detail.SClass = Convert.ToString(row["SiblingClass"]);
//                             //detail.SRelation = Convert.ToString(row["RelationName"]);
//                             detail.RTEStudent = Convert.ToBoolean(row["RTE_Student"]);
//                             detail.RTEStudentBase = Convert.ToString(row["RTE_Student_Base"]);
//                             detail.CertificateNo = Convert.ToString(row["RTE_CertificateNO"]);
//                         }
//                         //con.Close();
//                         foreach (DataRow rowL in lastSchoolTable.Rows)
//                         {
//                             DownloadLastSchoolDetails lastSchoolDetails = new DownloadLastSchoolDetails();
//                             lastSchoolDetails.LSchoolName = Convert.ToString(rowL["LSchoolName"]);
//                             lastSchoolDetails.LAddress = Convert.ToString(rowL["LAddress"]);
//                             lastSchoolDetails.LastClass = Convert.ToString(rowL["LastClassName"]);
//                             lastSchoolDetails.Year = Convert.ToString(rowL["Year"]);
//                             lastSchoolDetails.MaxMark = Convert.ToString(rowL["MaxMark"]);
//                             lastSchoolDetails.PassMark = Convert.ToString(rowL["PassMark"]);
//                             lastSchoolDetails.Percentage = Convert.ToString(rowL["Percentage"]);
//                             lastSchoolDetails.Board = Convert.ToString(rowL["BoardName"]);

//                             DownloadlastSchoolDetails.Add(lastSchoolDetails);
//                         }
//                         detail.DownloadLastSchoolDetails = DownloadlastSchoolDetails;

//                         foreach (DataRow rowS in siblingTable.Rows)
//                         {
//                             DownloadSiblingDetails siblingDetails = new DownloadSiblingDetails();
//                             siblingDetails.SiblingName = Convert.ToString(rowS["SiblingName"]);
//                             siblingDetails.SClass = Convert.ToString(rowS["SClassName"]);
//                             siblingDetails.SRelation = Convert.ToString(rowS["SRelationName"]);
//                             DownloadsiblingDetails.Add(siblingDetails);
//                         }
//                         detail.DownloadSiblingDetails = DownloadsiblingDetails;
//                     }
//                 }
//             }
//             catch (Exception ex)
//             {
//                 return detail;
//             }
//             return detail;
//         }



//         public DataSet EnquiryFilter(int FSession, int FStream, int Fclass, int Fstatus, string Source, string SubSource, string startDate, string endDate, string FEnqType, int SchoolID,string userid, string selectedColumns)
//         {
//             DataSet dt = new DataSet();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {


//                     SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@Session", FSession);
//                     cmd.Parameters.AddWithValue("@Stream", FStream);
//                     cmd.Parameters.AddWithValue("@class", Fclass);
//                     cmd.Parameters.AddWithValue("@Status", Fstatus);
//                     cmd.Parameters.AddWithValue("@Source", Source);
//                     cmd.Parameters.AddWithValue("@schoolId", SchoolID);
//                     cmd.Parameters.AddWithValue("@SubSource", SubSource);
//                     cmd.Parameters.AddWithValue("@userid", userid);
//                     cmd.Parameters.AddWithValue("@selectedColumns", selectedColumns);

//                     if (startDate == null && endDate == null)
//                     {
//                         cmd.Parameters.AddWithValue("@StartDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
//                         cmd.Parameters.AddWithValue("@EndDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
//                     }
//                     else if (startDate != null && endDate == null)
//                     {
//                         cmd.Parameters.AddWithValue("@EndDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
//                         cmd.Parameters.AddWithValue("@StartDate", Convert.ToDateTime(startDate, ci).Date);

//                     }
//                     else if (startDate == null && endDate != null)
//                     {
//                         cmd.Parameters.AddWithValue("@StartDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
//                         cmd.Parameters.AddWithValue("@EndDate", Convert.ToDateTime(endDate, ci).Date);

//                     }
//                     else
//                     {
//                         cmd.Parameters.AddWithValue("@StartDate", Convert.ToDateTime(startDate, ci).Date);
//                         cmd.Parameters.AddWithValue("@EndDate", Convert.ToDateTime(endDate, ci).Date);
//                     }
//                     cmd.Parameters.AddWithValue("@Type", FEnqType);
//                     cmd.Parameters.AddWithValue("@optMode", "EnquiryFilter");
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {

//             }
//             return dt;
//         }



//         public DataTable FilterFollowupEnq(int Fclass, int FStream, string startDate, string endDate, int SchoolID)
//         {
//             DataTable dt = new DataTable();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {


//                     SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@Stream", FStream);
//                     if (startDate == null && endDate == null)
//                     {
//                         cmd.Parameters.AddWithValue("@StartDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
//                         cmd.Parameters.AddWithValue("@EndDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
//                     }
//                     else if(startDate != null && endDate == null)
//                     {
//                         cmd.Parameters.AddWithValue("@EndDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
//                         cmd.Parameters.AddWithValue("@StartDate", Convert.ToDateTime(startDate, ci).Date);

//                     }
//                     else if (startDate == null && endDate != null)
//                     {
//                         cmd.Parameters.AddWithValue("@StartDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
//                         cmd.Parameters.AddWithValue("@EndDate", Convert.ToDateTime(endDate, ci).Date);

//                     }
//                     else
//                     {
//                         cmd.Parameters.AddWithValue("@StartDate", Convert.ToDateTime(startDate, ci).Date);
//                         cmd.Parameters.AddWithValue("@EndDate", Convert.ToDateTime(endDate, ci).Date);
//                     }
//                     cmd.Parameters.AddWithValue("@class", Fclass);
//                     cmd.Parameters.AddWithValue("@SchoolID", SchoolID);
//                     // cmd.Parameters.AddWithValue("@StartDate", Convert.ToDateTime(startDate == null ? "01/01/1990" : startDate, ci).Date);
//                     //cmd.Parameters.AddWithValue("@EndDate", Convert.ToDateTime(endDate == null ? "01/01/1990" : endDate, ci).Date);
//                     cmd.Parameters.AddWithValue("@optMode", "EnquiryFollowUpFilter");
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {

//             }
//             return dt;
//         }

//         public void UploadExcel(DataTable dt, string userid, int SchoolID, out int ResultCaller, out string msgOutCaller)
//         {
//              ResultCaller = 1;

//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 try
//                 {
//                     SqlCommand cmd = new SqlCommand("SP_UploadStudentExcel", con);
//                     cmd.CommandType = CommandType.StoredProcedure;

//                     cmd.Parameters.AddWithValue("@SchoolID", SchoolID);
//                     cmd.Parameters.AddWithValue("@StudentData", dt);
//                     cmd.Parameters.AddWithValue("@EnteredBy", userid);
//                     //cmd.Parameters.AddWithValue("@optMode", "UploadEnquiryExcel");

//                     cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);


//                     cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
//                     con.Open();
//                     cmd.ExecuteNonQuery();
//                     msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();

//                 }
//                 catch (Exception e)
//                 {
//                     msgOutCaller = "";
//                     ResultCaller = -1;
//                 }
//             }




//         }


//         DataTable ReadExcelToDataTable(IFormFile file)
//         {
//             var dt = new DataTable();

//             using (var stream = file.OpenReadStream())
//             using (var package = new ExcelPackage(stream))
//             {
//                 var ws = package.Workbook.Worksheets[0];

//                 // Build DataTable columns from first row (header)
//                 for (int col = 1; col <= ws.Dimension.End.Column; col++)
//                 {
//                     string header = ws.Cells[1, col].Text.Trim();
//                     header = header.Replace(" ", "_").ToUpper();  // normalize to match SQL type
//                     dt.Columns.Add(header);
//                 }

//                 // Data rows
//                 for (int row = 2; row <= ws.Dimension.End.Row; row++)
//                 {
//                     var dr = dt.NewRow();

//                     for (int col = 1; col <= ws.Dimension.End.Column; col++)
//                     {
//                         dr[col - 1] = ws.Cells[row, col].Text.Trim();
//                     }
//                     dt.Rows.Add(dr);
//                 }
//             }

//             return dt;
//         }


//     }
// }








using ERPSolutions.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Web.WebPages;

namespace ERPSolutions.DAL
{
    public class EnquiryDAL
    {
        CultureInfo ci = new CultureInfo("en-GB");
        public IConfigurationRoot GetConnection()
        {
            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appSettings.json").Build();
            return builder;
        }

        public void EnquiryForm(Enquiry eqb, string userid, out int ResultCaller, out string msgOutCaller, string mode)
        {
            ResultCaller = -1;
            msgOutCaller = "";

            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Id", eqb.ID);
                    cmd.Parameters.AddWithValue("@SchoolID", eqb.SchoolID);
                    cmd.Parameters.AddWithValue("@Stu_FName", eqb.Stu_FName);
                    cmd.Parameters.AddWithValue("@Stu_MName", eqb.Stu_MName);
                    cmd.Parameters.AddWithValue("@stu_LName", eqb.stu_LName);
                    cmd.Parameters.AddWithValue("@Gender", eqb.Gender);

                    if (string.IsNullOrWhiteSpace(eqb.Stu_DOB))
                        cmd.Parameters.AddWithValue("@Stu_DOB", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@Stu_DOB", Convert.ToDateTime(eqb.Stu_DOB, ci).Date);

                    cmd.Parameters.AddWithValue("@Stu_MobileNo", eqb.Stu_MobileNo);
                    cmd.Parameters.AddWithValue("@Stu_AltMobile", (object)eqb.Stu_AltMobile ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Stu_Email", eqb.StudendEmail);
                    cmd.Parameters.AddWithValue("@Stream", eqb.Stream);
                    cmd.Parameters.AddWithValue("@Class", eqb.Enqclass);
                    cmd.Parameters.AddWithValue("@Stu_AdharNo", eqb.Stu_AdharNo);

                    // Previous School — stored per student (one row per child)
                    cmd.Parameters.AddWithValue("@PrevSchoolName", (object)eqb.PrevSchoolName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PrevClass", (object)eqb.PrevClass ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@FatherTitle", eqb.FatherTitle);
                    cmd.Parameters.AddWithValue("@FatherName", eqb.FatherName);
                    cmd.Parameters.AddWithValue("@F_Qualification", eqb.FQualification);
                    cmd.Parameters.AddWithValue("@F_Occupation", eqb.FOccupation);
                    cmd.Parameters.AddWithValue("@F_ContactNo", eqb.F_ContactNo);
                    cmd.Parameters.AddWithValue("@F_Email", eqb.F_Email);
                    cmd.Parameters.AddWithValue("@MotherTitle", eqb.MotherTitle);
                    cmd.Parameters.AddWithValue("@MotherName", eqb.MotherName);
                    cmd.Parameters.AddWithValue("@M_Qualification", eqb.MQualification);
                    cmd.Parameters.AddWithValue("@M_Occupation", eqb.MOccupation);
                    cmd.Parameters.AddWithValue("@M_Email", eqb.M_Email);

                    cmd.Parameters.AddWithValue("@M_ContactNo", eqb.M_ContactNo);
                    cmd.Parameters.AddWithValue("@Cor_Address", eqb.CAddress);
                    cmd.Parameters.AddWithValue("@Cor_Post", eqb.CPost);
                    cmd.Parameters.AddWithValue("@Cor_Pincode", eqb.CPincode);
                    cmd.Parameters.AddWithValue("@Cor_City", eqb.CCity);
                    cmd.Parameters.AddWithValue("@Cor_State", eqb.CState);
                    cmd.Parameters.AddWithValue("@Cor_Country", eqb.CCountry);
                    cmd.Parameters.AddWithValue("@Cor_Thana", eqb.CThana);
                    cmd.Parameters.AddWithValue("@Cor_Tahsil", eqb.CTahsil);

                    cmd.Parameters.AddWithValue("@Source", eqb.Source);
                    cmd.Parameters.AddWithValue("@SubSource", eqb.SubSource);
                    cmd.Parameters.AddWithValue("@Transport", eqb.Transport);
                    cmd.Parameters.AddWithValue("@Session", eqb.SessionId);

                    if (string.IsNullOrWhiteSpace(eqb.FollowUpDate))
                        cmd.Parameters.AddWithValue("@FollowDate", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@FollowDate", Convert.ToDateTime(eqb.FollowUpDate, ci).Date);

                    cmd.Parameters.AddWithValue("@EnteredBy", userid);
                    cmd.Parameters.AddWithValue("@optMode", mode);

                    cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                    cmd.Parameters.Add("@result", SqlDbType.Int);

                    cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                    cmd.Parameters["@result"].Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();

                    msgOutCaller = cmd.Parameters["@msgOut"].Value?.ToString() ?? "";
                    ResultCaller = cmd.Parameters["@result"].Value != DBNull.Value
                        ? Convert.ToInt32(cmd.Parameters["@result"].Value)
                        : -1;
                }
            }
            catch (Exception ex)
            {
                ResultCaller = -1;
                string sqlDetails = "";
                if (ex is SqlException sqlEx)
                {
                    sqlDetails = " | SqlErrorNumber: " + sqlEx.Number + " | LineNumber: " + sqlEx.LineNumber + " | Procedure: " + sqlEx.Procedure;
                }
                msgOutCaller = "DAL Exception: " + ex.Message + sqlDetails;
            }
        }

        public void EnqFollowUp(EnqFollowUp eqb, string userid, out int ResultCaller, out string msgOutCaller)
        {
            ResultCaller = -1;
            msgOutCaller = "";

            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@EnqID", eqb.EnqID);
                    cmd.Parameters.AddWithValue("@EnqNo", eqb.EnqNo);
                    cmd.Parameters.AddWithValue("@EnquiryType", eqb.EnqType);
                    cmd.Parameters.AddWithValue("@StudentName", eqb.StudentName);
                    cmd.Parameters.AddWithValue("@Stu_DOB", eqb.DOB);
                    cmd.Parameters.AddWithValue("@FatherName", eqb.FName);
                    cmd.Parameters.AddWithValue("@F_ContactNo", eqb.FNumber);
                    cmd.Parameters.AddWithValue("@F_Email", eqb.FEmail);
                    cmd.Parameters.AddWithValue("@M_Email", eqb.MEmail);
                    cmd.Parameters.AddWithValue("@Cor_Address", eqb.Address);
                    cmd.Parameters.AddWithValue("@cStatus", eqb.cStatus);

                    cmd.Parameters.AddWithValue("@FollowDate", Convert.ToDateTime(eqb.FollowUpDate == null ? "01/01/1990" : eqb.FollowUpDate, ci).Date);
                    cmd.Parameters.AddWithValue("@CommunicationType", eqb.CommunicationType);
                    cmd.Parameters.AddWithValue("@CommunicatedBy", userid);
                    cmd.Parameters.AddWithValue("@Comments", eqb.Comments);
                    cmd.Parameters.AddWithValue("@ScheduleNC", eqb.ScheduleNC);
                    cmd.Parameters.AddWithValue("@Purpose", eqb.Purpose);
                    cmd.Parameters.AddWithValue("@AssignTo", eqb.AssignTo);
                    cmd.Parameters.AddWithValue("@SNCDate", Convert.ToDateTime(eqb.Date == null ? "01/01/1990" : eqb.Date, ci).Date);
                    cmd.Parameters.AddWithValue("@SNCTime", eqb.Time);

                    cmd.Parameters.AddWithValue("@EnteredBy", userid);
                    cmd.Parameters.AddWithValue("@optMode", "InsertEnqFollowUp");

                    cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                    cmd.Parameters.Add("@result", SqlDbType.Int);

                    cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                    cmd.Parameters["@result"].Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();

                    msgOutCaller = cmd.Parameters["@msgOut"].Value?.ToString() ?? "";
                    ResultCaller = cmd.Parameters["@result"].Value != DBNull.Value
                        ? Convert.ToInt32(cmd.Parameters["@result"].Value)
                        : -1;
                }
            }
            catch (Exception ex)
            {
                ResultCaller = -1;
                string sqlDetails = "";
                if (ex is SqlException sqlEx)
                {
                    sqlDetails = " | SqlErrorNumber: " + sqlEx.Number + " | LineNumber: " + sqlEx.LineNumber + " | Procedure: " + sqlEx.Procedure;
                }
                msgOutCaller = "DAL Exception: " + ex.Message + sqlDetails;
            }
        }

        public DataSet loadAdmissionMasterData(int id)
        {
            DataSet dt = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Admission_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@optMode", "getadmissionData");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        public DataSet loadEnquiryData(string userid, int SchoolID, string selectedColumns, out string debugError)
        {
            DataSet dt = new DataSet();
            debugError = "";
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@userid", userid);
                    cmd.Parameters.AddWithValue("@selectedColumns", selectedColumns);
                    cmd.Parameters.AddWithValue("@SchoolID", SchoolID);
                    cmd.Parameters.AddWithValue("@optMode", "loadgridEnquiry");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                string sqlDetails = "";
                if (ex is SqlException sqlEx)
                {
                    sqlDetails = " | SqlErrorNumber: " + sqlEx.Number + " | LineNumber: " + sqlEx.LineNumber + " | Procedure: " + sqlEx.Procedure;
                }
                debugError = "DAL Exception: " + ex.Message + sqlDetails;
            }
            return dt;
        }

        public DataTable loadEnquiryMasterData(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@optMode", "LoadEnqData");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        // ============================================================
        // LEGACY enquiry delete-request methods (kept for reference only).
        // They use the old EnquiryDeleteRequests table. The live workflow now
        // lives in DeleteRequestDAL against the shared DeleteRequests table, so
        // Enquiry, Registration and Admission all share one deletion log.
        // ============================================================

        /// <summary>
        /// True when the user holds the Admin (or SuperAdmin) role. Used to gate
        /// the verify/reject actions of the enquiry delete-request workflow.
        /// </summary>
        public bool IsEnquiryAdmin(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId)) return false;
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"SELECT COUNT(1)
                        FROM AspNetUserRoles ur
                        INNER JOIN AspNetRoles r ON r.Id = ur.RoleId
                        WHERE ur.UserId = @UserId AND r.Name IN ('Admin', 'SuperAdmin', 'Super Admin')", con);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    con.Open();
                    object value = cmd.ExecuteScalar();
                    con.Close();
                    return value != null && value != DBNull.Value && Convert.ToInt32(value) > 0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[IsEnquiryAdmin] " + ex.Message);
                return false;
            }
        }

        // ============================================================
        // Enquiry discount + Admin / Super Admin approval.
        // The discount is negotiated during the enquiry. It is stored in
        // Enquiry_Discount and stays Pending until an approver accepts it;
        // an Admin / Super Admin saving the enquiry approves it immediately.
        // ============================================================

        /// <summary>
        /// Creates or updates the discount attached to one enquiry. Returns the
        /// new status through <paramref name="resultStatus"/> (None / Pending /
        /// Approved) so the caller can show the correct confirmation.
        /// </summary>
        public void SaveEnquiryDiscount(int enquiryId, int schoolId, bool allowDiscount, decimal amount,
            string reason, string requestedBy, bool autoApprove, out int result, out string message, out string resultStatus)
        {
            result = 0;
            message = "";
            resultStatus = "None";

            try
            {
                if (!allowDiscount || amount <= 0)
                {
                    allowDiscount = false;
                    amount = 0;
                }
                resultStatus = !allowDiscount ? "None" : (autoApprove ? "Approved" : "Pending");

                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
DECLARE @existingStatus nvarchar(20), @existingAllow bit, @existingAmount decimal(18,2);
SET @ResultStatus = @Status;
SELECT TOP 1 @existingStatus = Status,
             @existingAllow = ISNULL(AllowDiscount, 0),
             @existingAmount = ISNULL(DiscountAmount, 0)
FROM dbo.Enquiry_Discount WHERE EnquiryID = @EnquiryID;

IF @existingStatus IS NULL
BEGIN
    INSERT INTO dbo.Enquiry_Discount
        (EnquiryID, SchoolID, AllowDiscount, DiscountAmount, Reason, Status,
         RequestedBy, RequestedOn, ApprovedBy, ApprovedOn, UpdatedOn)
    VALUES
        (@EnquiryID, @SchoolID, @Allow, @Amount, @Reason, @Status,
         @RequestedBy, GETDATE(),
         CASE WHEN @Status = 'Approved' THEN @RequestedBy ELSE NULL END,
         CASE WHEN @Status = 'Approved' THEN GETDATE() ELSE NULL END,
         GETDATE());
    SET @Result = 1;
END
ELSE IF @existingStatus = 'Approved'
     AND @existingAllow = @Allow AND @existingAmount = @Amount
BEGIN
    -- Same discount as the already approved one (e.g. the user only corrected
    -- a phone number): keep the approval, just refresh the reason.
    UPDATE dbo.Enquiry_Discount
       SET Reason = @Reason, UpdatedOn = GETDATE()
     WHERE EnquiryID = @EnquiryID;
    SET @Result = 1;
    SET @ResultStatus = 'Approved';
END
ELSE
BEGIN
    UPDATE dbo.Enquiry_Discount
       SET AllowDiscount   = @Allow,
           DiscountAmount  = @Amount,
           Reason          = @Reason,
           Status          = @Status,
           RequestedBy     = @RequestedBy,
           RequestedOn     = GETDATE(),
           ApprovedBy      = CASE WHEN @Status = 'Approved' THEN @RequestedBy ELSE NULL END,
           ApprovedOn      = CASE WHEN @Status = 'Approved' THEN GETDATE() ELSE NULL END,
           ApprovalRemarks = NULL,
           UpdatedOn       = GETDATE()
     WHERE EnquiryID = @EnquiryID;
    SET @Result = 1;
END", con);

                    cmd.Parameters.AddWithValue("@EnquiryID", enquiryId);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    cmd.Parameters.AddWithValue("@Allow", allowDiscount);
                    cmd.Parameters.AddWithValue("@Amount", amount);
                    cmd.Parameters.AddWithValue("@Reason", string.IsNullOrWhiteSpace(reason) ? (object)DBNull.Value : reason.Trim());
                    cmd.Parameters.AddWithValue("@Status", resultStatus);
                    cmd.Parameters.AddWithValue("@RequestedBy", (object)requestedBy ?? DBNull.Value);
                    cmd.Parameters.Add("@Result", SqlDbType.Int);
                    cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("@ResultStatus", SqlDbType.NVarChar, 20);
                    cmd.Parameters["@ResultStatus"].Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();

                    result = cmd.Parameters["@Result"].Value == DBNull.Value
                        ? 0
                        : Convert.ToInt32(cmd.Parameters["@Result"].Value);
                    if (cmd.Parameters["@ResultStatus"].Value != DBNull.Value)
                        resultStatus = Convert.ToString(cmd.Parameters["@ResultStatus"].Value);

                    message = result > 0
                        ? (resultStatus == "Approved" ? "Discount approved." : (resultStatus == "Pending" ? "Discount saved and sent for Admin / Super Admin approval." : "Enquiry discount cleared."))
                        : "Could not save the discount.";
                }
            }
            catch (Exception ex)
            {
                result = 0;
                message = "Could not save the discount: " + ex.Message;
                System.Diagnostics.Debug.WriteLine("[SaveEnquiryDiscount] " + ex.Message);
            }
        }

        /// <summary>Discount of one enquiry (empty row when none was saved).</summary>
        public DataTable GetEnquiryDiscount(int enquiryId, int schoolId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
SELECT ISNULL(AllowDiscount, 0) AS AllowDiscount,
       ISNULL(DiscountAmount, 0) AS DiscountAmount,
       ISNULL(Reason, '') AS Reason,
       ISNULL(Status, 'None') AS Status,
       ISNULL(RequestedBy, '') AS RequestedBy,
       ISNULL(ApprovedBy, '') AS ApprovedBy,
       ISNULL(ApprovalRemarks, '') AS ApprovalRemarks
FROM dbo.Enquiry_Discount
WHERE EnquiryID = @EnquiryID AND (@SchoolID = 0 OR SchoolID = @SchoolID)", con);
                    cmd.Parameters.AddWithValue("@EnquiryID", enquiryId);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[GetEnquiryDiscount] " + ex.Message);
            }
            return dt;
        }

        /// <summary>Pending discount requests for the current school (admin queue).</summary>
        public DataTable GetPendingEnquiryDiscounts(int schoolId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
SELECT d.EnquiryID,
       ISNULL(e.EnquiryNo, '') AS EnqNo,
       LTRIM(RTRIM(CONCAT(stu.FirstName, ' ', stu.MiddleName, ' ', stu.LastName))) AS StudentName,
       ISNULL(c.ClassName, '') AS ClassName,
       ISNULL(session.SessionName, '') AS SessionName,
       d.DiscountAmount,
       ISNULL(d.Reason, '') AS Reason,
       ISNULL(d.RequestedBy, '') AS RequestedBy,
       CONVERT(VARCHAR(19), d.RequestedOn, 120) AS RequestedOn
FROM dbo.Enquiry_Discount d
INNER JOIN EnquiryDetails e ON e.EnquiryID = d.EnquiryID
LEFT JOIN Class c ON c.ClassId = e.Class
LEFT JOIN SessionMaster session ON session.SessionID = e.Session
OUTER APPLY (
    SELECT TOP 1 s.FirstName, s.MiddleName, s.LastName
    FROM StudentDetails s WHERE s.EnqID = e.EnquiryID ORDER BY s.StudentID
) stu
WHERE d.SchoolID = @SchoolID
  AND d.AllowDiscount = 1
  AND d.DiscountAmount > 0
  AND d.Status = 'Pending'
  AND ISNULL(e.IsActive, 1) = 1
ORDER BY d.RequestedOn", con);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[GetPendingEnquiryDiscounts] " + ex.Message);
            }
            return dt;
        }

        /// <summary>Approve or reject a pending discount. Admin / Super Admin only (checked by the caller).</summary>
        public void ReviewEnquiryDiscount(int enquiryId, int schoolId, bool approve, string reviewedBy,
            string remarks, out int result, out string message)
        {
            result = 0;
            message = "";
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
UPDATE dbo.Enquiry_Discount
   SET Status = @Status,
       ApprovedBy = @ReviewedBy,
       ApprovedOn = GETDATE(),
       ApprovalRemarks = @Remarks,
       UpdatedOn = GETDATE()
 WHERE EnquiryID = @EnquiryID
   AND SchoolID = @SchoolID
   AND Status = 'Pending';
SET @Result = @@ROWCOUNT;", con);
                    cmd.Parameters.AddWithValue("@EnquiryID", enquiryId);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    cmd.Parameters.AddWithValue("@Status", approve ? "Approved" : "Rejected");
                    cmd.Parameters.AddWithValue("@ReviewedBy", (object)reviewedBy ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Remarks", string.IsNullOrWhiteSpace(remarks) ? (object)DBNull.Value : remarks.Trim());
                    cmd.Parameters.Add("@Result", SqlDbType.Int);
                    cmd.Parameters["@Result"].Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();

                    result = cmd.Parameters["@Result"].Value == DBNull.Value
                        ? 0
                        : Convert.ToInt32(cmd.Parameters["@Result"].Value);
                    message = result > 0
                        ? (approve ? "Discount approved." : "Discount rejected.")
                        : "This discount request is no longer pending.";
                }
            }
            catch (Exception ex)
            {
                result = 0;
                message = "Could not process the discount request.";
                System.Diagnostics.Debug.WriteLine("[ReviewEnquiryDiscount] " + ex.Message);
            }
        }

        /// <summary>
        /// Minimal enquiry info shown in the "reason for deletion" modal, plus a
        /// flag telling whether a request is already pending for this enquiry.
        /// </summary>
        public DataTable GetEnquiryDeleteInfo(int enquiryId, int schoolId, out string error)
        {
            DataTable dt = new DataTable();
            error = "";
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT e.EnquiryID,
                               ISNULL(e.EnquiryNo, '') AS EnqNo,
                               LTRIM(RTRIM(CONCAT(stu.FirstName, ' ', stu.MiddleName, ' ', stu.LastName))) AS StudentName,
                               CASE WHEN EXISTS (
                                        SELECT 1 FROM EnquiryDeleteRequests dr
                                        WHERE dr.EnquiryID = e.EnquiryID AND dr.Status = 'Pending'
                                    ) THEN 1 ELSE 0 END AS HasPendingRequest
                        FROM EnquiryDetails e
                        OUTER APPLY (
                            SELECT TOP 1 s.FirstName, s.MiddleName, s.LastName
                            FROM StudentDetails s
                            WHERE s.EnqID = e.EnquiryID
                            ORDER BY s.StudentID
                        ) stu
                        WHERE e.EnquiryID = @EnquiryID AND e.SchoolID = @SchoolID AND e.IsActive = 1", con);
                    cmd.Parameters.AddWithValue("@EnquiryID", enquiryId);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[GetEnquiryDeleteInfo] " + ex.Message);
                error = DescribeEnquiryDeleteError(ex);
            }
            return dt;
        }

        /// <summary>
        /// Stores a reasoned delete request for an enquiry. The reason is
        /// mandatory and the enquiry must still be active in the caller's school.
        /// </summary>
        public void CreateEnquiryDeleteRequest(int enquiryId, int schoolId, string requestedByUserId, string requestedByEmail, string reason, out int result, out string message)
        {
            result = 0;
            message = "";

            reason = (reason ?? "").Trim();
            if (reason.Length < 10)
            {
                message = "Please enter a specific reason (at least 10 characters).";
                return;
            }
            if (reason.Length > 1000) reason = reason.Substring(0, 1000);
            if (string.IsNullOrWhiteSpace(requestedByEmail))
            {
                message = "Unable to identify the logged-in user.";
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    con.Open();
                    using (SqlTransaction tran = con.BeginTransaction())
                    {
                        // The enquiry must exist, belong to this school and still be active.
                        using (SqlCommand cmd = new SqlCommand("SELECT COUNT(1) FROM EnquiryDetails WHERE EnquiryID = @EnquiryID AND SchoolID = @SchoolID AND IsActive = 1", con, tran))
                        {
                            cmd.Parameters.AddWithValue("@EnquiryID", enquiryId);
                            cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                            if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                            {
                                tran.Rollback();
                                message = "This enquiry was not found - it may already be deleted.";
                                return;
                            }
                        }

                        // One pending request per enquiry is enough - do not flood the admin.
                        using (SqlCommand cmd = new SqlCommand("SELECT COUNT(1) FROM EnquiryDeleteRequests WHERE EnquiryID = @EnquiryID AND Status = 'Pending'", con, tran))
                        {
                            cmd.Parameters.AddWithValue("@EnquiryID", enquiryId);
                            if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                            {
                                tran.Rollback();
                                message = "A delete request for this enquiry is already pending with the admin.";
                                return;
                            }
                        }

                        using (SqlCommand cmd = new SqlCommand(@"
                            INSERT INTO EnquiryDeleteRequests
                                (EnquiryID, SchoolID, RequestedByUserId, RequestedByEmail, Reason, Status, RequestedOn)
                            VALUES
                                (@EnquiryID, @SchoolID, @RequestedByUserId, @RequestedByEmail, @Reason, 'Pending', GETDATE())", con, tran))
                        {
                            cmd.Parameters.AddWithValue("@EnquiryID", enquiryId);
                            cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                            cmd.Parameters.AddWithValue("@RequestedByUserId", (object)requestedByUserId ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@RequestedByEmail", requestedByEmail);
                            cmd.Parameters.AddWithValue("@Reason", reason);
                            cmd.ExecuteNonQuery();
                        }

                        tran.Commit();
                        result = 1;
                        message = "Delete request sent to the admin for approval.";
                    }
                }
            }
            catch (Exception ex)
            {
                result = 0;
                message = "Unable to send the delete request. " + DescribeEnquiryDeleteError(ex);
            }
        }

        /// <summary>
        /// Pending + reviewed delete requests. An admin sees every request of the
        /// school; everybody else sees only the requests he raised himself.
        /// </summary>
        public DataTable GetEnquiryDeleteRequests(int schoolId, string userEmail, bool isAdmin, out string error)
        {
            DataTable dt = new DataTable();
            error = "";
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT dr.RequestID,
                               dr.EnquiryID,
                               ISNULL(e.EnquiryNo, '') AS EnqNo,
                               LTRIM(RTRIM(CONCAT(stu.FirstName, ' ', stu.MiddleName, ' ', stu.LastName))) AS StudentName,
                               ISNULL(ssl.ClassName, '') AS ClassName,
                               dr.RequestedByEmail,
                               dr.Reason,
                               dr.Status,
                               CONVERT(VARCHAR(19), dr.RequestedOn, 120) AS RequestedOn,
                               ISNULL(dr.ReviewedByEmail, '') AS ReviewedByEmail,
                               CASE WHEN dr.ReviewedOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), dr.ReviewedOn, 120) END AS ReviewedOn,
                               ISNULL(dr.ReviewRemarks, '') AS ReviewRemarks
                        FROM EnquiryDeleteRequests dr
                        LEFT JOIN EnquiryDetails e ON e.EnquiryID = dr.EnquiryID
                        LEFT JOIN Class ssl ON ssl.classId = e.Class
                        OUTER APPLY (
                            SELECT TOP 1 s.FirstName, s.MiddleName, s.LastName
                            FROM StudentDetails s
                            WHERE s.EnqID = dr.EnquiryID
                            ORDER BY s.StudentID
                        ) stu
                        WHERE dr.SchoolID = @SchoolID
                          AND (@IsAdmin = 1 OR dr.RequestedByEmail = @UserEmail)
                        ORDER BY CASE WHEN dr.Status = 'Pending' THEN 0 ELSE 1 END, dr.RequestedOn DESC", con);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    cmd.Parameters.AddWithValue("@IsAdmin", isAdmin ? 1 : 0);
                    cmd.Parameters.AddWithValue("@UserEmail", userEmail ?? "");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[GetEnquiryDeleteRequests] " + ex.Message);
                error = DescribeEnquiryDeleteError(ex);
            }
            return dt;
        }

        /// <summary>
        /// Admin verification step. approve = true soft-deletes the enquiry and
        /// closes the request as Approved; approve = false only closes it as
        /// Rejected. Only a Pending request of the admin's own school is touched.
        /// </summary>
        public void ReviewEnquiryDeleteRequest(int requestId, bool approve, string reviewerEmail, string reviewRemarks, int schoolId, out int result, out string message)
        {
            result = 0;
            message = "";
            reviewRemarks = (reviewRemarks ?? "").Trim();
            if (reviewRemarks.Length > 500) reviewRemarks = reviewRemarks.Substring(0, 500);

            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    con.Open();
                    using (SqlTransaction tran = con.BeginTransaction())
                    {
                        int enquiryId = 0;
                        string status = "";

                        using (SqlCommand cmd = new SqlCommand("SELECT EnquiryID, Status FROM EnquiryDeleteRequests WITH (UPDLOCK, ROWLOCK) WHERE RequestID = @RequestID AND SchoolID = @SchoolID", con, tran))
                        {
                            cmd.Parameters.AddWithValue("@RequestID", requestId);
                            cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                            using (SqlDataReader rdr = cmd.ExecuteReader())
                            {
                                if (!rdr.Read())
                                {
                                    tran.Rollback();
                                    message = "This delete request was not found.";
                                    return;
                                }
                                enquiryId = Convert.ToInt32(rdr["EnquiryID"]);
                                status = Convert.ToString(rdr["Status"]);
                            }
                        }

                        if (!string.Equals(status, "Pending", StringComparison.OrdinalIgnoreCase))
                        {
                            tran.Rollback();
                            message = "This delete request has already been " + status + " by the admin.";
                            return;
                        }

                        if (approve)
                        {
                            using (SqlCommand cmd = new SqlCommand("UPDATE EnquiryDetails SET IsActive = 0 WHERE EnquiryID = @EnquiryID AND SchoolID = @SchoolID", con, tran))
                            {
                                cmd.Parameters.AddWithValue("@EnquiryID", enquiryId);
                                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        using (SqlCommand cmd = new SqlCommand(@"
                            UPDATE EnquiryDeleteRequests
                            SET Status = @Status,
                                ReviewedByEmail = @ReviewedByEmail,
                                ReviewedOn = GETDATE(),
                                ReviewRemarks = @ReviewRemarks
                            WHERE RequestID = @RequestID", con, tran))
                        {
                            cmd.Parameters.AddWithValue("@Status", approve ? "Approved" : "Rejected");
                            cmd.Parameters.AddWithValue("@ReviewedByEmail", reviewerEmail ?? "");
                            cmd.Parameters.AddWithValue("@ReviewRemarks", reviewRemarks.Length == 0 ? (object)DBNull.Value : reviewRemarks);
                            cmd.Parameters.AddWithValue("@RequestID", requestId);
                            cmd.ExecuteNonQuery();
                        }

                        tran.Commit();
                        result = 1;
                        message = approve
                            ? "Delete request approved - the enquiry has been removed."
                            : "Delete request rejected. The enquiry was not touched.";
                    }
                }
            }
            catch (Exception ex)
            {
                result = 0;
                message = "Unable to process the delete request. " + DescribeEnquiryDeleteError(ex);
            }
        }

        /// <summary>
        /// Turns a low level SQL failure into an actionable message (the delete
        /// feature needs the Enquiry_DeleteRequests.sql script to be applied).
        /// </summary>
        private string DescribeEnquiryDeleteError(Exception ex)
        {
            if (ex is SqlException sqlEx)
            {
                if (sqlEx.Number == 208)
                    return "The EnquiryDeleteRequests table is missing. Please run SqlScripts/Enquiry_DeleteRequests.sql on the database."
                        + " | " + sqlEx.Message;
                if (sqlEx.Number == 2601 || sqlEx.Number == 2627)
                    return "A delete request for this enquiry is already pending with the admin.";
            }
            string inner = ex.InnerException != null ? " | Inner: " + ex.InnerException.Message : "";
            return ex.Message + inner;
        }

        public DataTable loadEnqClass(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StreamID", id);
                    cmd.Parameters.AddWithValue("@mode", "getenqclass");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        public DataTable getENQStatusData(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@optMode", "getEnqStatusData");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        public DataTable getAdmData(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Admission_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@optMode", "getAdm");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        public DataTable loadEnqStatus()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "LoadStatus");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        public DataTable loadStatusEnqF()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "LoadAllStatus");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        public DataTable loadEnqUsers(int SchoolID)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@schoolid", SchoolID);
                    cmd.Parameters.AddWithValue("@mode", "getSchoolUsers");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        public DataTable loadAdmStatus()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Admission_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "LoadStatus");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        public DataTable loadStream()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@mode", "getStream");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        public DataTable loadAdmissionCategory()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@mode", "getAdmissionCategory");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        public List<ColumnGridMaster> GetEnquiryGrid(string userid, string Mode)
        {
            List<ColumnGridMaster> mlst = new List<ColumnGridMaster>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@userid", userid);
                    cmd.Parameters.AddWithValue("@optMode", Mode);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            ColumnGridMaster detail = new ColumnGridMaster();
                            detail.ColumnID = Convert.ToInt32(row["ColumnID"]);
                            detail.ColumnName = Convert.ToString(row["DisplayName"]);
                            mlst.Add(detail);
                        }
                    }
                    con.Close();
                }
                return mlst;
            }
            catch (Exception ex)
            {
                return mlst;
            }
        }

        public DataSet loadEnquiryData(string userid, int SchoolID, string selectedColumns)
        {
            DataSet dt = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@userid", userid);
                    cmd.Parameters.AddWithValue("@selectedColumns", selectedColumns);
                    cmd.Parameters.AddWithValue("@SchoolID", SchoolID);
                    cmd.Parameters.AddWithValue("@optMode", "loadgridEnquiry");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        public DataTable loadFollowUpFEnquiry(int SchoolID)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SchoolID", SchoolID);
                    cmd.Parameters.AddWithValue("@optMode", "EnqFollowUP");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        public DataTable loadEnqFollowUpGrid(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@optMode", "gridEnqFollowUp");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        public DataTable loadPaymentMode()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@mode", "getPaymentMode");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        public DataTable loadOccupation()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@mode", "getOccupation");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        public DataTable loadQualification()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@mode", "getQualification");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        public int saveStatus(int Enq_status, int ID, string Enq_Remarks)
        {
            int Result;
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", ID);
                    cmd.Parameters.AddWithValue("@Status", Enq_status);
                    cmd.Parameters.AddWithValue("@Remarks", Enq_Remarks);
                    cmd.Parameters.AddWithValue("@optMode", "SaveStatus");
                    SqlParameter outputParam = cmd.Parameters.Add("@Result", SqlDbType.Int);
                    outputParam.Direction = ParameterDirection.Output;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                    Result = Convert.ToInt32(outputParam.Value);
                }
            }
            catch (Exception ex)
            {
                Result = 0;
            }
            return Result;
        }

        // FIXED: 'ConnectionString' naam ka koi variable class mein exist nahi karta tha (CS0103 error).
        // Baaki sab methods ki tarah GetConnection() pattern use kiya gaya hai.
        public int saveAction(int id, string mode)
        {
            int Result = 0;
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@optMode", mode);
                    con.Open();
                    Result = cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                // TEMP: throw karo taaki controller tak asli error jaaye — root cause pata chalne ke baad
                // isko wapas "Result = 0;" karke silently handle kar sakte ho.
                throw;
            }
            return Result;
        }

        public EnquiryDownload Enquirydownload(int id)
        {
            EnquiryDownload detail = new EnquiryDownload();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "getEnquirydownloadData");
                    cmd.Parameters.AddWithValue("@ID", id);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            detail.SchoolLogo = Convert.ToString(row["schoolLogo"]);
                            detail.ID = Convert.ToInt32(row["ID"]);
                            detail.EnqNo = Convert.ToString(row["EnqNo"]);
                            detail.SchoolName = Convert.ToString(row["SchoolName"]);
                            detail.SchoolAddress1 = Convert.ToString(row["SchoolAddress1"]);
                            detail.SchoolAddress2 = Convert.ToString(row["SchoolAddress2"]);
                            detail.scity = Convert.ToString(row["SCityName"]);
                            detail.sstate = Convert.ToString(row["SStateName"]);
                            detail.scountry = Convert.ToString(row["SCountry"]);
                            detail.ContactNo = Convert.ToString(row["SContactNo"]);
                            detail.StudentEmail = Convert.ToString(row["SEmail"]);

                            detail.Stu_FName = Convert.ToString(row["FirstName"]);
                            detail.Stu_MName = Convert.ToString(row["MiddleName"]);
                            detail.stu_LName = Convert.ToString(row["LastName"]);
                            detail.Gender = Convert.ToString(row["Gender"]);
                            detail.Stu_DOB = Convert.ToString(row["DOB"]);
                            detail.Stu_AdharNo = Convert.ToString(row["Stu_AdharNo"]);
                            detail.Session = Convert.ToString(row["Session"]);
                            detail.Stream = Convert.ToString(row["Stream"]);
                            detail.Class = Convert.ToString(row["Class"]);
                            detail.Stu_MobileNo = Convert.ToString(row["Stu_Mobile"]);
                            detail.Email = Convert.ToString(row["Stu_Email"]);

                            detail.FatherTitle = Convert.ToString(row["FatherTitle"]);
                            detail.FatherName = Convert.ToString(row["FatherName"]);
                            detail.FQualification = Convert.ToString(row["FQualification"]);
                            detail.FOccupation = Convert.ToString(row["FOccupation"]);
                            detail.F_ContactNo = Convert.ToString(row["F_ContactNo"]);
                            detail.F_Email = Convert.ToString(row["F_Email"]);

                            detail.MotherTitle = Convert.ToString(row["MotherTitle"]);
                            detail.MotherName = Convert.ToString(row["MotherName"]);
                            detail.MQualification = Convert.ToString(row["MQualification"]);
                            detail.MOccupation = Convert.ToString(row["MOccupation"]);
                            detail.M_ContactNo = Convert.ToString(row["M_ContactNo"]);
                            detail.M_Email = Convert.ToString(row["M_Email"]);

                            detail.CAddress = Convert.ToString(row["Cor_Address"]);
                            detail.CCountry = Convert.ToString(row["Cor_Country"]);
                            detail.CState = Convert.ToString(row["Cor_State"]);
                            detail.CCity = Convert.ToString(row["Cor_City"]);
                            detail.CPost = Convert.ToString(row["Cor_Post"]);
                            detail.CThana = Convert.ToString(row["Cor_Thana"]);
                            detail.CTahsil = Convert.ToString(row["Cor_Tahsil"]);
                            detail.CPincode = Convert.ToString(row["Cor_Pincode"]);

                            detail.Source = Convert.ToString(row["Source"]);
                            detail.SubSource = Convert.ToString(row["SubSource"]);
                            detail.Transport = Convert.ToBoolean(row["TransportFacility"]);
                        }
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                return detail;
            }
            return detail;
        }

        public EnquiryDownload DownloadenqPDFform(int id)
        {
            EnquiryDownload detail = new EnquiryDownload();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("DownloadPdfForm", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "headerPdfForm");
                    cmd.Parameters.AddWithValue("@ID", id);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            detail.SchoolLogo = Convert.ToString(row["schoolLogo"]);
                            detail.SchoolName = Convert.ToString(row["SchoolName"]);
                            detail.SchoolAddress1 = Convert.ToString(row["SchoolAddress1"]);
                            detail.SchoolAddress2 = Convert.ToString(row["SchoolAddress2"]);
                            detail.scity = Convert.ToString(row["SCityName"]);
                            detail.sstate = Convert.ToString(row["SStateName"]);
                            detail.scountry = Convert.ToString(row["SCountry"]);
                            detail.ContactNo = Convert.ToString(row["SContactNo"]);
                            detail.Email = Convert.ToString(row["SEmail"]);
                        }
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                return detail;
            }
            return detail;
        }

        public DownloadAdmissionForm DownloadAdmPDFform(int id)
        {
            DownloadAdmissionForm detail = new DownloadAdmissionForm();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("DownloadPdfForm", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "headerPdfForm");
                    cmd.Parameters.AddWithValue("@ID", id);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            detail.SchoolLogo = Convert.ToString(row["schoolLogo"]);
                            detail.SchoolName = Convert.ToString(row["SchoolName"]);
                            detail.SchoolAddress1 = Convert.ToString(row["SchoolAddress1"]);
                            detail.SchoolAddress2 = Convert.ToString(row["SchoolAddress2"]);
                            detail.scity = Convert.ToString(row["SCityName"]);
                            detail.sstate = Convert.ToString(row["SStateName"]);
                            detail.scountry = Convert.ToString(row["SCountry"]);
                            detail.ContactNo = Convert.ToString(row["SContactNo"]);
                            detail.Email = Convert.ToString(row["SEmail"]);
                        }
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                return detail;
            }
            return detail;
        }

        public EnqFollowUp EnqFollowUp(int id)
        {
            EnqFollowUp detail = new EnqFollowUp();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "getFollowupenq");
                    cmd.Parameters.AddWithValue("@ID", id);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            detail.EnqID = Convert.ToInt32(row["ID"]);
                            detail.EnqNo = Convert.ToString(row["EnqNo"]);
                            detail.EnqType = Convert.ToString(row["Type"]);
                            detail.StudentName = Convert.ToString(row["StudentName"]);
                            detail.DOB = Convert.ToString(row["DOB"]);
                            detail.FName = Convert.ToString(row["FatherName"]);
                            detail.FNumber = Convert.ToString(row["F_ContactNo"]);
                            detail.FEmail = Convert.ToString(row["F_Email"]);
                            detail.MEmail = Convert.ToString(row["M_Email"]);
                            detail.Address = Convert.ToString(row["Cor_Address"]);
                            detail.cStatus = Convert.ToString(row["Status"]);
                        }
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                return detail;
            }
            return detail;
        }

        public DownloadAdmissionForm AdmissionDownload(int id)
        {
            DownloadAdmissionForm detail = new DownloadAdmissionForm();
            List<DownloadLastSchoolDetails> DownloadlastSchoolDetails = new List<DownloadLastSchoolDetails>();
            List<DownloadSiblingDetails> DownloadsiblingDetails = new List<DownloadSiblingDetails>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    DataSet admDownload = new DataSet();
                    DataTable AdmissionTable = new DataTable();
                    DataTable lastSchoolTable = new DataTable();
                    DataTable siblingTable = new DataTable();

                    SqlCommand cmd = new SqlCommand("Admission_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "getAdmissiondownloadData");
                    cmd.Parameters.AddWithValue("@ID", id);
                    con.Open();

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(admDownload);
                    AdmissionTable = admDownload.Tables[0];
                    lastSchoolTable = admDownload.Tables[1];
                    siblingTable = admDownload.Tables[2];

                    if (admDownload.Tables.Count > 0)
                    {
                        foreach (DataRow row in AdmissionTable.Rows)
                        {
                            detail.SchoolLogo = Convert.ToString(row["schoolLogo"]);
                            detail.Id = Convert.ToInt32(row["ID"]);
                            detail.AdmissionNo = Convert.ToString(row["AdmissionNo"]);
                            detail.SchoolName = Convert.ToString(row["SchoolName"]);
                            detail.SchoolAddress1 = Convert.ToString(row["SchoolAddress1"]);
                            detail.SchoolAddress2 = Convert.ToString(row["SchoolAddress2"]);
                            detail.scity = Convert.ToString(row["SCityName"]);
                            detail.sstate = Convert.ToString(row["SStateName"]);
                            detail.scountry = Convert.ToString(row["SCountry"]);
                            detail.ContactNo = Convert.ToString(row["SContactNo"]);
                            detail.Email = Convert.ToString(row["SEmail"]);

                            detail.FirstName = Convert.ToString(row["FirstName"]);
                            detail.MiddleName = Convert.ToString(row["MiddleName"]);
                            detail.LastName = Convert.ToString(row["LastName"]);
                            detail.SDOB = Convert.ToString(row["DOB"]);
                            detail.Gender = Convert.ToString(row["Gender"]);
                            detail.StudendMobile = Convert.ToString(row["Stu_Mobile"]);
                            detail.StudendEmail = Convert.ToString(row["Stu_Email"]);
                            detail.SReligion = Convert.ToString(row["Religion"]);
                            detail.SAadharNumber = Convert.ToString(row["AadharNo"]);
                            detail.SPanNumber = Convert.ToString(row["PanNo"]);
                            detail.SCategory = Convert.ToString(row["CategoryName"]);
                            detail.SSubCategory = Convert.ToString(row["SubCategoryname"]);
                            detail.AdmissionDate = Convert.ToString(row["AddmissionDate"]);
                            detail.AdmSession = Convert.ToString(row["SessionName"]);
                            detail.AStream = Convert.ToString(row["StreamName"]);
                            detail.AClass = Convert.ToString(row["ClassName"]);
                            detail.AdmissionCategory = Convert.ToString(row["AdmCategoryName"]);
                            detail.ASection = Convert.ToString(row["SectionName"]);
                            detail.ARollNo = Convert.ToString(row["RollNo"]);
                            detail.AHouse = Convert.ToString(row["House"]);
                            detail.ASelectedSubject = Convert.ToString(row["SelectedSubject"]);
                            detail.Transport = Convert.ToBoolean(row["TransportFacility"]);
                            detail.FatherTitle = Convert.ToString(row["FatherTitle"]);
                            detail.FatherName = Convert.ToString(row["FatherName"]);
                            detail.FQualification = Convert.ToString(row["F_Qualification"]);
                            detail.FOccupation = Convert.ToString(row["F_Occupation"]);
                            detail.F_ContactNo = Convert.ToString(row["F_ContactNo"]);
                            detail.F_Email = Convert.ToString(row["F_Email"]);
                            detail.MotherTitle = Convert.ToString(row["MotherTitle"]);
                            detail.MotherName = Convert.ToString(row["MotherName"]);
                            detail.MQualification = Convert.ToString(row["M_Qualification"]);
                            detail.MOccupation = Convert.ToString(row["M_Occupation"]);
                            detail.M_ContactNo = Convert.ToString(row["M_ContactNo"]);
                            detail.M_Email = Convert.ToString(row["M_Email"]);
                            detail.GTitle = Convert.ToString(row["GURTitle"]);
                            detail.GName = Convert.ToString(row["GName"]);
                            detail.GQualification = Convert.ToString(row["G_Qualification"]);
                            detail.GOccupation = Convert.ToString(row["G_Occupation"]);
                            detail.GuardianMobile = Convert.ToString(row["Gur_Mobile"]);
                            detail.GuardianEmail = Convert.ToString(row["Gur_Email"]);
                            detail.PAddress = Convert.ToString(row["Per_Address"]);
                            detail.PPost = Convert.ToString(row["Per_Post"]);
                            detail.PPincode = Convert.ToString(row["Per_Pincode"]);
                            detail.PCity = Convert.ToString(row["Per_City"]);
                            detail.PState = Convert.ToString(row["Per_State"]);
                            detail.PCountry = Convert.ToString(row["Per_Country"]);
                            detail.PThana = Convert.ToString(row["Per_Thana"]);
                            detail.PTahsil = Convert.ToString(row["Per_Tahsil"]);
                            detail.CAddress = Convert.ToString(row["Cor_Address"]);
                            detail.CPost = Convert.ToString(row["Cor_Post"]);
                            detail.CPincode = Convert.ToString(row["Cor_Pincode"]);
                            detail.CCity = Convert.ToString(row["Cor_City"]);
                            detail.CState = Convert.ToString(row["Cor_State"]);
                            detail.CCountry = Convert.ToString(row["Cor_Country"]);
                            detail.CThana = Convert.ToString(row["Cor_Thana"]);
                            detail.CTahsil = Convert.ToString(row["Cor_Tahsil"]);
                            detail.RTEStudent = Convert.ToBoolean(row["RTE_Student"]);
                            detail.RTEStudentBase = Convert.ToString(row["RTE_Student_Base"]);
                            detail.CertificateNo = Convert.ToString(row["RTE_CertificateNO"]);
                        }
                        foreach (DataRow rowL in lastSchoolTable.Rows)
                        {
                            DownloadLastSchoolDetails lastSchoolDetails = new DownloadLastSchoolDetails();
                            lastSchoolDetails.LSchoolName = Convert.ToString(rowL["LSchoolName"]);
                            lastSchoolDetails.LAddress = Convert.ToString(rowL["LAddress"]);
                            lastSchoolDetails.LastClass = Convert.ToString(rowL["LastClassName"]);
                            lastSchoolDetails.Year = Convert.ToString(rowL["Year"]);
                            lastSchoolDetails.MaxMark = Convert.ToString(rowL["MaxMark"]);
                            lastSchoolDetails.PassMark = Convert.ToString(rowL["PassMark"]);
                            lastSchoolDetails.Percentage = Convert.ToString(rowL["Percentage"]);
                            lastSchoolDetails.Board = Convert.ToString(rowL["BoardName"]);
                            DownloadlastSchoolDetails.Add(lastSchoolDetails);
                        }
                        detail.DownloadLastSchoolDetails = DownloadlastSchoolDetails;

                        foreach (DataRow rowS in siblingTable.Rows)
                        {
                            DownloadSiblingDetails siblingDetails = new DownloadSiblingDetails();
                            siblingDetails.SiblingName = Convert.ToString(rowS["SiblingName"]);
                            siblingDetails.SClass = Convert.ToString(rowS["SClassName"]);
                            siblingDetails.SRelation = Convert.ToString(rowS["SRelationName"]);
                            DownloadsiblingDetails.Add(siblingDetails);
                        }
                        detail.DownloadSiblingDetails = DownloadsiblingDetails;
                    }
                }
            }
            catch (Exception ex)
            {
                return detail;
            }
            return detail;
        }

        public DataSet EnquiryFilter(int FSession, int FStream, int Fclass, int Fstatus, string Source, string SubSource, string startDate, string endDate, string FEnqType, int SchoolID, string userid, string selectedColumns)
        {
            DataSet dt = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Session", FSession);
                    cmd.Parameters.AddWithValue("@Stream", FStream);
                    cmd.Parameters.AddWithValue("@class", Fclass);
                    cmd.Parameters.AddWithValue("@Status", Fstatus);
                    cmd.Parameters.AddWithValue("@Source", Source);
                    cmd.Parameters.AddWithValue("@schoolId", SchoolID);
                    cmd.Parameters.AddWithValue("@SubSource", SubSource);
                    cmd.Parameters.AddWithValue("@userid", userid);
                    cmd.Parameters.AddWithValue("@selectedColumns", selectedColumns);

                    if (startDate == null && endDate == null)
                    {
                        cmd.Parameters.AddWithValue("@StartDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
                        cmd.Parameters.AddWithValue("@EndDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
                    }
                    else if (startDate != null && endDate == null)
                    {
                        cmd.Parameters.AddWithValue("@EndDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
                        cmd.Parameters.AddWithValue("@StartDate", Convert.ToDateTime(startDate, ci).Date);
                    }
                    else if (startDate == null && endDate != null)
                    {
                        cmd.Parameters.AddWithValue("@StartDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
                        cmd.Parameters.AddWithValue("@EndDate", Convert.ToDateTime(endDate, ci).Date);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@StartDate", Convert.ToDateTime(startDate, ci).Date);
                        cmd.Parameters.AddWithValue("@EndDate", Convert.ToDateTime(endDate, ci).Date);
                    }
                    cmd.Parameters.AddWithValue("@Type", FEnqType);
                    cmd.Parameters.AddWithValue("@optMode", "EnquiryFilter");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        public DataTable FilterFollowupEnq(int Fclass, int FStream, string startDate, string endDate, int SchoolID)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Enquiry_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Stream", FStream);
                    if (startDate == null && endDate == null)
                    {
                        cmd.Parameters.AddWithValue("@StartDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
                        cmd.Parameters.AddWithValue("@EndDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
                    }
                    else if (startDate != null && endDate == null)
                    {
                        cmd.Parameters.AddWithValue("@EndDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
                        cmd.Parameters.AddWithValue("@StartDate", Convert.ToDateTime(startDate, ci).Date);
                    }
                    else if (startDate == null && endDate != null)
                    {
                        cmd.Parameters.AddWithValue("@StartDate", Convert.ToString(Convert.ToDateTime("01/01/1990", ci).Date));
                        cmd.Parameters.AddWithValue("@EndDate", Convert.ToDateTime(endDate, ci).Date);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@StartDate", Convert.ToDateTime(startDate, ci).Date);
                        cmd.Parameters.AddWithValue("@EndDate", Convert.ToDateTime(endDate, ci).Date);
                    }
                    cmd.Parameters.AddWithValue("@class", Fclass);
                    cmd.Parameters.AddWithValue("@SchoolID", SchoolID);
                    cmd.Parameters.AddWithValue("@optMode", "EnquiryFollowUpFilter");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        public void UploadExcel(DataTable dt, string userid, int SchoolID, out int ResultCaller, out string msgOutCaller)
        {
            ResultCaller = 1;
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("SP_UploadStudentExcel", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SchoolID", SchoolID);
                    cmd.Parameters.AddWithValue("@StudentData", dt);
                    cmd.Parameters.AddWithValue("@EnteredBy", userid);
                    cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                    cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();
                }
                catch (Exception e)
                {
                    msgOutCaller = "";
                    ResultCaller = -1;
                }
            }
        }

        DataTable ReadExcelToDataTable(IFormFile file)
        {
            var dt = new DataTable();
            using (var stream = file.OpenReadStream())
            using (var package = new ExcelPackage(stream))
            {
                var ws = package.Workbook.Worksheets[0];
                for (int col = 1; col <= ws.Dimension.End.Column; col++)
                {
                    string header = ws.Cells[1, col].Text.Trim();
                    header = header.Replace(" ", "_").ToUpper();
                    dt.Columns.Add(header);
                }
                for (int row = 2; row <= ws.Dimension.End.Row; row++)
                {
                    var dr = dt.NewRow();
                    for (int col = 1; col <= ws.Dimension.End.Column; col++)
                    {
                        dr[col - 1] = ws.Cells[row, col].Text.Trim();
                    }
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        // ============================================================
        // Enquiry deletion log.
        // Nothing is ever hard deleted: the enquiry is only marked inactive
        // (IsActive = 0) and every request keeps WHO asked, WHO gave the
        // permission and WHY the enquiry was deleted.
        // ============================================================

        /// <summary>
        /// Every delete request of the school with the requesting user, the
        /// approving/rejecting authority and the reason. Optional filters:
        /// status, requested-on date range and a free text search.
        /// </summary>
        public DataTable GetEnquiryDeleteLog(int schoolId, string status, string fromDate, string toDate, string search, out string error)
        {
            DataTable dt = new DataTable();
            error = "";

            DateTime parsed;
            object fromValue = DateTime.TryParse(fromDate, ci, DateTimeStyles.None, out parsed) ? (object)parsed.Date : DBNull.Value;
            object toValue = DateTime.TryParse(toDate, ci, DateTimeStyles.None, out parsed) ? (object)parsed.Date : DBNull.Value;

            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT dr.RequestID,
                               dr.EnquiryID,
                               ISNULL(e.EnquiryNo, '') AS EnqNo,
                               ISNULL(LTRIM(RTRIM(CONCAT(stu.FirstName, ' ', stu.MiddleName, ' ', stu.LastName))), '') AS StudentName,
                               ISNULL(ssl.ClassName, '') AS ClassName,
                               ISNULL(session.SessionName, '') AS SessionName,
                               ISNULL(dr.RequestedByEmail, '') AS RequestedByEmail,
                               ISNULL(dr.Reason, '') AS Reason,
                               dr.Status,
                               CONVERT(VARCHAR(19), dr.RequestedOn, 120) AS RequestedOn,
                               ISNULL(dr.ReviewedByEmail, '') AS PermissionGivenBy,
                               CASE WHEN dr.ReviewedOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), dr.ReviewedOn, 120) END AS ReviewedOn,
                               ISNULL(dr.ReviewRemarks, '') AS ReviewRemarks,
                               ISNULL(e.IsActive, 0) AS EnquiryIsActive
                        FROM EnquiryDeleteRequests dr
                        LEFT JOIN EnquiryDetails e ON e.EnquiryID = dr.EnquiryID
                        LEFT JOIN SessionMaster session ON session.SessionID = e.Session
                        LEFT JOIN Class ssl ON ssl.classId = e.Class
                        OUTER APPLY (
                            SELECT TOP 1 s.FirstName, s.MiddleName, s.LastName
                            FROM StudentDetails s
                            WHERE s.EnqID = dr.EnquiryID
                            ORDER BY s.StudentID
                        ) stu
                        WHERE dr.SchoolID = @SchoolID
                          AND (@Status = '' OR dr.Status = @Status)
                          AND (@From IS NULL OR dr.RequestedOn >= @From)
                          AND (@To IS NULL OR dr.RequestedOn < DATEADD(day, 1, @To))
                          AND (@Search = ''
                               OR ISNULL(e.EnquiryNo, '') LIKE @Like
                               OR ISNULL(stu.FirstName, '') LIKE @Like
                               OR ISNULL(stu.LastName, '') LIKE @Like
                               OR ISNULL(dr.RequestedByEmail, '') LIKE @Like
                               OR ISNULL(dr.ReviewedByEmail, '') LIKE @Like
                               OR ISNULL(dr.Reason, '') LIKE @Like)
                        ORDER BY CASE WHEN dr.Status = 'Pending' THEN 0 ELSE 1 END,
                                 dr.RequestedOn DESC", con);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    cmd.Parameters.AddWithValue("@Status", string.IsNullOrWhiteSpace(status) ? "" : status.Trim());
                    // Explicit type: the parameter stays NULL when no date was chosen.
                    cmd.Parameters.Add("@From", SqlDbType.DateTime).Value = fromValue;
                    cmd.Parameters.Add("@To", SqlDbType.DateTime).Value = toValue;
                    cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? "" : search.Trim());
                    cmd.Parameters.AddWithValue("@Like", "%" + (search ?? "").Trim() + "%");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[GetEnquiryDeleteLog] " + ex.Message);
                error = DescribeEnquiryDeleteError(ex);
            }
            return dt;
        }

        /// <summary>
        /// Archived enquiry details for the deletion log. The enquiry is read
        /// WITHOUT the IsActive filter, so a deleted enquiry can still be
        /// inspected long after it was removed from the working list.
        /// </summary>
        public DataTable GetArchivedEnquiryDetail(int enquiryId, int schoolId, out string error)
        {
            DataTable dt = new DataTable();
            error = "";
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT ISNULL(e.EnquiryNo, '') AS EnqNo,
                               ISNULL(session.SessionName, '') AS SessionName,
                               ISNULL(ssl.ClassName, '') AS ClassName,
                               ISNULL(stream.StreamName, '') AS StreamName,
                               ISNULL(esm.Status, '') AS EnqStatus,
                               ISNULL(e.Source, '') AS Source,
                               ISNULL(e.SubSource, '') AS SubSource,
                               ISNULL(e.Remarks, '') AS Remarks,
                               ISNULL(e.EnteredBy, '') AS EnteredBy,
                               CASE WHEN e.EnteredDate IS NULL THEN '' ELSE CONVERT(VARCHAR(19), e.EnteredDate, 120) END AS EnteredDate,
                               CASE WHEN e.IsActive = 1 THEN 'Active' ELSE 'Deleted' END AS EnquiryState,
                               ISNULL(LTRIM(RTRIM(CONCAT(stu.FirstName, ' ', stu.MiddleName, ' ', stu.LastName))), '') AS StudentName,
                               CASE WHEN stu.DOB IS NULL THEN '' ELSE CONVERT(VARCHAR(10), stu.DOB, 105) END AS DOB,
                               ISNULL(stu.Gender, '') AS Gender,
                               ISNULL(stu.Stu_Mobile, '') AS Mobile,
                               ISNULL(stu.Stu_Email, '') AS Email,
                               ISNULL(stu.AadharNo, '') AS AadharNo,
                               ISNULL(p.FatherName, '') AS FatherName,
                               ISNULL(p.F_ContactNo, '') AS FatherContact,
                               ISNULL(p.F_Email, '') AS FatherEmail,
                               ISNULL(p.MotherName, '') AS MotherName,
                               ISNULL(p.M_ContactNo, '') AS MotherContact,
                               ISNULL(p.M_Email, '') AS MotherEmail,
                               ISNULL(dr.RequestedByEmail, '') AS DeletedRequestedBy,
                               CASE WHEN dr.RequestedOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), dr.RequestedOn, 120) END AS DeleteRequestedOn,
                               ISNULL(dr.ReviewedByEmail, '') AS PermissionGivenBy,
                               CASE WHEN dr.ReviewedOn IS NULL THEN '' ELSE CONVERT(VARCHAR(19), dr.ReviewedOn, 120) END AS PermissionGivenOn,
                               ISNULL(dr.Reason, '') AS DeleteReason,
                               ISNULL(dr.ReviewRemarks, '') AS ReviewRemarks,
                               ISNULL(dr.Status, '') AS DeleteStatus
                        FROM EnquiryDetails e
                        LEFT JOIN SessionMaster session ON session.SessionID = e.Session
                        LEFT JOIN Class ssl ON ssl.classId = e.Class
                        LEFT JOIN Stream stream ON stream.streamId = e.Stream
                        LEFT JOIN EnquiryStatusMaster esm ON esm.ID = e.Status
                        OUTER APPLY (
                            SELECT TOP 1 s.StudentID, s.FirstName, s.MiddleName, s.LastName, s.DOB, s.Gender,
                                         s.Stu_Mobile, s.Stu_Email, s.AadharNo, s.ParentID
                            FROM StudentDetails s
                            WHERE s.EnqID = e.EnquiryID
                            ORDER BY s.StudentID
                        ) stu
                        LEFT JOIN ParentDetails p ON p.ParentID = stu.ParentID
                        OUTER APPLY (
                            SELECT TOP 1 dr.RequestedByEmail, dr.Reason, dr.Status, dr.RequestedOn,
                                         dr.ReviewedByEmail, dr.ReviewedOn, dr.ReviewRemarks
                            FROM EnquiryDeleteRequests dr
                            WHERE dr.EnquiryID = e.EnquiryID
                            ORDER BY dr.RequestID DESC
                        ) dr
                        WHERE e.EnquiryID = @EnquiryID AND e.SchoolID = @SchoolID", con);
                    cmd.Parameters.AddWithValue("@EnquiryID", enquiryId);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[GetArchivedEnquiryDetail] " + ex.Message);
                error = "Unable to load the archived enquiry details.";
            }
            return dt;
        }
    }
}
