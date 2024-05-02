using CRM_V5_API.Models.MedicalStore;
using CRM_V5_API.Models.Modules.Setup;
using CRM_V5_API.Models.Product;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CRM_V5_API.Models;
using CRM_V5_API.Models.Security;

namespace CRM_V5_API.Controllers.MedicalStore
{
    [Produces("application/json")]
    [Route("api/MedicalStoreManagement")]
    public class MedicalStoreController : ControllerBase
    {
        public readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;

        public MedicalStoreController(IConfiguration configuration, ITokenService tokenService)
        {
            _configuration = configuration;
            _tokenService = tokenService;
        }

        #region MobileAPIs    


        [HttpGet("GetMedicalStoreForApp")]
        [Service.AuthorizeAttribute]
        public IActionResult GetMedicalStoreForApp()
        {
            try
            {

                MedicalStoreComponent ms = new MedicalStoreComponent(_configuration);

                var MedicalStoreData = ms.GetMedicalStoreList();
                if (MedicalStoreData != null)
                    return Ok(MedicalStoreData);
                else
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);

            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpGet("GetCustomerDetailsForApp")]
        [Service.AuthorizeAttribute]
        public IActionResult GetCustomerDetailsForApp()
        {
            try
            {
                MedicalStoreComponent MSC = new MedicalStoreComponent(_configuration);
                var teamlist = MSC.GetCustomerDetailsForApp();
                if (teamlist != null)
                {
                    return Ok(teamlist);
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

        [HttpGet("GetDoctorDetailForApp")]
        [Service.AuthorizeAttribute]
        public IActionResult GetDoctorDetailForApp()
        {
            try
            {
                MedicalStoreComponent MSC = new MedicalStoreComponent(_configuration);
                var teamlist = MSC.GetDoctorDetailForDasApp();
                if (teamlist != null)
                {
                    return Ok(teamlist);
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

        #endregion 

        #region WebAPIs      

        [HttpGet("GetMedicalStore")]
        public IActionResult GetMedicalStore()
        {
            try
            {
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

                if (!string.IsNullOrEmpty(prefix))
                {
                    MedicalStoreComponent ms = new MedicalStoreComponent(_configuration);

                    var MedicalStoreData = ms.GetMedicalStoreList();
                    if (MedicalStoreData != null)
                        return Ok(MedicalStoreData);
                    else
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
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


        [HttpGet("GetCustomerDetails")]
        public IActionResult GetCustomerDetails()
        {
            try
            {
                MedicalStoreComponent MSC = new MedicalStoreComponent(_configuration);
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

                if (!string.IsNullOrEmpty(prefix))
                {
                    var teamlist = MSC.GetCustomerDetailForWeb();
                    if (teamlist != null)
                    {
                        return Ok(teamlist);
                    }
                    else
                    {
                        return StatusCode(404, $"Not Found:");
                    }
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
        #endregion


    }
}
