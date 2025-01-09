using CRM_V5_API.Controllers.AcknoledgementDoctorRefusal;
using CRM_V5_API.Controllers.DAS;
using CRM_V5_API.Helper;
using CRM_V5_API.Models.ConsentForm;
using CRM_V5_API.Models.DAS;
using CRM_V5_API.Models.Policies;
using CRM_V5_API.Models.VendorQuotations;
using Newtonsoft.Json.Linq;
using Npgsql;
using SoftronicServices;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using static CRM_V5_API.Controllers.Security.SecurityController;
using static CRM_V5_API.Models.AcknowledgementDoctorRefusal.AcknowledgementDoctorRefusalComponent;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace CRM_V5_API.Models.AcknowledgementDoctorRefusal
{
    public class AcknowledgementDoctorRefusalComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);
        private readonly string connectionString;
        private readonly ILogger<AcknowledgementDoctorRefusalController> _logger;

        public AcknowledgementDoctorRefusalComponent(IConfiguration configuration, ILogger<AcknowledgementDoctorRefusalController> logger)
        {
            connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
            _logger = logger;
        }

        public async Task<List<DoctorRefusalResponse>> GetDoctorRefusal(DoctorRefusalRequest request, string consentPolicy, string PORpolicy, string teamId = "")
        {
            try
            {
                _logger.LogInformation("get DoctorRefusal Method Start");
                List<DoctorRefusalResponse> DoctorRefusalList = new List<DoctorRefusalResponse>();

                if (request.enRefusalType == enDAS_DD_DoctorRefusal.ProofOfReceipt)
                {
                    DoctorRefusalList = await GetDoctorRefusalsProofOfReceipt(request.enRefusalTypeStatus, request.UserId, request.Role, PORpolicy, teamId);
                }
                else if (request.enRefusalType == enDAS_DD_DoctorRefusal.DoctorConsent)
                {
                    DoctorRefusalList = await GetDoctorRefusalsConsent(request.enRefusalTypeStatus, request.UserId, request.Role, consentPolicy, teamId);
                }
                _logger.LogInformation("get DoctorRefusal Method End");
                return DoctorRefusalList;
            }
            catch (Exception ex)
            {
                _logger.LogError("unable to return list reason: " + ex.Message);
                return null;
            }
        }
        private async Task<List<DoctorRefusalResponse>> GetDoctorRefusalsConsent(enDAS_DD_DoctorRefusalStatus enRefusalTypeStatus, int UserId, string role, string policy, string teamId = "")
        {
            try
            {
                List<DoctorRefusalResponse> DoctorRefusalList = new List<DoctorRefusalResponse>();
                var _sp = string.Empty;
                var userId = UserId;
                var employeeData = LoadEmployeeData(role, userId.ToString());

                using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                {
                    if (enRefusalTypeStatus == enDAS_DD_DoctorRefusalStatus.PendingAtMyEnd)
                    {
                        if (DisplayDataToCurrentUser(policy, employeeData))
                        {
                            _sp = "CALL DD_SP_GetDoctorsConsentRefusal(:userId, :teamId)";
                            userId = 0;
                        }
                    }
                    else if (enRefusalTypeStatus == enDAS_DD_DoctorRefusalStatus.Approved)
                    {
                        _sp = "CALL DD_SP_GetApprovedDoctorsConsentRefusal(:userId)";
                        userId = UserId;
                    }
                    if (_sp != string.Empty)
                    {
                        using (NpgsqlCommand cmd = new NpgsqlCommand(_sp, con))
                        {
                            cmd.CommandType = CommandType.Text;
                            if (userId != 0)
                            {
                                cmd.Parameters.AddWithValue("userId", UserId);
                            }
                            if (!string.IsNullOrEmpty(teamId) && userId == 0)
                            {
                                cmd.Parameters.AddWithValue("teamId", teamId);
                            }
                            cmd.CommandTimeout = 0;
                            await con.OpenAsync();
                            await cmd.ExecuteNonQueryAsync();

                            using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync())
                            {
                                while (await reader.ReadAsync())
                                {
                                    DoctorRefusalResponse response = new DoctorRefusalResponse();
                                    response.DASID = (int?)reader["DasId"];
                                    response.DASCode = (string?)reader["DASCode"];
                                    response.DASCreatedby = reader["CreatedBy"].ToString()!;
                                    response.DASApprovedOn = reader["ApprovedOn"] != DBNull.Value ? (DateTime?)reader["ApprovedOn"] : null;
                                    response.Honorarium = reader["Honorarium"].ToString()!;
                                    response.Doctor = reader["CustomerName"].ToString()!;
                                    response.Speciality = reader["CustomerSpeciality"].ToString()!;
                                    response.Brick = reader["Brick"].ToString()!;
                                    response.City = reader["CustomerCity"].ToString()!;
                                    response.ResponsibleIndividualforProofofReceipt = reader["ResponsibleIndividualforProofofReceipt"].ToString()!;
                                    response.CommentsofResponsibleIndividual = reader["Refusal"].ToString()!;
                                    response.Acknowledgedby = reader["Acknowledgedby"].ToString()!;
                                    response.Acknowledgedon = reader["Acknowledgedon"] != DBNull.Value ? (DateTime?)reader["Acknowledgedon"] : null;
                                    DoctorRefusalList.Add(response);
                                }
                            }
                        }
                    }
                }
                return DoctorRefusalList;
            }
            catch (Exception ex)
            {
                _logger.LogError("GetDoctorRefusalsConsent throws error: " + ex.Message);
                return null;
            }
        }

        private async Task<List<DoctorRefusalResponse>> GetDoctorRefusalsProofOfReceipt(enDAS_DD_DoctorRefusalStatus enRefusalTypeStatus, int UserId, string role, string policy, string teamId = "")
        {
            List<DoctorRefusalResponse> DoctorRefusalList = new List<DoctorRefusalResponse>();
            var _sp = string.Empty;
            var userId = UserId;
            var employeeData = LoadEmployeeData(role, userId.ToString());
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                if (enRefusalTypeStatus == enDAS_DD_DoctorRefusalStatus.PendingAtMyEnd)
                {
                    if (DisplayDataToCurrentUser(policy, employeeData))
                    {
                        _sp = "CALL DD_SP_GetDoctorsProofOfReceiptRefusal(:userId, :teamId)";
                        userId = 0;
                    }
                }
                else if (enRefusalTypeStatus == enDAS_DD_DoctorRefusalStatus.Approved)
                {
                    _sp = "CALL DD_SP_GetApprovedDoctorsProofOfRecepitRefusal(:userId)";
                    userId = UserId;
                }
                if (_sp != string.Empty)
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand(_sp, con))
                    {
                        await con.OpenAsync();
                        cmd.CommandType = CommandType.Text;
                        if (userId != 0)
                        {
                            cmd.Parameters.AddWithValue("userId", UserId);
                        }
                        if (!string.IsNullOrEmpty(teamId) && userId == 0)
                        {
                            cmd.Parameters.AddWithValue("teamId", teamId);
                        }
                        await cmd.ExecuteNonQueryAsync();

                        using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                DoctorRefusalResponse response = new DoctorRefusalResponse();
                                response.DASID = (int?)reader["DasId"];
                                response.DASCode = (string?)reader["DASCode"];
                                response.DASCreatedby = reader["CreatedBy"].ToString()!;
                                response.DASApprovedOn = (DateTime)reader["ApprovedOn"];
                                response.Honorarium = reader["Honorarium"].ToString()!;
                                response.Doctor = reader["CustomerName"].ToString()!;
                                response.Speciality = reader["CustomerSpeciality"].ToString()!;
                                response.Brick = reader["Brick"].ToString()!;
                                response.City = reader["CustomerCity"].ToString()!;
                                response.ResponsibleIndividualforProofofReceipt = reader["ResponsibleIndividualforProofofReceipt"].ToString()!;
                                response.CommentsofResponsibleIndividual = reader["Refusal"].ToString()!;
                                response.Acknowledgedby = reader["Acknowledgedby"].ToString()!;
                                response.Acknowledgedon = reader["Acknowledgedon"] != DBNull.Value ? (DateTime?)reader["Acknowledgedon"] : null;
                                response.isMultiple = reader["IsMultiple"] != DBNull.Value ? (bool?)reader["IsMultiple"] : false;
                                DoctorRefusalList.Add(response);
                            }
                        }
                    }
                }
            }
            return DoctorRefusalList;
        }


        public async Task<bool> UpdateProofOfReceiptAcknowlegement(List<DoctorRefusalUpdateRequest> request)
        {
            try
            {
                _logger.LogInformation("UpdateProofOfReceiptAcknowlegement Method Start");
                DateTime localDateTime = DateTime.Now.ToLocalTime();
                foreach (var item in request)
                {
                    using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                    {
                        string _sp = "CALL DAS_SP_UpdateAcknowledgementProofOfReceiptPolicy(:AcknowledgedOn, :AcknowledgedBy, :IsAckowledge, :DASId)";
                        await con.OpenAsync();
                        using (NpgsqlCommand cmd = new NpgsqlCommand(_sp, con))
                        {
                            cmd.CommandType = CommandType.Text;

                            cmd.Parameters.AddWithValue("AcknowledgedOn", localDateTime);
                            cmd.Parameters.AddWithValue("AcknowledgedBy", item.ApprovedBy);
                            cmd.Parameters.AddWithValue("IsAckowledge", item.isApproved);
                            cmd.Parameters.AddWithValue("DASId", item.DASId);

                            await cmd.ExecuteNonQueryAsync();
                        }
                        con.Close();
                    }
                }
                _logger.LogInformation("UpdateProofOfReceiptAcknowlegement Method End");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError("unable to return list reason: " + ex.Message);
                return false;
            }
        }

        public async Task<bool> UpdateProofOfReceiptAcknowlegementMultiple(List<DoctorRefusalUpdateMultiplePORRequest> request)
        {
            try
            {
                _logger.LogInformation("UpdateProofOfReceiptAcknowlegementMultiple Method Start");
                DateTime localDateTime = DateTime.Now.ToLocalTime();

                foreach (var item in request)
                {
                    using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                    {
                        string _sp = "CALL DAS_SP_UpdateAcknowledgementProofOfReceiptPolicyMultiple(:AcknowledgedOn, :AcknowledgedBy, :IsAckowledge, :DASId, :Id)";
                        await con.OpenAsync();
                        using (NpgsqlCommand cmd = new NpgsqlCommand(_sp, con))
                        {
                            cmd.CommandType = CommandType.Text;

                            cmd.Parameters.AddWithValue("AcknowledgedOn", localDateTime);
                            cmd.Parameters.AddWithValue("AcknowledgedBy", item.ApprovedBy);
                            cmd.Parameters.AddWithValue("IsAckowledge", item.isApproved);
                            cmd.Parameters.AddWithValue("DASId", item.DASId);
                            cmd.Parameters.AddWithValue("Id", item.Id);

                            await cmd.ExecuteNonQueryAsync();
                        }
                        con.Close();
                    }
                }
                _logger.LogInformation("UpdateProofOfReceiptAcknowlegementMultiple Method End");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError("UpdateProofOfReceiptAcknowlegementMultiple exception: " + ex.Message);
                return false;
            }
        }

        public async Task<List<RefusalAcknowledgementNotificationResponse>> UpdateConcentAcknowlegement(List<DoctorRefusalUpdateRequest> request)
        {
            try
            {
                _logger.LogInformation("UpdateConcentAcknowlegement Method Start");
                List<RefusalAcknowledgementNotificationResponse> refusalList = new List<RefusalAcknowledgementNotificationResponse>();
                foreach (var item in request)
                {
                    using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                    {
                        string _sp = "CALL DD_SP_UpdateAcknowledgementDoctorConsent(:AcknowledgedOn, :AcknowledgedBy, :IsAckowledge, :DASId)";
                        await con.OpenAsync();
                        using (NpgsqlCommand cmd = new NpgsqlCommand(_sp, con))
                        {
                            cmd.CommandType = CommandType.Text;

                            cmd.Parameters.AddWithValue("AcknowledgedOn", item.ApprovedOn);
                            cmd.Parameters.AddWithValue("AcknowledgedBy", item.ApprovedBy);
                            cmd.Parameters.AddWithValue("IsAckowledge", item.isApproved);
                            cmd.Parameters.AddWithValue("DASId", item.DASId);

                            await cmd.ExecuteNonQueryAsync();
                        }
                        con.Close();
                        RefusalAcknowledgementNotificationResponse response = new RefusalAcknowledgementNotificationResponse();
                        response.DASId = item.DASId;
                        response.ApprovedBy = item.ApprovedBy;
                        refusalList.Add(response);
                    }
                }
                _logger.LogInformation("UpdateConcentAcknowlegement Method End");

                return refusalList;
            }
            catch (Exception ex)
            {
                _logger.LogError("unable to return list reason: " + ex.Message);
                return null;
            }
        }

        public async Task<List<ClosingApprovedDASResponse>> GetClosingDAS(ClosingApprovedDASFilterModel request, string teamId = "")
        {
            try
            {
                _logger.LogInformation("get Closing DAS Method Start");
                List<ClosingApprovedDASResponse> ClosingDASList = new List<ClosingApprovedDASResponse>();
                var _sp = "CALL DD_SP_GetClosingDAS(:TeamId)";
                using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand(_sp, con))
                    {
                        con.Open();
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandTimeout = 0;
                        if (!string.IsNullOrEmpty(teamId))
                        {
                            cmd.Parameters.AddWithValue("TeamId", teamId);
                        }
                        using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                ClosingApprovedDASResponse response = new ClosingApprovedDASResponse();
                                response.DASId = (int)reader["DASId"];
                                response.DASCode = reader["DASCode"].ToString()!;
                                response.CreatedBy = reader["CreatedBy"].ToString()!;
                                response.CreatedOn = reader["CreatedOn"] != DBNull.Value ? (DateTime)reader["CreatedOn"] : null;
                                response.CreatorsEmployeeStatus = reader["Active"].ToString()!;
                                response.CreatorsRole = reader["UserRole"].ToString()!;
                                response.Team = reader["TeamName"].ToString()!;
                                response.Doctor = reader["CustomerName"].ToString()!;
                                response.City = reader["CustomerCity"].ToString()!;
                                response.ActivityItem = reader["AcademicSpeciality"].ToString()!;
                                response.HonorariumAmount = (decimal)reader["Honorarium"];
                                response.ProductSales = reader["TotalSalesAchieved"] != DBNull.Value ? (decimal)reader["TotalSalesAchieved"] : 0;
                                response.Salestarget = reader["Salestarget"] != DBNull.Value ? (decimal)reader["Salestarget"] : 0;
                                response.DASDuration = reader["DsDuration"].ToString()!;
                                response.DurationPassed = reader["DurationPassed"].ToString()!;
                                response.TrackingStartedFrom = reader["TrackingRequest"] != DBNull.Value ? reader["TrackingRequest"].ToString()! : string.Empty;
                                response.LastApprovedBy = reader["ApprovedBy"].ToString()!;
                                response.LastApprovedOn = reader["ApprovedOn"] != DBNull.Value ? (DateTime)reader["ApprovedOn"] : null;
                                response.ClosedBy = reader["ClosedBy"].ToString()!;
                                response.ClosedOn = reader["ClosedOn"] != DBNull.Value ? (DateTime)reader["ClosedOn"] : null;
                                response.ReasonforClosing = reader["ClosingReason"].ToString()!;
                                response.isClosed = reader["IsDASClosed"] != DBNull.Value ? (bool)reader["IsDASClosed"] : false;
                                response.Territory = reader["Territory"].ToString()!;
                                response.CustomerCode = reader["CustomerCode"].ToString()!;
                                response.Brick = reader["Bricks"].ToString()!;
                                response.Products = reader["ProductNames"].ToString()!;
                                ClosingDASList.Add(response);
                            }
                        }
                    }
                }
                if (request.closingFilter == enDAS_DD_ClosingDAS.RunningDAS)
                {
                    ClosingDASList = ClosingDASList.Where(x => !x.isClosed).ToList();
                }
                else if (request.closingFilter == enDAS_DD_ClosingDAS.DASClosedAfterApproval)
                {
                    ClosingDASList = ClosingDASList.Where(x => x.isClosed).ToList();
                }

                ClosingDASList = FilteredResponseList(ClosingDASList, request);
                _logger.LogInformation("get Closing DAS Method End");
                return ClosingDASList;
            }
            catch (Exception ex)
            {
                _logger.LogError("unable to return list reason: " + ex.Message);
                return null;
            }
        }

        public async Task<bool> UpdateClosingDAS(List<UpdateClosingApprovedDASRequest> request)
        {
            try
            {
                DateTime localDateTime = DateTime.Now.ToLocalTime();
                _logger.LogInformation("UpdateClosingDAS Method Start");
                foreach (var item in request)
                {
                    using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                    {
                        string _sp = "CALL DAS_SP_UpdateClosingDAS(:IsDASClosed, :ClosingReason, :ClosedOn, :ClosedBy, :DASId)";
                        await con.OpenAsync();
                        using (NpgsqlCommand cmd = new NpgsqlCommand(_sp, con))
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.Parameters.AddWithValue("IsDASClosed", item.closeDas);
                            cmd.Parameters.AddWithValue("ClosingReason", item.closingReason);
                            cmd.Parameters.AddWithValue("ClosedOn", localDateTime);
                            cmd.Parameters.AddWithValue("ClosedBy", item.closedBy);
                            cmd.Parameters.AddWithValue("DASId", item.dasId);

                            await cmd.ExecuteNonQueryAsync();
                        }
                        con.Close();
                    }
                }
                _logger.LogInformation("UpdateClosingDAS Method End");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError("unable to return list reason: " + ex.Message);
                return false;
            }
        }


        private List<ClosingApprovedDASResponse> FilteredResponseList(List<ClosingApprovedDASResponse> responses, ClosingApprovedDASFilterModel filter) {
            var query = responses.AsQueryable();
            if (filter.DasId > 0)
            {
                query = query.Where(r => r.DASId == filter.DasId);
            }
            if (!string.IsNullOrEmpty(filter.Team))
            {
                query = query.Where(r => r.Team == filter.Team);
            }
            if (!string.IsNullOrEmpty(filter.Territory))
            {
                query = query.Where(r => r.Territory == filter.Territory);
            }
            if (!string.IsNullOrEmpty(filter.Customer))
            {
                query = query.Where(r => r.Doctor == filter.Customer);
            }
            if (!string.IsNullOrEmpty(filter.CustomerCode))
            {
                query = query.Where(r => r.CustomerCode == filter.CustomerCode);
            }
            if (filter.Amount.HasValue)
            {
                if (filter.HonorariumAmount == ((int)HonorariumAmount.Greater_than).ToString()) { 
                    query = query.Where(r => r.HonorariumAmount >= filter.Amount.Value);
                }
                else if (filter.HonorariumAmount == ((int)HonorariumAmount.Less_than).ToString())
                {
                    query = query.Where(r => r.HonorariumAmount <= filter.Amount.Value);
                }
            }
            if (filter.StartDate.HasValue && filter.EndDate.HasValue)
            {
                query = query.Where(r => r.CreatedOn.HasValue && (r.CreatedOn.Value >= filter.StartDate.Value && r.CreatedOn.Value <= filter.EndDate.Value));
            }

            return query.ToList();
        }

        public async Task<List<DASVerificationResponse>> GetDASVerificationListing(DASVerificationFilterModel request, string policies, string teamId = "")
        {
            try
            {
                _logger.LogInformation("get DAS Verification Method Start");
                List<DASVerificationResponse> DASList = new List<DASVerificationResponse>();
                string lastRoleToApprove = GetLastTrueRole(policies);

                var _sp = "CALL DD_SP_DASVerificationListing(:LastRole, :TeamId)";
                using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand(_sp, con))
                    {
                        await con.OpenAsync();
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("LastRole", lastRoleToApprove);

                        if (!string.IsNullOrEmpty(teamId))
                        {
                            cmd.Parameters.AddWithValue("TeamId", teamId);
                        }

                        using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                DASVerificationResponse response = new DASVerificationResponse();
                                response.DASID = reader["DASId"].ToString();
                                response.DASCode = reader["DASCode"].ToString();
                                response.IsDasClosed = reader["IsDasClosed"] != DBNull.Value ? (bool)reader["IsDasClosed"] : false;
                                response.CreatedBy = reader["CreatedBy"].ToString();
                                response.CreationDate = reader["CreatedOn"] != DBNull.Value ? (DateTime?)reader["CreatedOn"] : null;
                                response.Doctor = reader["CustomerName"].ToString();
                                response.City = reader["CustomerCity"].ToString();
                                response.Brick = reader["Brick"].ToString();
                                response.AcademicService = reader["AcademicSpeciality"].ToString();
                                response.HonorariumRs = (decimal)reader["Honorarium"];
                                response.Team = reader["Team"].ToString();
                                response.TeamId = (int)reader["TeamId"];
                                response.SPO = reader["SPO"].ToString();
                                response.DSM = reader["DSM"].ToString();
                                response.SM = reader["SM"].ToString();
                                response.BUH = reader["BUH"].ToString();
                                response.TeamHead = reader["TeamHead"].ToString();
                                response.TeamDirector = reader["TeamDirector"].ToString();
                                response.ProofofReceipt = reader["UploadConsent"].ToString();
                                response.ProofofReceiptuploadedby = reader["uploadedBy"].ToString();
                                response.ProofofReceiptuploadedon = reader["UploadedOn"] != DBNull.Value ? (DateTime?)reader["UploadedOn"] : null;
                                response.DigitalSignature = reader["digitalSignature"].ToString();
                                response.VerificationDoneby = reader["VerificationDoneby"].ToString();
                                response.VerificationDoneon = reader["VerificationDoneon"] != DBNull.Value ? (DateTime?)reader["VerificationDoneon"] : null;
                                response.VerficationOutcome = reader["VerficationOutcome"].ToString();
                                response.VerfierRemark = reader["VerfierRemark"].ToString();
                                response.NotToBeVerified = reader["NotToBeVerified"] != DBNull.Value ? (bool)reader["NotToBeVerified"] : false;
                                response.DASApprovedOn = reader["DasApprovedDate"] != DBNull.Value ? (DateTime?)reader["DasApprovedDate"] : null;
                                response.UploadConsentCount = (int)reader["UploadConsentCount"];

                                DASList.Add(response);
                            }
                        }
                    }
                }

                foreach (var verificationItems in DASList)
                {
                    if (!string.IsNullOrEmpty(verificationItems.DigitalSignature))
                    {
                        verificationItems.DigitalSignature = FileHelper.ImageToBase64(verificationItems.DigitalSignature);
                    }
                }

                if (request.verification == enDAS_DD_DASVerification.Verified)
                {
                    DASList = DASList.Where(x => !x.NotToBeVerified && !string.IsNullOrEmpty(x.VerficationOutcome) && !x.IsDasClosed.Value).ToList();
                }
                else if (request.verification == enDAS_DD_DASVerification.Unverified)
                {
                    DASList = DASList.Where(x => !x.NotToBeVerified && string.IsNullOrEmpty(x.VerficationOutcome) && !x.IsDasClosed.Value).ToList();
                }
                else if (request.verification == enDAS_DD_DASVerification.VerificationNotRequired)
                {
                    DASList = DASList.Where(x => x.NotToBeVerified && string.IsNullOrEmpty(x.VerficationOutcome) && !x.IsDasClosed.Value).ToList();
                }

                DASList = FilteredResponse(DASList, request);
                _logger.LogInformation("get DAS Verification Method End");
                return DASList;
            }
            catch (Exception ex)
            {
                _logger.LogError("unable to return list reason: " + ex.Message);
                return null;
            }
        }

        public async Task<bool> GetDASVerificationSummaryJob()
        {
            string query = "CALL DD_SP_JobDasVerificationSummary()";

            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, connection))
                {
                    cmd.CommandType = CommandType.Text;
                    try
                    {
                        await connection.OpenAsync();
                        await cmd.ExecuteNonQueryAsync();
                        return true;
                    }
                    catch (PostgresException ex)
                    {
                        Console.WriteLine($"Postgres Error: {ex.Message}");
                        return false;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                        return false;
                    }
                }
            }
        }

        public static string GetLastTrueRole(string json)
        {
            JObject settingsObject = JObject.Parse(json);
            JArray rolesArray = (JArray)settingsObject["Role"];

            string lastTrueRole = null;

            foreach (var role in rolesArray)
            {
                if (role["RoleVal"] != null && (bool)role["RoleVal"])
                {
                    lastTrueRole = role["Role"].ToString();
                }
            }

            return lastTrueRole;
        }
        private List<DASVerificationResponse> FilteredResponse(List<DASVerificationResponse> responses, DASVerificationFilterModel filter) {
            var query = responses.AsQueryable();

            if (!string.IsNullOrEmpty(filter.Team) && filter.Team != "null")
            {
                query = query.Where(r => r.TeamId == Convert.ToInt16(filter.Team));
            }
            if (filter.To.HasValue && filter.From.HasValue)
            {
                DateTime startOfDay = filter.From.Value.Date;
                DateTime endOfDay = filter.To.Value.Date.AddDays(1).AddTicks(-1);

                query = query.Where(r => r.DASApprovedOn.HasValue
                                    && r.DASApprovedOn.Value >= startOfDay
                                    && r.DASApprovedOn.Value <= endOfDay);
                //query = query.Where(r => r.DASApprovedOn.HasValue && (r.DASApprovedOn.Value >= filter.From.Value && r.DASApprovedOn.Value <= filter.To.Value));
            }
            
            return query.ToList();
        }
        public async Task<bool> UpdateDASVerification(List<DASVerificationUpdateRequest> request)
        {
            try
            {
                _logger.LogInformation("UpdateDASVerification Method Start");
                foreach (var item in request)
                {
                    using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                    {
                        DateTime localDateTime = DateTime.Now.ToLocalTime();
                        string _sp = "CALL DD_SP_UpdateDASVerification(:VerificationDoneby, :VerificationDoneon, :NotToBeVerified, :VerfierRemark, :VerficationOutcome, :DASId)";

                        await con.OpenAsync();

                        using (NpgsqlCommand cmd = new NpgsqlCommand(_sp, con))
                        {
                            cmd.CommandType = CommandType.Text;

                            cmd.Parameters.AddWithValue("VerificationDoneby", item.VerificationDoneby);
                            cmd.Parameters.AddWithValue("VerificationDoneon", localDateTime);
                            cmd.Parameters.AddWithValue("NotToBeVerified", item.NotToBeVerified);
                            cmd.Parameters.AddWithValue("VerfierRemark", item.VerfierRemark);
                            cmd.Parameters.AddWithValue("VerficationOutcome", item.VerficationOutcome);
                            cmd.Parameters.AddWithValue("DASId", item.DASId);

                            await cmd.ExecuteNonQueryAsync();
                        }
                    }
                }
                _logger.LogInformation("UpdateDASVerification Method End");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError("unable to return list reason: " + ex.Message);
                return false;
            }
        }

        private bool DisplayDataToCurrentUser(string json, Dictionary<string, string> data)
        {
            JObject settingsObject = JObject.Parse(json);

            string employeeType1 = settingsObject["Acknowledgment"]["EmployeeType1"].ToString();
            string employeeValue1 = settingsObject["Acknowledgment"]["EmployeeValue1"].ToString();
            string employeeType2 = settingsObject["Acknowledgment"]["EmployeeType2"].ToString();
            string employeeValue2 = settingsObject["Acknowledgment"]["EmployeeValue2"].ToString();
            bool isRoleMatch = CheckMatch(employeeType1, employeeValue1, data);
            bool isNameMatch = CheckMatch(employeeType2, employeeValue2, data);

            if (isRoleMatch || isNameMatch) { 
                return true;
            }
            return false;
        }

        private bool CheckMatch(string employeeType, string employeeValue, Dictionary<string, string> employeeData)
        {
            return employeeData.TryGetValue(employeeType, out string value) && value == employeeValue;
        }
        private Dictionary<string, string> LoadEmployeeData(string role,string EmpId)
        {

            return new Dictionary<string, string>
        {
            { "Role", role },
            { "Name", EmpId },
            { "Supervisor", role }
        };
        }

        public async Task<List<LastSixMonthsProduct>> GetListOfLastSixMonthsProducts(int DasId)
        {
            _logger.LogInformation("GetListOfLastSixMonthsProducts Method Start");

            List<LastSixMonthsProduct> lastSixMonthsProduct = new List<LastSixMonthsProduct>();
            List<ProductData> products = new List<ProductData>();
            var lastmonths = await GetMonthValues(DasId);
            var _sp = "DD_SP_GetProductDataForLastSixMonths";

            using (var con = new NpgsqlConnection(connectionString))
            {
                await con.OpenAsync();
                using (var cmd = new NpgsqlCommand($"CALL {_sp}(:DASID)", con)) // Call the procedure with :DASID as the placeholder
                {
                    cmd.CommandType = CommandType.Text; // Using text as we're directly calling the procedure

                    // Adding parameter using the correct format for PostgreSQL
                    cmd.Parameters.AddWithValue("DASID", DasId);

                    await cmd.ExecuteNonQueryAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            ProductData model = new ProductData
                            {
                                ProductID = reader["ProductID"].ToString(),
                                FiscalYearFromDate = (DateTime)reader["FiscalYearFromDate"],
                                FiscalYearToDate = (DateTime)reader["FiscalYearToDate"],
                                JanTP = (decimal)reader["JanTP"],
                                FebTP = (decimal)reader["FebTP"],
                                MarTP = (decimal)reader["MarTP"],
                                AprTP = (decimal)reader["AprTP"],
                                MayTP = (decimal)reader["MayTP"],
                                JunTP = (decimal)reader["JunTP"],
                                JulTP = (decimal)reader["JulTP"],
                                AugTP = (decimal)reader["AugTP"],
                                SepTP = (decimal)reader["SepTP"],
                                OctTP = (decimal)reader["OctTP"],
                                NovTP = (decimal)reader["NovTP"],
                                DecTP = (decimal)reader["DecTP"]
                            };

                            products.Add(model);
                        }
                    }
                }
            }

            foreach (var monthData in lastmonths)
            {
                decimal sum = products.Sum(p => p.GetSumForMonth(monthData.MonthName));
                LastSixMonthsProduct model = new LastSixMonthsProduct
                {
                    Months = sum
                };
                lastSixMonthsProduct.Add(model);
            }

            return lastSixMonthsProduct;
        }

        private async Task<List<LastSixMonthsData>> GetMonthValues(int DAS_Id)
        {
            List<LastSixMonthsData> result = new List<LastSixMonthsData>();

            using (var connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();
                using (var command = new NpgsqlCommand("CALL DD_SP_GetLastSixMonthsForDAS(:DAS_Id)", connection)) // Call procedure using CALL
                {
                    command.CommandType = CommandType.Text; // Using text for the procedure call

                    // Adding parameter using the correct format for PostgreSQL
                    command.Parameters.AddWithValue("DAS_Id", DAS_Id);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            LastSixMonthsData data = new LastSixMonthsData
                            {
                                MonthName = reader["MonthName"].ToString(),
                                Year = reader["Year"] != DBNull.Value ? (int)reader["Year"] : 0
                            };

                            result.Add(data);
                        }
                    }
                }
            }

            return result;
        }

        public async Task<List<DasPORResponse>> GetListOfPORagainstDAS(int DasId, enpendingPORTypes type)
        {
            _logger.LogInformation("GetListOfPORagainstDAS Method Start");
            try
            {
                List<DasPORResponse> model = new List<DasPORResponse>();
                string _sp = type == enpendingPORTypes.SinglePORType
                    ? "DD_SP_GetPORByDASID"
                    : "DD_SP_GetPORByDASIDMultiple";

                using (var con = new NpgsqlConnection(connectionString))
                {
                    await con.OpenAsync();
                    using (var cmd = new NpgsqlCommand($"CALL {_sp}(:DASID)", con)) // Using CALL for PostgreSQL
                    {
                        cmd.CommandType = CommandType.Text;

                        // Adding parameter using the correct format for PostgreSQL
                        cmd.Parameters.AddWithValue("DASID", DasId);

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                DasPORResponse response = new DasPORResponse
                                {
                                    ID = reader["Id"] as int?,
                                    DASID = reader["DasId"] as int?,
                                    DASCode = reader["DASCode"].ToString(),
                                    ResponsibleIndividualforProofofReceipt = reader["ResponsibleIndividualforProofofReceipt"].ToString(),
                                    CommentsofResponsibleIndividual = reader["Refusal"].ToString(),
                                    DigitalSignature = reader["UploadConsent"] != DBNull.Value ? reader["UploadConsent"].ToString() : null
                                };

                                model.Add(response);
                            }
                        }
                    }
                }

                return model;
            }
            catch (Exception ex)
            {
                _logger.LogError($"GetListOfPORagainstDAS exception: {ex.Message}");
                return null;
            }
        }

        #region Models

        public class DoctorRefusalRequest
        {
            public enDAS_DD_DoctorRefusal enRefusalType { get; set; }
            public enDAS_DD_DoctorRefusalStatus enRefusalTypeStatus { get; set; }
            public int UserId { get; set; }
            public string Role { get; set; }
        }
        public class DoctorRefusalUpdateRequest
        {
            public int DASId {  get; set; }
            public bool isApproved { get; set; } = false;
            public DateTime ApprovedOn { get; set; }
            public int ApprovedBy { get; set; }
        }

        public class RefusalAcknowledgementNotificationResponse
        {
            public int DASId { get; set; }
            public int ApprovedBy { get; set; }
        }

        public class DoctorRefusalUpdateMultiplePORRequest
        {
            public int Id { get; set; }
            public int DASId { get; set; }
            public bool isApproved { get; set; } = false;
            public DateTime ApprovedOn { get; set; }
            public int ApprovedBy { get; set; }
        }
        public class DoctorRefusalResponse
        {
            public int? DASID { get; set; } = null;
            public string DASCode { get; set; } = string.Empty;
            public string DASCreatedby { get; set; }
            public DateTime? DASApprovedOn { get; set; }
            public string Honorarium { get; set; }
            public string Doctor { get; set; }
            public string Speciality { get; set; }
            public string Brick { get; set; }
            public string City { get; set; }
            public string ResponsibleIndividualforProofofReceipt { get; set; }
            public string CommentsofResponsibleIndividual { get; set; }
            public string Acknowledgedby { get; set; }
            public DateTime? Acknowledgedon { get; set; }
            public bool? isMultiple { get; set; }
        }
        public class ClosingApprovedDASFilterModel
        {
            public enDAS_DD_ClosingDAS closingFilter { get; set; }
            public int? DasId { get; set; } = 0;
            public string? Team { get; set; } = string.Empty;
            public string? Territory { get; set; } = string.Empty;
            public string? Customer { get; set; } = string.Empty;
            public string? CustomerCode { get; set; } = string.Empty;
            public string? HonorariumAmount { get; set; } = string.Empty;
            public decimal? Amount { get; set; } = 0;
            public DateTime? StartDate { get; set; } = null;
            public DateTime? EndDate { get; set; } = null;

        }
        public class UpdateClosingApprovedDASRequest
        {
            public int dasId { get; set; }
            public bool closeDas { get; set; } = false;
            public string closingReason { get; set; }
            public string closedBy { get; set; }
            public DateTime closedOn { get; set; }
        }
        public class ClosingApprovedDASResponse
        {
            public string DASCode { get; set; }
            public int DASId { get; set; }
            public DateTime? CreatedOn { get; set; }
            public string? CreatedBy { get; set; }
            public string CreatorsEmployeeStatus { get; set; }
            public string CreatorsRole { get; set; }
            public string Team { get; set; }
            public string Doctor { get; set; }
            public string City { get; set; }
            public string Brick { get; set; }
            public string ActivityItem { get; set; }
            public decimal HonorariumAmount { get; set; }
            public decimal ProductSales { get; set; }
            public decimal Salestarget { get; set; }
            public string Products { get; set; }
            public string DASDuration { get; set; }
            public string DurationPassed { get; set; }
            public string? TrackingStartedFrom { get; set; }
            public string? LastApprovedBy { get; set; }
            public DateTime? LastApprovedOn { get; set; }
            public string ReasonforClosing { get; set; }
            public bool isClosed { get; set; } = false;
            public string ClosedBy { get; set; }
            public DateTime? ClosedOn { get; set; }
            public string? Territory { get; set; }
            public string? CustomerCode { get; set;}
        }

        public class DASVerificationFilterModel
        {
            public enDAS_DD_DASVerification verification { get; set; }
            public string? Team { get; set; }
            public DateTime? To { get; set; }
            public DateTime? From { get; set; }
        }

        public class DASVerificationResponse
        {
            public string DASID { get; set; }
            public string DASCode { get; set; } = string.Empty;
            public bool? IsDasClosed { get; set; }
            public DateTime? CreationDate { get; set; }
            public string CreatedBy { get; set; }
            public string Doctor { get; set; }
            public string City { get; set; }
            public string Brick { get; set; }
            public string AcademicService { get; set; }
            public decimal HonorariumRs { get; set; }
            public string Team { get; set; }
            public int TeamId { get; set; }
            public string SPO { get; set; }
            public string DSM { get; set; }
            public string SM { get; set; }
            public string BUH { get; set; }
            public string TeamHead { get; set; }
            public string TeamDirector { get; set; }
            public string ProofofReceipt { get; set; }
            public string ProofofReceiptuploadedby { get; set; }
            public DateTime? ProofofReceiptuploadedon { get; set; }
            public string DigitalSignature { get; set; }
            public string VerificationDoneby { get; set; }
            public DateTime? VerificationDoneon { get; set; }
            public string? VerficationOutcome { get; set; }
            public string? VerfierRemark { get; set; }
            public bool NotToBeVerified { get; set; } = false;
            public DateTime? DASApprovedOn { get; set; }
            public int UploadConsentCount { get; set; } = 0;
        }

        public class DASVerificationUpdateRequest
        {
            public int DASId { get; set; }
            public string VerficationOutcome { get; set; }
            public string VerfierRemark { get; set; }
            public bool NotToBeVerified { get; set; } = false;
            public DateTime VerificationDoneon { get; set; }
            public int VerificationDoneby { get; set; }
        }

        public class LastSixMonthsProduct
        {
            public decimal Months { get; set; }

        }
        public class LastSixMonthsData
        {
            public string MonthName { get; set; }
            public int Year { get; set; }
        }

        public class ProductData
        {
            public string ProductID { get; set; }
            public DateTime FiscalYearFromDate { get; set; }
            public DateTime FiscalYearToDate { get; set; }
            public decimal JanTP { get; set; }
            public decimal FebTP { get; set; }
            public decimal MarTP { get; set; }
            public decimal AprTP { get; set; }
            public decimal MayTP { get; set; }
            public decimal JunTP { get; set; }
            public decimal JulTP { get; set; }
            public decimal AugTP { get; set; }
            public decimal SepTP { get; set; }
            public decimal OctTP { get; set; }
            public decimal NovTP { get; set; }
            public decimal DecTP { get; set; }

            public decimal GetSumForMonth(string month)
            {
                // Use switch case to get the sum for the corresponding month
                return month.ToLower() switch
                {
                    "january" => JanTP,
                    "february" => FebTP,
                    "march" => MarTP,
                    "april" => AprTP,
                    "may" => MayTP,
                    "june" => JunTP,
                    "july" => JulTP,
                    "august" => AugTP,
                    "september" => SepTP,
                    "october" => OctTP,
                    "november" => NovTP,
                    "december" => DecTP,
                    _ => 0 // Default value if month name doesn't match
                };
            }
        }

        public class DasPORResponse
        {
            public int? ID { get; set; } = null;
            public int? DASID { get; set; } = null;
            public string DASCode { get; set; } = string.Empty;
            public string DASCreatedby { get; set; }
            public string Honorarium { get; set; }
            public string Doctor { get; set; }
            public string Speciality { get; set; }
            public string Brick { get; set; }
            public string City { get; set; }
            public string ResponsibleIndividualforProofofReceipt { get; set; }
            public string CommentsofResponsibleIndividual { get; set; }
            public string? DigitalSignature { get; set; } = null;
        }
        #endregion
    }
}
