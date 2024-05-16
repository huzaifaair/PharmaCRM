using CRM_V5_API.Controllers.ConsentForm;
using CRM_V5_API.Models;
using CRM_V5_API.Models.POR;
using CRM_V5_API.Models.Project;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CRM_V5_API.Controllers.POR
{
    [Produces("application/json")]
    [Route("api/POR")]
    public class PORController : ControllerBase
    {
        public readonly IConfiguration _configuration;
        public readonly ITokenService _tokenService;
        private readonly ILogger<ConsentFormController> _logger;

        public PORController(IConfiguration configuration, ITokenService tokenService, ILogger<ConsentFormController> logger)
        {
            _configuration = configuration;
            _tokenService = tokenService;
            _logger = logger;
        }

        [HttpGet("pendingPORInstallments")]
        [Service.Authorize]
        public IActionResult pendingPORInstallments(int type)
        {
            try
            {
                _logger.LogInformation("In pendingPORSingleInstallment");
                PORComponent porComponent = new PORComponent(_configuration);
                var pendingPORData = porComponent.GetPendingPORs(type);
                if (pendingPORData != null)
                {
                    _logger.LogInformation("successfully fetch the record of pendingPORData");
                    return Ok(pendingPORData);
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


        [HttpPost("InsertSinglePOR")]
        [Service.Authorize]
        public IActionResult InsertSinglePOR([FromBody] DAS_SINGLE_POR_INSERT request, int type)
        {
            try
            {
                _logger.LogInformation("In InsertSinglePOR");
                PORComponent porComponent = new PORComponent(_configuration);
                ProjectComponent projectComponent = new ProjectComponent(_configuration);

                if (request != null)
                {
                    var _user = _tokenService.GetUserData();
                    
                    var EmpId = _user.EmployeeId;
                    var EmpRole = _user.UserRole;
                    var projectStatus = projectComponent.GetProjectStatusIdByRole(EmpRole);

                    var _porData = porComponent.InsertSinglePOR(request, type, EmpId, EmpRole, projectStatus);
                    return Ok(new
                    {
                        das = _porData,
                        successMessage = ConstantMessages.CREATE_POR_SUCCESS
                    });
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

        [HttpPost("InsertMultiplePOR")]
        [Service.Authorize]
        public IActionResult InsertMultiplePOR([FromBody] DAS_MULTIPLE_POR_INSERT request, int type)
        {
            try
            {
                _logger.LogInformation("In InsertSinglePOR");
                PORComponent porComponent = new PORComponent(_configuration);
                ProjectComponent projectComponent = new ProjectComponent(_configuration);

                if (request != null)
                {
                    var _user = _tokenService.GetUserData();

                    var EmpId = _user.EmployeeId;
                    var EmpRole = _user.UserRole;
                    var projectStatus = projectComponent.GetProjectStatusIdByRole(EmpRole);

                    var _porData = porComponent.InsertMultiplePOR(request, type, EmpId, EmpRole, projectStatus);
                    return Ok(new
                    {
                        das = _porData,
                        successMessage = ConstantMessages.CREATE_POR_SUCCESS
                    });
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


        [HttpGet("uploadedRefusedPOR")]
        [Service.Authorize]
        public IActionResult uploadedRefusedPOR(int type)
        {
            _logger.LogInformation("In pendingPORSingleInstallment");
            PORComponent porComponent = new PORComponent(_configuration);
            var _uploadData = porComponent.GetProofOfReceiptData(type);            
            return Ok(_uploadData);
        
        
        
        
        }






    }
}
