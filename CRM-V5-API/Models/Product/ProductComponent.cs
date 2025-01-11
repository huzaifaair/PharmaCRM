using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using CRM_V5_API.Helper;
using CRM_V5_API.Models.Dashboard.SalesVsTarget;
using CRM_V5_API.Models.Modules.Setup;
using CRM_V5_API.Models.Security;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Http;
using Npgsql;
using Org.BouncyCastle.Ocsp;
using Softronic.ERP.DbCommon;
using SoftronicServices;
using StackExchange.Redis;
using static System.Net.Mime.MediaTypeNames;
using static CRM_V5_API.Controllers.Security.SecurityController;
using static CRM_V5_API.Models.Modules.Master.DistrictManagement;
using static CRM_V5_API.Models.Modules.Setup.TeamComponent;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;


namespace CRM_V5_API.Models.Product
{
    public class ProductComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);

        public ProductComponent(IConfiguration configuration)
        {
            //_configuration = configuration;
            string connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
        }

        public List<ProductList> GetAllProducts(string teamId = "")
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("ConnectionString");
                List<ProductList> productList = new List<ProductList>();

                using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                {
                    con.Open();
                    string GetProductDataSP = "SELECT PS.ProductId, PS.Product FROM SS_Product_Setup AS PS " +
                                              "JOIN SS_Employee_Product_AssociationNew AS TP ON PS.ProductID = TP.ProductID " +
                                              "WHERE TP.TeamId = @TeamId " +
                                              "GROUP BY PS.ProductId, PS.Product";

                    NpgsqlCommand cmd = new NpgsqlCommand(GetProductDataSP, con);
                    cmd.Parameters.AddWithValue("@TeamId", teamId);

                    using (NpgsqlDataReader GetUserReader = cmd.ExecuteReader())
                    {
                        while (GetUserReader.Read())
                        {
                            ProductList productData = new ProductList();
                            productData.ProductId = GetUserReader.IsDBNull(GetUserReader.GetOrdinal("ProductId")) ? null : GetUserReader.GetString(GetUserReader.GetOrdinal("ProductId"));
                            productData.ProductName = GetUserReader.IsDBNull(GetUserReader.GetOrdinal("Product")) ? null : GetUserReader.GetString(GetUserReader.GetOrdinal("Product"));
                            productList.Add(productData);
                        }
                    }
                }
                return productList;
            }
            catch (Exception ex)
            {
                // Log the exception
                return null;
            }
        }

        public List<ProductList> GetAllTeamProducts(List<int> teams)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("ConnectionString");
                List<ProductList> productList = new List<ProductList>();

                using (var con = new NpgsqlConnection(connectionString))
                {
                    con.Open();
                    foreach (var teamId in teams)
                    {
                        string _sp = "CALL DD_SP_GETTeamsProducts(:TeamId)";
                        using (var cmd = new NpgsqlCommand(_sp, con))
                        {
                            cmd.CommandTimeout = 0;
                            cmd.CommandType = CommandType.Text;
                            cmd.Parameters.AddWithValue("TeamId", teamId);

                            using (var reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    ProductList productData = new ProductList
                                    {
                                        ProductId = reader["ProductID"] != DBNull.Value ? reader["ProductID"].ToString() : string.Empty,
                                        ProductName = reader["Product"] != DBNull.Value ? reader["Product"].ToString() : string.Empty
                                    };
                                    productList.Add(productData);
                                }
                            }
                        }
                    }
                }

                return productList;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public Product GetUnitsAndRate(string ProductId)
        {
            DataTable productDataTable = new DataTable();
            List<ProductUnitAsync> productList = new List<ProductUnitAsync>();
            Product prod = new Product();

            try
            {
                string connectionString = _configuration.GetConnectionString("ConnectionString");

                using (var con = new NpgsqlConnection(connectionString))
                {
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }
                    string GetProductDataSP = "CALL DD_SP_GetRateAndUnits(:ProductId)";

                    using (var cmd = new NpgsqlCommand(GetProductDataSP, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("ProductId", ProductId);

                        using (var da = new NpgsqlDataAdapter(cmd))
                        {
                            if (da != null)
                            {
                                da.Fill(productDataTable);
                            }
                        }
                    }
                }

                if (productDataTable != null && productDataTable.Rows.Count > 0)
                {
                    productList = productDataTable.AsEnumerable()
                        .Select(row => new ProductUnitAsync
                        {
                            Units = Convert.ToInt32(row.Field<decimal>("Units")),
                            Rate = Convert.ToInt32(row.Field<decimal>("Rate")),
                            Months = row.Field<int>("Month"),
                            Year = row.Field<int>("Year"),
                            ProductId = row.Field<string>("ProductID"),
                            ProductName = row.Field<string>("Product")
                        })
                        .ToList();

                    if (productList.Any())
                    {
                        var LastMonthdate = DateTime.Now.AddMonths(-1);
                        prod.ProductId = productList[0].ProductId;
                        prod.ProductName = productList[0].ProductName;
                        prod.Rate = GetProductPrice(prod.ProductId).ProductPrice;
                        prod.LastMnthUnit = productList.Find(i => i.Months == LastMonthdate.Month && i.Year == LastMonthdate.Year)?.Units ?? 0;
                        prod.LastMnthRate = productList.Find(i => i.Months == LastMonthdate.Month && i.Year == LastMonthdate.Year)?.Rate ?? 0;
                        prod.LastSixMnthAvgUnit = productList.Sum(i => i.Units) / 6;
                        prod.LastSixMnthAvgRate = Convert.ToInt32(productList.Sum(i => i.Rate) / 6);
                        prod.RateString = prod.Rate.ToString("N0");
                        prod.LastMnthRateString = prod.LastMnthRate?.ToString("N0");
                        prod.LastMnthUnitString = prod.LastMnthUnit?.ToString("N0");
                        prod.LastSixMnthAvgRateString = prod.LastSixMnthAvgRate?.ToString("N0");
                        prod.LastSixMnthAvgUnitString = prod.LastSixMnthAvgUnit?.ToString("N0");
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }

            return new Product()
            {
                ProductId = ProductId ?? string.Empty,
                ProductName = prod?.ProductName ?? string.Empty,
                LastMnthRate = prod?.LastMnthRate ?? 0,
                LastMnthUnit = prod?.LastMnthUnit ?? 0,
                LastSixMnthAvgRate = prod?.LastSixMnthAvgRate ?? 0,
                LastSixMnthAvgUnit = prod?.LastSixMnthAvgUnit ?? 0,
                Rate = prod?.Rate ?? 0,
                RateString = prod.RateString ?? string.Empty,
                LastSixMnthAvgUnitString = prod.LastSixMnthAvgUnitString ?? string.Empty,
                LastSixMnthAvgRateString = prod.LastSixMnthAvgRateString ?? string.Empty,
                LastMnthRateString = prod.LastMnthRateString ?? string.Empty,
                LastMnthUnitString = prod.LastMnthUnitString ?? string.Empty,
            };
        }



        DataTable productDataTable = new DataTable();
        public async Task<Product> GetUnitsAndRateAsync(string ProductId)
        {
            List<ProductUnitAsync> productList = new List<ProductUnitAsync>();
            ProductUnitAsync prod = new ProductUnitAsync();
            try
            {
                if (productDataTable == null || productDataTable.Rows.Count == 0)
                {
                    string connectionString = _configuration.GetConnectionString("ConnectionString");

                    using (var con = new NpgsqlConnection(connectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                        {
                            await con.OpenAsync();
                        }
                        string GetProductDataSP = "CALL DD_SP_GetRateAndUnitsAsync(:ProductId)";

                        using (var cmd = new NpgsqlCommand(GetProductDataSP, con))
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.CommandTimeout = 0;
                            cmd.Parameters.AddWithValue("ProductId", ProductId);

                            using (var da = new NpgsqlDataAdapter(cmd))
                            {
                                if (da != null)
                                {
                                    da.Fill(productDataTable);
                                }
                            }
                        }
                    }
                }

                var query = productDataTable.AsEnumerable()
                    .Where(row => row.Field<string>("3S ProductID") == ProductId)
                    .Select(row => new ProductUnitAsync
                    {
                        Units = Convert.ToInt32(row.Field<decimal>("Units")),
                        Rate = Convert.ToInt32(row.Field<decimal>("Rate")),
                        Months = row.Field<int>("Month"),
                        Year = row.Field<int>("Year"),
                        ProductId = row.Field<string>("ProductID"),
                        ProductName = row.Field<string>("Product")
                    })
                    .ToList();

                productList.AddRange(query);

                if (productList.Any())
                {
                    var LastMonthdate = DateTime.Now.AddMonths(-1);
                    prod.ProductId = productList[0].ProductId;
                    prod.ProductName = productList[0].ProductName;
                    prod.Rate = GetProductPrice(prod.ProductId).ProductPrice;
                    prod.LastMnthUnit = productList.Find(i => i.Months == LastMonthdate.Month && i.Year == LastMonthdate.Year)?.Units ?? 0;
                    prod.LastMnthRate = Convert.ToInt32(productList.Find(i => i.Months == LastMonthdate.Month && i.Year == LastMonthdate.Year)?.Rate ?? 0);
                    prod.LastSixMnthAvgUnit = productList.Sum(i => i.Units) / 6;
                    prod.LastSixMnthAvgRate = Convert.ToInt32(productList.Sum(i => i.Rate) / 6);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception occurred: {ex.Message}");
                return null;
            }

            return new Product()
            {
                ProductId = prod?.ProductId ?? string.Empty,
                ProductName = prod?.ProductName ?? string.Empty,
                LastMnthRate = prod?.LastMnthRate ?? 0,
                LastMnthUnit = prod?.LastMnthUnit ?? 0,
                LastSixMnthAvgRate = prod?.LastSixMnthAvgRate ?? 0,
                LastSixMnthAvgUnit = prod?.LastSixMnthAvgUnit ?? 0,
                Rate = prod?.Rate ?? 0,
            };
        }

        public async Task<Product> GetUnitsAndRateFromProductIds(string ProductId)
        {
            List<ProductUnitAsync> productList = new List<ProductUnitAsync>();
            ProductUnitAsync prod = new ProductUnitAsync();
            try
            {
                if (productDataTable == null || productDataTable.Rows.Count == 0)
                {
                    string connectionString = _configuration.GetConnectionString("ConnectionString");

                    using (var con = new NpgsqlConnection(connectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                        {
                            await con.OpenAsync();
                        }
                        string GetProductDataSP = "CALL DD_SP_GetRateAndUnitsAsync(:ProductId)";

                        using (var cmd = new NpgsqlCommand(GetProductDataSP, con))
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.CommandTimeout = 0;
                            cmd.Parameters.AddWithValue("ProductId", ProductId);

                            using (var da = new NpgsqlDataAdapter(cmd))
                            {
                                if (da != null)
                                {
                                    da.Fill(productDataTable);
                                }
                            }
                        }
                    }
                }

                var query = productDataTable.AsEnumerable()
                    .Where(row => row.Field<string>("3S ProductID") == ProductId)
                    .Select(row => new ProductUnitAsync
                    {
                        Units = Convert.ToInt32(row.Field<decimal>("Units")),
                        Rate = Convert.ToInt32(row.Field<decimal>("Rate")),
                        Months = row.Field<int>("Month"),
                        Year = row.Field<int>("Year"),
                        ProductId = row.Field<string>("ProductID"),
                        ProductName = row.Field<string>("Product")
                    })
                    .ToList();

                productList.AddRange(query);

                if (productList.Any())
                {
                    var LastMonthdate = DateTime.Now.AddMonths(-1);
                    prod.ProductId = productList[0].ProductId;
                    prod.ProductName = productList[0].ProductName;
                    prod.Rate =GetProductPrice(prod.ProductId).ProductPrice;
                    prod.LastMnthUnit = productList.Find(i => i.Months == LastMonthdate.Month && i.Year == LastMonthdate.Year)?.Units ?? 0;
                    prod.LastMnthRate = Convert.ToInt32(productList.Find(i => i.Months == LastMonthdate.Month && i.Year == LastMonthdate.Year)?.Rate ?? 0);
                    prod.LastSixMnthAvgUnit = productList.Sum(i => i.Units) / 6;
                    prod.LastSixMnthAvgRate = Convert.ToInt32(productList.Sum(i => i.Rate) / 6);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception occurred: {ex.Message}");
                return null;
            }

            return new Product()
            {
                ProductId = prod?.ProductId ?? string.Empty,
                ProductName = prod?.ProductName ?? string.Empty,
                LastMnthRate = prod?.LastMnthRate ?? 0,
                LastMnthUnit = prod?.LastMnthUnit ?? 0,
                LastSixMnthAvgRate = prod?.LastSixMnthAvgRate ?? 0,
                LastSixMnthAvgUnit = prod?.LastSixMnthAvgUnit ?? 0,
                Rate = prod?.Rate ?? 0,
            };
        }

        public async Task<List<FellowApprover>> GetFellowApproversAsync(int designationCode, int teamId)
        {
            List<FellowApprover> fellowApprovers = new List<FellowApprover>();
            string connectionString = _configuration.GetConnectionString("ConnectionString").ToString();

            using (var con = new NpgsqlConnection(connectionString))
            {
                string _spName = "CALL DD_Get_TeamEmpAll(:DsgId, :TeamId)";
                using (var cmd = new NpgsqlCommand(_spName, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("DsgId", designationCode);
                    cmd.Parameters.AddWithValue("TeamId", teamId);

                    await con.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            FellowApprover fellowApprover = new FellowApprover
                            {
                                EmpId = reader.GetInt32(reader.GetOrdinal("EmpId")),
                                EmpIdName = reader.GetString(reader.GetOrdinal("Name")),
                                DsgId = reader.GetInt32(reader.GetOrdinal("DsgId")),
                                Designation = reader.GetString(reader.GetOrdinal("Designation")),
                                Team = reader.GetString(reader.GetOrdinal("Team")),
                                TeamID = teamId
                            };

                            fellowApprovers.Add(fellowApprover);
                        }
                    }
                }
            }

            return fellowApprovers.OrderBy(x => x.EmpIdName).ToList();
        }

        public async Task<List<Team>> GetAllTeamsAsync()
        {
            List<Team> teams = new List<Team>();
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            using (var con = new NpgsqlConnection(connectionString))
            {
                string query = "CALL DD_SP_GETTeams()";
                using (var cmd = new NpgsqlCommand(query, con))
                {
                    cmd.CommandType = CommandType.Text;

                    await con.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Team team = new Team();
                            team.TeamId = reader.IsDBNull(reader.GetOrdinal("TeamId")) ? string.Empty : reader.GetString(reader.GetOrdinal("TeamId"));
                            team.TeamName = reader.IsDBNull(reader.GetOrdinal("Name")) ? string.Empty : reader.GetString(reader.GetOrdinal("Name"));
                            teams.Add(team);
                        }
                    }
                }
            }
            return teams.OrderBy(x => x.TeamName).ToList();
        }

        public async Task<string> GetDsgIdAgainstEmpIdAsync(int empId)
        {
            string DsgId = string.Empty;
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            using (var con = new NpgsqlConnection(connectionString))
            {
                string query = "CALL DD_Get_DesIdEmpAll(:EmpId)";
                using (var cmd = new NpgsqlCommand(query, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("EmpId", empId);

                    await con.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            DsgId = reader.IsDBNull(reader.GetOrdinal("DsgId")) ? string.Empty : reader.GetString(reader.GetOrdinal("DsgId"));
                        }
                    }
                }
            }
            return DsgId;
        }

        public ProductPriceList GetProductPrice(string productId)
        {
            ProductPriceList productData = new ProductPriceList();
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            var month = DateTime.Now.Month;

            using (var con = new NpgsqlConnection(connectionString))
            {
                con.Open();
                string GetProductDataSP = "CALL DD_SP_GetProductPrice(:ProductID)";

                using (var cmd = new NpgsqlCommand(GetProductDataSP, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("ProductID", productId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            productData.ProductId = reader.IsDBNull(reader.GetOrdinal("ProductID")) ? string.Empty : reader.GetString(reader.GetOrdinal("ProductID"));
                            productData.ProductName = reader.IsDBNull(reader.GetOrdinal("Product")) ? string.Empty : reader.GetString(reader.GetOrdinal("Product"));

                            switch (month)
                            {
                                case (int)enMonths.Jan:
                                    productData.ProductPrice = reader.IsDBNull(reader.GetOrdinal("JanTP")) ? 0 : reader.GetDecimal(reader.GetOrdinal("JanTP"));
                                    break;
                                case (int)enMonths.February:
                                    productData.ProductPrice = reader.IsDBNull(reader.GetOrdinal("FebTP")) ? 0 : reader.GetDecimal(reader.GetOrdinal("FebTP"));
                                    break;
                                case (int)enMonths.March:
                                    productData.ProductPrice = reader.IsDBNull(reader.GetOrdinal("MarTP")) ? 0 : reader.GetDecimal(reader.GetOrdinal("MarTP"));
                                    break;
                                case (int)enMonths.April:
                                    productData.ProductPrice = reader.IsDBNull(reader.GetOrdinal("AprTP")) ? 0 : reader.GetDecimal(reader.GetOrdinal("AprTP"));
                                    break;
                                case (int)enMonths.May:
                                    productData.ProductPrice = reader.IsDBNull(reader.GetOrdinal("MayTP")) ? 0 : reader.GetDecimal(reader.GetOrdinal("MayTP"));
                                    break;
                                case (int)enMonths.June:
                                    productData.ProductPrice = reader.IsDBNull(reader.GetOrdinal("JunTP")) ? 0 : reader.GetDecimal(reader.GetOrdinal("JunTP"));
                                    break;
                                case (int)enMonths.July:
                                    productData.ProductPrice = reader.IsDBNull(reader.GetOrdinal("JulTP")) ? 0 : reader.GetDecimal(reader.GetOrdinal("JulTP"));
                                    break;
                                case (int)enMonths.August:
                                    productData.ProductPrice = reader.IsDBNull(reader.GetOrdinal("AugTP")) ? 0 : reader.GetDecimal(reader.GetOrdinal("AugTP"));
                                    break;
                                case (int)enMonths.September:
                                    productData.ProductPrice = reader.IsDBNull(reader.GetOrdinal("SepTP")) ? 0 : reader.GetDecimal(reader.GetOrdinal("SepTP"));
                                    break;
                                case (int)enMonths.October:
                                    productData.ProductPrice = reader.IsDBNull(reader.GetOrdinal("OctTP")) ? 0 : reader.GetDecimal(reader.GetOrdinal("OctTP"));
                                    break;
                                case (int)enMonths.November:
                                    productData.ProductPrice = reader.IsDBNull(reader.GetOrdinal("NovTP")) ? 0 : reader.GetDecimal(reader.GetOrdinal("NovTP"));
                                    break;
                                case (int)enMonths.December:
                                    productData.ProductPrice = reader.IsDBNull(reader.GetOrdinal("DecTP")) ? 0 : reader.GetDecimal(reader.GetOrdinal("DecTP"));
                                    break;
                                default:
                                    break;
                            }
                        }
                    }
                }
            }
            return productData;
        }



    }
    public class ProductList
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
    }
    public class Product
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Units { get; set; }
        public string UnitString { get; set; }
        public decimal Rate { get; set; }
        public string RateString { get; set; }
        public int Months { get; set; }
        public int Year { get; set; }
        public decimal? LastSixMnthAvgRate { get; set; }
        public string LastSixMnthAvgRateString { get; set; }
        public decimal? LastMnthRate { get; set; }
        public string LastMnthRateString { get; set; }
        public decimal? LastSixMnthAvgUnit { get; set; }
        public string LastSixMnthAvgUnitString { get; set; }
        public decimal? LastMnthUnit { get; set; }
        public string LastMnthUnitString { get; set; }
    }

    public class ProductUnitAsync
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public int Units { get; set; }
        public decimal Rate { get; set; }
        public int Months { get; set; }
        public int Year { get; set; }
        public int? LastSixMnthAvgRate { get; set; }
        public int? LastMnthRate { get; set; }
        public int? LastSixMnthAvgUnit { get; set; }
        public int? LastMnthUnit { get; set; }
    }
    public class FellowApprover
    {
        public int EmpId { get; set; }
        public string EmpIdName { get; set; }
        public int DsgId { get; set; }
        public string Designation { get; set; }
        public string Team { get; set; }
        public int TeamID { get; set; }
    }

    public class Team
    {
        public string TeamId { get; set; }
        public string TeamName { get; set; }
    }


    public class ProductPriceList
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal ProductPrice { get; set; }      

    }

}