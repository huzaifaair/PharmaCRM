using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Text.RegularExpressions;
using CRM_V5_API.Helper;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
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

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@EmpId", empId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Team team = new Team
                            {
                                TeamId = reader.TryGetValue<string>("TeamId"),
                                TeamName = reader.TryGetValue<string>("Name"),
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
            List<Territory> teamList = new List<Territory>();

            string connectionString = _configuration.GetConnectionString("ConnectionString");
            string query = "SELECT * FROM tblTerritoryMasterNew where TeamId=@TeamId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@TeamId", TeamId);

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

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string SP_GetSPODetails = "select * from tblTerritorySPODetailNew where TerritoryId = @TerritoryId";
                SqlCommand cmd = new SqlCommand(SP_GetSPODetails, con);
                //cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TerritoryId", TerritoryId);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        GetSPOByTerritoryId spo = new GetSPOByTerritoryId
                        {
                            TerritoryId = reader.TryGetValue<string>("TerritoryID"),
                            SPOEmpCode = reader.TryGetValue<string>("SPOEmpCode"),
                            SPOId = reader.TryGetValue<string>("AllSPOID"),
                            SPOName = reader.TryGetValue<string>("AllSPO"),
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

        public List<District> GetDistrict() {
            List<District> List = new List<District>();

            string connectionString = _configuration.GetConnectionString("ConnectionString");
            string query = "select DistrictId,DistrictName from tblDistrictMasterNew";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            District district = new District
                            {
                                DistrictId = reader.TryGetValue<string>("DistrictId"),
                                DistrictName = reader.TryGetValue<string>("DistrictName"),
                            };
                            List.Add(district);
                        }
                    }
                }
            }

            return List;
        }
        public List<Region> GetRegion() {

            List<Region> List = new List<Region>();

            string connectionString = _configuration.GetConnectionString("ConnectionString");
            string query = "select RegionID,RegionName from tblregionmasternew";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Region region = new Region
                            {
                                RegionId = reader.TryGetValue<string>("RegionId"),
                                RegionName = reader.TryGetValue<string>("RegionName"),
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
