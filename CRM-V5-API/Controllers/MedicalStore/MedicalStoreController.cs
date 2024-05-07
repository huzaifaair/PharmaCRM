using CRM_V5_API.Models.MedicalStore;
using CRM_V5_API.Models.Modules.Setup;
using CRM_V5_API.Models.Product;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CRM_V5_API.Models;
using CRM_V5_API.Models.Security;
using CRM_V5_API.Controllers.DAS;

namespace CRM_V5_API.Controllers.MedicalStore
{
    [Produces("application/json")]
    [Route("api/MedicalStoreManagement")]
    public class MedicalStoreController : ControllerBase
    {
        public readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;
        private readonly ILogger<MedicalStoreController> _logger;


        public MedicalStoreController(IConfiguration configuration, ITokenService tokenService, ILogger<MedicalStoreController> logger)
        {
            _configuration = configuration;
            _tokenService = tokenService;
            _logger = logger;
        }

        #region MobileAPIs    


        [HttpGet("GetMedicalStoreForApp")]
        [Service.AuthorizeAttribute]
        public IActionResult GetMedicalStoreForApp()
        {
            try
            {
                _logger.LogInformation("In GetMedicalStore For App ");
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
                _logger.LogInformation("In GetCustomerDetails For App ");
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
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpGet("GetDoctorDetailForApp")]
        [Service.AuthorizeAttribute]
        public IActionResult GetDoctorDetailForApp()
        {
            try
            {
                _logger.LogInformation("In GetDoctorDetailForApp");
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
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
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
                _logger.LogInformation("In GetMedicalStore For WEB ");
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
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }


        [HttpGet("GetDoctorDetailForWeb")]
        public IActionResult GetDoctorDetailForWeb()
        {
            try
            {
                _logger.LogInformation("In GetDoctorDetailForApp");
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
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }


        [HttpGet("GetCustomerDetails")]
        public IActionResult GetCustomerDetails()
        {
            try
            {
                _logger.LogInformation("In GetCustomerDetails For Web ");
                MedicalStoreComponent MSC = new MedicalStoreComponent(_configuration);
                var teamlist = MSC.GetCustomerDetailForWeb();
                if (teamlist != null)
                {
                    return Ok(teamlist);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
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
}
