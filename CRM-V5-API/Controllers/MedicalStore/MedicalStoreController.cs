using CRM_V5_API.Models.MedicalStore;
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
        public IActionResult GetMedicalStore(string token)
        {

            MedicalStoreComponent ms = new MedicalStoreComponent(_configuration);
            var MedicalStoreData = ms.GetMedicalStoreList();
            return Ok(MedicalStoreData);
        }

        [HttpGet("GetCustomerDetails")]
        [Service.AuthorizeAttribute]
        public IActionResult GetCustomerDetails()
        {

            MedicalStoreComponent ms = new MedicalStoreComponent(_configuration);
            _tokenService.GetUserData();
            var customerDetail = ms.GetCustomerDetails();
            return Ok(customerDetail);
        }

    }
}
