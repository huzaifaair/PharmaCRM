using CRM_V5_API.Controllers.ConsentForm;
using CRM_V5_API.Models;
using CRM_V5_API.Models.UnderPerformingDASComponent;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Bcpg.OpenPgp;

namespace CRM_V5_API.Controllers.UnderPerformingDAS
{
    [Route("api/[controller]")]
    [Route("api/UDAS")]
    public class UnderPerformingDASController : ControllerBase
    {
        public readonly IConfiguration _configuration;
        public readonly ITokenService _tokenService;
        private readonly ILogger<ConsentFormController> _logger;

        public UnderPerformingDASController(IConfiguration configuration, ITokenService tokenService, ILogger<ConsentFormController> logger)
        {
            _configuration = configuration;
            _tokenService = tokenService;
            _logger = logger;
        }

        [HttpGet("getDataforSingleTeam")]
        [Service.Authorize]
        public IActionResult getDataforSingleTeam()
        {
            UnderPerformingDASComponent under = new UnderPerformingDASComponent(_configuration);
            var user = _tokenService.GetUserData();
            var role = user.UserRole;
            var isCheck = under.IsDasAccessible(role.ToUpper());
            if (isCheck)
            {
                var underPerformingSingleTeam = under.GetSingleUnderperformingDAS();
                return Ok(underPerformingSingleTeam);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.RESTRICTED_MSG);
            }
        }


        [HttpGet("getDataforMultipleTeam")]
        [Service.Authorize]
        public IActionResult getDataforMultipleTeam()
        {
            UnderPerformingDASComponent under = new UnderPerformingDASComponent(_configuration);
            var user = _tokenService.GetUserData();
            var role = user.UserRole;
            var isCheck = under.IsDasAccessible(role.ToUpper());
            if (isCheck)
            {
                var underPerformingSingleTeam = under.GetMultipleUnderperformingDAS();
                return Ok(underPerformingSingleTeam);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.RESTRICTED_MSG);
            }
        }

        [HttpPost("InsertComment")]
        [Service.Authorize]
        public IActionResult InsertComment([FromBody] InsertComment request)
        {
            UnderPerformingDASComponent under = new UnderPerformingDASComponent(_configuration);
            var user = _tokenService.GetUserData();
            var role = user.UserRole;
            var isCheck = under.IsDasAccessible(role.ToUpper());
            if (isCheck)
            {
                var insertRequest = under.InsertComment(request, user.EmployeeId, role);
                return Ok(insertRequest);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.RESTRICTED_MSG);
            }
        }

        [HttpPut("UpdateComment")]
        [Service.Authorize]
        public IActionResult UpdateComment(int Id, string comment)
        {
            UnderPerformingDASComponent under = new UnderPerformingDASComponent(_configuration);
            var user = _tokenService.GetUserData();
            var role = user.UserRole;
            var isCheck = under.IsDasAccessible(role.ToUpper());
            if (isCheck)
            {
                var insertRequest = under.UpdateComment(Id, comment);
                return Ok(insertRequest);
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.RESTRICTED_MSG);
            }
        }


    }
}
