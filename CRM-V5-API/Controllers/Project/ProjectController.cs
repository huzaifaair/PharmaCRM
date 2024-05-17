using CRM_V5_API.Models;
using CRM_V5_API.Models.MedicalStore;
using CRM_V5_API.Models.Product;
using CRM_V5_API.Models.Project;
using CRM_V5_API.Models.Security;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using CRM_V5_API.Claims;


namespace CRM_V5_API.Controllers.Project
{
    [Produces("application/json")]
    [Route("api/ProjectManagement")]
    public class ProjectController : ControllerBase
    {
        public readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;

        public ProjectController(IConfiguration configuration, ITokenService tokenService)
        {
            _configuration = configuration;
            _tokenService = tokenService;
        }

        [HttpPost("CreateProject")]
        [Service.AuthorizeAttribute]
        public IActionResult CreateProject([FromBody] DAS_DD_Project projectList)
        {
            try
            {
                ProjectComponent PC = new ProjectComponent(_configuration);
                var data = _tokenService.GetUserData();
                var UserRole = data.UserRole;
                var createdBy = data.EmployeeId;
                var TeamId = data.TeamId;

                if (data != null && UserRole != null)
                {
                    var createProject = PC.CreateProject(projectList, UserRole, createdBy, TeamId);
                    if (createProject != null)
                    {
                        string successMessage = ConstantMessages.PROJECT_SUCCESS;
                        return Ok(new
                        {
                            createProject = createProject,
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
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpPut("EditProject")]
        [Service.AuthorizeAttribute]
        public IActionResult EditProject(int projectId, [FromBody] EDIT_DAS_DD_Project projectData)
        {
            try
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
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpGet("PendingRequestAtMyEnd")]
        [Service.AuthorizeAttribute]
        public IActionResult PendingRequestAtMyEnd()
        {
            try
            {
                ProjectComponent PC = new ProjectComponent(_configuration);
                var data = _tokenService.GetUserData();

                if (data != null)
                {
                    var role = data.UserRole;
                    int teamId = Convert.ToInt32(data.TeamId);
                    var projectStatusId = PC.GetProjectStatusIdByRole(role);
                    projectStatusId = (int)enApproverAuthority.sm;

                    var pendingProjects = PC.GetPendingProjectAtMyEnd(projectStatusId, teamId);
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
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpGet("GetProjects")]
        [Service.Authorize]
        public IActionResult GetProjects(int status)
        {
            try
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
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }


        [HttpPost("ApprovedRejectProject")]
        [Service.Authorize]
        public IActionResult ApprovedRejectProject(int projectId, bool IsApproved)
        {
            try
            {
                ProjectComponent PC = new ProjectComponent(_configuration);
                var data = _tokenService.GetUserData();
                int projectStatus = 0;
                string message = string.Empty;

                if (IsApproved)
                {
                    projectStatus = PC.ApprovedStatusByRole(data.UserRole);
                    message = ConstantMessages.UPDATE_APPROVED_SUCCESS;
                }
                else
                {
                    projectStatus = PC.RejectStatusByRole(data.UserRole);
                    message = ConstantMessages.UPDATE_REJECT_SUCCESS;
                }
                var approvedReject = PC.AcceptRejectProject(projectId, projectStatus);                
                
                if(approvedReject)
                    return Ok(message);
                else
                    return StatusCode(404, ConstantMessages.UPDATE_STATUS_FAILED);

            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }


        [HttpPost("DASCreationForWeb")]
        public IActionResult DASCreationForWeb([FromBody] DASCreationForWeb DasData)
        {
            try
            {
                ProjectComponent PC = new ProjectComponent(_configuration);
                LoginComponent connectivity = new LoginComponent(_configuration);

                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

                if (!string.IsNullOrEmpty(prefix))
                {
                    var createdBy = DasData.CreatedBy;
                    var UserRole = PC.GetRoleByEmpId(createdBy);
                    UserRole = PC.GetInitials(UserRole);

                    if (UserRole != null)
                    {
                        var DASCreationForWeb = PC.DASCreationAndProject(DasData, UserRole, createdBy);

                        if (DASCreationForWeb != null)
                        {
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


    }
}
