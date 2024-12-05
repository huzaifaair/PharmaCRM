using CRM_V5_API.Models;
using CRM_V5_API.Models.MedicalStore;
using CRM_V5_API.Models.Product;
using CRM_V5_API.Models.Project;
using CRM_V5_API.Models.Security;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using CRM_V5_API.Claims;
using CRM_V5_API.NotificationService;
using static CRM_V5_API.Models.Modules.Setup.TeamComponent;
using System.Numerics;
using CRM_V5_API.Models.Policies;
using Org.BouncyCastle.Crypto;
using CRM_V5_API.Models.Email;
using System.Reflection.Emit;
using System.Net.Http;
using CRM_V5_API.Controllers.AcknoledgementDoctorRefusal;
using System.Diagnostics;
using CRM_V5_API.Models.Dashboard.SalesVsTarget;
using static CRM_V5_API.Controllers.Security.SecurityController;
using CRM_V5_API.DataAccess.CommonObjects;
using CRM_V5_API.Models.DAS;
using System.Drawing.Printing;


namespace CRM_V5_API.Controllers.Project
{
    [Produces("application/json")]
    [Route("api/ProjectManagement")]
    public class ProjectController : ControllerBase
    {
        public readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;
        private readonly PrefixHelper _prefixHelper;
        private readonly ILogger<ProjectController> _logger;

        public ProjectController(IConfiguration configuration, ITokenService tokenService, ILogger<ProjectController> logger)
        {
            _configuration = configuration;
            _tokenService = tokenService;
            _prefixHelper = new PrefixHelper(configuration);
            _logger = logger;
        }

        [HttpPost("CreateProject")]
        [Service.Authorize]
        public async Task< IActionResult> CreateProject([FromBody] DAS_DD_Project projectList)
        {
            _logger.LogInformation("CreateProject For App API called");

            string requestCreatedOnString = projectList.RequestCreatedOn.ToString();
            if (!DateTime.TryParse(requestCreatedOnString, out DateTime validDate))
            { 
               return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.INVALID_RequestCreatedOn_DATE_FORMAT);
            }
            Stopwatch stopwatch = new Stopwatch();
            Stopwatch stopwatch2 = new Stopwatch();
            stopwatch.Start();

            #region component Initialization
            ProjectComponent PC = new ProjectComponent(_configuration,_logger);
            NotificationsServices notification = new NotificationsServices(_configuration);
            EmailComponent email = new EmailComponent(_configuration);

            var policies = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ProjectCreationPolicy);
            var IsMatch = ProjectComponent.RoleList(policies.Settings);

            var data = _tokenService.GetUserData();
            var UserRole = data.UserRole;
            var createdBy = data.EmployeeId;
            var TeamId = data.TeamId;

            #endregion


