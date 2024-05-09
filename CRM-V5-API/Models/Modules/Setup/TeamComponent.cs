using System;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Softronic.ERP.DbCommon;
using SoftronicServices;
using StackExchange.Redis;
using static CRM_V5_API.Models.Modules.Master.TerritoryManagementComponent;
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
                                TeamId = reader["TeamId"].ToString(),
                                TeamName = reader["Name"].ToString(),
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
                                TerritoryId = reader["TerritoryId"].ToString(),
                                TerritoryName = reader["TerritoryName"].ToString(),
                            };
                            teamList.Add(team);
                        }
                    }
                }
            }

            return teamList;
        }


        public GetSPOByTerritoryId GetSPOByTerritoryId(string TerritoryId)
        {
            GetSPOByTerritoryId spoData = new GetSPOByTerritoryId();
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string SP_GetSPODetails = "select * from tblTerritorySPODetailNew where TerritoryId = @TerritoryId";
                SqlCommand cmd = new SqlCommand(SP_GetSPODetails, con);
                //cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TerritoryId", TerritoryId);

                con.Open();
                SqlDataReader SPODetailsReader = cmd.ExecuteReader();

                if (SPODetailsReader.Read())
                {
                    spoData.TerritoryId = SPODetailsReader["TerritoryID"].ToString();
                    spoData.SPOEmpCode = SPODetailsReader["SPOEmpCode"].ToString();
                    spoData.SPOId = SPODetailsReader["AllSPOID"].ToString();
                    spoData.SPOName = SPODetailsReader["AllSPO"].ToString();
                }
                SPODetailsReader.Close();
            }

            return spoData;
        }

        public List<CustomerDetails> GetCustomerDetails()
        {
            string connectionString = _configuration.GetConnectionString("DoctorConnectionString");
            List<CustomerDetails> spoDataList = new List<CustomerDetails>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string SP_GetSPODetails = "SELECT top(7) d.*, ds.SpecialityId,  s.SpecialiityName, a.Latitude,  a.Longitude FROM  Doctors d INNER JOIN  DoctorSpeciality ds ON d.DoctorId = ds.DoctorId INNER JOIN Speciality s ON ds.SpecialityId = s.SpecialityId INNER JOIN  tbl_Doctortaggingwithmultipleaddress a ON d.DoctorId = a.Fk_DoctorID; ";
                SqlCommand cmd = new SqlCommand(SP_GetSPODetails, con);

                con.Open();
                SqlDataReader SPODetailsReader = cmd.ExecuteReader();

                while (SPODetailsReader.Read())
                {
                    CustomerDetails spoData = new CustomerDetails
                    {
                        DoctorId = SPODetailsReader["DoctorId"].ToString(),
                        DoctorCode = SPODetailsReader["DoctorCode"].ToString(),
                        Name = SPODetailsReader["FirstName"].ToString(),
                        City = SPODetailsReader["City"].ToString(),
                        Latitude = Convert.ToDecimal(SPODetailsReader["Latitude"]),
                        Longitude = Convert.ToDecimal(SPODetailsReader["Longitude"]),
                        SpecialityId = Convert.ToInt32(SPODetailsReader["SpecialityId"]),
                        Speciality = SPODetailsReader["SpecialiityName"].ToString()
                    };
                    spoDataList.Add(spoData);
                }

                SPODetailsReader.Close();
            }

            return spoDataList;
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

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string insertProcedure = "DD_SP_GetTeamBudgetSummary";
                SqlCommand cmd = new SqlCommand(insertProcedure, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TeamID", teamId);

                SqlDataReader GetTeamBudget = cmd.ExecuteReader();
                if (GetTeamBudget.Read())
                {
                    teamBudget.Budget = Convert.ToDecimal( GetTeamBudget["Budget"]);
                    teamBudget.BudgetApprovedDAS = Convert.ToDecimal(GetTeamBudget["BudgetApprovedDAS"]);
                    teamBudget.BudgetPendingDAS = Convert.ToDecimal(GetTeamBudget["BudgetPendingDAS"]);
                    teamBudget.AddedOn = Convert.ToDateTime(GetTeamBudget["AddedOn"]);
                    teamBudget.DataYear = Convert.ToInt32(GetTeamBudget["DataYear"]);
                    teamBudget.TeamId = Convert.ToInt32(GetTeamBudget["TeamID"]);                  
                }
                GetTeamBudget.Close();
            }
            return teamBudget;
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
