using CRM_V5_API.Claims;
using CRM_V5_API.Models.DAS;
using CRM_V5_API.Models.Project;
using CRM_V5_API.Models.Security;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.VisualBasic;
using Org.BouncyCastle.Ocsp;
using SoftronicServices;
using StackExchange.Redis;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Security.Cryptography;
using static CRM_V5_API.Models.Project.ProjectComponent;

namespace CRM_V5_API.Models.ConsentForm
{
    public class ConsentFormComponent
    {


        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);

        public ConsentFormComponent(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
        }

        public List<GetConsentFormPolicyData> GetConsentForm()
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<GetConsentFormPolicyData> ConsentData = new List<GetConsentFormPolicyData>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT das.DASId, t.TeamId, t.Name, tr.TerritoryId, tr.TerritoryName, das.SPO_Name, das.CustomerName, das.CustomerCity, das.Honorarium, trans.DataEntryDateTime " +
                               "FROM DAS_DD_DASProject das " +
                               "LEFT JOIN SS_Team t ON das.TeamId = t.TeamId " +
                               "LEFT JOIN tblTerritoryMasterNew tr ON das.TerritoryId = tr.TerritoryId " +
                               "LEFT JOIN DAS_DD_TransactionLogTAB trans ON das.DASId = trans.Code " +
                               "WHERE ProjectStatusId = 3";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GetConsentFormPolicyData pendingConsentData = new GetConsentFormPolicyData();
                            pendingConsentData.DasId = Convert.ToInt32(reader["DASId"]);
                            pendingConsentData.TeamId = Convert.ToInt32(reader["TeamId"]);
                            pendingConsentData.Team = reader.IsDBNull(reader.GetOrdinal("Name")) ? "" : reader.GetString(reader.GetOrdinal("Name"));
                            pendingConsentData.TerritoryId = reader.IsDBNull(reader.GetOrdinal("TerritoryId")) ? "" : reader.GetInt32(reader.GetOrdinal("TerritoryId")).ToString();
                            pendingConsentData.Territory = reader.IsDBNull(reader.GetOrdinal("TerritoryName")) ? "" : reader.GetString(reader.GetOrdinal("TerritoryName"));
                            pendingConsentData.SPO = reader.IsDBNull(reader.GetOrdinal("SPO_Name")) ? "" : reader.GetString(reader.GetOrdinal("SPO_Name"));
                            pendingConsentData.CustomerName = reader.IsDBNull(reader.GetOrdinal("CustomerName")) ? "" : reader.GetString(reader.GetOrdinal("CustomerName"));
                            pendingConsentData.City = reader.IsDBNull(reader.GetOrdinal("CustomerCity")) ? "" : reader.GetString(reader.GetOrdinal("CustomerCity"));
                            pendingConsentData.HonorariumAmount = reader.IsDBNull(reader.GetOrdinal("Honorarium")) ? 0 : (decimal)reader["Honorarium"];
                            pendingConsentData.DASApprovedOn = reader.IsDBNull(reader.GetOrdinal("DataEntryDateTime")) ? DateTime.MinValue : Convert.ToDateTime(reader["DataEntryDateTime"]);


