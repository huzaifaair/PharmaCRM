using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Text.RegularExpressions;
using CRM_V5_API.Helper;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Npgsql;
using Softronic.ERP.DbCommon;
using SoftronicServices;
using StackExchange.Redis;
using static CRM_V5_API.Models.Modules.Master.TerritoryManagementComponent;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
namespace CRM_V5_API.Models.Modules.Setup
{
    public class TeamComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);

        public TeamComponent(IConfiguration configuration)
        {
            //_configuration = configuration;
            string connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
        }

        string result = "";
        public static bool Insert(TeamMasterModel obj, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            //DataSet dsEmployee = new DataSet("ds");
            //dsEmployee.Tables.Add(Dt); 
            //dsEmployee.Tables[0].TableName = "EmployeeProfile";
            //string DetailXML = dsEmployee.GetXml();
            //SqlConnection conn = new SqlConnection(Connectionstring);
            //SqlStoredProcedure objStoredProc = new SqlStoredProcedure(conn);
            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "SP_CRM_Team_Insert";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@companyid", "1"),
                            new SqlParameter("@Code", obj.Code),
                            new SqlParameter("@Name", obj.Name),
                            new SqlParameter("@Message", SqlDbType.NVarChar,1000)
                         }
                    );
                    SqlParameter paramDepartment = objStoredProc.Parameters["@Message"];
                    paramDepartment.Direction = ParameterDirection.Output;
                    recordsAffected = objStoredProc.Execute();
                    Message = paramDepartment.Value.ToString().Trim();
                    oTransaction.Commit();
                    return true;
                }
            }
            catch (Exception ex)
            {

                oTransaction.Rollback();
                return false;
            }
        }
        private static bool IsHexadecimal(string input)
        {
            // Define a regular expression pattern for hexadecimal
            string pattern = @"^0x[0-9A-Fa-f]+$";

            // Use Regex.IsMatch to check if the input matches the pattern
            return Regex.IsMatch(input, pattern);
        }

        public static bool ValidateKey(string apiKey, string SecurityConnectionstring, out string Message)
        {


            Message = "";

            if (string.IsNullOrEmpty(apiKey))
            {
                return false;
            }

            if (!IsHexadecimal(apiKey))
            {
                return false;
            }

            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            //DataSet dsEmployee = new DataSet("ds");
            //dsEmployee.Tables.Add(Dt); 
            //dsEmployee.Tables[0].TableName = "EmployeeProfile";
            //string DetailXML = dsEmployee.GetXml();
            //SqlConnection conn = new SqlConnection(Connectionstring);
            //SqlStoredProcedure objStoredProc = new SqlStoredProcedure(conn);
            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(SecurityConnectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(SecurityConnectionstring);

                    objStoredProc.ProcedureName = "Sp_Security_GetComapnyBasedonKey";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@KeyId", apiKey),
                            new SqlParameter("@Message", SqlDbType.NVarChar,1000)
                         }
                    );
                    SqlParameter param = objStoredProc.Parameters["@Message"];
                    param.Direction = ParameterDirection.Output;
                    recordsAffected = objStoredProc.Execute();
                    Message = param.Value.ToString().Trim();
                    oTransaction.Commit();
                    if (Message != string.Empty)
                        return true;
                    else
                        return false;
                }
            }
            catch (Exception ex)
            {

                oTransaction.Rollback();
                return false;
            }
        }



        public static bool Delete(int tmid, string Connectionstring, out string Message)
        {
            Message = "";
            int recordsAffected = 0;
            SqlTransaction oTransaction = null;

            //DataSet dsEmployee = new DataSet("ds");
            //dsEmployee.Tables.Add(Dt);
            //dsEmployee.Tables[0].TableName = "EmployeeProfile";
            //string DetailXML = dsEmployee.GetXml();

            try
            {
                using (SqlStoredProcedure objStoredProc = new SqlStoredProcedure(Connectionstring))
                {
                    if (objStoredProc.Connection == null)
                        objStoredProc.Connection = new SqlConnection(Connectionstring);

                    objStoredProc.ProcedureName = "SP_HCMS_Employee_Delete";
                    oTransaction = objStoredProc.BeginTransaction();

                    objStoredProc.AddParameterRange(
                        new SqlParameter[]
                        {

                            new SqlParameter("@tmid", tmid),
                            new SqlParameter("@Message", SqlDbType.NVarChar,1000)
                         }
                    );
                    SqlParameter paramDepartment = objStoredProc.Parameters["@Message"];
                    paramDepartment.Direction = ParameterDirection.Output;
                    recordsAffected = objStoredProc.Execute();
                    Message = paramDepartment.Value.ToString().Trim();
                    oTransaction.Commit();
                    return true;
                }
            }
            catch (Exception ex)
            {

                oTransaction.Rollback();
                return false;
            }
        }

        public List<Team> GetTeamsByEmpId(string empId)
        {
            List<Team> teamList = new List<Team>();

            string connectionString = _configuration.GetConnectionString("ConnectionString");
            string query = "SELECT st.* FROM TblEmpTeamsNew AS et INNER JOIN SS_Team AS st ON et.TeamId = st.TeamId WHERE et.EmpId = @EmpId;";

            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@EmpId", empId);

                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Team team = new Team
                            {
                                TeamId = reader.IsDBNull(reader.GetOrdinal("TeamId")) ? null : reader.GetString(reader.GetOrdinal("TeamId")),
                                TeamName = reader.IsDBNull(reader.GetOrdinal("Name")) ? null : reader.GetString(reader.GetOrdinal("Name"))
                            };
                            teamList.Add(team);
                        }
                    }
                }
            }

            return teamList;
        }


        public List<Territory> GetTerritoryByTeamId(string TeamId)
        {
            List<Territory> territoryList = new List<Territory>();

            string connectionString = _configuration.GetConnectionString("ConnectionString");
            string query = "SELECT * FROM tblTerritoryMasterNew WHERE TeamId = @TeamId";

            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@TeamId", TeamId);

                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Territory territory = new Territory
                            {
                                TerritoryId = reader.IsDBNull(reader.GetOrdinal("TerritoryId")) ? null : reader.GetString(reader.GetOrdinal("TerritoryId")),
                                TerritoryName = reader.IsDBNull(reader.GetOrdinal("TerritoryName")) ? null : reader.GetString(reader.GetOrdinal("TerritoryName")),
                            };
                            territoryList.Add(territory);
                        }
                    }
                }
            }

            return territoryList;
        }


        public List<Territory> GetTerritoryByTeam(string TeamIds) {
            List<Territory> teamList = new List<Territory>();

            string connectionString = _configuration.GetConnectionString("ConnectionString");
            string query = "DD_SP_GetTerritoriesByTeamIds";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    
                    cmd.Parameters.AddWithValue("@TeamIds", TeamIds);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Territory team = new Territory
                            {
                                TerritoryId = reader.TryGetValue<string>("TerritoryId"),
                                TerritoryName = reader.TryGetValue<string>("TerritoryName"),
                            };
                            teamList.Add(team);
                        }
                    }
                }
            }

            return teamList;
        }


        public List<GetSPOByTerritoryId> GetSPOByTerritoryId(string TerritoryId)
        {
            List<GetSPOByTerritoryId> spoData = new List<GetSPOByTerritoryId>();
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string SP_GetSPODetails = "SELECT * FROM tblTerritorySPODetailNew WHERE TerritoryId = @TerritoryId";
                NpgsqlCommand cmd = new NpgsqlCommand(SP_GetSPODetails, con);
                cmd.Parameters.AddWithValue("@TerritoryId", TerritoryId);

                con.Open();
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        GetSPOByTerritoryId spo = new GetSPOByTerritoryId
                        {
                            TerritoryId = reader.IsDBNull(reader.GetOrdinal("TerritoryId")) ? null : reader.GetString(reader.GetOrdinal("TerritoryId")),
                            SPOEmpCode = reader.IsDBNull(reader.GetOrdinal("SPOEmpCode")) ? null : reader.GetString(reader.GetOrdinal("SPOEmpCode")),
                            SPOId = reader.IsDBNull(reader.GetOrdinal("AllSPOID")) ? null : reader.GetString(reader.GetOrdinal("AllSPOID")),
                            SPOName = reader.IsDBNull(reader.GetOrdinal("AllSPO")) ? null : reader.GetString(reader.GetOrdinal("AllSPO")),
                        };
                        spoData.Add(spo);
                    }
                }
            }

            return spoData;
        }


        public TeamBudget CreateTeamBudget(TeamBudget tb)
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            TeamBudget teamBudget = new TeamBudget();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string insertProcedure = "DD_SP_InsertTeamBudgetSummary";
                SqlCommand cmd = new SqlCommand(insertProcedure, con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("Budget", tb.Budget);

                if (tb.BudgetApprovedDAS != null)
                    cmd.Parameters.AddWithValue("@BudgetApprovedDAS", tb.BudgetApprovedDAS);
                else
                    cmd.Parameters.AddWithValue("@BudgetApprovedDAS", DBNull.Value);

                if (tb.BudgetPendingDAS != null)
                    cmd.Parameters.AddWithValue("@BudgetPendingDAS", tb.BudgetPendingDAS);
                else
                    cmd.Parameters.AddWithValue("@BudgetPendingDAS", DBNull.Value);

                cmd.Parameters.AddWithValue("@DataYear", tb.DataYear);
                cmd.Parameters.AddWithValue("@TeamID", tb.TeamId);

                if (tb.AddedOn < SqlDateTime.MinValue.Value || tb.AddedOn > SqlDateTime.MaxValue.Value)
                    throw new ArgumentException("AddedOn is not within valid range.");
                else
                    cmd.Parameters.AddWithValue("@AddedOn", tb.AddedOn);


                con.Open();
                cmd.ExecuteNonQuery();
            }

            return teamBudget;
        }

        public TeamBudget GetTeamBudget(int teamId)
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            TeamBudget teamBudget = new TeamBudget();

            string _sp = "DAS_SP_GetDASTeamBudget";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand(_sp, connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@TeamId", teamId);


                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            teamBudget.Budget = reader.TryGetValue<int>("BudgetRps");
                        }
                        if (reader.NextResult() && reader.Read())
                        {
                            teamBudget.BudgetApprovedDAS = reader.TryGetValue<decimal>("ApprovedDAS");

                        }
                        if (reader.NextResult() && reader.Read())
                        {
                            teamBudget.BudgetPendingDAS = reader.TryGetValue<decimal>("PendingDAS");

                        }
                    }
                }
            }
            return teamBudget;
        }

        public List<District> GetDistrict()
        {
            List<District> List = new List<District>();

            string connectionString = _configuration.GetConnectionString("ConnectionString");
            string query = "SELECT DistrictId, DistrictName FROM tblDistrictMasterNew";

            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, connection))
                {
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            District district = new District
                            {
                                DistrictId = reader.IsDBNull(reader.GetOrdinal("DistrictId")) ? null : reader.GetString(reader.GetOrdinal("DistrictId")),
                                DistrictName = reader.IsDBNull(reader.GetOrdinal("DistrictName")) ? null : reader.GetString(reader.GetOrdinal("DistrictName")),
                            };
                            List.Add(district);
                        }
                    }
                }
            }

            return List;
        }

        public List<Region> GetRegion()
        {
            List<Region> List = new List<Region>();

            string connectionString = _configuration.GetConnectionString("ConnectionString");
            string query = "SELECT RegionID, RegionName FROM tblregionmasternew";

            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, connection))
                {
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Region region = new Region
                            {
                                RegionId = reader.IsDBNull(reader.GetOrdinal("RegionID")) ? null : reader.GetString(reader.GetOrdinal("RegionID")),
                                RegionName = reader.IsDBNull(reader.GetOrdinal("RegionName")) ? null : reader.GetString(reader.GetOrdinal("RegionName")),
                            };
                            List.Add(region);
                        }
                    }
                }
            }
            return List;
        }


        public class Team
        {
            public string EmployeeId { get; set; }
            public string TeamId { get; set; }
            public string TeamName { get; set; }
        }

        public class Territory
        {
            public string TerritoryId { get; set; }
            public string TerritoryName { get; set; }
        }

        public class Region
        {
            public string RegionId { get; set; }
            public string RegionName { get; set; }
        }


        public class District
        {
            public string DistrictId { get; set; }
            public string DistrictName { get; set; }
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

        }



        public class TeamMasterModel
        {
            public int tmid { get; set; }
            public int companyid { get; set; }
            public string? Code { get; set; }
            public string? Name { get; set; }


        }

        public class TeamBudget
        {
            public decimal Budget { get; set; }
            public decimal BudgetApprovedDAS { get; set; }
            public decimal BudgetPendingDAS { get; set; }
            public DateTime AddedOn { get; set; }
            public int DataYear { get; set; }
            public int TeamId { get; set; }
        }
    }
}
