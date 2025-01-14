using CRM_V5_API.Models.AcademicService;
using CRM_V5_API.Models.Project;
using CRM_V5_API.Models.Security;
using CRM_V5_API.Models;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CRM_V5_API.Models.VendorQuotations;
using Microsoft.Extensions.Logging;
using CRM_V5_API.Claims;
using Pipelines.Sockets.Unofficial.Arenas;
using CRM_V5_API.Models.Email;
using CRM_V5_API.Models.DAS;
using CRM_V5_API.Models.Modules.Setup;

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
            EmailComponent email = new EmailComponent(_configuration);
            VendorQuotationComponent VQC = new VendorQuotationComponent(_configuration);

            string prefix = string.Empty;
           
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                Utilities utilities = new Utilities(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());
                string userId = utilities.GetUserid(prefix);
                int EntUserEmpID = Convert.ToInt16(utilities.GetEmployeeId(HttpContext, userId));

                int dasId = vendorQuotation.Select(x => x.DasId).FirstOrDefault();
                var vendorData = VQC.CreateVendorQuotation(vendorQuotation);
                if (vendorData != null)
                {
                    bool emailSentFellowApprover = email.SendEmail(EntUserEmpID, userId, 1, dasId, "vendorquotation", (int)enEmail_Notifications.QuotationIsUploaded, EntUserEmpID);
                    return Ok(new
                    {
                        response = vendorData,
                        successMessage = ConstantMessages.CREATE_VENDOR_SUCCESS
                    });
                }
                else
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.CREATE_VENDOR_FAILED);
            }
            else
            {
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
            }
        }


        [HttpPut("UpdateVendorQuotationForWeb")]
        public IActionResult UpdateVendorQuotationForWeb(int Id, VendorQuotation vendorQuotation)
        {
            VendorQuotationComponent VQC = new VendorQuotationComponent(_configuration);
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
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

        [HttpPost("DeleteVendorQuotationForWeb")]
        public IActionResult DeleteVendorQuotationForWeb(int Id)
        {
            VendorQuotationComponent VQC = new VendorQuotationComponent(_configuration);
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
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


        [HttpGet("GetVendorQuotationByDasId")]
        public IActionResult GetVendorQuotationByDasId(int Id)
        {
            _logger.LogInformation("Starts Here GetVendorQuotationByDasId" + DateTime.Now);
            VendorQuotationComponent VQC = new VendorQuotationComponent(_configuration);
            if (Id > 0 && !string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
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

        [HttpPost("UpdateAccountTitleByDasId")]
        public IActionResult UpdateAccountTitleByDasId([FromBody] UpdateChequeRequestModel request )
        {
            VendorQuotationComponent VQC = new VendorQuotationComponent(_configuration);
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var venderData = VQC.UpdateAccountTile(request.Id, request.AccountTitle, request.UpdatedBy);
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

        //This API is for both vendorQuotation and Doctor Cheque. 
        [HttpGet("ShowAllDas")]
        public IActionResult ShowAllDas(int en , string EmpRole = "" , int EmpId = 0)
        {
            TeamComponent tc = new TeamComponent(_configuration);
            Utilities utilities = new Utilities(_configuration);
            VendorQuotationComponent vendorQuotation = new VendorQuotationComponent(_configuration);
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string Prefix = Utilities.GetPrefix(clientIP);
                string EntUser = utilities.GetUserid(Prefix);
                string EntUserEmpID = utilities.GetEmployeeId(HttpContext, EntUser);
                var teamlist = tc.GetTeamsByEmpId(EntUserEmpID);
                string concatenatedTeamIDs = string.Join(",", teamlist.Select(team => team.TeamId.ToString()));
                var getQuotationData = vendorQuotation.ShowAllDASAsync(en, EmpRole, EmpId, concatenatedTeamIDs).Result;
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

        #endregion

    }
}
