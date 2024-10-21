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
using static CRM_V5_API.Models.Modules.Setup.TeamComponent;

namespace CRM_V5_API.Models.Modules.Master
{
    public class SalesAnalysisComponent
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
        } //GETFISCALYEARREPORT END

        public static DataTable GetTeamReport(string companyid, string UserRole, string EntUserEmpID, string ConnectionString)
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


        public class FiscalYearMMModel
        {
            public string? FiscalYear { get; set; }
            public string? FiscalYearId { get; set; }

        }
        public class TeamMMModel
        {
            public string? id { get; set; }
            public string? itemName { get; set; }


        }


    }
}

