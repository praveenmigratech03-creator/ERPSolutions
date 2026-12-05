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
    public class SetUpDAL
    {
        CultureInfo ci = new CultureInfo("en-GB");
        public IConfigurationRoot GetConnection()

        {

            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appSettings.json").Build();

            return builder;

        }
        public void SchoolMaster(SchoolSetup eqb, out int ResultCaller, out string msgOutCaller, string mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("cmspSchoolMaster_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@SchoolID", eqb.SchoolId);
                cmd.Parameters.AddWithValue("@SchoolName", eqb.SchoolName);
                cmd.Parameters.AddWithValue("@SchoolAddress1", eqb.SchoolAddress1);
                cmd.Parameters.AddWithValue("@SchoolAddress2", eqb.SchoolAddress2);
                cmd.Parameters.AddWithValue("@CountryId", eqb.ddlCountry);
                cmd.Parameters.AddWithValue("@StateId", eqb.ddlState);
                cmd.Parameters.AddWithValue("@CityId", eqb.ddlCity);
                cmd.Parameters.AddWithValue("@PinCode", eqb.PinCode);
                cmd.Parameters.AddWithValue("@ContactNo", eqb.ContactNo);
                cmd.Parameters.AddWithValue("@Email", eqb.Email);
                cmd.Parameters.AddWithValue("@ContactName", eqb.ContactName);
                cmd.Parameters.AddWithValue("@FacebookID", eqb.FacebookID);
               // cmd.Parameters.AddWithValue("@PSchoolCode", eqb.PSchoolCode);
                // SchoolCode is a string on the form/model but an int in the
                // DB/SP. Only send a value when it is a real number, otherwise
                // send NULL so a blank/alpha entry never breaks the insert.
                if (int.TryParse(eqb.SchoolCode, out int schoolCodeVal))
                    cmd.Parameters.AddWithValue("@SchoolCode", schoolCodeVal);
                else
                    cmd.Parameters.AddWithValue("@SchoolCode", DBNull.Value);
                cmd.Parameters.AddWithValue("@YearofEst", eqb.yearofestablishment);

                cmd.Parameters.AddWithValue("@YearOfAffPearson", eqb.YearOfAffPearson);
                cmd.Parameters.AddWithValue("@NocNo", eqb.NocNo);
                cmd.Parameters.AddWithValue("@NocIssuingDate", eqb.NocIssuingDate);
                cmd.Parameters.AddWithValue("@StatusOfAff", eqb.StatusOfAff);
                cmd.Parameters.AddWithValue("@AffNo", eqb.AffNo);
                cmd.Parameters.AddWithValue("@AffWithBoard", eqb.AffWithBoard);
                cmd.Parameters.AddWithValue("@ExtOfAffUpTo", eqb.ExtOfAffUpTo);
                cmd.Parameters.AddWithValue("@NameOfTrust", eqb.NameOfTrust);
                cmd.Parameters.AddWithValue("@PeriodUpTo", eqb.PeriodUpTo);


                cmd.Parameters.AddWithValue("@EnteredBy", eqb.EnteredBy);
                cmd.Parameters.AddWithValue("@IpAddress", eqb.IpAddress);
                cmd.Parameters.AddWithValue("@McAddress", eqb.McAddress);
                cmd.Parameters.AddWithValue("@HostName", eqb.HostName);
                cmd.Parameters.AddWithValue("@logoimage", eqb.logoimage);
                cmd.Parameters.AddWithValue("@schoolImage", eqb.schoolImage);
                cmd.Parameters.AddWithValue("@optMode", mode);
                cmd.Parameters.AddWithValue("@Website", eqb.WebSite);
                if (eqb.BranchName != null)
                {
                    cmd.Parameters.AddWithValue("@BranchName", eqb.BranchName);
                }
                if (eqb.BranchCode != null)
                {
                    cmd.Parameters.AddWithValue("@BranchCode", eqb.BranchCode);
                }
                if (eqb.SocietyID != null)
                {
                    cmd.Parameters.AddWithValue("@SocietyID", eqb.SocietyID);
                }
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


        /// <summary>
        /// Links a school to a user (by email) in UserSetups so the school
        /// appears in the School Change modal and can be activated. Idempotent —
        /// never creates a duplicate row.
        /// </summary>
        public void LinkSchoolToUser(int schoolId, string userEmail)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        INSERT INTO UserSetups (SchoolId, UserId, IsActive)
                        SELECT @SchoolId, Id, 0
                        FROM AspNetUsers
                        WHERE UserName = @UserEmail
                          AND NOT EXISTS (
                              SELECT 1 FROM UserSetups u
                              WHERE u.SchoolId = @SchoolId AND u.UserId = AspNetUsers.Id
                          )", con);
                    cmd.Parameters.AddWithValue("@SchoolId", schoolId);
                    cmd.Parameters.AddWithValue("@UserEmail", userEmail);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[LinkSchoolToUser] " + ex.Message);
            }
        }

        public void SaveWing(wing eqb, string userId, out int ResultCaller, out string msgOutCaller, string mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("wingCrud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@SchoolID", eqb.schoolId);
                cmd.Parameters.AddWithValue("@wingName", eqb.WingName);
                cmd.Parameters.AddWithValue("@BoardId", eqb.Board);
                cmd.Parameters.AddWithValue("@wingId", eqb.wingId);
                cmd.Parameters.AddWithValue("@EnteredBy", userId);
                cmd.Parameters.AddWithValue("@mode", mode);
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


        public schoolsetupExtra getSchoolMasterExtraDetails(int id)
        {
            schoolsetupExtra detail = new schoolsetupExtra();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("cmspSchoolMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "getSchoolMasterExtra");
                    cmd.Parameters.AddWithValue("@SchoolId", id);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            detail.schoolId = Convert.ToInt32(row["schoolId"]);
                            detail.SchoolName = Convert.ToString(row["SchoolName"]);
                            detail.BrnachName = Convert.ToString(row["BranchName"]);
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


        public DataTable loadClassData(int SchoolID = 0)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    // Classes are SHARED master data — the same classes appear in every school.
                    SqlCommand cmd = new SqlCommand("SELECT classId, ClassName, OrderNo, ISNULL(ClassSectionName, '') AS SectionName FROM Class ORDER BY OrderNo, classId", con);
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
        public DataTable loadSchoolData()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("cmspSchoolMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "getSchoolData");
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

        public DataTable loadBoardmaterData()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("cmspBoard_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "loadboardData");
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
        public DataTable loadAcademicSessionData(int SchoolID = 0)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("cmspSessionMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "loadsessionData");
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
        public DataTable loadRoleData()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("cmspRoleMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "loadRoleData");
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


        public DataTable loadPermissionData()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("cmspPermissionMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "GetAllPermission");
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

        public DataTable SideBarPermissionData()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("cmspPermissionMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "SideBarPermissionData");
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


        public List<RoleMaster> LoadRoleMaster(string Mode)
        {
            List<RoleMaster> mlst = new List<RoleMaster>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("cmspRoleMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", Mode);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            RoleMaster detail = new RoleMaster();
                            detail.RoleID = Convert.ToString(row["RoleID"]);
                            detail.RoleName = Convert.ToString(row["RoleName"]);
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

        public List<GridTypeMaster> LoadGridType(string Mode)
        {
            List<GridTypeMaster> mlst = new List<GridTypeMaster>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("cmspPermissionMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", Mode);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            GridTypeMaster detail = new GridTypeMaster();
                            detail.GridTypeID = Convert.ToInt32(row["ID"]);
                            detail.GridTypeName = Convert.ToString(row["TypeName"]);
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


        public DataTable getSchoolWithBranch()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("Sp_logins", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "getSchoolNameWithBranch");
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

        public List<PermissionMaster> AllPermissionList(string Mode)
        {
            List<PermissionMaster> mlst = new List<PermissionMaster>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("cmspPermissionMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", Mode);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            PermissionMaster detail = new PermissionMaster();
                            detail.PermissionID = Convert.ToInt32(row["Id"]);
                            detail.PermissionName = Convert.ToString(row["PermissionName"]);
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
        public List<ColumnGridMaster> AllEnquiryColumnList(int selectedTypeID,string Mode)
        {
            List<ColumnGridMaster> mlst = new List<ColumnGridMaster>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("cmspPermissionMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TypeID", selectedTypeID);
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



        // ---------------------------------------------------------------
        // Role / User wise menu permissions
        // ---------------------------------------------------------------

        // Every sidebar sub-menu with the page permission that guards it.
        public List<MenuPermissionItem> GetMenuPermissions()
        {
            List<MenuPermissionItem> list = new List<MenuPermissionItem>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("cmspPermissionMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "GetMenuTree");
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    while (row.Read())
                    {
                        list.Add(new MenuPermissionItem
                        {
                            MenuId = Convert.ToInt32(row["MenuId"]),
                            MainMenu = Convert.ToString(row["MainMenu"]),
                            SubMenu = Convert.ToString(row["SubMenu"]),
                            Controller = Convert.ToString(row["Controller"]),
                            Action = Convert.ToString(row["Action"]),
                            PermissionId = Convert.ToInt32(row["PermissionId"])
                        });
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[GetMenuPermissions] " + ex.Message);
            }
            return list;
        }

        // Permission ids currently granted to a role (used to tick the tree).
        public List<int> GetRolePermissionIds(string roleId)
        {
            return GetPermissionIds("GetRolePermission", "@RoleId", roleId);
        }

        // Explicit user level permission ids (empty = user inherits the role).
        public List<int> GetUserPermissionIds(string userId)
        {
            return GetPermissionIds("GetUserPermission", "@UserId", userId);
        }

        private List<int> GetPermissionIds(string mode, string paramName, string id)
        {
            List<int> list = new List<int>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("cmspPermissionMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue(paramName, id);
                    cmd.Parameters.AddWithValue("@optMode", mode);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    while (row.Read())
                    {
                        if (row[0] != DBNull.Value)
                            list.Add(Convert.ToInt32(row[0]));
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[" + mode + "] " + ex.Message);
            }
            return list;
        }

        public void SaveRolePermissions(string roleId, string permissionIds, string enteredBy, out int result, out string message)
        {
            SavePermissions("SavePermissionsWithRole", "@RoleId", roleId, permissionIds, enteredBy, out result, out message);
        }

        public void SaveUserPermissions(string userId, string permissionIds, string enteredBy, out int result, out string message)
        {
            SavePermissions("SavePermissionsWithUser", "@UserId", userId, permissionIds, enteredBy, out result, out message);
        }

        public void ClearUserPermissions(string userId, string enteredBy, out int result, out string message)
        {
            SavePermissions("ClearUserPermissions", "@UserId", userId, null, enteredBy, out result, out message);
        }

        private void SavePermissions(string mode, string idParam, string id, string permissionIds, string enteredBy, out int result, out string message)
        {
            result = -1;
            message = "Something went wrong.";
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("cmspPermissionMaster_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue(idParam, (object)id ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PermissionIds", (object)permissionIds ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EnteredBy", (object)enteredBy ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@optMode", mode);
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                if (cmd.Parameters["@msgOut"].Value != DBNull.Value)
                    message = cmd.Parameters["@msgOut"].Value.ToString();
                if (cmd.Parameters["@Result"].Value != DBNull.Value)
                    result = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
        }

        // Grid: users that have explicit permissions.
        public DataTable loadUserPermissionMaster()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("cmspPermissionMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "loadUserPermissionMaster");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[loadUserPermissionMaster] " + ex.Message);
            }
            return dt;
        }

        // Accounts that can log in, for the "specific user" dropdown.
        public List<LoginUser> GetLoginUsers()
        {
            List<LoginUser> list = new List<LoginUser>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("cmspPermissionMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "GetLoginUsers");
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    while (row.Read())
                    {
                        list.Add(new LoginUser
                        {
                            UserID = Convert.ToString(row["UserID"]),
                            UserName = Convert.ToString(row["UserName"]),
                            Email = Convert.ToString(row["Email"])
                        });
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[GetLoginUsers] " + ex.Message);
            }
            return list;
        }

        public void SaveEnquiryColumnWithRole(string roleId,int typeID, string EnquiryColumnID, string EnteredBy, out int ResultCaller, out string msgOutCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("cmspPermissionMaster_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RoleId", roleId);
                cmd.Parameters.AddWithValue("@typeID", typeID);
                cmd.Parameters.AddWithValue("@EnquiryColumnID", EnquiryColumnID);
                cmd.Parameters.AddWithValue("@EnteredBy", EnteredBy);
                cmd.Parameters.AddWithValue("@optMode", "SaveEnquiryColumnWithRole");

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

        // public DataTable loadsession()
        // {
        //     DataTable dt = new DataTable();
        //     try
        //     {
        //         using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
        //         {


        //             SqlCommand cmd = new SqlCommand("wingCrud", con);
        //             cmd.CommandType = CommandType.StoredProcedure;
        //             cmd.Parameters.AddWithValue("@Mode", "loadSession");
        //             con.Open();
        //             SqlDataAdapter da = new SqlDataAdapter(cmd);
        //             da.Fill(dt);
        //             con.Close();
        //         }
        //     }
        //     catch (Exception ex)
        //     {

        //     }
        //     return dt;
        // }


        public DataTable loadsession(int schoolId)
{
    DataTable dt = new DataTable();
    try
    {
        using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
        {
            SqlCommand cmd = new SqlCommand("wingCrud", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Mode", "loadSession");
            cmd.Parameters.AddWithValue("@schoolid", schoolId);   // 👈 ADD KIYA
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            con.Close();
        }
    }
    catch (Exception ex)
    {
        // TEMPORARY: exception dekhne ke liye
        Console.WriteLine(ex.Message);
    }
    return dt;
}


        public DataTable loadStreameData()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("cmspStream_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "loadStreamData");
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
        public DataTable admissioncategoryData()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("cmspAdmissionCategory_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "loadcategoryData");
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

        public DataTable loadsectioData()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("cmspSection_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "loadSectionData");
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
        public void SectionMaster(SectionName eqb, out int ResultCaller, out string msgOutCaller, string Mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("cmspSection_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EnteredBy", eqb.UserId);

                cmd.Parameters.AddWithValue("@SectionID", eqb.sectionIds);
                cmd.Parameters.AddWithValue("@SectionName", eqb.Section);
                cmd.Parameters.AddWithValue("@OrderNo", eqb.SectionOrderNo);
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

        public void StreamMaster(StreamName eqb, out int ResultCaller, out string msgOutCaller, string Mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("cmspStream_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EnteredBy", eqb.UserId);

                cmd.Parameters.AddWithValue("@streamId", eqb.StreamIds);
                cmd.Parameters.AddWithValue("@StreamName", eqb.Stream);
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


        public DataTable loadStream()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("wingCrud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "Stream");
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


        public DataTable getWing(int schoolid)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("wingCrud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "loadWing");
                    cmd.Parameters.AddWithValue("@schoolid", schoolid);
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

        public DataTable loadWing(int schoolid)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("wingCrud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "getWingData");
                    cmd.Parameters.AddWithValue("@schoolid", schoolid);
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



        public DataTable loadAcademicDetails(int schoolId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("wingCrud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "AcademicDetails");
                    cmd.Parameters.AddWithValue("@Schoolid", schoolId);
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

        public DataTable getwingData(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("wingCrud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@wingId", id);
                    cmd.Parameters.AddWithValue("@Mode", "getWing");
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


        public int deletewingData(int id)
        {
            int result = -1;
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("wingCrud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@wingId", id);
                    cmd.Parameters.AddWithValue("@mode", "DeleteWing");
                    cmd.Parameters.Add("@Result", SqlDbType.Int);
                    cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    result = Convert.ToInt32(cmd.Parameters["@Result"].Value);
                }
            }
            catch (Exception ex)
            {

            }
            return result;
        }

        public int deleteSeatAllocation(int id)
        {
            int result = -1;
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("SP_seatAllocation", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@seatAllocationId", id);
                    cmd.Parameters.AddWithValue("@mode", "deleteSeatAllocation");
                    cmd.Parameters.Add("@Result", SqlDbType.Int);
                    cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    result = Convert.ToInt32(cmd.Parameters["@Result"].Value);
                }
            }
            catch (Exception ex)
            {

            }
            return result;
        }

        public DataTable loadSchoolMasterData(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("cmspSchoolMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SchoolId", id);
                    cmd.Parameters.AddWithValue("@optMode", "getSchoolMasterData");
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

        public int deleteSectionCapacityAllocation(int id,string mode)
        {
            int result = -1;
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("SP_seatAllocation", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SectionAllocationId", id);
                    cmd.Parameters.AddWithValue("@mode", mode);
                    cmd.Parameters.Add("@Result", SqlDbType.Int);
                    cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    result = Convert.ToInt32(cmd.Parameters["@Result"].Value);
                }
            }
            catch (Exception ex)
            {

            }
            return result;
        }
        public DataTable getAllSchoolLogoAndImagewithSchoolWise(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("sp_allSchoolLogoAndImages", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "sp_allSchoolLogoAndImagesSchoolwise");
                    cmd.Parameters.AddWithValue("@schoolid", id);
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
        public DataTable getAllSchoolLogoAndImage()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("sp_allSchoolLogoAndImages", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "sp_allSchoolLogoAndImages");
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


public void AcademicSessionMaster(AcademicSession eqb, int schoolId, out int ResultCaller, out string msgOutCaller, string Mode)
{
    using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
    {
        SqlCommand cmd = new SqlCommand("cmspSessionMaster_Crud", con);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@SessionID", eqb.SessionId);
        cmd.Parameters.AddWithValue("@SessionName", eqb.SessionName);
        cmd.Parameters.AddWithValue("@EnteredBy", eqb.UserId);
        cmd.Parameters.AddWithValue("@SchoolID", schoolId);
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
        public void RoleMaster(RoleMaster eqb, out int ResultCaller, out string msgOutCaller, string Mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("cmspRoleMaster_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                // AspNetRoles.Id is a GUID string (ASP.NET Identity)
                cmd.Parameters.AddWithValue("@RoleID", (object)eqb.RoleID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@roleName", eqb.RoleName);
                cmd.Parameters.AddWithValue("@EnteredBy", eqb.UserId);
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

        public void BoardMaster(Board eqb, out int ResultCaller, out string msgOutCaller, string Mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("cmspBoard_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EnteredBy", eqb.UserId);

                cmd.Parameters.AddWithValue("@BoardID", eqb.BoardId);
                cmd.Parameters.AddWithValue("@Board", eqb.board);
                cmd.Parameters.AddWithValue("@BoardCode", eqb.BoardCode);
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

        public void ClassMaster(Class eqb, int schoolId, out int ResultCaller, out string msgOutCaller, string Mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("cmspClass_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Parameters.AddWithValue("@EnteredBy", eqb.UserId);

                cmd.Parameters.AddWithValue("@classId", eqb.ClassId);
                cmd.Parameters.AddWithValue("@Class", eqb.ClassName);
                cmd.Parameters.AddWithValue("@OrderNo", eqb.ClassOrderNo);
                cmd.Parameters.AddWithValue("@SchoolID", schoolId);
                cmd.Parameters.AddWithValue("@optMode", Mode);
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                msgOutCaller = cmd.Parameters["@msgOut"].Value.ToString();
                ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);

                // Save SectionName and auto-generate OrderNo based on class name
                int classId = ResultCaller > 0 ? ResultCaller : eqb.ClassId;
                if (classId > 0)
                {
                    string className = eqb.ClassName.Trim().ToUpper();
                    int autoOrder = GetClassOrderNo(className, con);
                    SqlCommand cmdSec = new SqlCommand(@"
                        UPDATE Class SET ClassSectionName = @SectionName, OrderNo = @OrderNo WHERE classId = @classId
                    ", con);
                    cmdSec.Parameters.AddWithValue("@SectionName", (object)eqb.SectionName ?? DBNull.Value);
                    cmdSec.Parameters.AddWithValue("@OrderNo", autoOrder);
                    cmdSec.Parameters.AddWithValue("@classId", classId);
                    cmdSec.ExecuteNonQuery();
                }
            }
        }


        private int GetClassOrderNo(string className, SqlConnection con)
        {
            // Auto-assign order based on class name: Nursery=1, LKG=2, UKG=3, 1=4, 2=5...
            className = className.Trim().ToUpper().Replace(" ", "");
            if (className == "NURSERY" || className == "NUR") return 1;
            if (className == "LKG" || className == "JR") return 2;
            if (className == "UKG" || className == "SR") return 3;

            // Try to extract number: "1ST", "2ND", "3RD", "4TH", "1", "2", etc.
            string numStr = System.Text.RegularExpressions.Regex.Replace(className, "[^0-9]", "");
            if (!string.IsNullOrEmpty(numStr) && int.TryParse(numStr, out int num))
            {
                return num + 3; // 1st=4, 2nd=5, ..., 12th=15
            }

            // For unknown classes, assign next available order
            SqlCommand cmdMax = new SqlCommand("SELECT ISNULL(MAX(OrderNo), 0) + 1 FROM Class", con);
            int nextOrder = Convert.ToInt32(cmdMax.ExecuteScalar());
            return nextOrder;
        }

        public List<Country> LoadCountry(string Mode)
        {
            List<Country> mlst = new List<Country>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", Mode);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            Country detail = new Country();
                            detail.CountryID = Convert.ToInt32(row["CountryID"]);
                            detail.CountryName = Convert.ToString(row["Country"]);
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
        public List<state> LoadState(int id, string Mode)
        {
            List<state> mlst = new List<state>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", Mode);
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            state detail = new state();
                            detail.stateID = Convert.ToInt32(row["StateID"]);
                            detail.stateName = Convert.ToString(row["StateName"]);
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



        public List<state> LoadALLState(string Mode)
        {
            List<state> mlst = new List<state>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", Mode);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            state detail = new state();
                            detail.stateID = Convert.ToInt32(row["StateID"]);
                            detail.stateName = Convert.ToString(row["StateName"]);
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

        public List<City> LoadALLCity(string Mode)
        {
            List<City> mlst = new List<City>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", Mode);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            City detail = new City();
                            detail.cityID = Convert.ToInt32(row["cityID"]);
                            detail.CityName = Convert.ToString(row["cityName"]);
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

        public List<City> LoadCity(int id, string Mode)
        {
            List<City> mlst = new List<City>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("CommonBinderSetUP", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", Mode);
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            City detail = new City();
                            detail.cityID = Convert.ToInt32(row["cityID"]);
                            detail.CityName = Convert.ToString(row["cityName"]);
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

        public DataTable getClassData(int id, string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand(@"
                        SELECT classId, ClassName, OrderNo, ISNULL(ClassSectionName, '') AS SectionName
                        FROM Class WHERE classId = @classId
                    ", con);
                    cmd.Parameters.AddWithValue("@classId", id);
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

        public DataTable getStreamData(int id, string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("cmspStream_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", Mode);
                    cmd.Parameters.AddWithValue("@streamId", id);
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

        public DataTable getSessionData(int id, string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("cmspSessionMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", Mode);
                    cmd.Parameters.AddWithValue("@sessionID", id);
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
        public DataTable getRoleData(string id, string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("cmspRoleMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", Mode);
                    cmd.Parameters.AddWithValue("@RoleID", id);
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

        public DataTable getBoardData(int id, string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("cmspBoard_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", Mode);
                    cmd.Parameters.AddWithValue("@BoardID", id);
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

        public DataTable getSectionData(int id, string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("SP_seatAllocation", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", Mode);
                    cmd.Parameters.AddWithValue("@seatAllocationID", id);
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

        public void deleteClassData(int id, out int ResultCaller, out string msgOutCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("cmspClass_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@classId", id);
                cmd.Parameters.AddWithValue("@optMode", "deleteClass");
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

        public void deleteboardData(int id, out int ResultCaller, out string msgOutCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("cmspBoard_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@BoardID", id);
                cmd.Parameters.AddWithValue("@optMode", "deleteboard");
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

        public void deleteStreameData(int id, out int ResultCaller, out string msgOutCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("cmspStream_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@streamId", id);
                cmd.Parameters.AddWithValue("@optMode", "deleteStream");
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

        public void deleteSessionData(int id, out int ResultCaller, out string msgOutCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("cmspSessionMaster_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@sessionID", id);
                cmd.Parameters.AddWithValue("@optMode", "deletesession");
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
        public void deleteRoleData(string id, out int ResultCaller, out string msgOutCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("cmspRoleMaster_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@RoleID", id);
                cmd.Parameters.AddWithValue("@optMode", "deleteRole");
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

        public void deleteSectionData(int id, out int ResultCaller, out string msgOutCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("cmspSection_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@SectionID", id);
                cmd.Parameters.AddWithValue("@optMode", "deleteSectionData");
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


        public wingSetup getWinSetupdetails(int id)
        {
            wingSetup detail = new wingSetup();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("wingCrud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "GetWingSetupDetails");
                    cmd.Parameters.AddWithValue("@wingId", id);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            detail.wingId = id;
                            detail.WingName = Convert.ToString(row["wingName"]);
                            detail.schoolId = Convert.ToInt32(row["schoolId"]);
                            detail.Session = Convert.ToString(row["Session"]);
                            detail.EnquiryStartDate = Convert.ToString(row["EnquiryStartDate"]);
                            detail.EnquiryEndDate = Convert.ToString(row["EnquiryEndDate"]);
                            detail.AdmissionStartDate = Convert.ToString(row["AdmissionStartDate"]);
                            detail.RegistrationStartDate = Convert.ToString(row["RegistrationStartDate"]);
                            detail.RegistrationEndDate = Convert.ToString(row["RegistrationEndDate"]);
                            detail.AdmissionEndDate = Convert.ToString(row["AdmissionEndDate"]);
                            detail.AcademicSessionStartDate = Convert.ToString(row["AcademicSessionStartDate"]);
                            detail.AcademicSessionEndDate = Convert.ToString(row["AcademicSessionEndDate"]);
                        }
                    }
                    con.Close();
                }
                return detail;
            }
            catch (Exception ex)
            {
                return detail;
            }

        }

        public void SavewingSetUp(wingSetup obj, string userid, out int ResultCaller, out string msgOutCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("wingCrud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Session", obj.Session);
                cmd.Parameters.AddWithValue("@wingId", obj.wingId);
                cmd.Parameters.AddWithValue("@EnquiryStartDate", Convert.ToDateTime(obj.EnquiryStartDate == null ? "01/01/1990" : obj.EnquiryStartDate, ci).Date);
                cmd.Parameters.AddWithValue("@RegistrationStartDate", Convert.ToDateTime(obj.RegistrationStartDate == null ? "01/01/1990" : obj.RegistrationStartDate, ci).Date);
                cmd.Parameters.AddWithValue("@AcademicSessionStartDate", Convert.ToDateTime(obj.AcademicSessionStartDate == null ? "01/01/1990" : obj.AcademicSessionStartDate, ci).Date);
                cmd.Parameters.AddWithValue("@AdmissionStartDate", Convert.ToDateTime(obj.AdmissionStartDate == null ? "01/01/1990" : obj.AdmissionStartDate, ci).Date);
                cmd.Parameters.AddWithValue("@EnquiryEndDate", Convert.ToDateTime(obj.EnquiryEndDate == null ? "01/01/1990" : obj.EnquiryEndDate, ci).Date);
                cmd.Parameters.AddWithValue("@RegistrationEndDate", Convert.ToDateTime(obj.RegistrationEndDate == null ? "01/01/1990" : obj.RegistrationEndDate, ci).Date);
                cmd.Parameters.AddWithValue("@AcademicSessionEndDate", Convert.ToDateTime(obj.AcademicSessionEndDate == null ? "01/01/1990" : obj.AcademicSessionEndDate, ci).Date);
                cmd.Parameters.AddWithValue("@AdmissionEndDate", Convert.ToDateTime(obj.AdmissionEndDate == null ? "01/01/1990" : obj.AdmissionEndDate, ci).Date);
                cmd.Parameters.AddWithValue("@EnteredBy", userid);
                cmd.Parameters.AddWithValue("@Mode", "saveWingSetup");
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
        public void SeatAllocation(wing obj, string userid, out int ResultCaller, out string msgOutCaller, string Mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("SP_seatAllocation", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@sessionId", obj.SessionId);
                cmd.Parameters.AddWithValue("@wingId", obj.WingName);
                cmd.Parameters.AddWithValue("@streamID", obj.Stream);
                cmd.Parameters.AddWithValue("@classID", obj.Class);
                cmd.Parameters.AddWithValue("@capacity", obj.capacity);
                //cmd.Parameters.AddWithValue("@RegistrationFees", obj.RegistrationFees);
                cmd.Parameters.AddWithValue("@hdnAdmissionCategory", obj.hdnAdmissionCategory);

                cmd.Parameters.AddWithValue("@schoolID", obj.schoolId);
                cmd.Parameters.AddWithValue("@seatAllocationId", obj.seatallocationId);
                cmd.Parameters.AddWithValue("@EnteredBy", userid);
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
        public DataTable loadSeatAllocation(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("SP_seatAllocation", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "GetSeatAllocation");
                    cmd.Parameters.AddWithValue("@schoolId", id);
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

        public DataTable GetAllSessions()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("wingCrud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "GetAllSessions");
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    con.Open();
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                // log exception
            }
            return dt;
        }

        public DataTable getSeatAllocation(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("SP_seatAllocation", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "bindSeatAllocation");
                    cmd.Parameters.AddWithValue("@seatAllocationId", id);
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


        public int SaveAdmCatRegfeeAlloocation(int schseatAllocationidoolid, int AdmCategoryID, float RegistrationFees,string mode, out string message )
        {
            int result = -1;
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("SP_seatAllocation", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@seatAllocationId", schseatAllocationidoolid);

                cmd.Parameters.AddWithValue("@AdmCategoryID", AdmCategoryID);
                cmd.Parameters.AddWithValue("@RegistrationFees", RegistrationFees);
                cmd.Parameters.AddWithValue("@Mode", mode);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;

                con.Open();
                cmd.ExecuteNonQuery();
                result = Convert.ToInt32(cmd.Parameters["@Result"].Value);
                message = cmd.Parameters["@msgOut"].Value.ToString();

            }
            return result;
        }


        public int SaveSectionAllocation(int SectionAllocationId, int schseatAllocationidoolid, int SectionId, int capacity, string mode, out string message)
        {
            int result = -1;
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("SP_seatAllocation", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SectionAllocationId", SectionAllocationId);

                cmd.Parameters.AddWithValue("@seatAllocationId", schseatAllocationidoolid);
                cmd.Parameters.AddWithValue("@section", SectionId);
                cmd.Parameters.AddWithValue("@sectioncapacity", capacity);
                cmd.Parameters.AddWithValue("@Mode", mode);
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;

                con.Open();
                cmd.ExecuteNonQuery();
                result = Convert.ToInt32(cmd.Parameters["@Result"].Value);
                message = cmd.Parameters["@msgOut"].Value.ToString();

            }
            return result;
        }
        public List<UserSetup> getAllUsers()
        {
            List<UserSetup> users = new List<UserSetup>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("userSetup", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "getUserData");
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            UserSetup userSetup = new UserSetup();
                            userSetup.userId = Convert.ToString(row["Id"]);
                            userSetup.userName = Convert.ToString(row["UserName"]);
                            users.Add(userSetup);
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return users;
        }

        public int saveUserSetup(int schoolid, string userids)
        {
            int result = -1;
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("userSetup", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@schoolid", schoolid);
                cmd.Parameters.AddWithValue("@userids", userids);
                cmd.Parameters.AddWithValue("@optMode", "insert");
                cmd.Parameters.Add("@Result", SqlDbType.Int);
                cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                result = Convert.ToInt32(cmd.Parameters["@Result"].Value);
            }
            return result;
        }
        public string getallUserID( int SchoolId)
        {
            string result = "";
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("userSetup", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@optMode", "getallUserid");
                cmd.Parameters.AddWithValue("@SchoolId", SchoolId);
                cmd.Parameters.Add("@msgOut", SqlDbType.NVarChar,int.MaxValue);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                result = Convert.ToString(cmd.Parameters["@msgOut"].Value);
            }
            return result;
        }


        public string getgetAllRemainUsers()
        {
            string result = "";
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("userSetup", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@optMode", "getgetAllRemainUsers");
                cmd.Parameters.Add("@msgOut", SqlDbType.NVarChar, int.MaxValue);
                cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                result = Convert.ToString(cmd.Parameters["@msgOut"].Value);
            }
            return result;
        }


        /// <summary>
        /// Soft delete a login account: it can no longer sign in and disappears
        /// from every user list, but its history is kept. Admin / Super Admin only
        /// (enforced by the caller).
        /// </summary>
        public void DeleteUser(string userId, string deletedBy, out int result, out string message)
        {
            result = 0;
            message = "";
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("sp_userDetails", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@userID", userId);
                    cmd.Parameters.AddWithValue("@EntryBy", (object)deletedBy ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Mode", "DeleteUser");
                    cmd.Parameters.Add("@msgOut", SqlDbType.NVarChar, 100);
                    cmd.Parameters.Add("@Result", SqlDbType.Int);
                    cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                    cmd.Parameters["@Result"].Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();

                    message = Convert.ToString(cmd.Parameters["@msgOut"].Value);
                    result = cmd.Parameters["@Result"].Value == DBNull.Value
                        ? 0
                        : Convert.ToInt32(cmd.Parameters["@Result"].Value);
                }
            }
            catch (Exception ex)
            {
                result = 0;
                message = "Something went wrong while deleting the user.";
            }
        }

        public DataTable loadSchoolUserData()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("sp_userDetails", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "loadSchoolUserData");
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

        public DataTable loadUserRoleMaster()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("sp_userDetails", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", "loadUserRoleMaster");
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


        public DataTable loadRolePermissionMaster()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("cmspPermissionMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "loadRolePermissionMaster");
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


        public DataTable loadRoleEnqColMaster()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {


                    SqlCommand cmd = new SqlCommand("cmspPermissionMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "loadRoleEnqColMaster");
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

        public List<UserSetup> GetUsers(string Mode)
        {
            List<UserSetup> mlst = new List<UserSetup>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("sp_userDetails", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", Mode);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            UserSetup detail = new UserSetup();
                            detail.userId = Convert.ToString(row["userID"]);
                            detail.userName = Convert.ToString(row["userName"]);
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

        public List<RoleMaster> GetUserRoles(string userId,string Mode)
        {
            List<RoleMaster> mlst = new List<RoleMaster>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("sp_userDetails", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@Mode", Mode);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            RoleMaster detail = new RoleMaster();
                            detail.RoleID = Convert.ToString(row["RoleId"]);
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

        public void SaveUserRoleMaster(string userid, string roleIds, string EnteredBy, out int ResultCaller, out string msgOutCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("sp_userDetails", con);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Parameters.AddWithValue("@roleIds", roleIds);
                cmd.Parameters.AddWithValue("@userID", userid);
                cmd.Parameters.AddWithValue("@EntryBy", EnteredBy);
                cmd.Parameters.AddWithValue("@Mode", "SaveUserRoleMaster");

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

        // Admin: change a user's registered (login) email id
        public void UpdateUserEmail(string userid, string newEmail, string EnteredBy, out int ResultCaller, out string msgOutCaller)
        {
            ResultCaller = 0;
            msgOutCaller = "";
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("sp_userDetails", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@userID", userid);
                    cmd.Parameters.AddWithValue("@emailid", newEmail);
                    cmd.Parameters.AddWithValue("@EntryBy", EnteredBy);
                    cmd.Parameters.AddWithValue("@Mode", "UpdateUserEmail");

                    cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250);
                    cmd.Parameters.Add("@Result", SqlDbType.Int);
                    cmd.Parameters["@msgOut"].Direction = ParameterDirection.Output;
                    cmd.Parameters["@Result"].Direction = ParameterDirection.Output;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    msgOutCaller = Convert.ToString(cmd.Parameters["@msgOut"].Value);
                    ResultCaller = Convert.ToInt32(cmd.Parameters["@Result"].Value);
                }
            }
            catch (Exception ex)
            {
                ResultCaller = 0;
                msgOutCaller = "Something went wrong while updating email id.";
            }
        }


        public List<PermissionMaster> GetRolePermission(string roleID, string Mode)
        {
            List<PermissionMaster> mlst = new List<PermissionMaster>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("cmspPermissionMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@RoleId", roleID);
                    cmd.Parameters.AddWithValue("@optMode", Mode);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            PermissionMaster detail = new PermissionMaster();
                            detail.PermissionID = Convert.ToInt32(row["PermissionId"]);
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



        public List<ColumnGridMaster> GetRoleEnqColumn(string roleID,string TypeID, string Mode)
        {
            List<ColumnGridMaster> mlst = new List<ColumnGridMaster>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("cmspPermissionMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@RoleId", roleID);
                    cmd.Parameters.AddWithValue("@TypeID", TypeID);

                    cmd.Parameters.AddWithValue("@optMode", Mode);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            ColumnGridMaster detail = new ColumnGridMaster();
                            detail.ColumnID = Convert.ToInt32(row["EnquiryColumnID"]);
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

        public DataTable getPermissionData(int id, string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("cmspPermissionMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", Mode);
                    cmd.Parameters.AddWithValue("@PermissionID", id);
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

        public void PermissionMaster(PermissionMaster eqb, out int ResultCaller, out string msgOutCaller, string Mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("cmspPermissionMaster_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PermissionID", eqb.PermissionID);
                cmd.Parameters.AddWithValue("@PermissionName", eqb.PermissionName);
                cmd.Parameters.AddWithValue("@EnteredBy", eqb.UserId);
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


        public void deletePermissionData(int id, out int ResultCaller, out string msgOutCaller)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("cmspPermissionMaster_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PermissionID", id);
                cmd.Parameters.AddWithValue("@optMode", "deletePermission");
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

        public List<MainMenuModel> GetMainMenus(string Mode)
        {
            List<MainMenuModel> mlst = new List<MainMenuModel>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("cmspPermissionMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", Mode);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            MainMenuModel detail = new MainMenuModel();
                            detail.name = Convert.ToString(row["MainMenu"]);
                            detail.controller = Convert.ToString(row["Controller"]);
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

        public List<SubMainMenuModel> GetSubMainMenu(string controller, string Mode)
        {
            List<SubMainMenuModel> mlst = new List<SubMainMenuModel>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("cmspPermissionMaster_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@controller", controller);
                    cmd.Parameters.AddWithValue("@optMode", Mode);
                    con.Open();
                    SqlDataReader row = cmd.ExecuteReader();
                    if (row.HasRows)
                    {
                        while (row.Read())
                        {
                            SubMainMenuModel detail = new SubMainMenuModel();
                            detail.id = Convert.ToInt32(row["Id"]);
                            detail.controller = Convert.ToString(row["Controller"]);
                            detail.action = Convert.ToString(row["Action"]);
                            detail.name = Convert.ToString(row["SubMenuItem"]);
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

        public void SideBarPermission(SidebarPermissionModel eqb, out int ResultCaller, out string msgOutCaller, string Mode)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("cmspPermissionMaster_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@controller", eqb.ControlName);
                cmd.Parameters.AddWithValue("@Action", eqb.Action);
                cmd.Parameters.AddWithValue("@SubMenuId", eqb.SubMenuId);

                cmd.Parameters.AddWithValue("@MainMenuName", eqb.MainMenuName);
                cmd.Parameters.AddWithValue("@SubMenuName", eqb.ActionName);
                cmd.Parameters.AddWithValue("@PermissionID", eqb.PermissionId);

                cmd.Parameters.AddWithValue("@EnteredBy", eqb.UserId);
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

    }
}
