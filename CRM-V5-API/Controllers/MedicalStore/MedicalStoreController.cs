using CRM_V5_API.Models.MedicalStore;
using CRM_V5_API.Models.Modules.Setup;
using CRM_V5_API.Models.Product;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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

        [HttpGet("GetMedicalStore")]
        [Service.AuthorizeAttribute]
        public IActionResult GetMedicalStore()
        {
            try
            {
                MedicalStoreComponent ms = new MedicalStoreComponent(_configuration);
                var data = _tokenService.GetUserData();
                
                if (data == null)                
                    return StatusCode(401, "Unauthorized Access");                
                
                var MedicalStoreData = ms.GetMedicalStoreList();
                if (MedicalStoreData != null)
                    return Ok(MedicalStoreData);
                else
                    return StatusCode(404, "Not Found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while fetch the Medical Store details: {ex.Message}");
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
                    return StatusCode(404, $"Not Found:");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while Fetching the Teams for Web: {ex.Message}");
            }
        }



        [HttpGet("GetCustomerDetails")]
        [Service.AuthorizeAttribute]
        public IActionResult GetCustomerDetails()
        {
            try
            {
                MedicalStoreComponent MSC = new MedicalStoreComponent(_configuration);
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
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while Fetching the Teams for Web: {ex.Message}");
            }
        }

    }
}
