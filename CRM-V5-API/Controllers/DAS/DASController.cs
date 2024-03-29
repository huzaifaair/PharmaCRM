using CRM_V5_API.Models;
using CRM_V5_API.Models.DAS;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Mvc;

namespace CRM_V5_API.Controllers.DAS;

[Produces("application/json")]
[Route("api/DASManagement")]
public class DASController : ControllerBase
{
    public readonly IConfiguration _configuration;
    public readonly ITokenService _tokenService;

    public DASController(IConfiguration configuration, ITokenService tokenService)
    {
        _configuration = configuration;
        _tokenService = tokenService;
    }

    [HttpPost("CreateDAS")]
    [Service.Authorize]
    public IActionResult CreateDAS([FromBody] DAS_DD_DAS request)
    {
        try
        {
            var createProject = new DASComponent(_configuration).CreateDAS(request);
            if (createProject != null)
                return Ok(new
                {
                    createProject = createProject,
                    successMessage = "DAS Has Been Created"
                });
            else
                return BadRequest();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred while creating the project: {ex.Message}");
        }
    }


    [HttpGet("GetDAS")]
    [Service.Authorize]
    public IActionResult GetDAS(int dasId)
    {
        try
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
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred while creating the project: {ex.Message}");
        }
    }

    [HttpGet("GetPendingDAS/{teamId}")]
    [Service.Authorize]
    public IActionResult GetPendingDAS(int teamId)
    {
        try
        {
            var das = new DASComponent(_configuration).GeDASbyStatus(teamId, enDASStatus.Pending);
            if (das != null)
                return Ok(new
                {
                    das = das
                });
            else
                return BadRequest();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred while creating the project: {ex.Message}");
        }
    }

    [HttpGet("GetApprovedDAS/{teamId}")]
    [Service.Authorize]
    public IActionResult GetApprovedDAS(int teamId)
    {
        try
        {
            var das = new DASComponent(_configuration).GeDASbyStatus(teamId, enDASStatus.Approved);
            if (das != null)
                return Ok(new
                {
                    das = das
                });
            else
                return BadRequest();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred while creating the project: {ex.Message}");
        }
    }

    [HttpGet("GetRejectedDAS/{teamId}")]
    [Service.Authorize]
    public IActionResult GetRejectedDAS(int teamId)
    {
        try
        {
            var das = new DASComponent(_configuration).GeDASbyStatus(teamId, enDASStatus.Rejected);
            if (das != null)
                return Ok(new
                {
                    das = das
                });
            else
                return BadRequest();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred while creating the project: {ex.Message}");
        }
    }



    [HttpGet("ApproveRejectDAS/{dasId}/{isApproved}")]
    [Service.Authorize]
    public IActionResult ApproveRejectDAS(int dasId, bool isApproved)
    {
        try
        {
            var role = _tokenService.GetUserData().UserRole;
            var das = new DASComponent(_configuration).ApproveRejectDAS(role, dasId, isApproved);
            if (das != null)
                return Ok(new
                {
                    das = das,
                    successMessage = "DAS has been Updated"
                });
            else
                return BadRequest();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred while creating the project: {ex.Message}");
        }
    }
}
