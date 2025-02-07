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

        public DashboardAPIResult GetCountOfDashboardAPIs(int status, int teamId = 0)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            DashboardAPIResult result = new DashboardAPIResult();
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string countQuery = "CALL DD_SP_DashboardAPIs(:status)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(countQuery, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("status", status);
                    con.Open();
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string dashboardType = reader.GetString(reader.GetOrdinal("DashboardType"));
                            int count = reader.GetInt32(reader.GetOrdinal("Count"));

                            switch (dashboardType)
                            {
                                case "PendingDAS":
                                    result.PendingDAS = count;
                                    break;
                                case "PendingProject":
                                    result.PendingProject = count;
                                    break;
                                case "PendingUnderperforming":
                                    result.PendingUnderperforming = new UnderPerformingDASComponent(_configuration).GetSingleUnderperformingDAS(enRequestForType.AtMyEnd, teamId, 0).Count;
                                    break;
                                case "PendingPOR":
                                    result.PendingPOR = count;
                                    break;
                                case "PendingConsent":
                                    result.PendingConsent = count;
                                    break;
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
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string query = "CALL DD_SP_GetOpenDASDetails(:empId)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    con.Open();
                    cmd.Parameters.AddWithValue("empId", EmpId);
                    cmd.CommandType = CommandType.Text;
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int projectId = reader.GetInt32(reader.GetOrdinal("ProjectId"));
                            var data = openDas.FirstOrDefault(p => p.ProjectId == projectId);
                            if (data == null)
                            {
                                int durationPassedDays = reader.GetInt32(reader.GetOrdinal("DurationPassedDays"));
                                int durationRemainingDays = reader.GetInt32(reader.GetOrdinal("DurationRemainingDays"));
                                data = new GetOpenDAS
                                {
                                    ProjectId = projectId,
                                    DAS_ID = reader.GetInt32(reader.GetOrdinal("DASId")),
                                    DASCode = reader.GetString(reader.GetOrdinal("DASCode")),
                                    ProjectName = reader.GetString(reader.GetOrdinal("ProjectName")),
                                    Region = reader.GetString(reader.GetOrdinal("Region")),
                                    District = reader.GetString(reader.GetOrdinal("District")),
                                    Territory = reader.GetString(reader.GetOrdinal("TerritoryName")),
                                    Doctor = reader.GetString(reader.GetOrdinal("CustomerName")),
                                    Speciality = reader.GetString(reader.GetOrdinal("CustomerSpeciality")),
                                    Honorarium = reader.GetDecimal(reader.GetOrdinal("Honorarium")),
                                    SalesTarget = reader.GetDecimal(reader.GetOrdinal("SalesTarget")),
                                    SalesAchieved = reader.GetDecimal(reader.GetOrdinal("SalesAchieve")),
                                    DurationPassed = FormatDuration(durationPassedDays),
                                    DurationRemaining = RemainingFormatDuration(durationRemainingDays),
                                    CreatedOn = reader.GetDateTime(reader.GetOrdinal("CreatedOn")),
                                    Duration = reader.GetInt32(reader.GetOrdinal("ProjectDuration")),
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
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string query = "CALL DD_SP_GetOpenDASByTeam(:teamId)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    con.Open();
                    cmd.Parameters.AddWithValue("teamId", TeamId);
                    cmd.CommandType = CommandType.Text;
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int projectId = reader.GetInt32(reader.GetOrdinal("ProjectId"));
                            var data = openDas.FirstOrDefault(p => p.ProjectId == projectId);
                            if (data == null)
                            {
                                int durationPassedDays = reader.GetInt32(reader.GetOrdinal("DurationPassedDays"));
                                int durationRemainingDays = reader.GetInt32(reader.GetOrdinal("DurationRemainingDays"));
                                data = new GetOpenDAS
                                {
                                    ProjectId = projectId,
                                    DAS_ID = reader.GetInt32(reader.GetOrdinal("DASId")),
                                    DASCode = reader.GetString(reader.GetOrdinal("DASCode")),
                                    ProjectName = reader.GetString(reader.GetOrdinal("ProjectName")),
                                    Region = reader.GetString(reader.GetOrdinal("Region")),
                                    District = reader.GetString(reader.GetOrdinal("District")),
                                    Territory = reader.GetString(reader.GetOrdinal("TerritoryName")),
                                    Doctor = reader.GetString(reader.GetOrdinal("CustomerName")),
                                    Speciality = reader.GetString(reader.GetOrdinal("CustomerSpeciality")),
                                    Honorarium = reader.GetDecimal(reader.GetOrdinal("Honorarium")),
                                    SalesTarget = reader.GetDecimal(reader.GetOrdinal("SalesTarget")),
                                    SalesAchieved = reader.GetDecimal(reader.GetOrdinal("SalesAchieve")),
                                    DurationPassed = FormatDuration(durationPassedDays),
                                    DurationRemaining = RemainingFormatDuration(durationRemainingDays),
                                    CreatedOn = reader.GetDateTime(reader.GetOrdinal("CreatedOn")),
                                    Duration = reader.GetInt32(reader.GetOrdinal("ProjectDuration")),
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

        public int GetCountsByModule(int modules, int type, int status, int teamId, List<int> ids, int EmpId, string role = "")
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string query = "CALL DD_SP_GetCountByModule(:module, :type, :status, :teamId, :ids, :empId, :role)";
            int count = 0;
            string idsString = string.Join(",", ids);

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("module", modules);
                    cmd.Parameters.AddWithValue("type", type);
                    cmd.Parameters.AddWithValue("status", status);
                    cmd.Parameters.AddWithValue("teamId", teamId);
                    cmd.Parameters.AddWithValue("ids", idsString);
                    cmd.Parameters.AddWithValue("empId", EmpId);
                    cmd.Parameters.AddWithValue("role", role);
                    con.Open();
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            count = reader.GetInt32(reader.GetOrdinal("TotalCount"));
                        }
                    }
                }
            }
            return count;
        }

        public DashboardAPIResult GetCountOfDashboardByTeam(int status, int TeamId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            DashboardAPIResult result = new DashboardAPIResult();

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string countQuery = "CALL DD_SP_DashboardCountTeam(:status, :teamId)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(countQuery, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("status", status);
                    cmd.Parameters.AddWithValue("teamId", TeamId);
                    con.Open();
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string dashboardType = reader.GetString(reader.GetOrdinal("DashboardType"));
                            int count = reader.GetInt32(reader.GetOrdinal("Count"));

                            switch (dashboardType)
                            {
                                case "PendingDAS":
                                    result.PendingDAS = count;
                                    break;
                                case "PendingProject":
                                    result.PendingProject = count;
                                    break;
                                case "PendingConsent":
                                    result.PendingConsent = count;
                                    break;
                                case "PendingPOR":
                                    result.PendingPOR = count;
                                    break;
                                case "PendingUnderperforming":
                                    result.PendingUnderperforming = count;
                                    break;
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

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string _SP = "CALL DD_SP_GETEMPLOYEE_LOOKUP()";
                using (NpgsqlCommand cmd = new NpgsqlCommand(_SP, con))
                {
                    cmd.CommandTimeout = 0;
                    cmd.CommandType = CommandType.Text;
                    con.Open();
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            EmployeeLookup model = new EmployeeLookup
                            {
                                EmpId = reader.GetInt32(reader.GetOrdinal("EmpId")),
                                EmpCode = reader.GetString(reader.GetOrdinal("EmpCode")),
                                EmployeeName = reader.GetString(reader.GetOrdinal("EmployeeName")),
                                MainDepartment = reader.GetString(reader.GetOrdinal("MainDepartment")),
                                Department = reader.GetString(reader.GetOrdinal("Department")),
                                Designation = reader.GetString(reader.GetOrdinal("Designation")),
                                Active = reader.GetString(reader.GetOrdinal("Active")),
                                Role = reader.GetString(reader.GetOrdinal("Role"))
                            };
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