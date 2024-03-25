using CRM_V5_API.Models.MedicalStore;
using CRM_V5_API.Models.Modules.Setup;
using CRM_V5_API.Models.Product;
using CRM_V5_API.Models.Security;
using Microsoft.AspNetCore.Mvc;
using SoftronicServices;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Reflection.PortableExecutable;
using static CRM_V5_API.Models.Project.ProjectComponent;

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
        public DAS_DD_Project CreateProject(DAS_DD_Project project)
        {
            ProjectDetails pro = new ProjectDetails();
            CustomerDetails custDetails = new CustomerDetails();
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string insertProcedure = "DD_SP_InsertProject";
                SqlCommand cmd = new SqlCommand(insertProcedure, con);
                cmd.CommandType = CommandType.StoredProcedure;

                project.ProjectStatus = (int)enProjectStatus.PendingAtSM;

                cmd.Parameters.AddWithValue("@TerritoryId", project.TerritoryId);
                cmd.Parameters.AddWithValue("@SPO_Name", project.SPO_Name);
                cmd.Parameters.AddWithValue("@CustomerName", custDetails.CustomerName);
                cmd.Parameters.AddWithValue("@CustomerCode", custDetails.CustomerCode);
                cmd.Parameters.AddWithValue("@CustomerSpeciality", custDetails.Speciality);
                cmd.Parameters.AddWithValue("@CustomerCity", custDetails.City);
                cmd.Parameters.AddWithValue("@LastClosingMonth", project.LastClosingMonth);
                cmd.Parameters.AddWithValue("@TrackingRequest", project.TrackingRequest);
                cmd.Parameters.AddWithValue("@ProjectDuration", project.ProjectDuration);
                cmd.Parameters.AddWithValue("@ProjectStatusId", project.ProjectStatus);

                if (project.RequestCreatedOn < SqlDateTime.MinValue.Value || project.RequestCreatedOn > SqlDateTime.MaxValue.Value)
                    throw new ArgumentException("RequestCreatedOn is not within valid range.");
                else
                    cmd.Parameters.AddWithValue("@RequestCreatedOn", project.RequestCreatedOn);

                con.Open();
                int projectId = Convert.ToInt32(cmd.ExecuteScalar());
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

        private void SaveMedicalStores(SqlConnection con, int projectId, List<ProjectMedicalStore> medicalStores)
        {

            string insertQuery = "DD_SP_InsertProjMedicalStore";
            SqlCommand cmd = new SqlCommand(insertQuery, con);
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

        private void SaveTeams(SqlConnection con, int projectId, List<ProjectTeam> teams)
        {
            
            if (teams == null || teams.Count == 0)
            {
                return;
            }

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            using (SqlCommand cmd = new SqlCommand("DD_SP_InsertProjTeam", con))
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

        public void SaveProjectProducts(SqlConnection con, int projectId, List<ProjectProduct> products)
        {
            foreach (var product in products)
            {
                int productId = SaveProduct(con, projectId, product);
                if (product.CompetitorProducts != null && product.CompetitorProducts.Count > 0)
                {
                    foreach (var competitorProduct in product.CompetitorProducts)
                    {
                        SaveCompetitorProduct(productId, competitorProduct);
                    }
                }
            }
        }

        private int SaveProduct(SqlConnection con, int projectId, ProjectProduct product)
        {
            string insertProductQuery = "DD_SP_InsertProjProduct";
            int insertedProductId = 0; 
            using (con)
            {
                using (SqlCommand cmd = new SqlCommand(insertProductQuery, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ProjectId", projectId);
                    cmd.Parameters.AddWithValue("@ProductId", product.ProductId);
                    cmd.Parameters.AddWithValue("@Units", product.Units);
                    cmd.Parameters.AddWithValue("@Value", product.Value);
                    SqlParameter insertedIdParameter = new SqlParameter("@InsertedProductId", SqlDbType.Int);
                    insertedIdParameter.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(insertedIdParameter);

                    cmd.ExecuteNonQuery();                   
                    insertedProductId = (int)insertedIdParameter.Value;
                }
            }

            return insertedProductId;
        }


        private void SaveCompetitorProduct(int productId, CompetitorProducts competitorProduct)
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


        public List<ProjectDetails> GetProjectByStatus(int status)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<ProjectDetails> projects = new List<ProjectDetails>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string getProjectByStatus = "DD_SP_GETPROJECTBYSTATUS";

                SqlCommand cmd = new SqlCommand(getProjectByStatus, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Status", status);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ProjectDetails project = new ProjectDetails();
                    project.ProjectId = (int)reader["ProjectId"];
                    project.TerritoryId = reader["TerritoryId"].ToString();
                    project.SPO_Name = reader["SPO_Name"].ToString();
                    project.CustomerName = reader["CustomerName"].ToString();
                    project.CustomerCode = reader["CustomerCode"].ToString();
                    project.Speciality = reader["CustomerSpeciality"].ToString();
                    project.City = reader["CustomerCity"].ToString();
                    project.LastClosingMonth = Convert.ToDateTime(reader["LastClosingMonth"]);
                    project.TrackingRequest = Convert.ToDateTime(reader["TrackingRequest"]);
                    project.ProjectDuration = (int)reader["ProjectDuration"];
                    project.ProjectStatus = (int)reader["ProjectStatusId"];

                    projects.Add(project);
                }

                reader.Close();
            }

            return projects;
        }

        public List<ProjectDetails> GetPendingProjectAtMyEnd(int projectStatusId, int teamId)
        {
            List<ProjectDetails> projectDetails = new List<ProjectDetails>();

            string connectionString = _configuration.GetConnectionString("connectionString").ToString();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("GetPendingProjectsAtMyEnd", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProjectStatusId", projectStatusId);
                    cmd.Parameters.AddWithValue("@TeamId", teamId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ProjectDetails project = new ProjectDetails
                            {
                                ProjectId = reader.GetInt32(reader.GetOrdinal("ProjectId")),
                                TerritoryId = reader.GetString(reader.GetOrdinal("TerritoryId")),
                                SPO_Name = reader.GetString(reader.GetOrdinal("SPO_Name")),
                                CustomerName = reader["CustomerName"].ToString(),
                                CustomerCode = reader["CustomerCode"].ToString(),
                                Speciality = reader["CustomerSpeciality"].ToString(),
                                City = reader["CustomerCity"].ToString(),
                                LastClosingMonth = reader.GetDateTime(reader.GetOrdinal("LastClosingMonth")),
                                TrackingRequest = reader.GetDateTime(reader.GetOrdinal("TrackingRequest")),
                                ProjectDuration = reader.GetInt32(reader.GetOrdinal("ProjectDuration")),
                                ProjectStatus = reader.GetInt32(reader.GetOrdinal("ProjectStatusId")),
                                TeamId = reader.IsDBNull(reader.GetOrdinal("FK_TeamId")) ? 0 : reader.GetInt32(reader.GetOrdinal("FK_TeamId")),
                                TeamName = reader.IsDBNull(reader.GetOrdinal("TeamName")) ? "" : reader.GetString(reader.GetOrdinal("TeamName"))
                            };

                            projectDetails.Add(project);
                        }
                    }
                }
            }

            return projectDetails;
        }


        public class DAS_DD_Project
        {
            public int ProjectId { get; set; }
            public string TerritoryId { get; set; }
            public string SPO_Name { get; set; }
            public CustomerDetails CustomerDetail { get; set; }
            public DateTime LastClosingMonth { get; set; }
            public DateTime TrackingRequest { get; set; }
            public int ProjectDuration { get; set; }
            public List<ProjectMedicalStore> MedicalStores { get; set; }
            public List<ProjectProduct> Products { get; set; }
            public List<ProjectTeam> Teams { get; set; }
            public int ProjectStatus { get; set; }            
            public DateTime RequestCreatedOn { get; set; }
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
            public List<CompetitorProducts> CompetitorProducts { get; set; }

        }
        public class CompetitorProducts
        {
            public string ProdCompetitorId { get; set; }
            public string Name { get; set; }
            public int Units { get; set; }
        }

        public class ProjectTeam
        {
            public string TeamId { get; set; }
            public string FellowApproverId { get; set; }
        }

        public class ProjectDetails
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
            public int TeamId { get; set; }
            public string TeamName { get; set; }
            public DateTime RequestCreatedOn { get; set; }
        }

        public class Territory
        {
            public string TerritoryId { get; set; }
            public string TerritoryName { get; set; }
        }
    }
}