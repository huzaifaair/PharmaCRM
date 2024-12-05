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

        public static DataTable GetVehicleExpensePolicy(string companyid, string ConnectionString)
        {
            using (SqlStoredProcedure SPOVehiclesStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (SPOVehiclesStoredProc.Connection == null)
                    SPOVehiclesStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet VehiclesDataSet = new DataSet();
                SPOVehiclesStoredProc.ProcedureName = "Sp_PharmaCRM_GetVehicle";
                SPOVehiclesStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    });
                SPOVehiclesStoredProc.Execute(VehiclesDataSet, "Vehicles");
                if (VehiclesDataSet.Tables.Count > 0)
                {
                    return VehiclesDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }


        public static bool SaveExpencePolicyData(DataTable mainDataTable, DataTable detailDataTable, string Connectionstring, out string Message)
        {
            Message = string.Empty;
            SqlTransaction oTransaction = null;
            DataSet ds = new DataSet("ds");
            ds.Tables.Add(detailDataTable);
            ds.Tables[0].TableName = "tblExpensePolicyDetail";
            string tblExpensePolicyDetailXML = ds.GetXml();
            
            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "PharmaCRM_SaveExpensePolicyCopy";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {
                            new SqlParameter("@Compcode", mainDataTable.Rows[0]["Compcode"]),
                            new SqlParameter("@ID", mainDataTable.Rows[0]["ID"]),
                            new SqlParameter("@DesignationID", mainDataTable.Rows[0]["designationId"]),
                            new SqlParameter("@ProvinceID", mainDataTable.Rows[0]["provinceId"]),
                            new SqlParameter("@Cities", mainDataTable.Rows[0]["Cities"]),
                            new SqlParameter("@Allocatedwef", Utilities.SaveDate(mainDataTable.Rows[0]["Allocatedwef"])),
                            new SqlParameter("@tblExpensePolicyDetailXML", tblExpensePolicyDetailXML),
                            new SqlParameter("@EntUser", mainDataTable.Rows[0]["EntUser"]),
                            new SqlParameter("@EntUserCode", mainDataTable.Rows[0]["EntUserCode"]),
                            new SqlParameter("@EntUserEmpID", mainDataTable.Rows[0]["EntUserEmpID"]),
                            new SqlParameter("@EntUserEmpName", mainDataTable.Rows[0]["EntUserEmpName"]),
                            new SqlParameter("@EntTerm", mainDataTable.Rows[0]["EntTerm"]),
                            new SqlParameter("@EntTermIP", mainDataTable.Rows[0]["EntTermIP"]),
                            new SqlParameter("@UpdUser", mainDataTable.Rows[0]["EntUser"]),
                            new SqlParameter("@UpdTerminal", mainDataTable.Rows[0]["EntTerm"]),
                            new SqlParameter("@Message", SqlDbType.NVarChar, 1000) { Direction = ParameterDirection.Output }
                        }
                    );

                    objStoredProc.Parameters["@Message"].Direction = ParameterDirection.Output;
                    int recordsAffected = objStoredProc.Execute();
                    Message = objStoredProc.Parameters["@Message"].Value.ToString().Trim();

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
                oTransaction?.Rollback();
                Message = "Error: " + ex.Message;
                return false;
            }
        }


        public static DataSet GetExpensePolicyData(string compCode, int designationId, int provinceId, string Cities, DateTime Allocatedwef, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "SP_GetExpensePolicyData";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {
                        new SqlParameter("@compCode", compCode),
                        new SqlParameter("@DesignationID", designationId),
                        new SqlParameter("@ProvinceID", provinceId),
                        new SqlParameter("@Cities", Cities),
                        new SqlParameter("@Allocatedwef", Utilities.SaveDate(Allocatedwef)),

                    });
                GeneralStoredProc.Execute(GeneralDataSet, "ExpensePolicy");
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


        public static DataTable GetExpensePolicyDataCopy(string compCode, string ConnectionString) 
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "SP_GetExpensePolicyDataCopy";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {
                        new SqlParameter("@compCode", compCode),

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

        public static DataSet GetExpensePolicyLookUpData(int ID, string CompCode, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "SP_GetExpensePolicyLookUpData";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {
                        new SqlParameter("@CompCode", CompCode),
                        new SqlParameter("@ID", ID)
                    });
                GeneralStoredProc.Execute(GeneralDataSet, "ExpensePolicy");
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
    public int allowanceId { get; set; }
    public string? allowanceName { get; set; }
}

public class VehicleModel
{
    public int? vehicleID { get; set; }
    public string? VehicleName { get; set; }
}




public class SaveExpensePolicyModel
{
    public int ID { get; set; }
    public int designationId { get; set; }
    public string? designationName { get; set; }
    public int provinceId { get; set; }
    public string? provinceName { get; set; }
    public string? Cities { get; set; }
     public DateTime Allocatedwef { get; set; }
}


public class SaveExpensePolicyDetailModel
{
    public int ID { get; set; }

    public int DID { get; set; }

    public int allowanceId { get; set; } 

    public string? allowanceName { get; set; }

    public bool Capped { get; set; }

    public int CappedAmountRs { get; set; }

    public int AWBCFid { get; set; }

    public string? AWBCFname { get; set; }

    public string? LSB { get; set; }

    public string? LSO { get; set; }
}


public class ExpencePolicyTypeData
{
   public List<SaveExpensePolicyDetailModel> ExpensePolicyDetailList { get; set; }
}

public class ExpensePolicyData
{
    public SaveExpensePolicyModel? MasterEFI { get; set; }
    public List<SaveExpensePolicyDetailModel> ExpensePolicyDetailList { get; set; }
}

