using CRM_V5_API.Controllers.ConsentForm;
using CRM_V5_API.Models;
using CRM_V5_API.Models.UnderPerformingDASComponent;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Bcpg.OpenPgp;

namespace CRM_V5_API.Controllers.UnderPerformingDAS
{
    [Produces("application/json")]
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
        public IActionResult InsertComment([FromBody] InsertComment request, bool IsAttach)
        {
            UnderPerformingDASComponent under = new UnderPerformingDASComponent(_configuration);
            var user = _tokenService.GetUserData();
            var role = user.UserRole;
            var isCheck = under.IsDasAccessible(role.ToUpper());
            if (isCheck)
            {
                if (IsAttach)
                {
                    var insertRequest = under.InsertCommentWithAttachment(request, user.EmployeeId, role);
                    return Ok(new
                    {
                        insertRequest = insertRequest,
                        successMessage = ConstantMessages.CREATE_UNDER_PERFORMING_SUCCESS
                    });
                }
                else
                {
                    var insertRequest = under.InsertComment(request, user.EmployeeId, role);
                    return Ok(new
                    {
                        insertRequest = insertRequest,
                        successMessage = ConstantMessages.CREATE_UNDER_PERFORMING_SUCCESS
                    });
                }                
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
                var insertRequest = under.UpdateComment(Id, comment, role, user.EmployeeId);
                return Ok(new
                {
                    insertRequest = insertRequest,
                    successMessage = ConstantMessages.UPDATE_UNDER_PERFORMING_SUCCESS
                });
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.RESTRICTED_MSG);
            }
        }

        [HttpDelete("DeleteComment")]
        [Service.Authorize]
        public IActionResult DeleteComment(int Id)
        {
            UnderPerformingDASComponent under = new UnderPerformingDASComponent(_configuration);
            var user = _tokenService.GetUserData();
            var role = user.UserRole;
            var isCheck = under.IsDasAccessible(role.ToUpper());
            if (isCheck)
            {
                var insertRequest = under.DeleteComment(Id);
                return Ok(new
                {
                    insertRequest = insertRequest,
                    successMessage = ConstantMessages.DELETE_UNDER_PERFORMING_SUCCESS
                });
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.RESTRICTED_MSG);
            }
        }

        [HttpPost("InsertReply")]
        [Service.Authorize]
        public IActionResult InsertReply([FromBody] InsertCommentReply request)
        {
            UnderPerformingDASComponent under = new UnderPerformingDASComponent(_configuration);
            var user = _tokenService.GetUserData();
            var role = user.UserRole;
            var isCheck = under.IsDasAccessible(role.ToUpper());
            if (isCheck)
            {
                var insertRequest = under.InsertCommentReply(request, user.EmployeeId);
                return Ok(new
                {
                    insertRequest = insertRequest,
                    successMessage = ConstantMessages.CREATE_UNDER_PERFORMING_SUCCESS
                });
            }
            else
            {
                return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.RESTRICTED_MSG);
            }
        }


    }
}
