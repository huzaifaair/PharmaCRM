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
using CRM_V5_API.Models.DAS;
using Npgsql;

namespace CRM_V5_API.Models.Modules.Master
{
    public class SalesAnalysisComponent
    {



        public static DataTable GetFiscalYearReport(string companyid, string connectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                using (NpgsqlCommand command = new NpgsqlCommand("Sp_GetYear_Rpt", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@compcode", companyid);

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                    {
                        DataSet dataSet = new DataSet();
                        adapter.Fill(dataSet, "FiscalYear");

                        if (dataSet.Tables.Count > 0)
                        {
                            return dataSet.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        public static DataTable GetTeamReport(string companyid, string userRole, string entUserEmpID, string connectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                using (NpgsqlCommand command = new NpgsqlCommand("Sp_GetTeams_Rpt", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@compCode", companyid);
                    command.Parameters.AddWithValue("@LoginRole", userRole);
                    command.Parameters.AddWithValue("@LoginUserEmpId", entUserEmpID);

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                    {
                        DataSet dataSet = new DataSet();
                        adapter.Fill(dataSet, "Teams");

                        if (dataSet.Tables.Count > 0)
                        {
                            return dataSet.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        public static DataTable GetRegionReport(string companyid, string teamId, string userRole, string entUserEmpID, string connectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                using (NpgsqlCommand command = new NpgsqlCommand("Sp_GetTeamsRegions_Rpt", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@compCode", companyid);
                    command.Parameters.AddWithValue("@TeamId", teamId);
                    command.Parameters.AddWithValue("@LoginRole", userRole);
                    command.Parameters.AddWithValue("@LoginUserEmpId", entUserEmpID);

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                    {
                        DataSet dataSet = new DataSet();
                        adapter.Fill(dataSet, "Regions");

                        if (dataSet.Tables.Count > 0)
                        {
                            return dataSet.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        public static DataTable GetDistrictReport(string companyid, string teamId, string regionId, string userRole, string entUserEmpID, string connectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                using (NpgsqlCommand command = new NpgsqlCommand("Sp_GetTeamsDistricts_Rpt", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@compCode", companyid);
                    command.Parameters.AddWithValue("@TeamId", teamId);
                    command.Parameters.AddWithValue("@RegionId", regionId);
                    command.Parameters.AddWithValue("@LoginRole", userRole);
                    command.Parameters.AddWithValue("@LoginUserEmpId", entUserEmpID);

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                    {
                        DataSet dataSet = new DataSet();
                        adapter.Fill(dataSet, "Districts");

                        if (dataSet.Tables.Count > 0)
                        {
                            return dataSet.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        public static DataTable GetTerritoryReport(string companyid, string teamId, string regionId, string districtId, string userRole, string entUserEmpID, string connectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                using (NpgsqlCommand command = new NpgsqlCommand("Sp_GetTeamsTerritories_Rpt", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@compCode", companyid);
                    command.Parameters.AddWithValue("@TeamId", teamId);
                    command.Parameters.AddWithValue("@RegionId", regionId);
                    command.Parameters.AddWithValue("@DistrictId", districtId);
                    command.Parameters.AddWithValue("@LoginRole", userRole);
                    command.Parameters.AddWithValue("@LoginUserEmpId", entUserEmpID);

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                    {
                        DataSet dataSet = new DataSet();
                        adapter.Fill(dataSet, "Territories");

                        if (dataSet.Tables.Count > 0)
                        {
                            return dataSet.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        public static DataTable GetCitiesReport(string companyid, string connectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                using (NpgsqlCommand command = new NpgsqlCommand("Sp_GetCities_Rpt", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@compcode", companyid);

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                    {
                        DataSet dataSet = new DataSet();
                        adapter.Fill(dataSet, "Cities");

                        if (dataSet.Tables.Count > 0)
                        {
                            return dataSet.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        public static DataTable GetDistributorReport(string companyid, string distributorType, string connectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                using (NpgsqlCommand command = new NpgsqlCommand("Sp_GetDistributor_Rpt", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@compcode", companyid);
                    command.Parameters.AddWithValue("@distributorType", distributorType);

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                    {
                        DataSet dataSet = new DataSet();
                        adapter.Fill(dataSet, "Distributor");

                        if (dataSet.Tables.Count > 0)
                        {
                            return dataSet.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        // 1. Get Distributor Brick Report (Already migrated above)
        public static DataTable GetDistributorBrickReport(string compcode, string distributorType, string distributorId, string connectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                using (NpgsqlCommand command = new NpgsqlCommand("Sp_GetDistributorBricks_Rpt", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@compcode", compcode);
                    command.Parameters.AddWithValue("@distributortype", distributorType);
                    command.Parameters.AddWithValue("@distributorid", distributorId);

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                    {
                        DataSet dataSet = new DataSet();
                        adapter.Fill(dataSet, "Brick Data");

                        if (dataSet.Tables.Count > 0)
                        {
                            return dataSet.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        // 2. Get Distributor Customer Report
        public static DataTable GetdistributorCustomerReport(string companyid, string distributorType, string distributorId, string brickId, string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (NpgsqlCommand command = new NpgsqlCommand("Sp_GetDistributorCustomer_Rpt", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@compcode", companyid);
                    command.Parameters.AddWithValue("@distributortype", distributorType);
                    command.Parameters.AddWithValue("@distributorid", distributorId);
                    command.Parameters.AddWithValue("@brickId", brickId);

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                    {
                        DataSet dataSet = new DataSet();
                        adapter.Fill(dataSet, "CustomerData");

                        if (dataSet.Tables.Count > 0)
                        {
                            return dataSet.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        // 3. Get Company Report
        public static DataTable GetCompanyReport(string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (NpgsqlCommand command = new NpgsqlCommand("Sp_GetProductCompanies_Rpt", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                    {
                        DataSet dataSet = new DataSet();
                        adapter.Fill(dataSet, "BrandData");

                        if (dataSet.Tables.Count > 0)
                        {
                            return dataSet.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        // 4. Get Brand Group Report
        public static DataTable GetBrandGroupReport(string companyid, string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (NpgsqlCommand command = new NpgsqlCommand("Sp_GetBrandGroups_Rpt", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@compcode", companyid);

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                    {
                        DataSet dataSet = new DataSet();
                        adapter.Fill(dataSet, "BrandGroupData");

                        if (dataSet.Tables.Count > 0)
                        {
                            return dataSet.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        // 5. Get Brand Report
        public static DataTable GetBrandReport(string companyid, string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (NpgsqlCommand command = new NpgsqlCommand("Sp_GetBrands_Rpt", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@compcode", companyid);

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                    {
                        DataSet dataSet = new DataSet();
                        adapter.Fill(dataSet, "BrandData");

                        if (dataSet.Tables.Count > 0)
                        {
                            return dataSet.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        // 6. Get Product Report
        public static DataTable GetProductReport(string companyid, string brandId, string brandGroupId, string teamIds, string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (NpgsqlCommand command = new NpgsqlCommand("Sp_GetBrandAndGroupWiseProduct_Rpt", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@compcode", companyid);
                    command.Parameters.AddWithValue("@BrandId", brandId);
                    command.Parameters.AddWithValue("@BrandGroupId", brandGroupId);
                    command.Parameters.AddWithValue("@TeamIDs", teamIds);

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                    {
                        DataSet dataSet = new DataSet();
                        adapter.Fill(dataSet, "ProductData");

                        if (dataSet.Tables.Count > 0)
                        {
                            return dataSet.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        // 7. Get Weekly Sales Report
        public static DataTable GetWeeklySales(DateTime DateFrom, DateTime DateTo, string TeamsId, string RegionsId, string DistrictsId, string TerritoriesId, string CityId, string DistributorType, string DistributorId, string BricksId, string CustomersId, string ProductCompany, string BrandGroupsId, string BrandsId, string ProductsId, string GroupFirst, string GroupSecond, string GroupThird, string GroupForth, string SalesRepresentation, string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (NpgsqlCommand command = new NpgsqlCommand("Sp_SalesAnalysisMonthly_Rpt", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@DateFrom", DateFrom.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@DateTo", DateTo.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@TeamsId", TeamsId);
                    command.Parameters.AddWithValue("@RegionsId", RegionsId);
                    command.Parameters.AddWithValue("@DistrictsId", DistrictsId);
                    command.Parameters.AddWithValue("@TerritoriesId", TerritoriesId);
                    command.Parameters.AddWithValue("@CityId", CityId);
                    command.Parameters.AddWithValue("@DistributorType", DistributorType);
                    command.Parameters.AddWithValue("@DistributorId", DistributorId);
                    command.Parameters.AddWithValue("@BricksId", BricksId);
                    command.Parameters.AddWithValue("@CustomersId", CustomersId);
                    command.Parameters.AddWithValue("@ProductCompany", ProductCompany);
                    command.Parameters.AddWithValue("@BrandGroupsId", BrandGroupsId);
                    command.Parameters.AddWithValue("@BrandsId", BrandsId);
                    command.Parameters.AddWithValue("@ProductsId", ProductsId);
                    command.Parameters.AddWithValue("@GroupFirst", GroupFirst);
                    command.Parameters.AddWithValue("@GroupSecond", GroupSecond);
                    command.Parameters.AddWithValue("@GroupThird", GroupThird);
                    command.Parameters.AddWithValue("@GroupForth", GroupForth);
                    command.Parameters.AddWithValue("@SalesRepresentation", SalesRepresentation);

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                    {
                        DataSet dataSet = new DataSet();
                        adapter.Fill(dataSet, "SalesAnalysis");

                        if (dataSet.Tables.Count > 0)
                        {
                            return dataSet.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        // 8. Get Product Pairing Report
        public static DataTable GetProductPairing(string companyid, string ConnectionString)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(ConnectionString))
            {
                connection.Open();
                using (NpgsqlCommand command = new NpgsqlCommand("Sp_ProductPairing_Rpt", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@companyid", companyid);

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(command))
                    {
                        DataSet dataSet = new DataSet();
                        adapter.Fill(dataSet, "ProductPairing");

                        if (dataSet.Tables.Count > 0)
                        {
                            return dataSet.Tables[0];
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        public class ExcelReportServicesproductpairing
        {
            public static byte[] GenerateExcelproductpairingReports(DataTable TerritoryDT, string companyName, string EntUser, string EntTerm)
            {
                System.Data.DataTable table = TerritoryDT;

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using (var pck = new ExcelPackage())
                {
                    ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Report");

                    AddDetailDataProductPairing(ws, table, 5, companyName, EntUser, EntTerm);
                   // GeneralizeExcelReportComponent.AddDetailDataWithHeaderWithoutSharingAllocation(ws, table, 5, companyName, EntUser, EntTerm);

                    return pck.GetAsByteArray();
                }
            }

        }

        public class ExcelReportServicesForWeeklySales
        {
            public static byte[] GenerateExcelReports(DataTable incentiveProcessDataTableGrpupByTeam, string CompName, string UserID, string TermId,string GName)
            {
                string query = string.Empty;

                System.Data.DataTable tableGrpupByTeam = incentiveProcessDataTableGrpupByTeam;


                DataTable Groups = new DataTable();
                int StartRow = 1;
                int EndRowTeam = tableGrpupByTeam.Rows.Count;

                int StartColumn = 1;
                int startRew = 0;
                int EndColumnTeam = tableGrpupByTeam.Columns.Count;


                int currentRow = 0;
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using (var pck = new ExcelPackage())
                {
                    ExcelWorksheet ws2 = pck.Workbook.Worksheets.Add("Group by " + GName  + "");



                    DataTable dtReportDataTeam = incentiveProcessDataTableGrpupByTeam;
                    dtReportDataTeam = ManipulateReportColsAndAddNetTotalTeam(dtReportDataTeam, GName);




                    AddDetailDataGrpupByTeamWithHeader(ws2, dtReportDataTeam, 5, CompName, "", "", "", UserID, TermId,GName);



                    return pck.GetAsByteArray();
                }
            }
        }


        public class ExcelReportServicesWith2Groups
        {
            public static byte[] GenerateExcelReports(DataTable incentiveProcessDataTableGrpupByTeamRole, string CompName, string UserID, string TermId, string GName, string GName2)
            {
                string query = string.Empty;

                System.Data.DataTable tableGrpupByTeamRole = incentiveProcessDataTableGrpupByTeamRole;


                DataTable Groups = new DataTable();
                int StartRow = 1;
                int EndRowTeamRole = tableGrpupByTeamRole.Rows.Count;

                int StartColumn = 1;
                int startRew = 0;
                int EndColumnTeamRole = tableGrpupByTeamRole.Columns.Count;


                int currentRow = 0;
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using (var pck = new ExcelPackage())
                {
                    ExcelWorksheet ws1 = pck.Workbook.Worksheets.Add("Group by " + GName + " " + GName2  + " ");



                    DataTable dtReportDataTeamRole = incentiveProcessDataTableGrpupByTeamRole;
                    dtReportDataTeamRole = ManipulateReportColsAndAddNetTotalTeamRole(dtReportDataTeamRole,GName,GName2 );



                    AddDetailDataGrpupByTeamRoleWithHeader(ws1, dtReportDataTeamRole, 5, CompName, "", "", "", UserID, TermId,GName,GName2 );



                    return pck.GetAsByteArray();
                }
            }


        }

        public class ExcelReportServicesWith3Groups
        {
            public static byte[] GenerateExcelReports(DataTable incentiveProcessDataTableGrpupByTeamRole, string CompName, string UserID, string TermId, string GName, string GName2,string GName3)
            {
                string query = string.Empty;

                System.Data.DataTable tableGrpupByTeamRole = incentiveProcessDataTableGrpupByTeamRole;


                DataTable Groups = new DataTable();
                int StartRow = 1;
                int EndRowTeamRole = tableGrpupByTeamRole.Rows.Count;

                int StartColumn = 1;
                int startRew = 0;
                int EndColumnTeamRole = tableGrpupByTeamRole.Columns.Count;


                int currentRow = 0;
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using (var pck = new ExcelPackage())
                {
                    ExcelWorksheet ws1 = pck.Workbook.Worksheets.Add("Group by " + GName + " " + GName2 + " " + GName3 + " ");



                    DataTable dtReportDataTeamRole = incentiveProcessDataTableGrpupByTeamRole;
                    dtReportDataTeamRole = ManipulateReportColsAndAddNetTotalThreeGroup(dtReportDataTeamRole, GName, GName2,GName3);



                    AddDetailDataGrpupByThree(ws1, dtReportDataTeamRole, 5, CompName, "", "", "", UserID, TermId, GName, GName2,GName3 );



                    return pck.GetAsByteArray();
                }
            }


        }

        public class ExcelReportServicesWith4Groups
        {
            public static byte[] GenerateExcelReports(DataTable incentiveProcessDataTableGrpupByTeamRole, string CompName, string UserID, string TermId, string GName, string GName2, string GName3,string GName4)
            {
                string query = string.Empty;

                System.Data.DataTable tableGrpupByTeamRole = incentiveProcessDataTableGrpupByTeamRole;


                DataTable Groups = new DataTable();
                int StartRow = 1;
                int EndRowTeamRole = tableGrpupByTeamRole.Rows.Count;

                int StartColumn = 1;
                int startRew = 0;
                int EndColumnTeamRole = tableGrpupByTeamRole.Columns.Count;


                int currentRow = 0;
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using (var pck = new ExcelPackage())
                {
                    ExcelWorksheet ws1 = pck.Workbook.Worksheets.Add("Group by " + GName + " " + GName2 + " " + GName3 + " " + GName4 + " ");



                    DataTable dtReportDataTeamRole = incentiveProcessDataTableGrpupByTeamRole;
                    dtReportDataTeamRole = ManipulateReportColsAndAddNetTotalFourGroup(dtReportDataTeamRole, GName, GName2, GName3,GName4);



                    AddDetailDataGrpupByFour(ws1, dtReportDataTeamRole, 5, CompName, "", "", "", UserID, TermId, GName, GName2, GName3,GName4);



                    return pck.GetAsByteArray();
                }
            }


        }
        private static DataTable ManipulateReportColsAndAddNetTotalTeam(DataTable dtReportDataTeam,string GName)
        {

             
            DataTable resultTable = dtReportDataTeam.Clone();

            //return resultTable;

            var teamNames = dtReportDataTeam.AsEnumerable()
                                       .Select(row => row.Field<string>(GName))
                                       .Distinct();

            foreach (var teamName in teamNames)
            {

                var teamRows = dtReportDataTeam.AsEnumerable()
                                           .Where(row => row.Field<string>(GName) == teamName);


                foreach (var row in teamRows)
                {
                    resultTable.ImportRow(row);
                }


                //DataRow totalRow = resultTable.NewRow();
                //totalRow[GName] = " Total:";


                string[] suffixes = {
                    "Jan",
                    "Feb",
                    "Mar",
                    "Apr",
                    "May",
                    "Jun",
                    "Jul",
                    "Aug",
                    "Sep",
                    "Oct",
                    "Nov",
                    "Dec"
                };


                //foreach (DataColumn col in dtReportDataTeam.Columns)
                //{
                //    string colName = col.ColumnName;


                //    if (suffixes.Any(suffix => colName.StartsWith(suffix)))
                //    {
                //        totalRow[colName] = teamRows.Sum(row => row.Field<decimal>(colName));
                //    }
                //    else if (colName.Contains(" Achievement %"))
                //    {

                //        string targetColumnName = colName.Replace(" Achievement %", " Sales Target (Rs.)");
                //        string achievementColumnName = colName.Replace(" Achievement %", " Sales Achievement (Rs.)");


                //        if (dtReportDataTeam.Columns.Contains(targetColumnName) && dtReportDataTeam.Columns.Contains(achievementColumnName))
                //        {
                //            decimal totalSalesAchievement = teamRows.Sum(row => row.Field<decimal>(achievementColumnName));
                //            decimal totalSalesTarget = teamRows.Sum(row => row.Field<decimal>(targetColumnName));
                //            totalRow[colName] = totalSalesTarget != 0 ? (totalSalesAchievement / totalSalesTarget) * 100 : 0;
                //        }
                //    }
                //}


                //resultTable.Rows.Add(totalRow);
            }


            return resultTable;
        }


        private static DataTable ManipulateReportColsAndAddNetTotalTeamRole(DataTable dtReportDataTeamRole,string GName,string GName2)
        {

            DataTable resultTable = dtReportDataTeamRole.Clone();


            var teamNames = dtReportDataTeamRole.AsEnumerable()
                                        .Select(row => row.Field<string>(GName ))
                                        .Distinct();

            foreach (var teamName in teamNames)
            {

                var teamRows = dtReportDataTeamRole.AsEnumerable()
                                           .Where(row => row.Field<string>(GName ) == teamName);


                foreach (var row in teamRows)
                {
                    resultTable.ImportRow(row);
                }


                //DataRow totalRow = resultTable.NewRow();
                //totalRow[GName ] = " Total:";


                string[] suffixes = {
                    "Jan",
                    "Feb",
                    "Mar",
                    "Apr",
                    "May",
                    "Jun",
                    "Jul",
                    "Aug",
                    "Sep",
                    "Oct",
                    "Nov",
                    "Dec"
                };


                //foreach (DataColumn col in dtReportDataTeamRole.Columns)
                //{
                //    string colName = col.ColumnName;


                //    if (suffixes.Any(suffix => colName.StartsWith(suffix)))
                //    {
                //        totalRow[colName] = teamRows.Sum(row => row.Field<decimal>(colName));
                //    }
                //    else if (colName.Contains(" Achievement %"))
                //    {

                //        string targetColumnName = colName.Replace(" Achievement %", " Sales Target (Rs.)");
                //        string achievementColumnName = colName.Replace(" Achievement %", " Sales Achievement (Rs.)");


                //        if (dtReportDataTeamRole.Columns.Contains(targetColumnName) && dtReportDataTeamRole.Columns.Contains(achievementColumnName))
                //        {
                //            decimal totalSalesAchievement = teamRows.Sum(row => row.Field<decimal>(achievementColumnName));
                //            decimal totalSalesTarget = teamRows.Sum(row => row.Field<decimal>(targetColumnName));
                //            totalRow[colName] = totalSalesTarget != 0 ? (totalSalesAchievement / totalSalesTarget) * 100 : 0;
                //        }
                //    }
                //}


                //resultTable.Rows.Add(totalRow);
            }

            return resultTable;
        }

        private static DataTable ManipulateReportColsAndAddNetTotalThreeGroup(DataTable dtReportDataTeamRole, string GName, string GName2,string GName3)
        {

            DataTable resultTable = dtReportDataTeamRole.Clone();


            var teamNames = dtReportDataTeamRole.AsEnumerable()
                                        .Select(row => row.Field<string>(GName))
                                        .Distinct();

            foreach (var teamName in teamNames)
            {

                var teamRows = dtReportDataTeamRole.AsEnumerable()
                                           .Where(row => row.Field<string>(GName) == teamName);


                foreach (var row in teamRows)
                {
                    resultTable.ImportRow(row);
                }


                //DataRow totalRow = resultTable.NewRow();
                //totalRow[GName] = " Total:";


                string[] suffixes = {
                    "Jan",
                    "Feb",
                    "Mar",
                    "Apr",
                    "May",
                    "Jun",
                    "Jul",
                    "Aug",
                    "Sep",
                    "Oct",
                    "Nov",
                    "Dec"
                };


                //foreach (DataColumn col in dtReportDataTeamRole.Columns)
                //{
                //    string colName = col.ColumnName;


                //    if (suffixes.Any(suffix => colName.StartsWith(suffix)))
                //    {
                //        totalRow[colName] = teamRows.Sum(row => row.Field<decimal>(colName));
                //    }
                //    else if (colName.Contains(" Achievement %"))
                //    {

                //        string targetColumnName = colName.Replace(" Achievement %", " Sales Target (Rs.)");
                //        string achievementColumnName = colName.Replace(" Achievement %", " Sales Achievement (Rs.)");


                //        if (dtReportDataTeamRole.Columns.Contains(targetColumnName) && dtReportDataTeamRole.Columns.Contains(achievementColumnName))
                //        {
                //            decimal totalSalesAchievement = teamRows.Sum(row => row.Field<decimal>(achievementColumnName));
                //            decimal totalSalesTarget = teamRows.Sum(row => row.Field<decimal>(targetColumnName));
                //            totalRow[colName] = totalSalesTarget != 0 ? (totalSalesAchievement / totalSalesTarget) * 100 : 0;
                //        }
                //    }
                //}


                //resultTable.Rows.Add(totalRow);
            }

            return resultTable;
        }

        private static DataTable ManipulateReportColsAndAddNetTotalFourGroup(DataTable dtReportDataTeamRole, string GName, string GName2, string GName3,string GName4)
        {

            DataTable resultTable = dtReportDataTeamRole.Clone();


            var teamNames = dtReportDataTeamRole.AsEnumerable()
                                        .Select(row => row.Field<string>(GName))
                                        .Distinct();

            foreach (var teamName in teamNames)
            {

                var teamRows = dtReportDataTeamRole.AsEnumerable()
                                           .Where(row => row.Field<string>(GName) == teamName);


                foreach (var row in teamRows)
                {
                    resultTable.ImportRow(row);
                }


                //DataRow totalRow = resultTable.NewRow();
                //totalRow[GName] = " Total:";


                string[] suffixes = {
                    "Jan",
                    "Feb",
                    "Mar",
                    "Apr",
                    "May",
                    "Jun",
                    "Jul",
                    "Aug",
                    "Sep",
                    "Oct",
                    "Nov",
                    "Dec"
                };


                //foreach (DataColumn col in dtReportDataTeamRole.Columns)
                //{
                //    string colName = col.ColumnName;


                //    if (suffixes.Any(suffix => colName.StartsWith(suffix)))
                //    {
                //        totalRow[colName] = teamRows.Sum(row => row.Field<decimal>(colName));
                //    }
                //    else if (colName.Contains(" Achievement %"))
                //    {

                //        string targetColumnName = colName.Replace(" Achievement %", " Sales Target (Rs.)");
                //        string achievementColumnName = colName.Replace(" Achievement %", " Sales Achievement (Rs.)");


                //        if (dtReportDataTeamRole.Columns.Contains(targetColumnName) && dtReportDataTeamRole.Columns.Contains(achievementColumnName))
                //        {
                //            decimal totalSalesAchievement = teamRows.Sum(row => row.Field<decimal>(achievementColumnName));
                //            decimal totalSalesTarget = teamRows.Sum(row => row.Field<decimal>(targetColumnName));
                //            totalRow[colName] = totalSalesTarget != 0 ? (totalSalesAchievement / totalSalesTarget) * 100 : 0;
                //        }
                //    }
                //}


                //resultTable.Rows.Add(totalRow);
            }

            return resultTable;
        }

        public static void AddDetailDataProductPairing(ExcelWorksheet worksheet, DataTable TerritoryDT, int dtheaderRowCount, string companyName, string EntUser, string EntTerm)
        {
            int headerRowCount = dtheaderRowCount;

            worksheet.Cells["A1"].Value = "Company Name";
            worksheet.Cells["B1"].Value = companyName;
            worksheet.Cells["A2"].Value = "Report Name";
            worksheet.Cells["B2"].Value = "Product Pairing";
            worksheet.Cells["C1"].Value = "UserID";
            worksheet.Cells["D1"].Value = EntUser;
            worksheet.Cells["C2"].Value = "Terminal";
            worksheet.Cells["D2"].Value = EntTerm;
            worksheet.Cells["C3"].Value = "Print Date:";
            worksheet.Cells["D3"].Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

            ExcelReportStylev3.ReportLabel(worksheet, 1, 1, 1, 1);
            ExcelReportStylev3.ReportLabel(worksheet, 2, 1, 2, 1);
            ExcelReportStylev3.ReportLabel(worksheet, 3, 1, 3, 1);
            ExcelReportStylev3.ReportLabel(worksheet, 4, 1, 4, 1);
            ExcelReportStylev3.ReportLabel(worksheet, 1, 6, 1, 6);
            ExcelReportStylev3.ReportLabel(worksheet, 2, 6, 2, 6);
            ExcelReportStylev3.ReportLabel(worksheet, 3, 6, 3, 6);

            ExcelReportStylev3.ReportValue(worksheet, 1, 2, 1, 2);
            ExcelReportStylev3.ReportValue(worksheet, 2, 2, 2, 2);
            ExcelReportStylev3.ReportValue(worksheet, 3, 2, 3, 2);
            ExcelReportStylev3.ReportValue(worksheet, 4, 2, 4, 2);
            ExcelReportStylev3.ReportValue(worksheet, 1, 7, 1, 7);
            ExcelReportStylev3.ReportValue(worksheet, 2, 7, 2, 7);
            ExcelReportStylev3.ReportValue(worksheet, 3, 7, 3, 7);

            int dataStartRow = headerRowCount + 1;

            using (ExcelRange rng = worksheet.Cells[4 + 1, 1, dataStartRow + TerritoryDT.Rows.Count - 1, TerritoryDT.Columns.Count])
            {
                rng.Style.Numberformat.Format = "#,##0.00";
            }

            DataTable dtReportData = TerritoryDT;
            int headerRowPosition = dtheaderRowCount + 3;
            int freezeColumnPosition = 9;

            ExcelReportStylev3.ReportHeaderPanelBackground(worksheet, 1, 1, dtheaderRowCount, TerritoryDT.Columns.Count);
            ExcelReportStylev3.ReportDataHeader(worksheet, dtheaderRowCount + 2, 1, dtheaderRowCount + 2, TerritoryDT.Columns.Count);
            worksheet.View.FreezePanes(headerRowPosition + 1, freezeColumnPosition);
            ExcelReportStylev3.ReportData(worksheet, dtheaderRowCount + 3, 1, dtheaderRowCount + 3 + dtReportData.Rows.Count, TerritoryDT.Columns.Count);

            int colPos = 1;
            worksheet.Cells[dtheaderRowCount + 2, colPos, dtheaderRowCount + 2, TerritoryDT.Columns.Count].AutoFilter = true;

            for (int i = 0; i < TerritoryDT.Columns.Count; i++)
            {
                string columnName = TerritoryDT.Columns[i].ColumnName;

                if (columnName == "CountBrickID")
                {
                    continue;
                }

                worksheet.Cells[dtheaderRowCount + 2, colPos].Value = columnName;
                colPos++;
            }
            for (int i = 1; i <= TerritoryDT.Columns.Count; i++)
            {
                worksheet.Column(i).Width = 20;
            }
            worksheet.Cells[dtheaderRowCount + 3, 1].LoadFromDataTable(TerritoryDT, false); // Bulk load data

            //worksheet.View.ShowGridLines = false;

            using (ExcelRange rng = worksheet.Cells[dtheaderRowCount + 3, 1, dtheaderRowCount + TerritoryDT.Rows.Count, TerritoryDT.Columns.Count])
            {
                rng.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            }

        }


        public static class ExcelReportStylev3
        {


            public static void ReportHeaderPanelBackground(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(211, 211, 211));
                    rng.Style.Font.Size = 8;
                }
            }

            public static void ReportLabel(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = false;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                }
            }

            public static void ReportValue(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = true;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                }
            }

            public static void ReportDataHeader(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = true;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.WrapText = true;
                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                    rng.Style.Font.Color.SetColor(Color.White);
                }

            }


            public static void ReportData(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {
                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = false;
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                }


            }

        }


        public static void AddDetailDataGrpupByTeamWithHeader(ExcelWorksheet worksheet2, DataTable dtReportDataTeam, int dtheaderRowCount, string companyName, string SelectedMonth, string SelectedFiscalYear, string SelectedRoleName, string EntUser, string EntTerm,string GName)
        {

            var excludedColumns = new List<string> { GName  };

            var uniqueMonths = dtReportDataTeam.Columns.Cast<DataColumn>()
                .Where(c => !excludedColumns.Contains(c.ColumnName))
                .Select(c => new
                {
                    Month = c.ColumnName.Length >= 7 ? c.ColumnName.Substring(0, 7) : "",
                    FullDate = c.ColumnName.Length >= 7 && DateTime.TryParseExact(c.ColumnName.Substring(0, 7), "MM-yyyy", null, System.Globalization.DateTimeStyles.None, out var dt) ? dt.ToString("MMM-yyyy") : "",
                    Index = c.Ordinal
                })
                .GroupBy(x => x.Month)
                .Select(g => new { Month = g.Key, FullMonth = g.First().FullDate, StartIndex = g.First().Index, EndIndex = g.Last().Index })
                .ToList();

            int headerRowCount = 1;

            worksheet2.Cells["A1"].Value = "Company Name";
            worksheet2.Cells["B1"].Value = companyName;
            worksheet2.Cells["D1"].Value = "UserID";
            worksheet2.Cells["E1"].Value = EntUser;
            worksheet2.Cells["D2"].Value = "Terminal";
            worksheet2.Cells["E2"].Value = EntTerm;
            worksheet2.Cells["D3"].Value = "Print Date:";
            worksheet2.Cells["E3"].Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm");


            ExcelReportStylev4.ReportLabel(worksheet2, 1, 1, 1, 1);
            ExcelReportStylev4.ReportLabel(worksheet2, 2, 1, 2, 1);
            ExcelReportStylev4.ReportLabel(worksheet2, 3, 1, 3, 1);
            ExcelReportStylev4.ReportLabel(worksheet2, 4, 1, 4, 1);
            ExcelReportStylev4.ReportLabel(worksheet2, 1, 7, 1, 7);
            ExcelReportStylev4.ReportLabel(worksheet2, 2, 7, 2, 7);
            ExcelReportStylev4.ReportLabel(worksheet2, 3, 7, 3, 7);


            ExcelReportStylev4.ReportValue(worksheet2, 1, 2, 1, 2);
            ExcelReportStylev4.ReportValue(worksheet2, 2, 2, 2, 2);
            ExcelReportStylev4.ReportValue(worksheet2, 3, 2, 3, 2);
            ExcelReportStylev4.ReportValue(worksheet2, 4, 2, 4, 2);
            ExcelReportStylev4.ReportValue(worksheet2, 1, 7, 1, 7);
            ExcelReportStylev4.ReportValue(worksheet2, 2, 7, 2, 7);
            ExcelReportStylev4.ReportValue(worksheet2, 3, 7, 3, 7);

            int dataStartRow = headerRowCount + 1;


            foreach (var month in uniqueMonths)
            {
                if (!string.IsNullOrEmpty(month.FullMonth))
                {

                    worksheet2.Cells[6, month.StartIndex + 1, 6, month.EndIndex + 1].Merge = true;
                    worksheet2.Cells[6, month.StartIndex + 1].Value = month.FullMonth;
                    worksheet2.Cells[6, month.StartIndex + 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet2.Cells[6, month.StartIndex + 1].Style.Font.Bold = true;
                    worksheet2.Cells[6, month.StartIndex + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.None;
                    worksheet2.Cells[6, month.StartIndex + 1].Style.Font.Color.SetColor(Color.Black);


                    using (ExcelRange rng = worksheet2.Cells[6, month.StartIndex + 1, 6, month.EndIndex + 1])
                    {
                        rng.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    }
                }
            }


            using (ExcelRange rng = worksheet2.Cells[headerRowCount + 1, 1, dataStartRow + dtReportDataTeam.Rows.Count, dtReportDataTeam.Columns.Count])
            {
                rng.Style.Numberformat.Format = "#,##0.00";


            }

            //DataTable dtHeader = GetReportHeader(worksheet2);
            DataTable dtReportData = dtReportDataTeam;
            int headerRowPosition = dtheaderRowCount + 2;
            int freezeColumnPosition = 7;
            ExcelReportStylev4.ReportHeaderPanelBackground(worksheet2, 1, 1, dtheaderRowCount, dtReportDataTeam.Columns.Count);
            ExcelReportStylev4.ReportDataHeader(worksheet2, dtheaderRowCount + 2, 1, dtheaderRowCount + 2, dtReportDataTeam.Columns.Count); // Editing
            worksheet2.View.FreezePanes(headerRowPosition + 1, freezeColumnPosition);
            ExcelReportStylev4.ReportData(worksheet2, dtheaderRowCount + 3, 1, dtheaderRowCount + 3 + dtReportData.Rows.Count, dtReportDataTeam.Columns.Count);

            int cntHeaderRows = dtheaderRowCount;
            int cntReportDataRows = dtReportData.Rows.Count;

            using (ExcelRange rng = worksheet2.Cells[cntHeaderRows + 5, 3, cntHeaderRows + 5 + cntReportDataRows, dtReportData.Columns.Count])
            {
                rng.Style.Numberformat.Format = "#,##0.00";
            }

            // Render header
            int colPos = 1;
            worksheet2.Cells[dtheaderRowCount + 2, 1, dtheaderRowCount + 2, dtReportDataTeam.Columns.Count].AutoFilter = true;
            for (int i = 0; i < dtReportDataTeam.Columns.Count; i++)
            {
                string columnName = dtReportDataTeam.Columns[i].ColumnName;


                if (columnName.Length >= 8 && DateTime.TryParseExact(columnName.Substring(0, 7), "MM-yyyy", null, System.Globalization.DateTimeStyles.None, out _))
                {
                    columnName = columnName.Substring(8);
                }

                worksheet2.Cells[dtheaderRowCount + 2, colPos].Value = columnName;
                worksheet2.Cells[dtheaderRowCount + 2, colPos].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet2.Cells[dtheaderRowCount + 2, colPos].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet2.Cells[dtheaderRowCount + 2, colPos].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet2.Cells[dtheaderRowCount + 2, colPos].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                colPos++;
            }

            // Render data rows
            int rowPos = dtheaderRowCount + 3;
            for (int i = 0; i < dtReportDataTeam.Rows.Count; i++)
            {
                int col = 1;
                for (int j = 0; j < dtReportDataTeam.Columns.Count; j++)
                {
                    var cell = worksheet2.Cells[rowPos, col];
                    var value = dtReportDataTeam.Rows[i][dtReportDataTeam.Columns[j].ColumnName];

                    if (value is decimal decimalValue)
                    {
                        if (dtReportDataTeam.Columns[j].ColumnName.Contains(" Achievement %"))
                        {

                            cell.Value = Math.Round(decimalValue, 2);
                            cell.Style.Numberformat.Format = "#,##0.00";
                        }
                        else
                        {
                            // cell.Value = Math.Round(decimalValue, 0);
                            if (Math.Round(decimalValue, 0).ToString() != "0")
                                cell.Value = Math.Round(decimalValue, 0);

                            cell.Style.Numberformat.Format = "#,##0";

                        }
                    }
                    else if (value is double doubleValue)
                    {
                        if (dtReportDataTeam.Columns[j].ColumnName.Contains(" Achievement %"))
                        {

                            cell.Value = Math.Round(doubleValue, 2);
                            cell.Style.Numberformat.Format = "#,##0.00";
                        }
                        else
                        {
                            cell.Value = Math.Round(doubleValue, 0);
                            cell.Style.Numberformat.Format = "#,##0";
                        }
                    }
                    else
                    {
                        cell.Value = value;
                    }

                    cell.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cell.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cell.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cell.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                    col++;
                }

                if (dtReportDataTeam.Rows[i][GName].ToString().Contains("Total"))
                {
                    using (ExcelRange rng = worksheet2.Cells[rowPos, 1, rowPos, dtReportDataTeam.Columns.Count])
                    {
                        rng.Style.Font.Bold = true;
                        rng.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                        rng.Style.Font.Color.SetColor(Color.White);
                        rng.Style.Font.Size = 8;
                        rng.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    }
                }

                rowPos++;
            }
            using (ExcelRange rng = worksheet2.Cells[rowPos, 1, rowPos + 1000, dtReportDataTeam.Columns.Count])
            {

                rng.Style.Border.Bottom.Style = ExcelBorderStyle.None;
                rng.Style.Border.Top.Style = ExcelBorderStyle.None;
                rng.Style.Border.Left.Style = ExcelBorderStyle.None;
                rng.Style.Border.Right.Style = ExcelBorderStyle.None;
            }
        }


        public static void AddDetailDataGrpupByTeamRoleWithHeader(ExcelWorksheet worksheet1, DataTable dtReportDataTeamRole, int dtheaderRowCount, string companyName, string SelectedMonth, string SelectedFiscalYear, string SelectedRoleName, string EntUser, string EntTerm,string GName,string GName2)
        {

            var excludedColumns = new List<string> { GName, GName2  };


            var uniqueMonths = dtReportDataTeamRole.Columns.Cast<DataColumn>()
                .Where(c => !excludedColumns.Contains(c.ColumnName))
                .Select(c => new
                {
                    Month = c.ColumnName.Length >= 7 ? c.ColumnName.Substring(0, 7) : "",
                    FullDate = c.ColumnName.Length >= 7 && DateTime.TryParseExact(c.ColumnName.Substring(0, 7), "MM-yyyy", null, System.Globalization.DateTimeStyles.None, out var dt) ? dt.ToString("MMM-yyyy") : "",
                    Index = c.Ordinal
                })
                .GroupBy(x => x.Month)
                .Select(g => new { Month = g.Key, FullMonth = g.First().FullDate, StartIndex = g.First().Index, EndIndex = g.Last().Index })
                .ToList();

            int headerRowCount = 1;


            worksheet1.Cells["A1"].Value = "Company Name";
            worksheet1.Cells["B1"].Value = companyName;
            worksheet1.Cells["D1"].Value = "UserID";
            worksheet1.Cells["E1"].Value = EntUser;
            worksheet1.Cells["D2"].Value = "Terminal";
            worksheet1.Cells["E2"].Value = EntTerm;
            worksheet1.Cells["D3"].Value = "Print Date:";
            worksheet1.Cells["E3"].Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm");


            ExcelReportStylev3.ReportLabel(worksheet1, 1, 1, 1, 1);
            ExcelReportStylev3.ReportLabel(worksheet1, 2, 1, 2, 1);
            ExcelReportStylev3.ReportLabel(worksheet1, 3, 1, 3, 1);
            ExcelReportStylev3.ReportLabel(worksheet1, 4, 1, 4, 1);
            ExcelReportStylev3.ReportLabel(worksheet1, 1, 6, 1, 6);
            ExcelReportStylev3.ReportLabel(worksheet1, 2, 6, 2, 6);
            ExcelReportStylev3.ReportLabel(worksheet1, 3, 6, 3, 6);


            ExcelReportStylev3.ReportValue(worksheet1, 1, 2, 1, 2);
            ExcelReportStylev3.ReportValue(worksheet1, 2, 2, 2, 2);
            ExcelReportStylev3.ReportValue(worksheet1, 3, 2, 3, 2);
            ExcelReportStylev3.ReportValue(worksheet1, 4, 2, 4, 2);
            ExcelReportStylev3.ReportValue(worksheet1, 1, 7, 1, 7);
            ExcelReportStylev3.ReportValue(worksheet1, 2, 7, 2, 7);
            ExcelReportStylev3.ReportValue(worksheet1, 3, 7, 3, 7);

            int dataStartRow = headerRowCount + 1;


            foreach (var month in uniqueMonths)
            {
                if (!string.IsNullOrEmpty(month.FullMonth))
                {

                    worksheet1.Cells[6, month.StartIndex + 1, 6, month.EndIndex + 1].Merge = true;
                    worksheet1.Cells[6, month.StartIndex + 1].Value = month.FullMonth;
                    worksheet1.Cells[6, month.StartIndex + 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet1.Cells[6, month.StartIndex + 1].Style.Font.Bold = true;
                    worksheet1.Cells[6, month.StartIndex + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.None;
                    //worksheet.Cells6t, month.StartIndex + 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                    worksheet1.Cells[6, month.StartIndex + 1].Style.Font.Color.SetColor(Color.Black);


                    using (ExcelRange rng = worksheet1.Cells[6, month.StartIndex + 1, 6, month.EndIndex + 1])
                    {
                        rng.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    }
                }
            }

            using (ExcelRange rng = worksheet1.Cells[headerRowCount + 1, 1, dataStartRow + dtReportDataTeamRole.Rows.Count - 1, dtReportDataTeamRole.Columns.Count])
            {
                rng.Style.Numberformat.Format = "#,##0.00";
            }

            DataTable dtReportData = dtReportDataTeamRole;
            int headerRowPosition = dtheaderRowCount + 2;
            int freezeColumnPosition = 8;
            ExcelReportStylev3.ReportHeaderPanelBackground(worksheet1, 1, 1, dtheaderRowCount, dtReportDataTeamRole.Columns.Count);
            ExcelReportStylev3.ReportDataHeader(worksheet1, dtheaderRowCount + 2, 1, dtheaderRowCount + 2, dtReportDataTeamRole.Columns.Count); // Editing
            worksheet1.View.FreezePanes(headerRowPosition + 1, freezeColumnPosition);
            ExcelReportStylev3.ReportData(worksheet1, dtheaderRowCount + 3, 1, dtheaderRowCount + 3 + dtReportData.Rows.Count, dtReportDataTeamRole.Columns.Count);

            int cntHeaderRows = dtheaderRowCount;
            int cntReportDataRows = dtReportData.Rows.Count;


            // Render header
            int colPos = 1;
            worksheet1.Cells[dtheaderRowCount + 2, 3, dtheaderRowCount + 2, dtReportDataTeamRole.Columns.Count].AutoFilter = true;
            for (int i = 0; i < dtReportDataTeamRole.Columns.Count; i++)
            {
                string columnName = dtReportDataTeamRole.Columns[i].ColumnName;


                if (columnName.Length >= 8 && DateTime.TryParseExact(columnName.Substring(0, 7), "MM-yyyy", null, System.Globalization.DateTimeStyles.None, out _))
                {
                    columnName = columnName.Substring(8);
                }

                worksheet1.Cells[dtheaderRowCount + 2, colPos].Value = columnName;
                worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;


                if (columnName.Contains("System Calculated"))
                {
                    worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Font.Color.SetColor(Color.Gray);
                }

                colPos++;
            }

            // Render data rows
            int rowPos = dtheaderRowCount + 3;
            for (int i = 0; i < dtReportDataTeamRole.Rows.Count; i++)
            {
                int col = 1;
                for (int j = 0; j < dtReportDataTeamRole.Columns.Count; j++)
                {
                    var cell = worksheet1.Cells[rowPos, col];
                    var value = dtReportDataTeamRole.Rows[i][dtReportDataTeamRole.Columns[j].ColumnName];

                    if (value is decimal decimalValue)
                    {
                        if (dtReportDataTeamRole.Columns[j].ColumnName.Contains(" System Calculated Achievement %"))
                        {

                            cell.Value = Math.Round(decimalValue, 2);
                            cell.Style.Numberformat.Format = "#,##0.00";
                        }
                        else
                        {
                            cell.Value = Math.Round(decimalValue, 0);
                            cell.Style.Numberformat.Format = "#,##0";
                        }
                    }
                    else if (value is double doubleValue)
                    {
                        if (dtReportDataTeamRole.Columns[j].ColumnName.Contains(" System Calculated Achievement %"))
                        {

                            cell.Value = Math.Round(doubleValue, 2);
                            cell.Style.Numberformat.Format = "#,##0.00";
                        }
                        else
                        {
                            cell.Value = Math.Round(doubleValue, 0);
                            cell.Style.Numberformat.Format = "#,##0";
                        }
                    }
                    else
                    {
                        cell.Value = value;
                    }

                    cell.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cell.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cell.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cell.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                    col++;
                }

                //if (dtReportDataTeamRole.Rows[i][GName].ToString() == " Total:")
                if (dtReportDataTeamRole.Rows[i][GName].ToString().Contains("Total")  )
                {
                    using (ExcelRange rng = worksheet1.Cells[rowPos, 1, rowPos, dtReportDataTeamRole.Columns.Count])
                    {
                        rng.Style.Font.Bold = true;
                        rng.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                        rng.Style.Font.Color.SetColor(Color.White);
                        rng.Style.Font.Size = 8;
                        rng.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    }
                }

                rowPos++;
            }
            using (ExcelRange rng = worksheet1.Cells[rowPos, 1, rowPos + 1000, dtReportDataTeamRole.Columns.Count])
            {

                rng.Style.Border.Bottom.Style = ExcelBorderStyle.None;
                rng.Style.Border.Top.Style = ExcelBorderStyle.None;
                rng.Style.Border.Left.Style = ExcelBorderStyle.None;
                rng.Style.Border.Right.Style = ExcelBorderStyle.None;
            }
        }


        public static void AddDetailDataGrpupByThree(ExcelWorksheet worksheet1, DataTable dtReportDataTeamRole, int dtheaderRowCount, string companyName, string SelectedMonth, string SelectedFiscalYear, string SelectedRoleName, string EntUser, string EntTerm, string GName, string GName2,string GName3)
        {

            var excludedColumns = new List<string> { GName, GName2 };


            var uniqueMonths = dtReportDataTeamRole.Columns.Cast<DataColumn>()
                .Where(c => !excludedColumns.Contains(c.ColumnName))
                .Select(c => new
                {
                    Month = c.ColumnName.Length >= 7 ? c.ColumnName.Substring(0, 7) : "",
                    FullDate = c.ColumnName.Length >= 7 && DateTime.TryParseExact(c.ColumnName.Substring(0, 7), "MM-yyyy", null, System.Globalization.DateTimeStyles.None, out var dt) ? dt.ToString("MMM-yyyy") : "",
                    Index = c.Ordinal
                })
                .GroupBy(x => x.Month)
                .Select(g => new { Month = g.Key, FullMonth = g.First().FullDate, StartIndex = g.First().Index, EndIndex = g.Last().Index })
                .ToList();

            int headerRowCount = 1;


            worksheet1.Cells["A1"].Value = "Company Name";
            worksheet1.Cells["B1"].Value = companyName;
            worksheet1.Cells["D1"].Value = "UserID";
            worksheet1.Cells["E1"].Value = EntUser;
            worksheet1.Cells["D2"].Value = "Terminal";
            worksheet1.Cells["E2"].Value = EntTerm;
            worksheet1.Cells["D3"].Value = "Print Date:";
            worksheet1.Cells["E3"].Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm");


            ExcelReportStylev3.ReportLabel(worksheet1, 1, 1, 1, 1);
            ExcelReportStylev3.ReportLabel(worksheet1, 2, 1, 2, 1);
            ExcelReportStylev3.ReportLabel(worksheet1, 3, 1, 3, 1);
            ExcelReportStylev3.ReportLabel(worksheet1, 4, 1, 4, 1);
            ExcelReportStylev3.ReportLabel(worksheet1, 1, 6, 1, 6);
            ExcelReportStylev3.ReportLabel(worksheet1, 2, 6, 2, 6);
            ExcelReportStylev3.ReportLabel(worksheet1, 3, 6, 3, 6);


            ExcelReportStylev3.ReportValue(worksheet1, 1, 2, 1, 2);
            ExcelReportStylev3.ReportValue(worksheet1, 2, 2, 2, 2);
            ExcelReportStylev3.ReportValue(worksheet1, 3, 2, 3, 2);
            ExcelReportStylev3.ReportValue(worksheet1, 4, 2, 4, 2);
            ExcelReportStylev3.ReportValue(worksheet1, 1, 7, 1, 7);
            ExcelReportStylev3.ReportValue(worksheet1, 2, 7, 2, 7);
            ExcelReportStylev3.ReportValue(worksheet1, 3, 7, 3, 7);

            int dataStartRow = headerRowCount + 1;


            foreach (var month in uniqueMonths)
            {
                if (!string.IsNullOrEmpty(month.FullMonth))
                {

                    worksheet1.Cells[6, month.StartIndex + 1, 6, month.EndIndex + 1].Merge = true;
                    worksheet1.Cells[6, month.StartIndex + 1].Value = month.FullMonth;
                    worksheet1.Cells[6, month.StartIndex + 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet1.Cells[6, month.StartIndex + 1].Style.Font.Bold = true;
                    worksheet1.Cells[6, month.StartIndex + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.None;
                    //worksheet.Cells6t, month.StartIndex + 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                    worksheet1.Cells[6, month.StartIndex + 1].Style.Font.Color.SetColor(Color.Black);


                    using (ExcelRange rng = worksheet1.Cells[6, month.StartIndex + 1, 6, month.EndIndex + 1])
                    {
                        rng.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    }
                }
            }

            using (ExcelRange rng = worksheet1.Cells[headerRowCount + 1, 1, dataStartRow + dtReportDataTeamRole.Rows.Count - 1, dtReportDataTeamRole.Columns.Count])
            {
                rng.Style.Numberformat.Format = "#,##0.00";
            }

            DataTable dtReportData = dtReportDataTeamRole;
            int headerRowPosition = dtheaderRowCount + 2;
            int freezeColumnPosition = 9;
            ExcelReportStylev3.ReportHeaderPanelBackground(worksheet1, 1, 1, dtheaderRowCount, dtReportDataTeamRole.Columns.Count);
            ExcelReportStylev3.ReportDataHeader(worksheet1, dtheaderRowCount + 2, 1, dtheaderRowCount + 2, dtReportDataTeamRole.Columns.Count); // Editing
            worksheet1.View.FreezePanes(headerRowPosition + 1, freezeColumnPosition);
            ExcelReportStylev3.ReportData(worksheet1, dtheaderRowCount + 3, 1, dtheaderRowCount + 3 + dtReportData.Rows.Count, dtReportDataTeamRole.Columns.Count);

            int cntHeaderRows = dtheaderRowCount;
            int cntReportDataRows = dtReportData.Rows.Count;


            // Render header
            int colPos = 1;
            worksheet1.Cells[dtheaderRowCount + 2, 3, dtheaderRowCount + 2, dtReportDataTeamRole.Columns.Count].AutoFilter = true;
            for (int i = 0; i < dtReportDataTeamRole.Columns.Count; i++)
            {
                string columnName = dtReportDataTeamRole.Columns[i].ColumnName;


                if (columnName.Length >= 8 && DateTime.TryParseExact(columnName.Substring(0, 7), "MM-yyyy", null, System.Globalization.DateTimeStyles.None, out _))
                {
                    columnName = columnName.Substring(8);
                }

                worksheet1.Cells[dtheaderRowCount + 2, colPos].Value = columnName;
                worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;


                if (columnName.Contains("System Calculated"))
                {
                    worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Font.Color.SetColor(Color.Gray);
                }

                colPos++;
            }

            // Render data rows
            int rowPos = dtheaderRowCount + 3;
            for (int i = 0; i < dtReportDataTeamRole.Rows.Count; i++)
            {
                int col = 1;
                for (int j = 0; j < dtReportDataTeamRole.Columns.Count; j++)
                {
                    var cell = worksheet1.Cells[rowPos, col];
                    var value = dtReportDataTeamRole.Rows[i][dtReportDataTeamRole.Columns[j].ColumnName];

                    if (value is decimal decimalValue)
                    {
                        if (dtReportDataTeamRole.Columns[j].ColumnName.Contains(" System Calculated Achievement %"))
                        {

                            cell.Value = Math.Round(decimalValue, 2);
                            cell.Style.Numberformat.Format = "#,##0.00";
                        }
                        else
                        {
                            cell.Value = Math.Round(decimalValue, 0);
                            cell.Style.Numberformat.Format = "#,##0";
                        }
                    }
                    else if (value is double doubleValue)
                    {
                        if (dtReportDataTeamRole.Columns[j].ColumnName.Contains(" System Calculated Achievement %"))
                        {

                            cell.Value = Math.Round(doubleValue, 2);
                            cell.Style.Numberformat.Format = "#,##0.00";
                        }
                        else
                        {
                            cell.Value = Math.Round(doubleValue, 0);
                            cell.Style.Numberformat.Format = "#,##0";
                        }
                    }
                    else
                    {
                        cell.Value = value;
                    }

                    cell.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cell.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cell.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cell.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                    col++;
                }

                if (dtReportDataTeamRole.Rows[i][GName].ToString().Contains("Total"))
                {
                    using (ExcelRange rng = worksheet1.Cells[rowPos, 1, rowPos, dtReportDataTeamRole.Columns.Count])
                    {
                        rng.Style.Font.Bold = true;
                        rng.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                        rng.Style.Font.Color.SetColor(Color.White);
                        rng.Style.Font.Size = 8;
                        rng.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    }
                }

                rowPos++;
            }
            using (ExcelRange rng = worksheet1.Cells[rowPos, 1, rowPos + 1000, dtReportDataTeamRole.Columns.Count])
            {

                rng.Style.Border.Bottom.Style = ExcelBorderStyle.None;
                rng.Style.Border.Top.Style = ExcelBorderStyle.None;
                rng.Style.Border.Left.Style = ExcelBorderStyle.None;
                rng.Style.Border.Right.Style = ExcelBorderStyle.None;
            }
        }

        public static void AddDetailDataGrpupByFour(ExcelWorksheet worksheet1, DataTable dtReportDataTeamRole, int dtheaderRowCount, string companyName, string SelectedMonth, string SelectedFiscalYear, string SelectedRoleName, string EntUser, string EntTerm, string GName, string GName2, string GName3,string GName4)
        {

            var excludedColumns = new List<string> { GName, GName2 };


            var uniqueMonths = dtReportDataTeamRole.Columns.Cast<DataColumn>()
                .Where(c => !excludedColumns.Contains(c.ColumnName))
                .Select(c => new
                {
                    Month = c.ColumnName.Length >= 7 ? c.ColumnName.Substring(0, 7) : "",
                    FullDate = c.ColumnName.Length >= 7 && DateTime.TryParseExact(c.ColumnName.Substring(0, 7), "MM-yyyy", null, System.Globalization.DateTimeStyles.None, out var dt) ? dt.ToString("MMM-yyyy") : "",
                    Index = c.Ordinal
                })
                .GroupBy(x => x.Month)
                .Select(g => new { Month = g.Key, FullMonth = g.First().FullDate, StartIndex = g.First().Index, EndIndex = g.Last().Index })
                .ToList();

            int headerRowCount = 1;


            worksheet1.Cells["A1"].Value = "Company Name";
            worksheet1.Cells["B1"].Value = companyName;
            worksheet1.Cells["D1"].Value = "UserID";
            worksheet1.Cells["E1"].Value = EntUser;
            worksheet1.Cells["D2"].Value = "Terminal";
            worksheet1.Cells["E2"].Value = EntTerm;
            worksheet1.Cells["D3"].Value = "Print Date:";
            worksheet1.Cells["E3"].Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm");


            ExcelReportStylev3.ReportLabel(worksheet1, 1, 1, 1, 1);
            ExcelReportStylev3.ReportLabel(worksheet1, 2, 1, 2, 1);
            ExcelReportStylev3.ReportLabel(worksheet1, 3, 1, 3, 1);
            ExcelReportStylev3.ReportLabel(worksheet1, 4, 1, 4, 1);
            ExcelReportStylev3.ReportLabel(worksheet1, 1, 6, 1, 6);
            ExcelReportStylev3.ReportLabel(worksheet1, 2, 6, 2, 6);
            ExcelReportStylev3.ReportLabel(worksheet1, 3, 6, 3, 6);


            ExcelReportStylev3.ReportValue(worksheet1, 1, 2, 1, 2);
            ExcelReportStylev3.ReportValue(worksheet1, 2, 2, 2, 2);
            ExcelReportStylev3.ReportValue(worksheet1, 3, 2, 3, 2);
            ExcelReportStylev3.ReportValue(worksheet1, 4, 2, 4, 2);
            ExcelReportStylev3.ReportValue(worksheet1, 1, 7, 1, 7);
            ExcelReportStylev3.ReportValue(worksheet1, 2, 7, 2, 7);
            ExcelReportStylev3.ReportValue(worksheet1, 3, 7, 3, 7);

            int dataStartRow = headerRowCount + 1;


            foreach (var month in uniqueMonths)
            {
                if (!string.IsNullOrEmpty(month.FullMonth))
                {

                    worksheet1.Cells[6, month.StartIndex + 1, 6, month.EndIndex + 1].Merge = true;
                    worksheet1.Cells[6, month.StartIndex + 1].Value = month.FullMonth;
                    worksheet1.Cells[6, month.StartIndex + 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet1.Cells[6, month.StartIndex + 1].Style.Font.Bold = true;
                    worksheet1.Cells[6, month.StartIndex + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.None;
                    //worksheet.Cells6t, month.StartIndex + 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                    worksheet1.Cells[6, month.StartIndex + 1].Style.Font.Color.SetColor(Color.Black);


                    using (ExcelRange rng = worksheet1.Cells[6, month.StartIndex + 1, 6, month.EndIndex + 1])
                    {
                        rng.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    }
                }
            }

            using (ExcelRange rng = worksheet1.Cells[headerRowCount + 1, 1, dataStartRow + dtReportDataTeamRole.Rows.Count - 1, dtReportDataTeamRole.Columns.Count])
            {
                rng.Style.Numberformat.Format = "#,##0.00";
            }

            DataTable dtReportData = dtReportDataTeamRole;
            int headerRowPosition = dtheaderRowCount + 2;
            int freezeColumnPosition = 10;
            ExcelReportStylev3.ReportHeaderPanelBackground(worksheet1, 1, 1, dtheaderRowCount, dtReportDataTeamRole.Columns.Count);
            ExcelReportStylev3.ReportDataHeader(worksheet1, dtheaderRowCount + 2, 1, dtheaderRowCount + 2, dtReportDataTeamRole.Columns.Count); // Editing
            worksheet1.View.FreezePanes(headerRowPosition + 1, freezeColumnPosition);
            ExcelReportStylev3.ReportData(worksheet1, dtheaderRowCount + 3, 1, dtheaderRowCount + 3 + dtReportData.Rows.Count, dtReportDataTeamRole.Columns.Count);

            int cntHeaderRows = dtheaderRowCount;
            int cntReportDataRows = dtReportData.Rows.Count;


            // Render header
            int colPos = 1;
            worksheet1.Cells[dtheaderRowCount + 2, 3, dtheaderRowCount + 2, dtReportDataTeamRole.Columns.Count].AutoFilter = true;
            for (int i = 0; i < dtReportDataTeamRole.Columns.Count; i++)
            {
                string columnName = dtReportDataTeamRole.Columns[i].ColumnName;


                if (columnName.Length >= 8 && DateTime.TryParseExact(columnName.Substring(0, 7), "MM-yyyy", null, System.Globalization.DateTimeStyles.None, out _))
                {
                    columnName = columnName.Substring(8);
                }

                worksheet1.Cells[dtheaderRowCount + 2, colPos].Value = columnName;
                worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;


                if (columnName.Contains("System Calculated"))
                {
                    worksheet1.Cells[dtheaderRowCount + 2, colPos].Style.Font.Color.SetColor(Color.Gray);
                }

                colPos++;
            }

            // Render data rows
            int rowPos = dtheaderRowCount + 3;
            for (int i = 0; i < dtReportDataTeamRole.Rows.Count; i++)
            {
                int col = 1;
                for (int j = 0; j < dtReportDataTeamRole.Columns.Count; j++)
                {
                    var cell = worksheet1.Cells[rowPos, col];
                    var value = dtReportDataTeamRole.Rows[i][dtReportDataTeamRole.Columns[j].ColumnName];

                    if (value is decimal decimalValue)
                    {
                        if (dtReportDataTeamRole.Columns[j].ColumnName.Contains(" System Calculated Achievement %"))
                        {

                            cell.Value = Math.Round(decimalValue, 2);
                            cell.Style.Numberformat.Format = "#,##0.00";
                        }
                        else
                        {
                            cell.Value = Math.Round(decimalValue, 0);
                            cell.Style.Numberformat.Format = "#,##0";
                        }
                    }
                    else if (value is double doubleValue)
                    {
                        if (dtReportDataTeamRole.Columns[j].ColumnName.Contains(" System Calculated Achievement %"))
                        {

                            cell.Value = Math.Round(doubleValue, 2);
                            cell.Style.Numberformat.Format = "#,##0.00";
                        }
                        else
                        {
                            cell.Value = Math.Round(doubleValue, 0);
                            cell.Style.Numberformat.Format = "#,##0";
                        }
                    }
                    else
                    {
                        cell.Value = value;
                    }

                    cell.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cell.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cell.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cell.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                    col++;
                }

                if (dtReportDataTeamRole.Rows[i][GName].ToString().Contains("Total"))
                {
                    using (ExcelRange rng = worksheet1.Cells[rowPos, 1, rowPos, dtReportDataTeamRole.Columns.Count])
                    {
                        rng.Style.Font.Bold = true;
                        rng.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                        rng.Style.Font.Color.SetColor(Color.White);
                        rng.Style.Font.Size = 8;
                        rng.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        rng.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    }
                }

                rowPos++;
            }
            using (ExcelRange rng = worksheet1.Cells[rowPos, 1, rowPos + 1000, dtReportDataTeamRole.Columns.Count])
            {

                rng.Style.Border.Bottom.Style = ExcelBorderStyle.None;
                rng.Style.Border.Top.Style = ExcelBorderStyle.None;
                rng.Style.Border.Left.Style = ExcelBorderStyle.None;
                rng.Style.Border.Right.Style = ExcelBorderStyle.None;
            }
        }

        public static class ExcelReportStylev2
        {


            public static void ReportHeaderPanelBackground(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(211, 211, 211));
                    rng.Style.Font.Size = 8;
                }
            }

            public static void ReportLabel(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = false;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                }
            }

            public static void ReportValue(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = true;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                }
            }

            public static void ReportDataHeader(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {
                // Apply styling for the whole range first
                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = true;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                    rng.Style.Font.Size = 8;  // Set font size to 8
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.WrapText = true;  // Enable text wrapping
                }

                // Apply background color only for the first 11 columns
                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, FromColumn + 10])
                {
                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                    rng.Style.Font.Color.SetColor(Color.White);
                }
            }


            public static void ReportData(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {
                using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = false;
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                }


            }




        }

        public static class ExcelReportStylev4
        {

            public static void ReportHeaderPanelBackground(ExcelWorksheet ws2, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws2.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(211, 211, 211));
                    rng.Style.Font.Size = 8;
                }
            }

            public static void ReportLabel(ExcelWorksheet ws2, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws2.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = false;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                }
            }

            public static void ReportValue(ExcelWorksheet ws2, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {

                using (ExcelRange rng = ws2.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = true;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                }
            }
            public static void ReportDataHeader(ExcelWorksheet ws2, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {
                using (ExcelRange rng = ws2.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = true;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                    rng.Style.Font.Size = 8;  // Set font size to 8
                    rng.Style.Font.Name = "Calibri";
                    rng.Style.WrapText = true;  // Enable text wrapping
                }

                // Apply background color only for the first 11 columns
                using (ExcelRange rng = ws2.Cells[FromRow, FromColumn, ToRow, FromColumn + 5])
                {
                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                    rng.Style.Font.Color.SetColor(Color.White);
                }
            }

            public static void ReportData(ExcelWorksheet ws2, int FromRow, int FromColumn, int ToRow, int ToColumn)
            {
                using (ExcelRange rng = ws2.Cells[FromRow, FromColumn, ToRow, ToColumn])
                {
                    rng.Style.Font.Bold = false;
                    //rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    //rng.Style.Fill.BackgroundColor.SetColor(Color.White);
                    rng.Style.Font.Color.SetColor(Color.Black);
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    rng.Style.Font.Size = 8;
                    rng.Style.Font.Name = "Calibri";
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



        public class WeeklySalesReportDataModel
        {
            public string? companyId { get; set; }
            public string? SelectedFY { get; set; }
            public string? SelectedFM { get; set; }
            public string? SelectedTY { get; set; }
            public string? SelectedTM { get; set; }
            public string? SelectedTeamId { get; set; }
            public string? SelectedRegionId { get; set; }
            public string? SelectedDistrictId { get; set; }
            public string? SelectedTerritoryId { get; set; }
            public string? SelectedCityId { get; set; }
            public string? SelectedDistributorType { get; set; }
            public string? SelectedDistributorId { get; set; }
            public string? SelectedBrickId { get; set; }
            public string? SelectedCustomerId { get; set; }
            public string? SelectedCompanyId { get; set; }
            public string? SelectedBrandGroupId { get; set; }
            public string? SelectedBrandId { get; set; }
            public string? SelectedProductId { get; set; }
            public string? SelectedSales { get; set; }
            public string? SelectedGroup1 { get; set; }
            public string? SelectedGroup2 { get; set; }
            public string? SelectedGroup3 { get; set; }
            public string? SelectedGroup4 { get; set; }
        }

        public class ProductPairingDataModel
        {
            public string? TeamId { get; set; }
            public string? Team { get; set; }
            public string? BrandGroupId { get; set; }
            public string? BrandGroupName { get; set; }
            public string? BrandID { get; set; }
            public string? BrandName { get; set; }
            public string? ProductId { get; set; }
            public string? ProductName { get; set; }
        }
    }
}

