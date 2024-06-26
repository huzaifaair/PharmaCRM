using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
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

        public class IncentiveProcessMonthModel
        {
            public string? IncentiveMonth { get; set; }
            public string? LastMonthProcessed { get; set; }
            public string? ProcessedBy { get; set; }
            public bool Processed { get; set; }
        }
    }
    
}
