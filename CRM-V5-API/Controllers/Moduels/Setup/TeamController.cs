using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using CRM_V5_API.Models.Modules.Setup;
//using CRM_V5_API.DataAccess;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;
using static CRM_V5_API.Models.Modules.Setup.TeamComponent;

namespace CRM_V5_API.Controllers.Modules.Setup
{
    
    [Produces("application/json")]
    [Route("api/Team")]

    public class TeamController : Controller
    {
        public readonly IConfiguration _configuration;

        public TeamController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        
        [HttpPost]
        [Route("InsertTeams")]
        public IActionResult InsertTeams([FromBody] TeamMasterModel Teams)
        {
            string apiKey = HttpContext.Request.Headers["ApiKey"];
            int CCode = 0;
            string Message = "";

            bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
            if (!res)
            {
                return Unauthorized("Unauthorized access.");
            }

            if (Teams == null)
            {
                return BadRequest();
            }
            try
            {

                
                //if (TeamComponent.Insert(Team, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))
                

                    if (TeamComponent.Insert(Teams, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))

                    {
                        return Ok("Team inserted/updated successfully");
                    }
                    else
                    {
                        return Ok("Failed to insert/update employee");
                    }
                }

            
            catch (Exception ex)
            {
                return BadRequest();
            }


        }


        [HttpGet("GetTeamForWeb/{EmpId}")]
        public IActionResult GetTeamForWeb(string EmpId)
        {
            try
            {
                TeamComponent tc = new TeamComponent(_configuration);
                var teamlist = tc.GetTeamsByEmpId(EmpId);
                if (teamlist != null)
                {
                    return Ok(teamlist);
                }
                else
                {
                    return StatusCode(404, $"Not Found:");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while Fetching the Teams for Web: {ex.Message}");
            }
        }





        [HttpGet("GetTerritoryForWeb/{TeamId}")]
        public IActionResult GetTerritoryForWeb(string TeamId)
        {
            try
            {
                TeamComponent tc = new TeamComponent(_configuration);
                var teamlist = tc.GetTerritoryByTeamId(TeamId);
                if (teamlist != null)
                {
                    return Ok(teamlist);
                }
                else
                {
                    return StatusCode(404, $"Not Found:");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while Fetching the Teams for Web: {ex.Message}");
            }
        }



        [HttpGet("GetSPOForWeb/{TerritoryId}")]
        public IActionResult GetSPOForWeb(string TerritoryId)
        {
            try
            {
                TeamComponent tc = new TeamComponent(_configuration);
                var teamlist = tc.GetSPOByTerritoryId(TerritoryId);
                if (teamlist != null)
                {
                    return Ok(teamlist);
                }
                else
                {
                    return StatusCode(404, $"Not Found:");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while Fetching the Teams for Web: {ex.Message}");
            }
        }
        




    }
}