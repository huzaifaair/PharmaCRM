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
        [Service.Authorize]
        public async Task< IActionResult> CreateProject([FromBody] DAS_DD_Project projectList)
        {
            ProjectComponent PC = new ProjectComponent(_configuration);
            NotificationsServices notification = new NotificationsServices(_configuration);
            EmailComponent email = new EmailComponent(_configuration);

            enNotificationLabel templateKey = 0;
            object responseValue = null;
            object redirectionDetails = null;
            var roleForStatus = string.Empty;
            var data = _tokenService.GetUserData();
            var UserRole = data.UserRole;
            var createdBy = data.EmployeeId;
            var TeamId = data.TeamId;

            var policies = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ProjectCreationPolicy);
            var IsMatch = ProjectComponent.RoleList(policies.Settings);

            if (IsMatch.Count > 0)
            {
                if (IsMatch.Contains((int)enCreationPolicy.ALL) || IsMatch.Contains((int)enCreationPolicy.SPO) || IsMatch.Contains((int)enCreationPolicy.DSM))
                {
                    if (data != null && UserRole != null)
                    {
                        var createProject = PC.CreateProject(projectList, UserRole, createdBy, TeamId);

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

                        var policy = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ApprovalAuthority);
                        var roles = ProjectComponent.IsRoleMatch(policy.Settings);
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
                            foreach (var token in fcmTokens)
                            {
                                notificationModel = await notification.SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails);
                            }
                        }
                        catch (Exception ex)
                        {
                            notificationStatus = $"Error sending notification: {ex.Message}";
                            Console.WriteLine(notificationStatus);
                        }
                        bool emailSent = await email.SendEmailAsync(data.EmployeeId, data.UserId, 1, createProject.ProjectId, "Dascreationandapproval", (int)enEmail_Notifications.ProjectCreation, data.EmployeeId);
                        bool emailSentFellowApprover = await email.SendEmailAsync(data.EmployeeId, data.UserId, 1, createProject.ProjectId, "Dascreationandapproval", (int)enEmail_Notifications.ProjectCreationFellowApprover, data.EmployeeId);
                        
                        if (createProject != null)
                        {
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
        public async Task<IActionResult> PendingRequestAtMyEnd()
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
                        return Ok(new
                        {
                            PendingProjects = pendingProjects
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


        [HttpGet("GetProjects")]
        [Service.Authorize]
        public async Task<IActionResult> GetProjects(int status)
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

                var GetProjects = await PC.GetProjectList(teamId, roleUser, status, ids);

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
                bool emailDAS1 = new EmailComponent(_configuration).SendEmail(userData.EmployeeId, "pharmacrm.user", 1, projectId, "Dascreationandapproval", (int)enEmail_Notifications.ProjectReject, userData.EmployeeId);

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
                    notificationModel = await notification.SendNotificationToMultiple(token, templateKey, responseValue, redirectionDetails);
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
