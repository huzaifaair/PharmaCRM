using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using CRM_V5_API.Models.Modules.Setup;
using CRM_V5_API.Models.Security;
using Softronic.ERP.DbCommon;
using SoftronicServices;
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
                        prod.LastMnthUnit = productList.Find(i => i.Months == (DateTime.Now.Month -1) && i.Year == DateTime.Now.Year)?.Units;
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



        public List<FellowApprover> GetFellowApprovers(string designationCode)
        {
            List<FellowApprover> fellowApprovers = new List<FellowApprover>();
            string connectionString = _configuration.GetConnectionString("ConnectionString").ToString();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM vEmployeeAll WHERE DsgCode = @DesignationCode";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@DesignationCode", designationCode);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    FellowApprover fellowApprover = new FellowApprover();
                    fellowApprover.DesignationId = reader["dsgId"].ToString();
                    fellowApprover.DesignationCode = reader["DsgCode"].ToString();
                    fellowApprover.Name = reader["Name"].ToString();
                    fellowApprover.TeamName = reader["Department"].ToString();

                    fellowApprovers.Add(fellowApprover);
                }

                reader.Close();

                foreach (var approver in fellowApprovers)
                {
                    if (!string.IsNullOrEmpty(approver.DesignationCode))
                    {
                        string roleQuery = "SELECT Role FROM SS_RoleDesignationMapping WHERE DsgIds = @DesignationId";
                        SqlCommand roleCmd = new SqlCommand(roleQuery, con);
                        roleCmd.Parameters.AddWithValue("@DesignationId", approver.DesignationId);

                        SqlDataReader roleReader = roleCmd.ExecuteReader();
                        if (roleReader.Read())
                        {
                            approver.Designation = roleReader["Role"].ToString();
                        }
                        roleReader.Close();
                    }
                }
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
        public string DesignationId { get; set; }
        public string DesignationCode { get; set; }
        public string Designation { get; set; }
        public string Name { get; set; }
        public string TeamName { get; set; }
    }

    public class Team
    {
        public string TeamId { get; set; }
        public string TeamName { get; set; }
    }
}