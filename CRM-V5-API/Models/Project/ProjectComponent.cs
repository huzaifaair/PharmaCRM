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
using CRM_V5_API.Models.Modules.Setup;
using CRM_V5_API.Models.VendorQuotations;
using System.Numerics;
using System.Drawing;
using CRM_V5_API.Models.DAS;
using CRM_V5_API.Helper;
using Pipelines.Sockets.Unofficial.Arenas;
using CRM_V5_API.Models.ConsentForm;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using CRM_V5_API.Models.Policies;
using CRM_V5_API.Models.AcknowledgementDoctorRefusal;
using System.Text.Json;
using CRM_V5_API.Models.UnderPerformingDAS;
using Microsoft.AspNetCore.Http;
using System.Globalization;
using Org.BouncyCastle.Crypto;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using JsonException = Newtonsoft.Json.JsonException;
using Google.Api.Gax;
using CRM_V5_API.Service;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using Microsoft.AspNetCore.JsonPatch.Internal;
using CRM_V5_API.Models.Dashboard.SalesVsTarget;
using CRM_V5_API.Controllers.AcknoledgementDoctorRefusal;
using CRM_V5_API.Controllers.Project;
using System.Diagnostics;
using System.Xml.Serialization;
using System.Xml;
using CRM_V5_API.Models.DashboardAPIs;
using System.IdentityModel.Tokens.Jwt;
using Npgsql;
using NpgsqlTypes;




