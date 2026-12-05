using ERPSolutions.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Web.WebPages;

namespace ERPSolutions.DAL
{
    public class RegistrationDAL
    {
        CultureInfo ci = new CultureInfo("en-GB");
        public IConfigurationRoot GetConnection()

        {

            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appSettings.json").Build();

            return builder;

        }

        public void RegFollowUp(RegFollowUp eqb, string userid, out int ResultCaller, out string msgOutCaller)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Reg_Id", eqb.RegID);
                    cmd.Parameters.AddWithValue("@RegNo", eqb.RegNo);
                    cmd.Parameters.AddWithValue("@RegType", eqb.RegType);
                    cmd.Parameters.AddWithValue("@StudentName", eqb.StudentName);
                    cmd.Parameters.AddWithValue("@DOB", eqb.DOB);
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
                    cmd.Parameters.AddWithValue("@optMode", "InsertRegFollowUp");

                    cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                    cmd.Parameters.Add("@result", SqlDbType.Int);


                    cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                    cmd.Parameters["@result"].Direction = ParameterDirection.Output;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();

                    ResultCaller = Convert.ToInt32(cmd.Parameters["@result"].Value);
                }

            }
            catch (Exception ex)
            {
                ResultCaller = 0;
                msgOutCaller = "";
            }
        }

        public void RegistrationMaster(Registration eqb, string userid, out int ResultCaller, out string msgOutCaller, string mode)
        {

            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Id", eqb.Id);
                    cmd.Parameters.AddWithValue("@SchoolID", eqb.SchoolID);
                    cmd.Parameters.AddWithValue("@FirstName", eqb.FirstName);
                    cmd.Parameters.AddWithValue("@MiddleName", eqb.MiddleName);
                    cmd.Parameters.AddWithValue("@LastName", eqb.LastName);
                    cmd.Parameters.AddWithValue("@Stu_Mobile", eqb.StudendMobile);
                    cmd.Parameters.AddWithValue("@Stu_Email", eqb.StudendEmail);
                    cmd.Parameters.AddWithValue("@AadharNo", eqb.SAadharNumber);
                    cmd.Parameters.AddWithValue("@PanNo", eqb.SPanNumber);
                    cmd.Parameters.AddWithValue("@DOB", eqb.SDOB);
                    cmd.Parameters.AddWithValue("@Gender", eqb.Gender);
                    cmd.Parameters.AddWithValue("@Category", eqb.SCategory);
                    cmd.Parameters.AddWithValue("@SubCategory", eqb.SSubCategory);
                    cmd.Parameters.AddWithValue("@Religion", eqb.SReligion);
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
                    cmd.Parameters.AddWithValue("@M_ContactNo", eqb.M_ContactNo);
                    cmd.Parameters.AddWithValue("@M_Email", eqb.M_Email);
                    cmd.Parameters.AddWithValue("@GurTitle", eqb.GTitle);
                    cmd.Parameters.AddWithValue("@GName", eqb.GName);
                    cmd.Parameters.AddWithValue("@G_Qualification", eqb.GQualification);
                    cmd.Parameters.AddWithValue("@G_Occupation", eqb.GOccupation);
                    cmd.Parameters.AddWithValue("@Gur_Mobile", eqb.GuardianMobile);
                    cmd.Parameters.AddWithValue("@Gur_Email", eqb.GuardianEmail);
                    cmd.Parameters.AddWithValue("@Per_Address", eqb.PAddress);
                    cmd.Parameters.AddWithValue("@Per_Post", eqb.PPost);
                    cmd.Parameters.AddWithValue("@Per_Pincode", eqb.PPincode);
                    cmd.Parameters.AddWithValue("@Per_City", eqb.PCity);
                    cmd.Parameters.AddWithValue("@Per_State", eqb.PState);
                    cmd.Parameters.AddWithValue("@Per_Country", eqb.PCountry);
                    cmd.Parameters.AddWithValue("@Per_Thana", eqb.PThana);
                    cmd.Parameters.AddWithValue("@Per_Tahsil", eqb.PTahsil);
                    cmd.Parameters.AddWithValue("@Cor_Address", eqb.CAddress);
                    cmd.Parameters.AddWithValue("@Cor_Post", eqb.CPost);
                    cmd.Parameters.AddWithValue("@Cor_Pincode", eqb.CPincode);
                    cmd.Parameters.AddWithValue("@Cor_City", eqb.CCity);
                    cmd.Parameters.AddWithValue("@Cor_State", eqb.CState);
                    cmd.Parameters.AddWithValue("@Cor_Country", eqb.CCountry);
                    cmd.Parameters.AddWithValue("@Cor_Thana", eqb.CThana);
                    cmd.Parameters.AddWithValue("@Cor_Tahsil", eqb.CTahsil);

                    //cmd.Parameters.AddWithValue("@AccountNo", eqb.BankACNumber);
                    //cmd.Parameters.AddWithValue("@AccountName", eqb.BankACName);
                    //cmd.Parameters.AddWithValue("@IFSC_Code", eqb.IFSCCode);
                    //cmd.Parameters.AddWithValue("@SchoolName", eqb.LSchoolName);
                    //cmd.Parameters.AddWithValue("@SchoolAddress", eqb.LAddress);
                    //cmd.Parameters.AddWithValue("@LastClass", eqb.LastClass);
                    //cmd.Parameters.AddWithValue("@Year", eqb.Year);
                    //cmd.Parameters.AddWithValue("@MaxMark", eqb.MaxMark);
                    //cmd.Parameters.AddWithValue("@PassMark", eqb.PassMark);
                    //cmd.Parameters.AddWithValue("@Percentage", eqb.Percentage);
                    //cmd.Parameters.AddWithValue("@Board", eqb.Board);
                    DataTable LastSchoolTable = new DataTable();
                    LastSchoolTable.Columns.Add("LSchoolName");
                    LastSchoolTable.Columns.Add("LAddress");
                    LastSchoolTable.Columns.Add("LastClassName");
                    LastSchoolTable.Columns.Add("Year");
                    LastSchoolTable.Columns.Add("MaxMark");
                    LastSchoolTable.Columns.Add("PassMark");
                    LastSchoolTable.Columns.Add("Percentage");
                    LastSchoolTable.Columns.Add("BoardName");
                    LastSchoolTable.Columns.Add("EnteredBy");
                    var charSeparator1 = ",";
                    string[] LastSchoolDetails = { };
                    if (!string.IsNullOrEmpty(eqb.LastSchoolDetails) && eqb.LastSchoolDetails != "0")
                    {
                        LastSchoolDetails = eqb.LastSchoolDetails.Split(charSeparator1, StringSplitOptions.RemoveEmptyEntries);
                    }

                    foreach (var item in LastSchoolDetails)
                    {
                        var split = "##";
                        var studDet = item.Split(split, StringSplitOptions.RemoveEmptyEntries);
                        DataRow dr = LastSchoolTable.NewRow();
                        dr["LSchoolName"] = studDet[0];
                        dr["LAddress"] = studDet[1];
                        dr["LastClassName"] = studDet[2];
                        dr["Year"] = studDet[3];
                        dr["MaxMark"] = studDet[4];
                        dr["PassMark"] = studDet[5];
                        dr["Percentage"] = studDet[6];
                        dr["BoardName"] = studDet[7];

                        dr["EnteredBy"] = userid;
                        LastSchoolTable.Rows.Add(dr);
                    }

                    // Simplified form: single-entry Previous School (PrevSchoolName/PrevClass)
                    if (LastSchoolTable.Rows.Count == 0 &&
                        (!string.IsNullOrEmpty(eqb.PrevSchoolName) || !string.IsNullOrEmpty(eqb.PrevClass)))
                    {
                        DataRow dr = LastSchoolTable.NewRow();
                        dr["LSchoolName"] = eqb.PrevSchoolName;
                        dr["LAddress"] = "";
                        dr["LastClassName"] = eqb.PrevClass;
                        // Year/MaxMark/PassMark/Percentage are numeric columns in LastSchoolData — leave NULL
                        dr["Year"] = DBNull.Value;
                        dr["MaxMark"] = DBNull.Value;
                        dr["PassMark"] = DBNull.Value;
                        dr["Percentage"] = DBNull.Value;
                        dr["BoardName"] = "";
                        dr["EnteredBy"] = userid;
                        LastSchoolTable.Rows.Add(dr);
                    }
                    cmd.Parameters.AddWithValue("@LastSchoolTable", LastSchoolTable);
                    //cmd.Parameters.AddWithValue("@AddmissionDate", eqb.AdmissionDate);
                    cmd.Parameters.AddWithValue("@Class", eqb.AClass);
                    cmd.Parameters.AddWithValue("@Stream", eqb.AStream);
                    cmd.Parameters.AddWithValue("@Session", eqb.SessionId);
                    cmd.Parameters.AddWithValue("@AdmCategory", eqb.AdmissionCategory);
                    cmd.Parameters.AddWithValue("@TransportFacility", eqb.Transport);
                    //cmd.Parameters.AddWithValue("@SiblingName", eqb.SiblingName);
                    //cmd.Parameters.AddWithValue("@SiblingClass", eqb.SClass);
                    //cmd.Parameters.AddWithValue("@Relation", eqb.SRelation);
                    DataTable SiblingTable = new DataTable();
                    SiblingTable.Columns.Add("SiblingName");
                    SiblingTable.Columns.Add("SClassName");
                    SiblingTable.Columns.Add("SRelationName");
                    SiblingTable.Columns.Add("EnteredBy");
                    var charSeparator = ",";
                    string[] siblingDetails = { };
                    if (!string.IsNullOrEmpty(eqb.siblingID) && eqb.siblingID != "0")
                    {
                        siblingDetails = eqb.siblingID.Split(charSeparator, StringSplitOptions.RemoveEmptyEntries);
                    }
                    foreach (var item in siblingDetails)
                    {
                        var split = "##";
                        var studDet = item.Split(split, StringSplitOptions.RemoveEmptyEntries);
                        DataRow dr = SiblingTable.NewRow();
                        dr["SiblingName"] = studDet[0];
                        dr["SClassName"] = studDet[1];
                        dr["SRelationName"] = studDet[2];
                        dr["EnteredBy"] = userid;
                        SiblingTable.Rows.Add(dr);
                    }
                    cmd.Parameters.AddWithValue("@SiblingTable", SiblingTable);

                    cmd.Parameters.AddWithValue("@RTE_Student", eqb.RTEStudent);
                    cmd.Parameters.AddWithValue("@RTE_Student_Base", eqb.RTEStudentBase);
                    cmd.Parameters.AddWithValue("@RTE_CertificateNO", eqb.CertificateNo);
                    cmd.Parameters.AddWithValue("@EnteredBy", userid);
                    cmd.Parameters.AddWithValue("@optMode", mode);

                    cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                    cmd.Parameters.Add("@Result", SqlDbType.Int);


                    cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                    cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();

                    ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
                }
                catch (Exception e)
                {
                    msgOutCaller = "";
                    ResultCaller = -1;
                }
            }



        }

        public void RegReceiptMaster(RegFees eqb, string userid, out int ResultCaller, out string msgOutCaller, string mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Reg_Id", eqb.Reg_Id);
                cmd.Parameters.AddWithValue("@F_ContactNo", eqb.F_ContactNo);
                cmd.Parameters.AddWithValue("@StudentName", eqb.StudentName);
                cmd.Parameters.AddWithValue("@Class", eqb.AClass);
                cmd.Parameters.AddWithValue("@FatherName", eqb.FatherName);
                cmd.Parameters.AddWithValue("@MinAmount", eqb.MinAmnt);
                cmd.Parameters.AddWithValue("@AmountRecived", eqb.AmntReceived);
                cmd.Parameters.AddWithValue("@PaymentMode", eqb.PaymentMode);
                cmd.Parameters.AddWithValue("@Remarks", eqb.Remark);
                cmd.Parameters.AddWithValue("@TranxID", eqb.TrnaxID);
                cmd.Parameters.AddWithValue("@OtherDetails", (object)eqb.OtherDetails ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@EnteredBy", userid);
                cmd.Parameters.AddWithValue("@optMode", mode);

                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);


                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();

                ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
        }

        public void RegAdvancedReceiptMaster(RegAdvFees eqb, string userid, out int ResultCaller, out string msgOutCaller, string mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Reg_Id", eqb.Reg_Id);
                cmd.Parameters.AddWithValue("@F_ContactNo", eqb.F_ContactNo);
                cmd.Parameters.AddWithValue("@StudentName", eqb.StudentName);
                cmd.Parameters.AddWithValue("@Class", eqb.AClass);
                cmd.Parameters.AddWithValue("@FatherName", eqb.FatherName);
                cmd.Parameters.AddWithValue("@AmountRecived", eqb.AmntReceived);
                cmd.Parameters.AddWithValue("@PaymentMode", eqb.PaymentMode);
                cmd.Parameters.AddWithValue("@Remarks", eqb.Remark);
                cmd.Parameters.AddWithValue("@TranxID", eqb.TrnaxID);

                cmd.Parameters.AddWithValue("@EnteredBy", userid);
                cmd.Parameters.AddWithValue("@optMode", mode);

                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);


                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();

                ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
        }


        public DataSet loadRegistrationData(int id)
        {
            DataSet dt = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@optMode", "getRegistrationData");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {

            }
            return dt;
        }

        public int DeleteRegistration(int id, int schoolId)
        {
            int result = -1;
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE RegistrationDetails SET IsActive = 0 WHERE RegistrationID = @Id AND SchoolID = @SchoolID", con);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    con.Open();
                    result = cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                result = -1;
            }
            return result;
        }

        public DataTable GetRegFeesStatus(int schoolId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT r.RegistrationID,
                            CASE WHEN EXISTS(
                                SELECT 1 FROM RegistrationFees rf
                                WHERE rf.Reg_Id = r.RegistrationID
                                AND ISNULL(rf.IsDelete, 0) != 1
                                AND ISNULL(rf.AmntReceived, 0) > 0
                            ) THEN 'Yes' ELSE 'No' END AS FeesPaid,
                            ISNULL((SELECT SUM(rf.AmntReceived) FROM RegistrationFees rf WHERE rf.Reg_Id = r.RegistrationID AND ISNULL(rf.IsDelete,0) != 1), 0) AS FeesAmount
                        FROM RegistrationDetails r
                        WHERE r.SchoolID = @SchoolID AND r.IsActive = 1", con);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {
            }
            return dt;
        }

        public DataTable loadRegistrationConfirm(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@optMode", "loadRegConfirmData");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {

            }
            return dt;
        }

        public DataTable RegDocumentDownload(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@optMode", "RegDocumentDownload");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {

            }
            return dt;
        }

        public DataTable getRegStatusData(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@optMode", "getRegStatusData");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {

            }
            return dt;
        }
        public DataTable getRegDocumentUpload(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@optMode", "getRegDocumentUpload");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {

            }
            return dt;
        }

        public DataTable getRegData(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@optMode", "getReg");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {

            }
            return dt;
        }
        public DataSet loadRegistration(string userid, int SchoolId, string selectedColumns)
        {
            DataSet dt = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SchoolID", SchoolId);
                    cmd.Parameters.AddWithValue("@userid", userid);
                    cmd.Parameters.AddWithValue("@selectedColumns", selectedColumns);
                    cmd.Parameters.AddWithValue("@optMode", "loadRegistrationData");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {

            }
            return dt;
        }
        public DataTable loadRegStatus()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "LoadStatus");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {

            }
            return dt;
        }
        public DataTable loadFollowUpFRegistration(int SchoolID)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT e.RegistrationID AS ID,
                               efu.RegistrationNumber AS RegistrationNo,
                               efu.StudentName,
                               COALESCE(efu.F_ContactNo, p.F_ContactNo, stu.Stu_Mobile, '') AS Stu_Mobile,
                               efu.DOB AS SDOB,
                               SessionName,
                               StreamName,
                               ClassName,
                               efu.FollowDate,
                               a.UserName AS AssignTo,
                               Purpose,
                               CONCAT(efu.Date, ' ', efu.Time) AS SNCDate
                        FROM RegistrationFollowUp efu
                        LEFT JOIN RegistrationDetails e ON efu.RegID = e.RegistrationID
                        LEFT JOIN StudentDetails stu ON e.RegistrationID = stu.RegID
                        LEFT JOIN ParentDetails p ON stu.ParentID = p.ParentID
                        LEFT JOIN SessionMaster session ON session.SessionID = e.Session
                        LEFT JOIN Stream stream ON stream.streamId = e.Stream
                        LEFT JOIN Class class ON class.classId = e.Class
                        LEFT JOIN AspNetUsers a ON a.ID = efu.AssignTo
                        WHERE e.schoolid = @SchoolID AND e.IsActive = 1
                    ", con);
                    cmd.Parameters.AddWithValue("@SchoolID", SchoolID);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {

            }
            return dt;
        }
        public DataTable loadRegReceipt(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@optMode", "loadregdata");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {

            }
            return dt;
        }

        public DataTable loadRegAdvReceipt(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@optMode", "loadregAdvdata");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {

            }
            return dt;
        }
        public DataTable loadRegFollowUpGrid(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@optMode", "gridRegFollowUp");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {

            }
            return dt;
        }
        public int SaveRegStatus(int Reg_status, int ID, string Reg_Remarks)
        {
            int Result;
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Id", ID);
                    cmd.Parameters.AddWithValue("@Status", Reg_status);
                    cmd.Parameters.AddWithValue("@Remark", Reg_Remarks);
                    cmd.Parameters.AddWithValue("@optMode", "SaveRegStatus");
                    SqlParameter outputParam = cmd.Parameters.Add("@result", SqlDbType.Int);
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

        public int RegConfirmData(int ID, string RAdmissionNo, string RAdmissionRemark, int SchoolID)
        {
            int Result;
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Admission_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Id", ID);
                    cmd.Parameters.AddWithValue("@AdmissionNo", RAdmissionNo);
                    cmd.Parameters.AddWithValue("@Remark", RAdmissionRemark);
                    cmd.Parameters.AddWithValue("@SchoolId", SchoolID);
                    cmd.Parameters.AddWithValue("@optMode", "copyRegdata");
                    SqlParameter outputParam = cmd.Parameters.Add("@result", SqlDbType.Int);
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
        public RegFees getRegFees(int id)
        {
            RegFees detail = new RegFees();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "getRegFees");
                    cmd.Parameters.AddWithValue("@Id", id);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            detail.Reg_Id = Convert.ToString(row["ID"]);
                            detail.RegistrationNo = Convert.ToString(row["RegistrationNumber"]);
                            detail.F_ContactNo = Convert.ToString(row["F_ContactNo"]);
                            detail.StudentName = Convert.ToString(row["StudentName"]);
                            detail.AClass = Convert.ToString(row["ClassName"]);
                            detail.FatherName = Convert.ToString(row["FatherName"]);
                            detail.MinAmnt = Convert.ToDouble(row["RegistrationFees"]);
                            detail.Unpaid = Convert.ToDouble(row["unpaid"]);
                            detail.Paid = Convert.ToDouble(row["paid"]);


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
        public RegAdvFees getRegAdvFees(int id)
        {
            RegAdvFees detail = new RegAdvFees();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "getRegAdvFees");
                    cmd.Parameters.AddWithValue("@Id", id);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            detail.Reg_Id = Convert.ToString(row["ID"]);
                            detail.RegistrationNo = Convert.ToString(row["RegistrationNumber"]);
                            detail.F_ContactNo = Convert.ToString(row["F_ContactNo"]);
                            detail.StudentName = Convert.ToString(row["StudentName"]);
                            detail.AClass = Convert.ToString(row["ClassName"]);
                            detail.FatherName = Convert.ToString(row["FatherName"]);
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
        public RegistrationFormDownload DownloadRegPDFform(int id)
        {
            RegistrationFormDownload detail = new RegistrationFormDownload();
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
        public RegFollowUp RegFollowUp(int id)
        {
            RegFollowUp detail = new RegFollowUp();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "getFollowupReg");
                    cmd.Parameters.AddWithValue("@ID", id);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            detail.RegID = Convert.ToInt32(row["ID"]);
                            detail.RegNo = Convert.ToString(row["RegistrationNumber"]);
                            // detail.RegType = Convert.ToString(row["Type"]);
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

        public RegDocumentShow RegDocumentShow(int id)
        {
            RegDocumentShow detail = new RegDocumentShow();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "getFollowupReg");
                    cmd.Parameters.AddWithValue("@ID", id);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            detail.RegID = Convert.ToInt32(row["ID"]);
                            detail.RegNo = Convert.ToString(row["RegistrationNumber"]);
                            // detail.RegType = Convert.ToString(row["Type"]);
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
        public RegistrationFormDownload RegistrationDownload(int id)
        {
            RegistrationFormDownload detail = new RegistrationFormDownload();
            List<DownloadLastSchoolDetails> DownloadlastSchoolDetails = new List<DownloadLastSchoolDetails>();
            List<DownloadSiblingDetails> DownloadsiblingDetails = new List<DownloadSiblingDetails>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {

                    DataSet regDownload = new DataSet();
                    DataTable registrationTable = new DataTable();
                    DataTable lastSchoolTable = new DataTable();
                    DataTable siblingTable = new DataTable();
                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "getRegistrationdownloadData");
                    cmd.Parameters.AddWithValue("@ID", id);
                    con.Open();
                    //SqlDataReader row = cmd.ExecuteReader();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(regDownload);
                    //con.Close();
                    registrationTable = regDownload.Tables[0];
                    lastSchoolTable = regDownload.Tables[1];
                    siblingTable = regDownload.Tables[2];

                    if (regDownload.Tables.Count > 0)
                    {
                        if (registrationTable.Rows.Count > 0)
                        {

                            foreach (DataRow row in registrationTable.Rows)
                            {
                                detail.SchoolLogo = Convert.ToString(row["schoolLogo"]);
                                detail.Id = Convert.ToInt32(row["ID"]);
                                detail.RegistrationNumber = Convert.ToString(row["RegistrationNumber"]);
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
                                //detail.AdmissionDate = Convert.ToString(row["AddmissionDate"]);
                                detail.ASession = Convert.ToString(row["SessionName"]);
                                detail.AStream = Convert.ToString(row["StreamName"]);
                                detail.AClass = Convert.ToString(row["ClassName"]);
                                detail.ACategory = Convert.ToString(row["ACategoryName"]);
                                detail.ATransportFacility = Convert.ToBoolean(row["TransportFacility"]);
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
                                //detail.BankACNumber = Convert.ToString(row["AccountNo"]);
                                //detail.BankACName = Convert.ToString(row["AccountName"]);
                                //detail.IFSCCode = Convert.ToString(row["IFSC_Code"]);
                                //detail.LSchoolName = Convert.ToString(row["SchoolName"]);
                                //detail.LAddress = Convert.ToString(row["SchoolAddress"]);
                                //detail.LastClass = Convert.ToString(row["LastClass"]);
                                //detail.Year = Convert.ToString(row["Year"]);
                                //detail.MaxMark = Convert.ToString(row["MaxMark"]);
                                //detail.PassMark = Convert.ToString(row["PassMark"]);
                                //detail.Percentage = Convert.ToString(row["Percentage"]);
                                //detail.Board = Convert.ToString(row["Board"]);
                                //detail.SiblingName = Convert.ToString(row["SiblingName"]);
                                //detail.SClass = Convert.ToString(row["SiblingClass"]);
                                //detail.SRelation = Convert.ToString(row["Relation"]);
                                detail.RTEStudent = Convert.ToBoolean(row["RTE_Student"]);
                                detail.RTEStudentBase = Convert.ToString(row["RTE_Student_Base"]);
                                detail.CertificateNo = Convert.ToString(row["RTE_CertificateNO"]);
                            }

                        }

                        if (lastSchoolTable.Rows.Count > 0)
                        {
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

                        }
                        detail.DownloadLastSchoolDetails = DownloadlastSchoolDetails;

                        if (siblingTable.Rows.Count > 0)
                        {
                            foreach (DataRow rowS in siblingTable.Rows)
                            {
                                DownloadSiblingDetails siblingDetails = new DownloadSiblingDetails();
                                siblingDetails.SiblingName = Convert.ToString(rowS["SiblingName"]);
                                siblingDetails.SClass = Convert.ToString(rowS["SClassName"]);
                                siblingDetails.SRelation = Convert.ToString(rowS["SRelationName"]);
                                DownloadsiblingDetails.Add(siblingDetails);
                            }
                        }

                        detail.DownloadSiblingDetails = DownloadsiblingDetails;

                        // con.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                return detail;
            }
            return detail;
        }
        public DataSet RegFilter(int FSession, int FStream, int Fclass, int FAdmissionCategory, string startDate, string endDate, string FRegType, int SchoolID, string userid, string selectedColumns)
        {
            DataSet dt = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SchoolID", SchoolID);
                    cmd.Parameters.AddWithValue("@Session", FSession);
                    cmd.Parameters.AddWithValue("@Stream", FStream);
                    cmd.Parameters.AddWithValue("@class", Fclass);
                    cmd.Parameters.AddWithValue("@userid", userid);
                    cmd.Parameters.AddWithValue("@selectedColumns", selectedColumns);
                    cmd.Parameters.AddWithValue("@AdmCategory", FAdmissionCategory);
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
                    cmd.Parameters.AddWithValue("@Type", FRegType);
                    cmd.Parameters.AddWithValue("@optMode", "RegFilter");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {

            }
            return dt;
        }
        public DataTable FilterFollowupReg(int Fclass, int FStream, string startDate, string endDate, int SchoolID)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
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
                    // cmd.Parameters.AddWithValue("@StartDate", Convert.ToDateTime(startDate == null ? "01/01/1990" : startDate, ci).Date);
                    //cmd.Parameters.AddWithValue("@EndDate", Convert.ToDateTime(endDate == null ? "01/01/1990" : endDate, ci).Date);
                    cmd.Parameters.AddWithValue("@optMode", "RegFollowUpFilter");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {

            }
            return dt;
        }
        public void CancelRegReceipt(int id, string userid, string Mode, out int ResultCaller, out string msgOutCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@EnteredBy", userid);

                cmd.Parameters.AddWithValue("@optMode", Mode);
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();
                ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
        }

        

        public int saveAction(int id, string mode)
        {
            int Result;
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@optMode", mode);
                    SqlParameter outputParam = cmd.Parameters.Add("@result", SqlDbType.Int);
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

        public void SaveDocumentUpload(StudentDocument model,int documentId,string fileName,string filePath, string folderPath, string FolderFilePath, string userid,string mode, out int ResultCaller, out string msgOutCaller)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Registration_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Reg_Id", model.RegistrationId);
                    cmd.Parameters.AddWithValue("@StudentID", model.StudentId);
                    cmd.Parameters.AddWithValue("@AdmissionID", model.AdmissionID);
                    cmd.Parameters.AddWithValue("@DocumentID", documentId);
                    cmd.Parameters.AddWithValue("@FileName", fileName);
                    cmd.Parameters.AddWithValue("@FilePath", filePath);

                    cmd.Parameters.AddWithValue("@folderPath", folderPath);
                    cmd.Parameters.AddWithValue("@FolderFilePath", FolderFilePath);

                    cmd.Parameters.AddWithValue("@EnteredBy", userid);
                    cmd.Parameters.AddWithValue("@optMode", mode);

                    cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                    cmd.Parameters.Add("@result", SqlDbType.Int);


                    cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                    cmd.Parameters["@result"].Direction = ParameterDirection.Output;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();

                    ResultCaller = Convert.ToInt32(cmd.Parameters["@result"].Value);
                }

            }
            catch (Exception ex)
            {
                ResultCaller = 0;
                msgOutCaller = "";
            }
        }



