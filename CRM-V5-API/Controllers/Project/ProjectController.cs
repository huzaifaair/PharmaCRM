using CRM_V5_API.Models;
using CRM_V5_API.Models.MedicalStore;
using CRM_V5_API.Models.Product;
using CRM_V5_API.Models.Project;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Mvc;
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
                _tokenService.GetUserData();
                var createProject = PC.CreateProject(projectList);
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
                    return BadRequest();
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while creating the project: {ex.Message}");
            }
        }

        [HttpPut("EditProject")]
        [Service.AuthorizeAttribute]
        public IActionResult EditProject(int projectId , [FromBody] DAS_DD_Project projectData)
        {
            try
            {
                ProjectComponent PC = new ProjectComponent(_configuration);
                var role = _tokenService.GetUserData();                
                int projectStatus = PC.ApprovedStatusByRole(role.UserRole);
                projectData.ProjectStatus = projectStatus;

                if (projectData == null)                
                    return BadRequest("Project data is missing in the request body.");
                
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
                    return BadRequest("Failed to update project.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while Edit the project: {ex.Message}");
            }
        }


        [HttpGet("PendingRequestAtMyEnd")]
        [Service.AuthorizeAttribute]
        public IActionResult PendingRequestAtMyEnd(int projectStatusId, int TeamId)
        {
            try
            {
                ProjectComponent PC = new ProjectComponent(_configuration);

                var pendingProjects = PC.GetPendingProjectAtMyEnd(projectStatusId, TeamId);
                if (pendingProjects != null)
                {
                    return Ok(new
                    {
                        approvedProjects = pendingProjects
                    });
                }
                else
                {
                    return BadRequest();
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while Getting the pending reques at my end project: {ex.Message}");
            }
        }

    }
}
