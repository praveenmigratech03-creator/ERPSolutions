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
    public class CommanBinderDAL
    {
        CultureInfo ci = new CultureInfo("en-GB");
        public IConfigurationRoot GetConnection()

        {

            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appSettings.json").Build();

            return builder;

        }
        public DataTable loadSchoolWiseSession(int? SchoolID = null)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Comman_Binder", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@schoolid", (object?)SchoolID ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Mode", "loadSchoolWiseSession");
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

        //public DataTable loadSchoolSessionWiseStream(int SchoolID,int id)
        //{
        //    DataTable dt = new DataTable();
        //    try
        //    {

        //        using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
        //        {


        //            SqlCommand cmd = new SqlCommand("Comman_Binder", con);
        //            cmd.CommandType = CommandType.StoredProcedure;

        //            cmd.Parameters.AddWithValue("@schoolid", SchoolID);
        //            cmd.Parameters.AddWithValue("@sessionId", id);
        //            cmd.Parameters.AddWithValue("@mode", "loadSchoolSessionWiseStream");
        //            con.Open();
        //            SqlDataAdapter da = new SqlDataAdapter(cmd);
        //            da.Fill(dt);
        //            con.Close();
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    return dt;
        //}
        public DataTable loadSchoolSessionWiseClass(int SchoolID, int id)
        {
            DataTable dt = new DataTable();
            try
            {

                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Comman_Binder", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@schoolid", SchoolID);
                    cmd.Parameters.AddWithValue("@sessionId", id);
                    cmd.Parameters.AddWithValue("@mode", "loadSchoolSessionWiseClass");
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

        public DataTable loadSchoolWiseClassData(int SchoolID)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    // Classes are SHARED master data — same list for every school.
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT DISTINCT classId, ClassName, ISNULL(OrderNo, 999) AS OrderNo
                        FROM Class
                        ORDER BY OrderNo, ClassName
                    ", con);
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

        //public DataTable loadStreamWiseClass(int SchoolID, int streamid,int sessionID)
        //{
        //    DataTable dt = new DataTable();
        //    try
        //    {
        //        using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
        //        {


        //            SqlCommand cmd = new SqlCommand("Comman_Binder", con);
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@StreamID", streamid);
        //            cmd.Parameters.AddWithValue("@sessionID", sessionID);
        //            cmd.Parameters.AddWithValue("@SchoolId", SchoolID);
        //            cmd.Parameters.AddWithValue("@mode", "loadSchoolStreamWiseClassData");
        //            con.Open();
        //            SqlDataAdapter da = new SqlDataAdapter(cmd);
        //            da.Fill(dt);
        //            con.Close();
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    return dt;
        //}

        public DataTable loadClassWiseStream(int SchoolID, int classId, int sessionID)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Comman_Binder", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@classId", classId);
                    cmd.Parameters.AddWithValue("@sessionID", sessionID);
                    cmd.Parameters.AddWithValue("@SchoolId", SchoolID);
                    cmd.Parameters.AddWithValue("@mode", "loadSchoolClassWiseStreamData");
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

        public DataTable loadClassWiseSection(int SchoolID, int classId, int sessionID)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    con.Open();

                    // First ensure all section names from Class exist in Section table
                    SqlCommand cmdEnsure = new SqlCommand(@"
                        INSERT INTO Section (SectionName, EnteredBy, EntryDate)
                        SELECT DISTINCT LTRIM(RTRIM(s.value)), @enteredBy, GETDATE()
                        FROM Class c
                        CROSS APPLY STRING_SPLIT(c.ClassSectionName, ',') s
                        WHERE c.classId = @classId
                          AND c.ClassSectionName IS NOT NULL
                          AND LTRIM(RTRIM(s.value)) != ''
                          AND NOT EXISTS (SELECT 1 FROM Section sec WHERE sec.SectionName = LTRIM(RTRIM(s.value)))
                    ", con);
                    cmdEnsure.Parameters.AddWithValue("@classId", classId);
                    cmdEnsure.Parameters.AddWithValue("@enteredBy", "system");
                    try { cmdEnsure.ExecuteNonQuery(); } catch { }

                    // Now return SectionID + SectionName for this class
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT sec.SectionID AS SectionID, LTRIM(RTRIM(s.value)) AS SectionName
                        FROM Class c
                        CROSS APPLY STRING_SPLIT(c.ClassSectionName, ',') s
                        INNER JOIN Section sec ON sec.SectionName = LTRIM(RTRIM(s.value))
                        WHERE c.classId = @classId
                          AND c.ClassSectionName IS NOT NULL
                          AND LTRIM(RTRIM(s.value)) != ''
                        ORDER BY s.value
                    ", con);
                    cmd.Parameters.AddWithValue("@classId", classId);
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


        public DataTable loadSchoolWiseStream(int SchoolID)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Comman_Binder", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SchoolId", SchoolID);
                    cmd.Parameters.AddWithValue("@mode", "loadSchoolWiseStream");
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
        
        public DataTable loadSchoolstreamWiseClass(int SchoolID, int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Comman_Binder", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SchoolId", SchoolID);
                    cmd.Parameters.AddWithValue("@classId", id);
                    cmd.Parameters.AddWithValue("@mode", "loadClassWiseStream");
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

        //public DataTable loadSchoolstreamWiseClass(int SchoolID,int id)
        //{
        //    DataTable dt = new DataTable();
        //    try
        //    {
        //        using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
        //        {


        //            SqlCommand cmd = new SqlCommand("Comman_Binder", con);
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@SchoolId", SchoolID);
        //            cmd.Parameters.AddWithValue("@StreamID", id);
        //            cmd.Parameters.AddWithValue("@mode", "loadStremWiseClass");
        //            con.Open();
        //            SqlDataAdapter da = new SqlDataAdapter(cmd);
        //            da.Fill(dt);
        //            con.Close();
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    return dt;
        //}



        public DataTable loadAllStudent(int SchoolID)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Comman_Binder", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SchoolId", SchoolID);
                    cmd.Parameters.AddWithValue("@mode", "loadAllStudent");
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

        public DataTable loadReasonData()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Comman_Binder", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@mode", "loadReasonMasterData");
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

        public DataTable loadRoute()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Comman_Binder", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@mode", "loadRoute");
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

        public DataTable loadStaopData(int SchoolID, int RouteID)
        {
            DataTable dt = new DataTable();
            try
            {

                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Comman_Binder", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@schoolid", SchoolID);
                    cmd.Parameters.AddWithValue("@RouteID", RouteID);
                    cmd.Parameters.AddWithValue("@mode", "loadStop");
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
        public DataTable loadSubjectData(int SchoolID)
        {
            DataTable dt = new DataTable();
            try
            {

                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Comman_Binder", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@schoolid", SchoolID);
                    cmd.Parameters.AddWithValue("@mode", "LoadSubjectForParent");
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

        public DataTable loadEmployeeType()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Comman_Binder", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@mode", "LoadEmployeeType");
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
        public DataTable loadSubjectMaster()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Comman_Binder", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@mode", "LoadSubjectMaster");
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
        public DataTable loadDocuments(int ApplicableFor)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("DocumentType_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@mode", "loadDocuments");
                    cmd.Parameters.AddWithValue("@ApplicableFor", ApplicableFor);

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

        public DataTable loadReferredByMaster(int schoolID)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Comman_Binder", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@schoolID", schoolID);
                    cmd.Parameters.AddWithValue("@mode", "loadReferredByMaster");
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

        public DataTable loadGroupMaster()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Comman_Binder", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@mode", "loadGroupMaster");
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

        public DataTable LoadStudent(int schoolID, int SessionId = 0, int ClassId = 0, int StreamId = 0, List<int> SectionId = null)
        {
            DataTable dt = new DataTable();
            try
            {
                string sectionIds = SectionId != null && SectionId.Count > 0
                        ? string.Join(",", SectionId)
                        : null;

                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Comman_Binder", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@schoolID", schoolID);
                    cmd.Parameters.AddWithValue("@SessionId", SessionId);
                    cmd.Parameters.AddWithValue("@ClassId", ClassId);
                    cmd.Parameters.AddWithValue("@StreamId", StreamId);
                    cmd.Parameters.AddWithValue("@SectionIds", sectionIds);

                    cmd.Parameters.AddWithValue("@mode", "LoadStudent");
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
