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
    public class ExpensePolicyManagement
    {

        public static DataTable GetDesignationExpensePolicy(string companyid, string ConnectionString)
        {
            using (SqlStoredProcedure SPOEmployeesStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (SPOEmployeesStoredProc.Connection == null)
                    SPOEmployeesStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet EmployeesDataSet = new DataSet();
                SPOEmployeesStoredProc.ProcedureName = "Sp_PharmaCRM_GetEmployeeDesignationExpensePolicy";
                SPOEmployeesStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    });
                SPOEmployeesStoredProc.Execute(EmployeesDataSet, "Employees");
                if (EmployeesDataSet.Tables.Count > 0)
                {
                    return EmployeesDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }

        public static DataTable GetProvinceExpensePolicy(string companyid, string ConnectionString)
        {
            using (SqlStoredProcedure SPOProvincesStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (SPOProvincesStoredProc.Connection == null)
                    SPOProvincesStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet ProvinceDataSet = new DataSet();
                SPOProvincesStoredProc.ProcedureName = "Sp_PharmaCRM_GetProvice";
                SPOProvincesStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    });
                SPOProvincesStoredProc.Execute(ProvinceDataSet, "Provinces");
                if (ProvinceDataSet.Tables.Count > 0)
                {
                    return ProvinceDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }

        public static DataTable GetCityExpensePolicy(string companyid, int provinceId, string ConnectionString)
        {
            using (SqlStoredProcedure SPOCitiesStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (SPOCitiesStoredProc.Connection == null)
                    SPOCitiesStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet CityDataSet = new DataSet();
                SPOCitiesStoredProc.ProcedureName = "Sp_PharmaCRM_GetCity";
                SPOCitiesStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@ProvinceID", provinceId)
                    });
                SPOCitiesStoredProc.Execute(CityDataSet, "Cities");
                if (CityDataSet.Tables.Count > 0)
                {
                    return CityDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }

        public static DataTable GetAllowanceExpensePolicy(string companyid, string ConnectionString)
        {
            using (SqlStoredProcedure SPOAllowancesStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (SPOAllowancesStoredProc.Connection == null)
                    SPOAllowancesStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet AllowancesDataSet = new DataSet();
                SPOAllowancesStoredProc.ProcedureName = "Sp_PharmaCRM_GetAllowance";
                SPOAllowancesStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    });
                SPOAllowancesStoredProc.Execute(AllowancesDataSet, "Allowances");
                if (AllowancesDataSet.Tables.Count > 0)
                {
                    return AllowancesDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }


    }



}


public class DesignationModelsss
{
    public int? dsgid { get; set; }
    public string? dsgName { get; set; }
}

public class ProvinceModel
{
    public int? ProvinceID { get; set; }
    public string? ProvinceName { get; set; }
}

public class CitiesModel
{
    public int? id { get; set; }
    public string? itemName { get; set; }
}

public class AllowanceModel
{
    public int? allowanceID { get; set; }
    public string? AllowanceName { get; set; }
}