namespace CRM_V5_API.Models.Project
{
    public class ProjectComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);
        //static readonly DataServices dataService = new DataServices(_configuration);

        private readonly ILogger<ProjectController> _logger;

        public ProjectComponent(IConfiguration configuration)
        {
            //_configuration = configuration;
            string connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
        }

        public ProjectComponent(IConfiguration configuration, ILogger<ProjectController> logger)
        {
            //_configuration = configuration;
            string connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
            _logger = logger;
        }
        public DAS_DD_Project CreateProject(DAS_DD_Project project, string userRole, int CreatedBy, int TeamId)
        {
            _logger.LogInformation("CreateProject for APP started");
            Stopwatch stopwatch = new Stopwatch();
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            using (var con = new NpgsqlConnection(connectionString))
            {
                string insertProcedure = "CALL DD_SP_InsertProject(:TerritoryId, :SPO_Name, :CustomerName, :CustomerCode, :CustomerSpeciality, :CustomerCity, :LastClosingMonth, :TrackingRequest, :ProjectDuration, :ProjectStatusId, :CreatedBy, :UserRole, :TeamId, :RequestCreatedOn, :ProjectId)";
                var cmd = new NpgsqlCommand(insertProcedure, con);
                cmd.CommandType = CommandType.Text;

                _logger.LogInformation("CreateProject: GetPoliciesbyId started");
                stopwatch.Start();
                var policies = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ApprovalAuthority);
                var IsMatch = IsRoleMatch(policies.Settings);
                stopwatch.Stop();
                _logger.LogInformation("CreateProject: GetPoliciesbyId ended executed in {ExecutionTime} minutes.", stopwatch.ElapsedMilliseconds / 60000.0);

                if (IsMatch != null && IsMatch.Any(role => role.RoleVal == true))
                {
                    var roleForStatus = IsMatch.FirstOrDefault(x => x.RoleVal == true)?.Role;
                    project.ProjectStatus = GetProjectStatusIdByPolicy(roleForStatus.ToLower());
                }
                else
                {
                    project.ProjectStatus = GetProjectStatusIdByRole(userRole);
                }

                stopwatch.Start();

                project.CreatedBy = CreatedBy;
                project.UserRole = userRole;
                project.TeamId = TeamId;

                cmd.Parameters.AddWithValue("TerritoryId", project.TerritoryId);
                cmd.Parameters.AddWithValue("SPO_Name", project.SPO_Name);
                cmd.Parameters.AddWithValue("CustomerName", project.CustomerDetail.CustomerName);
                cmd.Parameters.AddWithValue("CustomerCode", project.CustomerDetail.CustomerCode);
                cmd.Parameters.AddWithValue("CustomerSpeciality", project.CustomerDetail.Speciality);
                cmd.Parameters.AddWithValue("CustomerCity", project.CustomerDetail.City);
                cmd.Parameters.AddWithValue("LastClosingMonth", project.LastClosingMonth);
                cmd.Parameters.AddWithValue("TrackingRequest", project.TrackingRequest);
                cmd.Parameters.AddWithValue("ProjectDuration", project.ProjectDuration);
                cmd.Parameters.AddWithValue("ProjectStatusId", project.ProjectStatus);
                cmd.Parameters.AddWithValue("CreatedBy", CreatedBy);
                cmd.Parameters.AddWithValue("UserRole", userRole);
                cmd.Parameters.AddWithValue("TeamId", TeamId);

                if (project.RequestCreatedOn < DateTime.MinValue || project.RequestCreatedOn > DateTime.MaxValue)
                {
                    throw new ArgumentException("RequestCreatedOn is not within valid range.");
                }
                else
                {
                    cmd.Parameters.AddWithValue("RequestCreatedOn", project.RequestCreatedOn);
                }

                con.Open();

                var projectIdParam = new NpgsqlParameter("ProjectId", NpgsqlDbType.Integer)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(projectIdParam);

                cmd.ExecuteNonQuery();
                con.Close();
                stopwatch.Stop();
                _logger.LogInformation("Stored procedure {SPName} executed in {ExecutionTime} minutes.", insertProcedure, stopwatch.ElapsedMilliseconds / 60000.0);

                int projectId = Convert.ToInt32(projectIdParam.Value);
                project.ProjectId = projectId;

                if (project.MedicalStores.Count() > 0)
                {
                    _logger.LogInformation("CreateProject: SaveMedicalStores started");
                    stopwatch.Start();
                    SaveMedicalStores(con, project.ProjectId, project.MedicalStores);
                    stopwatch.Stop();
                    _logger.LogInformation("CreateProject: SaveMedicalStores ended executed in {ExecutionTime} minutes.", stopwatch.ElapsedMilliseconds / 60000.0);
                }

                if (project.Products.Count() > 0)
                {
                    _logger.LogInformation("CreateProject: SaveProjectProducts started");
                    stopwatch.Start();
                    SaveProjectProducts(con, project.ProjectId, project.Products);
                    stopwatch.Stop();
                    _logger.LogInformation("CreateProject: SaveProjectProducts ended executed in {ExecutionTime} minutes.", stopwatch.ElapsedMilliseconds / 60000.0);
                }

                if (project.Teams.Count() > 0)
                {
                    _logger.LogInformation("CreateProject: SaveTeams started");
                    stopwatch.Start();
                    string connectionString1 = _configuration.GetConnectionString("connectionString").ToString();
                    using (var con1 = new NpgsqlConnection(connectionString1))
                    {
                        SaveTeams(projectId, project.Teams);
                    }
                    stopwatch.Stop();
                    _logger.LogInformation("CreateProject: SaveTeams ended executed in {ExecutionTime} minutes.", stopwatch.ElapsedMilliseconds / 60000.0);
                }

                var territoryName = getTerritoryName(project.TerritoryId);
                project.TerritoryName = territoryName;
                var teamName = getTeamName(project.TeamId);
                project.TeamName = teamName;

                _logger.LogInformation("CreateProject: EntryLogs started");
                stopwatch.Start();
                EntryLogs(projectId, CreatedBy, project.ProjectStatus, userRole);
                stopwatch.Stop();
                _logger.LogInformation("CreateProject: EntryLogs ended executed in {ExecutionTime} minutes.", stopwatch.ElapsedMilliseconds / 60000.0);
            }

            _logger.LogInformation("CreateProject for APP ended");
            return project;
        }

        public DAS_DD_Project AddProjectDetails(DAS_DD_Project project, string userRole, int CreatedBy, int TeamId)
        {
            try
            {
                foreach (var product in project.Products)
                {
                    foreach (var unit in product.ProductUnitList)
                    {
                        unit.Units = string.IsNullOrEmpty(unit.UnitString) ? 0 : Convert.ToInt32(unit.UnitString.Replace(",", ""));
                    }
                }

                var MedicalStoreXml = ConvertListToXml(project.MedicalStores);
                var ProjectProductsXml = ConvertListToXml(project.Products);
                var TeamsXml = ConvertListToXml(project.Teams);

                string monthYear = project.LastClosingMonth;
                string dateString = "1 " + monthYear;
                DateTime LastClosingMonth = DateTime.Parse(dateString);

                _logger.LogInformation("CreateProject for APP started");
                Stopwatch stopwatch = new Stopwatch();

                string connectionString = _configuration.GetConnectionString("connectionString").ToString();
                using (var con = new NpgsqlConnection(connectionString))
                {
                    string insertProcedure = "CALL DD_SP_CreateProject(:ProjectName, :TerritoryId, :SPO_Name, :CustomerName, :CustomerCode, :CustomerSpeciality, :CustomerCity, :LastClosingMonth, :TrackingRequest, :ProjectDuration, :ProjectStatusId, :CreatedBy, :UserRole, :TeamId, :MedicalStores, :ProjectProducts, :Teams, :RequestCreatedOn, :ProjectId)";
                    var cmd = new NpgsqlCommand(insertProcedure, con);
                    cmd.CommandType = CommandType.Text;

                    project.ProjectStatus = GetProjectStatusId(userRole);
                    stopwatch.Start();

                    project.CreatedBy = CreatedBy;
                    project.UserRole = userRole;
                    project.TeamId = TeamId;
                    var teamName = getTeamName(project.TeamId);
                    var projectCode = $"{project.ProjectName}-{teamName}-{DateTime.Now.Year}";

                    cmd.Parameters.AddWithValue("ProjectName", projectCode);
                    cmd.Parameters.AddWithValue("TerritoryId", project.TerritoryId);
                    cmd.Parameters.AddWithValue("SPO_Name", project.SPO_Name);
                    cmd.Parameters.AddWithValue("CustomerName", project.CustomerDetail.CustomerName);
                    cmd.Parameters.AddWithValue("CustomerCode", project.CustomerDetail.CustomerCode);
                    cmd.Parameters.AddWithValue("CustomerSpeciality", project.CustomerDetail.Speciality);
                    cmd.Parameters.AddWithValue("CustomerCity", project.CustomerDetail.City);
                    cmd.Parameters.AddWithValue("LastClosingMonth", LastClosingMonth);
                    cmd.Parameters.AddWithValue("TrackingRequest", project.TrackingRequest);
                    cmd.Parameters.AddWithValue("ProjectDuration", project.ProjectDuration);
                    cmd.Parameters.AddWithValue("ProjectStatusId", project.ProjectStatus);
                    cmd.Parameters.AddWithValue("CreatedBy", CreatedBy);
                    cmd.Parameters.AddWithValue("UserRole", userRole);
                    cmd.Parameters.AddWithValue("TeamId", TeamId);
                    cmd.Parameters.AddWithValue("MedicalStores", MedicalStoreXml);
                    cmd.Parameters.AddWithValue("ProjectProducts", ProjectProductsXml);
                    cmd.Parameters.AddWithValue("Teams", TeamsXml);

                    if (project.RequestCreatedOn < DateTime.MinValue || project.RequestCreatedOn > DateTime.MaxValue)
                    {
                        _logger.LogError("RequestCreatedOn is not within valid range.");
                        cmd.Parameters.AddWithValue("RequestCreatedOn", DateTime.Now.ToLocalTime());
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("RequestCreatedOn", project.RequestCreatedOn);
                    }

                    con.Open();

                    var projectIdParam = new NpgsqlParameter("ProjectId", NpgsqlDbType.Integer)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(projectIdParam);

                    cmd.ExecuteNonQuery();
                    con.Close();

                    stopwatch.Stop();
                    _logger.LogInformation("Stored procedure {SPName} executed in {ExecutionTime} minutes.", insertProcedure, stopwatch.ElapsedMilliseconds / 60000.0);
                    int projectId;
                    if (projectIdParam.Value != DBNull.Value)
                    {
                        projectId = Convert.ToInt32(projectIdParam.Value);
                    }
                    else
                    {
                        project = null;
                        return project;
                    }

                    project.ProjectId = projectId;

                    var territoryName = getTerritoryName(project.TerritoryId);
                    project.TerritoryName = territoryName;

                    project.TeamName = teamName;
                    project.ProjectName = projectCode;

                    _logger.LogInformation("CreateProject: EntryLogs started");
                    stopwatch.Start();
                    EntryLogs(projectId, CreatedBy, project.ProjectStatus, userRole);
                    stopwatch.Stop();
                    _logger.LogInformation("CreateProject: EntryLogs ended executed in {ExecutionTime} minutes.", stopwatch.ElapsedMilliseconds / 60000.0);
                }
                _logger.LogInformation("CreateProject for APP ended");
                return project;
            }
            catch (Exception ex)
            {
                _logger.LogError("Something went wrong while creating project,Error: {error}", ex.Message);
                return null;
            }
        }


        public string ConvertListToXml<T>(List<T> items)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<T>));

            using (StringWriter stringWriter = new StringWriter())
            {
                using (XmlWriter xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { OmitXmlDeclaration = true }))
                {
                    serializer.Serialize(xmlWriter, items);
                    return stringWriter.ToString();
                }
            }
        }

        public static int GetProjectStatusId(string userRole) {
            int ProjectStatusId = 0;
          
            var roleHierarchy = new DashboardComponent(_configuration).GetEmployeeRoles();

            // Get the hierarchy index of the user's role
            var userRoleEnum = roleHierarchy.FirstOrDefault(r => r.RoleName.ToLower() == userRole.ToLower());
            var policies = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ApprovalAuthority);
            var matchedRoles = IsRoleMatch(policies.Settings);

            if (matchedRoles != null && matchedRoles.Any(r => r.RoleVal == true))
            {
                foreach (var matchedRole in matchedRoles.Where(r => r.RoleVal == true))
                {
                    var matchedRoleEnum = roleHierarchy.FirstOrDefault(r => r.RoleName.ToLower() == matchedRole.Role.ToLower());
                    
                    if (matchedRoleEnum.RoleId <= userRoleEnum.RoleId)
                        continue;

                    // Use this role if it satisfies the hierarchy condition
                    ProjectStatusId = GetProjectStatusIdByProjectPolicy(matchedRole.Role.ToLower());
                    break;
                }
            }

            return ProjectStatusId;
        }
        public static string GetEmployeeName(int empId)
        {
            string name = string.Empty;

            string connectionString = _configuration.GetConnectionString("connectionString");

            string query = "SELECT Name FROM vEmployeeAll WHERE EmpId = @EmpId";

            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                NpgsqlCommand cmd = new NpgsqlCommand(query, connection);
                connection.Open();
                cmd.Parameters.AddWithValue("@EmpId", empId);
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        name = reader.IsDBNull(reader.GetOrdinal("Name")) ? string.Empty : reader.GetString(reader.GetOrdinal("Name"));
                    }
                }
            }

            return name;
        }

        public void SaveProjectProducts(NpgsqlConnection con, int projectId, List<ProjProd> products)
        {
            foreach (var product in products)
            {
                int productId = SaveProduct(projectId, product);


                if (product.ProductUnitList != null && product.ProductUnitList.Count > 0)
                {
                    foreach (var competitorProduct in product.ProductUnitList)
                    {
                        SaveCompetitorProduct(product.ProductId, competitorProduct, projectId);
                    }
                }
            }
        }

        public static string getTerritoryName(string territoryId)
        {
            string territoryName = string.Empty;
            string connectionString = _configuration.GetConnectionString("connectionString");

            string query = "SELECT TerritoryName FROM tblTerritoryMasterNew WHERE TerritoryId = @TerritoryId";

            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                NpgsqlCommand cmd = new NpgsqlCommand(query, connection);
                connection.Open();
                cmd.Parameters.AddWithValue("@TerritoryId", territoryId);
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        territoryName = reader.IsDBNull(reader.GetOrdinal("TerritoryName")) ? string.Empty : reader.GetString(reader.GetOrdinal("TerritoryName"));
                    }
                }
            }

            return territoryName;
        }

        public static string getTeamName(int teamId)
        {
            string teamName = string.Empty;
            string connectionString = _configuration.GetConnectionString("connectionString");

            string query = "SELECT Name FROM SS_Team WHERE TeamId = @TeamId";

            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                NpgsqlCommand cmd = new NpgsqlCommand(query, connection);
                connection.Open();
                cmd.Parameters.AddWithValue("@TeamId", teamId);
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        teamName = reader.IsDBNull(reader.GetOrdinal("Name")) ? string.Empty : reader.GetString(reader.GetOrdinal("Name"));
                    }
                }
            }

            return teamName;
        }

        public static string getDesignation(int empId)
        {
            string designation = string.Empty;
            string connectionString = _configuration.GetConnectionString("connectionString");

            string query = "SELECT Designation FROM vEmployeeAll WHERE EmpId = @EmpId";

            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                NpgsqlCommand cmd = new NpgsqlCommand(query, connection);
                connection.Open();
                cmd.Parameters.AddWithValue("@EmpId", empId);
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        designation = reader.IsDBNull(reader.GetOrdinal("Designation")) ? string.Empty : reader.GetString(reader.GetOrdinal("Designation"));
                    }
                }
            }

            return designation;
        }

        private void SaveMedicalStores(NpgsqlConnection con, int projectId, List<ProjectMedicalStore> medicalStores)
        {
            string insertQuery = @"INSERT INTO DAS_DD_ProjMedical (ProjectId, MedicalStoreId, SalesShare, CityId, Brick)
                           VALUES (@ProjectId, @MedicalStoreId, @SalesShare, @CityId, @Brick)";
            NpgsqlCommand cmd = new NpgsqlCommand(insertQuery, con);

            foreach (var store in medicalStores)
            {
                con.Open();
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ProjectId", projectId);
                cmd.Parameters.AddWithValue("@MedicalStoreId", store.MedicalStoreId);
                cmd.Parameters.AddWithValue("@SalesShare", store.SalesShare);
                cmd.Parameters.AddWithValue("@CityId", store.CityId);
                cmd.Parameters.AddWithValue("@Brick", store.Brick);

                cmd.ExecuteNonQuery();

                con.Close();
            }
        }


        private int SaveProduct(int projectId, ProjProd product)
        {
            string insertProductQuery = "CALL DD_SP_InsertProjProduct(:ProjectId, :ProductId, :Units, :Value, :ProductIdOutput)";
            int productId = 0;
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();

            using (var con = new NpgsqlConnection(connectionString))
            {
                using (var cmd = new NpgsqlCommand(insertProductQuery, con))
                {
                    cmd.CommandType = CommandType.Text;
                    con.Open();

                    cmd.Parameters.AddWithValue("ProjectId", projectId);
                    cmd.Parameters.AddWithValue("ProductId", product.ProductId);
                    cmd.Parameters.AddWithValue("Units", product.ExpectedSalesUnits);
                    cmd.Parameters.AddWithValue("Value", product.ExpectedSalesValue);

                    var productIdParam = new NpgsqlParameter("ProductIdOutput", NpgsqlDbType.Integer)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(productIdParam);

                    cmd.ExecuteNonQuery();
                    productId = Convert.ToInt32(productIdParam.Value);
                }
            }

            return productId;
        }

        private void SaveTeams(int projectId, List<ProjectTeam> teams)
        {
            string insertQuery = @"INSERT INTO DAS_DD_ProjTeams (FK_TeamId, FK_DAS_DD_ProjectId, EmployeeId)
                           VALUES (@FK_TeamId, @FK_DAS_DD_ProjectId, @EmployeeId)";

            string connectionString = _configuration.GetConnectionString("connectionString").ToString();

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                con.Open();
                foreach (var team in teams)
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand(insertQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@FK_TeamId", team.TeamId);
                        cmd.Parameters.AddWithValue("@FK_DAS_DD_ProjectId", projectId);
                        cmd.Parameters.AddWithValue("@EmployeeId", team.FellowApproverId);

                        cmd.ExecuteNonQuery();
                    }
                }
                con.Close();
            }
        }


        private void SaveCompetitorProduct(string productId, CompetitorListForEdit competitorProduct, int projectId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string InsertCompetitorProduct = "CALL DD_SP_InsertCompetitorProduct(:ProductId, :ProductName, :Units, :ProjectId)";

                using (NpgsqlCommand cmd = new NpgsqlCommand(InsertCompetitorProduct, con))
                {
                    cmd.CommandType = CommandType.Text;

                    cmd.Parameters.AddWithValue(":ProductId", productId);
                    cmd.Parameters.AddWithValue(":ProductName", competitorProduct.Name);
                    cmd.Parameters.AddWithValue(":Units", competitorProduct.Units);
                    cmd.Parameters.AddWithValue(":ProjectId", projectId);
                    try
                    {
                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch (Exception ex)
                    {
                        LogHelper.Error($"Error occurred while saving competitor product: {ex.Message}", ex);
                        throw;
                    }
                }
            }
        }

        public async Task<List<DAS_DD_ProjectPendingAtMyEnd>> GetPendingProjectAtMyEnd(string projectStatusId, int teamId = 0)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("connectionString");
                LogHelper.Info("Connection string : " + connectionString);
                ProductComponent pc = new ProductComponent(_configuration);
                DataSet pendingProjectsDataSet = new DataSet();

                using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                {
                    con.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand("CALL DD_SP_GetPendingProjectsAtMyEnd(:projectStatusId, :TeamId)", con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue(":projectStatusId", projectStatusId);
                        cmd.Parameters.AddWithValue(":TeamId", teamId);
                        cmd.CommandTimeout = 0;
                        using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd))
                        {
                            adapter.Fill(pendingProjectsDataSet);
                        }
                    }
                    con.Close();
                }

                LogHelper.Info("pending projects fetch from db successfully : ");

                List<DAS_DD_ProjectPendingAtMyEnd> projectDetailsList = new List<DAS_DD_ProjectPendingAtMyEnd>();
                foreach (DataRow row in pendingProjectsDataSet.Tables[0].Rows)
                {
                    int ProjectId = Convert.ToInt32(row["ProjectId"]);
                    if (!projectDetailsList.Any(i => i.ProjectId == ProjectId))
                    {
                        DAS_DD_ProjectPendingAtMyEnd projectDetails = new DAS_DD_ProjectPendingAtMyEnd
                        {
                            ProjectId = Convert.ToInt32(row["ProjectId"]),
                            ProjectName = row.SafeGetValue<string>("ProjectName"),
                            TerritoryId = row.SafeGetValue<string>("TerritoryId"),
                            TerritoryName = row.SafeGetValue<string>("TerritoryName"),
                            SPO_Name = row.SafeGetValue<string>("SPO_Name"),
                            CustomerDetail = new CustomerDetail
                            {
                                CustomerCode = row.SafeGetValue<string>("CustomerCode"),
                                CustomerName = row.SafeGetValue<string>("CustomerName"),
                                CustomerId = row.SafeGetValue<string>("CustomerId"),
                                Address1 = row.SafeGetValue<string>("Address"),
                                City = row.SafeGetValue<string>("City"),
                                Speciality = row.SafeGetValue<string>("SpecialiityName"),
                            },
                            LastClosingMonth = row.SafeGetValue<DateTime>("LastClosingMonth"),
                            RequestCreatedOn = row.SafeGetValue<DateTime>("RequestCreatedOn"),
                            TrackingRequest = row.SafeGetValue<string>("TrackingRequest"),
                            ProjectDuration = row.SafeGetValue<int>("ProjectDuration"),
                            ProjectStatus = row.SafeGetValue<int>("ProjectStatusId"),
                            MedicalStores = new List<ProjectMedicalStore>(),
                            Products = new List<ProjProductPendingMyEnd>(),
                            SumOfProducts = new SumOfProductsPendingAtMyEnd(),
                            Teams = new List<ProjectTeam>(),
                        };

                        foreach (var Medicalitem in pendingProjectsDataSet.Tables[1].Select($"ProjectId = {ProjectId}"))
                        {
                            string CityId = Medicalitem.SafeGetValue<string>("CityId");
                            string Brick = Medicalitem.SafeGetValue<string>("Brick");
                            string MedicalStoreId = Medicalitem.SafeGetValue<string>("MedicalStoreId");
                            decimal SalesShare = Medicalitem.SafeGetValue<decimal>("SalesShare");

                            projectDetails.MedicalStores.Add(new ProjectMedicalStore()
                            {
                                CityId = CityId,
                                Brick = Brick,
                                MedicalStoreId = MedicalStoreId,
                                SalesShare = SalesShare,
                                SalesShareString = SalesShare.ToString("N0")
                            });
                        }

                        int productrowcount = 0;
                        foreach (var Productitem in pendingProjectsDataSet.Tables[2].Select($"ProjectId = {ProjectId}"))
                        {
                            string ProductId = Productitem.SafeGetValue<string>("ProductId");
                            string Product = Productitem.SafeGetValue<string>("Product");
                            decimal SalesLastSixMonthsValue = Productitem.SafeGetValue<decimal>("SalesLastSixMonthsValue");
                            int ExpectedSalesUnits = Productitem.SafeGetValue<int>("ExpectedSalesUnits");
                            decimal ExpectedSalesValue = decimal.Round(Productitem.SafeGetValue<decimal>("ExpectedSalesValue"), 0);
                            projectDetails.Products.Add(new ProjProductPendingMyEnd()
                            {
                                ProjectId = ProjectId,
                                Product = Product,
                                ProductId = ProductId,
                                ExpectedSalesUnits = ExpectedSalesUnits,
                                ExpectedSalesUnitsString = ExpectedSalesUnits.ToString("N0"),
                                ExpectedSalesValue = ExpectedSalesValue,
                                ExpectedSalesValueString = ExpectedSalesValue.ToString("N0"),
                                SalesLastSixMonthsValue = SalesLastSixMonthsValue,
                                SalesLastSixMonthsValueString = SalesLastSixMonthsValue.ToString("N0"),
                                ProductUnitList = new List<CompetitorListForEdit>()
                            });
                            if (!string.IsNullOrEmpty(ProductId))
                            {
                                string filterExpression = $"ProductId = {ProductId} AND projectId = {ProjectId}";
                                DataView view = new DataView(pendingProjectsDataSet.Tables[3]);
                                view.RowFilter = filterExpression;
                                if (view.Count > 0)
                                {
                                    foreach (DataRowView rowView in view)
                                    {
                                        DataRow CompetitorProductitem = rowView.Row;
                                        string Name = CompetitorProductitem.SafeGetValue<string>("Name");
                                        int Units = CompetitorProductitem.SafeGetValue<int>("Units");
                                        projectDetails.Products[productrowcount].ProductUnitList.Add(new CompetitorListForEdit()
                                        {
                                            Name = Name,
                                            Units = Units,
                                            UnitString = Units.ToString("N0")
                                        });
                                    }
                                }
                            }
                            productrowcount++;
                        }

                        foreach (var Teamsitem in pendingProjectsDataSet.Tables[4].Select($"ProjectId = {ProjectId}"))
                        {
                            string TeamId = Teamsitem.SafeGetValue<string>("TeamId");
                            string FellowApproverId = Teamsitem.SafeGetValue<string>("FellowApproverId");
                            string TeamName = Teamsitem.SafeGetValue<string>("TeamName");

                            projectDetails.Teams.Add(new ProjectTeam()
                            {
                                TeamId = TeamId,
                                TeamName = TeamName,
                                FellowApproverId = FellowApproverId
                            });
                        }
                        projectDetails.FormattedCreatedOn = DateHelper.FormatDate(projectDetails.RequestCreatedOn);

                        projectDetailsList.Add(projectDetails);
                    }
                }

                LogHelper.Info("pending projects bind successfully : ");
                string ProductIds = string.Join(",", projectDetailsList.SelectMany(project => project.Products)
                    .Select(product => product.ProductId).Distinct()
                    .Where(id => id != null)
                    .ToArray());

                await pc.GetUnitsAndRateFromProductIds(ProductIds);
                foreach (var existingProject in projectDetailsList)
                {
                    if (existingProject.Products != null && existingProject.Products.Count > 0)
                    {
                        foreach (var products in existingProject.Products)
                        {
                            var UnitsandRate = await pc.GetUnitsAndRateFromProductIds(products.ProductId);
                            products.LastSixMnthAvgRate = UnitsandRate?.LastSixMnthAvgRate ?? 0;
                            products.LastSixMnthAvgRateString = products.LastSixMnthAvgRate?.ToString("N0");
                            products.Rate = UnitsandRate?.Rate ?? 0;
                            products.RateString = products.Rate?.ToString("N0");
                            products.LastSixMnthAvgUnit = UnitsandRate?.LastSixMnthAvgUnit ?? 0;
                            products.LastSixMnthAvgUnitString = products.LastSixMnthAvgUnit?.ToString("N0");
                            products.LastMnthRate = UnitsandRate?.LastMnthRate ?? 0;
                            products.LastMnthRateString = products.LastMnthRate?.ToString("N0");
                            products.LastMnthUnit = UnitsandRate?.LastMnthUnit ?? 0;
                            products.LastMnthUnitString = products.LastMnthUnit?.ToString("N0");
                            existingProject.SumOfProducts.UpdateWithProduct(products);
                        }
                    }
                }
                return projectDetailsList;
            }
            catch (Exception ex)
            {
                LogHelper.Error($"Error occurred while fetching pending projects: {ex.Message}", ex);
                throw;
            }
        }


        public async Task<List<DAS_DD_ProjectPendingAtMyEnd>> GetPendingProjectsTeams(int teamId)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("connectionString");
                LogHelper.Info("Connection string : " + connectionString);
                ProductComponent pc = new ProductComponent(_configuration);
                DataSet pendingProjectsDataSet = new DataSet();

                using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                {
                    con.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand("CALL DD_SP_GetPendingProjectsTeams(:TeamId)", con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("TeamId", teamId);

                        using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd))
                        {
                            adapter.Fill(pendingProjectsDataSet);
                        }
                    }
                    con.Close();
                }

                LogHelper.Info("pending projects fetch from db successfully : ");

                List<DAS_DD_ProjectPendingAtMyEnd> projectDetailsList = new List<DAS_DD_ProjectPendingAtMyEnd>();
                foreach (DataRow row in pendingProjectsDataSet.Tables[0].Rows)
                {
                    int ProjectId = Convert.ToInt32(row["ProjectId"]);
                    if (!projectDetailsList.Any(i => i.ProjectId == ProjectId))
                    {
                        DAS_DD_ProjectPendingAtMyEnd projectDetails = new DAS_DD_ProjectPendingAtMyEnd
                        {
                            ProjectId = Convert.ToInt32(row["ProjectId"]),
                            ProjectName = row.SafeGetValue<string>("ProjectName"),
                            TerritoryId = row.SafeGetValue<string>("TerritoryId"),
                            TerritoryName = row.SafeGetValue<string>("TerritoryName"),
                            SPO_Name = row.SafeGetValue<string>("SPO_Name"),
                            CustomerDetail = new CustomerDetail
                            {
                                CustomerCode = row.SafeGetValue<string>("CustomerCode"),
                                CustomerName = row.SafeGetValue<string>("CustomerName"),
                                CustomerId = row.SafeGetValue<string>("CustomerId"),
                                Address1 = row.SafeGetValue<string>("Address"),
                                City = row.SafeGetValue<string>("City"),
                                Speciality = row.SafeGetValue<string>("SpecialiityName"),
                            },
                            LastClosingMonth = row.SafeGetValue<DateTime>("LastClosingMonth"),
                            RequestCreatedOn = row.SafeGetValue<DateTime>("RequestCreatedOn"),
                            TrackingRequest = row.SafeGetValue<string>("TrackingRequest"),
                            ProjectDuration = row.SafeGetValue<int>("ProjectDuration"),
                            ProjectStatus = row.SafeGetValue<int>("ProjectStatusId"),
                            MedicalStores = new List<ProjectMedicalStore>(),
                            Products = new List<ProjProductPendingMyEnd>(),
                            SumOfProducts = new SumOfProductsPendingAtMyEnd(),
                            Teams = new List<ProjectTeam>(),
                        };

                        foreach (var Medicalitem in pendingProjectsDataSet.Tables[1].Select($"ProjectId = {ProjectId}"))
                        {
                            string CityId = Medicalitem.SafeGetValue<string>("CityId");
                            string Brick = Medicalitem.SafeGetValue<string>("Brick");
                            string MedicalStoreId = Medicalitem.SafeGetValue<string>("MedicalStoreId");
                            decimal SalesShare = Medicalitem.SafeGetValue<decimal>("SalesShare");

                            projectDetails.MedicalStores.Add(new ProjectMedicalStore()
                            {
                                CityId = CityId,
                                Brick = Brick,
                                MedicalStoreId = MedicalStoreId,
                                SalesShare = SalesShare,
                                SalesShareString = SalesShare.ToString("N0")
                            });
                        }

                        int productrowcount = 0;
                        foreach (var Productitem in pendingProjectsDataSet.Tables[2].Select($"ProjectId = {ProjectId}"))
                        {
                            string ProductId = Productitem.SafeGetValue<string>("ProductId");
                            string Product = Productitem.SafeGetValue<string>("Product");
                            decimal SalesLastSixMonthsValue = Productitem.SafeGetValue<decimal>("SalesLastSixMonthsValue");
                            int ExpectedSalesUnits = Productitem.SafeGetValue<int>("ExpectedSalesUnits");
                            decimal ExpectedSalesValue = decimal.Round(Productitem.SafeGetValue<decimal>("ExpectedSalesValue"), 0);
                            projectDetails.Products.Add(new ProjProductPendingMyEnd()
                            {
                                ProjectId = ProjectId,
                                Product = Product,
                                ProductId = ProductId,
                                ExpectedSalesUnits = ExpectedSalesUnits,
                                ExpectedSalesUnitsString = ExpectedSalesUnits.ToString("N0"),
                                ExpectedSalesValue = ExpectedSalesValue,
                                ExpectedSalesValueString = ExpectedSalesValue.ToString("N0"),
                                SalesLastSixMonthsValue = SalesLastSixMonthsValue,
                                SalesLastSixMonthsValueString = SalesLastSixMonthsValue.ToString("N0"),
                                ProductUnitList = new List<CompetitorListForEdit>()
                            });
                            if (!string.IsNullOrEmpty(ProductId))
                            {
                                string filterExpression = $"ProductId = {ProductId} AND projectId = {ProjectId}";
                                DataView view = new DataView(pendingProjectsDataSet.Tables[3]);
                                view.RowFilter = filterExpression;
                                if (view.Count > 0)
                                {
                                    foreach (DataRowView rowView in view)
                                    {
                                        DataRow CompetitorProductitem = rowView.Row;
                                        string Name = CompetitorProductitem.SafeGetValue<string>("Name");
                                        int Units = CompetitorProductitem.SafeGetValue<int>("Units");
                                        projectDetails.Products[productrowcount].ProductUnitList.Add(new CompetitorListForEdit()
                                        {
                                            Name = Name,
                                            Units = Units,
                                            UnitString = Units.ToString("N0")
                                        });
                                    }
                                }
                            }
                            productrowcount++;
                        }

                        foreach (var Teamsitem in pendingProjectsDataSet.Tables[4].Select($"ProjectId = {ProjectId}"))
                        {
                            string TeamId = Teamsitem.SafeGetValue<string>("TeamId");
                            string FellowApproverId = Teamsitem.SafeGetValue<string>("FellowApproverId");
                            string TeamName = Teamsitem.SafeGetValue<string>("TeamName");

                            projectDetails.Teams.Add(new ProjectTeam()
                            {
                                TeamId = TeamId,
                                TeamName = TeamName,
                                FellowApproverId = FellowApproverId
                            });
                        }
                        projectDetails.FormattedCreatedOn = DateHelper.FormatDate(projectDetails.RequestCreatedOn);
                        projectDetailsList.Add(projectDetails);
                    }
                }

                LogHelper.Info("pending projects bind successfully : ");
                string ProductIds = string.Join(",", projectDetailsList.SelectMany(project => project.Products)
                    .Select(product => product.ProductId).Distinct()
                    .Where(id => id != null)
                    .ToArray());

                await pc.GetUnitsAndRateFromProductIds(ProductIds);
                foreach (var existingProject in projectDetailsList)
                {
                    if (existingProject.Products != null && existingProject.Products.Count > 0)
                    {
                        foreach (var products in existingProject.Products)
                        {
                            var UnitsandRate = await pc.GetUnitsAndRateFromProductIds(products.ProductId);
                            products.LastSixMnthAvgRate = UnitsandRate?.LastSixMnthAvgRate ?? 0;
                            products.LastSixMnthAvgRateString = products.LastSixMnthAvgRate?.ToString("N0");
                            products.Rate = UnitsandRate?.Rate ?? 0;
                            products.RateString = products.Rate?.ToString("N0");
                            products.LastSixMnthAvgUnit = UnitsandRate?.LastSixMnthAvgUnit ?? 0;
                            products.LastSixMnthAvgUnitString = products.LastSixMnthAvgUnit?.ToString("N0");
                            products.LastMnthRate = UnitsandRate?.LastMnthRate ?? 0;
                            products.LastMnthRateString = products.LastMnthRate?.ToString("N0");
                            products.LastMnthUnit = UnitsandRate?.LastMnthUnit ?? 0;
                            products.LastMnthUnitString = products.LastMnthUnit?.ToString("N0");
                            existingProject.SumOfProducts.UpdateWithProduct(products);
                        }
                    }
                }
                return projectDetailsList;
            }
            catch (Exception ex)
            {
                LogHelper.Error($"Error occurred while fetching pending projects: {ex.Message}", ex);
                throw;
            }
        }

       public async Task<ProjectDetails> GetProjectById(int ProjectId)
{
    ProjectDetails projectDetails = new ProjectDetails();
    ProductComponent pc = new ProductComponent(_configuration);
    string connectionString = _configuration.GetConnectionString("connectionString").ToString();

    using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
    {
        con.Open();

        using (NpgsqlCommand cmd = new NpgsqlCommand("CALL DD_SP_GetProjectsById(:projectId)", con))
        {
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("projectId", ProjectId);

            using (NpgsqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    int projectId = reader.GetInt32(reader.GetOrdinal("ProjectId"));

                    if (projectDetails.ProjectId == 0)
                    {
                        projectDetails = new ProjectDetails
                        {
                            ProjectId = projectId,
                            ProjectName = reader.IsDBNull(reader.GetOrdinal("ProjectName")) ? null : reader.GetString(reader.GetOrdinal("ProjectName")),
                            TerritoryName = reader.IsDBNull(reader.GetOrdinal("TerritoryName")) ? null : reader.GetString(reader.GetOrdinal("TerritoryName")),
                            SPO_Name = reader.IsDBNull(reader.GetOrdinal("SPO_Name")) ? null : reader.GetString(reader.GetOrdinal("SPO_Name")),
                            CustomerName = reader.IsDBNull(reader.GetOrdinal("CustomerName")) ? null : reader.GetString(reader.GetOrdinal("CustomerName")),
                            Speciality = reader.IsDBNull(reader.GetOrdinal("CustomerSpeciality")) ? null : reader.GetString(reader.GetOrdinal("CustomerSpeciality")),
                            City = reader.IsDBNull(reader.GetOrdinal("CustomerCity")) ? null : reader.GetString(reader.GetOrdinal("CustomerCity")),
                            RequestCreatedOn = (DateTime)(reader.IsDBNull(reader.GetOrdinal("RequestCreatedOn")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("RequestCreatedOn"))),
                            TeamName = reader.IsDBNull(reader.GetOrdinal("Name")) ? null : reader.GetString(reader.GetOrdinal("Name")),
                            CreatedBy = reader.IsDBNull(reader.GetOrdinal("createdby")) ? 0 : reader.GetInt32(reader.GetOrdinal("createdby")),
                            CreatorRole = reader.IsDBNull(reader.GetOrdinal("CreatorRole")) ? null : reader.GetString(reader.GetOrdinal("CreatorRole")),
                            ProductLists = new List<ProjectList>(),
                            SumOfProducts = new SumOfProducts()
                        };
                    }

                    string productId = reader.IsDBNull(reader.GetOrdinal("ProductId")) ? null : reader.GetString(reader.GetOrdinal("ProductId"));
                    ProjectList product = projectDetails.ProductLists.FirstOrDefault(p => p.ProductId == productId);

                    if (product == null)
                    {
                        product = new ProjectList
                        {
                            ProductId = reader.IsDBNull(reader.GetOrdinal("ProductId")) ? null : reader.GetString(reader.GetOrdinal("ProductId")),
                            ProductName = reader.IsDBNull(reader.GetOrdinal("Product")) ? null : reader.GetString(reader.GetOrdinal("Product")),
                            NextSixMnthRate = Convert.ToInt32(reader.IsDBNull(reader.GetOrdinal("Value")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Value"))),
                            NextMnthUnit = Convert.ToInt32(reader.IsDBNull(reader.GetOrdinal("Units")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Units"))),
                            CompetitorProducts = new List<CompititorList>(),
                        };
                        product.NextSixMnthRateString = product.NextSixMnthRate?.ToString("N0");
                        product.NextMnthUnitString = product.NextMnthUnit?.ToString("N0");
                        projectDetails.ProductLists.Add(product);
                    }

                    product.CompetitorProducts.Add(new CompititorList
                    {
                        Name = reader.IsDBNull(reader.GetOrdinal("CP_NAME")) ? null : reader.GetString(reader.GetOrdinal("CP_NAME")),
                        Units = Convert.ToInt32(reader.IsDBNull(reader.GetOrdinal("Units")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Units"))),
                        UnitString = reader.IsDBNull(reader.GetOrdinal("Units")) ? "0" : reader.GetDecimal(reader.GetOrdinal("Units")).ToString("N0"),
                    });
                }
            }
        }
    }

    if (projectDetails.ProductLists != null && projectDetails.ProductLists.Count > 0)
    {
        foreach (var product in projectDetails.ProductLists)
        {
            var unitsAndRate = await pc.GetUnitsAndRateAsync(product.ProductId);

            if (unitsAndRate != null)
            {
                product.LastSixMnthAvgRate = unitsAndRate.LastSixMnthAvgRate;
                product.LastSixMnthAvgUnit = unitsAndRate.LastSixMnthAvgUnit;
                product.LastMnthRate = unitsAndRate.LastMnthRate;
                product.LastMnthUnit = unitsAndRate.LastMnthUnit;

                product.LastMnthRateString = product.LastMnthRate?.ToString("N0");
                product.LastMnthUnitString = product.LastMnthUnit?.ToString("N0");
                product.LastSixMnthAvgRateString = product.LastSixMnthAvgRate?.ToString("N0");
                product.LastSixMnthAvgUnitString = product.LastSixMnthAvgUnit?.ToString("N0");
                projectDetails.SumOfProducts.UpdateWithProduct(product);
            }
        }
    }

    return projectDetails;
}


        public EDIT_DAS_DD_Project EditProject(int projectId, EDIT_DAS_DD_Project projectData)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string XmlProjectData = string.Empty;
            string XmlProductData = string.Empty;
            string XmlProductDetailData = string.Empty;

            string[] ProjectDataParameters = { "SPO_Name", "TerritoryId" };
            string[] ProjectDataValues = { nValidateValue(projectData.SPO_Name, ""), nValidateValue(projectData.TerritoryId, "") };

            XmlProjectData = "<Insert1>" + CreateXML(ProjectDataParameters, ProjectDataValues, "DAS_DD_Project") + "</Insert1>";

            if (projectData.Products.Count() > 0)
            {
                foreach (var product in projectData.Products)
                {
                    string[] ProductDataParameters = { "ProjectId", "ProductId", "Units", "Value" };
                    string[] ProductDataValues = { projectId.ToString(), product.ProductId, nValidateValue(product.ExpectedSalesUnits.ToString(), "0"), nValidateValue(product.ExpectedSalesValue.ToString(), "0") };

                    XmlProductData += CreateXML(ProductDataParameters, ProductDataValues, "DAS_DD_ProjProduct");

                    if (product.ProductUnitList.Count > 0)
                    {
                        foreach (var item in product.ProductUnitList)
                        {
                            string[] ProductDetailDataParameters = { "ProductId", "ProductName", "Units", "projectId" };
                            string[] ProductDetailDataValues = { product.ProductId, nValidateValue(item.Name, ""), nValidateValue(item.Units.ToString(), "0"), projectId.ToString() };

                            XmlProductDetailData += CreateXML(ProductDetailDataParameters, ProductDetailDataValues, "DAS_DD_CompetitorProduct");
                        }
                    }
                }

                XmlProductData = "<Insert1>" + XmlProductData + "</Insert1>";
                XmlProductDetailData = "<Insert1>" + XmlProductDetailData + "</Insert1>";
            }

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string updateProject = "CALL DAS_DD_ProjectEditXMLSP(:XmlProjectData, :XmlProductData, :XmlProductDetailData, :xmlProjectId)";

                NpgsqlCommand cmd = new NpgsqlCommand(updateProject, con);
                cmd.CommandType = CommandType.Text;

                cmd.Parameters.AddWithValue("XmlProjectData", XmlProjectData);
                cmd.Parameters.AddWithValue("XmlProductData", XmlProductData);
                cmd.Parameters.AddWithValue("XmlProductDetailData", XmlProductDetailData);
                cmd.Parameters.AddWithValue("xmlProjectId", projectId);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            return projectData;
        }

        public void UpdateProjectProducts(NpgsqlConnection con, int projectId, List<ProjProd> products)
        {
            foreach (var product in products)
            {
                string productId = UpdateProduct(con, projectId, product);
                if (product.ProductUnitList != null && product.ProductUnitList.Count > 0)
                {
                    foreach (var competitorProduct in product.ProductUnitList)
                    {
                        UpdateCompetitorProduct(productId, competitorProduct, projectId);
                    }
                }
            }
        }

        public string nValidateValue(string Val , string RetVal)
        {
            if (string.IsNullOrEmpty(Val)) {
                return RetVal;
            }
            return Val;
        }
        public string CreateXML(string[] parameters , string[] values , string SP_param)
        {
            if (parameters.Length != values.Length)
            {
                throw new ArgumentException("The number of parameters must match the number of values.");
            }

            // Start the XML with the root element
            string XML = "<" + SP_param;

            // Append each parameter and value as an attribute
            for (int i = 0; i < parameters.Length; i++)
            {
                XML += $" {parameters[i]}=\"{values[i]}\"";
            }

            // Close the root element
            XML += " />";

            return XML;
        }
        private string UpdateProduct(NpgsqlConnection con, int projectId, ProjProd product)
        {
            string updateProductQuery = "CALL DD_SP_UpdateProjProduct(:ProjectId, :ProductId, :Units, :Value)";

            using (NpgsqlCommand cmd = new NpgsqlCommand(updateProductQuery, con))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("ProjectId", projectId);
                cmd.Parameters.AddWithValue("ProductId", product.ProductId);
                cmd.Parameters.AddWithValue("Units", product.ExpectedSalesUnits);
                cmd.Parameters.AddWithValue("Value", product.ExpectedSalesValue);

                cmd.ExecuteNonQuery();

                return product.ProductId;
            }
        }

        private void UpdateCompetitorProduct(string productId, CompetitorListForEdit competitorProduct, int projectId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                con.Open();
                string updateCompetitorProductQuery = "CALL DD_SP_UpdateCompetitorProduct(:NewProductId, :NewProductName, :NewUnits, :NewProjectId)";

                using (NpgsqlCommand cmd = new NpgsqlCommand(updateCompetitorProductQuery, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("NewProductId", productId);
                    cmd.Parameters.AddWithValue("NewProductName", competitorProduct.Name);
                    cmd.Parameters.AddWithValue("NewUnits", competitorProduct.Units);
                    cmd.Parameters.AddWithValue("NewProjectId", projectId);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static int NextApprovalUserTeamwise(int ProjectId, string Role)
        {
            int empId = 0;
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                con.Open();
                string updateCompetitorProductQuery = "CALL DD_SP_GetEmployeeByTeamAndRole(:ProjectId, :Role)";

                using (NpgsqlCommand cmd = new NpgsqlCommand(updateCompetitorProductQuery, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("ProjectId", ProjectId);
                    cmd.Parameters.AddWithValue("Role", Role);

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        empId = Convert.ToInt32(result);
                    }
                }
            }
            return empId;
        }

        public async Task<(List<ProjectDetails> ProjectList, bool isAllowedToViewRejected)> GetProjectList(int teamId, string roleUser, int status, int EmpId = 0)
        {
            bool isAllowedToViewRejected = true;
            ProductComponent pc = new ProductComponent(_configuration);
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string query = string.Empty;
            roleUser = roleUser.ToLower();
            DataTable pendingProjectsTable = new DataTable();
            DataSet pendingTerritoryProjectsTable = new DataSet();

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                await con.OpenAsync();

                if (status == (int)enStatusList.PendingAtMyTerritories)
                {
                    var policy = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ApprovalAuthority);
                    var roles = IsRoleMatch(policy.Settings);
                    if (roles != null && roles.Any(role => role.RoleVal == true && string.Equals(role.Role, roleUser, StringComparison.OrdinalIgnoreCase)))
                    {
                        query = "CALL DD_SP_GetPendingProjectsInMyTerritories(:TeamId)";
                    }
                    else
                        return (new List<ProjectDetails>(), isAllowedToViewRejected);
                }
                else if (status == (int)enStatusList.Approved)
                {
                    query = "CALL DD_SP_GetApprovedProjects(:TeamId)";
                }
                else if (status == (int)enStatusList.Rejected)
                {
                    isAllowedToViewRejected = IsAllowedToViewRejectedProjects(roleUser);
                    if (!isAllowedToViewRejected)
                    {
                        return (null, isAllowedToViewRejected);
                    }
                    else
                    {
                        query = "CALL DD_SP_GetRejectProjects_For_DSM(:TeamId)";
                    }
                }

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("TeamId", teamId);

                    if (status == (int)enStatusList.Approved)
                    {
                        cmd.Parameters.AddWithValue("ProjectStatusIds", (int)enProjectStatus.Approved);
                        cmd.Parameters.AddWithValue("LoginUserID", EmpId);
                    }
                    if (status == (int)enStatusList.Rejected)
                    {
                        cmd.Parameters.AddWithValue("ProjectStatusIds", (int)enProjectStatus.Rejected);
                        cmd.Parameters.AddWithValue("LoginUserID", EmpId);
                    }
                    if (status == (int)enStatusList.PendingAtMyTerritories)
                    {
                        var projectStatusId = ProjectComponent.GetStatusIdForProject(roleUser);
                        cmd.Parameters.AddWithValue("Status", projectStatusId);
                    }

                    cmd.CommandType = CommandType.Text;
                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd))
                    {
                        await Task.Run(() => adapter.Fill(pendingTerritoryProjectsTable));
                    }
                }

                con.Close();
            }

            List<ProjectDetails> projectDetailsList = new List<ProjectDetails>();
            if (pendingTerritoryProjectsTable.Tables.Count > 0)
            {
                foreach (DataRow row in pendingTerritoryProjectsTable.Tables[0].Rows)
                {
                    ProjectDetails projectDetails = new ProjectDetails
                    {
                        ProjectId = Convert.ToInt32(row["ProjectId"]),
                        ProjectName = row["ProjectName"] as string,
                        TerritoryName = row["TerritoryName"] as string,
                        TerritoryId = Convert.ToInt32(row["TerritoryId"]),
                        SPO_Name = row["SPO_Name"] as string,
                        CustomerName = row["CustomerName"] as string,
                        Speciality = row["CustomerSpeciality"] as string,
                        City = row["CustomerCity"] as string,
                        RequestCreatedOn = Convert.ToDateTime(row["RequestCreatedOn"]),
                        TeamName = row["Name"] as string,
                        ProjectDuration = (row["ProjectDuration"]).ToString(),
                        LastClosingMonth = row["LastClosingMonth"] is DateTime date ? date.ToString("MMMM yyyy") : row["LastClosingMonth"]?.ToString(),
                        ProductLists = new List<ProjectList>(),
                        SumOfProducts = new SumOfProducts()
                    };
                    projectDetails.FormattedCreatedOn = DateHelper.FormatDate(projectDetails.RequestCreatedOn);
                    int ProjectId = Convert.ToInt32(row["ProjectId"]);
                    var TryParseVal = 0;
                    var product = pendingTerritoryProjectsTable.Tables[1].AsEnumerable().Select(row1 => new ProjectList
                    {
                        ProjectId = Convert.ToInt32(row1["ProjectId"]),
                        ProductId = row1["ProductId"] as string,
                        ProductName = row1.Field<string>("Product"),
                        NextSixMnthRate = SafeDecimalToInt32(row1.Field<decimal>("Value")),
                        NextSixMnthRateString = (SafeDecimalToInt32(row1.Field<decimal>("Value"))).ToString("N0"),
                        NextMnthUnit = SafeDecimalToInt32(row1.Field<decimal?>("Units") ?? 0),
                        NextMnthUnitString = (SafeDecimalToInt32(row1.Field<decimal?>("Units") ?? 0)).ToString("N0"),
                        CompetitorProducts = new List<CompititorList>(),

                    }).Where(z => z.ProjectId == ProjectId).ToList();
                    if (product != null && product.Count > 0)
                    {
                        projectDetails.ProductLists.AddRange(product);
                    }

                    foreach (var item in product)
                    {
                        var CompetitorProducts = pendingTerritoryProjectsTable.Tables[2].AsEnumerable().Select(row2 => new CompititorList
                        {
                            Name = row2.Field<string>("Name"),
                            ProductId = row2.Field<string>("ProductId"),
                            ProjectId = row2.Field<int>("projectId"),
                            Units = SafeDecimalToInt32(row2.Field<decimal?>("Units") ?? 0),
                            UnitString = (SafeDecimalToInt32(row2.Field<decimal?>("Units") ?? 0)).ToString("N0")
                        }).Where(z => z.ProductId == item.ProductId && z.ProjectId == item.ProjectId).ToList();

                        item.CompetitorProducts.AddRange(CompetitorProducts);
                    }

                    projectDetailsList.Add(projectDetails);
                }
            }

            string ProductIds = string.Empty;
            ProductIds = string.Join(",", projectDetailsList.SelectMany(project => project.ProductLists)
                .Select(product => product.ProductId).Distinct()
                .Where(id => id != null)
                .ToArray());
            await pc.GetUnitsAndRateFromProductIds(ProductIds);
            foreach (var existingProject in projectDetailsList)
            {
                if (existingProject.ProductLists != null && existingProject.ProductLists.Count > 0)
                {
                    foreach (var products in existingProject.ProductLists)
                    {
                        var UnitsandRate = await pc.GetUnitsAndRateFromProductIds(products.ProductId);

                        products.LastSixMnthAvgRate = UnitsandRate?.LastSixMnthAvgRate ?? 0;
                        products.LastSixMnthAvgUnit = UnitsandRate?.LastSixMnthAvgUnit ?? 0;
                        products.LastMnthRate = UnitsandRate?.LastMnthRate ?? 0;
                        products.LastMnthUnit = UnitsandRate?.LastMnthUnit ?? 0;
                        products.LastSixMnthAvgRateString = products.LastSixMnthAvgRate?.ToString("N0");
                        products.LastSixMnthAvgUnitString = products.LastSixMnthAvgUnit?.ToString("N0"); ;
                        products.LastMnthRateString = products.LastMnthRate?.ToString("N0"); ;
                        products.LastMnthUnitString = products.LastMnthUnit?.ToString("N0"); ;

                        existingProject.SumOfProducts.UpdateWithProduct(products);
                    }
                }
            }
            return (projectDetailsList.OrderByDescending(x => x.ProjectId).ToList(), isAllowedToViewRejected);
        }
        int SafeDecimalToInt32(decimal value)
        {
            if (value > int.MaxValue)
            {
                return 0;
            }
            else if (value < int.MinValue)
            {
                return 0;
            }
            else
            {
                return Convert.ToInt32(value);
            }
        }
        public bool IsAllowedToViewRejectedProjects(string userRole) {

            var policy = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.RejectedDAS);
            var policyDetails = new ConsentFormComponent(_configuration).DeserializeList<RejectedDas>(policy.Settings);
            var userPolicy = policyDetails.FirstOrDefault(p => p.Role.Equals(userRole, StringComparison.OrdinalIgnoreCase));

            if (userPolicy == null)
                return true;  // If no policy found, default to not allowed

            if (userPolicy.IsShow)
            {
                return false; // Don't show anywhere
            }
            else if (userPolicy.IsShowTBD)
            {
                return true; // Show as TBD or Rejected
            }

            return true;
        }

        public async Task<List<ProjectDetails>> GetProjectListByStatusList(int teamId, string roleUser, int status, List<int> ids)
        {
            List<ProjectDetails> projectDetails = new List<ProjectDetails>();
            ProductComponent pc = new ProductComponent(_configuration);
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string query = string.Empty;
            roleUser = roleUser.ToLower();

            string idsString = string.Join(",", ids);

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                await con.OpenAsync();

                if (status == (int)enStatusList.PendingAtMyTerritories)
                {
                    if (roleUser == "spo")
                    {
                        query = "CALL DD_SP_GetPendingProjectsInMyTerritories_SPO(:teamId)";
                    }
                    else if (roleUser == "dsm")
                    {
                        query = "CALL DD_SP_GetPendingProjectsInMyTerritories_For_DSM(:teamId)";
                    }
                    else if (roleUser == "sm")
                    {
                        query = "CALL DD_SP_GetPendingProjectsInMyTerritories_For_SM(:teamId)";
                    }
                }
                else if (status == (int)enStatusList.Approved)
                {
                    if (roleUser == "spo")
                    {
                        query = "CALL DD_SP_GetApprovedProjects_For_SPO(:teamId)";
                    }
                    else if (roleUser == "dsm")
                    {
                        query = "CALL DD_SP_GetApprovedProjects_For_DSM(:teamId)";
                    }
                    else if (roleUser == "sm")
                    {
                        query = "CALL DD_SP_GetApprovedProjects_For_SM(:teamId)";
                    }
                }
                else if (status == (int)enStatusList.Rejected)
                {
                    if (roleUser == "sm")
                    {
                        query = "CALL DD_SP_GetRejectProjects_For_SM(:teamId)";
                    }
                }

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("teamId", teamId);
                    if (status == (int)enStatusList.Approved || status == (int)enStatusList.Rejected)
                    {
                        cmd.Parameters.AddWithValue("projectStatusIds", idsString);
                    }
                    cmd.CommandType = CommandType.Text;

                    using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            int projectId = reader.GetInt32(reader.GetOrdinal("ProjectId"));
                            ProjectDetails project = projectDetails.FirstOrDefault(p => p.ProjectId == projectId);
                            if (project == null)
                            {
                                project = new ProjectDetails
                                {
                                    ProjectId = projectId,
                                    TerritoryName = reader.IsDBNull(reader.GetOrdinal("TerritoryName")) ? null : reader.GetString(reader.GetOrdinal("TerritoryName")),
                                    SPO_Name = reader.IsDBNull(reader.GetOrdinal("SPO_Name")) ? null : reader.GetString(reader.GetOrdinal("SPO_Name")),
                                    CustomerName = reader.IsDBNull(reader.GetOrdinal("CustomerName")) ? null : reader.GetString(reader.GetOrdinal("CustomerName")),
                                    Speciality = reader.IsDBNull(reader.GetOrdinal("CustomerSpeciality")) ? null : reader.GetString(reader.GetOrdinal("CustomerSpeciality")),
                                    City = reader.IsDBNull(reader.GetOrdinal("CustomerCity")) ? null : reader.GetString(reader.GetOrdinal("CustomerCity")),
                                    RequestCreatedOn = reader.IsDBNull(reader.GetOrdinal("RequestCreatedOn")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("RequestCreatedOn")),
                                    TeamName = reader.IsDBNull(reader.GetOrdinal("Name")) ? null : reader.GetString(reader.GetOrdinal("Name")),
                                    ProductLists = new List<ProjectList>(),
                                    SumOfProducts = new SumOfProducts()
                                };
                                project.FormattedCreatedOn = DateHelper.FormatDate(project.RequestCreatedOn);
                                projectDetails.Add(project);
                            }

                            string productId = reader.IsDBNull(reader.GetOrdinal("ProductId")) ? null : reader.GetString(reader.GetOrdinal("ProductId"));
                            ProjectList product = project.ProductLists.FirstOrDefault(p => p.ProductId == productId);

                            if (product == null)
                            {
                                product = new ProjectList
                                {
                                    ProductId = reader.IsDBNull(reader.GetOrdinal("ProductID")) ? null : reader.GetString(reader.GetOrdinal("ProductID")),
                                    ProductName = reader.IsDBNull(reader.GetOrdinal("Product")) ? null : reader.GetString(reader.GetOrdinal("Product")),
                                    NextSixMnthRate = Convert.ToInt32(reader.IsDBNull(reader.GetOrdinal("Value")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Value"))),
                                    NextMnthUnit = Convert.ToInt32(reader.IsDBNull(reader.GetOrdinal("Units")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Units"))),
                                    CompetitorProducts = new List<CompititorList>(),
                                };
                                project.ProductLists.Add(product);
                            }

                            product.CompetitorProducts.Add(new CompititorList
                            {
                                Name = reader.IsDBNull(reader.GetOrdinal("CMP_NAME")) ? null : reader.GetString(reader.GetOrdinal("CMP_NAME")),
                                Units = Convert.ToInt32(reader.IsDBNull(reader.GetOrdinal("CMP_UNITS")) ? 0 : reader.GetDecimal(reader.GetOrdinal("CMP_UNITS")))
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
        public static int GetProjectStatusIdByPolicy(string role)
        {
            role = role.ToLower();
            if (role == enApproverAuthority.dsm.ToString())
                return (int)enProjectStatus.PendingAtDSM;
            else if (role == enApproverAuthority.sm.ToString() || role == enApproverAuthority.rsm.ToString())
                return (int)enProjectStatus.PendingAtSM;
            else if (role == enApproverAuthority.pm.ToString())
                return (int)enProjectStatus.PendingAtPM;
            else if (role == enApproverAuthority.buh.ToString())
                return (int)enProjectStatus.PendingAtBUH;
            else if (role == enApproverAuthority.th.ToString() || role == "Team Head")
                return (int)enProjectStatus.PendingAtTH;
            else if (role == enApproverAuthority.td.ToString() || role == "Team Director")
                return (int)enProjectStatus.PendingAtTD;
            else
                return 0;
        }

        public static int GetDAS_RejectStatusIdByPolicy(string role)
        {
            
            string NextRole = GetApprovalAuthorityNextRole(role).ToLower();

            if (NextRole == enApproverAuthority.dsm.ToString())
                return (int)enProjectStatus.PendingAtDSM;
            else if (NextRole == enApproverAuthority.sm.ToString() || NextRole == enApproverAuthority.rsm.ToString())
                return (int)enProjectStatus.PendingAtSM;
            else if (NextRole == enApproverAuthority.pm.ToString())
                return (int)enProjectStatus.PendingAtPM;
            else if (NextRole == enApproverAuthority.buh.ToString())
                return (int)enProjectStatus.PendingAtBUH;
            else if (NextRole == enApproverAuthority.th.ToString())
                return (int)enProjectStatus.PendingAtTH;
            else if (NextRole == enApproverAuthority.td.ToString())
                return (int)enProjectStatus.PendingAtTD;
            else
                return 0;
        }
        public static int GetProjectStatusIdByProjectPolicy(string role)
        {
            role = role.ToLower();
            if (role == enApproverAuthority.dsm.ToString())
                return (int)enProjectStatus.PendingAtDSM;
            else if (role == enApproverAuthority.sm.ToString() || role == enApproverAuthority.rsm.ToString())
                return (int)enProjectStatus.PendingAtSM;
            else
                return (int)enProjectStatus.Unassigned;
        }
        public static string GetStatusIdForProject(string role)
        {
            role = role.ToLower();

            if (role == enApproverAuthority.sm.ToString() || role == enApproverAuthority.rsm.ToString())
            {
                return $"{(int)enProjectStatus.PendingAtSM}";
            }
            else if (role == enApproverAuthority.dsm.ToString())
            {
                return $"{(int)enProjectStatus.PendingAtDSM}";
            }
            else if (role == enApproverAuthority.pm.ToString())
            {
                return $"{(int)enProjectStatus.PendingAtPM}";
            }
            else
            {
                return string.Empty;
            }
        }
        public async Task<List<ProjectDetails>> GetApprovedRejectProjectList(int teamId, int status)
        {
            List<ProjectDetails> projectDetails = new List<ProjectDetails>();
            ProductComponent pc = new ProductComponent(_configuration);
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string query = string.Empty;

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                await con.OpenAsync();

                if (status == (int)enStatusList.Approved)
                {
                    query = "CALL DD_SP_GetApprovedProjects(:teamId)";
                }
                else if (status == (int)enStatusList.Rejected)
                {
                    query = "CALL DD_SP_GetRejectProjects(:teamId)";
                }

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("teamId", teamId);
                    cmd.CommandType = CommandType.Text;

                    using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            int projectId = reader.GetInt32(reader.GetOrdinal("ProjectId"));
                            ProjectDetails project = projectDetails.FirstOrDefault(p => p.ProjectId == projectId);
                            if (project == null)
                            {
                                project = new ProjectDetails
                                {
                                    ProjectId = projectId,
                                    TerritoryName = reader.IsDBNull(reader.GetOrdinal("TerritoryName")) ? null : reader.GetString(reader.GetOrdinal("TerritoryName")),
                                    SPO_Name = reader.IsDBNull(reader.GetOrdinal("SPO_Name")) ? null : reader.GetString(reader.GetOrdinal("SPO_Name")),
                                    CustomerName = reader.IsDBNull(reader.GetOrdinal("CustomerName")) ? null : reader.GetString(reader.GetOrdinal("CustomerName")),
                                    Speciality = reader.IsDBNull(reader.GetOrdinal("CustomerSpeciality")) ? null : reader.GetString(reader.GetOrdinal("CustomerSpeciality")),
                                    City = reader.IsDBNull(reader.GetOrdinal("CustomerCity")) ? null : reader.GetString(reader.GetOrdinal("CustomerCity")),
                                    RequestCreatedOn = reader.IsDBNull(reader.GetOrdinal("RequestCreatedOn")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("RequestCreatedOn")),
                                    TeamName = reader.IsDBNull(reader.GetOrdinal("Name")) ? null : reader.GetString(reader.GetOrdinal("Name")),
                                    ProductLists = new List<ProjectList>(),
                                    SumOfProducts = new SumOfProducts()
                                };
                                project.FormattedCreatedOn = DateHelper.FormatDate(project.RequestCreatedOn);
                                projectDetails.Add(project);
                            }

                            string productId = reader.IsDBNull(reader.GetOrdinal("ProductId")) ? null : reader.GetString(reader.GetOrdinal("ProductId"));
                            ProjectList product = project.ProductLists.FirstOrDefault(p => p.ProductId == productId);

                            if (product == null)
                            {
                                product = new ProjectList
                                {
                                    ProductId = reader.IsDBNull(reader.GetOrdinal("ProductID")) ? null : reader.GetString(reader.GetOrdinal("ProductID")),
                                    ProductName = reader.IsDBNull(reader.GetOrdinal("Product")) ? null : reader.GetString(reader.GetOrdinal("Product")),
                                    NextSixMnthRate = Convert.ToInt32(reader.IsDBNull(reader.GetOrdinal("Value")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Value"))),
                                    NextMnthUnit = Convert.ToInt32(reader.IsDBNull(reader.GetOrdinal("Units")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Units"))),
                                    CompetitorProducts = new List<CompititorList>(),
                                };
                                project.ProductLists.Add(product);
                            }

                            product.CompetitorProducts.Add(new CompititorList
                            {
                                Name = reader.IsDBNull(reader.GetOrdinal("CMP_NAME")) ? null : reader.GetString(reader.GetOrdinal("CMP_NAME")),
                                Units = Convert.ToInt32(reader.IsDBNull(reader.GetOrdinal("CMP_UNITS")) ? 0 : reader.GetDecimal(reader.GetOrdinal("CMP_UNITS")))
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

        public static List<int> GetAcceptStatusIdByRole(string role)
        {
            role = role.ToLower();
            List<int> statusIds = new List<int>();

            if (role == enApproverAuthority.dsm.ToString().ToLower())
            {
                statusIds.Add((int)enProjectStatus.PendingAtSM);
                statusIds.Add((int)enProjectStatus.PendingAtPM);
                statusIds.Add((int)enProjectStatus.PendingAtBUH);
                statusIds.Add((int)enProjectStatus.PendingAtTH);
                statusIds.Add((int)enProjectStatus.PendingAtTD);
                statusIds.Add((int)enProjectStatus.Approved);
            }
            else if (role == enApproverAuthority.sm.ToString().ToLower())
            {
                statusIds.Add((int)enProjectStatus.PendingAtPM);
                statusIds.Add((int)enProjectStatus.PendingAtBUH);
                statusIds.Add((int)enProjectStatus.PendingAtTH);
                statusIds.Add((int)enProjectStatus.PendingAtTD);
                statusIds.Add((int)enProjectStatus.Approved);
            }
            else if (role == enApproverAuthority.pm.ToString().ToLower())
            {
                statusIds.Add((int)enProjectStatus.PendingAtBUH);
                statusIds.Add((int)enProjectStatus.PendingAtTH);
                statusIds.Add((int)enProjectStatus.PendingAtTD);
                statusIds.Add((int)enProjectStatus.Approved);
            }
            else if (role == enApproverAuthority.buh.ToString().ToLower())
            {
                statusIds.Add((int)enProjectStatus.PendingAtTH);
                statusIds.Add((int)enProjectStatus.PendingAtTD);
                statusIds.Add((int)enProjectStatus.Approved);
            }
            else if (role == enApproverAuthority.th.ToString().ToLower())
            {
                statusIds.Add((int)enProjectStatus.PendingAtTD);
                statusIds.Add((int)enProjectStatus.Approved);
            }
            else if (role == enApproverAuthority.td.ToString().ToLower())
            {
                statusIds.Add((int)enProjectStatus.Approved);
            }
            return statusIds;
        }

        public static List<int> GetRejectStatusIdByRole(string role)
        {
            role = role.ToLower();
            List<int> statusIds = new List<int>();

            if (role == enApproverAuthority.dsm.ToString().ToLower())
            {
                statusIds.Add((int)enProjectStatus.RejectByDSM);
            }
            else if (role == enApproverAuthority.sm.ToString().ToLower())
            {
                statusIds.Add((int)enProjectStatus.RejectByDSM);
                statusIds.Add((int)enProjectStatus.RejectBySM);
                statusIds.Add((int)enProjectStatus.Rejected);
            }
            else if (role == enApproverAuthority.pm.ToString().ToLower())
            {
                statusIds.Add((int)enProjectStatus.RejectByPM);
                statusIds.Add((int)enProjectStatus.RejectByBUH);
                statusIds.Add((int)enProjectStatus.RejectByTH);
                statusIds.Add((int)enProjectStatus.RejectByTD);
            }
            else if (role == enApproverAuthority.buh.ToString().ToLower())
            {
                statusIds.Add((int)enProjectStatus.RejectByBUH);
                statusIds.Add((int)enProjectStatus.RejectByTH);
                statusIds.Add((int)enProjectStatus.RejectByTD);
            }
            else if (role == enApproverAuthority.th.ToString().ToLower())
            {
                statusIds.Add((int)enProjectStatus.RejectByTH);
                statusIds.Add((int)enProjectStatus.RejectByTD);
            }
            else if (role == enApproverAuthority.td.ToString().ToLower())
            {
                statusIds.Add((int)enProjectStatus.RejectByTD);
            }
            return statusIds;
        }





        public static int GetProjectStatusIdByRole(string role)
        {
            role = role.ToLower();

            if (role == enApproverAuthority.spo.ToString() || role == enApproverAuthority.tsm.ToString())
                return (int)enProjectStatus.PendingAtDSM;
            else if (role == enApproverAuthority.dsm.ToString())
                return (int)enProjectStatus.PendingAtSM;
            else if (role == enApproverAuthority.sm.ToString() || role == enApproverAuthority.rsm.ToString())
                return (int)enProjectStatus.PendingAtPM;
            else if (role == enApproverAuthority.pm.ToString())
                return (int)enProjectStatus.PendingAtBUH;
            else if (role == enApproverAuthority.buh.ToString())
                return (int)enProjectStatus.PendingAtTH;
            else if (role == enApproverAuthority.th.ToString())
                return (int)enProjectStatus.PendingAtTD;
            else if (role == enApproverAuthority.td.ToString())
                return (int)enProjectStatus.PendingAtTD;
            else
                return 0;

        }
        public static int ApprovedStatusByRole(string role, string workflowType = "")
        {
            role = role.ToLower();
            if (workflowType == "Project")
            {
                // Special case: For Projects, if SM is the last approver, mark as fully approved
                if (role == enApproverAuthority.sm.ToString().ToLower())
                {
                    return (int)enProjectStatus.Approved;
                }
            }
            string NextRole = GetApprovalAuthorityNextRole(role).ToLower();

            if (NextRole == enApproverAuthority.dsm.ToString())
                return (int)enProjectStatus.PendingAtDSM;
            else if (NextRole == enApproverAuthority.sm.ToString() || NextRole == enApproverAuthority.rsm.ToString())
                return (int)enProjectStatus.PendingAtSM;
            else if (NextRole == enApproverAuthority.pm.ToString())
                return (int)enProjectStatus.PendingAtPM;
            else if (NextRole == enApproverAuthority.buh.ToString())
                return (int)enProjectStatus.PendingAtBUH;
            else if (NextRole == enApproverAuthority.th.ToString() || NextRole == enApproverAuthority.teamhead.ToString())
                return (int)enProjectStatus.PendingAtTH;
            else if (NextRole == enApproverAuthority.td.ToString() || NextRole == enApproverAuthority.teamdirector.ToString())
                return (int)enProjectStatus.PendingAtTD;
            else if (string.IsNullOrEmpty(NextRole))
                return (int)enProjectStatus.Approved;
            else
                return 0;
        }
        public static string GetApprovalAuthorityNextRole(string UserRole)
        {
            PoliciesComponent policies = new PoliciesComponent(_configuration);

            var ApprovedPolicies = policies.GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ApprovalAuthority);

            var data = JsonConvert.DeserializeObject<RoleData>(ApprovedPolicies.Settings);

            bool nextRolefound = false;
            // Loop through Role list and add Role to trueRoles if RoleVal is true
            foreach (var roleInfo in data.Role)
            {
                if (roleInfo.RoleVal)
                {
                    if (nextRolefound)
                    {
                        return roleInfo.Role.ToLower();
                    }
                    if (roleInfo.Role.ToLower() == UserRole)
                    {
                        nextRolefound = true;
                    }
                }
            }
            return string.Empty;
        }
        public static int RejectStatusByRole(string role, string workflowType = "")
        {
            role = role.ToLower();
            if (workflowType == "Project")
            {
                // Special case: For Projects, if SM is the last approver, mark as fully rejected
                if (role == enApproverAuthority.sm.ToString().ToLower())
                {
                    return (int)enProjectStatus.Rejected;
                }
            }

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


        public string getRolesByCharacters(string userRole)
        {
            var role = userRole.ToLower();
            if (role == enApproverAuthority.spo.ToString())
                return role = "Sales Promotion Officer";
            else if (role == enApproverAuthority.dsm.ToString())
                return role = "District Sales Manager";
            else if (role == enApproverAuthority.sm.ToString())
                return role = "Sales Manager";
            else if (role == enApproverAuthority.pm.ToString())
                return role = "Product Manager";
            else if (role == enApproverAuthority.buh.ToString())
                return role = "Business Unit Head";
            return string.Empty;
        }

        public static int GetNextRole(string role)
        {
            string NextRole = GetApprovalAuthorityNextRole(role).ToLower();

            if (NextRole == enApproverAuthority.spo.ToString())
                return (int)enApproverAuthority.dsm;
            else if (NextRole == enApproverAuthority.dsm.ToString())
                return (int)enApproverAuthority.sm;
            else if (NextRole == enApproverAuthority.sm.ToString())
                return (int)enApproverAuthority.pm;
            else if (NextRole == enApproverAuthority.pm.ToString())
                return (int)enApproverAuthority.buh;
            else if (NextRole == enApproverAuthority.buh.ToString())
                return (int)enApproverAuthority.th;
            else if (NextRole == enApproverAuthority.th.ToString())
                return (int)enApproverAuthority.td;
            else
                return 0;
        }

        public static List<ApprovalAuthorityList> IsRoleMatch(string roleJson)
        {
            try
            {
                var roleData = System.Text.Json.JsonSerializer.Deserialize<ApprovalAuthority>(roleJson);
                return roleData?.Role ?? new List<ApprovalAuthorityList>();
            }
            catch (JsonException)
            {
                return new List<ApprovalAuthorityList>();
            }
        }

        public static List<string> RoleList(string roleJson)
        {
            try
            {
                var roleData = System.Text.Json.JsonSerializer.Deserialize<ProjectCreationPolicy>(roleJson);
                if (roleData != null && !string.IsNullOrWhiteSpace(roleData.Role))
                {
                    var roles = new List<string>(roleData.Role.Split(','));
                    return roles;
                }
                return new List<string>();
            }
            catch (JsonException ex)
            {
                return new List<string>();
            }
        }



        public async Task<DASCreationResponse> DASCreationAndProject(DASCreationForWeb project, string UserRole, int? CreatedBy)
        {
            int DASID = 0;
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                DateTime TrackingDate = DateTime.ParseExact($"{project.AcademicServices.Month}-{project.AcademicServices.Year}", Constants.DateFormat, System.Globalization.CultureInfo.InvariantCulture);
                TrackingDate = new DateTime(TrackingDate.Year, TrackingDate.Month, 1);
                string trackingDate = TrackingDate.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ");

                DASComponent dc = new DASComponent(_configuration);
                string insertProcedure = "CALL DD_SP_InsertProjectForWeb(:ProjectName, :TerritoryId, :SPO_Name, :DoctorCode, :Name, :Speciality, :City, :ProjectDuration, :ProjectStatusId, :CreatedBy, :CreatedOn, :LastClosingMonth, :TrackingRequest, :TeamId, :TeamName, :RequestCreatedOn, :UserRole, :ProjectId)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(insertProcedure, con))
                {
                    var policies = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ApprovalAuthority);
                    var IsMatch = IsRoleMatch(policies.Settings);

                    if (IsMatch != null && IsMatch.Any(role => role.RoleVal == true))
                    {
                        var roleForStatus = IsMatch.FirstOrDefault(x => x.RoleVal == true)?.Role;
                        project.ProjectStatusId = GetProjectStatusIdByPolicy(roleForStatus.ToLower());
                    }
                    else
                    {
                        project.ProjectStatusId = GetProjectStatusIdByRole(UserRole);
                    }

                    project.CreatedBy = CreatedBy;
                    project.UserRole = UserRole;
                    var projectCode = $"Project-{project.TeamName}-{DateTime.Now.Year}";

                    cmd.Parameters.AddWithValue("ProjectName", projectCode);
                    cmd.Parameters.AddWithValue("TerritoryId", project.TerritoryId);
                    cmd.Parameters.AddWithValue("SPO_Name", project.SPO_Name);
                    cmd.Parameters.AddWithValue("DoctorCode", project.CustomerDetail.DoctorCode);
                    cmd.Parameters.AddWithValue("Name", project.CustomerDetail.Name);
                    cmd.Parameters.AddWithValue("Speciality", project.CustomerDetail.Speciality);
                    cmd.Parameters.AddWithValue("City", project.CustomerDetail.City);
                    cmd.Parameters.AddWithValue("ProjectDuration", project.AcademicServices.DasDuration);
                    cmd.Parameters.AddWithValue("ProjectStatusId", project.ProjectStatusId);
                    cmd.Parameters.AddWithValue("CreatedBy", CreatedBy);
                    cmd.Parameters.AddWithValue("CreatedOn", DateTime.Now.ToLocalTime());
                    cmd.Parameters.AddWithValue("LastClosingMonth", DBNull.Value);
                    cmd.Parameters.AddWithValue("TrackingRequest", trackingDate.ToString());
                    cmd.Parameters.AddWithValue("TeamId", project.TeamId);
                    cmd.Parameters.AddWithValue("TeamName", project.TeamName);
                    cmd.Parameters.AddWithValue("RequestCreatedOn", project.RequestCreatedOn);
                    cmd.Parameters.AddWithValue("UserRole", UserRole);

                    NpgsqlParameter projectIdParam = new NpgsqlParameter("ProjectId", NpgsqlTypes.NpgsqlDbType.Integer)
                    {
                        Direction = System.Data.ParameterDirection.Output
                    };
                    cmd.Parameters.Add(projectIdParam);

                    await con.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                    int projectId = (int)projectIdParam.Value;
                    project.ProjectId = projectId;

                    DASID = await SaveAcademicAndBeneficiaries(con, projectId, project.ProjectStatusId, project.AcademicServices, project.Benificiaries, project);

                    if (project.vendorQuotations.Count() > 0 && project.vendorQuotations.Any(q => !string.IsNullOrEmpty(q.Vendorname)))
                        dc.SaveQuotationForWeb(project.vendorQuotations, DASID);

                    if (project.Products.Count() > 0)
                    {
                        SaveProjectProducts(con, project.ProjectId, project.Products);
                    }

                    if (project.SharedTeams != null)
                    {
                        string connectionString1 = _configuration.GetConnectionString("connectionString").ToString();
                        using (NpgsqlConnection con1 = new NpgsqlConnection(connectionString1))
                        {
                            SaveTeams(projectId, project.SharedTeams);
                        }
                    }
                    await EntryLogs(DASID, project.CreatedBy, project.ProjectStatusId, project.UserRole);
                }
            }

            return new DASCreationResponse
            {
                Project = project,
                DASID = DASID
            };
        }

        public static async Task EntryLogs(int DasId, int? EmpId, int StatusId, string EmpRole)
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            string query = "CALL DD_SP_CreateDASForWeb_EntryLogs(:DasId, :EmpId, :StatusId, :EmpRole, :EntryDate)";

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("DasId", DasId);
                    cmd.Parameters.AddWithValue("EmpId", EmpId);
                    cmd.Parameters.AddWithValue("StatusId", StatusId);
                    cmd.Parameters.AddWithValue("EmpRole", EmpRole);
                    cmd.Parameters.AddWithValue("EntryDate", DateTime.Now.ToLocalTime());

                    try
                    {
                        await con.OpenAsync();
                        await cmd.ExecuteNonQueryAsync();
                    }
                    catch (PostgresException ex)
                    {
                        Console.WriteLine("Error occurred: " + ex.Message);
                    }
                }
            }
        }

        public async Task<int> SaveAcademicAndBeneficiaries(NpgsqlConnection con, int projectId, int statusId, AcademicService academicServices, Benificiary beneficiaries, DASCreationForWeb project)
        {
            int dasId = 0;
            await con.OpenAsync();
            NpgsqlTransaction transaction = await con.BeginTransactionAsync();
            var DasCode = DASComponent.GenerateDASID(project.TeamName, DateTime.Now.Year);
            try
            {
                using (NpgsqlCommand cmd = con.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "CALL DD_SP_InsertDASProjectForWeb(:TerritoryId, :SPO_Name, :DoctorCode, :Name, :Speciality, :City, :AcademicSpeciality, :PlannedExecutionDate, :Honorarium, :NoofMonths, :MonthlyInstallments, :DsDuration, :Beneficiary, :ProjectId, :ProjectStatusId, :DasCode, :TeamId, :CreatedBy, :CreatedOn, :DASId)";

                    cmd.Parameters.AddWithValue("TerritoryId", project.TerritoryId);
                    cmd.Parameters.AddWithValue("SPO_Name", project.SPO_Name);
                    cmd.Parameters.AddWithValue("DoctorCode", project.CustomerDetail.DoctorCode);
                    cmd.Parameters.AddWithValue("Name", project.CustomerDetail.Name);
                    cmd.Parameters.AddWithValue("Speciality", project.CustomerDetail.Speciality);
                    cmd.Parameters.AddWithValue("City", project.CustomerDetail.City);
                    cmd.Parameters.AddWithValue("AcademicSpeciality", academicServices.AcademicSpeciality);
                    academicServices.PlannedExecutionDate = academicServices.Month + "-" + academicServices.Year;
                    cmd.Parameters.AddWithValue("PlannedExecutionDate", DateTime.ParseExact(academicServices.PlannedExecutionDate, "MMM-yyyy", CultureInfo.InvariantCulture));
                    cmd.Parameters.AddWithValue("Honorarium", academicServices.HonorariumAmount);
                    cmd.Parameters.AddWithValue("NoofMonths", academicServices.noOfMonths);
                    cmd.Parameters.AddWithValue("MonthlyInstallments", academicServices.MonthlyInstallments);
                    cmd.Parameters.AddWithValue("DsDuration", academicServices.DasDuration);
                    cmd.Parameters.AddWithValue("Beneficiary", beneficiaries.BeneficiaryName.ToString());
                    cmd.Parameters.AddWithValue("ProjectId", projectId);
                    cmd.Parameters.AddWithValue("ProjectStatusId", statusId);
                    cmd.Parameters.AddWithValue("DasCode", DasCode);
                    cmd.Parameters.AddWithValue("TeamId", project.TeamId);
                    cmd.Parameters.AddWithValue("CreatedBy", project.CreatedBy);
                    cmd.Parameters.AddWithValue("CreatedOn", DateTime.Now.ToLocalTime());

                    NpgsqlParameter dasIdParam = new NpgsqlParameter("DASId", NpgsqlTypes.NpgsqlDbType.Integer)
                    {
                        Direction = System.Data.ParameterDirection.Output
                    };
                    cmd.Parameters.Add(dasIdParam);

                    if (beneficiaries.BeneficiaryName == (int)enBeneficiary.VendorHeadOffice)
                    {
                        cmd.Parameters.AddWithValue("PaymentMode", DBNull.Value);
                        cmd.Parameters.AddWithValue("Bankname", DBNull.Value);
                        cmd.Parameters.AddWithValue("IBAN", DBNull.Value);
                        cmd.Parameters.AddWithValue("TitleofAccount", DBNull.Value);
                    }

                    if (beneficiaries.PaymentMode == (int)enPaymentMode.Online)
                    {
                        cmd.Parameters.AddWithValue("PaymentMode", (int)beneficiaries.PaymentMode);
                        cmd.Parameters.AddWithValue("Bankname", beneficiaries.BankName);
                        cmd.Parameters.AddWithValue("IBAN", beneficiaries.IBAN);
                        cmd.Parameters.AddWithValue("TitleofAccount", DBNull.Value);
                    }
                    else if (beneficiaries.PaymentMode == (int)enPaymentMode.Cheque)
                    {
                        cmd.Parameters.AddWithValue("PaymentMode", (int)beneficiaries.PaymentMode);
                        cmd.Parameters.AddWithValue("Bankname", DBNull.Value);
                        cmd.Parameters.AddWithValue("IBAN", DBNull.Value);
                        cmd.Parameters.AddWithValue("TitleofAccount", beneficiaries.TitleOfAccount);
                    }

                    await cmd.ExecuteNonQueryAsync();

                    dasId = Convert.ToInt32(cmd.Parameters["DASId"].Value);
                }
                await transaction.CommitAsync();
                await con.CloseAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
            return dasId;
        }

        public string GetRoleByEmpId(int? empId)
        {
            string Role = string.Empty;
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string query = "SELECT Designation FROM vEmployeeAll WHERE EmpId = @EmpId";
                NpgsqlCommand cmd = new NpgsqlCommand(query, con);
                cmd.Parameters.AddWithValue("@EmpId", empId);
                con.Open();
                NpgsqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Role = reader["Designation"] != DBNull.Value ? reader.GetString(reader.GetOrdinal("Designation")) : null;
                }
                reader.Close();
            }
            return Role;
        }

        public string GetInitials(string longString)
        {
            if (string.IsNullOrEmpty(longString))
            {
                throw new ArgumentException("Input string cannot be null or empty.");
            }

            string[] designations = longString.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string initials = string.Join("", designations.Select(w => w[0]).ToArray());

            return initials.ToLower();
        }

        public bool AcceptRejectProject(int projectId, int status)
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string updateQuery = "CALL ApprovedOrReject_Project_SP_ForMobile(:ProjectStatusId, :ProjectId)";

                using (NpgsqlCommand cmd = new NpgsqlCommand(updateQuery, con))
                {
                    cmd.Parameters.AddWithValue("ProjectStatusId", status);
                    cmd.Parameters.AddWithValue("ProjectId", projectId);

                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        public List<TeamDetailsResponse> getTeamDetails(DASTeamDetailsRequest request)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<TeamDetailsResponse> monthlySalesList = new List<TeamDetailsResponse>();

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                con.Open();
                string _sp = "CALL DD_SP_GetDASTeamDetails(:TeamId, :Year)";

                using (NpgsqlCommand cmd = new NpgsqlCommand(_sp, con))
                {
                    cmd.Parameters.AddWithValue("TeamId", request.TeamId);
                    cmd.Parameters.AddWithValue("Year", request.Year);

                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            TeamDetailsResponse monthlySales = new TeamDetailsResponse();
                            monthlySales.Dasid = reader.GetInt32(reader.GetOrdinal("DASId"));
                            monthlySales.TeamId = reader.IsDBNull(reader.GetOrdinal("TeamId")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("TeamId"));
                            monthlySales.Honorarium = reader.GetDecimal(reader.GetOrdinal("Honorarium"));
                            monthlySales.TotalSalesTarget = reader.IsDBNull(reader.GetOrdinal("PlannedBusiness")) ? (decimal?)null : reader.GetDecimal(reader.GetOrdinal("PlannedBusiness"));
                            monthlySales.SalesAchieved = reader.IsDBNull(reader.GetOrdinal("SalesAchieved")) ? (decimal?)null : reader.GetDecimal(reader.GetOrdinal("SalesAchieved"));
                            monthlySales.SalesAchievedPercentage = reader.IsDBNull(reader.GetOrdinal("SalesAchievedPercentage")) ? (decimal?)null : reader.GetDecimal(reader.GetOrdinal("SalesAchievedPercentage"));
                            monthlySales.DASDuration = reader.GetString(reader.GetOrdinal("DasDuration"));
                            monthlySales.DASDurationPassed = reader.GetString(reader.GetOrdinal("DasDurationPassedPercent"));
                            monthlySales.Approvedon = reader.IsDBNull(reader.GetOrdinal("TrackingRequest")) ? (DateTime?)null : ParseDateTime(reader.GetString(reader.GetOrdinal("TrackingRequest")));

                            monthlySalesList.Add(monthlySales);
                        }
                    }
                }
            }

            return monthlySalesList;
        }

        private static DateTime? ParseDateTime(string dateTimeString)
        {
            if (DateTime.TryParse(dateTimeString, out DateTime parsedDate))
            {
                return parsedDate;
            }
            else
            {
                Console.WriteLine($"Failed to parse date: {dateTimeString}");
                return null;
            }
        }
    }
    public class DASCreationResponse
    {
        public DASCreationForWeb Project { get; set; }
        public int DASID { get; set; }
    }
    public class DAS_DD_Project
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string TerritoryId { get; set; }
        public string TerritoryName { get; set; }
        public string SPO_Name { get; set; }
        public CustomerDetail CustomerDetail { get; set; }
        public string LastClosingMonth { get; set; }
        public string TrackingRequest { get; set; }
        public int ProjectDuration { get; set; }
        public List<ProjectMedicalStore> MedicalStores { get; set; }
        public List<ProjProd> Products { get; set; }
        public List<ProjectTeam> Teams { get; set; }
        public int ProjectStatus { get; set; }
        public DateTime RequestCreatedOn { get; set; }
        public int CreatedBy { get; set; }
        public string UserRole { get; set; }
        public int TeamId { get; set; }
        public string TeamName { get; set; }
    }

    public class DAS_DD_ProjectPendingAtMyEnd
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string TerritoryId { get; set; }
        public string TerritoryName { get; set; }
        public string SPO_Name { get; set; }
        public CustomerDetail CustomerDetail { get; set; }
        public DateTime LastClosingMonth { get; set; }
        public string TrackingRequest { get; set; }
        public int ProjectDuration { get; set; }
        public List<ProjectMedicalStore> MedicalStores { get; set; }
        public List<ProjProductPendingMyEnd> Products { get; set; }

        public SumOfProductsPendingAtMyEnd SumOfProducts { get; set; }
        public List<ProjectTeam> Teams { get; set; }
        public int ProjectStatus { get; set; }
        public DateTime RequestCreatedOn { get; set; }
        public int CreatedBy { get; set; }
        public string UserRole { get; set; }
        public int TeamId { get; set; }
        public string TeamName { get; set; }
        public string FormattedCreatedOn { get; set; }
    }
    public class EDIT_DAS_DD_Project
    {
        public int ProjectId { get; set; }
        public string TerritoryId { get; set; }
        public string SPO_Name { get; set; }
        public CustomerDetail CustomerDetail { get; set; }
        public DateTime LastClosingMonth { get; set; }
        public string TrackingRequest { get; set; }
        public int ProjectDuration { get; set; }
        public List<ProjectMedicalStore> MedicalStores { get; set; }
        public List<ProjProd> Products { get; set; }
        public List<ProjectTeam> Teams { get; set; }
        public int ProjectStatus { get; set; }
        public DateTime RequestCreatedOn { get; set; }
        public string CreatedBy { get; set; }
    }

    public class ProjectMedicalStore
    {
        public string CityId { get; set; } = string.Empty;
        public string Brick { get; set; } = string.Empty;
        public string MedicalStoreId { get; set; }
        public decimal SalesShare { get; set; }
        public string SalesShareString { get; set; }
        public string AddedBy { get; set; } = string.Empty;
    }
    public class CompititorList
    {
        public string ProductId { get; set; }
        public int ProjectId { get; set; }
        public string Name { get; set; }
        public int Units { get; set; }
        public string UnitString { get; set; }
    }

    public class ProjProd
    {
        public string ProductId { get; set; }
        public int ProjectId { get; set; }
        public decimal SalesLastSixMonthsValue { get; set; } = 0;
        public double ExpectedSalesUnits { get; set; }
        public string ExpectedSalesUnitsString { get; set; } = string.Empty;
        public decimal ExpectedSalesValue { get; set; }
        public string ExpectedSalesValueString { get; set; } = string.Empty;
        public List<CompetitorListForEdit> ProductUnitList { get; set; }
    }

    public class ProjProductPendingMyEnd
    {
        public string ProductId { get; set; }
        public int ProjectId { get; set; }
        public string Product { get; set; }
        public decimal SalesLastSixMonthsValue { get; set; } = 0;
        public string SalesLastSixMonthsValueString { get; set; }
        public int? ExpectedSalesUnits { get; set; }
        public string ExpectedSalesUnitsString { get; set; }
        public decimal? ExpectedSalesValue { get; set; }
        public string ExpectedSalesValueString { get; set; }

        public decimal? LastSixMnthAvgRate { get; set; }
        public string LastSixMnthAvgRateString { get; set; }
        public decimal? LastMnthRate { get; set; }
        public string LastMnthRateString { get; set; }
        public decimal? LastSixMnthAvgUnit { get; set; }
        public string LastSixMnthAvgUnitString { get; set; }
        public decimal? LastMnthUnit { get; set; }
        public string LastMnthUnitString { get; set; }
        public decimal? Rate { get; set; }
        public string RateString { get; set; }
        public List<CompetitorListForEdit> ProductUnitList { get; set; }
    }
    public class ProjectProduct
    {
        public string ProductId { get; set; }
        public int Units { get; set; }
        public decimal Value { get; set; }
        public List<CompetitorProducts> CompetitorProducts { get; set; } = new List<CompetitorProducts>();
    }


    public class CompetitorListForEdit
    {
        public string Name { get; set; }
        public int Units { get; set; }
        public string UnitString { get; set; }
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
        public string TeamName { get; set; }
        public string FellowApproverId { get; set; }
    }

    public class ProjectDetails
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public int TerritoryId { get; set; }
        public string? TerritoryName { get; set; }
        public string SPO_Name { get; set; }
        public DateTime RequestCreatedOn { get; set; }
        public string LastClosingMonth { get; set; } = string.Empty;
        public string CustomerName { get; set; }
        public string Speciality { get; set; }
        public string City { get; set; }
        public string TeamName { get; set; }
        public int CreatedBy { get; set; }
        public string CreatorRole { get; set; } = string.Empty;
        public string ProjectDuration { get; set; }
        public List<ProjectList> ProductLists { get; set; } = new List<ProjectList>();
        public SumOfProducts SumOfProducts { get; set; }
        public string FormattedCreatedOn { get; set; }
        public decimal SaleShare { get; set; }
    }

    public class SumOfProducts
    {
        public decimal? LastMnthRate { get; set; }
        public string LastMnthRateString { get; set; }
        public decimal? LastMnthUnit { get; set; }
        public string LastMnthUnitString { get; set; }
        public decimal? LastSixMnthAvgRate { get; set; }
        public string LastSixMnthAvgRateString { get; set; }
        public decimal? LastSixMnthAvgUnit { get; set; }
        public string LastSixMnthAvgUnitString { get; set; }
        public decimal? NextSixMnthRate { get; set; }
        public string NextSixMnthRateString { get; set; }
        public decimal? NextMnthUnit { get; set; }
        public string NextMnthUnitString { get; set; }
        public void UpdateWithProduct(ProjectList product)
        {
            LastMnthRate = (LastMnthRate ?? 0) + (product.LastMnthRate ?? 0);
            LastMnthRateString = LastMnthRate?.ToString("N0");
            LastMnthUnit = (LastMnthUnit ?? 0) + (product.LastMnthUnit ?? 0);
            LastMnthUnitString = LastMnthUnit?.ToString("N0");
            LastSixMnthAvgRate = (LastSixMnthAvgRate ?? 0) + (product.LastSixMnthAvgRate ?? 0);
            LastSixMnthAvgRateString = LastSixMnthAvgRate?.ToString("N0");
            LastSixMnthAvgUnit = (LastSixMnthAvgUnit ?? 0) + (product.LastSixMnthAvgUnit ?? 0);
            LastSixMnthAvgUnitString = LastSixMnthAvgUnit?.ToString("N0");
            NextSixMnthRate = (NextSixMnthRate ?? 0) + (product.NextSixMnthRate ?? 0);
            NextSixMnthRateString = NextSixMnthRate?.ToString("N0");
            NextMnthUnit = (NextMnthUnit ?? 0) + (product.NextMnthUnit ?? 0);
            NextMnthUnitString = NextMnthUnit?.ToString("N0");
        }
    }

    public class SumOfProductsPendingAtMyEnd
    {
        public decimal? LastMnthRate { get; set; }
        public string LastMnthRateString { get; set; }
        public decimal? LastMnthUnit { get; set; }
        public string LastMnthUnitString { get; set; }
        public decimal? LastSixMnthAvgRate { get; set; }
        public string LastSixMnthAvgRateString { get; set; }
        public decimal? LastSixMnthAvgUnit { get; set; }
        public string LastSixMnthAvgUnitString { get; set; }
        public decimal? NextSixMnthRate { get; set; }
        public string NextSixMnthRateString { get; set; }
        public decimal? NextMnthUnit { get; set; }
        public string NextMnthUnitString { get; set; }
        public void UpdateWithProduct(ProjProductPendingMyEnd product)
        {
            LastMnthRate = (LastMnthRate ?? 0) + (product.LastMnthRate ?? 0);
            LastMnthRateString = LastMnthRate?.ToString("N0");
            LastMnthUnit = (LastMnthUnit ?? 0) + (product.LastMnthUnit ?? 0);
            LastMnthUnitString = LastMnthUnit?.ToString("N0");
            LastSixMnthAvgRate = (LastSixMnthAvgRate ?? 0) + (product.LastSixMnthAvgRate ?? 0);
            LastSixMnthAvgRateString = LastSixMnthAvgRate?.ToString("N0");
            LastSixMnthAvgUnit = (LastSixMnthAvgUnit ?? 0) + (product.LastSixMnthAvgUnit ?? 0);
            LastSixMnthAvgUnitString = LastSixMnthAvgUnit?.ToString("N0");
            NextSixMnthRate = (NextSixMnthRate ?? 0) + (product.ExpectedSalesValue ?? 0);
            NextSixMnthRateString = NextSixMnthRate?.ToString("N0");
            NextMnthUnit = (NextMnthUnit ?? 0) + Convert.ToDecimal((product.ExpectedSalesUnits ?? 0));
            NextMnthUnitString = NextMnthUnit?.ToString("N0");
        }
    }

    public class ProjectList
    {
        public string ProductId { get; set; }
        public int ProjectId { get; set; }
        public string ProductName { get; set; }
        public decimal? LastSixMnthAvgRate { get; set; }
        public string LastSixMnthAvgRateString { get; set; }
        public decimal? LastMnthRate { get; set; }
        public string LastMnthRateString { get; set; }
        public decimal? LastSixMnthAvgUnit { get; set; }
        public string LastSixMnthAvgUnitString { get; set; }
        public decimal? LastMnthUnit { get; set; }
        public string LastMnthUnitString { get; set; }
        public int? NextSixMnthRate { get; set; }
        public string NextSixMnthRateString { get; set; }
        public int? NextMnthUnit { get; set; }
        public string NextMnthUnitString { get; set; }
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

    public class VendorQuotationForWeb
    {
        public string Vendorname { get; set; }
        public decimal Amount { get; set; }
        public string File { get; set; }
        public bool IsRecommended { get; set; }
    }

    public class DASCreationForWeb
    {
        public string TeamId { get; set; } = string.Empty;
        public string TeamName { get; set; } = string.Empty;
        public string TerritoryId { get; set; } = string.Empty;
        public string? SPO_Name { get; set; } = string.Empty;
        public decimal? Budget { get; set; }
        public decimal? BudgetApprovedDAS { get; set; }
        public decimal? BudgetPendingDAS { get; set; }
        public CustomerDetailForCreateDASWeb CustomerDetail { get; set; }
        public List<VendorQuotationForWeb>? vendorQuotations { get; set; }
        public AcademicService AcademicServices { get; set; }
        public Benificiary Benificiaries { get; set; }
        public List<ProjectMedicalStore> MedicalStores { get; set; }
        public List<ProjProd> Products { get; set; }
        public List<ProjectTeam>? SharedTeams { get; set; }
        public DateTime? RequestCreatedOn { get; set; }
        public int ProjectStatusId { get; set; }
        public int ProjectId { get; set; }
        public int? CreatedBy { get; set; }
        public string UserRole { get; set; }
        public DateTime? ApprovedOn { get; set; }
        public string ApprovedBy { get; set; }
    }


    public class CustomerDetailForWeb
    {
        public string DoctorId { get; set; }
        public int DoctorCode { get; set; }
        public string Name { get; set; }
        public int SpecialityId { get; set; }
        public string Speciality { get; set; }
        public string City { get; set; }
        public string CityId { get; set; } = string.Empty;
        public string BrickId { get; set; } = string.Empty;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public List<Address> Addresses { get; set; }
        public int PendingRequestCount { get; set; }
        public List<DASDoctorCountResponse> PendingRequestCountDetails { get; set; }
        public int ApprovedRequestCount { get; set; }
        public List<DASDoctorCountResponse> ApprovedRequestCountDetails { get; set; }

    }
    public class CustomerDetailForCreateDASWeb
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
    public class Address
    {
        public string Address1 { get; set; }
        public string Address2 { get; set; }
    }
    public class Benificiary
    {
        public int? BeneficiaryName { get; set; } = null;
        public int? PaymentMode { get; set; }
        public string BankName { get; set; } = string.Empty;
        public string IBAN { get; set; } = string.Empty;
        public string TitleOfAccount { get; set; } = string.Empty;

    }
    public class AcademicService
    {
        public string AcademicSpeciality { get; set; }
        public decimal HonorariumAmount { get; set; }
        public decimal MonthlyInstallments { get; set; }
        public int noOfMonths { get; set; }
        public string PlannedExecutionDate { get; set; }
        public string DasDuration { get; set; }
        public string Month { get; set; }
        public string Year { get; set; }
    }
    public class CustomerDetail
    {
        public string CustomerId { get; set; }
        public string CustomerName { get; set; } = "Dr. Shariq";
        public string CustomerCode { get; set; } = "123456798";
        public string Speciality { get; set; } = "Orthopedic";
        public string City { get; set; } = "Karachi";
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string Address1 { get; set; }
        public decimal Distance { get; set; }
        public string BrickId { get; set; }
        public string CityId { get; set; }
    }

    public class DASTeamDetailsRequest
    {
        public int? TeamId { get; set; } = null;
        public int? Year { get; set; } = null;
    }

    public class TeamDetailsResponse
    {

        public int? TeamId { get; set; }
        public int? Dasid { get; set; }
        public decimal? Honorarium { get; set; }
        public DateTime? Approvedon { get; set; }
        public decimal? TotalSalesTarget { get; set; }
        public decimal? SalesAchieved { get; set; }
        public decimal? SalesAchievedPercentage { get; set; }
        public string? DASDuration { get; set; }
        public string DASDurationPassed { get; set; }
    }
    public class RoleData
    {
        public int HonorariumAmount { get; set; }
        public int SalesTarget { get; set; }
        public string UserRoles { get; set; }
        public List<RoleInfo> Role { get; set; }
    }

    public class RoleInfo
    {
        public string Role { get; set; }
        public bool RoleVal { get; set; }
    }
}