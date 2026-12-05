using ERPSolutions.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;

namespace ERPSolutions.DAL
{
    public class CommunicationDAL
    {
        CultureInfo ci = new CultureInfo("en-GB");
        public IConfigurationRoot GetConnection()

        {

            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appSettings.json").Build();

            return builder;

        }
        public List<ClassMaster> GetAllClass(string Mode)
        {
            List<ClassMaster> mlst = new List<ClassMaster>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("SP_CommunicationCRUD", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", Mode);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            ClassMaster detail = new ClassMaster();
                            detail.ClassID = Convert.ToInt32(row["ClassID"]);
                            detail.ClassName = Convert.ToString(row["ClassName"]);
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
        public List<GroupMaster> GetAllGroup(string Mode)
        {
            List<GroupMaster> mlst = new List<GroupMaster>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("SP_CommunicationCRUD", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", Mode);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            GroupMaster detail = new GroupMaster();
                            detail.GroupID = Convert.ToInt32(row["GroupID"]);
                            detail.GRoupName = Convert.ToString(row["GroupName"]);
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
        public DataTable SendSMS(SMSMaster dal)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("SP_CommunicationCRUD", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ClassIds",dal.ClassIds);
                    cmd.Parameters.AddWithValue("@GroupIds", dal.GroupIds);
                    cmd.Parameters.AddWithValue("@ParentType", dal.ParentType);
                    cmd.Parameters.AddWithValue("@Message", dal.Message);
                    cmd.Parameters.AddWithValue("@UserId", dal.UserId);
                    cmd.Parameters.AddWithValue("@SchoolID", dal.SchoolID);
                    cmd.Parameters.AddWithValue("@OptMode", dal.OptMode);
                    
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        con.Open();
                        da.Fill(dt);   
                    }
                   
                }
                return dt;
            }
            catch (Exception ex)
            {
                return null;
            }

        }
        public DataTable SendEmail(SMSMaster dal)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("SP_CommunicationCRUD", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ClassIds", dal.ClassIds);
                    cmd.Parameters.AddWithValue("@GroupIds", dal.GroupIds);
                    cmd.Parameters.AddWithValue("@ParentType", dal.ParentType);
                    cmd.Parameters.AddWithValue("@Message", dal.Message);
                    cmd.Parameters.AddWithValue("@Subject", dal.Subject);
                    cmd.Parameters.AddWithValue("@UserId", dal.UserId);
                    cmd.Parameters.AddWithValue("@SchoolID", dal.SchoolID);
                    cmd.Parameters.AddWithValue("@OptMode", dal.OptMode);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        con.Open();
                        da.Fill(dt);
                    }

                }
                return dt;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

    }
}
