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
using static CRM_V5_API.Models.General.GeneralComponent;



namespace CRM_V5_API.Models.Modules.Master
{





    public class IncentiveProcessManagement
    {

        public static DataSet GetIncentiveDisbursementData(string companyid, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "GetIncentiveDisbursementData";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@compCode", companyid)
                    });
                GeneralStoredProc.Execute(GeneralDataSet, "IncentiveDisbursementData");
                if (GeneralDataSet.Tables.Count > 0)
                {
                    return GeneralDataSet;
                }
                else
                {
                    return null;
                }
            }
        }
        public static bool SaveIncentiveDisbursementData(DataTable dataTable, string Connectionstring, out string Message)
        {

            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;


            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "SaveIncentiveDisbursementData";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@Compcode", dataTable.Rows[0]["Compcode"]),
                            new SqlParameter("@PayrollMonth", dataTable.Rows[0]["PayrollMonth"]),
                            new SqlParameter("@ID", dataTable.Rows[0]["ID"]),
                            new SqlParameter("@EntUser", dataTable.Rows[0]["EntUser"]),
                            new SqlParameter("@EntUserEmpID", dataTable.Rows[0]["EntUserEmpID"]),
                            new SqlParameter("@EntTerm", dataTable.Rows[0]["EntTerm"]),
                            new SqlParameter("@EntTermIP", dataTable.Rows[0]["EntTermIP"]),
                            new SqlParameter("@EntUserCode", dataTable.Rows[0]["EntUserCode"]),
                            new SqlParameter("@EntUserEmpName", dataTable.Rows[0]["EntUserEmpName"]),
                            new SqlParameter("@Message", SqlDbType.NVarChar,1000)
                         }
                    );
                    SqlParameter paramDepartment = objStoredProc.Parameters["@Message"];
                    paramDepartment.Direction = ParameterDirection.Output;
                    recordsAffected = objStoredProc.Execute();
                    Message = paramDepartment.Value.ToString().Trim();
                    if (Message.Contains("Successful"))
                    {
                        oTransaction.Commit();
                        return true;
                    }
                    else
                    {
                        oTransaction.Rollback();
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {

                oTransaction.Rollback();
                return false;
            }


        }
        public static bool SaveIncentiveApprovalAuthorityData(DataTable dataTable, string Connectionstring, out string Message)
        {

            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;


            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "SaveIncentiveApprovalAuthority";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {
                            new SqlParameter("@Compcode", dataTable.Rows[0]["Compcode"]),
                            new SqlParameter("@ID", dataTable.Rows[0]["ID"]),

                            new SqlParameter("@ApprovedbyDays", dataTable.Rows[0]["ApprovedbyDays"]),
                            new SqlParameter("@SuperviseDays", dataTable.Rows[0]["SuperviseDays"]),

                            new SqlParameter("@ApprovalAuthority1", dataTable.Rows[0]["ApprovalAuthority1"]),
                            new SqlParameter("@ApprovalAuthority2", dataTable.Rows[0]["ApprovalAuthority2"]),
                            new SqlParameter("@ApprovalAuthority3", dataTable.Rows[0]["ApprovalAuthority3"]),
                            new SqlParameter("@ApprovalAuthority4", dataTable.Rows[0]["ApprovalAuthority4"]),

                            new SqlParameter("@ApprovalAuthority1Changed", dataTable.Rows[0]["ApprovalAuthority1Changed"]),
                            new SqlParameter("@ApprovalAuthority2Changed", dataTable.Rows[0]["ApprovalAuthority2Changed"]),
                            new SqlParameter("@ApprovalAuthority3Changed", dataTable.Rows[0]["ApprovalAuthority3Changed"]),
                            new SqlParameter("@ApprovalAuthority4Changed", dataTable.Rows[0]["ApprovalAuthority4Changed"]),

                            new SqlParameter("@EntUser", dataTable.Rows[0]["EntUser"]),
                            new SqlParameter("@EntUserEmpID", dataTable.Rows[0]["EntUserEmpID"]),
                            new SqlParameter("@EntTerm", dataTable.Rows[0]["EntTerm"]),
                            new SqlParameter("@EntTermIP", dataTable.Rows[0]["EntTermIP"]),
                            new SqlParameter("@EntUserCode", dataTable.Rows[0]["EntUserCode"]),
                            new SqlParameter("@EntUserEmpName", dataTable.Rows[0]["EntUserEmpName"]),

                            new SqlParameter("@Message", SqlDbType.NVarChar,1000)
                         }
                    );
                    SqlParameter paramDepartment = objStoredProc.Parameters["@Message"];
                    paramDepartment.Direction = ParameterDirection.Output;
                    recordsAffected = objStoredProc.Execute();
                    Message = paramDepartment.Value.ToString().Trim();
                    if (Message.Contains("Successful"))
                    {
                        oTransaction.Commit();
                        return true;
                    }
                    else
                    {
                        oTransaction.Rollback();
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {

                oTransaction.Rollback();
                return false;
            }


        }

        public static bool SaveApprovalEmailPolicyData(DataTable dataTable, string Connectionstring, out string Message)
        {

            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;


            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "SaveApprovalEmailPolicy";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {
                            new SqlParameter("@Compcode", dataTable.Rows[0]["Compcode"]),
                            new SqlParameter("@ID", dataTable.Rows[0]["ID"]),

                            new SqlParameter("@Cc", dataTable.Rows[0]["Cc"]),
                            new SqlParameter("@BCc", dataTable.Rows[0]["BCc"]),
                            new SqlParameter("@selectedTeamListRole", dataTable.Rows[0]["selectedTeamListRole"]),

                            new SqlParameter("@EntUser", dataTable.Rows[0]["EntUser"]),
                            new SqlParameter("@EntUserEmpID", dataTable.Rows[0]["EntUserEmpID"]),
                            new SqlParameter("@EntTerm", dataTable.Rows[0]["EntTerm"]),
                            new SqlParameter("@EntTermIP", dataTable.Rows[0]["EntTermIP"]),
                            new SqlParameter("@EntUserCode", dataTable.Rows[0]["EntUserCode"]),
                            new SqlParameter("@EntUserEmpName", dataTable.Rows[0]["EntUserEmpName"]),

                            new SqlParameter("@Message", SqlDbType.NVarChar,1000)
                         }
                    );
                    SqlParameter paramDepartment = objStoredProc.Parameters["@Message"];
                    paramDepartment.Direction = ParameterDirection.Output;
                    recordsAffected = objStoredProc.Execute();
                    Message = paramDepartment.Value.ToString().Trim();
                    if (Message.Contains("Successful"))
                    {
                        oTransaction.Commit();
                        return true;
                    }
                    else
                    {
                        oTransaction.Rollback();
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {

                oTransaction.Rollback();
                return false;
            }


        }
        public static DataTable GetIncentiveProcessMonth(string companyid, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetIncentiveProcessMonth";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@compCode", companyid)
                    });
                GeneralStoredProc.Execute(GeneralDataSet, "IncentiveProcessMonth");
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

        public static DataTable GetIncentiveProcessMonthProductData(string compCode, string TeamID,
            string MonthYear, string EmpCode, int MasterID, string ConnectionString)

        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetIncentiveProcessProductGrid";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {
                        new SqlParameter("@compCode", compCode),
                        new SqlParameter("@TeamID", TeamID),
                        new SqlParameter("@MonthYear", MonthYear),
                        new SqlParameter("@EmpCode", EmpCode),
                        new SqlParameter("@MasterID", MasterID),
                    });
                GeneralStoredProc.Execute(GeneralDataSet, "IncentiveProcessProductGrid");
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




        public static DataTable GetIncentiveReportMonth(string compCode, string SelectedFiscalYear, string ConnectionString)

        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetIncentiveReportMonth";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {
                        new SqlParameter("@compCode", compCode),
                        new SqlParameter("@SelectedFiscalYear", SelectedFiscalYear)
                    });
                GeneralStoredProc.Execute(GeneralDataSet, "IncentiveReportMonth");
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

        public static DataTable GetReportArea(string CompCode, string FiscalYearCode, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetIncentiveProcessReportArea";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {
                        new SqlParameter("@compCode", CompCode),
                        new SqlParameter("@FiscalYearCode", FiscalYearCode),

                    });
                GeneralStoredProc.Execute(GeneralDataSet, "IncentiveProcessMonth");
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
        public static DataTable GetIncentiveApprovalAuthorityData(int loginCompanyID, string ConnectionString)
        {
            using (SqlStoredProcedure billsStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (billsStoredProc.Connection == null)
                    billsStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet TeamTerritories = new DataSet();
                billsStoredProc.ProcedureName = "Sp_PharmaCRM_GetIncentiveApprovalAuthority";
                billsStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@Compcode", loginCompanyID)
                    });
                billsStoredProc.Execute(TeamTerritories, "IncentiveApprovalAuthority");
                if (TeamTerritories.Tables.Count > 0)
                {
                    return TeamTerritories.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }
        public static DataSet GetIncentiveProcessReport(string Compcode, string FiscalYearCode, string MonthYear, string TeamIDs,
            string RoleIDs, string AreaIDs, int GroupByIDs, string ConnectionString)
        {

            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                GeneralStoredProc.CommandTimeout = 0;

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetIncentiveProcessReport";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {
                        new SqlParameter("@compCode", Compcode),
                        new SqlParameter("@FiscalYearCode", FiscalYearCode),
                        new SqlParameter("@MonthYear", MonthYear),
                        new SqlParameter("@TeamIDs", TeamIDs),
                        new SqlParameter("@RoleIDs", RoleIDs),
                        new SqlParameter("@AreaIDs", AreaIDs),
                        new SqlParameter("@GroupByIDs", GroupByIDs)

                    });
                GeneralStoredProc.Execute(GeneralDataSet, "IncentiveProcessMonthReport");
                if (GeneralDataSet.Tables.Count > 0)
                {
                    return GeneralDataSet;
                }
                else
                {
                    return null;
                }
            }


        }


        public static DataSet GetIncentiveProcessData(string companyid, string MonthYear, string FiscalYearCode, int Quarter, string EntUser, string EntUserEmpID, string EntUserEmpName, string EntTerm, string EntTermIP, string ConnectionString)
        {

            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                GeneralStoredProc.CommandTimeout = 0;

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_IncentivePolicyProcess";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {
                        new SqlParameter("@compCode", companyid),
                        new SqlParameter("@MonthYear", MonthYear),
                        new SqlParameter("@FiscalYearCode", FiscalYearCode),
                        new SqlParameter("@Quarter", Quarter),
                        new SqlParameter("@EntUser", EntUser),
                        new SqlParameter("@EntUserEmpID", EntUserEmpID),
                        new SqlParameter("@EntUserEmpName", EntUserEmpName),
                        new SqlParameter("@EntTerm", EntTerm),
                        new SqlParameter("@EntTermIP", EntTermIP)

                    });
                GeneralStoredProc.Execute(GeneralDataSet, "IncentiveProcessMonth");
                if (GeneralDataSet.Tables.Count > 0)
                {
                    return GeneralDataSet;
                }
                else
                {
                    return null;
                }
            }


        }


        public static bool FinalizedIncentiveProcess(string compCode, string IncentiveMonthValue, bool Processed, int ID, string EntUser, string EntUserEmpID, string EntUserEmpName, string EntTerm, string EntTermIP, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;


            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "Sp_PharmaCRM_IncentivePolicyProcessFinalized";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                    new SqlParameter("@Compcode", compCode),
                    new SqlParameter("@MonthYear", IncentiveMonthValue),
                    new SqlParameter("@Processed", Processed),
                    new SqlParameter("@ID", ID),
                    new SqlParameter("@EntUser", EntUser),
                    new SqlParameter("@EntUserEmpID", EntUserEmpID),
                    new SqlParameter("@EntUserEmpName", EntUserEmpName),
                    new SqlParameter("@EntTerm", EntTerm),
                    new SqlParameter("@EntTermIP", EntTermIP),

                    new SqlParameter("@Message", SqlDbType.NVarChar,1000)
                         }
                    );
                    SqlParameter paramDepartment = objStoredProc.Parameters["@Message"];
                    paramDepartment.Direction = ParameterDirection.Output;
                    recordsAffected = objStoredProc.Execute();
                    Message = paramDepartment.Value.ToString().Trim();
                    if (Message.Contains("Successful"))
                    {
                        oTransaction.Commit();
                        return true;
                    }
                    else
                    {
                        oTransaction.Rollback();
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {

                oTransaction.Rollback();
                return false;
            }
        }



        public static DataTable GetEmailPolicyData(string companyid,string selectedTeamListRole, string EntUser, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetEmailPolicyData";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {
                        new SqlParameter("@compCode", companyid),
                        new SqlParameter("@selectedTeamListRole", selectedTeamListRole),
                        new SqlParameter("@EntUser", EntUser),

                    });
                GeneralStoredProc.Execute(GeneralDataSet, "IncentiveProcessMonth");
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
                    //dtReportDataTeamRole = ManipulateReportColsAndAddNetTotalTeamRole(dtReportDataTeamRole);
                    //dtReportDataTeam = ManipulateReportColsAndAddNetTotalTeam(dtReportDataTeam);




                    // Apply formatting
                    AddDetailData(ws, dtReportData, dtHeader.Rows.Count);
                    AddDetailDataGrpupByTeamRole(ws1, dtReportDataTeamRole, dtHeader.Rows.Count);
                    AddDetailDataGrpupByTeam(ws2, dtReportDataTeam, dtHeader.Rows.Count);



                    return pck.GetAsByteArray();
                }
            }


        }


        public class ExcelReportServicesWithGroupbyTeam
        {
            public static byte[] GenerateExcelReports( DataTable incentiveProcessDataTableGrpupByTeam, string companyName, string SelectedMonth, string SelectedFiscalYear, string SelectedRoleName, string EntUser, string EntTerm)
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




                    AddDetailDataGrpupByTeamWithHeader(ws2, dtReportDataTeam, 5, companyName, SelectedMonth, SelectedFiscalYear, SelectedRoleName, EntUser, EntTerm);



                    return pck.GetAsByteArray();
                }
            }


        }

        public class ExcelReportServicesWithGrpupByTeamRole
        {
            public static byte[] GenerateExcelReports( DataTable incentiveProcessDataTableGrpupByTeamRole, string companyName, string SelectedMonth, string SelectedFiscalYear, string SelectedRoleName, string EntUser, string EntTerm)
            {
                string query = string.Empty;

                System.Data.DataTable tableGrpupByTeamRole = incentiveProcessDataTableGrpupByTeamRole;


                DataTable Groups = new DataTable();
                int StartRow = 1;
                int EndRowTeamRole = tableGrpupByTeamRole.Rows.Count;

                int StartColumn = 1;
                int startRew = 0;
                int EndColumnTeamRole = tableGrpupByTeamRole.Columns.Count;


                int currentRow = 0;
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using (var pck = new ExcelPackage())
                {
                    ExcelWorksheet ws1 = pck.Workbook.Worksheets.Add("Group by Team Role");



                    DataTable dtReportDataTeamRole = incentiveProcessDataTableGrpupByTeamRole;
                    dtReportDataTeamRole = ManipulateReportColsAndAddNetTotalTeamRole(dtReportDataTeamRole);




                    AddDetailDataGrpupByTeamRoleWithHeader(ws1, dtReportDataTeamRole, 5, companyName, SelectedMonth, SelectedFiscalYear, SelectedRoleName, EntUser, EntTerm);



                    return pck.GetAsByteArray();
                }
            }


        }

        public class ExcelReportServicesWithAll
        {
            public static byte[] GenerateExcelReports(DataTable IncenTiveDT, string companyName, string SelectedMonth, string SelectedFiscalYear, string SelectedRoleName, string EntUser, string EntTerm)
            {
                string query = string.Empty;

                System.Data.DataTable table = IncenTiveDT;

                DataTable Groups = new DataTable();
                int StartRow = 1;
                int EndRow = table.Rows.Count;

                int StartColumn = 1;
                int startRew = 0;
                int EndColumn = table.Columns.Count;


                int currentRow = 0;
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using (var pck = new ExcelPackage())
                {
                    ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Report");



                    DataTable dtHeader = GetReportHeader(ws);
                    DataTable dtReportData = IncenTiveDT;
                    dtReportData = ManipulateReportColsAndAddNetTotal(dtReportData);




                    // Apply formatting
                    AddDetailDataWithHeader(ws, dtReportData, 5, companyName, SelectedMonth, SelectedFiscalYear, SelectedRoleName, EntUser, EntTerm);



                    return pck.GetAsByteArray();
                }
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


        public static class ExcelReportStylev3
        {

            public static void ReportHeaderPanelBackground(ExcelWorksheet ws1, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws1.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(211, 211, 211));
                    rng.Style.Font.Size = 8;
                }
            }

            public static void ReportLabel(ExcelWorksheet ws1, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws1.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = false;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                }
            }

            public static void ReportValue(ExcelWorksheet ws1, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws1.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = true;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                }
            }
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



        private static DataTable GetReportHeader(ExcelWorksheet ws)
        {
            DataTable dtHeader = new DataTable();
            DataTable dtHeaderData = new DataTable();

            string labelCol = "F";
            string ValueCol = "G";
            //setReportInfoSection(ws, labelCol, ValueCol);

            return dtHeader;
        }
        private static DataTable GetReportHeaderRpt(ExcelWorksheet ws, string FiscalYearCode, string MonthYear)
        {
            DataTable dtHeaderData = new DataTable();
            dtHeaderData.Columns.AddRange(new DataColumn[] { new DataColumn("paraName"), new DataColumn("paraValue") });
            AddParameterDatainDT(dtHeaderData, "Fiscal Year", Convert.ToString(FiscalYearCode));
            AddParameterDatainDT(dtHeaderData, "Month", Convert.ToString(MonthYear));

            string labelCol = "F";
            string ValueCol = "G";
            //setReportInfoSection(ws, labelCol, ValueCol);

            return dtHeaderData;
        }

        private static void AddParameterDatainDT(DataTable dtHeaderData, string paraName, string paraValue)
        {
            DataRow pRow = dtHeaderData.NewRow();
            pRow["paraName"] = paraName;
            pRow["paraValue"] = paraValue;
            dtHeaderData.Rows.Add(pRow);
        }


        public static void AddDetailData(ExcelWorksheet worksheet, DataTable IncenTiveDT, int dtheaderRowCount)
        {
            var excludedColumns = new List<string> { "TeamName", "EmployeeCode", "Role" };

            var uniqueMonths = IncenTiveDT.Columns.Cast<DataColumn>()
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
            int dataStartRow = headerRowCount + 1;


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
            worksheet.Cells[dtheaderRowCount + 2, colPos, dtheaderRowCount + 2, IncenTiveDT.Columns.Count].AutoFilter = true;
            for (int i = 0; i < IncenTiveDT.Columns.Count; i++)
            {
                string columnName = IncenTiveDT.Columns[i].ColumnName;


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
                    var cell = worksheet.Cells[rowPos, col];
                    var value = IncenTiveDT.Rows[i][IncenTiveDT.Columns[j].ColumnName];

                    if (value is decimal decimalValue)
                    {
                        if (IncenTiveDT.Columns[j].ColumnName.Contains(" Achievement %"))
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
                        if (IncenTiveDT.Columns[j].ColumnName.Contains(" Achievement %"))
                        {
                            // Convert value to percentage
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

                if (IncenTiveDT.Rows[i]["TeamName"].ToString() == " Total:")
                {
                    using (ExcelRange rng = worksheet.Cells[rowPos, 1, rowPos, IncenTiveDT.Columns.Count])
                    {
                        rng.Style.Font.Bold = true;
                        rng.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120)); // Change color as needed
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
            using (ExcelRange rng = worksheet.Cells[rowPos, 1, rowPos + 1000, IncenTiveDT.Columns.Count])
            {

                rng.Style.Border.Bottom.Style = ExcelBorderStyle.None;
                rng.Style.Border.Top.Style = ExcelBorderStyle.None;
                rng.Style.Border.Left.Style = ExcelBorderStyle.None;
                rng.Style.Border.Right.Style = ExcelBorderStyle.None;
            }
        }
        public static void AddDetailDataWithHeader(ExcelWorksheet worksheet, DataTable IncenTiveDT, int dtheaderRowCount, string companyName, string SelectedMonth, string SelectedFiscalYear, string SelectedRoleName, string EntUser, string EntTerm)
        {
            var excludedColumns = new List<string> { "TeamName", "EmployeeCode", "Role" };

            var uniqueMonths = IncenTiveDT.Columns.Cast<DataColumn>()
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

            int headerRowCount = dtheaderRowCount;

            worksheet.Cells["A1"].Value = "Company Name";
            worksheet.Cells["B1"].Value = companyName;
            worksheet.Cells["A2"].Value = "Incentive Month";
            worksheet.Cells["B2"].Value = SelectedMonth;
            worksheet.Cells["A3"].Value = "Incentive Year";
            worksheet.Cells["B3"].Value = SelectedFiscalYear;
            worksheet.Cells["A4"].Value = "Role";
            worksheet.Cells["B4"].Value = SelectedRoleName;
            worksheet.Cells["F1"].Value = "UserID";
            worksheet.Cells["G1"].Value = EntUser;
            worksheet.Cells["F2"].Value = "Terminal";
            worksheet.Cells["G2"].Value = EntTerm;
            worksheet.Cells["F3"].Value = "Print Date:";
            worksheet.Cells["G3"].Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm");


            ExcelReportStylev2.ReportLabel(worksheet, 1, 1, 1, 1);
            ExcelReportStylev2.ReportLabel(worksheet, 2, 1, 2, 1);
            ExcelReportStylev2.ReportLabel(worksheet, 3, 1, 3, 1);
            ExcelReportStylev2.ReportLabel(worksheet, 4, 1, 4, 1);
            ExcelReportStylev2.ReportLabel(worksheet, 1, 6, 1, 6);
            ExcelReportStylev2.ReportLabel(worksheet, 2, 6, 2, 6);
            ExcelReportStylev2.ReportLabel(worksheet, 3, 6, 3, 6);


            ExcelReportStylev2.ReportValue(worksheet, 1, 2, 1, 2);
            ExcelReportStylev2.ReportValue(worksheet, 2, 2, 2, 2);
            ExcelReportStylev2.ReportValue(worksheet, 3, 2, 3, 2);
            ExcelReportStylev2.ReportValue(worksheet, 4, 2, 4, 2);
            ExcelReportStylev2.ReportValue(worksheet, 1, 7, 1, 7);
            ExcelReportStylev2.ReportValue(worksheet, 2, 7, 2, 7);
            ExcelReportStylev2.ReportValue(worksheet, 3, 7, 3, 7);




            int dataStartRow = headerRowCount + 1;

            foreach (var month in uniqueMonths)
            {
                if (!string.IsNullOrEmpty(month.FullMonth))
                {
                    worksheet.Cells[6, month.StartIndex + 1, 6, month.EndIndex + 1].Merge = true;
                    worksheet.Cells[6, month.StartIndex + 1].Value = month.FullMonth;
                    worksheet.Cells[6, month.StartIndex + 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet.Cells[6, month.StartIndex + 1].Style.Font.Bold = true;
                    worksheet.Cells[6, month.StartIndex + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.None;
                    worksheet.Cells[6, month.StartIndex + 1].Style.Font.Color.SetColor(Color.Black);

                    using (ExcelRange rng = worksheet.Cells[6, month.StartIndex + 1, 6, month.EndIndex + 1])
                    {
                        rng.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    }
                }
            }

            using (ExcelRange rng = worksheet.Cells[4 + 1, 1, dataStartRow + IncenTiveDT.Rows.Count - 1, IncenTiveDT.Columns.Count])
            {
                rng.Style.Numberformat.Format = "#,##0.00";
            }

            DataTable dtReportData = IncenTiveDT;
            int headerRowPosition = dtheaderRowCount + 3;
            int freezeColumnPosition = 12;
            ExcelReportStylev2.ReportHeaderPanelBackground(worksheet, 1, 1, dtheaderRowCount, IncenTiveDT.Columns.Count);
            ExcelReportStylev2.ReportDataHeader(worksheet, dtheaderRowCount + 2, 1, dtheaderRowCount + 2, IncenTiveDT.Columns.Count);
            worksheet.View.FreezePanes(headerRowPosition + 1, freezeColumnPosition);
            ExcelReportStylev2.ReportData(worksheet, dtheaderRowCount + 3, 1, dtheaderRowCount + 3 + dtReportData.Rows.Count, IncenTiveDT.Columns.Count);

            int cntHeaderRows = dtheaderRowCount;
            int cntReportDataRows = dtReportData.Rows.Count;

            using (ExcelRange rng = worksheet.Cells[cntHeaderRows + 5, 5, cntHeaderRows + 5 + cntReportDataRows, dtReportData.Columns.Count])
            {
                rng.Style.Numberformat.Format = "#,##0.00";
            }

            int colPos = 1;
            worksheet.Cells[dtheaderRowCount + 2, 3, dtheaderRowCount + 2, IncenTiveDT.Columns.Count].AutoFilter = true;
            for (int i = 0; i < IncenTiveDT.Columns.Count; i++)
            {
                string columnName = IncenTiveDT.Columns[i].ColumnName;

                if (columnName.Length >= 8 && DateTime.TryParseExact(columnName.Substring(0, 7), "MM-yyyy", null, System.Globalization.DateTimeStyles.None, out _))
                {
                    columnName = columnName.Substring(8);
                }

                worksheet.Cells[dtheaderRowCount + 2, colPos].Value = columnName;
                worksheet.Cells[dtheaderRowCount + 2, colPos].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet.Cells[dtheaderRowCount + 2, colPos].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet.Cells[dtheaderRowCount + 2, colPos].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet.Cells[dtheaderRowCount + 2, colPos].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                if (columnName.Contains("System Calculated"))
                {
                    worksheet.Cells[dtheaderRowCount + 2, colPos].Style.Font.Color.SetColor(Color.Gray); 
                }

                colPos++;
            }

            int rowPos = dtheaderRowCount + 3;
            for (int i = 0; i < IncenTiveDT.Rows.Count; i++)
            {
                int col = 1;
                for (int j = 0; j < IncenTiveDT.Columns.Count; j++)
                {
                    var cell = worksheet.Cells[rowPos, col];
                    var value = IncenTiveDT.Rows[i][IncenTiveDT.Columns[j].ColumnName];

                    if (value is decimal decimalValue)
                    {
                        if (IncenTiveDT.Columns[j].ColumnName.Contains(" System Calculated Achievement %"))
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
                        if (IncenTiveDT.Columns[j].ColumnName.Contains(" System Calculated Achievement %"))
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

                if (IncenTiveDT.Rows[i]["TeamName"].ToString() == " Total:")
                {
                    using (ExcelRange rng = worksheet.Cells[rowPos, 1, rowPos, IncenTiveDT.Columns.Count])
                    {
                        rng.Style.Font.Bold = true;
                        rng.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120)); // Change color as needed
                        rng.Style.Font.Color.SetColor(Color.White);
                        rng.Style.Font.Size = 8;
                        rng.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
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

            var excludedColumns = new List<string> { "TeamName", "Role" };


            var uniqueMonths = dtReportDataTeamRole.Columns.Cast<DataColumn>()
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
            int dataStartRow = headerRowCount + 1;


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


            // Render header
            int colPos = 1;
            worksheet1.Cells[dtheaderRowCount + 2, colPos, dtheaderRowCount + 2, dtReportDataTeamRole.Columns.Count].AutoFilter = true;
            for (int i = 0; i < dtReportDataTeamRole.Columns.Count; i++)
            {
                string columnName = dtReportDataTeamRole.Columns[i].ColumnName;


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
                    var cell = worksheet1.Cells[rowPos, col];
                    var value = dtReportDataTeamRole.Rows[i][dtReportDataTeamRole.Columns[j].ColumnName];

                    if (value is decimal decimalValue)
                    {
                        if (dtReportDataTeamRole.Columns[j].ColumnName.Contains(" Achievement %"))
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
                        if (dtReportDataTeamRole.Columns[j].ColumnName.Contains(" Achievement %"))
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

                if (dtReportDataTeamRole.Rows[i]["TeamName"].ToString() == "Total")
                {
                    using (ExcelRange rng = worksheet1.Cells[rowPos, 1, rowPos, dtReportDataTeamRole.Columns.Count])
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
            using (ExcelRange rng = worksheet1.Cells[rowPos, 1, rowPos + 1000, dtReportDataTeamRole.Columns.Count])
            {

                rng.Style.Border.Bottom.Style = ExcelBorderStyle.None;
                rng.Style.Border.Top.Style = ExcelBorderStyle.None;
                rng.Style.Border.Left.Style = ExcelBorderStyle.None;
                rng.Style.Border.Right.Style = ExcelBorderStyle.None;
            }
        }
        public static void AddDetailDataGrpupByTeamRoleWithHeader(ExcelWorksheet worksheet1, DataTable dtReportDataTeamRole, int dtheaderRowCount, string companyName, string SelectedMonth, string SelectedFiscalYear, string SelectedRoleName, string EntUser, string EntTerm)
        {

            var excludedColumns = new List<string> { "TeamName", "Role" };


            var uniqueMonths = dtReportDataTeamRole.Columns.Cast<DataColumn>()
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


            worksheet1.Cells["A1"].Value = "Company Name";
            worksheet1.Cells["B1"].Value = companyName;
            worksheet1.Cells["A2"].Value = "Incentive Month";
            worksheet1.Cells["B2"].Value = SelectedMonth;
            worksheet1.Cells["A3"].Value = "Incentive Year";
            worksheet1.Cells["B3"].Value = SelectedFiscalYear;
            worksheet1.Cells["A4"].Value = "Role";
            worksheet1.Cells["B4"].Value = SelectedRoleName;
            worksheet1.Cells["F1"].Value = "UserID";
            worksheet1.Cells["G1"].Value = EntUser;
            worksheet1.Cells["F2"].Value = "Terminal";
            worksheet1.Cells["G2"].Value = EntTerm;
            worksheet1.Cells["F3"].Value = "Print Date:";
            worksheet1.Cells["G3"].Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm");


            ExcelReportStylev3.ReportLabel(worksheet1, 1, 1, 1, 1);
            ExcelReportStylev3.ReportLabel(worksheet1, 2, 1, 2, 1);
            ExcelReportStylev3.ReportLabel(worksheet1, 3, 1, 3, 1);
            ExcelReportStylev3.ReportLabel(worksheet1, 4, 1, 4, 1);
            ExcelReportStylev3.ReportLabel(worksheet1, 1, 6, 1, 6);
            ExcelReportStylev3.ReportLabel(worksheet1, 2, 6, 2, 6);
            ExcelReportStylev3.ReportLabel(worksheet1, 3, 6, 3, 6);


            ExcelReportStylev3.ReportValue(worksheet1, 1, 2, 1, 2);
            ExcelReportStylev3.ReportValue(worksheet1, 2, 2, 2, 2);
            ExcelReportStylev3.ReportValue(worksheet1, 3, 2, 3, 2);
            ExcelReportStylev3.ReportValue(worksheet1, 4, 2, 4, 2);
            ExcelReportStylev3.ReportValue(worksheet1, 1, 7, 1, 7);
            ExcelReportStylev3.ReportValue(worksheet1, 2, 7, 2, 7);
            ExcelReportStylev3.ReportValue(worksheet1, 3, 7, 3, 7);

            int dataStartRow = headerRowCount + 1;


            foreach (var month in uniqueMonths)
            {
                if (!string.IsNullOrEmpty(month.FullMonth))
                {

                    worksheet1.Cells[6, month.StartIndex + 1, 6, month.EndIndex + 1].Merge = true;
                    worksheet1.Cells[6, month.StartIndex + 1].Value = month.FullMonth;
                    worksheet1.Cells[6, month.StartIndex + 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet1.Cells[6, month.StartIndex + 1].Style.Font.Bold = true;
                    worksheet1.Cells[6, month.StartIndex + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.None;
                    //worksheet.Cells6t, month.StartIndex + 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                    worksheet1.Cells[6, month.StartIndex + 1].Style.Font.Color.SetColor(Color.Black);


                    using (ExcelRange rng = worksheet1.Cells[6, month.StartIndex + 1, 6, month.EndIndex + 1])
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

            //DataTable dtHeader = GetReportHeader(worksheet1);
            DataTable dtReportData = dtReportDataTeamRole;
            int headerRowPosition = dtheaderRowCount + 3;
            int freezeColumnPosition = 9;
            ExcelReportStylev3.ReportHeaderPanelBackground(worksheet1, 1, 1, dtheaderRowCount, dtReportDataTeamRole.Columns.Count);
            ExcelReportStylev3.ReportDataHeader(worksheet1, dtheaderRowCount + 2, 1, dtheaderRowCount + 2, dtReportDataTeamRole.Columns.Count); // Editing
            worksheet1.View.FreezePanes(headerRowPosition + 1, freezeColumnPosition);
            ExcelReportStylev3.ReportData(worksheet1, dtheaderRowCount + 3, 1, dtheaderRowCount + 3 + dtReportData.Rows.Count, dtReportDataTeamRole.Columns.Count);

            int cntHeaderRows = dtheaderRowCount;
            int cntReportDataRows = dtReportData.Rows.Count;


            // Render header
            int colPos = 1;
            worksheet1.Cells[dtheaderRowCount + 2, 3, dtheaderRowCount + 2, dtReportDataTeamRole.Columns.Count].AutoFilter = true;
            for (int i = 0; i < dtReportDataTeamRole.Columns.Count; i++)
            {
                string columnName = dtReportDataTeamRole.Columns[i].ColumnName;


                if (columnName.Length >= 8 && DateTime.TryParseExact(columnName.Substring(0, 7), "MM-yyyy", null, System.Globalization.DateTimeStyles.None, out _))
                {
                    columnName = columnName.Substring(8);
                }

                worksheet1.Cells[dtheaderRowCount + 2, colPos].Value = columnName;
                worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;


                if (columnName.Contains("System Calculated"))
                {
                    worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Font.Color.SetColor(Color.Gray);
                }

                colPos++;
            }

            // Render data rows
            int rowPos = dtheaderRowCount + 3;
            for (int i = 0; i < dtReportDataTeamRole.Rows.Count; i++)
            {
                int col = 1;
                for (int j = 0; j < dtReportDataTeamRole.Columns.Count; j++)
                {
                    var cell = worksheet1.Cells[rowPos, col];
                    var value = dtReportDataTeamRole.Rows[i][dtReportDataTeamRole.Columns[j].ColumnName];

                    if (value is decimal decimalValue)
                    {
                        if (dtReportDataTeamRole.Columns[j].ColumnName.Contains(" System Calculated Achievement %"))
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
                        if (dtReportDataTeamRole.Columns[j].ColumnName.Contains(" System Calculated Achievement %"))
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

                if (dtReportDataTeamRole.Rows[i]["TeamName"].ToString() == " Total:")
                {
                    using (ExcelRange rng = worksheet1.Cells[rowPos, 1, rowPos, dtReportDataTeamRole.Columns.Count])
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
            int dataStartRow = headerRowCount + 1;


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
            worksheet2.Cells[dtheaderRowCount + 2, colPos, dtheaderRowCount + 2, dtReportDataTeam.Columns.Count].AutoFilter = true;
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

                if (dtReportDataTeam.Rows[i]["TeamName"].ToString() == "Total")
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

        public static void AddDetailDataGrpupByTeamWithHeader(ExcelWorksheet worksheet2, DataTable dtReportDataTeam, int dtheaderRowCount, string companyName, string SelectedMonth, string SelectedFiscalYear, string SelectedRoleName, string EntUser, string EntTerm)
        {

            var excludedColumns = new List<string> { "TeamName" };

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
            worksheet2.Cells["A2"].Value = "Incentive Month";
            worksheet2.Cells["B2"].Value = SelectedMonth;
            worksheet2.Cells["A3"].Value = "Incentive Year";
            worksheet2.Cells["B3"].Value = SelectedFiscalYear;
            worksheet2.Cells["A4"].Value = "Role";
            worksheet2.Cells["B4"].Value = SelectedRoleName;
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
            worksheet2.Cells[dtheaderRowCount + 2, 3, dtheaderRowCount + 2, dtReportDataTeam.Columns.Count].AutoFilter = true;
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

                if (columnName.Contains("System Calculated"))
                {
                    worksheet2.Cells[dtheaderRowCount + 2, colPos].Style.Font.Color.SetColor(Color.Gray);
                }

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
                        if (dtReportDataTeam.Columns[j].ColumnName.Contains(" System Calculated Achievement %"))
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
                        if (dtReportDataTeam.Columns[j].ColumnName.Contains(" System Calculated Achievement %"))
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

                if (dtReportDataTeam.Rows[i]["TeamName"].ToString() == " Total:")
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

        private static DataTable ManipulateReportColsAndAddNetTotal(DataTable IncenTiveDT)
        {

            DataTable resultTable = IncenTiveDT.Clone();


            var teamNames = IncenTiveDT.AsEnumerable()
                                       .Select(row => row.Field<string>("TeamName"))
                                       .Distinct();

            foreach (var teamName in teamNames)
            {

                var teamRows = IncenTiveDT.AsEnumerable()
                                           .Where(row => row.Field<string>("TeamName") == teamName);


                foreach (var row in teamRows)
                {
                    resultTable.ImportRow(row);
                }


                DataRow totalRow = resultTable.NewRow();
                totalRow["TeamName"] = " Total:";


                string[] suffixes = {
                    " Sales Target (Rs.)",
                    " Sales Achievement (Rs.)",
                    " Total Earned Incentive (Rs.)",
                    " Total Deduction (Rs.)",
                    " Net Incentive (Rs.)"
                };


                foreach (DataColumn col in IncenTiveDT.Columns)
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


                        if (IncenTiveDT.Columns.Contains(targetColumnName) && IncenTiveDT.Columns.Contains(achievementColumnName))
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

        private static DataTable ManipulateReportColsAndAddNetTotalTeamRole(DataTable dtReportDataTeamRole)
        {

            DataTable resultTable = dtReportDataTeamRole.Clone();


            var teamNames = dtReportDataTeamRole.AsEnumerable()
                                        .Select(row => row.Field<string>("TeamName"))
                                        .Distinct();

            foreach (var teamName in teamNames)
            {

                var teamRows = dtReportDataTeamRole.AsEnumerable()
                                           .Where(row => row.Field<string>("TeamName") == teamName);


                foreach (var row in teamRows)
                {
                    resultTable.ImportRow(row);
                }


                DataRow totalRow = resultTable.NewRow();
                totalRow["TeamName"] = " Total:";


                string[] suffixes = {
                    " Sales Target (Rs.)",
                    " Sales Achievement (Rs.)",
                    " Total Earned Incentive (Rs.)",
                    " Total Deduction (Rs.)",
                    " Net Incentive (Rs.)"
                };


                foreach (DataColumn col in dtReportDataTeamRole.Columns)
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


                        if (dtReportDataTeamRole.Columns.Contains(targetColumnName) && dtReportDataTeamRole.Columns.Contains(achievementColumnName))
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

        private static DataTable ManipulateReportColsAndAddNetTotalTeam(DataTable dtReportDataTeam)
        {

            DataTable resultTable = dtReportDataTeam.Clone();


            var teamNames = dtReportDataTeam.AsEnumerable()
                                       .Select(row => row.Field<string>("TeamName"))
                                       .Distinct();

            foreach (var teamName in teamNames)
            {

                var teamRows = dtReportDataTeam.AsEnumerable()
                                           .Where(row => row.Field<string>("TeamName") == teamName);


                foreach (var row in teamRows)
                {
                    resultTable.ImportRow(row);
                }


                DataRow totalRow = resultTable.NewRow();
                totalRow["TeamName"] = " Total:";


                string[] suffixes = {
                    " Sales Target (Rs.)",
                    " Sales Achievement (Rs.)",
                    " Total Earned Incentive (Rs.)",
                    " Total Deduction (Rs.)",
                    " System Calculated Net Incentive (Rs.)"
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
    public class IncentivePayrollMonthModel
    {
        public string ID { get; set; }
        public string? PayrollMonth { get; set; }

    }

    public class IncentiveDisbursementMonthModel
    {
        public int ID { get; set; }
        public string? IncentiveMonth { get; set; }
        public string? PayrollMonth { get; set; }
        public string? EntUser { get; set; }
        public string? EntUserCode { get; set; }
        public string? EntUserEmpID { get; set; }
        public string? EntUserEmpName { get; set; }
        public string? EntTerm { get; set; }
        public string? EntTermIP { get; set; }

        public string? UpdUser { get; set; }
        public string? UpdUserCode { get; set; }
        public string? UpdUserEmpID { get; set; }
        public string? UpdUserEmpName { get; set; }
        public string? UpdTerm { get; set; }
        public string? UpdTermIP { get; set; }

    }





    public class IncentiveProcessMonthModel
    {
        public string? IncentiveMonth { get; set; }
        public string? IncentiveMonthValue { get; set; }
        public string? LastMonthProcessed { get; set; }
        public string? ProcessedBy { get; set; }
        public bool Processed { get; set; }
        public int ID { get; set; }
    }
    public class IncentiveProcessMonthDataForGraph
    {
        public int ID { get; set; }
        public string? TeamID { get; set; }
        public string? TeamName { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string? Role { get; set; }
        public string? Area { get; set; }
        public string? Region { get; set; }
        public string? District { get; set; }
        public string? Territory { get; set; }


        public Dictionary<string, object> DynamicColumns { get; set; }


        public IncentiveProcessMonthDataForGraph()
        {
            DynamicColumns = new Dictionary<string, object>();
        }
    }
    public class IncentiveApprovalAuthorityModel
    {
        public string? Compcode { get; set; }
        public int ID { get; set; }

        public int ApprovedbyDays { get; set; }
        public int SuperviseDays { get; set; }

        public int ApprovalAuthority1 { get; set; }
        public int ApprovalAuthority2 { get; set; }
        public int ApprovalAuthority3 { get; set; }
        public int ApprovalAuthority4 { get; set; }

        public int ApprovalAuthority1Changed { get; set; }
        public int ApprovalAuthority2Changed { get; set; }
        public int ApprovalAuthority3Changed { get; set; }
        public int ApprovalAuthority4Changed { get; set; }

        public string? LastSavedBy { get; set; }
        public string? LastSavedOn { get; set; }

    }

    public class SaveApprovalAuthorityModel
    {
        public string? Compcode { get; set; }
        public int ID { get; set; }

        public string? selectedTeamListRole { get; set; }
        public string? Cc { get; set; }

        public string? BCc { get; set; }


    }
    public class IncentiveProcessMonthTeamCountModel

    {
        public int ID { get; set; }
        public string? TeamID { get; set; }
        public string? TeamName { get; set; }
        public int? EmployeeCount { get; set; }
        public decimal IncentiveAmount { get; set; }

    }

    public class IncentiveReportData
    {
        public string compCode { get; set; }
        public string MonthYear { get; set; }
        public string FiscalYearCode { get; set; }
        public int Quarter { get; set; }
    }

    public class IncentiveReportDataModel
    {
        public string? compCode { get; set; }
        public string? MonthYear { get; set; }
        public string? FiscalYearCode { get; set; }
        public string? TeamIDs { get; set; }
        public string? RoleIDs { get; set; }
        public string? AreaIDs { get; set; }
        public int GroupByIDs { get; set; }
        public string? SelectedMonth { get; set; }
        public string? SelectedFiscalYear { get; set; }
        public string? SelectedRoleName { get; set; }
        public string? SelectedAreaName { get; set; }
    }

    public class IncentiveProcessMonthTeamWiseEmployeeModel
    {
        public int ID { get; set; }
        public string? TeamID { get; set; }
        public string? TeamName { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string? EmployeeType { get; set; }
        public string? Role { get; set; }
        public string? Designation { get; set; }
        public string? DateofJoining { get; set; }
        public decimal TargetRs { get; set; }
        public decimal SalesRs { get; set; }
        public decimal AchievementPer { get; set; }
        public decimal IncentiveAmount { get; set; }

    }

    public class IncentiveProcessMonthTeamWiseProductModel
    {
        public int ID { get; set; }
        public string? TeamID { get; set; }
        public string? ProductID { get; set; }
        public string? ProductName { get; set; }
        public string? SalesType { get; set; }
        public string? EmpCode { get; set; }
        public int? EmpID { get; set; }
        public string? BrandID { get; set; }
        public string? BrandName { get; set; }
        public string? BrandGroupID { get; set; }
        public string? BrandGroupName { get; set; }

        public decimal MonthTP { get; set; }
        public decimal MonthAP { get; set; }
        public decimal TargetRs { get; set; }
        public decimal SalesRs { get; set; }
        public decimal AchievementPer { get; set; }

        public decimal SalesQty { get; set; }
        public decimal TargetMonthQty { get; set; }
        public string? RegionID { get; set; }
        public string? RegionName { get; set; }

        public string? DistrictID { get; set; }
        public string? DistrictName { get; set; }

        public string? TerritoryID { get; set; }
        public string? TerritoryName { get; set; }

        public string? DistributorID { get; set; }
        public string? DistributorName { get; set; }

        public string? BrickID { get; set; }
        public string? BrickName { get; set; }


    }









    public class IncentiveProcessRequest
    {
        public List<IncentiveProcessMonthDataForGraph> IncentiveProcessMonthList { get; set; }
    }


    public class IncentiveReportAreaModel
    {
        public string? CompCode { get; set; }
        public int TeamID { get; set; }
        public int id { get; set; }
        public string? itemName { get; set; }
        public string? Role { get; set; }
    }

}

