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
        private readonly PrefixHelper _prefixHelper;



        public MedicalStoreController(IConfiguration configuration, ITokenService tokenService, ILogger<MedicalStoreController> logger)
        {
            _configuration = configuration;
            _tokenService = tokenService;
            _logger = logger;
            _prefixHelper = new PrefixHelper(_configuration);
        }

        #region MobileAPIs    


        [HttpGet("GetMedicalStoreForApp")]
        [Service.AuthorizeAttribute]
        public IActionResult GetMedicalStoreForApp()
        {
            _logger.LogInformation("In GetMedicalStore For App ");
            MedicalStoreComponent ms = new MedicalStoreComponent(_configuration);

            var medicalStoreList = ms.GetMedicalStoreList();
            if (medicalStoreList != null)
                return Ok(medicalStoreList);
            else
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
        }

        [HttpGet("GetCustomerDetailsForApp")]
        [Service.AuthorizeAttribute]
        public IActionResult GetCustomerDetailsForApp()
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

        [HttpGet("GetDoctorDetailForApp")]
        [Service.AuthorizeAttribute]
        public IActionResult GetDoctorDetailForApp()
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

        #endregion 

        #region WebAPIs      

        [HttpGet("GetMedicalStore")]
        public IActionResult GetMedicalStore()
        {
            _logger.LogInformation("In GetMedicalStore For WEB ");
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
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


        [HttpGet("GetDoctorDetailForWeb")]
        public IActionResult GetDoctorDetailForWeb()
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


        [HttpGet("GetCustomerDetails")]
        public IActionResult GetCustomerDetails()
        {
            _logger.LogInformation("In GetCustomerDetails For Web ");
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


        #endregion


    }
}
