using CRM_V5_API.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CRM_V5_API.Models.ConsentForm;

namespace CRM_V5_API.Controllers.ConsentForm
{
    [Produces("application/json")]
    [Route("api/ConsentForm")]
    public class ConsentFormController : ControllerBase
    {
        public readonly IConfiguration _configuration;
        public readonly ITokenService _tokenService;

        public ConsentFormController(IConfiguration configuration, ITokenService tokenService)
        {
            _configuration = configuration;
            _tokenService = tokenService;
        }

        [HttpGet("PendingConsentForm")]
        //[Service.Authorize]
        public IActionResult PendingConsentForm()
        {
            try
            {
                ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
                var ConsentData = cfc.GetConsentForm();
                if (ConsentData != null)
                {
                    return Ok(ConsentData);
                }
                else
                {

                    return StatusCode(404, "Failed to Get Pending Consent Form ");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while Pending Consent Form Policy : {ex.Message}");
            }
        }


        [HttpPost("InsertConsentForm")]
        //[Service.Authorize]
        public IActionResult InsertConsentForm([FromBody] ConsentFormComponent.ConsentForm consentForm, int consentFormType)
        {
            try
            {
                ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
                string message = string.Empty;
                var ConsentData = cfc.InsertConsentForm(consentForm, consentFormType);
                if (ConsentData != null)
                {
                    return Ok(ConsentData);
                }
                else
                {
                    return StatusCode(404, "Failed to Insert Consent Form Policy");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while Inserting the Consent Form Policy : {ex.Message}");
            }
        }

    }
}
