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
    private readonly IConfiguration _configuration;
    private readonly ITokenService _tokenService;
    private readonly ILogger<PoliciesController> _logger;

    public PoliciesController(IConfiguration configuration, ITokenService tokenService , ILogger<PoliciesController> logger)
    {
        _configuration = configuration;
        _tokenService = tokenService;
        _logger = logger;
    }
    [HttpPost("DasSuccessfull")]
    public IActionResult DasSuccessfull([FromBody] DasSuccessfullCriteria dasSuccessfullCriteria , string UserId)
    {
        try
        {
            _logger.LogInformation("In Das successfull.");
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string prefix = string.Empty;
            LoginComponent ERPLoginComp = new LoginComponent(_configuration);
            prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

            if (!string.IsNullOrEmpty(prefix))
            {
                var result = new PoliciesComponent(_configuration , _logger).DasSuccessfull(dasSuccessfullCriteria , UserId);
                return Ok(result);
            }
            else
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }

        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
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
                var result = new PoliciesComponent(_configuration, _logger).DasRejected(rejectedDas, UserId);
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
                var result = new PoliciesComponent(_configuration, _logger).EscalationPolicy(escalationPolicy, UserId);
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
                var result = new PoliciesComponent(_configuration, _logger).ApprovalAuthority(approvalAuthority, UserId);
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
    [HttpPost("Metrics")]
    public IActionResult Metrics([FromBody] Metrics metrics, string UserId)
    {
        try
        {
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string prefix = string.Empty;
            LoginComponent ERPLoginComp = new LoginComponent(_configuration);
            prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

            if (!string.IsNullOrEmpty(prefix))
            {
                var result = new PoliciesComponent(_configuration , _logger).Metrics(metrics, UserId);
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
    [HttpPost("AnnualBudget")]
    public IActionResult AnnualBudget([FromBody] AnnualBudget annualBudget, string UserId)
    {
        try
        {
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string prefix = string.Empty;
            LoginComponent ERPLoginComp = new LoginComponent(_configuration);
            prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

            if (!string.IsNullOrEmpty(prefix))
            {
                var result = new PoliciesComponent(_configuration , _logger).AnnualBudget(annualBudget, UserId);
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
                var result = new PoliciesComponent(_configuration, _logger).GetPoliciesbyId(PolicyId);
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
    [HttpGet("GetEmployeebyCode")]
    public IActionResult GetEmployeebyCode(string EmpCode)
    {
        try
        {
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string prefix = string.Empty;
            LoginComponent ERPLoginComp = new LoginComponent(_configuration);
            prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

            if (!string.IsNullOrEmpty(prefix))
            {
                var result = new PoliciesComponent(_configuration, _logger).GetEmployeebyCode(EmpCode);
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
    [HttpGet("GetAllFiscalYear")]
    public IActionResult GetAllFiscalYear()
    {
        try
        {
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string prefix = string.Empty;
            LoginComponent ERPLoginComp = new LoginComponent(_configuration);
            prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

            if (!string.IsNullOrEmpty(prefix))
            {
                var result = new PoliciesComponent(_configuration , _logger).GetAllFiscalYear();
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

    [HttpPost("ProofOfReceiptPolicy")]
    public IActionResult ProofOfReceiptPolicy([FromBody] ProofOfReceiptPolicy proofOfReceiptPolicy, string ID)
    {
        try
        {
            var result = new PoliciesComponent(_configuration, _logger).ProofOfReceiptPolicy(proofOfReceiptPolicy, ID);

            return Ok(result);
        }
        catch (Exception)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }        
    }


    [HttpPost("ConsentFormPolicy")]
    public IActionResult ConsentFormPolicy([FromBody] ConsentFormPolicy consentForm, string ID)
    {
        try
        {
            var result = new PoliciesComponent(_configuration, _logger).ConsentFormPolicy(consentForm, ID);

            return Ok(result);
        }
        catch (Exception)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }


    [HttpPost("UnderperformingDAS")]
    public IActionResult UnderperformingDAS([FromBody] UnderperformingDAS underperformingDAS, string ID)
    {
        try
        {
            var result = new PoliciesComponent(_configuration, _logger).UnderperformingDAS(underperformingDAS, ID);

            return Ok(result);
        }
        catch (Exception)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }




    [HttpPost("VendorQuotationPolicy")]
    public IActionResult VendorQuotationPolicy([FromBody] VendorQuotationPolicy vendorQuotation, string ID)
    {
        try
        {
            var result = new PoliciesComponent(_configuration, _logger).VendorQuotationPolicy(vendorQuotation, ID);

            return Ok(result);
        }
        catch (Exception)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }

}
