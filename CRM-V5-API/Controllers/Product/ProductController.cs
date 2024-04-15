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

        public ProductController(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        [HttpGet("GetProduct")]
        [Service.AuthorizeAttribute]
        public IActionResult GetProduct()
        {
            try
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
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }

        }


        [HttpGet("GetFelloApprover/{designationCode}")]
        [Service.AuthorizeAttribute]
        public IActionResult GetFelloApprover(string designationCode)
        {
            try
            {
                ProductComponent pc = new ProductComponent(_configuration);
                var productData = pc.GetFellowApprovers(designationCode);
                if (productData != null)
                {
                    return Ok(productData);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD_FOUND);
                }
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }



        [HttpGet("GetTeams")]
        [Service.AuthorizeAttribute]
        public IActionResult GetTeam()
        {
            try
            {
                ProductComponent pc = new ProductComponent(_configuration);
                var productData = pc.GetAllTeams();
                if (productData != null)
                {
                    return Ok(productData);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD_FOUND);
                }
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpGet("GetProductUnitsAndRate")]
        [Service.AuthorizeAttribute]
        public IActionResult GetProductUnitsAndRate(string productId)
        {
            try
            {
                ProductComponent pc = new ProductComponent(_configuration);
                var productData = pc.GetProductUnitsAndRate(productId);
                if (productData != null)
                {
                    return Ok(productData);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD_FOUND);
                }
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }


    }
}
