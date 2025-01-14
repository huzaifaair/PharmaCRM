using CRM_V5_API.Controllers.ConsentForm;
using CRM_V5_API.DataAccess.CommonObjects;
using CRM_V5_API.Models;
using CRM_V5_API.Models.ConsentForm;
using CRM_V5_API.Models.DAS;
using CRM_V5_API.Models.Email;
using CRM_V5_API.Models.Modules.Setup;
using CRM_V5_API.Models.Policies;
using CRM_V5_API.Models.Project;
using CRM_V5_API.Models.UnderPerformingDAS;
using CRM_V5_API.NotificationService;
using CRM_V5_API.Service;
using FirebaseAdmin.Messaging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Bcpg.OpenPgp;
using Org.BouncyCastle.Ocsp;
using Pipelines.Sockets.Unofficial.Arenas;
using StackExchange.Redis;
using System.Drawing.Printing;
using System.Numerics;
using System.Xml.Linq;
using static CRM_V5_API.Controllers.Security.SecurityController;

namespace CRM_V5_API.Controllers.UnderPerformingDAS
{
    [Produces("application/json")]
    [Route("api/UDAS")]
    public class UnderPerformingDASController : ControllerBase
    {
        public readonly IConfiguration _configuration;
        public readonly ITokenService _tokenService;
        private readonly ILogger<ConsentFormController> _logger;

        public UnderPerformingDASController(IConfiguration configuration, ITokenService tokenService, ILogger<ConsentFormController> logger)
        {
            _configuration = configuration;
            _tokenService = tokenService;
            _logger = logger;
        }

        [HttpGet("getDataforSingleTeam")]
        [Service.Authorize]
        public IActionResult getDataforSingleTeam(int pageNumber = 1, int pageSize = Constants.PageSize)
        {
            UnderPerformingDASComponent under = new UnderPerformingDASComponent(_configuration);
            var user = _tokenService.GetUserData();
            var isCheck = under.IsDasAccessible(user.UserRole.ToUpper());
            if (isCheck)
            {
                var underPerformingSingleTeam = under.GetSingleUnderperformingDAS(enRequestForType.ByTeam, user.TeamId, 0);
                if (underPerformingSingleTeam != null)
                {
                    foreach (var item in underPerformingSingleTeam)
                    {
                        bool emailunderperformingDAS = new EmailComponent(_configuration).SendEmail(user.EmployeeId, user.UserId, 1, item.ProjectID, "underperformingdasresponsibility", (int)enEmail_Notifications.Underperforming, user.EmployeeId);

                    }
                    int totalCount = underPerformingSingleTeam.Count;
                    var paginatedData = underPerformingSingleTeam
                        .Skip((pageNumber - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();
                    var result = new PaginatedResult<UNDERPERFORMING_DAS_SINGLE>(paginatedData, pageNumber, pageSize, totalCount);
                    return Ok(result);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.FETCH_DETAIL_FAILED);
                }
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.RESTRICTED_MSG);
            }
        }


        [HttpGet("getDataforMultipleTeam")]
        [Service.Authorize]
        public IActionResult getDataforMultipleTeam(int pageNumber = 1, int pageSize = Constants.PageSize)
        {
            UnderPerformingDASComponent under = new UnderPerformingDASComponent(_configuration);
            var user = _tokenService.GetUserData();
            var role = user.UserRole;
            var isCheck = under.IsDasAccessible(role.ToUpper());
            if (isCheck)
            {
                var underPerformingSingleTeam = under.GetMultipleUnderperformingDAS(enRequestForType.ByTeam, user.TeamId, 0);
                if (underPerformingSingleTeam != null)
                {
                    
                    foreach (var item in underPerformingSingleTeam)
                    {
                        bool emailunderperformingDAS = new EmailComponent(_configuration).SendEmail(user.EmployeeId, user.UserId, 1, item.ProjectID, "underperformingdasresponsibility", (int)enEmail_Notifications.Underperforming, user.EmployeeId);
                    }
                    int totalCount = underPerformingSingleTeam.Count;
                    var paginatedData = underPerformingSingleTeam
                        .Skip((pageNumber - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();
                    var result = new PaginatedResult<UNDERPERFORMING_DAS_Multiple>(paginatedData, pageNumber, pageSize, totalCount);
                    return Ok(result);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.FETCH_DETAIL_FAILED);
                }
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.RESTRICTED_MSG);
            }
        }
   
