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
    public IActionResult DasSuccessfull([FromBody] DasSuccessfullCriteria dasSuccessfullCriteria, string UserId)
    {
        try
        {
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string prefix = string.Empty;
            LoginComponent ERPLoginComp = new LoginComponent(_configuration);
            prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

            if (!string.IsNullOrEmpty(prefix))
            {
                var result = new PoliciesComponent(_configuration).DasSuccessfull(dasSuccessfullCriteria, UserId);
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
            var result = new PoliciesComponent(_configuration).ProofOfReceiptPolicy(proofOfReceiptPolicy, ID);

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
            var result = new PoliciesComponent(_configuration).ConsentFormPolicy(consentForm, ID);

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
            var result = new PoliciesComponent(_configuration).UnderperformingDAS(underperformingDAS, ID);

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
            var result = new PoliciesComponent(_configuration).VendorQuotationPolicy(vendorQuotation, ID);

            return Ok(result);
        }
        catch (Exception)
        {
            return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        }
    }

}
