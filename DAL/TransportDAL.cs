// using ERPSolutions.Models;
// using Microsoft.Data.SqlClient;
// using Microsoft.Extensions.Configuration;
// using System.Data;
// using System;
// using System.Globalization;
// using System.IO;

// namespace ERPSolutions.DAL
// {
//     public class TransportDAL
//     {
//         int ResultCaller;
//         string msgOutCaller;
//         CultureInfo ci = new CultureInfo("en-GB");
//         public IConfigurationRoot GetConnection()

//         {

//             var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appSettings.json").Build();

//             return builder;

//         }


//         public int SaveRoute(Route Rt, string Mode, string userID, int SchoolID)
//         {
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {


//                 SqlCommand cmd = new SqlCommand("Route_Crud", con);
//                 cmd.CommandType = CommandType.StoredProcedure;

//                 cmd.Parameters.AddWithValue("@RouteId", Rt.RouteId);
//                 cmd.Parameters.AddWithValue("@RouteName", Rt.RouteName);
//                 cmd.Parameters.AddWithValue("@EnteredBy", userID);
//                 cmd.Parameters.AddWithValue("@SchoolId", SchoolID);
//                 cmd.Parameters.AddWithValue("@Mode", Mode);

//                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
//                 cmd.Parameters.Add("@Result", SqlDbType.Int);


//                 cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
//                 cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
//                 con.Open();
//                 cmd.ExecuteNonQuery();
//                 msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();

//                 ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);


//             }
//             return ResultCaller;

//         }
//         public DataTable ListRoute(int SchoolId)
//         {
//             DataTable dt = new DataTable();
//             dt = ListData("Route_Crud", SchoolId);
//             return dt;
//         }

//         public DataTable GetRouteData(int id, string Mode)
//         {
//             DataTable dt = new DataTable();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {
//                     SqlCommand cmd = new SqlCommand("Route_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@Mode", Mode);
//                     cmd.Parameters.AddWithValue("@RouteId", id);
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//                 return dt;
//             }
//             catch (Exception ex)
//             {
//                 return dt;
//             }

//         }

//         public DataTable ListData(string ProcName, int SchoolId)
//         {
//             DataTable dt = new DataTable();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {

//                     SqlCommand cmd = new SqlCommand(ProcName, con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@Mode", "ListData");
//                     cmd.Parameters.AddWithValue("@SchoolId", SchoolId);
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();

//                 }

//             }
//             catch (Exception ex) { }
//             return dt;
//         }

//         public void DeleteRoute(int id, out int ResultCaller)
//         {
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {


//                 SqlCommand cmd = new SqlCommand("Route_Crud", con);
//                 cmd.CommandType = CommandType.StoredProcedure;

//                 cmd.Parameters.AddWithValue("@RouteId", id);
//                 cmd.Parameters.AddWithValue("@Mode", "Delete");
//                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
//                 cmd.Parameters.Add("@Result", SqlDbType.Int);
//                 cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
//                 cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
//                 con.Open();
//                 cmd.ExecuteNonQuery();
//                 //msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();
//                 ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
//             }
//         }
//         public int SaveVehicle(Vehicle Vh, string Mode, int schoolId, string userId)
//         {
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {


//                 SqlCommand cmd = new SqlCommand("Vehicle_Crud", con);
//                 cmd.CommandType = CommandType.StoredProcedure;

//                 cmd.Parameters.AddWithValue("@VehicleId", Vh.VehicleId);
//                 cmd.Parameters.AddWithValue("@VehicleName", Vh.VehicleName);
//                 cmd.Parameters.AddWithValue("@VehicleType", Vh.VehicleType);
//                 cmd.Parameters.AddWithValue("@VehicleNumber", Vh.VehicleNumber);
//                 cmd.Parameters.AddWithValue("@NoOfSeats", Vh.NoOfSeats);
//                 cmd.Parameters.AddWithValue("@VehicleCategory", Vh.VehicleCategory);
//                 cmd.Parameters.AddWithValue("@DriverName", Vh.DriverName);
//                 cmd.Parameters.AddWithValue("@DriverLicenseNumber", Vh.DriverLicenseNumber);
//                 cmd.Parameters.AddWithValue("@DriverMobileNo", Vh.DriverMobileNo);
//                 cmd.Parameters.AddWithValue("@DriverAddress", Vh.DriverAddress);
//                 cmd.Parameters.AddWithValue("@HelperName", Vh.HelperName);
//                 cmd.Parameters.AddWithValue("@HelperLicenseNumber", Vh.HelperLicenseNumber);
//                 cmd.Parameters.AddWithValue("@HelperMobileNo", Vh.HelperMobileNo);
//                 cmd.Parameters.AddWithValue("@HelperAddress", Vh.HelperAddress);
//                 cmd.Parameters.AddWithValue("@SchoolId", schoolId);
//                 if (Mode == "Create")
//                     cmd.Parameters.AddWithValue("@EnteredBy", userId);
//                 else
//                     cmd.Parameters.AddWithValue("@ModifyBy", userId);
//                 cmd.Parameters.AddWithValue("@Mode", Mode);

//                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
//                 cmd.Parameters.Add("@Result", SqlDbType.Int);


//                 cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
//                 cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
//                 con.Open();
//                 cmd.ExecuteNonQuery();
//                 msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();

//                 ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);


//             }
//             return ResultCaller;

//         }

//         public DataTable ListVehicle(int SchoolId)
//         {
//             DataTable dt = new DataTable();
//             dt = ListData("Vehicle_Crud", SchoolId);
//             return dt;
//         }

//         public DataTable GetVehicleData(int id, string Mode)
//         {
//             DataTable dt = new DataTable();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {
//                     SqlCommand cmd = new SqlCommand("Vehicle_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@Mode", Mode);
//                     cmd.Parameters.AddWithValue("@VehicleId", id);
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//                 return dt;
//             }
//             catch (Exception ex)
//             {
//                 return dt;
//             }

//         }
//         public void DeleteVehicle(int id, out int ResultCaller)
//         {
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {


//                 SqlCommand cmd = new SqlCommand("Vehicle_Crud", con);
//                 cmd.CommandType = CommandType.StoredProcedure;

//                 cmd.Parameters.AddWithValue("@VehicleId", id);
//                 cmd.Parameters.AddWithValue("@Mode", "Delete");
//                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
//                 cmd.Parameters.Add("@Result", SqlDbType.Int);
//                 cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
//                 cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
//                 con.Open();
//                 cmd.ExecuteNonQuery();
//                 //  msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();
//                 ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
//             }
//         }

//         public int SavePickupPoint(PickupPoint pp, string Mode, int schoolId, string userId)
//         {
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 SqlCommand cmd = new SqlCommand("PickupPoint_Crud", con);
//                 cmd.CommandType = CommandType.StoredProcedure;

//                 cmd.Parameters.AddWithValue("@PickupPointId", pp.PickupPointId);
//                 cmd.Parameters.AddWithValue("@RouteId", pp.RouteId);
//                 cmd.Parameters.AddWithValue("@PickupPointName", pp.PickupPointName);
//                 cmd.Parameters.AddWithValue("@VehicleId", pp.VehicleId);
//                 cmd.Parameters.AddWithValue("@Distance", pp.Distance);
//                 cmd.Parameters.AddWithValue("@TransportFees", pp.TransportFees);
//                 cmd.Parameters.AddWithValue("@PickupTime", pp.PickupTime.ToString());
//                 cmd.Parameters.AddWithValue("@SchoolId", schoolId);
//                 if (Mode == "Create")
//                     cmd.Parameters.AddWithValue("@EnteredBy", userId);
//                 else
//                     cmd.Parameters.AddWithValue("@ModifyBy", userId);
//                 cmd.Parameters.AddWithValue("@Mode", Mode);

//                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
//                 cmd.Parameters.Add("@Result", SqlDbType.Int);

//                 cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
//                 cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
//                 con.Open();
//                 cmd.ExecuteNonQuery();
//                 msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();

//                 ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
//             }
//             return ResultCaller;
//         }

//         public DataTable ListPickupPoint(int SchoolId)
//         {
//             DataTable dt = new DataTable();
//             dt = ListData("PickupPoint_Crud", SchoolId);
//             return dt;
//         }

//         public DataTable GetPickupPointData(int id, string Mode)
//         {
//             DataTable dt = new DataTable();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {
//                     SqlCommand cmd = new SqlCommand("PickupPoint_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@Mode", Mode);
//                     cmd.Parameters.AddWithValue("@PickupPointId", id);
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//                 return dt;
//             }
//             catch (Exception ex)
//             {
//                 return dt;
//             }
//         }

//         public void DeletePickupPoint(int id, out int ResultCaller)
//         {
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 SqlCommand cmd = new SqlCommand("PickupPoint_Crud", con);
//                 cmd.CommandType = CommandType.StoredProcedure;

//                 cmd.Parameters.AddWithValue("@PickupPointId", id);
//                 cmd.Parameters.AddWithValue("@Mode", "Delete");
//                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
//                 cmd.Parameters.Add("@Result", SqlDbType.Int);
//                 cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
//                 cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
//                 con.Open();
//                 cmd.ExecuteNonQuery();
//                 ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
//             }
//         }

//         public DataTable GetFilteredStudent(int Schoolid, string term)
//         {
//             DataTable dt = new DataTable();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {


//                     SqlCommand cmd = new SqlCommand("TransportStop_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@Schoolid", Schoolid);
//                     cmd.Parameters.AddWithValue("@term", term);
//                     cmd.Parameters.AddWithValue("@mode", "loadStudentDropList");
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
//     }
// }




using ERPSolutions.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace ERPSolutions.DAL
{
    public class TransportDAL
    {
        int ResultCaller;
        string msgOutCaller;
        CultureInfo ci = new CultureInfo("en-GB");
        public IConfigurationRoot GetConnection()

        {

            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appSettings.json").Build();

            return builder;

        }


        public int SaveRoute(Route Rt, string Mode, string userID, int SchoolID)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("Route_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@RouteId", Rt.RouteId);
                cmd.Parameters.AddWithValue("@RouteName", Rt.RouteName);
                cmd.Parameters.AddWithValue("@EnteredBy", userID);
                cmd.Parameters.AddWithValue("@SchoolId", SchoolID);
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
        public DataTable ListRoute(int SchoolId)
        {
            DataTable dt = new DataTable();
            dt = ListData("Route_Crud", SchoolId);
            return dt;
        }

        public DataTable GetPickupPointByRoute(int routeId, int schoolId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT PickupPointId, PickupPointName, TransportFees, PickupTime, DropTime
                        FROM PickupPoint
                        WHERE RouteId = @RouteId AND SchoolId = @SchoolId AND IsActive = 1
                    ", con);
                    cmd.Parameters.AddWithValue("@RouteId", routeId);
                    cmd.Parameters.AddWithValue("@SchoolId", schoolId);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            catch (Exception ex) { }
            return dt;
        }

        public DataTable GetRouteData(int id, string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Route_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", Mode);
                    cmd.Parameters.AddWithValue("@RouteId", id);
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

        public DataTable ListData(string ProcName, int SchoolId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {

                    SqlCommand cmd = new SqlCommand(ProcName, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "ListData");
                    cmd.Parameters.AddWithValue("@SchoolId", SchoolId);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();

                }

            }
            catch (Exception ex) { }
            return dt;
        }

        public void DeleteRoute(int id, out int ResultCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("Route_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@RouteId", id);
                cmd.Parameters.AddWithValue("@Mode", "Delete");
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                //msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();
                ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
        }

        public int SaveVehicle(Vehicle Vh, string Mode, int schoolId, string userId)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("Vehicle_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@VehicleId", Vh.VehicleId);
                cmd.Parameters.AddWithValue("@VehicleNo", (object)Vh.VehicleNo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@BusName", (object)Vh.BusName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@VehicleModel", (object)Vh.VehicleModel ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@YearModel", (object)Vh.YearModel ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RegistrationNo", (object)Vh.RegistrationNo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SeatingCapacity", Vh.SeatingCapacity);
                cmd.Parameters.AddWithValue("@VehicleType", (object)Vh.VehicleType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@VehiclePhoto", (object)Vh.VehiclePhotoPath ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@DriverName", (object)Vh.DriverName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DriverLicence", (object)Vh.DriverLicence ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DriverContact", (object)Vh.DriverContact ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DriverAadhar", (object)Vh.DriverAadharPath ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DriverLicenceDoc", (object)Vh.DriverLicenceDocPath ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsDraft", Vh.IsDraft);
                cmd.Parameters.AddWithValue("@DraftReason", (object)Vh.DraftReason ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@HelperName", (object)Vh.HelperName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@HelperContact", (object)Vh.HelperContact ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@HelperAadhar", (object)Vh.HelperAadharPath ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@PollutionCertificate", (object)Vh.PollutionCertificatePath ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PollutionExpiryDate", (object)Vh.PollutionExpiryDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FitnessCertificate", (object)Vh.FitnessCertificatePath ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FitnessExpiryDate", (object)Vh.FitnessExpiryDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@InsuranceCertificate", (object)Vh.InsuranceCertificatePath ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@InsuranceExpiryDate", (object)Vh.InsuranceExpiryDate ?? DBNull.Value);

                cmd.Parameters.AddWithValue("@SchoolId", schoolId);

                if (Mode == "Create")
                    cmd.Parameters.AddWithValue("@EnteredBy", userId);
                else
                    cmd.Parameters.AddWithValue("@ModifyBy", userId);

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

        public DataTable ListVehicle(int SchoolId)
        {
            DataTable dt = new DataTable();
            dt = ListData("Vehicle_Crud", SchoolId);
            return dt;
        }

        public DataTable GetVehicleData(int id, string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Vehicle_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", Mode);
                    cmd.Parameters.AddWithValue("@VehicleId", id);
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
        public void DeleteVehicle(int id, out int ResultCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("Vehicle_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@VehicleId", id);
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

        // Transport > Draft Vehicles: vehicles saved as draft (documents not proper)
        public DataTable ListDraftVehicles(int SchoolId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("Vehicle_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "ListDraftVehicles");
                    cmd.Parameters.AddWithValue("@SchoolId", SchoolId);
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

        // Admin authority: clear the draft flag so the vehicle shows as a normal record
        public void RemoveVehicleFromDraft(int id, string userId, out int ResultCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("Vehicle_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@VehicleId", id);
                cmd.Parameters.AddWithValue("@ModifyBy", userId);
                cmd.Parameters.AddWithValue("@Mode", "RemoveFromDraft");
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
        }

        public int SavePickupPoint(PickupPoint pp, string Mode, int schoolId, string userId)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("PickupPoint_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PickupPointId", pp.PickupPointId);
                cmd.Parameters.AddWithValue("@RouteId", pp.RouteId);
                cmd.Parameters.AddWithValue("@PickupPointName", pp.PickupPointName);
                cmd.Parameters.AddWithValue("@VehicleId", pp.VehicleId);
                cmd.Parameters.AddWithValue("@Distance", pp.Distance);
                cmd.Parameters.AddWithValue("@TransportFees", pp.TransportFees);
                cmd.Parameters.AddWithValue("@PickupTime", pp.PickupTime.ToString());
                cmd.Parameters.AddWithValue("@DropTime", (object)pp.DropTime ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SchoolId", schoolId);
                cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(pp.Address) ? (object)DBNull.Value : pp.Address.Trim());
                cmd.Parameters.AddWithValue("@Latitude", (object)pp.Latitude ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Longitude", (object)pp.Longitude ?? DBNull.Value);
                if (Mode == "Create")
                    cmd.Parameters.AddWithValue("@EnteredBy", userId);
                else
                    cmd.Parameters.AddWithValue("@ModifyBy", userId);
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

        public DataTable ListPickupPoint(int SchoolId)
        {
            DataTable dt = new DataTable();
            dt = ListData("PickupPoint_Crud", SchoolId);
            return dt;
        }

        public DataTable GetPickupPointData(int id, string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("PickupPoint_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", Mode);
                    cmd.Parameters.AddWithValue("@PickupPointId", id);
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

        public void DeletePickupPoint(int id, out int ResultCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("PickupPoint_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PickupPointId", id);
                cmd.Parameters.AddWithValue("@Mode", "Delete");
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
        }

        /* ===================== PICKUP POINT MONTHLY FEES ===================== */

        public int SavePickupPointFee(int pickupPointId, int schoolId, int feeMonth, decimal fees, string userId, string Mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("PickupPointFees_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PickupPointId", pickupPointId);
                cmd.Parameters.AddWithValue("@SchoolId", schoolId);
                cmd.Parameters.AddWithValue("@FeeMonth", feeMonth);
                cmd.Parameters.AddWithValue("@TransportFees", fees);
                if (Mode == "SaveFee")
                    cmd.Parameters.AddWithValue("@EnteredBy", userId);
                else
                    cmd.Parameters.AddWithValue("@ModifyBy", userId);
                cmd.Parameters.AddWithValue("@Mode", Mode);

                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
            return ResultCaller;
        }

        public DataTable GetPickupPointFees(int pickupPointId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("PickupPointFees_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "ListFees");
                    cmd.Parameters.AddWithValue("@PickupPointId", pickupPointId);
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

        public void DeletePickupPointFees(int pickupPointId)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("PickupPointFees_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PickupPointId", pickupPointId);
                cmd.Parameters.AddWithValue("@Mode", "DeleteByPickupPoint");
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeletePickupPointFee(int pickupPointId, int feeMonth)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("PickupPointFees_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PickupPointId", pickupPointId);
                cmd.Parameters.AddWithValue("@FeeMonth", feeMonth);
                cmd.Parameters.AddWithValue("@Mode", "DeleteByMonth");
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetFilteredStudent(int Schoolid, string term)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("TransportStop_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Schoolid", Schoolid);
                    cmd.Parameters.AddWithValue("@term", term);
                    cmd.Parameters.AddWithValue("@mode", "loadStudentDropList");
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

        /* ===================== VEHICLE DOCUMENTS ===================== */

        public int SaveVehicleDocument(VehicleDocument doc, string Mode, int schoolId, string userId, int academicSessionId = 0)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("VehicleDocument_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@VehicleDocumentId", doc.VehicleDocumentId);
                cmd.Parameters.AddWithValue("@VehicleId", doc.VehicleId);
                cmd.Parameters.AddWithValue("@SchoolId", schoolId);
                if (academicSessionId > 0)
                    cmd.Parameters.AddWithValue("@AcademicSessionId", academicSessionId);
                cmd.Parameters.AddWithValue("@DocumentType", (object)doc.DocumentType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DocumentName", (object)doc.DocumentName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FilePath", (object)doc.FilePath ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IssueDate", (object)doc.IssueDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ExpiryDate", (object)doc.ExpiryDate ?? DBNull.Value);
                if (Mode == "Create")
                    cmd.Parameters.AddWithValue("@EnteredBy", userId);
                else
                    cmd.Parameters.AddWithValue("@ModifyBy", userId);
                cmd.Parameters.AddWithValue("@Mode", Mode);

                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;

                con.Open();
                cmd.ExecuteNonQuery();
                return Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
        }

        public void DeleteVehicleDocument(int id, out int ResultCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("VehicleDocument_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@VehicleDocumentId", id);
                cmd.Parameters.AddWithValue("@Mode", "Delete");
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
        }

        public DataTable GetVehicleDocument(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("VehicleDocument_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "GetDocument");
                    cmd.Parameters.AddWithValue("@VehicleDocumentId", id);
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

        public DataTable ListVehicleDocuments(int SchoolId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("VehicleDocument_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "ListData");
                    cmd.Parameters.AddWithValue("@SchoolId", SchoolId);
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

        public DataTable ListVehicleDocumentsByVehicle(int vehicleId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("VehicleDocument_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "ListByVehicle");
                    cmd.Parameters.AddWithValue("@VehicleId", vehicleId);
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

        public DataTable GetExpiringVehicleDocuments(int SchoolId)
        {
            // Used by the email service: only documents not yet notified.
            return GetExpiringVehicleDocuments(SchoolId, false, 0);
        }

        public DataTable GetExpiringVehicleDocuments(int SchoolId, int academicSessionId)
        {
            // Used by the email service: only documents not yet notified,
            // narrowed to one academic session.
            return GetExpiringVehicleDocuments(SchoolId, false, academicSessionId);
        }

        public DataTable GetExpiringVehicleDocumentsForDisplay(int SchoolId)
        {
            // Used by the topbar: every document expiring within 30 days,
            // regardless of whether an email reminder was already sent.
            return GetExpiringVehicleDocuments(SchoolId, true, 0);
        }

        public DataTable GetExpiringVehicleDocumentsForDisplay(int SchoolId, int academicSessionId)
        {
            // Used by the topbar: every document expiring within 30 days for the
            // session currently selected in the topbar.
            return GetExpiringVehicleDocuments(SchoolId, true, academicSessionId);
        }

        private DataTable GetExpiringVehicleDocuments(int SchoolId, bool includeNotified, int academicSessionId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("VehicleDocument_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "GetExpiring");
                    cmd.Parameters.AddWithValue("@SchoolId", SchoolId);
                    cmd.Parameters.AddWithValue("@IncludeNotified", includeNotified);
                    if (academicSessionId > 0)
                        cmd.Parameters.AddWithValue("@AcademicSessionId", academicSessionId);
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

        public DataTable GetExpiredVehicleDocuments(int SchoolId)
        {
            return GetExpiredVehicleDocuments(SchoolId, 0);
        }

        public DataTable GetExpiredVehicleDocuments(int SchoolId, int academicSessionId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("VehicleDocument_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "GetExpired");
                    cmd.Parameters.AddWithValue("@SchoolId", SchoolId);
                    if (academicSessionId > 0)
                        cmd.Parameters.AddWithValue("@AcademicSessionId", academicSessionId);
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

        public void MarkVehicleDocumentNotified(int vehicleDocumentId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("VehicleDocument_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "MarkNotified");
                    cmd.Parameters.AddWithValue("@VehicleDocumentId", vehicleDocumentId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// All active school ids - used by the expiry notification service to
        /// scan every school's vehicle documents.
        /// </summary>
        public int GetSchoolCurrentSessionId(int schoolId)
        {
            int result = -1;
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    // Same date-aware logic as HelperDAL.getCurrentSession: the current session
                    // is the academic year running today, not the last inserted SessionMaster row.
                    SqlCommand cmd = new SqlCommand("SELECT SessionID, SessionName FROM SessionMaster WHERE SchoolID = @schoolId ORDER BY SessionID DESC", con);
                    cmd.Parameters.AddWithValue("@schoolId", schoolId);
                    con.Open();

                    List<int> ids = new List<int>();
                    List<int> startYears = new List<int>();
                    List<int> endYears = new List<int>();
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            int id = Convert.ToInt32(rdr["SessionID"]);
                            string name = rdr["SessionName"] != DBNull.Value ? Convert.ToString(rdr["SessionName"]) : string.Empty;
                            ids.Add(id);
                            int sy = -1, ey = -1;
                            var m = System.Text.RegularExpressions.Regex.Match((name ?? "").Trim(), @"^(\d{4})[-/](\d{2,4})$");
                            if (m.Success)
                            {
                                sy = int.Parse(m.Groups[1].Value);
                                string ePart = m.Groups[2].Value;
                                ey = ePart.Length == 2 ? (sy / 100) * 100 + int.Parse(ePart) : int.Parse(ePart);
                            }
                            startYears.Add(sy);
                            endYears.Add(ey);
                        }
                    }
                    con.Close();

                    DateTime now = DateTime.Now;
                    int todayYear = now.Year;
                    int targetStart = now.Month >= 4 ? todayYear : todayYear - 1;

                    for (int i = 0; i < ids.Count; i++)
                        if (startYears[i] == targetStart) return ids[i];

                    for (int i = 0; i < ids.Count; i++)
                        if (startYears[i] != -1 && endYears[i] != -1 && startYears[i] <= todayYear && todayYear <= endYears[i])
                            return ids[i];

                    for (int i = 0; i < ids.Count; i++)
                        if (startYears[i] != -1 && startYears[i] <= todayYear) return ids[i];

                    if (ids.Count > 0) return ids[0];
                }
            }
            catch (Exception ex)
            {
            }
            return result;
        }

        public List<int> GetAllSchoolIds()
        {
            List<int> ids = new List<int>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("cmspSchoolMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "getSchoolData");
                    con.Open();
                    SqlDataReader rdr = cmd.ExecuteReader();
                    while (rdr.Read())
                    {
                        if (rdr["SchoolId"] != DBNull.Value)
                            ids.Add(Convert.ToInt32(rdr["SchoolId"]));
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
            }
            return ids;
        }

        /// <summary>
        /// Emails of the users linked to a school (reuses the existing userSetup
        /// stored procedure used by School > User Setup, then resolves the user
        /// ids to emails through the Identity AspNetUsers table).
        /// </summary>
        public List<string> GetSchoolUserEmails(int schoolId)
        {
            List<string> emails = new List<string>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("userSetup", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "getallUserid");
                    cmd.Parameters.AddWithValue("@SchoolId", schoolId);
                    cmd.Parameters.Add("@msgOut", SqlDbType.NVarChar, int.MaxValue);
                    cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    string raw = Convert.ToString(cmd.Parameters["@msgOut"].Value) ?? "";
                    con.Close();

                    var ids = raw.Split(new[] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries)
                                 .Select(x => x.Trim().Trim('"', '\''))
                                 .Where(x => x.Length > 0 && x != "0")
                                 .Distinct()
                                 .ToList();

                    if (ids.Count == 0)
                        return emails;

                    using (SqlConnection con2 = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                    {
                        string inClause = string.Join(",", ids.Select((x, i) => "@id" + i));
                        SqlCommand cmd2 = new SqlCommand(
                            "SELECT Email FROM dbo.AspNetUsers WHERE Id IN (" + inClause + ") AND Email IS NOT NULL", con2);
                        for (int i = 0; i < ids.Count; i++)
                            cmd2.Parameters.AddWithValue("@id" + i, ids[i]);
                        con2.Open();
                        SqlDataReader rdr = cmd2.ExecuteReader();
                        while (rdr.Read())
                        {
                            string email = Convert.ToString(rdr["Email"]);
                            if (!string.IsNullOrWhiteSpace(email))
                                emails.Add(email);
                        }
                        con2.Close();
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return emails.Distinct().ToList();
        }

        // ============================================================
        // Transport -> Per Km Charges (admin sets the rate used to calculate
        // transport fees: fees = distance in km * rate per km)
        // ============================================================

        /// <summary>Returns the school's active rate per km, or 0 when none is set yet.</summary>
        public decimal GetPerKmRate(int schoolId)
        {
            decimal rate = 0;
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT TOP 1 RatePerKm
                        FROM TransportPerKmRate
                        WHERE SchoolID = @SchoolID AND IsActive = 1", con);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    con.Close();
                    if (result != null && result != DBNull.Value)
                        rate = Convert.ToDecimal(result);
                }
            }
            catch (Exception)
            {
                rate = 0;
            }
            return rate;
        }

        /// <summary>Full detail of the school's rate (rate, who set it, when).</summary>
        public DataTable GetPerKmRateInfo(int schoolId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT TOP 1 Id, SchoolID, RatePerKm, EnteredBy, ModifyBy,
                               CONVERT(VARCHAR(19), CreatedDate, 120)   AS CreatedDate,
                               CONVERT(VARCHAR(19), ModifiedDate, 120) AS ModifiedDate
                        FROM TransportPerKmRate
                        WHERE SchoolID = @SchoolID AND IsActive = 1
                        ORDER BY Id DESC", con);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception)
            {
                // Empty table - the page shows "not set yet".
            }
            return dt;
        }

        /// <summary>Recalculates transport fees for all pickup points using the new rate.</summary>
        public void RecalculateAllPickupPointFees(int schoolId, decimal newRatePerKm, string userId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    using (SqlCommand cmd = new SqlCommand("UPDATE PickupPoint SET TransportFees = ROUND(Distance * @newRatePerKm, 2) WHERE SchoolId = @schoolId AND Distance > 0", con))
                    {
                        cmd.Parameters.AddWithValue("@newRatePerKm", newRatePerKm);
                        cmd.Parameters.AddWithValue("@schoolId", schoolId);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error but don't throw - fee recalculation is non-critical
                Console.WriteLine("Error recalculating pickup point fees: " + ex.Message);
            }
        }

        /// <summary>Inserts or updates the school's active rate per km.</summary>
        public int SavePerKmRate(int schoolId, decimal ratePerKm, string userId)
        {
            int result = -1;
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        IF EXISTS (SELECT 1 FROM TransportPerKmRate
                                   WHERE SchoolID = @SchoolID AND IsActive = 1)
                        BEGIN
                            UPDATE TransportPerKmRate
                            SET RatePerKm   = @RatePerKm,
                                ModifyBy    = @UserId,
                                ModifiedDate = GETDATE()
                            WHERE SchoolID = @SchoolID AND IsActive = 1;
                        END
                        ELSE
                        BEGIN
                            INSERT INTO TransportPerKmRate
                                (SchoolID, RatePerKm, EnteredBy, CreatedDate, IsActive)
                            VALUES
                                (@SchoolID, @RatePerKm, @UserId, GETDATE(), 1);
                        END

                        SELECT 1;", con);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    cmd.Parameters.AddWithValue("@RatePerKm", ratePerKm);
                    cmd.Parameters.AddWithValue("@UserId", (object)userId ?? DBNull.Value);
                    con.Open();
                    object resultObj = cmd.ExecuteScalar();
                    con.Close();
                    result = resultObj == null || resultObj == DBNull.Value ? -1 : Convert.ToInt32(resultObj);
                }
            }
            catch (Exception)
            {
                result = -1;
            }
            return result;
        }

        // ============================================================
        // Transport origin (the school address used by the free OSM/OSRM
        // distance calculation in Pickup Point Master)
        // ============================================================

        /// <summary>School origin address + coordinates. Empty table means not set yet.</summary>
        public DataTable GetTransportOrigin(int schoolId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT SchoolID, ISNULL(OriginAddress, '') AS OriginAddress,
                               Latitude, Longitude,
                               ISNULL(UpdatedBy, '') AS UpdatedBy,
                               CONVERT(VARCHAR(19), UpdatedOn, 120) AS UpdatedOn
                        FROM TransportOrigin
                        WHERE SchoolID = @SchoolID", con);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    con.Open();
                    new SqlDataAdapter(cmd).Fill(dt);
                    con.Close();
                }
            }
            catch (Exception)
            {
                // Empty/missing table: the page asks the admin to set the origin.
            }
            return dt;
        }

        /// <summary>Saves the school origin address and its geocoded coordinates.</summary>
        public int SaveTransportOrigin(int schoolId, string address, decimal latitude, decimal longitude, string userId)
        {
            int result = -1;
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        IF EXISTS (SELECT 1 FROM TransportOrigin WHERE SchoolID = @SchoolID)
                        BEGIN
                            UPDATE TransportOrigin
                            SET OriginAddress = @Address, Latitude = @Latitude, Longitude = @Longitude,
                                UpdatedBy = @UserId, UpdatedOn = GETDATE()
                            WHERE SchoolID = @SchoolID;
                        END
                        ELSE
                        BEGIN
                            INSERT INTO TransportOrigin (SchoolID, OriginAddress, Latitude, Longitude, UpdatedBy, UpdatedOn)
                            VALUES (@SchoolID, @Address, @Latitude, @Longitude, @UserId, GETDATE());
                        END
                        SELECT 1;", con);
                    cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                    cmd.Parameters.AddWithValue("@Address", (address ?? "").Trim());
                    cmd.Parameters.AddWithValue("@Latitude", latitude);
                    cmd.Parameters.AddWithValue("@Longitude", longitude);
                    cmd.Parameters.AddWithValue("@UserId", (object)userId ?? DBNull.Value);
                    con.Open();
                    object value = cmd.ExecuteScalar();
                    result = value == null || value == DBNull.Value ? -1 : Convert.ToInt32(value);
                    con.Close();
                }
            }
            catch (Exception)
            {
                result = -1;
            }
            return result;
        }
    }
}