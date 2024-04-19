using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using CRM_V5_API.Models.Modules.Setup;
using CRM_V5_API.Models.Security;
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

        public List<ProductList> GetAllProducts()
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("ConnectionString");
                List<ProductList> productList = new List<ProductList>();

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string GetProductDataSP = "select * from SS_Product_Setup";
                    SqlCommand cmd = new SqlCommand(GetProductDataSP, con);

                    using (SqlDataReader GetUserReader = cmd.ExecuteReader())
                    {
                        while (GetUserReader.Read())
                        {
                            ProductList productData = new ProductList();
                            productData.ProductId = GetUserReader["ProductID"].ToString();
                            productData.ProductName = GetUserReader["Product"].ToString();
                            productList.Add(productData);
                        }
                        GetUserReader.Close();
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
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            List<Product> productList = new List<Product>();
            Product prod = new Product();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string GetProductDataSP = "DD_SP_GetRateAndUnits";

                using (SqlCommand cmd = new SqlCommand(GetProductDataSP, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@productId", ProductId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Product productData = new Product();
                            productData.Units = Convert.ToDecimal(reader["Units"]);
                            productData.Rate = Convert.ToDecimal(reader["Rate"]);
                            productData.Months = Convert.ToInt32(reader["Month"]);
                            productData.Year = Convert.ToInt32(reader["Year"]);

                            productList.Add(productData);
                        }
                    }
                    if (productList.Any())
                    {
                        prod.LastMnthUnit = productList.Find(i => i.Months == (DateTime.Now.Month - 1) && i.Year == DateTime.Now.Year)?.Units;
                        prod.LastMnthRate = productList.Find(i => i.Months == (DateTime.Now.Month - 1) && i.Year == DateTime.Now.Year)?.Rate;
                        prod.LastSixMnthAvgUnit = decimal.Round(productList.Sum(i => i.Units) / 6);
                        prod.LastSixMnthAvgRate = decimal.Round(productList.Sum(i => i.Rate) / 6);
                    }

                }
            }
            return new Product()
            {
                LastMnthRate = prod?.LastMnthRate ?? 0,
                LastMnthUnit = prod?.LastMnthUnit ?? 0,
                LastSixMnthAvgRate = prod?.LastSixMnthAvgRate ?? 0,
                LastSixMnthAvgUnit = prod?.LastSixMnthAvgUnit ?? 0,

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
                    fellowApprover.EmpId = Convert.ToInt32(reader["EmpId"]);
                    fellowApprover.EmpIdName = reader["Name"].ToString();
                    fellowApprover.DsgId = Convert.ToInt32(reader["DsgId"]);
                    fellowApprover.Designation = reader["Designation"].ToString();
                    fellowApprover.Team = reader["Team"].ToString();

                    fellowApprovers.Add(fellowApprover);
                }

                reader.Close();
            }

            return fellowApprovers;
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
                    team.TeamId = reader["TeamId"].ToString();
                    team.TeamName = reader["Name"].ToString();
                    teams.Add(team);
                }
                reader.Close();
            }
            return teams;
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
                    DsgId = reader["DsgId"].ToString();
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
                        productData.ProductId = GetUserReader["ProductID"].ToString();
                        productData.ProductName = GetUserReader["Product"].ToString();
                        if (month == (int)enMonths.Jan)
                        {
                            productData.JanTP = Convert.ToDecimal(GetUserReader["JanTP"]);                            
                        }
                        else if(month == (int)enMonths.February)
                        {
                            productData.FebTP = Convert.ToDecimal(GetUserReader["FebTP"]);
                        }
                        else if (month == (int)enMonths.March)
                        {
                            productData.MarchTP = Convert.ToDecimal(GetUserReader["MarTP"]);
                        }
                        else if (month == (int)enMonths.April)
                        {
                            productData.AprilTP = Convert.ToDecimal(GetUserReader["AprTP"]);                         
                        }
                        else if (month == (int)enMonths.May)
                        {
                            productData.MayTP = Convert.ToDecimal(GetUserReader["MayTP"]);
                        }
                        else if (month == (int)enMonths.June)
                        {
                            productData.JuneTP = Convert.ToDecimal(GetUserReader["JunTP"]);
                        }
                        else if (month == (int)enMonths.July)
                        {
                            productData.JulyTP = Convert.ToDecimal(GetUserReader["JulTP"]);
                        }
                        else if (month == (int)enMonths.August)
                        {
                            productData.AugTP = Convert.ToDecimal(GetUserReader["AugTP"]);
                        }
                        else if (month == (int)enMonths.September)
                        {
                            productData.SepTP = Convert.ToDecimal(GetUserReader["SepTP"]);
                        }
                        else if (month == (int)enMonths.October)
                        {
                            productData.OctTP = Convert.ToDecimal(GetUserReader["OctTP"]);
                        }
                        else if (month == (int)enMonths.November)
                        {
                            productData.NovTP = Convert.ToDecimal(GetUserReader["NovTP"]);
                        }
                        else if (month == (int)enMonths.December)
                        {
                            productData.DecTP = Convert.ToDecimal(GetUserReader["DecTP"]);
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
        public decimal Units { get; set; }
        public decimal Rate { get; set; }
        public int Months { get; set; }
        public int Year { get; set; }
        public decimal? LastSixMnthAvgRate { get; set; }
        public decimal? LastMnthRate { get; set; }
        public decimal? LastSixMnthAvgUnit { get; set; }
        public decimal? LastMnthUnit { get; set; }
    }
    public class FellowApprover
    {
        public int EmpId { get; set; }
        public string EmpIdName { get; set; }
        public int DsgId { get; set; }
        public string Designation { get; set; }
        public string Team { get; set; }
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
        public decimal? JanTP { get; set; }
        public decimal? FebTP { get; set; }
        public decimal? MarchTP { get; set; }
        public decimal? AprilTP { get; set; }
        public decimal? MayTP { get; set; }
        public decimal? JuneTP { get; set; }
        public decimal? JulyTP { get; set; }
        public decimal? AugTP { get; set; }
        public decimal? SepTP { get; set; }
        public decimal? OctTP { get; set; }
        public decimal? NovTP { get; set; }
        public decimal? DecTP { get; set; }

    }

}