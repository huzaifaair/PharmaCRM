using CRM_V5_API.Models;
using CRM_V5_API.Models.ConsentForm;
using CRM_V5_API.Models.DAS;
using CRM_V5_API.Models.DashboardAPIs;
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
    private readonly PrefixHelper _prefixHelper;


    public PoliciesController(IConfiguration configuration, ITokenService tokenService)
    {
        _configuration = configuration;
        _tokenService = tokenService;
        _prefixHelper = new PrefixHelper(configuration);
    }




    [HttpPost("DasSuccessfull")]
    public IActionResult DasSuccessfull([FromBody] DasSuccessfullCriteria dasSuccessfullCriteria, string UserId)
    {
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var result = new PoliciesComponent(_configuration).DasSuccessfull(dasSuccessfullCriteria, UserId);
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

    [HttpPost("RejectedDas")]
    public IActionResult RejectedDas([FromBody] List<RejectedDas> rejectedDas, string UserId)
    {
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var result = new PoliciesComponent(_configuration).DasRejected(rejectedDas, UserId);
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
    [HttpPost("EscalationPolicy")]
    public IActionResult EscalationPolicy([FromBody] EscalationPolicy escalationPolicy, string UserId)
    {
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var result = new PoliciesComponent(_configuration).EscalationPolicy(escalationPolicy, UserId);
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
    [HttpPost("ApprovalAuthority")]
    public IActionResult ApprovalAuthority([FromBody] ApprovalAuthority approvalAuthority, string UserId)
    {
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var result = new PoliciesComponent(_configuration).ApprovalAuthority(approvalAuthority, UserId);
            var response = new
            {
                Result = result,
                Message = result ? ConstantMessages.CREATE_APPROVAL_AUTH_SUCCESS : ConstantMessages.CREATE_APPROVAL_AUTH_FAILURE
            };
            return Ok(response); 
        }
        else
        {
            return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
        }
    }
    [HttpGet("GetAllowedApprovalAuthority")]
    public IActionResult GetAllowedApprovalAuthority()
    {
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var result = new PoliciesComponent(_configuration).GetApprovalAuthorities();
            var response = new
            {
                Result = result,
                Message = result != null ? ConstantMessages.FETCHED_SUCCESS : ConstantMessages.FETCH_DETAIL_FAILED
            };
            return Ok(response); 
        }
        else
        {
            return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
        }
    }

    [HttpPost("Metrics")]
    public IActionResult Metrics([FromBody] Metrics metrics, string UserId)
    {
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var result = new PoliciesComponent(_configuration).Metrics(metrics, UserId);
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
    
    [HttpGet("GetPoliciesbyId")]
    public IActionResult GetPoliciesbyId(int PolicyId)
    {
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var result = new PoliciesComponent(_configuration).GetPoliciesbyId(PolicyId);
            return Ok(result);
        }
        else
        {
            return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
        }
    }
    [HttpGet("GetEmployeebyCode")]
    public IActionResult GetEmployeebyCode(string EmpCode)
    {
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var result = new PoliciesComponent(_configuration).GetEmployeebyCode(EmpCode);
            return Ok(result);
        }
        else
        {
            return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
        }
    }
    [HttpGet("GetAllFiscalYear")]
    public IActionResult GetAllFiscalYear()
    {
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var result = new PoliciesComponent(_configuration).GetAllFiscalYear();
            return Ok(result);
        }
        else
        {
            return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
        }
    }

    [HttpPost("ProofOfReceiptPolicy")]
    public IActionResult ProofOfReceiptPolicy([FromBody] ProofOfReceiptPolicy proofOfReceiptPolicy, string ID)
    {
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var result = new PoliciesComponent(_configuration).ProofOfReceiptPolicy(proofOfReceiptPolicy, ID);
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


    [HttpPost("ConsentFormPolicy")]
    public IActionResult ConsentFormPolicy([FromBody] ConsentFormPolicy consentForm, string ID)
    {
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var result = new PoliciesComponent(_configuration).ConsentFormPolicy(consentForm, ID);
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


    [HttpPost("UnderperformingDAS")]
    public IActionResult UnderperformingDAS([FromBody] UnderperformingDAS underperformingDAS, string ID)
    {
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var result = new PoliciesComponent(_configuration).UnderperformingDAS(underperformingDAS, ID);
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


    [HttpPost("VendorQuotationPolicy")]
    public IActionResult VendorQuotationPolicy([FromBody] VendorQuotationPolicy vendorQuotation, string ID)
    {
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var result = new PoliciesComponent(_configuration).VendorQuotationPolicy(vendorQuotation, ID);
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

    [HttpPost("ProjectCreationPolicy")]
    public IActionResult ProjectCreationPolicy([FromBody] ProjectCreationPolicy projectCreationPolicy, string ID)
    {
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var result = new PoliciesComponent(_configuration).ProjectCreationPolicy(projectCreationPolicy, ID);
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

    [HttpPost("DASChemistChangeAuthority")]
    public IActionResult DASChemistChangeAuthority([FromBody] DASChemistChangeAuthority chemistChnagePolicy, string ID)
    {
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var result = new PoliciesComponent(_configuration).ChemistChangePolicy(chemistChnagePolicy, ID);
            var response = new
            {
                Result = result,
                Message = result ? ConstantMessages.CREATE_CHEMIST_CHANGE_POLICY_SUCCESS : ConstantMessages.CREATE_CHEMIST_CHANGE_POLICY_FAILURE
            };
            return Ok(response);
        }
        else
        {
            return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
        }
    }
    [HttpGet("DASChemistChangeAuthorityRoles")]
    public IActionResult DASChemistChangeAuthorityRoles()
    {
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var data = new DashboardComponent(_configuration).GetEmployeeRoles();
            var result = data.TakeLast(3).ToList();
            var response = new
            {
                Result = result,
                Message = result != null ? ConstantMessages.SUCCESS : ConstantMessages.FETCH_DETAIL_FAILED
            };
            return Ok(response);
        }
        else
        {
            return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
        }
    }

    [HttpPost("EmailIntimationPolicy")]
    public IActionResult EmailIntimationPolicy([FromBody] EmailIntimationPolicy emailIntimationPolicy, string ID)
    {
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var result = new PoliciesComponent(_configuration).EmailIntimationPolicy(emailIntimationPolicy, ID);
            var response = new
            {
                Result = result,
                Message = result ? ConstantMessages.CREATE_EMAIL_INTIMATION_POLICY_SUCCESS : ConstantMessages.CREATE_EMAIL_INTIMATION_POLICY_FAILURE
            };
            return Ok(response);
        }
        else
        {
            return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
        }
    }

    #region Annual Budget Team
    [HttpGet("GetAnnualBudget")]
    public IActionResult GetAnnualBudget(string FiscalYear)
    {
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var result = new PoliciesComponent(_configuration).GetAnnualBudget(FiscalYear);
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
    [HttpPost("AddAnnualBudget")]
    public IActionResult AddAnnualBudget([FromBody]AnnualBudgetRequest request)
    {
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var result = new PoliciesComponent(_configuration).CreateAnnualBudget(request);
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
    [HttpPost("UpdateAnnualBudget")]
    public IActionResult UpdateAnnualBudget([FromBody] AnnualBudgetResponse request)
    {
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var result = new PoliciesComponent(_configuration).UpdateAnnualBudget(request);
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

    [HttpGet("DeleteAnnualBudget")]
    public IActionResult DeleteAnnualBudget(int Id)
    {
        if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
        {
            var result = new PoliciesComponent(_configuration).DeleteAnnualBudget(Id);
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
    #endregion

    [HttpGet("GetEmployeeData")]
    public IActionResult GetEmployeeData()
    {
        try
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var employeeData = new PoliciesComponent(_configuration).GetEmployeeData();
                if (employeeData != null)
                {
                    return Ok(employeeData);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                }
            }
            else
            {
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.CLIENTIP_FETCH_DETAIL_FAILED);
            }

        }
        catch (Exception)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }
}
