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

        public AcademicServiceController(IConfiguration configuration, ITokenService tokenService)
        {
            _configuration = configuration;
            _tokenService = tokenService;
        }

        [HttpGet("GetAcademicServiceDropdownForApp")]
        [Service.Authorize]
        public IActionResult GetAcademicServiceDropdownForApp()
        {
            try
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
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }



        [HttpPost("CreateAcademicService")]
        public IActionResult CreateAcademicService([FromBody] DAS_DD_ACADEMICSERVICE request)
        {
            try
            {
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());
                if (!string.IsNullOrEmpty(prefix))
                {
                    var response = new AcademicServiceComponent(_configuration).CreateAcademicService(request);
                    if (response != null)
                        return Ok(new
                        {
                            response = response,
                            successMessage = ConstantMessages.CREATE_ACADEMICSERVICE_SUCCESS
                        });
                    else
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.CREATE_ACADEMICSERVICE_FAILED);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
                }
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }


        [HttpGet("GetAcademicService")]
        public IActionResult GetAcademicService()
        {
            try
            {
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

                if (!string.IsNullOrEmpty(prefix))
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
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpGet("GetAcademicService/dropdown")]
        public IActionResult GetAcademicServiceDropdown()
        {
            try
            {
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());
                if (!string.IsNullOrEmpty(prefix))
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
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpPost("AcademicServiceUpdateForWeb")]
        public IActionResult AcademicServiceUpdateForWeb([FromBody] DAS_DD_ACADEMICSERVICE request)
        {
            try
            {
                ProjectComponent PC = new ProjectComponent(_configuration);
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());
                if (!string.IsNullOrEmpty(prefix))
                {
                    var response = new AcademicServiceComponent(_configuration).UpdateAcademicService(request);
                    if (response != null)
                        return Ok(new
                        {
                            response = response,
                            successMessage = ConstantMessages.UPDATE_ACADEMICSERVICE_SUCCESS
                        });
                    else
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.UPDATE_ACADEMICSERVICE_FAILED);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
                }
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }
        [HttpPost("AcademicServiceDeleteForWeb")]
        public IActionResult AcademicServiceDeleteForWeb([FromBody] DAS_DD_ACADEMICSERVICE_REMOVE request)
        {
            try
            {
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());
                if (!string.IsNullOrEmpty(prefix))
                {
                    var response = new AcademicServiceComponent(_configuration).DeleteAcademicService(request.Id.Value);
                    if (response != null)
                        return Ok(new
                        {
                            response = response,
                            successMessage = ConstantMessages.DELETE_ACADEMICSERVICE_SUCCESS
                        });
                    else
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.DELETE_ACADEMICSERVICE_FAILED);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
                }
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

    }
}
