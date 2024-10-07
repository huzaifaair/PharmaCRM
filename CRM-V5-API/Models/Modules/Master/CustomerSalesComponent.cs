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
    public class CustomerSalesComponent
    {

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
                    return GeneralDataSet.Tables[1];
                }
                else
                {
                    return null;
                }
            }
        }


        public static DataTable GetdistributorCustomerReport(string companyid, string DistributorId, string ConnectionString)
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
                        new SqlParameter("@distributorid",DistributorId)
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

    }
}
