// using Microsoft.Data.SqlClient;
// using Microsoft.Extensions.Configuration;
// using System;
// using System.Data;
// using System.IO;
// using System.Security.Claims;
// using Microsoft.AspNetCore.Mvc;
// using System.Collections.Generic;
// using System.Drawing;

// namespace ERPSolutions.DAL
// {
//     public class HelperDAL
//     {
//         public IConfigurationRoot GetConnection()
//         {

//             var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appSettings.json").Build();

//             return builder;

//         }
//         public int getSchoolId(string userid )
//         {

//             int result =-1;
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 SqlCommand cmd = new SqlCommand("GetIDs", con);
//                 cmd.CommandType = CommandType.StoredProcedure;
//                 cmd.Parameters.AddWithValue("@optMode", "getSchoolId");
//                 cmd.Parameters.AddWithValue("@userid", userid);
//                 cmd.Parameters.Add("@result", SqlDbType.Int);
//                 cmd.Parameters["@result"].Direction = ParameterDirection.Output;
//                 con.Open();
//                 cmd.ExecuteNonQuery();
//                 result = Convert.ToInt32(cmd.Parameters["@result"].Value);
//             }
//             return result;
//         }
//         public int getStudentId(string userid)
//         {

//             int result = -1;
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 SqlCommand cmd = new SqlCommand("GetIDs", con);
//                 cmd.CommandType = CommandType.StoredProcedure;
//                 cmd.Parameters.AddWithValue("@optMode", "getStudentId");
//                 cmd.Parameters.AddWithValue("@userid", userid);
//                 cmd.Parameters.Add("@result", SqlDbType.Int);
//                 cmd.Parameters["@result"].Direction = ParameterDirection.Output;
//                 con.Open();
//                 cmd.ExecuteNonQuery();
//                 result = Convert.ToInt32(cmd.Parameters["@result"].Value);
//             }
//             return result;
//         }
//         public string getSchoolName(string userid)
//         {

