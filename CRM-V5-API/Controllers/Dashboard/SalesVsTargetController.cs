using CRM_V5_API.Models;
using CRM_V5_API.Models.Dashboard.SalesVsTarget;
using Microsoft.AspNetCore.Mvc;
using static CRM_V5_API.Models.AcknowledgementDoctorRefusal.AcknowledgementDoctorRefusalComponent;

namespace CRM_V5_API.Controllers.Dashboard
{
    [Produces("application/json")]
    [Route("api/Dashboard")]
    public class SalesVsTargetController : Controller
    {

        public readonly IConfiguration _configuration;
        private readonly PrefixHelper _prefixHelper;
        
        public SalesVsTargetController(IConfiguration configuration)
        {
            _configuration = configuration;
            _prefixHelper = new PrefixHelper(configuration);
        }

        [HttpGet("GetSale")]
        public string SalesInfo()

        {
            return null;
        }


        [HttpGet("GetFilters")]
        public IActionResult FiltersInfo(string empId, string DateFrom , string DateTo , string CCode)

        {
          
            SalesVsTargetComponent salesVsTarget = new SalesVsTargetComponent(_configuration);
            var filterResp = salesVsTarget.GetFilters(empId , DateFrom , DateTo , CCode);
            if (filterResp != null)
            {
                return Ok(filterResp);
            }
            else
            {
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD_FOUND);
            }
        }


        [HttpPost("GetSalesAndTarget")]

        public IActionResult SVTInfo([FromBody] SVTRequestBody sVTRequestBody)

      {
            SalesVsTargetComponent salesVsTarget = new SalesVsTargetComponent(_configuration);
            var salesResp = salesVsTarget.GetSalesInfo(sVTRequestBody);
            if (salesResp != null)
            {
                return Ok(salesResp);
            }
            else
            {
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD_FOUND);
            }
        }




    }
}
