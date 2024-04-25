using CRM_V5_API.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CRM_V5_API.Models.ConsentForm;
using CRM_V5_API.Models;
using Org.BouncyCastle.Asn1.Pkcs;
using CRM_V5_API.Models.Project;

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
        #region MobileAPIs
        [HttpGet("PendingConsentForm")]
        [Service.Authorize]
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
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                }
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }


        [HttpPost("InsertConsentForm")]
        [Service.Authorize]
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
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                }
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpGet("GetConsentFormPolicy")]
        [Service.Authorize]
        public IActionResult GetConsentFormPolicy(int type)
        {
            try
            {
                ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
                if (type == (int)enConsent.refused)
                {
                    var RecConsentData = cfc.GetConsentFormPolicy(type);
                    return Ok(RecConsentData);
                }
                else if (type == (int)enConsent.recieved)
                {
                    var RecConsentData = cfc.GetConsentFormPolicy(type);
                    return Ok(RecConsentData);
                }
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        #endregion


        #region WebAPIs
        [HttpGet("GetRoles")]
        public IActionResult GetRoles()
        {
            try
            {
                ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
                var roles = cfc.GetAllRoles();
                if (roles != null)
                {
                    return Ok(roles);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                }
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }


        [HttpGet("GetConsentType")]
        public IActionResult GetConsentType()
        {
            try
            {
                ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
                var ConsentType = cfc.GetConsentType();
                if (ConsentType != null)
                {
                    return Ok(ConsentType);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                }
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpGet("GetData")]
        public IActionResult GetData(enRecordconsent consent, string EmpId)
        {
            ProjectComponent PC = new ProjectComponent(_configuration);
            ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
            var role = PC.GetRoleByEmpId(EmpId);

           // cfc.getData(consent,role);


            return Ok(cfc.getData(consent, role));
        }




        #endregion
    }
}