            if (IsMatch.Count > 0)
            {
                if (IsMatch.Contains(enCreationPolicy.ALL.ToString()) || IsMatch.Contains(enCreationPolicy.SPO.ToString()) || IsMatch.Contains(enCreationPolicy.DSM.ToString()))
                {
                    if (data != null && UserRole != null)
                    {
                        var createProject = PC.AddProjectDetails(projectList, UserRole, createdBy, TeamId);
                        if (createProject == null)
                        {
                            return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.CREATE_PROJECT_FAILED);
                        }
                        #region Mobile Notifications
                        enNotificationLabel templateKey = 0;
                        object responseValue = null;
                        object redirectionDetails = null;
                        var roleForStatus = string.Empty;

                        if (createProject.Teams.Count > 0)
                        {
                            templateKey = enNotificationLabel.NewMulti_TeamProjectRequest;
                            responseValue = new { NOTIFICATION_LABEL = templateKey.ToString(), ROLE_NAME = UserRole.ToUpper(), PERFORMEDBY = ProjectComponent.GetEmployeeName(data.EmployeeId) , TEAM = createProject.TeamName, TERRITORY = createProject.TerritoryName, DOCTOR = createProject.CustomerDetail.CustomerName };
                            redirectionDetails = new { notificationLabel = (int)templateKey, Id = createProject.ProjectId };
                        }
                        else
                        {
                            templateKey = enNotificationLabel.NewProjectRequest;
                            responseValue = new { NOTIFICATION_LABEL = templateKey.ToString(), ROLE_NAME = UserRole.ToUpper(), PERFORMEDBY = ProjectComponent.GetEmployeeName(data.EmployeeId), TEAM = createProject.TeamName, TERRITORY = createProject.TerritoryName, DOCTOR = createProject.CustomerDetail.CustomerName };
                            redirectionDetails = new { notificationLabel = (int)templateKey, Id = createProject.ProjectId };
                        }

                        var ApprovalAuthoritypolicy = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ApprovalAuthority);
                        var roles = ProjectComponent.IsRoleMatch(ApprovalAuthoritypolicy.Settings);
                        if (roles != null && roles.Any(role => role.RoleVal == true))
                        {
                            roleForStatus = roles.FirstOrDefault(x => x.RoleVal == true)?.Role;
                        }

                        var role = PC.getRolesByCharacters(roleForStatus);
                        var tokenList = notification.getFcmTokenByDesignation(role);
                        var fcmTokens = tokenList.Select(t => t.FcmToken).ToList();

                        NotificationServiceRequest? notificationModel = null;
                        string notificationStatus = "Notification sent successfully";

                        try
                        {
                            _logger.LogInformation("CreateProject send notification started");
                            _logger.LogInformation("CreateProject send Notification to {number} token(s)", fcmTokens.Count);
                            stopwatch2.Reset();
                            stopwatch2.Start();
                            foreach (var token in fcmTokens)
                            {
                                _logger.LogInformation("CreateProject sending Notification to {token} started", token);
                                _logger.LogInformation("CreateProject Notification details(responseValue): {responseValue}", responseValue ?? "No response value available");
                                _logger.LogInformation("CreateProject Notification details(redirectionDetails): {redirectionDetails}", redirectionDetails ?? "No redirection details available");

                                Task.Run(() => notification.SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails));
                                _logger.LogInformation("CreateProject sending Notification to {token} ended", token);

                                //notificationModel = await notification.SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails);
                            }
                            stopwatch2.Stop();
                            _logger.LogInformation("CreateProject: send notification ended executed in {ExecutionTime} minutes.", stopwatch2.ElapsedMilliseconds / 60000.0);

                        }
                        catch (Exception ex)
                        {
                            notificationStatus = $"Error sending notification: {ex.Message}";
                            stopwatch2.Stop();
                            _logger.LogInformation("CreateProject: send notification ended with error: {error}.", notificationStatus);
                            _logger.LogInformation("CreateProject: send notification ended executed in {ExecutionTime} minutes.", stopwatch2.ElapsedMilliseconds / 60000.0);
                            Console.WriteLine(notificationStatus);
                        }
                        #endregion

                        #region Email Notifications
                        _logger.LogInformation("CreateProject send email started");
                        stopwatch2.Reset();
                        stopwatch2.Start();
                        bool emailSent = await email.SendEmailAsync(data.EmployeeId, data.UserId, 1, createProject.ProjectId, "Dascreationandapproval", (int)enEmail_Notifications.ProjectCreation, data.EmployeeId);
                        bool emailSentFellowApprover = await email.SendEmailAsync(data.EmployeeId, data.UserId, 1, createProject.ProjectId, "Dascreationandapproval", (int)enEmail_Notifications.ProjectCreationFellowApprover, data.EmployeeId);
                        stopwatch2.Stop();
                        _logger.LogInformation("CreateProject: send email ended executed in {ExecutionTime} minutes.", stopwatch2.ElapsedMilliseconds / 60000.0);
                        #endregion
                        
