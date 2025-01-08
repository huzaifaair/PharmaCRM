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
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    foreach (var teamId in teams)
                    {
                        string _sp = "DD_SP_GETTeamsProducts";
                        using (SqlCommand cmd = new SqlCommand(_sp, con))
                        {
                            cmd.CommandTimeout = 0;
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add(new SqlParameter("@TeamId", SqlDbType.Int) { Value = teamId });
                            
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    ProductList productData = new ProductList
                                    {
                                        ProductId = reader.TryGetValue<string>("ProductID"),
                                        ProductName = reader.TryGetValue<string>("Product")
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
                // Log the exception
                return null;
            }
        }
        public Product GetUnitsAndRate(string ProductId)
        {
            productDataTable = new DataTable();
            List<ProductUnitAsync> productList = new List<ProductUnitAsync>();
            Product prod = new Product();
            try
            {
                    LogHelper.Info("In GetUnitsAndRate");
                    string connectionString = _configuration.GetConnectionString("ConnectionString");

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        if(con.State == ConnectionState.Closed)
                        { 
                            con.Open();
                        }
                        string GetProductDataSP = "DD_SP_GetRateAndUnits";

                        using (SqlCommand cmd = new SqlCommand(GetProductDataSP, con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.CommandTimeout = 0;
                            cmd.Parameters.AddWithValue("@productId", ProductId);

                            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                            {
                                if(da != null)
                                { 
                                    da.Fill(productDataTable);
                                    LogHelper.Info("In GetUnitsAndRate successfully get from dt : ");
                                }
                            }
                        }
                    }
                if(productDataTable != null && productDataTable.Rows.Count > 0)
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

                    // Add filtered and mapped products to productList
                    //productList.AddRange(query);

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
                Console.WriteLine($"Exception occurred: {ex.Message}");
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
                LastSixMnthAvgUnitString= prod.LastSixMnthAvgUnitString ?? string.Empty,
                LastSixMnthAvgRateString= prod.LastSixMnthAvgRateString ?? string.Empty,
                LastMnthRateString= prod.LastMnthRateString ?? string.Empty,
                LastMnthUnitString= prod.LastMnthUnitString ?? string.Empty,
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

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                        {
                            con.Open();
                        }
                        string GetProductDataSP = "DD_SP_GetRateAndUnitsAsync";

                        using (SqlCommand cmd = new SqlCommand(GetProductDataSP, con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.CommandTimeout = 0;

                            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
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

                // Add filtered and mapped products to productList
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

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                        {
                            con.Open();
                        }
                        string GetProductDataSP = "DD_SP_GetRateAndUnitsAsync";

                        using (SqlCommand cmd = new SqlCommand(GetProductDataSP, con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.CommandTimeout = 0;
                            cmd.Parameters.AddWithValue("@ProductIds" , ProductId);

                            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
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

                // Add filtered and mapped products to productList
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
        
        public List<FellowApprover> GetFellowApprovers(int designationCode, int teamId)
        {
            List<FellowApprover> fellowApprovers = new List<FellowApprover>();
            string connectionString = _configuration.GetConnectionString("ConnectionString").ToString();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _spName = "DD_Get_TeamEmpAll";
                SqlCommand cmd = new SqlCommand(_spName, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DsgId", designationCode);
                cmd.Parameters.AddWithValue("@TeamId", teamId);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    FellowApprover fellowApprover = new FellowApprover();
                    fellowApprover.EmpId = reader.TryGetValue<int>("EmpId");
                    fellowApprover.EmpIdName = reader.TryGetValue<string>("Name");
                    fellowApprover.DsgId = reader.TryGetValue<int>("DsgId");
                    fellowApprover.Designation = reader.TryGetValue<string>("Designation");
                    fellowApprover.Team = reader.TryGetValue<string>("Team");
                    fellowApprover.TeamID = teamId;

                    fellowApprovers.Add(fellowApprover);
                }

                reader.Close();
            }

            return fellowApprovers.OrderBy(x=> x.EmpIdName).ToList();
        }

        public List<Team> GetAllTeams()
        {
            List<Team> teams = new List<Team>();
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DD_SP_GETTeams";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Team team = new Team();
                    team.TeamId = reader.TryGetValue<string>("TeamId");
                    team.TeamName = reader.TryGetValue<string>("Name");
                    teams.Add(team);
                }
                reader.Close();
            }
            return teams.OrderBy(x => x.TeamName).ToList();
        }
        public string GetDsgIdAgainstEmpId(int empId)
        {
            string DsgId = string.Empty;
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DD_Get_DesIdEmpAll";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpId", empId);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    DsgId = reader.TryGetValue<string>("DsgId");
                }
                reader.Close();
            }
            return DsgId;
        }


        public ProductPriceList GetProductPrice(string productId)
        {
            ProductPriceList productData = new ProductPriceList();
            string connectionString = _configuration.GetConnectionString("ConnectionString");            
            
            var month = DateTime.Now.Month;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string GetProductDataSP = "DD_SP_GetProductPrice";

                SqlCommand cmd = new SqlCommand(GetProductDataSP, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProductID", productId);

                using (SqlDataReader GetUserReader = cmd.ExecuteReader())
                {

                    if (GetUserReader.Read())
                    {
                        productData.ProductId = GetUserReader.TryGetValue<string>("ProductID");
                        productData.ProductName = GetUserReader.TryGetValue<string>("Product");

                        switch (month)
                        {
                            case (int)enMonths.Jan:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("JanTP");
                                break;
                            case (int)enMonths.February:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("FebTP");
                                break;
                            case (int)enMonths.March:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("MarTP");
                                break;
                            case (int)enMonths.April:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("AprTP");
                                break;
                            case (int)enMonths.May:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("MayTP");
                                break;
                            case (int)enMonths.June:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("JunTP");
                                break;
                            case (int)enMonths.July:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("JulTP");
                                break;
                            case (int)enMonths.August:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("AugTP");
                                break;
                            case (int)enMonths.September:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("SepTP");
                                break;
                            case (int)enMonths.October:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("OctTP");
                                break;
                            case (int)enMonths.November:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("NovTP");
                                break;
                            case (int)enMonths.December:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("DecTP");
                                break;
                            default:                                
                                break;
                        }

                    }
                    GetUserReader.Close();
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