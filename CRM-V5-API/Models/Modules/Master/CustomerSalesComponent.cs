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
using OfficeOpenXml.Style;
using OfficeOpenXml;
using Softronic.ERP.DbCommon;
using static CRM_V5_API.Controllers.Security.SecurityController;
using static CRM_V5_API.Models.Modules.Master.DistrictManagement;
using static CRM_V5_API.Models.Modules.Master.TerritoryManagementComponent;
using static CRM_V5_API.Models.Modules.Setup.TeamComponent;

namespace CRM_V5_API.Models.Modules.Master
{
    public class CustomerSalesComponent
    {

        public static DataTable GetFiscalYearReport(string companyid, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetYear_Rpt";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                        new SqlParameter("@compcode", companyid)
                    }
                    );


                GeneralStoredProc.Execute(GeneralDataSet, "FiscalYear");

                if (GeneralDataSet.Tables.Count > 0)
                {
                    return GeneralDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }

        public static DataTable GetdistributorReport(string companyid, string distributorTypeText, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetDistributor_Rpt";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                        new SqlParameter("@compCode", companyid),
                        new SqlParameter("@distributorType",distributorTypeText)
                    }
                    );


                GeneralStoredProc.Execute(GeneralDataSet, "FiscalYear");

                if (GeneralDataSet.Tables.Count > 0)
                {
                    return GeneralDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }


        public static DataTable GetdistributorCustomerReport(string companyid, string distributorType, string distributorId, string brickId, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetDistributorCustomer_Rpt";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                        new SqlParameter("@compCode", companyid),
                        new SqlParameter("@distributortype",distributorType),
                        new SqlParameter("@distributorid", distributorId),
                        new SqlParameter("@brickId",brickId)
                    }
                    );


                GeneralStoredProc.Execute(GeneralDataSet, "CustomerData");

                if (GeneralDataSet.Tables.Count > 0)
                {
                    return GeneralDataSet.Tables[0];
                }
                else
                {
                    return null;

                }
            }
        }

        public static DataTable GetdistributorBrickReport(string companyid, string distributorType,string distributorId,string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetDistributorBricks_Rpt";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                        new SqlParameter("@compCode", companyid),
                        new SqlParameter("@distributortype",distributorType),
                        new SqlParameter("@distributorid", distributorId),
                    }
                    );


                GeneralStoredProc.Execute(GeneralDataSet, "Brick Data");

                if (GeneralDataSet.Tables.Count > 0)
                {
                    return GeneralDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }

        public static DataTable GetTeamReport(string companyid, string UserRole,string EntUserEmpID, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetTeams_Rpt";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                        new SqlParameter("@compCode", companyid),
                        new SqlParameter("@LoginRole", UserRole),
                        new SqlParameter("@LoginUserEmpId", EntUserEmpID)
                    }
                    );


                GeneralStoredProc.Execute(GeneralDataSet, "Teams");

                if (GeneralDataSet.Tables.Count > 0)
                {
                    return GeneralDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }

        public static DataTable GetProductReport(string companyid,string teamid, string UserRole, string EntUserEmpID, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetTeamsProducts_Rpt";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                        new SqlParameter("@compCode", companyid),
                        new SqlParameter("@TeamId", teamid),
                        new SqlParameter("@LoginRole", UserRole),
                        new SqlParameter("@LoginUserEmpId", EntUserEmpID)
                    }
                    );


                GeneralStoredProc.Execute(GeneralDataSet, "Products");

                if (GeneralDataSet.Tables.Count > 0)
                {
                    return GeneralDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }



        public static DataTable GetCustomerSalesYtd(string companyid, string FY, string FM, string TY, string TM, string DType,string DId, string CustId,string BrickId,   string teamId, string ProductId, string UserRole, string EntUserEmpID, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDS = new DataSet();
                GeneralStoredProc.ProcedureName = "SS_sp_CustomerSales_YTD_Excel";

                GeneralStoredProc.CommandTimeout = 0;

                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@CompCode", companyid),
                    new SqlParameter("@FromYear", FY),
                    new SqlParameter("@FromMonth", FM),
                    new SqlParameter("@ToYear", TY),
                    new SqlParameter("@ToMonth", TM),
                    new SqlParameter("@DistributorType", DType),
                    new SqlParameter("@DistributorId", DId),
                    new SqlParameter("@CustomerId", CustId),
                    new SqlParameter("@BrickId", BrickId),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@ProductId", ProductId),
                    new SqlParameter("@UserRole", UserRole),
                    new SqlParameter("@EntUserEmpID", EntUserEmpID)
                    });
                GeneralStoredProc.Execute(GeneralDS, "TeamTerritories");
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

        public class ExcelReportServicesForCustomerSales
        {
            public static byte[] GenerateExcelReports(DataTable incentiveProcessDataTableGrpupByTeam,string CompName,string UserID,string TermId)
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




                    AddDetailDataGrpupByTeamWithHeader(ws2, dtReportDataTeam, 5, CompName , "", "", "", UserID, TermId);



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


                //DataRow totalRow = resultTable.NewRow();
                //totalRow["Team"] = " Total:";


                //string[] suffixes = {
                //    " Sales Target (Rs.)",
                //    " Sales Achievement (Rs.)",
                //    " Total Earned Incentive (Rs.)",
                //    " Total Deduction (Rs.)",
                //    " Net Incentive (Rs.)"
                //};


                //foreach (DataColumn col in dtReportDataTeam.Columns)
                //{
                //    string colName = col.ColumnName;


                //    if (suffixes.Any(suffix => colName.EndsWith(suffix)))
                //    {
                //        totalRow[colName] = teamRows.Sum(row => row.Field<decimal>(colName));
                //    }
                //    else if (colName.Contains(" Achievement %"))
                //    {

                //        string targetColumnName = colName.Replace(" Achievement %", " Sales Target (Rs.)");
                //        string achievementColumnName = colName.Replace(" Achievement %", " Sales Achievement (Rs.)");


                //        if (dtReportDataTeam.Columns.Contains(targetColumnName) && dtReportDataTeam.Columns.Contains(achievementColumnName))
                //        {
                //            decimal totalSalesAchievement = teamRows.Sum(row => row.Field<decimal>(achievementColumnName));
                //            decimal totalSalesTarget = teamRows.Sum(row => row.Field<decimal>(targetColumnName));
                //            totalRow[colName] = totalSalesTarget != 0 ? (totalSalesAchievement / totalSalesTarget) * 100 : 0;
                //        }
                //    }
                //}


                //resultTable.Rows.Add(totalRow);
            }


            //foreach (DataRow row in resultTable.Rows)
            //{
            //    foreach (DataColumn column in resultTable.Columns.Cast<DataColumn>().Skip(6))
            //    {
            //        if (row[column] != DBNull.Value && Convert.ToDouble(row[column]) == 0)
            //        {
            //            row[column] = DBNull.Value;
            //        }
            //    }
            //}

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
            //worksheet2.Cells["A2"].Value = "From Date";
            //worksheet2.Cells["B2"].Value = SelectedMonth;
            //worksheet2.Cells["A3"].Value = "To Date";
            //worksheet2.Cells["B3"].Value = SelectedFiscalYear;
            //worksheet2.Cells["A4"].Value = "Role";
            //worksheet2.Cells["B4"].Value = SelectedRoleName;
            worksheet2.Cells["D1"].Value = "UserID";
            worksheet2.Cells["E1"].Value = EntUser;
            worksheet2.Cells["D2"].Value = "Terminal";
            worksheet2.Cells["E2"].Value = EntTerm;
            worksheet2.Cells["D3"].Value = "Print Date:";
            worksheet2.Cells["E3"].Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm");


            ExcelReportStylev4.ReportLabel(worksheet2, 1, 1, 1, 1);
            ExcelReportStylev4.ReportLabel(worksheet2, 2, 1, 2, 1);
            ExcelReportStylev4.ReportLabel(worksheet2, 3, 1, 3, 1);
            ExcelReportStylev4.ReportLabel(worksheet2, 4, 1, 4, 1);
            ExcelReportStylev4.ReportLabel(worksheet2, 1, 7, 1, 7);
            ExcelReportStylev4.ReportLabel(worksheet2, 2, 7, 2, 7);
            ExcelReportStylev4.ReportLabel(worksheet2, 3, 7, 3, 7);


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


            using (ExcelRange rng = worksheet2.Cells[headerRowCount + 1, 1, dataStartRow + dtReportDataTeam.Rows.Count, dtReportDataTeam.Columns.Count])
            {
                rng.Style.Numberformat.Format = "#,##0.00";

                    //var conditionalFormattingRule = rng.ConditionalFormatting.AddLessThan();
                    //conditionalFormattingRule.Formula = "1";
                    //conditionalFormattingRule.Style.Font.Color.SetColor(Color.White);
                    //conditionalFormattingRule.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    //conditionalFormattingRule.Style.Fill.BackgroundColor.SetColor(Color.White);


            }

            //DataTable dtHeader = GetReportHeader(worksheet2);
            DataTable dtReportData = dtReportDataTeam;
            int headerRowPosition = dtheaderRowCount + 2;
            int freezeColumnPosition =7;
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
            worksheet2.Cells[dtheaderRowCount + 2, 1, dtheaderRowCount + 2, dtReportDataTeam.Columns.Count].AutoFilter = true;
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
                           // cell.Value = Math.Round(decimalValue, 0);
                            if (Math.Round(decimalValue, 0).ToString() != "0")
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



        public class FiscalYearMMModel
        {
            public string? FiscalYear { get; set; }
            public string? FiscalYearId { get; set; }

        }

        public class DistributorMMModel
        {
            public string? DistirbutorId { get; set; }
            public string? Distributor { get; set; }

        }

        public class DistributorCustomerMMModel
        {

            public string? id { get; set; }
            public string? itemName { get; set; }


        }

        public class DistributorBrickMMModel
        {

            public string? id { get; set; }
            public string? itemName { get; set; }


        }

        public class TeamMMModel
        {

            public string? id { get; set; }
            public string? itemName { get; set; }


        }

        public class ProductMMModel
        {

            public string? id { get; set; }
            public string? itemName { get; set; }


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
                using (ExcelRange rng = ws2.Cells[FromRow, FromColumn, ToRow, FromColumn + 5])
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


        public class CustomerSalesYTDReportDataModel
        {
            public string? companyId { get; set; }
            public string? SelectedFY { get; set; }
            public string? SelectedFM { get; set; }
            public string? SelectedTY { get; set; }
            public string? SelectedTM { get; set; }
            public string? SelectedDType { get; set; }
            public string? SelectedDId { get; set; }
            public string? SelectedCustId { get; set; }
            public string? SelectedBrickId { get; set; }
            public string? SelectedTeamId { get; set; }
            public string? SelectedProductId { get; set; }
        }

    }
}
