using CRM_V5_API.Controllers.AcknoledgementDoctorRefusal;
using CRM_V5_API.Models;
using CRM_V5_API.Models.AcknowledgementDoctorRefusal;
using CRM_V5_API.Models.Policies;
using CRM_V5_API.Models.Reports;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static CRM_V5_API.Models.AcknowledgementDoctorRefusal.AcknowledgementDoctorRefusalComponent;
using static CRM_V5_API.Models.Reports.ReportsComponent;

namespace CRM_V5_API.Controllers.Reports
{
    [Produces("application/json")]
    [Route("api/Reports")]
    public class ReportsController : ControllerBase
    {
        public readonly IConfiguration _configuration;
        private readonly ILogger<ReportsController> _logger;
        private readonly PrefixHelper _prefixHelper;
        public readonly ITokenService _tokenService;

        public ReportsController(IConfiguration configuration, ITokenService tokenService, ILogger<ReportsController> logger)
        {
            _configuration = configuration;
            _tokenService = tokenService;
            _logger = logger;
            _prefixHelper = new PrefixHelper(configuration);

        }

        #region Report 01
        [HttpPost("GetDASReport")]
        public  IActionResult GetDASReport([FromBody] IndividualDASReportRequest request)
        {

            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)) || request != null)
            {
                var result = new ReportsComponent(_configuration, _logger).GetDASReports(request);
                var response = new
                {
                    Result = result,
                    Message = result != null ? ConstantMessages.FOUND_RECORD : ConstantMessages.NO_RECORD
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.UNAUTHORIZED_ACCESS);
            }
        }
        [HttpGet("GetIndividualDASReport")]
        public IActionResult GetIndividualDASReport(int DASId)
        {

            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new ReportsComponent(_configuration, _logger).IndividualDASReports(DASId);
                var response = new
                {
                    Result = result,
                    Message = result != null ? ConstantMessages.FOUND_RECORD : ConstantMessages.NO_RECORD
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.UNAUTHORIZED_ACCESS);
            }
        }

        [HttpGet("GetCombinedDASReport")]
        public IActionResult GetCombinedDASReport(int DASId)
        {

            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new ReportsComponent(_configuration, _logger).CombinedDASReports(DASId);
                var response = new
                {
                    Result = result,
                    Message = result != null ? ConstantMessages.FOUND_RECORD : ConstantMessages.NO_RECORD
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.UNAUTHORIZED_ACCESS);
            }
        }
        #endregion

        #region Report 02
        [HttpPost("GetConsolidatedDasAsanalysisReport")]
        public async Task<IActionResult> GetConsolidatedDasAsanalysisReport([FromBody] ConsolidatedDASRequest request)
        {

            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)) || request != null)
            {
                var result = await new ReportsComponent(_configuration, _logger).ConsolidatedDasAsanalysisReport(request);
                var response = new
                {
                    Result = result,
                    Message = result != null ? ConstantMessages.FOUND_RECORD : ConstantMessages.NO_RECORD
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.UNAUTHORIZED_ACCESS);
            }
        }
        #endregion

        #region Report 03

        [HttpPost("GetDoctorwiseDASReport")]
        public async Task<IActionResult> GetDoctorwiseDASReport([FromBody] DoctorwiseDASRequest request)
        {

            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)) || request != null)
            {
                var result = await new ReportsComponent(_configuration, _logger).DoctorwiseDASReport(request);
                var response = new
                {
                    Result = result,
                    Message = result != null ? ConstantMessages.FOUND_RECORD : ConstantMessages.NO_RECORD
                };
                return Ok(response);
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.UNAUTHORIZED_ACCESS);
            }
        }
        #endregion
    }
}
