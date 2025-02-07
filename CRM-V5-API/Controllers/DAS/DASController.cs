using CRM_V5_API.Claims;
using CRM_V5_API.DataAccess.CommonObjects;
using CRM_V5_API.Models;
using CRM_V5_API.Models.ConsentForm;
using CRM_V5_API.Models.DAS;
using CRM_V5_API.Models.Email;
using CRM_V5_API.Models.Modules.Setup;
using CRM_V5_API.Models.Policies;
using CRM_V5_API.Models.Product;
using CRM_V5_API.Models.Project;
using CRM_V5_API.Models.Security;
using CRM_V5_API.Models.UnderPerformingDAS;
using CRM_V5_API.NotificationService;
using CRM_V5_API.Service;
using FirebaseAdmin.Messaging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml.FormulaParsing.LexicalAnalysis;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Ocsp;
using Pipelines.Sockets.Unofficial.Arenas;
using System.Diagnostics;
using static CRM_V5_API.Controllers.Security.SecurityController;
using static CRM_V5_API.Models.AcknowledgementDoctorRefusal.AcknowledgementDoctorRefusalComponent;
using RoleData = CRM_V5_API.Models.UnderPerformingDAS.RoleData;

namespace CRM_V5_API.Controllers.DAS;

[Produces("application/json")]
[Route("api/DASManagement")]
public class DASController : ControllerBase
{
    public readonly IConfiguration _configuration;
    public readonly ITokenService _tokenService;
    private readonly ILogger<PoliciesController> _logger;
    private readonly ILogger<DASController> _daslogger;
    private readonly PrefixHelper _prefixHelper;

    public DASController(IConfiguration configuration, ITokenService tokenService, ILogger<PoliciesController> logger, ILogger<DASController> daslogger)
    {
        _configuration = configuration;
        _tokenService = tokenService;
        _logger = logger;
        _daslogger = daslogger;
        _prefixHelper = new PrefixHelper(configuration);
    }

    [HttpPost("CreateDAS")]
    [Service.Authorize]
    public async Task<IActionResult> CreateDAS([FromBody] DAS_DD_DAS request)
    {
        ProjectComponent pc = new ProjectComponent(_configuration);
        var data = _tokenService.GetUserData();
        var userRole = data.UserRole;
        var teamId = data.TeamId;
        var empId = data.EmployeeId;
        var projectCreationPolicy = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ProjectCreationPolicy);
        var allowedRolestoCreateProject = ProjectComponent.RoleList(projectCreationPolicy.Settings);
        if (allowedRolestoCreateProject.Any(role => string.Equals(role, userRole, StringComparison.OrdinalIgnoreCase)))
        {
            var project = await pc.GetProjectById(request.ProjectId);
            if (project.CreatedBy == empId) {
                var response = new
                {
                    canCreateDAS = false,
                    message = ConstantMessages.RESTRICTED_MSG_DAS
                };
                return StatusCode((int)enStatusCodes.BadRequest, response);
            }
            
        }

