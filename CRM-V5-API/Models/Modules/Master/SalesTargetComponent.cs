using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using CRM_V5_API.Models.Modules.Setup;
using CRM_V5_API.Models.Security;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Softronic.ERP.DbCommon;
using static CRM_V5_API.Controllers.Security.SecurityController;
using static CRM_V5_API.Models.Modules.Master.DistrictManagement;
using static CRM_V5_API.Models.Modules.Master.TerritoryManagementComponent;
using static CRM_V5_API.Models.Modules.Setup.TeamComponent;

namespace CRM_V5_API.Models.Modules.Master
{
    public class SalesTargetComponent
    {
        string result = "";
        // commentsddgsdgsdsdfsdfsdgsd

        private static bool IsHexadecimal(string input)
        {
            // Define a regular expression pattern for hexadecimal
            string pattern = @"^0x[0-9A-Fa-f]+$";

            // Use Regex.IsMatch to check if the input matches the pattern
            return Regex.IsMatch(input, pattern);
        }

        public static DataTable GetTeams(string companyid, string selectedEmployee, int Type, int LoginEmpID, string LoginUserRole, string ConnectionString)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_PharmaCRM_GetTeams_TargetForm", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add parameters to the command
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@selectedEmployee", selectedEmployee);
                    cmd.Parameters.AddWithValue("@Type", Type);
                    cmd.Parameters.AddWithValue("@LoginEmpID", LoginEmpID);
                    cmd.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);

                    // Use NpgsqlDataAdapter to fill DataSet
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet TeamsDataSet = new DataSet();
                        da.Fill(TeamsDataSet);

                        if (TeamsDataSet.Tables.Count > 0)
                        {
                            return TeamsDataSet.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        // Migrated GetPM function for PostgreSQL
        public static DataTable GetPM(string companyid, int LoginEmpid, string LoginUserid, string LoginUserRole, string ConnectionString)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_PharmaCRM_GetPM", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add parameters to the command
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("@LoginUserid", LoginUserid);
                    cmd.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);

                    // Use NpgsqlDataAdapter to fill DataSet
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet DSGeneral = new DataSet();
                        da.Fill(DSGeneral);

                        if (DSGeneral.Tables.Count > 0)
                        {
                            return DSGeneral.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        // Migrated GetSalesTarget function for PostgreSQL
        public static DataTable GetSalesTarget(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string FiscalYearFromDate, string FiscalYearToDate, string ConnectionString)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_GetSalesTargetData", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add parameters to the command
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@TeamId", teamId);
                    cmd.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("@Approvallevel", Approvallevel);
                    cmd.Parameters.AddWithValue("@UserID", UserID);
                    cmd.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);
                    cmd.Parameters.AddWithValue("@SelectedEmployee", SelectedEmployee);
                    cmd.Parameters.AddWithValue("@FiscalYearFromDate", FiscalYearFromDate);
                    cmd.Parameters.AddWithValue("@FiscalYearToDate", FiscalYearToDate);

                    // Use NpgsqlDataAdapter to fill DataSet
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet GeneralDS = new DataSet();
                        da.Fill(GeneralDS);

