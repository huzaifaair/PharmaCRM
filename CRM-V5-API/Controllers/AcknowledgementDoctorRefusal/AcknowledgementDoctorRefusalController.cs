using CRM_V5_API.Controllers.DAS;
using CRM_V5_API.Models;
using CRM_V5_API.Models.AcknowledgementDoctorRefusal;
using CRM_V5_API.Models.Policies;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Configuration;
using static CRM_V5_API.Models.AcknowledgementDoctorRefusal.AcknowledgementDoctorRefusalComponent;

namespace CRM_V5_API.Controllers.AcknoledgementDoctorRefusal
{
    [Produces("application/json")]
    [Route("api/AcknowledgementDoctorRefusal")]
    public class AcknowledgementDoctorRefusalController : ControllerBase
    {
        public readonly IConfiguration _configuration;
        private readonly ILogger<AcknowledgementDoctorRefusalController> _logger;
        private readonly PrefixHelper _prefixHelper;
        public readonly ITokenService _tokenService;

        public AcknowledgementDoctorRefusalController(IConfiguration configuration, ITokenService tokenService, ILogger<AcknowledgementDoctorRefusalController> logger)
        {
            _configuration = configuration;
            _tokenService = tokenService;
            _logger = logger;
            _prefixHelper = new PrefixHelper(configuration);

        }

        #region PROOF OF RECEIPT && DOCTORS’ CONSENT


        [HttpPost("GetDoctorRefusalListing")]
        public IActionResult GetDoctorRefusalListing([FromBody]DoctorRefusalRequest request)
        {
            try
            {
                if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)) || request != null)
                {
                    var consentPolicy = new PoliciesComponent(_configuration).GetPoliciesbyId(3);
                    var PORPolicy = new PoliciesComponent(_configuration).GetPoliciesbyId(5);
                    var result = new AcknowledgementDoctorRefusalComponent(_configuration, _logger).GetDoctorRefusal(request,consentPolicy.Settings,PORPolicy.Settings);
                    var response = new
                    {
                        Result = result,
                        Message = result != null ? ConstantMessages.FOUND_RECORD : ConstantMessages.NO_RECORD
                    };
                    return Ok(response);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpPost("UpdateDoctorRefusalConsent")]
        public IActionResult UpdateDoctorRefusalConsent([FromBody] List<DoctorRefusalUpdateRequest> request)
        {
            try
            {
                if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)) || request != null)
                {
                    var result = new AcknowledgementDoctorRefusalComponent(_configuration, _logger).UpdateConcentAcknowlegement(request);
                    var response = new
                    {
                        Result = result,
                        Message = result != null ? ConstantMessages.UPDATE_SUCCESS : ConstantMessages.UPDATE_FAILURE
                    };
                    return Ok(response);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpPost("UpdateDoctorRefusalProofOfReceipt")]
        public IActionResult UpdateDoctorRefusalProofOfReceipt([FromBody] List<DoctorRefusalUpdateRequest> request)
        {
            try
            {
                if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)) || request != null)
                {
                    var result = new AcknowledgementDoctorRefusalComponent(_configuration, _logger).UpdateProofOfReceiptAcknowlegement(request);
                    var response = new
                    {
                        Result = result,
                        Message = result != null ? ConstantMessages.UPDATE_SUCCESS : ConstantMessages.UPDATE_FAILURE
                    };
                    return Ok(response);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        #endregion

        #region CLOSING APPROVED DAS
        [HttpPost("GetClosingDASListing")]
        public IActionResult GetClosingDASListing([FromBody] ClosingApprovedDASFilterModel request)
        {
            try
            {
                if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)) || request != null)
                {
                    var result = new AcknowledgementDoctorRefusalComponent(_configuration, _logger).GetClosingDAS(request);
                    var response = new
                    {
                        Result = result,
                        Message = result != null ? ConstantMessages.FOUND_RECORD : ConstantMessages.NO_RECORD
                    };
                    return Ok(response);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpPost("UpdateClosindDAS")]
        public IActionResult UpdateClosindDAS([FromBody] List<UpdateClosingApprovedDASRequest> request)
        {
            try
            {
                if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)) || request != null)
                {
                    var result = new AcknowledgementDoctorRefusalComponent(_configuration, _logger).UpdateClosingDAS(request);
                    var response = new
                    {
                        Result = result,
                        Message = result != null ? ConstantMessages.UPDATE_SUCCESS : ConstantMessages.UPDATE_FAILURE
                    };
                    return Ok(response);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        #endregion

        #region DAS VERIFICATION FROM DOCTORS
        [HttpPost("GetDASVerificationListing")]
        public IActionResult GetDASVerificationListing([FromBody] DASVerificationFilterModel request)
        {
            try
            {
                if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)) || request != null)
                {
                    var policies = new PoliciesComponent(_configuration).GetPoliciesbyId(9);
                    var verificationPolicy = new PoliciesComponent(_configuration).GetPoliciesbyId(10);
                    var result = new AcknowledgementDoctorRefusalComponent(_configuration, _logger).GetDASVerificationListing(request, policies.Settings);
                    var response = new
                    {
                        Result = result,
                        Policy = verificationPolicy.Settings,
                        Message = result != null ? ConstantMessages.FOUND_RECORD : ConstantMessages.NO_RECORD
                    };
                    return Ok(response);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpPost("UpdateDASVerification")]
        public IActionResult UpdateDASVerification([FromBody] List<DASVerificationUpdateRequest> request)
        {
            try
            {
                if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)) || request != null)
                {
                    var result = new AcknowledgementDoctorRefusalComponent(_configuration, _logger).UpdateDASVerification(request);
                    var response = new
                    {
                        Result = result,
                        Message = result != null ? ConstantMessages.UPDATE_SUCCESS : ConstantMessages.UPDATE_FAILURE
                    };
                    return Ok(response);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        #endregion
    }
}
