using CRM_V5_API.Models;
using CRM_V5_API.Models.AcademicService;
using CRM_V5_API.Models.DAS;
using CRM_V5_API.Models.Security;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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


        [HttpPost("CreateAcademicService")]
        [Service.Authorize]
        public IActionResult CreateAcademicService([FromBody] DAS_DD_ACADEMICSERVICE request)
        {
            try
            {
                int.TryParse(_tokenService.GetUserData().UserId, out int userId);
                var response = new AcademicServiceComponent(_configuration).CreateAcademicService(request, userId);
                if (response != null)
                    return Ok(new
                    {
                        response = response,
                        successMessage = "Academic Service Has Been Created"
                    });
                else
                    return BadRequest();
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
                // var clientIP = "10.10.20.30";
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
                // var clientIP = "10.10.20.30";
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
    }

}
