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
    private readonly PrefixHelper _prefixHelper;


    public PoliciesController(IConfiguration configuration, ITokenService tokenService, ILogger<PoliciesController> logger)
    {
        _configuration = configuration;
        _tokenService = tokenService;
        _logger = logger;
        _prefixHelper = new PrefixHelper(configuration);
    }




    [HttpPost("DasSuccessfull")]
    public IActionResult DasSuccessfull([FromBody] DasSuccessfullCriteria dasSuccessfullCriteria, string UserId)
    {
        try
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new PoliciesComponent(_configuration, _logger).DasSuccessfull(dasSuccessfullCriteria, UserId);
                var response = new
                {
                    Result = result,
                    Message = result ? ConstantMessages.CREATE_DAS_SUCCECCFULL_SUCCESS : ConstantMessages.CREATE_DAS_SUCCECCFULL_FAILURE
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
            }

        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }

    [HttpPost("RejectedDas")]
    public IActionResult RejectedDas([FromBody] List<RejectedDas> rejectedDas, string UserId)
    {
        try
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new PoliciesComponent(_configuration, _logger).DasRejected(rejectedDas, UserId);
                var response = new
                {
                    Result = result,
                    Message = result ? ConstantMessages.CREATE_REJECT_DAS_SUCCESS : ConstantMessages.CREATE_REJECT_DAS_FAILURE
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
            }

        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }
    [HttpPost("EscalationPolicy")]
    public IActionResult EscalationPolicy([FromBody] EscalationPolicy escalationPolicy, string UserId)
    {
        try
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new PoliciesComponent(_configuration, _logger).EscalationPolicy(escalationPolicy, UserId);
                var response = new
                {
                    Result = result,
                    Message = result ? ConstantMessages.CREATE_ESCALATION_POLICY_SUCCESS : ConstantMessages.CREATE_ESCALATION_POLICY_FAILURE
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
            }

        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }
    [HttpPost("ApprovalAuthority")]
    public IActionResult ApprovalAuthority([FromBody] ApprovalAuthority approvalAuthority, string UserId)
    {
        try
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new PoliciesComponent(_configuration, _logger).ApprovalAuthority(approvalAuthority, UserId);
                var response = new
                {
                    Result = result,
                    Message = result ? ConstantMessages.CREATE_APPROVAL_AUTH_SUCCESS : ConstantMessages.CREATE_APPROVAL_AUTH_FAILURE
                };
                return Ok(response); ;
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
            }

        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }
    [HttpPost("Metrics")]
    public IActionResult Metrics([FromBody] Metrics metrics, string UserId)
    {
        try
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new PoliciesComponent(_configuration, _logger).Metrics(metrics, UserId);
                var response = new
                {
                    Result = result,
                    Message = result ? ConstantMessages.CREATE_METRICS_SUCCESS : ConstantMessages.CREATE_METRICS_FAILURE
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
            }

        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }
    
    [HttpGet("GetPoliciesbyId")]
    public IActionResult GetPoliciesbyId(int PolicyId)
    {
        try
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new PoliciesComponent(_configuration, _logger).GetPoliciesbyId(PolicyId);
                return Ok(result);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
            }

        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }
    [HttpGet("GetEmployeebyCode")]
    public IActionResult GetEmployeebyCode(string EmpCode)
    {
        try
        {
            _logger.LogInformation("In GetEmployeebyCode Policies Controller");
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new PoliciesComponent(_configuration, _logger).GetEmployeebyCode(EmpCode);
                return Ok(result);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
            }

        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }
    [HttpGet("GetAllFiscalYear")]
    public IActionResult GetAllFiscalYear()
    {
        try
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new PoliciesComponent(_configuration, _logger).GetAllFiscalYear();
                return Ok(result);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
            }

        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }

    [HttpPost("ProofOfReceiptPolicy")]
    public IActionResult ProofOfReceiptPolicy([FromBody] ProofOfReceiptPolicy proofOfReceiptPolicy, string ID)
    {
        try
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new PoliciesComponent(_configuration, _logger).ProofOfReceiptPolicy(proofOfReceiptPolicy, ID);
                var response = new
                {
                    Result = result,
                    Message = result ? ConstantMessages.CREATE_PROOF_OF_RECEIPT_SUCCESS : ConstantMessages.CREATE_PROOF_OF_RECEIPT_FAILURE
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }


    [HttpPost("ConsentFormPolicy")]
    public IActionResult ConsentFormPolicy([FromBody] ConsentFormPolicy consentForm, string ID)
    {
        try
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new PoliciesComponent(_configuration, _logger).ConsentFormPolicy(consentForm, ID);
                var response = new
                {
                    Result = result,
                    Message = result ? ConstantMessages.CREATE_CONSENT_FORM_SUCCESS : ConstantMessages.CREATE_CONSENT_FORM_FAILURE
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
            }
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
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new PoliciesComponent(_configuration, _logger).UnderperformingDAS(underperformingDAS, ID);
                var response = new
                {
                    Result = result,
                    Message = result ? ConstantMessages.CREATE_UNDERPERFORMING_SUCCESS : ConstantMessages.CREATE_UNDERPERFORMING_FAILURE
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
            }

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
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new PoliciesComponent(_configuration, _logger).VendorQuotationPolicy(vendorQuotation, ID);
                var response = new
                {
                    Result = result,
                    Message = result ? ConstantMessages.CREATE_VENDOR_QUOTATION_SUCCESS : ConstantMessages.CREATE_VENDOR_QUOTATION_FAILURE
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
            }
        }
        catch (Exception)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }

    [HttpPost("ProjectCreationPolicy")]
    public IActionResult ProjectCreationPolicy([FromBody] ProjectCreationPolicy projectCreationPolicy, string ID)
    {
        try
        {
            _logger.LogInformation("In ProjectCreationPolicy Controller");
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new PoliciesComponent(_configuration, _logger).ProjectCreationPolicy(projectCreationPolicy, ID);
                var response = new
                {
                    Result = result,
                    Message = result ? ConstantMessages.CREATE_PROJECT_CREATION_POLICY_SUCCESS : ConstantMessages.CREATE_PROJECT_CREATION_POLICY_FAILURE
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }

    #region Annual Budget Team
    [HttpGet("GetAnnualBudget")]
    public IActionResult GetAnnualBudget(string FiscalYear)
    {
        try
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new PoliciesComponent(_configuration, _logger).GetAnnualBudget(FiscalYear);
                var response = new
                {
                    Result = result,
                    Message = result != null ? ConstantMessages.ANNUAL_BUDGET_GET_SUCCESS : ConstantMessages.ANNUAL_BUDGET_GET_FAILURE
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
            }

        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }
    [HttpPost("AddAnnualBudget")]
    public IActionResult AddAnnualBudget([FromBody]AnnualBudgetRequest request)
    {
        try
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new PoliciesComponent(_configuration, _logger).CreateAnnualBudget(request);
                var response = new
                {
                    Result = result,
                    Message = result ? ConstantMessages.CREATE_ANNUAL_BUDGET_SUCCESS : ConstantMessages.CREATE_ANNUAL_BUDGET_FAILURE
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
            }

        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }
    [HttpPost("UpdateAnnualBudget")]
    public IActionResult UpdateAnnualBudget([FromBody] AnnualBudgetResponse request)
    {
        try
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new PoliciesComponent(_configuration, _logger).UpdateAnnualBudget(request);
                var response = new
                {
                    Result = result,
                    Message = result ? ConstantMessages.ANNUAL_BUDGET_UPDATE_SUCCESS : ConstantMessages.ANNUAL_BUDGET_UPDATE_FAILURE
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
            }

        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }

    [HttpGet("DeleteAnnualBudget")]
    public IActionResult DeleteAnnualBudget(int Id)
    {
        try
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new PoliciesComponent(_configuration, _logger).DeleteAnnualBudget(Id);
                var response = new
                {
                    Result = result,
                    Message = result ? ConstantMessages.ANNUAL_BUDGET_REMOVE_SUCCESS : ConstantMessages.ANNUAL_BUDGET_REMOVE_FAILURE
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
            }

        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }
    #endregion


}
