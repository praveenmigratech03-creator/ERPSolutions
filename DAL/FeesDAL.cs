// using ERPSolutions.Models;
// using Microsoft.Data.SqlClient;
// using Microsoft.Extensions.Configuration;
// using Microsoft.Graph.CallRecords;
// using System;
// using System.Collections.Generic;
// using System.Data;
// using System.Drawing;
// using System.Globalization;
// using System.IO;
// using System.Linq;
// using System.Threading.Tasks;

// namespace ERPSolutions.DAL
// {
//     public class FeesDal
//     {
//         int ResultCaller;
//         string msgOutCaller;
//         CultureInfo ci = new CultureInfo("en-GB");
//         public IConfigurationRoot GetConnection()

//         {

//             var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appSettings.json").Build();

//             return builder;

//         }
//         public DataTable GetHeadCategories(string Mode)
//         {
//             DataTable dt = new DataTable();

//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {
//                     SqlCommand cmd = new SqlCommand("FeesHead_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;


//                     cmd.Parameters.AddWithValue("@Mode", Mode);

//                     // Output Params
//                     cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
//                     cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//             }
//             catch (Exception ex)
//             {
//                 return dt;
//             }

//             return dt;
//         }
//         public DataTable FeeHead_Crud_Query(string mode, int? schoolId = null, int? feeHeadId = null)
//         {
//             var dt = new DataTable();
//             try
//             {
//                 using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
//                 using var cmd = new SqlCommand("FeesHead_Crud", con) { CommandType = CommandType.StoredProcedure };
//                 cmd.Parameters.AddWithValue("@Mode", mode);
//                 cmd.Parameters.AddWithValue("@FeeHeadId", (object?)feeHeadId ?? DBNull.Value);
//                 cmd.Parameters.AddWithValue("@SchoolId", (object?)schoolId ?? DBNull.Value);
//                 // Output Params
//                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
//                 cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

//                 using var da = new SqlDataAdapter(cmd);
//                 da.Fill(dt);
//             }
//             catch (Exception)
//             {
//                 return dt;
//             }
//             return dt;
//         }


