using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using CRM_V5_API.Models.Modules.Setup;
using CRM_V5_API.Models.Security;
using Microsoft.AspNetCore.Mvc;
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
            using (SqlStoredProcedure ObjStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (ObjStoredProc.Connection == null)
                    ObjStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet TeamsDataSet = new DataSet();
                ObjStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeams_TargetForm";
                ObjStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@selectedEmployee", selectedEmployee),
                    new SqlParameter("@Type", Type),
                    new SqlParameter("@LoginEmpID", LoginEmpID),
                    new SqlParameter("@LoginUserRole", LoginUserRole)
                    });
                ObjStoredProc.Execute(TeamsDataSet, "Teams");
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


        public static DataTable GetPM(string companyid, int LoginEmpid, string LoginUserid, string LoginUserRole, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet DSGeneral = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_GetPM";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@LoginEmpid", LoginEmpid),
                    new SqlParameter("@LoginUserid", LoginUserid),
                    new SqlParameter("@LoginUserRole", LoginUserRole)
                    });
                GeneralStoredProc.Execute(DSGeneral, "GetPM");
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


        public static DataTable GetSalesTarget(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string @FiscalYearFromDate,string @FiscalYearToDate, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDS = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetSalesTargetData";

                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@LoginEmpid", LoginEmpid),
                    new SqlParameter("@Approvallevel", Approvallevel),
                    new SqlParameter("@UserID", UserID),
                    new SqlParameter("@LoginUserRole", LoginUserRole),
                    new SqlParameter("@SelectedEmployee", SelectedEmployee),
                    new SqlParameter("@FiscalYearFromDate", FiscalYearFromDate),
                    new SqlParameter("@FiscalYearToDate", FiscalYearToDate)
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


        public static DataTable GetSalesTargetSample(string companyid, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee, string @FiscalYearFromDate, string @FiscalYearToDate, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDS = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetSalesTargetData_Sample";

                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", teamId),
                    new SqlParameter("@LoginEmpid", LoginEmpid),
                    new SqlParameter("@Approvallevel", Approvallevel),
                    new SqlParameter("@UserID", UserID),
                    new SqlParameter("@LoginUserRole", LoginUserRole),
                    new SqlParameter("@SelectedEmployee", SelectedEmployee),
                    new SqlParameter("@FiscalYearFromDate", FiscalYearFromDate),
                    new SqlParameter("@FiscalYearToDate", FiscalYearToDate)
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


        public string InsertSalesTarget(DataTable dt, string ConnectionString)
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
                    //command.Parameters.Add("@UserEmpId", SqlDbType.Int).Value = objuser.UserEmpId;
                    //command.Parameters.Add("@EntOperation", SqlDbType.NVarChar).Value = "Insert";
                    //command.Parameters.Add("@UserEmpCode", SqlDbType.NVarChar).Value = objuser.UserEmpCode;
                    //command.Parameters.Add("@EntTerminalIP", SqlDbType.NVarChar).Value = Utilities.getTerminalIP();
                    //command.Parameters.Add("@EntTerminal", SqlDbType.NVarChar).Value = Utilities.getTerminalId();
                    //command.Parameters.Add("@UserEmpName", SqlDbType.NVarChar).Value = objuser.UserEmpName;
                    //command.Parameters.Add("@FormId", SqlDbType.NVarChar).Value = Constants.ImportProfileBasicGeneralSetup;//"ImportProfileBasicGeneralSetup";
                    //command.Parameters.Add("@UserId", SqlDbType.NVarChar).Value = Utilities.GetUserid();
                    //command.Parameters.Add("@ApplicationId", SqlDbType.NVarChar).Value = "HCMS";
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



    }

}
