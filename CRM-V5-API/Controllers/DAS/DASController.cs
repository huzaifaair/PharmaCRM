using CRM_V5_API.Models;
using CRM_V5_API.Models.DAS;
using CRM_V5_API.Models.Project;
using CRM_V5_API.Models.Security;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Ocsp;

namespace CRM_V5_API.Controllers.DAS;

[Produces("application/json")]
[Route("api/DASManagement")]
public class DASController : ControllerBase
{
    public readonly IConfiguration _configuration;
    public readonly ITokenService _tokenService;
    private readonly ILogger<PoliciesController> _logger;

    public DASController(IConfiguration configuration, ITokenService tokenService, ILogger<PoliciesController> logger)
    {
        _configuration = configuration;
        _tokenService = tokenService;
        _logger = logger;
    }

    [HttpPost("CreateDAS")]
    [Service.Authorize]
    public IActionResult CreateDAS([FromBody] DAS_DD_DAS request)
    {
        try
        {
            var data = _tokenService.GetUserData();
            var role = data.UserRole;
            var teamId = data.TeamId;
            request.TeamId = teamId;

            var createProject = new DASComponent(_configuration).CreateDAS(request, role);
            if (createProject != null)
                return Ok(new
                {
                    createProject = createProject,
                    successMessage = ConstantMessages.CREATE_DAS_SUCCESS
                });
            else
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.CREATE_DAS_FAILED);
        }
        catch (Exception)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }

    [HttpPut("EditDAS")]
    [Service.Authorize]
    public IActionResult EditDAS(int DasId, [FromBody] EDIT_DAS_DD_DAS editRequest)
    {
        try
        {
            _logger.LogInformation("In Edit DAS");
            var component = new DASComponent(_configuration);
            var editDasdata = component.EditDas(DasId, editRequest);
            if(editDasdata != null)
            {
                return Ok(new
                {
                    EditDasData = editDasdata,
                    successMessage = ConstantMessages.EDIT_DAS_SUCCESS
                });
            }
            else
            {
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.EDIT_DAS_FAILURE);
            }
        }
        catch(Exception ex)
        {
            _logger.LogError(ex.Message);
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }


    [HttpPost("ApproveRejectDASByDasId")]
    [Service.Authorize]
    public IActionResult ApproveRejectDASByDasId(int DasId, bool IsApproved)
    {
        try
        {
            _logger.LogInformation("In Approve Reject DAS");
            DASComponent dasComponent = new DASComponent(_configuration);
            ProjectComponent projectComponent = new ProjectComponent(_configuration);
            var user = _tokenService.GetUserData();
            int projectStatus = 0;
            string message = string.Empty;


            if (IsApproved)
            {
                projectStatus = projectComponent.ApprovedStatusByRole(user.UserRole);
                projectStatus = 3;
                message = ConstantMessages.UPDATE_APPROVED_DAS_SUCCESS;
            }
            else
            {
                projectStatus = projectComponent.RejectStatusByRole(user.UserRole);
                message = ConstantMessages.UPDATE_REJECT_DAS_SUCCESS;
            }
            var result = dasComponent.AcceptRejectDAS(DasId, projectStatus);
            if (result)
                return Ok(message);
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.EDIT_DAS_FAILURE);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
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
        catch (Exception)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }

    [HttpGet("GetPendingDAS")]
    [Service.Authorize]
    public IActionResult GetPendingDAS()
    {
        try
        {
            var data = _tokenService.GetUserData();
            var teamId = data.TeamId;

            var das = new DASComponent(_configuration).GeDASbyStatus(teamId, enDASStatus.Pending);
            if (das != null)
                return Ok(das);
            else
                return BadRequest();
        }
        catch (Exception ex)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }


    [HttpGet("GetPendingDASInTerritories")]
    [Service.Authorize]
    public IActionResult GetPendingDASInTerritories()
    {
        try
        {
            var data = _tokenService.GetUserData();
            var teamId = data.TeamId;

            var das = new DASComponent(_configuration).GeDASInMyTerritories(teamId);

            if (das != null)
                return Ok(das);
            else
                return BadRequest();
        }
        catch (Exception)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }


    [HttpGet("GetApprovedDAS")]
    [Service.Authorize]
    public IActionResult GetApprovedDAS()
    {
        try
        {
            var data = _tokenService.GetUserData();
            var teamId = data.TeamId;
            var das = new DASComponent(_configuration).GeDASbyStatus(teamId, enDASStatus.Approved);
            if (das != null)
                return Ok(das);
            else
                return BadRequest();
        }
        catch (Exception)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }

    [HttpGet("GetRejectedDAS")]
    [Service.Authorize]
    public IActionResult GetRejectedDAS()
    {
        try
        {
            var data = _tokenService.GetUserData();
            var teamId = data.TeamId;
            var das = new DASComponent(_configuration).GeDASbyStatus(teamId, enDASStatus.Rejected);
            if (das != null)
                return Ok(das);
            else
                return BadRequest();
        }
        catch (Exception)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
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
                    successMessage = ConstantMessages.UPDATE_DAS_SUCCESS
                });
            else
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.UPDATE_DAS_FAILED);
        }
        catch (Exception)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }

    [HttpPost("CreateQuotation")]
    [Service.Authorize]
    public IActionResult CreateQuotation(int dasId, [FromBody] List<Quotation> request)
    {
        try
        {
            new DASComponent(_configuration).SaveQuotations(request, dasId);

            return Ok(new
            {
                createProject = ConstantMessages.CREATE_QUOTATION_SUCCESS,
                successMessage = ConstantMessages.CREATE_DAS_SUCCESS
            });
        }
        catch (Exception)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }

    [HttpGet("GetBankName")]
    [Service.Authorize]
    public IActionResult GetBankName()
    {
        try
        {
            var bankName = new DASComponent(_configuration).GetBankNames();
            if (bankName != null)
                return Ok(bankName);
            else
                return BadRequest();
        }
        catch (Exception)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }


    #region WebAPIs

    [HttpGet("GetAllDAS")]
    public IActionResult GetAllDAS(int dasId)
    {
        try
        {
            DASComponent dasComp = new DASComponent(_configuration);
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string prefix = string.Empty;
            LoginComponent ERPLoginComp = new LoginComponent(_configuration);
            prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

            if (!string.IsNullOrEmpty(prefix))
            {
                return Ok();
            }
            else
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }
        catch (Exception)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }



    [HttpGet("GetDasForWeb")]
    public IActionResult GetDasForWeb(int enDASFilter, string CreaterRole = "sm")
    {
        try
        {
            DASComponent dasComp = new DASComponent(_configuration);
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string prefix = string.Empty;
            LoginComponent ERPLoginComp = new LoginComponent(_configuration);
            prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

            if (!string.IsNullOrEmpty(prefix))
            {
                var FilterDas = new DASComponent(_configuration).GetFilterationDAS(enDASFilter, CreaterRole);
                return Ok(FilterDas);
            }
            else
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }
        catch (Exception)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }
    [HttpPost("DasApprovedOrRejectForWeb")]
    public IActionResult DasApprovedOrRejectForWeb([FromBody] List<ApprovedOrRejectForWeb> approvedOrRejectForWeb)
    {
        try
        {
            DASComponent dasComp = new DASComponent(_configuration);
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string prefix = string.Empty;
            LoginComponent ERPLoginComp = new LoginComponent(_configuration);
            prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

            if (!string.IsNullOrEmpty(prefix))
            {
                var FilterDas = new DASComponent(_configuration).DasApprovedOrReject(approvedOrRejectForWeb);
                return Ok(FilterDas);
            }
            else
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }
        catch (Exception)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }
    [HttpGet("DasUserWiseApprovedOrRejectForWeb")]
    public IActionResult DasUserWiseApprovedOrRejectForWeb([FromBody] DD_DAS_Filters_ApprovedOrReject dD_DAS_Filters_ApprovedOrReject)
    {
        try
        {
            DASComponent dasComp = new DASComponent(_configuration);
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string prefix = string.Empty;
            LoginComponent ERPLoginComp = new LoginComponent(_configuration);
            prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

            if (!string.IsNullOrEmpty(prefix))
            {
                var FilterDas = new DASComponent(_configuration).DasUserWiseApprovedOrReject(dD_DAS_Filters_ApprovedOrReject);
                return Ok(FilterDas);
            }
            else
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }
        catch (Exception)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }

    #endregion
}
