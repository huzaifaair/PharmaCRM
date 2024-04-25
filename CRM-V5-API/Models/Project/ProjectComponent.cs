using CRM_V5_API.Models.MedicalStore;
using CRM_V5_API.Models.Product;
using Org.BouncyCastle.Ocsp;
using SoftronicServices;
using StackExchange.Redis;
using System.Collections.Generic;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.Reflection.PortableExecutable;
using System.Transactions;
using static CRM_V5_API.Controllers.Security.SecurityController;
using static CRM_V5_API.Models.Modules.Setup.TeamComponent;
using static CRM_V5_API.Models.Project.ProjectComponent;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using CRM_V5_API.Models.Modules.Setup;
using Org.BouncyCastle.Asn1.Ocsp;
using Pipelines.Sockets.Unofficial.Arenas;

namespace CRM_V5_API.Models.Project
{
    public class ProjectComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);
        //static readonly DataServices dataService = new DataServices(_configuration);

        public ProjectComponent(IConfiguration configuration)
        {
            //_configuration = configuration;
            string connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
        }
        public DAS_DD_Project CreateProject(DAS_DD_Project project, string role)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string insertProcedure = "DD_SP_InsertProject";
                SqlCommand cmd = new SqlCommand(insertProcedure, con);
                cmd.CommandType = CommandType.StoredProcedure;

                project.ProjectStatus = (int)enProjectStatus.PendingAtSM;
                project.CreatedBy = role;

                cmd.Parameters.AddWithValue("@TerritoryId", project.TerritoryId);
                cmd.Parameters.AddWithValue("@SPO_Name", project.SPO_Name);
                cmd.Parameters.AddWithValue("@CustomerName", project.CustomerDetail.CustomerName);
                cmd.Parameters.AddWithValue("@CustomerCode", project.CustomerDetail.CustomerCode);
                cmd.Parameters.AddWithValue("@CustomerSpeciality", project.CustomerDetail.Speciality);
                cmd.Parameters.AddWithValue("@CustomerCity", project.CustomerDetail.City);
                cmd.Parameters.AddWithValue("@LastClosingMonth", project.LastClosingMonth);
                cmd.Parameters.AddWithValue("@TrackingRequest", project.TrackingRequest);
                cmd.Parameters.AddWithValue("@ProjectDuration", project.ProjectDuration);
                cmd.Parameters.AddWithValue("@ProjectStatusId", project.ProjectStatus);
                cmd.Parameters.AddWithValue("@CreatedBy", role);

                if (project.RequestCreatedOn < SqlDateTime.MinValue.Value || project.RequestCreatedOn > SqlDateTime.MaxValue.Value)
                    throw new ArgumentException("RequestCreatedOn is not within valid range.");
                else
                    cmd.Parameters.AddWithValue("@RequestCreatedOn", project.RequestCreatedOn);

                con.Open();

                SqlParameter projectIdParam = new SqlParameter("@ProjectId", SqlDbType.Int);
                projectIdParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(projectIdParam);

                cmd.ExecuteNonQuery();

                int projectId = Convert.ToInt32(projectIdParam.Value);

                project.ProjectId = projectId;

                if (project.MedicalStores.Count() > 0)
                {
                    foreach (var medicalStore in project.MedicalStores)
                    {
                        SaveMedicalStores(con, project.ProjectId, project.MedicalStores);
                    }
                }

                if (project.Products.Count() > 0)
                {
                    foreach (var product in project.Products)
                    {
                        SaveProjectProducts(con, project.ProjectId, project.Products);
                    }
                }

                if (project.Teams.Count() > 0)
                {
                    foreach (var team in project.Teams)
                    {
                        string connectionString1 = _configuration.GetConnectionString("connectionString").ToString();
                        using (SqlConnection con1 = new SqlConnection(connectionString1))
                        {
                            SaveTeams(con1, projectId, project.Teams);
                        }
                    }
                }
            }
            return project;
        }
        public void SaveProjectProducts(SqlConnection con, int projectId, List<ProjectProduct> products)
        {
            foreach (var product in products)
            {
                int productId = SaveProduct(con, projectId, product);


                if (product.CompetitorProducts != null && product.CompetitorProducts.Count > 0)
                {
                    foreach (var competitorProduct in product.CompetitorProducts)
                    {
                        SaveCompetitorProduct(product.ProductId, competitorProduct);
                    }
                }
            }
        }

        private void SaveMedicalStores(SqlConnection con, int projectId, List<ProjectMedicalStore> medicalStores)
        {

            string insertQuery = @"INSERT INTO DAS_DD_ProjMedical (ProjectId, MedicalStoreId, SalesShare)
                           VALUES (@ProjectId, @MedicalStoreId, @SalesShare)";
            SqlCommand cmd = new SqlCommand(insertQuery, con);

            foreach (var store in medicalStores)
            {
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ProjectId", projectId);
                cmd.Parameters.AddWithValue("@MedicalStoreId", store.MedicalStoreId);
                cmd.Parameters.AddWithValue("@SalesShare", store.SalesShare);

                cmd.ExecuteNonQuery();
            }
        }

        private int SaveProduct(SqlConnection con, int projectId, ProjectProduct product)
        {
            string insertProductQuery = "DD_SP_InsertProjProduct";
            int productId = 0;

            using (con)
            {
                using (SqlCommand cmd = new SqlCommand(insertProductQuery, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ProjectId", projectId);
                    cmd.Parameters.AddWithValue("@Units", product.Units);
                    cmd.Parameters.AddWithValue("@Value", product.Value);

                    SqlParameter productIdParam = new SqlParameter("@ProductId", SqlDbType.Int);
                    productIdParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(productIdParam);

                    cmd.ExecuteNonQuery();
                    productId = Convert.ToInt32(productIdParam.Value);
                }
            }
            return productId;
        }


        private void SaveTeams(SqlConnection con, int projectId, List<ProjectTeam> teams)
        {
            string insertQuery = @"INSERT INTO DAS_DD_ProjTeams (FK_TeamId, FK_DAS_DD_ProjectId, EmployeeId)
                           VALUES (@FK_TeamId, @FK_DAS_DD_ProjectId, @EmployeeId)";
            SqlCommand cmd = new SqlCommand(insertQuery, con);

            foreach (var team in teams)
            {
                con.Open();
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@FK_TeamId", team.TeamId);
                cmd.Parameters.AddWithValue("@FK_DAS_DD_ProjectId", projectId);
                cmd.Parameters.AddWithValue("@EmployeeId", team.FellowApproverId);

                cmd.ExecuteNonQuery();
            }
        }

        private void SaveCompetitorProduct(string productId, CompetitorProducts competitorProduct)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string InsertCompetitorProduct = "DD_SP_InsertCompetitorProduct";

                using (SqlCommand cmd = new SqlCommand(InsertCompetitorProduct, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ProductId", productId);
                    cmd.Parameters.AddWithValue("@ProductName", competitorProduct.Name);
                    cmd.Parameters.AddWithValue("@Units", competitorProduct.Units);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<ProjectDetails> GetPendingProjectAtMyEnd(int projectStatusId, int teamId)
        {
            List<ProjectDetails> projectDetails = new List<ProjectDetails>();
            ProductComponent pc = new ProductComponent(_configuration);
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("DD_SP_GetPendingProjectsAtMyEnd", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProjectStatusId", projectStatusId);
                    cmd.Parameters.AddWithValue("@TeamId", teamId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int projectId = reader.GetInt32(reader.GetOrdinal("ProjectId"));

                            ProjectDetails project = projectDetails.FirstOrDefault(p => p.ProjectId == projectId);

                            if (project == null)
                            {
                                project = new ProjectDetails
                                {
                                    ProjectId = projectId,
                                    TerritoryName = reader.IsDBNull(reader.GetOrdinal("TerritoryName")) ? "" : reader.GetString(reader.GetOrdinal("TerritoryName")),
                                    SPO_Name = reader.IsDBNull(reader.GetOrdinal("SPO_Name")) ? "" : reader.GetString(reader.GetOrdinal("SPO_Name")),
                                    CustomerName = reader.IsDBNull(reader.GetOrdinal("CustomerName")) ? "" : reader.GetString(reader.GetOrdinal("CustomerName")),
                                    Speciality = reader.IsDBNull(reader.GetOrdinal("CustomerSpeciality")) ? "" : reader.GetString(reader.GetOrdinal("CustomerSpeciality")),
                                    City = reader.IsDBNull(reader.GetOrdinal("CustomerCity")) ? "" : reader.GetString(reader.GetOrdinal("CustomerCity")),
                                    RequestCreatedOn = reader.IsDBNull(reader.GetOrdinal("RequestCreatedOn")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("RequestCreatedOn")),
                                    TeamName = reader.IsDBNull(reader.GetOrdinal("Name")) ? "" : reader.GetString(reader.GetOrdinal("Name")),
                                    ProductLists = new List<ProjectList>(),
                                    SumOfProducts = new SumOfProducts()
                                };
                                projectDetails.Add(project);
                            }

                            string productId = reader.IsDBNull(reader.GetOrdinal("ProductId")) ? "" : reader.GetString(reader.GetOrdinal("ProductId"));
                            ProjectList product = project.ProductLists.FirstOrDefault(p => p.ProductId == productId);

                            if (product == null)
                            {
                                product = new ProjectList
                                {
                                    ProductId = reader.IsDBNull(reader.GetOrdinal("ProductId")) ? "" : reader.GetString(reader.GetOrdinal("ProductId")),
                                    ProductName = reader.IsDBNull(reader.GetOrdinal("Product")) ? "" : reader.GetString(reader.GetOrdinal("Product")),
                                    NextSixMnthRate = reader.IsDBNull(reader.GetOrdinal("Value")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Value")),
                                    NextMnthUnit = reader.IsDBNull(reader.GetOrdinal("Units")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Units")),
                                    CompetitorProducts = new List<CompititorList>(),
                                };
                                project.ProductLists.Add(product);
                            }

                            product.CompetitorProducts.Add(new CompititorList
                            {
                                Name = reader.IsDBNull(reader.GetOrdinal("CP_NAME")) ? "" : reader.GetString(reader.GetOrdinal("CP_NAME")),
                                Units = reader.IsDBNull(reader.GetOrdinal("Units")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Units"))
                            });

                            foreach (var existingProject in projectDetails)
                            {
                                if (existingProject.ProductLists != null && existingProject.ProductLists.Count > 0)
                                {
                                    foreach (var products in existingProject.ProductLists)
                                    {
                                        var UnitsandRate = pc.GetUnitsAndRate(products.ProductId);

                                        products.LastSixMnthAvgRate = UnitsandRate?.LastSixMnthAvgRate ?? 0;
                                        products.LastSixMnthAvgUnit = UnitsandRate?.LastSixMnthAvgUnit ?? 0;
                                        products.LastMnthRate = UnitsandRate?.LastMnthRate ?? 0;
                                        products.LastMnthUnit = UnitsandRate?.LastMnthUnit ?? 0;

                                        existingProject.SumOfProducts.UpdateWithProduct(products);
                                    }
                                }
                            }

                        }
                    }
                }

                return projectDetails;
            }
        }

        public DAS_DD_Project EditProject(int projectId, DAS_DD_Project projectData)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string updateProject = "DD_SP_UpdateProject";

                SqlCommand cmd = new SqlCommand(updateProject, con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@SPO_Name", projectData.SPO_Name);
                cmd.Parameters.AddWithValue("@TerritoryId", projectData.TerritoryId);
                cmd.Parameters.AddWithValue("@CustomerName", projectData.CustomerDetail.CustomerName);
                cmd.Parameters.AddWithValue("@CustomerCode", projectData.CustomerDetail.CustomerCode);
                cmd.Parameters.AddWithValue("@CustomerSpeciality", projectData.CustomerDetail.Speciality);
                cmd.Parameters.AddWithValue("@CustomerCity", projectData.CustomerDetail.City);
                cmd.Parameters.AddWithValue("@LastClosingMonth", projectData.LastClosingMonth);
                cmd.Parameters.AddWithValue("@TrackingRequest", projectData.TrackingRequest);
                cmd.Parameters.AddWithValue("@ProjectDuration", projectData.ProjectDuration);
                cmd.Parameters.AddWithValue("@ProjectStatusId", projectData.ProjectStatus);
                cmd.Parameters.AddWithValue("@ProjectId", projectId);
                cmd.Parameters.AddWithValue("@CreatedBy", projectData.CreatedBy);

                if (projectData.RequestCreatedOn < SqlDateTime.MinValue.Value || projectData.RequestCreatedOn > SqlDateTime.MaxValue.Value)
                    throw new ArgumentException("RequestCreatedOn is not within valid range.");
                else
                    cmd.Parameters.AddWithValue("@RequestCreatedOn", projectData.RequestCreatedOn);

                con.Open();
                cmd.ExecuteNonQuery();

                projectData.ProjectId = projectId;

                if (projectData.MedicalStores.Count() > 0)
                {
                    foreach (var medicalStore in projectData.MedicalStores)
                    {
                        UpdateMedicalStores(con, projectId, projectData.MedicalStores);
                    }
                }

                if (projectData.Products.Count() > 0)
                {
                    foreach (var product in projectData.Products)
                    {
                        UpdateProjectProducts(con, projectData.ProjectId, projectData.Products);
                    }
                }

                if (projectData.Teams.Count() > 0)
                {
                    foreach (var team in projectData.Teams)
                    {
                        string connectionString1 = _configuration.GetConnectionString("connectionString").ToString();
                        using (SqlConnection con1 = new SqlConnection(connectionString1))
                        {
                            UpdateTeams(con1, projectId, projectData.Teams);
                        }
                    }
                }

            }
            return projectData;
        }
        private void UpdateMedicalStores(SqlConnection con, int projectId, List<ProjectMedicalStore> medicalStores)
        {
            string updateQuery = "DD_SP_UpdateProjMedical";

            using (SqlCommand cmd = new SqlCommand(updateQuery, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                foreach (var store in medicalStores)
                {
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@ProjectId", projectId);
                    cmd.Parameters.AddWithValue("@MedicalStoreId", store.MedicalStoreId);
                    cmd.Parameters.AddWithValue("@SalesShare", store.SalesShare);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateProjectProducts(SqlConnection con, int projectId, List<ProjectProduct> products)
        {
            foreach (var product in products)
            {
                string productId = UpdateProduct(con, projectId, product);
                if (product.CompetitorProducts != null && product.CompetitorProducts.Count > 0)
                {
                    foreach (var competitorProduct in product.CompetitorProducts)
                    {
                        UpdateCompetitorProduct(productId, competitorProduct);
                    }
                }
            }
        }

        private string UpdateProduct(SqlConnection con, int projectId, ProjectProduct product)
        {
            string updateProductQuery = "DD_SP_UpdateProjProduct";

            using (SqlCommand cmd = new SqlCommand(updateProductQuery, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProjectId", projectId);
                cmd.Parameters.AddWithValue("@ProductId", product.ProductId);
                cmd.Parameters.AddWithValue("@Units", product.Units);
                cmd.Parameters.AddWithValue("@Value", product.Value);


                cmd.ExecuteNonQuery();

                return product.ProductId;
            }
        }

        private void UpdateCompetitorProduct(string productId, CompetitorProducts competitorProduct)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string updateCompetitorProductQuery = "DD_SP_UpdateCompetitorProduct";

                using (SqlCommand cmd = new SqlCommand(updateCompetitorProductQuery, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProductId", productId);
                    cmd.Parameters.AddWithValue("@ProductName", competitorProduct.Name);
                    cmd.Parameters.AddWithValue("@Units", competitorProduct.Units);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void UpdateTeams(SqlConnection con, int projectId, List<ProjectTeam> teams)
        {

            if (teams == null || teams.Count == 0)
            {
                return;
            }

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            string query = "DD_SP_UpdateProjTeams";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter teamIdParam = cmd.Parameters.Add("@FK_TeamId", SqlDbType.Int);
                cmd.Parameters.Add("@FK_DAS_DD_ProjectId", SqlDbType.Int).Value = projectId;
                cmd.Parameters.Add("@EmployeeId", SqlDbType.Int);

                foreach (var team in teams)
                {
                    teamIdParam.Value = team.TeamId;
                    if (team.FellowApproverId == null)
                    {
                        cmd.Parameters["@EmployeeId"].Value = DBNull.Value;
                    }
                    else
                    {
                        cmd.Parameters["@EmployeeId"].Value = team.FellowApproverId;
                    }

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<ProjectDetails> GetProjectList(string teamId, string roleUser, int status)
        {
            List<ProjectDetails> projectDetails = new List<ProjectDetails>();
            ProductComponent pc = new ProductComponent(_configuration);
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string query = string.Empty;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                if (status == (int)enStatusList.PendingAtMyTerritories)
                {
                    if (roleUser == "spo")
                    {
                        query = "SELECT  P.ProjectId,Pr.ProductID, cp.ProductId as CP_ID, cp.ProductName as CP_NAME,cp.Units,tr.TerritoryName, p.SPO_Name,p.RequestCreatedOn,p.CustomerName,p.CustomerSpeciality," +
                             "p.CustomerCity,    SS_Product_Setup.Product,    pr.Units, pr.Value,    st.Name,   p.UserRole FROM " +
                             "DAS_DD_Project AS P JOIN DAS_DD_ProjProduct AS Pr ON P.ProjectId = Pr.ProjectId JOIN DAS_DD_CompetitorProduct AS cp ON Pr.ProductId = cp.ProductId" +
                             "JOIN tblTerritoryMasterNew AS tr ON P.TerritoryId = tr.TerritoryId JOIN SS_Product_Setup ON SS_Product_Setup.ProductID = Pr.ProductId JOIN DAS_DD_ProjTeams AS t ON P.ProjectId = t.FK_DAS_DD_ProjectId " +
                             "JOIN  SS_Team AS st ON t.FK_TeamId = st.TeamId WHERE  P.ProjectStatusId IN (1,2,4,5,6,7)  AND t.FK_TeamId = @FK_TeamId AND p.UserRole = 'spo' AND SS_Product_Setup.FiscalYearToDate = (SELECT MAX(SS_Product_Setup.FiscalYearToDate)" +
                             " FROM SS_Product_Setup WHERE SS_Product_Setup.ProductID = Pr.ProductId);";
                    }
                    else if (roleUser == "dsm")
                    {
                        query = "SELECT  P.ProjectId,Pr.ProductID, cp.ProductId as CP_ID, cp.ProductName as CP_NAME,cp.Units,tr.TerritoryName, p.SPO_Name,p.RequestCreatedOn,p.CustomerName,p.CustomerSpeciality," +
                           "p.CustomerCity,    SS_Product_Setup.Product,    pr.Units, pr.Value,    st.Name,   p.UserRole FROM " +
                           "DAS_DD_Project AS P JOIN DAS_DD_ProjProduct AS Pr ON P.ProjectId = Pr.ProjectId JOIN DAS_DD_CompetitorProduct AS cp ON Pr.ProductId = cp.ProductId" +
                           "JOIN tblTerritoryMasterNew AS tr ON P.TerritoryId = tr.TerritoryId JOIN SS_Product_Setup ON SS_Product_Setup.ProductID = Pr.ProductId JOIN DAS_DD_ProjTeams AS t ON P.ProjectId = t.FK_DAS_DD_ProjectId " +
                           "JOIN  SS_Team AS st ON t.FK_TeamId = st.TeamId WHERE  P.ProjectStatusId IN (1,2,4,5,6,7)  AND t.FK_TeamId = @FK_TeamId AND p.UserRole = 'spo' OR  p.UserRole = 'dsm' AND SS_Product_Setup.FiscalYearToDate = (SELECT MAX(SS_Product_Setup.FiscalYearToDate)" +
                           " FROM SS_Product_Setup WHERE SS_Product_Setup.ProductID = Pr.ProductId);";
                    }
                    else if (roleUser == "sm")
                    {
                        query = "SELECT  P.ProjectId,Pr.ProductID, cp.ProductId as CP_ID, cp.ProductName as CP_NAME,cp.Units,tr.TerritoryName, p.SPO_Name,p.RequestCreatedOn,p.CustomerName,p.CustomerSpeciality," +
                                "p.CustomerCity,    SS_Product_Setup.Product,    pr.Units, pr.Value,    st.Name,   p.UserRole FROM " +
                                "DAS_DD_Project AS P JOIN DAS_DD_ProjProduct AS Pr ON P.ProjectId = Pr.ProjectId JOIN DAS_DD_CompetitorProduct AS cp ON Pr.ProductId = cp.ProductId" +
                                "JOIN tblTerritoryMasterNew AS tr ON P.TerritoryId = tr.TerritoryId JOIN SS_Product_Setup ON SS_Product_Setup.ProductID = Pr.ProductId JOIN DAS_DD_ProjTeams AS t ON P.ProjectId = t.FK_DAS_DD_ProjectId " +
                                "JOIN  SS_Team AS st ON t.FK_TeamId = st.TeamId WHERE  P.ProjectStatusId IN (1,2,4,5,6,7)  AND t.FK_TeamId = @FK_TeamId AND SS_Product_Setup.FiscalYearToDate = (SELECT MAX(SS_Product_Setup.FiscalYearToDate)" +
                                " FROM SS_Product_Setup WHERE SS_Product_Setup.ProductID = Pr.ProductId);";

                    }
                }
                else if (status == (int)enStatusList.Approved)
                {
                    if (roleUser == "spo")
                    {
                        query = "SELECT  P.ProjectId,Pr.ProductID, cp.ProductId as CP_ID, cp.ProductName as CP_NAME,cp.Units,tr.TerritoryName, p.SPO_Name,p.RequestCreatedOn,p.CustomerName,p.CustomerSpeciality," +
                                "p.CustomerCity,    SS_Product_Setup.Product,    pr.Units, pr.Value,    st.Name,   p.UserRole FROM " +
                                "DAS_DD_Project AS P JOIN DAS_DD_ProjProduct AS Pr ON P.ProjectId = Pr.ProjectId JOIN DAS_DD_CompetitorProduct AS cp ON Pr.ProductId = cp.ProductId" +
                                "JOIN tblTerritoryMasterNew AS tr ON P.TerritoryId = tr.TerritoryId JOIN SS_Product_Setup ON SS_Product_Setup.ProductID = Pr.ProductId JOIN DAS_DD_ProjTeams AS t ON P.ProjectId = t.FK_DAS_DD_ProjectId " +
                                "JOIN  SS_Team AS st ON t.FK_TeamId = st.TeamId WHERE  P.ProjectStatusId = 3  AND t.FK_TeamId = @FK_TeamId AND p.UserRole = 'spo' AND SS_Product_Setup.FiscalYearToDate = (SELECT MAX(SS_Product_Setup.FiscalYearToDate)" +
                                " FROM SS_Product_Setup WHERE SS_Product_Setup.ProductID = Pr.ProductId);";
                    }
                    else if (roleUser == "dsm")
                    {
                        query = "SELECT  P.ProjectId,Pr.ProductID, cp.ProductId as CP_ID, cp.ProductName as CP_NAME,cp.Units,tr.TerritoryName, p.SPO_Name,p.RequestCreatedOn,p.CustomerName,p.CustomerSpeciality," +
                                "p.CustomerCity,    SS_Product_Setup.Product,    pr.Units, pr.Value,    st.Name,   p.UserRole FROM " +
                                "DAS_DD_Project AS P JOIN DAS_DD_ProjProduct AS Pr ON P.ProjectId = Pr.ProjectId JOIN DAS_DD_CompetitorProduct AS cp ON Pr.ProductId = cp.ProductId" +
                                "JOIN tblTerritoryMasterNew AS tr ON P.TerritoryId = tr.TerritoryId JOIN SS_Product_Setup ON SS_Product_Setup.ProductID = Pr.ProductId JOIN DAS_DD_ProjTeams AS t ON P.ProjectId = t.FK_DAS_DD_ProjectId " +
                                "JOIN  SS_Team AS st ON t.FK_TeamId = st.TeamId WHERE  P.ProjectStatusId = 3  AND t.FK_TeamId = @FK_TeamId AND p.UserRole = 'spo' OR p.UserRole = 'dsm' AND SS_Product_Setup.FiscalYearToDate = (SELECT MAX(SS_Product_Setup.FiscalYearToDate)" +
                                " FROM SS_Product_Setup WHERE SS_Product_Setup.ProductID = Pr.ProductId);";
                    }
                    else if (roleUser == "sm")
                    {

                        query = "SELECT  P.ProjectId,Pr.ProductID, cp.ProductId as CP_ID, cp.ProductName as CP_NAME,cp.Units,tr.TerritoryName, p.SPO_Name,p.RequestCreatedOn,p.CustomerName,p.CustomerSpeciality," +
                                "p.CustomerCity,    SS_Product_Setup.Product,    pr.Units, pr.Value,    st.Name,   p.UserRole FROM " +
                                "DAS_DD_Project AS P JOIN DAS_DD_ProjProduct AS Pr ON P.ProjectId = Pr.ProjectId JOIN DAS_DD_CompetitorProduct AS cp ON Pr.ProductId = cp.ProductId" +
                                "JOIN tblTerritoryMasterNew AS tr ON P.TerritoryId = tr.TerritoryId JOIN SS_Product_Setup ON SS_Product_Setup.ProductID = Pr.ProductId JOIN DAS_DD_ProjTeams AS t ON P.ProjectId = t.FK_DAS_DD_ProjectId " +
                                "JOIN  SS_Team AS st ON t.FK_TeamId = st.TeamId WHERE  P.ProjectStatusId = 3  AND t.FK_TeamId = @FK_TeamId AND SS_Product_Setup.FiscalYearToDate = (SELECT MAX(SS_Product_Setup.FiscalYearToDate)" +
                                " FROM SS_Product_Setup WHERE SS_Product_Setup.ProductID = Pr.ProductId);";
                    }
                }
                else if (status == (int)enStatusList.Rejected)
                {
                    if (roleUser == "spo")
                    {

                        query = "SELECT P.ProjectId, Pr.ProductID, cp.ProductId as CP_ID, cp.ProductName as CP_NAME, cp.Units, tr.TerritoryName, p.SPO_Name, p.RequestCreatedOn, p.CustomerName, p.CustomerSpeciality, " +
         "p.CustomerCity, SS_Product_Setup.Product, pr.Units, pr.Value, st.Name, p.UserRole FROM " +
         "DAS_DD_Project AS P JOIN DAS_DD_ProjProduct AS Pr ON P.ProjectId = Pr.ProjectId JOIN DAS_DD_CompetitorProduct AS cp ON Pr.ProductId = cp.ProductId " +
         "JOIN tblTerritoryMasterNew AS tr ON P.TerritoryId = tr.TerritoryId JOIN SS_Product_Setup ON SS_Product_Setup.ProductID = Pr.ProductId JOIN DAS_DD_ProjTeams AS t ON P.ProjectId = t.FK_DAS_DD_ProjectId " +
         "JOIN SS_Team AS st ON t.FK_TeamId = st.TeamId WHERE P.ProjectStatusId IN (8, 9, 10, 11, 12, 13) AND t.FK_TeamId = @FK_TeamId AND (p.UserRole = 'spo') " +
         "AND SS_Product_Setup.FiscalYearToDate = (SELECT MAX(SS_Product_Setup.FiscalYearToDate) FROM SS_Product_Setup WHERE SS_Product_Setup.ProductID = Pr.ProductId);";

                    }
                    else if (roleUser == "dsm")
                    {

                        query = "SELECT P.ProjectId, Pr.ProductID, cp.ProductId as CP_ID, cp.ProductName as CP_NAME, cp.Units, tr.TerritoryName, p.SPO_Name, p.RequestCreatedOn, p.CustomerName, p.CustomerSpeciality, " +
              "p.CustomerCity, SS_Product_Setup.Product, pr.Units, pr.Value, st.Name, p.UserRole FROM " +
              "DAS_DD_Project AS P JOIN DAS_DD_ProjProduct AS Pr ON P.ProjectId = Pr.ProjectId JOIN DAS_DD_CompetitorProduct AS cp ON Pr.ProductId = cp.ProductId " +
              "JOIN tblTerritoryMasterNew AS tr ON P.TerritoryId = tr.TerritoryId JOIN SS_Product_Setup ON SS_Product_Setup.ProductID = Pr.ProductId JOIN DAS_DD_ProjTeams AS t ON P.ProjectId = t.FK_DAS_DD_ProjectId " +
              "JOIN SS_Team AS st ON t.FK_TeamId = st.TeamId WHERE P.ProjectStatusId IN (8, 9, 10, 11, 12, 13) AND t.FK_TeamId = @FK_TeamId AND (p.UserRole = 'spo' OR p.UserRole = 'dsm') " +
              "AND SS_Product_Setup.FiscalYearToDate = (SELECT MAX(SS_Product_Setup.FiscalYearToDate) FROM SS_Product_Setup WHERE SS_Product_Setup.ProductID = Pr.ProductId);";

                    }
                    else if (roleUser == "sm")
                    {

                        query = "SELECT  P.ProjectId,Pr.ProductID, cp.ProductId as CP_ID, cp.ProductName as CP_NAME,cp.Units,tr.TerritoryName, p.SPO_Name,p.RequestCreatedOn,p.CustomerName,p.CustomerSpeciality," +
                                 "p.CustomerCity, SS_Product_Setup.Product, pr.Units, pr.Value, st.Name, p.UserRole FROM " +
                                 "DAS_DD_Project AS P JOIN DAS_DD_ProjProduct AS Pr ON P.ProjectId = Pr.ProjectId JOIN DAS_DD_CompetitorProduct AS cp ON Pr.ProductId = cp.ProductId " +
                                 "JOIN tblTerritoryMasterNew AS tr ON P.TerritoryId = tr.TerritoryId JOIN SS_Product_Setup ON SS_Product_Setup.ProductID = Pr.ProductId JOIN DAS_DD_ProjTeams AS t ON P.ProjectId = t.FK_DAS_DD_ProjectId " +
                                 "JOIN  SS_Team AS st ON t.FK_TeamId = st.TeamId WHERE P.ProjectStatusId IN(8,9,10,11,12,13) AND t.FK_TeamId = @FK_TeamId AND SS_Product_Setup.FiscalYearToDate = (SELECT MAX(SS_Product_Setup.FiscalYearToDate) " +
                                 "FROM SS_Product_Setup WHERE SS_Product_Setup.ProductID = Pr.ProductId);";
                    }
                }

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@FK_TeamId", teamId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int projectId = reader.GetInt32(reader.GetOrdinal("ProjectId"));

                            ProjectDetails project = projectDetails.FirstOrDefault(p => p.ProjectId == projectId);

                            if (project == null)
                            {
                                project = new ProjectDetails
                                {
                                    ProjectId = projectId,
                                    TerritoryName = reader.IsDBNull(reader.GetOrdinal("TerritoryName")) ? "" : reader.GetString(reader.GetOrdinal("TerritoryName")),
                                    SPO_Name = reader.IsDBNull(reader.GetOrdinal("SPO_Name")) ? "" : reader.GetString(reader.GetOrdinal("SPO_Name")),
                                    CustomerName = reader.IsDBNull(reader.GetOrdinal("CustomerName")) ? "" : reader.GetString(reader.GetOrdinal("CustomerName")),
                                    Speciality = reader.IsDBNull(reader.GetOrdinal("CustomerSpeciality")) ? "" : reader.GetString(reader.GetOrdinal("CustomerSpeciality")),
                                    City = reader.IsDBNull(reader.GetOrdinal("CustomerCity")) ? "" : reader.GetString(reader.GetOrdinal("CustomerCity")),
                                    RequestCreatedOn = reader.IsDBNull(reader.GetOrdinal("RequestCreatedOn")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("RequestCreatedOn")),
                                    TeamName = reader.IsDBNull(reader.GetOrdinal("Name")) ? "" : reader.GetString(reader.GetOrdinal("Name")),
                                    ProductLists = new List<ProjectList>(),
                                    SumOfProducts = new SumOfProducts()
                                };
                                projectDetails.Add(project);
                            }

                            string productId = reader.IsDBNull(reader.GetOrdinal("ProductId")) ? "" : reader.GetString(reader.GetOrdinal("ProductId"));
                            ProjectList product = project.ProductLists.FirstOrDefault(p => p.ProductId == productId);

                            if (product == null)
                            {
                                product = new ProjectList
                                {
                                    ProductId = reader.IsDBNull(reader.GetOrdinal("ProductId")) ? "" : reader.GetString(reader.GetOrdinal("ProductId")),
                                    ProductName = reader.IsDBNull(reader.GetOrdinal("Product")) ? "" : reader.GetString(reader.GetOrdinal("Product")),
                                    NextSixMnthRate = reader.IsDBNull(reader.GetOrdinal("Value")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Value")),
                                    NextMnthUnit = reader.IsDBNull(reader.GetOrdinal("Units")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Units")),
                                    CompetitorProducts = new List<CompititorList>(),
                                };
                                project.ProductLists.Add(product);
                            }

                            product.CompetitorProducts.Add(new CompititorList
                            {
                                Name = reader.IsDBNull(reader.GetOrdinal("CP_NAME")) ? "" : reader.GetString(reader.GetOrdinal("CP_NAME")),
                                Units = reader.IsDBNull(reader.GetOrdinal("Units")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Units"))
                            });

                            foreach (var existingProject in projectDetails)
                            {
                                if (existingProject.ProductLists != null && existingProject.ProductLists.Count > 0)
                                {
                                    foreach (var products in existingProject.ProductLists)
                                    {
                                        var UnitsandRate = pc.GetUnitsAndRate(products.ProductId);

                                        products.LastSixMnthAvgRate = UnitsandRate?.LastSixMnthAvgRate ?? 0;
                                        products.LastSixMnthAvgUnit = UnitsandRate?.LastSixMnthAvgUnit ?? 0;
                                        products.LastMnthRate = UnitsandRate?.LastMnthRate ?? 0;
                                        products.LastMnthUnit = UnitsandRate?.LastMnthUnit ?? 0;

                                        existingProject.SumOfProducts.UpdateWithProduct(products);
                                    }
                                }
                            }

                        }
                    }
                }
            }

            return projectDetails;
        }
        public int ApprovedStatusByRole(string role)
        {
            role = role.ToLower();
            if (role == enApproverAuthority.sm.ToString())
                return (int)enProjectStatus.PendingAtDSM;
            else if (role == enApproverAuthority.dsm.ToString())
                return (int)enProjectStatus.PendingAtPM;
            else if (role == enApproverAuthority.pm.ToString())
                return (int)enProjectStatus.PendingAtBUH;
            else if (role == enApproverAuthority.buh.ToString())
                return (int)enProjectStatus.PendingAtTH;
            else if (role == enApproverAuthority.th.ToString())
                return (int)enProjectStatus.PendingAtTD;
            else if (role == enApproverAuthority.td.ToString())
                return (int)enProjectStatus.Approved;
            else
                return 0;
        }
        public int RejectStatusByRole(string role)
        {
            role = role.ToLower();
            if (role == enApproverAuthority.sm.ToString())
                return (int)enProjectStatus.RejectBySM;
            else if (role == enApproverAuthority.dsm.ToString())
                return (int)enProjectStatus.RejectByDSM;
            else if (role == enApproverAuthority.pm.ToString())
                return (int)enProjectStatus.RejectByPM;
            else if (role == enApproverAuthority.buh.ToString())
                return (int)enProjectStatus.RejectByBUH;
            else if (role == enApproverAuthority.th.ToString())
                return (int)enProjectStatus.RejectByTH;
            else if (role == enApproverAuthority.td.ToString())
                return (int)enProjectStatus.RejectByTD;
            else
                return 0;
        }

        public DASCreationForWeb DASCreationAndProject(DASCreationForWeb project, string role)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            using (SqlConnection con = new SqlConnection(connectionString))
            {

                string insertProcedure = "DD_SP_InsertProjectForWeb";
                SqlCommand cmd = new SqlCommand(insertProcedure, con);
                cmd.CommandType = CommandType.StoredProcedure;

                project.ProjectStatusId = (int)enProjectStatus.PendingAtSM;
                project.CreatedBy = role;

                cmd.Parameters.AddWithValue("@TerritoryId", project.TerritoryId);
                cmd.Parameters.AddWithValue("@SPO_Name", project.SPO_Name);
                cmd.Parameters.AddWithValue("@DoctorCode", project.CustomerDetail.DoctorCode);
                cmd.Parameters.AddWithValue("@Name", project.CustomerDetail.Name);
                cmd.Parameters.AddWithValue("@Speciality", project.CustomerDetail.Speciality);
                cmd.Parameters.AddWithValue("@Address", project.CustomerDetail.City);
                cmd.Parameters.AddWithValue("@ProjectDuration", project.DasDuration);
                cmd.Parameters.AddWithValue("@ProjectStatusId", project.ProjectStatusId);
                cmd.Parameters.AddWithValue("@CreatedBy", role);
                cmd.Parameters.AddWithValue("@LastClosingMonth", DBNull.Value);
                cmd.Parameters.AddWithValue("@TrackingRequest", DBNull.Value);
                cmd.Parameters.AddWithValue("@TeamId", project.TeamId);
                cmd.Parameters.AddWithValue("@TeamName", project.TeamName);
                cmd.Parameters.AddWithValue("@RequestCreatedOn", project.RequestCreatedOn);

                SqlParameter projectIdParam = new SqlParameter("@ProjectId", SqlDbType.Int);
                projectIdParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(projectIdParam);
                con.Open();


                cmd.ExecuteNonQuery();

                int projectId = (int)projectIdParam.Value;
                project.ProjectId = projectId;

                int DASID = 0;

                if (project.Benificiaries.Count() > 0 && project.AcademicServices.Count() > 0)
                {
                    foreach (var item in project.AcademicServices)
                    {
                        DASID = SaveAcademicAndBeneficiaries(con, projectId, project.ProjectStatusId, project.AcademicServices, project.Benificiaries);
                    }
                }


                if (project.vendorQuotations.Count() > 0)
                {
                    foreach (var vendor in project.vendorQuotations)
                    {
                        SaveVendorQuotation(con, DASID, project.vendorQuotations);
                    }
                }


                if (project.MedicalStores.Count() > 0)
                {
                    foreach (var medicalStore in project.MedicalStores)
                    {
                        SaveMedicalStores(con, project.ProjectId, project.MedicalStores);
                    }
                }


                if (project.Products.Count() > 0)
                {
                    foreach (var product in project.Products)
                    {
                        SaveProjectProducts(con, project.ProjectId, project.Products);
                    }
                }


                if (project.SharedTeams.Count() > 0)
                {
                    foreach (var team in project.SharedTeams)
                    {
                        string connectionString1 = _configuration.GetConnectionString("connectionString").ToString();
                        using (SqlConnection con1 = new SqlConnection(connectionString1))
                        {
                            SaveTeams(con1, projectId, project.SharedTeams);
                        }
                    }
                }
            }
            return project;
        }

        public int SaveAcademicAndBeneficiaries(SqlConnection con, int projectId, int statusId, List<AcademicService> academicServices, List<Benificiary> beneficiaries)
        {
            int dasId = 0;
            SqlTransaction transaction = con.BeginTransaction();

            try
            {
                foreach (var service in academicServices)
                {
                    foreach (var beneficiary in beneficiaries)
                    {
                        using (SqlCommand cmd = con.CreateCommand())
                        {
                            cmd.Transaction = transaction;

                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.CommandText = "DD_SP_InsertDASProjectForWeb";

                            cmd.Parameters.AddWithValue("@AcademicSpeciality", service.AcademicSpeciality);
                            cmd.Parameters.AddWithValue("@Honorarium", service.HonorariumAmount);
                            cmd.Parameters.AddWithValue("@NoofMonths", service.noOfMonths);
                            cmd.Parameters.AddWithValue("@MonthlyInstallments", service.MonthlyInstallments);

                            cmd.Parameters.AddWithValue("@Beneficiary", beneficiary.BeneficiaryName);
                            cmd.Parameters.AddWithValue("@ProjectId", projectId);
                            cmd.Parameters.AddWithValue("@ProjectStatusId", statusId);

                            if (service.PlannedExecutionDate < SqlDateTime.MinValue.Value || service.PlannedExecutionDate > SqlDateTime.MaxValue.Value)
                                throw new ArgumentException("PlannedExecutionDate is not within valid range.");
                            else
                                cmd.Parameters.AddWithValue("@PlannedExecutionDate", service.PlannedExecutionDate);

                            SqlParameter dasIdParam = new SqlParameter("@DASId", SqlDbType.Int);
                            dasIdParam.Direction = ParameterDirection.Output;
                            cmd.Parameters.Add(dasIdParam);

                            if (beneficiary.PaymentMode == (int)enPaymentMode.Online)
                            {
                                cmd.Parameters.AddWithValue("@PaymentMode", (int)beneficiary.PaymentMode);
                                cmd.Parameters.AddWithValue("@Bankname", beneficiary.BankName);
                                cmd.Parameters.AddWithValue("@IBAN", beneficiary.IBAN);
                                cmd.Parameters.AddWithValue("@TitleofAccount", DBNull.Value);
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@PaymentMode", (int)beneficiary.PaymentMode);
                                cmd.Parameters.AddWithValue("@Bankname", DBNull.Value);
                                cmd.Parameters.AddWithValue("@IBAN", DBNull.Value);
                                cmd.Parameters.AddWithValue("@TitleofAccount", beneficiary.TitleOfAccount);
                            }

                            cmd.ExecuteNonQuery();

                            dasId = Convert.ToInt32(cmd.Parameters["@DASId"].Value);
                        }


                    }
                }

                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw;
            }
            return dasId;
        }


        private void SaveVendorQuotation(SqlConnection con, int DasId, List<VendorQuotation> vendorQuotations)
        {

            string insertQuery = "DD_SP_InsertDASVendorQuotation";

            SqlCommand cmd = new SqlCommand(insertQuery, con);
            cmd.CommandType = CommandType.StoredProcedure;

            foreach (var vender in vendorQuotations)
            {
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Vendorname", vender.VenderName);
                cmd.Parameters.AddWithValue("@Amount", vender.QuotationRPs);
                cmd.Parameters.AddWithValue("@FilePath", vender.Attacthments);
                cmd.Parameters.AddWithValue("@DASId", DasId);
                cmd.Parameters.AddWithValue("@IsRecommended", vender.IsRecommended);

                cmd.ExecuteNonQuery();
            }
        }

        public string GetRoleByEmpId(string empId)
        {
            string Role = string.Empty;
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "select Designation from vEmployeeAll where EmpId = @EmpId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@EmpId", empId);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Role = reader["Designation"].ToString();
                }
                reader.Close();


            }
            return Role;
        }


        public class DAS_DD_Project
        {
            public int ProjectId { get; set; }
            public string TerritoryId { get; set; }
            public string SPO_Name { get; set; }
            public CustomerDetail CustomerDetail { get; set; }
            public DateTime LastClosingMonth { get; set; }
            public string TrackingRequest { get; set; }
            public int ProjectDuration { get; set; }
            public List<ProjectMedicalStore> MedicalStores { get; set; }
            public List<ProjectProduct> Products { get; set; }
            public List<ProjectTeam> Teams { get; set; }
            public int ProjectStatus { get; set; }
            public DateTime RequestCreatedOn { get; set; }
            public string CreatedBy { get; set; }
        }

        public class ProjectMedicalStore
        {
            public string MedicalStoreId { get; set; }
            public decimal SalesShare { get; set; }
        }
        public class CompititorList
        {
            public string Name { get; set; }
            public decimal Units { get; set; }
        }


        public class ProjectProduct
        {
            public string ProductId { get; set; }
            public int Units { get; set; }
            public decimal Value { get; set; }
            public List<CompetitorProducts> CompetitorProducts { get; set; } = new List<CompetitorProducts>();

        }
        public class CompetitorProducts
        {
            public string ProdCompetitorId { get; set; }
            public string Name { get; set; }
            public int Units { get; set; }
            public List<CompititorList> CompetitorProductList { get; set; } = new List<CompititorList>();
        }

        public class ProjectTeam
        {
            public string TeamId { get; set; }
            public string FellowApproverId { get; set; }
        }

        public class ProjectDetails
        {
            public int ProjectId { get; set; }
            public string? TerritoryName { get; set; }
            public string SPO_Name { get; set; }
            public DateTime RequestCreatedOn { get; set; }
            public string CustomerName { get; set; }
            public string Speciality { get; set; }
            public string City { get; set; }
            public string TeamName { get; set; }
            public List<ProjectList> ProductLists { get; set; } = new List<ProjectList>();
            public SumOfProducts SumOfProducts { get; set; }
        }

        public class SumOfProducts
        {
            public decimal? LastMnthRate { get; set; }
            public decimal? LastMnthUnit { get; set; }
            public decimal? LastSixMnthAvgRate { get; set; }
            public decimal? LastSixMnthAvgUnit { get; set; }
            public decimal? NextSixMnthRate { get; set; }
            public decimal? NextMnthUnit { get; set; }
            public void UpdateWithProduct(ProjectList product)
            {
                LastMnthRate = (LastMnthRate ?? 0) + (product.LastMnthRate ?? 0);
                LastMnthUnit = (LastMnthUnit ?? 0) + (product.LastMnthUnit ?? 0);
                LastSixMnthAvgRate = (LastSixMnthAvgRate ?? 0) + (product.LastSixMnthAvgRate ?? 0);
                LastSixMnthAvgUnit = (LastSixMnthAvgUnit ?? 0) + (product.LastSixMnthAvgUnit ?? 0);
                NextSixMnthRate = (NextSixMnthRate ?? 0) + (product.NextSixMnthRate ?? 0);
                NextMnthUnit = (NextMnthUnit ?? 0) + (product.NextMnthUnit ?? 0);
            }
        }



        public class ProjectList
        {
            public string ProductId { get; set; }
            public string ProductName { get; set; }
            public decimal? LastSixMnthAvgRate { get; set; }
            public decimal? LastMnthRate { get; set; }
            public decimal? LastSixMnthAvgUnit { get; set; }
            public decimal? LastMnthUnit { get; set; }
            public decimal? NextSixMnthRate { get; set; }
            public decimal? NextMnthUnit { get; set; }
            public List<CompititorList> CompetitorProducts { get; set; } = new List<CompititorList>();
        }
        public class projectclass
        {
            public int ProjectId { get; set; }
            public string? TerritoryId { get; set; }
            public string? TerritoryName { get; set; }
            public string SPO_Name { get; set; }
            public string CustomerName { get; set; }
            public string CustomerCode { get; set; }
            public DateTime RequestCreatedOn { get; set; }
            public string Speciality { get; set; }
            public string City { get; set; }
            public DateTime LastClosingMonth { get; set; }
            public string TrackingRequest { get; set; }
            public int ProjectDuration { get; set; }
            public int ProjectStatus { get; set; }
            public int TeamId { get; set; }
            public string TeamName { get; set; }
            public string CreatedBy { get; set; }
        }


        public class Territory
        {
            public string TerritoryId { get; set; }
            public string TerritoryName { get; set; }
        }


        public class DASCreationForWeb
        {
            public string TeamId { get; set; }
            public string TeamName { get; set; }
            public string TerritoryId { get; set; }
            public string SPO_Name { get; set; }
            public decimal Budget { get; set; }
            public decimal BudgetApprovedDAS { get; set; }
            public decimal BudgetPendingDAS { get; set; }
            public CustomerDetails CustomerDetail { get; set; }
            public List<VendorQuotation> vendorQuotations { get; set; }
            public List<AcademicService> AcademicServices { get; set; }
            public List<Benificiary> Benificiaries { get; set; }
            public List<ProjectMedicalStore> MedicalStores { get; set; }
            public List<ProjectProduct> Products { get; set; }
            public List<ProjectTeam> SharedTeams { get; set; }
            public int DasDuration { get; set; }
            public DateTime RequestCreatedOn { get; set; }
            public int ProjectStatusId { get; set; }
            public int ProjectId { get; set; }
            public string CreatedBy { get; set; }
            public DateTime ApprovedOn { get; set; }
            public string ApprovedBy { get; set; }
        }

        public class CustomerDetails
        {
            public string DoctorId { get; set; }
            public string DoctorCode { get; set; }
            public string Name { get; set; }
            public int SpecialityId { get; set; }
            public string Speciality { get; set; }
            public string City { get; set; }
            public decimal Latitude { get; set; }
            public decimal Longitude { get; set; }
            public string Address { get; set; }

        }
        public class VendorQuotation
        {
            public string VenderName { get; set; }
            public decimal QuotationRPs { get; set; }
            public string Attacthments { get; set; }
            public bool IsRecommended { get; set; }
        }

        public class Benificiary
        {
            public string BeneficiaryName { get; set; }
            public int PaymentMode { get; set; }
            public string BankName { get; set; }
            public string IBAN { get; set; }
            public string TitleOfAccount { get; set; }

        }
        public class AcademicService
        {
            public string AcademicSpeciality { get; set; }
            public decimal HonorariumAmount { get; set; }
            public decimal MonthlyInstallments { get; set; }
            public int noOfMonths { get; set; }
            public DateTime PlannedExecutionDate { get; set; }
        }
        public class CustomerDetail
        {
            public string CustomerName { get; set; } = "Dr. Shariq";
            public string CustomerCode { get; set; } = "123456798";
            public string Speciality { get; set; } = "Orthopedic";
            public string City { get; set; } = "Karachi";
        }

    }

    public class ProjectMedicalStore
    {
        public string MedicalStoreId { get; set; }
        public decimal SalesShare { get; set; }
    }

    public class ProjectProduct
    {
        public string ProductId { get; set; }
        public int Units { get; set; }
        public decimal Value { get; set; }

    }

    public class ProjectTeam
    {
        public string TeamId { get; set; }
        public string FellowApproverId { get; set; }
    }

    public class projectByStatus
    {
        public int ProjectId { get; set; }
        public string TerritoryId { get; set; }
        public string SPO_Name { get; set; }
        public string CustomerName { get; set; }
        public string CustomerCode { get; set; }
        public string Speciality { get; set; }
        public string City { get; set; }
        public DateTime LastClosingMonth { get; set; }
        public DateTime TrackingRequest { get; set; }
        public int ProjectDuration { get; set; }
        public int ProjectStatus { get; set; }
    }
}