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
using static CRM_V5_API.Controllers.Security.SecurityController;
using static CRM_V5_API.Models.Modules.Master.DistrictManagement;
using static CRM_V5_API.Models.Modules.Setup.TeamComponent;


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

                    string GetProductDataSP = "DD_SP_GETPRODUCTDATA";
                    SqlCommand cmd = new SqlCommand(GetProductDataSP, con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader GetUserReader = cmd.ExecuteReader())
                    {
                        while (GetUserReader.Read())
                        {
                            ProductList productData = new ProductList();
                            productData.ProductId = GetUserReader["ProductID"].ToString();
                            productData.ProductName = GetUserReader["Product"].ToString();
                            productData.FiscalYearToDate = Convert.ToDateTime(GetUserReader["FiscalYearToDate"]);

                            productList.Add(productData);
                        }

                        // Close the data reader before proceeding
                        GetUserReader.Close();

                        // Perform additional actions after closing the data reader
                        foreach (var productData in productList)
                        {
                            string productId = productData.ProductId;
                            string GetUnits = "SELECT TOP 1 Units, Rate FROM SS_Vw_Sales WHERE [3S ProductID] = @ProductId ORDER BY InvoiceDate DESC";

                            using (SqlCommand salesCmd = new SqlCommand(GetUnits, con))
                            {
                                salesCmd.Parameters.AddWithValue("@ProductId", productId);
                                using (SqlDataReader salesReader = salesCmd.ExecuteReader())
                                {
                                    if (salesReader.Read())
                                    {
                                        productData.Units = Convert.ToInt32(salesReader["Units"]);
                                        productData.Rate = Convert.ToDecimal(salesReader["Rate"]);
                                    }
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

        public Product GetProductUnitsAndRate(string productId)
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString").ToString();
            Product prod = new Product();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT TOP 1 Units, Rate FROM SS_Vw_Sales WHERE [3S ProductID] = '" + productId + "' ORDER BY InvoiceDate DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ProductId", productId);

                con.Open();
                SqlDataReader GetUnitReader = cmd.ExecuteReader();
                if (GetUnitReader.Read())
                {
                    int units = Convert.ToInt32(GetUnitReader["Units"]);
                    decimal rate = Convert.ToDecimal(GetUnitReader["Rate"]);

                    prod.Units = units;
                    prod.Rate = rate;
                }
                GetUnitReader.Close();
            }
            return prod;
        }



    }
    public class ProductList
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public DateTime FiscalYearToDate { get; set; }
        public int Units { get; set; }
        public decimal Rate { get; set; }
    }
    public class Product
    {
        public decimal Units { get; set; }
        public decimal Rate { get; set; }
    }
    public class FellowApprover
    {
        public string DesignationId { get; set; }
        public string DesignationCode { get; set; }
        public string Designation { get; set; }
        public string Name { get; set; }
    }

    public class Team
    {
        public string TeamId { get; set; }
        public string TeamName { get; set; }
    }
}