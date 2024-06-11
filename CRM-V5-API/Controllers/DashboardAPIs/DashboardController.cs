using CRM_V5_API.Controllers.ConsentForm;
using CRM_V5_API.Models;
using CRM_V5_API.Models.DashboardAPIs;
using CRM_V5_API.Models.Project;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CRM_V5_API.Controllers.DashboardAPIs
{
    [Produces("application/json")]
    [Route("api/Dashboard")]
    public class DashboardController : ControllerBase
    {
        public readonly IConfiguration _configuration;
        public readonly ITokenService _tokenService;
        private readonly ILogger<ConsentFormController> _logger;
        public DashboardController(IConfiguration configuration, ITokenService tokenService, ILogger<ConsentFormController> logger)
        {
            _configuration = configuration;
            _tokenService = tokenService;
            _logger = logger;
        }

        [Service.Authorize]
        [HttpGet("PendingAtMyEnd")]
        public IActionResult PendingAtMyEnd(int type)
        {
            var userData = _tokenService.GetUserData();
            var loginRole = userData.UserRole;
            var component = new DashboardComponent(_configuration);
            var statusId = ProjectComponent.GetProjectStatusIdByPolicy(loginRole);
            int count = 0;
            if (type == (int)enDashboard.DAS)
                count = component.GetCountOfDashboardAPIs(type, statusId);
            else if (type == (int)enDashboard.Projects)
                count = component.GetCountOfDashboardAPIs(type, statusId);
            else if (type == (int)enDashboard.DASConsentForm)
                count = 0;
            else if (type == (int)enDashboard.DASProofOfReceipt)
                count = 0;
            else if (type == (int)enDashboard.DASUnderPerforming)
                count = 0;
            return Ok(new
            {
                count = count
            });
        }



       


    }
}
