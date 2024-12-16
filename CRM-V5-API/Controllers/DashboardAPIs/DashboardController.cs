using CRM_V5_API.Controllers.ConsentForm;
using CRM_V5_API.Controllers.POR;
using CRM_V5_API.DataAccess.CommonObjects;
using CRM_V5_API.Models;
using CRM_V5_API.Models.DashboardAPIs;
using CRM_V5_API.Models.POR;
using CRM_V5_API.Models.Project;
using CRM_V5_API.Models.UnderPerformingDAS;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Web.Http.Results;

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
        public IActionResult PendingAtMyEnd()
        {
            var userData = _tokenService.GetUserData();
            var loginRole = userData.UserRole;
            var component = new DashboardComponent(_configuration);
            var statusId = ProjectComponent.GetProjectStatusIdByPolicy(loginRole);           
            var count = component.GetCountOfDashboardAPIs(statusId,userData.TeamId);                  
            return Ok(new
            {
                count = count,
            });
        }

        [Service.Authorize]
        [HttpGet("PendingByTeam")]
        public IActionResult PendingByTeam()
        {
            var userData = _tokenService.GetUserData();
            var loginRole = userData.UserRole;
            int TeamId = userData.TeamId;
            var component = new DashboardComponent(_configuration);
            var statusId = ProjectComponent.GetProjectStatusIdByPolicy(loginRole);
            var count = component.GetCountOfDashboardByTeam(statusId , TeamId);
            return Ok(new
            {
                count = count,
            });
        }


        [Service.Authorize]
        [HttpGet("openDas")]
        public IActionResult openDas()
        {
            var component = new DashboardComponent(_configuration);
            var userData = _tokenService.GetUserData();
            int EmpId = userData.EmployeeId;
            var openDas = component.GetOpenDasDetails(EmpId);
            return Ok(new
            {
                openDas = openDas,
            });
        }

        [Service.Authorize]
        [HttpGet("openDasByTeam")]
        public IActionResult openDasByTeam()
        {
            var component = new DashboardComponent(_configuration);
            var userData = _tokenService.GetUserData();
            int teamId = userData.TeamId;
            var openDas = component.GetOpenDasDetailsByTeamId(teamId);
            return Ok(new
            {
                openDas = openDas,
            });
        }

        [Service.Authorize]
        [HttpGet("GetCount")]
        public IActionResult GetCount(int modules, int type)
        {
            var component = new DashboardComponent(_configuration);
            var userData = _tokenService.GetUserData();
            int status = ProjectComponent.GetProjectStatusIdByPolicy(userData.UserRole);
            int teamId = userData.TeamId;
            int EmpId = userData.EmployeeId;
            var role = userData.UserRole;
            List<int> ids = new List<int>();

            if (type == (int)enCountStatusListing.RequestApproved)
            {
                ids = ProjectComponent.GetAcceptStatusIdByRole(userData.UserRole);
            }
            else if(type == (int)enCountStatusListing.RequestTBD)
            {
                ids = ProjectComponent.GetRejectStatusIdByRole(userData.UserRole);
            }
            int count = 0;
            if (modules == 4 && type == 1)
            {

                var result = new PORController(_configuration, _tokenService, _logger).pendingPORInstallments(1);
                if (result is OkObjectResult okObjectResult)
                {
                    var value = okObjectResult.Value;
                    if (value is PaginatedResult<pendingPORData> pendingPORList)
                    {
                        count = pendingPORList.TotalCount;
                    }
                }
            }
            else if (modules == 4 && type == 2){

                var result = new PORController(_configuration, _tokenService, _logger).pendingPORInstallments(2);
                if (result is OkObjectResult okObjectResult) {
                    var value = okObjectResult.Value;
                    if (value is PaginatedResult<pendingPORData> pendingPORList)
                    {
                        count = pendingPORList.TotalCount;
                    }
                }
            }
            else if (modules == 4 && type == 3)
            {
                var result = new PORController(_configuration, _tokenService, _logger).uploadedRefusedPOR(1);
                if (result is OkObjectResult okObjectResult)
                {
                    var value = okObjectResult.Value;
                    if (value is List<UploadedPORData> uploadedPORData)
                    {
                        count = uploadedPORData.Count;
                    }
                }
            }
            else if (modules == 4 && type == 4)
            {
                var result = new PORController(_configuration, _tokenService, _logger).uploadedRefusedPOR(2);
                if (result is OkObjectResult okObjectResult)
                {
                    var value = okObjectResult.Value;
                    if (value is List<UploadedPORData> uploadedPORData)
                    {
                        count = uploadedPORData.Count;
                    }
                }
            }
            else if(modules == 5 && type == 1){
                count = new UnderPerformingDASComponent(_configuration).GetSingleUnderperformingDAS(enRequestForType.ByTeam, teamId, 0).Count;
            }
            else if(modules == 5 && type == 2){
                count = new UnderPerformingDASComponent(_configuration).GetMultipleUnderperformingDAS(enRequestForType.ByTeam, teamId, 0).Count;
            }
            else
            {
                count = component.GetCountsByModule(modules, type, status, teamId, ids , EmpId, role);
            }
            return Ok(new
            {
                count = count
            });
        }

    }
}
