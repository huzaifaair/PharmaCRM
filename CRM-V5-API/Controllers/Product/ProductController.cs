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

        #region MobileAPIs
        

        [HttpGet("GetProduct")]
        [Service.AuthorizeAttribute]
        public async Task<IActionResult> GetProduct()
        {
            try
            {
                ProductComponent pc = new ProductComponent(_configuration);
                var productData =await  pc.GetAllProducts();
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
        #endregion MobileAPIs

        #region WEBAPI
        [HttpGet("GetProductForWeb")]
        public async Task<IActionResult> GetProductForWeb()
        {
            try
            {
                ProductComponent pc = new ProductComponent(_configuration);
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                // var clientIP = "10.10.20.30";
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

                if (!string.IsNullOrEmpty(prefix))
                {
                    var productData = await pc.GetAllProducts();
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
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }

        }

        #endregion


    }
}