                        if (GeneralDS.Tables.Count > 0)
                        {
                            return GeneralDS.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        // Migrated GetSalesTargetSample function for PostgreSQL
        public static DataTable GetSalesTargetSample(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string FiscalYearFromDate, string FiscalYearToDate, string ConnectionString)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand("Sp_GetSalesTargetData_Sample", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add parameters to the command
                    cmd.Parameters.AddWithValue("@companyid", companyid);
                    cmd.Parameters.AddWithValue("@TeamId", teamId);
                    cmd.Parameters.AddWithValue("@LoginEmpid", LoginEmpid);
                    cmd.Parameters.AddWithValue("@Approvallevel", Approvallevel);
                    cmd.Parameters.AddWithValue("@UserID", UserID);
                    cmd.Parameters.AddWithValue("@LoginUserRole", LoginUserRole);
                    cmd.Parameters.AddWithValue("@SelectedEmployee", SelectedEmployee);
                    cmd.Parameters.AddWithValue("@FiscalYearFromDate", FiscalYearFromDate);
                    cmd.Parameters.AddWithValue("@FiscalYearToDate", FiscalYearToDate);

                    // Use NpgsqlDataAdapter to fill DataSet
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet GeneralDS = new DataSet();
                        da.Fill(GeneralDS);

                        if (GeneralDS.Tables.Count > 0)
                        {
                            return GeneralDS.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        // Migrated GetCustomerSalesYtd function for PostgreSQL
        public static DataTable GetCustomerSalesYtd(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string FiscalYearFromDate, string FiscalYearToDate, string ConnectionString)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand("SS_sp_CustomerSales_YTD_Excel", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add parameters to the command
                    cmd.Parameters.AddWithValue("@CompCode", companyid);
                    cmd.Parameters.AddWithValue("@FromYear", 2023);
                    cmd.Parameters.AddWithValue("@FromMonth", 7);
                    cmd.Parameters.AddWithValue("@ToYear", 2024);
                    cmd.Parameters.AddWithValue("@ToMonth", 7);
                    cmd.Parameters.AddWithValue("@DistributorType", "-1");
                    cmd.Parameters.AddWithValue("@DistributorId", "-1");
                    cmd.Parameters.AddWithValue("@CustomerId", "-1");
                    cmd.Parameters.AddWithValue("@BrickId", "-1");
                    cmd.Parameters.AddWithValue("@TeamId", teamId);
                    cmd.Parameters.AddWithValue("@ProductId", "-1");

                    // Use NpgsqlDataAdapter to fill DataSet
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet GeneralDS = new DataSet();
                        da.Fill(GeneralDS);

                        if (GeneralDS.Tables.Count > 0)
                        {
                            return GeneralDS.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }


        public class ExcelReportServicesForST
        {
            public static byte[] GenerateExcelReports(DataTable incentiveProcessDataTableGrpupByTeam)
            {
                string query = string.Empty;

                System.Data.DataTable tableGrpupByTeam = incentiveProcessDataTableGrpupByTeam;


                DataTable Groups = new DataTable();
                int StartRow = 1;
                int EndRowTeam = tableGrpupByTeam.Rows.Count;

                int StartColumn = 1;
                int startRew = 0;
                int EndColumnTeam = tableGrpupByTeam.Columns.Count;


                int currentRow = 0;
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using (var pck = new ExcelPackage())
                {
                    ExcelWorksheet ws2 = pck.Workbook.Worksheets.Add("Group by Team");



                    DataTable dtReportDataTeam = incentiveProcessDataTableGrpupByTeam;
                    dtReportDataTeam = ManipulateReportColsAndAddNetTotalTeam(dtReportDataTeam);




                    AddDetailDataGrpupByTeamWithHeader(ws2, dtReportDataTeam, 5, "", "", "", "", "", "");



                    return pck.GetAsByteArray();
                }
            }
        }

        private static DataTable ManipulateReportColsAndAddNetTotalTeam(DataTable dtReportDataTeam)
        {

            DataTable resultTable = dtReportDataTeam.Clone();


            var teamNames = dtReportDataTeam.AsEnumerable()
                                       .Select(row => row.Field<string>("Team"))
                                       .Distinct();

            foreach (var teamName in teamNames)
            {

                var teamRows = dtReportDataTeam.AsEnumerable()
                                           .Where(row => row.Field<string>("Team") == teamName);


                foreach (var row in teamRows)
                {
                    resultTable.ImportRow(row);
                }


                DataRow totalRow = resultTable.NewRow();
                totalRow["Team"] = " Total:";


                string[] suffixes = {
                    " Sales Target (Rs.)",
                    " Sales Achievement (Rs.)",
                    " Total Earned Incentive (Rs.)",
                    " Total Deduction (Rs.)",
                    " Net Incentive (Rs.)"
                };


                foreach (DataColumn col in dtReportDataTeam.Columns)
                {
                    string colName = col.ColumnName;


                    if (suffixes.Any(suffix => colName.EndsWith(suffix)))
                    {
                        totalRow[colName] = teamRows.Sum(row => row.Field<decimal>(colName));
                    }
                    else if (colName.Contains(" Achievement %"))
                    {

                        string targetColumnName = colName.Replace(" Achievement %", " Sales Target (Rs.)");
                        string achievementColumnName = colName.Replace(" Achievement %", " Sales Achievement (Rs.)");


                        if (dtReportDataTeam.Columns.Contains(targetColumnName) && dtReportDataTeam.Columns.Contains(achievementColumnName))
                        {
                            decimal totalSalesAchievement = teamRows.Sum(row => row.Field<decimal>(achievementColumnName));
                            decimal totalSalesTarget = teamRows.Sum(row => row.Field<decimal>(targetColumnName));
                            totalRow[colName] = totalSalesTarget != 0 ? (totalSalesAchievement / totalSalesTarget) * 100 : 0;
                        }
                    }
                }


                resultTable.Rows.Add(totalRow);
            }

            return resultTable;
        }


        public static void AddDetailDataGrpupByTeamWithHeader(ExcelWorksheet worksheet2, DataTable dtReportDataTeam, int dtheaderRowCount, string companyName, string SelectedMonth, string SelectedFiscalYear, string SelectedRoleName, string EntUser, string EntTerm)
        {

            var excludedColumns = new List<string> { "Team" };

            var uniqueMonths = dtReportDataTeam.Columns.Cast<DataColumn>()
                .Where(c => !excludedColumns.Contains(c.ColumnName))
                .Select(c => new
                {
                    Month = c.ColumnName.Length >= 7 ? c.ColumnName.Substring(0, 7) : "",
                    FullDate = c.ColumnName.Length >= 7 && DateTime.TryParseExact(c.ColumnName.Substring(0, 7), "MM-yyyy", null, System.Globalization.DateTimeStyles.None, out var dt) ? dt.ToString("MMM-yyyy") : "",
                    Index = c.Ordinal
                })
                .GroupBy(x => x.Month)
                .Select(g => new { Month = g.Key, FullMonth = g.First().FullDate, StartIndex = g.First().Index, EndIndex = g.Last().Index })
                .ToList();

            int headerRowCount = 1;

            worksheet2.Cells["A1"].Value = "Company Name";
            worksheet2.Cells["B1"].Value = companyName;
            worksheet2.Cells["A2"].Value = "From Date";
            worksheet2.Cells["B2"].Value = SelectedMonth;
            worksheet2.Cells["A3"].Value = "To Date";
            worksheet2.Cells["B3"].Value = SelectedFiscalYear;
            //worksheet2.Cells["A4"].Value = "Role";
            //worksheet2.Cells["B4"].Value = SelectedRoleName;
            worksheet2.Cells["F1"].Value = "UserID";
            worksheet2.Cells["G1"].Value = EntUser;
            worksheet2.Cells["F2"].Value = "Terminal";
            worksheet2.Cells["G2"].Value = EntTerm;
            worksheet2.Cells["F3"].Value = "Print Date:";
            worksheet2.Cells["G3"].Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm");


            ExcelReportStylev4.ReportLabel(worksheet2, 1, 1, 1, 1);
            ExcelReportStylev4.ReportLabel(worksheet2, 2, 1, 2, 1);
            ExcelReportStylev4.ReportLabel(worksheet2, 3, 1, 3, 1);
            ExcelReportStylev4.ReportLabel(worksheet2, 4, 1, 4, 1);
            ExcelReportStylev4.ReportLabel(worksheet2, 1, 6, 1, 6);
            ExcelReportStylev4.ReportLabel(worksheet2, 2, 6, 2, 6);
            ExcelReportStylev4.ReportLabel(worksheet2, 3, 6, 3, 6);


            ExcelReportStylev4.ReportValue(worksheet2, 1, 2, 1, 2);
            ExcelReportStylev4.ReportValue(worksheet2, 2, 2, 2, 2);
            ExcelReportStylev4.ReportValue(worksheet2, 3, 2, 3, 2);
            ExcelReportStylev4.ReportValue(worksheet2, 4, 2, 4, 2);
            ExcelReportStylev4.ReportValue(worksheet2, 1, 7, 1, 7);
            ExcelReportStylev4.ReportValue(worksheet2, 2, 7, 2, 7);
            ExcelReportStylev4.ReportValue(worksheet2, 3, 7, 3, 7);

            int dataStartRow = headerRowCount + 1;


            foreach (var month in uniqueMonths)
            {
                if (!string.IsNullOrEmpty(month.FullMonth))
                {

                    worksheet2.Cells[6, month.StartIndex + 1, 6, month.EndIndex + 1].Merge = true;
                    worksheet2.Cells[6, month.StartIndex + 1].Value = month.FullMonth;
                    worksheet2.Cells[6, month.StartIndex + 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet2.Cells[6, month.StartIndex + 1].Style.Font.Bold = true;
                    worksheet2.Cells[6, month.StartIndex + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.None;
                    worksheet2.Cells[6, month.StartIndex + 1].Style.Font.Color.SetColor(Color.Black);


                    using (ExcelRange rng = worksheet2.Cells[6, month.StartIndex + 1, 6, month.EndIndex + 1])
                    {
                        rng.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    }
                }
            }


            using (ExcelRange rng = worksheet2.Cells[headerRowCount + 1, 1, dataStartRow + dtReportDataTeam.Rows.Count - 1, dtReportDataTeam.Columns.Count])
            {
                rng.Style.Numberformat.Format = "#,##0.00";
            }

            //DataTable dtHeader = GetReportHeader(worksheet2);
            DataTable dtReportData = dtReportDataTeam;
            int headerRowPosition = dtheaderRowCount + 3;
            int freezeColumnPosition = 8;
            ExcelReportStylev4.ReportHeaderPanelBackground(worksheet2, 1, 1, dtheaderRowCount, dtReportDataTeam.Columns.Count);
            ExcelReportStylev4.ReportDataHeader(worksheet2, dtheaderRowCount + 2, 1, dtheaderRowCount + 2, dtReportDataTeam.Columns.Count); // Editing
            worksheet2.View.FreezePanes(headerRowPosition + 1, freezeColumnPosition);
            ExcelReportStylev4.ReportData(worksheet2, dtheaderRowCount + 3, 1, dtheaderRowCount + 3 + dtReportData.Rows.Count, dtReportDataTeam.Columns.Count);

            int cntHeaderRows = dtheaderRowCount;
            int cntReportDataRows = dtReportData.Rows.Count;

            using (ExcelRange rng = worksheet2.Cells[cntHeaderRows + 5, 5, cntHeaderRows + 5 + cntReportDataRows, dtReportData.Columns.Count])
            {
                rng.Style.Numberformat.Format = "#,##0.00";
            }

            // Render header
            int colPos = 1;
            worksheet2.Cells[dtheaderRowCount + 2, 2, dtheaderRowCount + 2, dtReportDataTeam.Columns.Count].AutoFilter = true;
            for (int i = 0; i < dtReportDataTeam.Columns.Count; i++)
            {
                string columnName = dtReportDataTeam.Columns[i].ColumnName;


                if (columnName.Length >= 8 && DateTime.TryParseExact(columnName.Substring(0, 7), "MM-yyyy", null, System.Globalization.DateTimeStyles.None, out _))
                {
                    columnName = columnName.Substring(8);
                }

                worksheet2.Cells[dtheaderRowCount + 2, colPos].Value = columnName;
                worksheet2.Cells[dtheaderRowCount + 2, colPos].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet2.Cells[dtheaderRowCount + 2, colPos].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet2.Cells[dtheaderRowCount + 2, colPos].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet2.Cells[dtheaderRowCount + 2, colPos].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                colPos++;
            }

            // Render data rows
            int rowPos = dtheaderRowCount + 3;
            for (int i = 0; i < dtReportDataTeam.Rows.Count; i++)
            {
                int col = 1;
                for (int j = 0; j < dtReportDataTeam.Columns.Count; j++)
                {
                    var cell = worksheet2.Cells[rowPos, col];
                    var value = dtReportDataTeam.Rows[i][dtReportDataTeam.Columns[j].ColumnName];

                    if (value is decimal decimalValue)
                    {
                        if (dtReportDataTeam.Columns[j].ColumnName.Contains(" Achievement %"))
                        {

                            cell.Value = Math.Round(decimalValue, 2);
                            cell.Style.Numberformat.Format = "#,##0.00";
                        }
                        else
                        {
                            cell.Value = Math.Round(decimalValue, 0);
                            cell.Style.Numberformat.Format = "#,##0";
                        }
                    }
                    else if (value is double doubleValue)
                    {
                        if (dtReportDataTeam.Columns[j].ColumnName.Contains(" Achievement %"))
                        {

                            cell.Value = Math.Round(doubleValue, 2);
                            cell.Style.Numberformat.Format = "#,##0.00";
                        }
                        else
                        {
                            cell.Value = Math.Round(doubleValue, 0);
                            cell.Style.Numberformat.Format = "#,##0";
                        }
                    }
                    else
                    {
                        cell.Value = value;
                    }

                    cell.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cell.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cell.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cell.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                    col++;
                }

                if (dtReportDataTeam.Rows[i]["Team"].ToString() == " Total:")
                {
                    using (ExcelRange rng = worksheet2.Cells[rowPos, 1, rowPos, dtReportDataTeam.Columns.Count])
                    {
                        rng.Style.Font.Bold = true;
                        rng.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                        rng.Style.Font.Color.SetColor(Color.White);
                        rng.Style.Font.Size = 8;
                        rng.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    }
                }

                rowPos++;
            }
            using (ExcelRange rng = worksheet2.Cells[rowPos, 1, rowPos + 1000, dtReportDataTeam.Columns.Count])
            {

                rng.Style.Border.Bottom.Style = ExcelBorderStyle.None;
                rng.Style.Border.Top.Style = ExcelBorderStyle.None;
                rng.Style.Border.Left.Style = ExcelBorderStyle.None;
                rng.Style.Border.Right.Style = ExcelBorderStyle.None;
            }
        }


        public static class ExcelReportStylev2
        {


            public static void ReportHeaderPanelBackground(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(211, 211, 211));
                    rng.Style.Font.Size = 8;
                }
            }

            public static void ReportLabel(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = false;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                }
            }

            public static void ReportValue(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = true;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                }
            }

            public static void ReportDataHeader(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {
                // Apply styling for the whole range first
                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = true;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                    rng.Style.Font.Size = 8;  // Set font size to 8
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.WrapText = true;  // Enable text wrapping
                }

                // Apply background color only for the first 11 columns
                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, FromColumn + 10])
                {
                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                    rng.Style.Font.Color.SetColor(Color.White);
                }
            }


            public static void ReportData(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {
                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = false;
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                }


            }




        }