//         public int DeleteFeeHead(int id)
//         {
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {


//                 SqlCommand cmd = new SqlCommand("FeesHead_Crud", con);
//                 cmd.CommandType = CommandType.StoredProcedure;

//                 cmd.Parameters.AddWithValue("@FeeHeadId", id);
//                 cmd.Parameters.AddWithValue("@Mode", "Delete");
//                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
//                 cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

//                 con.Open();
//                 cmd.ExecuteNonQuery();
//                 int result = 0;
//                 if (cmd.Parameters["@Result"].Value != DBNull.Value)
//                     int.TryParse(cmd.Parameters["@Result"].Value.ToString(), out result);

//                 // optional: string msg = cmd.Parameters["@msgOut"].Value?.ToString();

//                 return result;
//             }
//         }
//         public DataTable GetHeadTypes(string Mode)
//         {
//             DataTable dt = new DataTable();
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {
//                     SqlCommand cmd = new SqlCommand("FeesHead_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@Mode", Mode);
//                     cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
//                     cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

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

//         // add this method inside the FeesDal class


//                 public DataTable GetDropdownlist(string mode, int? academicSessionId = null, int? schoolId = null)
//         {
//             var dt = new DataTable();
//             try
//             {
//                 using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
//                 using var cmd = new SqlCommand("Fee_Dropdownlist", con) { CommandType = CommandType.StoredProcedure };
//                 cmd.Parameters.AddWithValue("@Mode", mode);
//                 cmd.Parameters.AddWithValue("@AcademicSessionId", academicSessionId ?? 0);
//                 cmd.Parameters.AddWithValue("@SchoolId", schoolId ?? 0);

//                 using var da = new SqlDataAdapter(cmd);
//                 da.Fill(dt);
//             }
//             catch (Exception)
//             {
//                 // log if you have logger
//             }
//             return dt;
//         }

//         public int SaveFeeHead(ERPSolutions.Models.FeeHead fh, string Mode, string userID, int SchoolID, out string errorMsg)
//         {
//             errorMsg = "";
//             try
//             {
//                 using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//                 {
//                     SqlCommand cmd = new SqlCommand("FeesHead_Crud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;

//                     cmd.Parameters.AddWithValue("@FeeHeadId", fh.FeeHeadId);
//                     cmd.Parameters.AddWithValue("@HeadName", fh.HeadName ?? string.Empty);
//                     cmd.Parameters.AddWithValue("@HeadPrintName", fh.HeadPrintName ?? string.Empty);
//                     cmd.Parameters.AddWithValue("@PriorityNo", (object)fh.PriorityNo ?? DBNull.Value);
//                     cmd.Parameters.AddWithValue("@Remark", fh.Remark ?? string.Empty);
//                     cmd.Parameters.AddWithValue("@IsConcessionApplicable", fh.IsConcessionApplicable);
//                     cmd.Parameters.AddWithValue("@IsFineApplicable", fh.IsFineApplicable);
//                     cmd.Parameters.AddWithValue("@ITR", fh.ITR);
//                     cmd.Parameters.AddWithValue("@IsLateAdmissionWaiver", fh.IsLateAdmissionWaiver);
//                     cmd.Parameters.AddWithValue("@SchoolId", SchoolID);

//                     if (Mode == "Create")
//                         cmd.Parameters.AddWithValue("@EnteredBy", userID);
//                     else
//                         cmd.Parameters.AddWithValue("@ModifyBy", userID);

//                     cmd.Parameters.AddWithValue("@Mode", Mode);

//                     cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
//                     cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

//                     con.Open();
//                     cmd.ExecuteNonQuery();

//                     int result = 0;
//                     if (cmd.Parameters["@Result"].Value != DBNull.Value)
//                         int.TryParse(cmd.Parameters["@Result"].Value.ToString(), out result);

//                     if (cmd.Parameters["@msgOut"].Value != DBNull.Value)
//                         errorMsg = cmd.Parameters["@msgOut"].Value.ToString();

//                     return result;
//                 }
//             }
//             catch (Exception ex)
//             {
//                 errorMsg = ex.Message;
//                 return -1;
//             }
//         }

//         public int SaveFeeType(ERPSolutions.Models.FeeType fh, List<ERPSolutions.Models.FeeTypeInstallment> installments, string Mode, string userID, int SchoolID)
//         {
//             int result = 0;
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 SqlCommand cmd = new SqlCommand("FeeType_CRUD", con);
//                 cmd.CommandType = CommandType.StoredProcedure;

//                 con.Open();

//                 foreach (var ins in installments)
//                 {
//                     cmd.Parameters.Clear();

//                     cmd.Parameters.AddWithValue("@FeeTypeId", fh.FeeTypeId);
//                     cmd.Parameters.AddWithValue("@AcademicSessionId", fh.AcademicSessionId);
//                     cmd.Parameters.AddWithValue("@FeeTypeName", fh.FeeTypeName ?? string.Empty);
//                     cmd.Parameters.AddWithValue("@InstallmentTypeId", (object)fh.InstallmentTypeId ?? DBNull.Value);
//                     cmd.Parameters.AddWithValue("@UserId", userID);
//                     cmd.Parameters.AddWithValue("@InstallmentNumber", ins.Installid);
//                     cmd.Parameters.AddWithValue("@DueDate", (object?)ins.DueDate ?? DBNull.Value);
//                     cmd.Parameters.AddWithValue("@InvoiceDate", (object?)ins.InvoiceDate ?? DBNull.Value);
//                     cmd.Parameters.AddWithValue("@Mode", Mode);

//                     cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
//                     cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

//                     cmd.ExecuteNonQuery();

//                     if (cmd.Parameters["@Result"].Value != DBNull.Value)
//                         int.TryParse(cmd.Parameters["@Result"].Value.ToString(), out result);
//                 }

//                 con.Close();

//                 return result;

//             }
//         }


//         public DataTable GetInstallmentsForType(string mode, int? schoolId = null, int? installmentTypeId = null, int? FeeTypeId = null)
//         {
//             var dt = new DataTable();
//             try
//             {
//                 using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
//                 using var cmd = new SqlCommand("FeeType_CRUD", con) { CommandType = CommandType.StoredProcedure };
//                 cmd.Parameters.AddWithValue("@Mode", mode);
//                 cmd.Parameters.AddWithValue("@InstallmentTypeId", installmentTypeId);
//                 cmd.Parameters.AddWithValue("@FeeTypeId", FeeTypeId);
//                 // Output Params
//                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
//                 cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

//                 using var da = new SqlDataAdapter(cmd);
//                 da.Fill(dt);
//             }
//             catch (Exception)
//             {
//                 // log if you have logger
//             }
//             return dt;
//         }

//         public DataTable GetFeeTypeDetail(string mode, int? schoolId = null, int? FeeTypeId = null)
//         {
//             var dt = new DataTable();
//             try
//             {
//                 using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
//                 using var cmd = new SqlCommand("FeeType_CRUD", con) { CommandType = CommandType.StoredProcedure };
//                 cmd.Parameters.AddWithValue("@Mode", mode);
//                 cmd.Parameters.AddWithValue("@FeeTypeId", FeeTypeId);
//                 // Output Params
//                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
//                 cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

//                 using var da = new SqlDataAdapter(cmd);
//                 da.Fill(dt);
//             }
//             catch (Exception)
//             {
//                 // log if you have logger
//             }
//             return dt;
//         }
//         public int DeleteFeeType(int id)
//         {
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {


//                 SqlCommand cmd = new SqlCommand("FeeType_CRUD", con);
//                 cmd.CommandType = CommandType.StoredProcedure;

//                 cmd.Parameters.AddWithValue("@FeeTypeId", id);
//                 cmd.Parameters.AddWithValue("@Mode", "Delete");
//                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
//                 cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

//                 con.Open();
//                 cmd.ExecuteNonQuery();
//                 int result = 0;
//                 if (cmd.Parameters["@Result"].Value != DBNull.Value)
//                     int.TryParse(cmd.Parameters["@Result"].Value.ToString(), out result);

//                 // optional: string msg = cmd.Parameters["@msgOut"].Value?.ToString();

//                 return result;
//             }
//         }

//         public DataTable GetFeeTypeViewData(string mode, int? feeTypeId)
//         {

//             var dt = new DataTable();
//             try
//             {

//                 using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
//                 using var cmd = new SqlCommand("FeeType_CRUD", con) { CommandType = CommandType.StoredProcedure };
//                 cmd.Parameters.AddWithValue("@Mode", mode);
//                 cmd.Parameters.AddWithValue("@FeeTypeId", feeTypeId);
//                 // Output Params
//                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
//                 cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

//                 using var da = new SqlDataAdapter(cmd);
//                 da.Fill(dt);
//             }
//             catch (Exception)
//             {
//                 // log if you have logger
//             }
//             return dt;
//         }
//         /////////////////////////Structure///////////////////////////
//         ///
//         public DataTable GetInstallmentByFeeTypeID(string mode, int FeeTypeId, int FeeStructureId)
//         {
//             var dt = new DataTable();
//             try
//             {
//                 using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
//                 using var cmd = new SqlCommand("Fees_StructureDetail", con) { CommandType = CommandType.StoredProcedure };
//                 cmd.Parameters.AddWithValue("@Mode", mode);

//                 cmd.Parameters.AddWithValue("@FeeTypeId", FeeTypeId);
//                 cmd.Parameters.AddWithValue("@StrucId", FeeStructureId);
//                 // Output Params
//                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
//                 cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

//                 using var da = new SqlDataAdapter(cmd);
//                 da.Fill(dt);
//             }
//             catch (Exception)
//             {
//                 // log if you have logger
//             }
//             return dt;
//         }
//         public int ExecuteSave(FeeStructure model, int? installmentId, decimal? amount, int? FeeHeadId, int? FeeStructureDetailId,
//      string createdBy, string Mode)
//         {

//             int result = 0;
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {

//                 SqlCommand cmd = new SqlCommand("Fees_StructureDetail", con);
//                 cmd.CommandType = CommandType.StoredProcedure;
//                 con.Open();
//                 cmd.Parameters.AddWithValue("@AcademicSessionId", model.AcademicSessionId);
//                 cmd.Parameters.AddWithValue("@SchoolId", model.SchoolId);
//                 cmd.Parameters.AddWithValue("@FeeTypeId", model.FeeTypeId);
//                 cmd.Parameters.AddWithValue("@StructureName", model.StructureName);
//                 cmd.Parameters.AddWithValue("@PurposeType", (int)model.Purpose);
//                 cmd.Parameters.AddWithValue("@FeeHeadId", FeeHeadId);
//                 cmd.Parameters.AddWithValue("@InstallmentId", installmentId);
//                 cmd.Parameters.AddWithValue("@Amount", amount);
//                 cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
//                 cmd.Parameters.AddWithValue("@StrucId", model.FeeStructureId);
//                 cmd.Parameters.AddWithValue("@FeeStructureDetailId", FeeStructureDetailId);
//                 cmd.Parameters.AddWithValue("@InAllInstallments", model.InAllInstallments);
//                 cmd.Parameters.AddWithValue("@Mode", Mode);
//                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
//                 cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

//                 cmd.ExecuteNonQuery();

//                 if (cmd.Parameters["@Result"].Value != DBNull.Value)
//                     int.TryParse(cmd.Parameters["@Result"].Value.ToString(), out result);


//                 con.Close();

//                 return result;
//             }
//         }

//         public DataTable GetFeeStructureDetail(string mode, int? schoolId = null, int? FeeStructureId = null)
//         {
//             var dt = new DataTable();
//             try
//             {
//                 using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
//                 using var cmd = new SqlCommand("Fees_StructureDetail", con) { CommandType = CommandType.StoredProcedure };
//                 cmd.Parameters.AddWithValue("@Mode", mode);
//                 cmd.Parameters.AddWithValue("@StrucId", FeeStructureId);
//                 // Output Params
//                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
//                 cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

//                 using var da = new SqlDataAdapter(cmd);
//                 da.Fill(dt);
//             }
//             catch (Exception)
//             {
//                 // log if you have logger
//             }
//             return dt;
//         }
//         public int DeleteStructure(int id)
//         {
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {


//                 SqlCommand cmd = new SqlCommand("Fees_StructureDetail", con);
//                 cmd.CommandType = CommandType.StoredProcedure;

//                 cmd.Parameters.AddWithValue("@StrucId", id);
//                 cmd.Parameters.AddWithValue("@Mode", "Delete");
//                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
//                 cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

//                 con.Open();
//                 cmd.ExecuteNonQuery();
//                 int result = 0;
//                 if (cmd.Parameters["@Result"].Value != DBNull.Value)
//                     int.TryParse(cmd.Parameters["@Result"].Value.ToString(), out result);

//                 // optional: string msg = cmd.Parameters["@msgOut"].Value?.ToString();

//                 return result;
//             }
//         }
//         public DataTable GetFeeStructureViewData(string mode, int? feeTypeId)
//         {

//             var dt = new DataTable();
//             try
//             {

//                 using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
//                 using var cmd = new SqlCommand("Fees_StructureDetail", con) { CommandType = CommandType.StoredProcedure };
//                 cmd.Parameters.AddWithValue("@Mode", mode);
//                 cmd.Parameters.AddWithValue("@StrucId", feeTypeId);
//                 // Output Params
//                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
//                 cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

//                 using var da = new SqlDataAdapter(cmd);
//                 da.Fill(dt);
//             }
//             catch (Exception)
//             {
//                 // log if you have logger
//             }
//             return dt;
//         }
//         public DataTable GetFeeStructureDetailById(string mode, int? schoolId = null, int? structureId = null)
//         {
//             var dt = new DataTable();
//             try
//             {
//                 using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
//                 using var cmd = new SqlCommand("Fees_StructureDetail", con) { CommandType = CommandType.StoredProcedure };
//                 cmd.Parameters.AddWithValue("@Mode", mode);
//                 cmd.Parameters.AddWithValue("@StrucId", structureId);
//                 // Output Params
//                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
//                 cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

//                 using var da = new SqlDataAdapter(cmd);
//                 da.Fill(dt);
//             }
//             catch (Exception)
//             {
//                 // log if you have logger
//             }
//             return dt;
//         }


//         ////////////////////Mapping////////////
//         public int SaveAssignmentHeader(FeeStructureAssignmentVM model, string mode, string userId)
//         {

//             int result = 0;
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 DataTable dt = new DataTable();
//                 dt.Columns.Add("ClassId", typeof(int));
//                 dt.Columns.Add("IsForNewStudents", typeof(bool));
//                 dt.Columns.Add("IsForOldStudents", typeof(bool));

//                 foreach (var cls in model.ClassList)
//                 {
//                     if (cls.IsForNewStudents || cls.IsForOldStudents)
//                     {
//                         dt.Rows.Add(cls.ClassId, cls.IsForNewStudents, cls.IsForOldStudents);
//                     }
//                 }

//                 SqlCommand cmd = new SqlCommand("sp_SaveFeeStructureAssignment", con);
//                 cmd.CommandType = CommandType.StoredProcedure;
//                 cmd.Parameters.AddWithValue("@AssId", model.AssignmentId);
//                 cmd.Parameters.AddWithValue("@SchoolId", model.SchoolId);
//                 cmd.Parameters.AddWithValue("@AcademicSessionId", model.AcademicSessionId);
//                 cmd.Parameters.AddWithValue("@AdmissionCategoryId", model.AdmissionCategoryId);
//                 cmd.Parameters.AddWithValue("@StreamId", model.StreamId);
//                 cmd.Parameters.AddWithValue("@WingId", model.WingId);
//                 cmd.Parameters.AddWithValue("@FeeStructureId", model.FeeStructureId);
//                 cmd.Parameters.AddWithValue("@Mode", mode);
//                 cmd.Parameters.AddWithValue("@CreatedBy", userId);

//                 SqlParameter tvp = cmd.Parameters.AddWithValue("@ClassList", dt);
//                 tvp.SqlDbType = SqlDbType.Structured;
//                 tvp.TypeName = "dbo.ClassAssignmentTVP";

//                 con.Open();
//                 int assignmentId = Convert.ToInt32(cmd.ExecuteScalar());
//                 return assignmentId;
//             }
//         }

//         public List<FeeStructureAssignmentGridVM> GetAssignmentGrid(string mode)
//         {
//             var list = new List<FeeStructureAssignmentGridVM>();

//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 using (SqlCommand cmd = new SqlCommand("sp_SaveFeeStructureAssignment", con))
//                 {
//                     cmd.Parameters.AddWithValue("@Mode", mode);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     con.Open();

//                     using (SqlDataReader dr = cmd.ExecuteReader())
//                     {
//                         while (dr.Read())
//                         {
//                             list.Add(new FeeStructureAssignmentGridVM
//                             {
//                                 AssignmentId = Convert.ToInt32(dr["AssignmentId"]),
//                                 SchoolName = dr["SchoolName"]?.ToString(),
//                                 SessionName = dr["SessionName"]?.ToString(),
//                                 StreamName = dr["StreamName"]?.ToString(),
//                                 WingName = dr["wingName"]?.ToString(),
//                                 StructureName = dr["StructureName"]?.ToString(),
//                                 FeeTypeName = dr["FeeTypeName"]?.ToString(),
//                                 Amount = dr["Amount"]?.ToString(),
//                             });
//                         }
//                     }
//                 }

//                 return list;
//             }

//         }



//         public DataSet GetAssignmentById(int AssignmentId)
//         {
//             var dt = new DataSet();
//             try
//             {
//                 using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
//                 using var cmd = new SqlCommand("sp_SaveFeeStructureAssignment", con) { CommandType = CommandType.StoredProcedure };
//                 cmd.Parameters.AddWithValue("@Mode", "Edit");
//                 cmd.Parameters.AddWithValue("@AssId", AssignmentId);


//                 using var da = new SqlDataAdapter(cmd);
//                 da.Fill(dt);
//             }
//             catch (Exception)
//             {
//                 // log if you have logger
//             }
//             return dt;
//         }
//         public int DeleteAssignment(int id)
//         {
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {


//                 SqlCommand cmd = new SqlCommand("sp_SaveFeeStructureAssignment", con);
//                 cmd.CommandType = CommandType.StoredProcedure;

//                 cmd.Parameters.AddWithValue("@AssId", id);
//                 cmd.Parameters.AddWithValue("@Mode", "Delete");

//                 con.Open();
//                 cmd.ExecuteNonQuery();
//                 int result = 0;


//                 // optional: string msg = cmd.Parameters["@msgOut"].Value?.ToString();

//                 return result;
//             }
//         }


//         ////////////////////////ConcessionPolicy******///////
//         private DataTable CreateConcessionPolicyDetailDT(
//         List<FeeHeadPolicyVM> list)
//         {
//             DataTable dt = new DataTable();

//             dt.Columns.Add("FromMonth", typeof(int));
//             dt.Columns.Add("ToMonth", typeof(int));
//             dt.Columns.Add("FeeHeadID", typeof(int));
//             dt.Columns.Add("FromPercent", typeof(decimal));
//             dt.Columns.Add("ToPercent", typeof(decimal));
//             dt.Columns.Add("MaxUpToAmount", typeof(decimal));
//             dt.Columns.Add("IsSelect", typeof(bool));

//             foreach (var item in list)
//             {
//                 dt.Rows.Add(
//                     item.FromMonth,
//                     item.ToMonth,
//                     item.FeeHeadID,
//                     item.FromPercent ?? (object)DBNull.Value,
//                     item.ToPercent ?? (object)DBNull.Value,
//                     item.MaxUpToAmount ?? (object)DBNull.Value,
//                     item.IsSelect
//                 );
//             }

//             return dt;
//         }

//         public int SaveConcessionPolicy(ConcessionPolicyFilter model, List<FeeHeadPolicyVM> detailList, string mode, string userId)
//         {

//             int result = 0;
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {


//                 SqlCommand cmd = new SqlCommand("usp_CRUDConcessionPolicy", con);
//                 cmd.CommandType = CommandType.StoredProcedure;
//                 cmd.Parameters.AddWithValue("@ConcessionPolicyId", model.ConcessionPolicyId);
//                 cmd.Parameters.AddWithValue("@SessionId", model.SessionId);
//                 cmd.Parameters.AddWithValue("@SchoolId", model.SchoolId);
//                 cmd.Parameters.AddWithValue("@PolicyTypeId", model.PolicyTypeid);
//                 cmd.Parameters.AddWithValue("@PolicyName", model.PolicyName);
//                 cmd.Parameters.AddWithValue("@FromDate", model.FromDate);
//                 cmd.Parameters.AddWithValue("@ToDate", model.ToDate);
//                 cmd.Parameters.AddWithValue("@Mode", mode);
//                 cmd.Parameters.AddWithValue("@CreatedBy", userId);
//                 SqlParameter tvp = cmd.Parameters.AddWithValue("@Detail", CreateConcessionPolicyDetailDT(detailList)
//        );
//                 con.Open();
//                 int assignmentId = Convert.ToInt32(cmd.ExecuteScalar());
//                 return assignmentId;
//             }
//         }


//         public List<ConcessionPolicyItem> GetPolicyGrid(string mode)
//         {
//             var list = new List<ConcessionPolicyItem>();

//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 using (SqlCommand cmd = new SqlCommand("usp_CRUDConcessionPolicy", con))
//                 {
//                     cmd.Parameters.AddWithValue("@Mode", mode);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     con.Open();

//                     using (SqlDataReader dr = cmd.ExecuteReader())
//                     {
//                         while (dr.Read())
//                         {
//                             list.Add(new ConcessionPolicyItem
//                             {
//                                 ConcessionPolicyId = Convert.ToInt32(dr["ConcessionPolicyId"]),
//                                 SchoolName = dr["SchoolName"]?.ToString(),
//                                 SessionName = dr["SessionName"]?.ToString(),
//                                 PolicyType = dr["PolicyTypeName"]?.ToString(),
//                                 PolicyName = dr["policyname"]?.ToString(),
//                                 FromDate = dr["FromDate"]?.ToString(),
//                                 ToDate = dr["ToDate"]?.ToString(),

//                             });
//                         }
//                     }
//                 }

//                 return list;
//             }

//         }

//         public List<ConcessionPolicyFilter> GetPolicyGridById(string mode, int id = 0)
//         {
//             var list = new List<ConcessionPolicyFilter>();

//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 using (SqlCommand cmd = new SqlCommand("usp_CRUDConcessionPolicy", con))
//                 {
//                     cmd.Parameters.AddWithValue("@ConcessionPolicyId", id);
//                     cmd.Parameters.AddWithValue("@Mode", mode);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     con.Open();

//                     using (SqlDataReader dr = cmd.ExecuteReader())
//                     {
//                         while (dr.Read())
//                         {
//                             list.Add(new ConcessionPolicyFilter
//                             {
//                                 ConcessionPolicyId = Convert.ToInt32(dr["ConcessionPolicyId"]),
//                                 SchoolId = Convert.ToInt32(dr["SchoolId"]),
//                                 SessionId = Convert.ToInt32(dr["SessionId"]),
//                                 PolicyTypeid = Convert.ToInt32(dr["PolicyTypeId"]),
//                                 PolicyName = dr["policyname"]?.ToString(),
//                                 FromDate = dr["FromDate"] == DBNull.Value
//     ? (DateTime?)null
//     : Convert.ToDateTime(dr["FromDate"]),

//                                 ToDate = dr["ToDate"] == DBNull.Value
//     ? (DateTime?)null
//     : Convert.ToDateTime(dr["ToDate"]),

//                             });
//                         }
//                     }
//                 }

//                 return list;
//             }

//         }

//         public int DeletePolicy(int id)
//         {
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {


//                 SqlCommand cmd = new SqlCommand("usp_CRUDConcessionPolicy", con);
//                 cmd.CommandType = CommandType.StoredProcedure;

//                 cmd.Parameters.AddWithValue("@ConcessionPolicyId", id);
//                 cmd.Parameters.AddWithValue("@Mode", "Delete");

//                 con.Open();
//                 int result = cmd.ExecuteNonQuery();



//                 // optional: string msg = cmd.Parameters["@msgOut"].Value?.ToString();

//                 return result;
//             }
//         }
//         public List<ConcessionPolicyItem> GetConcessionPolicyList(int? sessionId, int? schoolId, int? policyTypeId, string searchText, string Mode)
//         {
//             var list = new List<ConcessionPolicyItem>();

//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 using (SqlCommand cmd = new SqlCommand("usp_CRUDConcessionPolicy", con))
//                 {
//                     cmd.CommandType = CommandType.StoredProcedure;

//                     cmd.Parameters.AddWithValue("@SessionId", (object)sessionId ?? DBNull.Value);
//                     cmd.Parameters.AddWithValue("@SchoolId", (object)schoolId ?? DBNull.Value);
//                     cmd.Parameters.AddWithValue("@PolicyTypeId", (object)policyTypeId ?? DBNull.Value);
//                     cmd.Parameters.AddWithValue("@SearchText", string.IsNullOrEmpty(searchText) ? DBNull.Value : searchText);
//                     cmd.Parameters.AddWithValue("@Mode", Mode);

//                     con.Open();
//                     using (SqlDataReader dr = cmd.ExecuteReader())
//                     {
//                         while (dr.Read())
//                         {
//                             list.Add(new ConcessionPolicyItem
//                             {
//                                 ConcessionPolicyId = Convert.ToInt32(dr["ConcessionPolicyId"]),
//                                 //SessionId = Convert.ToInt32(dr["SessionId"]),
//                                 SessionName = dr["SessionName"].ToString(),
//                                 //SchoolId = Convert.ToInt32(dr["SchoolId"]),
//                                 SchoolName = dr["SchoolName"].ToString(),
//                                 // PolicyTypeId = Convert.ToInt32(dr["PolicyTypeId"]),
//                                 PolicyType = dr["PolicyTypeName"].ToString(),
//                                 PolicyName = dr["PolicyName"].ToString(),
//                                 FromDate = dr["FromDate"].ToString(),
//                                 ToDate = dr["ToDate"].ToString()
//                             });
//                         }
//                     }
//                 }
//             }
//             return list;
//         }

//         public DataSet GetsearchStudentDetails(string searchText, string mode)
//         {
//             var dt = new DataSet();
//             try
//             {
//                 using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
//                 using var cmd = new SqlCommand("Fee_FeesReceiptCrud", con) { CommandType = CommandType.StoredProcedure };
//                 cmd.Parameters.AddWithValue("@mode", mode);
//                 cmd.Parameters.AddWithValue("@SearchText", searchText);


//                 using var da = new SqlDataAdapter(cmd);
//                 da.Fill(dt);
//             }
//             catch (Exception)
//             {
//                 // log if you have logger
//             }
//             return dt;
//         }


//         public DataSet GetStudentDetail(int studentId, int classId, int sectionId, int sessionId)
//         {
//             var dt = new DataSet();
//             try
//             {
//                 using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
//                 using var cmd = new SqlCommand("Fee_FeesReceiptCrud", con) { CommandType = CommandType.StoredProcedure };
//                 cmd.Parameters.AddWithValue("@mode", "GetStudentById");
//                 cmd.Parameters.AddWithValue("@stid", studentId);
//                 cmd.Parameters.AddWithValue("@classId", classId);
//                 cmd.Parameters.AddWithValue("@sectionId", sectionId);
//                 cmd.Parameters.AddWithValue("@sessionId", sessionId);


//                 using var da = new SqlDataAdapter(cmd);
//                 da.Fill(dt);
//             }
//             catch (Exception)
//             {
//                 // log if you have logger
//             }
//             return dt;
//         }

//         public DataSet GetStudentAutoComplete(string searchText, string mode)
//         {
//             var dt = new DataSet();
//             try
//             {
//                 using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
//                 using var cmd = new SqlCommand("Fee_FeesReceiptCrud", con) { CommandType = CommandType.StoredProcedure };
//                 cmd.Parameters.AddWithValue("@mode", mode);
//                 cmd.Parameters.AddWithValue("@SearchText", searchText);


//                 using var da = new SqlDataAdapter(cmd);
//                 da.Fill(dt);
//             }
//             catch (Exception)
//             {
//                 // log if you have logger
//             }
//             return dt;
//         }


//         public DataSet GetStudentsByClassSectionSession(int? classId, int? sectionId, int? sessionId)
//         {
//             var dt = new DataSet();
//             try
//             {
//                 using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
//                 using var cmd = new SqlCommand("Fee_FeesReceiptCrud", con) { CommandType = CommandType.StoredProcedure };
//                 cmd.Parameters.AddWithValue("@mode", "StudentsByClassSectionSession");
//                 cmd.Parameters.AddWithValue("@classId", classId);
//                 cmd.Parameters.AddWithValue("@sectionId", sectionId);
//                 cmd.Parameters.AddWithValue("@sessionId", sessionId);
//                 // cmd.Parameters.AddWithValue("@SearchText", searchText);


//                 using var da = new SqlDataAdapter(cmd);
//                 da.Fill(dt);
//             }
//             catch (Exception)
//             {
//                 // log if you have logger
//             }
//             return dt;
//         }
//         public List<InstallmentInvoiceModel> GetInstallmentInvoices(int? Stid)
//         {
//             var list = new List<InstallmentInvoiceModel>();

//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 using (SqlCommand cmd = new SqlCommand("Fee_FeesReceiptCrud", con))
//                 {
//                     cmd.CommandType = CommandType.StoredProcedure;

//                     cmd.Parameters.AddWithValue("@stid", (object)Stid ?? DBNull.Value);
//                     cmd.Parameters.AddWithValue("@Mode", "BindGrid");

//                     con.Open();
//                     using (SqlDataReader dr = cmd.ExecuteReader())
//                     {
//                         while (dr.Read())
//                         {
//                             list.Add(new InstallmentInvoiceModel
//                             {
//                                 InvoiceId = Convert.ToInt32(dr["InvoiceId"]),
//                                 InvoiceNo = dr["InvoiceNo"]?.ToString() ?? "",

//                                 InvoiceDate = dr["InvoiceDate"] == DBNull.Value
//                                     ? DateTime.MinValue
//                                     : Convert.ToDateTime(dr["InvoiceDate"]),

//                                 TotalAmount = dr["TotalAmount"] == DBNull.Value
//                                     ? 0
//                                     : Convert.ToDecimal(dr["TotalAmount"]),
//                                 DueAmount = dr["TotalDue"] == DBNull.Value
//                                     ? 0
//                                     : Convert.ToDecimal(dr["TotalDue"]),
//                                 Status = dr["Status"]?.ToString() ?? "",
//                             });
//                         }
//                     }
//                 }
//             }
//             return list;
//         }

//         public DataTable GetfeeSummary(int? Stid)
//         {
//             DataTable dt = new DataTable();

//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 using (SqlCommand cmd = new SqlCommand("Fee_FeesReceiptCrud", con))
//                 {
//                     cmd.CommandType = CommandType.StoredProcedure;

//                     cmd.Parameters.AddWithValue("@stid", (object)Stid ?? DBNull.Value);
//                     cmd.Parameters.AddWithValue("@Mode", "FeeSummary");
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//             }
//             return dt;
//         }


//         public List<FeeHeadPolicyVM> GetHeadDetailList(int? policyTypeId)
//         {
//             var list = new List<FeeHeadPolicyVM>();

//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 using (SqlCommand cmd = new SqlCommand("usp_CRUDConcessionPolicy", con))
//                 {
//                     cmd.CommandType = CommandType.StoredProcedure;

//                     cmd.Parameters.AddWithValue("@ConcessionPolicyId", policyTypeId);
//                     cmd.Parameters.AddWithValue("@Mode", "HeadDetail");

//                     con.Open();
//                     using (SqlDataReader dr = cmd.ExecuteReader())
//                     {
//                         while (dr.Read())
//                         {
//                             list.Add(new FeeHeadPolicyVM
//                             {
//                                 FeeHeadID = Convert.ToInt32(dr["HeadId"]),
//                                 FeeHead = dr["HeadName"]?.ToString() ?? "",

//                                 FromPercent = dr["FromPercent"] == DBNull.Value
//                         ? 0
//                         : Convert.ToDecimal(dr["FromPercent"]),

//                                 ToPercent = dr["ToPercent"] == DBNull.Value
//                         ? 0
//                         : Convert.ToDecimal(dr["ToPercent"]),

//                                 MaxUpToAmount = dr["MaxUpToAmount"] == DBNull.Value
//                         ? 0
//                         : Convert.ToDecimal(dr["MaxUpToAmount"]),
//                                 IsSelect = dr["IsSelect"] == DBNull.Value
//             ? false
//             : Convert.ToInt32(dr["IsSelect"]) == 1

//                             });
//                         }
//                     }
//                 }
//             }
//             return list;
//         }
//         public List<InvoiceItemViewModel> GetGetInvoicewiseheadId(string mode, int id = 0)
//         {
//             var list = new List<InvoiceItemViewModel>();

//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 using (SqlCommand cmd = new SqlCommand("Fee_FeesReceiptCrud", con))
//                 {
//                     cmd.Parameters.AddWithValue("@InvoiceId", id);
//                     cmd.Parameters.AddWithValue("@Mode", mode);
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     con.Open();

//                     using (SqlDataReader dr = cmd.ExecuteReader())
//                     {
//                         while (dr.Read())
//                         {
//                             list.Add(new InvoiceItemViewModel
//                             {
//                                 FeeHeadId = Convert.ToInt32(dr["HeadId"]),
//                                 Invoicedetailid = Convert.ToInt32(dr["invoicedetailid"]),
//                                 FeeHead = (dr["HeadName"].ToString()),
//                                 Amount = Convert.ToDecimal(dr["Amount"]),
//                                 InvoiceNo = (dr["invoiceno"].ToString()),
//                                 StudentId = Convert.ToInt32(dr["StudentId"]),
//                                 WaiveOffAmount = Convert.ToDecimal(dr["WaiveOffAmount"]),
//                             });
//                         }
//                     }
//                 }

//                 return list;
//             }

//         }

//         public string PaySelectedInvoices(    int studentId,    string userId,    decimal totalDueAmount,        List<InvoicePayItemVM> invoiceList, PaySelectedInvoicesVM model)
//         {
//             using (SqlConnection con = new SqlConnection(    GetConnection().GetSection("ConnectionStrings")    .GetSection("DefaultConnection").Value))
//             {
//                 using (SqlCommand cmd = new SqlCommand("Fee_FeesReceiptCrud", con))
//                 {
//                     cmd.CommandType = CommandType.StoredProcedure;

//                     // Create DataTable for TVP
//                     DataTable invoiceTable = new DataTable();
//                     invoiceTable.Columns.Add("InvoiceId", typeof(int));
//                     invoiceTable.Columns.Add("DueAmount", typeof(decimal));

//                     foreach (var inv in invoiceList)
//                     {

//                         invoiceTable.Rows.Add(inv.InvoiceId, inv.DueAmount);
//                     }

//                     // Parameters
//                     cmd.Parameters.Add("@stid", SqlDbType.Int).Value = studentId;
//                     cmd.Parameters.Add("@UserId", SqlDbType.NVarChar, 50).Value = userId;
//                     cmd.Parameters.Add("@TotalDueAmount", SqlDbType.Decimal).Value = totalDueAmount;
//                     cmd.Parameters.Add("@Mode", SqlDbType.NVarChar, 50).Value = "PaySelectedInvoices";
//                     // Paymode & remark
//                     cmd.Parameters.Add("@PaymodeId", SqlDbType.Int).Value = model.PaymodeId;
//                     cmd.Parameters.Add("@Remark", SqlDbType.NVarChar, 500).Value = (object)model.Remark ?? DBNull.Value;

//                     // Cheque
//                     cmd.Parameters.Add("@ChequeNo", SqlDbType.NVarChar, 50).Value = (object)model.ChequeNo ?? DBNull.Value;
//                     cmd.Parameters.Add("@ChequeMicr", SqlDbType.NVarChar, 50).Value = (object)model.ChequeMicr ?? DBNull.Value;
//                     cmd.Parameters.Add("@ChequeDate", SqlDbType.Date).Value = (object)model.ChequeDate ?? DBNull.Value;
//                     cmd.Parameters.Add("@ChequeBankId", SqlDbType.NVarChar, 50).Value = (object)model.ChequeBank ?? DBNull.Value;
//                     cmd.Parameters.Add("@ChequeBranch", SqlDbType.NVarChar, 100).Value = (object)model.ChequeBranch ?? DBNull.Value;

//                     // DD
//                     cmd.Parameters.Add("@DDNo", SqlDbType.NVarChar, 50).Value = (object)model.DDNo ?? DBNull.Value;
//                     cmd.Parameters.Add("@DDMicr", SqlDbType.NVarChar, 50).Value = (object)model.DDMicr ?? DBNull.Value;
//                     cmd.Parameters.Add("@DDDate", SqlDbType.Date).Value = (object)model.DDDate ?? DBNull.Value;
//                     cmd.Parameters.Add("@DDBankId", SqlDbType.Int).Value = (object)model.DDBankId ?? DBNull.Value;
//                     cmd.Parameters.Add("@DDBranch", SqlDbType.NVarChar, 100).Value = (object)model.DDBranch ?? DBNull.Value;

//                     // Card
//                     cmd.Parameters.Add("@CardType", SqlDbType.NVarChar, 50).Value = (object)model.CardType ?? DBNull.Value;
//                     cmd.Parameters.Add("@CardBankId", SqlDbType.NVarChar, 50).Value = (object)model.CardBank ?? DBNull.Value;
//                     cmd.Parameters.Add("@CardInvoice", SqlDbType.NVarChar, 50).Value = (object)model.CardInvoice ?? DBNull.Value;

//                     // NEFT
//                     cmd.Parameters.Add("@NeftRef", SqlDbType.NVarChar, 100).Value = (object)model.NeftRef ?? DBNull.Value;

//                     // TVP
//                     SqlParameter tvp = cmd.Parameters.AddWithValue("@InvoiceList", invoiceTable);
//                     tvp.SqlDbType = SqlDbType.Structured;
//                     tvp.TypeName = "dbo.InvoicePayType";

//                     con.Open();

//                     // If SP returns single value
//                     string msg = Convert.ToString(cmd.ExecuteScalar());

//                     return msg;
//                 }
//             }

//         }

//         public DataTable GetReceiptData(string receiptNo)
//         {
//             var dt = new DataTable();
//             try
//             {
//                 using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
//                 using var cmd = new SqlCommand("Fee_FeesReceiptCrud", con) { CommandType = CommandType.StoredProcedure };
//                 cmd.Parameters.AddWithValue("@mode", "PrintReceipt");
//                 cmd.Parameters.AddWithValue("@ReceiptNo", receiptNo);


//                 using var da = new SqlDataAdapter(cmd);
//                 da.Fill(dt);
//             }
//             catch (Exception)
//             {
//                 // log if you have logger
//             }
//             return dt;
//         }

//         public DataTable GetPrintInvoice(int invoiceId)
//         {
//             var dt = new DataTable();
//             try
//             {
//                 using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
//                 using var cmd = new SqlCommand("Fee_FeesReceiptCrud", con) { CommandType = CommandType.StoredProcedure };
//                 cmd.Parameters.AddWithValue("@mode", "PrintInvoice");
//                 cmd.Parameters.AddWithValue("@invoiceId", invoiceId);


//                 using var da = new SqlDataAdapter(cmd);
//                 da.Fill(dt);
//             }
//             catch (Exception)
//             {
//                 // log if you have logger
//             }
//             return dt;
//         }
//         public void SaveWaiveOff(List<InvoiceWaiveOffVM> list, string enteredBy)
//         {
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 con.Open();

//                 foreach (var x in list)
//                 {
//                     if (x.WaiveOffAmount > 0)
//                     {
//                         SqlCommand cmd = new SqlCommand("Fee_FeesReceiptCrud", con);
//                         cmd.CommandType = CommandType.StoredProcedure;

//                         cmd.Parameters.AddWithValue("@stid", x.StudentId);
//                         cmd.Parameters.AddWithValue("@InvoiceId", x.InvoiceDetailId);
//                         cmd.Parameters.AddWithValue("@TotalDueAmount", x.Amount);
//                         cmd.Parameters.AddWithValue("@WaiveOffAmount", x.WaiveOffAmount);
//                         cmd.Parameters.AddWithValue("@HeadId", x.HeadId);
//                         cmd.Parameters.AddWithValue("@UserId", enteredBy);
//                         cmd.Parameters.AddWithValue("@mode", "InvoiceWaiveOff");


//                         cmd.ExecuteNonQuery();
//                     }
//                 }
//                 con.Close();
//             }
//         }
//         public DataTable GetPreviousReceipts(int studentId)
//         {
//             var dt = new DataTable();
//             try
//             {
//                 using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
//                 using var cmd = new SqlCommand("Fee_FeesReceiptCrud", con) { CommandType = CommandType.StoredProcedure };
//                 cmd.Parameters.AddWithValue("@mode", "PreviousReceipts");
//                 cmd.Parameters.AddWithValue("@stid", studentId);


//                 using var da = new SqlDataAdapter(cmd);
//                 da.Fill(dt);
//             }
//             catch (Exception)
//             {
//                 // log if you have logger
//             }
//             return dt;
//         }
//         public DataSet GetConcessionPolicies(int studentid)
//         {
//             DataSet dt = new DataSet();

//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 using (SqlCommand cmd = new SqlCommand("Fee_FeesReceiptCrud", con))
//                 {
//                     cmd.CommandType = CommandType.StoredProcedure;

//                     cmd.Parameters.AddWithValue("@stid", (object)studentid ?? DBNull.Value);
//                     cmd.Parameters.AddWithValue("@Mode", "GetConcessionPolicies");
//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();
//                 }
//             }
//             return dt;
//         }
//         public int SaveConcessionMapping(int StudentId,
//      int ConcessionPolicyId,
//      int AcademicYearId, string userId)
//         {

//             int result = 0;
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {

//                 SqlCommand cmd = new SqlCommand("Fee_FeesReceiptCrud", con);
//                 cmd.CommandType = CommandType.StoredProcedure;

//                 cmd.Parameters.AddWithValue("@mode", "SaveConcessionMapping");
//                 cmd.Parameters.AddWithValue("@stid", StudentId);
//                 cmd.Parameters.AddWithValue("@ConcessionPolicyId", ConcessionPolicyId);
//                 cmd.Parameters.AddWithValue("@sessionId", AcademicYearId);
//                 cmd.Parameters.AddWithValue("@UserId", userId);

//                 con.Open();
//                 int assignmentId = cmd.ExecuteNonQuery();
//                 return assignmentId;


//             }
//         }

//         public async Task<List<StudentConcession>> GetStudentConcessionsAsync()
//         {
//             var list = new List<StudentConcession>();

//             using (SqlConnection con = new SqlConnection(
//                 GetConnection().GetSection("ConnectionStrings")
//                                .GetSection("DefaultConnection").Value))
//             {
//                 await con.OpenAsync();
//                 try
//                 {
//                     SqlCommand cmd = new SqlCommand("Fee_StudentConcession_CRUD", con);
//                     cmd.CommandType = CommandType.StoredProcedure;

//                     cmd.Parameters.Add(new SqlParameter("@Mode", "GET"));  // use GET not Grid

//                     using (var reader = await cmd.ExecuteReaderAsync())
//                     {
//                         while (await reader.ReadAsync())
//                         {
//                             list.Add(new StudentConcession
//                             {
//                                 StudentId = reader["StudentId"] != DBNull.Value ? Convert.ToInt32(reader["StudentId"]) : 0,
//                                 StudentName = reader["StudentName"]?.ToString(),
//                                 AdmissionNumber = reader["AdmissionNumber"]?.ToString(),
//                                 Class = reader["Class"]?.ToString(),
//                                 Section = reader["Section"]?.ToString(),
//                                 StreamName = reader["StreamName"]?.ToString(),
//                                 PolicyName = reader["PolicyName"]?.ToString(),
//                                 CreatedOn = reader["CreatedOn"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["CreatedOn"]) : null,
//                                 Remark = reader["Remark"]?.ToString(),
//                                 PolicyId = reader["ConcessionPolicyId"]?.ToString(),
//                                 DeletedDate = reader["DeletedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["DeletedDate"]) : null,
//                                 Session = reader["SessionName"]?.ToString(),
//                                 CreatedBy = reader["CreatedBy"]?.ToString(),
//                                 IsActive = reader["IsActive"] != DBNull.Value ? Convert.ToBoolean(reader["IsActive"]) : false
//                             });
//                         }
//                     }
//                 }
//                 catch (Exception ex)
//                 {
//                     return list;
//                 }
//             }
//             return list;
//         }
//         public DataSet GetStudentDetailByClassSectionSession(int? classId, int? sectionId, int? sessionId, int? StreamId)
//         {
//             var dt = new DataSet();
//             try
//             {
//                 using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
//                 using var cmd = new SqlCommand("Fee_StudentConcession_CRUD", con) { CommandType = CommandType.StoredProcedure };
//                 cmd.Parameters.AddWithValue("@mode", "StudentsDetail");
//                 cmd.Parameters.AddWithValue("@classId", classId);
//                 cmd.Parameters.AddWithValue("@sectionId", sectionId);
//                 cmd.Parameters.AddWithValue("@sessionId", sessionId);
//                 cmd.Parameters.AddWithValue("@StreamId", StreamId);


//                 using var da = new SqlDataAdapter(cmd);
//                 da.Fill(dt);
//             }
//             catch (Exception)
//             {
//                 return dt;
//             }
//             return dt;
//         }

//         // Add this method inside the FeesDal class (near other CRUD methods)
//         public int DeactivateStudentConcession(int StudentId, int ConcessionPolicyId, DateTime DeletedDate, string Remark, string userId)
//         {
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 using (SqlCommand cmd = new SqlCommand("Fee_StudentConcession_CRUD", con))
//                 {
//                     cmd.CommandType = CommandType.StoredProcedure; // keep consistent with other calls
//                                                                    // mode must match stored procedure implementation; using "Deactivate" here
//                     cmd.Parameters.AddWithValue("@mode", "Deactivate");
//                     cmd.Parameters.AddWithValue("@stid", StudentId);
//                     cmd.Parameters.AddWithValue("@ConcessionPolicyId", ConcessionPolicyId);
//                     cmd.Parameters.AddWithValue("@DeletedDate", (object)DeletedDate);
//                     cmd.Parameters.AddWithValue("@Remark", (object)Remark ?? DBNull.Value);

//                     con.Open();
//                     int affected = cmd.ExecuteNonQuery();
//                     return affected;
//                 }
//             }
//         }
//         public DataTable GetConcessionPolicyDetail(int ConcessionPolicyId)
//         {
//             DataTable dt = new DataTable();
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 using (SqlCommand cmd = new SqlCommand("Fee_StudentConcession_CRUD", con))
//                 {
//                     cmd.CommandType = CommandType.StoredProcedure; // keep consistent with other calls
//                                                                    // mode must match stored procedure implementation; using "Deactivate" here
//                     cmd.Parameters.AddWithValue("@mode", "ConcessionPolicyDetail");

//                     cmd.Parameters.AddWithValue("@ConcessionPolicyId", ConcessionPolicyId);

//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();

//                 }
//             }
//             return dt;
//         }


//         public async Task<List<WaveOffListVM>> GetWaveoffAsync()
//         {
//             var list = new List<WaveOffListVM>();

//             using (SqlConnection con = new SqlConnection(
//                 GetConnection().GetSection("ConnectionStrings")
//                                .GetSection("DefaultConnection").Value))
//             {
//                 await con.OpenAsync();
//                 try
//                 {
//                     SqlCommand cmd = new SqlCommand("Fee_Waveoff_CRUD", con);
//                     cmd.CommandType = CommandType.StoredProcedure;

//                     cmd.Parameters.Add(new SqlParameter("@Mode", "GET"));  // use GET not Grid

//                     using (var reader = await cmd.ExecuteReaderAsync())
//                     {
//                         while (await reader.ReadAsync())
//                         {
//                             list.Add(new WaveOffListVM
//                             {
//                                 StudentId = reader["StudentId"] != DBNull.Value ? Convert.ToInt32(reader["StudentId"]) : 0,
//                                 StudentName = reader["StudentName"]?.ToString(),
//                                 DueSession = reader["Duesession"]?.ToString(),
//                                 InvoiceNo = reader["InvoiceNo"]?.ToString(),
//                                 HeadName = reader["HeadName"]?.ToString(),

//                                 WaveAmount = reader["WaiveOffAmount"] != DBNull.Value ? Convert.ToDecimal(reader["WaiveOffAmount"]) : 0,
//                                 AdjustmentAmount = reader["Adjustment"] != DBNull.Value ? Convert.ToDecimal(reader["Adjustment"]) : 0,

//                                 Reason = reader["Reason"]?.ToString(),

//                                 IsCancel = reader["IsCancel"] != DBNull.Value ? Convert.ToBoolean(reader["IsCancel"]) : false,

//                                 ApprovedBy = reader["ApprovedBy"]?.ToString(),

//                                 WaveId = reader["RecordId"] != DBNull.Value ? Convert.ToInt32(reader["RecordId"]) : 0,

//                             });
//                         }
//                     }
//                 }
//                 catch (Exception ex)
//                 {
//                     return list;
//                 }
//             }
//             return list;
//         }

//         public DataTable GetWaveDetailByClassSectionSession(int sessionId, int Studentid)
//         {
//             DataTable dt = new DataTable();
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 using (SqlCommand cmd = new SqlCommand("Fee_Waveoff_CRUD", con))
//                 {
//                     cmd.CommandType = CommandType.StoredProcedure; // keep consistent with other calls
//                                                                    // mode must match stored procedure implementation; using "Deactivate" here
//                     cmd.Parameters.AddWithValue("@mode", "GET2");

//                     cmd.Parameters.AddWithValue("@sessionId", sessionId);
//                     cmd.Parameters.AddWithValue("@Studentid", Studentid);

//                     con.Open();
//                     SqlDataAdapter da = new SqlDataAdapter(cmd);
//                     da.Fill(dt);
//                     con.Close();

//                 }
//             }
//             return dt;
//         }
//         public void SaveWaveOff(List<WaveOffSaveVM> model, string userId)
//         {
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 con.Open();

//                 foreach (var item in model)
//                 {
//                     using (SqlCommand cmd = new SqlCommand("Fee_Waveoff_CRUD", con))
//                     {
//                         cmd.CommandType = CommandType.StoredProcedure;
//                         cmd.Parameters.AddWithValue("@mode", "insert");
//                         cmd.Parameters.AddWithValue("@StudentId", item.Studentid);
//                         cmd.Parameters.AddWithValue("@InvoiceDetailId", item.InvoiceDetailId);
//                         cmd.Parameters.AddWithValue("@WaiveOffAmount", item.WaiveOffAmount);
//                         cmd.Parameters.AddWithValue("@Adjustment", item.Adjustment);
//                         cmd.Parameters.AddWithValue("@Remark", item.Remark ?? (object)DBNull.Value);
//                         cmd.Parameters.AddWithValue("@Reason", item.Reason);
//                         cmd.Parameters.AddWithValue("@HeadId", item.Headid);
//                         cmd.Parameters.AddWithValue("@UserId", userId);
//                         cmd.Parameters.AddWithValue("@ApprovedBY", item.ApprovedBY);

//                         cmd.ExecuteNonQuery();
//                     }
//                 }
//             }
//         }


//         public void CancelWaveOff(int waveId)
//         {
//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 con.Open();

//                 using (SqlCommand cmd = new SqlCommand("Fee_Waveoff_CRUD", con))
//                 {
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.AddWithValue("@mode", "Cancel");
//                     cmd.Parameters.AddWithValue("@WaveOfId", waveId);


//                     cmd.ExecuteNonQuery();

//                 }
//             }

//         }
//         public DataSet GetCancelRecAutoComplete(string searchText, string mode)
//         {
//             var dt = new DataSet();
//             try
//             {
//                 using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
//                 using var cmd = new SqlCommand("Fee_CancelFeeReceiptCrud", con) { CommandType = CommandType.StoredProcedure };
//                 cmd.Parameters.AddWithValue("@mode", mode);
//                 cmd.Parameters.AddWithValue("@SearchText", searchText);


//                 using var da = new SqlDataAdapter(cmd);
//                 da.Fill(dt);
//             }
//             catch (Exception)
//             {
//                 // log if you have logger
//             }
//             return dt;
//         }
//         public int SaveCancelFeeReceipt(List<ERPSolutions.Models.CancelStudentItem> students, string remark, string userId)
//         {
//             int totalAffected = 0;

//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 con.Open();

//                 foreach (var s in students)
//                 {
//                     using (SqlCommand cmd = new SqlCommand("Fee_CancelFeeReceiptCrud", con))
//                     {
//                         cmd.CommandType = CommandType.StoredProcedure;

//                         // adjust parameter names/mode to match your stored procedure implementation
//                         cmd.Parameters.AddWithValue("@mode", "Cancel"); // ensure SP expects this
//                         cmd.Parameters.AddWithValue("@stid", s.StudentId);
//                         cmd.Parameters.AddWithValue("@ReceiptNo", string.IsNullOrEmpty(s.ReceiptNo) ? (object)DBNull.Value : s.ReceiptNo);
//                         cmd.Parameters.AddWithValue("@Remark", string.IsNullOrEmpty(remark) ? (object)DBNull.Value : (object)remark);
//                         cmd.Parameters.AddWithValue("@UserId", string.IsNullOrEmpty(userId) ? (object)DBNull.Value : (object)userId);

//                         // optional output params if your SP returns them; otherwise ExecuteNonQuery
//                         int affected = cmd.ExecuteNonQuery();
//                         totalAffected += affected;
//                     }
//                 }

//                 con.Close();
//             }

//             return totalAffected;

//         }



//         public async Task<List<StudentReceiptVM>> GetCancelFeeReceiptAsync()
//         {
//             var list = new List<StudentReceiptVM>();

//             using (SqlConnection con = new SqlConnection(
//                 GetConnection().GetSection("ConnectionStrings")
//                                .GetSection("DefaultConnection").Value))
//             {
//                 await con.OpenAsync();
//                 try
//                 {
//                     SqlCommand cmd = new SqlCommand("Fee_CancelFeeReceiptCrud", con);
//                     cmd.CommandType = CommandType.StoredProcedure;

//                     cmd.Parameters.Add(new SqlParameter("@Mode", "GET"));  // use GET not Grid

//                     using (var reader = await cmd.ExecuteReaderAsync())
//                     {
//                         while (await reader.ReadAsync())
//                         {
//                             list.Add(new StudentReceiptVM
//                             {
//                                 StudentName = reader["StudentName"]?.ToString(),
//                                 AdmissionNumber = reader["AdmissionNumber"]?.ToString(),
//                                 ClassName = reader["ClassName"]?.ToString(),
//                                 SectionName = reader["SectionName"]?.ToString(),

//                                 StreamName = reader["StreamName"]?.ToString(),
//                                 ReceiptNo = reader["ReceiptNo"]?.ToString(),


//                             });
//                         }
//                     }
//                 }
//                 catch (Exception ex)
//                 {
//                     return list;
//                 }
//             }
//             return list;
//         }

//         // ===================================================
//         // NEW: Fee Structure Wizard support (FeeType.cshtml)
//         // ===================================================

//         // Step 1 dropdown source — reuses existing Fee_Dropdownlist SP
//         // ⚠️ Confirm the exact @Mode string your Fee_Dropdownlist SP expects for fee types
//         public List<FeeTypesMaster> GetFeeTypeMasterList()
//         {
//             var list = new List<FeeTypesMaster>();
//             var dt = GetDropdownlist("FeeType");
//             foreach (DataRow row in dt.Rows)
//             {
//                 list.Add(new FeeTypesMaster
//                 {
//                     FeeTypeId = Convert.ToInt32(row["FeeTypeId"]),
//                     FeeTypeName = row["FeeTypeName"].ToString()
//                 });
//             }
//             return list;
//         }

//         // Step 3 dropdown source — reuses existing Fee_Dropdownlist SP
//         // ⚠️ Confirm the exact @Mode string your Fee_Dropdownlist SP expects for classes
//         public List<ClassFeeMappingVM> GetClassMasterList()
//         {
//             var list = new List<ClassFeeMappingVM>();
//             var dt = GetDropdownlist("Class");
//             foreach (DataRow row in dt.Rows)
//             {
//                 list.Add(new ClassFeeMappingVM
//                 {
//                     ClassId = Convert.ToInt32(row["ClassId"]),
//                     ClassName = row["ClassName"].ToString()
//                 });
//             }
//             return list;
//         }

//         // Saves the wizard: fee type + amount rows, months, and classes together
//         // ⚠️ Requires stored procedure dbo.FeeStructure_Wizard_CRUD and TVP types
//         // (dbo.FeeAmountTVP, dbo.MonthListTVP, dbo.ClassListTVP) — see accompanying SQL script
//     public int SaveFeeTypeWizard(ERPSolutions.Models.FeeType model, string mode, string userId, int schoolId, out string errorMsg)
// {
//     int result = 0;
//     errorMsg = "";

//     using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//     {
//         DataTable dtAmounts = new DataTable();
//         dtAmounts.Columns.Add("FeeTypeId", typeof(int));
//         dtAmounts.Columns.Add("Amount", typeof(decimal));
//         foreach (var row in model.FeeAmounts)
//         {
//             if (row.FeeTypeId.HasValue && row.Amount.HasValue)
//                 dtAmounts.Rows.Add(row.FeeTypeId.Value, row.Amount.Value);
//         }

//         DataTable dtMonths = new DataTable();
//         dtMonths.Columns.Add("MonthNo", typeof(int));
//         foreach (var m in model.SelectedMonths)
//             dtMonths.Rows.Add(m);

//         DataTable dtClasses = new DataTable();
//         dtClasses.Columns.Add("ClassId", typeof(int));
//         foreach (var c in model.SelectedClasses)
//             dtClasses.Rows.Add(c);

//         SqlCommand cmd = new SqlCommand("FeeStructure_Wizard_CRUD", con);
//         cmd.CommandType = CommandType.StoredProcedure;

//         cmd.Parameters.AddWithValue("@FeeTypeId", model.FeeTypeId == 0 ? (object)DBNull.Value : model.FeeTypeId);
//         cmd.Parameters.AddWithValue("@AcademicSessionId", (object?)model.AcademicSessionId ?? DBNull.Value);
//         cmd.Parameters.AddWithValue("@SchoolId", schoolId);
//         cmd.Parameters.AddWithValue("@Mode", mode);
//         cmd.Parameters.AddWithValue("@UserId", userId);

//         // NEW: SP's Update mode needs a single @ClassId (the edit flow always
//         // works on ONE FeeType+Class row at a time — model.SelectedClasses will
//         // have exactly one entry when coming from the Edit form, so take the first).
//         // Without this, @ClassId stays NULL on the SP side and the Update insert
//         // fails with "Cannot insert the value NULL into column 'ClassId'".
//         int? classIdForUpdate = model.SelectedClasses != null && model.SelectedClasses.Any()
//             ? model.SelectedClasses.First()
//             : (int?)null;
//         cmd.Parameters.AddWithValue("@ClassId", (object?)classIdForUpdate ?? DBNull.Value);

//         var tvp1 = cmd.Parameters.AddWithValue("@FeeAmounts", dtAmounts);
//         tvp1.SqlDbType = SqlDbType.Structured;
//         tvp1.TypeName = "dbo.FeeAmountTVP";

//         var tvp2 = cmd.Parameters.AddWithValue("@Months", dtMonths);
//         tvp2.SqlDbType = SqlDbType.Structured;
//         tvp2.TypeName = "dbo.MonthListTVP";

//         var tvp3 = cmd.Parameters.AddWithValue("@Classes", dtClasses);
//         tvp3.SqlDbType = SqlDbType.Structured;
//         tvp3.TypeName = "dbo.ClassListTVP";

//         cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
//         cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

//         try
//         {
//             con.Open();
//             cmd.ExecuteNonQuery();

//             if (cmd.Parameters["@Result"].Value != DBNull.Value)
//                 int.TryParse(cmd.Parameters["@Result"].Value.ToString(), out result);

//             if (cmd.Parameters["@msgOut"].Value != DBNull.Value)
//                 errorMsg = cmd.Parameters["@msgOut"].Value.ToString();
//         }
//         catch (Exception ex)
//         {
//             errorMsg = ex.Message;
//             result = -1;
//         }
//     }

//     return result;
// }

//         // ===================================================
//         // NEW: Fee Type Wizard LISTING — calls the SAME SP used by Save
//         // (FeeStructure_Wizard_CRUD @Mode='List'), NOT the old FeeType_CRUD.
//         // The grid columns (Fee Type, APR..MAR) only exist in this SP's
//         // List output, so this is the method that actually feeds the grid.
//         // The TVPs are unused in List mode but the SP still requires them
//         // to be passed (they're declared READONLY, not optional) — so we
//         // pass empty structured tables with matching column shapes.
//         // ===================================================
//       public DataTable GetFeeTypeWizardList(int? academicSessionId = null)
// {
//     var dt = new DataTable();
//     try
//     {
//         using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
//         using var cmd = new SqlCommand("FeeStructure_Wizard_CRUD", con) { CommandType = CommandType.StoredProcedure };

//         cmd.Parameters.AddWithValue("@Mode", "List");
//         cmd.Parameters.AddWithValue("@AcademicSessionId", (object?)academicSessionId ?? DBNull.Value);

//         DataTable dtAmounts = new DataTable();
//         dtAmounts.Columns.Add("FeeTypeId", typeof(int));
//         dtAmounts.Columns.Add("Amount", typeof(decimal));
//         var tvp1 = cmd.Parameters.AddWithValue("@FeeAmounts", dtAmounts);
//         tvp1.SqlDbType = SqlDbType.Structured;
//         tvp1.TypeName = "dbo.FeeAmountTVP";

//         DataTable dtMonths = new DataTable();
//         dtMonths.Columns.Add("MonthNo", typeof(int));
//         var tvp2 = cmd.Parameters.AddWithValue("@Months", dtMonths);
//         tvp2.SqlDbType = SqlDbType.Structured;
//         tvp2.TypeName = "dbo.MonthListTVP";

//         DataTable dtClasses = new DataTable();
//         dtClasses.Columns.Add("ClassId", typeof(int));
//         var tvp3 = cmd.Parameters.AddWithValue("@Classes", dtClasses);
//         tvp3.SqlDbType = SqlDbType.Structured;
//         tvp3.TypeName = "dbo.ClassListTVP";

//         cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
//         cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

//         using var da = new SqlDataAdapter(cmd);
//         da.Fill(dt);
//     }
//     catch (Exception ex)
//     {
//         // TEMP DEBUG — throw so we can see the real error
//         throw new Exception("GetFeeTypeWizardList failed: " + ex.Message, ex);
//     }
//     return dt;
// }

//         // ===================================================
//         // Deletes ONE FeeType+Class row from the wizard detail table.
//         // Calls FeeStructure_Wizard_CRUD @Mode='DeleteRow'.
//         // FIX: SP's WHERE clause also matches on AcademicSessionId
//         // (AcademicSessionId = @AcademicSessionId AND FeeTypeId = @FeeTypeId
//         // AND ClassId = @ClassId). Previously @AcademicSessionId was never
//         // being passed, so it stayed NULL — and "col = NULL" never matches
//         // any row in SQL, causing the delete to silently affect 0 rows.
//         // ===================================================
//         public int DeleteFeeTypeWizardRow(int feeTypeId, int classId, int academicSessionId, out string errorMsg)
//         {
//             int result = 0;
//             errorMsg = "";

//             using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//             {
//                 SqlCommand cmd = new SqlCommand("FeeStructure_Wizard_CRUD", con);
//                 cmd.CommandType = CommandType.StoredProcedure;

//                 cmd.Parameters.AddWithValue("@Mode", "DeleteRow");
//                 cmd.Parameters.AddWithValue("@FeeTypeId", feeTypeId);
//                 cmd.Parameters.AddWithValue("@ClassId", classId);
//                 // NEW: required by the SP's WHERE clause — previously missing
//                 cmd.Parameters.AddWithValue("@AcademicSessionId", academicSessionId);

//                 // Same empty TVPs pattern as 
//                 //  — the SP requires
//                 // them even when this mode doesn't use them (declared READONLY, not optional)
//                 DataTable dtAmounts = new DataTable();
//                 dtAmounts.Columns.Add("FeeTypeId", typeof(int));
//                 dtAmounts.Columns.Add("Amount", typeof(decimal));
//                 var tvp1 = cmd.Parameters.AddWithValue("@FeeAmounts", dtAmounts);
//                 tvp1.SqlDbType = SqlDbType.Structured;
//                 tvp1.TypeName = "dbo.FeeAmountTVP";

//                 DataTable dtMonths = new DataTable();
//                 dtMonths.Columns.Add("MonthNo", typeof(int));
//                 var tvp2 = cmd.Parameters.AddWithValue("@Months", dtMonths);
//                 tvp2.SqlDbType = SqlDbType.Structured;
//                 tvp2.TypeName = "dbo.MonthListTVP";

//                 DataTable dtClasses = new DataTable();
//                 dtClasses.Columns.Add("ClassId", typeof(int));
//                 var tvp3 = cmd.Parameters.AddWithValue("@Classes", dtClasses);
//                 tvp3.SqlDbType = SqlDbType.Structured;
//                 tvp3.TypeName = "dbo.ClassListTVP";

//                 cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
//                 cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

//                 try
//                 {
//                     con.Open();
//                     cmd.ExecuteNonQuery();

//                     if (cmd.Parameters["@Result"].Value != DBNull.Value)
//                         int.TryParse(cmd.Parameters["@Result"].Value.ToString(), out result);

//                     if (cmd.Parameters["@msgOut"].Value != DBNull.Value)
//                         errorMsg = cmd.Parameters["@msgOut"].Value.ToString();
//                 }
//                 catch (Exception ex)
//                 {
//                     errorMsg = ex.Message;
//                     result = -1;
//                 }
//             }

//             return result;
//         }

// // ===================================================
// // Fee Collection listing — real SP-based version
// // (Fee_FeesReceiptCrud @Mode='FeesCollectionList')
// // ===================================================
// public List<FeesCollectionRowVM> GetFeesCollectionList(int sessionId, int? classId, int? sectionId, string searchText)
// {
//     var list = new List<FeesCollectionRowVM>();

//     using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//     {
//         using (SqlCommand cmd = new SqlCommand("Fee_FeesReceiptCrud", con))
//         {
//             cmd.CommandType = CommandType.StoredProcedure;

//             cmd.Parameters.AddWithValue("@mode", "FeesCollectionList");
//             cmd.Parameters.AddWithValue("@sessionId", sessionId);
//             cmd.Parameters.AddWithValue("@classId", classId ?? 0);
//             cmd.Parameters.AddWithValue("@sectionId", sectionId ?? 0);
//             cmd.Parameters.AddWithValue("@SearchText", string.IsNullOrWhiteSpace(searchText) ? "" : searchText);

//             // @InvoiceList TVP has no default in the SP — must always be supplied,
//             // even though this mode doesn't use it
//             DataTable emptyInvoiceList = new DataTable();
//             emptyInvoiceList.Columns.Add("InvoiceId", typeof(int));
//             emptyInvoiceList.Columns.Add("DueAmount", typeof(decimal));
//             var tvp = cmd.Parameters.AddWithValue("@InvoiceList", emptyInvoiceList);
//             tvp.SqlDbType = SqlDbType.Structured;
//             tvp.TypeName = "dbo.InvoicePayType";

//             con.Open();
//             using (SqlDataReader dr = cmd.ExecuteReader())
//             {
//                 while (dr.Read())
//                 {
//                     list.Add(new FeesCollectionRowVM
//                     {
//                         StudentId = dr["StudentId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["StudentId"]),
//                         AdmissionNo = dr["AdmissionNo"]?.ToString(),
//                         StudentName = dr["StudentName"]?.ToString(),
//                         ClassName = dr["ClassName"]?.ToString(),
//                         SectionName = dr["SectionName"]?.ToString(),
//                         StatusText = dr["StatusText"]?.ToString(),
//                         StatusType = dr["StatusType"]?.ToString()
//                     });
//                 }
//             }
//         }
//     }

//     return list;
// }


// // ===================================================
// // Fees Collection DETAIL — feeds the collectionDetailModal
// // (Fees_Collection_CRUD @Mode='Detail')
// // ===================================================
// public object GetFeesCollectionDetail(int studentId, int academicSessionId)
// {
//     using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//     using (SqlCommand cmd = new SqlCommand("Fees_Collection_CRUD", con))
//     {
//         cmd.CommandType = CommandType.StoredProcedure;
//         cmd.Parameters.AddWithValue("@Mode", "Detail");
//         cmd.Parameters.AddWithValue("@StudentId", studentId);
//         cmd.Parameters.AddWithValue("@AcademicSessionId", academicSessionId);

//         // MonthNos TVP not used in Detail mode, but SP requires it (READONLY, not optional)
//         DataTable emptyMonths = new DataTable();
//         // emptyMonths.Columns.Add("MonthNo", typeof(int));
//         emptyMonths.Columns.Add("MonthId", typeof(int));
//         var tvp = cmd.Parameters.AddWithValue("@MonthNos", emptyMonths);
//         tvp.SqlDbType = SqlDbType.Structured;
//         tvp.TypeName = "dbo.MonthListTVP";

//         cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
//         cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

//         con.Open();
//         using (SqlDataAdapter da = new SqlDataAdapter(cmd))
//         {
//             DataSet ds = new DataSet();
//             da.Fill(ds); // ds.Tables[0] = header row, ds.Tables[1] = month rows

//             if (ds.Tables.Count < 2 || ds.Tables[0].Rows.Count == 0)
//                 return null;

//             var h = ds.Tables[0].Rows[0];

//             decimal totalDue = 0, totalPaid = 0;
//             var months = new List<object>();

//             foreach (DataRow r in ds.Tables[1].Rows)
//             {
//                 decimal totalFees = Convert.ToDecimal(r["TotalFees"]);
//                 decimal paid = Convert.ToDecimal(r["Paid"]);
//                 decimal due = Convert.ToDecimal(r["TotalDue"]);
//                 totalDue += totalFees;
//                 totalPaid += paid;

//                 months.Add(new
//                 {
//                     monthNo = Convert.ToInt32(r["MonthNo"]),
//                     monthName = r["MonthName"].ToString(),
//                     totalFees = totalFees,
//                     paid = paid,
//                     totalDue = due,
//                     status = r["Status"].ToString(),
//                     isCurrentMonth = Convert.ToInt32(r["IsCurrentMonth"]) == 1,
//                     isOverduePending = Convert.ToInt32(r["IsCurrentMonth"]) == 0 && r["Status"].ToString() != "Paid" && r["Status"].ToString() != "NA"
//                 });
//             }

//             return new
//             {
//                 sessionLabel = h["SessionName"]?.ToString(),
//                 studentName = h["StudentName"]?.ToString(),
//                 admissionNo = h["AdmissionNo"]?.ToString(),
//                 className = h["ClassName"]?.ToString(),
//                 sectionName = h["SectionName"]?.ToString(),
//                 totalAnnualDue = totalDue,
//                 totalPaid = totalPaid,
//                 totalBalance = totalDue - totalPaid,
//                 months = months
//             };
//         }
//     }
// }

// // ===================================================
// // Collect Payment for selected months
// // (Fees_Collection_CRUD @Mode='CollectPayment')
// // ===================================================
// public bool CollectFeesCollectionPayment(int studentId, int academicSessionId, List<int> monthNos,
//     string paymentMethod, string remarks, string userId, out string message)
// {
//     using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//     using (SqlCommand cmd = new SqlCommand("Fees_Collection_CRUD", con))
//     {
//         cmd.CommandType = CommandType.StoredProcedure;
//         cmd.Parameters.AddWithValue("@Mode", "CollectPayment");
//         cmd.Parameters.AddWithValue("@StudentId", studentId);
//         cmd.Parameters.AddWithValue("@AcademicSessionId", academicSessionId);
//         cmd.Parameters.AddWithValue("@PaymentMethod", (object)paymentMethod ?? DBNull.Value);
//         cmd.Parameters.AddWithValue("@Remarks", (object)remarks ?? DBNull.Value);
//         cmd.Parameters.AddWithValue("@UserId", (object)userId ?? DBNull.Value);

//         DataTable dtMonths = new DataTable();
//         // dtMonths.Columns.Add("MonthNo", typeof(int));
//         dtMonths.Columns.Add("MonthId", typeof(int));   
//         foreach (var m in monthNos) dtMonths.Rows.Add(m);
//         var tvp = cmd.Parameters.AddWithValue("@MonthNos", dtMonths);
//         tvp.SqlDbType = SqlDbType.Structured;
//         tvp.TypeName = "dbo.MonthListTVP";

//         cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
//         cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

//         con.Open();
//         cmd.ExecuteNonQuery();

//         int result = 0;
//         if (cmd.Parameters["@Result"].Value != DBNull.Value)
//             int.TryParse(cmd.Parameters["@Result"].Value.ToString(), out result);

//         message = cmd.Parameters["@msgOut"].Value?.ToString();
//         return result > 0;
//     }
// }

// // ===================================================
// // Payment History — feeds paymentHistoryModal
// // (Fees_Collection_CRUD @Mode='PaymentHistory')
// // ===================================================
// public List<object> GetFeesCollectionPaymentHistory(int studentId, int academicSessionId)
// {
//     var list = new List<object>();

//     using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
//     using (SqlCommand cmd = new SqlCommand("Fees_Collection_CRUD", con))
//     {
//         cmd.CommandType = CommandType.StoredProcedure;
//         cmd.Parameters.AddWithValue("@Mode", "PaymentHistory");
//         cmd.Parameters.AddWithValue("@StudentId", studentId);
//         cmd.Parameters.AddWithValue("@AcademicSessionId", academicSessionId);

//         DataTable emptyMonths = new DataTable();
//         // emptyMonths.Columns.Add("MonthNo", typeof(int));
//         emptyMonths.Columns.Add("MonthId", typeof(int));
//         var tvp = cmd.Parameters.AddWithValue("@MonthNos", emptyMonths);
//         tvp.SqlDbType = SqlDbType.Structured;
//         tvp.TypeName = "dbo.MonthListTVP";

//         cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
//         cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

//         con.Open();
//         using (SqlDataReader dr = cmd.ExecuteReader())
//         {
//             while (dr.Read())
//             {
//                 list.Add(new
//                 {
//                     monthName = dr["MonthName"].ToString(),
//                     amount = Convert.ToDecimal(dr["Amount"]),
//                     paymentMethod = dr["PaymentMethod"]?.ToString(),
//                     paymentDate = dr["PaymentDate"].ToString()
//                 });
//             }
//         }
//     }

//     return list;
// }
        
//     }
// }




using ERPSolutions.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Graph.CallRecords;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ERPSolutions.DAL
{
    public class FeesDal
    {
        int ResultCaller;
        string msgOutCaller;
        CultureInfo ci = new CultureInfo("en-GB");
        public IConfigurationRoot GetConnection()

        {

            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appSettings.json").Build();

            return builder;

        }
        public DataTable GetHeadCategories(string Mode)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("FeesHead_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;


                    cmd.Parameters.AddWithValue("@Mode", Mode);

                    // Output Params
                    cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                return dt;
            }

            return dt;
        }
        public DataTable FeeHead_Crud_Query(string mode, int? schoolId = null, int? feeHeadId = null)
        {
            var dt = new DataTable();
            try
            {
                using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
                using var cmd = new SqlCommand("FeesHead_Crud", con) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Mode", mode);
                cmd.Parameters.AddWithValue("@FeeHeadId", (object?)feeHeadId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SchoolId", (object?)schoolId ?? DBNull.Value);
                // Output Params
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception)
            {
                return dt;
            }
            return dt;
        }


        public int DeleteFeeHead(int id)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("FeesHead_Crud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FeeHeadId", id);
                cmd.Parameters.AddWithValue("@Mode", "Delete");
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

                con.Open();
                cmd.ExecuteNonQuery();
                int result = 0;
                if (cmd.Parameters["@Result"].Value != DBNull.Value)
                    int.TryParse(cmd.Parameters["@Result"].Value.ToString(), out result);

                // optional: string msg = cmd.Parameters["@msgOut"].Value?.ToString();

                return result;
            }
        }
        public DataTable GetHeadTypes(string Mode)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("FeesHead_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Mode", Mode);
                    cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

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

        // add this method inside the FeesDal class


                public DataTable GetDropdownlist(string mode, int? academicSessionId = null, int? schoolId = null)
        {
            var dt = new DataTable();
            try
            {
                using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
                using var cmd = new SqlCommand("Fee_Dropdownlist", con) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Mode", mode);
                cmd.Parameters.AddWithValue("@AcademicSessionId", academicSessionId ?? 0);
                cmd.Parameters.AddWithValue("@SchoolId", schoolId ?? 0);

                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception)
            {
                // log if you have logger
            }
            return dt;
        }

        public int SaveFeeHead(ERPSolutions.Models.FeeHead fh, string Mode, string userID, int SchoolID, out string errorMsg)
        {
            errorMsg = "";
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
                {
                    SqlCommand cmd = new SqlCommand("FeesHead_Crud", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FeeHeadId", fh.FeeHeadId);
                    cmd.Parameters.AddWithValue("@HeadName", fh.HeadName ?? string.Empty);
                    cmd.Parameters.AddWithValue("@HeadPrintName", fh.HeadPrintName ?? string.Empty);
                    cmd.Parameters.AddWithValue("@PriorityNo", (object)fh.PriorityNo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Remark", fh.Remark ?? string.Empty);
                    cmd.Parameters.AddWithValue("@IsConcessionApplicable", fh.IsConcessionApplicable);
                    cmd.Parameters.AddWithValue("@IsFineApplicable", fh.IsFineApplicable);
                    cmd.Parameters.AddWithValue("@ITR", fh.ITR);
                    cmd.Parameters.AddWithValue("@IsLateAdmissionWaiver", fh.IsLateAdmissionWaiver);
                    cmd.Parameters.AddWithValue("@SchoolId", SchoolID);

                    if (Mode == "Create")
                        cmd.Parameters.AddWithValue("@EnteredBy", userID);
                    else
                        cmd.Parameters.AddWithValue("@ModifyBy", userID);

                    cmd.Parameters.AddWithValue("@Mode", Mode);

                    cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();

                    int result = 0;
                    if (cmd.Parameters["@Result"].Value != DBNull.Value)
                        int.TryParse(cmd.Parameters["@Result"].Value.ToString(), out result);

                    if (cmd.Parameters["@msgOut"].Value != DBNull.Value)
                        errorMsg = cmd.Parameters["@msgOut"].Value.ToString();

                    return result;
                }
            }
            catch (Exception ex)
            {
                errorMsg = ex.Message;
                return -1;
            }
        }

        public int SaveFeeType(ERPSolutions.Models.FeeType fh, List<ERPSolutions.Models.FeeTypeInstallment> installments, string Mode, string userID, int SchoolID)
        {
            int result = 0;
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("FeeType_CRUD", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                foreach (var ins in installments)
                {
                    cmd.Parameters.Clear();

                    cmd.Parameters.AddWithValue("@FeeTypeId", fh.FeeTypeId);
                    cmd.Parameters.AddWithValue("@AcademicSessionId", fh.AcademicSessionId);
                    cmd.Parameters.AddWithValue("@FeeTypeName", fh.FeeTypeName ?? string.Empty);
                    cmd.Parameters.AddWithValue("@InstallmentTypeId", (object)fh.InstallmentTypeId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@UserId", userID);
                    cmd.Parameters.AddWithValue("@InstallmentNumber", ins.Installid);
                    cmd.Parameters.AddWithValue("@DueDate", (object?)ins.DueDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@InvoiceDate", (object?)ins.InvoiceDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Mode", Mode);

                    cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();

                    if (cmd.Parameters["@Result"].Value != DBNull.Value)
                        int.TryParse(cmd.Parameters["@Result"].Value.ToString(), out result);
                }

                con.Close();

                return result;

            }
        }


        public DataTable GetInstallmentsForType(string mode, int? schoolId = null, int? installmentTypeId = null, int? FeeTypeId = null)
        {
            var dt = new DataTable();
            try
            {
                using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
                using var cmd = new SqlCommand("FeeType_CRUD", con) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Mode", mode);
                cmd.Parameters.AddWithValue("@InstallmentTypeId", installmentTypeId);
                cmd.Parameters.AddWithValue("@FeeTypeId", FeeTypeId);
                // Output Params
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception)
            {
                // log if you have logger
            }
            return dt;
        }

        public DataTable GetFeeTypeDetail(string mode, int? schoolId = null, int? FeeTypeId = null)
        {
            var dt = new DataTable();
            try
            {
                using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
                using var cmd = new SqlCommand("FeeType_CRUD", con) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Mode", mode);
                cmd.Parameters.AddWithValue("@FeeTypeId", FeeTypeId);
                // Output Params
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception)
            {
                // log if you have logger
            }
            return dt;
        }
        public int DeleteFeeType(int id)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("FeeType_CRUD", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FeeTypeId", id);
                cmd.Parameters.AddWithValue("@Mode", "Delete");
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

                con.Open();
                cmd.ExecuteNonQuery();
                int result = 0;
                if (cmd.Parameters["@Result"].Value != DBNull.Value)
                    int.TryParse(cmd.Parameters["@Result"].Value.ToString(), out result);

                // optional: string msg = cmd.Parameters["@msgOut"].Value?.ToString();

                return result;
            }
        }

        public DataTable GetFeeTypeViewData(string mode, int? feeTypeId)
        {

            var dt = new DataTable();
            try
            {

                using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
                using var cmd = new SqlCommand("FeeType_CRUD", con) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Mode", mode);
                cmd.Parameters.AddWithValue("@FeeTypeId", feeTypeId);
                // Output Params
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception)
            {
                // log if you have logger
            }
            return dt;
        }
        /////////////////////////Structure///////////////////////////
        ///
        public DataTable GetInstallmentByFeeTypeID(string mode, int FeeTypeId, int FeeStructureId)
        {
            var dt = new DataTable();
            try
            {
                using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
                using var cmd = new SqlCommand("Fees_StructureDetail", con) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Mode", mode);

                cmd.Parameters.AddWithValue("@FeeTypeId", FeeTypeId);
                cmd.Parameters.AddWithValue("@StrucId", FeeStructureId);
                // Output Params
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception)
            {
                // log if you have logger
            }
            return dt;
        }
        public int ExecuteSave(FeeStructure model, int? installmentId, decimal? amount, int? FeeHeadId, int? FeeStructureDetailId,
     string createdBy, string Mode)
        {

            int result = 0;
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {

                SqlCommand cmd = new SqlCommand("Fees_StructureDetail", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                cmd.Parameters.AddWithValue("@AcademicSessionId", model.AcademicSessionId);
                cmd.Parameters.AddWithValue("@SchoolId", model.SchoolId);
                cmd.Parameters.AddWithValue("@FeeTypeId", model.FeeTypeId);
                cmd.Parameters.AddWithValue("@StructureName", model.StructureName);
                cmd.Parameters.AddWithValue("@PurposeType", (int)model.Purpose);
                cmd.Parameters.AddWithValue("@FeeHeadId", FeeHeadId);
                cmd.Parameters.AddWithValue("@InstallmentId", installmentId);
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
                cmd.Parameters.AddWithValue("@StrucId", model.FeeStructureId);
                cmd.Parameters.AddWithValue("@FeeStructureDetailId", FeeStructureDetailId);
                cmd.Parameters.AddWithValue("@InAllInstallments", model.InAllInstallments);
                cmd.Parameters.AddWithValue("@Mode", Mode);
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();

                if (cmd.Parameters["@Result"].Value != DBNull.Value)
                    int.TryParse(cmd.Parameters["@Result"].Value.ToString(), out result);


                con.Close();

                return result;
            }
        }

        public DataTable GetFeeStructureDetail(string mode, int? schoolId = null, int? FeeStructureId = null)
        {
            var dt = new DataTable();
            try
            {
                using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
                using var cmd = new SqlCommand("Fees_StructureDetail", con) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Mode", mode);
                cmd.Parameters.AddWithValue("@StrucId", FeeStructureId);
                // Output Params
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception)
            {
                // log if you have logger
            }
            return dt;
        }
        public int DeleteStructure(int id)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("Fees_StructureDetail", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StrucId", id);
                cmd.Parameters.AddWithValue("@Mode", "Delete");
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

                con.Open();
                cmd.ExecuteNonQuery();
                int result = 0;
                if (cmd.Parameters["@Result"].Value != DBNull.Value)
                    int.TryParse(cmd.Parameters["@Result"].Value.ToString(), out result);

                // optional: string msg = cmd.Parameters["@msgOut"].Value?.ToString();

                return result;
            }
        }
        public DataTable GetFeeStructureViewData(string mode, int? feeTypeId)
        {

            var dt = new DataTable();
            try
            {

                using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
                using var cmd = new SqlCommand("Fees_StructureDetail", con) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Mode", mode);
                cmd.Parameters.AddWithValue("@StrucId", feeTypeId);
                // Output Params
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception)
            {
                // log if you have logger
            }
            return dt;
        }
        public DataTable GetFeeStructureDetailById(string mode, int? schoolId = null, int? structureId = null)
        {
            var dt = new DataTable();
            try
            {
                using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
                using var cmd = new SqlCommand("Fees_StructureDetail", con) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Mode", mode);
                cmd.Parameters.AddWithValue("@StrucId", structureId);
                // Output Params
                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception)
            {
                // log if you have logger
            }
            return dt;
        }


        ////////////////////Mapping////////////
        public int SaveAssignmentHeader(FeeStructureAssignmentVM model, string mode, string userId)
        {

            int result = 0;
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("ClassId", typeof(int));
                dt.Columns.Add("IsForNewStudents", typeof(bool));
                dt.Columns.Add("IsForOldStudents", typeof(bool));

                foreach (var cls in model.ClassList)
                {
                    if (cls.IsForNewStudents || cls.IsForOldStudents)
                    {
                        dt.Rows.Add(cls.ClassId, cls.IsForNewStudents, cls.IsForOldStudents);
                    }
                }

                SqlCommand cmd = new SqlCommand("sp_SaveFeeStructureAssignment", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AssId", model.AssignmentId);
                cmd.Parameters.AddWithValue("@SchoolId", model.SchoolId);
                cmd.Parameters.AddWithValue("@AcademicSessionId", model.AcademicSessionId);
                cmd.Parameters.AddWithValue("@AdmissionCategoryId", model.AdmissionCategoryId);
                cmd.Parameters.AddWithValue("@StreamId", model.StreamId);
                cmd.Parameters.AddWithValue("@WingId", model.WingId);
                cmd.Parameters.AddWithValue("@FeeStructureId", model.FeeStructureId);
                cmd.Parameters.AddWithValue("@Mode", mode);
                cmd.Parameters.AddWithValue("@CreatedBy", userId);

                SqlParameter tvp = cmd.Parameters.AddWithValue("@ClassList", dt);
                tvp.SqlDbType = SqlDbType.Structured;
                tvp.TypeName = "dbo.ClassAssignmentTVP";

                con.Open();
                int assignmentId = Convert.ToInt32(cmd.ExecuteScalar());
                return assignmentId;
            }
        }

        public List<FeeStructureAssignmentGridVM> GetAssignmentGrid(string mode)
        {
            var list = new List<FeeStructureAssignmentGridVM>();

            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                using (SqlCommand cmd = new SqlCommand("sp_SaveFeeStructureAssignment", con))
                {
                    cmd.Parameters.AddWithValue("@Mode", mode);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new FeeStructureAssignmentGridVM
                            {
                                AssignmentId = Convert.ToInt32(dr["AssignmentId"]),
                                SchoolName = dr["SchoolName"]?.ToString(),
                                SessionName = dr["SessionName"]?.ToString(),
                                StreamName = dr["StreamName"]?.ToString(),
                                WingName = dr["wingName"]?.ToString(),
                                StructureName = dr["StructureName"]?.ToString(),
                                FeeTypeName = dr["FeeTypeName"]?.ToString(),
                                Amount = dr["Amount"]?.ToString(),
                            });
                        }
                    }
                }

                return list;
            }

        }



        public DataSet GetAssignmentById(int AssignmentId)
        {
            var dt = new DataSet();
            try
            {
                using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
                using var cmd = new SqlCommand("sp_SaveFeeStructureAssignment", con) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Mode", "Edit");
                cmd.Parameters.AddWithValue("@AssId", AssignmentId);


                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception)
            {
                // log if you have logger
            }
            return dt;
        }
        public int DeleteAssignment(int id)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("sp_SaveFeeStructureAssignment", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AssId", id);
                cmd.Parameters.AddWithValue("@Mode", "Delete");

                con.Open();
                cmd.ExecuteNonQuery();
                int result = 0;


                // optional: string msg = cmd.Parameters["@msgOut"].Value?.ToString();

                return result;
            }
        }


        ////////////////////////ConcessionPolicy******///////
        private DataTable CreateConcessionPolicyDetailDT(
        List<FeeHeadPolicyVM> list)
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("FromMonth", typeof(int));
            dt.Columns.Add("ToMonth", typeof(int));
            dt.Columns.Add("FeeHeadID", typeof(int));
            dt.Columns.Add("FromPercent", typeof(decimal));
            dt.Columns.Add("ToPercent", typeof(decimal));
            dt.Columns.Add("MaxUpToAmount", typeof(decimal));
            dt.Columns.Add("IsSelect", typeof(bool));

            foreach (var item in list)
            {
                dt.Rows.Add(
                    item.FromMonth,
                    item.ToMonth,
                    item.FeeHeadID,
                    item.FromPercent ?? (object)DBNull.Value,
                    item.ToPercent ?? (object)DBNull.Value,
                    item.MaxUpToAmount ?? (object)DBNull.Value,
                    item.IsSelect
                );
            }

            return dt;
        }

        public int SaveConcessionPolicy(ConcessionPolicyFilter model, List<FeeHeadPolicyVM> detailList, string mode, string userId)
        {

            int result = 0;
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("usp_CRUDConcessionPolicy", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ConcessionPolicyId", model.ConcessionPolicyId);
                cmd.Parameters.AddWithValue("@SessionId", model.SessionId);
                cmd.Parameters.AddWithValue("@SchoolId", model.SchoolId);
                cmd.Parameters.AddWithValue("@PolicyTypeId", model.PolicyTypeid);
                cmd.Parameters.AddWithValue("@PolicyName", model.PolicyName);
                cmd.Parameters.AddWithValue("@FromDate", model.FromDate);
                cmd.Parameters.AddWithValue("@ToDate", model.ToDate);
                cmd.Parameters.AddWithValue("@Mode", mode);
                cmd.Parameters.AddWithValue("@CreatedBy", userId);
                SqlParameter tvp = cmd.Parameters.AddWithValue("@Detail", CreateConcessionPolicyDetailDT(detailList)
       );
                con.Open();
                int assignmentId = Convert.ToInt32(cmd.ExecuteScalar());
                return assignmentId;
            }
        }


        public List<ConcessionPolicyItem> GetPolicyGrid(string mode)
        {
            var list = new List<ConcessionPolicyItem>();

            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                using (SqlCommand cmd = new SqlCommand("usp_CRUDConcessionPolicy", con))
                {
                    cmd.Parameters.AddWithValue("@Mode", mode);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new ConcessionPolicyItem
                            {
                                ConcessionPolicyId = Convert.ToInt32(dr["ConcessionPolicyId"]),
                                SchoolName = dr["SchoolName"]?.ToString(),
                                SessionName = dr["SessionName"]?.ToString(),
                                PolicyType = dr["PolicyTypeName"]?.ToString(),
                                PolicyName = dr["policyname"]?.ToString(),
                                FromDate = dr["FromDate"]?.ToString(),
                                ToDate = dr["ToDate"]?.ToString(),

                            });
                        }
                    }
                }

                return list;
            }

        }

        public List<ConcessionPolicyFilter> GetPolicyGridById(string mode, int id = 0)
        {
            var list = new List<ConcessionPolicyFilter>();

            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                using (SqlCommand cmd = new SqlCommand("usp_CRUDConcessionPolicy", con))
                {
                    cmd.Parameters.AddWithValue("@ConcessionPolicyId", id);
                    cmd.Parameters.AddWithValue("@Mode", mode);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new ConcessionPolicyFilter
                            {
                                ConcessionPolicyId = Convert.ToInt32(dr["ConcessionPolicyId"]),
                                SchoolId = Convert.ToInt32(dr["SchoolId"]),
                                SessionId = Convert.ToInt32(dr["SessionId"]),
                                PolicyTypeid = Convert.ToInt32(dr["PolicyTypeId"]),
                                PolicyName = dr["policyname"]?.ToString(),
                                FromDate = dr["FromDate"] == DBNull.Value
    ? (DateTime?)null
    : Convert.ToDateTime(dr["FromDate"]),

                                ToDate = dr["ToDate"] == DBNull.Value
    ? (DateTime?)null
    : Convert.ToDateTime(dr["ToDate"]),

                            });
                        }
                    }
                }

                return list;
            }

        }

        public int DeletePolicy(int id)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {


                SqlCommand cmd = new SqlCommand("usp_CRUDConcessionPolicy", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ConcessionPolicyId", id);
                cmd.Parameters.AddWithValue("@Mode", "Delete");

                con.Open();
                int result = cmd.ExecuteNonQuery();



                // optional: string msg = cmd.Parameters["@msgOut"].Value?.ToString();

                return result;
            }
        }
        public List<ConcessionPolicyItem> GetConcessionPolicyList(int? sessionId, int? schoolId, int? policyTypeId, string searchText, string Mode)
        {
            var list = new List<ConcessionPolicyItem>();

            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                using (SqlCommand cmd = new SqlCommand("usp_CRUDConcessionPolicy", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@SessionId", (object)sessionId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SchoolId", (object)schoolId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PolicyTypeId", (object)policyTypeId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SearchText", string.IsNullOrEmpty(searchText) ? DBNull.Value : searchText);
                    cmd.Parameters.AddWithValue("@Mode", Mode);

                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new ConcessionPolicyItem
                            {
                                ConcessionPolicyId = Convert.ToInt32(dr["ConcessionPolicyId"]),
                                //SessionId = Convert.ToInt32(dr["SessionId"]),
                                SessionName = dr["SessionName"].ToString(),
                                //SchoolId = Convert.ToInt32(dr["SchoolId"]),
                                SchoolName = dr["SchoolName"].ToString(),
                                // PolicyTypeId = Convert.ToInt32(dr["PolicyTypeId"]),
                                PolicyType = dr["PolicyTypeName"].ToString(),
                                PolicyName = dr["PolicyName"].ToString(),
                                FromDate = dr["FromDate"].ToString(),
                                ToDate = dr["ToDate"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public DataSet GetsearchStudentDetails(string searchText, string mode)
        {
            var dt = new DataSet();
            try
            {
                using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
                using var cmd = new SqlCommand("Fee_FeesReceiptCrud", con) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@mode", mode);
                cmd.Parameters.AddWithValue("@SearchText", searchText);


                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception)
            {
                // log if you have logger
            }
            return dt;
        }


        public DataSet GetStudentDetail(int studentId, int classId, int sectionId, int sessionId)
        {
            var dt = new DataSet();
            try
            {
                using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
                using var cmd = new SqlCommand("Fee_FeesReceiptCrud", con) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@mode", "GetStudentById");
                cmd.Parameters.AddWithValue("@stid", studentId);
                cmd.Parameters.AddWithValue("@classId", classId);
                cmd.Parameters.AddWithValue("@sectionId", sectionId);
                cmd.Parameters.AddWithValue("@sessionId", sessionId);


                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception)
            {
                // log if you have logger
            }
            return dt;
        }

        public DataSet GetStudentAutoComplete(string searchText, string mode)
        {
            var dt = new DataSet();
            try
            {
                using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
                using var cmd = new SqlCommand("Fee_FeesReceiptCrud", con) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@mode", mode);
                cmd.Parameters.AddWithValue("@SearchText", searchText);


                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception)
            {
                // log if you have logger
            }
            return dt;
        }


        public DataSet GetStudentsByClassSectionSession(int? classId, int? sectionId, int? sessionId)
        {
            var dt = new DataSet();
            try
            {
                using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
                using var cmd = new SqlCommand("Fee_FeesReceiptCrud", con) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@mode", "StudentsByClassSectionSession");
                cmd.Parameters.AddWithValue("@classId", classId);
                cmd.Parameters.AddWithValue("@sectionId", sectionId);
                cmd.Parameters.AddWithValue("@sessionId", sessionId);
                // cmd.Parameters.AddWithValue("@SearchText", searchText);


                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception)
            {
                // log if you have logger
            }
            return dt;
        }
        public List<InstallmentInvoiceModel> GetInstallmentInvoices(int? Stid)
        {
            var list = new List<InstallmentInvoiceModel>();

            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                using (SqlCommand cmd = new SqlCommand("Fee_FeesReceiptCrud", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@stid", (object)Stid ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Mode", "BindGrid");

                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new InstallmentInvoiceModel
                            {
                                InvoiceId = Convert.ToInt32(dr["InvoiceId"]),
                                InvoiceNo = dr["InvoiceNo"]?.ToString() ?? "",

                                InvoiceDate = dr["InvoiceDate"] == DBNull.Value
                                    ? DateTime.MinValue
                                    : Convert.ToDateTime(dr["InvoiceDate"]),

                                TotalAmount = dr["TotalAmount"] == DBNull.Value
                                    ? 0
                                    : Convert.ToDecimal(dr["TotalAmount"]),
                                DueAmount = dr["TotalDue"] == DBNull.Value
                                    ? 0
                                    : Convert.ToDecimal(dr["TotalDue"]),
                                Status = dr["Status"]?.ToString() ?? "",
                            });
                        }
                    }
                }
            }
            return list;
        }

        public DataTable GetfeeSummary(int? Stid)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                using (SqlCommand cmd = new SqlCommand("Fee_FeesReceiptCrud", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@stid", (object)Stid ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Mode", "FeeSummary");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            return dt;
        }


        public List<FeeHeadPolicyVM> GetHeadDetailList(int? policyTypeId)
        {
            var list = new List<FeeHeadPolicyVM>();

            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                using (SqlCommand cmd = new SqlCommand("usp_CRUDConcessionPolicy", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ConcessionPolicyId", policyTypeId);
                    cmd.Parameters.AddWithValue("@Mode", "HeadDetail");

                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new FeeHeadPolicyVM
                            {
                                FeeHeadID = Convert.ToInt32(dr["HeadId"]),
                                FeeHead = dr["HeadName"]?.ToString() ?? "",

                                FromPercent = dr["FromPercent"] == DBNull.Value
                        ? 0
                        : Convert.ToDecimal(dr["FromPercent"]),

                                ToPercent = dr["ToPercent"] == DBNull.Value
                        ? 0
                        : Convert.ToDecimal(dr["ToPercent"]),

                                MaxUpToAmount = dr["MaxUpToAmount"] == DBNull.Value
                        ? 0
                        : Convert.ToDecimal(dr["MaxUpToAmount"]),
                                IsSelect = dr["IsSelect"] == DBNull.Value
            ? false
            : Convert.ToInt32(dr["IsSelect"]) == 1

                            });
                        }
                    }
                }
            }
            return list;
        }
        public List<InvoiceItemViewModel> GetGetInvoicewiseheadId(string mode, int id = 0)
        {
            var list = new List<InvoiceItemViewModel>();

            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                using (SqlCommand cmd = new SqlCommand("Fee_FeesReceiptCrud", con))
                {
                    cmd.Parameters.AddWithValue("@InvoiceId", id);
                    cmd.Parameters.AddWithValue("@Mode", mode);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new InvoiceItemViewModel
                            {
                                FeeHeadId = Convert.ToInt32(dr["HeadId"]),
                                Invoicedetailid = Convert.ToInt32(dr["invoicedetailid"]),
                                FeeHead = (dr["HeadName"].ToString()),
                                Amount = Convert.ToDecimal(dr["Amount"]),
                                InvoiceNo = (dr["invoiceno"].ToString()),
                                StudentId = Convert.ToInt32(dr["StudentId"]),
                                WaiveOffAmount = Convert.ToDecimal(dr["WaiveOffAmount"]),
                            });
                        }
                    }
                }

                return list;
            }

        }

        public string PaySelectedInvoices(    int studentId,    string userId,    decimal totalDueAmount,        List<InvoicePayItemVM> invoiceList, PaySelectedInvoicesVM model)
        {
            using (SqlConnection con = new SqlConnection(    GetConnection().GetSection("ConnectionStrings")    .GetSection("DefaultConnection").Value))
            {
                using (SqlCommand cmd = new SqlCommand("Fee_FeesReceiptCrud", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Create DataTable for TVP
                    DataTable invoiceTable = new DataTable();
                    invoiceTable.Columns.Add("InvoiceId", typeof(int));
                    invoiceTable.Columns.Add("DueAmount", typeof(decimal));

                    foreach (var inv in invoiceList)
                    {

                        invoiceTable.Rows.Add(inv.InvoiceId, inv.DueAmount);
                    }

                    // Parameters
                    cmd.Parameters.Add("@stid", SqlDbType.Int).Value = studentId;
                    cmd.Parameters.Add("@UserId", SqlDbType.NVarChar, 50).Value = userId;
                    cmd.Parameters.Add("@TotalDueAmount", SqlDbType.Decimal).Value = totalDueAmount;
                    cmd.Parameters.Add("@Mode", SqlDbType.NVarChar, 50).Value = "PaySelectedInvoices";
                    // Paymode & remark
                    cmd.Parameters.Add("@PaymodeId", SqlDbType.Int).Value = model.PaymodeId;
                    cmd.Parameters.Add("@Remark", SqlDbType.NVarChar, 500).Value = (object)model.Remark ?? DBNull.Value;

                    // Cheque
                    cmd.Parameters.Add("@ChequeNo", SqlDbType.NVarChar, 50).Value = (object)model.ChequeNo ?? DBNull.Value;
                    cmd.Parameters.Add("@ChequeMicr", SqlDbType.NVarChar, 50).Value = (object)model.ChequeMicr ?? DBNull.Value;
                    cmd.Parameters.Add("@ChequeDate", SqlDbType.Date).Value = (object)model.ChequeDate ?? DBNull.Value;
                    cmd.Parameters.Add("@ChequeBankId", SqlDbType.NVarChar, 50).Value = (object)model.ChequeBank ?? DBNull.Value;
                    cmd.Parameters.Add("@ChequeBranch", SqlDbType.NVarChar, 100).Value = (object)model.ChequeBranch ?? DBNull.Value;

                    // DD
                    cmd.Parameters.Add("@DDNo", SqlDbType.NVarChar, 50).Value = (object)model.DDNo ?? DBNull.Value;
                    cmd.Parameters.Add("@DDMicr", SqlDbType.NVarChar, 50).Value = (object)model.DDMicr ?? DBNull.Value;
                    cmd.Parameters.Add("@DDDate", SqlDbType.Date).Value = (object)model.DDDate ?? DBNull.Value;
                    cmd.Parameters.Add("@DDBankId", SqlDbType.Int).Value = (object)model.DDBankId ?? DBNull.Value;
                    cmd.Parameters.Add("@DDBranch", SqlDbType.NVarChar, 100).Value = (object)model.DDBranch ?? DBNull.Value;

                    // Card
                    cmd.Parameters.Add("@CardType", SqlDbType.NVarChar, 50).Value = (object)model.CardType ?? DBNull.Value;
                    cmd.Parameters.Add("@CardBankId", SqlDbType.NVarChar, 50).Value = (object)model.CardBank ?? DBNull.Value;
                    cmd.Parameters.Add("@CardInvoice", SqlDbType.NVarChar, 50).Value = (object)model.CardInvoice ?? DBNull.Value;

                    // NEFT
                    cmd.Parameters.Add("@NeftRef", SqlDbType.NVarChar, 100).Value = (object)model.NeftRef ?? DBNull.Value;

                    // TVP
                    SqlParameter tvp = cmd.Parameters.AddWithValue("@InvoiceList", invoiceTable);
                    tvp.SqlDbType = SqlDbType.Structured;
                    tvp.TypeName = "dbo.InvoicePayType";

                    con.Open();

                    // If SP returns single value
                    string msg = Convert.ToString(cmd.ExecuteScalar());

                    return msg;
                }
            }

        }

        public DataTable GetReceiptData(string receiptNo)
        {
            var dt = new DataTable();
            try
            {
                using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
                using var cmd = new SqlCommand("Fee_FeesReceiptCrud", con) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@mode", "PrintReceipt");
                cmd.Parameters.AddWithValue("@ReceiptNo", receiptNo);


                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception)
            {
                // log if you have logger
            }
            return dt;
        }

        public DataTable GetPrintInvoice(int invoiceId)
        {
            var dt = new DataTable();
            try
            {
                using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
                using var cmd = new SqlCommand("Fee_FeesReceiptCrud", con) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@mode", "PrintInvoice");
                cmd.Parameters.AddWithValue("@invoiceId", invoiceId);


                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception)
            {
                // log if you have logger
            }
            return dt;
        }
        public void SaveWaiveOff(List<InvoiceWaiveOffVM> list, string enteredBy)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                con.Open();

                foreach (var x in list)
                {
                    if (x.WaiveOffAmount > 0)
                    {
                        SqlCommand cmd = new SqlCommand("Fee_FeesReceiptCrud", con);
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@stid", x.StudentId);
                        cmd.Parameters.AddWithValue("@InvoiceId", x.InvoiceDetailId);
                        cmd.Parameters.AddWithValue("@TotalDueAmount", x.Amount);
                        cmd.Parameters.AddWithValue("@WaiveOffAmount", x.WaiveOffAmount);
                        cmd.Parameters.AddWithValue("@HeadId", x.HeadId);
                        cmd.Parameters.AddWithValue("@UserId", enteredBy);
                        cmd.Parameters.AddWithValue("@mode", "InvoiceWaiveOff");


                        cmd.ExecuteNonQuery();
                    }
                }
                con.Close();
            }
        }
        public DataTable GetPreviousReceipts(int studentId)
        {
            var dt = new DataTable();
            try
            {
                using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
                using var cmd = new SqlCommand("Fee_FeesReceiptCrud", con) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@mode", "PreviousReceipts");
                cmd.Parameters.AddWithValue("@stid", studentId);


                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception)
            {
                // log if you have logger
            }
            return dt;
        }
        public DataSet GetConcessionPolicies(int studentid)
        {
            DataSet dt = new DataSet();

            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                using (SqlCommand cmd = new SqlCommand("Fee_FeesReceiptCrud", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@stid", (object)studentid ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Mode", "GetConcessionPolicies");
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();
                }
            }
            return dt;
        }
        public int SaveConcessionMapping(int StudentId,
     int ConcessionPolicyId,
     int AcademicYearId, string userId)
        {

            int result = 0;
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {

                SqlCommand cmd = new SqlCommand("Fee_FeesReceiptCrud", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@mode", "SaveConcessionMapping");
                cmd.Parameters.AddWithValue("@stid", StudentId);
                cmd.Parameters.AddWithValue("@ConcessionPolicyId", ConcessionPolicyId);
                cmd.Parameters.AddWithValue("@sessionId", AcademicYearId);
                cmd.Parameters.AddWithValue("@UserId", userId);

                con.Open();
                int assignmentId = cmd.ExecuteNonQuery();
                return assignmentId;


            }
        }

        public async Task<List<StudentConcession>> GetStudentConcessionsAsync()
        {
            var list = new List<StudentConcession>();

            using (SqlConnection con = new SqlConnection(
                GetConnection().GetSection("ConnectionStrings")
                               .GetSection("DefaultConnection").Value))
            {
                await con.OpenAsync();
                try
                {
                    SqlCommand cmd = new SqlCommand("Fee_StudentConcession_CRUD", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@Mode", "GET"));  // use GET not Grid

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            list.Add(new StudentConcession
                            {
                                StudentId = reader["StudentId"] != DBNull.Value ? Convert.ToInt32(reader["StudentId"]) : 0,
                                StudentName = reader["StudentName"]?.ToString(),
                                AdmissionNumber = reader["AdmissionNumber"]?.ToString(),
                                Class = reader["Class"]?.ToString(),
                                Section = reader["Section"]?.ToString(),
                                StreamName = reader["StreamName"]?.ToString(),
                                PolicyName = reader["PolicyName"]?.ToString(),
                                CreatedOn = reader["CreatedOn"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["CreatedOn"]) : null,
                                Remark = reader["Remark"]?.ToString(),
                                PolicyId = reader["ConcessionPolicyId"]?.ToString(),
                                DeletedDate = reader["DeletedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["DeletedDate"]) : null,
                                Session = reader["SessionName"]?.ToString(),
                                CreatedBy = reader["CreatedBy"]?.ToString(),
                                IsActive = reader["IsActive"] != DBNull.Value ? Convert.ToBoolean(reader["IsActive"]) : false
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    return list;
                }
            }
            return list;
        }
        public DataSet GetStudentDetailByClassSectionSession(int? classId, int? sectionId, int? sessionId, int? StreamId)
        {
            var dt = new DataSet();
            try
            {
                using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
                using var cmd = new SqlCommand("Fee_StudentConcession_CRUD", con) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@mode", "StudentsDetail");
                cmd.Parameters.AddWithValue("@classId", classId);
                cmd.Parameters.AddWithValue("@sectionId", sectionId);
                cmd.Parameters.AddWithValue("@sessionId", sessionId);
                cmd.Parameters.AddWithValue("@StreamId", StreamId);


                using var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception)
            {
                return dt;
            }
            return dt;
        }

        // Add this method inside the FeesDal class (near other CRUD methods)
        public int DeactivateStudentConcession(int StudentId, int ConcessionPolicyId, DateTime DeletedDate, string Remark, string userId)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                using (SqlCommand cmd = new SqlCommand("Fee_StudentConcession_CRUD", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure; // keep consistent with other calls
                                                                   // mode must match stored procedure implementation; using "Deactivate" here
                    cmd.Parameters.AddWithValue("@mode", "Deactivate");
                    cmd.Parameters.AddWithValue("@stid", StudentId);
                    cmd.Parameters.AddWithValue("@ConcessionPolicyId", ConcessionPolicyId);
                    cmd.Parameters.AddWithValue("@DeletedDate", (object)DeletedDate);
                    cmd.Parameters.AddWithValue("@Remark", (object)Remark ?? DBNull.Value);

                    con.Open();
                    int affected = cmd.ExecuteNonQuery();
                    return affected;
                }
            }
        }
        public DataTable GetConcessionPolicyDetail(int ConcessionPolicyId)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                using (SqlCommand cmd = new SqlCommand("Fee_StudentConcession_CRUD", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure; // keep consistent with other calls
                                                                   // mode must match stored procedure implementation; using "Deactivate" here
                    cmd.Parameters.AddWithValue("@mode", "ConcessionPolicyDetail");

                    cmd.Parameters.AddWithValue("@ConcessionPolicyId", ConcessionPolicyId);

                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();

                }
            }
            return dt;
        }


        public async Task<List<WaveOffListVM>> GetWaveoffAsync()
        {
            var list = new List<WaveOffListVM>();

            using (SqlConnection con = new SqlConnection(
                GetConnection().GetSection("ConnectionStrings")
                               .GetSection("DefaultConnection").Value))
            {
                await con.OpenAsync();
                try
                {
                    SqlCommand cmd = new SqlCommand("Fee_Waveoff_CRUD", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@Mode", "GET"));  // use GET not Grid

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            list.Add(new WaveOffListVM
                            {
                                StudentId = reader["StudentId"] != DBNull.Value ? Convert.ToInt32(reader["StudentId"]) : 0,
                                StudentName = reader["StudentName"]?.ToString(),
                                DueSession = reader["Duesession"]?.ToString(),
                                InvoiceNo = reader["InvoiceNo"]?.ToString(),
                                HeadName = reader["HeadName"]?.ToString(),

                                WaveAmount = reader["WaiveOffAmount"] != DBNull.Value ? Convert.ToDecimal(reader["WaiveOffAmount"]) : 0,
                                AdjustmentAmount = reader["Adjustment"] != DBNull.Value ? Convert.ToDecimal(reader["Adjustment"]) : 0,

                                Reason = reader["Reason"]?.ToString(),

                                IsCancel = reader["IsCancel"] != DBNull.Value ? Convert.ToBoolean(reader["IsCancel"]) : false,

                                ApprovedBy = reader["ApprovedBy"]?.ToString(),

                                WaveId = reader["RecordId"] != DBNull.Value ? Convert.ToInt32(reader["RecordId"]) : 0,

                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    return list;
                }
            }
            return list;
        }

        public DataTable GetWaveDetailByClassSectionSession(int sessionId, int Studentid)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                using (SqlCommand cmd = new SqlCommand("Fee_Waveoff_CRUD", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure; // keep consistent with other calls
                                                                   // mode must match stored procedure implementation; using "Deactivate" here
                    cmd.Parameters.AddWithValue("@mode", "GET2");

                    cmd.Parameters.AddWithValue("@sessionId", sessionId);
                    cmd.Parameters.AddWithValue("@Studentid", Studentid);

                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    con.Close();

                }
            }
            return dt;
        }
        public void SaveWaveOff(List<WaveOffSaveVM> model, string userId)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                con.Open();

                foreach (var item in model)
                {
                    using (SqlCommand cmd = new SqlCommand("Fee_Waveoff_CRUD", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@mode", "insert");
                        cmd.Parameters.AddWithValue("@StudentId", item.Studentid);
                        cmd.Parameters.AddWithValue("@InvoiceDetailId", item.InvoiceDetailId);
                        cmd.Parameters.AddWithValue("@WaiveOffAmount", item.WaiveOffAmount);
                        cmd.Parameters.AddWithValue("@Adjustment", item.Adjustment);
                        cmd.Parameters.AddWithValue("@Remark", item.Remark ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Reason", item.Reason);
                        cmd.Parameters.AddWithValue("@HeadId", item.Headid);
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        cmd.Parameters.AddWithValue("@ApprovedBY", item.ApprovedBY);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }


        public void CancelWaveOff(int waveId)
        {
            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("Fee_Waveoff_CRUD", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@mode", "Cancel");
                    cmd.Parameters.AddWithValue("@WaveOfId", waveId);


                    cmd.ExecuteNonQuery();

                }
            }

        }

        // ===================================================
        // NEW: Fee Structure Wizard support (FeeType.cshtml)
        // ===================================================

        // Step 1 dropdown source — reuses existing Fee_Dropdownlist SP
        // ⚠️ Confirm the exact @Mode string your Fee_Dropdownlist SP expects for fee types
        public List<FeeTypesMaster> GetFeeTypeMasterList()
        {
            var list = new List<FeeTypesMaster>();
            var dt = GetDropdownlist("FeeType");
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new FeeTypesMaster
                {
                    FeeTypeId = Convert.ToInt32(row["FeeTypeId"]),
                    FeeTypeName = row["FeeTypeName"].ToString()
                });
            }
            return list;
        }

        // Step 3 dropdown source — reuses existing Fee_Dropdownlist SP
        // ⚠️ Confirm the exact @Mode string your Fee_Dropdownlist SP expects for classes
        public List<ClassFeeMappingVM> GetClassMasterList()
        {
            var list = new List<ClassFeeMappingVM>();
            var dt = GetDropdownlist("Class");
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new ClassFeeMappingVM
                {
                    ClassId = Convert.ToInt32(row["ClassId"]),
                    ClassName = row["ClassName"].ToString()
                });
            }
            return list;
        }

        // Saves the wizard: fee type + amount rows, months, and classes together
        // ⚠️ Requires stored procedure dbo.FeeStructure_Wizard_CRUD and TVP types
        // (dbo.FeeAmountTVP, dbo.MonthListTVP, dbo.ClassListTVP) — see accompanying SQL script
    public int SaveFeeTypeWizard(ERPSolutions.Models.FeeType model, string mode, string userId, int schoolId, out string errorMsg)
{
    int result = 0;
    errorMsg = "";

    using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
    {
        DataTable dtAmounts = new DataTable();
        dtAmounts.Columns.Add("FeeTypeId", typeof(int));
        dtAmounts.Columns.Add("Amount", typeof(decimal));
        foreach (var row in model.FeeAmounts)
        {
            if (row.FeeTypeId.HasValue && row.Amount.HasValue)
                dtAmounts.Rows.Add(row.FeeTypeId.Value, row.Amount.Value);
        }

        DataTable dtMonths = new DataTable();
        dtMonths.Columns.Add("MonthNo", typeof(int));
        foreach (var m in model.SelectedMonths)
            dtMonths.Rows.Add(m);

        DataTable dtClasses = new DataTable();
        dtClasses.Columns.Add("ClassId", typeof(int));
        foreach (var c in model.SelectedClasses)
            dtClasses.Rows.Add(c);

        SqlCommand cmd = new SqlCommand("FeeStructure_Wizard_CRUD", con);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@FeeTypeId", model.FeeTypeId == 0 ? (object)DBNull.Value : model.FeeTypeId);
        cmd.Parameters.AddWithValue("@AcademicSessionId", (object?)model.AcademicSessionId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@SchoolId", schoolId);
        cmd.Parameters.AddWithValue("@Mode", mode);
        cmd.Parameters.AddWithValue("@UserId", userId);

        // NEW: SP's Update mode needs a single @ClassId (the edit flow always
        // works on ONE FeeType+Class row at a time — model.SelectedClasses will
        // have exactly one entry when coming from the Edit form, so take the first).
        // Without this, @ClassId stays NULL on the SP side and the Update insert
        // fails with "Cannot insert the value NULL into column 'ClassId'".
        int? classIdForUpdate = model.SelectedClasses != null && model.SelectedClasses.Any()
            ? model.SelectedClasses.First()
            : (int?)null;
        cmd.Parameters.AddWithValue("@ClassId", (object?)classIdForUpdate ?? DBNull.Value);

        var tvp1 = cmd.Parameters.AddWithValue("@FeeAmounts", dtAmounts);
        tvp1.SqlDbType = SqlDbType.Structured;
        tvp1.TypeName = "dbo.FeeAmountTVP";

        var tvp2 = cmd.Parameters.AddWithValue("@Months", dtMonths);
        tvp2.SqlDbType = SqlDbType.Structured;
        tvp2.TypeName = "dbo.MonthListTVP";

        var tvp3 = cmd.Parameters.AddWithValue("@Classes", dtClasses);
        tvp3.SqlDbType = SqlDbType.Structured;
        tvp3.TypeName = "dbo.ClassListTVP";

        cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
        cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

        try
        {
            con.Open();
            cmd.ExecuteNonQuery();

            if (cmd.Parameters["@Result"].Value != DBNull.Value)
                int.TryParse(cmd.Parameters["@Result"].Value.ToString(), out result);

            if (cmd.Parameters["@msgOut"].Value != DBNull.Value)
                errorMsg = cmd.Parameters["@msgOut"].Value.ToString();
        }
        catch (Exception ex)
        {
            errorMsg = ex.Message;
            result = -1;
        }
    }

    return result;
}

        // ===================================================
        // NEW: Fee Type Wizard LISTING — calls the SAME SP used by Save
        // (FeeStructure_Wizard_CRUD @Mode='List'), NOT the old FeeType_CRUD.
        // The grid columns (Fee Type, APR..MAR) only exist in this SP's
        // List output, so this is the method that actually feeds the grid.
        // The TVPs are unused in List mode but the SP still requires them
        // to be passed (they're declared READONLY, not optional) — so we
        // pass empty structured tables with matching column shapes.
        // ===================================================
      public DataTable GetFeeTypeWizardList(int? academicSessionId = null, int? schoolId = null)
{
    var dt = new DataTable();
    try
    {
        using var con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value);
        using var cmd = new SqlCommand("FeeStructure_Wizard_CRUD", con) { CommandType = CommandType.StoredProcedure };

        cmd.Parameters.AddWithValue("@Mode", "List");
        cmd.Parameters.AddWithValue("@AcademicSessionId", (object?)academicSessionId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@SchoolId", (object?)schoolId ?? DBNull.Value);

        DataTable dtAmounts = new DataTable();
        dtAmounts.Columns.Add("FeeTypeId", typeof(int));
        dtAmounts.Columns.Add("Amount", typeof(decimal));
        var tvp1 = cmd.Parameters.AddWithValue("@FeeAmounts", dtAmounts);
        tvp1.SqlDbType = SqlDbType.Structured;
        tvp1.TypeName = "dbo.FeeAmountTVP";

        DataTable dtMonths = new DataTable();
        dtMonths.Columns.Add("MonthNo", typeof(int));
        var tvp2 = cmd.Parameters.AddWithValue("@Months", dtMonths);
        tvp2.SqlDbType = SqlDbType.Structured;
        tvp2.TypeName = "dbo.MonthListTVP";

        DataTable dtClasses = new DataTable();
        dtClasses.Columns.Add("ClassId", typeof(int));
        var tvp3 = cmd.Parameters.AddWithValue("@Classes", dtClasses);
        tvp3.SqlDbType = SqlDbType.Structured;
        tvp3.TypeName = "dbo.ClassListTVP";

        cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
        cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

        using var da = new SqlDataAdapter(cmd);
        da.Fill(dt);
    }
    catch (Exception ex)
    {
        // TEMP DEBUG — throw so we can see the real error
        throw new Exception("GetFeeTypeWizardList failed: " + ex.Message, ex);
    }
    return dt;
}

        // ===================================================
        // Deletes ONE FeeType+Class row from the wizard detail table.
        // Calls FeeStructure_Wizard_CRUD @Mode='DeleteRow'.
        // FIX: SP's WHERE clause also matches on AcademicSessionId
        // (AcademicSessionId = @AcademicSessionId AND FeeTypeId = @FeeTypeId
        // AND ClassId = @ClassId). Previously @AcademicSessionId was never
        // being passed, so it stayed NULL — and "col = NULL" never matches
        // any row in SQL, causing the delete to silently affect 0 rows.
        // ===================================================
        public int DeleteFeeTypeWizardRow(int feeTypeId, int classId, int academicSessionId, int schoolId, out string errorMsg)
        {
            int result = 0;
            errorMsg = "";

            using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
            {
                SqlCommand cmd = new SqlCommand("FeeStructure_Wizard_CRUD", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Mode", "DeleteRow");
                cmd.Parameters.AddWithValue("@FeeTypeId", feeTypeId);
                cmd.Parameters.AddWithValue("@ClassId", classId);
                // NEW: required by the SP's WHERE clause — previously missing
                cmd.Parameters.AddWithValue("@AcademicSessionId", academicSessionId);
                cmd.Parameters.AddWithValue("@SchoolId", schoolId);

                // Same empty TVPs pattern as GetFeeTypeWizardList — the SP requires
                // them even when this mode doesn't use them (declared READONLY, not optional)
                DataTable dtAmounts = new DataTable();
                dtAmounts.Columns.Add("FeeTypeId", typeof(int));
                dtAmounts.Columns.Add("Amount", typeof(decimal));
                var tvp1 = cmd.Parameters.AddWithValue("@FeeAmounts", dtAmounts);
                tvp1.SqlDbType = SqlDbType.Structured;
                tvp1.TypeName = "dbo.FeeAmountTVP";

                DataTable dtMonths = new DataTable();
                dtMonths.Columns.Add("MonthNo", typeof(int));
                var tvp2 = cmd.Parameters.AddWithValue("@Months", dtMonths);
                tvp2.SqlDbType = SqlDbType.Structured;
                tvp2.TypeName = "dbo.MonthListTVP";

                DataTable dtClasses = new DataTable();
                dtClasses.Columns.Add("ClassId", typeof(int));
                var tvp3 = cmd.Parameters.AddWithValue("@Classes", dtClasses);
                tvp3.SqlDbType = SqlDbType.Structured;
                tvp3.TypeName = "dbo.ClassListTVP";

                cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();

                    if (cmd.Parameters["@Result"].Value != DBNull.Value)
                        int.TryParse(cmd.Parameters["@Result"].Value.ToString(), out result);

                    if (cmd.Parameters["@msgOut"].Value != DBNull.Value)
                        errorMsg = cmd.Parameters["@msgOut"].Value.ToString();
                }
                catch (Exception ex)
                {
                    errorMsg = ex.Message;
                    result = -1;
                }
            }

            return result;
        }

// ===================================================
// Fee Collection listing — real SP-based version
// (Fee_FeesReceiptCrud @Mode='FeesCollectionList')
// ===================================================
public List<FeesCollectionRowVM> GetFeesCollectionList(int sessionId, int? classId, int? sectionId, string searchText, int schoolId = 0, int studentStatus = 1)
{
    var list = new List<FeesCollectionRowVM>();

    using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
    {
        // Direct query — only returns students whose admission is complete
        // (i.e. they have an active record in AdmissionDetails) AND who belong
        // to the active school (school scoped so one school never sees another
        // school's students).
        // studentStatus: 1 = active only (default), 0 = inactive only, -1 = all.
        string sql = @"
            SELECT
                A.StudentID AS StudentId,
                A.AdmissionNumber AS AdmissionNo,
                s.FirstName + ' ' + s.LastName AS StudentName,
                c.ClassName,
                ISNULL(sec.SectionName, c.ClassSectionName) AS SectionName,
                ISNULL(A.IsActive, 0) AS IsActive,
                CASE WHEN ISNULL(A.IsActive, 0) = 0 THEN 'Inactive'
                     WHEN A.Status = 1 THEN 'Active' ELSE 'Inactive' END AS StatusText,
                CASE WHEN ISNULL(A.IsActive, 0) = 0 THEN 'danger'
                     WHEN A.Status = 1 THEN 'success' ELSE 'danger' END AS StatusType
            FROM AdmissionDetails A
            INNER JOIN StudentDetails s ON A.StudentID = s.StudentID
            INNER JOIN [Class] c ON A.Class = c.ClassId
            LEFT JOIN Section sec ON A.Section = sec.SectionId
            WHERE A.Session = @sessionId
              -- Exclude withdrawn/TC records (Status = 3) but keep both
              -- active (IsActive = 1) and deactivated (IsActive = 0) students.
              -- Note: the deactivate toggle sets Status = 0 together with
              -- IsActive = 0, so filtering on Status = 1 here would hide
              -- inactive students from the 'Inactive Students' filter.
              AND A.Status != 3
              -- IMPORTANT: match the Detail/CollectPayment modes of
              -- Fees_Collection_CRUD, which require IsActive = 1. A student
              -- whose admission is not active (IsActive = 0) is only listed
              -- for reference; Collect is disabled for those rows.
              AND (@studentStatus = -1 OR ISNULL(A.IsActive, 0) = @studentStatus)
              AND (@schoolId = 0 OR A.SchoolID = @schoolId)
        ";

        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            cmd.Parameters.AddWithValue("@sessionId", sessionId);
            cmd.Parameters.AddWithValue("@schoolId", schoolId);
            cmd.Parameters.AddWithValue("@studentStatus", studentStatus);

            if (classId.HasValue && classId.Value > 0)
            {
                cmd.CommandText += " AND A.Class = @classId";
                cmd.Parameters.AddWithValue("@classId", classId.Value);
            }
            if (sectionId.HasValue && sectionId.Value > 0)
            {
                cmd.CommandText += " AND (A.Section = @sectionId OR ISNULL(sec.SectionName, ISNULL(c.ClassSectionName, '')) = (SELECT TOP 1 SectionName FROM Section WHERE SectionId = @sectionId))";
                cmd.Parameters.AddWithValue("@sectionId", sectionId.Value);
            }
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                cmd.CommandText += " AND (A.AdmissionNumber LIKE @searchText OR s.FirstName LIKE @searchText OR s.LastName LIKE @searchText)";
                cmd.Parameters.AddWithValue("@searchText", "%" + searchText + "%");
            }

            con.Open();
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    list.Add(new FeesCollectionRowVM
                    {
                        StudentId = dr["StudentId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["StudentId"]),
                        AdmissionNo = dr["AdmissionNo"]?.ToString(),
                        StudentName = dr["StudentName"]?.ToString(),
                        ClassName = dr["ClassName"]?.ToString(),
                        SectionName = dr["SectionName"]?.ToString(),
                        IsActive = dr["IsActive"] != DBNull.Value && Convert.ToBoolean(dr["IsActive"]),
                        StatusText = dr["StatusText"]?.ToString(),
                        StatusType = dr["StatusType"]?.ToString()
                    });
                }
            }
        }
    }

    return list;
}


// ===================================================
// Fees Collection DETAIL — feeds the collectionDetailModal
// (Fees_Collection_CRUD @Mode='Detail')
//
// UPDATED: now also reads ds.Tables[2] (the new fee-type-wise
// breakdown result set added to the SP) and attaches a feeTypes[]
// array to each month object, so the Collect Payment modal and the
// printed receipt can show e.g. "Tuition Fee ₹3,000 + Transport Fee
// ₹2,000" instead of one lump amount. FeeTypeName is resolved via
// FeeHead_Crud_Query("List") — same dictionary-mapping pattern the
// FeeType wizard grid (GetFeeType) already uses, because the raw
// Fees_FeeStructureWizardDetail table has no name column of its own
// and the Mst_FeeType join was returning NULLs.
// ===================================================
public object GetFeesCollectionDetail(int studentId, int academicSessionId)
{
    using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
    using (SqlCommand cmd = new SqlCommand("Fees_Collection_CRUD", con))
    {
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Mode", "Detail");
        cmd.Parameters.AddWithValue("@StudentId", studentId);
        cmd.Parameters.AddWithValue("@AcademicSessionId", academicSessionId);

        // MonthNos TVP not used in Detail mode, but SP requires it (READONLY, not optional)
        DataTable emptyMonths = new DataTable();
        emptyMonths.Columns.Add("MonthId", typeof(int));
        var tvp = cmd.Parameters.AddWithValue("@MonthNos", emptyMonths);
        tvp.SqlDbType = SqlDbType.Structured;
        tvp.TypeName = "dbo.MonthListTVP";

        cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
        cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

        con.Open();
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            DataSet ds = new DataSet();
            da.Fill(ds); // Tables[0]=header, Tables[1]=month rows, Tables[2]=fee-type breakdown (NEW)

            if (ds.Tables.Count < 2 || ds.Tables[0].Rows.Count == 0)
                return null;

            var h = ds.Tables[0].Rows[0];

            // ── Check if student is RTE ──
            bool isRTE = false;
            try
            {
                using (SqlCommand cmdRTE = new SqlCommand("SELECT ISNULL(RTE_Student, 0) FROM StudentDetails WHERE StudentID = @sid", con))
                {
                    cmdRTE.Parameters.AddWithValue("@sid", studentId);
                    var result = cmdRTE.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        isRTE = Convert.ToInt32(result) == 1;
                }
            }
            catch { /* ignore — assume not RTE */ }

            // FeeTypeId -> FeeTypeName lookup (include ALL heads, even deleted, because fee structure may reference old IDs)
            var feeTypeNameMap = new Dictionary<int, string>();
            try
            {
                DataTable dtAllHeads = new DataTable();
                SqlCommand cmdHeads = new SqlCommand("SELECT HeadId, HeadName FROM Tbl_FeeHeadDetails", con);
                new SqlDataAdapter(cmdHeads).Fill(dtAllHeads);
                foreach (DataRow r in dtAllHeads.Rows)
                {
                    int hid = r["HeadId"] == DBNull.Value ? 0 : Convert.ToInt32(r["HeadId"]);
                    feeTypeNameMap[hid] = r["HeadName"]?.ToString() ?? "";
                }
            } catch { }

            // Identify tuition fee type IDs (name contains "tution" or "tuition", case-insensitive)
            var tuitionFeeTypeIds = new HashSet<int>();
            if (isRTE)
            {
                foreach (var kvp in feeTypeNameMap)
                {
                    if (kvp.Value.IndexOf("tuition", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        kvp.Value.IndexOf("tution", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        tuitionFeeTypeIds.Add(kvp.Key);
                    }
                }
            }

            // Group the 3rd result set (fee-type breakdown) by MonthNo
            // If RTE, exclude tuition fee types from the breakdown
            var breakdownByMonth = new Dictionary<int, List<object>>();
            if (ds.Tables.Count > 2)
            {
                foreach (DataRow r in ds.Tables[2].Rows)
                {
                    int monthNo = Convert.ToInt32(r["MonthNo"]);
                    int feeTypeId = Convert.ToInt32(r["FeeTypeId"]);
                    decimal amt = Convert.ToDecimal(r["Amount"]);
                    decimal alreadyPaid = ds.Tables[2].Columns.Contains("PaidAmount") && r["PaidAmount"] != DBNull.Value
                        ? Convert.ToDecimal(r["PaidAmount"]) : 0m;

                    // Skip tuition fees for RTE students
                    if (isRTE && tuitionFeeTypeIds.Contains(feeTypeId))
                        continue;

                    if (!breakdownByMonth.ContainsKey(monthNo))
                        breakdownByMonth[monthNo] = new List<object>();

                    breakdownByMonth[monthNo].Add(new
                    {
                        feeTypeId = feeTypeId,
                        feeTypeName = feeTypeNameMap.TryGetValue(feeTypeId, out var n) ? n : ("Fee Type " + feeTypeId),
                        amount = amt,
                        paidAmount = alreadyPaid,
                        balance = Math.Max(0, amt - alreadyPaid)
                    });
                }
            }

            // ── Inject Transport fees for students with transport ──
            decimal transportFee = 0;
            int transportFeeTypeId = 0;
            try
            {
                using (SqlCommand cmdTr = new SqlCommand(
                    "SELECT ISNULL(a.TransportFees, 0), ISNULL(a.TransportRouteId, 0) FROM AdmissionDetails a WHERE a.StudentID = @sid AND a.Session = @sess", con))
                {
                    cmdTr.Parameters.AddWithValue("@sid", studentId);
                    cmdTr.Parameters.AddWithValue("@sess", academicSessionId);
                    using (var rdr = cmdTr.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            transportFee = Convert.ToDecimal(rdr[0]);
                        }
                    }
                }
            } catch { }

            // Months where the counter already removed transport because the
            // student did not use it. Transport is left out of that month only.
            var transportExemptMonths = new Dictionary<int, decimal>();
            try
            {
                using (SqlCommand cmdEx = new SqlCommand(
                    "SELECT MonthId, ISNULL(TransportAmount, 0) FROM Fees_TransportExemption WHERE StudentId = @sid AND AcademicSessionId = @sess", con))
                {
                    cmdEx.Parameters.AddWithValue("@sid", studentId);
                    cmdEx.Parameters.AddWithValue("@sess", academicSessionId);
                    using (var rdr = cmdEx.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            transportExemptMonths[Convert.ToInt32(rdr[0])] = Convert.ToDecimal(rdr[1]);
                        }
                    }
                }
            }
            catch { }

            // Find Transport fee type ID from FeeHeadDetails
            if (transportFee > 0)
            {
                foreach (var kvp in feeTypeNameMap)
                {
                    if (kvp.Value.IndexOf("transport", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        transportFeeTypeId = kvp.Key;
                        break;
                    }
                }
                // If no transport fee head exists, add it dynamically
                if (transportFeeTypeId == 0)
                {
                    transportFeeTypeId = -99; // special marker for transport
                    feeTypeNameMap[-99] = "Transport";
                }

                // How much transport has already been collected per month, so a
                // partial transport payment leaves a visible balance.
                var transportPaidByMonth = new Dictionary<int, decimal>();
                try
                {
                    using (SqlCommand cmdTp = new SqlCommand(
                        "SELECT MonthId, SUM(AmountPaid) FROM Fees_StudentMonthlyPayment " +
                        "WHERE StudentId = @sid AND AcademicSessionId = @sess AND FeeTypeId = @ftid AND IsCancelled = 0 " +
                        "GROUP BY MonthId", con))
                    {
                        cmdTp.Parameters.AddWithValue("@sid", studentId);
                        cmdTp.Parameters.AddWithValue("@sess", academicSessionId);
                        cmdTp.Parameters.AddWithValue("@ftid", transportFeeTypeId);
                        using (var rdr = cmdTp.ExecuteReader())
                        {
                            while (rdr.Read())
                                transportPaidByMonth[Convert.ToInt32(rdr[0])] = Convert.ToDecimal(rdr[1]);
                        }
                    }
                }
                catch { }

                // Add transport fee to every month's breakdown, except months
                // where the student did not use transport.
                foreach (DataRow r in ds.Tables[1].Rows)
                {
                    int monthNo = Convert.ToInt32(r["MonthNo"]);
                    if (transportExemptMonths.ContainsKey(monthNo))
                        continue;

                    if (!breakdownByMonth.ContainsKey(monthNo))
                        breakdownByMonth[monthNo] = new List<object>();

                    // Only add if not already present for this month
                    bool hasTransport = false;
                    foreach (var item in breakdownByMonth[monthNo])
                    {
                        if (((dynamic)item).feeTypeId == transportFeeTypeId)
                        {
                            hasTransport = true;
                            break;
                        }
                    }
                    if (!hasTransport)
                    {
                        decimal trPaid = transportPaidByMonth.TryGetValue(monthNo, out var tp) ? tp : 0m;
                        breakdownByMonth[monthNo].Add(new
                        {
                            feeTypeId = transportFeeTypeId,
                            feeTypeName = "Transport",
                            amount = transportFee,
                            paidAmount = trPaid,
                            balance = Math.Max(0, transportFee - trPaid)
                        });
                    }
                }
            }

            decimal totalDue = 0, totalPaid = 0;
            var months = new List<object>();

            foreach (DataRow r in ds.Tables[1].Rows)
            {
                int monthNo = Convert.ToInt32(r["MonthNo"]);
                decimal paid = Convert.ToDecimal(r["Paid"]);

                // For RTE students, recalculate totalFees by summing only non-tuition fee types
                decimal totalFees;
                if (isRTE && breakdownByMonth.ContainsKey(monthNo))
                {
                    totalFees = breakdownByMonth[monthNo].Sum(ft => (decimal)((dynamic)ft).amount);
                    // Also subtract any tuition portion that was already paid (count tuition-paid as paid)
                    // The paid amount from SP includes tuition; we keep paid as-is since it reflects actual payments
                }
                else if (isRTE && !breakdownByMonth.ContainsKey(monthNo))
                {
                    totalFees = 0; // all fees were tuition, none left
                }
                else
                {
                    totalFees = Convert.ToDecimal(r["TotalFees"]);
                    // Transport is per-student (AdmissionDetails.TransportFees) and is NOT part
                    // of the fee-structure wizard, so add it to the month total so the due
                    // amount shown matches what gets charged at collection time. Months
                    // marked "not using transport" keep no transport in the total.
                    if (transportFee > 0 && !transportExemptMonths.ContainsKey(monthNo))
                        totalFees += transportFee;
                }

                decimal due = totalFees - paid;
                if (due < 0) due = 0;
                totalDue += totalFees;
                totalPaid += paid;

                months.Add(new
                {
                    monthNo = monthNo,
                    monthName = r["MonthName"].ToString(),
                    totalFees = totalFees,
                    paid = paid,
                    totalDue = due,
                    status = r["Status"].ToString(),
                    isCurrentMonth = Convert.ToInt32(r["IsCurrentMonth"]) == 1,
                    isOverduePending = Convert.ToInt32(r["IsCurrentMonth"]) == 0 && r["Status"].ToString() != "Paid" && r["Status"].ToString() != "NA",
                    transportExempt = transportExemptMonths.ContainsKey(monthNo),
                    feeTypes = breakdownByMonth.TryGetValue(monthNo, out var ft) ? ft : new List<object>()
                });
            }

            return new
            {
                sessionLabel = h["SessionName"]?.ToString(),
                studentName = h["StudentName"]?.ToString(),
                admissionNo = h["AdmissionNo"]?.ToString(),
                className = h["ClassName"]?.ToString(),
                sectionName = h["SectionName"]?.ToString(),
                isRTE = isRTE,
                rteMessage = isRTE ? "RTE Student — Tuition fees exempted" : "",
                totalAnnualDue = totalDue,
                totalPaid = totalPaid,
                totalBalance = totalDue - totalPaid,
                months = months
            };
        }
    }
}

// ===================================================
// Collect Payment for selected months
// (Fees_Collection_CRUD @Mode='CollectPayment')
// ===================================================
public bool CollectFeesCollectionPayment(int studentId, int academicSessionId, List<int> monthNos,
    string paymentMethod, string remarks, string transactionId, string userId,
    List<int> skipTransportMonths, out string message,
    string allocationsJson = null, decimal discountAmount = 0,
    string discountAuthorizedBy = null, string discountAuthorizedById = null,
    string discountMonthsLabel = null)
{
    using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
    using (SqlCommand cmd = new SqlCommand("Fees_Collection_CRUD", con))
    {
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Mode", "CollectPayment");
        cmd.Parameters.AddWithValue("@StudentId", studentId);
        cmd.Parameters.AddWithValue("@AcademicSessionId", academicSessionId);
        cmd.Parameters.AddWithValue("@PaymentMethod", (object)paymentMethod ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Remarks", (object)remarks ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@TransactionId", (object)transactionId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@UserId", (object)userId ?? DBNull.Value);

        cmd.Parameters.AddWithValue("@Allocations", string.IsNullOrWhiteSpace(allocationsJson) ? (object)DBNull.Value : allocationsJson);
        cmd.Parameters.AddWithValue("@DiscountAmount", discountAmount);
        cmd.Parameters.AddWithValue("@DiscountAuthorizedBy", string.IsNullOrWhiteSpace(discountAuthorizedBy) ? (object)DBNull.Value : discountAuthorizedBy);
        cmd.Parameters.AddWithValue("@DiscountAuthorizedById", string.IsNullOrWhiteSpace(discountAuthorizedById) ? (object)DBNull.Value : discountAuthorizedById);
        cmd.Parameters.AddWithValue("@DiscountMonthsLabel", string.IsNullOrWhiteSpace(discountMonthsLabel) ? (object)DBNull.Value : discountMonthsLabel);

        DataTable dtMonths = new DataTable();
        dtMonths.Columns.Add("MonthId", typeof(int));
        foreach (var m in monthNos) dtMonths.Rows.Add(m);
        var tvp = cmd.Parameters.AddWithValue("@MonthNos", dtMonths);
        tvp.SqlDbType = SqlDbType.Structured;
        tvp.TypeName = "dbo.MonthListTVP";

        cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
        cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

        con.Open();
        cmd.ExecuteNonQuery();

        int result = 0;
        if (cmd.Parameters["@Result"].Value != DBNull.Value)
            int.TryParse(cmd.Parameters["@Result"].Value.ToString(), out result);

        message = cmd.Parameters["@msgOut"].Value?.ToString();

        // Transport fees are NOT part of the fee-structure wizard, so the SP above
        // only inserts wizard fee-type rows. If this student has transport, also
        // record one transport payment row per collected month so transport shows
        // in the Fees Report, Monthly Collection graph and Dues Fees.
        if (result > 0)
        {
            // Months where the student did not use transport: remember the
            // exemption (so the due no longer includes transport) and do NOT add
            // a transport payment row for them. Next month is charged normally.
            SaveTransportExemptions(con, studentId, academicSessionId, skipTransportMonths, userId);

            // When the counter sends head-wise amounts, transport is one of those
            // heads (it carries its own partial amount), so the legacy "insert full
            // transport" step must not run on top of it.
            if (string.IsNullOrWhiteSpace(allocationsJson))
                InsertTransportPaymentRows(con, studentId, academicSessionId, monthNos, paymentMethod, remarks, transactionId, userId, skipTransportMonths);
        }

        return result > 0;
    }
}

// ===================================================
// Records transport fee payments for a student.
// Transport is per-student (AdmissionDetails.TransportFees), NOT part of the
// fee-structure wizard, so the CollectPayment SP can't save it. This inserts
// one Fees_StudentMonthlyPayment row per collected month using the Transport
// fee head, skipping months that already have a transport payment.
// ===================================================
private void InsertTransportPaymentRows(SqlConnection con, int studentId, int academicSessionId,
    List<int> monthNos, string paymentMethod, string remarks, string transactionId, string userId,
    List<int> skipTransportMonths = null)
{
    try
    {
        // 1. Student's transport fee + class for this session
        decimal transportFee = 0;
        int classId = 0;
        using (SqlCommand cmd = new SqlCommand(
            "SELECT ISNULL(ad.Class, 0), ISNULL(ad.TransportFees, 0) FROM AdmissionDetails ad WHERE ad.StudentID = @sid AND ad.Session = @sess", con))
        {
            cmd.Parameters.AddWithValue("@sid", studentId);
            cmd.Parameters.AddWithValue("@sess", academicSessionId);
            using (var rdr = cmd.ExecuteReader())
            {
                if (rdr.Read())
                {
                    classId = Convert.ToInt32(rdr[0]);
                    transportFee = Convert.ToDecimal(rdr[1]);
                }
            }
        }
        if (transportFee <= 0) return;

        // 2. Transport fee head id (name contains 'transport', active only)
        int transportFeeTypeId = 0;
        using (SqlCommand cmd = new SqlCommand(
            "SELECT TOP 1 HeadId FROM Tbl_FeeHeadDetails WHERE LTRIM(RTRIM(HeadName)) LIKE '%transport%' AND IsDeleted = 0 ORDER BY HeadId", con))
        {
            object v = cmd.ExecuteScalar();
            if (v != null && v != DBNull.Value)
                transportFeeTypeId = Convert.ToInt32(v);
        }
        if (transportFeeTypeId == 0) return;

        // 3. Insert one transport payment row per collected month (skip if already
        //    paid, or if the counter marked transport as not used this month).
        foreach (int monthNo in monthNos)
        {
            if (skipTransportMonths != null && skipTransportMonths.Contains(monthNo))
                continue;

            using (SqlCommand cmd = new SqlCommand(@"
                INSERT INTO Fees_StudentMonthlyPayment
                    (StudentId, AcademicSessionId, ClassId, FeeTypeId, MonthId, AmountPaid, PaymentMethod, Remarks, TransactionId, EnteredBy, PaymentDate)
                SELECT @sid, @sess, @class, @ftid, @month, @amt, @method, @remarks, @tranx, @user, GETDATE()
                WHERE NOT EXISTS (
                    SELECT 1 FROM Fees_StudentMonthlyPayment ex
                    WHERE ex.StudentId = @sid AND ex.AcademicSessionId = @sess
                      AND ex.MonthId = @month AND ex.FeeTypeId = @ftid AND ex.IsCancelled = 0
                )", con))
            {
                cmd.Parameters.AddWithValue("@sid", studentId);
                cmd.Parameters.AddWithValue("@sess", academicSessionId);
                cmd.Parameters.AddWithValue("@class", classId);
                cmd.Parameters.AddWithValue("@ftid", transportFeeTypeId);
                cmd.Parameters.AddWithValue("@month", monthNo);
                cmd.Parameters.AddWithValue("@amt", transportFee);
                cmd.Parameters.AddWithValue("@method", (object)paymentMethod ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@remarks", (object)remarks ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@tranx", (object)transactionId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@user", (object)userId ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }
    }
    catch
    {
        // Never fail the whole payment because of a transport insert issue.
    }
}

// ===================================================
// Records that a student with transport did not use it in specific months.
// Once recorded, GetFeesCollectionDetail leaves transport out of that month's
// total and due, while every other month keeps charging transport as usual.
// ===================================================
private void SaveTransportExemptions(SqlConnection con, int studentId, int academicSessionId,
    List<int> skipTransportMonths, string userId)
{
    if (skipTransportMonths == null || skipTransportMonths.Count == 0) return;

    try
    {
        // Current transport fee of the student (stored with the exemption so a
        // later fee change cannot retroactively alter an old month).
        decimal transportFee = 0;
        using (SqlCommand cmd = new SqlCommand(
            "SELECT ISNULL(TransportFees, 0) FROM AdmissionDetails WHERE StudentID = @sid AND Session = @sess", con))
        {
            cmd.Parameters.AddWithValue("@sid", studentId);
            cmd.Parameters.AddWithValue("@sess", academicSessionId);
            var value = cmd.ExecuteScalar();
            if (value != null && value != DBNull.Value)
                transportFee = Convert.ToDecimal(value);
        }

        foreach (int monthNo in skipTransportMonths.Distinct())
        {
            using (SqlCommand cmd = new SqlCommand(@"
                IF NOT EXISTS (
                    SELECT 1 FROM Fees_TransportExemption
                    WHERE StudentId = @sid AND AcademicSessionId = @sess AND MonthId = @month
                )
                BEGIN
                    INSERT INTO Fees_TransportExemption
                        (StudentId, AcademicSessionId, MonthId, TransportAmount, Reason, ExemptedBy, ExemptedOn)
                    VALUES (@sid, @sess, @month, @amount, @reason, @user, GETDATE());
                END", con))
            {
                cmd.Parameters.AddWithValue("@sid", studentId);
                cmd.Parameters.AddWithValue("@sess", academicSessionId);
                cmd.Parameters.AddWithValue("@month", monthNo);
                cmd.Parameters.AddWithValue("@amount", transportFee);
                cmd.Parameters.AddWithValue("@reason", "Student did not use transport this month");
                cmd.Parameters.AddWithValue("@user", (object)userId ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }
    }
    catch
    {
        // Never fail the payment if the exemption could not be stored.
    }
}

// ===================================================
// Payment History — feeds paymentHistoryModal
// (Fees_Collection_CRUD @Mode='PaymentHistory')
// ===================================================
public List<object> GetFeesCollectionPaymentHistory(int studentId, int academicSessionId)
{
    var list = new List<object>();

    using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
    using (SqlCommand cmd = new SqlCommand("Fees_Collection_CRUD", con))
    {
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Mode", "PaymentHistory");
        cmd.Parameters.AddWithValue("@StudentId", studentId);
        cmd.Parameters.AddWithValue("@AcademicSessionId", academicSessionId);

        DataTable emptyMonths = new DataTable();
        emptyMonths.Columns.Add("MonthId", typeof(int));
        var tvp = cmd.Parameters.AddWithValue("@MonthNos", emptyMonths);
        tvp.SqlDbType = SqlDbType.Structured;
        tvp.TypeName = "dbo.MonthListTVP";

        cmd.Parameters.Add("@msgOut", SqlDbType.VarChar, 250).Direction = ParameterDirection.Output;
        cmd.Parameters.Add("@Result", SqlDbType.Int).Direction = ParameterDirection.Output;

        con.Open();
        using (SqlDataReader dr = cmd.ExecuteReader())
        {
            while (dr.Read())
            {
                list.Add(new
                {
                    monthName = dr["MonthName"].ToString(),
                    amount = Convert.ToDecimal(dr["Amount"]),
                    paymentMethod = dr["PaymentMethod"]?.ToString(),
                    paymentDate = dr["PaymentDate"].ToString(),
                    transactionId = dr["TransactionId"]?.ToString(),
                    remarks = dr["Remarks"]?.ToString()
                });
            }
        }
    }

    return list;
}

// ===================================================
// DUES FEES LIST — returns all admitted students who have
// unpaid/partially-paid months for the given session.
// Class/section filter optional.
// Each student includes month-wise dues breakdown with
// fee-type details.
// Sequential logic: if month N is unpaid, months > N show
// as locked/not-yet-due.
// ===================================================
public object GetDuesFeesList(int sessionId, int? classId, int? sectionId, int schoolId = 0, int studentStatus = 1)
{
    var studentsWithDues = new List<object>();

    using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
    {
        con.Open();

        // 1. Get all admitted students for this session (school scoped).
        // studentStatus: 1 = active only (default), 0 = inactive only, -1 = all.
        string sqlStudents = @"
            SELECT
                A.StudentID AS StudentId,
                A.AdmissionNumber AS AdmissionNo,
                s.FirstName + ' ' + ISNULL(s.LastName, '') AS StudentName,
                A.Class,
                c.ClassName,
                ISNULL(sec.SectionName, c.ClassSectionName) AS SectionName,
                ISNULL(A.IsActive, 0) AS IsActive,
                s.RTE_Student
            FROM AdmissionDetails A
            INNER JOIN StudentDetails s ON A.StudentID = s.StudentID
            INNER JOIN [Class] c ON A.Class = c.ClassId
            LEFT JOIN Section sec ON A.Section = sec.SectionId
            WHERE A.Session = @sessionId AND A.Status = 1
              AND (@studentStatus = -1 OR ISNULL(A.IsActive, 0) = @studentStatus)
              AND (@schoolId = 0 OR A.SchoolID = @schoolId)
        ";

        if (classId.HasValue && classId.Value > 0)
        {
            sqlStudents += " AND A.Class = @classId";
        }
        if (sectionId.HasValue && sectionId.Value > 0)
        {
            sqlStudents += " AND (A.Section = @sectionId OR ISNULL(sec.SectionName, ISNULL(c.ClassSectionName, '')) = (SELECT TOP 1 SectionName FROM Section WHERE SectionId = @sectionId))";
        }

        DataTable dtStudents = new DataTable();
        using (SqlCommand cmd = new SqlCommand(sqlStudents, con))
        {
            cmd.Parameters.AddWithValue("@sessionId", sessionId);
            cmd.Parameters.AddWithValue("@schoolId", schoolId);
            cmd.Parameters.AddWithValue("@studentStatus", studentStatus);
            if (classId.HasValue && classId.Value > 0) cmd.Parameters.AddWithValue("@classId", classId.Value);
            if (sectionId.HasValue && sectionId.Value > 0) cmd.Parameters.AddWithValue("@sectionId", sectionId.Value);
            using (SqlDataAdapter da = new SqlDataAdapter(cmd)) { da.Fill(dtStudents); }
        }

        if (dtStudents.Rows.Count == 0)
            return new { students = new List<object>(), totalDues = 0, totalStudents = 0 };

        // 2. Get fee structure for the session (all classes, this school's rows only)
        string sqlFeeStruct = @"
            SELECT d.ClassId, d.FeeTypeId, d.MonthId, d.Amount
            FROM Fees_FeeStructureWizardDetail d
            WHERE d.IsDeleted = 0 AND d.IsActive = 1
              AND d.AcademicSessionId = @sessionId
              AND d.SchoolId = @schoolId
        ";
        DataTable dtFeeStruct = new DataTable();
        using (SqlCommand cmd = new SqlCommand(sqlFeeStruct, con))
        {
            cmd.Parameters.AddWithValue("@sessionId", sessionId);
            cmd.Parameters.AddWithValue("@schoolId", schoolId);
            using (SqlDataAdapter da = new SqlDataAdapter(cmd)) { da.Fill(dtFeeStruct); }
        }

        // 3. Get all payments for the session
        string sqlPayments = @"
            SELECT p.StudentId, p.FeeTypeId, p.MonthId, SUM(p.AmountPaid) AS TotalPaid
            FROM Fees_StudentMonthlyPayment p
            WHERE p.AcademicSessionId = @sessionId AND ISNULL(p.IsCancelled, 0) = 0
            GROUP BY p.StudentId, p.FeeTypeId, p.MonthId
        ";
        DataTable dtPayments = new DataTable();
        using (SqlCommand cmd = new SqlCommand(sqlPayments, con))
        {
            cmd.Parameters.AddWithValue("@sessionId", sessionId);
            using (SqlDataAdapter da = new SqlDataAdapter(cmd)) { da.Fill(dtPayments); }
        }

        // 4. FeeType name lookup (include ALL heads, even deleted, because fee structure may reference old IDs)
        DataTable dtHeads2 = new DataTable();
        try
        {
            SqlCommand cmdHeads2 = new SqlCommand("SELECT HeadId, HeadName FROM Tbl_FeeHeadDetails", con);
            new SqlDataAdapter(cmdHeads2).Fill(dtHeads2);
        } catch { }
        var feeTypeNameMap = new Dictionary<int, string>();
        if (dtHeads2 != null)
        {
            foreach (DataRow r in dtHeads2.Rows)
            {
                int hid = r["HeadId"] == DBNull.Value ? 0 : Convert.ToInt32(r["HeadId"]);
                feeTypeNameMap[hid] = r["HeadName"]?.ToString() ?? "";
            }
        }

        // 5. For each student, compute month-wise dues
        foreach (DataRow st in dtStudents.Rows)
        {
            int studentId = Convert.ToInt32(st["StudentId"]);
            int classIdVal = Convert.ToInt32(st["Class"]);
            bool isRTE = st["RTE_Student"] != DBNull.Value && Convert.ToBoolean(st["RTE_Student"]);

            // Identify tuition fee type IDs (for RTE exemption)
            var tuitionFeeTypeIds = new HashSet<int>();
            if (isRTE)
            {
                foreach (var kvp in feeTypeNameMap)
                {
                    if (kvp.Value.IndexOf("tuition", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        kvp.Value.IndexOf("tution", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        tuitionFeeTypeIds.Add(kvp.Key);
                    }
                }
            }

            // Fee structure for this class: MonthId -> [(FeeTypeId, Amount)]
            var feeStructByMonth = new Dictionary<int, List<Tuple<int, decimal>>>();
            foreach (DataRow fs in dtFeeStruct.Rows)
            {
                int fsClass = Convert.ToInt32(fs["ClassId"]);
                if (fsClass != classIdVal) continue;

                int monthId = Convert.ToInt32(fs["MonthId"]);
                int feeTypeId = Convert.ToInt32(fs["FeeTypeId"]);
                decimal amount = Convert.ToDecimal(fs["Amount"]);

                // RTE: skip tuition fees
                if (isRTE && tuitionFeeTypeIds.Contains(feeTypeId)) continue;

                if (!feeStructByMonth.ContainsKey(monthId))
                    feeStructByMonth[monthId] = new List<Tuple<int, decimal>>();

                // De-duplicate same FeeTypeId within a month (sum them)
                var existing = feeStructByMonth[monthId].FirstOrDefault(x => x.Item1 == feeTypeId);
                if (existing != null)
                {
                    feeStructByMonth[monthId].Remove(existing);
                    feeStructByMonth[monthId].Add(Tuple.Create(feeTypeId, existing.Item2 + amount));
                }
                else
                {
                    feeStructByMonth[monthId].Add(Tuple.Create(feeTypeId, amount));
                }
            }

            // ── Inject Transport fees for students with transport ──
            decimal transportFee = 0;
            try
            {
                using (SqlCommand cmdTr = new SqlCommand(
                    "SELECT ISNULL(TransportFees, 0) FROM AdmissionDetails WHERE StudentID = @sid AND Session = @sess", con))
                {
                    cmdTr.Parameters.AddWithValue("@sid", studentId);
                    cmdTr.Parameters.AddWithValue("@sess", sessionId);
                    var trResult = cmdTr.ExecuteScalar();
                    if (trResult != null && trResult != DBNull.Value)
                        transportFee = Convert.ToDecimal(trResult);
                }
            } catch { }

            if (transportFee > 0)
            {
                int transportFeeTypeId = 0;
                foreach (var kvp in feeTypeNameMap)
                {
                    if (kvp.Value.IndexOf("transport", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        transportFeeTypeId = kvp.Key;
                        break;
                    }
                }
                if (transportFeeTypeId == 0)
                {
                    transportFeeTypeId = -99;
                    feeTypeNameMap[-99] = "Transport";
                }
                // Add transport to all months
                for (int m = 1; m <= 12; m++)
                {
                    if (!feeStructByMonth.ContainsKey(m))
                        feeStructByMonth[m] = new List<Tuple<int, decimal>>();
                    bool hasTransport = feeStructByMonth[m].Any(x => x.Item1 == transportFeeTypeId);
                    if (!hasTransport)
                        feeStructByMonth[m].Add(Tuple.Create(transportFeeTypeId, transportFee));
                }
            }

            // Payments for this student: (MonthId, FeeTypeId) -> paid amount
            var studentPayments = new Dictionary<string, decimal>();
            foreach (DataRow p in dtPayments.Rows)
            {
                if (Convert.ToInt32(p["StudentId"]) != studentId) continue;
                int pMonth = Convert.ToInt32(p["MonthId"]);
                int pFeeType = Convert.ToInt32(p["FeeTypeId"]);
                decimal pPaid = Convert.ToDecimal(p["TotalPaid"]);
                string key = pMonth + "_" + pFeeType;
                if (studentPayments.ContainsKey(key))
                    studentPayments[key] += pPaid;
                else
                    studentPayments[key] = pPaid;
            }

            // Compute dues per month (months 1-12 = Apr-Mar)
            var monthDues = new List<object>();
            decimal totalStudentDue = 0;
            bool allPriorPaid = true; // sequential: track if all prior months are fully paid

            // Only show months from April (1) to current academic month
            // April=1, May=2, ..., Mar=12. Current month calc:
            int nowMonth = DateTime.Now.Month; // 1-12 calendar
            int currentMonthId;
            if (nowMonth >= 4) currentMonthId = nowMonth - 3; // Apr(4)->1, Aug(8)->5, Dec(12)->9
            else currentMonthId = nowMonth + 9;              // Jan(1)->10, Feb(2)->11, Mar(3)->12

            for (int m = 1; m <= currentMonthId; m++)
            {
                if (!feeStructByMonth.ContainsKey(m)) continue; // no fee structure for this month

                decimal monthTotal = 0;
                decimal monthPaid = 0;
                var feeBreakdown = new List<object>();

                foreach (var ft in feeStructByMonth[m])
                {
                    int feeTypeId = ft.Item1;
                    decimal feeAmount = ft.Item2;
                    string key = m + "_" + feeTypeId;
                    decimal paid = studentPayments.ContainsKey(key) ? studentPayments[key] : 0;

                    monthTotal += feeAmount;
                    monthPaid += paid;

                    feeBreakdown.Add(new
                    {
                        feeTypeId = feeTypeId,
                        feeTypeName = feeTypeNameMap.TryGetValue(feeTypeId, out var n) ? n : ("Fee " + feeTypeId),
                        amount = feeAmount,
                        paid = paid,
                        balance = Math.Max(0, feeAmount - paid)
                    });
                }

                decimal monthBalance = Math.Max(0, monthTotal - monthPaid);
                string monthStatus = monthBalance <= 0 ? "Paid" : (monthPaid > 0 ? "Partial" : "Unpaid");

                // Sequential logic: if all prior months are paid, this month is payable
                // If any prior month is still unpaid, this month is locked
                bool isPayable = allPriorPaid && monthBalance > 0;
                bool isLocked = !allPriorPaid && monthBalance > 0;

                if (monthBalance > 0) totalStudentDue += monthBalance;

                // Update sequential tracking
                if (monthBalance > 0) allPriorPaid = false;

                // Only include months that still have dues (skip fully paid months)
                if (monthBalance > 0)
                {
                    monthDues.Add(new
                    {
                        monthNo = m,
                        monthName = MonthNoToName(m),
                        totalFees = monthTotal,
                        paid = monthPaid,
                        balance = monthBalance,
                        status = monthStatus,
                        isPayable = isPayable,
                        isLocked = isLocked,
                        feeTypes = feeBreakdown
                    });
                }
            }

            // Only include students who actually have dues
            if (totalStudentDue <= 0) continue;

            studentsWithDues.Add(new
            {
                studentId = studentId,
                admissionNo = st["AdmissionNo"]?.ToString(),
                studentName = st["StudentName"]?.ToString(),
                className = st["ClassName"]?.ToString(),
                sectionName = st["SectionName"]?.ToString(),
                isRTE = isRTE,
                isActive = st["IsActive"] != DBNull.Value && Convert.ToBoolean(st["IsActive"]),
                totalDue = totalStudentDue,
                months = monthDues
            });
        }

        decimal grandTotal = studentsWithDues.Sum(s => (decimal)((dynamic)s).totalDue);

        return new
        {
            students = studentsWithDues,
            totalDues = grandTotal,
            totalStudents = studentsWithDues.Count,
            totalClasses = dtStudents.AsEnumerable()
                .Select(r => Convert.ToInt32(r["Class"]))
                .Distinct().Count()
        };
    }
}

private static string MonthNoToName(int monthNo)
{
    string[] names = { "", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec", "Jan", "Feb", "Mar" };
    return monthNo >= 1 && monthNo <= 12 ? names[monthNo] : "M" + monthNo;
}

// ===================================================
// Fees Report — real data from DB.
// Filters: session, class, section, feeType, status,
//          period (today/monthly/quarterly/halfyearly/yearly/custom)
// Returns per-student rows with Total/Paid/Balance/Status
// ===================================================
public object GetFeesReportData(int sessionId, int? classId, int? sectionId,
    string feeType, string status, string period,
    string quarter, string halfYear, int? month,
    string startDate, string endDate, string studentSearch, string reportType,
    int schoolId = 0, int studentStatus = 1)
{
    var reportRows = new List<object>();

    using (SqlConnection con = new SqlConnection(GetConnection().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value))
    {
        con.Open();

        // ── Status = "Paid" → collected-amount rows (actual collections in the period, no balances) ──
        if (!string.IsNullOrEmpty(status) && status.Equals("Paid", StringComparison.OrdinalIgnoreCase))
        {
            var collectedRows = new List<object>();
            double collectedSum = 0;

            // Months to include (school-year ids: Apr=1 … Mar=12)
            var incMonths = new List<int>();
            if (period == "monthly" && month.HasValue) incMonths.Add(month.Value);
            else if (period == "quarterly")
            {
                if (quarter == "Q2") incMonths.AddRange(new[] { 4, 5, 6 });
                else if (quarter == "Q3") incMonths.AddRange(new[] { 7, 8, 9 });
                else if (quarter == "Q4") incMonths.AddRange(new[] { 10, 11, 12 });
                else incMonths.AddRange(new[] { 1, 2, 3 }); // Q1
            }
            else if (period == "halfyearly")
            {
                if (halfYear == "H2") incMonths.AddRange(new[] { 7, 8, 9, 10, 11, 12 });
                else incMonths.AddRange(new[] { 1, 2, 3, 4, 5, 6 }); // H1
            }

            string sqlCol = @"
                SELECT x.StudentId, x.FeeTypeId, x.Collected, fh.HeadName AS FeeTypeName,
                       a.AdmissionNumber,
                       s.FirstName + ' ' + ISNULL(s.LastName, '') AS StudentName,
                       c.ClassName,
                       ISNULL(sec.SectionName, c.ClassSectionName) AS SectionName
                FROM (
                    SELECT p.StudentId, p.FeeTypeId, SUM(p.AmountPaid) AS Collected
                    FROM Fees_StudentMonthlyPayment p
                    WHERE p.AcademicSessionId = @sessionId AND ISNULL(p.IsCancelled, 0) = 0
                ";

            // Date-based filters (actual payment date) for today / custom range
            DateTime? fromDate = null, toDate = null;
            if (period == "today")
            {
                fromDate = DateTime.Today;
                toDate = DateTime.Today.AddDays(1);
            }
            else if (period == "custom" && !string.IsNullOrEmpty(startDate) && !string.IsNullOrEmpty(endDate))
            {
                if (DateTime.TryParseExact(startDate, new[] { "dd/MM/yyyy", "MM/dd/yyyy", "yyyy-MM-dd" }, null, System.Globalization.DateTimeStyles.None, out DateTime sd)
                    && DateTime.TryParseExact(endDate, new[] { "dd/MM/yyyy", "MM/dd/yyyy", "yyyy-MM-dd" }, null, System.Globalization.DateTimeStyles.None, out DateTime ed))
                {
                    fromDate = sd.Date;
                    toDate = ed.Date.AddDays(1);
                }
            }

            if (fromDate.HasValue)
                sqlCol += " AND p.PaymentDate >= @fromDate AND p.PaymentDate < @toDate";
            else if (incMonths.Count > 0)
                sqlCol += " AND p.MonthId IN (" + string.Join(",", incMonths) + ")";

            sqlCol += @"
                    GROUP BY p.StudentId, p.FeeTypeId
                ) x
                INNER JOIN AdmissionDetails a ON a.StudentID = x.StudentId AND a.Session = @sessionId AND a.Status = 1
                INNER JOIN StudentDetails s ON s.StudentID = x.StudentId
                LEFT JOIN [Class] c ON a.Class = c.ClassId
                LEFT JOIN Section sec ON a.Section = sec.SectionId
                LEFT JOIN Tbl_FeeHeadDetails fh ON fh.HeadId = x.FeeTypeId
                WHERE 1 = 1
                    AND (@schoolId = 0 OR a.SchoolID = @schoolId)
                    AND (@studentStatus = -1 OR ISNULL(a.IsActive, 0) = @studentStatus)
            ";

            if (classId.HasValue && classId.Value > 0) sqlCol += " AND a.Class = @classId";
            if (sectionId.HasValue && sectionId.Value > 0)
                sqlCol += " AND (a.Section = @sectionId OR ISNULL(sec.SectionName, ISNULL(c.ClassSectionName, '')) = (SELECT TOP 1 SectionName FROM Section WHERE SectionId = @sectionId))";
            if (!string.IsNullOrWhiteSpace(studentSearch))
                sqlCol += " AND (a.AdmissionNumber LIKE @search OR s.FirstName LIKE @search OR s.LastName LIKE @search)";
            if (!string.IsNullOrEmpty(feeType) && feeType != "-1")
                sqlCol += " AND LOWER(LTRIM(RTRIM(ISNULL(fh.HeadName, '')))) = LOWER(@feeTypeName)";

            sqlCol += " ORDER BY s.FirstName, x.FeeTypeId";

            using (SqlCommand cmd = new SqlCommand(sqlCol, con))
            {
                cmd.Parameters.AddWithValue("@sessionId", sessionId);
                cmd.Parameters.AddWithValue("@schoolId", schoolId);
                cmd.Parameters.AddWithValue("@studentStatus", studentStatus);
                if (fromDate.HasValue)
                {
                    cmd.Parameters.AddWithValue("@fromDate", fromDate.Value);
                    cmd.Parameters.AddWithValue("@toDate", toDate.Value);
                }
                if (classId.HasValue && classId.Value > 0) cmd.Parameters.AddWithValue("@classId", classId.Value);
                if (sectionId.HasValue && sectionId.Value > 0) cmd.Parameters.AddWithValue("@sectionId", sectionId.Value);
                if (!string.IsNullOrWhiteSpace(studentSearch)) cmd.Parameters.AddWithValue("@search", "%" + studentSearch + "%");
                if (!string.IsNullOrEmpty(feeType) && feeType != "-1") cmd.Parameters.AddWithValue("@feeTypeName", feeType);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dtCol = new DataTable();
                    da.Fill(dtCol);

                    foreach (DataRow r in dtCol.Rows)
                    {
                        double amt = r["Collected"] == DBNull.Value ? 0 : Convert.ToDouble(r["Collected"]);
                        collectedSum += amt;
                        collectedRows.Add(new
                        {
                            admissionNo = r["AdmissionNumber"]?.ToString(),
                            studentName = r["StudentName"]?.ToString(),
                            className = r["ClassName"]?.ToString(),
                            sectionName = r["SectionName"]?.ToString(),
                            feeType = string.IsNullOrEmpty(r["FeeTypeName"]?.ToString()) ? ("Fee Type " + r["FeeTypeId"]) : r["FeeTypeName"].ToString(),
                            total = amt,
                            paid = amt,
                            balance = 0,
                            status = "Paid",
                            statusType = "success",
                            discount = 0d,
                            discountAuthorizedBy = (string)null
                        });
                    }
                }
            }

            // ── Discounts granted at the counter, with who authorized them ──
            try
            {
                string sqlDisc = @"
                    SELECT a.AdmissionNumber, s.FirstName + ' ' + ISNULL(s.LastName, '') AS StudentName,
                           c.ClassName, ISNULL(sec.SectionName, '') AS SectionName,
                           ISNULL(d.MonthsLabel, '') AS MonthsLabel,
                           SUM(d.Amount) AS DiscountAmount,
                           MAX(ISNULL(d.AuthorizedByName, '')) AS AuthorizedByName
                    FROM Fees_CollectionDiscount d
                    INNER JOIN AdmissionDetails a ON a.StudentID = d.StudentId AND a.Session = @sessionId AND a.Status = 1
                    INNER JOIN StudentDetails s ON s.StudentID = d.StudentId
                    LEFT JOIN [Class] c ON a.Class = c.ClassId
                    LEFT JOIN Section sec ON a.Section = sec.SectionId
                    WHERE d.AcademicSessionId = @sessionId
                      AND ISNULL(d.IsCancelled, 0) = 0
                      AND (@schoolId = 0 OR a.SchoolID = @schoolId)
                      AND (@studentStatus = -1 OR ISNULL(a.IsActive, 0) = @studentStatus)
                ";
                if (!string.IsNullOrWhiteSpace(studentSearch)) sqlDisc += " AND (s.FirstName LIKE @search OR a.AdmissionNumber LIKE @search) ";
                sqlDisc += @"
                    GROUP BY a.AdmissionNumber, s.FirstName, s.LastName, c.ClassName, sec.SectionName, d.MonthsLabel
                    ORDER BY s.FirstName;";

                using (SqlCommand cmdD = new SqlCommand(sqlDisc, con))
                {
                    cmdD.Parameters.AddWithValue("@sessionId", sessionId);
                    cmdD.Parameters.AddWithValue("@schoolId", schoolId);
                    cmdD.Parameters.AddWithValue("@studentStatus", studentStatus);
                    if (!string.IsNullOrWhiteSpace(studentSearch)) cmdD.Parameters.AddWithValue("@search", "%" + studentSearch + "%");

                    using (SqlDataAdapter daD = new SqlDataAdapter(cmdD))
                    {
                        DataTable dtD = new DataTable();
                        daD.Fill(dtD);
                        foreach (DataRow r in dtD.Rows)
                        {
                            double disc = r["DiscountAmount"] == DBNull.Value ? 0 : Convert.ToDouble(r["DiscountAmount"]);
                            string months = r["MonthsLabel"]?.ToString();
                            collectedRows.Add(new
                            {
                                admissionNo = r["AdmissionNumber"]?.ToString(),
                                studentName = r["StudentName"]?.ToString(),
                                className = r["ClassName"]?.ToString(),
                                sectionName = r["SectionName"]?.ToString(),
                                feeType = "Discount" + (string.IsNullOrWhiteSpace(months) ? "" : " — " + months),
                                total = 0d,
                                paid = 0d,
                                balance = 0d,
                                status = "Discount",
                                statusType = "warning",
                                discount = disc,
                                discountAuthorizedBy = r["AuthorizedByName"]?.ToString()
                            });
                        }
                    }
                }
            }
            catch { /* discounts are optional in the report */ }

            return new
            {
                rows = collectedRows,
                summary = new { total = collectedSum, paid = collectedSum, partial = 0, pending = 0 }
            };
        }

        // 1. Get all admitted students (active/inactive per studentStatus filter)
        string sqlStudents = @"
            SELECT
                A.StudentID AS StudentId,
                A.AdmissionNumber AS AdmissionNo,
                s.FirstName + ' ' + ISNULL(s.LastName, '') AS StudentName,
                A.Class,
                c.ClassName,
                ISNULL(sec.SectionName, c.ClassSectionName) AS SectionName
            FROM AdmissionDetails A
            INNER JOIN StudentDetails s ON A.StudentID = s.StudentID
            INNER JOIN [Class] c ON A.Class = c.ClassId
            LEFT JOIN Section sec ON A.Section = sec.SectionId
            WHERE A.Session = @sessionId AND A.Status = 1
              AND (@studentStatus = -1 OR ISNULL(A.IsActive, 0) = @studentStatus)
              AND (@schoolId = 0 OR A.SchoolID = @schoolId)
        ";

        if (classId.HasValue && classId.Value > 0)
            sqlStudents += " AND A.Class = @classId";
        if (sectionId.HasValue && sectionId.Value > 0)
            sqlStudents += " AND (A.Section = @sectionId OR ISNULL(sec.SectionName, ISNULL(c.ClassSectionName, '')) = (SELECT TOP 1 SectionName FROM Section WHERE SectionId = @sectionId))";
        if (!string.IsNullOrWhiteSpace(studentSearch))
            sqlStudents += " AND (A.AdmissionNumber LIKE @search OR s.FirstName LIKE @search OR s.LastName LIKE @search)";

        DataTable dtStudents = new DataTable();
        using (SqlCommand cmd = new SqlCommand(sqlStudents, con))
        {
            cmd.Parameters.AddWithValue("@sessionId", sessionId);
            cmd.Parameters.AddWithValue("@schoolId", schoolId);
            cmd.Parameters.AddWithValue("@studentStatus", studentStatus);
            if (classId.HasValue && classId.Value > 0) cmd.Parameters.AddWithValue("@classId", classId.Value);
            if (sectionId.HasValue && sectionId.Value > 0) cmd.Parameters.AddWithValue("@sectionId", sectionId.Value);
            if (!string.IsNullOrWhiteSpace(studentSearch)) cmd.Parameters.AddWithValue("@search", "%" + studentSearch + "%");
            using (SqlDataAdapter da = new SqlDataAdapter(cmd)) { da.Fill(dtStudents); }
        }

        if (dtStudents.Rows.Count == 0)
            return new { rows = new List<object>(), summary = new { total = 0, paid = 0, partial = 0, pending = 0 } };

        // 2. Fee structure for session (this school's rows only)
        DataTable dtFeeStruct = new DataTable();
        using (SqlCommand cmd = new SqlCommand(@"
            SELECT d.ClassId, d.FeeTypeId, d.MonthId, d.Amount
            FROM Fees_FeeStructureWizardDetail d
            WHERE d.IsDeleted = 0 AND d.IsActive = 1
              AND d.AcademicSessionId = @sessionId
              AND d.SchoolId = @schoolId
        ", con))
        {
            cmd.Parameters.AddWithValue("@sessionId", sessionId);
            cmd.Parameters.AddWithValue("@schoolId", schoolId);
            using (SqlDataAdapter da = new SqlDataAdapter(cmd)) { da.Fill(dtFeeStruct); }
        }

        // 3. All payments for session
        DataTable dtPayments = new DataTable();
        using (SqlCommand cmd = new SqlCommand(@"
            SELECT p.StudentId, p.FeeTypeId, p.MonthId, SUM(p.AmountPaid) AS TotalPaid
            FROM Fees_StudentMonthlyPayment p
            WHERE p.AcademicSessionId = @sessionId AND ISNULL(p.IsCancelled, 0) = 0
            GROUP BY p.StudentId, p.FeeTypeId, p.MonthId
        ", con))
        {
            cmd.Parameters.AddWithValue("@sessionId", sessionId);
            using (SqlDataAdapter da = new SqlDataAdapter(cmd)) { da.Fill(dtPayments); }
        }

        // 4. FeeType name lookup (include ALL heads, even deleted, because fee structure may reference old IDs)
        DataTable dtHeads3 = new DataTable();
        try
        {
            SqlCommand cmdHeads3 = new SqlCommand("SELECT HeadId, HeadName FROM Tbl_FeeHeadDetails", con);
            new SqlDataAdapter(cmdHeads3).Fill(dtHeads3);
        } catch { }
        var feeTypeNameMap = new Dictionary<int, string>();
        var feeTypeReverseMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        if (dtHeads3 != null)
        {
            foreach (DataRow r in dtHeads3.Rows)
            {
                int hid = r["HeadId"] == DBNull.Value ? 0 : Convert.ToInt32(r["HeadId"]);
                string hname = r["HeadName"]?.ToString() ?? "";
                feeTypeNameMap[hid] = hname;
                if (!string.IsNullOrEmpty(hname))
                    feeTypeReverseMap[hname.ToLower()] = hid;
            }
        }

        // 5. Determine which month IDs to include based on period
        HashSet<int> includedMonths = new HashSet<int>();
        bool filterByMonths = false;
        int nowMonth = DateTime.Now.Month;
        int currentMonthId;
        if (nowMonth >= 4) currentMonthId = nowMonth - 3;
        else currentMonthId = nowMonth + 9;

        if (period == "today")
        {
            filterByMonths = true;
            includedMonths.Add(currentMonthId);
        }
        else if (period == "monthly" && month.HasValue)
        {
            filterByMonths = true;
            includedMonths.Add(month.Value);
        }
        else if (period == "quarterly" && !string.IsNullOrEmpty(quarter))
        {
            filterByMonths = true;
            if (quarter == "Q1") { includedMonths.UnionWith(new[] { 1, 2, 3 }); }
            else if (quarter == "Q2") { includedMonths.UnionWith(new[] { 4, 5, 6 }); }
            else if (quarter == "Q3") { includedMonths.UnionWith(new[] { 7, 8, 9 }); }
            else if (quarter == "Q4") { includedMonths.UnionWith(new[] { 10, 11, 12 }); }
        }
        else if (period == "halfyearly" && !string.IsNullOrEmpty(halfYear))
        {
            filterByMonths = true;
            if (halfYear == "H1") { includedMonths.UnionWith(new[] { 1, 2, 3, 4, 5, 6 }); }
            else { includedMonths.UnionWith(new[] { 7, 8, 9, 10, 11, 12 }); }
        }
        else if (period == "custom" && !string.IsNullOrEmpty(startDate) && !string.IsNullOrEmpty(endDate))
        {
            filterByMonths = true;
            if (DateTime.TryParseExact(startDate, new[] { "dd/MM/yyyy", "MM/dd/yyyy" }, null, System.Globalization.DateTimeStyles.None, out DateTime sd)
                && DateTime.TryParseExact(endDate, new[] { "dd/MM/yyyy", "MM/dd/yyyy" }, null, System.Globalization.DateTimeStyles.None, out DateTime ed))
            {
                // Map calendar month IDs
                for (var d = sd; d <= ed; d = d.AddDays(1))
                {
                    int mid = d.Month >= 4 ? d.Month - 3 : d.Month + 9;
                    includedMonths.Add(mid);
                }
            }
        }
        // 'yearly' = no month filter

        // 6. Determine fee type filter ID
        int? feeTypeFilterId = null;
        if (!string.IsNullOrEmpty(feeType) && feeType != "-1")
        {
            if (feeTypeReverseMap.TryGetValue(feeType.ToLower(), out int ftid))
                feeTypeFilterId = ftid;
        }

        // 7. For each student, compute fees per fee type
        foreach (DataRow st in dtStudents.Rows)
        {
            int studentId = Convert.ToInt32(st["StudentId"]);
            int classIdVal = Convert.ToInt32(st["Class"]);

            // Get fee types assigned to this student's class
            var classFees = dtFeeStruct.AsEnumerable()
                .Where(r => Convert.ToInt32(r["ClassId"]) == classIdVal)
                .GroupBy(r => Convert.ToInt32(r["FeeTypeId"]));

            foreach (var feeGroup in classFees)
            {
                int feeTypeId = feeGroup.Key;
                string feeTypeName = feeTypeNameMap.ContainsKey(feeTypeId) ? feeTypeNameMap[feeTypeId] : "Fee Type " + feeTypeId;

                // Apply fee type filter
                if (feeTypeFilterId.HasValue && feeTypeId != feeTypeFilterId.Value) continue;

                double totalAmount = 0, totalPaid = 0;

                foreach (var feeRow in feeGroup)
                {
                    int mid = Convert.ToInt32(feeRow["MonthId"]);
                    double feeAmount = Convert.ToDouble(feeRow["Amount"]);

                    // Apply period/month filter
                    if (filterByMonths && !includedMonths.Contains(mid)) continue;

                    totalAmount += feeAmount;

                    // Check payments
                    var payments = dtPayments.AsEnumerable().Where(p =>
                        Convert.ToInt32(p["StudentId"]) == studentId &&
                        Convert.ToInt32(p["FeeTypeId"]) == feeTypeId &&
                        Convert.ToInt32(p["MonthId"]) == mid);

                    foreach (var p in payments)
                        totalPaid += Convert.ToDouble(p["TotalPaid"]);
                }

                if (totalAmount <= 0) continue;

                double balance = totalAmount - totalPaid;
                string statusText;
                if (balance <= 0) statusText = "Paid";
                else if (totalPaid > 0) statusText = "Partial";
                else statusText = "Pending";

                // Apply status filter
                if (!string.IsNullOrEmpty(status) && status != "-1" && !statusText.Equals(status, StringComparison.OrdinalIgnoreCase)) continue;                reportRows.Add(new
                {
                    admissionNo = st["AdmissionNo"]?.ToString(),

                    studentName = st["StudentName"]?.ToString(),
                    className = st["ClassName"]?.ToString(),
                    sectionName = st["SectionName"]?.ToString(),
                    feeType = feeTypeName,
                    total = totalAmount,
                    paid = totalPaid,
                    balance = balance,
                    status = statusText,
                    statusType = statusText == "Paid" ? "success" : statusText == "Partial" ? "warning" : "danger"
                });
            }

            // ── Inject Transport fees for students with transport ──
            decimal reportTransportFee = 0;
            try
            {
                using (SqlCommand cmdTr = new SqlCommand(
                    "SELECT ISNULL(TransportFees, 0) FROM AdmissionDetails WHERE StudentID = @sid AND Session = @sess", con))
                {
                    cmdTr.Parameters.AddWithValue("@sid", studentId);
                    cmdTr.Parameters.AddWithValue("@sess", sessionId);
                    var trResult = cmdTr.ExecuteScalar();
                    if (trResult != null && trResult != DBNull.Value)
                        reportTransportFee = Convert.ToDecimal(trResult);
                }
            } catch { }

            if (reportTransportFee > 0)
            {
                int reportTransportFeeTypeId = 0;
                foreach (var kvp in feeTypeNameMap)
                {
                    if (kvp.Value.IndexOf("transport", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        reportTransportFeeTypeId = kvp.Key;
                        break;
                    }
                }
                if (reportTransportFeeTypeId == 0)
                {
                    reportTransportFeeTypeId = -99;
                    feeTypeNameMap[-99] = "Transport";
                }

                // Apply fee type filter
                if (!feeTypeFilterId.HasValue || feeTypeFilterId.Value == reportTransportFeeTypeId)
                {
                    double trTotal = 0, trPaid = 0;
                    // Count all included months
                    foreach (int mid in (filterByMonths ? includedMonths : Enumerable.Range(1, 12)))
                    {
                        trTotal += (double)reportTransportFee;
                        var trPayments = dtPayments.AsEnumerable().Where(p =>
                            Convert.ToInt32(p["StudentId"]) == studentId &&
                            Convert.ToInt32(p["FeeTypeId"]) == reportTransportFeeTypeId &&
                            Convert.ToInt32(p["MonthId"]) == mid);
                        foreach (var p in trPayments)
                            trPaid += Convert.ToDouble(p["TotalPaid"]);
                    }

                    if (trTotal > 0)
                    {
                        double trBalance = trTotal - trPaid;
                        string trStatus;
                        if (trBalance <= 0) trStatus = "Paid";
                        else if (trPaid > 0) trStatus = "Partial";
                        else trStatus = "Pending";

                        if (string.IsNullOrEmpty(status) || status == "-1" || trStatus.Equals(status, StringComparison.OrdinalIgnoreCase))
                        {
                            reportRows.Add(new
                            {
                                admissionNo = st["AdmissionNo"]?.ToString(),
                                studentName = st["StudentName"]?.ToString(),
                                className = st["ClassName"]?.ToString(),
                                sectionName = st["SectionName"]?.ToString(),
                                feeType = "Transport",
                                total = trTotal,
                                paid = trPaid,
                                balance = trBalance,
                                status = trStatus,
                                statusType = trStatus == "Paid" ? "success" : trStatus == "Partial" ? "warning" : "danger"
                            });
                        }
                    }
                }
            }
        }

        // 8. Summary
        double grandTotal = reportRows.Sum(r => (double)r.GetType().GetProperty("total").GetValue(r));
        double grandPaid = reportRows.Sum(r => (double)r.GetType().GetProperty("paid").GetValue(r));
        double grandPartial = reportRows.Where(r => ((string)r.GetType().GetProperty("status").GetValue(r)) == "Partial")
            .Sum(r => (double)r.GetType().GetProperty("balance").GetValue(r));
        double grandPending = reportRows.Where(r => ((string)r.GetType().GetProperty("status").GetValue(r)) == "Pending")
            .Sum(r => (double)r.GetType().GetProperty("balance").GetValue(r));

        return new
        {
            rows = reportRows,
            summary = new { total = grandTotal, paid = grandPaid, partial = grandPartial, pending = grandPending }
        };
    }
}

// ===================================================
// Fees Report — Load Fee Type list from DB
// ===================================================
public object GetFeeTypeListForReport()
{
    // Fee types (heads) are SHARED master data (never session-filtered)
    DataTable dtHeads = FeeHead_Crud_Query("List");
    var list = new List<object>();
    if (dtHeads != null)
    {
        foreach (DataRow r in dtHeads.Rows)
        {
            list.Add(new
            {
                id = r["HeadId"] == DBNull.Value ? 0 : Convert.ToInt32(r["HeadId"]),
                name = r["HeadName"]?.ToString() ?? ""
            });
        }
    }
    return list;
}

    }
}