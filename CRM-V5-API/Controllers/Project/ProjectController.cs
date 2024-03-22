using CRM_V5_API.Models;
using CRM_V5_API.Models.MedicalStore;
using CRM_V5_API.Models.Product;
using CRM_V5_API.Models.Project;
using Microsoft.AspNetCore.Mvc;

namespace CRM_V5_API.Controllers.Project
{
    [Produces("application/json")]
    [Route("api/ProjectManagement")]
    public class ProjectController : ControllerBase
    {
        public readonly IConfiguration _configuration;

        public ProjectController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("CreateProject")]
        [Service.AuthorizeAttribute]
        public IActionResult CreateProject([FromBody] ProjectComponent.DAS_DD_Project projectList)
        {
            try
            {
                ProjectComponent PC = new ProjectComponent(_configuration);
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
                return StatusCode(500, $"An error occurred while Getting the Approved project: {ex.Message}");
            }
        }

        [HttpGet("PendingRequestInMyTerritories")]
        [Service.AuthorizeAttribute]
        public IActionResult PendingRequestInMyTerritories(int TeamId)
        {
            try
            {
                ProjectComponent PC = new ProjectComponent(_configuration);

                var pendingProjects = PC.GetPendingProjectInMyTerritories(TeamId);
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
                return StatusCode(500, $"An error occurred while Getting the Approved project: {ex.Message}");
            }
        }

    }
}
