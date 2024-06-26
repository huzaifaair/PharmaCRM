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
using Softronic.ERP.DbCommon;



namespace CRM_V5_API.Models.Modules.Master
{
    public class IncentiveProcessManagement
    {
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
        public static DataSet GetIncentiveProcessData(string companyid, string MonthYear, string FiscalYearCode, int Quarter, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_PharmaCRM_IncentivePolicyProcess";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {
                        new SqlParameter("@compCode", companyid),
                        new SqlParameter("@MonthYear", MonthYear),
                        new SqlParameter("@FiscalYearCode", FiscalYearCode),
                        new SqlParameter("@Quarter", Quarter)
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


        

        public class IncentiveProcessMonthModel
        {
            public string? IncentiveMonth { get; set; }
            public string? IncentiveMonthValue { get; set; }
            public string? LastMonthProcessed { get; set; }
            public string? ProcessedBy { get; set; }
            public bool Processed { get; set; }
        }
        public class IncentiveProcessMonthDataForGraph
        {
            public int ID { get; set; }
            public string? TeamID { get; set; }
            public string? TeamName { get; set; }
            public string? Role { get; set; }
            public Dictionary<string, object> DynamicColumns { get; set; }

            public IncentiveProcessMonthDataForGraph()
            {
                DynamicColumns = new Dictionary<string, object>();
            }
        }
        public class IncentiveProcessMonthTeamCountModel
        {
            public int ID { get; set; }
            public string? TeamID { get; set; }
            public string? TeamName { get; set; }
            public int? EmployeeCount { get; set; }
            public decimal IncentiveAmount { get; set; }
            
        }




        public class IncentiveProcessMonthTeamWiseEmployeeModel
        {
            public int ID { get; set; }
            public string? TeamID { get; set; }
            public string? TeamName { get; set; }
            public string? EmployeeCode { get; set; }
            public string? EmployeeName { get; set; }
            public string? DateofJoining { get; set; }
            public decimal TargetRs { get; set; }
            public decimal SalesRs { get; set; }
            public decimal AchievementPer { get; set; }
            public decimal IncentiveAmount { get; set; }

        }

        


    }
    
}