                            ConsentData.Add(pendingConsentData);
                        }
                    }
                }
            }
            return ConsentData;
        }


        public ConsentForm InsertConsentForm(ConsentForm consentForm, int type)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string message = string.Empty;
            DASComponent dc = new DASComponent(_configuration);
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string insertQuery = @"INSERT INTO DAS_DD_InsertConsentPolicy (UploadConsent, Refusal, Designation, PersonName, DAS_ID)
                                        VALUES (@UploadConsent, @Refusal, @Designation, @PersonName, @DAS_ID)";

                SqlCommand cmd = new SqlCommand(insertQuery, con);
                //cmd.CommandType = CommandType.StoredProcedure;

                if (type == (int)enConsentForm.uploadConsent)
                {
                    var file = dc.SaveImage(consentForm.UploadConsent);
                    cmd.Parameters.AddWithValue("@UploadConsent", file);
                    cmd.Parameters.AddWithValue("@Refusal", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Designation", DBNull.Value);
                    cmd.Parameters.AddWithValue("@PersonName", DBNull.Value);
                }
                else if (type == (int)enConsentForm.RefusualComments)
                {
                    cmd.Parameters.AddWithValue("@UploadConsent", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Refusal", consentForm.Refusual);
                    cmd.Parameters.AddWithValue("@Designation", DBNull.Value);
                    cmd.Parameters.AddWithValue("@PersonName", DBNull.Value);
                }
                else if (type == (int)enConsentForm.DelegateThisTask)
                {
                    cmd.Parameters.AddWithValue("@UploadConsent", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Refusal", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Designation", consentForm.Designation);
                    cmd.Parameters.AddWithValue("@PersonName", consentForm.Name);
                }
                cmd.Parameters.AddWithValue("@DAS_ID", consentForm.DasId);

                cmd.ExecuteNonQuery();
            }
            return consentForm;
        }

        public List<ConsentFormPolicyData> GetRefusedConsentPolicy(int type)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<ConsentFormPolicyData> ConsentData = new List<ConsentFormPolicyData>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "DD_SP_GetConsentFormPolicySummary";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@nsType", type);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ConsentFormPolicyData refusedData = new ConsentFormPolicyData();

                            refusedData.DasId = Convert.ToInt32(reader["DASId"]);
                            refusedData.TeamId = Convert.ToInt32(reader["TeamId"]);
                            refusedData.Team = reader.IsDBNull(reader.GetOrdinal("TeamName")) ? "" : reader.GetString(reader.GetOrdinal("TeamName"));
                            refusedData.TerritoryId = reader.IsDBNull(reader.GetOrdinal("TerritoryId")) ? "" : reader.GetInt32(reader.GetOrdinal("TerritoryId")).ToString();
                            refusedData.Territory = reader.IsDBNull(reader.GetOrdinal("TerritoryName")) ? "" : reader.GetString(reader.GetOrdinal("TerritoryName"));
                            refusedData.SPO = reader.IsDBNull(reader.GetOrdinal("SPO_Name")) ? "" : reader.GetString(reader.GetOrdinal("SPO_Name"));
                            refusedData.CustomerName = reader.IsDBNull(reader.GetOrdinal("CustomerName")) ? "" : reader.GetString(reader.GetOrdinal("CustomerName"));
                            refusedData.City = reader.IsDBNull(reader.GetOrdinal("CustomerCity")) ? "" : reader.GetString(reader.GetOrdinal("CustomerCity"));
                            refusedData.HonorariumAmount = reader.IsDBNull(reader.GetOrdinal("Honorarium")) ? 0 : (decimal)reader["Honorarium"];
                            refusedData.DASApprovedOn = reader.IsDBNull(reader.GetOrdinal("DataEntryDateTime")) ? DateTime.MinValue : Convert.ToDateTime(reader["DataEntryDateTime"]);
                            refusedData.Refusual = reader.IsDBNull(reader.GetOrdinal("Refusal")) ? "" : reader.GetString(reader.GetOrdinal("Refusal"));
                            refusedData.AcknowledgedBy = reader.IsDBNull(reader.GetOrdinal("Name")) ? "" : reader.GetString(reader.GetOrdinal("Name"));

                            ConsentData.Add(refusedData);
                        }
                    }
                }
            }
            return ConsentData;
        }


        public List<ConsentFormPolicyData> GetReceivedConsentPolicy(int type)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<ConsentFormPolicyData> ConsentData = new List<ConsentFormPolicyData>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "DD_SP_GetConsentFormPolicySummary";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@nsType", type);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ConsentFormPolicyData refusedData = new ConsentFormPolicyData();

                            refusedData.DasId = Convert.ToInt32(reader["DASId"]);
                            refusedData.TeamId = Convert.ToInt32(reader["TeamId"]);
                            refusedData.Team = reader.IsDBNull(reader.GetOrdinal("TeamName")) ? "" : reader.GetString(reader.GetOrdinal("TeamName"));
                            refusedData.TerritoryId = reader.IsDBNull(reader.GetOrdinal("TerritoryId")) ? "" : reader.GetInt32(reader.GetOrdinal("TerritoryId")).ToString();
                            refusedData.Territory = reader.IsDBNull(reader.GetOrdinal("TerritoryName")) ? "" : reader.GetString(reader.GetOrdinal("TerritoryName"));
                            refusedData.SPO = reader.IsDBNull(reader.GetOrdinal("SPO_Name")) ? "" : reader.GetString(reader.GetOrdinal("SPO_Name"));
                            refusedData.CustomerName = reader.IsDBNull(reader.GetOrdinal("CustomerName")) ? "" : reader.GetString(reader.GetOrdinal("CustomerName"));
                            refusedData.City = reader.IsDBNull(reader.GetOrdinal("CustomerCity")) ? "" : reader.GetString(reader.GetOrdinal("CustomerCity"));
                            refusedData.HonorariumAmount = reader.IsDBNull(reader.GetOrdinal("Honorarium")) ? 0 : (decimal)reader["Honorarium"];
                            refusedData.DASApprovedOn = reader.IsDBNull(reader.GetOrdinal("DataEntryDateTime")) ? DateTime.MinValue : Convert.ToDateTime(reader["DataEntryDateTime"]);
                            refusedData.UploadConsent = reader.IsDBNull(reader.GetOrdinal("UploadConsent")) ? "" : reader.GetString(reader.GetOrdinal("UploadConsent"));
                            refusedData.AcknowledgedBy = reader.IsDBNull(reader.GetOrdinal("Name")) ? "" : reader.GetString(reader.GetOrdinal("Name"));
                            refusedData.ConsentReceived = "";

                            ConsentData.Add(refusedData);
                        }
                    }
                }
            }
            return ConsentData;
        }

        public List<string> GetAllRoles()
        {
            List<string> roleNameList = new List<string>();

            foreach (enRoles role in Enum.GetValues(typeof(enRoles)))
            {
                string roleName = Enum.GetName(typeof(enRoles), role);
                roleNameList.Add(roleName);
            }

            return roleNameList;
        }

        public List<string> GetConsentType()
        {
            List<string> consentTypeList = new List<string>();

            foreach (enRecordconsent type in Enum.GetValues(typeof(enRecordconsent)))
            {
                string consentType = Enum.GetName(typeof(enRecordconsent), type);
                consentTypeList.Add(consentType);
            }

            return consentTypeList;
        }

        public object GetData(enRecordconsent consent, int type)
        {
            if (consent == enRecordconsent.Supervisor)
            {
                switch (type)
                {
                    case (int)enRoles.SPO:
                        return type == (int)enRoles.SPO ? enRoles.DSM.ToString() : "";
                    case (int)enRoles.DSM:
                        return type == (int)enRoles.DSM ? enRoles.SM.ToString() : "";
                    case (int)enRoles.SM:
                        return type == (int)enRoles.SM ? enRoles.PM.ToString() : "";
                    case (int)enRoles.PM:
                        return type == (int)enRoles.PM ? enRoles.BUH.ToString() : "";
                    case (int)enRoles.BUH:
                        return type == (int)enRoles.BUH ? enRoles.TH.ToString() : "";
                    case (int)enRoles.TH:
                        return type == (int)enRoles.TH ? enRoles.TD.ToString() : "";
                    case (int)enRoles.TD:
                        return "";
                }
            }
            else if (consent == enRecordconsent.Role)
            {
                List<string> roles = new List<string>();

                switch (type)
                {
                    case (int)enRoles.SPO:
                        roles.AddRange(new string[] { enRoles.DSM.ToString(), enRoles.SM.ToString(), enRoles.PM.ToString(), enRoles.BUH.ToString(), enRoles.TH.ToString(), enRoles.TD.ToString() });
                        break;
                    case (int)enRoles.DSM:
                        roles.AddRange(new string[] { enRoles.DSM.ToString(), enRoles.SM.ToString(), enRoles.PM.ToString(), enRoles.BUH.ToString(), enRoles.TH.ToString(), enRoles.TD.ToString() });
                        break;
                    case (int)enRoles.SM:
                        roles.AddRange(new string[] { enRoles.PM.ToString(), enRoles.BUH.ToString(), enRoles.TH.ToString(), enRoles.TD.ToString() });
                        break;
                    case (int)enRoles.PM:
                        roles.AddRange(new string[] { enRoles.BUH.ToString(), enRoles.TH.ToString(), enRoles.TD.ToString() });
                        break;
                    case (int)enRoles.BUH:
                        roles.AddRange(new string[] { enRoles.TH.ToString(), enRoles.TD.ToString() });
                        break;
                    case (int)enRoles.TH:
                        roles.AddRange(new string[] { enRoles.TD.ToString() });
                        break;
                    case (int)enRoles.TD:
                        roles.Add("");
                        break;
                    default:
                        roles.Add("");
                        break;
                }
                return roles;
            }
            else if (consent == enRecordconsent.Name)
            {
                List<employeeData> empData = new List<employeeData>();
                string connectionString = _configuration.GetConnectionString("connectionString").ToString();

                string getEmpDataSP = "DD_SP_GetEmployeeData_Against_Role";

                SqlConnection con = new SqlConnection(connectionString);
                SqlCommand cmd = new SqlCommand(getEmpDataSP, con);

                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ntype", type);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        employeeData emp = new employeeData();
                        emp.EmpId = Convert.ToInt32(reader["EmpId"]);
                        emp.Name = reader["Name"].ToString();
                        emp.Email = reader["Email"].ToString();
                        emp.Designation = reader["Designation"].ToString();

                        empData.Add(emp);
                    }
                }

                return empData;
            }
            return null;
        }

        public List<employeeData> GetFelloData(string role)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<employeeData> empData = new List<employeeData>();

            string getEmpDataSP = "SELECT EmpId, Name, Designation FROM vEmployeeAll WHERE dsgId = @dsgId";

            SqlConnection con = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand(getEmpDataSP, con);

            con.Open();

            if (role == enRoles.DSM.ToString().ToLower())
            {
                cmd.Parameters.AddWithValue("@dsgId", 2236);
            }
            else
            {
                cmd.Parameters.AddWithValue("@dsgId", 2203);
            }

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    employeeData emp = new employeeData();
                    emp.EmpId = Convert.ToInt32(reader["EmpId"]);
                    emp.Name = reader["Name"].ToString();
                    emp.Designation = reader["Designation"].ToString();

                    empData.Add(emp);
                }
            }

            return empData;
        }

    }

    public class employeeData
    {
        public int EmpId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Designation { get; set; }
    }

    public class selectListedItem
    {
        public int role { get; set; }
        public string Value { get; set; }

    }
    public class ConsentForm
    {
        public string UploadConsent { get; set; }
        public string Refusual { get; set; }
        public string Designation { get; set; }
        public string Name { get; set; }
        public int DasId { get; set; }

    }

    public class GetConsentFormPolicyData
    {
        public int DasId { get; set; }
        public int TeamId { get; set; }
        public string Team { get; set; }
        public string TerritoryId { get; set; }
        public string Territory { get; set; }
        public string SPO { get; set; }
        public string CustomerName { get; set; }
        public string City { get; set; }
        public decimal HonorariumAmount { get; set; }
        public DateTime DASApprovedOn { get; set; }

    }


    public class ConsentFormPolicyData
    {
        public int DasId { get; set; }
        public int TeamId { get; set; }
        public string Team { get; set; }
        public string TerritoryId { get; set; }
        public string Territory { get; set; }
        public string SPO { get; set; }
        public string CustomerName { get; set; }
        public string City { get; set; }
        public decimal HonorariumAmount { get; set; }
        public DateTime DASApprovedOn { get; set; }
        public string UploadConsent { get; set; }
        public string Refusual { get; set; }
        public string AcknowledgedBy { get; set; }
        public string ConsentReceived { get; set; }

    }

}
