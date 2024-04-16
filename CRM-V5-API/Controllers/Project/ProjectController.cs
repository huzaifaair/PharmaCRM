using CRM_V5_API.Models;
using CRM_V5_API.Models.MedicalStore;
using CRM_V5_API.Models.Product;
using CRM_V5_API.Models.Project;
using CRM_V5_API.Models.Security;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;
using static CRM_V5_API.Models.Project.ProjectComponent;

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
        public IActionResult CreateProject([FromBody] ProjectComponent.DAS_DD_Project projectList)
        {
            try
            {
                ProjectComponent PC = new ProjectComponent(_configuration);
                var data = _tokenService.GetUserData();
                var role = data.UserRole;
                if (data != null && role != null)
                {
                    var createProject = PC.CreateProject(projectList, role);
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
        public IActionResult EditProject(int projectId , [FromBody] ProjectComponent.DAS_DD_Project projectData, bool IsApproved)
        {
            try
            {
                ProjectComponent PC = new ProjectComponent(_configuration);
                var data = _tokenService.GetUserData();
                if (data != null && projectData != null)
                {
                    if (IsApproved)
                    {
                        int projectStatus = PC.ApprovedStatusByRole(data.UserRole);
                        projectData.ProjectStatus = projectStatus;
                    }
                    else
                    {
                        int projectStatus = PC.RejectStatusByRole(data.UserRole);
                        projectData.ProjectStatus = projectStatus;
                    }

                    var UpdatedProject = PC.EditProject(projectId, projectData);

                    if (UpdatedProject != null)
                    {
                        string successMessage = ConstantMessages.PROJECT_UPDATED;
                        return Ok(new
                        {
                            updatedProject = UpdatedProject,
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


        [HttpGet("PendingRequestAtMyEnd")]
        [Service.AuthorizeAttribute]
        public IActionResult PendingRequestAtMyEnd(int projectStatusId)
        {
            try
            {
                ProjectComponent PC = new ProjectComponent(_configuration);
                var data = _tokenService.GetUserData();

                if (data != null)
                {
                    var role = data.UserRole;
                    var teamId = data.TeamId;

                    var pendingProjects = PC.GetPendingProjectAtMyEnd(projectStatusId, teamId);
                    if (pendingProjects != null)
                    {
                        return Ok(new
                        {
                            approvedProjects = pendingProjects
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
                        return StatusCode((int)enStatusCodes.BadRequest,, ConstantMessages.GENERIC_ERROR);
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

        [HttpPost("DASCreationForWeb")]
        public IActionResult DASCreationForWeb([FromBody] ProjectComponent.DASCreationForWeb DasData)
        {
            try
            {
                ProjectComponent PC = new ProjectComponent(_configuration);

                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                // var clientIP = "10.10.20.30";
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

                if (!string.IsNullOrEmpty(prefix))
                {
                    var data = _tokenService.GetUserData();
                    var role = data.UserRole;

                    if (data != null && role != null)
                    {
                        var DASCreationForWeb = PC.DASCreationAndProject(DasData, role);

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
