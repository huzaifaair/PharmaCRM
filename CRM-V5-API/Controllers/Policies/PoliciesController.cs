using CRM_V5_API.Models;
using CRM_V5_API.Models.DAS;
using CRM_V5_API.Models.Policies;
using CRM_V5_API.Models.Security;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Ocsp;

namespace CRM_V5_API.Controllers.DAS;

[Produces("application/json")]
[Route("api/PoliciesManagement")]
public class PoliciesController : ControllerBase 
{
    public readonly IConfiguration _configuration;
    public readonly ITokenService _tokenService;

    public PoliciesController(IConfiguration configuration, ITokenService tokenService)
    {
        _configuration = configuration;
        _tokenService = tokenService;
    }
    [HttpPost("DasSuccessfull")]
    public IActionResult DasSuccessfull([FromBody] DasSuccessfullCriteria dasSuccessfullCriteria , string UserId)
    {
        try
        {
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string prefix = string.Empty;
            LoginComponent ERPLoginComp = new LoginComponent(_configuration);
            prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

            if (!string.IsNullOrEmpty(prefix))
            {
                var result = new PoliciesComponent(_configuration).DasSuccessfull(dasSuccessfullCriteria , UserId);
                return Ok(result);
            }
            else
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }

        }
        catch (Exception ex)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }

    [HttpPost("RejectedDas")]
    public IActionResult RejectedDas([FromBody] List<RejectedDas> rejectedDas , string UserId)
    {
        try
        {
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string prefix = string.Empty;
            LoginComponent ERPLoginComp = new LoginComponent(_configuration);
            prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

            if (!string.IsNullOrEmpty(prefix))
            {
                var result = new PoliciesComponent(_configuration).DasRejected(rejectedDas, UserId);
                return Ok(result);
            }
            else
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }

        }
        catch (Exception ex)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }
    [HttpPost("EscalationPolicy")]
    public IActionResult EscalationPolicy([FromBody] EscalationPolicy escalationPolicy, string UserId)
    {
        try
        {
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string prefix = string.Empty;
            LoginComponent ERPLoginComp = new LoginComponent(_configuration);
            prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

            if (!string.IsNullOrEmpty(prefix))
            {
                var result = new PoliciesComponent(_configuration).EscalationPolicy(escalationPolicy, UserId);
                return Ok(result);
            }
            else
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }

        }
        catch (Exception ex)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }
    [HttpPost("ApprovalAuthority")]
    public IActionResult ApprovalAuthority([FromBody] ApprovalAuthority approvalAuthority, string UserId)
    {
        try
        {
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string prefix = string.Empty;
            LoginComponent ERPLoginComp = new LoginComponent(_configuration);
            prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

            if (!string.IsNullOrEmpty(prefix))
            {
                var result = new PoliciesComponent(_configuration).ApprovalAuthority(approvalAuthority, UserId);
                return Ok(result);
            }
            else
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }

        }
        catch (Exception ex)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }
    [HttpGet("GetPoliciesbyId")]
    public IActionResult GetPoliciesbyId(int PolicyId)
    {
        try
        {
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string prefix = string.Empty;
            LoginComponent ERPLoginComp = new LoginComponent(_configuration);
            prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

            if (!string.IsNullOrEmpty(prefix))
            {
                var result = new PoliciesComponent(_configuration).GetPoliciesbyId(PolicyId);
                return Ok(result);
            }
            else
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }

        }
        catch (Exception ex)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }   
    }
}
