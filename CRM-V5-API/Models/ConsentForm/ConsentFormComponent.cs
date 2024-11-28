using CRM_V5_API.Claims;
using CRM_V5_API.Helper;
using CRM_V5_API.Models.DAS;
using CRM_V5_API.Models.Policies;
using CRM_V5_API.Models.Project;
using CRM_V5_API.Models.Security;
using CRM_V5_API.Models.UnderPerformingDAS;
using CRM_V5_API.NotificationService;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration.UserSecrets;
using Microsoft.VisualBasic;
using Org.BouncyCastle.Ocsp;
using SoftronicServices;
using StackExchange.Redis;
using System.Data;
using System.Data.SqlClient;
using System.Net;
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

        public List<GetConsentFormPolicyData> GetConsentForm(int empId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<GetConsentFormPolicyData> ConsentData = new List<GetConsentFormPolicyData>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "DD_SP_GetDASProjectDetails";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 0;

                    cmd.Parameters.AddWithValue("@EmpId" , empId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GetConsentFormPolicyData pendingConsentData = new GetConsentFormPolicyData();
                            pendingConsentData.DasId = reader.TryGetValue<int>("DASId");
                            pendingConsentData.TeamId = reader.TryGetValue<int>("TeamId");
                            pendingConsentData.Team = reader.TryGetValue<string>("TeamName");
                            pendingConsentData.DASCode = reader.TryGetValue<string>("DASCode");
                            pendingConsentData.TerritoryId = reader.TryGetValue<string>("TerritoryId");
                            pendingConsentData.Territory = reader.TryGetValue<string>("TerritoryName");
                            pendingConsentData.SPO = reader.TryGetValue<string>("SPO_Name");
                            pendingConsentData.CustomerName = reader.TryGetValue<string>("CustomerName");
                            pendingConsentData.City = reader.TryGetValue<string>("CustomerCity");
                            pendingConsentData.HonorariumAmount = reader.TryGetValue<decimal>("Honorarium");
                            pendingConsentData.DASApprovedOn = reader.TryGetValue<DateTime>("DataEntryDateTime");
                            pendingConsentData.TitleOfAccount = reader.TryGetValue<string>("TitleofAccount");

                            // Convert datetime fields
                            pendingConsentData.DASApprovedOnFormatted = DateHelper.FormatDate(pendingConsentData.DASApprovedOn);
                            pendingConsentData.HonorariumAmountString = pendingConsentData.HonorariumAmount.ToString("N0");
                            if (!reader.IsDBNull(reader.GetOrdinal("Beneficiary")))
                            {
                                int beneficiaryValue = reader.TryGetValue<int>("Beneficiary");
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
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                if (type == (int)enConsentForm.uploadConsent)
                {
                    con.Open();
                    insertQuery = "DD_SP_InsertConsentUpload";
                    SqlCommand cmd = new SqlCommand(insertQuery, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    //var file = FileHelper.SaveImage(request.uploadConsent);

                    cmd.Parameters.AddWithValue("@Upload", request.uploadConsent);
                    cmd.Parameters.AddWithValue("@DasId", request.DasId);
                    cmd.Parameters.AddWithValue("@StatusId", status);
                    cmd.Parameters.AddWithValue("@EmpId", empId);
                    cmd.Parameters.AddWithValue("@EmpRole", empRole);
                    cmd.Parameters.AddWithValue("@EntryDate", DateTime.Now.ToLocalTime());
                    var reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        request.IsAlreadyExists = reader.TryGetValue<bool>("ResultValue");
                        request.Message = reader.TryGetValue<string>("Message");
                    }
                }
                else if (type == (int)enConsentForm.RefusualComments)
                {
                    con.Open();
                    insertQuery = "DD_SP_InsertConsentRefusal";
                    SqlCommand cmd = new SqlCommand(insertQuery, con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Refusal", request.refusual);
                    cmd.Parameters.AddWithValue("@DasId", request.DasId);
                    cmd.Parameters.AddWithValue("@StatusId", status);
                    cmd.Parameters.AddWithValue("@EmpId", empId);
                    cmd.Parameters.AddWithValue("@EmpRole", empRole);
                    cmd.Parameters.AddWithValue("@EntryDate", DateTime.Now.ToLocalTime());
                    var reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        request.IsAlreadyExists = reader.TryGetValue<bool>("ResultValue");
                        request.Message = reader.TryGetValue<string>("Message");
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
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("DD_SP_InsertDelegateTaskConsent", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@StatusId", status);
                        cmd.Parameters.AddWithValue("@EmpId", task.EmpId);
                        cmd.Parameters.AddWithValue("@EmpRole", task.Designation);
                        cmd.Parameters.AddWithValue("@PersonName", task.Name);
                        cmd.Parameters.AddWithValue("@DasId", dasId);
                        cmd.Parameters.AddWithValue("@EntryDate", DateTime.Now.ToLocalTime());
                        cmd.ExecuteNonQuery();
                    }

                }
            }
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

                            refusedData.DasId = reader.TryGetValue<int>("DASId");
                            refusedData.DASCode = reader.TryGetValue<string>("DASCode");
                            refusedData.TeamId = reader.TryGetValue<int>("TeamId");
                            refusedData.Team = reader.TryGetValue<string>("TeamName");
                            refusedData.TerritoryId = reader.TryGetValue<string>("TerritoryId");
                            refusedData.Territory = reader.TryGetValue<string>("TerritoryName");
                            refusedData.SPO = reader.TryGetValue<string>("SPO_Name");
                            refusedData.CustomerName = reader.TryGetValue<string>("CustomerName");
                            refusedData.City = reader.TryGetValue<string>("CustomerCity");
                            refusedData.HonorariumAmount = reader.TryGetValue<decimal>("Honorarium");
                            refusedData.DASApprovedOn = reader.TryGetValue<DateTime>("DataEntryDateTime");
                            refusedData.Refusual = reader.TryGetValue<string>("Refusal");
                            refusedData.AcknowledgedBy = reader.TryGetValue<string>("Name");
                            refusedData.ConsentRefusedOn = reader.TryGetValue<DateTime>("RefusalDate");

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


        public List<ConsentFormPolicyData> GetReceivedConsentPolicy(int type)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<ConsentFormPolicyData> consentData = new List<ConsentFormPolicyData>();
            string baseUrl = _configuration["CorsSettings:BaseUrl"];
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

                            refusedData.DasId = reader.TryGetValue<int>("DASId");
                            refusedData.TeamId = reader.TryGetValue<int>("TeamId");
                            refusedData.Team = reader.TryGetValue<string>("TeamName");
                            refusedData.DASCode = reader.TryGetValue<string>("DASCode");
                            refusedData.TerritoryId = reader.TryGetValue<string>("TerritoryId");
                            refusedData.Territory = reader.TryGetValue<string>("TerritoryName");
                            refusedData.SPO = reader.TryGetValue<string>("SPO_Name");
                            refusedData.CustomerName = reader.TryGetValue<string>("CustomerName");
                            refusedData.City = reader.TryGetValue<string>("CustomerCity");
                            refusedData.HonorariumAmount = reader.TryGetValue<decimal>("Honorarium");
                            refusedData.DASApprovedOn = reader.TryGetValue<DateTime>("DataEntryDateTime");
                            refusedData.dasDateFormat = DateHelper.FormatDate(refusedData.DASApprovedOn);
                            
                            refusedData.UploadConsent = reader.TryGetValue<string>("UploadConsent");

                            refusedData.ImageUrl = refusedData.UploadConsent;

                            if (!string.IsNullOrEmpty(refusedData.ImageUrl))
                            {
                                if (refusedData.ImageUrl.Contains("wwwroot"))
                                {
                                    refusedData.ImageUrl = "/" + Path.GetFileName(refusedData.ImageUrl);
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


                            //refusedData.UploadConsent = FileHelper.ImageToBase64ForApp(refusedData.UploadConsent);

                            refusedData.AcknowledgedBy = reader.TryGetValue<string>("Name");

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
                        emp.EmpId = reader.TryGetValue<int>("EmpId");
                        emp.Name = reader.TryGetValue<string>("Name");
                        emp.Email = reader.TryGetValue<string>("Email");
                        emp.Designation = reader.TryGetValue<string>("Designation");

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
            role = role.ToLower();
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            string getEmpDataSP = "";
            if (role == enRoles.SPO.ToString().ToLower())
                getEmpDataSP = "SELECT EmpId, Name, Designation FROM vEmployeeAll WHERE Designation = 'Sales Promotion Officer'";
            else if (role == enRoles.DSM.ToString().ToLower())
                getEmpDataSP = "SELECT EmpId, Name, Designation FROM vEmployeeAll WHERE Designation ='District Sales Manager'";
            else if (role == enRoles.SM.ToString().ToLower())
                getEmpDataSP = "SELECT EmpId, Name, Designation FROM vEmployeeAll WHERE Designation = 'Sales Manager'";
            SqlCommand cmd = new SqlCommand(getEmpDataSP, con);

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    employeeData emp = new employeeData();                   
                    emp.EmpId = reader.TryGetValue<int>("EmpId");
                    emp.Name = reader.TryGetValue<string>("Name");
                    emp.Designation = reader.TryGetValue<string>("Designation");
                    
                    empData.Add(emp);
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
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = " SELECT Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = @PolicyId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PolicyId", enDAS_DD_PoliciesMasterTAB.ConsentFormPolicy);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string roleJson = reader.TryGetValue<string>("Settings");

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
        public ProofOfReceiptPolicy getPORPolicyData(string roleJson)
        {
            try
            {
                var roleData = JsonSerializer.Deserialize<ProofOfReceiptPolicy>(roleJson);
                return roleData;
            }
            catch (JsonException)
            {
                return null;
            }
        }

        public string getUnderperformingPolicyData(string roleJson)
        {
            try
            {
                var roleData = JsonSerializer.Deserialize<UnderPerformingDAS.RoleData>(roleJson);
                return roleData.Role;
            }
            catch (JsonException)
            {
                return string.Empty;
            }
        }

        public string ChangeReqTitleOfAccount(int dasId, string RequestedAccountTitle)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string ReturnStr = string.Empty;

            string getEmpDataSP = "DD_SP_RequestToChangeTitleOfAccount";

            SqlConnection con = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand(getEmpDataSP, con);

            con.Open();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DasId", dasId);
            cmd.Parameters.AddWithValue("@RequestedAccountTitle", RequestedAccountTitle);

            int rowAffected = cmd.ExecuteNonQuery();
            if (rowAffected > 0)
            {
                ReturnStr = "Request Submited SuccessFully";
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
