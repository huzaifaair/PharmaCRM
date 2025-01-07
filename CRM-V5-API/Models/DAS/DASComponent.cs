using CRM_V5_API.Models.MedicalStore;
using SoftronicServices;
using System.Data;
using System.Data.SqlClient;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using System.Drawing;
using System.Collections.Generic;
using CRM_V5_API.Models.Project;
using CRM_V5_API.Models.Product;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using Microsoft.IdentityModel.Tokens;
using System.Numerics;
using System.Web.Http;
using Pipelines.Sockets.Unofficial.Arenas;
using System;
using CRM_V5_API.Helper;
using System.Drawing.Imaging;
using static System.Net.Mime.MediaTypeNames;
using System.Text.RegularExpressions;
using CRM_V5_API.Models.VendorQuotations;
using CRM_V5_API.Models.Policies;
using CRM_V5_API.Models.AcknowledgementDoctorRefusal;
using static CRM_V5_API.Models.Modules.Setup.TeamComponent;
using CRM_V5_API.NotificationService;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using CRM_V5_API.Models.Email;
using Org.BouncyCastle.Ocsp;
using CRM_V5_API.Models.ConsentForm;
using System.Text.Json.Nodes;
using CRM_V5_API.Models.UnderPerformingDAS;
using CRM_V5_API.Claims;
using static CRM_V5_API.Controllers.Security.SecurityController;
using System.Xml.Serialization;
using System.Xml;
using StackExchange.Redis;
using CRM_V5_API.Controllers.Project;
using CRM_V5_API.Controllers.DAS;
using System.Diagnostics;
using CRM_V5_API.Models.DashboardAPIs;
using Npgsql;

