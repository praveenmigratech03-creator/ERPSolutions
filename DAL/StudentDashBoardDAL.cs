using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System;
using System.Globalization;
using System.IO;
using ERPSolutions.Models;

namespace ERPSolutions.DAL
{
    public class StudentDashBoardDAL 
    {
        CultureInfo ci = new CultureInfo("en-GB");
        public IConfigurationRoot GetConnection()
        {
            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appSettings.json").Build();
            return builder;
        }

        public DataTable loadHomeWorkData(int SchoolID,string mode="",int studentID = 0,int homeworkID = 0)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("sp_studentDetails", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SchoolID", SchoolID);
                    cmd.Parameters.AddWithValue("@studentID", studentID);

                    cmd.Parameters.AddWithValue("@ID", homeworkID);
                    cmd.Parameters.AddWithValue("@mode", mode);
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
        public int SubmitHomework(int homeworkID,string description,int studentID,string savedFiles, string Mode, out string msgOutCaller, out int ResultCaller)
        {
            try
            {
                
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("sp_studentDetails", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@homeworkID", homeworkID);
                    cmd.Parameters.AddWithValue("@Description", description);
                    cmd.Parameters.AddWithValue("@studentID", studentID);
                    cmd.Parameters.AddWithValue("@DocumentPath", savedFiles);
                    cmd.Parameters.AddWithValue("@Mode", Mode);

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
            catch (Exception EX)
            {
                ResultCaller = 0;
                msgOutCaller = "";
            }
            return ResultCaller;

        }
        public DataTable getFeesDetails(int SchoolID, string mode = "", int studentID = 0)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("sp_studentDetails", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SchoolID", SchoolID);
                    cmd.Parameters.AddWithValue("@studentID", studentID);
                    cmd.Parameters.AddWithValue("@mode", mode);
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
    }
}
