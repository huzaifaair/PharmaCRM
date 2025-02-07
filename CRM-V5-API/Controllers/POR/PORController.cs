using CRM_V5_API.Controllers.ConsentForm;
using CRM_V5_API.DataAccess.CommonObjects;
using CRM_V5_API.Models;
using CRM_V5_API.Models.AcknowledgementDoctorRefusal;
using CRM_V5_API.Models.ConsentForm;
using CRM_V5_API.Models.DAS;
using CRM_V5_API.Models.Email;
using CRM_V5_API.Models.Policies;
using CRM_V5_API.Models.POR;
using CRM_V5_API.Models.Project;
using CRM_V5_API.NotificationService;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Drawing.Printing;

namespace CRM_V5_API.Controllers.POR
{
    [Produces("application/json")]
    [Route("api/POR")]
    public class PORController : ControllerBase
    {
        public readonly IConfiguration _configuration;
        public readonly ITokenService _tokenService;
        private readonly ILogger<ConsentFormController> _logger;

        public PORController(IConfiguration configuration, ITokenService tokenService, ILogger<ConsentFormController> logger)
        {
            _configuration = configuration;
            _tokenService = tokenService;
            _logger = logger;
        }

        [HttpGet("pendingPORInstallments")]
        [Service.Authorize]
        public IActionResult pendingPORInstallments(int type, int pageNumber = 1, int pageSize = Constants.PageSize)
        {
            _logger.LogInformation("In pendingPORSingleInstallment");
            PORComponent porComponent = new PORComponent(_configuration, _tokenService);
            var user = _tokenService.GetUserData();
            var role = user.UserRole;
            var policies = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ProofOfReceptPolicy);
            var pendingPORData =  porComponent.PendingPORInstallments(policies.Settings, role.ToUpper(), type , user.EmployeeId).Result;
            if (pendingPORData != null)
            {
                int totalCount = pendingPORData.Count;
                var paginatedData = pendingPORData
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
                var result = new PaginatedResult<pendingPORData>(paginatedData, pageNumber, pageSize, totalCount);
                return Ok(result);
            }
            else
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
        }


