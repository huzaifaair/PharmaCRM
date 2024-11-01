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
        } //GET FISCAL YEAR REPORT END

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
        } //GET TEAM REPORT END  

        public static DataTable GetRegionReport(string companyid, string teamId, string UserRole, string EntUserEmpID, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetTeamsRegions_Rpt";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                        new SqlParameter("@compCode", companyid),
                        new SqlParameter("@TeamId", teamId),
                        new SqlParameter("@LoginRole", UserRole),
                        new SqlParameter("@LoginUserEmpId", EntUserEmpID)
                    }
                    );


                GeneralStoredProc.Execute(GeneralDataSet, "Regions");

                if (GeneralDataSet.Tables.Count > 0)
                {
                    return GeneralDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        } //GET REGION REPORT END 


        public static DataTable GetDistrictReport(string companyid, string teamId,string regionId, string UserRole, string EntUserEmpID, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetTeamsDistricts_Rpt";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                        new SqlParameter("@compCode", companyid),
                        new SqlParameter("@TeamId", teamId),
                        new SqlParameter("@RegionId", regionId),
                        new SqlParameter("@LoginRole", UserRole),
                        new SqlParameter("@LoginUserEmpId", EntUserEmpID)
                    }
                    );


                GeneralStoredProc.Execute(GeneralDataSet, "Districts");

                if (GeneralDataSet.Tables.Count > 0)
                {
                    return GeneralDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        } //GET REGION REPORT END 


        public static DataTable GetTerritoryReport(string companyid, string teamId, string regionId, string districtId, string UserRole, string EntUserEmpID, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetTeamsTerritories_Rpt";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                        new SqlParameter("@compCode", companyid),
                        new SqlParameter("@TeamId", teamId),
                        new SqlParameter("@RegionId", regionId),
                        new SqlParameter("@DistrictId", districtId),
                        new SqlParameter("@LoginRole", UserRole),
                        new SqlParameter("@LoginUserEmpId", EntUserEmpID)
                    }
                    );


                GeneralStoredProc.Execute(GeneralDataSet, "Territories");

                if (GeneralDataSet.Tables.Count > 0)
                {
                    return GeneralDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        } //GET TERITTORY REPORT END 


        public static DataTable GetCitiesReport(string companyid, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetCities_Rpt";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                        new SqlParameter("@compcode", companyid)
                    }
                    );


                GeneralStoredProc.Execute(GeneralDataSet, "Cities");

                if (GeneralDataSet.Tables.Count > 0)
                {
                    return GeneralDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        } //GET TERITTORY REPORT END 

        public static DataTable GetDistributorReport(string companyid,string distributorType, string ConnectionString)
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
                        new SqlParameter("@compcode", companyid),
                        new SqlParameter("@distributorType", distributorType),
                    }
                    );


                GeneralStoredProc.Execute(GeneralDataSet, "Distributor");

                if (GeneralDataSet.Tables.Count > 0)
                {
                    return GeneralDataSet.Tables[0];
                }
                else
                {
                    return null;
                }
            }
        } //GETDISTRIBUTOR REPORT END GetDistributorBrick


        public static DataTable GetdistributorBrickReport(string Compcode, string distributorType, string distributorId, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetDistributorBricks_Rpt";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                        new SqlParameter("@compcode", Compcode),
                        new SqlParameter("@distributortype",distributorType),
                        new SqlParameter("@distributorid", distributorId),
                    }
                    );


                GeneralStoredProc.Execute(GeneralDataSet, "Brick Data");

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

        public static DataTable GetdistributorCustomerReport(string companyid, string distributorType, string distributorId, string brickId, string ConnectionString)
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
                        new SqlParameter("@compcode", companyid),
                        new SqlParameter("@distributortype",distributorType),
                        new SqlParameter("@distributorid", distributorId),
                        new SqlParameter("@brickId",brickId)
                    }
                    );


                GeneralStoredProc.Execute(GeneralDataSet, "CustomerData");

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

        public static DataTable GetCompanyReport(string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetProductCompanies_Rpt";
                //GeneralStoredProc.AddParameterRange(
                //    new SqlParameter[]
                //    {
                //        new SqlParameter("@compcode", companyid),
                //    }
                //    );


                GeneralStoredProc.Execute(GeneralDataSet, "BrandData");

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

        public static DataTable GetBrandGroupReport(string companyid, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetBrandGroups_Rpt";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                        new SqlParameter("@compcode", companyid),
                    }
                    );


                GeneralStoredProc.Execute(GeneralDataSet, "BrandGroupData");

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

        public static DataTable GetBrandReport(string companyid, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetBrands_Rpt";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                        new SqlParameter("@compcode", companyid),
                    }
                    );


                GeneralStoredProc.Execute(GeneralDataSet, "BrandData");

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

        public static DataTable GetProductReport(string companyid, string brandId, string brandGroupId, string teamIds, string ConnectionString)
        {
            using (SqlStoredProcedure GeneralStoredProc = new SqlStoredProcedure(ConnectionString))
            {
                if (GeneralStoredProc.Connection == null)
                    GeneralStoredProc.Connection = new SqlConnection(ConnectionString);

                DataSet GeneralDataSet = new DataSet();
                GeneralStoredProc.ProcedureName = "Sp_GetBrandAndGroupWiseProduct_Rpt";
                GeneralStoredProc.AddParameterRange(
                    new SqlParameter[]
                    {
                        new SqlParameter("@compcode", companyid),
                        new SqlParameter("@BrandId", brandId),
                        new SqlParameter("@BrandGroupId", brandGroupId),
                        new SqlParameter("@TeamIDs", teamIds),
                    }
                    );


                GeneralStoredProc.Execute(GeneralDataSet, "ProductData");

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



        public class FiscalYearModel
        {
            public string? FiscalYear { get; set; }
            public string? FiscalYearId { get; set; }

        }
        public class TeamModel
        {
            public string? id { get; set; }
            public string? itemName { get; set; }

        }

        public class RegionModel
        {
            public string? id { get; set; }
            public string? itemName { get; set; }

        }

        public class DistrictModel
        {
            public string? id { get; set; }
            public string? itemName { get; set; }

        }

        public class TerritoryModel
        {
            public string? id { get; set; }
            public string? itemName { get; set; }

        }

        public class CitiesModel
        {
            public string? id { get; set; }
            public string? itemName { get; set; }

        }

        public class DistributorModel
        {
            public string? id { get; set; }
            public string? itemName { get; set; }

        }
        public class DistributorBrickModel
        {

            public string? id { get; set; }
            public string? itemName { get; set; }


        }
        public class DistributorCustomerModel
        {

            public string? id { get; set; }
            public string? itemName { get; set; }


        }

        public class CompanyModel
        {

            public string? CompCode { get; set; }
            public string? CompanyName { get; set; }


        }

        public class BrandGroupModel
        {

            public string? id { get; set; }
            public string? itemName { get; set; }


        }

        public class BrandModel
        {

            public string? id { get; set; }
            public string? itemName { get; set; }


        }

        public class ProductModel
        {

            public string? id { get; set; }
            public string? itemName { get; set; }


        }



    }
}

