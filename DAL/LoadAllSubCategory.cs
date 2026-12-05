using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.IO;
using System;
using ERPSolutions.Models;
using System.Collections.Generic;
using System.Linq;

namespace ERPSolutions.DAL
{
    public class CommonDAL
    {
        int ResultCaller;
        string msgOutCaller;
        public IConfigurationRoot GetConnection()
        {
            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appSettings.json").Build();

            return builder;

        }

        public int SaveBloodGroup(BloodGroup Dept, string Mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("BloodGroup_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@BloodGroupID", Dept.BloodGroupID);
                cmd.Parameters.AddWithValue("@BloodGroupName", Dept.BloodGroupName);

                cmd.Parameters.AddWithValue("@EnteredBy", Dept.EnteredBy);
                cmd.Parameters.AddWithValue("@IpAddress", Dept.IpAddress);
                cmd.Parameters.AddWithValue("@McAddress", Dept.McAddress);
                cmd.Parameters.AddWithValue("@HostName", Dept.HostName);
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
            return ResultCaller;

        }
        public DataTable ListBloodGroupData()

        {
            DataTable dt = new DataTable();
            dt = ListData("BloodGroup_Crud");
            return dt;
        }

        public int SaveQualification(Qualification Qs, string Mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("Qualification_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@QualificationID", Qs.QualificationID);
                cmd.Parameters.AddWithValue("@QualificationName", Qs.QualificationName);
                cmd.Parameters.AddWithValue("@ForEmp", Qs.ForEmp);
                cmd.Parameters.AddWithValue("@EnteredBy", Qs.EnteredBy);
                cmd.Parameters.AddWithValue("@IpAddress", Qs.IpAddress);
                cmd.Parameters.AddWithValue("@McAddress", Qs.McAddress);
                cmd.Parameters.AddWithValue("@HostName", Qs.HostName);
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
            return ResultCaller;

        }
        public int SaveOccupation(Occupation oc, string Mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("Occupation_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@OccupationID", oc.OccupationID);
                cmd.Parameters.AddWithValue("@OccupationName", oc.OccupationName);
                cmd.Parameters.AddWithValue("@EnteredBy", oc.EnteredBy);
                cmd.Parameters.AddWithValue("@IpAddress", oc.IpAddress);
                cmd.Parameters.AddWithValue("@McAddress", oc.McAddress);
                cmd.Parameters.AddWithValue("@HostName", oc.HostName);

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
            return ResultCaller;

        }



