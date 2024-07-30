using CRM_V5_API.Models;
using CRM_V5_API.Models.Product;
using CRM_V5_API.Models.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static CRM_V5_API.Controllers.Security.SecurityController;

namespace CRM_V5_API.Controllers.Product
{

    [Produces("application/json")]
    [Route("api/ProductManagement")]
    public class ProductController : Controller
    {

        public readonly IConfiguration _configuration;
        private readonly PrefixHelper _prefixHelper;


        public ProductController(IConfiguration configuration)
        {
            _configuration = configuration;
            _prefixHelper = new PrefixHelper(configuration);
        }

        #region MobileAPIs


        [HttpGet("GetProduct")]
        [Service.AuthorizeAttribute]
        public IActionResult GetProduct()
        {
            ProductComponent pc = new ProductComponent(_configuration);
            var productData = pc.GetAllProducts();
            if (productData != null)
            {
                return Ok(productData);
            }
            else
            {
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD_FOUND);
            }
        }

        [HttpGet("GetUnitsAndRate")]
        [Service.AuthorizeAttribute]
        public IActionResult GetUnitsAndRate(string productId)
        {
            ProductComponent pc = new ProductComponent(_configuration);
            var UnitsAndRate = pc.GetUnitsAndRate(productId);
            if (UnitsAndRate != null)
            {
                return Ok(UnitsAndRate);
            }
            else
            {
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD_FOUND);
            }
        }


        [HttpGet("GetTeams")]
        [Service.AuthorizeAttribute]
        public IActionResult GetTeam()
        {
            ProductComponent pc = new ProductComponent(_configuration);
            var TeamData = pc.GetAllTeams();
            if (TeamData != null)
            {
                return Ok(TeamData);
            }
            else
            {
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD_FOUND);
            }
        }      

        [HttpGet("GetFelloApprover/{designationCode}/{teamId}")]
        [Service.AuthorizeAttribute]
        public IActionResult GetFelloApprover(int designationCode, int teamId)
        {
            ProductComponent pc = new ProductComponent(_configuration);
            var fellowApprovers = pc.GetFellowApprovers(designationCode, teamId);
            if (fellowApprovers != null)
            {
                return Ok(fellowApprovers);
            }
            else
            {
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD_FOUND);
            }
        }

        #endregion MobileAPIs

        #region WEBAPI
        [HttpGet("GetProductForWeb")]
        public IActionResult GetProductForWeb()
        {
            ProductComponent pc = new ProductComponent(_configuration);
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var productData = pc.GetAllProducts();
                if (productData != null)
                {
                    return Ok(productData);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD_FOUND);
                }
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
            }
        }


        [HttpGet("GetUnitsAndRateForWeb")]
        public IActionResult GetUnitsAndRateForWeb(string productId)
        {
            ProductComponent pc = new ProductComponent(_configuration);
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var UnitsandRate = pc.GetUnitsAndRate(productId);
                if (UnitsandRate != null)
                {
                    return Ok(UnitsandRate);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD_FOUND);
                }
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
            }
        }

        [HttpGet("GetProductPrice")]
        public IActionResult GetProductPrice(string productId)
        {
            ProductComponent pc = new ProductComponent(_configuration);
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var productPrice = pc.GetProductPrice(productId);
                if (productPrice != null)
                {
                    return Ok(productPrice);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD_FOUND);
                }
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
            }
        }

        [HttpPost("GetTeamProductsForWeb")]
        public IActionResult GetTeamProductsForWeb([FromBody]List<int> request)
        {
            ProductComponent pc = new ProductComponent(_configuration);
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var productData = pc.GetAllTeamProducts(request);
                if (productData != null)
                {
                    return Ok(productData);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD_FOUND);
                }
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
            }
        }





        #endregion


    }
}
