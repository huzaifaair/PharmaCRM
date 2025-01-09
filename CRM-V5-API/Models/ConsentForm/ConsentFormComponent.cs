using CRM_V5_API.Claims;
using CRM_V5_API.Helper;
using CRM_V5_API.Models.AcademicService;
using CRM_V5_API.Models.DAS;
using CRM_V5_API.Models.DashboardAPIs;
using CRM_V5_API.Models.Policies;
using CRM_V5_API.Models.Project;
using CRM_V5_API.Models.Security;
using CRM_V5_API.Models.UnderPerformingDAS;
using CRM_V5_API.NotificationService;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration.UserSecrets;
using Microsoft.VisualBasic;
using Npgsql;
using Org.BouncyCastle.Ocsp;
using SoftronicServices;
using StackExchange.Redis;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Numerics;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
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

        public List<GetConsentFormPolicyData> GetConsentForm(int empId, int teamId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<GetConsentFormPolicyData> ConsentData = new List<GetConsentFormPolicyData>();

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                con.Open();
                string query = "CALL DD_SP_GetDASProjectDetails(:EmpId, :TeamId)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("EmpId", empId);
                    cmd.Parameters.AddWithValue("TeamId", teamId);

                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GetConsentFormPolicyData pendingConsentData = new GetConsentFormPolicyData();
                            pendingConsentData.DasId = reader.GetInt32(reader.GetOrdinal("DASId"));
                            pendingConsentData.TeamId = reader.GetInt32(reader.GetOrdinal("TeamId"));
                            pendingConsentData.Team = reader.GetString(reader.GetOrdinal("TeamName"));
                            pendingConsentData.DASCode = reader.GetString(reader.GetOrdinal("DASCode"));
                            pendingConsentData.TerritoryId = reader.GetString(reader.GetOrdinal("TerritoryId"));
                            pendingConsentData.Territory = reader.GetString(reader.GetOrdinal("TerritoryName"));
                            pendingConsentData.SPO = reader.GetString(reader.GetOrdinal("SPO_Name"));
                            pendingConsentData.CustomerName = reader.GetString(reader.GetOrdinal("CustomerName"));
                            pendingConsentData.City = reader.GetString(reader.GetOrdinal("CustomerCity"));
                            pendingConsentData.HonorariumAmount = reader.GetDecimal(reader.GetOrdinal("Honorarium"));
                            pendingConsentData.DASApprovedOn = reader.GetDateTime(reader.GetOrdinal("DataEntryDateTime"));

                            pendingConsentData.DASApprovedOnFormatted = DateHelper.FormatDate(pendingConsentData.DASApprovedOn);
                            pendingConsentData.HonorariumAmountString = pendingConsentData.HonorariumAmount.ToString("N0");
                            if (!reader.IsDBNull(reader.GetOrdinal("Beneficiary")))
                            {
                                int beneficiaryValue = reader.GetInt32(reader.GetOrdinal("Beneficiary"));
                                switch (beneficiaryValue)
                                {
                                    case 0:
                                        pendingConsentData.Beneficiary = enBeneficiary.Doctor.ToString();
                                        break;
                                    case 1:
                                        pendingConsentData.Beneficiary = enBeneficiary.Employee.ToString();
                                        break;
                                    case 2:
                                        pendingConsentData.Beneficiary = enBeneficiary.VendorLocal.ToString();
                                        break;
                                    case 3:
                                        pendingConsentData.Beneficiary = enBeneficiary.VendorHeadOffice.ToString();
                                        break;
                                    default:
                                        pendingConsentData.Beneficiary = null;
                                        break;
                                }
                            }
                            if (!reader.IsDBNull(reader.GetOrdinal("PaymentMode")))
                            {
                                int paymentModeValue = reader.GetInt32(reader.GetOrdinal("PaymentMode"));
                                switch (paymentModeValue)
                                {
                                    case 0:
                                        pendingConsentData.PaymentMode = enPaymentMode.Online.ToString();
                                        break;
                                    case 1:
                                        pendingConsentData.PaymentMode = enPaymentMode.Cheque.ToString();
                                        break;
                                    default:
                                        pendingConsentData.PaymentMode = null;
                                        break;
                                }
                            }

                            ConsentData.Add(pendingConsentData);
                        }
                    }
                }
            }
            return ConsentData;
        }

        public ConsentForm InsertConsentForm(ConsentForm request, int type, int empId, string empRole, int status)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string insertQuery = string.Empty;
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                if (type == (int)enConsentForm.uploadConsent)
                {
                    con.Open();
                    insertQuery = "CALL DD_SP_InsertConsentUpload(:Upload, :DasId, :StatusId, :EmpId, :EmpRole, :EntryDate)";
                    NpgsqlCommand cmd = new NpgsqlCommand(insertQuery, con);
                    cmd.CommandType = CommandType.Text;

                    cmd.Parameters.AddWithValue("Upload", request.uploadConsent);
                    cmd.Parameters.AddWithValue("DasId", request.DasId);
                    cmd.Parameters.AddWithValue("StatusId", status);
                    cmd.Parameters.AddWithValue("EmpId", empId);
                    cmd.Parameters.AddWithValue("EmpRole", empRole);
                    cmd.Parameters.AddWithValue("EntryDate", DateTime.Now.ToLocalTime());
                    var reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        request.IsAlreadyExists = reader.GetBoolean(reader.GetOrdinal("ResultValue"));
                        request.Message = reader.GetString(reader.GetOrdinal("Message"));
                    }
                }
                else if (type == (int)enConsentForm.RefusualComments)
                {
                    con.Open();
                    insertQuery = "CALL DD_SP_InsertConsentRefusal(:Refusal, :DasId, :StatusId, :EmpId, :EmpRole, :EntryDate)";
                    NpgsqlCommand cmd = new NpgsqlCommand(insertQuery, con);
                    cmd.CommandType = CommandType.Text;

                    cmd.Parameters.AddWithValue("Refusal", request.refusual);
                    cmd.Parameters.AddWithValue("DasId", request.DasId);
                    cmd.Parameters.AddWithValue("StatusId", status);
                    cmd.Parameters.AddWithValue("EmpId", empId);
                    cmd.Parameters.AddWithValue("EmpRole", empRole);
                    cmd.Parameters.AddWithValue("EntryDate", DateTime.Now.ToLocalTime());
                    var reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        request.IsAlreadyExists = reader.GetBoolean(reader.GetOrdinal("ResultValue"));
                        request.Message = reader.GetString(reader.GetOrdinal("Message"));
                    }
                }
                else if (type == (int)enConsentForm.DelegateThisTask)
                {
                    if (request.delegateTaks.Count > 0)
                    {
                        SaveDelegateTask(request.delegateTaks, request.DasId, status);
                        request.IsAlreadyExists = false;
                    }
                }
            }
            return request;
        }

        public void SaveDelegateTask(List<ConsentDelegateTask> delegateTasks, int dasId, int status)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            foreach (ConsentDelegateTask task in delegateTasks)
            {
                using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                {
                    con.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand("CALL DD_SP_InsertDelegateTaskConsent(:StatusId, :EmpId, :EmpRole, :PersonName, :DasId, :EntryDate)", con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("StatusId", status);
                        cmd.Parameters.AddWithValue("EmpId", task.EmpId);
                        cmd.Parameters.AddWithValue("EmpRole", task.Designation);
                        cmd.Parameters.AddWithValue("PersonName", task.Name);
                        cmd.Parameters.AddWithValue("DasId", dasId);
                        cmd.Parameters.AddWithValue("EntryDate", DateTime.Now.ToLocalTime());
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }


        public List<ConsentFormPolicyData> GetRefusedConsentPolicy(int type, int teamId = 0)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<ConsentFormPolicyData> ConsentData = new List<ConsentFormPolicyData>();

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                con.Open();
                string query = "CALL DD_SP_GetConsentFormPolicySummary(:nsType, :teamId)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("nsType", type);
                    cmd.Parameters.AddWithValue("teamId", teamId);

                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ConsentFormPolicyData refusedData = new ConsentFormPolicyData();

                            refusedData.DasId = reader.GetInt32(reader.GetOrdinal("DASId"));
                            refusedData.DASCode = reader.GetString(reader.GetOrdinal("DASCode"));
                            refusedData.TeamId = reader.GetInt32(reader.GetOrdinal("TeamId"));
                            refusedData.Team = reader.GetString(reader.GetOrdinal("TeamName"));
                            refusedData.TerritoryId = reader.GetString(reader.GetOrdinal("TerritoryId"));
                            refusedData.Territory = reader.GetString(reader.GetOrdinal("TerritoryName"));
                            refusedData.SPO = reader.GetString(reader.GetOrdinal("SPO_Name"));
                            refusedData.CustomerName = reader.GetString(reader.GetOrdinal("CustomerName"));
                            refusedData.City = reader.GetString(reader.GetOrdinal("CustomerCity"));
                            refusedData.HonorariumAmount = reader.GetDecimal(reader.GetOrdinal("Honorarium"));
                            refusedData.DASApprovedOn = reader.GetDateTime(reader.GetOrdinal("DataEntryDateTime"));
                            refusedData.Refusual = reader.GetString(reader.GetOrdinal("Refusal"));
                            refusedData.AcknowledgedBy = reader.GetString(reader.GetOrdinal("Name"));
                            refusedData.ConsentRefusedOn = reader.GetDateTime(reader.GetOrdinal("RefusalDate"));

                            refusedData.dasDateFormat = DateHelper.FormatDate(refusedData.DASApprovedOn);
                            refusedData.FormattedConsentOn = DateHelper.FormatDate(refusedData.ConsentRefusedOn);
                            refusedData.HonorariumAmountString = refusedData.HonorariumAmount.ToString("N0");
                            ConsentData.Add(refusedData);
                        }
                    }
                }
            }
            return ConsentData;
        }

        public List<ConsentFormPolicyData> GetReceivedConsentPolicy(int type, int teamId = 0)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<ConsentFormPolicyData> consentData = new List<ConsentFormPolicyData>();
            string baseUrl = _configuration["CorsSettings:BaseUrl"];

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                con.Open();
                string query = "CALL DD_SP_GetConsentFormPolicySummary(:nsType, :teamId)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("nsType", type);
                    cmd.Parameters.AddWithValue("teamId", teamId);

                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ConsentFormPolicyData refusedData = new ConsentFormPolicyData();

                            refusedData.DasId = reader.GetInt32(reader.GetOrdinal("DASId"));
                            refusedData.TeamId = reader.GetInt32(reader.GetOrdinal("TeamId"));
                            refusedData.Team = reader.GetString(reader.GetOrdinal("TeamName"));
                            refusedData.DASCode = reader.GetString(reader.GetOrdinal("DASCode"));
                            refusedData.TerritoryId = reader.GetString(reader.GetOrdinal("TerritoryId"));
                            refusedData.Territory = reader.GetString(reader.GetOrdinal("TerritoryName"));
                            refusedData.SPO = reader.GetString(reader.GetOrdinal("SPO_Name"));
                            refusedData.CustomerName = reader.GetString(reader.GetOrdinal("CustomerName"));
                            refusedData.City = reader.GetString(reader.GetOrdinal("CustomerCity"));
                            refusedData.HonorariumAmount = reader.GetDecimal(reader.GetOrdinal("Honorarium"));
                            refusedData.DASApprovedOn = reader.GetDateTime(reader.GetOrdinal("DataEntryDateTime"));
                            refusedData.dasDateFormat = DateHelper.FormatDate(refusedData.DASApprovedOn);

                            refusedData.UploadConsent = reader.GetString(reader.GetOrdinal("UploadConsent"));

                            refusedData.ImageUrl = refusedData.UploadConsent;

                            if (!string.IsNullOrEmpty(refusedData.ImageUrl))
                            {
                                if (refusedData.ImageUrl.Contains("wwwroot"))
                                {
                                    int index = refusedData.ImageUrl.IndexOf("wwwroot") + "wwwroot".Length;
                                    refusedData.ImageUrl = refusedData.ImageUrl.Substring(index);
                                }
                                else
                                {
                                    if (refusedData.ImageUrl.Length > 2 && refusedData.ImageUrl[1] == ':')
                                    {
                                        refusedData.ImageUrl = refusedData.ImageUrl.Substring(2);
                                    }
                                }
                                refusedData.ImageUrl = refusedData.ImageUrl.Replace("\\", "/");
                            }
                            refusedData.ImageUrl = baseUrl + refusedData.ImageUrl;

                            refusedData.AcknowledgedBy = reader.GetString(reader.GetOrdinal("Name"));

                            if (reader["UploadedDate"] != DBNull.Value)
                            {
                                refusedData.FormattedConsentOn = DateHelper.FormatDate(reader.GetDateTime(reader.GetOrdinal("UploadedDate")));
                            }
                            refusedData.HonorariumAmountString = refusedData.HonorariumAmount.ToString("N0");
                            consentData.Add(refusedData);
                        }
                    }
                }
            }
            return consentData;
        }

        public List<string> GetAllRoles()
        {
            List<string> roleNameList = new List<string>();

            foreach (enRoles role in Enum.GetValues(typeof(enRoles)))
            {
                string roleName = GetEnumDescription(role);
                roleNameList.Add(roleName);
            }

            return roleNameList;
        }
        private string GetEnumDescription(Enum value)
        {
            FieldInfo field = value.GetType().GetField(value.ToString());
            DescriptionAttribute attribute = field?.GetCustomAttribute<DescriptionAttribute>();
            return attribute == null ? value.ToString() : attribute.Description;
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

        public object GetData(enRecordconsent consent, string type)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            var roles = new DashboardComponent(_configuration).GetEmployeeRoles();

            if (consent == enRecordconsent.Supervisor)
            {
                if (roles != null)
                {
                    var currentRole = roles.FirstOrDefault(role => role.RoleName == type.ToUpper());
                    var supervisorRole = roles.Where(role => role.RoleId > currentRole.RoleId).OrderBy(role => role.RoleId).FirstOrDefault();
                    return supervisorRole != null ? supervisorRole.RoleName : string.Empty;
                }
            }
            else if (consent == enRecordconsent.Role)
            {
                if (roles != null)
                {
                    var currentRole = roles.FirstOrDefault(role => role.RoleName == type.ToUpper());
                    var allowedRoles = roles.Where(role => role.RoleId > currentRole.RoleId).OrderBy(role => role.RoleId).Select(x => x.RoleName);
                    return allowedRoles != null ? allowedRoles : string.Empty;
                }
            }
            else if (consent == enRecordconsent.Name)
            {
                List<employeeData> empData = new List<employeeData>();
                string getEmpDataSP = "CALL DD_SP_GetEmployeeData_Against_Role(:ntype)";

                using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand(getEmpDataSP, con))
                    {
                        con.Open();
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("ntype", type);

                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                employeeData emp = new employeeData(); 
                                emp.EmpId = reader.IsDBNull(reader.GetOrdinal("EmpId")) ? 0 : reader.GetInt32(reader.GetOrdinal("EmpId"));
                                emp.Name = reader.IsDBNull(reader.GetOrdinal("Name")) ? null : reader.GetString(reader.GetOrdinal("Name"));
                                emp.Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email"));
                                emp.Designation = reader.IsDBNull(reader.GetOrdinal("Designation")) ? null : reader.GetString(reader.GetOrdinal("Designation"));

                                empData.Add(emp);
                            }
                        }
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
            role = role.ToLower();

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                con.Open();
                string getEmpDataQuery = "";

                if (role == enRoles.SPO.ToString().ToLower())
                    getEmpDataQuery = "SELECT EmpId, Name, Designation FROM vEmployeeAll WHERE Designation = 'Sales Promotion Officer'";
                else if (role == enRoles.DSM.ToString().ToLower())
                    getEmpDataQuery = "SELECT EmpId, Name, Designation FROM vEmployeeAll WHERE Designation ='District Sales Manager'";
                else if (role == enRoles.SM.ToString().ToLower())
                    getEmpDataQuery = "SELECT EmpId, Name, Designation FROM vEmployeeAll WHERE Designation = 'Sales Manager'";

                using (NpgsqlCommand cmd = new NpgsqlCommand(getEmpDataQuery, con))
                {
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            employeeData emp = new employeeData();
                            emp.EmpId = reader.IsDBNull(reader.GetOrdinal("EmpId")) ? 0 : reader.GetInt32(reader.GetOrdinal("EmpId"));
                            emp.Name = reader.IsDBNull(reader.GetOrdinal("Name")) ? string.Empty : reader.GetString(reader.GetOrdinal("Name"));
                            emp.Designation = reader.IsDBNull(reader.GetOrdinal("Designation")) ? string.Empty : reader.GetString(reader.GetOrdinal("Designation"));

                            empData.Add(emp);
                        }
                    }
                }
            }

            return empData;
        }

        public List<Role> GetAllRolesForApp(string type)
        {
            List<Role> roles = new List<Role>();
            type = type.ToUpper();

            switch (type)
            {
                case nameof(enRoles.SPO):
                    roles.Add(new Role { Name = enRoles.SPO.ToString() });
                    break;
                case nameof(enRoles.DSM):
                    roles.Add(new Role { Name = enRoles.SPO.ToString() });
                    roles.Add(new Role { Name = enRoles.DSM.ToString() });
                    break;
                case nameof(enRoles.SM):
                    roles.Add(new Role { Name = enRoles.SPO.ToString() });
                    roles.Add(new Role { Name = enRoles.DSM.ToString() });
                    roles.Add(new Role { Name = enRoles.SM.ToString() });
                    break;
                case nameof(enRoles.PM):
                    roles.Add(new Role { Name = enRoles.SPO.ToString() });
                    roles.Add(new Role { Name = enRoles.DSM.ToString() });
                    roles.Add(new Role { Name = enRoles.SM.ToString() });
                    roles.Add(new Role { Name = enRoles.PM.ToString() });
                    break;
                case nameof(enRoles.BUH):
                    roles.Add(new Role { Name = enRoles.SPO.ToString() });
                    roles.Add(new Role { Name = enRoles.DSM.ToString() });
                    roles.Add(new Role { Name = enRoles.SM.ToString() });
                    roles.Add(new Role { Name = enRoles.PM.ToString() });
                    roles.Add(new Role { Name = enRoles.BUH.ToString() });
                    break;
                case nameof(enRoles.TH):
                    roles.Add(new Role { Name = enRoles.SPO.ToString() });
                    roles.Add(new Role { Name = enRoles.DSM.ToString() });
                    roles.Add(new Role { Name = enRoles.SM.ToString() });
                    roles.Add(new Role { Name = enRoles.PM.ToString() });
                    roles.Add(new Role { Name = enRoles.BUH.ToString() });
                    roles.Add(new Role { Name = enRoles.TH.ToString() });
                    break;
                case nameof(enRoles.TD):
                    roles.Add(new Role { Name = enRoles.SPO.ToString() });
                    roles.Add(new Role { Name = enRoles.DSM.ToString() });
                    roles.Add(new Role { Name = enRoles.SM.ToString() });
                    roles.Add(new Role { Name = enRoles.PM.ToString() });
                    roles.Add(new Role { Name = enRoles.BUH.ToString() });
                    roles.Add(new Role { Name = enRoles.TH.ToString() });
                    roles.Add(new Role { Name = enRoles.TD.ToString() });
                    break;
                default:
                    roles.Add(new Role { Name = "" });
                    break;
            }

            return roles;
        }

        public bool IsConsentAccessible(string role)
        {
            string connectionString = _configuration.GetConnectionString("connectionString");
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = @PolicyId";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PolicyId", enDAS_DD_PoliciesMasterTAB.ConsentFormPolicy);
                    using (NpgsqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string roleJson = reader.IsDBNull(reader.GetOrdinal("Settings")) ? string.Empty : reader.GetString(reader.GetOrdinal("Settings"));

                            if (IsRoleMatch(roleJson, role))
                            {
                                return true;
                            }
                        }
                    }
                }
            }
            return false;
        }
          private static bool IsRoleMatch(string roleJson, string role)
        {
            try
            {
                var roleData = JsonSerializer.Deserialize<UnderPerformingDAS.RoleData>(roleJson);
                return roleData.Role == role;
            }
            catch (JsonException)
            {
                return false;
            }
        }

        public string getRole(string roleJson)
        {
            try
            {
                var roleData = JsonSerializer.Deserialize<ConsentFormPolicy>(roleJson);
                return roleData.Role;
            }
            catch (JsonException)
            {
                return "false";
            }
        }
      
        public T? Deserialize<T>(string data)
        {
            if (string.IsNullOrEmpty(data))
            {
                return default;
            }

            return JsonSerializer.Deserialize<T>(data);
        }

        public List<T>? DeserializeList<T>(string data)
        {
            if (string.IsNullOrEmpty(data))
            {
                return default;
            }

            return JsonSerializer.Deserialize<List<T>>(data);
        }


        public string ChangeReqTitleOfAccount(int dasId, string RequestedAccountTitle)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string ReturnStr = string.Empty;

            string getEmpDataSP = "CALL DD_SP_RequestToChangeTitleOfAccount(:DasId, :RequestedAccountTitle)";

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                using (NpgsqlCommand cmd = new NpgsqlCommand(getEmpDataSP, con))
                {
                    con.Open();
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("DasId", dasId);
                    cmd.Parameters.AddWithValue("RequestedAccountTitle", RequestedAccountTitle);

                    int rowAffected = cmd.ExecuteNonQuery();
                    if (rowAffected > 0)
                    {
                        ReturnStr = "Request Submitted Successfully";
                    }
                }
            }

            return ReturnStr;
        }
    }
    public class Role
    {
        public string Name { get; set; }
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
        public int DasId { get; set; }
        public string uploadConsent { get; set; }
        public string refusual { get; set; }
        public List<ConsentDelegateTask> delegateTaks { get; set; }
        public bool IsTitleOfAccount { get; set; }
        public string TitleOfAccount { get; set; }
        public bool? IsAlreadyExists { get; set; }
        public string? Message { get; set; }
    }

    public class ConsentDelegateTask
    {
        public int EmpId { get; set; }
        public string Name { get; set; }
        public string Designation { get; set; }
    }

    public class GetConsentFormPolicyData
    {
        public int DasId { get; set; }
        public int TeamId { get; set; }
        public string DASCode { get; set; } = string.Empty;
        public string Team { get; set; }
        public string TerritoryId { get; set; }
        public string Territory { get; set; }
        public string SPO { get; set; }
        public string CustomerName { get; set; }
        public string City { get; set; }
        public decimal HonorariumAmount { get; set; }
        public string HonorariumAmountString { get; set; }
        public DateTime DASApprovedOn { get; set; }
        public string? Beneficiary { get; set; }
        public string? PaymentMode { get; set; }
        public string? TitleOfAccount { get; set; }
        public string DASApprovedOnFormatted { get; set; }
    }


    public class ConsentFormPolicyData
    {
        public int DasId { get; set; }
        public int TeamId { get; set; }
        public string Team { get; set; }
        public string DASCode { get; set; }
        public string TerritoryId { get; set; }
        public string Territory { get; set; }
        public string SPO { get; set; }
        public string CustomerName { get; set; }
        public string City { get; set; }
        public decimal HonorariumAmount { get; set; }
        public string HonorariumAmountString { get; set; }
        public DateTime DASApprovedOn { get; set; }
        public string UploadConsent { get; set; }
        public string ImageUrl { get; set; }
        public string Refusual { get; set; }
        public string AcknowledgedBy { get; set; }       
        public DateTime ConsentRefusedOn { get; set; }      
        public string dasDateFormat { get; set; }
        public string FormattedConsentOn { get; set; }      
    }
}