        public string InsertSalesTarget(DataTable dt,string EntUserId,string EntFormId,string UserEmpId,string UserEmpName,string UserEmpCode,string  EntTerminal,string EntTerminalIP, string ConnectionString)
        {
            //UserInfo objuser = Utilities.GetCurrentUserMap();
            string strTranStatus = String.Empty;

            //int company_id = Convert.ToInt32(Utilities.GetCompanyId());
            //string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["vCurioSoftronicConnectionString"].ToString();
            using (SqlConnection connection1 = new SqlConnection( ConnectionString))
            {

                connection1.Open();
                SqlTransaction sqlTran = connection1.BeginTransaction();
                SqlCommand command = connection1.CreateCommand();
                command.CommandTimeout = 72000;
                command.Transaction = sqlTran;
                #region TryCode
                try
                {

                    command.Parameters.Clear();
                    command.Parameters.Add("@ExcelReportDataST", SqlDbType.Structured).Value = dt;
                    //command.Parameters.Add("@CompanyId", SqlDbType.Int).Value = company_id;
                    command.Parameters.Add("@EntUserId", SqlDbType.NVarChar).Value = EntUserId;
                    command.Parameters.Add("@EntFormId", SqlDbType.NVarChar).Value = EntFormId;
                    command.Parameters.Add("@UserEmpId", SqlDbType.NVarChar).Value = UserEmpId;
                    command.Parameters.Add("@UserEmpName", SqlDbType.NVarChar).Value = UserEmpName;
                    command.Parameters.Add("@UserEmpCode", SqlDbType.NVarChar).Value = UserEmpCode;
                    command.Parameters.Add("@EntTerminal", SqlDbType.NVarChar).Value = EntTerminal;
                    command.Parameters.Add("@EntTerminalIP", SqlDbType.NVarChar).Value = EntTerminalIP;
                    //// command.Parameters.Add("@Excelsheet", SqlDbType.Image).Value = ExcelSheet;
                    //command.Parameters.Add("@FileName", SqlDbType.NVarChar).Value = fileName;

                    //command.Parameters.Add("@DuplicateEmpCode", SqlDbType.NVarChar, 800).Direction = ParameterDirection.Output;
                    //command.Parameters.Add("@ExistShift", SqlDbType.NVarChar, 800).Direction = ParameterDirection.Output;
                    //command.Parameters.Add("@DuplicateCNIC", SqlDbType.NVarChar, 800).Direction = ParameterDirection.Output;
                    //command.Parameters.Add("@DuplicatePassport", SqlDbType.NVarChar, 800).Direction = ParameterDirection.Output;
                    //command.Parameters.Add("@InsertedRecord", SqlDbType.Int, 800).Direction = ParameterDirection.Output;
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "sp_InsertSalesTargetThroughExcel";

                    command.ExecuteNonQuery();
                    //string ErrMsg = command.Parameters["@DuplicateEmpCode"].Value.ToString();
                    //string ErrMsgShift = command.Parameters["@ExistShift"].Value.ToString();
                    //string DuplicateCNIC = command.Parameters["@DuplicateCNIC"].Value.ToString();
                    //string DuplicatePassport = command.Parameters["@DuplicatePassport"].Value.ToString();
                    //InsertRecord = Convert.ToInt32(command.Parameters["@InsertedRecord"].Value.ToString());

                    //if (!String.IsNullOrEmpty(ErrMsg))
                    //{
                    //    string text = "Data cannot be uploaded due to following reason:<br/><br/> Employee Code <u>" + ErrMsg + "</u> does exist in database.";
                    //    sqlTran.Rollback();
                    //    return text;
                    //}
                    //if (!String.IsNullOrEmpty(ErrMsgShift))
                    //{

                    //    string text = "Data cannot be uploaded due to following reason:<br/><br/>  Shift Code<u> " + ErrMsg + " </ u > does not exist in database.";
                    //    sqlTran.Rollback();
                    //    return text;
                    //}

                    //if (!String.IsNullOrEmpty(DuplicateCNIC))
                    //{
                    //    string text = "Data cannot be uploaded due to following reason:<br/><br/>'Duplicate ID Card number <u>" + DuplicateCNIC + "</u> already exists.";
                    //    sqlTran.Rollback();
                    //    return text;
                    //}

                    //if (!String.IsNullOrEmpty(DuplicatePassport))
                    //{
                    //    string text = "Data cannot be uploaded due to following reason:<br/><br/>Duplicate passport no. <u>" + DuplicatePassport + "</u> already exists.";
                    //    sqlTran.Rollback();
                    //    return text;
                    //}

                    sqlTran.Commit();
                    strTranStatus = "Success";

                }

                #endregion
                catch (Exception ex)
                {
                    //InsertRecord = 0;
                    string text = ex.Message.ToString();
                    sqlTran.Rollback();
                    return text;
                }
                finally
                {
                    sqlTran.Dispose();

                }
            }
            return strTranStatus;
        }