        public DataTable ListQualification()
        {
            DataTable dt = new DataTable();
            try
            {
                dt = ListData("Qualification_Crud");
            }
            catch (Exception ex) { }
            return dt;
        }
        public DataTable ListData(string ProcName)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {

                    SqlCommand cmd = new SqlCommand(ProcName, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "ListData");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();

                }

            }
            catch (Exception ex) { }
            return dt;
        }
        public DataTable ListOccupation()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Occupation_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "ListData");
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



        public void SaveCategory(Category Cat, string Mode, out int result, out string message)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("Category_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CategoryID", Cat.CategoryID);
                cmd.Parameters.AddWithValue("@CategoryName", Cat.CategoryName);

                cmd.Parameters.AddWithValue("@EnteredBy", Cat.EnteredBy);
                cmd.Parameters.AddWithValue("@IpAddress", Cat.IpAddress);
                cmd.Parameters.AddWithValue("@McAddress", Cat.McAddress);
                cmd.Parameters.AddWithValue("@HostName", Cat.HostName);
                cmd.Parameters.AddWithValue("@Mode", Mode);

                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);


                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                message = cmd.Parameters["@msgOut"].Value.ToString();

                result = Convert.ToInt32(cmd.Parameters["@Result"].Value);


            }

        }
        public DataTable ListCategory()

        {
            DataTable dt = new DataTable();
            dt = ListData("Category_Crud");
            return dt;
        }


        public int SaveCountryMaster(CountryMaster country, string Mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("Country_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CountryId", country.CountryId);
                cmd.Parameters.AddWithValue("@CountryName", country.CountryName);

                cmd.Parameters.AddWithValue("@EnteredBy", country.EnteredBy);
                cmd.Parameters.AddWithValue("@IpAddress", country.IpAddress);
                cmd.Parameters.AddWithValue("@McAddress", country.McAddress);
                cmd.Parameters.AddWithValue("@HostName", country.HostName);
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
            return ResultCaller;

        }
        public DataTable ListCountry()

        {
            DataTable dt = new DataTable();
            dt = ListData("Country_Crud");
            return dt;
        }

        public int SaveStateMaster(StateMaster st, string Mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("State_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StateID", st.StateID);
                cmd.Parameters.AddWithValue("@CountryID ", st.CountryID);
                cmd.Parameters.AddWithValue("@StateName", st.StateName);

                cmd.Parameters.AddWithValue("@EnteredBy", st.EnteredBy);
                cmd.Parameters.AddWithValue("@IpAddress", st.IpAddress);
                cmd.Parameters.AddWithValue("@McAddress", st.McAddress);
                cmd.Parameters.AddWithValue("@HostName", st.HostName);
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
            return ResultCaller;

        }
        public DataTable ListState()

        {
            DataTable dt = new DataTable();
            dt = ListData("State_Crud");
            return dt;
        }

        public int SaveCityMaster(CityMaster ct, string Mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("City_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CityID", ct.CityID);
                cmd.Parameters.AddWithValue("@StateId", ct.StateId);
                cmd.Parameters.AddWithValue("@CityName", ct.CityName);

                cmd.Parameters.AddWithValue("@EnteredBy", ct.EnteredBy);
                cmd.Parameters.AddWithValue("@IpAddress", ct.IpAddress);
                cmd.Parameters.AddWithValue("@McAddress", ct.McAddress);
                cmd.Parameters.AddWithValue("@HostName", ct.HostName);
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
            return ResultCaller;

        }
        public DataTable ListCity()

        {
            DataTable dt = new DataTable();
            dt = ListData("City_Crud");
            return dt;
        }

        public int SaveDocumentType(DocumentType DType, string Mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("DocumentType_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DocumentTypeID", DType.DocumentTypeID);
                cmd.Parameters.AddWithValue("@DocumentTypeName", DType.DocumentTypeName);
                cmd.Parameters.AddWithValue("@DocumentTypeCode", DType.DocumentTypeCode);
                cmd.Parameters.AddWithValue("@ForStaff", DType.ForStaff);
                cmd.Parameters.AddWithValue("@ForStudent", DType.ForStudent);
                cmd.Parameters.AddWithValue("@EnteredBy", DType.EnteredBy);
                cmd.Parameters.AddWithValue("@IpAddress", DType.IpAddress);
                cmd.Parameters.AddWithValue("@McAddress", DType.McAddress);
                cmd.Parameters.AddWithValue("@HostName", DType.HostName);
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
            return ResultCaller;

        }

        public int SaveDocumentConfigType(DocumentConfiguration DType, string Mode)
        {
            string ids = string.Join(",", DType.DocumentTypeIds);
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("DocumentType_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DocumentConfigID", DType.DocumentConfigurationID);
                cmd.Parameters.AddWithValue("@ApplicableFor", DType.ApplicableFor);
                cmd.Parameters.AddWithValue("@AdmissionCategory", DType.AdmissionCategory);
                cmd.Parameters.AddWithValue("@EmployeeType", DType.EmployeeType);
                cmd.Parameters.AddWithValue("@RequirementType", DType.RequirementType);
                cmd.Parameters.AddWithValue("@DocumentTypeIds", ids);
                cmd.Parameters.AddWithValue("@EnteredBy", DType.EnteredBy);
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
            return ResultCaller;

        }
        public DataTable ListDocumentType()

        {
            DataTable dt = new DataTable();
            dt = ListData("DocumentType_Crud");
            return dt;
        }

        public DataTable getBloodGroupData(int id, string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("BloodGroup_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", Mode);
                    cmd.Parameters.AddWithValue("@BloodGroupID", id);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }

        }

        public void TitleMaster(Title eqb, string userid, out int ResultCaller, out string msgOutCaller, string Mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("cmspTitleMaster_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TitleID", eqb.TitleID);
                cmd.Parameters.AddWithValue("@TitleName", eqb.TitleName);
                cmd.Parameters.AddWithValue("@EnteredBy", userid);
                cmd.Parameters.AddWithValue("@IpAddress", eqb.IpAddress);
                cmd.Parameters.AddWithValue("@McAddress", eqb.McAddress);
                cmd.Parameters.AddWithValue("@HostName", eqb.HostName);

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

        public void HouseMaster(House eqb, string userid, out int ResultCaller, out string msgOutCaller, string Mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("cmspHouseMaster_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@HouseID", eqb.HouseID);
                cmd.Parameters.AddWithValue("@HouseName", eqb.HouseName);
                cmd.Parameters.AddWithValue("@EnteredBy", userid);

                cmd.Parameters.AddWithValue("@IpAddress", eqb.IpAddress);
                cmd.Parameters.AddWithValue("@McAddress", eqb.McAddress);
                cmd.Parameters.AddWithValue("@HostName", eqb.HostName);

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


        public DataTable loadTitleData()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("cmspTitleMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "getTitleData");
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

        public DataTable loadHouseData()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("cmspHouseMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "getHouseData");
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


        public void ReligionMaster(Religion eqb, string userid, out int ResultCaller, out string msgOutCaller, string Mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("cmspReligionMaster_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReligionID", eqb.ReligionID);
                cmd.Parameters.AddWithValue("@ReligionName", eqb.ReligionName);
                cmd.Parameters.AddWithValue("@EnteredBy", userid);
                cmd.Parameters.AddWithValue("@IpAddress", eqb.IpAddress);
                cmd.Parameters.AddWithValue("@McAddress", eqb.McAddress);
                cmd.Parameters.AddWithValue("@HostName", eqb.HostName);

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

        public DataTable loadReligionData()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("cmspReligionMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "getReligionData");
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


        public void SubCategoryMaster(SubCategoryMaster eqb, string userid, out int ResultCaller, out string msgOutCaller, string Mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("SubCategory_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SubcategoryId", eqb.SubCategoryID);
                cmd.Parameters.AddWithValue("@CategoryId", eqb.CategoryId);
                cmd.Parameters.AddWithValue("@SubCategoryname", eqb.SubCategoryName);
                cmd.Parameters.AddWithValue("@EntryBy", userid);
                cmd.Parameters.AddWithValue("@IpAddress", eqb.IpAddress);
                cmd.Parameters.AddWithValue("@McAddress", eqb.McAddress);
                cmd.Parameters.AddWithValue("@HostName", eqb.HostName);

                cmd.Parameters.AddWithValue("@Mode", Mode);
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
        public DataTable LoadSubCategoryData()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("SubCategory_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "loadSubCategoryData");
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

        public DataTable LoadAllSubCategory()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("SubCategory_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "loadAllSubCategoryData");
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



        public DataTable getQualification(int id, string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Qualification_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", Mode);
                    cmd.Parameters.AddWithValue("@QualificationID", id);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }

        }
        public DataTable getOccupation(int id, string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Occupation_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", Mode);
                    cmd.Parameters.AddWithValue("@OccupationID", id);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }

        }
        public DataTable getCategory(int id, string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Category_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", Mode);
                    cmd.Parameters.AddWithValue("@CategoryID", id);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }

        }

        public DataTable getCountry(int id, string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Country_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", Mode);
                    cmd.Parameters.AddWithValue("@CountryId", id);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }

        }

        public DataTable getState(int id, string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("State_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", Mode);
                    cmd.Parameters.AddWithValue("@StateID", id);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }

        }

        public DataTable getCity(int id, string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("City_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", Mode);
                    cmd.Parameters.AddWithValue("@CityID", id);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }

        }

        public void UpsertStateCity(DataTable cityTable)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("Location_BulkUpsert", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter tvp = cmd.Parameters.AddWithValue("@CityList", cityTable);
                tvp.SqlDbType = SqlDbType.Structured;

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

        }


        public DataTable getDocumentType(int id, string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("DocumentType_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", Mode);
                    cmd.Parameters.AddWithValue("@DocumentTypeID", id);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }

        }
        public DataTable ListDocumentConfigType(string Mode, int id = 0)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("DocumentType_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", Mode);
                    cmd.Parameters.AddWithValue("@DocumentConfigID", id);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }

        }
        public DataTable getReligion(int id, string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("cmspReligionMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", Mode);
                    cmd.Parameters.AddWithValue("@ReligionID", id);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }

        }

        public DataTable getTitle(int id, string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("cmspTitleMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", Mode);
                    cmd.Parameters.AddWithValue("@TitleID", id);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }

        }

        public DataTable getHouse(int id, string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("cmspHouseMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", Mode);
                    cmd.Parameters.AddWithValue("@HouseID", id);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
            return dt;

        }



        // ----------------Delete Records Of Common Module------------

        public void DeleteQualification(int id, out int ResultCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("Qualification_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@QualificationID", id);
                cmd.Parameters.AddWithValue("@Mode", "Delete");
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                //  msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();
                ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
        }
        public void DeleteOccupation(int id, out int ResultCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("Occupation_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@OccupationID", id);
                cmd.Parameters.AddWithValue("@Mode", "Delete");
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                //  msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();
                ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
        }


        public void DeleteCategory(int id, out int ResultCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("Category_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CategoryID", id);
                cmd.Parameters.AddWithValue("@Mode", "Delete");
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                //  msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();
                ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
        }

        public void DeleteCountryMaster(int id, out int ResultCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("Country_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CountryId", id);
                cmd.Parameters.AddWithValue("@Mode", "Delete");
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                //  msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();
                ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
        }

        public void DeleteSubCategory(int id, out int ResultCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("SubCategory_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@SubcategoryId", id);
                cmd.Parameters.AddWithValue("@Mode", "deleteSubCategory");
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                //  msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();
                ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
        }


        public DataTable LoadCategorydata()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@mode", "getCategory");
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
        public DataTable LoadSubCategory(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@mode", "getSubCategory");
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

        public DataTable getSubCategory(int id, string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("SubCategory_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", Mode);
                    cmd.Parameters.AddWithValue("@SubcategoryId", id);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }

        }

        public void DeleteState(int id, out int ResultCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("State_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StateID", id);
                cmd.Parameters.AddWithValue("@Mode", "Delete");
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                //  msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();
                ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
        }

        public void DeleteCity(int id, out int ResultCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("City_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CityID", id);
                cmd.Parameters.AddWithValue("@Mode", "Delete");
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                //  msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();
                ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
        }

        public void DeleteTitle(int id, out int ResultCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("cmspTitleMaster_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TitleID", id);
                cmd.Parameters.AddWithValue("@optMode", "Delete");
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                //  msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();
                ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
        }


        public void DeleteHouse(int id, out int ResultCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("cmspHouseMaster_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@HouseID", id);
                cmd.Parameters.AddWithValue("@optMode", "Delete");
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                //  msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();
                ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
        }



        public void DeleteReligon(int id, out int ResultCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("cmspReligionMaster_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ReligionID", id);
                cmd.Parameters.AddWithValue("@optMode", "Delete");
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                //  msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();
                ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
        }

        public void DeleteDocument(int id, out int ResultCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("DocumentType_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DocumentTypeID", id);
                cmd.Parameters.AddWithValue("@Mode", "Delete");
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                //  msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();
                ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
        }
        public void DeleteDocumentConfig(int id, out int ResultCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("DocumentType_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DocumentConfigID", id);
                cmd.Parameters.AddWithValue("@Mode", "DeleteDocumentConfig");
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                //  msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();
                ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
        }
        public void deleteBloodGroup(int id, out int ResultCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("BloodGroup_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@BloodGroupID", id);
                cmd.Parameters.AddWithValue("@Mode", "Delete");
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                //  msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();
                ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
        }
        //SubGroup 
        public int SaveSubGroupDetails(SubGroup obj, string action)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    using (SqlCommand cmd = new("SP_SubGroupCrud", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@SubGroupId", obj.SubGroupId);
                        cmd.Parameters.AddWithValue("@SubGroupName", obj.SubGroupName ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@SubGroupType", obj.SubGroupType);
                        cmd.Parameters.AddWithValue("@EnteredBy", obj.EnteredBy);
                        cmd.Parameters.AddWithValue("@Action", action);


                        cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                        cmd.Parameters.Add("@Result", SqlDbType.Int);
                        cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                        cmd.Parameters["@Result"].Direction = ParameterDirection.Output;

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                        msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();

                        ResultCaller = cmd.Parameters["@Result"].Value == DBNull.Value ? 0 :
                            Convert.ToInt32(cmd.Parameters["@Result"].Value);
                    }
                    return ResultCaller;
                }

            }
            catch (Exception ex)
            {
                return -1;
            }
        }


        public SubGroup GetSubGroupById(int id)
        {
            SubGroup model = new SubGroup();

            using (SqlConnection con = new SqlConnection(
                GetConnection().GetSection("ConnectionStrings")
                .GetSection("DefaultConnection").Value))
            {
                using (SqlCommand cmd = new SqlCommand("SP_SubGroupCrud", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SubGroupId", id);
                    cmd.Parameters.AddWithValue("@Action", "Edit");

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        model.SubGroupId = Convert.ToInt32(dr["SubGroupId"]);
                        model.SubGroupName = dr["SubGroupName"].ToString();
                        model.SubGroupType = dr["SubGroupType"].ToString();
                    }
                }
            }
            return model;
        }

        public List<SubGroupGrid> GetSubGroupGrid()
        {
            List<SubGroupGrid> list = new();

            using SqlConnection con = new SqlConnection(
                GetConnection().GetSection("ConnectionStrings")
                .GetSection("DefaultConnection").Value);

            using SqlCommand cmd = new SqlCommand("SP_SubGroupCrud", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SubGroupGrid");

            con.Open();
            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new SubGroupGrid
                {
                    SubGroupId = dr["SubGroupId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["SubGroupId"]),
                    SubGroupName = dr["SubGroupName"] == DBNull.Value ? "" : dr["SubGroupName"].ToString(),
                    SubGroupType = dr["SubGroupType"] == DBNull.Value ? "" : dr["SubGroupType"].ToString()

                });
            }
            return list;
        }

        public int DeleteSubGroup(int subGroupId, string userId)
        {
            using SqlConnection con = new SqlConnection(
                GetConnection().GetSection("ConnectionStrings")
                .GetSection("DefaultConnection").Value);

            using SqlCommand cmd = new SqlCommand("SP_SubGroupCrud", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SubGroupId", subGroupId);
            cmd.Parameters.AddWithValue("@EnteredBy", userId);
            cmd.Parameters.AddWithValue("@Action", "Delete");

            cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            return Convert.ToInt32(cmd.Parameters["@Result"].Value);
        }

        public int SaveTemplateDetails(Template obj, string action)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    using (SqlCommand cmd = new("SP_TemplateCrud", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@TemplateId", obj.TemplateId);
                        cmd.Parameters.AddWithValue("@TemplateName", obj.TemplateName ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@TemplateBody", obj.TemplateBody);
                        cmd.Parameters.Add("@Status", SqlDbType.Bit).Value = obj.TStatus;
                        cmd.Parameters.AddWithValue("@EnteredBy", obj.EnteredBy);
                        cmd.Parameters.AddWithValue("@Action", action);


                        cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                        cmd.Parameters.Add("@Result", SqlDbType.Int);
                        cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                        cmd.Parameters["@Result"].Direction = ParameterDirection.Output;

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                        msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();

                        ResultCaller = cmd.Parameters["@Result"].Value == DBNull.Value ? 0 :
                            Convert.ToInt32(cmd.Parameters["@Result"].Value);
                    }
                    return ResultCaller;
                }

            }
            catch (Exception ex)
            {
                return -1;
            }
        }


        public Template GetTemplateById(int id)
        {
            Template model = new Template();

            using (SqlConnection con = new SqlConnection(
                GetConnection().GetSection("ConnectionStrings")
                .GetSection("DefaultConnection").Value))
            {
                using (SqlCommand cmd = new SqlCommand("SP_TemplateCrud", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TemplateId", id);
                    cmd.Parameters.AddWithValue("@Action", "Edit");

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        model.TemplateId = Convert.ToInt32(dr["TemplateId"]);
                        model.TemplateName = dr["TemplateName"].ToString();
                        model.TemplateBody = dr["TemplateBody"].ToString();
                        model.TStatus = dr["Status"] != DBNull.Value && Convert.ToBoolean(dr["Status"]);
                    }
                }
            }
            return model;
        }

        public DataTable templateGridData()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("SP_TemplateCrud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", "TemplateGrid");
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
        public int deleteTemplate(int templateId, string userId)
        {
            using SqlConnection con = new SqlConnection(
                GetConnection().GetSection("ConnectionStrings")
                .GetSection("DefaultConnection").Value);

            using SqlCommand cmd = new SqlCommand("SP_TemplateCrud", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TemplateId", templateId);
            cmd.Parameters.AddWithValue("@EnteredBy", userId);
            cmd.Parameters.AddWithValue("@Action", "Delete");

            cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            return Convert.ToInt32(cmd.Parameters["@Result"].Value);
        }

        public DataTable GetBulkUploadMasters()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("sp_BulkUpload", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@mode", "GetBulkUploadMasters");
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

        public DataTable GetBulkUploadMastersById(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("sp_BulkUpload", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@mode", "GetBulkUploadMastersById");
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

        public DataSet CheckUploadExcel(int SchoolID,DataTable dtExcel,string mode)
        {
            DataSet ds = new DataSet();

            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("SP_UploadStudentExcel", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@SchoolID", SchoolID);
                    cmd.Parameters.AddWithValue("@StudentData", dtExcel);
                    cmd.Parameters.AddWithValue("@mode", mode);

                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                    con.Close();

                }
                catch (Exception e)
                {
                }
                return ds;
            }




        }
    }

}
