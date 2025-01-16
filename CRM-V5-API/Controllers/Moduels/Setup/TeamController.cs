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
using CRM_V5_API.Models.Security;
using CRM_V5_API.Models;
using CRM_V5_API.Models.Product;
using Microsoft.IdentityModel.Tokens;
using CRM_V5_API.Controllers.DAS;
using CRM_V5_API.Models.AcknowledgementDoctorRefusal;

namespace CRM_V5_API.Controllers.Modules.Setup
{
    
    [Produces("application/json")]
    [Route("api/Team")]

    public class TeamController : Controller
    {
        public readonly IConfiguration _configuration;
        private readonly PrefixHelper _prefixHelper;
        private readonly ILogger<PoliciesController> _logger;

        public TeamController(IConfiguration configuration, ILogger<PoliciesController> logger)
        {
            _configuration = configuration;
            _prefixHelper = new PrefixHelper(configuration);
            _logger = logger;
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

        #region webAPIs

        [HttpGet("GetTeamForWeb/{EmpId}")]
        public IActionResult GetTeamForWeb(string EmpId)
        {
            try
            {
                TeamComponent tc = new TeamComponent(_configuration);
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;                
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

                if (!string.IsNullOrEmpty(prefix))
                {
                    var teamlist = tc.GetTeamsByEmpId(EmpId);
                    if (teamlist != null)
                    {
                        return Ok(teamlist);
                    }
                    else
                    {
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                    }
                }
                else
                {
                    return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
                }
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }


        [HttpGet("GetTerritoryForWeb/{TeamId}")]
        public IActionResult GetTerritoryForWeb(string TeamId)
        {
            try
            {
                TeamComponent tc = new TeamComponent(_configuration);
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

                if (!string.IsNullOrEmpty(prefix))
                {
                    var teamlist = tc.GetTerritoryByTeamId(TeamId);
                    if (teamlist != null)
                    {
                        return Ok(teamlist);
                    }
                    else
                    {
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                    }
                }
                else
                {
                    return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
                }                    
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpGet("GetAllTeamTerritoryForWeb/{TeamId}")]
        public IActionResult GetAllTeamTerritoryForWeb(string TeamId)
        {

            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new TeamComponent(_configuration).GetTerritoryByTeam(TeamId);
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

        [HttpGet("GetAllDistrictForWeb")]
        public IActionResult GetAllDistrictForWeb()
        {

            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new TeamComponent(_configuration).GetDistrict();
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

        [HttpGet("GetAllRegionForWeb")]
        public IActionResult GetAllRegionForWeb()
        {

            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var result = new TeamComponent(_configuration).GetRegion();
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



        [HttpGet("GetSPOForWeb/{TerritoryId}")]
        public IActionResult GetSPOForWeb(string TerritoryId)
        {
            try
            {
                TeamComponent tc = new TeamComponent(_configuration);
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

                if (!string.IsNullOrEmpty(prefix))
                {
                    var teamlist = tc.GetSPOByTerritoryId(TerritoryId);
                    if (teamlist != null)
                    {
                        return Ok(teamlist);
                    }
                    else
                    {
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                    }
                }
                else
                {
                    return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
                }              
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }


        [HttpGet("GetTeams")]
        public IActionResult GetTeam()
        {
            try
            {
                ProductComponent pc = new ProductComponent(_configuration);
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

                if (!string.IsNullOrEmpty(prefix))
                {
                    var teamData = pc.GetAllTeamsAsync();
                    if (teamData != null)
                    {
                        return Ok(teamData);
                    }
                    else
                    {
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD_FOUND);
                    }
                }
                else
                {
                    return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
                }
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpGet("GetFelloApproverForWeb")]
        public IActionResult GetFelloApproverForWeb(int designationCode, int teamId)
        {
            try
            {
                ProductComponent pc = new ProductComponent(_configuration);
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

                if (!string.IsNullOrEmpty(prefix))
                {
                    var fellowApprovers = pc.GetFellowApproversAsync(designationCode, teamId);
                    if (fellowApprovers != null)
                    {
                        return Ok(fellowApprovers);
                    }
                    else
                    {
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD_FOUND);
                    }
                }
                else
                {
                    return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
                }
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpGet("GetDsgCodeFromEmpIdForWeb")]
        public async Task<IActionResult> GetDsgCodeFromEmpIdForWeb(int EmpId)
        {
            try
            {
                ProductComponent pc = new ProductComponent(_configuration);
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

                if (!string.IsNullOrEmpty(prefix))
                {
                    // Await the asynchronous call to GetDsgIdAgainstEmpIdAsync
                    var DsgId = await pc.GetDsgIdAgainstEmpIdAsync(EmpId);

                    if (!string.IsNullOrEmpty(DsgId))
                    {
                        return Ok(DsgId);
                    }
                    else
                    {
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD_FOUND);
                    }
                }
                else
                {
                    return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
                }
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        //public IActionResult GetDsgCodeFromEmpIdForWeb(int EmpId)
        //{
        //    try
        //    {
        //        ProductComponent pc = new ProductComponent(_configuration);
        //        var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
        //        string prefix = string.Empty;
        //        LoginComponent ERPLoginComp = new LoginComponent(_configuration);
        //        prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

        //        if (!string.IsNullOrEmpty(prefix))
        //        {
        //            var DsgId = pc.GetDsgIdAgainstEmpIdAsync(EmpId);
        //            if (!string.IsNullOrEmpty(DsgId))
        //            {
        //                return Ok(DsgId);
        //            }
        //            else
        //            {
        //                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD_FOUND);
        //            }
        //        }
        //        else
        //        {
        //            return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
        //    }
        //}

        [HttpPost("CreateTeamBudget")]
        public IActionResult CreateTeamBudget([FromBody] TeamBudget teamBudget)
        {
            try
            {
                TeamComponent tc = new TeamComponent(_configuration);
                if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
                {
                    var data = tc.CreateTeamBudget(teamBudget);
                    if (data != null)
                    {
                        string successMessage = ConstantMessages.BUDGET_SUCCESS;
                        return Ok(new
                        {
                            data = data,
                            successMessage = successMessage
                        });
                    }
                    else
                    {
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD_FOUND);
                    }
                }
                else
                {
                    return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
                }

            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpGet("GetTeamBudget/{teamId}")]        
        public IActionResult GetTeamBudget(int teamId)
        {
            try
            {
                TeamComponent tc = new TeamComponent(_configuration);
                if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
                {
                    var data = tc.GetTeamBudget(teamId);
                    if (data != null)
                    {
                        return Ok(data);
                    }
                    else
                    {
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD_FOUND);
                    }
                }
                else
                {
                    return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
                }

            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        #endregion webAPIs

    }
}