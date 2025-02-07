using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Dynamic;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using CRM_V5_API.DataAccess.CommonObjects;
using CRM_V5_API.Models.Modules.Setup;
using OfficeOpenXml;
using Softronic.ERP.DbCommon;
using OfficeOpenXml.Style;
using System.IO;
using System.Drawing;
using System;
using System.IO;
using System.Net.Mime;
using System.Net.Http.Headers;
using static StackExchange.Redis.Role;
using Microsoft.AspNetCore.Mvc;
using System.Data.Common;
using Npgsql;



namespace CRM_V5_API.Models.Modules.Master
{


    


    public class IncentiveApprovalManagement
    {



        public static bool SaveIncentiveApprovalAuthorityData(DataTable dataTable, string connectionString, out string message)
        {
            message = "";
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand("CALL SaveIncentiveApprovalAuthority(:Compcode, :ID, :ApprovedbyDays, :SuperviseDays, " +
                                                        ":ApprovalAuthority1, :ApprovalAuthority2, :ApprovalAuthority3, :ApprovalAuthority4, " +
                                                        ":ApprovalAuthority1Changed, :ApprovalAuthority2Changed, :ApprovalAuthority3Changed, :ApprovalAuthority4Changed, " +
                                                        ":EntUser, :EntUserEmpID, :EntTerm, :EntTermIP, :EntUserCode, :EntUserEmpName, :Message)", conn))
                    {
                        cmd.Parameters.AddWithValue("Compcode", dataTable.Rows[0]["Compcode"]);
                        cmd.Parameters.AddWithValue("ID", dataTable.Rows[0]["ID"]);
                        cmd.Parameters.AddWithValue("ApprovedbyDays", dataTable.Rows[0]["ApprovedbyDays"]);
                        cmd.Parameters.AddWithValue("SuperviseDays", dataTable.Rows[0]["SuperviseDays"]);
                        cmd.Parameters.AddWithValue("ApprovalAuthority1", dataTable.Rows[0]["ApprovalAuthority1"]);
                        cmd.Parameters.AddWithValue("ApprovalAuthority2", dataTable.Rows[0]["ApprovalAuthority2"]);
                        cmd.Parameters.AddWithValue("ApprovalAuthority3", dataTable.Rows[0]["ApprovalAuthority3"]);
                        cmd.Parameters.AddWithValue("ApprovalAuthority4", dataTable.Rows[0]["ApprovalAuthority4"]);
                        cmd.Parameters.AddWithValue("ApprovalAuthority1Changed", dataTable.Rows[0]["ApprovalAuthority1Changed"]);
                        cmd.Parameters.AddWithValue("ApprovalAuthority2Changed", dataTable.Rows[0]["ApprovalAuthority2Changed"]);
                        cmd.Parameters.AddWithValue("ApprovalAuthority3Changed", dataTable.Rows[0]["ApprovalAuthority3Changed"]);
                        cmd.Parameters.AddWithValue("ApprovalAuthority4Changed", dataTable.Rows[0]["ApprovalAuthority4Changed"]);
                        cmd.Parameters.AddWithValue("EntUser", dataTable.Rows[0]["EntUser"]);
                        cmd.Parameters.AddWithValue("EntUserEmpID", dataTable.Rows[0]["EntUserEmpID"]);
                        cmd.Parameters.AddWithValue("EntTerm", dataTable.Rows[0]["EntTerm"]);
                        cmd.Parameters.AddWithValue("EntTermIP", dataTable.Rows[0]["EntTermIP"]);
                        cmd.Parameters.AddWithValue("EntUserCode", dataTable.Rows[0]["EntUserCode"]);
                        cmd.Parameters.AddWithValue("EntUserEmpName", dataTable.Rows[0]["EntUserEmpName"]);
                        var messageParam = new NpgsqlParameter("Message", NpgsqlTypes.NpgsqlDbType.Varchar)
                        {
                            Size = 1000,
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(messageParam);

                        cmd.ExecuteNonQuery();
                        message = messageParam.Value.ToString();
                        return message.Contains("Successful");
                    }
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }
        }

        public static DataSet UpdateIncentiveApprovalProduct(DataTable incentiveApprovalProduct, string compcode, string teamID, string fiscalYearCode,
            string incentiveMonthValue, int incentiveMonthValueID, int masterID, int loginEmpID, string loginUserRole,
            string territoryID, int parentID, string status, int currentWorkFlowCode, int previousWorkFlowCode, string empCode, int empID,
            string entTerm, string entTermIP, string loginEmpName, string connectionString, out string message)
        {
            message = "";
            var dsIncentiveApprovalProduct = new DataSet("ds");
            dsIncentiveApprovalProduct.Tables.Add(incentiveApprovalProduct);
            dsIncentiveApprovalProduct.Tables[0].TableName = "tblIncentiveProcessSPOTeamTerritoryProductDummy";
            string detailXML = dsIncentiveApprovalProduct.GetXml();

            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand("CALL Sp_PharmaCRM_IncentiveProcessProduct(:Compcode, :TeamID, :FiscalYearCode, :IncentiveMonthValue, " +
                                                        ":IncentiveMonthValueID, :MasterID, :ParentID, :EntUserEmpID, :EntUserEmpName, :EntTerm, :EntTermIP, " +
                                                        ":Status, :CurrentWorkFlowCode, :PreviousWorkFlowCode, :EmpCode, :EmpID, :TerritoryID, :DetailXML)", conn))
                    {
                        cmd.Parameters.AddWithValue("Compcode", compcode);
                        cmd.Parameters.AddWithValue("TeamID", teamID);
                        cmd.Parameters.AddWithValue("FiscalYearCode", fiscalYearCode);
                        cmd.Parameters.AddWithValue("IncentiveMonthValue", incentiveMonthValue);
                        cmd.Parameters.AddWithValue("IncentiveMonthValueID", incentiveMonthValueID);
                        cmd.Parameters.AddWithValue("MasterID", masterID);
                        cmd.Parameters.AddWithValue("ParentID", parentID);
                        cmd.Parameters.AddWithValue("EntUserEmpID", loginEmpID);
                        cmd.Parameters.AddWithValue("EntUserEmpName", loginEmpName);
                        cmd.Parameters.AddWithValue("EntTerm", entTerm);
                        cmd.Parameters.AddWithValue("EntTermIP", entTermIP);
                        cmd.Parameters.AddWithValue("Status", status);
                        cmd.Parameters.AddWithValue("CurrentWorkFlowCode", currentWorkFlowCode);
                        cmd.Parameters.AddWithValue("PreviousWorkFlowCode", previousWorkFlowCode);
                        cmd.Parameters.AddWithValue("EmpCode", empCode);
                        cmd.Parameters.AddWithValue("EmpID", empID);
                        cmd.Parameters.AddWithValue("TerritoryID", territoryID);
                        cmd.Parameters.AddWithValue("DetailXML", detailXML);

                        var savedData = new DataSet();
                        using (var da = new NpgsqlDataAdapter(cmd))
                        {
                            da.Fill(savedData);
                        }

                        if (savedData.Tables.Count > 0)
                        {
                            return savedData;
                        }
                        else
                        {
                            message = "No data was returned from the stored procedure.";
                            return new DataSet();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return new DataSet();
            }
        }

