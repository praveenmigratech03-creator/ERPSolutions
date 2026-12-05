using Microsoft.AspNetCore.Http;
using System.Data.OleDb;
using System.IO;
using System;
using System.Data;

namespace ERPSolutions.Models
{
    public class StudentHelper
    {
        public static DataTable ReadExcelFile(IFormFile uploadFile, out string errorMessage)
        {
            errorMessage = "";
            DataTable dt = new DataTable();

            try
            {
                string fileName = Path.GetFileName(uploadFile.FileName);
                string fileExtension = Path.GetExtension(fileName);
                string fileLocation = Path.Combine(Path.GetTempPath(), fileName);

                using (FileStream fs = System.IO.File.Create(fileLocation))
                {
                    uploadFile.CopyTo(fs);
                    fs.Flush();
                }

                string connectionString = "";

                if (fileExtension == ".xls")
                {
                    connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + fileLocation +
                                       ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1\"";
                }
                else if (fileExtension == ".xlsx")
                {
                    connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fileLocation +
                                       ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=1\"";
                }
                else
                {
                    errorMessage = "Invalid File Format";
                    return null;
                }

                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();

                    DataTable dtExcelSheetName =
                        con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);

                    if (dtExcelSheetName.Rows.Count > 1)
                    {
                        errorMessage = "Multiple sheets not allowed";
                        return null;
                    }

                    string sheetName = dtExcelSheetName.Rows[0]["TABLE_NAME"].ToString();

                    using (OleDbCommand cmd = new OleDbCommand("SELECT * FROM [" + sheetName + "]", con))
                    {
                        using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }

                    con.Close();
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return null;
            }

            return dt;
        }


        public static DataTable ReadExcelFileReplace(IFormFile uploadFile, out string errorMessage)
        {
            errorMessage = "";
            DataTable dt = new DataTable();

            try
            {
                string fileName = Path.GetFileName(uploadFile.FileName);
                string fileExtension = Path.GetExtension(fileName);
                string fileLocation = Path.Combine(Path.GetTempPath(), fileName);

                using (FileStream fs = System.IO.File.Create(fileLocation))
                {
                    uploadFile.CopyTo(fs);
                    fs.Flush();
                }

                string connectionString = "";

                if (fileExtension == ".xls")
                {
                    connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + fileLocation +
                                       ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1\"";
                }
                else if (fileExtension == ".xlsx")
                {
                    connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fileLocation +
                                       ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=1\"";
                }
                else
                {
                    errorMessage = "Invalid File Format";
                    return null;
                }

                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();

                    DataTable dtExcelSheetName = con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);

                    if (dtExcelSheetName.Rows.Count > 1)
                    {
                        errorMessage = "Multiple sheets not allowed";
                        return null;
                    }

                    string sheetName = dtExcelSheetName.Rows[0]["TABLE_NAME"].ToString();

                    using (OleDbCommand cmd = new OleDbCommand("SELECT * FROM [" + sheetName + "]", con))
                    {
                        using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }

                    con.Close();
                }

                // Rename columns: replace spaces with underscores to match SQL type
                foreach (DataColumn col in dt.Columns)
                {
                    col.ColumnName = col.ColumnName.Replace(" ", "_");
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return null;
            }

            return dt;
        }
    }
}
