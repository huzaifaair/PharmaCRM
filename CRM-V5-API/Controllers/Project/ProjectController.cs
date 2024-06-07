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


namespace CRM_V5_API.Controllers.Project
{
    [Produces("application/json")]
    [Route("api/ProjectManagement")]
    public class ProjectController : ControllerBase
    {
        public readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;
        private readonly PrefixHelper _prefixHelper;

        public ProjectController(IConfiguration configuration, ITokenService tokenService)
        {
            _configuration = configuration;
            _tokenService = tokenService;
            _prefixHelper = new PrefixHelper(configuration);
        }

        [HttpPost("CreateProject")]
        [Service.AuthorizeAttribute]
        public IActionResult CreateProject([FromBody] DAS_DD_Project projectList)
        {
            ProjectComponent PC = new ProjectComponent(_configuration);
            NotificationsServices notification = new NotificationsServices(_configuration);
            enNotificationLabel templateKey = 0;
            object responseValue = null;
            object redirectionDetails = null;
            var data = _tokenService.GetUserData();
            var UserRole = data.UserRole;
            var createdBy = data.EmployeeId;
            var TeamId = data.TeamId;

            var policies = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ProjectCreationPolicy);
            var IsMatch = ProjectComponent.RoleList(policies.Settings);

            if (IsMatch.Count > 0)
            {
                if (IsMatch[0] == (int)enCreationPolicy.ALL || IsMatch[1] == (int)enCreationPolicy.SPO || IsMatch[2] == (int)enCreationPolicy.DSM)
                {
                    if (data != null && UserRole != null)
                    {
                        var createProject = PC.CreateProject(projectList, UserRole, createdBy, TeamId);

                        if (createProject.Teams.Count > 0)
                        {
                            templateKey = enNotificationLabel.NewMulti_TeamProjectRequest;
                            responseValue = new { NOTIFICATION_LABEL = templateKey.ToString(), ROLE_NAME = UserRole.ToUpper(), TEAM = createProject.TeamName, TERRITORY = createProject.TerritoryName, DOCTOR = createProject.CustomerDetail.CustomerName };
                            redirectionDetails = new { notificationLabel = templateKey, Id = createProject.ProjectId };
                        }
                        else
                        {
                            templateKey = enNotificationLabel.NewProjectRequest;
                            responseValue = new { NOTIFICATION_LABEL = templateKey.ToString(), ROLE_NAME = UserRole.ToUpper(), TEAM = createProject.TeamName, TERRITORY = createProject.TerritoryName, DOCTOR = createProject.CustomerDetail.CustomerName };
                            redirectionDetails = new { notificationLabel = templateKey, Id = createProject.ProjectId };
                        }
                        
                        var nextRole = PC.GetNextRole(UserRole);
                        var role =   PC.getRolesByCharacters(nextRole);
                        var tokenList = notification.getFcmTokenByDesignation(role);
                        var fcmTokens = tokenList.Select(t => t.FcmToken).ToList();
                        var notificationModel = notification.SendNotificationToMultiple(fcmTokens, templateKey, responseValue, redirectionDetails);

                        if (createProject != null)
                        {
                            string successMessage = ConstantMessages.PROJECT_SUCCESS;
                            return Ok(new
                            {
                                createProject = createProject,
                                successMessage = successMessage,
                                notify = notificationModel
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
                    return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.RESTRICTED_MSG);
                }
            }
            else
            {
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
        public IActionResult PendingRequestAtMyEnd()
        {
            ProjectComponent PC = new ProjectComponent(_configuration);
            var data = _tokenService.GetUserData();

            if (data != null)
            {
                var role = data.UserRole;
                var projectStatusId = ProjectComponent.GetProjectStatusIdByPolicy(role);
                var pendingProjects = PC.GetPendingProjectAtMyEnd(projectStatusId);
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
            else
            {
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
            }
        }


        [HttpGet("GetProjectById")]
        [Service.Authorize]
        public IActionResult GetProjectById(int ProjectId)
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


        [HttpGet("GetProjects")]
        [Service.Authorize]
        public IActionResult GetProjects(int status)
        {
            ProjectComponent PC = new ProjectComponent(_configuration);
            var data = _tokenService.GetUserData();
            if (data != null)
            {
                var teamId = data.TeamId;
                var roleUser = data.UserRole;

                var GetProjects = PC.GetProjectList(teamId, roleUser, status);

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


        [HttpPost("ApprovedRejectProject")]
        [Service.Authorize]
        public IActionResult ApprovedRejectProject(int projectId, bool IsApproved)
        {
            ProjectComponent PC = new ProjectComponent(_configuration);
            NotificationsServices notification = new NotificationsServices(_configuration);
            var userData = _tokenService.GetUserData();
            var projectData = PC.GetProjectById(projectId);
            enNotificationLabel templateKey = 0;
            object responseValue = null;
            object redirectionDetails = null;
            var UserRole = userData.UserRole;
            int EmpId = projectData.CreatedBy;
            
            int projectStatus = 0;
            string message = string.Empty;

            if (IsApproved)
            {               
                templateKey = enNotificationLabel.ProjectRequestUpdateForProjectApproval;
                responseValue = new { NOTIFICATION_LABEL = templateKey.ToString(), PROJECT_ID = projectId, ROLE_NAME = UserRole.ToUpper(), TEAM = projectData.TeamName, TERRITORY = projectData.TerritoryName, DOCTOR = projectData.CustomerName };
                redirectionDetails = new { notificationLabel = templateKey, Id = projectId};

                projectStatus = ProjectComponent.ApprovedStatusByRole(UserRole);
                ProjectComponent.EntryLogs(projectId, userData.EmployeeId, projectStatus, UserRole);
                message = ConstantMessages.UPDATE_APPROVED_SUCCESS;
            }
            else
            {
                templateKey = enNotificationLabel.ProjectRequestUpdateForProjectRejection;
                responseValue = new { NOTIFICATION_LABEL = templateKey.ToString(), PROJECT_ID = projectId, ROLE_NAME = UserRole.ToUpper(), TEAM = projectData.TeamName, TERRITORY = projectData.TerritoryName, DOCTOR = projectData.CustomerName };
                redirectionDetails = new { notificationLabel = templateKey, Id = projectId };

                projectStatus = ProjectComponent.RejectStatusByRole(UserRole);
                ProjectComponent.EntryLogs(projectId, userData.EmployeeId, projectStatus, UserRole);
                message = ConstantMessages.UPDATE_REJECT_SUCCESS;
            }
            var approvedReject = PC.AcceptRejectProject(projectId, projectStatus);
            var token = notification.getFcmTokenByEmpId(EmpId);                               
            var notificationModel = notification.SendNotification(token.FcmToken, templateKey, responseValue, redirectionDetails);           
            
            if (approvedReject)
                return Ok(new
                {
                    createProject = approvedReject,
                    successMessage = message,
                    notify = notificationModel
                });
            else
                return StatusCode(404, ConstantMessages.UPDATE_STATUS_FAILED);
        }


        [HttpPost("DASCreationForWeb")]
        public IActionResult DASCreationForWeb([FromBody] DASCreationForWeb DasData)
        {
            try
            {
                ProjectComponent PC = new ProjectComponent(_configuration);

                if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
                {
                    var createdBy = DasData.CreatedBy;
                    var UserRole = PC.GetRoleByEmpId(createdBy);
                    UserRole = PC.GetInitials(UserRole);

                    if (UserRole != null)
                    {
                        var DASCreationForWeb = PC.DASCreationAndProject(DasData, UserRole, createdBy);

                        if (DASCreationForWeb != null)
                        {
                            var MedicalStore = new MedicalStoreComponent(_configuration).SaveMedicalStores(DASCreationForWeb.ProjectId, DASCreationForWeb.CreatedBy.Value, DASCreationForWeb.MedicalStores);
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
    }
}
