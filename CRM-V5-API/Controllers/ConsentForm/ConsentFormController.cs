using CRM_V5_API.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CRM_V5_API.Models.ConsentForm;
using CRM_V5_API.Models;
using Org.BouncyCastle.Asn1.Pkcs;
using CRM_V5_API.Models.Project;
using CRM_V5_API.Models.Security;
using System.Web.Http.Results;
using CRM_V5_API.Models.Product;
using static CRM_V5_API.Controllers.Security.SecurityController;
using StackExchange.Redis;
using System.Data;
using CRM_V5_API.Models.Policies;
using CRM_V5_API.Models.DAS;
using CRM_V5_API.NotificationService;
using CRM_V5_API.Models.POR;
using Microsoft.Extensions.Configuration.UserSecrets;
using CRM_V5_API.Models.Email;
using CRM_V5_API.Claims;
using CRM_V5_API.Models.DashboardAPIs;
using CRM_V5_API.DataAccess.CommonObjects;
using System.Drawing.Printing;

namespace CRM_V5_API.Controllers.ConsentForm
{
    [Produces("application/json")]
    [Route("api/ConsentForm")]
    public class ConsentFormController : ControllerBase
    {
        public readonly IConfiguration _configuration;
        public readonly ITokenService _tokenService;
        private readonly ILogger<ConsentFormController> _logger;
        private readonly PrefixHelper _prefixHelper;

