// using ERPSolutions.Models;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Identity;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Configuration;
// using Microsoft.Extensions.Logging;
// using System;
// using System.Collections.Generic;
// using System.Data;
// using System.Diagnostics;
// using System.Linq;
// using System.Security.Claims;
// using System.Threading.Tasks;
// using ERPSolutions.DAL;
// using static ERPSolutions.DAL.HelperDAL;

// namespace ERPSolutions.Controllers
// {
//     [Authorize]
//     public class HomeController : BaseController
//     {
//         private readonly UserManager<IdentityUser> _userManager;
//         private readonly ILogger<HomeController> _logger;
//         private readonly string _connectionString;

//         private readonly SignInManager<IdentityUser> _signInManager;
        

//         public HomeController(SignInManager<IdentityUser> signInManager, ILogger<HomeController> logger,UserManager<IdentityUser> userManager,IConfiguration configuration)
//         {
//             _logger = logger;
//             _signInManager = signInManager;
//             _userManager = userManager;
//             _connectionString = configuration.GetConnectionString("DefaultConnection") ?? configuration["ConnectionStrings:DefaultConnection"];

//         }

//         public async Task<IActionResult> Index()
//         {
//             if (!User.Identity.IsAuthenticated)
//             {
//                 return Redirect("/Identity/Account/Login");
//             }

//             // Get user
//             var user = await _userManager.GetUserAsync(User);
//             if (user == null)
//             {
//                 return Redirect("/Identity/Account/Login");
//             }

//             // Decide dashboard based on Identity Roles
//             try
//             {
//                 var roles = await _userManager.GetRolesAsync(user);
//                 string dashboard = GetDashboardForRoles(roles);
//                 if (!string.IsNullOrEmpty(dashboard))
//                 {
//                     if (dashboard == "StudentDashboard")
//                     {
//                         return RedirectToAction("Index", dashboard, new { area = "" });
//                     }
//                     else
//                     {
//                         return RedirectToAction(dashboard, "Home", new { area = "" });
//                     }
//                 }
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Failed to determine dashboard for user {Email}", user.Email);
//             }

//             return View();
//         }

//         private static string GetDashboardForRoles(IList<string> roles)
//         {
//             // Role precedence: SuperAdmin -> Admin -> Accountant -> Librarian -> Receptionist -> Staff -> Student -> Parent
//             if (roles.Contains("SuperAdmin")) return "SuperAdminDashboard";
//             if (roles.Contains("Admin")) return "AdminDashboard";
//             if (roles.Contains("Accountant")) return "AccountantDashboard";
//             if (roles.Contains("Librarian")) return "LibrarianDashboard";
//             if (roles.Contains("Receptionist")) return "ReceptionistDashboard";
//             if (roles.Contains("Staff")) return "EmployeeDashboard";
//             if (roles.Contains("Student")) return "StudentDashboard";
//             if (roles.Contains("Parent")) return "ParentDashboard";

//             return null;
//         }

//         // [Authorize(Roles = "SuperAdmin,Admin")]
//         // public IActionResult AdminDashboard()
//         // { 
//         //     return View();
//         // }


//         [Authorize(Roles = "SuperAdmin,Admin")]
// public IActionResult AdminDashboard()
// {
//     ViewBag.TotalStudents = 9;
//     ViewBag.TotalTeachers = 1;
//     ViewBag.TotalFees = "65,250";
//     ViewBag.TodayCollection = "0";
//     ViewBag.MonthlyDues = "27,700";
//     ViewBag.AdmittedCount = 9;
//     ViewBag.PendingCount = 2;
//     ViewBag.AdmittedPercent = 82;
//     ViewBag.PendingPercent = 18;
//     ViewBag.AdminCount = 1;
//     ViewBag.AccountantCount = 2;
//     ViewBag.LibrarianCount = 1;
//     ViewBag.TotalStaff = 5;

//     return View();
// }

//         [Authorize(Roles = "SuperAdmin,Admin,Accountant,Librarian,Receptionist,Staff")]
//         public IActionResult EmployeeDashboard()
//         { 
//             return View();
//         }

//         // [Authorize(Roles = "SuperAdmin")]
//         // public IActionResult SuperAdminDashboard()
//         // {
//         //     return View();
//         // }


// [Authorize(Roles = "SuperAdmin")]
// public IActionResult SuperAdminDashboard()
// {
//     ViewBag.TotalStudents = 9;
//     ViewBag.TotalTeachers = 1;
//     ViewBag.TotalFees = "65,250";
//     ViewBag.TodayCollection = "0";
//     ViewBag.MonthlyDues = "27,700";
//     ViewBag.AdmittedCount = 9;
//     ViewBag.PendingCount = 2;
//     ViewBag.AdmittedPercent = 82;
//     ViewBag.PendingPercent = 18;
//     ViewBag.AdminCount = 1;
//     ViewBag.AccountantCount = 2;
//     ViewBag.LibrarianCount = 1;
//     ViewBag.TotalStaff = 5;

//     return View();
// }

//         [Authorize(Roles = "Accountant")]
//         public IActionResult AccountantDashboard()
//         {
//             return View();
//         }

