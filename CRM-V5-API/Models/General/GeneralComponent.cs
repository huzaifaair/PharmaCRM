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
            using (SqlStoredProcedure ObjStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (ObjStoredProc.Connection == null)
                    ObjStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                ObjStoredProc.ProcedureName = "Sp_PharmaCRM_GetBrancGroups";
                ObjStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@Compcode", companyid),
                    new SqlParameter("@FiscalYearCode", FiscalYearCode),
                    new SqlParameter("@TeamID", TeamID)
                    });
                ObjStoredProc.Execute(GeneralDataSet, "BrandGroups");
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
        public static DataTable GetTeams(string companyid, string selectedEmployee, int Type, int LoginEmpID, string LoginUserRole,string ConnectionString)
        {
            using (SqlStoredProcedure ObjStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (ObjStoredProc.Connection == null)
                    ObjStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet TeamsDataSet = new DataSet();
                ObjStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeams";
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


        public static DataTable GetRole(string Compcode, string Teams, string ConnectionString)
        {
            using (SqlStoredProcedure ObjStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (ObjStoredProc.Connection == null)
                    ObjStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet TeamsDataSet = new DataSet();
                ObjStoredProc.ProcedureName = "Sp_PharmaCRM_GetRole";
                ObjStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@Compcode", Compcode),
                    new SqlParameter("@Teams", Teams),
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

        public static DataTable GetApprovalAuthorites(string Compcode, string ConnectionString)
        {
            using (SqlStoredProcedure ObjStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (ObjStoredProc.Connection == null)
                    ObjStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet TeamsDataSet = new DataSet();
                ObjStoredProc.ProcedureName = "Sp_PharmaCRM_GetApprovalAuthorites";
                ObjStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@Compcode", Compcode),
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


        public static DataTable GetArea(string Compcode, string Teams, string Role,string ConnectionString)
        {
            using (SqlStoredProcedure ObjStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (ObjStoredProc.Connection == null)
                    ObjStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet TeamsDataSet = new DataSet();
                ObjStoredProc.ProcedureName = "Sp_PharmaCRM_GetArea";
                ObjStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@Compcode", Compcode),
                    new SqlParameter("@Teams", Teams),
                    new SqlParameter("@Role", Role),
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

        public static DataTable GetVacantTeams(string companyid,string selectedEmployee, int Type, int LoginEmpID, string LoginUserRole,string ConnectionString)
        {
            using (SqlStoredProcedure ObjStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (ObjStoredProc.Connection == null)
                    ObjStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet TeamsDataSet = new DataSet();
                ObjStoredProc.ProcedureName = "Sp_PharmaCRM_GetTeams";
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


        public static DataTable GetDistributor(string companyid, string ConnectionString)
        {
            using (SqlStoredProcedure billsStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (billsStoredProc.Connection == null)
                    billsStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet DistributorsDataSet = new DataSet();
                billsStoredProc.ProcedureName = "Sp_GetDistributor";
                billsStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@compCode", companyid)
                    });
                billsStoredProc.Execute(DistributorsDataSet, "Teams");
                if (DistributorsDataSet.Tables.Count > 0)
                {
                    return DistributorsDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }

        public static DataTable GetDistributorRetailer(string companyid, string DistributorId, string ConnectionString)
        {
            using (SqlStoredProcedure billsStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (billsStoredProc.Connection == null)
                    billsStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet DistributorsDataSet = new DataSet();
                billsStoredProc.ProcedureName = "Sp_GetDistributorRetailer";

                billsStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {

                            new SqlParameter("@compCode", companyid),
                            new SqlParameter("@DistributorId", DistributorId)
                     }
                );

                billsStoredProc.Execute(DistributorsDataSet, "Teams");
                if (DistributorsDataSet.Tables.Count > 0)
                {
                    return DistributorsDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }

        public static DataTable GetCity(string companyid, string ConnectionString)
        {
            using (SqlStoredProcedure billsStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (billsStoredProc.Connection == null)
                    billsStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet DistributorsDataSet = new DataSet();
                billsStoredProc.ProcedureName = "Sp_GetCity";
                billsStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@compCode", companyid)
                    });
                billsStoredProc.Execute(DistributorsDataSet, "Teams");
                if (DistributorsDataSet.Tables.Count > 0)
                {
                    return DistributorsDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }

        public static DataTable GetBrick(string companyid, string CityId, string ConnectionString)
        {
            using (SqlStoredProcedure billsStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (billsStoredProc.Connection == null)
                    billsStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet DistributorsDataSet = new DataSet();
                billsStoredProc.ProcedureName = "Sp_GetBrick";

                billsStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {

                            new SqlParameter("@compCode", companyid),
                            new SqlParameter("@CityId", CityId)
                     }
                );

                billsStoredProc.Execute(DistributorsDataSet, "Teams");
                if (DistributorsDataSet.Tables.Count > 0)
                {
                    return DistributorsDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        }

        public static DataTable GetEmployeeType(string companyid, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetEmployeeType";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@compCode", companyid)
                    });
                GeneralStoredProc.Execute(GeneralDataSet, "EmployeeType");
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
        
        public static DataTable GetFiscalYearApproval(string companyid, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetFiscalYearReport";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@compCode", companyid)
                    });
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
        public static DataTable GetFiscalYearReport(string companyid, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetFiscalYearReport";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@compCode", companyid)
                    });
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

        public static DataTable GetFiscalYear(string companyid, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetFiscalYear";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@compCode", companyid)
                    });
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
        public static DataTable GetDistributorType(string companyid,string TeamId, string ConnectionString)
        {
            using (SqlStoredProcedure SPOEmployeesStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (SPOEmployeesStoredProc.Connection == null)
                    SPOEmployeesStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                SPOEmployeesStoredProc.ProcedureName = "Sp_PharmaCRM_GetDistributorType";
                SPOEmployeesStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@TeamId", TeamId)
                    });
                SPOEmployeesStoredProc.Execute(GeneralDataSet, "Designation");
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



        public static DataTable GetDesignation(string companyid, string EmployeeTypeCode, string FiscalYearcode, string TeamId, string ConnectionString)
        {
            using (SqlStoredProcedure SPOEmployeesStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (SPOEmployeesStoredProc.Connection == null)
                    SPOEmployeesStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                SPOEmployeesStoredProc.ProcedureName = "Sp_PharmaCRM_GetEmployeeDesignation";
                SPOEmployeesStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
              new SqlParameter("@EmployeeTypeCode", EmployeeTypeCode),
              new SqlParameter("@FiscalYearcode", FiscalYearcode),
              new SqlParameter("@TeamId", TeamId),
                    });
                SPOEmployeesStoredProc.Execute(GeneralDataSet, "Designation");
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

        public static DataTable GetCityExpensePolicy(string companyid,int provinceId, string ConnectionString)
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


        public static DataTable GetEmployees(string companyid, int Type, string TeamId, string Empid, string ConnectionString)
        {
            using (SqlStoredProcedure SPOEmployeesStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (SPOEmployeesStoredProc.Connection == null)
                    SPOEmployeesStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet EmployeesDataSet = new DataSet();
                SPOEmployeesStoredProc.ProcedureName = "Sp_PharmaCRM_GetEmployees";
                SPOEmployeesStoredProc.AddParameterRange(
                    new SqlParameter[] {new SqlParameter("@companyid", companyid),
                    new SqlParameter("@Type", Type),
                    new SqlParameter("@TeamId", TeamId),
                    new SqlParameter("@Empid", Empid)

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
        public static DataTable GetMonthAgainstFiscalYear(string compCode, string SelectedFiscalYear, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetMonthAgainstFiscalYear";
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