//             string result = "";
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {
//                     SqlCommand cmd = new SqlCommand("GetIDs", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@optMode", "setSchoolId");
//                     cmd.Parameters.AddWithValue("@userName", userid);
//                     cmd.Parameters.Add("@schoolName", SqlDbType.NVarChar,200);
//                     cmd.Parameters["@schoolName"].Direction = ParameterDirection.Output;
//                     con.Open();
//                     cmd.ExecuteNonQuery();
//                     result = Convert.ToString(cmd.Parameters["@schoolName"].Value);
//                     con.Close();

//                 }
//             }
//             catch(Exception ex)
//             {

//             }
          
//             return result;
//         }

//         [HttpGet]
//         public List<Schoolist> GetSchools(string userEmail)
//         {
//             List<Schoolist> schools = new List<Schoolist>();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {
//                     SqlCommand cmd = new SqlCommand("GetIDs", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@optMode", "getAllSchool");
//                     cmd.Parameters.AddWithValue("@userName", userEmail);
//                     con.Open();
//                     using (var rdr = cmd.ExecuteReader())
//                     {
//                         while (rdr.Read())
//                         {
//                             schools.Add(new Schoolist
//                             {
//                                 SchoolId = Convert.ToInt32(rdr["SchoolId"]),
//                                 SchoolName = rdr["SchoolName"].ToString(),
//                                 IsActive = Convert.ToBoolean(rdr["isActive"])
//                             });
//                         }
//                     }
//                 }
//             }
//             catch(Exception ex)
//             {

//             }
//             return schools;
//         }
//         public void SetActiveSchool(string userEmail,int schoolId)
//         {

//             string result = "";
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {
//                     SqlCommand cmd = new SqlCommand("GetIDs", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@optMode", "SetActiveSchool");
//                     cmd.Parameters.AddWithValue("@userName", userEmail);
//                     cmd.Parameters.AddWithValue("@schoolId", schoolId);
//                     con.Open();
//                     cmd.ExecuteNonQuery();
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {

//             }
//         }

//         public class Schoolist
//         {
//             public int SchoolId { get; set; }
//             public string SchoolName { get; set; }
//             public bool IsActive { get; set; }
//         }
//     }
// }



using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using System.IO;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Drawing;

namespace ERPSolutions.DAL
{
    public class HelperDAL
    {
        public IConfigurationRoot GetConnection()
        {

            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appSettings.json").Build();

            return builder;

        }
        public int getSchoolId(string userid )
        {

            int result =-1;
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("GetIDs", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@optMode", "getSchoolId");
                cmd.Parameters.AddWithValue("@userid", userid);
                cmd.Parameters.Add("@result", SqlDbType.Int);
                cmd.Parameters["@result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                result = cmd.Parameters["@result"].Value != DBNull.Value
                    ? Convert.ToInt32(cmd.Parameters["@result"].Value)
                    : -1;
            }
            return result;
        }
        public int getStudentId(string userid)
        {

            int result = -1;
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("GetIDs", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@optMode", "getStudentId");
                cmd.Parameters.AddWithValue("@userid", userid);
                cmd.Parameters.Add("@result", SqlDbType.Int);
                cmd.Parameters["@result"].Direction = ParameterDirection.Output;
                con.Open();
                cmd.ExecuteNonQuery();
                result = cmd.Parameters["@result"].Value != DBNull.Value
                    ? Convert.ToInt32(cmd.Parameters["@result"].Value)
                    : -1;
            }
            return result;
        }
        public string getSchoolName(string userid)
        {

            string result = "";
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("GetIDs", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "setSchoolId");
                    cmd.Parameters.AddWithValue("@userName", userid);
                    cmd.Parameters.Add("@schoolName", SqlDbType.NVarChar,200);
                    cmd.Parameters["@schoolName"].Direction = ParameterDirection.Output;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    result = Convert.ToString(cmd.Parameters["@schoolName"].Value);
                    con.Close();

                }
            }
            catch(Exception ex)
            {

            }
          
            return result;
        }

        public int getCurrentSession(int schoolId)
        {
            int result = -1;
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    // "Current" session = the academic year that is actually running today,
                    // NOT the most recently inserted row. Deriving it from MAX(SessionID)
                    // breaks when an old session is added after the new one (e.g. 2026-2027
                    // is created, then 2018-2022 is re-inserted -> MAX picks the OLD session
                    // and the real current session gets treated as "previous").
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
                                // "2026-27" means 2027; "2026-2027" stays 2027
                                ey = ePart.Length == 2 ? (sy / 100) * 100 + int.Parse(ePart) : int.Parse(ePart);
                            }
                            startYears.Add(sy);
                            endYears.Add(ey);
                        }
                    }
                    con.Close();

                    DateTime now = DateTime.Now;
                    int todayYear = now.Year;
                    // Indian academic year runs Apr-Mar: a session starting this calendar year
                    // is current from April onward; Jan-Mar still belong to last year's session.
                    int targetStart = now.Month >= 4 ? todayYear : todayYear - 1;

                    // 1) exact academic-year match (e.g. "2026-2027" while today is Sept 2026)
                    for (int i = 0; i < ids.Count; i++)
                        if (startYears[i] == targetStart) return ids[i];

                    // 2) session whose year-range covers today (e.g. a "2018-2022" span)
                    for (int i = 0; i < ids.Count; i++)
                        if (startYears[i] != -1 && endYears[i] != -1 && startYears[i] <= todayYear && todayYear <= endYears[i])
                            return ids[i];

                    // 3) newest session that has already started (ids are ordered SessionID DESC)
                    for (int i = 0; i < ids.Count; i++)
                        if (startYears[i] != -1 && startYears[i] <= todayYear) return ids[i];

                    // 4) fallback: last inserted row (covers unparseable session names)
                    if (ids.Count > 0) return ids[0];
                }
            }
            catch (Exception ex)
            {

            }
            return result;
        }

        public string getNextRegistrationNo(int schoolId, int sessionId)
        {
            string result = null;
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("SELECT dbo.GetNextRegistrationNo(@schoolId, @sessionId)", con);
                    cmd.Parameters.AddWithValue("@schoolId", schoolId);
                    cmd.Parameters.AddWithValue("@sessionId", sessionId);
                    con.Open();
                    var value = cmd.ExecuteScalar();
                    if (value != null && value != DBNull.Value)
                    {
                        result = Convert.ToString(value);
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {

            }
            return result;
        }

        [HttpGet]
        public List<Schoolist> GetSchools(string userEmail)
        {
            List<Schoolist> schools = new List<Schoolist>();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("GetIDs", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "getAllSchool");
                    cmd.Parameters.AddWithValue("@userName", userEmail);
                    con.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            schools.Add(new Schoolist
                            {
                                SchoolId = Convert.ToInt32(rdr["SchoolId"]),
                                SchoolName = rdr["SchoolName"].ToString(),
                                IsActive = Convert.ToBoolean(rdr["isActive"])
                            });
                        }
                    }
                }
            }
            catch(Exception ex)
            {

            }
            return schools;
        }
        public void SetActiveSchool(string userEmail,int schoolId)
        {

            string result = "";
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("GetIDs", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@optMode", "SetActiveSchool");
                    cmd.Parameters.AddWithValue("@userName", userEmail);
                    cmd.Parameters.AddWithValue("@schoolId", schoolId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {

            }
        }

        public class Schoolist
        {
            public int SchoolId { get; set; }
            public string SchoolName { get; set; }
            public bool IsActive { get; set; }
        }
    }
}
