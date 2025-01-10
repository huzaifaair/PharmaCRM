using Npgsql;
using Org.BouncyCastle.Ocsp;
using Softronic.ERP.DbCommon;
using System.Data;
using System.Data.SqlClient;

namespace CRM_V5_API.Models.General
{
    //test
    public class GeneralComponent
    {


        public static DataTable GetBrandGroups(string companyid, string FiscalYearCode, int TeamID, string ConnectionString)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(ConnectionString))
            {
                string query = "CALL Sp_PharmaCRM_GetBrancGroups(:companyid, :FiscalYearCode, :TeamID)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("FiscalYearCode", FiscalYearCode);
                    cmd.Parameters.AddWithValue("TeamID", TeamID);
                    con.Open();
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        da.Fill(dataTable);
                        return dataTable.Rows.Count > 0 ? dataTable : null;
                    }
                }
            }
        }

        public static DataTable GetTeams(string companyid, string selectedEmployee, int Type, int LoginEmpID, string LoginUserRole, string ConnectionString)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(ConnectionString))
            {
                string query = "CALL Sp_PharmaCRM_GetTeams(:companyid, :selectedEmployee, :Type, :LoginEmpID, :LoginUserRole)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("selectedEmployee", selectedEmployee);
                    cmd.Parameters.AddWithValue("Type", Type);
                    cmd.Parameters.AddWithValue("LoginEmpID", LoginEmpID);
                    cmd.Parameters.AddWithValue("LoginUserRole", LoginUserRole);
                    con.Open();
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        da.Fill(dataTable);
                        return dataTable.Rows.Count > 0 ? dataTable : null;
                    }
                }
            }
        }

        public static DataTable GetRole(string Compcode, string Teams, string ConnectionString)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(ConnectionString))
            {
                string query = "CALL Sp_PharmaCRM_GetRole(:Compcode, :Teams)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("Compcode", Compcode);
                    cmd.Parameters.AddWithValue("Teams", Teams);
                    con.Open();
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        da.Fill(dataTable);
                        return dataTable.Rows.Count > 0 ? dataTable : null;
                    }
                }
            }
        }

        public static DataTable GetApprovalAuthorites(string Compcode, string ConnectionString)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(ConnectionString))
            {
                string query = "CALL Sp_PharmaCRM_GetApprovalAuthorites(:Compcode)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("Compcode", Compcode);
                    con.Open();
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        da.Fill(dataTable);
                        return dataTable.Rows.Count > 0 ? dataTable : null;
                    }
                }
            }
        }

        public static DataTable GetArea(string Compcode, string Teams, string Role, string ConnectionString)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(ConnectionString))
            {
                string query = "CALL Sp_PharmaCRM_GetArea(:Compcode, :Teams, :Role)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("Compcode", Compcode);
                    cmd.Parameters.AddWithValue("Teams", Teams);
                    cmd.Parameters.AddWithValue("Role", Role);
                    con.Open();
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        da.Fill(dataTable);
                        return dataTable.Rows.Count > 0 ? dataTable : null;
                    }
                }
            }
        }

        public static DataTable GetVacantTeams(string companyid, string selectedEmployee, int Type, int LoginEmpID, string LoginUserRole, string ConnectionString)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(ConnectionString))
            {
                string query = "CALL Sp_PharmaCRM_GetTeams(:companyid, :selectedEmployee, :Type, :LoginEmpID, :LoginUserRole)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("selectedEmployee", selectedEmployee);
                    cmd.Parameters.AddWithValue("Type", Type);
                    cmd.Parameters.AddWithValue("LoginEmpID", LoginEmpID);
                    cmd.Parameters.AddWithValue("LoginUserRole", LoginUserRole);
                    con.Open();
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        da.Fill(dataTable);
                        return dataTable.Rows.Count > 0 ? dataTable : null;
                    }
                }
            }
        }

        public static DataTable GetDistributor(string companyid, string ConnectionString)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(ConnectionString))
            {
                string query = "CALL Sp_GetDistributor(:compCode)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("compCode", companyid);
                    con.Open();
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        da.Fill(dataTable);
                        return dataTable.Rows.Count > 0 ? dataTable : null;
                    }
                }
            }
        }

        public static DataTable GetDistributorRetailer(string companyid, string DistributorId, string ConnectionString)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(ConnectionString))
            {
                string query = "CALL Sp_GetDistributorRetailer(:compCode, :DistributorId)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("compCode", companyid);
                    cmd.Parameters.AddWithValue("DistributorId", DistributorId);
                    con.Open();
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        da.Fill(dataTable);
                        return dataTable.Rows.Count > 0 ? dataTable : null;
                    }
                }
            }
        }

        public static DataTable GetCity(string companyid, string ConnectionString)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(ConnectionString))
            {
                string query = "CALL Sp_GetCity(:compCode)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("compCode", companyid);
                    con.Open();
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        da.Fill(dataTable);
                        return dataTable.Rows.Count > 0 ? dataTable : null;
                    }
                }
            }
        }

        public static DataTable GetBrick(string companyid, string CityId, string ConnectionString)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(ConnectionString))
            {
                string query = "CALL Sp_GetBrick(:compCode, :CityId)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("compCode", companyid);
                    cmd.Parameters.AddWithValue("CityId", CityId);
                    con.Open();
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        da.Fill(dataTable);
                        return dataTable.Rows.Count > 0 ? dataTable : null;
                    }
                }
            }
        }


        public static DataTable GetEmployeeType(string companyid, string ConnectionString)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(ConnectionString))
            {
                string query = "CALL Sp_GetEmployeeType(:compCode)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("compCode", companyid);
                    con.Open();
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        da.Fill(dataTable);
                        return dataTable.Rows.Count > 0 ? dataTable : null;
                    }
                }
            }
        }

        public static DataTable GetFiscalYearApproval(string companyid, string ConnectionString)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(ConnectionString))
            {
                string query = "CALL Sp_GetFiscalYearReport(:compCode)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("compCode", companyid);
                    con.Open();
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        da.Fill(dataTable);
                        return dataTable.Rows.Count > 0 ? dataTable : null;
                    }
                }
            }
        }

        public static DataTable GetFiscalYearReport(string companyid, string ConnectionString)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(ConnectionString))
            {
                string query = "CALL Sp_GetFiscalYearReport(:compCode)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("compCode", companyid);
                    con.Open();
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        da.Fill(dataTable);
                        return dataTable.Rows.Count > 0 ? dataTable : null;
                    }
                }
            }
        }

        public static DataTable GetFiscalYear(string companyid, string ConnectionString)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(ConnectionString))
            {
                string query = "CALL Sp_GetFiscalYear(:compCode)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("compCode", companyid);
                    con.Open();
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        da.Fill(dataTable);
                        return dataTable.Rows.Count > 0 ? dataTable : null;
                    }
                }
            }
        }

        public static DataTable GetDistributorType(string companyid, string TeamId, string ConnectionString)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(ConnectionString))
            {
                string query = "CALL Sp_PharmaCRM_GetDistributorType(:companyid, :TeamId)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("TeamId", TeamId);
                    con.Open();
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        da.Fill(dataTable);
                        return dataTable.Rows.Count > 0 ? dataTable : null;
                    }
                }
            }
        }

        public static DataTable GetDesignation(string companyid, string EmployeeTypeCode, string FiscalYearcode, string TeamId, string ConnectionString)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(ConnectionString))
            {
                string query = "CALL Sp_PharmaCRM_GetEmployeeDesignation(:companyid, :EmployeeTypeCode, :FiscalYearcode, :TeamId)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("EmployeeTypeCode", EmployeeTypeCode);
                    cmd.Parameters.AddWithValue("FiscalYearcode", FiscalYearcode);
                    cmd.Parameters.AddWithValue("TeamId", TeamId);
                    con.Open();
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        da.Fill(dataTable);
                        return dataTable.Rows.Count > 0 ? dataTable : null;
                    }
                }
            }
        }


        public static DataTable GetDesignationExpensePolicy(string companyid, string ConnectionString)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(ConnectionString))
            {
                string query = "CALL Sp_PharmaCRM_GetEmployeeDesignationExpensePolicy(:companyid)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    con.Open();
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        da.Fill(dataTable);
                        return dataTable.Rows.Count > 0 ? dataTable : null;
                    }
                }
            }
        }

        public static DataTable GetProvinceExpensePolicy(string companyid, string ConnectionString)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(ConnectionString))
            {
                string query = "CALL Sp_PharmaCRM_GetProvice(:companyid)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    con.Open();
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        da.Fill(dataTable);
                        return dataTable.Rows.Count > 0 ? dataTable : null;
                    }
                }
            }
        }

        public static DataTable GetCityExpensePolicy(string companyid, int provinceId, string ConnectionString)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(ConnectionString))
            {
                string query = "CALL Sp_PharmaCRM_GetCity(:companyid, :ProvinceID)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("ProvinceID", provinceId);
                    con.Open();
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        da.Fill(dataTable);
                        return dataTable.Rows.Count > 0 ? dataTable : null;
                    }
                }
            }
        }


        public static DataTable GetAllowanceExpensePolicy(string companyid, string ConnectionString)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(ConnectionString))
            {
                string query = "CALL Sp_PharmaCRM_GetAllowance(:companyid)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    con.Open();
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        da.Fill(dataTable);
                        return dataTable.Rows.Count > 0 ? dataTable : null;
                    }
                }
            }
        }

        public static DataTable GetEmployees(string companyid, int Type, string TeamId, string Empid, string ConnectionString)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(ConnectionString))
            {
                string query = "CALL Sp_PharmaCRM_GetEmployees(:companyid, :Type, :TeamId, :Empid)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("companyid", companyid);
                    cmd.Parameters.AddWithValue("Type", Type);
                    cmd.Parameters.AddWithValue("TeamId", TeamId);
                    cmd.Parameters.AddWithValue("Empid", Empid);
                    con.Open();
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        da.Fill(dataTable);
                        return dataTable.Rows.Count > 0 ? dataTable : null;
                    }
                }
            }
        }

        public static DataTable GetMonthAgainstFiscalYear(string compCode, string SelectedFiscalYear, string ConnectionString)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(ConnectionString))
            {
                string query = "CALL Sp_GetMonthAgainstFiscalYear(:compCode, :SelectedFiscalYear)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("compCode", compCode);
                    cmd.Parameters.AddWithValue("SelectedFiscalYear", SelectedFiscalYear);
                    con.Open();
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dataTable = new DataTable();
                        da.Fill(dataTable);
                        return dataTable.Rows.Count > 0 ? dataTable : null;
                    }
                }
            }
        }

        public class TeamModel
        {
            public string? TeamId { get; set; }
            public string? Name { get; set; }

        }
        //public class IDNameDataModelMS
        //{
        //    public string? id { get; set; }
        //    public string? itemName { get; set; }
        //}


        public class DistributorModel
        {
            public string? DistributorID { get; set; }
            public string? Distributor { get; set; }

        }

        public class RetailerModel
        {
            public string? RetailerID { get; set; }
            public string? Retailer { get; set; }

        }

        public class CityModel
        {
            public string? CityID { get; set; }
            public string? City { get; set; }

        }

        public class BrickModel
        {
            public string? BrickID { get; set; }
            public string? Brick { get; set; }

        }

        public class EmployeeModel
        {
            public string? EmpCode { get; set; }
            public string? EmpName { get; set; }
            public string? DOJ { get; set; }
        }

        public class DesignationModel
        {
            public int? dsgid { get; set; }
            public string? dsgName { get; set; }
        }
        public class DistributoryTypeModel
        {
            public string? DistributorTypeID { get; set; }
            public string? DistributorType { get; set; }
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


        public class FiscalYearModel
        {
            public string? FiscalYearCode { get; set; }
            public string? FiscalYear { get; set; }
            public string? FiscalYearFromDate { get; set; }
            public string? FiscalYearToDate { get; set; }
        }
        public class EmployeeTypeDropDownModel
        {
            public string? EmployeeTypeCode { get; set; }
            public string? EmployeeTypeName { get; set; }
        }

        public class LookupSearchModel
        {
            public string? search { get; set; }
            public string? fieldName { get; set; }
        }
        public class FiscalYearMonthModel
        {
            public string? id { get; set; }
            public string? itemName { get; set; }
        }
    }
}