        public class BTeamPMModel
        {
            public string? CompCode { get; set; }
            public string? EmpCode { get; set; }
            public string? EmpName { get; set; }
            public string? EmpRole { get; set; }



        }


        public class TargetModel
        {
            public string? CompCode { get; set; }
            public string? FiscalYearFromDate { get; set; }
            public string? FiscalYearToDate { get; set; }

        }


        public class SalesTargetsReportDataModel
        {
            public string? companyId { get; set; }
            public string? teamId { get; set; }
            public string? LoginEmpid { get; set; }
            public int? Approvallevel { get; set; }
            public string? UserID { get; set; }
            public string? LoginUserRole { get; set; }
            public string? SelectedFY { get; set; }
        }


        public static class ExcelReportStylev4
        {

            public static void ReportHeaderPanelBackground(ExcelWorksheet ws2, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws2.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(211, 211, 211));
                    rng.Style.Font.Size = 8;
                }
            }

            public static void ReportLabel(ExcelWorksheet ws2, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws2.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = false;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                }
            }

            public static void ReportValue(ExcelWorksheet ws2, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws2.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = true;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                }
            }
            public static void ReportDataHeader(ExcelWorksheet ws2, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {
                using (ExcelRange rng = ws2.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = true;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                    rng.Style.Font.Size = 8;  // Set font size to 8
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.WrapText = true;  // Enable text wrapping
                }

                // Apply background color only for the first 11 columns
                using (ExcelRange rng = ws2.Cells[FromRow, FromColumn, ToRow, FromColumn + 6])
                {
                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                    rng.Style.Font.Color.SetColor(Color.White);
                }
            }

            public static void ReportData(ExcelWorksheet ws2, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {
                using (ExcelRange rng = ws2.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = false;
                    //rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    //rng.Style.Fill.BackgroundColor.SetColor(Color.White);
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                }


            }




        }

    }

}
