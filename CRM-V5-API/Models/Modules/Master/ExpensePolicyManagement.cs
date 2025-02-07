using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using CRM_V5_API.Models.Modules.Setup;
using CRM_V5_API.Models.Security;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using NpgsqlTypes;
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
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("CALL sp_pharmacrm_getemployeedesignationexpensepolicy(:companyid)", connection))
                {
                    cmd.Parameters.AddWithValue("companyid", companyid);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet EmployeesDataSet = new DataSet();
                        adapter.Fill(EmployeesDataSet, "Employees");
                        return EmployeesDataSet.Tables.Count > 0 ? EmployeesDataSet.Tables[0] : null;
                    }
                }
            }
        }

        public static DataTable GetProvinceExpensePolicy(string companyid, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("CALL sp_pharmacrm_getprovice(:companyid)", connection))
                {
                    cmd.Parameters.AddWithValue("companyid", companyid);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet ProvinceDataSet = new DataSet();
                        adapter.Fill(ProvinceDataSet, "Provinces");
                        return ProvinceDataSet.Tables.Count > 0 ? ProvinceDataSet.Tables[0] : null;
                    }
                }
            }
        }

        public static DataTable GetCityExpensePolicy(string companyid, int provinceId, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("CALL sp_pharmacrm_getcity(:companyid, :provinceid)", connection))
                {
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("provinceid", provinceId);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet CityDataSet = new DataSet();
                        adapter.Fill(CityDataSet, "Cities");
                        return CityDataSet.Tables.Count > 0 ? CityDataSet.Tables[0] : null;
                    }
                }
            }
        }

        public static DataTable GetAllowanceExpensePolicy(string companyid, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("CALL sp_pharmacrm_getallowance(:companyid)", connection))
                {
                    cmd.Parameters.AddWithValue("companyid", companyid);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet AllowancesDataSet = new DataSet();
                        adapter.Fill(AllowancesDataSet, "Allowances");
                        return AllowancesDataSet.Tables.Count > 0 ? AllowancesDataSet.Tables[0] : null;
                    }
                }
            }
        }

        public static DataTable GetVehicleExpensePolicy(string companyid, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("CALL sp_pharmacrm_getvehicle(:companyid)", connection))
                {
                    cmd.Parameters.AddWithValue("companyid", companyid);

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet VehiclesDataSet = new DataSet();
                        adapter.Fill(VehiclesDataSet, "Vehicles");
                        return VehiclesDataSet.Tables.Count > 0 ? VehiclesDataSet.Tables[0] : null;
                    }
                }
            }
        }

        public static bool SaveExpencePolicyData(DataTable mainDataTable, DataTable detailDataTable, string Connectionstring, out string Message)
        {
            Message = string.Empty;
            DataSet ds = new DataSet("ds");
            ds.Tables.Add(detailDataTable);
            ds.Tables[0].TableName = "tblExpensePolicyDetail";
            string tblExpensePolicyDetailXML = ds.GetXml();

            try
            {
                using (var connection = new NpgsqlConnection(Connectionstring))
                {
                    connection.Open();
                    using (var cmd = new NpgsqlCommand("CALL pharmacrm_saveexpensepolicycopy(:compcode, :id, :designationid, :provinceid, :cities, :allocatedwef, :tblexpensepolicydetailxml, :entuser, :entusercode, :entuserempid, :entuserempname, :entterm, :enttermip, :upduser, :updterminal, :message)", connection))
                    {
                        cmd.Parameters.AddWithValue("compcode", mainDataTable.Rows[0]["Compcode"]);
                        cmd.Parameters.AddWithValue("id", mainDataTable.Rows[0]["ID"]);
                        cmd.Parameters.AddWithValue("designationid", mainDataTable.Rows[0]["designationId"]);
                        cmd.Parameters.AddWithValue("provinceid", mainDataTable.Rows[0]["provinceId"]);
                        cmd.Parameters.AddWithValue("cities", mainDataTable.Rows[0]["Cities"]);
                        cmd.Parameters.AddWithValue("allocatedwef", Utilities.SaveDate(mainDataTable.Rows[0]["Allocatedwef"]));
                        cmd.Parameters.AddWithValue("tblexpensepolicydetailxml", tblExpensePolicyDetailXML);
                        cmd.Parameters.AddWithValue("entuser", mainDataTable.Rows[0]["EntUser"]);
                        cmd.Parameters.AddWithValue("entusercode", mainDataTable.Rows[0]["EntUserCode"]);
                        cmd.Parameters.AddWithValue("entuserempid", mainDataTable.Rows[0]["EntUserEmpID"]);
                        cmd.Parameters.AddWithValue("entuserempname", mainDataTable.Rows[0]["EntUserEmpName"]);
                        cmd.Parameters.AddWithValue("entterm", mainDataTable.Rows[0]["EntTerm"]);
                        cmd.Parameters.AddWithValue("enttermip", mainDataTable.Rows[0]["EntTermIP"]);
                        cmd.Parameters.AddWithValue("upduser", mainDataTable.Rows[0]["EntUser"]);
                        cmd.Parameters.AddWithValue("updterminal", mainDataTable.Rows[0]["EntTerm"]);

                        var messageParam = new NpgsqlParameter("message", NpgsqlDbType.Varchar, 1000)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(messageParam);

                        cmd.ExecuteNonQuery();
                        Message = messageParam.Value.ToString().Trim();

                        return Message.Contains("Successful");
                    }
                }
            }
            catch (Exception ex)
            {
                Message = "Error: " + ex.Message;
                return false;
            }
        }

        public static DataSet GetExpensePolicyData(string compCode, int designationId, int provinceId, string Cities, DateTime Allocatedwef, string ConnectionString)
        {
            using (var connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = new NpgsqlCommand("CALL sp_getexpensepolicydata(:compcode, :designationid, :provinceid, :cities, :allocatedwef)", connection))
                {
                    cmd.Parameters.AddWithValue("compcode", compCode);
                    cmd.Parameters.AddWithValue("designationid", designationId);
                    cmd.Parameters.AddWithValue("provinceid", provinceId);
                    cmd.Parameters.AddWithValue("cities", Cities);
                    cmd.Parameters.AddWithValue("allocatedwef", Utilities.SaveDate(Allocatedwef));

                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataSet GeneralDataSet = new DataSet();
                        adapter.Fill(GeneralDataSet, "ExpensePolicy");
                        return GeneralDataSet.Tables.Count > 0 ? GeneralDataSet : null;
                    }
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