                        if (createProject != null)
                        {
                            stopwatch.Stop();
                            _logger.LogInformation("CreateProject For App API ended With statues OK");

                            string successMessage = ConstantMessages.PROJECT_SUCCESS;
                            return Ok(new
                            {
                                CreateProject = createProject,
                                SuccessMessage = successMessage,
                                NotificationStatus = notificationStatus,
                                NotificationModel = notificationModel,
                                SendProjectEmail = emailSent,
                                SendFellowApproverEmail = emailSentFellowApprover
                            });
                        }
                        else
                        {
                            stopwatch.Stop();
                            _logger.LogInformation("CreateProject For App API ended With statues {error}", ConstantMessages.GENERIC_ERROR);
                            return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.GENERIC_ERROR);
                        }

                    }
                    else
                    {
                        stopwatch.Stop();
                        _logger.LogInformation("CreateProject For App API ended With statues {error}", ConstantMessages.NO_RECORD_FOUND);

                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD_FOUND);
                    }
                }
                else
                {
                    stopwatch.Stop();
                    _logger.LogInformation("CreateProject For App API ended With statues {error}", ConstantMessages.RESTRICTED_MSG);

                    return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.RESTRICTED_MSG);
                }
            }
            else
            {
                stopwatch.Stop();
                _logger.LogInformation("CreateProject For App API ended With statues {error}", ConstantMessages.RESTRICTED_MSG);

                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.RESTRICTED_MSG);
            }
        }

        [HttpPut("EditProject")]
        [Service.AuthorizeAttribute]
        public IActionResult EditProject(int projectId, [FromBody] EDIT_DAS_DD_Project projectData)
        {
            ProjectComponent PC = new ProjectComponent(_configuration);
            var data = _tokenService.GetUserData();
            if (data != null && projectData != null)
            {
                var UpdatedProject = PC.EditProject(projectId, projectData);
                if (UpdatedProject != null)
                {
                    string successMessage = ConstantMessages.UPDATE_PROJECT_SUCCESS;
                    return Ok(new
                    {
                        updatedProject = UpdatedProject,
                        successMessage = successMessage
                    });
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.UPDATE_PROJECT_FAILED);
                }
            }
            else
            {
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD_FOUND);
            }
        }

        [HttpGet("PendingRequestAtMyEnd")]
        [Service.AuthorizeAttribute]
        public async Task<IActionResult> PendingRequestAtMyEnd(int pageNumber = 1, int pageSize = 5)
        {
            try
            {
                LogHelper.Info("In PendingRequestAtMyEnd ");
                ProjectComponent PC = new ProjectComponent(_configuration);
                var data = _tokenService.GetUserData();

                if (data != null)
                {
                    var role = data.UserRole;
                    var projectStatusId = ProjectComponent.GetProjectStatusIdByPolicy(role);               
                    var pendingProjects = await PC.GetPendingProjectAtMyEnd(projectStatusId);
                    LogHelper.Info("Successfully execute Pending Request At My End : ");
                    if (pendingProjects != null)
                    {
                        if (pendingProjects != null)
                        {
                            int totalCount = pendingProjects.Count;
                            var paginatedData = pendingProjects
                                .Skip((pageNumber - 1) * pageSize)
                                .Take(pageSize)
                                .ToList();
                            var result = new PaginatedResult<DAS_DD_ProjectPendingAtMyEnd>(paginatedData, pageNumber, pageSize, totalCount);
                            return Ok(result);
                        }
                        else
                        {
                            return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.FETCH_DETAIL_FAILED);
                        }
                    }
                    else
                    {
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.FETCH_DETAIL_FAILED);
                    }
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                }
            }
            catch (Exception ex)
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.GENERIC_ERROR);
            }
        }


        [HttpGet("GetProjectById")]
        [Service.Authorize]
        public async Task<IActionResult> GetProjectById(int ProjectId)
        {
            ProjectComponent PC = new ProjectComponent(_configuration);
            var pendingProjects = PC.GetProjectById(ProjectId);
            if (pendingProjects != null)
            {
                return Ok(new
                {
                    pendingProjects = pendingProjects
                });
            }
            else
            {
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.FETCH_DETAIL_FAILED);
            }
        }

        [HttpGet("GetPendingProjectsTeams")]
        [Service.Authorize]
        public async Task<IActionResult> GetPendingProjectsTeams(int pageNumber = 1, int pageSize = 5)
        {
            _logger.LogInformation("In GetPendingProjectsTeams");
            var data = _tokenService.GetUserData();
            var teamId = data.TeamId;
            ProjectComponent PC = new ProjectComponent(_configuration);
            var project = await PC.GetPendingProjectsTeams(teamId);
            if (project != null)
            {
                int totalCount = project.Count;
                var paginatedData = project
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                var result = new PaginatedResult<DAS_DD_ProjectPendingAtMyEnd>(paginatedData, pageNumber, pageSize, totalCount);
                return Ok(result);
            }
            else
                return BadRequest();
        }
        [HttpGet("GetProjects")]
        [Service.Authorize]
        public async Task<IActionResult> GetProjects(int status, int pageNumber = 1, int pageSize = 10)
        {
            ProjectComponent PC = new ProjectComponent(_configuration);
            var userData = _tokenService.GetUserData();
            if (userData != null)
            {
                List<int> ids = new List<int>();
                var teamId = userData.TeamId;
                var roleUser = userData.UserRole;
                var EmpId = userData.EmployeeId;
                if (status == (int)enStatusList.Approved)
                {
                    ids = ProjectComponent.GetAcceptStatusIdByRole(userData.UserRole);
                }
                else if (status == (int)enStatusList.Rejected)
                {
                    ids = ProjectComponent.GetRejectStatusIdByRole(userData.UserRole);
                }

                var projects = await PC.GetProjectList(teamId, roleUser, status, ids, EmpId);
               
                if (projects != null)
                {
                    int totalCount = projects.Count;
                    var paginatedData = projects
                        .Skip((pageNumber - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();
                    var result = new PaginatedResult<ProjectDetails>(paginatedData, pageNumber, pageSize, totalCount);
                    return Ok(result);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.FETCH_DETAIL_FAILED);
                }
            }
            else
            {
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
            }
        }

        [HttpPost("ApprovedRejectProject")]
        [Service.Authorize]
        public async Task<IActionResult> ApprovedRejectProject(int projectId, bool isApproved)
        {
            ProjectComponent pc = new ProjectComponent(_configuration);
            NotificationsServices notification = new NotificationsServices(_configuration);
            EmailComponent email = new EmailComponent(_configuration);

            var userData = _tokenService.GetUserData();
            var projectData = await pc.GetProjectById(projectId);

            if (projectData == null)
            {
                return NotFound(new { message = "Project not found" });
            }

            enNotificationLabel templateKey;
            object responseValue;
            object redirectionDetails;
            string userRole = userData.UserRole;
            int empId = projectData.CreatedBy;
            int projectStatus;
            string message;

            if (isApproved)
            {
                // Setup for approval
                templateKey = enNotificationLabel.ProjectRequestUpdateForProjectApproval;
                responseValue = new
                {
                    NOTIFICATION_LABEL = templateKey.ToString(),
                    PROJECT_ID = projectId,
                    ROLE_NAME = userRole.ToUpper(),
                    TEAM = projectData.TeamName,
                    TERRITORY = projectData.TerritoryName,
                    DOCTOR = projectData.CustomerName,
                    PERFORMEDBY = ProjectComponent.GetEmployeeName(userData.EmployeeId)
                };
                redirectionDetails = new { notificationLabel = (int)templateKey, Id = projectId ,  };

                projectStatus = ProjectComponent.ApprovedStatusByRole(userRole);
                ProjectComponent.EntryLogs(projectId, userData.EmployeeId, projectStatus, userRole);
                message = ConstantMessages.UPDATE_APPROVED_SUCCESS;
                if (userRole.ToUpper() == "DSM")
                {
                    string nextRole = ProjectComponent.GetApprovalAuthorityNextRole(userRole);
                    if (!String.IsNullOrEmpty(nextRole)) {
                        int nextEmp = ProjectComponent.NextApprovalUserTeamwise(projectData.ProjectId ,nextRole);

                        bool emailSentFellowApprover = await email.SendEmailAsync(userData.EmployeeId, userData.UserId, 1, projectId, "Dascreationandapproval", (int)enEmail_Notifications.ProjectApprovalDSM, nextEmp);
                    }
                }
            }
            else
            {
                // Setup for rejection
                templateKey = enNotificationLabel.ProjectRequestUpdateForProjectRejection;
                responseValue = new
                {
                    NOTIFICATION_LABEL = templateKey.ToString(),
                    PROJECT_ID = projectId,
                    ROLE_NAME = userRole.ToUpper(),
                    TEAM = projectData.TeamName,
                    TERRITORY = projectData.TerritoryName,
                    DOCTOR = projectData.CustomerName
                };
                redirectionDetails = new { notificationLabel = (int)templateKey, Id = projectId };

                projectStatus = ProjectComponent.RejectStatusByRole(userRole);
                ProjectComponent.EntryLogs(projectId, userData.EmployeeId, projectStatus, userRole);
                bool emailDAS1 = new EmailComponent(_configuration).SendEmail(userData.EmployeeId, userData.UserId, 1, projectId, "Dascreationandapproval", (int)enEmail_Notifications.ProjectReject, userData.EmployeeId);

                message = ConstantMessages.UPDATE_REJECT_SUCCESS;
            }

            var approvedReject = pc.AcceptRejectProject(projectId, projectStatus);

            NotificationServiceRequest? notificationModel = null;
            string notificationStatus = "Notification sent successfully";
            
            var tokenList = notification.getFcmTokenByEmpId(empId);
            var fcmTokens = tokenList.Select(t => t.FcmToken).ToList();
            
            try
            {
                foreach (var token in fcmTokens)
                {
                    _logger.LogInformation("ApprovedRejectProject sending Notification to {token} started", token);
                    _logger.LogInformation("ApprovedRejectProject Notification details(responseValue): {responseValue}", responseValue ?? "No response value available");
                    _logger.LogInformation("ApprovedRejectProject Notification details(redirectionDetails): {redirectionDetails}", redirectionDetails ?? "No redirection details available");

                    Task.Run(() => notification.SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails));
                    _logger.LogInformation("ApprovedRejectProject sending Notification to {token} ended", token);

                    //notificationModel = await notification.SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails);
                }
            }
            catch (Exception ex)
            {
                notificationStatus = $"Error sending notification: {ex.Message}";
                Console.WriteLine(notificationStatus);
            }

            if (approvedReject)
            {
                return Ok(new
                {
                    CreateProject = approvedReject,
                    SuccessMessage = message,
                    NotificationStatus = notificationStatus,
                    NotificationModel = notificationModel
                });
            }
            else
            {
                return StatusCode(404, ConstantMessages.UPDATE_STATUS_FAILED);
            }
        }


        [HttpPost("DASCreationForWeb")]
        public IActionResult DASCreationForWeb([FromBody] DASCreationForWeb DasData)
        {
            try
            {
                ProjectComponent PC = new ProjectComponent(_configuration);
                EmailComponent email = new EmailComponent(_configuration);

                if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
                {
                    var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

                    Utilities Utilities = new Utilities(_configuration);
                    string Prefix = Utilities.GetPrefix(clientIP);
                    string EntUser = Utilities.GetUserid(Prefix);

                    var UserRole = PC.GetRoleByEmpId(DasData.CreatedBy);
                    UserRole = PC.GetInitials(UserRole);

                    if (UserRole != null)
                    {
                        var DASCreationForWeb = PC.DASCreationAndProject(DasData, UserRole, DasData.CreatedBy);

                        if (DASCreationForWeb != null)
                        {
                            var DASDetails = DASCreationForWeb.Project;
                            var DASId = DASCreationForWeb.DASID;
                            var MedicalStore = new MedicalStoreComponent(_configuration).SaveMedicalStores(DASDetails.ProjectId, DASDetails.CreatedBy.Value, DASDetails.MedicalStores);
                        
                            bool emailSent = email.SendEmail(DASDetails.CreatedBy.Value, EntUser, 1, DASDetails.ProjectId, "Dascreationandapproval", (int)enEmail_Notifications.ProjectCreation, DASDetails.CreatedBy.Value);
                            bool emailDAS = email.SendEmail(DASDetails.CreatedBy.Value, EntUser, 1, DASId, "Dascreationandapproval", (int)enEmail_Notifications.DASCreation, DASDetails.CreatedBy.Value);
                            bool emailSentFellowApprover = email.SendEmail(DASDetails.CreatedBy.Value, EntUser, 1, DASId, "Dascreationandapproval", (int)enEmail_Notifications.DASCreationFellowApprover, DASDetails.CreatedBy.Value);
                            if (DASCreationForWeb.Project.ProjectStatusId == (int)enProjectStatus.PendingAtPM || DASCreationForWeb.Project.ProjectStatusId == (int)enProjectStatus.PendingAtBUH || DASCreationForWeb.Project.ProjectStatusId == (int)enProjectStatus.PendingAtTH || DASCreationForWeb.Project.ProjectStatusId == (int)enProjectStatus.PendingAtTD)
                            {
                                bool emailSentApprover = new EmailComponent(_configuration).SendEmail(DASDetails.CreatedBy.Value, EntUser, 1, DASId, "Dascreationandapproval", (int)enEmail_Notifications.DASCreationPMOrHigherAuthority, DASDetails.CreatedBy.Value);
                            }
                            string successMessage = ConstantMessages.DAS_PROJECT_SUCCESS;
                            return Ok(new
                            {
                                createProject = DASCreationForWeb,
                                successMessage = successMessage
                            });
                        }
                        else
                        {
                            return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.GENERIC_ERROR);
                        }
                    }
                    else
                    {
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD_FOUND);
                    }
                }
                else
                {
                    return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
                }
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpPost("GetDASTeamDetails")]
        public IActionResult GetDASTeamDetails([FromBody] DASTeamDetailsRequest request)
        {
            ProjectComponent PC = new ProjectComponent(_configuration);

            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {

                var TeamDetails = PC.getTeamDetails(request);
                if (TeamDetails != null)
                {
                    string successMessage = ConstantMessages.ANNUAL_BUDGET_GET_SUCCESS;
                    return Ok(new
                    {
                        data = TeamDetails,
                        successMessage = successMessage
                    });
                }
                else
                {
                    return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.GENERIC_ERROR);
                }
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
            }


        }




        [HttpGet("GetProjectsByStatuses")]
        [Service.Authorize]
        public IActionResult GetProjectsByStatuses(int status)
        {
            ProjectComponent PC = new ProjectComponent(_configuration);
            var userData = _tokenService.GetUserData();
            if (userData != null)
            {
                List<int> ids = new List<int>();
                var teamId = userData.TeamId;
                var roleUser = userData.UserRole;

                if (status == (int)enStatusList.Approved)
                {
                    ids = ProjectComponent.GetAcceptStatusIdByRole(userData.UserRole);
                }
                else if (status == (int)enStatusList.Rejected)
                {
                    ids = ProjectComponent.GetRejectStatusIdByRole(userData.UserRole);
                }
                
                var GetProjects = PC.GetProjectListByStatusList(teamId, roleUser, status, ids);

                if (GetProjects != null)
                {
                    return Ok(new
                    {
                        rejectProjectList = GetProjects
                    });
                }
                else
                {
                    return StatusCode(404, ConstantMessages.FETCH_DETAIL_FAILED);
                }
            }
            else
            {
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
            }
        }
    }
}
