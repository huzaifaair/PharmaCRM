using CRM_V5_API.Claims;
using CRM_V5_API.Controllers.DAS;
using CRM_V5_API.Models;
using CRM_V5_API.Models.AcknowledgementDoctorRefusal;
using CRM_V5_API.Models.ConsentForm;
using CRM_V5_API.Models.DAS;
using CRM_V5_API.Models.Email;
using CRM_V5_API.Models.Modules.Setup;
using CRM_V5_API.Models.Policies;
using CRM_V5_API.Models.Project;
using CRM_V5_API.NotificationService;
using CRM_V5_API.Service;
using FirebaseAdmin.Messaging;
using Google.Apis.Util;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.Pkcs;
using System.Configuration;
using static CRM_V5_API.Controllers.Security.SecurityController;
using static CRM_V5_API.Models.AcknowledgementDoctorRefusal.AcknowledgementDoctorRefusalComponent;

namespace CRM_V5_API.Controllers.AcknoledgementDoctorRefusal
{
    [Produces("application/json")]
    [Route("api/AcknowledgementDoctorRefusal")]
    public class AcknowledgementDoctorRefusalController : ControllerBase
    {
        public readonly IConfiguration _configuration;
        private readonly ILogger<AcknowledgementDoctorRefusalController> _logger;
        private readonly PrefixHelper _prefixHelper;
        public readonly ITokenService _tokenService;

        public AcknowledgementDoctorRefusalController(IConfiguration configuration, ITokenService tokenService, ILogger<AcknowledgementDoctorRefusalController> logger)
        {
            _configuration = configuration;
            _tokenService = tokenService;
            _logger = logger;
            _prefixHelper = new PrefixHelper(configuration);

        }

        #region PROOF OF RECEIPT && DOCTORS’ CONSENT