        public ConsentFormController(IConfiguration configuration, ITokenService tokenService, ILogger<ConsentFormController> logger)
        {
            _configuration = configuration;
            _tokenService = tokenService;
            _logger = logger;
            _prefixHelper = new PrefixHelper(_configuration);
        }
        #region MobileAPIs
        [HttpGet("PendingConsentForm")]
        [Service.Authorize]
        public IActionResult PendingConsentForm(int pageNumber = 1, int pageSize = Constants.PageSize)
        {
            ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
            var user = _tokenService.GetUserData();
            int empId = user.EmployeeId;
            var role = user.UserRole;
            var isCheck = cfc.IsConsentAccessible(role.ToUpper());
            if (isCheck)
            {
                var consentData = cfc.GetConsentForm(empId,user.TeamId);
                if (consentData != null)
                {
                    int totalCount = consentData.Count;
                    var paginatedData = consentData
                        .Skip((pageNumber - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();
                    var result = new PaginatedResult<GetConsentFormPolicyData>(paginatedData, pageNumber, pageSize, totalCount);
                    return Ok(result);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                }
            }
            else
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.RESTRICTED_MSG);
        }


        [HttpPost("InsertConsentForm")]
        [Service.Authorize]
        public async Task<IActionResult> InsertConsentForm([FromBody] CRM_V5_API.Models.ConsentForm.ConsentForm consentForm, int consentFormType)
        {
            ProjectComponent PC = new ProjectComponent(_configuration);
            NotificationsServices notification = new NotificationsServices(_configuration);
            DASComponent dasComponent = new DASComponent(_configuration);
            ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
            string message = string.Empty;
            var user = _tokenService.GetUserData();
            var EmpId = user.EmployeeId;
            var EmpRole = user.UserRole;
            var projectStatus = ProjectComponent.GetProjectStatusIdByRole(EmpRole);
            enNotificationLabel templateKey = 0;
            object responseValue = null;
            object redirectionDetails = null;
            var policies = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ConsentFormPolicy);
            var isCheck = cfc.IsConsentAccessible(user.UserRole.ToUpper());

            if (isCheck)
            {
                var ConsentData = cfc.InsertConsentForm(consentForm, consentFormType, EmpId, EmpRole, projectStatus);
                if (ConsentData.IsAlreadyExists == false)
                {
                    var dasData = dasComponent.GetDAS(ConsentData.DasId);
                    var Name = notification.GetNameByEmpId(user.EmployeeId);
                    var teamName = ProjectComponent.getTeamName(user.TeamId);


                    if (consentFormType == (int)enConsentForm.uploadConsent)
                    {

                        #region POR upload Required
                        try
                        {
                            var porUploadRequired = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ProofOfReceptPolicy);
                            var policy = cfc.Deserialize<ProofOfReceiptPolicy>(porUploadRequired.Settings);
                            if (policy != null)
                            {
                                var employeesIds = new List<int>();
                                templateKey = enNotificationLabel.ProofofReceiptRequired;
                                responseValue = new { NOTIFICATION_LABEL = templateKey.ToString(), ROLE = user.UserRole.ToUpper(), TEAM = teamName, DAS_ID = dasData.DasId, DOCTOR = dasData.CustomerDetail.CustomerName, TERRITORY_NAME = dasData.TerritoryName };
                                redirectionDetails = new { notificationLabel = (int)templateKey, Id = dasData.DasId };
                                if (dasData.Honorarium > policy.Amount)
                                {
                                    employeesIds = dasComponent.GetEmployeeIdsByTeamAndPolicy(user.TeamId, policy.ResponsiblePerson1);
                                }
                                else
                                {
                                    employeesIds = dasComponent.GetEmployeeIdsByTeamAndPolicy(user.TeamId, policy.ResponsiblePerson2);
                                }
                                var tokenListforPOR = notification.returnEmployeeTokenLists(employeesIds);
                                var fcmTokensforPOR = tokenListforPOR.Select(t => t.FcmToken).ToList();
                                foreach (var token in fcmTokensforPOR)
                                {
                                    _logger.LogInformation("InsertConsentForm- POR Required sending Notification to {token} started", token);
                                    _logger.LogInformation("InsertConsentForm- POR Required Notification details(responseValue): {responseValue}", responseValue ?? "No response value available");
                                    _logger.LogInformation("InsertConsentForm- POR Required Notification details(redirectionDetails): {redirectionDetails}", redirectionDetails ?? "No redirection details available");

                                    Task.Run(() => notification.SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails));
                                    _logger.LogInformation("InsertConsentForm- POR Required sending Notification to {token} ended", token);

                                    //notificationModel = await notification.SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogInformation("InsertConsentForm- POR Required Notification failed : {reason}", ex.Message);

                        }


                        #endregion
                        templateKey = enNotificationLabel.ConsentFormhasbeenUploaded;
                        responseValue = new { NOTIFICATION_LABEL = templateKey.ToString(), ROLE = user.UserRole.ToUpper(), UPLOADER_NAME = Name, TEAM = teamName, DAS_ID = dasData.DasId, DOCTOR = dasData.CustomerDetail.CustomerName, TERRITORY_NAME = dasData.TerritoryName };
                        redirectionDetails = new { notificationLabel = (int)templateKey, Id = dasData.DasId };
                        //SendEmail on upload consent
                        bool emailUploadConsentDAS = new EmailComponent(_configuration).SendEmail(user.EmployeeId, user.UserId, 1, dasData.DasId, "Dascreationandapproval", (int)enEmail_Notifications.ConsentUploaded, user.EmployeeId);
                    


                    }
                    else if (consentFormType == (int)enConsentForm.RefusualComments)
                    {
                        templateKey = enNotificationLabel.ConsentFormRefusedbyDoctor;
                        responseValue = new { NOTIFICATION_LABEL = templateKey.ToString(), DAS_ID = dasData.DasId, DOCTOR = dasData.CustomerDetail.CustomerName, TERRITORY_NAME = dasData.TerritoryName };
                        redirectionDetails = new { notificationLabel = (int)templateKey, Id = dasData.DasId };
                        bool emailUploadConsentDAS = new EmailComponent(_configuration).SendEmail(user.EmployeeId, user.UserId, 1, dasData.DasId, "Dascreationandapproval", (int)enEmail_Notifications.ConsentRefusal, user.EmployeeId);

                    }
                    else if (consentFormType == (int)enConsentForm.DelegateThisTask)
                    {
                        var employeeId = ConsentData.delegateTaks.Select(x => x.EmpId).FirstOrDefault();
                        var designation = ConsentData.delegateTaks.Select(x => x.Designation).FirstOrDefault();

                        bool emailUploadConsentDAS = new EmailComponent(_configuration).SendEmail(user.EmployeeId, user.UserId, 1, dasData.DasId, "Dascreationandapproval", (int)enEmail_Notifications.ConsentDelegate, employeeId);
                        
                        templateKey = enNotificationLabel.ConsentFormDelegated;
                        var TeamNames = notification.GetNameAndTeamByEmpId(employeeId);

                        responseValue = new { DAS_ID = dasData.DasId, NOTIFICATION_LABEL = templateKey.ToString(), DASID = dasData.DasId, DOCTOR = dasData.CustomerDetail.CustomerName, TERRITORY_NAME = dasData.TerritoryName, ROLE = designation, EMP_NAME = Name, TEAM = teamName };
                        redirectionDetails = new { notificationLabel = (int)templateKey, Id = dasData.DasId };

                    }


                    var responsiblePerson = cfc.getRole(policies.Settings);
                    var role = PC.getRolesByCharacters(responsiblePerson);
                    var tokenList = notification.GetFcmTokenByDesignation(role);
                    var fcmTokens = tokenList.Select(t => t.FcmToken).ToList();

                    NotificationServiceRequest? notificationModel = null;
                    string notificationStatus = string.Empty;

                    try
                    {
                        foreach (var token in fcmTokens)
                        {
                            _logger.LogInformation("InsertConsentForm sending Notification to {token} started", token);
                            _logger.LogInformation("InsertConsentForm Notification details(responseValue): {responseValue}", responseValue ?? "No response value available");
                            _logger.LogInformation("InsertConsentForm Notification details(redirectionDetails): {redirectionDetails}", redirectionDetails ?? "No redirection details available");

                            Task.Run(() => notification.SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails));
                            _logger.LogInformation("InsertConsentForm sending Notification to {token} ended", token);

                            //notificationModel = await notification.SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails);
                        }
                    }
                    catch (Exception ex)
                    {
                        notificationStatus = $"Error sending notification: {ex.Message}";
                        Console.WriteLine(notificationStatus);
                    }

                    if (ConsentData != null)
                    {
                        return Ok(new
                        {
                            das = ConsentData,
                            successMessage = ConstantMessages.CREATE_DAS_CONSENT_SUCCESS,
                            NotificationStatus = ConstantMessages.NOTIFICATION_STATUS,
                            NotificationModel = notificationModel
                        });
                    }
                    else
                    {
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                    }
                }
                if (ConsentData != null)
                {
                    return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.AlreadyExists);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                }
            }
            else
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.RESTRICTED_MSG);
        }

        [HttpGet("GetConsentFormPolicy")]
        [Service.Authorize]
        public IActionResult GetConsentFormPolicy(int type, int pageNumber = 1, int pageSize = Constants.PageSize)
        {
            ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
            var user = _tokenService.GetUserData();
            var teamId = user.TeamId;
            var isCheck = cfc.IsConsentAccessible(user.UserRole.ToUpper());
            if (isCheck)
            {
                if (type == (int)enConsent.refused)
                {
                    var RecConsentData = cfc.GetRefusedConsentPolicy(type, teamId);
                    if (RecConsentData != null)
                    {
                        int totalCount = RecConsentData.Count;
                        var paginatedData = RecConsentData
                            .Skip((pageNumber - 1) * pageSize)
                            .Take(pageSize)
                            .ToList();
                        var result = new PaginatedResult<ConsentFormPolicyData>(paginatedData, pageNumber, pageSize, totalCount);
                        return Ok(result);
                    }
                    else
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                }
                else if (type == (int)enConsent.recieved)
                {
                    var RecConsentData = cfc.GetReceivedConsentPolicy(type, teamId);
                    if (RecConsentData != null)
                    {
                        int totalCount = RecConsentData.Count;
                        var paginatedData = RecConsentData
                            .Skip((pageNumber - 1) * pageSize)
                            .Take(pageSize)
                            .ToList();
                        var result = new PaginatedResult<ConsentFormPolicyData>(paginatedData, pageNumber, pageSize, totalCount);
                        return Ok(result);
                    }
                    else
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                }
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
            }
            else
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.RESTRICTED_MSG);
        }

        [HttpGet("GetRoleForApp")]
        [Service.Authorize]
        public IActionResult GetRoleForApp()
        {
            ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
            var user = _tokenService.GetUserData();
            var role = user.UserRole;
            var isCheck = cfc.IsConsentAccessible(role.ToUpper());
            if (isCheck)
            {
                var roles = cfc.GetAllRolesForApp(role);
                return Ok(roles);
            }
            else
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.RESTRICTED_MSG);
        }


        [HttpGet("GetRoleWiseEmpName")]
        [Service.Authorize]
        public IActionResult GetRoleWiseEmpName(string role)
        {
            ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
            var isCheck = cfc.IsConsentAccessible(role.ToUpper());
            if (isCheck)
            {
                var fellowData = cfc.GetFelloData(role);
                return Ok(fellowData);
            }
            else
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.DELEGATERESTRICTED_MSG);
        }


        [HttpGet("GetPolicybyId")]
        [Service.Authorize]
        public IActionResult GetPolicybyId(int PolicyId)
        {
            var result = new PoliciesComponent(_configuration).GetPoliciesbyId(PolicyId);
            if (result != null)
            {
                return Ok(result);
            }
            else
            {
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
            }
        }

		[HttpPut("ChangeReqTitleOfAccount")]
		[Service.Authorize]
		public IActionResult ChangeReqTitleOfAccount(int dasId , string RequestedAccountTitle)
		{
            var data = _tokenService.GetUserData();
            var cfc = new ConsentFormComponent(_configuration).ChangeReqTitleOfAccount(dasId, RequestedAccountTitle);
			if (!string.IsNullOrEmpty(cfc))
			{
                bool emailUploadConsentDAS = new EmailComponent(_configuration).SendEmail(data.EmployeeId, data.UserId, 1, dasId, "consentformpolicy", (int)enEmail_Notifications.ConsentTitleOfAccount, data.EmployeeId);
                return Ok(new { successMessage = cfc });
			}
			else
			{
				return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.GENERIC_ERROR);
			}
		}
		#endregion


		#region WebAPIs
		[HttpGet("GetRoles")]
        public IActionResult GetRoles()
        {
            try
            {
                if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
                {
                    var roles = new DashboardComponent(_configuration).GetEmployeeRoles();
                    if (roles != null)
                    {
                        var response = roles.Select(x => x.RoleName).ToList();
                        return Ok(response);
                    }
                    else
                    {
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                    }
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.CLIENTIP_FETCH_DETAIL_FAILED);
                }

            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpGet("GetConsentType")]
        public IActionResult GetConsentType()
        {
            try
            {
                ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
                if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
                {
                    var ConsentType = cfc.GetConsentType();
                    if (ConsentType != null)
                    {
                        return Ok(ConsentType);
                    }
                    else
                    {
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                    }
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.CLIENTIP_FETCH_DETAIL_FAILED);
                }
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpGet("GetEmployeeData")]
        public IActionResult GetEmployeeData(enRecordconsent consent, string ntype)
        {
            try
            {
                ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
                if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
                {
                    var employeeData = cfc.GetData(consent, ntype);
                    if (employeeData != null)
                    {
                        return Ok(employeeData);
                    }
                    else
                    {
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                    }
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.CLIENTIP_FETCH_DETAIL_FAILED);
                }

            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        #endregion
    }
}