//         [Authorize(Roles = "Librarian")]
//         public IActionResult LibrarianDashboard()
//         {
//             return View();
//         }

//         [Authorize(Roles = "Receptionist")]
//         public IActionResult ReceptionistDashboard()
//         {
//             return View();
//         }

//         [Authorize(Roles = "Parent")]
//         public IActionResult ParentDashboard()
//         {
//             return View();
//         }
        
      

//         public IActionResult Privacy()
//         {
//             return View();
//         }

//         [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
//         public IActionResult Error()
//         {
//             return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
//         }

//         public IActionResult AccessDenied()
//         {
//             return View();

//             // test
//         }

//         [HttpGet]
//         public JsonResult GetSchools(string userEmail)
//         {
//             List<Schoolist> schools = new List<Schoolist>();
//             HelperDAL helperDAL = new HelperDAL();
//             schools = helperDAL.GetSchools(userEmail);
//             return new JsonResult(schools);
//         }

//         /// <summary>
//         /// Feeds the topbar bell with vehicle document expiry notifications for
//         /// the current user's school. Upcoming (expiring within 30 days) and
//         /// already-expired documents are returned separately so the UI can
//         /// style them differently.
//         /// </summary>
//         [HttpGet]
//         public JsonResult GetExpiryNotifications()
//         {
//             var result = new { count = 0, upcoming = new List<object>(), expired = new List<object>() };
//             try
//             {
//                 var claimsIdentity = (System.Security.Claims.ClaimsIdentity)this.User.Identity;
//                 var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
//                 string userid = claim != null ? claim.Value : "";
//                 if (string.IsNullOrEmpty(userid))
//                     return Json(result);

//                 HelperDAL hp = new HelperDAL();
//                 int schoolId = hp.getSchoolId(userid);
//                 if (schoolId <= 0)
//                     return Json(result);

//                 TransportDAL td = new TransportDAL();

//                 var upcoming = new List<object>();
//                 DataTable expiring = td.GetExpiringVehicleDocumentsForDisplay(schoolId);
//                 foreach (DataRow row in expiring.Rows)
//                 {
//                     string vehicleName = Convert.ToString(row["BusName"]);
//                     string docType = Convert.ToString(row["DocumentType"]);
//                     DateTime expiry = Convert.ToDateTime(row["ExpiryDate"]);
//                     int days = Convert.ToInt32(row["DaysToExpiry"]);
//                     upcoming.Add(new
//                     {
//                         type = "upcoming",
//                         title = $"Vehicle {vehicleName} - {docType}",
//                         message = $"expires on {expiry:dd MMM yyyy} ({days} day{(days == 1 ? "" : "s")} left)",
//                         url = "/Transport/Vehicle",
//                         days = days,
//                         expiryDate = expiry.ToString("yyyy-MM-dd")
//                     });
//                 }

//                 var expired = new List<object>();
//                 DataTable expiredDt = td.GetExpiredVehicleDocuments(schoolId);
//                 foreach (DataRow row in expiredDt.Rows)
//                 {
//                     string vehicleName = Convert.ToString(row["BusName"]);
//                     string docType = Convert.ToString(row["DocumentType"]);
//                     DateTime expiry = Convert.ToDateTime(row["ExpiryDate"]);
//                     expired.Add(new
//                     {
//                         type = "expired",
//                         title = $"Vehicle {vehicleName} - {docType}",
//                         message = $"expired on {expiry:dd MMM yyyy}",
//                         url = "/Transport/Vehicle",
//                         days = Convert.ToInt32(row["DaysToExpiry"]),
//                         expiryDate = expiry.ToString("yyyy-MM-dd")
//                     });
//                 }

//                 return Json(new { count = upcoming.Count + expired.Count, upcoming, expired });
//             }
//             catch (Exception ex)
//             {
//                 return Json(result);
//             }
//         }

//         [HttpPost]
//         public async Task<IActionResult> ChangeSchool(int schoolId, string userEmail)
//         {
//             HelperDAL helperDAL = new HelperDAL();
//             helperDAL.SetActiveSchool(userEmail, schoolId);

//             // 2️⃣ Get school name
//             string schoolName = helperDAL.getSchoolName(userEmail);

//             // 3️⃣ Update claim
//             var user = await _userManager.FindByEmailAsync(userEmail);
//             var claims = await _userManager.GetClaimsAsync(user);

//             var oldClaim = claims.FirstOrDefault(c => c.Type == "SchoolName");
//             if (oldClaim != null)
//                 await _userManager.RemoveClaimAsync(user, oldClaim);

//             await _userManager.AddClaimAsync(user,
//                 new Claim("SchoolName", schoolName));

//             await _signInManager.RefreshSignInAsync(user);

//             return Ok();
//         }




//     }
// }



using ERPSolutions.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using ERPSolutions.DAL;
using static ERPSolutions.DAL.HelperDAL;

namespace ERPSolutions.Controllers
{
    [Authorize]
    public class HomeController : BaseController
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ILogger<HomeController> _logger;
        private readonly string _connectionString;

