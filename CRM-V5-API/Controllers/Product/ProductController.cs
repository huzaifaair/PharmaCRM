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

        [HttpGet("GetUnitsAndRate")]
        [Service.AuthorizeAttribute]
        public IActionResult GetUnitsAndRate(string productId)
        {
            try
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
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }      

        [HttpGet("GetFelloApprover/{designationCode}/{teamId}")]
        [Service.AuthorizeAttribute]
        public IActionResult GetFelloApprover(int designationCode, int teamId)
        {
            try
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
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        #endregion MobileAPIs

        #region WEBAPI
        [HttpGet("GetProductForWeb")]
        public IActionResult GetProductForWeb()
        {
            try
            {
                ProductComponent pc = new ProductComponent(_configuration);
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

                if (!string.IsNullOrEmpty(prefix))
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
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }

        }


        [HttpGet("GetUnitsAndRateForWeb")]
        public IActionResult GetUnitsAndRateForWeb(string productId)
        {
            try
            {
                ProductComponent pc = new ProductComponent(_configuration);
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

                if (!string.IsNullOrEmpty(prefix))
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
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpGet("GetProductPrice")]
        public IActionResult GetProductPrice(string productId)
        {
            try
            {
                ProductComponent pc = new ProductComponent(_configuration);
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

                if (!string.IsNullOrEmpty(prefix))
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
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }







        #endregion


    }
}
