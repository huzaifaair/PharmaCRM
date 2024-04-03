using CRM_V5_API.Models;
using CRM_V5_API.Models.MedicalStore;
using CRM_V5_API.Models.Product;
using CRM_V5_API.Models.Project;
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
        public IActionResult CreateProject([FromBody] DAS_DD_Project projectList)
        {
            try
            {
                ProjectComponent PC = new ProjectComponent(_configuration);
                var data = _tokenService.GetUserData();
                var role = data.UserRole;
                if (data != null && role!=null)
                {
                    var createProject = PC.CreateProject(projectList, role);
                    if (createProject != null)
                    {
                        string successMessage = "Project Has Been Created ";
                        return Ok(new
                        {
                            createProject = createProject,
                            successMessage = successMessage
                        });
                    }
                    else
                    {
                        return StatusCode(404,"Failed to create a project.");
                    }
                }
                else
                {
                    return StatusCode(404, "Not Found");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while creating the project: {ex.Message}");
            }
        }

        [HttpPut("EditProject")]
        [Service.AuthorizeAttribute]
        public IActionResult EditProject(int projectId , [FromBody] DAS_DD_Project projectData, bool IsApproved)
        {
            try
            {
                ProjectComponent PC = new ProjectComponent(_configuration);
                var data = _tokenService.GetUserData();
                if (data != null && projectData!=null) {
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
                        string successMessage = "Project has been updated successfully.";
                        return Ok(new
                        {
                            updatedProject = UpdatedProject,
                            successMessage = successMessage
                        });
                    }
                    else
                    {
                        return StatusCode(404, "Failed to update project.");
                    }
                }
                else
                {
                    return StatusCode(404, "Not Found.");
                }               
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while Edit the project: {ex.Message}");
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
                        return StatusCode(404, "Failed to fetch the details");
                    }
                }
                else
                {
                    return StatusCode(404,"Not Found");
                }
                
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while Getting the pending reques at my end project: {ex.Message}");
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
                        return StatusCode(404, "Failed to fetch the Details of Projects");
                    }
                }
                else
                {
                    return StatusCode(404, "Not Found");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while Getting the Details of project: {ex.Message}");
            }
        }

        [HttpPost("DASCreationForWeb")]
      //  [Service.AuthorizeAttribute]
        public IActionResult DASCreationForWeb([FromBody] DASCreationForWeb DasData)
        {
            try
            {
                ProjectComponent PC = new ProjectComponent(_configuration);
                var data = _tokenService.GetUserData();
                var role = data.UserRole;
                
                if (data != null && role != null)
                {
                    role = "sm";
                    var DASCreationForWeb = PC.DASCreationAndProject(DasData, role);

                    if (DASCreationForWeb != null)
                    {
                        string successMessage = "DASCreationForWeb Project Has Been Created ";
                        return Ok(new
                        {
                            createProject = DASCreationForWeb,
                            successMessage = successMessage
                        });
                    }
                    else
                    {
                        return StatusCode(404, "Failed to create a DASCreationForWeb.");
                    }
                }
                else
                {
                    return StatusCode(404, "Not Found");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while creating the DAS Creation For Web: {ex.Message}");
            }
        }



    }
}