        private readonly SignInManager<IdentityUser> _signInManager;


        public HomeController(SignInManager<IdentityUser> signInManager, ILogger<HomeController> logger, UserManager<IdentityUser> userManager, IConfiguration configuration)
        {
            _logger = logger;
            _signInManager = signInManager;
            _userManager = userManager;
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? configuration["ConnectionStrings:DefaultConnection"];

        }

        public async Task<IActionResult> Index()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Redirect("/Identity/Account/Login");
            }

            // Get user
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Redirect("/Identity/Account/Login");
            }

            // Decide dashboard based on Identity Roles
            try
            {
                var roles = await _userManager.GetRolesAsync(user);
                string dashboard = GetDashboardForRoles(roles);
                if (!string.IsNullOrEmpty(dashboard))
                {
                    if (dashboard == "StudentDashboard")
                    {
                        return RedirectToAction("Index", dashboard, new { area = "" });
                    }
                    else
                    {
                        return RedirectToAction(dashboard, "Home", new { area = "" });
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to determine dashboard for user {Email}", user.Email);
            }

            return View();
        }

        private static string GetDashboardForRoles(IList<string> roles)
        {
            // Role precedence: SuperAdmin -> Admin -> Accountant -> Librarian -> Receptionist -> Staff -> Student -> Parent
            // The role is stored in AspNetRoles as "Super Admin" (with a space) in
            // this database, so accept both spellings.
            if (roles.Contains("SuperAdmin") || roles.Contains("Super Admin")) return "SuperAdminDashboard";
            if (roles.Contains("Admin")) return "AdminDashboard";
             if (roles.Contains("Student")) return "StudentDashboard";
            if (roles.Contains("Parent")) return "ParentDashboard";
            if (roles.Contains("Accountant")) return "AccountantDashboard";
            if (roles.Contains("Librarian")) return "LibrarianDashboard";
            if (roles.Contains("Receptionist")) return "ReceptionistDashboard";
            // Staff dashboard: EmployeeDashboard (action + view exist and authorize Staff).
            // "StaffDashboard" was a 404 - no such action/view was ever created.
            if (roles.Contains("Staff")) return "EmployeeDashboard";
            // if (roles.Contains("Student")) return "StudentDashboard";
            // if (roles.Contains("Parent")) return "ParentDashboard";

            return null;
        }

        [Authorize(Roles = "SuperAdmin,Admin")]
        public IActionResult AdminDashboard()
        {
            try
            {
                var claimsIdentity = (System.Security.Claims.ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim != null ? claim.Value : "";
                HelperDAL hp = new HelperDAL();
                int schoolId = hp.getSchoolId(userid);
                int currentSessionId = hp.getCurrentSession(schoolId);

                using (var con = new Microsoft.Data.SqlClient.SqlConnection(_connectionString))
                {
                    con.Open();

                    // Total Students (AdmissionDetails has no IsDeleted column)
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand("SELECT COUNT(*) FROM AdmissionDetails WHERE SchoolID=@sid", con))
                    {
                        cmd.Parameters.AddWithValue("@sid", schoolId);
                        ViewBag.TotalStudents = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // Total Teachers (from AspNetUserRoles — EmployeeMaster has no Role column)
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(@"
                        SELECT COUNT(*) FROM AspNetUserRoles ur
                        INNER JOIN AspNetRoles r ON r.Id=ur.RoleId
                        WHERE r.Name IN ('Teacher','Staff')", con))
                    {
                        var result = cmd.ExecuteScalar();
                        ViewBag.TotalTeachers = result != DBNull.Value ? Convert.ToInt32(result) : 0;
                    }

                    // Total Fees Collected (ALL sessions)
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand("SELECT ISNULL(SUM(AmountPaid),0) FROM Fees_StudentMonthlyPayment WHERE IsCancelled=0", con))
                    {
                        decimal total = Convert.ToDecimal(cmd.ExecuteScalar());
                        ViewBag.TotalFees = total.ToString("N0");
                    }

                    // Today Collection
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand("SELECT ISNULL(SUM(AmountPaid),0) FROM Fees_StudentMonthlyPayment WHERE IsCancelled=0 AND CAST(PaymentDate AS DATE)=CAST(GETDATE() AS DATE)", con))
                    {
                        decimal today = Convert.ToDecimal(cmd.ExecuteScalar());
                        ViewBag.TodayCollection = today.ToString("N0");
                    }

                    // Monthly Dues (ALL sessions: total expected - total collected)
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(@"
                        SELECT ISNULL(SUM(d.Amount),0) - ISNULL((SELECT SUM(AmountPaid) FROM Fees_StudentMonthlyPayment WHERE IsCancelled=0),0)
                        FROM Fees_FeeStructureWizardDetail d
                        WHERE d.IsDeleted=0 AND d.IsActive=1", con))
                    {
                        decimal dues = Convert.ToDecimal(cmd.ExecuteScalar());
                        if (dues < 0) dues = 0;
                        ViewBag.MonthlyDues = dues.ToString("N0");
                    }

                    // Admin count
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand("SELECT COUNT(*) FROM AspNetUserRoles ur INNER JOIN AspNetRoles r ON r.Id=ur.RoleId WHERE r.Name='Admin'", con))
                    {
                        ViewBag.AdminCount = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // Accountant count
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand("SELECT COUNT(*) FROM AspNetUserRoles ur INNER JOIN AspNetRoles r ON r.Id=ur.RoleId WHERE r.Name='Accountant'", con))
                    {
                        ViewBag.AccountantCount = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // Librarian count
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand("SELECT COUNT(*) FROM AspNetUserRoles ur INNER JOIN AspNetRoles r ON r.Id=ur.RoleId WHERE r.Name='Librarian'", con))
                    {
                        ViewBag.LibrarianCount = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // Total Staff (all users with any role)
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand("SELECT COUNT(DISTINCT UserId) FROM AspNetUserRoles", con))
                    {
                        ViewBag.TotalStaff = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading AdminDashboard");
                ViewBag.TotalStudents = 0;
                ViewBag.TotalTeachers = 0;
                ViewBag.TotalFees = "0";
                ViewBag.TodayCollection = "0";
                ViewBag.MonthlyDues = "0";
                ViewBag.AdminCount = 0;
                ViewBag.AccountantCount = 0;
                ViewBag.LibrarianCount = 0;
                ViewBag.TotalStaff = 0;
            }

            return View();
        }

        [Authorize(Roles = "SuperAdmin,Admin,Accountant,Librarian,Receptionist,Staff")]
        public IActionResult EmployeeDashboard()
        {
            return View();
        }

        [Authorize(Roles = "SuperAdmin,Super Admin")]
        public IActionResult SuperAdminDashboard()
        {
            ViewBag.TotalStudents = 9;
            ViewBag.TotalTeachers = 1;
            ViewBag.TotalFees = "65,250";
            ViewBag.TodayCollection = "0";
            ViewBag.MonthlyDues = "27,700";
            ViewBag.AdmittedCount = 9;
            ViewBag.PendingCount = 2;
            ViewBag.AdmittedPercent = 82;
            ViewBag.PendingPercent = 18;
            ViewBag.AdminCount = 1;
            ViewBag.AccountantCount = 2;
            ViewBag.LibrarianCount = 1;
            ViewBag.TotalStaff = 5;

            return View();
        }

        [Authorize(Roles = "Accountant")]
        public IActionResult AccountantDashboard()
        {
            return View();
        }

        [Authorize(Roles = "Librarian")]
        public IActionResult LibrarianDashboard()
        {
            return View();
        }

        [Authorize(Roles = "Receptionist")]
        public IActionResult ReceptionistDashboard()
        {
            return View();
        }

        [Authorize(Roles = "Parent")]
        public IActionResult ParentDashboard()
        {
            return View();
        }



        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult AccessDenied()
        {
            return View();

            // test
        }

        [HttpGet]
        public JsonResult GetSchools(string userEmail)
        {
            List<Schoolist> schools = new List<Schoolist>();
            HelperDAL helperDAL = new HelperDAL();
            schools = helperDAL.GetSchools(userEmail);
            return new JsonResult(schools);
        }

        /// <summary>
        /// Feeds the topbar bell with vehicle document expiry notifications for
        /// the current user's school. Upcoming (expiring within 30 days) and
        /// already-expired documents are returned separately so the UI can
        /// style them differently.
        /// </summary>
        [HttpGet]
        public JsonResult GetExpiryNotifications()
        {
            var result = new { count = 0, upcoming = new List<object>(), expired = new List<object>() };
            try
            {
                var claimsIdentity = (System.Security.Claims.ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim != null ? claim.Value : "";
                if (string.IsNullOrEmpty(userid))
                    return Json(result);

                HelperDAL hp = new HelperDAL();
                int schoolId = hp.getSchoolId(userid);
                if (schoolId <= 0)
                    return Json(result);

                // Resolve the academic session selected in the topbar (cookie is
                // sent with this request automatically). Fall back to the school's
                // current session when nothing is selected yet.
                int sessionId = 0;
                string sessionCookie = Request.Cookies["SelectedSessionId"];
                if (!string.IsNullOrEmpty(sessionCookie))
                    int.TryParse(sessionCookie, out sessionId);
                if (sessionId <= 0)
                    sessionId = hp.getCurrentSession(schoolId);

                TransportDAL td = new TransportDAL();

                var upcoming = new List<object>();
                DataTable expiring = sessionId > 0
                    ? td.GetExpiringVehicleDocumentsForDisplay(schoolId, sessionId)
                    : td.GetExpiringVehicleDocumentsForDisplay(schoolId);
                foreach (DataRow row in expiring.Rows)
                {
                    string vehicleName = Convert.ToString(row["BusName"]);
                    string docType = Convert.ToString(row["DocumentType"]);
                    DateTime expiry = Convert.ToDateTime(row["ExpiryDate"]);
                    int days = Convert.ToInt32(row["DaysToExpiry"]);
                    upcoming.Add(new
                    {
                        type = "upcoming",
                        title = $"Vehicle {vehicleName} - {docType}",
                        message = $"expires on {expiry:dd MMM yyyy} ({days} day{(days == 1 ? "" : "s")} left)",
                        url = "/Transport/Vehicle",
                        days = days,
                        expiryDate = expiry.ToString("yyyy-MM-dd")
                    });
                }

                var expired = new List<object>();
                DataTable expiredDt = sessionId > 0
                    ? td.GetExpiredVehicleDocuments(schoolId, sessionId)
                    : td.GetExpiredVehicleDocuments(schoolId);
                foreach (DataRow row in expiredDt.Rows)
                {
                    string vehicleName = Convert.ToString(row["BusName"]);
                    string docType = Convert.ToString(row["DocumentType"]);
                    DateTime expiry = Convert.ToDateTime(row["ExpiryDate"]);
                    expired.Add(new
                    {
                        type = "expired",
                        title = $"Vehicle {vehicleName} - {docType}",
                        message = $"expired on {expiry:dd MMM yyyy}",
                        url = "/Transport/Vehicle",
                        days = Convert.ToInt32(row["DaysToExpiry"]),
                        expiryDate = expiry.ToString("yyyy-MM-dd")
                    });
                }

                return Json(new { count = upcoming.Count + expired.Count, upcoming, expired });
            }
            catch (Exception ex)
            {
                return Json(result);
            }
        }

        /// <summary>
        /// API: Returns monthly fee collection data for dashboard bar chart.
        /// MonthId 1=Apr, 2=May, ..., 12=Mar.
        /// Optional filter: "registration", "admission", "tuition", "examination", "all"
        /// </summary>
        [HttpGet]
        public JsonResult GetDashboardMonthlyCollection(string filter, int? sessionId)
        {
            try
            {
                var claimsIdentity = (System.Security.Claims.ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim != null ? claim.Value : "";
                HelperDAL hp = new HelperDAL();
                int schoolId = hp.getSchoolId(userid);

                var months = new[] { "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec", "Jan", "Feb", "Mar" };
                decimal[] monthly = new decimal[12];

                using (var con = new Microsoft.Data.SqlClient.SqlConnection(_connectionString))
                {
                    con.Open();
                    string sql = @"
                        SELECT p.MonthId, ISNULL(SUM(p.AmountPaid),0) as Total
                        FROM Fees_StudentMonthlyPayment p
                        LEFT JOIN Tbl_FeeHeadDetails fh ON fh.HeadId = p.FeeTypeId
                        WHERE p.IsCancelled=0
                          AND EXISTS (SELECT 1 FROM AdmissionDetails a WHERE a.StudentID=p.StudentId AND a.SchoolID=@sid)";

                    // Filter by session
                    if (sessionId.HasValue && sessionId.Value > 0)
                    {
                        sql += " AND p.AcademicSessionId=@sess";
                    }

                    // Apply filter by fee type name
                    if (!string.IsNullOrEmpty(filter) && filter.ToLower() != "all")
                    {
                        sql += " AND LOWER(fh.HeadName) LIKE '%' + @filter + '%'";
                    }
                    sql += " GROUP BY p.MonthId";

                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@sid", schoolId);
                        if (sessionId.HasValue && sessionId.Value > 0)
                            cmd.Parameters.AddWithValue("@sess", sessionId.Value);
                        if (!string.IsNullOrEmpty(filter) && filter.ToLower() != "all")
                            cmd.Parameters.AddWithValue("@filter", filter);

                        using (var rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                int monthId = Convert.ToInt32(rdr["MonthId"]);
                                if (monthId >= 1 && monthId <= 12)
                                    monthly[monthId - 1] = Convert.ToDecimal(rdr["Total"]);
                            }
                        }
                    }
                }

                var result = months.Select((m, i) => new { month = m, amount = monthly[i] }).ToList();
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new[] { new { month = "Error", amount = 0 } });
            }
        }

        /// <summary>
        /// API: Returns the fee type list for the dashboard's Monthly Fee Collection
        /// chart filter. Fee types are school-wise master data (same source as the
        /// Fees Report page / Fee Type master), not session-filtered.
        /// </summary>
        [HttpGet]
        public JsonResult GetFeeTypeListForGraph()
        {
            try
            {
                var claimsIdentity = (System.Security.Claims.ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim != null ? claim.Value : "";
                HelperDAL hp = new HelperDAL();
                int schoolId = hp.getSchoolId(userid);

                var list = new List<object>();
                using (var con = new Microsoft.Data.SqlClient.SqlConnection(_connectionString))
                {
                    con.Open();
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(
                        "SELECT DISTINCT LTRIM(RTRIM(HeadName)) AS HeadName FROM Tbl_FeeHeadDetails WHERE IsDeleted = 0 AND SchoolId = @sid ORDER BY HeadName", con))
                    {
                        cmd.Parameters.AddWithValue("@sid", schoolId);
                        using (var rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                string name = Convert.ToString(rdr["HeadName"]);
                                if (!string.IsNullOrWhiteSpace(name))
                                    list.Add(new { name = name });
                            }
                        }
                    }
                }

                return Json(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message, data = new List<object>() });
            }
        }

        /// <summary>
        /// API: Returns monthly dues data for dashboard line chart.
        /// Dues = expected fees per month - collected fees per month.
        /// </summary>
        [HttpGet]
        public JsonResult GetDashboardMonthlyDues(int? sessionId)
        {
            try
            {
                var claimsIdentity = (System.Security.Claims.ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim != null ? claim.Value : "";
                HelperDAL hp = new HelperDAL();
                int schoolId = hp.getSchoolId(userid);

                var months = new[] { "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec", "Jan", "Feb", "Mar" };
                decimal[] expected = new decimal[12];
                decimal[] collected = new decimal[12];
                decimal[] dues = new decimal[12];

                using (var con = new Microsoft.Data.SqlClient.SqlConnection(_connectionString))
                {
                    con.Open();

                    // Expected per month from fee structure (filtered by ACTIVE SCHOOL + session)
                    string expectedSql = "SELECT d.MonthId, ISNULL(SUM(d.Amount),0) as Total FROM Fees_FeeStructureWizardDetail d WHERE d.IsDeleted=0 AND d.IsActive=1 AND d.SchoolId=@sid";
                    if (sessionId.HasValue && sessionId.Value > 0) expectedSql += " AND d.AcademicSessionId=@sess";
                    expectedSql += " GROUP BY d.MonthId";
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(expectedSql, con))
                    {
                        cmd.Parameters.AddWithValue("@sid", schoolId);
                        if (sessionId.HasValue && sessionId.Value > 0)
                            cmd.Parameters.AddWithValue("@sess", sessionId.Value);
                        using (var rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                int m = Convert.ToInt32(rdr["MonthId"]);
                                if (m >= 1 && m <= 12) expected[m - 1] = Convert.ToDecimal(rdr["Total"]);
                            }
                        }
                    }

                    // Collected per month (filtered by ACTIVE SCHOOL + session)
                    string collectedSql = @"SELECT p.MonthId, ISNULL(SUM(p.AmountPaid),0) as Total
                        FROM Fees_StudentMonthlyPayment p
                        WHERE p.IsCancelled=0
                          AND EXISTS (SELECT 1 FROM AdmissionDetails a WHERE a.StudentID=p.StudentId AND a.SchoolID=@sid)";
                    if (sessionId.HasValue && sessionId.Value > 0) collectedSql += " AND p.AcademicSessionId=@sess2";
                    collectedSql += " GROUP BY p.MonthId";
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(collectedSql, con))
                    {
                        cmd.Parameters.AddWithValue("@sid", schoolId);
                        if (sessionId.HasValue && sessionId.Value > 0)
                            cmd.Parameters.AddWithValue("@sess2", sessionId.Value);
                        using (var rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                int m = Convert.ToInt32(rdr["MonthId"]);
                                if (m >= 1 && m <= 12) collected[m - 1] = Convert.ToDecimal(rdr["Total"]);
                            }
                        }
                    }
                }

                // Dues = max(0, expected - collected)
                for (int i = 0; i < 12; i++)
                {
                    dues[i] = expected[i] - collected[i];
                    if (dues[i] < 0) dues[i] = 0;
                }

                var result = months.Select((m, i) => new { month = m, expected = expected[i], collected = collected[i], dues = dues[i] }).ToList();
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new[] { new { month = "Error", expected = 0, collected = 0, dues = 0 } });
            }
        }

        /// <summary>
        /// API: Returns dashboard stat card data filtered by topbar session.
        /// Pass sessionId=0 or omit for ALL sessions.
        /// </summary>
        [HttpGet]
        public JsonResult GetDashboardStats(int? sessionId)
        {
            try
            {
                var claimsIdentity = (System.Security.Claims.ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim != null ? claim.Value : "";
                HelperDAL hp = new HelperDAL();
                int schoolId = hp.getSchoolId(userid);

                int totalStudents = 0;
                int totalTeachers = 0;
                decimal totalFees = 0;
                decimal todayCollection = 0;
                decimal monthlyDues = 0;

                using (var con = new Microsoft.Data.SqlClient.SqlConnection(_connectionString))
                {
                    con.Open();

                    // Total Students - filtered by session if provided (AdmissionDetails has no IsDeleted column)
                    string studentSql = "SELECT COUNT(*) FROM AdmissionDetails WHERE SchoolID=@sid";
                    if (sessionId.HasValue && sessionId.Value > 0)
                        studentSql += " AND Session=@sess";
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(studentSql, con))
                    {
                        cmd.Parameters.AddWithValue("@sid", schoolId);
                        if (sessionId.HasValue && sessionId.Value > 0)
                            cmd.Parameters.AddWithValue("@sess", sessionId.Value);
                        totalStudents = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // Total Teachers (from AspNetUserRoles — EmployeeMaster has no Role column)
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(@"
                        SELECT COUNT(*) FROM AspNetUserRoles ur
                        INNER JOIN AspNetRoles r ON r.Id=ur.RoleId
                        WHERE r.Name IN ('Teacher','Staff')", con))
                    {
                        var result = cmd.ExecuteScalar();
                        totalTeachers = result != DBNull.Value ? Convert.ToInt32(result) : 0;
                    }

                    // Total Fees Collected - filtered by ACTIVE SCHOOL (+ session if provided)
                    string feesSql = @"SELECT ISNULL(SUM(p.AmountPaid),0) FROM Fees_StudentMonthlyPayment p
                        WHERE p.IsCancelled=0
                          AND EXISTS (SELECT 1 FROM AdmissionDetails a WHERE a.StudentID=p.StudentId AND a.SchoolID=@sid)";
                    if (sessionId.HasValue && sessionId.Value > 0)
                        feesSql += " AND p.AcademicSessionId=@sess";
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(feesSql, con))
                    {
                        cmd.Parameters.AddWithValue("@sid", schoolId);
                        if (sessionId.HasValue && sessionId.Value > 0)
                            cmd.Parameters.AddWithValue("@sess", sessionId.Value);
                        totalFees = Convert.ToDecimal(cmd.ExecuteScalar());
                    }

                    // Today Collection - filtered by ACTIVE SCHOOL (+ session)
                    string todaySql = @"SELECT ISNULL(SUM(p.AmountPaid),0) FROM Fees_StudentMonthlyPayment p
                        WHERE p.IsCancelled=0
                          AND CAST(p.PaymentDate AS DATE)=CAST(GETDATE() AS DATE)
                          AND EXISTS (SELECT 1 FROM AdmissionDetails a WHERE a.StudentID=p.StudentId AND a.SchoolID=@sid)";
                    if (sessionId.HasValue && sessionId.Value > 0)
                        todaySql += " AND p.AcademicSessionId=@sess";
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(todaySql, con))
                    {
                        cmd.Parameters.AddWithValue("@sid", schoolId);
                        if (sessionId.HasValue && sessionId.Value > 0)
                            cmd.Parameters.AddWithValue("@sess", sessionId.Value);
                        todayCollection = Convert.ToDecimal(cmd.ExecuteScalar());
                    }

                    // Monthly Dues - filtered by ACTIVE SCHOOL (+ session)
                    string duesSql = @"
                        SELECT ISNULL(SUM(d.Amount),0) - ISNULL((
                            SELECT ISNULL(SUM(p.AmountPaid),0) FROM Fees_StudentMonthlyPayment p
                            WHERE p.IsCancelled=0{0}
                              AND EXISTS (SELECT 1 FROM AdmissionDetails a WHERE a.StudentID=p.StudentId AND a.SchoolID=@sid)
                        ),0)
                        FROM Fees_FeeStructureWizardDetail d
                        WHERE d.IsDeleted=0 AND d.IsActive=1 AND d.SchoolId=@sid{1}";
                    string sessFilterPayment = sessionId.HasValue && sessionId.Value > 0 ? " AND p.AcademicSessionId=@sess" : "";
                    string sessFilterStructure = sessionId.HasValue && sessionId.Value > 0 ? " AND d.AcademicSessionId=@sess" : "";
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(string.Format(duesSql, sessFilterPayment, sessFilterStructure), con))
                    {
                        cmd.Parameters.AddWithValue("@sid", schoolId);
                        if (sessionId.HasValue && sessionId.Value > 0)
                            cmd.Parameters.AddWithValue("@sess", sessionId.Value);
                        monthlyDues = Convert.ToDecimal(cmd.ExecuteScalar());
                        if (monthlyDues < 0) monthlyDues = 0;
                    }
                }

                return Json(new
                {
                    totalStudents,
                    totalTeachers,
                    totalFees = totalFees.ToString("N0"),
                    todayCollection = todayCollection.ToString("N0"),
                    monthlyDues = monthlyDues.ToString("N0")
                });
            }
            catch (Exception ex)
            {
                return Json(new { totalStudents = 0, totalTeachers = 0, totalFees = "0", todayCollection = "0", monthlyDues = "0" });
            }
        }

        /// <summary>
        /// API: Returns staff role counts for dashboard staff cards.
        /// </summary>
        [HttpGet]
        public JsonResult GetDashboardStaffCounts()
        {
            try
            {
                var claimsIdentity = (System.Security.Claims.ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim != null ? claim.Value : "";
                HelperDAL hp = new HelperDAL();
                int schoolId = hp.getSchoolId(userid);

                int adminCount = 0, accountantCount = 0, librarianCount = 0, totalStaff = 0;

                using (var con = new Microsoft.Data.SqlClient.SqlConnection(_connectionString))
                {
                    con.Open();

                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand("SELECT COUNT(*) FROM AspNetUserRoles ur INNER JOIN AspNetRoles r ON r.Id=ur.RoleId WHERE r.Name='Admin'", con))
                    {
                        adminCount = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand("SELECT COUNT(*) FROM AspNetUserRoles ur INNER JOIN AspNetRoles r ON r.Id=ur.RoleId WHERE r.Name='Accountant'", con))
                    {
                        accountantCount = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand("SELECT COUNT(*) FROM AspNetUserRoles ur INNER JOIN AspNetRoles r ON r.Id=ur.RoleId WHERE r.Name='Librarian'", con))
                    {
                        librarianCount = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand("SELECT COUNT(DISTINCT UserId) FROM AspNetUserRoles", con))
                    {
                        totalStaff = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }

                return Json(new { adminCount, accountantCount, librarianCount, totalStaff });
            }
            catch (Exception ex)
            {
                return Json(new { adminCount = 0, accountantCount = 0, librarianCount = 0, totalStaff = 0 });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ChangeSchool(int schoolId, string userEmail)
        {
            HelperDAL helperDAL = new HelperDAL();
            helperDAL.SetActiveSchool(userEmail, schoolId);

            // 2️⃣ Get school name
            string schoolName = helperDAL.getSchoolName(userEmail);

            // 3️⃣ Update claim
            var user = await _userManager.FindByEmailAsync(userEmail);
            var claims = await _userManager.GetClaimsAsync(user);

            var oldClaim = claims.FirstOrDefault(c => c.Type == "SchoolName");
            if (oldClaim != null)
                await _userManager.RemoveClaimAsync(user, oldClaim);

            await _userManager.AddClaimAsync(user,
                new Claim("SchoolName", schoolName));

            await _signInManager.RefreshSignInAsync(user);

            return Ok();
        }

        // Login History Page (Admin only)
        [Authorize]
        public IActionResult LoginHistory()
        {
            return View();
        }

        [Authorize]
        [HttpGet]
        public JsonResult GetLoginHistory()
        {
            try
            {
                using var con = new Microsoft.Data.SqlClient.SqlConnection(_connectionString);
                con.Open();
                var cmd = new Microsoft.Data.SqlClient.SqlCommand(@"
                    SELECT TOP 500
                        Id, UserEmail, IPAddress,
                        CONVERT(VARCHAR(20), LoginTime, 120) AS LoginTime,
                        CASE WHEN LogoutTime IS NULL THEN '-' ELSE CONVERT(VARCHAR(20), LogoutTime, 120) END AS LogoutTime,
                        ISNULL(BrowserInfo, '') AS BrowserInfo,
                        Status
                    FROM LoginAudit
                    ORDER BY Id DESC", con);
                var dt = new DataTable();
                using var da = new Microsoft.Data.SqlClient.SqlDataAdapter(cmd);
                da.Fill(dt);

                var rows = new List<Dictionary<string, object>>();
                foreach (DataRow row in dt.Rows)
                {
                    var dict = new Dictionary<string, object>();
                    foreach (DataColumn col in dt.Columns)
                    {
                        dict[col.ColumnName] = row[col];
                    }
                    rows.Add(dict);
                }
                return Json(rows);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load login history");
                return Json(new List<object>());
            }
        }

        // Delete old login audit records (cleanup)
        [Authorize]
        [HttpPost]
        public JsonResult ClearOldAudit(int days = 90)
        {
            try
            {
                using var con = new Microsoft.Data.SqlClient.SqlConnection(_connectionString);
                con.Open();
                var cmd = new Microsoft.Data.SqlClient.SqlCommand($@"
                    DELETE FROM LoginAudit
                    WHERE LoginTime < DATEADD(DAY, -{days}, GETDATE())", con);
                int deleted = cmd.ExecuteNonQuery();
                return Json(new { success = true, deleted = deleted });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to clear old audit records");
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// API: holiday calendar for the dashboard - school holidays of the
        /// requested month (defaults to the current month). Staff leaves are
        /// deliberately left out; they are listed on the Staff Leaves page.
        /// </summary>
        [Authorize]
        [HttpGet]
        public JsonResult GetCalendarEvents(int? year, int? month, int? sessionId)
        {
            try
            {
                var claimsIdentity = (System.Security.Claims.ClaimsIdentity)this.User.Identity;
                var claim = claimsIdentity.FindFirst(System.Security.Claims.ClaimTypes.Email);
                string userid = claim != null ? claim.Value : "";
                HelperDAL hp = new HelperDAL();
                int schoolId = hp.getSchoolId(userid);

                int calYear = (year.HasValue && year.Value >= 1900) ? year.Value : DateTime.Now.Year;
                int calMonth = (month.HasValue && month.Value >= 1 && month.Value <= 12) ? month.Value : DateTime.Now.Month;

                var lm = new DAL.LeaveManagementDAL();
                System.Data.DataTable dt = lm.GetCalendarEvents(schoolId, calYear, calMonth, out string error);
                if (!string.IsNullOrEmpty(error))
                    _logger?.LogWarning("Holiday calendar: {Error}", error);

                var events = new List<object>();
                foreach (System.Data.DataRow r in dt.Rows)
                {
                    events.Add(new
                    {
                        eventDate = Convert.ToString(r["eventDate"]),
                        eventTitle = Convert.ToString(r["eventTitle"]),
                        eventType = Convert.ToString(r["eventType"]),
                        eventDetail = Convert.ToString(r["eventDetail"])
                    });
                }

                return Json(events);
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Failed to load holiday calendar events");
                return Json(new List<object>());
            }
        }
    }
}