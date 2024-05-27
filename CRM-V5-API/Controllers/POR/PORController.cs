using CRM_V5_API.Controllers.ConsentForm;
using CRM_V5_API.Models;
using CRM_V5_API.Models.Policies;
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
            _logger.LogInformation("In pendingPORSingleInstallment");
            PORComponent porComponent = new PORComponent(_configuration, _tokenService);
            var user = _tokenService.GetUserData();
            var role = user.UserRole;
            var policies = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ProofOfReceptPolicy);
            var pendingPORData =  porComponent.PendingPORInstallments(policies.Settings, role.ToUpper(), type);
            return Ok(pendingPORData);
        }


        [HttpPost("InsertSinglePOR")]
        [Service.Authorize]
        public async Task<IActionResult> InsertSinglePOR([FromBody] DAS_SINGLE_POR_INSERT request, int type, int nType)
        {
            _logger.LogInformation("In InsertSinglePOR");
            PORComponent porComponent = new PORComponent(_configuration, _tokenService);
            var user = _tokenService.GetUserData();

            var EmpId = user.EmployeeId;
            var EmpRole = user.UserRole;
            var projectStatus = ProjectComponent.GetProjectStatusIdByRole(EmpRole);

            var policies = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ProofOfReceptPolicy);
            var isValidRole = porComponent.IsRoleMatch(policies.Settings, user.UserRole.ToUpper());
            if (isValidRole)
            {
                if (request != null)
                {

                    var porData = porComponent.InsertSinglePOR(request, type, EmpId, EmpRole, projectStatus, nType);
                    return Ok(new
                    {
                        das = porData,
                        successMessage = ConstantMessages.CREATE_POR_SUCCESS
                    });
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                }
            }
            else
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.RESTRICTED_MSG);

        }

        [HttpGet("uploadedRefusedPOR")]
        [Service.Authorize]
        public IActionResult uploadedRefusedPOR(int type)
        {
            _logger.LogInformation("In pendingPORSingleInstallment");
            PORComponent porComponent = new PORComponent(_configuration, _tokenService);

            var user = _tokenService.GetUserData();
            var role = user.UserRole;

            var policies = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ProofOfReceptPolicy);
            var uploodRefusedPORData = porComponent.UploodRefusedPOR(policies.Settings, role.ToUpper(), type);
            return Ok(uploodRefusedPORData);
        }

    }
}