        [HttpPost("InsertComment")]
        [Service.Authorize]
        public async Task<IActionResult> InsertComment([FromBody] InsertComment request, bool IsAttach, int type)
        {
            UnderPerformingDASComponent under = new UnderPerformingDASComponent(_configuration);
            ProjectComponent PC = new ProjectComponent(_configuration);
            NotificationsServices notification = new NotificationsServices(_configuration);
            DASComponent dasComponent = new DASComponent(_configuration);
            ConsentFormComponent cfc = new ConsentFormComponent(_configuration);

            var user = _tokenService.GetUserData();
            var role = user.UserRole;
            
            enNotificationLabel templateKey = 0;
            object responseValue = null;
            object redirectionDetails = null;
            var policies = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.UnderperformingDASResponsibility);           
            var isCheck  = under.IsRoleMatch(policies.Settings, role.ToUpper());
            var projectData = await PC.GetProjectById(request.ProjectId);

            if (isCheck)
            {
                if (IsAttach)
                {
                    var insertRequest = under.InsertCommentWithAttachment(request, user.EmployeeId, role);
                    var Name = notification.GetNameByEmpId(user.EmployeeId);
                    templateKey = enNotificationLabel.UnderperformingDASUpdate;
                    responseValue = new { NOTIFICATION_LABEL = templateKey.ToString(), ROLE = user.UserRole.ToUpper(), ADDEDBY = Name, DOCTOR = projectData.CustomerName, COMMENTS = request.Comment};
                    int notificationLabel = type == 1 ? (int)enNotificationLabel.UnderperformingAdded_single : (int)enNotificationLabel.UnderperformingAdded_multiple;
                    redirectionDetails = new { notificationLabel = notificationLabel, Id = insertRequest.ProjectId };

                    var Employees = under.GetEmployeeIdsByTeam(user.TeamId);
                    var tokenList = notification.returnEmployeeTokenLists(Employees);
                    var fcmTokens = tokenList.Select(t => t.FcmToken).ToList();

                    NotificationServiceRequest? notificationModel = null;
                    string notificationStatus = string.Empty;

                    try
                    {
                        foreach (var token in fcmTokens)
                        {
                            _logger.LogInformation("InsertComment sending Notification to {token} started", token);
                            _logger.LogInformation("InsertComment Notification details(responseValue): {responseValue}", responseValue ?? "No response value available");
                            _logger.LogInformation("InsertComment Notification details(redirectionDetails): {redirectionDetails}", redirectionDetails ?? "No redirection details available");

                            Task.Run(() => notification.SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails));
                            _logger.LogInformation("InsertComment sending Notification to {token} ended", token);

                            //notificationModel = await notification.SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails);
                        }
                    }
                    catch (Exception ex)
                    {
                        notificationStatus = $"Error sending notification: {ex.Message}";
                        Console.WriteLine(notificationStatus);
                    }
                    bool emailCommentDAS = new EmailComponent(_configuration).SendEmail(user.EmployeeId, user.UserId, 1, request.ProjectId, "underperformingdasresponsibility", (int)enEmail_Notifications.UnderperformingComment, user.EmployeeId);

                    return Ok(new
                    {
                        type = type,
                        insertRequest = insertRequest,
                        successMessage = ConstantMessages.CREATE_UNDER_PERFORMING_SUCCESS,
                        NotificationStatus = ConstantMessages.NOTIFICATION_STATUS,
                        NotificationModel = notificationModel
                    });
                }
                else
                {
                    var insertRequest = under.InsertComment(request, user.EmployeeId, role);
                    var Name = notification.GetNameByEmpId(user.EmployeeId);
                    templateKey = enNotificationLabel.UnderperformingDASUpdate;
                    responseValue = new { NOTIFICATION_LABEL = templateKey.ToString(), ROLE = user.UserRole.ToUpper(), ADDEDBY = Name, DOCTOR = projectData.CustomerName, COMMENTS = request.Comment };
                    int notificationLabel = type == 1 ? (int)enNotificationLabel.UnderperformingAdded_single : (int)enNotificationLabel.UnderperformingAdded_multiple;
                    redirectionDetails = new { notificationLabel = notificationLabel, Id = insertRequest.ProjectId};

                    //var responsiblePerson = cfc.getRole(policies.Settings);
                    //var userRole = PC.getRolesByCharacters(responsiblePerson);
                    //var tokenList = notification.getFcmTokenByDesignation(userRole);
                    var Employees = under.GetEmployeeIdsByTeam(user.TeamId);
                    var tokenList = notification.returnEmployeeTokenLists(Employees);
                    var fcmTokens = tokenList.Select(t => t.FcmToken).ToList();

                    NotificationServiceRequest? notificationModel = null;
                    string notificationStatus = "Notification sent successfully";

                    try
                    {
                        foreach (var token in fcmTokens)
                        {
                            _logger.LogInformation("InsertComment sending Notification to {token} started", token);
                            _logger.LogInformation("InsertComment Notification details(responseValue): {responseValue}", responseValue ?? "No response value available");
                            _logger.LogInformation("InsertComment Notification details(redirectionDetails): {redirectionDetails}", redirectionDetails ?? "No redirection details available");

                            Task.Run(() => notification.SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails));
                            _logger.LogInformation("InsertComment sending Notification to {token} ended", token);

                            //notificationModel = await notification.SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails);
                        }
                    }
                    catch (Exception ex)
                    {
                        notificationStatus = $"Error sending notification: {ex.Message}";
                        Console.WriteLine(notificationStatus);
                    }
                    bool emailCommentDAS = new EmailComponent(_configuration).SendEmail(user.EmployeeId, user.UserId, 1, request.ProjectId, "underperformingdasresponsibility", (int)enEmail_Notifications.UnderperformingComment, user.EmployeeId);