        [HttpPost("InsertSinglePOR")]
        [Service.Authorize]
        public async Task<IActionResult> InsertSinglePOR([FromBody] DAS_SINGLE_POR_INSERT request, int type, int nType)
        {
            _logger.LogInformation("In InsertSinglePOR");
            PORComponent porComponent = new PORComponent(_configuration, _tokenService);
            ProjectComponent PC = new ProjectComponent(_configuration);
            NotificationsServices notification = new NotificationsServices(_configuration);
            DASComponent dasComponent = new DASComponent(_configuration);

            var user = _tokenService.GetUserData();
            enNotificationLabel templateKey = 0;
            object responseValue = null;
            object redirectionDetails = null;
            var EmpId = user.EmployeeId;
            var EmpRole = user.UserRole;
            var projectStatus = ProjectComponent.GetProjectStatusIdByRole(EmpRole);

            var policies = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ProofOfReceptPolicy);
            var isValidRole = porComponent.IsRoleMatch(policies.Settings, user.UserRole.ToUpper());
            if (isValidRole)
            {
                if (request != null)
                {
                    var porData = porComponent.InsertSinglePOR(request, type, EmpId, EmpRole, projectStatus, nType);
                    bool emailUploadPor = new EmailComponent(_configuration).SendEmail(user.EmployeeId, user.UserId, 1, porData.Das_ID, "proofofreceipt", (int)enEmail_Notifications.PORinstallments, user.EmployeeId);

                    var Name = notification.GetNameByEmpId(user.EmployeeId);
                    var teamName = ProjectComponent.getTeamName(user.TeamId);
                    var dasData = dasComponent.GetDAS(porData.Das_ID);

                    if (type == (int)enConsentForm.uploadConsent)
                    {
                        templateKey = enNotificationLabel.ProofofReceiptUploaded;
                        responseValue = new { NOTIFICATION_LABEL = templateKey.ToString(), ROLE = user.UserRole.ToUpper(), UPLOADER_NAME = Name, TEAM = teamName, DAS_ID = porData.Das_ID, DOCTOR = dasData.CustomerDetail.CustomerName, TERRITORY_NAME = dasData.TerritoryName };
                        redirectionDetails = new { notificationLabel = (int)templateKey, Id = porData.Das_ID };
                        bool emailUploadPorDAS = new EmailComponent(_configuration).SendEmail(user.EmployeeId, user.UserId, 1, porData.Das_ID, "proofofreceipt", (int)enEmail_Notifications.PORUploaded, user.EmployeeId);

                    }
                    else if (type == (int)enConsentForm.RefusualComments)
                    {
                        bool emailUploadPorRefusal = new EmailComponent(_configuration).SendEmail(user.EmployeeId, user.UserId, 1, porData.Das_ID, "proofofreceipt", (int)enEmail_Notifications.PORRefusal, user.EmployeeId);
                        templateKey = enNotificationLabel.ProofofReceiptRefusedbyDoctor;
                        responseValue = new { NOTIFICATION_LABEL = templateKey.ToString(), DAS_ID = porData.Das_ID, DOCTOR = dasData.CustomerDetail.CustomerName, TERRITORY_NAME = dasData.TerritoryName };
                        redirectionDetails = new { notificationLabel = (int)templateKey, Id = porData.Das_ID };

                    }
                    else if (type == (int)enConsentForm.DelegateThisTask)
                    {
                        var employeeId = porData.delegateTaks.Select(x => x.EmpId).FirstOrDefault();
                        var designation = porData.delegateTaks.Select(x => x.Designation).FirstOrDefault();

                        bool emailUploadPorDelegate = new EmailComponent(_configuration).SendEmail(user.EmployeeId, user.UserId, 1, porData.Das_ID, "proofofreceipt", (int)enEmail_Notifications.PORDelegate, employeeId);
                        templateKey = enNotificationLabel.ProofofReceiptDelegatedforDAS_DAS_ID;
                        var TeamNames = notification.GetNameAndTeamByEmpId(employeeId);
                        
                        responseValue = new { DAS_ID = porData.Das_ID, NOTIFICATION_LABEL = templateKey.ToString(), DASID = porData.Das_ID, DOCTOR = dasData.CustomerDetail.CustomerName, TERRITORY_NAME = dasData.TerritoryName ,ROLE = designation, EMP_NAME = Name, TEAM = teamName};
                        redirectionDetails = new { notificationLabel = (int)templateKey, Id = porData.Das_ID };

                    }

                    var responsiblePerson = porComponent.getResponsiblePerson(policies.Settings);
                    var role = PC.getRolesByCharacters(responsiblePerson);                    
                    var tokenList = notification.GetFcmTokenByDesignation(role);
                    var fcmTokens = tokenList.Select(t => t.FcmToken).ToList();
                    
                    NotificationServiceRequest? notificationModel = null;
                    string notificationStatus = string.Empty;

                    try
                    {
                        foreach (var token in fcmTokens)
                        {
                            _logger.LogInformation("InsertSinglePOR sending Notification to {token} started", token);
                            _logger.LogInformation("InsertSinglePOR Notification details(responseValue): {responseValue}", responseValue ?? "No response value available");
                            _logger.LogInformation("InsertSinglePOR Notification details(redirectionDetails): {redirectionDetails}", redirectionDetails ?? "No redirection details available");

                            Task.Run(() => notification.SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails));
                            _logger.LogInformation("InsertSinglePOR sending Notification to {token} ended", token);

                            //notificationModel = await notification.SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails);
                        }
                    }
                    catch (Exception ex)
                    {
                        notificationStatus = $"Error sending notification: {ex.Message}";
                        Console.WriteLine(notificationStatus);
                    }

                    return Ok(new
                    {
                        das = porData,
                        successMessage = ConstantMessages.CREATE_POR_SUCCESS,
                        NotificationStatus = ConstantMessages.NOTIFICATION_STATUS,
                        NotificationModel = notificationModel
                    });
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                }
            }
            else
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.RESTRICTED_MSG);

        }

        [HttpGet("uploadedRefusedPOR")]
        [Service.Authorize]
        public IActionResult uploadedRefusedPOR(int type, int pageNumber = 1, int pageSize = Constants.PageSize)
        {
            _logger.LogInformation("In pendingPORSingleInstallment");
            PORComponent porComponent = new PORComponent(_configuration, _tokenService);

            var user = _tokenService.GetUserData();
            var role = user.UserRole;

            var policies = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ProofOfReceptPolicy);
            var uploodRefusedPORData = porComponent.UploodRefusedPOR(policies.Settings, role.ToUpper(), type);
            if (uploodRefusedPORData != null)
            {
                int totalCount = uploodRefusedPORData.Count;
                var paginatedData = uploodRefusedPORData
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
                var result = new PaginatedResult<UploadedPORData>(uploodRefusedPORData, pageNumber, pageSize, totalCount);
                return Ok(result);
            }
            else
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
        }


        [HttpGet("uploadedPOR")]
        [Service.Authorize]
        public IActionResult uploadedPOR(int type, int pageNumber = 1, int pageSize = Constants.PageSize)
        {
            _logger.LogInformation("In pendingPORSingleInstallment");
            PORComponent porComponent = new PORComponent(_configuration, _tokenService);

            var user = _tokenService.GetUserData();
            var role = user.UserRole;

            var policies = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ProofOfReceptPolicy);
            var uploodRefusedPORData = porComponent.UploodPOR(policies.Settings, role.ToUpper(), type);
            if (uploodRefusedPORData != null)
            {
                int totalCount = uploodRefusedPORData.Count;
                var paginatedData = uploodRefusedPORData
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
                var result = new PaginatedResult<UploadedPORData>(uploodRefusedPORData, pageNumber, pageSize, totalCount);
                return Ok(result);
            }
            else
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
        }

        [HttpGet("CronJob_SendPORInstallment")]
        public IActionResult CronJob_SendPORInstallment()
        {
            PORComponent porComponent = new PORComponent(_configuration, _tokenService);
            bool IsRun = porComponent.SendPORInstallmentEmail();
            if (IsRun)
            {
                return Ok();
            }
            else
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

    }
}
