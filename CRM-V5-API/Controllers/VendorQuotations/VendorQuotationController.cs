using CRM_V5_API.Models.AcademicService;
using CRM_V5_API.Models.Project;
using CRM_V5_API.Models.Security;
using CRM_V5_API.Models;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CRM_V5_API.Models.VendorQuotations;
using Microsoft.Extensions.Logging;

namespace CRM_V5_API.Controllers.VendorQuotations
{

    [Produces("application/json")]
    [Route("api/VendorQuotation")]
    public class VendorQuotationController : ControllerBase
    {
        public readonly IConfiguration _configuration;
        public readonly ILogger<VendorQuotationController> _logger;
        private readonly PrefixHelper _prefixHelper;


        public VendorQuotationController(IConfiguration configuration, ILogger<VendorQuotationController> logger)
        {
            _configuration = configuration;
            _logger = logger;
            _prefixHelper = new PrefixHelper(configuration);
        }

        #region WebAPIs

        [HttpPost("CreateVendorQuotationForWeb")]
        public IActionResult CreateVendorQuotationForWeb([FromBody] List<VendorQuotation> vendorQuotation)
        {
            try
            {
                VendorQuotationComponent VQC = new VendorQuotationComponent(_configuration);
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());
                if (vendorQuotation != null && !string.IsNullOrEmpty(prefix))
                {
                    var vendorData = VQC.CreateVendorQuotation(vendorQuotation);
                    if (vendorData != null)
                        return Ok(new
                        {
                            response = vendorData,
                            successMessage = ConstantMessages.CREATE_VENDOR_SUCCESS
                        });
                    else
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.CREATE_VENDOR_FAILED);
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


        [HttpPut("UpdateVendorQuotationForWeb")]
        public IActionResult UpdateVendorQuotationForWeb(int Id, VendorQuotation vendorQuotation)
        {
            try
            {
                VendorQuotationComponent VQC = new VendorQuotationComponent(_configuration);
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());
                if (!string.IsNullOrEmpty(prefix))
                {
                    if (vendorQuotation != null)
                    {
                        var vendorData = VQC.UpdateVendorQuotation(Id, vendorQuotation);

                        if (vendorData != null)
                            return Ok(new
                            {
                                response = vendorData,
                                successMessage = ConstantMessages.UPDATE_VENDOR_SUCCESS
                            });
                        else
                            return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.UPDATE_VENDOR_FAILED);
                    }
                    else
                    {
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                    }
                }
                else
                {
                    return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.CLIENTIP_FETCH_DETAIL_FAILED);
                }

            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpPost("DeleteVendorQuotationForWeb")]
        public IActionResult DeleteVendorQuotationForWeb(int Id)
        {
            try
            {
                VendorQuotationComponent VQC = new VendorQuotationComponent(_configuration);
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());
                if (!string.IsNullOrEmpty(prefix))
                {
                    var response = VQC.DeleteVendorQuotation(Id);
                    if (response != null)
                        return Ok(new
                        {
                            response = response,
                            successMessage = ConstantMessages.DELETE_VENDOR_SUCCESS
                        });
                    else
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.DELETE_VENDOR_FAILED);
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


        [HttpGet("GetVendorQuotationByDasId")]
        public IActionResult GetVendorQuotationByDasId(int Id)
        {
            try
            {
                _logger.LogInformation("Starts Here GetVendorQuotationByDasId" +  DateTime.Now);
                VendorQuotationComponent VQC = new VendorQuotationComponent(_configuration);                
                if ( Id >0 && !string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))                    
                {
                    var venderData = VQC.GetVendorQuotationsByDasId(Id);
                    if (venderData != null)
                    {
                        return Ok(venderData);
                    }
                    else
                    {
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                    }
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

        [HttpPut("UpdateAccountTitleByDasId")]
        public IActionResult UpdateAccountTitleByDasId(int Id,string AccountTitle)
        {
            try
            {
                VendorQuotationComponent VQC = new VendorQuotationComponent(_configuration);
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());
                if (Id > 0 && !string.IsNullOrEmpty(prefix))
                {
                    var venderData = VQC.UpdateAccountTile(Id, AccountTitle);
                    if (venderData != null)
                    {
                        return Ok(ConstantMessages.UPDATE_ACCOUNT_SUCCESS);
                    }
                    else
                    {
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.UPDATE_ACCOUNT_FAILED);
                    }
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.UNAUTHORIZED_ACCESS);
                }
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        //This API is for both vendorQuotation and Doctor Cheque. 
        [HttpGet("ShowAllDas")]
        public IActionResult ShowAllDas(int en)
        {
            try
            {
                VendorQuotationComponent vendorQuotation = new VendorQuotationComponent(_configuration);

                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

                if (!string.IsNullOrEmpty(prefix))
                {
                    var getQuotationData = vendorQuotation.ShowAllDAS(en);
                    if (getQuotationData != null)
                        return Ok(new
                        {
                            response = getQuotationData
                        });
                    else
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.DELETE_ACADEMICSERVICE_FAILED);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.CLIENTIP_FETCH_DETAIL_FAILED);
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