        // The remaining methods can be migrated similarly by replacing `SqlStoredProcedure` with PostgreSQL `NpgsqlCommand` 
        // and adjusting parameter names and types.

        public static bool UpdateApprovalStatusPendingApproval(DataTable dataTable, int operation, string connectionString, out string message)
        {
            message = "";
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new NpgsqlCommand("CALL SP_IncentiveApproval_Update(:DetailXML, :Operation, :Message)", conn))
                        {
                            var ds = new DataSet();
                            ds.Tables.Add(dataTable);
                            ds.Tables[0].TableName = "tblIncentiveProcessSPOTeamTerritoryApprovalDummy";
                            string detailXML = ds.GetXml();

                            cmd.Parameters.AddWithValue("DetailXML", detailXML);
                            cmd.Parameters.AddWithValue("Operation", operation);

                            var messageParam = new NpgsqlParameter("Message", NpgsqlTypes.NpgsqlDbType.Varchar)
                            {
                                Size = 1000,
                                Direction = ParameterDirection.Output
                            };
                            cmd.Parameters.Add(messageParam);

                            cmd.Transaction = transaction;
                            cmd.ExecuteNonQuery();

                            message = messageParam.Value.ToString();
                            if (message.Contains("Successful"))
                            {
                                transaction.Commit();
                                return true;
                            }
                            else
                            {
                                transaction.Rollback();
                                return false;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        message = ex.Message;
                        return false;
                    }
                }
            }
        }

        public static DataSet GetIncentiveApprovalProductGridData(string compCode, string teamID, string fiscalYearCode, string incentiveMonthValue,
            int masterID, int loginEmpID, string loginUserRole, string territoryID, string status, int parentID, int currentWorkFlowCode,
            int previousWorkFlowCode, string connectionString)
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("CALL Sp_GetIncentiveApprovalProductGridData(:compCode, :TeamID, :FiscalYearCode, :IncentiveMonthValue, :MasterID, :LoginEmpID, :LoginUserRole, :TerritoryID, :Status, :ParentID, :CurrentWorkFlowCode, :PreviousWorkFlowCode)", conn))
                {
                    cmd.Parameters.AddWithValue("compCode", compCode);
                    cmd.Parameters.AddWithValue("TeamID", teamID);
                    cmd.Parameters.AddWithValue("FiscalYearCode", fiscalYearCode);
                    cmd.Parameters.AddWithValue("IncentiveMonthValue", incentiveMonthValue);
                    cmd.Parameters.AddWithValue("MasterID", masterID);
                    cmd.Parameters.AddWithValue("LoginEmpID", loginEmpID);
                    cmd.Parameters.AddWithValue("LoginUserRole", loginUserRole);
                    cmd.Parameters.AddWithValue("TerritoryID", territoryID);
                    cmd.Parameters.AddWithValue("Status", status);
                    cmd.Parameters.AddWithValue("ParentID", parentID);
                    cmd.Parameters.AddWithValue("CurrentWorkFlowCode", currentWorkFlowCode);
                    cmd.Parameters.AddWithValue("PreviousWorkFlowCode", previousWorkFlowCode);

                    var dataSet = new DataSet();
                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        adapter.Fill(dataSet);
                    }

                    return dataSet.Tables.Count > 0 ? dataSet : null;
                }
            }
        }

        //public static DataTable GetIncentiveApprovalParentGridData(string compCode, string teamID, string fiscalYearCode, string incentiveMonthValue,
        //    int masterID, int loginEmpID, string loginUserRole, string connectionString)
        //{
        //    var ds = GetIncentiveApprovalProductGridData(compCode, teamID, fiscalYearCode, incentiveMonthValue, masterID, loginEmpID, loginUserRole, null, null, 0, 0, connectionString);
        //    return ds?.Tables[0];
        //}
        public static DataTable GetIncentiveApprovalParentGridData(
    string compCode,
    string TeamID,
    string FiscalYearCode,
    string IncentiveMonthValue,
    int MasterID,
    int LoginEmpID,
    string LoginUserRole,
    string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();

                using (NpgsqlCommand command = new NpgsqlCommand("Sp_GetIncentiveApprovalParentGridData", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Add parameters
                    command.Parameters.AddRange(new NpgsqlParameter[]
                    {
                new NpgsqlParameter("@compCode", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = compCode },
                new NpgsqlParameter("@TeamID", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = TeamID },
                new NpgsqlParameter("@FiscalYearCode", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = FiscalYearCode },
                new NpgsqlParameter("@IncentiveMonthValue", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = IncentiveMonthValue },
                new NpgsqlParameter("@MasterID", NpgsqlTypes.NpgsqlDbType.Integer) { Value = MasterID },
                new NpgsqlParameter("@LoginEmpID", NpgsqlTypes.NpgsqlDbType.Integer) { Value = LoginEmpID },
                new NpgsqlParameter("@LoginUserRole", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = LoginUserRole }
                    });

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        if (dataTable.Rows.Count > 0)
                        {
                            return dataTable;
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        public static DataTable GetIncentiveApprovalMonth(string companyID, string fiscalYearCode, string connectionString)
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("CALL Sp_GetIncentiveApprovalMonth(:compCode, :FiscalYearCode)", conn))
                {
                    cmd.Parameters.AddWithValue("compCode", companyID);
                    cmd.Parameters.AddWithValue("FiscalYearCode", fiscalYearCode);

                    var dataSet = new DataSet();
                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        adapter.Fill(dataSet);
                    }

                    return dataSet.Tables.Count > 0 ? dataSet.Tables[0] : null;
                }
            }
        }

        public static DataTable GetIncentiveApprovalAuthorityData(int loginCompanyID, string connectionString)
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("CALL Sp_PharmaCRM_GetIncentiveApprovalAuthority(:Compcode)", conn))
                {
                    cmd.Parameters.AddWithValue("Compcode", loginCompanyID);

                    var dataSet = new DataSet();
                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        adapter.Fill(dataSet);
                    }

                    return dataSet.Tables.Count > 0 ? dataSet.Tables[0] : null;
                }
            }
        }

        public static DataSet GetIncentiveProcessData(string companyID, string monthYear, string fiscalYearCode, int quarter, string entUser,
            string entUserEmpID, string entUserEmpName, string entTerm, string entTermIP, string connectionString)
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("CALL Sp_PharmaCRM_IncentivePolicyProcess(:compCode, :MonthYear, :FiscalYearCode, :Quarter, :EntUser, :EntUserEmpID, :EntUserEmpName, :EntTerm, :EntTermIP)", conn))
                {
                    cmd.Parameters.AddWithValue("compCode", companyID);
                    cmd.Parameters.AddWithValue("MonthYear", monthYear);
                    cmd.Parameters.AddWithValue("FiscalYearCode", fiscalYearCode);
                    cmd.Parameters.AddWithValue("Quarter", quarter);
                    cmd.Parameters.AddWithValue("EntUser", entUser);
                    cmd.Parameters.AddWithValue("EntUserEmpID", entUserEmpID);
                    cmd.Parameters.AddWithValue("EntUserEmpName", entUserEmpName);
                    cmd.Parameters.AddWithValue("EntTerm", entTerm);
                    cmd.Parameters.AddWithValue("EntTermIP", entTermIP);

                    var dataSet = new DataSet();
                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        adapter.Fill(dataSet);
                    }

                    return dataSet.Tables.Count > 0 ? dataSet : null;
                }
            }
        }

        public static bool FinalizedIncentiveProcess(string compCode, string incentiveMonthValue, bool processed, int id, string entUser,
            string entUserEmpID, string entUserEmpName, string entTerm, string entTermIP, string connectionString, out string message)
        {
            message = "";
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new NpgsqlCommand("CALL Sp_PharmaCRM_IncentivePolicyProcessFinalized(:Compcode, :MonthYear, :Processed, :ID, :EntUser, :EntUserEmpID, :EntUserEmpName, :EntTerm, :EntTermIP, :Message)", conn))
                        {
                            cmd.Parameters.AddWithValue("Compcode", compCode);
                            cmd.Parameters.AddWithValue("MonthYear", incentiveMonthValue);
                            cmd.Parameters.AddWithValue("Processed", processed);
                            cmd.Parameters.AddWithValue("ID", id);
                            cmd.Parameters.AddWithValue("EntUser", entUser);
                            cmd.Parameters.AddWithValue("EntUserEmpID", entUserEmpID);
                            cmd.Parameters.AddWithValue("EntUserEmpName", entUserEmpName);
                            cmd.Parameters.AddWithValue("EntTerm", entTerm);
                            cmd.Parameters.AddWithValue("EntTermIP", entTermIP);

                            var messageParam = new NpgsqlParameter("Message", NpgsqlTypes.NpgsqlDbType.Varchar)
                            {
                                Size = 1000,
                                Direction = ParameterDirection.Output
                            };
                            cmd.Parameters.Add(messageParam);

                            cmd.Transaction = transaction;
                            cmd.ExecuteNonQuery();

                            message = messageParam.Value.ToString();
                            if (message.Contains("Successful"))
                            {
                                transaction.Commit();
                                return true;
                            }
                            else
                            {
                                transaction.Rollback();
                                return false;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        message = ex.Message;
                        return false;
                    }
                }
            }
        }











        public class ExcelReportService
        {
            public static byte[] GenerateExcelReport(DataTable IncenTiveDT, DataTable incentiveProcessDataTableGrpupByTeamRole, DataTable incentiveProcessDataTableGrpupByTeam)
            {
                string query = string.Empty;

                System.Data.DataTable table = IncenTiveDT;
                System.Data.DataTable tableGrpupByTeamRole = incentiveProcessDataTableGrpupByTeamRole;
                System.Data.DataTable tableGrpupByTeam = incentiveProcessDataTableGrpupByTeam;
                

                DataTable Groups = new DataTable();
                int StartRow = 1;
                int EndRow = table.Rows.Count;
                int EndRowTeamRole = tableGrpupByTeamRole.Rows.Count;
                int EndRowTeam = tableGrpupByTeam.Rows.Count;

                int StartColumn = 1;
                int startRew = 0;
                int EndColumn = table.Columns.Count;
                int EndColumnTeamRole = tableGrpupByTeamRole.Columns.Count;
                int EndColumnTeam = tableGrpupByTeam.Columns.Count;


                int currentRow = 0;
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using (var pck = new ExcelPackage())
                {
                    ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Report");
                    ExcelWorksheet ws1 = pck.Workbook.Worksheets.Add("Group by Team Role");
                    ExcelWorksheet ws2 = pck.Workbook.Worksheets.Add("Group by Team");



                    DataTable dtHeader = GetReportHeader(ws);
                    DataTable dtReportData = IncenTiveDT;
                    DataTable dtReportDataTeamRole = incentiveProcessDataTableGrpupByTeamRole;
                    DataTable dtReportDataTeam = incentiveProcessDataTableGrpupByTeam;
                    dtReportData = ManipulateReportColsAndAddNetTotal(dtReportData);
                    dtReportDataTeamRole = ManipulateReportColsAndAddNetTotalTeamRole(dtReportDataTeamRole);
                    dtReportDataTeam = ManipulateReportColsAndAddNetTotalTeam(dtReportDataTeam);




                    // Apply formatting
                    AddDetailData(ws, dtReportData, dtHeader.Rows.Count);
                    AddDetailDataGrpupByTeamRole(ws1, dtReportDataTeamRole, dtHeader.Rows.Count);
                    AddDetailDataGrpupByTeam(ws2, dtReportDataTeam, dtHeader.Rows.Count);



                    return pck.GetAsByteArray();
                }
            }

            
        }

       

        public static class ExcelReportStylev2
    {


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

        public static class ExcelReportStylev3
        {


            public static void ReportDataHeader(ExcelWorksheet ws1, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {
                using (ExcelRange rng = ws1.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = true;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                    rng.Style.Font.Size = 8;  // Set font size to 8
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.WrapText = true;  // Enable text wrapping
                }

                // Apply background color only for the first 11 columns
                using (ExcelRange rng = ws1.Cells[FromRow, FromColumn, ToRow, FromColumn + 7])
                {
                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                    rng.Style.Font.Color.SetColor(Color.White);
                }
            }

            public static void ReportData(ExcelWorksheet ws1, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {
                using (ExcelRange rng = ws1.Cells[FromRow, FromColumn, ToRow, ToColumn])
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

        public static class ExcelReportStylev4
        {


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



        private static DataTable GetReportHeader(ExcelWorksheet ws)
    {
        DataTable dtHeader = new DataTable();
        DataTable dtHeaderData = new DataTable();
        dtHeaderData.Columns.Add("EstimateNo", typeof(string));
        string labelCol = "F";
        string ValueCol = "G";
        //setReportInfoSection(ws, labelCol, ValueCol);

        return dtHeader;
    }



        public static void AddDetailData(ExcelWorksheet worksheet, DataTable IncenTiveDT, int dtheaderRowCount)
        {
            var excludedColumns = new List<string> { "TeamName","EmployeeCode","Role" }; // List of columns to exclude from month merging

            var uniqueMonths = IncenTiveDT.Columns.Cast<DataColumn>()
                .Where(c => !excludedColumns.Contains(c.ColumnName)) // Exclude specified columns
                .Select(c => new {
                    Month = c.ColumnName.Length >= 7 ? c.ColumnName.Substring(0, 7) : "",
                    FullDate = c.ColumnName.Length >= 7 && DateTime.TryParseExact(c.ColumnName.Substring(0, 7), "MM-yyyy", null, System.Globalization.DateTimeStyles.None, out var dt) ? dt.ToString("MMM-yyyy") : "",
                    Index = c.Ordinal
                })
                .GroupBy(x => x.Month)
                .Select(g => new { Month = g.Key, FullMonth = g.First().FullDate, StartIndex = g.First().Index, EndIndex = g.Last().Index })
                .ToList();

            int headerRowCount = 1; // Number of rows for headers
            int dataStartRow = headerRowCount + 1;

            // Merge cells for month-year headers
            foreach (var month in uniqueMonths)
            {
                if (!string.IsNullOrEmpty(month.FullMonth))
                {

                    worksheet.Cells[headerRowCount, month.StartIndex + 1, headerRowCount, month.EndIndex + 1].Merge = true;
                    worksheet.Cells[headerRowCount, month.StartIndex + 1].Value = month.FullMonth;
                    worksheet.Cells[headerRowCount, month.StartIndex + 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet.Cells[headerRowCount, month.StartIndex + 1].Style.Font.Bold = true;
                    worksheet.Cells[headerRowCount, month.StartIndex + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.None;
                    //worksheet.Cells[headerRowCount, month.StartIndex + 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                    worksheet.Cells[headerRowCount, month.StartIndex + 1].Style.Font.Color.SetColor(Color.Black);

                    // Set thin border for merged header cells
                    using (ExcelRange rng = worksheet.Cells[headerRowCount, month.StartIndex + 1, headerRowCount, month.EndIndex + 1])
                    {
                        rng.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    }
                }
            }

            using (ExcelRange rng = worksheet.Cells[headerRowCount + 1, 1, dataStartRow + IncenTiveDT.Rows.Count - 1, IncenTiveDT.Columns.Count])
            {
                rng.Style.Numberformat.Format = "#,##0.00";
            }


            DataTable dtHeader = GetReportHeader(worksheet);
            DataTable dtReportData = IncenTiveDT;
            int headerRowPosition = dtHeader.Rows.Count + 3;
            int freezeColumnPosition = 12;
            ExcelReportStylev2.ReportDataHeader(worksheet, dtHeader.Rows.Count + 2, 1, dtHeader.Rows.Count + 2, IncenTiveDT.Columns.Count); // Editing
            worksheet.View.FreezePanes(headerRowPosition + 1, freezeColumnPosition);
            ExcelReportStylev2.ReportData(worksheet, dtHeader.Rows.Count + 3, 1, dtHeader.Rows.Count + 3 + dtReportData.Rows.Count, IncenTiveDT.Columns.Count);
            //ManipulateReportColsAndAddNetTotal(worksheet, dtHeader.Rows.Count + 5 + IncenTiveDT.Rows.Count, 1, dtHeader.Rows.Count + 5 + IncenTiveDT.Rows.Count, IncenTiveDT.Columns.Count);
            
            int cntHeaderRows = dtHeader.Rows.Count;
            int cntReportDataRows = dtReportData.Rows.Count;

            using (ExcelRange rng = worksheet.Cells[cntHeaderRows + 5, 5, cntHeaderRows + 5 + cntReportDataRows, dtReportData.Columns.Count])
            {
                rng.Style.Numberformat.Format = "#,##0.00";
            }

            // Render header
            int colPos = 1;
            worksheet.Cells[dtheaderRowCount + 2, 3, dtheaderRowCount + 2, IncenTiveDT.Columns.Count].AutoFilter = true;
            for (int i = 0; i < IncenTiveDT.Columns.Count; i++)
            {
                string columnName = IncenTiveDT.Columns[i].ColumnName;

                // Remove date from column name
                if (columnName.Length >= 8 && DateTime.TryParseExact(columnName.Substring(0, 7), "MM-yyyy", null, System.Globalization.DateTimeStyles.None, out _))
                {
                    columnName = columnName.Substring(8);
                }

                worksheet.Cells[dtheaderRowCount + 2, colPos].Value = columnName;
                worksheet.Cells[dtheaderRowCount + 2, colPos].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet.Cells[dtheaderRowCount + 2, colPos].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet.Cells[dtheaderRowCount + 2, colPos].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet.Cells[dtheaderRowCount + 2, colPos].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                colPos++;
            }
            // Render data rows
            int rowPos = dtheaderRowCount + 3;
            for (int i = 0; i < IncenTiveDT.Rows.Count; i++)
            {
                int col = 1;
                for (int j = 0; j < IncenTiveDT.Columns.Count; j++)
                {
                    worksheet.Cells[rowPos, col].Value = IncenTiveDT.Rows[i][IncenTiveDT.Columns[j].ColumnName];
                    worksheet.Cells[rowPos, col].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    worksheet.Cells[rowPos, col].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    worksheet.Cells[rowPos, col].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    worksheet.Cells[rowPos, col].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    col++;
                }
                if (IncenTiveDT.Rows[i]["TeamName"].ToString() == " Total:")
                {
                    using (ExcelRange rng = worksheet.Cells[rowPos, 1, rowPos, IncenTiveDT.Columns.Count])
                    {
                        rng.Style.Font.Bold = true;
                        rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120)); // You can change the color as needed
                        rng.Style.Font.Color.SetColor(Color.White);
                        rng.Style.Font.Size = 8;
                        rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        rng.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    }
                }

                rowPos++;
            }
            using (ExcelRange rng = worksheet.Cells[rowPos, 1, rowPos + 1000, IncenTiveDT.Columns.Count])
            {

                rng.Style.Border.Bottom.Style = ExcelBorderStyle.None;
                rng.Style.Border.Top.Style = ExcelBorderStyle.None;
                rng.Style.Border.Left.Style = ExcelBorderStyle.None;
                rng.Style.Border.Right.Style = ExcelBorderStyle.None;
            }
        }


       public static void AddDetailDataGrpupByTeamRole(ExcelWorksheet worksheet1, DataTable dtReportDataTeamRole, int dtheaderRowCount)
        {
            // List of columns to exclude from month merging
            var excludedColumns = new List<string> { "TeamName", "Role" };

            // Find unique months based on column names, excluding specified columns
            var uniqueMonths = dtReportDataTeamRole.Columns.Cast<DataColumn>()
                .Where(c => !excludedColumns.Contains(c.ColumnName)) // Exclude specified columns
                .Select(c => new {
                    Month = c.ColumnName.Length >= 7 ? c.ColumnName.Substring(0, 7) : "",
                    FullDate = c.ColumnName.Length >= 7 && DateTime.TryParseExact(c.ColumnName.Substring(0, 7), "MM-yyyy", null, System.Globalization.DateTimeStyles.None, out var dt) ? dt.ToString("MMM-yyyy") : "",
                    Index = c.Ordinal
                })
                .GroupBy(x => x.Month)
                .Select(g => new { Month = g.Key, FullMonth = g.First().FullDate, StartIndex = g.First().Index, EndIndex = g.Last().Index })
                .ToList();

            int headerRowCount = 1; // Number of rows for headers
            int dataStartRow = headerRowCount + 1;

            // Merge cells for month-year headers
            foreach (var month in uniqueMonths)
            {
                if (!string.IsNullOrEmpty(month.FullMonth))
                {

                    worksheet1.Cells[headerRowCount, month.StartIndex + 1, headerRowCount, month.EndIndex + 1].Merge = true;
                    worksheet1.Cells[headerRowCount, month.StartIndex + 1].Value = month.FullMonth;
                    worksheet1.Cells[headerRowCount, month.StartIndex + 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet1.Cells[headerRowCount, month.StartIndex + 1].Style.Font.Bold = true;
                    worksheet1.Cells[headerRowCount, month.StartIndex + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.None;
                    //worksheet.Cells[headerRowCount, month.StartIndex + 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                    worksheet1.Cells[headerRowCount, month.StartIndex + 1].Style.Font.Color.SetColor(Color.Black);

                    // Set thin border for merged header cells
                    using (ExcelRange rng = worksheet1.Cells[headerRowCount, month.StartIndex + 1, headerRowCount, month.EndIndex + 1])
                    {
                        rng.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    }
                }
            }

            using (ExcelRange rng = worksheet1.Cells[headerRowCount + 1, 1, dataStartRow + dtReportDataTeamRole.Rows.Count - 1, dtReportDataTeamRole.Columns.Count])
            {
                rng.Style.Numberformat.Format = "#,##0.00";
            }

            DataTable dtHeader = GetReportHeader(worksheet1);
            DataTable dtReportData = dtReportDataTeamRole;
            int headerRowPosition = dtHeader.Rows.Count + 3;
            int freezeColumnPosition = 9;
            ExcelReportStylev3.ReportDataHeader(worksheet1, dtHeader.Rows.Count + 2, 1, dtHeader.Rows.Count + 2, dtReportDataTeamRole.Columns.Count); // Editing
            worksheet1.View.FreezePanes(headerRowPosition + 1, freezeColumnPosition);
            ExcelReportStylev3.ReportData(worksheet1, dtHeader.Rows.Count + 3, 1, dtHeader.Rows.Count + 3 + dtReportData.Rows.Count, dtReportDataTeamRole.Columns.Count);

            int cntHeaderRows = dtHeader.Rows.Count;
            int cntReportDataRows = dtReportData.Rows.Count;

            using (ExcelRange rng = worksheet1.Cells[cntHeaderRows + 5, 5, cntHeaderRows + 5 + cntReportDataRows, dtReportData.Columns.Count])
            {
                rng.Style.Numberformat.Format = "#,##0.00";
            }

            // Render header
            int colPos = 1;
            worksheet1.Cells[dtheaderRowCount + 2, 3, dtheaderRowCount + 2, dtReportDataTeamRole.Columns.Count].AutoFilter = true;
            for (int i = 0; i < dtReportDataTeamRole.Columns.Count; i++)
            {
                string columnName = dtReportDataTeamRole.Columns[i].ColumnName;

                // Remove date from column name
                if (columnName.Length >= 8 && DateTime.TryParseExact(columnName.Substring(0, 7), "MM-yyyy", null, System.Globalization.DateTimeStyles.None, out _))
                {
                    columnName = columnName.Substring(8);
                }

                worksheet1.Cells[dtheaderRowCount + 2, colPos].Value = columnName;
                worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                colPos++;
            }

            // Render data rows
            int rowPos = dtheaderRowCount + 3;
            for (int i = 0; i < dtReportDataTeamRole.Rows.Count; i++)
            {
                int col = 1;
                for (int j = 0; j < dtReportDataTeamRole.Columns.Count; j++)
                {
                    worksheet1.Cells[rowPos, col].Value = dtReportDataTeamRole.Rows[i][dtReportDataTeamRole.Columns[j].ColumnName];
                    worksheet1.Cells[rowPos, col].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    worksheet1.Cells[rowPos, col].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    worksheet1.Cells[rowPos, col].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    worksheet1.Cells[rowPos, col].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    col++;
                }
                if (dtReportDataTeamRole.Rows[i]["TeamName"].ToString() == " Total:")
                {
                    using (ExcelRange rng = worksheet1.Cells[rowPos, 1, rowPos, dtReportDataTeamRole.Columns.Count])
                    {
                        rng.Style.Font.Bold = true;
                        rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120)); // You can change the color as needed
                        rng.Style.Font.Color.SetColor(Color.White);
                        rng.Style.Font.Size = 8;
                        rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        rng.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    }
                }
                rowPos++;
            }
            using (ExcelRange rng = worksheet1.Cells[rowPos, 1, rowPos + 1000, dtReportDataTeamRole.Columns.Count])
            {

                rng.Style.Border.Bottom.Style = ExcelBorderStyle.None;
                rng.Style.Border.Top.Style = ExcelBorderStyle.None;
                rng.Style.Border.Left.Style = ExcelBorderStyle.None;
                rng.Style.Border.Right.Style = ExcelBorderStyle.None;
            }
        }

       public static void AddDetailDataGrpupByTeam(ExcelWorksheet worksheet2, DataTable dtReportDataTeam, int dtheaderRowCount)
        {
            
            var excludedColumns = new List<string> { "TeamName" };

            var uniqueMonths = dtReportDataTeam.Columns.Cast<DataColumn>()
                .Where(c => !excludedColumns.Contains(c.ColumnName)) // Exclude specified columns
                .Select(c => new {
                    Month = c.ColumnName.Length >= 7 ? c.ColumnName.Substring(0, 7) : "",
                    FullDate = c.ColumnName.Length >= 7 && DateTime.TryParseExact(c.ColumnName.Substring(0, 7), "MM-yyyy", null, System.Globalization.DateTimeStyles.None, out var dt) ? dt.ToString("MMM-yyyy") : "",
                    Index = c.Ordinal
                })
                .GroupBy(x => x.Month)
                .Select(g => new { Month = g.Key, FullMonth = g.First().FullDate, StartIndex = g.First().Index, EndIndex = g.Last().Index })
                .ToList();

            int headerRowCount = 1; // Number of rows for headers
            int dataStartRow = headerRowCount + 1;

            // Merge cells for month-year headers
            foreach (var month in uniqueMonths)
            {
                if (!string.IsNullOrEmpty(month.FullMonth))
                {

                    worksheet2.Cells[headerRowCount, month.StartIndex + 1, headerRowCount, month.EndIndex + 1].Merge = true;
                    worksheet2.Cells[headerRowCount, month.StartIndex + 1].Value = month.FullMonth;
                    worksheet2.Cells[headerRowCount, month.StartIndex + 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet2.Cells[headerRowCount, month.StartIndex + 1].Style.Font.Bold = true;
                    worksheet2.Cells[headerRowCount, month.StartIndex + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.None;
                    //worksheet.Cells[headerRowCount, month.StartIndex + 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                    worksheet2.Cells[headerRowCount, month.StartIndex + 1].Style.Font.Color.SetColor(Color.Black);

                    // Set thin border for merged header cells
                    using (ExcelRange rng = worksheet2.Cells[headerRowCount, month.StartIndex + 1, headerRowCount, month.EndIndex + 1])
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

            DataTable dtHeader = GetReportHeader(worksheet2);
            DataTable dtReportData = dtReportDataTeam;
            int headerRowPosition = dtHeader.Rows.Count + 3;
            int freezeColumnPosition = 8;
            ExcelReportStylev4.ReportDataHeader(worksheet2, dtHeader.Rows.Count + 2, 1, dtHeader.Rows.Count + 2, dtReportDataTeam.Columns.Count); // Editing
            worksheet2.View.FreezePanes(headerRowPosition + 1, freezeColumnPosition);
            ExcelReportStylev4.ReportData(worksheet2, dtHeader.Rows.Count + 3, 1, dtHeader.Rows.Count + 3 + dtReportData.Rows.Count, dtReportDataTeam.Columns.Count);

            int cntHeaderRows = dtHeader.Rows.Count;
            int cntReportDataRows = dtReportData.Rows.Count;

            using (ExcelRange rng = worksheet2.Cells[cntHeaderRows + 5, 5, cntHeaderRows + 5 + cntReportDataRows, dtReportData.Columns.Count])
            {
                rng.Style.Numberformat.Format = "#,##0.00";
            }

            // Render header
            int colPos = 1;
            worksheet2.Cells[dtheaderRowCount + 2, 3, dtheaderRowCount + 2, dtReportDataTeam.Columns.Count].AutoFilter = true;
            for (int i = 0; i < dtReportDataTeam.Columns.Count; i++)
            {
                string columnName = dtReportDataTeam.Columns[i].ColumnName;

                // Remove date from column name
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
                    worksheet2.Cells[rowPos, col].Value = dtReportDataTeam.Rows[i][dtReportDataTeam.Columns[j].ColumnName];
                    worksheet2.Cells[rowPos, col].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    worksheet2.Cells[rowPos, col].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    worksheet2.Cells[rowPos, col].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    worksheet2.Cells[rowPos, col].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    col++;
                }
                if (dtReportDataTeam.Rows[i]["TeamName"].ToString() == " Total:")
                {
                    using (ExcelRange rng = worksheet2.Cells[rowPos, 1, rowPos, dtReportDataTeam.Columns.Count])
                    {
                        rng.Style.Font.Bold = true;
                        rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120)); // You can change the color as needed
                        rng.Style.Font.Color.SetColor(Color.White);
                        rng.Style.Font.Size = 8;
                        rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        rng.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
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

       private static DataTable ManipulateReportColsAndAddNetTotal(DataTable IncenTiveDT)
        {
            // Create a copy of the DataTable to store the results
            DataTable resultTable = IncenTiveDT.Clone();

            // Get distinct TeamNames
            var teamNames = IncenTiveDT.AsEnumerable()
                                       .Select(row => row.Field<string>("TeamName"))
                                       .Distinct();

            foreach (var teamName in teamNames)
            {
                // Filter rows for the current TeamName
                var teamRows = IncenTiveDT.AsEnumerable()
                                          .Where(row => row.Field<string>("TeamName") == teamName);

                // Import the filtered rows into the result table
                foreach (var row in teamRows)
                {
                    resultTable.ImportRow(row);
                }

                // Add total row for the current TeamName
                DataRow totalRow = resultTable.NewRow();
                totalRow["TeamName"] = " Total:";

                // Standard columns
                string[] standardColumns = {
            "YTD Sales Target (Rs.)",
            "YTD Sales Achievement (Rs.)",
            "YTD Achievement %",
            "YTD Total Earned Incentive (Rs.)",
            "YTD Total Deduction (Rs.)",
            "YTD Net Incentive (Rs.)"
        };

                foreach (var column in standardColumns)
                {
                    if (resultTable.Columns.Contains(column))
                    {
                        totalRow[column] = teamRows.Sum(row => row.Field<decimal>(column));
                    }
                }

                // Dynamic columns
                foreach (DataColumn col in IncenTiveDT.Columns)
                {
                    string colName = col.ColumnName;
                    if (colName.Contains(" Sales Target (Rs.)") ||
                        colName.Contains(" Sales Achievement (Rs.)") ||
                        colName.Contains(" Achievement %") ||
                        colName.Contains(" Total Earned Incentive (Rs.)") ||
                        colName.Contains(" Total Deduction (Rs.)") ||
                        colName.Contains(" Net Incentive (Rs.)"))
                    {
                        totalRow[colName] = teamRows.Sum(row => row.Field<decimal>(colName));
                    }
                }

                // Add the total row to the result table
                resultTable.Rows.Add(totalRow);
            }

            return resultTable;
        }
        
       private static DataTable ManipulateReportColsAndAddNetTotalTeamRole(DataTable dtReportDataTeamRole)
        {
            // Create a copy of the DataTable to store the results
            DataTable resultTable = dtReportDataTeamRole.Clone();

            // Get distinct TeamNames
            var teamNames = dtReportDataTeamRole.AsEnumerable()
                                       .Select(row => row.Field<string>("TeamName"))
                                       .Distinct();

            foreach (var teamName in teamNames)
            {
                // Filter rows for the current TeamName
                var teamRows = dtReportDataTeamRole.AsEnumerable()
                                          .Where(row => row.Field<string>("TeamName") == teamName);

                // Import the filtered rows into the result table
                foreach (var row in teamRows)
                {
                    resultTable.ImportRow(row);
                }

                // Add total row for the current TeamName
                DataRow totalRow = resultTable.NewRow();
                totalRow["TeamName"] = " Total:";

                // Standard columns
                string[] standardColumns = {
            "YTD Sales Target (Rs.)",
            "YTD Sales Achievement (Rs.)",
            "YTD Achievement %",
            "YTD Total Earned Incentive (Rs.)",
            "YTD Total Deduction (Rs.)",
            "YTD Net Incentive (Rs.)"
        };

                foreach (var column in standardColumns)
                {
                    if (resultTable.Columns.Contains(column))
                    {
                        totalRow[column] = teamRows.Sum(row => row.Field<decimal>(column));
                    }
                }

                // Dynamic columns
                foreach (DataColumn col in dtReportDataTeamRole.Columns)
                {
                    string colName = col.ColumnName;
                    if (colName.Contains(" Sales Target (Rs.)") ||
                        colName.Contains(" Sales Achievement (Rs.)") ||
                        colName.Contains(" Achievement %") ||
                        colName.Contains(" Total Earned Incentive (Rs.)") ||
                        colName.Contains(" Total Deduction (Rs.)") ||
                        colName.Contains(" Net Incentive (Rs.)"))
                    {
                        totalRow[colName] = teamRows.Sum(row => row.Field<decimal>(colName));
                    }
                }

                // Add the total row to the result table
                resultTable.Rows.Add(totalRow);
            }

            return resultTable;
        }


        private static DataTable ManipulateReportColsAndAddNetTotalTeam(DataTable dtReportDataTeam)
        {
            // Create a copy of the DataTable to store the results
            DataTable resultTable = dtReportDataTeam.Clone();

            // Get distinct TeamNames
            var teamNames = dtReportDataTeam.AsEnumerable()
                                       .Select(row => row.Field<string>("TeamName"))
                                       .Distinct();

            foreach (var teamName in teamNames)
            {
                // Filter rows for the current TeamName
                var teamRows = dtReportDataTeam.AsEnumerable()
                                          .Where(row => row.Field<string>("TeamName") == teamName);

                // Import the filtered rows into the result table
                foreach (var row in teamRows)
                {
                    resultTable.ImportRow(row);
                }

                // Add total row for the current TeamName
                DataRow totalRow = resultTable.NewRow();
                totalRow["TeamName"] = " Total:";

                // Standard columns
                string[] standardColumns = {
            "YTD Sales Target (Rs.)",
            "YTD Sales Achievement (Rs.)",
            "YTD Achievement %",
            "YTD Total Earned Incentive (Rs.)",
            "YTD Total Deduction (Rs.)",
            "YTD Net Incentive (Rs.)"
        };

                foreach (var column in standardColumns)
                {
                    if (resultTable.Columns.Contains(column))
                    {
                        totalRow[column] = teamRows.Sum(row => row.Field<decimal>(column));
                    }
                }

                // Dynamic columns
                foreach (DataColumn col in dtReportDataTeam.Columns)
                {
                    string colName = col.ColumnName;
                    if (colName.Contains(" Sales Target (Rs.)") ||
                        colName.Contains(" Sales Achievement (Rs.)") ||
                        colName.Contains(" Achievement %") ||
                        colName.Contains(" Total Earned Incentive (Rs.)") ||
                        colName.Contains(" Total Deduction (Rs.)") ||
                        colName.Contains(" Net Incentive (Rs.)"))
                    {
                        totalRow[colName] = teamRows.Sum(row => row.Field<decimal>(colName));
                    }
                }

                // Add the total row to the result table
                resultTable.Rows.Add(totalRow);
            }

            return resultTable;
        }
        public class GrandTotal
    {
        public static Color BackgroundColor { get; set; }
        public static int FontSize { get; set; }
        public static Color FontColor { get; set; }
        public static string FontFamily { get; set; }
        public static bool IsBold { get; set; }
        public static bool IsWrap { get; set; }
        public static ExcelBorderStyle ExcelBorderStyleBottom { get; set; }
        public static ExcelBorderStyle ExcelBorderStyleTop { get; set; }
        public static ExcelBorderStyle ExcelBorderStyleLeft { get; set; }
        public static ExcelBorderStyle ExcelBorderStyleRight { get; set; }
        public static ExcelVerticalAlignment VerticalAlignment { get; set; }
    }


    }

    public class IncentiveApprovalParentModel
    {
        public string? Compcode { get; set; }
        public string? FiscalYearFrom { get; set; }
        public string? FiscalYearTo { get; set; }

        public string? IncentiveStartDate { get; set; }
        public string? IncentiveEndDate { get; set; }
        public string? TeamID { get; set; }
        public string? EmpCode { get; set; }
        public string? EmpName { get; set; }
        public int EmpID { get; set; }
        public string? Territoryid { get; set; }
        public string? TerritoryName { get; set; }
        public decimal TargetMonthQty { get; set; }
        public decimal MonthQty { get; set; }
        public decimal AchPer { get; set; }
        public string? CurrentWorkFlowCode { get; set; }
        public string? PreviousWorkFlowCode { get; set; }
        public bool Closed { get; set; }
        public int MasterID { get; set; }
        public int ApprovalLevel { get; set; }

        public int ApprovalAuthority1Empid { get; set; }
        public string? ApprovalAuthority1Name { get; set; }
        public int ApprovalAuthority2Empid { get; set; }
        public string? ApprovalAuthority2Name { get; set; }
        public int ApprovalAuthority3Empid { get; set; }
        public string? ApprovalAuthority3Name { get; set; }
        public int ApprovalAuthority4Empid { get; set; }
        public string? ApprovalAuthority4Name { get; set; }
        public string? Status { get; set; }
        public bool Disabled { get; set; }
        public int DID { get; set; }
        public int ApprovalDID { get; set; }
        public decimal IncentiveAmount { get; set; }
        public decimal InitialIncentiveAmount { get; set; }

        public int TotalPending { get; set; }
        public int TotalHold { get; set; }
        public string? OverAllStatus { get; set; }
        public bool FlowChanged { get; set; }

    }

    public class IncentiveApprovalProductModel
    {
        public string? Compcode { get; set; }
        public string? FiscalYearFrom { get; set; }
        public string? FiscalYearTo { get; set; }

        public string? IncentiveStartDate { get; set; }
        public string? IncentiveEndDate { get; set; }
        public string? TeamID { get; set; }
        public string? ProductID { get; set; }

        public string? SalesType { get; set; }
        public string? ProductName { get; set; }
        public decimal TargetMonthQty { get; set; }
        public decimal MonthQty { get; set; }
        public decimal AchPer { get; set; }
        public decimal RevisedTargetMonthQty { get; set; }
        public decimal RevisedAchPer { get; set; }
        public decimal PreviousTargetMonthQty { get; set; }
        
        public int ParentID { get; set; }
        public int MasterID { get; set; }
        public int LoginEmpID { get; set; }
        public string? LoginUserRole { get; set; }
        public string? CurrentWorkFlowCode { get; set; }
        public string? PreviousWorkFlowCode { get; set; }

        public string? RevisedBy { get; set; }

        public string? RevisedOn { get; set; }

        public decimal IncentiveAmount { get; set; }
        public decimal InitialIncentiveAmount { get; set; }


    }




    public class IncentiveApprovalMonthModel
        {
            public string? IncentiveMonth { get; set; }
            public string? IncentiveMonthValue { get; set; }
            public int ID { get; set; }
       }
        

}
    