        [HttpPost("GetDoctorRefusalListing")]
        public async Task<IActionResult> GetDoctorRefusalListing([FromBody] DoctorRefusalRequest request)
        {

            TeamComponent tc = new TeamComponent(_configuration);
            Utilities utilities = new Utilities(_configuration);

            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)) || request != null)
            {
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string Prefix = Utilities.GetPrefix(clientIP);
                string EntUser = utilities.GetUserid(Prefix);
                string EntUserEmpID = utilities.GetEmployeeId(HttpContext, EntUser);
                var teamlist = tc.GetTeamsByEmpId(EntUserEmpID);
                string concatenatedTeamIDs = string.Join(",", teamlist.Select(team => team.TeamId.ToString()));

                var consentPolicy = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ConsentFormPolicy);
                var PORPolicy = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ProofOfReceptPolicy);
                var result = await new AcknowledgementDoctorRefusalComponent(_configuration, _logger).GetDoctorRefusal(request, consentPolicy.Settings, PORPolicy.Settings, concatenatedTeamIDs);
                var response = new
                {
                    Result = result,
                    Message = result != null ? ConstantMessages.FOUND_RECORD : ConstantMessages.NO_RECORD
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.UNAUTHORIZED_ACCESS);
            }
        }

        [HttpPost("UpdateDoctorRefusalConsent")]
        public async Task<IActionResult> UpdateDoctorRefusalConsent([FromBody] List<DoctorRefusalUpdateRequest> request)
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)) || request != null)
            {
                ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
                DASComponent dasComponent = new DASComponent(_configuration);
                enNotificationLabel templateKey = 0;
                object responseValue = null;
                object redirectionDetails = null;
                
                var result = new AcknowledgementDoctorRefusalComponent(_configuration, _logger).UpdateConcentAcknowlegement(request);
                var consentPolicy = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ConsentFormPolicy);
                NotificationServiceRequest? notificationModel = null;
                string notificationStatus = string.Empty;

                foreach (var item in result.Result)
                {
                    var dasData = dasComponent.GetDAS(item.DASId);
                    var employeeId = item.ApprovedBy;
                    var Name = new NotificationsServices(_configuration).GetNameByEmpId(employeeId);
                    var TeamNames = new NotificationsServices(_configuration).GetNameAndTeamByEmpId(employeeId);
                    var userRole = new NotificationsServices(_configuration).GetUserRole(employeeId);

                    templateKey = enNotificationLabel.ConsentFormRefusalhasbeenAcknowledgment;
                    responseValue = new { NOTIFICATION_LABEL = templateKey.ToString(), DAS_ID = item.DASId, DOCTOR = dasData.CustomerDetail.CustomerName, TERRITORY_NAME = dasData.TerritoryName,  ROLE = userRole.ToUpper(), EMP_NAME = Name, TEAM = TeamNames };
                    redirectionDetails = new { notificationLabel = (int)templateKey, Id = dasData.DasId };                    
                    var responsiblePerson = cfc.getRole(consentPolicy.Settings);
                    
                    var Role = new ProjectComponent(_configuration).getRolesByCharacters(responsiblePerson);
                    var tokenList = new NotificationsServices(_configuration).GetFcmTokenByDesignation(Role);
                    var fcmTokens = tokenList.Select(t => t.FcmToken).ToList();
                    
                    try
                    {
                        foreach (var token in fcmTokens)
                        {
                            _logger.LogInformation("UpdateDoctorRefusalConsent sending Notification to {token} started", token);
                            _logger.LogInformation("UpdateDoctorRefusalConsent Notification details(responseValue): {responseValue}", responseValue ?? "No response value available");
                            _logger.LogInformation("UpdateDoctorRefusalConsent Notification details(redirectionDetails): {redirectionDetails}", redirectionDetails ?? "No redirection details available");

                            Task.Run(() => new NotificationsServices(_configuration).SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails));
                            _logger.LogInformation("UpdateDoctorRefusalConsent sending Notification to {token} ended", token);

                            //notificationModel = await new NotificationsServices(_configuration).SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails);
                        }
                    }
                    catch (Exception ex)
                    {
                        notificationStatus = $"Error sending notification: {ex.Message}";
                        Console.WriteLine(notificationStatus);
                    }
                }

                var response = new
                {
                    Result = result,
                    Message = result != null ? ConstantMessages.UPDATE_SUCCESS : ConstantMessages.UPDATE_FAILURE,
                    NotificationStatus = ConstantMessages.NOTIFICATION_STATUS,
                    NotificationModel = notificationModel
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.UNAUTHORIZED_ACCESS);
            }

        }

        [HttpPost("UpdateDoctorRefusalProofOfReceipt")]
        public IActionResult UpdateDoctorRefusalProofOfReceipt([FromBody] List<DoctorRefusalUpdateRequest> request)
        {

            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)) || request != null)
            {
                var result = new AcknowledgementDoctorRefusalComponent(_configuration, _logger).UpdateProofOfReceiptAcknowlegement(request);
                var response = new
                {
                    Result = result,
                    Message = result != null ? ConstantMessages.UPDATE_SUCCESS : ConstantMessages.UPDATE_FAILURE
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.UNAUTHORIZED_ACCESS);
            }

        }

        [HttpPost("UpdateDoctorRefusalProofOfReceiptMultiplePOR")]
        public IActionResult UpdateDoctorRefusalProofOfReceiptMultiplePOR([FromBody] List<DoctorRefusalUpdateMultiplePORRequest> request)
        {

            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)) || request != null)
            {
                var result = new AcknowledgementDoctorRefusalComponent(_configuration, _logger).UpdateProofOfReceiptAcknowlegementMultiple(request);
                var response = new
                {
                    Result = result,
                    Message = result != null ? ConstantMessages.UPDATE_SUCCESS : ConstantMessages.UPDATE_FAILURE
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.UNAUTHORIZED_ACCESS);
            }

        }

        #endregion

        #region CLOSING APPROVED DAS
        [HttpPost("GetClosingDASListing")]
        public IActionResult GetClosingDASListing([FromBody] ClosingApprovedDASFilterModel request)
        {
            TeamComponent tc = new TeamComponent(_configuration);
            Utilities utilities = new Utilities(_configuration);

            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)) || request != null)
            {
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string Prefix = Utilities.GetPrefix(clientIP);
                string EntUser = utilities.GetUserid(Prefix);
                string EntUserEmpID = utilities.GetEmployeeId(HttpContext, EntUser);
                var teamlist = tc.GetTeamsByEmpId(EntUserEmpID);
                string concatenatedTeamIDs = string.Join(",", teamlist.Select(team => team.TeamId.ToString()));

                var result = new AcknowledgementDoctorRefusalComponent(_configuration, _logger).GetClosingDAS(request, concatenatedTeamIDs);
                var response = new
                {
                    Result = result,
                    Message = result != null ? ConstantMessages.FOUND_RECORD : ConstantMessages.NO_RECORD
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.UNAUTHORIZED_ACCESS);
            }

        }

        [HttpPost("UpdateClosindDAS")]
        public IActionResult UpdateClosindDAS([FromBody] List<UpdateClosingApprovedDASRequest> request)
        {
            EmailComponent email = new EmailComponent(_configuration);

            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)) || request != null)
            {
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

                Utilities Utilities = new Utilities(_configuration);
                string Prefix = Utilities.GetPrefix(clientIP);
                string EntUser = Utilities.GetUserid(Prefix);
                int companyId = Convert.ToInt16(Utilities.GetCompanyId(clientIP));
                int EntUserEmpID = Convert.ToInt16(Utilities.GetEmployeeId(HttpContext, EntUser));

                var result = new AcknowledgementDoctorRefusalComponent(_configuration, _logger).UpdateClosingDAS(request);
                if (result.Result) {
                    foreach (var item in request)
                    {
                        bool emailSent = email.SendEmail(EntUserEmpID, EntUser, companyId, item.dasId, "closingapproveddas", (int)enEmail_Notifications.ClosingApprovedDAS, EntUserEmpID);
                    }
                }
                var response = new
                {
                    Result = result,
                    Message = result != null ? ConstantMessages.UPDATE_SUCCESS : ConstantMessages.UPDATE_FAILURE
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.UNAUTHORIZED_ACCESS);
            }

        }

        #endregion

        #region DAS VERIFICATION FROM DOCTORS
        [HttpPost("GetDASVerificationListing")]
        public IActionResult GetDASVerificationListing([FromBody] DASVerificationFilterModel request)
        {
            TeamComponent tc = new TeamComponent(_configuration);
            Utilities utilities = new Utilities(_configuration);

            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)) || request != null)
            {
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string Prefix = Utilities.GetPrefix(clientIP);
                string EntUser = utilities.GetUserid(Prefix);
                string EntUserEmpID = utilities.GetEmployeeId(HttpContext, EntUser);
                var teamlist = tc.GetTeamsByEmpId(EntUserEmpID);
                string concatenatedTeamIDs = string.Join(",", teamlist.Select(team => team.TeamId.ToString()));

                var policies = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ApprovalAuthority);
                var verificationPolicy = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.Metrics);
                var result = new AcknowledgementDoctorRefusalComponent(_configuration, _logger).GetDASVerificationListing(request, policies.Settings, concatenatedTeamIDs);
                var response = new
                {
                    Result = result,
                    Policy = verificationPolicy.Settings,
                    Message = result != null ? ConstantMessages.FOUND_RECORD : ConstantMessages.NO_RECORD
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.UNAUTHORIZED_ACCESS);
            }

        }

        [HttpGet("CronJob_GetDASVerificationSummary")]
        public IActionResult CronJob_GetDASVerificationSummary()
        {
            bool IsRun = new AcknowledgementDoctorRefusalComponent(_configuration, _logger).GetDASVerificationSummaryJob().Result;
            if (IsRun)
            {
                return Ok();
            }
            else
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }

            
               
           
        }

        [HttpPost("UpdateDASVerification")]
        public IActionResult UpdateDASVerification([FromBody] List<DASVerificationUpdateRequest> request)
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)) || request != null)
            {
                var result = new AcknowledgementDoctorRefusalComponent(_configuration, _logger).UpdateDASVerification(request);
                var response = new
                {
                    Result = result,
                    Message = result != null ? ConstantMessages.UPDATE_SUCCESS : ConstantMessages.UPDATE_FAILURE
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.UNAUTHORIZED_ACCESS);
            }
        }

        [HttpGet("GetProductsLastSixMonths")]
        public IActionResult GetProductsLastSixMonths(int DasID)
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new AcknowledgementDoctorRefusalComponent(_configuration, _logger).GetListOfLastSixMonthsProducts(DasID);
                var response = new
                {
                    Result = result,
                    Message = result != null ? ConstantMessages.UPDATE_SUCCESS : ConstantMessages.UPDATE_FAILURE
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.UNAUTHORIZED_ACCESS);
            }
        }

        [HttpGet("getPORagainstDAS")]
        public async Task<IActionResult> getPORagainstDAS(int DasID, enpendingPORTypes PORtype)
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = await new AcknowledgementDoctorRefusalComponent(_configuration, _logger).GetListOfPORagainstDAS(DasID, PORtype);
                var response = new
                {
                    Result = result,
                    Message = result != null ? ConstantMessages.FOUND_RECORD : ConstantMessages.NO_RECORD_FOUND
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.UNAUTHORIZED_ACCESS);
            }
        }

        #endregion
    }
}