                    return Ok(new
                    {
                        type = type,
                        insertRequest = insertRequest,
                        successMessage = ConstantMessages.CREATE_UNDER_PERFORMING_SUCCESS,
                        NotificationStatus = notificationStatus,
                        NotificationModel = notificationModel
                    });
                }                
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.RESTRICTED_MSG);
            }
        }

        [HttpPut("UpdateComment")]
        [Service.Authorize]
        public IActionResult UpdateComment(int Id, string comment)
        {
            UnderPerformingDASComponent under = new UnderPerformingDASComponent(_configuration);
            var user = _tokenService.GetUserData();
            var role = user.UserRole;
            var isCheck = under.IsDasAccessible(role.ToUpper());
            if (isCheck)
            {
                var insertRequest = under.UpdateComment(Id, comment, role, user.EmployeeId);
                return Ok(new
                {
                    insertRequest = insertRequest,
                    successMessage = ConstantMessages.UPDATE_UNDER_PERFORMING_SUCCESS
                });
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.RESTRICTED_MSG);
            }
        }

        [HttpDelete("DeleteComment")]
        [Service.Authorize]
        public IActionResult DeleteComment(int Id)
        {
            UnderPerformingDASComponent under = new UnderPerformingDASComponent(_configuration);
            var user = _tokenService.GetUserData();
            var role = user.UserRole;
            var isCheck = under.IsDasAccessible(role.ToUpper());
            if (isCheck)
            {
                var insertRequest = under.DeleteComment(Id);
                return Ok(new
                {
                    insertRequest = insertRequest,
                    successMessage = ConstantMessages.DELETE_UNDER_PERFORMING_SUCCESS
                });
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.RESTRICTED_MSG);
            }
        }

        [HttpPost("InsertReply")]
        [Service.Authorize]
        public IActionResult InsertReply([FromBody] InsertCommentReply request)
        {
            UnderPerformingDASComponent under = new UnderPerformingDASComponent(_configuration);
            var user = _tokenService.GetUserData();
            var role = user.UserRole;
            var isCheck = under.IsDasAccessible(role.ToUpper());
            if (isCheck)
            {
                var insertRequest = under.InsertCommentReply(request, user.EmployeeId);
                return Ok(new
                {
                    insertRequest = insertRequest,
                    successMessage = ConstantMessages.CREATE_UNDER_PERFORMING_SUCCESS
                });
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.RESTRICTED_MSG);
            }
        }


    }
}
