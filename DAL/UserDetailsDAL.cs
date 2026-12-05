using ERPSolutions.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using System.IO;

namespace ERPSolutions.DAL
{
    public class UserDetailsDAL
    {
        public IConfigurationRoot GetConnection()

        {

            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appSettings.json").Build();

            return builder;

        }
        public int userDetails(SchoolUser schoolUser,string EntryBy,int schoolid)
        {
            int res =0;
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    using (SqlCommand cmd = new("sp_userDetails", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@emailid", schoolUser.Email);
                        cmd.Parameters.AddWithValue("@FirstName", schoolUser.FirstName);
                        cmd.Parameters.AddWithValue("@LastName", schoolUser.LastName);
                        cmd.Parameters.AddWithValue("@Gender", schoolUser.Gender);
                        cmd.Parameters.AddWithValue("@Jobtitle", schoolUser.jobTitle);
                        cmd.Parameters.AddWithValue("@ContactNumber", schoolUser.ContactNumber);
                        cmd.Parameters.AddWithValue("@EntryBy", EntryBy);
                        cmd.Parameters.AddWithValue("@schoolid", schoolid);

                        cmd.Parameters.AddWithValue("@Mode", "userDetails");
                        SqlParameter outputParam = cmd.Parameters.Add("@Result", SqlDbType.Int);
                        outputParam.Direction = ParameterDirection.Output;
                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                        res = Convert.ToInt32(outputParam.Value);
                    }
                }
            }
            catch (Exception ex)
            {
                res = 0;
            }
            return res;
        }
    }
}
