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
    public class OnlinePayment_DAL
    {
        CultureInfo ci = new CultureInfo("en-GB");
        public IConfigurationRoot GetConnection()
        {
            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appSettings.json").Build();
            return builder;
        }
        public DataTable GetFeeDetails( string InvoiceId, string mode = "")
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("SP_GetReceiptData", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    
                    cmd.Parameters.AddWithValue("@InvoiceId", InvoiceId);
                    cmd.Parameters.AddWithValue("@optMode", mode);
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
