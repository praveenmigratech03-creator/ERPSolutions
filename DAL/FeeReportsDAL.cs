using ERPSolutions.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using System.Globalization;
using System.IO;

namespace ERPSolutions.DAL
{
    public class FeeReportsDAL
    {
        CultureInfo ci = new CultureInfo("en-GB");
        public IConfigurationRoot GetConnection()

        {

            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appSettings.json").Build();

            return builder;

        }
        public DataSet GetHeadWiseCollectionReport(FeeReport Fee)
        {
            var dt = new DataSet();
            try
            {
                using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
                using var cmd = new SqlCommand("HeadWiseCollectionReport", con) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@mode", "GetReport");
                cmd.Parameters.AddWithValue("@SchoolId", Fee.SchoolId);
                cmd.Parameters.AddWithValue("@SessionId", Fee.SessionId);
                cmd.Parameters.AddWithValue("@SectionId", Fee.SectionId);
                cmd.Parameters.AddWithValue("@ClassId", Fee.ClassId);
                cmd.Parameters.AddWithValue("@FromDate", Fee.FromDate);
                cmd.Parameters.AddWithValue("@Todate", Fee.Todate);


                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception)
            {
                // log if you have logger
            }
            return dt;
        }
    }
}
