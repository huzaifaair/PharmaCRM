using CRM_V5_API.Helper;
using SoftronicServices;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using CRM_V5_API.Models.UnderPerformingDAS;
using CRM_V5_API.Models.DAS;
using CRM_V5_API.Models.Project;
using CRM_V5_API.Models.Policies;
using Npgsql;

namespace CRM_V5_API.Models.DashboardAPIs
{
    public class DashboardComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);
        public DashboardComponent(IConfiguration configuration)
        {
            //_configuration = configuration;
            string connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
        }

        public DashboardAPIResult GetCountOfDashboardAPIs(int status,int teamId = 0)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            DashboardAPIResult result = new DashboardAPIResult();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string countQuery = "DD_SP_DashboardAPIs";
                using (SqlCommand cmd = new SqlCommand(countQuery, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Status", status);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string dashboardType = reader.GetString(reader.GetOrdinal("DashboardType"));
                            int count = reader.GetInt32(reader.GetOrdinal("Count"));

                            if (dashboardType == "PendingDAS")
                            {
                                result.PendingDAS = count;
                            }
                            else if (dashboardType == "PendingProject")
                            {
                                result.PendingProject = count;
                            }
                            else if (dashboardType == "PendingUnderperforming")
                            {
                                result.PendingUnderperforming = new UnderPerformingDASComponent(_configuration).GetSingleUnderperformingDAS(enRequestForType.AtMyEnd,teamId,0).Count;
                            }
                            else if (dashboardType == "PendingPOR")
                            {
                                result.PendingPOR = count;
                            }
                            else if (dashboardType == "PendingConsent")
                            {
                                result.PendingConsent = count;
                            }
                        }
                    }
                }
            }
            return result;
        }




        public List<GetOpenDAS> GetOpenDasDetails(int EmpId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString");
            List<GetOpenDAS> openDas = new List<GetOpenDAS>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DD_SP_GetOpenDASDetails";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    cmd.Parameters.AddWithValue("@EmpId", EmpId);
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int projectId = reader.TryGetValue<int>("ProjectId");
                            var data = openDas.FirstOrDefault(p => p.ProjectId == projectId);
                            if (data == null)
                            {
                                int durationPassedDays = reader.TryGetValue<int>("DurationPassedDays");
                                int durationRemainingDays = reader.TryGetValue<int>("DurationRemainingDays");
                                data = new GetOpenDAS
                                {
                                    ProjectId = projectId,
                                    DAS_ID = reader.TryGetValue<int>("DASId"),
                                    DASCode = reader.TryGetValue<string>("DASCode"),
                                    ProjectName = reader.TryGetValue<string>("ProjectName"),
                                    Region = reader.TryGetValue<string>("Region"),
                                    District = reader.TryGetValue<string>("District"),
                                    Territory = reader.TryGetValue<string>("TerritoryName"),
                                    Doctor = reader.TryGetValue<string>("CustomerName"),
                                    Speciality = reader.TryGetValue<string>("CustomerSpeciality"),
                                    Honorarium = reader.TryGetValue<decimal>("Honorarium"),
                                    SalesTarget = reader.TryGetValue<decimal>("SalesTarget"),
                                    SalesAchieved = reader.TryGetValue<decimal>("SalesAchieve"),
                                    DurationPassed = FormatDuration(durationPassedDays),
                                    DurationRemaining = RemainingFormatDuration(durationRemainingDays),
                                    CreatedOn = reader.TryGetValue<DateTime>("CreatedOn"),
                                    Duration = reader.TryGetValue<int>("ProjectDuration"),
                                };
                                data.HonorariumString = data.Honorarium.ToString("N0");
                                data.SalesTargetString = data.SalesTarget.ToString("N0");
                                data.SalesAchievedString = data.SalesAchieved.ToString("N0");
                                openDas.Add(data);
                            }
                        }
                    }
                }
            }
            return openDas.OrderByDescending(x => x.CreatedOn).ToList();
        }

        public List<GetOpenDAS> GetOpenDasDetailsByTeamId(int TeamId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString");
            List<GetOpenDAS> openDas = new List<GetOpenDAS>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DD_SP_GetOpenDASByTeam";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    cmd.Parameters.AddWithValue("@TeamId", TeamId);
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int projectId = reader.TryGetValue<int>("ProjectId");
                            var data = openDas.FirstOrDefault(p => p.ProjectId == projectId);
                            if (data == null)
                            {
                                int durationPassedDays = reader.TryGetValue<int>("DurationPassedDays");
                                int durationRemainingDays = reader.TryGetValue<int>("DurationRemainingDays");
                                data = new GetOpenDAS
                                {
                                    ProjectId = projectId,
                                    DAS_ID = reader.TryGetValue<int>("DASId"),
                                    DASCode = reader.TryGetValue<string>("DASCode"),
                                    ProjectName = reader.TryGetValue<string>("ProjectName"),
                                    Region = reader.TryGetValue<string>("Region"),
                                    District = reader.TryGetValue<string>("District"),
                                    Territory = reader.TryGetValue<string>("TerritoryName"),
                                    Doctor = reader.TryGetValue<string>("CustomerName"),
                                    Speciality = reader.TryGetValue<string>("CustomerSpeciality"),
                                    Honorarium = reader.TryGetValue<decimal>("Honorarium"),
                                    SalesTarget = reader.TryGetValue<decimal>("SalesTarget"),
                                    SalesAchieved = reader.TryGetValue<decimal>("SalesAchieve"),
                                    DurationPassed = FormatDuration(durationPassedDays),
                                    DurationRemaining = RemainingFormatDuration(durationRemainingDays),
                                    CreatedOn = reader.TryGetValue<DateTime>("CreatedOn"),
                                    Duration = reader.TryGetValue<int>("ProjectDuration"),
                                };
                                data.SalesAchievedString = data.SalesAchieved.ToString("N0");
                                data.SalesTargetString = data.SalesTarget.ToString("N0");
                                data.HonorariumString = data.Honorarium.ToString("N0");
                                openDas.Add(data);
                            }
                        }
                    }
                }
            }
            return openDas.OrderBy(x => x.CreatedOn).ToList();
        }

        private string FormatDuration(int totalDays)
        {
            int months = totalDays / 30;
            int days = totalDays % 30;
            return $"{months} months {days} days";
        }

        private string RemainingFormatDuration(int totalDays)
        {
            if (totalDays < 0)
            {
                return "0 days";
            }

            int days = totalDays % 30;
            if (days < 0)
            {
                days = 0;
            }
            return $"{days} days";
        }

        public int GetCountsByModule(int modules, int type, int status, int teamId, List<int> ids , int EmpId, string role = "")
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string query = "DD_SP_GetCountByModule";
            int count = 0;

            string idsString = string.Join(",", ids);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Module", modules);
                    cmd.Parameters.AddWithValue("@Type", type);

                    if (modules == (int)enModules.Projects)
                    {
                        if (type == (int)enCountStatusListing.RequestAtMyEnd)
                        {
                            var projectStatusId = ProjectComponent.GetStatusIdForProject(role);
                            cmd.Parameters.AddWithValue("@Status", projectStatusId);
                            cmd.Parameters.AddWithValue("@TeamId", teamId);

                        }
                        else if (type == (int)enCountStatusListing.RequestInTerritory)
                        {
                            var policy = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ApprovalAuthority);
                            var roles = ProjectComponent.IsRoleMatch(policy.Settings);
                            if (roles != null && roles.Any(urole => urole.RoleVal == true && string.Equals(urole.Role, role, StringComparison.OrdinalIgnoreCase)))
                            {
                                var projectStatusId = ProjectComponent.GetStatusIdForProject(role);
                                cmd.Parameters.AddWithValue("@Status", projectStatusId);
                                cmd.Parameters.AddWithValue("@TeamId", teamId);
                            }
                            else {
                                return count = 0;
                            }
                            
                        }
                        else if (type == (int)enCountStatusListing.RequestApproved)
                        {
                            cmd.Parameters.AddWithValue("@TeamId", teamId);
                            cmd.Parameters.AddWithValue("@EmpId", EmpId);
                            cmd.Parameters.AddWithValue("@ProjectStatusIds", idsString);
                        }
                        else if (type == (int)enCountStatusListing.RequestTBD)
                        {
                            cmd.Parameters.AddWithValue("@TeamId", teamId);
                            cmd.Parameters.AddWithValue("@EmpId", EmpId);
                            cmd.Parameters.AddWithValue("@ProjectStatusIds", idsString);
                        }
                    }
                    else if (modules == (int)enModules.DAS)
                    {
                        if (type == (int)enCountStatusListing.RequestAtMyEnd)
                        {
                            cmd.Parameters.AddWithValue("@Status", status);
                        }
                        else if (type == (int)enCountStatusListing.RequestInTerritory)
                        {
                            cmd.Parameters.AddWithValue("@EmpID", EmpId);
                            cmd.Parameters.AddWithValue("@ProjectStatusIds", idsString);
                        }
                        else if (type == (int)enCountStatusListing.RequestApproved)
                        {
                            cmd.Parameters.AddWithValue("@TeamId", teamId);
                            cmd.Parameters.AddWithValue("@ProjectStatusIds", idsString);
                        }
                        else if (type == (int)enCountStatusListing.RequestTBD)
                        {
                            cmd.Parameters.AddWithValue("@TeamId", teamId);
                            cmd.Parameters.AddWithValue("@ProjectStatusIds", idsString);
                        }
                    }
                    else if (modules == (int)enModules.ConsentForm)
                    {
                        cmd.Parameters.AddWithValue("@TeamId", teamId);
                    }
                        cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 0;
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            count = reader.TryGetValue<int>("TotalCount");
                        }
                    }
                }
            }
            return count;
        }

        public DashboardAPIResult GetCountOfDashboardByTeam(int status , int TeamId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            DashboardAPIResult result = new DashboardAPIResult();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string countQuery = "DD_SP_DashboardCountTeam";
                using (SqlCommand cmd = new SqlCommand(countQuery, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@TeamId", TeamId); 
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string dashboardType = reader.GetString(reader.GetOrdinal("DashboardType"));
                            int count = reader.GetInt32(reader.GetOrdinal("Count"));

                            if (dashboardType == "PendingDAS")
                            {
                                result.PendingDAS = count;
                            }
                            else if (dashboardType == "PendingProject")
                            {
                                result.PendingProject = count;
                            }
                            else if (dashboardType == "PendingConsent")
                            {
                                result.PendingConsent = count;
                            }
                            else if (dashboardType == "PendingPOR")
                            {
                                result.PendingPOR = count;
                            }
                            else if (dashboardType == "PendingUnderperforming")
                            {
                                result.PendingUnderperforming = count;
                            }
                        }
                    }
                }
            }
            return result;
        }

        public List<EmployeeLookup> GetEmployeeDataForLookup()
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<EmployeeLookup> result = new List<EmployeeLookup>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _SP = "DD_SP_GETEMPLOYEE_LOOKUP";
                using (SqlCommand cmd = new SqlCommand(_SP, con))
                {
                    cmd.CommandTimeout = 0;
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            EmployeeLookup model = new EmployeeLookup();
                            model.EmpId = reader.TryGetValue<int>("EmpId");
                            model.EmpCode = reader.TryGetValue<string>("EmpCode");
                            model.EmployeeName = reader.TryGetValue<string>("EmployeeName");
                            model.MainDepartment = reader.TryGetValue<string>("MainDepartment");
                            model.Department = reader.TryGetValue<string>("Department");
                            model.Designation = reader.TryGetValue<string>("Designation");
                            model.Active = reader.TryGetValue<string>("Active");
                            model.Role = reader.TryGetValue<string>("Role");

                            result.Add(model);

                        }
                    }
                }
            }
            return result;
        }

        public List<EmployeeRoles> GetEmployeeRoles()
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<EmployeeRoles> result = new List<EmployeeRoles>();

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string _SP = "SELECT * FROM DAS_RoleHierarchyManagement WHERE Active <> 0";
                using (NpgsqlCommand cmd = new NpgsqlCommand(_SP, con))
                {
                    cmd.CommandTimeout = 0;
                    con.Open();
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            EmployeeRoles model = new EmployeeRoles();
                            model.RoleId = reader.GetInt32(reader.GetOrdinal("Id"));
                            model.RoleName = reader.GetString(reader.GetOrdinal("RoleName"));
                            model.IsFieldForce = reader.GetBoolean(reader.GetOrdinal("IsFieldForce"));
                            model.IsHeadOffice = reader.GetBoolean(reader.GetOrdinal("IsHeadOffice"));
                            model.Active = reader.GetBoolean(reader.GetOrdinal("Active"));

                            result.Add(model);
                        }
                    }
                }
            }
            return result;
        }
    }

    public class GetOpenDAS
    {
        public int DAS_ID { get; set; }
        public string DASCode { get; set; }
        public string ProjectName { get; set; }
        public int ProjectId { get; set; }
        public string Region { get; set; }
        public string District { get; set; }
        public string Territory { get; set; }
        public string Doctor { get; set; }
        public string Speciality { get; set; }
        public decimal Honorarium { get; set; }
        public string HonorariumString { get; set; }
        public decimal SalesTarget { get; set; }
        public string SalesTargetString { get; set; }
        public decimal SalesAchieved { get; set; }
        public string SalesAchievedString { get; set; }
        public string DurationPassed { get; set; }
        public string DurationRemaining { get; set; }
        public DateTime CreatedOn { get; set; }
        public int Duration { get; set; }

    }

    public class DashboardAPIResult
    {
        public int PendingDAS { get; set; }
        public int PendingProject { get; set; }
        public int PendingConsent { get; set; }
        public int PendingPOR { get; set; }
        public int PendingUnderperforming { get; set; }
    }

    public class EmployeeLookup
    {
        public int EmpId { get; set; }
        public string EmpCode { get; set; }
        public string EmployeeName { get; set; }
        public string MainDepartment { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public string Active { get; set; }
        public string Role { get; set; }
    }

    public class EmployeeRoles
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public bool IsFieldForce { get; set; }
        public bool IsHeadOffice { get; set; }
        public bool Active { get; set; }
    }
}