// public decimal GetClassWiseFees(int classId, int sessionId, int admCategoryId, int schoolId)
// {
//     decimal fee = 0;
//     try
//     {
//         using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//         {
//             SqlCommand cmd = new SqlCommand("Registration_Crud", con);
//             cmd.CommandType = CommandType.StoredProcedure;
//             cmd.Parameters.AddWithValue("@optMode", "getClassWiseFees");
//             cmd.Parameters.AddWithValue("@Class", classId);
//             cmd.Parameters.AddWithValue("@Session", sessionId);
//             cmd.Parameters.AddWithValue("@AdmCategory", admCategoryId);
//             cmd.Parameters.AddWithValue("@SchoolID", schoolId);
//             con.Open();
//             var result = cmd.ExecuteScalar();
//             if (result != null && result != DBNull.Value)
//                 fee = Convert.ToDecimal(result);
//             con.Close();
//         }
//     }
//     catch (Exception ex) { }
//     return fee;
// }



public decimal GetClassWiseFees(int classId, int sessionId, int streamId, int schoolId)
{
    decimal fee = 0;
    try
    {
        using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
        {
            SqlCommand cmd = new SqlCommand("Registration_Crud", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@optMode", "getClassWiseFees");
            cmd.Parameters.AddWithValue("@Class", classId.ToString());
            cmd.Parameters.AddWithValue("@Session", sessionId.ToString());
            cmd.Parameters.AddWithValue("@Stream", streamId.ToString());
            cmd.Parameters.AddWithValue("@SchoolID", schoolId);
            con.Open();
            var result = cmd.ExecuteScalar();
            if (result != null && result != DBNull.Value)
                fee = Convert.ToDecimal(result);
            con.Close();
        }
    }
    catch (Exception ex) { }
    return fee;
}
// public DataTable loadPaymentMode()
// {
//     DataTable dt = new DataTable();
//     try
//     {
//         using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//         {
//             SqlCommand cmd = new SqlCommand("SELECT ID, PaymentType FROM PaymentMode", con);
//             con.Open();
//             SqlDataAdapter da = new SqlDataAdapter(cmd);
//             da.Fill(dt);
//             con.Close();
//         }
//     }
//     catch (Exception ex) { }
//     return dt;
// }


public DataTable loadPaymentMode()
{
    DataTable dt = new DataTable();
    try
    {
        using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
        {
            SqlCommand cmd = new SqlCommand("SELECT ID, PaymentType FROM PaymentMode", con);
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            con.Close();
        }
    }
    catch (Exception ex) { }
    return dt;
}

    public DataTable GetRegClassWiseFees(int classId, int schoolId)
    {
        DataTable dt = new DataTable();
        try
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand(@"
                    SELECT d.FeeTypeId, fh.HeadName AS FeeTypeName, SUM(d.Amount) AS TotalAmount
                    FROM Fees_FeeStructureWizardDetail d
                    INNER JOIN Tbl_FeeHeadDetails fh ON fh.HeadId = d.FeeTypeId
                    WHERE d.IsDeleted = 0 AND d.IsActive = 1
                      AND d.ClassId = @classId
                      AND d.SchoolId = @schoolId
                      AND (fh.HeadName LIKE '%reg%' OR fh.HeadName LIKE '%Registration%')
                    GROUP BY d.FeeTypeId, fh.HeadName
                    ORDER BY fh.HeadName
                ", con);
                cmd.Parameters.AddWithValue("@classId", classId);
                cmd.Parameters.AddWithValue("@schoolId", schoolId);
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
        // Class-wise registration fee master (Admin / Super Admin).
        // One registration fee per class and session; the registration
        // form and the fee receipt read the amount from here. When a
        // class was never configured the fee-structure "Registration"
        // head is used, so existing schools keep working.
        // ============================================================

        public DataTable GetRegistrationFeeClassList(int schoolId, int sessionId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT c.classId AS ClassID,
                               ISNULL(c.ClassName, '') AS ClassName,
                               ISNULL(m.Amount, 0) AS Amount,
                               CASE WHEN m.RegistrationFeeClassID IS NULL THEN 0 ELSE 1 END AS IsConfigured,
                               ISNULL((SELECT SUM(d.Amount)
                                       FROM Fees_FeeStructureWizardDetail d
                                       INNER JOIN Tbl_FeeHeadDetails fh ON fh.HeadId = d.FeeTypeId
                                       WHERE d.IsDeleted = 0 AND d.IsActive = 1
                                         AND d.SchoolId = @schoolId AND d.ClassId = c.classId
                                         AND d.AcademicSessionId = @sessionId
                                         AND fh.HeadName LIKE '%reg%'), 0) AS FeeStructureAmount
                        FROM Class c
                        LEFT JOIN RegistrationFeeClassMaster m
                               ON m.ClassID = c.classId
                              AND m.SchoolID = @schoolId
                              AND m.SessionID = @sessionId
                              AND m.IsActive = 1
                        WHERE c.SchoolID = @schoolId OR c.SchoolID IS NULL
                        ORDER BY ISNULL(c.OrderNo, 0), c.classId
                    ", con);
                    cmd.Parameters.AddWithValue("@schoolId", schoolId);
                    cmd.Parameters.AddWithValue("@sessionId", sessionId);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        public int SaveRegistrationFeeClass(int schoolId, int sessionId, int classId, decimal amount, string user)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        IF EXISTS (SELECT 1 FROM RegistrationFeeClassMaster
                                   WHERE SchoolID = @schoolId AND SessionID = @sessionId AND ClassID = @classId)
                        BEGIN
                            UPDATE RegistrationFeeClassMaster
                               SET Amount = @amount, IsActive = 1,
                                   UpdatedBy = @user, UpdatedDate = GETDATE()
                             WHERE SchoolID = @schoolId AND SessionID = @sessionId AND ClassID = @classId;
                        END
                        ELSE
                        BEGIN
                            INSERT INTO RegistrationFeeClassMaster
                                (SchoolID, SessionID, ClassID, Amount, IsActive, EnteredBy, EnteredDate)
                            VALUES (@schoolId, @sessionId, @classId, @amount, 1, @user, GETDATE());
                        END
                    ", con);
                    cmd.Parameters.AddWithValue("@schoolId", schoolId);
                    cmd.Parameters.AddWithValue("@sessionId", sessionId);
                    cmd.Parameters.AddWithValue("@classId", classId);
                    cmd.Parameters.AddWithValue("@amount", amount);
                    cmd.Parameters.AddWithValue("@user", (object)user ?? DBNull.Value);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                    return 1;
                }
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        // Amount maintained by the admin for this class/session, null when the
        // class was never configured (an explicit 0 is a valid amount).
        public decimal? GetClassRegistrationFee(int schoolId, int sessionId, int classId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT TOP 1 Amount FROM RegistrationFeeClassMaster
                         WHERE SchoolID = @schoolId AND SessionID = @sessionId
                           AND ClassID = @classId AND IsActive = 1
                    ", con);
                    cmd.Parameters.AddWithValue("@schoolId", schoolId);
                    cmd.Parameters.AddWithValue("@sessionId", sessionId);
                    cmd.Parameters.AddWithValue("@classId", classId);
                    con.Open();
                    object value = cmd.ExecuteScalar();
                    con.Close();
                    if (value == null || value == DBNull.Value) return null;
                    return Convert.ToDecimal(value);
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        // Fallback: registration heads from the fee structure wizard.
        public decimal GetFeeStructureRegistrationFee(int schoolId, int sessionId, int classId)
        {
            decimal fee = 0;
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT ISNULL(SUM(d.Amount), 0)
                        FROM Fees_FeeStructureWizardDetail d
                        INNER JOIN Tbl_FeeHeadDetails fh ON fh.HeadId = d.FeeTypeId
                        WHERE d.IsDeleted = 0 AND d.IsActive = 1
                          AND d.SchoolId = @schoolId AND d.ClassId = @classId
                          AND d.AcademicSessionId = @sessionId
                          AND fh.HeadName LIKE '%reg%'
                    ", con);
                    cmd.Parameters.AddWithValue("@schoolId", schoolId);
                    cmd.Parameters.AddWithValue("@sessionId", sessionId);
                    cmd.Parameters.AddWithValue("@classId", classId);
                    con.Open();
                    object value = cmd.ExecuteScalar();
                    con.Close();
                    if (value != null && value != DBNull.Value) fee = Convert.ToDecimal(value);
                }
            }
            catch (Exception ex) { }
            return fee;
        }

        public decimal ResolveRegistrationFee(int schoolId, int sessionId, int classId)
        {
            decimal? configured = GetClassRegistrationFee(schoolId, sessionId, classId);
            if (configured.HasValue) return configured.Value;
            return GetFeeStructureRegistrationFee(schoolId, sessionId, classId);
        }

        // Enquiry discount attached to a registration (through its EnqID).
        public DataTable GetRegistrationDiscount(int regId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT ISNULL(r.EnqID, 0) AS EnqID,
                               ISNULL(r.Class, 0) AS ClassID,
                               ISNULL(r.Session, 0) AS SessionID,
                               ISNULL(r.SchoolID, 0) AS SchoolID,
                               ISNULL(d.AllowDiscount, 0) AS AllowDiscount,
                               ISNULL(d.DiscountAmount, 0) AS DiscountAmount,
                               ISNULL(NULLIF(d.Status, ''), 'None') AS Status
                        FROM RegistrationDetails r
                        LEFT JOIN Enquiry_Discount d ON d.EnquiryID = r.EnqID AND d.SchoolID = r.SchoolID
                        WHERE r.RegistrationID = @regId
                    ", con);
                    cmd.Parameters.AddWithValue("@regId", regId);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        public decimal GetRegistrationPaidAmount(int regId)
        {
            decimal paid = 0;
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT ISNULL(SUM(AmntReceived), 0) FROM RegistrationFees
                         WHERE Reg_Id = @regId AND ISNULL(IsDelete, 0) != 1
                    ", con);
                    cmd.Parameters.AddWithValue("@regId", regId);
                    con.Open();
                    object value = cmd.ExecuteScalar();
                    con.Close();
                    if (value != null && value != DBNull.Value) paid = Convert.ToDecimal(value);
                }
            }
            catch (Exception ex) { }
            return paid;
        }

        public bool HasAdmissionForRegistration(int regId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("SELECT COUNT(1) FROM AdmissionDetails WHERE RegistrationID = @regId AND ISNULL(IsActive, 1) = 1", con);
                    cmd.Parameters.AddWithValue("@regId", regId);
                    con.Open();
                    object value = cmd.ExecuteScalar();
                    con.Close();
                    return value != null && value != DBNull.Value && Convert.ToInt32(value) > 0;
                }
            }
            catch (Exception ex) { return false; }
        }

        // Enquiries that can still be sent to registration (no live
        // registration yet), newest first.
        public DataTable GetShareableEnquiries(int schoolId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT TOP 500 e.EnquiryID,
                               ISNULL(e.EnquiryNo, '') AS EnquiryNo,
                               LTRIM(RTRIM(CONCAT(ISNULL(stu.FirstName, ''), ' ', ISNULL(stu.MiddleName, ''), ' ', ISNULL(stu.LastName, '')))) AS StudentName,
                               ISNULL(c.ClassName, '') AS ClassName,
                               ISNULL(s.SessionName, '') AS SessionName,
                               ISNULL(p.F_ContactNo, '') AS F_ContactNo,
                               ISNULL(stu.Stu_Mobile, '') AS Stu_Mobile
                        FROM EnquiryDetails e
                        OUTER APPLY (SELECT TOP 1 * FROM StudentDetails sd WHERE sd.EnqID = e.EnquiryID ORDER BY sd.StudentID) stu
                        LEFT JOIN ParentDetails p ON p.ParentID = stu.ParentID
                        LEFT JOIN Class c ON c.classId = e.Class
                        LEFT JOIN SessionMaster s ON s.SessionID = e.Session
                        WHERE e.SchoolID = @schoolId
                          AND ISNULL(e.IsDeleted, 0) = 0
                          AND ISNULL(e.Status, 0) <> 3
                          AND NOT EXISTS (SELECT 1 FROM RegistrationDetails r
                                          WHERE r.EnqID = e.EnquiryID AND ISNULL(r.IsActive, 1) = 1)
                        ORDER BY e.EnquiryID DESC
                    ", con);
                    cmd.Parameters.AddWithValue("@schoolId", schoolId);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        public int GetRegistrationIdByEnquiry(int enqId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT TOP 1 RegistrationID FROM RegistrationDetails
                         WHERE EnqID = @enqId AND ISNULL(IsActive, 1) = 1 AND ISNULL(Status, 0) != 3
                         ORDER BY RegistrationID DESC
                    ", con);
                    cmd.Parameters.AddWithValue("@enqId", enqId);
                    con.Open();
                    object value = cmd.ExecuteScalar();
                    con.Close();
                    if (value == null || value == DBNull.Value) return 0;
                    return Convert.ToInt32(value);
                }
            }
            catch (Exception ex) { return 0; }
        }

        public string GetAdmissionNumberForRegistration(int regId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("SELECT TOP 1 AdmissionNumber FROM AdmissionDetails WHERE RegistrationID = @regId ORDER BY AdmissionID DESC", con);
                    cmd.Parameters.AddWithValue("@regId", regId);
                    con.Open();
                    object value = cmd.ExecuteScalar();
                    con.Close();
                    return (value == null || value == DBNull.Value) ? "" : Convert.ToString(value);
                }
            }
            catch (Exception ex) { return ""; }
        }

        // Creates the admission once the registration fee (class fee minus an
        // approved enquiry discount) has been paid in full. Returns the new
        // admission number, or null when nothing was created.
        public string AutoCreateAdmissionIfFullyPaid(int regId, int schoolId, string user)
        {
            try
            {
                if (regId <= 0) return null;
                if (HasAdmissionForRegistration(regId)) return null;

                int classId = 0;
                int sessionId = 0;
                DataTable info = new DataTable();
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("SELECT ISNULL(Class, 0) AS ClassID, ISNULL(Session, 0) AS SessionID FROM RegistrationDetails WHERE RegistrationID = @regId", con);
                    cmd.Parameters.AddWithValue("@regId", regId);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(info);
                    con.Close();
                }
                if (info.Rows.Count == 0) return null;
                classId = Convert.ToInt32(info.Rows[0]["ClassID"]);
                sessionId = Convert.ToInt32(info.Rows[0]["SessionID"]);

                decimal fee = ResolveRegistrationFee(schoolId, sessionId, classId);
                decimal discount = 0;
                DataTable disc = GetRegistrationDiscount(regId);
                if (disc.Rows.Count > 0)
                {
                    bool allow = Convert.ToInt32(disc.Rows[0]["AllowDiscount"]) == 1;
                    string status = Convert.ToString(disc.Rows[0]["Status"]);
                    if (allow && string.Equals(status, "Approved", StringComparison.OrdinalIgnoreCase))
                        discount = Convert.ToDecimal(disc.Rows[0]["DiscountAmount"]);
                }

                decimal payable = fee - discount;
                if (payable < 0) payable = 0;
                if (payable <= 0) return null;
                if (GetRegistrationPaidAmount(regId) < payable) return null;

                int created = RegConfirmData(regId, "", "Auto-created when the registration fee was fully paid", schoolId);
                if (created <= 0) return null;
                return GetAdmissionNumberForRegistration(regId);
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}

