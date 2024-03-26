using CRM_V5_API.Models.MedicalStore;
using CRM_V5_API.Models.Modules.Setup;
using CRM_V5_API.Models.Product;
using CRM_V5_API.Models.Security;
using Pipelines.Sockets.Unofficial.Arenas;
using SoftronicServices;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;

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
            var custDetails = new CustomerDetails();

            projectByStatus pro = new projectByStatus();

            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string insertQuery = @"INSERT INTO DAS_DD_Project (TerritoryId, SPO_Name, CustomerName, CustomerCode, CustomerSpeciality, CustomerCity, LastClosingMonth,TrackingRequest, ProjectDuration, ProjectStatusId) 
                VALUES (@TerritoryId, @SPO_Name, @CustomerName, @CustomerCode,@CustomerSpeciality, @CustomerCity, @LastClosingMonth, @TrackingRequest, @ProjectDuration, @ProjectStatusId);
                SELECT SCOPE_IDENTITY();";

                SqlCommand cmd = new SqlCommand(insertQuery, con);

                pro.ProjectStatus = (int)enProjectStatus.PendingAtSM;

                cmd.Parameters.AddWithValue("@TerritoryId", project.TerritoryId);
                cmd.Parameters.AddWithValue("@SPO_Name", project.SPO_Name);
                cmd.Parameters.AddWithValue("@CustomerName", custDetails.CustomerName);
                cmd.Parameters.AddWithValue("@CustomerCode", custDetails.CustomerCode);
                cmd.Parameters.AddWithValue("@CustomerSpeciality", custDetails.Speciality);
                cmd.Parameters.AddWithValue("@CustomerCity", custDetails.City);
                cmd.Parameters.AddWithValue("@LastClosingMonth", project.LastClosingMonth);
                cmd.Parameters.AddWithValue("@TrackingRequest", project.TrackingRequest);
                cmd.Parameters.AddWithValue("@ProjectDuration", project.ProjectDuration);
                cmd.Parameters.AddWithValue("@ProjectStatusId", pro.ProjectStatus);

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
                        SaveProducts(con, project.ProjectId, project.Products);
                    }
                }
                if (project.Teams.Count() > 0)
                {
                    foreach (var team in project.Teams)
                    {
                        SaveTeams(con, projectId, project.Teams);
                    }
                }

            }
            return project;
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

        private void SaveProducts(SqlConnection con, int projectId, List<ProjectProduct> products)
        {
            string insertQuery = @"INSERT INTO DAS_DD_ProjProduct (ProjectId, ProductId, Units, Value)
                           VALUES (@ProjectId, @ProductId, @Units, @Value)";
            SqlCommand cmd = new SqlCommand(insertQuery, con);

            foreach (var product in products)
            {
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ProjectId", projectId);
                cmd.Parameters.AddWithValue("@ProductId", product.ProductId);
                cmd.Parameters.AddWithValue("@Units", product.Units);
                cmd.Parameters.AddWithValue("@Value", product.Value);

                cmd.ExecuteNonQuery();
            }
        }

        private void SaveTeams(SqlConnection con, int projectId, List<ProjectTeam> teams)
        {
            string insertQuery = @"INSERT INTO DAS_DD_ProjTeams (FK_TeamId, FK_DAS_DD_ProjectId, EmployeeId)
                           VALUES (@FK_TeamId, @FK_DAS_DD_ProjectId, @EmployeeId)";
            SqlCommand cmd = new SqlCommand(insertQuery, con);

            foreach (var team in teams)
            {
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@FK_TeamId", team.TeamId);
                cmd.Parameters.AddWithValue("@FK_DAS_DD_ProjectId", projectId);
                cmd.Parameters.AddWithValue("@EmployeeId", team.FellowApproverId);

                cmd.ExecuteNonQuery();
            }
        }


        public List<projectByStatus> GetProjectByStatus(int status)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<projectByStatus> projects = new List<projectByStatus>();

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
                    projectByStatus project = new projectByStatus();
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

        public int ProjectDuration(int projectId)
        {
            int projectDuration = 0;

            string getProjectByStatus = "SELECT ProjectDuration FROM DAS_DD_Project WHERE ProjectId = @ProjectId";

            string connectionString = _configuration.GetConnectionString("connectionString");
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(getProjectByStatus, con))
                {
                    cmd.Parameters.AddWithValue("@ProjectId", projectId);
                    con.Open();

                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        projectDuration = Convert.ToInt32(result);
                    }
                }
            }

            return projectDuration;
        }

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
