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
        public IActionResult CreateProject([FromBody] DAS_DD_Project projectList)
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


        //[HttpGet("GetPendingProjects")]
        //[Service.AuthorizeAttribute]
        //public IActionResult GetPendingProjects()
        //{
        //    try
        //    {
        //        ProjectComponent PC = new ProjectComponent(_configuration);
        //        var pendingProjects = PC.GetProjectByStatus((int)enProjectStatus.Pending);
        //        if (pendingProjects != null)
        //        {
        //            return Ok(new
        //            {
        //                pendingProjects = pendingProjects
        //            });
        //        }
        //        else
        //        {
        //            return BadRequest();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"An error occurred while Getting the Pending project: {ex.Message}");
        //    }
        //}

        //[HttpGet("GetRejectProjects")]
        //[Service.AuthorizeAttribute]
        //public IActionResult GetRejectProjects()
        //{
        //    try
        //    {
        //        ProjectComponent PC = new ProjectComponent(_configuration);
        //        var rejectProjects = PC.GetProjectByStatus((int)enProjectStatus.Reject);
        //        if (rejectProjects != null)
        //        {
        //            return Ok(new
        //            {
        //                rejectProjects = rejectProjects
        //            });
        //        }
        //        else
        //        {
        //            return BadRequest();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"An error occurred while Getting the Reject project: {ex.Message}");
        //    }
        //}

        [HttpGet("ProjectDuration/{id}")]
        //[Service.Authorize]
        public IActionResult ProjectDuration(int id)
        {
            try
            {
                ProjectComponent PC = new ProjectComponent(_configuration);
                var projectDuration = PC.ProjectDuration(id);
                if (projectDuration != 0)
                {
                    return Ok(new
                    {
                        projectDuration = projectDuration
                    });
                }
                else
                {
                    return BadRequest();
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while Getting the Reject project: {ex.Message}");
            }
        }


        [HttpGet("GetApprovedProjects")]
        [Service.AuthorizeAttribute]
        public IActionResult GetApprovedProjects()
        {
            try
            {
                ProjectComponent PC = new ProjectComponent(_configuration);
                var approvedProjects = PC.GetProjectByStatus((int)enProjectStatus.Approved);
                if (approvedProjects != null)
                {
                    return Ok(new
                    {
                        approvedProjects = approvedProjects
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