        string requestPlannedExecutionDateString = request.PlannedExecutionDate.ToString();
        string requestCreatedOnDateString = request.PlannedExecutionDate.ToString();
        if (!DateTime.TryParse(requestPlannedExecutionDateString, out DateTime validDate))
        {
            return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.INVALID_PlannedExecutionDate_DATE_FORMAT);
        }
        if (!DateTime.TryParse(requestCreatedOnDateString, out DateTime validcreatedOnDate))
        {
            return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.INVALID_CreatedOn_DATE_FORMAT);
        }
        ProjectComponent PC = new ProjectComponent(_configuration);
        NotificationsServices notification = new NotificationsServices(_configuration);
        EmailComponent email = new EmailComponent(_configuration);

        
        enNotificationLabel templateKey = 0;
        object responseValue = null;
        object redirectionDetails = null;
        var roleForStatus = string.Empty;

        var createProject = new DASComponent(_configuration, _daslogger).CreateDAS(request, userRole, empId, teamId);
        if (createProject == null) {
            return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.CREATE_DAS_FAILED);
        }

        #region Notification Mobile and Email
        templateKey = enNotificationLabel.NewDASRequest;
        responseValue = new { NOTIFICATION_LABEL = templateKey.ToString(), ROLE_NAME = userRole.ToUpper(), PERFORMEDBY = ProjectComponent.GetEmployeeName(data.EmployeeId), TEAM = createProject.TeamName, TERRITORY = createProject.TerritoryName, DOCTOR = createProject.CustomerDetail.Name };
        redirectionDetails = new { notificationLabel = (int)templateKey, Id = createProject.DasId };

        var policy = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ApprovalAuthority);
        var roles = ProjectComponent.IsRoleMatch(policy.Settings);
        if (roles != null && roles.Any(role => role.RoleVal == true))
        {
            roleForStatus = roles.FirstOrDefault(x => x.RoleVal == true)?.Role;
        }
        //var nextRole = PC.GetNextRole(userRole);
        var role = PC.getRolesByCharacters(roleForStatus);
        var tokenList = notification.GetFcmTokenByDesignation(role);
        var fcmTokens = tokenList.Select(t => t.FcmToken).ToList();

        NotificationServiceRequest? notificationModel = null;
        string notificationStatus = "Notification sent successfully";

        try
        {
            foreach (var token in fcmTokens)
            {
                _logger.LogInformation("CreateDAS sending Notification to {token} started", token);
                _logger.LogInformation("CreateDAS Notification details(responseValue): {responseValue}", responseValue ?? "No response value available");
                _logger.LogInformation("CreateDAS Notification details(redirectionDetails): {redirectionDetails}", redirectionDetails ?? "No redirection details available");

                Task.Run(() => notification.SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails));
                _logger.LogInformation("CreateDAS sending Notification to {token} ended", token);

                //notificationModel = await notification.SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails);
            }
        }
        catch (Exception ex)
        {
            notificationStatus = $"Error sending notification: {ex.Message}";
            Console.WriteLine(notificationStatus);
        }
        bool emailDAS = await email.SendEmailAsync(data.EmployeeId, data.UserId, 1, createProject.DasId, "Dascreationandapproval", (int)enEmail_Notifications.DASCreation, data.EmployeeId);
        bool emailSentFellowApprover = await email.SendEmailAsync(data.EmployeeId, data.UserId, 1, createProject.DasId, "Dascreationandapproval", (int)enEmail_Notifications.DASCreationFellowApprover, data.EmployeeId);
        #endregion

        if (createProject != null)
            return Ok(new
            {
                createProject = createProject,
                successMessage = ConstantMessages.CREATE_DAS_SUCCESS,
                NotificationStatus = notificationStatus,
                NotificationModel = notificationModel,
                EmailSent = emailDAS
            });
        else
            return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.CREATE_DAS_FAILED);
    }

    [HttpPut("EditDAS")]
    [Service.Authorize]
    public IActionResult EditDAS(int DasId, [FromBody] EDIT_DAS_DD_DAS editRequest)
    {
        _logger.LogInformation("In Edit DAS");
        var component = new DASComponent(_configuration);
        var data = _tokenService.GetUserData();
        var empId = data.EmployeeId;

        var editDasdata = component.EditDas(DasId, editRequest, empId);
        if (editDasdata != null)
        {
            return Ok(new
            {
                EditDasData = editDasdata,
                successMessage = ConstantMessages.EDIT_DAS_SUCCESS
            });
        }
        else
        {
            return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.EDIT_DAS_FAILURE);
        }
    }


    [HttpPost("ApproveRejectDASByDasId")]
    [Service.Authorize]
    public async Task<IActionResult> ApproveRejectDASByDasId(int DasId, bool IsApproved)
    {
        _logger.LogInformation("In Approve Reject DAS");

        NotificationsServices notification = new NotificationsServices(_configuration);
        DASComponent dasComponent = new DASComponent(_configuration);
        ProjectComponent projectComponent = new ProjectComponent(_configuration);
        EmailComponent email = new EmailComponent(_configuration);
        ConsentFormComponent cfc = new ConsentFormComponent(_configuration);

        var dasData = dasComponent.GetDAS(DasId);
        var userData = _tokenService.GetUserData();
        int projectStatus = 0;
        string message = string.Empty;

        enNotificationLabel templateKey = 0;
        object responseValue = null;
        object redirectionDetails = null;
        var UserRole = userData.UserRole;
        int EmpId = dasData.CreatedBy;
        if (IsApproved)
        {
            
            projectStatus = ProjectComponent.ApprovedStatusByRole(UserRole);

            #region Sent consent Required Notification
            if (projectStatus == (int)enProjectStatus.Approved)
            {
                var policy = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ConsentFormPolicy);

                templateKey = enNotificationLabel.ConsentFormRequired;
                responseValue = new { NOTIFICATION_LABEL = templateKey.ToString(), DASID = DasId, DOCTOR = dasData.CustomerDetail.CustomerName, ROLE_NAME = UserRole.ToUpper(), TERRITORY_NAME = dasData.TerritoryName, TEAM = dasData.TeamName };
                redirectionDetails = new { notificationLabel = (int)templateKey, Id = DasId };
                
                var responsiblePerson = cfc.getRole(policy.Settings);
                var Employees = dasComponent.GetEmployeeIdsByTeamAndPolicy(userData.TeamId,responsiblePerson);
                var tokenListforConsent = notification.returnEmployeeTokenLists(Employees);
                var fcmTokensforConsent = tokenListforConsent.Select(t => t.FcmToken).ToList();
                foreach (var token in fcmTokensforConsent)
                {
                    _logger.LogInformation("ApproveRejectDASByDasId-Require Consent sending Notification to {token} started", token);
                    _logger.LogInformation("ApproveRejectDASByDasId-Require Consent Notification details(responseValue): {responseValue}", responseValue ?? "No response value available");
                    _logger.LogInformation("ApproveRejectDASByDasId-Require Consent Notification details(redirectionDetails): {redirectionDetails}", redirectionDetails ?? "No redirection details available");

                    Task.Run(() => notification.SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails));
                    _logger.LogInformation("ApproveRejectDASByDasId-Require Consent sending Notification to {token} ended", token);
                }
            }
            #endregion

            templateKey = enNotificationLabel.DASRequestUpdateForInitiatorOnApproval;
            responseValue = new { NOTIFICATION_LABEL = templateKey.ToString(), DASID = DasId, DOCTOR = dasData.CustomerDetail.CustomerName, ROLE_NAME = UserRole.ToUpper(), PERFORMEDBY = ProjectComponent.GetEmployeeName(userData.EmployeeId), TEAM = dasData.TeamName };
            redirectionDetails = new { notificationLabel = (int)templateKey, Id = DasId };

            message = ConstantMessages.UPDATE_APPROVED_DAS_SUCCESS;
          
            if (projectStatus == (int)enProjectStatus.PendingAtPM || projectStatus == (int)enProjectStatus.PendingAtBUH || projectStatus == (int)enProjectStatus.PendingAtTH || projectStatus == (int)enProjectStatus.PendingAtTD) {
                bool emailSent = await email.SendEmailAsync(userData.EmployeeId, userData.UserId, 1, DasId, "Dascreationandapproval", (int)enEmail_Notifications.DASCreationPMOrHigherAuthority, userData.EmployeeId);
            }
        }
        else
        {
            templateKey = enNotificationLabel.DASRequestUpdateForInitiatorOnRejection;
            responseValue = new { NOTIFICATION_LABEL = templateKey.ToString(), DASID = DasId, DOCTOR = dasData.CustomerDetail.CustomerName, ROLE_NAME = UserRole.ToUpper(), PERFORMEDBY = ProjectComponent.GetEmployeeName(userData.EmployeeId) , TEAM = dasData.TeamName  };
            redirectionDetails = new { notificationLabel = (int)templateKey, Id = DasId };

            projectStatus = ProjectComponent.RejectStatusByRole(UserRole, "Project");
            message = ConstantMessages.UPDATE_REJECT_DAS_SUCCESS;
        }

        var result = dasComponent.AcceptRejectDAS(DasId, projectStatus , userData.EmployeeId , userData.UserRole, dasData.ProjectId);
        NotificationServiceRequest? notificationModel = null;
        string notificationStatus = "Notification sent successfully";
        
        var tokenList = notification.GetFcmTokenByEmpId(EmpId);
        var fcmTokens = tokenList.Select(t => t.FcmToken).ToList();
        //for das accept reject
        try
        {
            foreach (var token in fcmTokens)
            {
                _logger.LogInformation("ApproveRejectDASByDasId sending Notification to {token} started", token);
                _logger.LogInformation("ApproveRejectDASByDasId Notification details(responseValue): {responseValue}", responseValue ?? "No response value available");
                _logger.LogInformation("ApproveRejectDASByDasId Notification details(redirectionDetails): {redirectionDetails}", redirectionDetails ?? "No redirection details available");

                Task.Run(() => notification.SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails));
                _logger.LogInformation("ApproveRejectDASByDasId sending Notification to {token} ended", token);

                //notificationModel = await notification.SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails);
            }
        }
        catch (Exception ex)
        {
            notificationStatus = $"Error sending notification: {ex.Message}";
            Console.WriteLine(notificationStatus);
        }

        if (result)
        {
            return Ok(new
            {
                CreateProject = dasData,
                SuccessMessage = message,
                NotificationStatus = notificationStatus,
                NotificationModel = notificationModel
            });
        }
        else
        {
            return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.EDIT_DAS_FAILURE);
        }
    }

    [HttpGet("GetDAS")]
    [Service.Authorize]
    public IActionResult GetDAS(int dasId)
    {
        var das = new DASComponent(_configuration).GetDAS(dasId);
        if (das != null)
            return Ok(new
            {
                das = das
            });
        else
            return BadRequest();
    }

    [HttpGet("GetPendingDAS")]
    [Service.Authorize]
    public IActionResult GetPendingDAS(int pageNumber = 1, int pageSize = Constants.PageSize)
    {
        _logger.LogInformation("In GetPendingDAS");
        var data = _tokenService.GetUserData();
        var teamId = data.TeamId;
        var projectStatusId = ProjectComponent.GetProjectStatusIdByPolicy(data.UserRole).ToString();
        var das = new DASComponent(_configuration).GeDASbyStatus(teamId, enDASStatus.Pending, projectStatusId , data.UserRole,pageNumber,pageSize);
        if (das.dasList != null)
        {
            int totalCount = das.dasList.Count;
            var paginatedData = das.dasList
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            var result = new PaginatedResult<GET_DAS_DD_DAS_Get_Pending>(paginatedData, pageNumber, pageSize, totalCount);
            return Ok(result);
        }
        else
            return BadRequest();
    }

    [HttpGet("GetPendingDASTeams")]
    [Service.Authorize]
    public IActionResult GetpendingDASTeams(int pageNumber = 1, int pageSize = Constants.PageSize)
    {
        _logger.LogInformation("In GetPendingDAS w.r.t employee team");
        var data = _tokenService.GetUserData();
        var teamId = data.TeamId;
        var das = new DASComponent(_configuration).GetpendingDASByTeam(teamId);
        if (das != null)
        {
            int totalCount = das.Count;
            var paginatedData = das
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            var result = new PaginatedResult<GET_DAS_DD_DAS_Get_Pending>(paginatedData, pageNumber, pageSize, totalCount);
            return Ok(result);
        }
        else
            return BadRequest();
    }


    [HttpGet("GetPendingDASInTerritories")]
    [Service.Authorize]
    public IActionResult GetPendingDASInTerritories(int pageNumber = 1, int pageSize = Constants.PageSize)
    {
        var data = _tokenService.GetUserData();
        var teamId = data.TeamId;
        var EmpId = data.EmployeeId;

        var das = new DASComponent(_configuration).GeDASInMyTerritories(EmpId);

        if (das != null)
        {
            int totalCount = das.Count;
            var paginatedData = das
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            var result = new PaginatedResult<GET_DAS_DD_DAS>(paginatedData, pageNumber, pageSize, totalCount);
            return Ok(result);
        } 
        else
            return BadRequest();
    }


    [HttpGet("GetApprovedDAS")]
    [Service.Authorize]
    public IActionResult GetApprovedDAS(int pageNumber = 1, int pageSize = Constants.PageSize)
    {
        var data = _tokenService.GetUserData();
        var teamId = data.TeamId;
        //var projectStatusId = ProjectComponent.GetProjectStatusIdByPolicy(data.UserRole);
        var ids = ProjectComponent.GetAcceptStatusIdByRole(data.UserRole);
        var das = new DASComponent(_configuration).GeDASbyStatus(teamId, enDASStatus.Approved, string.Join(",", ids), data.UserRole);
        if (das.dasList != null)
        {
            int totalCount = das.dasList.Count;
            var paginatedData = das.dasList
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            var result = new PaginatedResult<GET_DAS_DD_DAS_Get_Pending>(paginatedData, pageNumber, pageSize, totalCount);
            return Ok(result);
        }
        else
            return BadRequest();
    }

    [HttpGet("GetRejectedDAS")]
    [Service.Authorize]
    public IActionResult GetRejectedDAS(int pageNumber = 1, int pageSize = Constants.PageSize)
    {
        var data = _tokenService.GetUserData();
        var teamId = data.TeamId;
        var projectStatusId = ProjectComponent.GetProjectStatusIdByPolicy(data.UserRole).ToString();
        var das = new DASComponent(_configuration).GeDASbyStatus(teamId, enDASStatus.Rejected, projectStatusId , data.UserRole);
        if (!das.isAllowedToViewRejected)
        {
            return StatusCode((int)enStatusCodes.Success, ConstantMessages.RESTRICTED_MSG_REJECT_POLICY);
        }
        if (das.dasList != null)
        {
            int totalCount = das.dasList.Count;
            var paginatedData = das.dasList
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            var result = new PaginatedResult<GET_DAS_DD_DAS_Get_Pending>(paginatedData, pageNumber, pageSize, totalCount);
            return Ok(result);
        }
        else
            return BadRequest();
    }



    [HttpGet("ApproveRejectDAS/{dasId}/{isApproved}")]
    [Service.Authorize]
    public IActionResult ApproveRejectDAS(int dasId, bool isApproved)
    {
        var role = _tokenService.GetUserData().UserRole;
        EmailComponent email = new EmailComponent(_configuration);
        var userData = _tokenService.GetUserData();

        var das = new DASComponent(_configuration).ApproveRejectDAS(role, dasId, isApproved,userData);
        if (das != null)
        {
            return Ok(new
            {
                das = das,
                successMessage = ConstantMessages.UPDATE_DAS_SUCCESS
            });
        }
        else
            return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.UPDATE_DAS_FAILED);
    }

    [HttpPost("CreateQuotation")]
    [Service.Authorize]
    public IActionResult CreateQuotation(int dasId, [FromBody] Quotation request)
    {
        if (request != null)
        {
            new DASComponent(_configuration).SaveQuotations(request, dasId);
            return Ok(new
            {
                createProject = ConstantMessages.CREATE_QUOTATION_SUCCESS,
                successMessage = ConstantMessages.CREATE_DAS_SUCCESS
            });
        }
        else
            return BadRequest();
    }

    [HttpGet("GetBankName")]
    [Service.Authorize]
    public IActionResult GetBankName()
    {
        var bankName = new DASComponent(_configuration).GetBankNames();
        if (bankName != null)
            return Ok(bankName);
        else
            return BadRequest();
    }

    [HttpGet("GetProjectId")]
    [Service.Authorize]
    public IActionResult GetProjectId()
    {
        var empId = _tokenService.GetUserData().EmployeeId;
        var role = _tokenService.GetUserData().UserRole;
        var teamId = _tokenService.GetUserData().TeamId;
        var projectIds = new DASComponent(_configuration).GetProjectIds(empId,role,teamId);
        return Ok(projectIds);
    }

    [HttpGet("GetDurationByProjectId")]
    [Service.Authorize]
    public IActionResult GetDurationByProjectId(int projectId)
    {
        var duration = new DASComponent(_configuration).GetDurationByProjectId(projectId);
        return Ok(duration);
    }

    #region WebAPIs

    [HttpGet("GetAllDAS")]
    public IActionResult GetAllDAS(int dasId)
    {
        DASComponent dasComp = new DASComponent(_configuration);
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            return Ok();
        }
        else
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }



    [HttpGet("GetDasForWeb")]
    public IActionResult GetDasForWeb(int enDASFilter, string CreaterRole = "sm")
    {
        DASComponent dasComp = new DASComponent(_configuration);
        TeamComponent tc = new TeamComponent(_configuration);
        Utilities utilities = new Utilities(_configuration);
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string Prefix = Utilities.GetPrefix(clientIP);
            string EntUser = utilities.GetUserid(Prefix);
            string EntUserEmpID = utilities.GetEmployeeId(HttpContext, EntUser);
            var teamlist = tc.GetTeamsByEmpId(EntUserEmpID);
            string concatenatedTeamIDs = string.Join(",", teamlist.Select(team => team.TeamId.ToString()));

            var FilterDas = new DASComponent(_configuration).GetFilterationDAS(enDASFilter, CreaterRole, concatenatedTeamIDs);
            return Ok(FilterDas);
        }
        else
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }
    [HttpGet("GetPendingDasCountForWeb")]
    public IActionResult GetPendingDasCountForWeb(string CreaterRole = "sm")
    {
        TeamComponent tc = new TeamComponent(_configuration);
        Utilities utilities = new Utilities(_configuration);
        DASComponent dasComp = new DASComponent(_configuration);
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string Prefix = Utilities.GetPrefix(clientIP);
            string EntUser = utilities.GetUserid(Prefix);
            string EntUserEmpID = utilities.GetEmployeeId(HttpContext, EntUser);
            var teamlist = tc.GetTeamsByEmpId(EntUserEmpID);
            string concatenatedTeamIDs = string.Join(",", teamlist.Select(team => team.TeamId.ToString()));

            var countPendingDas = new DASComponent(_configuration).GetPendingDasCount(CreaterRole,concatenatedTeamIDs);
            return Ok(new { CountPendingDas  = countPendingDas });
        }
        else
        {
            return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
        }
    }
    [HttpPost("DasApprovedOrRejectForWeb")]
    public IActionResult DasApprovedOrRejectForWeb([FromBody] List<ApprovedOrRejectForWeb> approvedOrRejectForWeb)
    {

        string prefix = string.Empty;
        DASComponent dasComp = new DASComponent(_configuration);
        LoginComponent ERPLoginComp = new LoginComponent(_configuration);
        
        var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
        
        if (!string.IsNullOrEmpty(clientIP))
        {
            Utilities utilities = new Utilities(_configuration);
            prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());
            string userId = utilities.GetUserid(prefix);
            var FilterDas = new DASComponent(_configuration).DasApprovedOrReject(approvedOrRejectForWeb, userId);
            return Ok(FilterDas);
        }
        else
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }
    [HttpPost("DasUserWiseApprovedOrRejectForWeb")]
    public IActionResult DasUserWiseApprovedOrRejectForWeb([FromBody] DD_DAS_Filters_ApprovedOrReject dD_DAS_Filters_ApprovedOrReject)
    {
        string prefix = string.Empty;
        LoginComponent ERPLoginComp = new LoginComponent(_configuration);
        DASComponent dasComp = new DASComponent(_configuration);
        var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

        if (!string.IsNullOrEmpty(clientIP))
        {
            Utilities utilities = new Utilities(_configuration);
            prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());
            string UserRole = utilities.GetUserRole(prefix);
            var FilterDas = new DASComponent(_configuration).DasUserWiseApprovedOrReject(dD_DAS_Filters_ApprovedOrReject, UserRole);
            return Ok(FilterDas);
        }
        else
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }



    [HttpGet("CronJob_CheckAndSkipRequest")]
    public IActionResult CronJob_CheckAndSkipRequest()
    {
        DASComponent dasComponent = new DASComponent(_configuration);

        bool IsRun = dasComponent.cronJob_CheckAndSkipRequest();
        if (IsRun)
        {
            return Ok();
        }
        else
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }

    [HttpGet("CronJob_NotifyUnderperformingDAS")]
    public async Task<IActionResult> CronJob_NotifyUnderperformingDAS()
    {
        DASComponent dasComponent = new DASComponent(_configuration);
        ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
        var underperformingPolicy = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.UnderperformingDASResponsibility);

        enNotificationLabel templateKey = 0;
        object responseValue = null;
        object redirectionDetails = null;

        var underperformings = await dasComponent.CronJob_NotifyUnderperformingDAS();
        if (underperformings!= null && underperformings.Any())
        {
            foreach (var underperforming in underperformings)
            {
                templateKey = enNotificationLabel.ReviewRequiredforUnderperfomingDAS;
                responseValue = new { NOTIFICATION_LABEL = templateKey.ToString(), DAS_ID = underperforming.DasId, DOCTOR = underperforming.CustomerName, TERRITORY_NAME = underperforming.TerritoryName};
                redirectionDetails = new { notificationLabel = (int)templateKey, Id = underperforming.DasId };
                
                var responsiblePerson = cfc.Deserialize<RoleData>(underperformingPolicy.Settings);
                if (responsiblePerson != null && !String.IsNullOrEmpty(responsiblePerson.Role))
                {
                    var Role = new ProjectComponent(_configuration).getRolesByCharacters(responsiblePerson.Role);
                    var tokenList = new NotificationsServices(_configuration).GetFcmTokenByDesignation(Role);
                    var fcmTokens = tokenList.Select(t => t.FcmToken).ToList();

                    try
                    {
                        foreach (var token in fcmTokens)
                        {
                            _logger.LogInformation("CronJob_NotifyUnderperformingDAS sending Notification to {token} started", token);
                            _logger.LogInformation("CronJob_NotifyUnderperformingDAS Notification details(responseValue): {responseValue}", responseValue ?? "No response value available");
                            _logger.LogInformation("CronJob_NotifyUnderperformingDAS Notification details(redirectionDetails): {redirectionDetails}", redirectionDetails ?? "No redirection details available");

                            Task.Run(() => new NotificationsServices(_configuration).SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails));
                            _logger.LogInformation("UpdateDoctorRefusalConsent sending Notification to {token} ended", token);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogInformation("CronJob_NotifyUnderperformingDAS error sending Notification : {error} ", ex.Message);

                    }
                }
            }
            return Ok();
        }
        else
        {
            return StatusCode((int)enStatusCodes.NoContent, ConstantMessages.NOT_FOUND);
        }
    }



    #endregion
}