namespace CRM_V5_API.Models.DAS
{
    public class DASComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);
        private readonly string connectionString;
        private readonly ILogger<DASController> _logger;
        public DASComponent(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
        }
        public DASComponent(IConfiguration configuration, ILogger<DASController> logger)
        {
            //_configuration = configuration;
            connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
            _logger = logger;
        }
        public DAS_DD_DAS CreateDAS(DAS_DD_DAS request, string role, int empId, int TeamId)
        {
            try
            {
                //request.Honorarium = string.IsNullOrEmpty(request.HonorariumString) ? 0 : Convert.ToDecimal(request.HonorariumString.Replace(",", ""));
                //request.Quotations.Amount = string.IsNullOrEmpty(request.Quotations.AmountString) ? 0 : Convert.ToDecimal(request.Quotations.AmountString.Replace(",", ""));
                _logger.LogInformation("CreateDAS for APP started");
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                string storedProcedureName = "DD_SP_CreateDAS";
                int dasId = 0;
                var QuotationXml = ConvertObjectToXml(request.Quotations);

                var teamName = ProjectComponent.getTeamName(TeamId);
                request.TeamId = TeamId;
                request.TeamName = teamName;
                request.DasStatusId = GetProjectStatusId(role);
                var DasCode = GenerateDASID(teamName, DateTime.Now.Year);
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(storedProcedureName, con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@TerritoryId", request.TerritoryId);
                    cmd.Parameters.AddWithValue("@SPO_Name", request.SPO_Name);

                    cmd.Parameters.AddWithValue("@DoctorName", request.CustomerDetail.Name);
                    cmd.Parameters.AddWithValue("@DoctorCode", request.CustomerDetail.DoctorCode);
                    cmd.Parameters.AddWithValue("@DoctorSpeciality", request.CustomerDetail.Speciality);
                    cmd.Parameters.AddWithValue("@DoctorCity", request.CustomerDetail.City);
                    cmd.Parameters.AddWithValue("@PendingCount", request.CustomerDetail.PendingRequestCount);
                    cmd.Parameters.AddWithValue("@ApprovedCount", request.CustomerDetail.ApprovedRequestCount);

                    cmd.Parameters.AddWithValue("@AcademicSpeciality", request.AcademicSpeciality);
                    cmd.Parameters.AddWithValue("@PlannedExecutionDate", request.PlannedExecutionDate);
                    cmd.Parameters.AddWithValue("@Honorarium", request.Honorarium);
                    cmd.Parameters.AddWithValue("@NoofMonths", request.NoofMonths);
                    cmd.Parameters.AddWithValue("@MonthlyInstallments", request.MonthlyInstallments);
                    cmd.Parameters.AddWithValue("@TeamId", TeamId);

                    if (request.Beneficiary == enBeneficiary.VendorHeadOffice)
                    {
                        cmd.Parameters.AddWithValue("@Bankname", nValidateValue(request.Bankname, ""));
                        cmd.Parameters.AddWithValue("@IBAN", nValidateValue(request.IBAN, ""));
                        cmd.Parameters.AddWithValue("@TitleofAccount", nValidateValue(request.TitleofAccount, ""));
                    }
                    else
                    {
                        if (request.PaymentMode == (int)enPaymentMode.Online)
                        {
                            cmd.Parameters.AddWithValue("@Bankname", nValidateValue(request.Bankname, ""));
                            cmd.Parameters.AddWithValue("@IBAN", nValidateValue(request.IBAN, ""));
                            cmd.Parameters.AddWithValue("@TitleofAccount", nValidateValue(request.TitleofAccount, ""));
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@TitleofAccount", nValidateValue(request.TitleofAccount, ""));
                            cmd.Parameters.AddWithValue("@Bankname", nValidateValue(request.Bankname, ""));
                            cmd.Parameters.AddWithValue("@IBAN", nValidateValue(request.IBAN, ""));
                        }
                    }

                    cmd.Parameters.AddWithValue("@Beneficiary", request.Beneficiary);
                    cmd.Parameters.AddWithValue("@PaymentMode", request.PaymentMode);

                    cmd.Parameters.AddWithValue("@CreatedBy", empId);
                    cmd.Parameters.AddWithValue("@UserRole", role);

                    cmd.Parameters.AddWithValue("@CreatedOn", DateTime.Now);
                    cmd.Parameters.AddWithValue("@ProjectId", request.ProjectId);
                    cmd.Parameters.AddWithValue("@ProjectStatusId", request.DasStatusId);
                    cmd.Parameters.AddWithValue("@DasCode", DasCode);
                    cmd.Parameters.AddWithValue("@Quotation", QuotationXml);


                    SqlParameter dasIdParam = new SqlParameter("@DASID", SqlDbType.Int);
                    dasIdParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(dasIdParam);

                    cmd.ExecuteNonQuery();

                    if (dasIdParam.Value != DBNull.Value)
                    {
                        dasId = Convert.ToInt32(dasIdParam.Value);
                    }
                    else {
                        request = null;
                        return request;
                    }
                    stopwatch.Stop();
                    _logger.LogInformation("CreateDAS: Stored procedure {SPName} executed in {ExecutionTime} minutes.", storedProcedureName, stopwatch.ElapsedMilliseconds / 60000.0);
                   
                    _logger.LogInformation("CreateDAS: EntryLogs started");
                    stopwatch.Start();
                    ProjectComponent.EntryLogs(dasId, empId, request.DasStatusId, role);
                    request.DasId = dasId;
                    request.DASCode = DasCode;
                    stopwatch.Stop();
                    _logger.LogInformation("CreateDAS: EntryLogs ended executed in {ExecutionTime} minutes.", stopwatch.ElapsedMilliseconds / 60000.0);


                    var territoryName = ProjectComponent.getTerritoryName(request.TerritoryId);
                    request.TerritoryName = territoryName;
                    _logger.LogInformation("CreateDAS for APP ended");

                    return request;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Something went wrong while creating das,Error: {error}", ex.Message);
                return null;
            }
        }
        public string ConvertObjectToXml<T>(T obj)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(T));
            using (StringWriter stringWriter = new StringWriter())
            {
                serializer.Serialize(stringWriter, obj);
                return stringWriter.ToString();
            }
        }
        public static int GetProjectStatusId(string userRole)
        {
            int ProjectStatusId = 0;

            // Get the enum values in their hierarchy order
            var roleHierarchy = new DashboardComponent(_configuration).GetEmployeeRoles();


            // Get the hierarchy index of the user's role
            var userRoleEnum = roleHierarchy.FirstOrDefault(r => r.RoleName.ToLower() == userRole.ToLower());

            var policies = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ApprovalAuthority);
            var matchedRoles = ProjectComponent.IsRoleMatch(policies.Settings);

            if (matchedRoles != null && matchedRoles.Any(r => r.RoleVal == true))
            {
                foreach (var matchedRole in matchedRoles.Where(r => r.RoleVal == true))
                {
                    // Convert the matched role to its enum equivalent
                    var matchedRoleEnum = roleHierarchy.FirstOrDefault(r => r.RoleName.ToLower() == matchedRole.Role.ToLower());

                    if (matchedRoleEnum.RoleId <= userRoleEnum.RoleId)
                        continue;

                    // Use this role if it satisfies the hierarchy condition
                    ProjectStatusId = ProjectComponent.GetProjectStatusIdByPolicy(matchedRole.Role.ToLower());
                    break;
                }
            }

            // If no valid role is found in the hierarchy, fall back to user's role
            if (ProjectStatusId == 0)
            {
                ProjectStatusId = ProjectComponent.GetProjectStatusIdByRole(userRole);
            }

            return ProjectStatusId;
            
        }

        public static string GenerateDASID(string teamName, int year)
        {
            string lastDasCode = getLastDasCode();
            int newSequenceNumber = 1;

            if (!string.IsNullOrEmpty(lastDasCode))
            {
                string[] parts = lastDasCode.Split('-');
                if (parts.Length == 3 && int.TryParse(parts[2], out int lastSequenceNumber))
                {
                    newSequenceNumber = lastSequenceNumber + 1;
                }
            }

            string dasID = $"{teamName}-{year}-{newSequenceNumber:D4}";

            return dasID;
        }

        public bool cronJob_CheckAndSkipRequest()
        {
            string connectionString = _configuration.GetConnectionString("connectionString");
            string query = "DD_SP_CronJob_CheckAndSkipRequest";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.CommandType = CommandType.StoredProcedure;
                try
                {
                    connection.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    _logger.LogInformation($"Exception occurred: {ex.Message}");
                    return false;
                }
            }
        }
        public async Task<List<UnderperformingResponse>> CronJob_NotifyUnderperformingDAS()
        {
            string connectionString = _configuration.GetConnectionString("connectionString");
            string query = "DD_SP_NotifyForUnderPerformingDAS";

            List<UnderperformingResponse> das = new List<UnderperformingResponse>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;
                try
                {
                    connection.Open();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            var model = new UnderperformingResponse
                            {
                                DasId = reader.IsDBNull(reader.GetOrdinal("DASId")) ? 0 : reader.GetInt32(reader.GetOrdinal("DASId")),
                                TerritoryName = reader.IsDBNull(reader.GetOrdinal("TerritoryName")) ? null : reader.GetString(reader.GetOrdinal("TerritoryName")),
                                CustomerName = reader.IsDBNull(reader.GetOrdinal("CustomerName")) ? null : reader.GetString(reader.GetOrdinal("CustomerName")),
                            };
                            das.Add(model); 
                        }
                    }

                    return das;
                }
                catch (Exception ex)
                {
                    _logger.LogInformation($"Exception occurred: {ex.Message}");
                    return null;
                }
            }
        }


        public static string getLastDasCode()
        {
            var DasCode = string.Empty;
            string connectionString = _configuration.GetConnectionString("connectionString");
            string query = "SELECT DASCode FROM das_dd_dasProject ORDER BY DASId DESC LIMIT 1";
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                NpgsqlCommand cmd = new NpgsqlCommand(query, connection);
                connection.Open();
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        DasCode = reader.GetString(reader.GetOrdinal("DASCode"));
                    }
                }
            }
            return DasCode;
        }

        public static int GetProjectId(int DASId)
        {
            var projectId = 0;
            string connectionString = _configuration.GetConnectionString("connectionString");
            string query = "SELECT ProjectId FROM DAS_DD_DASProject WHERE DASId = @DASId";
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                NpgsqlCommand cmd = new NpgsqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@DASId", DASId);
                connection.Open();
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        projectId = reader.GetInt32(reader.GetOrdinal("ProjectId"));
                    }
                }
            }
            return projectId;
        }



        public GET_DAS_DD_DAS_BY_ID GetDAS(int dasId)
        {
            GET_DAS_DD_DAS_BY_ID das = new GET_DAS_DD_DAS_BY_ID();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _sp = "DD_SP_GETDAS";

                SqlCommand cmd = new SqlCommand(_sp, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DASId", dasId);
                con.Open();
                cmd.ExecuteScalar();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    das.DasId = reader.TryGetValue<int>("DASId");
                    das.ProjectStatusId = (enProjectStatus)reader["ProjectStatusId"];
                    das.TerritoryId = reader.TryGetValue<int>("TerritoryId");
                    das.TeamId = reader.TryGetValue<int>("TeamId");
                    das.DasCode = reader.TryGetValue<string>("DASCode");
                    das.TeamName = reader.TryGetValue<string>("Name");
                    das.SPO_Name = reader.TryGetValue<string>("SPO_Name");

                    das.CustomerDetail = new CustomerDetail
                    {
                        CustomerName = reader.TryGetValue<string>("CustomerName"),
                        CustomerCode = reader.TryGetValue<string>("CustomerCode"),
                        Speciality = reader.TryGetValue<string>("CustomerSpeciality"),
                        City = reader.TryGetValue<string>("CustomerCity"),
                    };
                    das.Honorarium = reader.TryGetValue<decimal>("Honorarium");
                    das.AcademicSpeciality = reader.TryGetValue<string>("AcademicSpeciality");
                    das.Beneficiary = reader.TryGetValue<string>("Beneficiary");
                    das.PaymentMode = reader.TryGetValue<int>("PaymentMode");
                    das.CreatedOn = reader.TryGetValue<DateTime>("CreatedOn");
                    das.CreatedBy = reader.TryGetValue<int>("CreatedBy");
                    das.ProjectId = reader.TryGetValue<int>("ProjectId");
                }

                var territoryName = ProjectComponent.getTerritoryName(das.TerritoryId.ToString());
                das.TerritoryName = territoryName;


                reader.Close();
            }

            return das;
        }

        public (List<GET_DAS_DD_DAS_Get_Pending> dasList, bool isAllowedToViewRejected) GeDASbyStatus(int teamId, enDASStatus status, string projectStatus, string UserRole,int pageNumber = 1, int pageSize = Constants.PageSize)
        {
            try
            {
                bool isAllowedToViewRejected = true;
                List<GET_DAS_DD_DAS_Get_Pending> dasList = new List<GET_DAS_DD_DAS_Get_Pending>();
                VendorQuotationComponent vendorQuotation = new VendorQuotationComponent(_configuration);
                using (SqlConnection con = new SqlConnection(connectionString))
                {

                    string _query = string.Empty;
                    if (status == enDASStatus.Pending)
                    {
                        _query = "DD_SP_GetPendingDAS";
                    }
                    else if (status == enDASStatus.Rejected)
                    {
                        isAllowedToViewRejected = new ProjectComponent(_configuration).IsAllowedToViewRejectedProjects(UserRole);
                        if (!isAllowedToViewRejected)
                        {
                            return (new List<GET_DAS_DD_DAS_Get_Pending>(), isAllowedToViewRejected);
                        }
                        else
                        {
                            _query = "DD_SP_GetRejectedDAS";
                        }
                    }
                    else if (status == enDASStatus.Approved)
                    {
                        _query = "DD_SP_GetApprovedDAS";
                    }

                    using (SqlCommand cmd = new SqlCommand(_query, con))
                    {
                        if (status == enDASStatus.Pending)
                        {
                            cmd.Parameters.AddWithValue("@TeamId", teamId);
                            cmd.Parameters.AddWithValue("@status", projectStatus);

                            //cmd.Parameters.AddWithValue("@pageNumber", pageNumber);
                            //cmd.Parameters.AddWithValue("@pageSize", pageSize);
                        }
                        else if (status == enDASStatus.Rejected)
                        {
                            cmd.Parameters.AddWithValue("@TeamId", teamId);
                        }
                        else if (status == enDASStatus.Approved)
                        {
                            cmd.Parameters.AddWithValue("@ProjectStatusIds", (int)enProjectStatus.Approved);
                            cmd.Parameters.AddWithValue("@TeamId", teamId);

                        }
                        cmd.CommandType = CommandType.StoredProcedure;
                        con.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                GET_DAS_DD_DAS_Get_Pending das = new GET_DAS_DD_DAS_Get_Pending();

                                das.DasId = reader.TryGetValue<int>("DASId");
                                das.DasCode = reader.TryGetValue<string>("DASCode");
                                das.CreatedOn = reader.TryGetValue<DateTime>("RequestCreatedOn");
                                das.TeamId = reader.TryGetValue<string>("Name");
                                das.TerritoryId = reader.TryGetValue<string>("TerritoryName");
                                das.SPO_Name = reader.TryGetValue<string>("SPO_Name");
                                das.CustomerDetail = new CustomerDetail
                                {

                                    CustomerCode = reader.TryGetValue<string>("CustomerCode"),
                                    CustomerName = reader.TryGetValue<string>("CustomerName"),
                                    Speciality = reader.TryGetValue<string>("CustomerSpeciality"),
                                    City = reader.TryGetValue<string>("CustomerCity"),
                                };
                                das.AcademicSpeciality = reader.TryGetValue<string>("AcademicSpeciality");
                                das.Honorarium = reader.TryGetValue<decimal>("Honorarium");
                                das.Beneficiary = reader.TryGetValue<string>("Beneficiary");

                                das.PaymentMode = reader.TryGetValue<string>("PaymentMode");
                                das.PlannedExecutionDate = reader.TryGetValue<DateTime>("PlannedExecutionDate").ToString("yyyy-MMM");

                                if (status == enDASStatus.Pending)
                                {
                                    das.PendingCount = reader.TryGetValue<int>("PendingCount");
                                    das.ApprovedCount = reader.TryGetValue<int>("ApprovedCount");
                                }
                                das.NoOfMonths = reader.TryGetValue<int>("NoofMonths");
                                das.BankName = reader.TryGetValue<string>("Bankname");
                                das.IBAN = reader.TryGetValue<string>("IBAN");
                                das.TitleAccount = reader.TryGetValue<string>("TitleofAccount");
                                das.StartTrackingFrom = reader.TryGetValue<DateTime>("PlannedExecutionDate");
                                das.FormattedStartTrackingFrom = DateHelper.FormatDate(das.StartTrackingFrom);
                                das.ApprovedOn = reader.TryGetValue<DateTime>("ApprovedOn");
                                das.FormattedApprovedOn = DateHelper.FormatDate(das.ApprovedOn);
                                das.FormattedCreatedOn = DateHelper.FormatDate(das.CreatedOn);
                                das.HonorariumString = das.Honorarium.ToString("N0");
                                das.Duration = reader.TryGetValue<int>("ProjectDuration");
                                das.ProjectStatus = reader.TryGetValue<int>("projectstatus");
                                //das.TotalRecords = reader.TryGetValue<int>("TotalRecords");
                                das.CanApproveCurrentDAS = getApprovalStatus(UserRole, das.ProjectStatus);
                                dasList.Add(das);

                            }
                            foreach (var item in dasList)
                            {
                                var quotation = vendorQuotation.GetVendorQuotationsByDasIdForApp(item.DasId);
                                if (quotation.Count > 0)
                                {
                                    item.Quotations = quotation.Select(x => new Quotation
                                    {
                                        Id = x.Id,
                                        Vendorname = x.VenderName,
                                        Amount = x.QuotationRPs,
                                        AmountString = x.QuotationRPs > 0 ? x.QuotationRPs.ToString("N0"): string.Empty,
                                        File = x.Attacthments,
                                        IsRecommended = x.IsRecommended,
                                        FileUrl = x.fileUrl

                                    }).ToList();
                                }
                            }
                        }
                    }
                }
                return (dasList,isAllowedToViewRejected);
            }
            catch (Exception ex)
            {

                throw;
            }
         
        }
        public bool getApprovalStatus(string userRole, int projectStatus) {

            //if user is SM and Poject is sm then it wont approve das
            var status = ProjectComponent.GetProjectStatusIdByPolicy(userRole);
            if (status == projectStatus) {
                return false;
            }
            return true;
        }
        public List<GET_DAS_DD_DAS_Get_Pending> GetpendingDASByTeam(int teamId)
        {
            try
            {
                List<GET_DAS_DD_DAS_Get_Pending> dasList = new List<GET_DAS_DD_DAS_Get_Pending>();
                VendorQuotationComponent vendorQuotation = new VendorQuotationComponent(_configuration);
                using (SqlConnection con = new SqlConnection(connectionString))
                {

                    string _query = "DD_SP_GetPendingDASTeam";

                    using (SqlCommand cmd = new SqlCommand(_query, con))
                    {
                        cmd.Parameters.AddWithValue("@TeamId", teamId);


                        cmd.CommandType = CommandType.StoredProcedure;
                        con.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                GET_DAS_DD_DAS_Get_Pending das = new GET_DAS_DD_DAS_Get_Pending();

                                das.DasId = reader.TryGetValue<int>("DASId");
                                das.DasCode = reader.TryGetValue<string>("DASCode");
                                das.CreatedOn = reader.TryGetValue<DateTime>("RequestCreatedOn");
                                das.TeamId = reader.TryGetValue<string>("Name");
                                das.TerritoryId = reader.TryGetValue<string>("TerritoryName");
                                das.SPO_Name = reader.TryGetValue<string>("SPO_Name");
                                das.CustomerDetail = new CustomerDetail
                                {

                                    CustomerCode = reader.TryGetValue<string>("CustomerCode"),
                                    CustomerName = reader.TryGetValue<string>("CustomerName"),
                                    Speciality = reader.TryGetValue<string>("CustomerSpeciality"),
                                    City = reader.TryGetValue<string>("CustomerCity"),
                                };
                                das.AcademicSpeciality = reader.TryGetValue<string>("AcademicSpeciality");
                                das.Honorarium = reader.TryGetValue<decimal>("Honorarium");
                                das.Beneficiary = reader.TryGetValue<string>("Beneficiary");

                                das.PaymentMode = reader.TryGetValue<string>("PaymentMode");
                                das.PlannedExecutionDate = reader.TryGetValue<DateTime>("PlannedExecutionDate").ToString("yyyy-MMM");

                                das.PendingCount = reader.TryGetValue<int>("PendingCount");
                                das.ApprovedCount = reader.TryGetValue<int>("ApprovedCount");
                                das.NoOfMonths = reader.TryGetValue<int>("NoofMonths");
                                das.BankName = reader.TryGetValue<string>("Bankname");
                                das.IBAN = reader.TryGetValue<string>("IBAN");
                                das.TitleAccount = reader.TryGetValue<string>("TitleofAccount");
                                das.StartTrackingFrom = reader.TryGetValue<DateTime>("PlannedExecutionDate");
                                das.FormattedStartTrackingFrom = DateHelper.FormatDate(das.StartTrackingFrom);
                                das.ApprovedOn = reader.TryGetValue<DateTime>("ApprovedOn");
                                das.FormattedApprovedOn = DateHelper.FormatDate(das.ApprovedOn);
                                das.FormattedCreatedOn = DateHelper.FormatDate(das.CreatedOn);
                                das.HonorariumString = das.Honorarium.ToString("N0");
                                das.Duration = reader.TryGetValue<int>("ProjectDuration");
                                dasList.Add(das);

                            }
                            foreach (var item in dasList)
                            {
                                var quotation = vendorQuotation.GetVendorQuotationsByDasIdForApp(item.DasId);
                                if (quotation.Count > 0)
                                {
                                    item.Quotations = quotation.Select(x => new Quotation
                                    {
                                        Id = x.Id,
                                        Vendorname = x.VenderName,
                                        Amount = x.QuotationRPs,
                                        AmountString = x.QuotationRPs > 0 ? x.QuotationRPs.ToString("N0") : string.Empty,
                                        File = x.Attacthments,
                                        IsRecommended = x.IsRecommended,
                                        FileUrl = x.fileUrl

                                    }).ToList();
                                }
                            }
                        }
                    }
                }
                return dasList;
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        public List<GET_DAS_DD_DAS> GeDASInMyTerritories(int EmpId)
        {
            List<GET_DAS_DD_DAS> dasList = new List<GET_DAS_DD_DAS>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _query = "DD_SP_GetDASPendingInMyTerritories";

                using (SqlCommand cmd = new SqlCommand(_query, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmpID", EmpId);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GET_DAS_DD_DAS das = new GET_DAS_DD_DAS();
                            das.DasId = reader.TryGetValue<int>("DASId");
                            das.DasCode = reader.TryGetValue<string>("DASCode");
                            das.CreatedOn = reader.TryGetValue<DateTime>("RequestCreatedOn");
                            das.FormattedCreatedOn = DateHelper.FormatDate(das.CreatedOn);
                            das.ProjectStatusId = (enProjectStatus)reader["ProjectStatusId"];
                            das.TeamId = reader.TryGetValue<string>("TeamName");
                            das.TerritoryId = reader.TryGetValue<string>("TerritoryName");
                            das.SPO_Name = reader.TryGetValue<string>("SPO_Name");
                            das.CustomerDetail = new CustomerDetail
                            {
                                CustomerName = reader.TryGetValue<string>("CustomerName"),
                                Speciality = reader.TryGetValue<string>("CustomerSpeciality"),
                                City = reader.TryGetValue<string>("CustomerCity")!
                            };

                            das.AcademicSpeciality = reader.TryGetValue<string>("AcademicSpeciality");
                            das.Honorarium = reader.TryGetValue<decimal>("Honorarium");
                            das.Beneficiary = reader.TryGetValue<string>("Beneficiary");
                            int paymentModeValue = reader.TryGetValue<int>("PaymentMode");
                            switch (paymentModeValue)
                            {
                                case 0:
                                    das.PaymentMode = enPaymentMode.Online.ToString();
                                    break;
                                case 1:
                                    das.PaymentMode = enPaymentMode.Cheque.ToString();
                                    break;
                                default:
                                    das.PaymentMode = "";
                                    break;
                            }
                            das.BankName = reader.TryGetValue<string>("Bankname");
                            das.IBAN = reader.TryGetValue<string>("IBAN");
                            das.TitleAccount = reader.TryGetValue<string>("TitleofAccount");
                            das.Vendorname = reader.TryGetValue<string>("Vendorname");
                            das.Amount = reader.TryGetValue<decimal>("Amount");


                            das.FormattedStartTrackingFrom = DateHelper.FormatDate(das.StartTrackingFrom);
                            das.FormattedApprovedOn = DateHelper.FormatDate(das.ApprovedOn);


                            das.IsRecommended = reader.TryGetValue<bool>("IsRecommended");
                            das.ApprovalPendingAt = GetRoleByStatusId((int)das.ProjectStatusId);
                            das.HonorariumString = das.Honorarium.ToString("N0");
                            das.AmountString = das.Amount.ToString("N0");
                            dasList.Add(das);
                        }
                    }
                }
            }
            return dasList;
        }

        public string GetRoleByStatusId(int StatusId)
        {
            switch (StatusId)
            {
                case (int)enProjectStatus.PendingAtDSM:
                        return "DSM";
                break;

                case (int)enProjectStatus.PendingAtSM:
                        return "SM";
                    break;

                case (int)enProjectStatus.PendingAtPM:
                        return "PM";
                    break;

                case (int)enProjectStatus.PendingAtBUH:
                        return "BUH";
                    break;

                case (int)enProjectStatus.PendingAtTH:
                        return "Team Head";
                    break;

                case (int)enProjectStatus.PendingAtTD:
                        return "Team Director";
                    break;
                default:
                    return string.Empty;
                    break;
            }
        }
        public GET_DAS_DD_DAS ApproveRejectDAS(string role, int dasId, bool isApproved, UserData userData = null)
        {
            int ProjectStatusId = 0;
            var policies = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ApprovalAuthority);
            var vendorQuotaionPolicies = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.VendorQuotationPolicy);

            var VendorPolicy = GetRoleAndEmployeeCodesFromPolicy(vendorQuotaionPolicies.Settings);

            GET_DAS_DD_DAS das = new GET_DAS_DD_DAS();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _sp = "DD_SP_UPDATEDASSTATUS";

                if (isApproved)
                    ProjectStatusId = ApproveDASStatusByRole(role);
                else
                    ProjectStatusId = RejectDASStatusByRole(role);

                using (SqlCommand cmd = new SqlCommand(_sp, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DASId", dasId);
                    cmd.Parameters.AddWithValue("@ProjectStatusId", ProjectStatusId);
                    con.Open();
                    cmd.ExecuteNonQuery();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            das.DasId = reader.TryGetValue<int>("DASId");
                            das.ProjectStatusId = (enProjectStatus)reader["ProjectStatusId"];

                            das.TerritoryId = reader.TryGetValue<string>("TerritoryId");
                            das.TeamId = reader.TryGetValue<string>("TeamId");
                            das.TeamName = reader.TryGetValue<string>("Name");
                            das.SPO_Name = reader.TryGetValue<string>("SPO_Name");
                            das.CustomerDetail = new CustomerDetail
                            {
                                CustomerName = reader.TryGetValue<string>("CustomerName"),
                                CustomerCode = reader.TryGetValue<string>("CustomerCode"),
                                Speciality = reader.TryGetValue<string>("CustomerSpeciality"),
                                City = reader.TryGetValue<string>("CustomerCity")
                            };
                            das.Honorarium = reader.TryGetValue<decimal>("Honorarium");
                            das.AcademicSpeciality = reader.TryGetValue<string>("AcademicSpeciality");
                            das.Beneficiary = reader.TryGetValue<string>("Beneficiary");
                            int paymentModeValue = reader.TryGetValue<int>("PaymentMode");

                            switch (paymentModeValue)
                            {
                                case 0:
                                    das.PaymentMode = enPaymentMode.Online.ToString();
                                    break;
                                case 1:
                                    das.PaymentMode = enPaymentMode.Cheque.ToString();
                                    break;
                                default:
                                    das.PaymentMode = "";
                                    break;
                            }
                            das.CreatedOn = reader.TryGetValue<DateTime>("CreatedOn");
                        }
                    }
                }
            }
            if (ProjectStatusId == (int)enProjectStatus.Approved || ProjectStatusId == (int)enProjectStatus.PendingAtPM || ProjectStatusId == (int)enProjectStatus.PendingAtBUH || ProjectStatusId == (int)enProjectStatus.PendingAtSM || ProjectStatusId == (int)enProjectStatus.PendingAtDSM || ProjectStatusId == (int)enProjectStatus.PendingAtTD || ProjectStatusId == (int)enProjectStatus.PendingAtTH) {
                var lastRole = AcknowledgementDoctorRefusalComponent.GetLastTrueRole(policies.Settings);
                if (lastRole == role)
                {
                    bool emailDAS1 = new EmailComponent(_configuration).SendEmail(userData.EmployeeId, userData.UserId, 1, dasId, "Dascreationandapproval", (int)enEmail_Notifications.DASApprovalByFinalAuthority, userData.EmployeeId);
                    bool emailUploadConsentDAS = new EmailComponent(_configuration).SendEmail(userData.EmployeeId, userData.UserId, 1, dasId, "Dascreationandapproval", (int)enEmail_Notifications.RequestToUploadConsent, userData.EmployeeId);
                    bool emailUploadPORDAS = new EmailComponent(_configuration).SendEmail(userData.EmployeeId, userData.UserId, 1, dasId, "Dascreationandapproval", (int)enEmail_Notifications.RequestUploadedPOR, userData.EmployeeId);
                }
                else
                {
                    foreach (var employeeCode in VendorPolicy.EmployeeCodes)
                    {
                        int EmployeeCode = GetEmployeeId(employeeCode);
                        bool emailDAS1 = new EmailComponent(_configuration).SendEmail(userData.EmployeeId, userData.UserId, 1, dasId, "Dascreationandapproval", (int)enEmail_Notifications.QuotationUpload, EmployeeCode);
                    }
                }
            }
            if (ProjectStatusId == (int)enProjectStatus.RejectByPM || ProjectStatusId == (int)enProjectStatus.RejectByBUH || ProjectStatusId == (int)enProjectStatus.RejectByTH || ProjectStatusId == (int)enProjectStatus.RejectByTH)
            {
                int projectId = GetProjectId(dasId);

                bool emailDAS = new EmailComponent(_configuration).SendEmail(userData.EmployeeId, userData.UserId, 1, dasId, "Dascreationandapproval", (int)enEmail_Notifications.DASRejectHO, userData.EmployeeId);
                bool emailDAS1 = new EmailComponent(_configuration).SendEmail(userData.EmployeeId, userData.UserId, 1, projectId, "Dascreationandapproval", (int)enEmail_Notifications.ProjectRejectHO, userData.EmployeeId);
            }
            if (ProjectStatusId == (int)enProjectStatus.RejectBySM || ProjectStatusId == (int)enProjectStatus.RejectByDSM)
            {
                bool emailDAS = new EmailComponent(_configuration).SendEmail(userData.EmployeeId, userData.UserId, 1, dasId, "Dascreationandapproval", (int)enEmail_Notifications.DASRejectFF, userData.EmployeeId);
            }
            return das;
        }
        public void UpdateQuotations(List<Quotation> quotations, int id, int EditBy)
        {
            var xmlQuotation = new ProjectComponent(_configuration).ConvertListToXml(quotations);
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("DD_SP_EditVendorQuotation", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@QuotationXML", xmlQuotation);
                    cmd.Parameters.AddWithValue("@DASId", id);
                    cmd.Parameters.AddWithValue("@EditByUser", EditBy);

                    cmd.ExecuteNonQuery();
                }
                foreach (var quotation in quotations)
                {
                    quotation.FileUrl = GetUrlByAttachmentPath(quotation.File);
                }
                con.Close();
            }
        }
        private string GetUrlByAttachmentPath(string ImagePath)
        {

            string baseUrl = _configuration["CorsSettings:BaseUrl"];
            string ImageUrl = ImagePath;

            if (!string.IsNullOrEmpty(ImageUrl))
            {
                if (ImageUrl.Contains("wwwroot"))
                {
                    int index = ImageUrl.IndexOf("wwwroot") + "wwwroot".Length;
                    ImageUrl = ImageUrl.Substring(index);
                }
                else
                {
                    if (ImageUrl.Length > 2 && ImageUrl[1] == ':')
                    {
                        ImageUrl = ImageUrl.Substring(2);
                    }
                }
                ImageUrl = ImageUrl.Replace("\\", "/");
            }
            return baseUrl + ImageUrl;
        }
        public void SaveQuotations(Quotation quotations, int id)
        {
            //var file = FileHelper.SaveImageWeb(quotation.File);
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("DD_SP_InsertQuotation", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Vendorname", quotations.Vendorname);
                    cmd.Parameters.AddWithValue("@Amount", quotations.Amount);
                    cmd.Parameters.AddWithValue("@IsRecommended", quotations.IsRecommended);
                    cmd.Parameters.AddWithValue("@FilePath", quotations.File);
                    cmd.Parameters.AddWithValue("@DASId", id);

                    cmd.ExecuteNonQuery();
                }
                con.Close();
            }
        }

        public void SaveQuotationForWeb(List<VendorQuotationForWeb> quotations, int id)
        {
            foreach (VendorQuotationForWeb quotation in quotations)
            {
                var file = FileHelper.SaveImageWeb(quotation.File);
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("DD_SP_InsertQuotation", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Vendorname", quotation.Vendorname);
                        cmd.Parameters.AddWithValue("@Amount", quotation.Amount);
                        cmd.Parameters.AddWithValue("@IsRecommended", quotation.IsRecommended);
                        cmd.Parameters.AddWithValue("@FilePath", file);
                        cmd.Parameters.AddWithValue("@DASId", id);

                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                }
            }
        }


        public int ApproveDASStatusByRole(string role)
        {
            role = role.ToLower();
            if (role == "sm")
                return (int)enProjectStatus.PendingAtDSM;
            else if (role == "dsm")
                return (int)enProjectStatus.PendingAtPM;
            else if (role == "pm")
                return (int)enProjectStatus.PendingAtBUH;
            else if (role == "buh")
                return (int)enProjectStatus.PendingAtTH;
            else if (role == "th")
                return (int)enProjectStatus.PendingAtTD;
            else if (role == "td")
                return (int)enProjectStatus.Approved;
            else
                return 0;
        }

        public int RejectDASStatusByRole(string role)
        {
            role = role.ToLower();
            if (role == "sm")
                return (int)enProjectStatus.RejectBySM;
            else if (role == "dsm")
                return (int)enProjectStatus.RejectByDSM;
            else if (role == "pm")
                return (int)enProjectStatus.RejectByPM;
            else if (role == "buh")
                return (int)enProjectStatus.RejectByBUH;
            else if (role == "th")
                return (int)enProjectStatus.RejectByTH;
            else if (role == "td")
                return (int)enProjectStatus.RejectByTD;
            else
                return 0;
        }

        public int PendingDASStatusByRole(string role)
        {
            role = role.ToLower();
            if (role == "sm")
                return (int)enProjectStatus.PendingAtSM;
            else if (role == "dsm")
                return (int)enProjectStatus.PendingAtDSM;
            else if (role == "pm")
                return (int)enProjectStatus.PendingAtPM;
            else if (role == "buh")
                return (int)enProjectStatus.PendingAtBUH;
            else if (role == "th")
                return (int)enProjectStatus.PendingAtTH;
            else if (role == "td")
                return (int)enProjectStatus.PendingAtTD;
            else
                return 0;
        }

        public List<GET_DAS_DD_FilterDAS> GetFilterationDAS(int filterstatus, string CreaterRole, string teamId = "")
        {
            UnderPerformingDASComponent under = new UnderPerformingDASComponent(_configuration);

            List<GET_DAS_DD_FilterDAS> dasList = new List<GET_DAS_DD_FilterDAS>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _sp = "Get_DAS_SP_ForWEB";
                SqlCommand cmd = new SqlCommand(_sp, con);
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                int statusId = ProjectComponent.GetProjectStatusIdByPolicy(CreaterRole);
                string UserFullRole = new ProjectComponent(_configuration).getRolesByCharacters(CreaterRole);
                cmd.Parameters.AddWithValue("@enDasFilter", filterstatus);
                cmd.Parameters.AddWithValue("@statusId", statusId);
                cmd.Parameters.AddWithValue("@UserRole", UserFullRole);
                if(!string.IsNullOrEmpty(teamId)){ 
                    cmd.Parameters.AddWithValue("@TeamId", teamId);
                }

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            GET_DAS_DD_FilterDAS das = new GET_DAS_DD_FilterDAS();
                            das.DASID = reader.TryGetValue<int>("DasId");
                            das.ProjectId = reader.TryGetValue<int>("ProjectId");
                            das.CreatedOn = reader.TryGetValue<DateTime>("CreatedOn");
                            //das.ApprovalStatus = (enProjectStatus)reader["ApprovalStatus"];
                            int approvalStatusValue = (int)reader["ApprovalStatus"];
                            das.ApprovalStatus = ((enProjectStatus)approvalStatusValue).ToString();

                            string[] suffixes = { "DSM",  "SM", "PM", "BUH" , "TH" , "TD" };
                                                                    
                            // Find the suffix in the original string
                            string foundSuffix = suffixes.FirstOrDefault(suffix => das.ApprovalStatus.EndsWith(suffix));

                            if (!string.IsNullOrEmpty(foundSuffix))
                            {
                                // Insert the name before the found suffix
                                das.ApprovalStatus = das.ApprovalStatus.Replace(foundSuffix, $" {reader.TryGetValue<string>("ApprovalUserName")} ({foundSuffix})");
                            }

                            das.CreatedRole = reader.TryGetValue<string>("CreatedRole").ToUpper();
                            das.CreatedBy = reader.TryGetValue<string>("CreatedBy");
                            das.CreaterEmployeeStatus = reader.TryGetValue<string>("CreaterEmployeeStatus");
                            das.TerritoryName = reader.TryGetValue<string>("Territory");
                            das.Team = reader.TryGetValue<string>("Team");
                            das.CustomerCode = reader.TryGetValue<string>("CustomerCode");
                            das.Doctor = reader.TryGetValue<string>("Doctor");
                            das.City = reader.TryGetValue<string>("City");
                            das.AcademicService = reader.TryGetValue<string>("AcademicService");
                            das.SalesExpected = reader.TryGetValue<decimal>("SalesLastSixMonthsValue");
                            das.NoOfInstallement = reader.TryGetValue<int>("NoOfInstallement");
                            das.MonthlyInstallments = reader.TryGetValue<decimal>("MonthlyInstallments");
                            das.TeamShare = reader.TryGetValue<decimal>("TeamShare");
                            das.DASDuration = reader.TryGetValue<int>("DASDuration");
                            das.Honorarium = reader.TryGetValue<decimal>("Honorarium");
                            das.LastApprovedBy = reader.TryGetValue<string>("LastApprovedBy");
                            das.LastApprovedOn = reader.TryGetValue<DateTime>("LastApprovedOn");
                            das.products = new List<Products>();
                            das.ProductSales = new List<ProductSales>();
                            string productId = reader.TryGetValue<string>("ProductId");
                            Products product = das.products.FirstOrDefault(p => p.ProductId == productId);
                            if (product == null && !string.IsNullOrEmpty(productId))
                            {
                                product = new Products
                                {
                                    ProductId = reader.TryGetValue<string>("ProductId"),
                                    Product = reader.TryGetValue<string>("Product")
                                };
                                das.products.Add(product);
                                //das.ProductSales.AddRange(GetUnitsAndRate(product.ProductId));
                            }

                            das.PreviousStatus = getPreviousStatusDAS(das.DASID);
                            //das.AvgSalesperMonthMonths = decimal.Round(das.ProductSales.Sum(i => i.Rate) / 6);
                            //das.AvgSales6Months = das.AvgSalesperMonthMonths * 6;
                            if (approvalStatusValue == PendingDASStatusByRole(CreaterRole))
                            {
                                if (!dasList.Any(i => i.DASID == das.DASID))
                                {
                                    dasList.Add(das);
                                }
                                else if (dasList.Any(i => i.DASID == das.DASID && !i.products.Any(i => i.ProductId == productId)))
                                {
                                    dasList.Find(i => i.DASID == das.DASID && !i.products.Any(i => i.ProductId == productId))?.products.AddRange(das.products);
                                }
                            }
                        }
                    }
                    reader.Close();
                }
            }
            string ProductIds = string.Empty;
            ProductIds = string.Join(",", dasList.SelectMany(project => project.products)
                .Select(product => product.ProductId).Distinct()
                .Where(id => id != null)
                .ToArray());
            GetUnitsAndRateFromProductIdsWEB(ProductIds);
            foreach (var existingProject in dasList)
            {
                if (existingProject.products != null && existingProject.products.Count > 0)
                {
                    foreach (var products in existingProject.products)
                    {
                        existingProject.ProductSales = GetUnitsAndRateFromProductIdsWEB(products.ProductId);
                        existingProject.AvgSalesperMonthMonths = decimal.Round(existingProject.ProductSales.Sum(i => i.Rate) / 6);
                        existingProject.AvgSales6Months = existingProject.AvgSalesperMonthMonths * 6;
                       
                    }
                }
                existingProject.TeamwiseHonorarium = under.TeamSharePercentage(existingProject.CustomerCode);
            }

            return dasList;
        }

        public int GetPendingDasCount(string CreaterRole, string teamId = "")
        {
            int Count = 0;
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _sp = "Get_DD_PendingDASCount";
                SqlCommand cmd = new SqlCommand(_sp, con);
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                int statusId = ProjectComponent.GetProjectStatusIdByPolicy(CreaterRole);

                cmd.Parameters.AddWithValue("@statusId", statusId);
                if (!string.IsNullOrEmpty(teamId))
                {
                    cmd.Parameters.AddWithValue("@TeamId", teamId);
                }
                con.Open();
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                    if(dt != null && dt.Rows.Count > 0)
                    {
                        Count = Convert.ToInt32(dt.Rows[0][0]);
                    }
                }

            }
            return Count;
        }
        public string GetNextTrueRoleAfterLoggedInRole(List<ApprovalAuthorityList> roles, string loggedInRole)
        {
            int loggedInRoleIndex = roles.FindIndex(role => role.Role.Equals(loggedInRole, StringComparison.OrdinalIgnoreCase));

            // If loggedInRole is not found or it's the last element, return null or appropriate value
            if (loggedInRoleIndex == -1 || loggedInRoleIndex >= roles.Count - 1)
            {
                return null; // or some default value
            }

            // Iterate from the index after the loggedInRole
            for (int i = loggedInRoleIndex + 1; i < roles.Count; i++)
            {
                if (roles[i].RoleVal)
                {
                    return roles[i].Role;
                }
            }

            // If no role with RoleVal = true is found
            return null; // or some default value
        }


        public List<GET_DAS_DD_FilterDAS> DasApprovedOrReject(List<ApprovedOrRejectForWeb> approvedOrRejectForWeb, string userId)
        {
            List<GET_DAS_DD_FilterDAS> dasList = new List<GET_DAS_DD_FilterDAS>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                int ProjectStatusId = 0;
                string _sp = "ApprovedOrReject_DAS_SP_ForWEB";
                SqlCommand cmd = new SqlCommand(_sp, con);
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;

                foreach (var item in approvedOrRejectForWeb)
                {
                    cmd.Parameters.AddWithValue("@DasId", item.DasId);
                    cmd.Parameters.AddWithValue("@EmpId", item.EmpId);

                    var policies = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ApprovalAuthority);
                    var vendorQuotaionPolicies = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.VendorQuotationPolicy);
                    var ConsentFormPolicies = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ConsentFormPolicy);
                    var lastRole = AcknowledgementDoctorRefusalComponent.GetLastTrueRole(policies.Settings);

                    var responsiblePerson = getRole(ConsentFormPolicies.Settings);
                    var IsMatch = ProjectComponent.IsRoleMatch(policies.Settings);
                    if (item.IsApproved)
                    {
                        if (lastRole == item.CreaterRole)
                        {
                            ProjectStatusId = (int)enProjectStatus.Approved;
                            bool emailDAS1 = new EmailComponent(_configuration).SendEmail(item.EmpId, userId, 1, item.DasId, "Dascreationandapproval", (int)enEmail_Notifications.DASApprovalByFinalAuthority, item.EmpId);
                            bool emailUploadConsentDAS = new EmailComponent(_configuration).SendEmail(item.EmpId, userId, 1, item.DasId, "Dascreationandapproval", (int)enEmail_Notifications.RequestToUploadConsent, item.EmpId);
                            bool emailUploadPORDAS = new EmailComponent(_configuration).SendEmail(item.EmpId, userId, 1, item.DasId, "Dascreationandapproval", (int)enEmail_Notifications.RequestUploadedPOR, item.EmpId);
                        }
                        else
                        {
                            var nextTrueRole = GetNextTrueRoleAfterLoggedInRole(IsMatch, item.CreaterRole);
                            if (nextTrueRole != null)
                            {
                                var roleForStatus = nextTrueRole; // Now using the next true role (BUH)
                                ProjectStatusId = ProjectComponent.GetProjectStatusIdByPolicy(roleForStatus.ToLower());
                            }
                            else if (IsMatch != null && IsMatch.Any(role => role.RoleVal == true))
                            {
                                var roleForStatus = IsMatch.FirstOrDefault(x => x.RoleVal == true)?.Role;
                                ProjectStatusId = ProjectComponent.GetProjectStatusIdByPolicy(roleForStatus.ToLower());
                            }
                            if (ProjectStatusId == (int)enProjectStatus.PendingAtPM || ProjectStatusId == (int)enProjectStatus.PendingAtBUH || ProjectStatusId == (int)enProjectStatus.PendingAtTH || ProjectStatusId == (int)enProjectStatus.PendingAtTD)
                            {
                                bool emailSentFellowApprover = new EmailComponent(_configuration).SendEmail(item.EmpId, userId, 1, item.DasId, "Dascreationandapproval", (int)enEmail_Notifications.DASCreationPMOrHigherAuthority, item.EmpId);
                            }
                            var VendorPolicy = GetRoleAndEmployeeCodesFromPolicy(vendorQuotaionPolicies.Settings);
                            //if (nextTrueRole == VendorPolicy.Role) {
                                foreach (var employeeCode in VendorPolicy.EmployeeCodes)
                                {
                                    int EmployeeCode = GetEmployeeId(employeeCode);
                                    bool emailDAS1 = new EmailComponent(_configuration).SendEmail(item.EmpId, userId, 1, item.DasId, "Dascreationandapproval", (int)enEmail_Notifications.QuotationUpload, EmployeeCode);
                                }
                            //}
                        }
                    }
                    else
                    {
                        ProjectStatusId = RejectDASStatusByRole(item.CreaterRole);
                        if (ProjectStatusId == (int)enProjectStatus.RejectByPM)
                        {
                            ProjectComponent.EntryLogs(item.DasId, item.EmpId, ProjectStatusId, item.CreaterRole);
                            var nextTrueRole = GetNextTrueRoleAfterLoggedInRole(IsMatch, item.CreaterRole);
                            ProjectStatusId = ProjectComponent.GetProjectStatusIdByPolicy(nextTrueRole.ToLower());
                        }
                        if (ProjectStatusId == (int)enProjectStatus.RejectByPM || ProjectStatusId == (int)enProjectStatus.RejectByBUH || ProjectStatusId == (int)enProjectStatus.RejectByTH || ProjectStatusId == (int)enProjectStatus.RejectByTH ) {
                            int projectId = GetProjectId(item.DasId);
                            
                            bool emailDAS = new EmailComponent(_configuration).SendEmail(item.EmpId, userId, 1, item.DasId, "Dascreationandapproval", (int)enEmail_Notifications.DASRejectHO, item.EmpId);
                            bool emailDAS1 = new EmailComponent(_configuration).SendEmail(item.EmpId, userId, 1, projectId, "Dascreationandapproval", (int)enEmail_Notifications.ProjectRejectHO,item.EmpId);
                        }
                        if (ProjectStatusId == (int)enProjectStatus.RejectBySM || ProjectStatusId == (int)enProjectStatus.RejectByDSM)
                        {
                            bool emailDAS = new EmailComponent(_configuration).SendEmail(item.EmpId, userId, 1, item.DasId, "Dascreationandapproval", (int)enEmail_Notifications.DASRejectFF, item.EmpId);
                        }
                        
                    }

                    cmd.Parameters.AddWithValue("@ProjectStatus", ProjectStatusId);
                    cmd.Parameters.AddWithValue("@EmpRole", item.CreaterRole);
                    cmd.Parameters.AddWithValue("@EntryDate", DateTime.Now.ToLocalTime());

                    con.Open();
                    int id = Convert.ToInt32(cmd.ExecuteScalar());
                    ProjectComponent.EntryLogs(item.DasId, item.EmpId, ProjectStatusId, item.CreaterRole);

                }
                dasList = GetFilterationDAS(approvedOrRejectForWeb[0].enDASFilter, approvedOrRejectForWeb[0].CreaterRole);

            }
            return dasList;
        }

        public string getRole(string roleJson)
        {
            try
            {
                var jsonObject = JObject.Parse(roleJson);
                return jsonObject["Role"].ToString();
            }
            catch (JsonException)
            {
                return "false";
            }
        }
        public static PolicyInfo GetRoleAndEmployeeCodesFromPolicy(string jsonString)
        {
            var jsonObject = JObject.Parse(jsonString);

            // Extract Role
            string role = jsonObject["Role"].ToString();

            // Extract Employee Codes
            var employeeCodes = new List<string>();
            foreach (var employee in jsonObject["Employees"])
            {
                string employeeCode = employee["EmployeeCode"].ToString();
                employeeCodes.Add(employeeCode);
            }

            // Return the result as a PolicyInfo object
            return new PolicyInfo
            {
                Role = role,
                EmployeeCodes = employeeCodes
            };
        }
        public static int GetEmployeeId(string Code)
        {
            int EmpId = 0;
            string connectionString = _configuration.GetConnectionString("connectionString");
            string query = "SELECT _emp.EmpId FROM TblEmployee AS _emp WHERE _emp.EmpCode = @EmpCode AND Active = 1";
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                NpgsqlCommand cmd = new NpgsqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@EmpCode", Code);
                connection.Open();
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        EmpId = reader.GetInt32(reader.GetOrdinal("EmpId"));
                    }
                }
            }
            return EmpId;
        }

        public List<GET_DAS_DD_UserWise> DasUserWiseApprovedOrReject(DD_DAS_Filters_ApprovedOrReject dD_DAS_Filters_ApprovedOrReject,string UserRole)
        {
            bool isAllowedToViewRejected = true;
            isAllowedToViewRejected = new ProjectComponent(_configuration).IsAllowedToViewRejectedProjects(UserRole);

            UnderPerformingDASComponent under = new UnderPerformingDASComponent(_configuration);
            List<GET_DAS_DD_UserWise> dasList = new List<GET_DAS_DD_UserWise>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string ProjectStatusIds = "";
                string _sp = "Get_UserWiseDAS_SP_ForWEB";
                SqlCommand cmd = new SqlCommand(_sp, con);
                cmd.CommandTimeout = 0;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpId", dD_DAS_Filters_ApprovedOrReject.EmpId);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            GET_DAS_DD_UserWise das = new GET_DAS_DD_UserWise();
                            das.DASID = reader.TryGetValue<int>("DASId");
                            das.DASCode = reader.TryGetValue<string>("DASCode");
                            das.CreatedOn = reader.TryGetValue<DateTime>("CreatedOn");
                            das.CreatedBy = reader.TryGetValue<string>("CreatedBy");

                            //das.TeamShare = reader.IsDBNull(reader.GetOrdinal("TeamShare")) ? "" : reader["TeamShare"].ToString()!;                            
                            das.CreaterEmployeeStatus = reader.TryGetValue<string>("CreaterEmployeeStatus");
                            int approvalStatusValue = (int)reader["ApprovalStatus"];
                            das.ApprovalStatus = ((enProjectStatus)approvalStatusValue).ToString();

                            das.CreatedRole = reader.TryGetValue<string>("CreatedRole");
                            das.Territory = reader.TryGetValue<string>("Territory");
                            das.Team = reader.TryGetValue<string>("Team");
                            das.Doctor = reader.TryGetValue<string>("Doctor");
                            das.DoctorId = reader.TryGetValue<string>("DoctorId");
                            das.City = reader.TryGetValue<string>("City");
                            das.AcademicService = reader.TryGetValue<string>("AcademicService");
                            das.NoOfInstallement = reader.TryGetValue<int>("NoOfInstallement");
                            das.MonthlyInstallments = reader.TryGetValue<decimal>("MonthlyInstallments");
                            das.DASDuration = reader.TryGetValue<int>("DASDuration");
                            das.Honorarium = reader.TryGetValue<decimal>("Honorarium");


                            das.TerritoryId = reader.TryGetValue<string>("TerritoryId");
                            das.TeamId = reader.TryGetValue<string>("TeamId");
                            das.products = new List<Products>();
                            das.ProductSales = new List<ProductSales>();
                            das.LastApprovedBy = reader.TryGetValue<string>("LastApprovedBy");
                            das.LastApprovedOn = reader.TryGetValue<DateTime>("LastApprovedOn");

                            string productId = reader.TryGetValue<string>("ProductId");
                            Products product = das.products.FirstOrDefault(p => p.ProductId == productId);
                            if (product == null)
                            {
                                product = new Products
                                {
                                    ProductId = reader.TryGetValue<string>("ProductId"),
                                    Product = reader.TryGetValue<string>("Product"),
                                };
                                das.products.Add(product);
                                //das.ProductSales.AddRange(GetUnitsAndRate(product.ProductId));
                            }
                            //das.AvgSalesperMonthMonths = decimal.Round(das.ProductSales.Sum(i => i.Rate) / 6);
                            //das.AvgSales6Months = das.AvgSalesperMonthMonths * 6;
                            if (!dasList.Any(i => i.DASID == das.DASID))
                            {
                                dasList.Add(das);
                            }
                            else if (dasList.Any(i => i.DASID == das.DASID && !i.products.Any(i => i.ProductId == productId)))
                            {
                                dasList.Find(i => i.DASID == das.DASID && !i.products.Any(i => i.ProductId == productId))?.products.AddRange(das.products);
                            }
                        }
                    }
                    reader.Close();
                }
            }
            string ProductIds = string.Empty;
            ProductIds = string.Join(",", dasList.SelectMany(project => project.products)
                .Select(product => product.ProductId).Distinct()
                .Where(id => id != null)
                .ToArray());
            GetUnitsAndRateFromProductIdsWEB(ProductIds);
            foreach (var existingProject in dasList)
            {
                if (existingProject.products != null && existingProject.products.Count > 0)
                {
                    foreach (var products in existingProject.products)
                    {
                        existingProject.ProductSales = GetUnitsAndRateFromProductIdsWEB(products.ProductId);
                        if (existingProject.ProductSales != null)
                        { 
                            existingProject.AvgSalesperMonthMonths = decimal.Round(existingProject.ProductSales.Sum(i => i.Rate) / 6);
                            existingProject.AvgSales6Months = existingProject.AvgSalesperMonthMonths * 6;
                        }

                    }
                }
                existingProject.TeamwiseHonorarium = under.TeamSharePercentage(existingProject.DoctorId);
            }
            if (!string.IsNullOrEmpty(dD_DAS_Filters_ApprovedOrReject.Team) && !dD_DAS_Filters_ApprovedOrReject.Team.Equals("ALL"))
            {
                dasList = dasList.Where(i => i.TeamId == dD_DAS_Filters_ApprovedOrReject.Team).ToList();
            }
            if (!string.IsNullOrEmpty(dD_DAS_Filters_ApprovedOrReject.TerritoryId) && !dD_DAS_Filters_ApprovedOrReject.TerritoryId.Equals("A"))
            {
                dasList = dasList.Where(i => i.TerritoryId == dD_DAS_Filters_ApprovedOrReject.TerritoryId).ToList();
            }
            if (!string.IsNullOrEmpty(dD_DAS_Filters_ApprovedOrReject.CustomerCode))
            {
                dasList = dasList.Where(i => i.DoctorId == dD_DAS_Filters_ApprovedOrReject.CustomerCode).ToList();
            }
            if (!string.IsNullOrEmpty(dD_DAS_Filters_ApprovedOrReject.HonoriumAmount) && !string.IsNullOrEmpty(dD_DAS_Filters_ApprovedOrReject.HonoriumAmountInRs))
            {
                if (dD_DAS_Filters_ApprovedOrReject.HonoriumAmount == ((int)enGreaterLessType.GreaterThan).ToString())
                {
                    dasList = dasList.Where(i => i.Honorarium > Convert.ToDecimal(dD_DAS_Filters_ApprovedOrReject.HonoriumAmountInRs)).ToList();
                }
                else
                {
                    dasList = dasList.Where(i => i.Honorarium < Convert.ToDecimal(dD_DAS_Filters_ApprovedOrReject.HonoriumAmountInRs)).ToList();
                }
            }

            if (dD_DAS_Filters_ApprovedOrReject.ApprovalStatus == "All")
            {
                if (!isAllowedToViewRejected)
                {
                    dasList = dasList.Where(x => x.ApprovalStatus == nameof(enProjectStatus.Approved)).ToList();
                }
                else
                {
                    dasList = dasList;
                }
            }
            else if (dD_DAS_Filters_ApprovedOrReject.ApprovalStatus == "Approved")
            {
                dasList = dasList.Where(x => x.ApprovalStatus == nameof(enProjectStatus.Approved)).ToList();
            }
            else if (dD_DAS_Filters_ApprovedOrReject.ApprovalStatus == "Rejected")
            {
                if (!isAllowedToViewRejected)
                {
                    dasList = new List<GET_DAS_DD_UserWise>();
                }
                else
                {
                    dasList = dasList.Where(x => x.ApprovalStatus == nameof(enProjectStatus.RejectBySM) || x.ApprovalStatus == nameof(enProjectStatus.RejectByBUH) || x.ApprovalStatus == nameof(enProjectStatus.RejectByDSM) || x.ApprovalStatus == nameof(enProjectStatus.RejectByTH) || x.ApprovalStatus == nameof(enProjectStatus.RejectByPM) || x.ApprovalStatus == nameof(enProjectStatus.RejectByTD)).ToList();
                }
            }
            if (dD_DAS_Filters_ApprovedOrReject.ToDate.HasValue && dD_DAS_Filters_ApprovedOrReject.FromDate.HasValue)
            {
                DateTime startOfDay = dD_DAS_Filters_ApprovedOrReject.FromDate.Value.Date;
                DateTime endOfDay = dD_DAS_Filters_ApprovedOrReject.ToDate.Value.Date;

                dasList = dasList.Where(r => r.LastApprovedOn >= startOfDay && r.LastApprovedOn <= endOfDay).ToList();
            }
            return dasList;
        }

        DataTable productDataTableWEB = new DataTable();
        public List<ProductSales> GetUnitsAndRateFromProductIdsWEB(string ProductId)
        {
            List<ProductSales> productList = new List<ProductSales>();
            try
            {
                if (productDataTableWEB == null || productDataTableWEB.Rows.Count == 0)
                {
                    string connectionString = _configuration.GetConnectionString("ConnectionString");

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                        {
                            con.Open();
                        }
                        string GetProductDataSP = "DD_SP_GetRateAndUnitsAsync";

                        using (SqlCommand cmd = new SqlCommand(GetProductDataSP, con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.CommandTimeout = 0;
                            cmd.Parameters.AddWithValue("@ProductIds", ProductId);

                            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                            {
                                if (da != null)
                                {
                                    da.Fill(productDataTableWEB);
                                }
                            }
                        }
                    }
                }

                var query = productDataTableWEB.AsEnumerable()
                    .Where(row => row.Field<string>("3S ProductID") == ProductId)
                    .Select(row => new ProductSales
                    {
                        Units = Convert.ToInt32(row.Field<decimal>("Units")),
                        Rate = Convert.ToInt32(row.Field<decimal>("Rate")),
                        Months = row.Field<int>("Month"),
                        Year = row.Field<int>("Year"),
                        ProductId = row.Field<string>("ProductID"),
                    })
                    .ToList();

                // Add filtered and mapped products to productList
                productList.AddRange(query);
                return productList;
              
            }
            catch (Exception ex)
            {
                _logger.LogInformation($"Exception occurred: {ex.Message}");
                return null;
            }
        }
        public ProductPriceList GetProductPrice(string productId)
        {
            ProductPriceList productData = new ProductPriceList();
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            var month = DateTime.Now.Month;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string GetProductDataSP = "DD_SP_GetProductPrice";

                SqlCommand cmd = new SqlCommand(GetProductDataSP, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProductID", productId);

                using (SqlDataReader GetUserReader = cmd.ExecuteReader())
                {

                    if (GetUserReader.Read())
                    {
                        productData.ProductId = GetUserReader.TryGetValue<string>("ProductID");
                        productData.ProductName = GetUserReader.TryGetValue<string>("Product");

                        switch (month)
                        {
                            case (int)enMonths.Jan:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("JanTP");
                                break;
                            case (int)enMonths.February:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("FebTP");
                                break;
                            case (int)enMonths.March:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("MarTP");
                                break;
                            case (int)enMonths.April:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("AprTP");
                                break;
                            case (int)enMonths.May:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("MayTP");
                                break;
                            case (int)enMonths.June:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("JunTP");
                                break;
                            case (int)enMonths.July:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("JulTP");
                                break;
                            case (int)enMonths.August:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("AugTP");
                                break;
                            case (int)enMonths.September:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("SepTP");
                                break;
                            case (int)enMonths.October:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("OctTP");
                                break;
                            case (int)enMonths.November:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("NovTP");
                                break;
                            case (int)enMonths.December:
                                productData.ProductPrice = GetUserReader.TryGetValue<decimal>("DecTP");
                                break;
                            default:
                                break;
                        }

                    }
                    GetUserReader.Close();
                }
            }
            return productData;
        }

        public List<ProductSales> GetUnitsAndRate(string ProductId)
        {
             List<ProductSales> productList = new List<ProductSales>();
            try
            {
                string connectionString = _configuration.GetConnectionString("ConnectionString");

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string GetProductDataSP = "DD_SP_GetRateAndUnits";

                    using (SqlCommand cmd = new SqlCommand(GetProductDataSP, con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.AddWithValue("@productId", ProductId);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);

                            foreach (DataRow row in dataTable.Rows)
                            {
                                ProductSales productData = new ProductSales
                                {
                                    Units = row.Field<decimal>("Units"),
                                    Rate = row.Field<decimal>("Rate"),
                                    Months = row.Field<int>("Month"),
                                    Year = row.Field<int>("Year"),
                                    ProductId = ProductId
                                };
                                productList.Add(productData);
                            }
                        }
                    }
                }

                return productList;
            }
            catch (Exception ex)
            {

                return productList;
            }
         
        }

        public string getPreviousStatusDAS(int DASId) {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            string _sp = "DAS_SP_GetDASProviousStatus";
            int previousStatus = 0;
            string empName = string.Empty;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(_sp, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@DASId", DASId);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        previousStatus = (int)reader["Status"];
                        empName = reader["Name"].ToString();
                    }
                }
            }
            var status = GetProjectStatusName(previousStatus);
            if (String.IsNullOrEmpty(status)) {
                return string.Empty;
            }
            var result = $"{status} ({empName})";
            return result;
        }
        public string GetProjectStatusName(int statusId)
        {
            if (Enum.IsDefined(typeof(enProjectStatus), statusId))
            {
                enProjectStatus status = (enProjectStatus)statusId;

                return status switch
                {
                    enProjectStatus.PendingAtDSM => "Approved BY DSM",
                    enProjectStatus.PendingAtSM => "Approved BY SM",
                    enProjectStatus.PendingAtPM => "Approved BY PM",
                    enProjectStatus.PendingAtBUH => "Approved BY BUH",
                    enProjectStatus.PendingAtTH => "Approved BY TH",
                    enProjectStatus.PendingAtTD => "Approved BY TD",
                    enProjectStatus.RejectByDSM => "Rejected by DSM",
                    enProjectStatus.RejectBySM => "Rejected by SM",
                    enProjectStatus.RejectByPM => "Rejected by PM",
                    enProjectStatus.RejectByBUH => "Rejected by BUH",
                    enProjectStatus.RejectByTH => "Rejected by TH",
                    enProjectStatus.RejectByTD => "Rejected by TD",
                    enProjectStatus.Approved => "Approved",
                    enProjectStatus.Skip => "Skip",
                    enProjectStatus.Unassigned => "Unassigned",
                    enProjectStatus.Rejected => "Rejected",
                    _ => "Unknown Status"
                };
            }

            return string.Empty;
        }


        public List<string> GetBankNames()
        {
            List<string> bankNames = new List<string>();
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string _sp = "SELECT BankName FROM DAS_DD_BankData";

                NpgsqlCommand cmd = new NpgsqlCommand(_sp, con);

                con.Open();
                NpgsqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string bankName = reader.GetString(reader.GetOrdinal("BankName"));
                    bankNames.Add(bankName);
                }
                reader.Close();
            }
            return bankNames;
        }


        public EDIT_DAS_DD_DAS EditDas(int DasId, [FromBody] EDIT_DAS_DD_DAS editRequest, int EditBy)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            EDIT_DAS_DD_DAS editDas = new EDIT_DAS_DD_DAS();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();
                try
                {
                    string updateProject = "DD_SP_UpdateDAS";

                    SqlCommand cmd = new SqlCommand(updateProject, con, transaction);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@DASId", DasId);
                    cmd.Parameters.AddWithValue("@AcademicSpeciality", editRequest.AcademicSpeciality);
                    cmd.Parameters.AddWithValue("@Honorarium", editRequest.Honorarium);
                    cmd.Parameters.AddWithValue("@MonthlyInstallments", editRequest.MonthlyInstallments);
                    cmd.Parameters.AddWithValue("@PaymentMode", editRequest.PaymentMode);
                    cmd.Parameters.AddWithValue("@Beneficiary", editRequest.Beneficiary);

                    if (editRequest.Beneficiary == enBeneficiary.VendorHeadOffice)
                    {
                        cmd.Parameters.AddWithValue("@Bankname", nValidateValue(editRequest.Bankname, ""));
                        cmd.Parameters.AddWithValue("@IBAN", nValidateValue(editRequest.IBAN, ""));
                        cmd.Parameters.AddWithValue("@TitleofAccount", nValidateValue(editRequest.TitleofAccount, ""));
                    }
                    else
                    {
                        if (editRequest.PaymentMode == (int)enPaymentMode.Online)
                        {
                            cmd.Parameters.AddWithValue("@Bankname", nValidateValue(editRequest.Bankname, ""));
                            cmd.Parameters.AddWithValue("@IBAN", nValidateValue(editRequest.IBAN, ""));
                            cmd.Parameters.AddWithValue("@TitleofAccount", nValidateValue(editRequest.TitleofAccount, ""));
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@TitleofAccount", nValidateValue(editRequest.TitleofAccount, ""));
                            cmd.Parameters.AddWithValue("@Bankname", nValidateValue(editRequest.Bankname, ""));
                            cmd.Parameters.AddWithValue("@IBAN", nValidateValue(editRequest.IBAN, ""));
                        }
                    }

                    if (editRequest.Quotations != null)
                        UpdateQuotations(editRequest.Quotations, DasId, EditBy);

                    cmd.ExecuteNonQuery();

                    transaction.Commit();
                    editRequest.DasId = DasId;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw;
                }
            }
            return editRequest;
        }

        public string nValidateValue(string val , string RetVal)
        {
            if (string.IsNullOrEmpty(val))
            {
                return RetVal;
            }
            return val;
        }
        public bool AcceptRejectDAS(int DasId, int status , int EmpId , string userRole, int projectId)
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            string updateQuery = "ApprovedOrReject_DAS_SP_ForMobile";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(updateQuery, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ProjectStatusId", status);
                cmd.Parameters.AddWithValue("@DASId", DasId);
                cmd.Parameters.AddWithValue("@ProjectId", projectId);
                cmd.Parameters.AddWithValue("@EmpId", EmpId);
                cmd.Parameters.AddWithValue("@EmpRole", userRole);
                cmd.Parameters.AddWithValue("@EntryDate", DateTime.Now.ToLocalTime());


                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                    return true;
                return false;
            }
        }

        public List<Get_ProjectIds> GetProjectIds(int empId, string role, int teamId)
        {
            List<Get_ProjectIds> projectIds = new List<Get_ProjectIds>();
            var userRole = ProjectComponent.GetProjectStatusIdByPolicy(role);
            var nextRole = ProjectComponent.GetNextRole(role);
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string _sp = "SELECT p.projectId, p.ProjectName, p.ProjectDuration, p.TrackingRequest FROM DAS_DD_Project p WHERE p.CreatedBy != @CreatedBy " +
                    "AND ProjectStatusId > @ProjectStatusId AND ProjectStatusId <= @NextRole AND TeamId = @TeamId " +
                    "AND NOT EXISTS (SELECT 1 FROM DAS_DD_DASProject a WHERE a.ProjectId = p.ProjectId)";
                NpgsqlCommand cmd = new NpgsqlCommand(_sp, con);
                cmd.Parameters.AddWithValue("@CreatedBy", empId);
                cmd.Parameters.AddWithValue("@ProjectStatusId", userRole);
                cmd.Parameters.AddWithValue("@NextRole", nextRole);
                cmd.Parameters.AddWithValue("@TeamId", teamId);

                con.Open();
                NpgsqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Get_ProjectIds projectId = new Get_ProjectIds();
                    projectId.ProjectId = reader.GetInt32(reader.GetOrdinal("ProjectId"));
                    projectId.ProjectName = reader.GetString(reader.GetOrdinal("ProjectName"));
                    projectId.Duration = reader.GetInt32(reader.GetOrdinal("ProjectDuration"));
                    projectId.StartTrackingFrom = reader.GetString(reader.GetOrdinal("TrackingRequest"));
                    projectIds.Add(projectId);
                }
                reader.Close();
            }
            return projectIds.OrderByDescending(x => x.ProjectId).ToList();
        }

        public Get_ProjectIds GetDurationByProjectId(int projectId)
        {
            Get_ProjectIds getDuration = new Get_ProjectIds();
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string _sp = "SELECT ProjectDuration, ProjectName, TrackingRequest FROM DAS_DD_Project WHERE ProjectId = @ProjectId";
                NpgsqlCommand cmd = new NpgsqlCommand(_sp, con);
                cmd.Parameters.AddWithValue("@ProjectId", projectId);

                con.Open();
                NpgsqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    getDuration.ProjectId = projectId;
                    getDuration.ProjectName = reader.GetString(reader.GetOrdinal("ProjectName"));
                    getDuration.Duration = reader.GetInt32(reader.GetOrdinal("ProjectDuration"));
                    getDuration.StartTrackingFrom = reader.GetString(reader.GetOrdinal("TrackingRequest"));
                }
                reader.Close();
            }
            return getDuration;
        }


        public List<int> GetEmployeeIdsByTeamAndPolicy(int teamId,string role)
        {
            List<int> empIds = new List<int>();

            try
            {
                string connectionString = _configuration.GetConnectionString("connectionString").ToString();
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("GetEmployees_UploadConsent", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@TeamId", teamId);
                        command.Parameters.AddWithValue("@Role", role);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                if (int.TryParse(reader["EmpId"].ToString(), out int empId))
                                {
                                    empIds.Add(empId);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            return empIds;
        }
    }

    public class DAS_DD_DAS
    {
        public string TerritoryId { get; set; } = string.Empty;
        public string SPO_Name { get; set; } = string.Empty;
        public CustomerDetailForWeb CustomerDetail { get; set; }
        public string AcademicSpeciality { get; set; } = string.Empty;
        public string PlannedExecutionDate { get; set; }
        public decimal Honorarium { get; set; }
        public string HonorariumString { get; set; } = string.Empty;
        public int NoofMonths { get; set; }
        public decimal MonthlyInstallments { get; set; }
        public enBeneficiary Beneficiary { get; set; }
        public int? PaymentMode { get; set; } = null;
        public string Bankname { get; set; } = string.Empty;
        public string IBAN { get; set; } = string.Empty;
        public string TitleofAccount { get; set; } = string.Empty;
        public List<Quotation> Quotations { get; set; }
        public int ProjectId { get; set; }
        public DateTime CreatedOn { get; set; }
        public int DasId { get; set; }
        public int? TeamId { get; set; }
        public int DasStatusId { get; set; }
        public string? TeamName { get; set; }
        public string? TerritoryName { get; set; }
        public string DASCode { get; set; } = string.Empty;
    }

    public class GET_DAS_DD_DAS
    {
        public int DasId { get; set; }
        public string DasCode { get; set; }
        public string TerritoryId { get; set; } = string.Empty;
        public string TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string SPO_Name { get; set; } = string.Empty;
        public CustomerDetail CustomerDetail { get; set; }
        public string AcademicSpeciality { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; }
        public decimal Honorarium { get; set; }
        public string HonorariumString { get; set; }
        public string Beneficiary { get; set; } = string.Empty;
        public string PaymentMode { get; set; }
        public enProjectStatus ProjectStatusId { get; set; }
        public string TitleAccount { get; set; }
        public string BankName { get; set; }
        public string IBAN { get; set; }
        public DateTime StartTrackingFrom { get; set; }
        public DateTime ApprovedOn { get; set; }
        public string Vendorname { get; set; }
        public decimal Amount { get; set; }
        public string AmountString { get; set; }
        public bool IsRecommended { get; set; }
        public string File { get; set; }
        public string FormattedCreatedOn { get; set; }
        public string FormattedStartTrackingFrom { get; set; }
        public string FormattedApprovedOn { get; set; }
        public string ApprovalPendingAt { get; set; }

    }

    public class GET_DAS_DD_DAS_BY_ID
    {
        public int TerritoryId { get; set; }
        public int TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string SPO_Name { get; set; } = string.Empty;
        public CustomerDetail CustomerDetail { get; set; }
        public string AcademicSpeciality { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; }
        public decimal Honorarium { get; set; }
        public string Beneficiary { get; set; } = string.Empty;
        public int PaymentMode { get; set; }
        public enProjectStatus ProjectStatusId { get; set; }
        public int DasId { get; set; }
        public string DasCode { get; set; }
        public int CreatedBy { get; set; }
        public string TerritoryName { get; set; }
        public int ProjectId { get; set; } = 0;
    }


    public class GET_DAS_DD_DAS_Get_Pending
    {
        public int DasId { get; set; }
        public string DasCode { get; set; }
        public string TerritoryId { get; set; } = string.Empty;
        public string TeamId { get; set; } = string.Empty;
        public string TeamName { get; set; } = string.Empty;
        public string SPO_Name { get; set; } = string.Empty;
        public CustomerDetail CustomerDetail { get; set; }
        public string AcademicSpeciality { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; }
        public decimal Honorarium { get; set; }
        public string HonorariumString { get; set; }
        public string Beneficiary { get; set; } = string.Empty;
        public string PaymentMode { get; set; }
        public enProjectStatus ProjectStatusId { get; set; }
        public string TitleAccount { get; set; }
        public string BankName { get; set; }
        public string IBAN { get; set; }
        public DateTime StartTrackingFrom { get; set; }
        public DateTime ApprovedOn { get; set; }
        public List<Quotation> Quotations { get; set; }
        public string FormattedStartTrackingFrom{ get; set; }
        public string FormattedCreatedOn { get; set; }
        public string FormattedApprovedOn { get; set; }
        public int ApprovedCount { get; set; }
        public int PendingCount { get; set; }
        public string PlannedExecutionDate { get; set; }
        public int NoOfMonths { get; set; }
        public int Duration { get; set; }
        public int ProjectStatus { get; set; }
        public int TotalRecords { get; set; }
        public bool CanApproveCurrentDAS { get; set; } = false;
    }

    public class GET_DAS_DD_FilterDAS
    {
        public int DASID { get; set; }
        public int ProjectId { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public decimal TeamShare { get; set; } = 0.0M;
        public string CreaterEmployeeStatus { get; set; }
        public string ApprovalStatus { get; set; }
        public string CreatedRole { get; set; } = string.Empty;
        public string TerritoryName { get; set; } = string.Empty;
        public string Team { get; set; } = string.Empty;
        public string Doctor { get; set; } = string.Empty;
        public string CustomerCode { get; set; } = string.Empty;
        public string City { get; set; }
        public string AcademicService { get; set; } = string.Empty;
        public int NoOfInstallement { get; set; }
        public decimal MonthlyInstallments { get; set; }
        public List<ProductSales> ProductSales { get; set; }
        public int DASDuration { get; set; }
        public List<Products> products { get; set; }
        public decimal Honorarium { get; set; }
        public decimal? AvgSales6Months { get; set; }
        public decimal? AvgSalesperMonthMonths { get; set; }
        public decimal? SalesTargetPerMonth { get; set; } = 0;
        public decimal? SalesExpected { get; set; } = 0;
        public string LastApprovedBy { get; set; }
        public DateTime LastApprovedOn { get; set; }
        public string PreviousStatus { get; set; } = string.Empty;
        public List<TeamwiseHonorarium>? TeamwiseHonorarium { get; set; } = null;
    }

    public class GET_DAS_DD_UserWise
    {
        public int DASID { get; set; }
        public string DASCode { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public string ApprovalStatus { get; set; }
        public string TeamShare { get; set; } = string.Empty;
        public string CreatedRole { get; set; } = string.Empty;
        public string Territory { get; set; } = string.Empty;
        public string CreaterEmployeeStatus { get; set; }
        public string Team { get; set; } = string.Empty;
        public string Doctor { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string City { get; set; }
        public string AcademicService { get; set; } = string.Empty;
        public int NoOfInstallement { get; set; }
        public decimal MonthlyInstallments { get; set; }
        public int DASDuration { get; set; }
        public List<Products> products { get; set; }
        public decimal Honorarium { get; set; }
        public List<ProductSales> ProductSales { get; set; }
        public decimal? AvgSales6Months { get; set; }
        public decimal? AvgSalesperMonthMonths { get; set; }
        public string TeamId { get; set; }
        public string TerritoryId { get; set; }
        public decimal? SalesTargetPerMonth { get; set; } = 0;
        public string LastApprovedBy { get; set; }
        public string PreviousStatus { get; set; } = string.Empty;
        public DateTime LastApprovedOn { get; set; }
        public List<TeamwiseHonorarium>? TeamwiseHonorarium { get; set; } = null;
    }
    public class Quotation
    {
        public int Id { get; set; }
        public string Vendorname { get; set; }
        public decimal Amount { get; set; }
        public string AmountString { get; set; } = string.Empty;
        public bool IsRecommended { get; set; }
        public string File { get; set; }
        public int DasId { get; set; }
        public string LastSavedBy { get; set; }
        public DateTime LastSavedOn { get; set; }
        public string FileUrl { get; set; }

    }
    public class ApprovedOrRejectForWeb
    {
        public int EmpId { get; set; }
        public int DasId { get; set; }
        public bool IsApproved { get; set; }
        public int enDASFilter { get; set; }
        public string CreaterRole { get; set; } = "sm";

    }
    public class ProductSales
    {
        public string ProductId { get; set; }
        public decimal Units { get; set; }
        public decimal Rate { get; set; }
        public int Months { get; set; }
        public int Year { get; set; }
        public decimal? LastSixMnthAvgRate { get; set; }
        public decimal? LastSixMnthAvgUnit { get; set; }
    }
    public class Products
    {
        public string ProductId { get; set; }
        public string Product { get; set; }
    }
    public class BankList
    {
        public string BankName { get; set; }
    }
    public class DD_DAS_Filters_ApprovedOrReject
    {
        public int EmpId { get; set; }
        public string CreaterRole { get; set; } = "sm";
        public string ApprovalStatus { get; set; } = "All";
        public string Team { get; set; } = "All";
        public string TerritoryId { get; set; } = "All";
        public string HonoriumAmount { get; set; } = string.Empty;
        public string HonoriumAmountInRs { get; set; } = string.Empty;
        public DateTime? FromDate { get; set; } = null;
        public DateTime? ToDate { get; set; } = null;
        public string CustomerCode { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string SPO { get; set; } = string.Empty;


    }

    public class EDIT_DAS_DD_DAS
    {
        public int DasId { get; set; }
        public string AcademicSpeciality { get; set; }
        public string PlannedExecutionDate { get; set; }
        public decimal Honorarium { get; set; }
        public decimal MonthlyInstallments { get; set; }
        public enBeneficiary Beneficiary { get; set; }
        public int? PaymentMode { get; set; } = null;
        public string Bankname { get; set; } = string.Empty;
        public string IBAN { get; set; } = string.Empty;
        public string TitleofAccount { get; set; } = string.Empty;
        public List<Quotation> Quotations { get; set; }

    }
    public class Get_ProjectIds
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public int Duration { get; set; }
        public string StartTrackingFrom { get; set; } = DateTime.Now.ToString();
    }

    public class PolicyInfo
    {
        public string Role { get; set; }
        public List<string> EmployeeCodes { get; set; }
    }

    public class UnderperformingResponse
    {
        public int DasId { get; set; }
        public string TerritoryName { get; set; }
        public string CustomerName { get; set; }
    }


}
