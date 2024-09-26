using CRM_V5_API.Models;
using CRM_V5_API.Models.AcademicService;
using CRM_V5_API.Models.DAS;
using CRM_V5_API.Models.Project;
using CRM_V5_API.Models.Security;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.Pkcs;

namespace CRM_V5_API.Controllers.AcademicService
{
    [Produces("application/json")]
    [Route("api/AcademicService")]
    public class AcademicServiceController : ControllerBase
    {
        public readonly IConfiguration _configuration;
        public readonly ITokenService _tokenService;
        private readonly PrefixHelper _prefixHelper;

        public AcademicServiceController(IConfiguration configuration, ITokenService tokenService)
        {
            _configuration = configuration;
            _tokenService = tokenService;
            _prefixHelper = new PrefixHelper(configuration);
        }

        [HttpGet("GetAcademicServiceDropdownForApp")]
        [Service.Authorize]
        public IActionResult GetAcademicServiceDropdownForApp()
        {
            var response = new AcademicServiceComponent(_configuration).GetAcademicServiceDropdown();
            if (response != null)
                return Ok(response);
            else
                return BadRequest();
        }



        [HttpPost("CreateAcademicService")]
        public IActionResult CreateAcademicService([FromBody] DAS_DD_ACADEMICSERVICE request)
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var response = new AcademicServiceComponent(_configuration).CreateAcademicService(request);
                if (response != null && string.IsNullOrEmpty(response.ExecptionMsg))
                    return Ok(new
                    {
                        response = response,
                        successMessage = ConstantMessages.CREATE_ACADEMICSERVICE_SUCCESS
                    });
                else if (response != null && !string.IsNullOrEmpty(response.ExecptionMsg))
                {
					return StatusCode((int)enStatusCodes.BadRequest, response.ExecptionMsg);

				}
				else
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.CREATE_ACADEMICSERVICE_FAILED);
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
            }
        }


        [HttpGet("GetAcademicService")]
        public IActionResult GetAcademicService()
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var response = new AcademicServiceComponent(_configuration).GetAcademicService();
                if (response != null)
                    return Ok(new
                    {
                        response = response,
                    });
                else
                    return BadRequest();
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
            }
        }

        [HttpGet("GetAcademicService/dropdown")]
        public IActionResult GetAcademicServiceDropdown()
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var response = new AcademicServiceComponent(_configuration).GetAcademicServiceDropdown();
                if (response != null)
                    return Ok(new
                    {
                        response = response,
                    });
                else
                    return BadRequest();
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
            }
        }

        [HttpPost("AcademicServiceUpdateForWeb")]
        public IActionResult AcademicServiceUpdateForWeb([FromBody] DAS_DD_ACADEMICSERVICE request)
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var response = new AcademicServiceComponent(_configuration).UpdateAcademicService(request);
                if (response != null)
                    return Ok(new
                    {
                        response = response,
                        successMessage = ConstantMessages.CREATE_ACADEMICSERVICE_SUCCESS
                    });
                else
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.UPDATE_ACADEMICSERVICE_FAILED);
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
            }
        }

        [HttpPost("AcademicServiceDeleteForWeb")]
        public IActionResult AcademicServiceDeleteForWeb([FromBody] DAS_DD_ACADEMICSERVICE_REMOVE request)
        {
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var response = new AcademicServiceComponent(_configuration).DeleteAcademicService(request.Id.Value);
                if (response != null)
                    return Ok(new
                    {
                        response = response,
                        successMessage = ConstantMessages.CREATE_ACADEMICSERVICE_SUCCESS
                    });
                else
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.DELETE_ACADEMICSERVICE_FAILED);
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
            }
        }

    }
}
