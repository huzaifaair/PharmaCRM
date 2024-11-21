using CRM_V5_API.Models.Modules;
using CRM_V5_API.Models.Modules.Master;
using Microsoft.AspNetCore.Mvc;
using static CRM_V5_API.Models.Modules.Master.TerritoryManagementComponent;
using System.Data;
using static CRM_V5_API.Models.Modules.Setup.TeamComponent;
using System.Reflection;
using CRM_V5_API.Models.Modules.Setup;
using System.Security.Cryptography;
using static CRM_V5_API.Models.Modules.Master.DistrictManagement;
using CRM_V5_API.Service;
using CRM_V5_API.Models;
using MimeKit.Tnef;
using System.Net;
using System.ComponentModel.Design;
using System.Text.Json.Nodes;
using System.Drawing;
using OfficeOpenXml;
using System.Net.Http.Headers;
using Newtonsoft.Json;

namespace CRM_V5_API.Controllers.Modules.Master
{

    [Produces("application/json")]
    [Route("api/TerritoryManagement")]

    public class TerritoryManagementController : Controller
    {
        public readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;
        private readonly ILogger<TerritoryManagementController> _logger;


        public TerritoryManagementController(IConfiguration configuration, ITokenService tokenService, ILogger<TerritoryManagementController> logger)
        {
            _configuration = configuration;
            _tokenService = tokenService;
            _logger = logger;
        }


        [HttpGet("GetTeamTerritoriesBricksParentReplica/{companyId}/{teamId}/{LoginEmpid}/{Approvallevel}/{UserID}/{LoginUserRole}/{SelectedEmployee}")]
        public IActionResult GetTeamTerritoriesBricksParentReplica(string companyId, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee)
        {
            DataTable Territories = TerritoryManagementComponent.GetTeamTerritoriesBricksParentReplica(companyId, teamId, LoginEmpid, Approvallevel, UserID, LoginUserRole, SelectedEmployee, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TeamTerritoriesModel> TeamTerritoriesList = new List<TeamTerritoriesModel>();
            if (Territories.Rows.Count > 0)
            {
                for (int i = 0; i < Territories.Rows.Count; i++)
                {
                    TeamTerritoriesModel TeamTerritories = new TeamTerritoriesModel();
                    TeamTerritories.Compcode = Convert.ToString(Territories.Rows[i]["Compcode"]);
                    TeamTerritories.Teamid = Convert.ToString(Territories.Rows[i]["Teamid"]);
                    TeamTerritories.Empid = Convert.ToInt32(Territories.Rows[i]["Empid"]);
                    TeamTerritories.TerritoryID = Convert.ToString(Territories.Rows[i]["TerritoryID"]);
                    TeamTerritories.TerritoryName = Convert.ToString(Territories.Rows[i]["TerritoryName"]);
                    TeamTerritories.BrickId = Convert.ToString(Territories.Rows[i]["BrickId"]);
                    TeamTerritories.Brick = Convert.ToString(Territories.Rows[i]["Brick"]);
                    TeamTerritories.BrickAssignedto = Convert.ToString(Territories.Rows[i]["BrickAssignedto"]);
                    TeamTerritories.ChangeDescriptionSystemGenerated = Convert.ToString(Territories.Rows[i]["ChangeDescriptionSystemGenerated"]);
                    TeamTerritories.DSMComments = Convert.ToString(Territories.Rows[i]["DSMComments"]);
                    TeamTerritories.RequestCreatedByDSMName = Convert.ToString(Territories.Rows[i]["RequestCreatedByDSMName"]);
                    TeamTerritories.RequestCreatedOn = Convert.ToString(Territories.Rows[i]["RequestCreatedOn"]);
                    TeamTerritories.ApprovedBySM = Convert.ToInt32(Territories.Rows[i]["ApprovedBySM"]);
                    TeamTerritories.ApprovedDisapprovedOnSM = Convert.ToString(Territories.Rows[i]["ApprovedDisapprovedOnSM"]);
                    TeamTerritories.SMComments = Convert.ToString(Territories.Rows[i]["SMComments"]);
                    TeamTerritories.SMName = Convert.ToString(Territories.Rows[i]["SMName"]);
                    TeamTerritories.ApprovedByBUH = Convert.ToInt32(Territories.Rows[i]["ApprovedByBUH"]);
                    TeamTerritories.ApprovedDisapprovedOnBUH = Convert.ToString(Territories.Rows[i]["ApprovedDisapprovedOnBUH"]);
                    TeamTerritories.BUHComments = Convert.ToString(Territories.Rows[i]["BUHComments"]);
                    TeamTerritories.BUHName = Convert.ToString(Territories.Rows[i]["BUHName"]);
                    TeamTerritories.Approvallevel = Convert.ToInt32(Territories.Rows[i]["Approvallevel"]);
                    TeamTerritories.DID = Convert.ToInt32(Territories.Rows[i]["DID"]);
                    TeamTerritories.Active = Convert.ToString(Territories.Rows[i]["Active"]);
                    TeamTerritories.Status = Convert.ToString(Territories.Rows[i]["Status"]);
                    TeamTerritories.Pending = Convert.ToInt32(Territories.Rows[i]["Pending"]);
                    TeamTerritoriesList.Add(TeamTerritories);

                }

                if (TeamTerritoriesList.Count > 0)
                {

                    return Ok(TeamTerritoriesList);
                }
                else
                {
                    return Ok(TeamTerritoriesList);
                }

            }
            else
                return Ok(TeamTerritoriesList);

        }


        [HttpGet("GetTeamTerritoriesBricksParent/{companyId}/{teamId}/{LoginEmpid}/{Approvallevel}/{UserID}/{LoginUserRole}/{SelectedEmployee}")]
        public IActionResult GetTeamTerritoriesBricksParent(string companyId, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee)
        {
            DataTable Territories = TerritoryManagementComponent.GetTeamTerritoriesBricksParent(companyId, teamId, LoginEmpid, Approvallevel, UserID, LoginUserRole, SelectedEmployee, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TeamTerritoriesModel> TeamTerritoriesList = new List<TeamTerritoriesModel>();
            if (Territories.Rows.Count > 0)
            {
                for (int i = 0; i < Territories.Rows.Count; i++)
                {
                    TeamTerritoriesModel TeamTerritories = new TeamTerritoriesModel();
                    TeamTerritories.Compcode = Convert.ToString(Territories.Rows[i]["Compcode"]);
                    TeamTerritories.Teamid = Convert.ToString(Territories.Rows[i]["Teamid"]);
                    TeamTerritories.Empid = Convert.ToInt32(Territories.Rows[i]["Empid"]);
                    TeamTerritories.TerritoryID = Convert.ToString(Territories.Rows[i]["TerritoryID"]);
                    TeamTerritories.TerritoryName = Convert.ToString(Territories.Rows[i]["TerritoryName"]);
                    TeamTerritories.BrickId = Convert.ToString(Territories.Rows[i]["BrickId"]);
                    TeamTerritories.Brick = Convert.ToString(Territories.Rows[i]["Brick"]);
                    TeamTerritories.BrickAssignedto = Convert.ToString(Territories.Rows[i]["BrickAssignedto"]);
                    TeamTerritories.ChangeDescriptionSystemGenerated = Convert.ToString(Territories.Rows[i]["ChangeDescriptionSystemGenerated"]);
                    TeamTerritories.DSMComments = Convert.ToString(Territories.Rows[i]["DSMComments"]);
                    TeamTerritories.RequestCreatedByDSMName = Convert.ToString(Territories.Rows[i]["RequestCreatedByDSMName"]);
                    TeamTerritories.RequestCreatedOn = Convert.ToString(Territories.Rows[i]["RequestCreatedOn"]);
                    TeamTerritories.ApprovedBySM = Convert.ToInt32(Territories.Rows[i]["ApprovedBySM"]);
                    TeamTerritories.ApprovedDisapprovedOnSM = Convert.ToString(Territories.Rows[i]["ApprovedDisapprovedOnSM"]);
                    TeamTerritories.SMComments = Convert.ToString(Territories.Rows[i]["SMComments"]);
                    TeamTerritories.SMName = Convert.ToString(Territories.Rows[i]["SMName"]);
                    TeamTerritories.ApprovedByBUH = Convert.ToInt32(Territories.Rows[i]["ApprovedByBUH"]);
                    TeamTerritories.ApprovedDisapprovedOnBUH = Convert.ToString(Territories.Rows[i]["ApprovedDisapprovedOnBUH"]);
                    TeamTerritories.BUHComments = Convert.ToString(Territories.Rows[i]["BUHComments"]);
                    TeamTerritories.BUHName = Convert.ToString(Territories.Rows[i]["BUHName"]);
                    TeamTerritories.Approvallevel = Convert.ToInt32(Territories.Rows[i]["Approvallevel"]);
                    TeamTerritories.DID = Convert.ToInt32(Territories.Rows[i]["DID"]);
                    TeamTerritories.Active = Convert.ToString(Territories.Rows[i]["Active"]);
                    TeamTerritories.Status = Convert.ToString(Territories.Rows[i]["Status"]);
                    TeamTerritories.Pending = Convert.ToInt32(Territories.Rows[i]["Pending"]);
                    TeamTerritoriesList.Add(TeamTerritories);

                }

                if (TeamTerritoriesList.Count > 0)
                {

                    return Ok(TeamTerritoriesList);
                }
                else
                {
                    return Ok(TeamTerritoriesList);
                }

            }
            else
                return Ok(TeamTerritoriesList);

        }
        [HttpGet("GetTeamBricksWithoutSharing/{companyId}/{teamId}/{LoginEmpid}/{Approvallevel}/{UserID}/{LoginUserRole}/{SelectedEmployee}")]
        public IActionResult GetTeamBricksWithoutSharing(string companyId, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee)
        {
            try
            {
                DataSet GeneralDataSet = TerritoryManagementComponent.GetTeamBricksWithoutSharing(companyId, teamId, LoginEmpid, Approvallevel, UserID, LoginUserRole, SelectedEmployee, _configuration.GetConnectionString("ConnectionString").ToString());

                var TeamBricksWithoutSharingList = new List<TeamBricksWithoutSharingModel>();
                var TeamBricksWithoutTerritoryList = new List<TeamBricksWithoutTerritoryModel>();

                if (GeneralDataSet.Tables.Count > 0)
                {
                    
                    DataTable TeamBricksWithoutSharing = GeneralDataSet.Tables[0];
                    DataTable TeamBricksWithoutTerritory = GeneralDataSet.Tables[1];

                    if (TeamBricksWithoutSharing.Rows.Count > 0)
                    {
                        foreach (DataRow row in TeamBricksWithoutSharing.Rows)
                        {
                            var TeamBricksWithoutSharingModelObj = new TeamBricksWithoutSharingModel
                            {
                                BrickID = row["BrickID"]?.ToString(),
                                Territories = row["Territories"]?.ToString(),
                                CountBrickID = row["CountBrickID"] != DBNull.Value ? Convert.ToInt32(row["CountBrickID"]) : 0
                            };

                            TeamBricksWithoutSharingList.Add(TeamBricksWithoutSharingModelObj);
                        }
                    }

                    if (TeamBricksWithoutTerritory.Rows.Count > 0)
                    {
                        foreach (DataRow row in TeamBricksWithoutTerritory.Rows)
                        {
                            var TeamBricksWithoutTerritoryObj = new TeamBricksWithoutTerritoryModel
                            {
                                BrickID = row["BrickID"]?.ToString(),
                                BrickName = row["BrickName"]?.ToString(),
                                DistributorName = row["DistributorName"]?.ToString(),
                                CountBrickID = row["CountBrickID"] != DBNull.Value ? Convert.ToInt32(row["CountBrickID"]) : 0
                            };

                            TeamBricksWithoutTerritoryList.Add(TeamBricksWithoutTerritoryObj);
                        }
                    }
                    _logger.LogInformation("Successfully fetched team territories and bricks.");
                    return Ok(new {TeamBricksWithoutSharingList, TeamBricksWithoutTerritoryList });
                }
                else
                {
                    _logger.LogInformation("No data found for team territories and bricks.");
                    return Ok(new {TeamBricksWithoutSharingList, TeamBricksWithoutTerritoryList });
                }
            }
            catch (Exception ex)
            {
                // Log the error
                _logger.LogError(ex, "An error occurred while fetching team territories and bricks.");


                // Return a user-friendly error message
                return StatusCode(500, new { error = "An error has occurred. Please contact the system administrator." });
            }
        }
        [HttpGet("GetTeamBricksBrickWithoutTerritory/{companyId}/{teamId}/{LoginEmpid}/{Approvallevel}/{UserID}/{LoginUserRole}/{SelectedEmployee}")]
        public IActionResult GetTeamBricksBrickWithoutTerritory(string companyId, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee)
        {
            try
            {
                DataSet GeneralDataSet = TerritoryManagementComponent.GetTeamBricksBrickWithoutTerritory(companyId, teamId, LoginEmpid, Approvallevel, UserID, LoginUserRole, SelectedEmployee, _configuration.GetConnectionString("ConnectionString").ToString());


                var TeamBricksWithoutTerritoryList = new List<TeamBricksWithoutTerritoryModel>();

                if (GeneralDataSet.Tables.Count > 0)
                {


                    DataTable TeamBricksWithoutTerritory = GeneralDataSet.Tables[0];



                    if (TeamBricksWithoutTerritory.Rows.Count > 0)
                    {
                        foreach (DataRow row in TeamBricksWithoutTerritory.Rows)
                        {
                            var TeamBricksWithoutTerritoryObj = new TeamBricksWithoutTerritoryModel
                            {
                                BrickID = row["BrickID"]?.ToString(),
                                BrickName = row["BrickName"]?.ToString(),
                                DistributorName = row["DistributorName"]?.ToString(),
                                CountBrickID = row["CountBrickID"] != DBNull.Value ? Convert.ToInt32(row["CountBrickID"]) : 0
                            };

                            TeamBricksWithoutTerritoryList.Add(TeamBricksWithoutTerritoryObj);
                        }
                    }
                    _logger.LogInformation("Successfully fetched team territories and bricks.");
                    return Ok(new { TeamBricksWithoutTerritoryList });
                }
                else
                {
                    _logger.LogInformation("No data found for team territories and bricks.");
                    return Ok(new { TeamBricksWithoutTerritoryList });
                }
            }
            catch (Exception ex)
            {
                // Log the error
                _logger.LogError(ex, "An error occurred while fetching team territories and bricks.");


                // Return a user-friendly error message
                return StatusCode(500, new { error = "An error has occurred. Please contact the system administrator." });
            }
        }







        [HttpGet("GetTeamBricksWithoutSharingOnly/{companyId}/{teamId}/{LoginEmpid}/{Approvallevel}/{UserID}/{LoginUserRole}/{SelectedEmployee}")]
        public IActionResult GetTeamBricksWithoutSharingOnly(string companyId, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee)
        {
            try
            {
                DataSet GeneralDataSet = TerritoryManagementComponent.GetTeamBricksWithoutSharingOnly(companyId, teamId, LoginEmpid, Approvallevel, UserID, LoginUserRole, SelectedEmployee, _configuration.GetConnectionString("ConnectionString").ToString());

                var TeamBricksWithoutSharingList = new List<TeamBricksWithoutSharingModel>();
                var TeamBricksWithoutTerritoryList = new List<TeamBricksWithoutTerritoryModel>();

                if (GeneralDataSet.Tables.Count > 0)
                {

                    DataTable TeamBricksWithoutSharing = GeneralDataSet.Tables[0];
                    //DataTable TeamBricksWithoutTerritory = GeneralDataSet.Tables[1];

                    if (TeamBricksWithoutSharing.Rows.Count > 0)
                    {
                        foreach (DataRow row in TeamBricksWithoutSharing.Rows)
                        {
                            var TeamBricksWithoutSharingModelObj = new TeamBricksWithoutSharingModel
                            {
                                BrickID = row["BrickID"]?.ToString(),
                                Territories = row["Territories"]?.ToString(),
                                CountBrickID = row["CountBrickID"] != DBNull.Value ? Convert.ToInt32(row["CountBrickID"]) : 0
                            };

                            TeamBricksWithoutSharingList.Add(TeamBricksWithoutSharingModelObj);
                        }
                    }

                    //if (TeamBricksWithoutTerritory.Rows.Count > 0)
                    //{
                    //    foreach (DataRow row in TeamBricksWithoutTerritory.Rows)
                    //    {
                    //        var TeamBricksWithoutTerritoryObj = new TeamBricksWithoutTerritoryModel
                    //        {
                    //            BrickID = row["BrickID"]?.ToString(),
                    //            BrickName = row["BrickName"]?.ToString(),
                    //            DistributorName = row["DistributorName"]?.ToString(),
                    //            CountBrickID = row["CountBrickID"] != DBNull.Value ? Convert.ToInt32(row["CountBrickID"]) : 0
                    //        };

                    //        TeamBricksWithoutTerritoryList.Add(TeamBricksWithoutTerritoryObj);
                    //    }
                    //}
                    _logger.LogInformation("Successfully fetched team territories and bricks.");
                    return Ok(new { TeamBricksWithoutSharingList});
                }
                else
                {
                    _logger.LogInformation("No data found for team territories and bricks.");
                    return Ok(new {TeamBricksWithoutSharingList});
                }
            }
            catch (Exception ex)
            {
                // Log the error
                _logger.LogError(ex, "An error occurred while fetching team territories and bricks.");


                // Return a user-friendly error message
                return StatusCode(500, new { error = "An error has occurred. Please contact the system administrator." });
            }
        }

        [HttpGet("GetTeamTerritoriesSPOsParentReplica/{companyId}/{teamId}/{LoginEmpid}/{Approvallevel}/{UserID}/{LoginUserRole}/{SelectedEmployee}")]
        public IActionResult GetTeamTerritoriesSPOsParentReplica(string companyId, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee)
        {
            try
            {
                DataTable TerritoriesSPOs = TerritoryManagementComponent.GetTeamTerritoriesSPOsParentReplica(companyId, teamId, LoginEmpid, Approvallevel, UserID, LoginUserRole, SelectedEmployee, _configuration.GetConnectionString("ConnectionString").ToString());
                List<TeamTerritoriesSPOsModel> TeamTerritoriesSPOsList = new List<TeamTerritoriesSPOsModel>();
                if (TerritoriesSPOs.Rows.Count > 0)
                {
                    for (int i = 0; i < TerritoriesSPOs.Rows.Count; i++)
                    {
                        TeamTerritoriesSPOsModel TeamTerritories = new TeamTerritoriesSPOsModel();
                        TeamTerritories.Compcode = Convert.ToString(TerritoriesSPOs.Rows[i]["Compcode"]);
                        TeamTerritories.Teamid = Convert.ToString(TerritoriesSPOs.Rows[i]["Teamid"]);
                        TeamTerritories.Empid = Convert.ToInt32(TerritoriesSPOs.Rows[i]["Empid"]);
                        TeamTerritories.TerritoryID = Convert.ToString(TerritoriesSPOs.Rows[i]["TerritoryID"]);
                        TeamTerritories.TerritoryName = Convert.ToString(TerritoriesSPOs.Rows[i]["TerritoryName"]);
                        TeamTerritories.SPOId = Convert.ToString(TerritoriesSPOs.Rows[i]["SPOId"]);
                        TeamTerritories.SPO = Convert.ToString(TerritoriesSPOs.Rows[i]["SPO"]);
                        TeamTerritories.Allocatedwef = Convert.ToString(TerritoriesSPOs.Rows[i]["Allocatedwef"]);
                        TeamTerritories.Deallocatedwef = Convert.ToString(TerritoriesSPOs.Rows[i]["Deallocatedwef"]);
                        TeamTerritories.DSMComments = Convert.ToString(TerritoriesSPOs.Rows[i]["DSMComments"]);
                        TeamTerritories.RequestCreatedByDSMName = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedByDSMName"]);
                        TeamTerritories.RequestCreatedOn = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedOn"]);
                        TeamTerritories.ApprovedBySM = Convert.ToInt32(TerritoriesSPOs.Rows[i]["ApprovedBySM"]);
                        TeamTerritories.ApprovedDisapprovedOnSM = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedDisapprovedOnSM"]);
                        TeamTerritories.SMComments = Convert.ToString(TerritoriesSPOs.Rows[i]["SMComments"]);
                        TeamTerritories.SMName = Convert.ToString(TerritoriesSPOs.Rows[i]["SMName"]);
                        TeamTerritories.ApprovedByBUH = Convert.ToInt32(TerritoriesSPOs.Rows[i]["ApprovedByBUH"]);
                        TeamTerritories.ApprovedDisapprovedOnBUH = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedDisapprovedOnBUH"]);
                        TeamTerritories.BUHComments = Convert.ToString(TerritoriesSPOs.Rows[i]["BUHComments"]);
                        TeamTerritories.BUHName = Convert.ToString(TerritoriesSPOs.Rows[i]["BUHName"]);
                        TeamTerritories.Approvallevel = Convert.ToInt32(TerritoriesSPOs.Rows[i]["Approvallevel"]);
                        TeamTerritories.DID = Convert.ToInt32(TerritoriesSPOs.Rows[i]["DID"]);
                        TeamTerritories.Active = Convert.ToString(TerritoriesSPOs.Rows[i]["Active"]);
                        TeamTerritories.Status = Convert.ToString(TerritoriesSPOs.Rows[i]["Status"]);
                        TeamTerritories.Pending = Convert.ToInt32(TerritoriesSPOs.Rows[i]["Pending"]);
                        TeamTerritoriesSPOsList.Add(TeamTerritories);

                    }

                    if (TeamTerritoriesSPOsList.Count > 0)
                    {

                        return Ok(TeamTerritoriesSPOsList);
                    }
                    else
                    {
                        return Ok(TeamTerritoriesSPOsList);
                    }

                }
                else
                {
                    return Ok(TeamTerritoriesSPOsList);
                }
            }
            catch (Exception ex)
            {
                // Log the error
                _logger.LogError(ex, "An error occurred while fetching team territories and bricks.");

                // Return a user-friendly error message
                return StatusCode(500, new { error = "An error has been occurred. Please contact the system administrator." });
            }

        }


        [HttpGet("GetTeamTerritoriesSPOsParent/{companyId}/{teamId}/{LoginEmpid}/{Approvallevel}/{UserID}/{LoginUserRole}/{SelectedEmployee}")]
        public IActionResult GetTeamTerritoriesSPOsParent(string companyId, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee)
        {
            try
            {
                DataTable TerritoriesSPOs = TerritoryManagementComponent.GetTeamTerritoriesSPOsParent(companyId, teamId, LoginEmpid, Approvallevel, UserID, LoginUserRole, SelectedEmployee, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TeamTerritoriesSPOsModel> TeamTerritoriesSPOsList = new List<TeamTerritoriesSPOsModel>();
                if (TerritoriesSPOs.Rows.Count > 0)
                {
                    for (int i = 0; i < TerritoriesSPOs.Rows.Count; i++)
                    {
                        TeamTerritoriesSPOsModel TeamTerritories = new TeamTerritoriesSPOsModel();
                        TeamTerritories.Compcode = Convert.ToString(TerritoriesSPOs.Rows[i]["Compcode"]);
                        TeamTerritories.Teamid = Convert.ToString(TerritoriesSPOs.Rows[i]["Teamid"]);
                        TeamTerritories.Empid = Convert.ToInt32(TerritoriesSPOs.Rows[i]["Empid"]);
                        TeamTerritories.TerritoryID = Convert.ToString(TerritoriesSPOs.Rows[i]["TerritoryID"]);
                        TeamTerritories.TerritoryName = Convert.ToString(TerritoriesSPOs.Rows[i]["TerritoryName"]);
                        TeamTerritories.SPOId = Convert.ToString(TerritoriesSPOs.Rows[i]["SPOId"]);
                        TeamTerritories.SPO = Convert.ToString(TerritoriesSPOs.Rows[i]["SPO"]);
                        TeamTerritories.Allocatedwef = Convert.ToString(TerritoriesSPOs.Rows[i]["Allocatedwef"]);
                        TeamTerritories.Deallocatedwef = Convert.ToString(TerritoriesSPOs.Rows[i]["Deallocatedwef"]);
                        TeamTerritories.DSMComments = Convert.ToString(TerritoriesSPOs.Rows[i]["DSMComments"]);
                        TeamTerritories.RequestCreatedByDSMName = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedByDSMName"]);
                        TeamTerritories.RequestCreatedOn = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedOn"]);
                        TeamTerritories.ApprovedBySM = Convert.ToInt32(TerritoriesSPOs.Rows[i]["ApprovedBySM"]);
                        TeamTerritories.ApprovedDisapprovedOnSM = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedDisapprovedOnSM"]);
                        TeamTerritories.SMComments = Convert.ToString(TerritoriesSPOs.Rows[i]["SMComments"]);
                        TeamTerritories.SMName = Convert.ToString(TerritoriesSPOs.Rows[i]["SMName"]);
                        TeamTerritories.ApprovedByBUH = Convert.ToInt32(TerritoriesSPOs.Rows[i]["ApprovedByBUH"]);
                        TeamTerritories.ApprovedDisapprovedOnBUH = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedDisapprovedOnBUH"]);
                        TeamTerritories.BUHComments = Convert.ToString(TerritoriesSPOs.Rows[i]["BUHComments"]);
                        TeamTerritories.BUHName = Convert.ToString(TerritoriesSPOs.Rows[i]["BUHName"]);
                        TeamTerritories.Approvallevel = Convert.ToInt32(TerritoriesSPOs.Rows[i]["Approvallevel"]);
                        TeamTerritories.DID = Convert.ToInt32(TerritoriesSPOs.Rows[i]["DID"]);
                        TeamTerritories.Active = Convert.ToString(TerritoriesSPOs.Rows[i]["Active"]);
                        TeamTerritories.Status = Convert.ToString(TerritoriesSPOs.Rows[i]["Status"]);
                        TeamTerritories.Pending = Convert.ToInt32(TerritoriesSPOs.Rows[i]["Pending"]);
                        TeamTerritoriesSPOsList.Add(TeamTerritories);

                    }

                    if (TeamTerritoriesSPOsList.Count > 0)
                    {

                        return Ok(TeamTerritoriesSPOsList);
                    }
                    else
                    {
                        return Ok(TeamTerritoriesSPOsList);
                    }

                }
                else
                {
                    return Ok(TeamTerritoriesSPOsList);
                }
            }
            catch (Exception ex)
            {
                // Log the error
                _logger.LogError(ex, "An error occurred while fetching team territories and bricks.");

                // Return a user-friendly error message
                return StatusCode(500, new { error = "An error has been occurred. Please contact the system administrator." });
            }

        }


        [HttpGet("GetTeamTerritories/{companyId}/{teamId}/{LoginEmpid}/{Approvallevel}/{UserID}/{LoginUserRole}")]
        public IActionResult GetTeamTerritories(string companyId, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole)
        {
            APIResponse response = new APIResponse();

            DataSet TerritoriesBricks = TerritoryManagementComponent.GetTeamTerritories(companyId, teamId, LoginEmpid, Approvallevel, UserID, LoginUserRole, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TeamTerritoriesModel> TeamTerritoriesList = new List<TeamTerritoriesModel>();
            List<TeamTerritoriesSPOsModel> TeamTerritoriesSPOsList = new List<TeamTerritoriesSPOsModel>();

            if (TerritoriesBricks.Tables.Count >= 2) // Ensure there are at least two tables
            {
                DataTable Territories = TerritoriesBricks.Tables[0];
                DataTable TerritoriesSPOs = TerritoriesBricks.Tables[1];

                if (Territories.Rows.Count > 0)
                {
                    for (int i = 0; i < Territories.Rows.Count; i++)
                    {
                        TeamTerritoriesModel TeamTerritories = new TeamTerritoriesModel();
                        TeamTerritories.TerritoryID = Convert.ToString(Territories.Rows[i]["TerritoryID"]);
                        TeamTerritories.TerritoryName = Convert.ToString(Territories.Rows[i]["TerritoryName"]);
                        TeamTerritories.BrickId = Convert.ToString(Territories.Rows[i]["BrickId"]);
                        TeamTerritories.Brick = Convert.ToString(Territories.Rows[i]["Brick"]);
                        TeamTerritories.BrickAssignedto = Convert.ToString(Territories.Rows[i]["BrickAssignedto"]);
                        TeamTerritories.ChangeDescriptionSystemGenerated = Convert.ToString(Territories.Rows[i]["ChangeDescriptionSystemGenerated"]);
                        TeamTerritories.DSMComments = Convert.ToString(Territories.Rows[i]["DSMComments"]);
                        TeamTerritories.RequestCreatedByDSMName = Convert.ToString(Territories.Rows[i]["RequestCreatedByDSMName"]);
                        TeamTerritories.RequestCreatedOn = Convert.ToString(Territories.Rows[i]["RequestCreatedOn"]);
                        TeamTerritories.ApprovedBySM = Convert.ToInt32(Territories.Rows[i]["ApprovedBySM"]);
                        TeamTerritories.ApprovedDisapprovedOnSM = Convert.ToString(Territories.Rows[i]["ApprovedDisapprovedOnSM"]);
                        TeamTerritories.SMComments = Convert.ToString(Territories.Rows[i]["SMComments"]);
                        TeamTerritories.SMName = Convert.ToString(Territories.Rows[i]["SMName"]);
                        TeamTerritories.ApprovedByBUH = Convert.ToInt32(Territories.Rows[i]["ApprovedByBUH"]);
                        TeamTerritories.ApprovedDisapprovedOnBUH = Convert.ToString(Territories.Rows[i]["ApprovedDisapprovedOnBUH"]);
                        TeamTerritories.BUHComments = Convert.ToString(Territories.Rows[i]["BUHComments"]);
                        TeamTerritories.BUHName = Convert.ToString(Territories.Rows[i]["BUHName"]);
                        TeamTerritories.Approvallevel = Convert.ToInt32(Territories.Rows[i]["Approvallevel"]);
                        TeamTerritories.DID = Convert.ToInt32(Territories.Rows[i]["DID"]);
                        TeamTerritories.Active = Convert.ToString(Territories.Rows[i]["Active"]);
                        TeamTerritories.Status = Convert.ToString(Territories.Rows[i]["Status"]);

                        TeamTerritoriesList.Add(TeamTerritories);

                    }
                    if (TerritoriesSPOs.Rows.Count > 0)
                    {
                        for (int i = 0; i < TerritoriesSPOs.Rows.Count; i++)
                        {
                            TeamTerritoriesSPOsModel TeamTerritories = new TeamTerritoriesSPOsModel();
                            TeamTerritories.TerritoryID = Convert.ToString(TerritoriesSPOs.Rows[i]["TerritoryID"]);
                            TeamTerritories.TerritoryName = Convert.ToString(TerritoriesSPOs.Rows[i]["TerritoryName"]);
                            TeamTerritories.SPOId = Convert.ToString(TerritoriesSPOs.Rows[i]["SPOId"]);
                            TeamTerritories.SPO = Convert.ToString(TerritoriesSPOs.Rows[i]["SPO"]);
                            TeamTerritories.Allocatedwef = Convert.ToString(TerritoriesSPOs.Rows[i]["Allocatedwef"]);
                            TeamTerritories.Deallocatedwef = Convert.ToString(TerritoriesSPOs.Rows[i]["Deallocatedwef"]);
                            TeamTerritories.DSMComments = Convert.ToString(TerritoriesSPOs.Rows[i]["DSMComments"]);
                            TeamTerritories.RequestCreatedByDSMName = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedByDSMName"]);
                            TeamTerritories.RequestCreatedOn = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedOn"]);
                            TeamTerritories.ApprovedBySM = Convert.ToInt32(TerritoriesSPOs.Rows[i]["ApprovedBySM"]);
                            TeamTerritories.ApprovedDisapprovedOnSM = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedDisapprovedOnSM"]);
                            TeamTerritories.SMComments = Convert.ToString(TerritoriesSPOs.Rows[i]["SMComments"]);
                            TeamTerritories.SMName = Convert.ToString(TerritoriesSPOs.Rows[i]["SMName"]);
                            TeamTerritories.ApprovedByBUH = Convert.ToInt32(TerritoriesSPOs.Rows[i]["ApprovalbyBUH"]);
                            TeamTerritories.ApprovedDisapprovedOnBUH = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedDisapprovedOnBUH"]);
                            TeamTerritories.BUHComments = Convert.ToString(TerritoriesSPOs.Rows[i]["BUHComments"]);
                            TeamTerritories.BUHName = Convert.ToString(TerritoriesSPOs.Rows[i]["BUHName"]);
                            TeamTerritories.Approvallevel = Convert.ToInt32(TerritoriesSPOs.Rows[i]["Approvallevel"]);
                            TeamTerritories.DID = Convert.ToInt32(TerritoriesSPOs.Rows[i]["DID"]);
                            TeamTerritories.Active = Convert.ToString(TerritoriesSPOs.Rows[i]["Active"]);
                            TeamTerritories.Status = Convert.ToString(TerritoriesSPOs.Rows[i]["Status"]);

                            TeamTerritoriesSPOsList.Add(TeamTerritories);

                        }

                    }
                    if (TeamTerritoriesList.Count > 0 && TeamTerritoriesSPOsList.Count > 0)
                    {

                        return Ok(new { TeamTerritoriesList, TeamTerritoriesSPOsList });
                    }
                    else
                    {
                        return Ok(new { TeamTerritoriesList, TeamTerritoriesSPOsList });
                    }

                }
                else
                    return Ok(new { TeamTerritoriesList, TeamTerritoriesSPOsList });


            }
            else
            {
                return NotFound(new Response { StatusCode = 100, ErrorMessage = "Insufficient data tables found" });
            }
        }

        [HttpGet("GetTeamTerritoriesBricksReplica/{companyId}/{teamId}/{TerritoryID}/{Operation}/{ApprovalLevel}/{SelectedEmpID}")]
        public IActionResult GetTeamTerritoriesBricksReplica(string companyId, string teamId, string TerritoryID, string Operation, int ApprovalLevel, int SelectedEmpID)
        {

            DataTable TerritoriesBricks = TerritoryManagementComponent.GetTeamTerritoriesBricksReplica(companyId, teamId, TerritoryID, Operation, ApprovalLevel, SelectedEmpID,_configuration.GetConnectionString("ConnectionString").ToString());
            List<TerritoryBricksModel> TeamTerritoriesBricksList = new List<TerritoryBricksModel>();
            if (TerritoriesBricks.Rows.Count > 0)
            {
                for (int i = 0; i < TerritoriesBricks.Rows.Count; i++)
                {
                    TerritoryBricksModel TeamTerritories = new TerritoryBricksModel();
                    TeamTerritories.Compcode = Convert.ToString(TerritoriesBricks.Rows[i]["Compcode"]);
                    TeamTerritories.Teamid = Convert.ToString(TerritoriesBricks.Rows[i]["Teamid"]);
                    TeamTerritories.Empid = Convert.ToInt32(TerritoriesBricks.Rows[i]["Empid"]);
                    TeamTerritories.TerritoryID = Convert.ToString(TerritoriesBricks.Rows[i]["TerritoryID"]);
                    TeamTerritories.DistributoriId = Convert.ToString(TerritoriesBricks.Rows[i]["DistributoriId"]);

                    TeamTerritories.DistributorType = Convert.ToString(TerritoriesBricks.Rows[i]["DistributorType"]);


                    TeamTerritories.Distributor = Convert.ToString(TerritoriesBricks.Rows[i]["Distributor"]);
                    TeamTerritories.BrickId = Convert.ToString(TerritoriesBricks.Rows[i]["BrickId"]);
                    TeamTerritories.Brick = Convert.ToString(TerritoriesBricks.Rows[i]["Brick"]);
                    TeamTerritories.Allocatedwef = Convert.ToString(TerritoriesBricks.Rows[i]["Allocatedwef"]);
                    TeamTerritories.Deallocatedwef = Convert.ToString(TerritoriesBricks.Rows[i]["Deallocatedwef"]);
                    TeamTerritories.DID = Convert.ToInt32(TerritoriesBricks.Rows[i]["DID"]);

                    TeamTerritories.EntUser = Convert.ToString(TerritoriesBricks.Rows[i]["EntUser"]);
                    TeamTerritories.EntTerm = Convert.ToString(TerritoriesBricks.Rows[i]["EntTerm"]);
                    TeamTerritories.Active = Convert.ToBoolean(TerritoriesBricks.Rows[i]["Active"]);
                    TeamTerritories.UpCountryBrick = Convert.ToBoolean(TerritoriesBricks.Rows[i]["UpCountryBrick"]);
                    TeamTerritories.Operation = Convert.ToString(TerritoriesBricks.Rows[i]["Operation"]);
                    TeamTerritories.AllStatus = Convert.ToString(TerritoriesBricks.Rows[i]["AllStatus"]);

                    TeamTerritories.AllDID = Convert.ToString(TerritoriesBricks.Rows[i]["AllDID"]);
                    TeamTerritories.ChangeDescriptionSystemGenerated = Convert.ToString(TerritoriesBricks.Rows[i]["ChangeDescriptionSystemGenerated"]);
                    TeamTerritories.AllBrickID = Convert.ToString(TerritoriesBricks.Rows[i]["AllBrickID"]);
                    TeamTerritories.AllBrick = Convert.ToString(TerritoriesBricks.Rows[i]["AllBrick"]);
                    TeamTerritories.LastSavedby = Convert.ToString(TerritoriesBricks.Rows[i]["LastSavedby"]);
                    TeamTerritories.LastSavedon = Convert.ToString(TerritoriesBricks.Rows[i]["LastSavedon"]);
                    TeamTerritories.LastSavedDate = Convert.ToString(TerritoriesBricks.Rows[i]["LastSavedDate"]);

                    TeamTerritories.Status = Convert.ToString(TerritoriesBricks.Rows[i]["Status"]);
                    TeamTerritories.DSMComments = Convert.ToString(TerritoriesBricks.Rows[i]["DSMComments"]);
                    TeamTerritories.RequestCreatedByEmpName = Convert.ToString(TerritoriesBricks.Rows[i]["RequestCreatedByEmpName"]);
                    TeamTerritories.RequestCreatedOn = Convert.ToString(TerritoriesBricks.Rows[i]["RequestCreatedOn"]);
                    TeamTerritories.RequestCreatedByUser = Convert.ToString(TerritoriesBricks.Rows[i]["RequestCreatedByUser"]);
                    TeamTerritories.RequestCreatedByUserCode = Convert.ToString(TerritoriesBricks.Rows[i]["RequestCreatedByUserCode"]);
                    TeamTerritories.RequestCreatedByUserEmpID = Convert.ToString(TerritoriesBricks.Rows[i]["RequestCreatedByUserEmpID"]);
                    TeamTerritories.RequestCreatedByTerm = Convert.ToString(TerritoriesBricks.Rows[i]["RequestCreatedByTerm"]);
                    TeamTerritories.RequestCreatedByTermIP = Convert.ToString(TerritoriesBricks.Rows[i]["RequestCreatedByTermIP"]);
                    TeamTerritories.ApprovedBySM = Convert.ToInt32(TerritoriesBricks.Rows[i]["ApprovedBySM"]);
                    TeamTerritories.ApprovedDisapprovedOnSM = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedDisapprovedOnSM"]);
                    TeamTerritories.SMComments = Convert.ToString(TerritoriesBricks.Rows[i]["SMComments"]);
                    TeamTerritories.SMName = Convert.ToString(TerritoriesBricks.Rows[i]["SMName"]);
                    TeamTerritories.ApprovedBySMTerm = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedBySMTerm"]);
                    TeamTerritories.ApprovedBySMTermIP = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedBySMTermIP"]);
                    TeamTerritories.ApprovedBySMUser = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedBySMUser"]);
                    TeamTerritories.ApprovedBySMUserCode = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedBySMUserCode"]);

                    TeamTerritories.ApprovedByBUH = Convert.ToInt32(TerritoriesBricks.Rows[i]["ApprovedByBUH"]);
                    TeamTerritories.ApprovedDisapprovedOnBUH = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedDisapprovedOnBUH"]);
                    TeamTerritories.BUHComments = Convert.ToString(TerritoriesBricks.Rows[i]["BUHComments"]);
                    TeamTerritories.BUHName = Convert.ToString(TerritoriesBricks.Rows[i]["BUHName"]);
                    TeamTerritories.ApprovedByBUHTerm = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedByBUHTerm"]);
                    TeamTerritories.ApprovedByBUHTermIP = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedByBUHTermIP"]);
                    TeamTerritories.ApprovedByBUHUser = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedByBUHUser"]);
                    TeamTerritories.ApprovedByBUHUserCode = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedByBUHUserCode"]);

                    TeamTerritoriesBricksList.Add(TeamTerritories);

                }
                if (TeamTerritoriesBricksList.Count > 0)

                    return Ok(TeamTerritoriesBricksList);

                else
                {
                    return Ok(TeamTerritoriesBricksList);
                }

            }
            else
                return Ok(TeamTerritoriesBricksList);


        }




        [HttpGet("GetTeamTerritoriesBricks/{companyId}/{teamId}/{TerritoryID}/{Operation}/{ApprovalLevel}/{SelectedEmpID}")]
        public IActionResult GetTeamTerritoriesBricks(string companyId, string teamId, string TerritoryID, string Operation, int ApprovalLevel,int SelectedEmpID)
        {

            DataTable TerritoriesBricks = TerritoryManagementComponent.GetTeamTerritoriesBricks(companyId, teamId, TerritoryID, Operation, ApprovalLevel, SelectedEmpID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TerritoryBricksModel> TeamTerritoriesBricksList = new List<TerritoryBricksModel>();
            if (TerritoriesBricks.Rows.Count > 0)
            {
                for (int i = 0; i < TerritoriesBricks.Rows.Count; i++)
                {
                    TerritoryBricksModel TeamTerritories = new TerritoryBricksModel();
                    TeamTerritories.Compcode = Convert.ToString(TerritoriesBricks.Rows[i]["Compcode"]);
                    TeamTerritories.Teamid = Convert.ToString(TerritoriesBricks.Rows[i]["Teamid"]);
                    TeamTerritories.Empid = Convert.ToInt32(TerritoriesBricks.Rows[i]["Empid"]);

                    TeamTerritories.TerritoryID = Convert.ToString(TerritoriesBricks.Rows[i]["TerritoryID"]);
                    TeamTerritories.DistributoriId = Convert.ToString(TerritoriesBricks.Rows[i]["DistributoriId"]);
                    TeamTerritories.Distributor = Convert.ToString(TerritoriesBricks.Rows[i]["Distributor"]);
                    TeamTerritories.BrickId = Convert.ToString(TerritoriesBricks.Rows[i]["BrickId"]);
                    TeamTerritories.Brick = Convert.ToString(TerritoriesBricks.Rows[i]["Brick"]);
                    TeamTerritories.Allocatedwef = Convert.ToString(TerritoriesBricks.Rows[i]["Allocatedwef"]);
                    TeamTerritories.Deallocatedwef = Convert.ToString(TerritoriesBricks.Rows[i]["Deallocatedwef"]);
                    TeamTerritories.DID = Convert.ToInt32(TerritoriesBricks.Rows[i]["DID"]);

                    TeamTerritories.EntUser = Convert.ToString(TerritoriesBricks.Rows[i]["EntUser"]);
                    TeamTerritories.EntTerm = Convert.ToString(TerritoriesBricks.Rows[i]["EntTerm"]);
                    TeamTerritories.Active = Convert.ToBoolean(TerritoriesBricks.Rows[i]["Active"]);
                    TeamTerritories.UpCountryBrick = Convert.ToBoolean(TerritoriesBricks.Rows[i]["UpCountryBrick"]);
                    TeamTerritories.Operation = Convert.ToString(TerritoriesBricks.Rows[i]["Operation"]);
                    TeamTerritories.AllStatus = Convert.ToString(TerritoriesBricks.Rows[i]["AllStatus"]);

                    TeamTerritories.AllDID = Convert.ToString(TerritoriesBricks.Rows[i]["AllDID"]);
                    TeamTerritories.ChangeDescriptionSystemGenerated = Convert.ToString(TerritoriesBricks.Rows[i]["ChangeDescriptionSystemGenerated"]);
                    TeamTerritories.AllBrickID = Convert.ToString(TerritoriesBricks.Rows[i]["AllBrickID"]);
                    TeamTerritories.AllBrick = Convert.ToString(TerritoriesBricks.Rows[i]["AllBrick"]);
                    TeamTerritories.LastSavedby = Convert.ToString(TerritoriesBricks.Rows[i]["LastSavedby"]);
                    TeamTerritories.LastSavedon = Convert.ToString(TerritoriesBricks.Rows[i]["LastSavedon"]);
                    TeamTerritories.LastSavedDate = Convert.ToString(TerritoriesBricks.Rows[i]["LastSavedDate"]);

                    TeamTerritories.Status = Convert.ToString(TerritoriesBricks.Rows[i]["Status"]);
                    TeamTerritories.DSMComments = Convert.ToString(TerritoriesBricks.Rows[i]["DSMComments"]);
                    TeamTerritories.RequestCreatedByEmpName = Convert.ToString(TerritoriesBricks.Rows[i]["RequestCreatedByEmpName"]);
                    TeamTerritories.RequestCreatedOn = Convert.ToString(TerritoriesBricks.Rows[i]["RequestCreatedOn"]);
                    TeamTerritories.RequestCreatedByUser = Convert.ToString(TerritoriesBricks.Rows[i]["RequestCreatedByUser"]);
                    TeamTerritories.RequestCreatedByUserCode = Convert.ToString(TerritoriesBricks.Rows[i]["RequestCreatedByUserCode"]);
                    TeamTerritories.RequestCreatedByUserEmpID = Convert.ToString(TerritoriesBricks.Rows[i]["RequestCreatedByUserEmpID"]);
                    TeamTerritories.RequestCreatedByTerm = Convert.ToString(TerritoriesBricks.Rows[i]["RequestCreatedByTerm"]);
                    TeamTerritories.RequestCreatedByTermIP = Convert.ToString(TerritoriesBricks.Rows[i]["RequestCreatedByTermIP"]);
                    TeamTerritories.ApprovedBySM = Convert.ToInt32(TerritoriesBricks.Rows[i]["ApprovedBySM"]);
                    TeamTerritories.ApprovedDisapprovedOnSM = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedDisapprovedOnSM"]);
                    TeamTerritories.SMComments = Convert.ToString(TerritoriesBricks.Rows[i]["SMComments"]);
                    TeamTerritories.SMName = Convert.ToString(TerritoriesBricks.Rows[i]["SMName"]);
                    TeamTerritories.ApprovedBySMTerm = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedBySMTerm"]);
                    TeamTerritories.ApprovedBySMTermIP = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedBySMTermIP"]);
                    TeamTerritories.ApprovedBySMUser = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedBySMUser"]);
                    TeamTerritories.ApprovedBySMUserCode = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedBySMUserCode"]);

                    TeamTerritories.ApprovedByBUH = Convert.ToInt32(TerritoriesBricks.Rows[i]["ApprovedByBUH"]);
                    TeamTerritories.ApprovedDisapprovedOnBUH = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedDisapprovedOnBUH"]);
                    TeamTerritories.BUHComments = Convert.ToString(TerritoriesBricks.Rows[i]["BUHComments"]);
                    TeamTerritories.BUHName = Convert.ToString(TerritoriesBricks.Rows[i]["BUHName"]);
                    TeamTerritories.ApprovedByBUHTerm = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedByBUHTerm"]);
                    TeamTerritories.ApprovedByBUHTermIP = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedByBUHTermIP"]);
                    TeamTerritories.ApprovedByBUHUser = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedByBUHUser"]);
                    TeamTerritories.ApprovedByBUHUserCode = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedByBUHUserCode"]);

                    TeamTerritoriesBricksList.Add(TeamTerritories);

                }
                if (TeamTerritoriesBricksList.Count > 0)

                    return Ok(TeamTerritoriesBricksList);

                else
                {
                    return Ok(TeamTerritoriesBricksList);
                }

            }
            else
                return Ok(TeamTerritoriesBricksList);


        }

        [HttpGet("GetTeamTerritoriesSPOsReplica/{companyId}/{teamId}/{TerritoryID}/{ApprovalLevel}/{Operation}/{SelectedEmpID}")]
        public IActionResult GetTeamTerritoriesSPOsReplica(string companyId, string teamId, string TerritoryID, int ApprovalLevel, string Operation,int SelectedEmpID)
        {
            DataTable TerritoriesSPOs = TerritoryManagementComponent.GetTeamTerritoriesSPOsReplica(companyId, teamId, TerritoryID, Operation, ApprovalLevel, SelectedEmpID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TerritorySPOModel> TeamTerritoriesSPOsList = new List<TerritorySPOModel>();
            if (TerritoriesSPOs.Rows.Count > 0)
            {
                for (int i = 0; i < TerritoriesSPOs.Rows.Count; i++)
                {
                    TerritorySPOModel TeamTerritories = new TerritorySPOModel();
                    TeamTerritories.Compcode = Convert.ToString(TerritoriesSPOs.Rows[i]["Compcode"]);
                    TeamTerritories.Teamid = Convert.ToString(TerritoriesSPOs.Rows[i]["Teamid"]);
                    TeamTerritories.Empid = Convert.ToInt32(TerritoriesSPOs.Rows[i]["Empid"]);
                    TeamTerritories.TerritoryID = Convert.ToString(TerritoriesSPOs.Rows[i]["TerritoryID"]);
                    TeamTerritories.SPOEmpCode = Convert.ToString(TerritoriesSPOs.Rows[i]["SPOEmpCode"]);
                    TeamTerritories.SPOEmpName = Convert.ToString(TerritoriesSPOs.Rows[i]["SPOEmpName"]);
                    TeamTerritories.Allocatedwef = Convert.ToString(TerritoriesSPOs.Rows[i]["Allocatedwef"]);
                    TeamTerritories.Deallocatedwef = Convert.ToString(TerritoriesSPOs.Rows[i]["Deallocatedwef"]);
                    TeamTerritories.DID = Convert.ToInt32(TerritoriesSPOs.Rows[i]["DID"]);

                    TeamTerritories.EntUser = Convert.ToString(TerritoriesSPOs.Rows[i]["EntUser"]);
                    TeamTerritories.EntdateTime = Convert.ToString(TerritoriesSPOs.Rows[i]["EntdateTime"]);
                    TeamTerritories.DSMComments = Convert.ToString(TerritoriesSPOs.Rows[i]["DSMComments"]);
                    TeamTerritories.EntTerm = Convert.ToString(TerritoriesSPOs.Rows[i]["EntTerm"]);
                    TeamTerritories.Active = Convert.ToBoolean(TerritoriesSPOs.Rows[i]["Active"]);
                    TeamTerritories.Operation = Convert.ToString(TerritoriesSPOs.Rows[i]["Operation"]);
                    TeamTerritories.AllSPOID = Convert.ToString(TerritoriesSPOs.Rows[i]["AllSPOID"]);
                    TeamTerritories.AllSPO = Convert.ToString(TerritoriesSPOs.Rows[i]["AllSPO"]);
                    TeamTerritories.AllDID = Convert.ToString(TerritoriesSPOs.Rows[i]["AllDID"]);
                    TeamTerritories.LastSavedby = Convert.ToString(TerritoriesSPOs.Rows[i]["LastSavedby"]);
                    TeamTerritories.LastSavedon = Convert.ToString(TerritoriesSPOs.Rows[i]["LastSavedon"]);
                    TeamTerritories.LastSavedDate = Convert.ToString(TerritoriesSPOs.Rows[i]["LastSavedDate"]);
                    TeamTerritories.Allallocatedwef = Convert.ToString(TerritoriesSPOs.Rows[i]["Allallocatedwef"]);
                    TeamTerritories.Alldeallocatedwef = Convert.ToString(TerritoriesSPOs.Rows[i]["Alldeallocatedwef"]);
                    TeamTerritories.Status = Convert.ToString(TerritoriesSPOs.Rows[i]["Status"]);
                    TeamTerritories.AllStatus = Convert.ToString(TerritoriesSPOs.Rows[i]["AllStatus"]);
                    TeamTerritories.RequestCreatedByEmpName = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedByEmpName"]);
                    TeamTerritories.RequestCreatedOn = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedOn"]);
                    TeamTerritories.RequestCreatedByUser = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedByUser"]);
                    TeamTerritories.RequestCreatedByUserCode = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedByUserCode"]);
                    TeamTerritories.RequestCreatedByUserEmpID = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedByUserEmpID"]);
                    TeamTerritories.RequestCreatedByTerm = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedByTerm"]);
                    TeamTerritories.RequestCreatedByTermIP = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedByTermIP"]);
                    TeamTerritories.ApprovedBySM = Convert.ToInt32(TerritoriesSPOs.Rows[i]["ApprovedBySM"]);
                    TeamTerritories.ApprovedDisapprovedOnSM = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedDisapprovedOnSM"]);
                    TeamTerritories.SMComments = Convert.ToString(TerritoriesSPOs.Rows[i]["SMComments"]);
                    TeamTerritories.SMName = Convert.ToString(TerritoriesSPOs.Rows[i]["SMName"]);
                    TeamTerritories.ApprovedBySMTerm = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedBySMTerm"]);
                    TeamTerritories.ApprovedBySMTermIP = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedBySMTermIP"]);
                    TeamTerritories.ApprovedBySMUser = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedBySMUser"]);
                    TeamTerritories.ApprovedBySMUserCode = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedBySMUserCode"]);
                    TeamTerritories.ApprovedByBUH = Convert.ToInt32(TerritoriesSPOs.Rows[i]["ApprovedByBUH"]);
                    TeamTerritories.ApprovedDisapprovedOnBUH = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedDisapprovedOnBUH"]);
                    TeamTerritories.BUHComments = Convert.ToString(TerritoriesSPOs.Rows[i]["BUHComments"]);
                    TeamTerritories.BUHName = Convert.ToString(TerritoriesSPOs.Rows[i]["BUHName"]);
                    TeamTerritories.ApprovedByBUHTerm = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedByBUHTerm"]);
                    TeamTerritories.ApprovedByBUHTermIP = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedByBUHTermIP"]);
                    TeamTerritories.ApprovedByBUHUser = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedByBUHUser"]);
                    TeamTerritories.ApprovedByBUHUserCode = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedByBUHUserCode"]);
                    TeamTerritoriesSPOsList.Add(TeamTerritories);

                }
                if (TeamTerritoriesSPOsList.Count > 0)

                    return Ok(TeamTerritoriesSPOsList);

                else
                {
                    return Ok(TeamTerritoriesSPOsList);
                }

            }
            else
                return Ok(TeamTerritoriesSPOsList);


        }



        [HttpGet("GetTeamTerritoriesSPOs/{companyId}/{teamId}/{TerritoryID}/{ApprovalLevel}/{Operation}/{SelectedEmpID}")]
        public IActionResult GetTeamTerritoriesSPOs(string companyId, string teamId, string TerritoryID, int ApprovalLevel, string Operation,int SelectedEmpID)
        {
            DataTable TerritoriesSPOs = TerritoryManagementComponent.GetTeamTerritoriesSPOs(companyId, teamId, TerritoryID, Operation, ApprovalLevel, SelectedEmpID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TerritorySPOModel> TeamTerritoriesSPOsList = new List<TerritorySPOModel>();
            if (TerritoriesSPOs.Rows.Count > 0)
            {
                for (int i = 0; i < TerritoriesSPOs.Rows.Count; i++)
                {
                    TerritorySPOModel TeamTerritories = new TerritorySPOModel();
                    TeamTerritories.Compcode = Convert.ToString(TerritoriesSPOs.Rows[i]["Compcode"]);
                    TeamTerritories.Teamid = Convert.ToString(TerritoriesSPOs.Rows[i]["Teamid"]);
                    TeamTerritories.Empid = Convert.ToInt32(TerritoriesSPOs.Rows[i]["Empid"]);
                    TeamTerritories.TerritoryID = Convert.ToString(TerritoriesSPOs.Rows[i]["TerritoryID"]);
                    TeamTerritories.SPOEmpCode = Convert.ToString(TerritoriesSPOs.Rows[i]["SPOEmpCode"]);
                    TeamTerritories.SPOEmpName = Convert.ToString(TerritoriesSPOs.Rows[i]["SPOEmpName"]);
                    TeamTerritories.Allocatedwef = Convert.ToString(TerritoriesSPOs.Rows[i]["Allocatedwef"]);
                    TeamTerritories.Deallocatedwef = Convert.ToString(TerritoriesSPOs.Rows[i]["Deallocatedwef"]);
                    TeamTerritories.DID = Convert.ToInt32(TerritoriesSPOs.Rows[i]["DID"]);

                    TeamTerritories.EntUser = Convert.ToString(TerritoriesSPOs.Rows[i]["EntUser"]);
                    TeamTerritories.EntdateTime = Convert.ToString(TerritoriesSPOs.Rows[i]["EntdateTime"]);
                    TeamTerritories.DSMComments = Convert.ToString(TerritoriesSPOs.Rows[i]["DSMComments"]);
                    TeamTerritories.EntTerm = Convert.ToString(TerritoriesSPOs.Rows[i]["EntTerm"]);
                    TeamTerritories.Active = Convert.ToBoolean(TerritoriesSPOs.Rows[i]["Active"]);
                    TeamTerritories.Operation = Convert.ToString(TerritoriesSPOs.Rows[i]["Operation"]);
                    TeamTerritories.AllSPOID = Convert.ToString(TerritoriesSPOs.Rows[i]["AllSPOID"]);
                    TeamTerritories.AllSPO = Convert.ToString(TerritoriesSPOs.Rows[i]["AllSPO"]);
                    TeamTerritories.AllDID = Convert.ToString(TerritoriesSPOs.Rows[i]["AllDID"]);
                    TeamTerritories.LastSavedby = Convert.ToString(TerritoriesSPOs.Rows[i]["LastSavedby"]);
                    TeamTerritories.LastSavedon = Convert.ToString(TerritoriesSPOs.Rows[i]["LastSavedon"]);
                    TeamTerritories.LastSavedDate = Convert.ToString(TerritoriesSPOs.Rows[i]["LastSavedDate"]);
                    TeamTerritories.Allallocatedwef = Convert.ToString(TerritoriesSPOs.Rows[i]["Allallocatedwef"]);
                    TeamTerritories.Alldeallocatedwef = Convert.ToString(TerritoriesSPOs.Rows[i]["Alldeallocatedwef"]);
                    TeamTerritories.Status = Convert.ToString(TerritoriesSPOs.Rows[i]["Status"]);
                    TeamTerritories.AllStatus = Convert.ToString(TerritoriesSPOs.Rows[i]["AllStatus"]);
                    TeamTerritories.RequestCreatedByEmpName = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedByEmpName"]);
                    TeamTerritories.RequestCreatedOn = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedOn"]);
                    TeamTerritories.RequestCreatedByUser = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedByUser"]);
                    TeamTerritories.RequestCreatedByUserCode = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedByUserCode"]);
                    TeamTerritories.RequestCreatedByUserEmpID = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedByUserEmpID"]);
                    TeamTerritories.RequestCreatedByTerm = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedByTerm"]);
                    TeamTerritories.RequestCreatedByTermIP = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedByTermIP"]);
                    TeamTerritories.ApprovedBySM = Convert.ToInt32(TerritoriesSPOs.Rows[i]["ApprovedBySM"]);
                    TeamTerritories.ApprovedDisapprovedOnSM = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedDisapprovedOnSM"]);
                    TeamTerritories.SMComments = Convert.ToString(TerritoriesSPOs.Rows[i]["SMComments"]);
                    TeamTerritories.SMName = Convert.ToString(TerritoriesSPOs.Rows[i]["SMName"]);
                    TeamTerritories.ApprovedBySMTerm = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedBySMTerm"]);
                    TeamTerritories.ApprovedBySMTermIP = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedBySMTermIP"]);
                    TeamTerritories.ApprovedBySMUser = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedBySMUser"]);
                    TeamTerritories.ApprovedBySMUserCode = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedBySMUserCode"]);
                    TeamTerritories.ApprovedByBUH = Convert.ToInt32(TerritoriesSPOs.Rows[i]["ApprovedByBUH"]);
                    TeamTerritories.ApprovedDisapprovedOnBUH = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedDisapprovedOnBUH"]);
                    TeamTerritories.BUHComments = Convert.ToString(TerritoriesSPOs.Rows[i]["BUHComments"]);
                    TeamTerritories.BUHName = Convert.ToString(TerritoriesSPOs.Rows[i]["BUHName"]);
                    TeamTerritories.ApprovedByBUHTerm = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedByBUHTerm"]);
                    TeamTerritories.ApprovedByBUHTermIP = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedByBUHTermIP"]);
                    TeamTerritories.ApprovedByBUHUser = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedByBUHUser"]);
                    TeamTerritories.ApprovedByBUHUserCode = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedByBUHUserCode"]);
                    TeamTerritoriesSPOsList.Add(TeamTerritories);

                }
                if (TeamTerritoriesSPOsList.Count > 0)

                    return Ok(TeamTerritoriesSPOsList);

                else
                {
                    return Ok(TeamTerritoriesSPOsList);
                }

            }
            else
                return Ok(TeamTerritoriesSPOsList);


        }
        [HttpPost("SaveTerritoryBricksReplica")]
        public IActionResult SaveTerritoryBricksReplica([FromBody] List<TerritoryBricksModel> TerritoryBricks, string Operation, int Approvallevel)

        {
            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string Message = "";


            if (TerritoryBricks == null || TerritoryBricks.Count == 0)
            {
                return BadRequest("No data received.");
            }

            string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
            EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty;
            Utilities Utilities = new Utilities(_configuration);
            Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            EntUser = Utilities.GetUserid(Prefix);
            EntUserCode = Utilities.UserIdCode(Prefix);
            EntTerm = Utilities.GetTerminalId(HttpContext);
            EntTermIP = Utilities.GetTerminalIP(HttpContext);
            EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
            UserRole = Utilities.GetUserRole(Prefix);
            EntUserEmpName = Utilities.GetUserEmpName(Prefix);


            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("Teamid", typeof(string));
            dataTable.Columns.Add("Empid", typeof(int));
            dataTable.Columns.Add("TerritoryID", typeof(string));
            dataTable.Columns.Add("DistributoriId", typeof(string));
            dataTable.Columns.Add("DistributorType", typeof(string));
            dataTable.Columns.Add("DID", typeof(int));
            dataTable.Columns.Add("BrickId", typeof(string));
            dataTable.Columns.Add("Allocatedwef", typeof(string));
            dataTable.Columns.Add("Deallocatedwef", typeof(string));
            dataTable.Columns.Add("DSMComments", typeof(string));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("EntUserEmpID", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("Active", typeof(bool));
            dataTable.Columns.Add("UpCountryBrick", typeof(bool));
            dataTable.Columns.Add("Operation", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("UserRole", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));
            dataTable.Columns.Add("Status", typeof(string));
            dataTable.Columns.Add("LastSavedDate", typeof(string));

            // Add rows to the DataTable
            foreach (var territoryBrick in TerritoryBricks)
            {
                
                    if (dataTable.Rows.Count > 0)
                    {
                        DataRow[] foundRows = dataTable.Select(
                        $"Teamid = '{territoryBrick.Teamid}' AND " +
                        $"TerritoryID = '{territoryBrick.TerritoryID}' AND " +
                        $"BrickId = '{territoryBrick.BrickId}'");
                        if (foundRows.Length > 0)
                        {
                            if ((foundRows[0]["Deallocatedwef"] == DBNull.Value || foundRows[0]["Deallocatedwef"].ToString() == "") &&
                            (territoryBrick.Deallocatedwef == null || territoryBrick.Deallocatedwef.ToString() == ""))
                            {
                                continue;
                            }
                        }
                    }
                
                DataRow row = dataTable.NewRow();
                row["Compcode"] = territoryBrick.Compcode;
                row["Teamid"] = territoryBrick.Teamid;
                row["Empid"] = territoryBrick.Empid;
                row["TerritoryID"] = territoryBrick.TerritoryID;
                row["DistributoriId"] = territoryBrick.DistributoriId;
                row["DistributorType"] = territoryBrick.DistributorType;
                row["DID"] = territoryBrick.DID;
                row["BrickId"] = territoryBrick.BrickId;
                row["Allocatedwef"] = territoryBrick.Allocatedwef;
                row["Deallocatedwef"] = territoryBrick.Deallocatedwef;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["Active"] = territoryBrick.Active;
                row["DSMComments"] = territoryBrick.DSMComments;
                row["UpCountryBrick"] = territoryBrick.UpCountryBrick;
                row["Active"] = territoryBrick.Active;
                row["Operation"] = territoryBrick.Operation;
                row["Status"] = territoryBrick.Status;
                row["LastSavedDate"] = territoryBrick.LastSavedDate;
                row["EntUserEmpID"] = EntUserEmpID;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["UserRole"] = UserRole;
                row["EntUserEmpName"] = EntUserEmpName + " (" + UserRole + ")";
                dataTable.Rows.Add(row);
                
            }

            DataTable TeamDistrictTerritory = TerritoryManagementComponent.SaveTerritoryBricksReplica(dataTable, Operation, Approvallevel, _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            List<TerritoryBricksModel> TeamTerritoryBrickList = new List<TerritoryBricksModel>();
            if (TeamDistrictTerritory.Rows.Count >= 0)
            {

                for (int i = 0; i < TeamDistrictTerritory.Rows.Count; i++)
                {
                    TerritoryBricksModel ObjTeamTerritoryBrick = new TerritoryBricksModel();
                    ObjTeamTerritoryBrick.Compcode = Convert.ToString(TeamDistrictTerritory.Rows[i]["Compcode"]);
                    ObjTeamTerritoryBrick.Teamid = Convert.ToString(TeamDistrictTerritory.Rows[i]["Teamid"]);
                    ObjTeamTerritoryBrick.Empid = Convert.ToInt32(TeamDistrictTerritory.Rows[i]["Empid"]);
                    ObjTeamTerritoryBrick.TerritoryID = Convert.ToString(TeamDistrictTerritory.Rows[i]["TerritoryID"]);
                    ObjTeamTerritoryBrick.DistributoriId = Convert.ToString(TeamDistrictTerritory.Rows[i]["DistributoriId"]);
                    ObjTeamTerritoryBrick.DistributorType = Convert.ToString(TeamDistrictTerritory.Rows[i]["DistributorType"]);


                    ObjTeamTerritoryBrick.Distributor = Convert.ToString(TeamDistrictTerritory.Rows[i]["Distributor"]);
                    ObjTeamTerritoryBrick.BrickId = Convert.ToString(TeamDistrictTerritory.Rows[i]["BrickId"]);
                    ObjTeamTerritoryBrick.Brick = Convert.ToString(TeamDistrictTerritory.Rows[i]["Brick"]);
                    ObjTeamTerritoryBrick.Allocatedwef = Convert.ToString(TeamDistrictTerritory.Rows[i]["Allocatedwef"]);
                    ObjTeamTerritoryBrick.Deallocatedwef = Convert.ToString(TeamDistrictTerritory.Rows[i]["Deallocatedwef"]);
                    ObjTeamTerritoryBrick.DID = Convert.ToInt32(TeamDistrictTerritory.Rows[i]["DID"]);
                    ObjTeamTerritoryBrick.EntUser = Convert.ToString(TeamDistrictTerritory.Rows[i]["EntUser"]);
                    ObjTeamTerritoryBrick.EntTerm = Convert.ToString(TeamDistrictTerritory.Rows[i]["EntTerm"]);
                    ObjTeamTerritoryBrick.Active = Convert.ToBoolean(TeamDistrictTerritory.Rows[i]["Active"]);
                    ObjTeamTerritoryBrick.UpCountryBrick = Convert.ToBoolean(TeamDistrictTerritory.Rows[i]["UpCountryBrick"]);
                    ObjTeamTerritoryBrick.Operation = Convert.ToString(TeamDistrictTerritory.Rows[i]["Operation"]);
                    ObjTeamTerritoryBrick.AllStatus = Convert.ToString(TeamDistrictTerritory.Rows[i]["AllStatus"]);
                    ObjTeamTerritoryBrick.AllDID = Convert.ToString(TeamDistrictTerritory.Rows[i]["AllDID"]);
                    ObjTeamTerritoryBrick.AllBrickID = Convert.ToString(TeamDistrictTerritory.Rows[i]["AllBrickID"]);
                    ObjTeamTerritoryBrick.AllBrick = Convert.ToString(TeamDistrictTerritory.Rows[i]["AllBrick"]);
                    ObjTeamTerritoryBrick.LastSavedby = Convert.ToString(TeamDistrictTerritory.Rows[i]["LastSavedby"]);
                    ObjTeamTerritoryBrick.ChangeDescriptionSystemGenerated = Convert.ToString(TeamDistrictTerritory.Rows[i]["ChangeDescriptionSystemGenerated"]);
                    ObjTeamTerritoryBrick.LastSavedon = Convert.ToString(TeamDistrictTerritory.Rows[i]["LastSavedon"]);
                    ObjTeamTerritoryBrick.Status = Convert.ToString(TeamDistrictTerritory.Rows[i]["Status"]);
                    ObjTeamTerritoryBrick.DSMComments = Convert.ToString(TeamDistrictTerritory.Rows[i]["DSMComments"]);
                    ObjTeamTerritoryBrick.RequestCreatedByEmpName = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByEmpName"]);
                    ObjTeamTerritoryBrick.RequestCreatedOn = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedOn"]);
                    ObjTeamTerritoryBrick.RequestCreatedByUser = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByUser"]);
                    ObjTeamTerritoryBrick.RequestCreatedByUserCode = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByUserCode"]);
                    ObjTeamTerritoryBrick.RequestCreatedByUserEmpID = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByUserEmpID"]);
                    ObjTeamTerritoryBrick.RequestCreatedByTerm = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByTerm"]);
                    ObjTeamTerritoryBrick.RequestCreatedByTermIP = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByTermIP"]);
                    ObjTeamTerritoryBrick.ApprovedBySM = Convert.ToInt32(TeamDistrictTerritory.Rows[i]["ApprovedBySM"]);
                    ObjTeamTerritoryBrick.ApprovedDisapprovedOnSM = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedDisapprovedOnSM"]);
                    ObjTeamTerritoryBrick.SMComments = Convert.ToString(TeamDistrictTerritory.Rows[i]["SMComments"]);
                    ObjTeamTerritoryBrick.SMName = Convert.ToString(TeamDistrictTerritory.Rows[i]["SMName"]);
                    ObjTeamTerritoryBrick.ApprovedBySMTerm = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedBySMTerm"]);
                    ObjTeamTerritoryBrick.ApprovedBySMTermIP = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedBySMTermIP"]);
                    ObjTeamTerritoryBrick.ApprovedBySMUser = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedBySMUser"]);
                    ObjTeamTerritoryBrick.ApprovedBySMUserCode = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedBySMUserCode"]);
                    ObjTeamTerritoryBrick.ApprovedByBUH = Convert.ToInt32(TeamDistrictTerritory.Rows[i]["ApprovedByBUH"]);
                    ObjTeamTerritoryBrick.ApprovedDisapprovedOnBUH = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedDisapprovedOnBUH"]);
                    ObjTeamTerritoryBrick.BUHComments = Convert.ToString(TeamDistrictTerritory.Rows[i]["BUHComments"]);
                    ObjTeamTerritoryBrick.BUHName = Convert.ToString(TeamDistrictTerritory.Rows[i]["BUHName"]);
                    ObjTeamTerritoryBrick.ApprovedByBUHTerm = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByBUHTerm"]);
                    ObjTeamTerritoryBrick.ApprovedByBUHTermIP = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByBUHTermIP"]);
                    ObjTeamTerritoryBrick.ApprovedByBUHUser = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByBUHUser"]);
                    ObjTeamTerritoryBrick.ApprovedByBUHUserCode = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByBUHUserCode"]);
                    ObjTeamTerritoryBrick.LastSavedDate = Convert.ToString(TeamDistrictTerritory.Rows[i]["LastSavedDate"]);
                    TeamTerritoryBrickList.Add(ObjTeamTerritoryBrick);

                }

                response.IsValid = true;
                response.Message = "Successful";
                return Ok(new SaveTerritoryBricksResponse { Response = response, TeamTerritoryBrickList = TeamTerritoryBrickList });
                // return Ok(response, TeamRegionDistrictsList);
            }
            else
            {
                response.IsValid = false;
                response.Message = "Failed";
                return Ok(new SaveTerritoryBricksResponse { Response = response, TeamTerritoryBrickList = TeamTerritoryBrickList });
                //return Ok("Failed to insert/update District");
            }


        }
        [HttpPost("SaveTerritoryBricks")]
        public IActionResult SaveTerritoryBricks([FromBody] List<TerritoryBricksModel> TerritoryBricks, string Operation, int Approvallevel)

        {
            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string Message = "";


            if (TerritoryBricks == null || TerritoryBricks.Count == 0)
            {
                return BadRequest("No data received.");
            }

            string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
            EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty;
            Utilities Utilities = new Utilities(_configuration);
            Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            EntUser = Utilities.GetUserid(Prefix);
            EntUserCode = Utilities.UserIdCode(Prefix);
            EntTerm = Utilities.GetTerminalId(HttpContext);
            EntTermIP = Utilities.GetTerminalIP(HttpContext);
            EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
            UserRole = Utilities.GetUserRole(Prefix);
            EntUserEmpName = Utilities.GetUserEmpName(Prefix);


            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("Teamid", typeof(string));
            dataTable.Columns.Add("Empid", typeof(int));
            dataTable.Columns.Add("TerritoryID", typeof(string));
            dataTable.Columns.Add("DistributoriId", typeof(string));
            dataTable.Columns.Add("DID", typeof(int));
            dataTable.Columns.Add("BrickId", typeof(string));
            dataTable.Columns.Add("Allocatedwef", typeof(string));
            dataTable.Columns.Add("Deallocatedwef", typeof(string));
            dataTable.Columns.Add("DSMComments", typeof(string));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("EntUserEmpID", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("Active", typeof(bool));
            dataTable.Columns.Add("UpCountryBrick", typeof(bool));
            dataTable.Columns.Add("Operation", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("UserRole", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));
            dataTable.Columns.Add("Status", typeof(string));
            dataTable.Columns.Add("LastSavedDate", typeof(string));

            // Add rows to the DataTable
            foreach (var territoryBrick in TerritoryBricks)
            {
                DataRow row = dataTable.NewRow();
                row["Compcode"] = territoryBrick.Compcode;
                row["Teamid"] = territoryBrick.Teamid;
                row["Empid"] = territoryBrick.Empid;
                row["TerritoryID"] = territoryBrick.TerritoryID;
                row["DistributoriId"] = territoryBrick.DistributoriId;
                row["DID"] = territoryBrick.DID;
                row["BrickId"] = territoryBrick.BrickId;
                row["Allocatedwef"] = territoryBrick.Allocatedwef;
                row["Deallocatedwef"] = territoryBrick.Deallocatedwef;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["Active"] = territoryBrick.Active;
                row["DSMComments"] = territoryBrick.DSMComments;
                row["UpCountryBrick"] = territoryBrick.UpCountryBrick;
                row["Active"] = territoryBrick.Active;
                row["Operation"] = territoryBrick.Operation;
                row["Status"] = territoryBrick.Status;
                row["LastSavedDate"] = territoryBrick.LastSavedDate;
                row["EntUserEmpID"] = EntUserEmpID;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["UserRole"] = UserRole;
                row["EntUserEmpName"] = EntUserEmpName + " (" + UserRole + ")";
                dataTable.Rows.Add(row);
                ////////////////////////
            }

            DataTable TeamDistrictTerritory = TerritoryManagementComponent.SaveTerritoryBricks(dataTable, Operation, Approvallevel, _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            List<TerritoryBricksModel> TeamTerritoryBrickList = new List<TerritoryBricksModel>();
            if (TeamDistrictTerritory.Rows.Count >= 0)
            {

                for (int i = 0; i < TeamDistrictTerritory.Rows.Count; i++)
                {
                    TerritoryBricksModel ObjTeamTerritoryBrick = new TerritoryBricksModel();
                    ObjTeamTerritoryBrick.Compcode = Convert.ToString(TeamDistrictTerritory.Rows[i]["Compcode"]);
                    ObjTeamTerritoryBrick.Teamid = Convert.ToString(TeamDistrictTerritory.Rows[i]["Teamid"]);
                    ObjTeamTerritoryBrick.Empid = Convert.ToInt32(TeamDistrictTerritory.Rows[i]["Empid"]);
                    ObjTeamTerritoryBrick.TerritoryID = Convert.ToString(TeamDistrictTerritory.Rows[i]["TerritoryID"]);
                    ObjTeamTerritoryBrick.DistributoriId = Convert.ToString(TeamDistrictTerritory.Rows[i]["DistributoriId"]);
                    ObjTeamTerritoryBrick.Distributor = Convert.ToString(TeamDistrictTerritory.Rows[i]["Distributor"]);
                    ObjTeamTerritoryBrick.BrickId = Convert.ToString(TeamDistrictTerritory.Rows[i]["BrickId"]);
                    ObjTeamTerritoryBrick.Brick = Convert.ToString(TeamDistrictTerritory.Rows[i]["Brick"]);
                    ObjTeamTerritoryBrick.Allocatedwef = Convert.ToString(TeamDistrictTerritory.Rows[i]["Allocatedwef"]);
                    ObjTeamTerritoryBrick.Deallocatedwef = Convert.ToString(TeamDistrictTerritory.Rows[i]["Deallocatedwef"]);
                    ObjTeamTerritoryBrick.DID = Convert.ToInt32(TeamDistrictTerritory.Rows[i]["DID"]);
                    ObjTeamTerritoryBrick.EntUser = Convert.ToString(TeamDistrictTerritory.Rows[i]["EntUser"]);
                    ObjTeamTerritoryBrick.EntTerm = Convert.ToString(TeamDistrictTerritory.Rows[i]["EntTerm"]);
                    ObjTeamTerritoryBrick.Active = Convert.ToBoolean(TeamDistrictTerritory.Rows[i]["Active"]);
                    ObjTeamTerritoryBrick.UpCountryBrick = Convert.ToBoolean(TeamDistrictTerritory.Rows[i]["UpCountryBrick"]);
                    ObjTeamTerritoryBrick.Operation = Convert.ToString(TeamDistrictTerritory.Rows[i]["Operation"]);
                    ObjTeamTerritoryBrick.AllStatus = Convert.ToString(TeamDistrictTerritory.Rows[i]["AllStatus"]);
                    ObjTeamTerritoryBrick.AllDID = Convert.ToString(TeamDistrictTerritory.Rows[i]["AllDID"]);
                    ObjTeamTerritoryBrick.AllBrickID = Convert.ToString(TeamDistrictTerritory.Rows[i]["AllBrickID"]);
                    ObjTeamTerritoryBrick.AllBrick = Convert.ToString(TeamDistrictTerritory.Rows[i]["AllBrick"]);
                    ObjTeamTerritoryBrick.LastSavedby = Convert.ToString(TeamDistrictTerritory.Rows[i]["LastSavedby"]);
                    ObjTeamTerritoryBrick.ChangeDescriptionSystemGenerated = Convert.ToString(TeamDistrictTerritory.Rows[i]["ChangeDescriptionSystemGenerated"]);
                    ObjTeamTerritoryBrick.LastSavedon = Convert.ToString(TeamDistrictTerritory.Rows[i]["LastSavedon"]);
                    ObjTeamTerritoryBrick.Status = Convert.ToString(TeamDistrictTerritory.Rows[i]["Status"]);
                    ObjTeamTerritoryBrick.DSMComments = Convert.ToString(TeamDistrictTerritory.Rows[i]["DSMComments"]);
                    ObjTeamTerritoryBrick.RequestCreatedByEmpName = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByEmpName"]);
                    ObjTeamTerritoryBrick.RequestCreatedOn = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedOn"]);
                    ObjTeamTerritoryBrick.RequestCreatedByUser = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByUser"]);
                    ObjTeamTerritoryBrick.RequestCreatedByUserCode = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByUserCode"]);
                    ObjTeamTerritoryBrick.RequestCreatedByUserEmpID = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByUserEmpID"]);
                    ObjTeamTerritoryBrick.RequestCreatedByTerm = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByTerm"]);
                    ObjTeamTerritoryBrick.RequestCreatedByTermIP = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByTermIP"]);
                    ObjTeamTerritoryBrick.ApprovedBySM = Convert.ToInt32(TeamDistrictTerritory.Rows[i]["ApprovedBySM"]);
                    ObjTeamTerritoryBrick.ApprovedDisapprovedOnSM = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedDisapprovedOnSM"]);
                    ObjTeamTerritoryBrick.SMComments = Convert.ToString(TeamDistrictTerritory.Rows[i]["SMComments"]);
                    ObjTeamTerritoryBrick.SMName = Convert.ToString(TeamDistrictTerritory.Rows[i]["SMName"]);
                    ObjTeamTerritoryBrick.ApprovedBySMTerm = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedBySMTerm"]);
                    ObjTeamTerritoryBrick.ApprovedBySMTermIP = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedBySMTermIP"]);
                    ObjTeamTerritoryBrick.ApprovedBySMUser = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedBySMUser"]);
                    ObjTeamTerritoryBrick.ApprovedBySMUserCode = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedBySMUserCode"]);
                    ObjTeamTerritoryBrick.ApprovedByBUH = Convert.ToInt32(TeamDistrictTerritory.Rows[i]["ApprovedByBUH"]);
                    ObjTeamTerritoryBrick.ApprovedDisapprovedOnBUH = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedDisapprovedOnBUH"]);
                    ObjTeamTerritoryBrick.BUHComments = Convert.ToString(TeamDistrictTerritory.Rows[i]["BUHComments"]);
                    ObjTeamTerritoryBrick.BUHName = Convert.ToString(TeamDistrictTerritory.Rows[i]["BUHName"]);
                    ObjTeamTerritoryBrick.ApprovedByBUHTerm = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByBUHTerm"]);
                    ObjTeamTerritoryBrick.ApprovedByBUHTermIP = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByBUHTermIP"]);
                    ObjTeamTerritoryBrick.ApprovedByBUHUser = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByBUHUser"]);
                    ObjTeamTerritoryBrick.ApprovedByBUHUserCode = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByBUHUserCode"]);
                    ObjTeamTerritoryBrick.LastSavedDate = Convert.ToString(TeamDistrictTerritory.Rows[i]["LastSavedDate"]);
                    TeamTerritoryBrickList.Add(ObjTeamTerritoryBrick);

                }

                response.IsValid = true;
                response.Message = "Successful";
                return Ok(new SaveTerritoryBricksResponse { Response = response, TeamTerritoryBrickList = TeamTerritoryBrickList });
                // return Ok(response, TeamRegionDistrictsList);
            }
            else
            {
                response.IsValid = false;
                response.Message = "Failed";
                return Ok(new SaveTerritoryBricksResponse { Response = response, TeamTerritoryBrickList = TeamTerritoryBrickList });
                //return Ok("Failed to insert/update District");
            }


        }
        [HttpPost("SaveTerritorySPOs")]
        public IActionResult SaveTerritorySPOs([FromBody] List<TerritorySPOModel> TerritorySPOs, string Operation, int Approvallevel)

        {

            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string Message = "";


            if (TerritorySPOs == null || TerritorySPOs.Count == 0)
            {
                return BadRequest("No data received.");
            }

            string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
            EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty;
            Utilities Utilities = new Utilities(_configuration);
            Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            EntUser = Utilities.GetUserid(Prefix);
            EntUserCode = Utilities.UserIdCode(Prefix);
            EntTerm = Utilities.GetTerminalId(HttpContext);
            EntTermIP = Utilities.GetTerminalIP(HttpContext);
            EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
            UserRole = Utilities.GetUserRole(Prefix);
            EntUserEmpName = Utilities.GetUserEmpName(Prefix);

            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("Teamid", typeof(string));
            dataTable.Columns.Add("Empid", typeof(int));
            dataTable.Columns.Add("TerritoryID", typeof(string));
            dataTable.Columns.Add("SPOEmpCode", typeof(string));
            dataTable.Columns.Add("DID", typeof(int));
            dataTable.Columns.Add("Allocatedwef", typeof(string));
            dataTable.Columns.Add("Deallocatedwef", typeof(string));
            dataTable.Columns.Add("DSMComments", typeof(string));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("EntUserEmpID", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("Active", typeof(bool));
            dataTable.Columns.Add("Operation", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("UserRole", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));
            dataTable.Columns.Add("Status", typeof(string));
            dataTable.Columns.Add("LastSavedDate", typeof(string));

            // Add rows to the DataTable
            foreach (var TerritorySPO in TerritorySPOs)
            {
                DataRow row = dataTable.NewRow();
                row["Compcode"] = TerritorySPO.Compcode;
                row["Teamid"] = TerritorySPO.Teamid;
                row["Empid"] = TerritorySPO.Empid;
                row["TerritoryID"] = TerritorySPO.TerritoryID;
                row["SPOEmpCode"] = TerritorySPO.SPOEmpCode;
                row["DID"] = TerritorySPO.DID;
                row["Allocatedwef"] = TerritorySPO.Allocatedwef;
                row["Deallocatedwef"] = TerritorySPO.Deallocatedwef;
                row["DSMComments"] = TerritorySPO.DSMComments;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["Active"] = TerritorySPO.Active;
                row["Operation"] = TerritorySPO.Operation;
                row["Status"] = TerritorySPO.Status;
                row["LastSavedDate"] = TerritorySPO.LastSavedDate;
                row["EntUserEmpID"] = EntUserEmpID;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["UserRole"] = UserRole;
                row["EntUserEmpName"] = EntUserEmpName + " (" + UserRole + ")";
                dataTable.Rows.Add(row);
            }

            DataTable TeamTerritorySPO = TerritoryManagementComponent.SaveTerritorySPOs(dataTable, Operation, Approvallevel, _configuration.GetConnectionString("ConnectionString").ToString(), out Message);

            List<TerritorySPOModel> TeamTerritorySPOsList = new List<TerritorySPOModel>();
            if (TeamTerritorySPO.Rows.Count >= 0)
            {

                for (int i = 0; i < TeamTerritorySPO.Rows.Count; i++)
                {
                    TerritorySPOModel ObjTerritoryBricks = new TerritorySPOModel();
                    ObjTerritoryBricks.Compcode = Convert.ToString(TeamTerritorySPO.Rows[i]["Compcode"]);
                    ObjTerritoryBricks.Teamid = Convert.ToString(TeamTerritorySPO.Rows[i]["Teamid"]);
                    ObjTerritoryBricks.Empid = Convert.ToInt32(TeamTerritorySPO.Rows[i]["Empid"]);
                    ObjTerritoryBricks.TerritoryID = Convert.ToString(TeamTerritorySPO.Rows[i]["TerritoryID"]);
                    ObjTerritoryBricks.SPOEmpCode = Convert.ToString(TeamTerritorySPO.Rows[i]["SPOEmpCode"]);
                    ObjTerritoryBricks.SPOEmpName = Convert.ToString(TeamTerritorySPO.Rows[i]["SPOEmpName"]);
                    ObjTerritoryBricks.Allocatedwef = Convert.ToString(TeamTerritorySPO.Rows[i]["Allocatedwef"]);
                    ObjTerritoryBricks.Deallocatedwef = Convert.ToString(TeamTerritorySPO.Rows[i]["Deallocatedwef"]);
                    ObjTerritoryBricks.Allallocatedwef = Convert.ToString(TeamTerritorySPO.Rows[i]["Allallocatedwef"]);
                    ObjTerritoryBricks.Alldeallocatedwef = Convert.ToString(TeamTerritorySPO.Rows[i]["Alldeallocatedwef"]);
                    ObjTerritoryBricks.DID = Convert.ToInt32(TeamTerritorySPO.Rows[i]["DID"]);
                    ObjTerritoryBricks.EntUser = Convert.ToString(TeamTerritorySPO.Rows[i]["EntUser"]);
                    ObjTerritoryBricks.EntTerm = Convert.ToString(TeamTerritorySPO.Rows[i]["EntTerm"]);
                    ObjTerritoryBricks.Active = Convert.ToBoolean(TeamTerritorySPO.Rows[i]["Active"]);
                    ObjTerritoryBricks.Operation = Convert.ToString(TeamTerritorySPO.Rows[i]["Operation"]);
                    ObjTerritoryBricks.AllStatus = Convert.ToString(TeamTerritorySPO.Rows[i]["AllStatus"]);
                    ObjTerritoryBricks.AllDID = Convert.ToString(TeamTerritorySPO.Rows[i]["AllDID"]);
                    ObjTerritoryBricks.AllSPOID = Convert.ToString(TeamTerritorySPO.Rows[i]["AllSPOID"]);
                    ObjTerritoryBricks.AllSPO = Convert.ToString(TeamTerritorySPO.Rows[i]["AllSPO"]);
                    ObjTerritoryBricks.LastSavedby = Convert.ToString(TeamTerritorySPO.Rows[i]["LastSavedby"]);
                    ObjTerritoryBricks.LastSavedon = Convert.ToString(TeamTerritorySPO.Rows[i]["LastSavedon"]);
                    ObjTerritoryBricks.Status = Convert.ToString(TeamTerritorySPO.Rows[i]["Status"]);
                    ObjTerritoryBricks.DSMComments = Convert.ToString(TeamTerritorySPO.Rows[i]["DSMComments"]);
                    ObjTerritoryBricks.RequestCreatedByEmpName = Convert.ToString(TeamTerritorySPO.Rows[i]["RequestCreatedByEmpName"]);
                    ObjTerritoryBricks.RequestCreatedOn = Convert.ToString(TeamTerritorySPO.Rows[i]["RequestCreatedOn"]);
                    ObjTerritoryBricks.RequestCreatedByUser = Convert.ToString(TeamTerritorySPO.Rows[i]["RequestCreatedByUser"]);
                    ObjTerritoryBricks.RequestCreatedByUserCode = Convert.ToString(TeamTerritorySPO.Rows[i]["RequestCreatedByUserCode"]);
                    ObjTerritoryBricks.RequestCreatedByUserEmpID = Convert.ToString(TeamTerritorySPO.Rows[i]["RequestCreatedByUserEmpID"]);
                    ObjTerritoryBricks.RequestCreatedByTerm = Convert.ToString(TeamTerritorySPO.Rows[i]["RequestCreatedByTerm"]);
                    ObjTerritoryBricks.RequestCreatedByTermIP = Convert.ToString(TeamTerritorySPO.Rows[i]["RequestCreatedByTermIP"]);
                    ObjTerritoryBricks.ApprovedBySM = Convert.ToInt32(TeamTerritorySPO.Rows[i]["ApprovedBySM"]);
                    ObjTerritoryBricks.ApprovedDisapprovedOnSM = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedDisapprovedOnSM"]);
                    ObjTerritoryBricks.SMComments = Convert.ToString(TeamTerritorySPO.Rows[i]["SMComments"]);
                    ObjTerritoryBricks.SMName = Convert.ToString(TeamTerritorySPO.Rows[i]["SMName"]);
                    ObjTerritoryBricks.ApprovedBySMTerm = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedBySMTerm"]);
                    ObjTerritoryBricks.ApprovedBySMTermIP = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedBySMTermIP"]);
                    ObjTerritoryBricks.ApprovedBySMUser = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedBySMUser"]);
                    ObjTerritoryBricks.ApprovedBySMUserCode = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedBySMUserCode"]);
                    ObjTerritoryBricks.ApprovedByBUH = Convert.ToInt32(TeamTerritorySPO.Rows[i]["ApprovedByBUH"]);
                    ObjTerritoryBricks.ApprovedDisapprovedOnBUH = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedDisapprovedOnBUH"]);
                    ObjTerritoryBricks.BUHComments = Convert.ToString(TeamTerritorySPO.Rows[i]["BUHComments"]);
                    ObjTerritoryBricks.BUHName = Convert.ToString(TeamTerritorySPO.Rows[i]["BUHName"]);
                    ObjTerritoryBricks.ApprovedByBUHTerm = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedByBUHTerm"]);
                    ObjTerritoryBricks.ApprovedByBUHTermIP = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedByBUHTermIP"]);
                    ObjTerritoryBricks.ApprovedByBUHUser = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedByBUHUser"]);
                    ObjTerritoryBricks.ApprovedByBUHUserCode = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedByBUHUserCode"]);
                    ObjTerritoryBricks.LastSavedDate = Convert.ToString(TeamTerritorySPO.Rows[i]["LastSavedDate"]);
                    TeamTerritorySPOsList.Add(ObjTerritoryBricks);

                }

                response.IsValid = true;
                response.Message = "Successful";
                return Ok(new SaveTerritorySPOResponse { Response = response, TeamTerritorySPOsList = TeamTerritorySPOsList });
                // return Ok(response, TeamRegionDistrictsList);
            }
            else
            {
                response.IsValid = false;
                response.Message = "Failed";
                return Ok(new SaveTerritorySPOResponse { Response = response, TeamTerritorySPOsList = TeamTerritorySPOsList });
                //return Ok("Failed to insert/update District");
            }


        }
        [HttpPost("SaveTerritorySPOsReplica")]
        public IActionResult SaveTerritorySPOsReplica([FromBody] List<TerritorySPOModel> TerritorySPOs, string Operation, int Approvallevel)

        {

            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string Message = "";


            if (TerritorySPOs == null || TerritorySPOs.Count == 0)
            {
                return BadRequest("No data received.");
            }

            string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
            EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty;
            Utilities Utilities = new Utilities(_configuration);
            Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            EntUser = Utilities.GetUserid(Prefix);
            EntUserCode = Utilities.UserIdCode(Prefix);
            EntTerm = Utilities.GetTerminalId(HttpContext);
            EntTermIP = Utilities.GetTerminalIP(HttpContext);
            EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
            UserRole = Utilities.GetUserRole(Prefix);
            EntUserEmpName = Utilities.GetUserEmpName(Prefix);

            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("Teamid", typeof(string));
            dataTable.Columns.Add("Empid", typeof(int));
            dataTable.Columns.Add("TerritoryID", typeof(string));
            dataTable.Columns.Add("SPOEmpCode", typeof(string));
            dataTable.Columns.Add("DID", typeof(int));
            dataTable.Columns.Add("Allocatedwef", typeof(string));
            dataTable.Columns.Add("Deallocatedwef", typeof(string));
            dataTable.Columns.Add("DSMComments", typeof(string));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("EntUserEmpID", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("Active", typeof(bool));
            dataTable.Columns.Add("Operation", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("UserRole", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));
            dataTable.Columns.Add("Status", typeof(string));
            dataTable.Columns.Add("LastSavedDate", typeof(string));

            // Add rows to the DataTable
            foreach (var TerritorySPO in TerritorySPOs)
            {
                DataRow row = dataTable.NewRow();
                row["Compcode"] = TerritorySPO.Compcode;
                row["Teamid"] = TerritorySPO.Teamid;
                row["Empid"] = TerritorySPO.Empid;
                row["TerritoryID"] = TerritorySPO.TerritoryID;
                row["SPOEmpCode"] = TerritorySPO.SPOEmpCode;
                row["DID"] = TerritorySPO.DID;
                row["Allocatedwef"] = TerritorySPO.Allocatedwef;
                row["Deallocatedwef"] = TerritorySPO.Deallocatedwef;
                row["DSMComments"] = TerritorySPO.DSMComments;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["Active"] = TerritorySPO.Active;
                row["Operation"] = TerritorySPO.Operation;
                row["Status"] = TerritorySPO.Status;
                row["LastSavedDate"] = TerritorySPO.LastSavedDate;
                row["EntUserEmpID"] = EntUserEmpID;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["UserRole"] = UserRole;
                row["EntUserEmpName"] = EntUserEmpName + " (" + UserRole + ")";
                dataTable.Rows.Add(row);
            }

            DataTable TeamTerritorySPO = TerritoryManagementComponent.SaveTerritorySPOsReplica(dataTable, Operation, Approvallevel, _configuration.GetConnectionString("ConnectionString").ToString(), out Message);

            List<TerritorySPOModel> TeamTerritorySPOsList = new List<TerritorySPOModel>();
            if (TeamTerritorySPO.Rows.Count >= 0)
            {

                for (int i = 0; i < TeamTerritorySPO.Rows.Count; i++)
                {
                    TerritorySPOModel ObjTerritoryBricks = new TerritorySPOModel();
                    ObjTerritoryBricks.Compcode = Convert.ToString(TeamTerritorySPO.Rows[i]["Compcode"]);
                    ObjTerritoryBricks.Teamid = Convert.ToString(TeamTerritorySPO.Rows[i]["Teamid"]);
                    ObjTerritoryBricks.Empid = Convert.ToInt32(TeamTerritorySPO.Rows[i]["Empid"]);
                    ObjTerritoryBricks.TerritoryID = Convert.ToString(TeamTerritorySPO.Rows[i]["TerritoryID"]);
                    ObjTerritoryBricks.SPOEmpCode = Convert.ToString(TeamTerritorySPO.Rows[i]["SPOEmpCode"]);
                    ObjTerritoryBricks.SPOEmpName = Convert.ToString(TeamTerritorySPO.Rows[i]["SPOEmpName"]);
                    ObjTerritoryBricks.Allocatedwef = Convert.ToString(TeamTerritorySPO.Rows[i]["Allocatedwef"]);
                    ObjTerritoryBricks.Deallocatedwef = Convert.ToString(TeamTerritorySPO.Rows[i]["Deallocatedwef"]);
                    ObjTerritoryBricks.Allallocatedwef = Convert.ToString(TeamTerritorySPO.Rows[i]["Allallocatedwef"]);
                    ObjTerritoryBricks.Alldeallocatedwef = Convert.ToString(TeamTerritorySPO.Rows[i]["Alldeallocatedwef"]);
                    ObjTerritoryBricks.DID = Convert.ToInt32(TeamTerritorySPO.Rows[i]["DID"]);
                    ObjTerritoryBricks.EntUser = Convert.ToString(TeamTerritorySPO.Rows[i]["EntUser"]);
                    ObjTerritoryBricks.EntTerm = Convert.ToString(TeamTerritorySPO.Rows[i]["EntTerm"]);
                    ObjTerritoryBricks.Active = Convert.ToBoolean(TeamTerritorySPO.Rows[i]["Active"]);
                    ObjTerritoryBricks.Operation = Convert.ToString(TeamTerritorySPO.Rows[i]["Operation"]);
                    ObjTerritoryBricks.AllStatus = Convert.ToString(TeamTerritorySPO.Rows[i]["AllStatus"]);
                    ObjTerritoryBricks.AllDID = Convert.ToString(TeamTerritorySPO.Rows[i]["AllDID"]);
                    ObjTerritoryBricks.AllSPOID = Convert.ToString(TeamTerritorySPO.Rows[i]["AllSPOID"]);
                    ObjTerritoryBricks.AllSPO = Convert.ToString(TeamTerritorySPO.Rows[i]["AllSPO"]);
                    ObjTerritoryBricks.LastSavedby = Convert.ToString(TeamTerritorySPO.Rows[i]["LastSavedby"]);
                    ObjTerritoryBricks.LastSavedon = Convert.ToString(TeamTerritorySPO.Rows[i]["LastSavedon"]);
                    ObjTerritoryBricks.Status = Convert.ToString(TeamTerritorySPO.Rows[i]["Status"]);
                    ObjTerritoryBricks.DSMComments = Convert.ToString(TeamTerritorySPO.Rows[i]["DSMComments"]);
                    ObjTerritoryBricks.RequestCreatedByEmpName = Convert.ToString(TeamTerritorySPO.Rows[i]["RequestCreatedByEmpName"]);
                    ObjTerritoryBricks.RequestCreatedOn = Convert.ToString(TeamTerritorySPO.Rows[i]["RequestCreatedOn"]);
                    ObjTerritoryBricks.RequestCreatedByUser = Convert.ToString(TeamTerritorySPO.Rows[i]["RequestCreatedByUser"]);
                    ObjTerritoryBricks.RequestCreatedByUserCode = Convert.ToString(TeamTerritorySPO.Rows[i]["RequestCreatedByUserCode"]);
                    ObjTerritoryBricks.RequestCreatedByUserEmpID = Convert.ToString(TeamTerritorySPO.Rows[i]["RequestCreatedByUserEmpID"]);
                    ObjTerritoryBricks.RequestCreatedByTerm = Convert.ToString(TeamTerritorySPO.Rows[i]["RequestCreatedByTerm"]);
                    ObjTerritoryBricks.RequestCreatedByTermIP = Convert.ToString(TeamTerritorySPO.Rows[i]["RequestCreatedByTermIP"]);
                    ObjTerritoryBricks.ApprovedBySM = Convert.ToInt32(TeamTerritorySPO.Rows[i]["ApprovedBySM"]);
                    ObjTerritoryBricks.ApprovedDisapprovedOnSM = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedDisapprovedOnSM"]);
                    ObjTerritoryBricks.SMComments = Convert.ToString(TeamTerritorySPO.Rows[i]["SMComments"]);
                    ObjTerritoryBricks.SMName = Convert.ToString(TeamTerritorySPO.Rows[i]["SMName"]);
                    ObjTerritoryBricks.ApprovedBySMTerm = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedBySMTerm"]);
                    ObjTerritoryBricks.ApprovedBySMTermIP = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedBySMTermIP"]);
                    ObjTerritoryBricks.ApprovedBySMUser = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedBySMUser"]);
                    ObjTerritoryBricks.ApprovedBySMUserCode = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedBySMUserCode"]);
                    ObjTerritoryBricks.ApprovedByBUH = Convert.ToInt32(TeamTerritorySPO.Rows[i]["ApprovedByBUH"]);
                    ObjTerritoryBricks.ApprovedDisapprovedOnBUH = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedDisapprovedOnBUH"]);
                    ObjTerritoryBricks.BUHComments = Convert.ToString(TeamTerritorySPO.Rows[i]["BUHComments"]);
                    ObjTerritoryBricks.BUHName = Convert.ToString(TeamTerritorySPO.Rows[i]["BUHName"]);
                    ObjTerritoryBricks.ApprovedByBUHTerm = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedByBUHTerm"]);
                    ObjTerritoryBricks.ApprovedByBUHTermIP = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedByBUHTermIP"]);
                    ObjTerritoryBricks.ApprovedByBUHUser = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedByBUHUser"]);
                    ObjTerritoryBricks.ApprovedByBUHUserCode = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedByBUHUserCode"]);
                    ObjTerritoryBricks.LastSavedDate = Convert.ToString(TeamTerritorySPO.Rows[i]["LastSavedDate"]);
                    TeamTerritorySPOsList.Add(ObjTerritoryBricks);

                }

                response.IsValid = true;
                response.Message = "Successful";
                return Ok(new SaveTerritorySPOResponse { Response = response, TeamTerritorySPOsList = TeamTerritorySPOsList });
                // return Ok(response, TeamRegionDistrictsList);
            }
            else
            {
                response.IsValid = false;
                response.Message = "Failed";
                return Ok(new SaveTerritorySPOResponse { Response = response, TeamTerritorySPOsList = TeamTerritorySPOsList });
                //return Ok("Failed to insert/update District");
            }


        }


        [HttpPost("UpdateApprovalStatusTerritorySPO")]
        public IActionResult UpdateApprovalStatusTerritorySPO([FromBody] List<TeamTerritoriesSPOsModel> TeamTerritorySPOList, string Text)

        {
            APIResponse response = new APIResponse();
            string Message = "";

            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

            string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
            EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty;
            Utilities Utilities = new Utilities(_configuration);
            Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            EntUser = Utilities.GetUserid(Prefix);
            EntUserCode = Utilities.UserIdCode(Prefix);
            EntTerm = Utilities.GetTerminalId(HttpContext);
            EntTermIP = Utilities.GetTerminalIP(HttpContext);
            EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
            UserRole = Utilities.GetUserRole(Prefix);
            EntUserEmpName = Utilities.GetUserEmpName(Prefix);

            if (TeamTerritorySPOList == null || TeamTerritorySPOList.Count == 0)
            {
                return BadRequest("No data received.");
            }
            List<TeamTerritoriesSPOsModel> filteredList = null;
            if (Text == "SUBMIT CHANGES FOR APPROVAL")
            {
                filteredList = TeamTerritorySPOList.Where(item => item.Status == "" && item.SPO != "" && item.ApprovedBySM == 0 && item.ApprovedByBUH == 0).ToList();
            }
            else if (Text == "APPROVE" && UserRole == "SM")
            {
                filteredList = TeamTerritorySPOList.Where(item => item.Status == "P" && item.SPO != "" && (item.ApprovedBySM == 2 || item.ApprovedBySM == 3 || item.ApprovedBySM == 4)).ToList();
            }
            else if (Text == "APPROVE" && (UserRole == "BUH" || UserRole == "Admin"))
            {
                filteredList = TeamTerritorySPOList.Where(item => item.Status == "P" && item.SPO != "" && (item.ApprovedByBUH == 2 || item.ApprovedByBUH == 3)).ToList();
            }
            else
            {
                response.Message = "Invalid User";
                response.IsValid = false;
                return Ok("Failed");
            }

            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("Teamid", typeof(string));
            dataTable.Columns.Add("Empid", typeof(int));
            dataTable.Columns.Add("TerritoryID", typeof(string));
            dataTable.Columns.Add("TerritoryName", typeof(string));
            dataTable.Columns.Add("SPOId", typeof(string));
            dataTable.Columns.Add("SPO", typeof(string));
            dataTable.Columns.Add("Allocatedwef", typeof(string));
            dataTable.Columns.Add("Deallocatedwef", typeof(string));
            dataTable.Columns.Add("DSMComments", typeof(string));
            dataTable.Columns.Add("RequestCreatedByDSMName", typeof(string));
            dataTable.Columns.Add("RequestCreatedOn", typeof(string));
            dataTable.Columns.Add("DID", typeof(int));
            dataTable.Columns.Add("ApprovedBySM", typeof(int));
            dataTable.Columns.Add("ApprovedDisapprovedOnSM", typeof(string));
            dataTable.Columns.Add("SMComments", typeof(string));
            dataTable.Columns.Add("SMName", typeof(string));
            dataTable.Columns.Add("ApprovedByBUH", typeof(int));
            dataTable.Columns.Add("ApprovedDisapprovedOnBUH", typeof(string));
            dataTable.Columns.Add("BUHComments", typeof(string));
            dataTable.Columns.Add("BUHName", typeof(string));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("EntUserEmpID", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("UserRole", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));
            dataTable.Columns.Add("ApprovalLevel", typeof(int));




            // Add rows to the DataTable
            foreach (var TeamDistrictTerritory in filteredList)
            {

                DataRow row = dataTable.NewRow();
                row["Compcode"] = TeamDistrictTerritory.Compcode;
                row["Teamid"] = TeamDistrictTerritory.Teamid;
                row["Empid"] = TeamDistrictTerritory.Empid;
                row["TerritoryID"] = TeamDistrictTerritory.TerritoryID;
                row["TerritoryName"] = TeamDistrictTerritory.TerritoryName;
                row["SPOId"] = TeamDistrictTerritory.SPOId;
                row["SPO"] = TeamDistrictTerritory.SPO;
                row["Allocatedwef"] = TeamDistrictTerritory.Allocatedwef;
                row["Deallocatedwef"] = TeamDistrictTerritory.Deallocatedwef;
                row["DSMComments"] = TeamDistrictTerritory.DSMComments;
                row["RequestCreatedByDSMName"] = TeamDistrictTerritory.RequestCreatedByDSMName;
                row["RequestCreatedOn"] = TeamDistrictTerritory.RequestCreatedOn;
                row["DID"] = TeamDistrictTerritory.DID;
                row["ApprovedBySM"] = TeamDistrictTerritory.ApprovedBySM;
                row["ApprovedDisapprovedOnSM"] = TeamDistrictTerritory.ApprovedDisapprovedOnSM;
                row["SMComments"] = TeamDistrictTerritory.SMComments;
                row["SMName"] = TeamDistrictTerritory.SMName;
                row["ApprovedByBUH"] = TeamDistrictTerritory.ApprovedByBUH;
                row["ApprovedDisapprovedOnBUH"] = TeamDistrictTerritory.ApprovedDisapprovedOnBUH;
                row["BUHComments"] = TeamDistrictTerritory.BUHComments;
                row["BUHName"] = TeamDistrictTerritory.BUHName;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["EntUserEmpID"] = EntUserEmpID;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["UserRole"] = UserRole;
                row["EntUserEmpName"] = EntUserEmpName + " (" + UserRole + ")";
                row["Approvallevel"] = Convert.ToInt16(TeamDistrictTerritory.Approvallevel);
                dataTable.Rows.Add(row);

            }
            if (TerritoryManagementComponent.UpdateApprovalStatusTerritorySPO(dataTable, Text, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))

            {
                response.IsValid = true;
                response.Message = Message;
                return Ok(response);
            }
            else
            {
                response.IsValid = false;
                return Ok("Failed");
            }


        }


        [HttpPost("UpdateApprovalStatusTerritorySPOReplica")]
        public IActionResult UpdateApprovalStatusTerritorySPOReplica([FromBody] List<TeamTerritoriesSPOsModel> TeamTerritorySPOList, string Text)

        {
            APIResponse response = new APIResponse();
            string Message = "";

            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

            string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
            EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty;
            Utilities Utilities = new Utilities(_configuration);
            Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            EntUser = Utilities.GetUserid(Prefix);
            EntUserCode = Utilities.UserIdCode(Prefix);
            EntTerm = Utilities.GetTerminalId(HttpContext);
            EntTermIP = Utilities.GetTerminalIP(HttpContext);
            EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
            UserRole = Utilities.GetUserRole(Prefix);
            EntUserEmpName = Utilities.GetUserEmpName(Prefix);

            if (TeamTerritorySPOList == null || TeamTerritorySPOList.Count == 0)
            {
                return BadRequest("No data received.");
            }
            List<TeamTerritoriesSPOsModel> filteredList = null;
            if (Text == "SUBMIT CHANGES FOR APPROVAL" || Text == "SUBMIT CHANGES AND APPROVED")
            {
                filteredList = TeamTerritorySPOList.Where(item => item.Status == "" && item.SPO != "" && item.ApprovedBySM == 0 && item.ApprovedByBUH == 0).ToList();
            }
            else if (Text == "APPROVE" && UserRole == "SM")
            {
                filteredList = TeamTerritorySPOList.Where(item => item.Status == "P" && item.SPO != "" && (item.ApprovedBySM == 2 || item.ApprovedBySM == 3 || item.ApprovedBySM == 4)).ToList();
            }
            else if (Text == "APPROVE" && (UserRole == "BUH" || UserRole == "Admin"))
            {
                filteredList = TeamTerritorySPOList.Where(item => item.Status == "P" && item.SPO != "" && (item.ApprovedByBUH == 2 || item.ApprovedByBUH == 3)).ToList();
            }
            else
            {
                response.Message = "Invalid User";
                response.IsValid = false;
                return Ok("Failed");
            }

            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("Teamid", typeof(string));
            dataTable.Columns.Add("Empid", typeof(int));
            dataTable.Columns.Add("TerritoryID", typeof(string));
            dataTable.Columns.Add("TerritoryName", typeof(string));
            dataTable.Columns.Add("SPOId", typeof(string));
            dataTable.Columns.Add("SPO", typeof(string));
            dataTable.Columns.Add("Allocatedwef", typeof(string));
            dataTable.Columns.Add("Deallocatedwef", typeof(string));
            dataTable.Columns.Add("DSMComments", typeof(string));
            dataTable.Columns.Add("RequestCreatedByDSMName", typeof(string));
            dataTable.Columns.Add("RequestCreatedOn", typeof(string));
            dataTable.Columns.Add("DID", typeof(int));
            dataTable.Columns.Add("ApprovedBySM", typeof(int));
            dataTable.Columns.Add("ApprovedDisapprovedOnSM", typeof(string));
            dataTable.Columns.Add("SMComments", typeof(string));
            dataTable.Columns.Add("SMName", typeof(string));
            dataTable.Columns.Add("ApprovedByBUH", typeof(int));
            dataTable.Columns.Add("ApprovedDisapprovedOnBUH", typeof(string));
            dataTable.Columns.Add("BUHComments", typeof(string));
            dataTable.Columns.Add("BUHName", typeof(string));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("EntUserEmpID", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("UserRole", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));
            dataTable.Columns.Add("ApprovalLevel", typeof(int));




            // Add rows to the DataTable
            foreach (var TeamDistrictTerritory in filteredList)
            {

                DataRow row = dataTable.NewRow();
                row["Compcode"] = TeamDistrictTerritory.Compcode;
                row["Teamid"] = TeamDistrictTerritory.Teamid;
                row["Empid"] = TeamDistrictTerritory.Empid;
                row["TerritoryID"] = TeamDistrictTerritory.TerritoryID;
                row["TerritoryName"] = TeamDistrictTerritory.TerritoryName;
                row["SPOId"] = TeamDistrictTerritory.SPOId;
                row["SPO"] = TeamDistrictTerritory.SPO;
                row["Allocatedwef"] = TeamDistrictTerritory.Allocatedwef;
                row["Deallocatedwef"] = TeamDistrictTerritory.Deallocatedwef;
                row["DSMComments"] = TeamDistrictTerritory.DSMComments;
                row["RequestCreatedByDSMName"] = TeamDistrictTerritory.RequestCreatedByDSMName;
                row["RequestCreatedOn"] = TeamDistrictTerritory.RequestCreatedOn;
                row["DID"] = TeamDistrictTerritory.DID;
                row["ApprovedBySM"] = TeamDistrictTerritory.ApprovedBySM;
                row["ApprovedDisapprovedOnSM"] = TeamDistrictTerritory.ApprovedDisapprovedOnSM;
                row["SMComments"] = TeamDistrictTerritory.SMComments;
                row["SMName"] = TeamDistrictTerritory.SMName;
                row["ApprovedByBUH"] = TeamDistrictTerritory.ApprovedByBUH;
                row["ApprovedDisapprovedOnBUH"] = TeamDistrictTerritory.ApprovedDisapprovedOnBUH;
                row["BUHComments"] = TeamDistrictTerritory.BUHComments;
                row["BUHName"] = TeamDistrictTerritory.BUHName;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["EntUserEmpID"] = EntUserEmpID;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["UserRole"] = UserRole;
                row["EntUserEmpName"] = EntUserEmpName + " (" + UserRole + ")";
                row["Approvallevel"] = Convert.ToInt16(TeamDistrictTerritory.Approvallevel);
                dataTable.Rows.Add(row);

            }
            if (TerritoryManagementComponent.UpdateApprovalStatusTerritorySPOReplica(dataTable, Text, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))

            {
                response.IsValid = true;
                response.Message = Message;
                return Ok(response);
            }
            else
            {
                response.IsValid = false;
                return Ok("Failed");
            }


        }


        [HttpPost("UpdateApprovalStatusTerritoryBrick")]
        public IActionResult UpdateApprovalStatusTerritoryBrick([FromBody] List<TeamTerritoriesModel> TeamRegionTerritoryBrickList, string Text)

        {
            APIResponse response = new APIResponse();
            string Message = "";

            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

            string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
            EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty;
            Utilities Utilities = new Utilities(_configuration);
            Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            EntUser = Utilities.GetUserid(Prefix);
            EntUserCode = Utilities.UserIdCode(Prefix);
            EntTerm = Utilities.GetTerminalId(HttpContext);
            EntTermIP = Utilities.GetTerminalIP(HttpContext);
            EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
            UserRole = Utilities.GetUserRole(Prefix);
            EntUserEmpName = Utilities.GetUserEmpName(Prefix);

            if (TeamRegionTerritoryBrickList == null || TeamRegionTerritoryBrickList.Count == 0)
            {
                return BadRequest("No data received.");
            }
            List<TeamTerritoriesModel> filteredList = null;
            if (Text == "SUBMIT CHANGES FOR APPROVAL")
            {
                filteredList = TeamRegionTerritoryBrickList.Where(item => item.Status == "" && item.Brick != "" && item.ApprovedBySM == 0 && item.ApprovedByBUH == 0).ToList();
            }
            else if (Text == "APPROVE" && UserRole == "SM")
            {
                filteredList = TeamRegionTerritoryBrickList.Where(item => item.Status == "P" && item.Brick != "" && (item.ApprovedBySM == 2 || item.ApprovedBySM == 3 || item.ApprovedBySM == 4)).ToList();
            }
            else if (Text == "APPROVE" && (UserRole == "BUH" || UserRole == "Admin"))
            {
                filteredList = TeamRegionTerritoryBrickList.Where(item => item.Status == "P" && item.Brick != "" && (item.ApprovedByBUH == 2 || item.ApprovedByBUH == 3)).ToList();
            }
            else
            {
                response.Message = "Invalid User";
                response.IsValid = false;
                return Ok("Failed");
            }

            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("Teamid", typeof(string));
            dataTable.Columns.Add("Empid", typeof(int));
            dataTable.Columns.Add("TerritoryID", typeof(string));
            dataTable.Columns.Add("TerritoryName", typeof(string));
            dataTable.Columns.Add("BrickId", typeof(string));
            dataTable.Columns.Add("Brick", typeof(string));
            dataTable.Columns.Add("BrickAssignedto", typeof(string));
            dataTable.Columns.Add("ChangeDescriptionSystemGenerated", typeof(string));
            dataTable.Columns.Add("DSMComments", typeof(string));
            dataTable.Columns.Add("RequestCreatedByDSMName", typeof(string));
            dataTable.Columns.Add("RequestCreatedOn", typeof(string));
            dataTable.Columns.Add("DID", typeof(int));
            dataTable.Columns.Add("ApprovedBySM", typeof(int));
            dataTable.Columns.Add("ApprovedDisapprovedOnSM", typeof(string));
            dataTable.Columns.Add("SMComments", typeof(string));
            dataTable.Columns.Add("SMName", typeof(string));

            dataTable.Columns.Add("ApprovedByBUH", typeof(int));
            dataTable.Columns.Add("ApprovedDisapprovedOnBUH", typeof(string));
            dataTable.Columns.Add("BUHComments", typeof(string));
            dataTable.Columns.Add("BUHName", typeof(string));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("EntUserEmpID", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("UserRole", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));
            dataTable.Columns.Add("ApprovalLevel", typeof(int));




            // Add rows to the DataTable
            foreach (var TeamDistrictTerritory in filteredList)
            {

                DataRow row = dataTable.NewRow();
                row["Compcode"] = TeamDistrictTerritory.Compcode;
                row["Teamid"] = TeamDistrictTerritory.Teamid;
                row["Empid"] = TeamDistrictTerritory.Empid;
                row["TerritoryID"] = TeamDistrictTerritory.TerritoryID;
                row["TerritoryName"] = TeamDistrictTerritory.TerritoryName;
                row["BrickId"] = TeamDistrictTerritory.BrickId;
                row["Brick"] = TeamDistrictTerritory.Brick;
                row["BrickAssignedto"] = TeamDistrictTerritory.BrickAssignedto;
                row["ChangeDescriptionSystemGenerated"] = TeamDistrictTerritory.ChangeDescriptionSystemGenerated;
                row["DSMComments"] = TeamDistrictTerritory.DSMComments;
                row["RequestCreatedByDSMName"] = TeamDistrictTerritory.RequestCreatedByDSMName;
                row["RequestCreatedOn"] = TeamDistrictTerritory.RequestCreatedOn;
                row["DID"] = TeamDistrictTerritory.DID;
                row["ApprovedBySM"] = TeamDistrictTerritory.ApprovedBySM;
                row["ApprovedDisapprovedOnSM"] = TeamDistrictTerritory.ApprovedDisapprovedOnSM;
                row["SMComments"] = TeamDistrictTerritory.SMComments;
                row["SMName"] = TeamDistrictTerritory.SMName;
                row["ApprovedByBUH"] = TeamDistrictTerritory.ApprovedByBUH;
                row["ApprovedDisapprovedOnBUH"] = TeamDistrictTerritory.ApprovedDisapprovedOnBUH;
                row["BUHComments"] = TeamDistrictTerritory.BUHComments;
                row["BUHName"] = TeamDistrictTerritory.BUHName;


                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["EntUserEmpID"] = EntUserEmpID;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["UserRole"] = UserRole;
                row["EntUserEmpName"] = EntUserEmpName + " (" + UserRole + ")";
                row["Approvallevel"] = Convert.ToInt16(TeamDistrictTerritory.Approvallevel);
                dataTable.Rows.Add(row);

            }
            if (TerritoryManagementComponent.UpdateApprovalStatusTerritoryBrick(dataTable, Text, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))

            {
                response.IsValid = true;
                response.Message = Message;
                return Ok(response);
            }
            else
            {
                response.IsValid = false;
                return Ok("Failed");
            }


        }
        [HttpPost("UpdateApprovalStatusTerritoryBrickReplica")]
        public IActionResult UpdateApprovalStatusTerritoryBrickReplica([FromBody] List<TeamTerritoriesModel> TeamRegionTerritoryBrickList, string Text)

        {
            APIResponse response = new APIResponse();
            string Message = "";

            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

            string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
            EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty;
            Utilities Utilities = new Utilities(_configuration);
            Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            EntUser = Utilities.GetUserid(Prefix);
            EntUserCode = Utilities.UserIdCode(Prefix);
            EntTerm = Utilities.GetTerminalId(HttpContext);
            EntTermIP = Utilities.GetTerminalIP(HttpContext);
            EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
            UserRole = Utilities.GetUserRole(Prefix);
            EntUserEmpName = Utilities.GetUserEmpName(Prefix);

            if (TeamRegionTerritoryBrickList == null || TeamRegionTerritoryBrickList.Count == 0)
            {
                return BadRequest("No data received.");
            }
            List<TeamTerritoriesModel> filteredList = null;
            if (Text == "SUBMIT CHANGES FOR APPROVAL" || Text == "SUBMIT CHANGES AND APPROVED")
            {
                filteredList = TeamRegionTerritoryBrickList.Where(item => item.Status == "" && item.Brick != "" && item.ApprovedBySM == 0 && item.ApprovedByBUH == 0).ToList();
            }
            else if (Text == "APPROVE" && UserRole == "SM")
            {
                filteredList = TeamRegionTerritoryBrickList.Where(item => item.Status == "P" && item.Brick != "" && (item.ApprovedBySM == 2 || item.ApprovedBySM == 3 || item.ApprovedBySM == 4)).ToList();
            }
            else if (Text == "APPROVE" && (UserRole == "BUH" || UserRole == "Admin"))
            {
                filteredList = TeamRegionTerritoryBrickList.Where(item => item.Status == "P" && item.Brick != "" && (item.ApprovedByBUH == 2 || item.ApprovedByBUH == 3)).ToList();
            }
            else
            {
                response.Message = "Invalid User";
                response.IsValid = false;
                return Ok("Failed");
            }

            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("Teamid", typeof(string));
            dataTable.Columns.Add("Empid", typeof(int));
            dataTable.Columns.Add("TerritoryID", typeof(string));
            dataTable.Columns.Add("TerritoryName", typeof(string));
            dataTable.Columns.Add("BrickId", typeof(string));
            dataTable.Columns.Add("Brick", typeof(string));
            dataTable.Columns.Add("BrickAssignedto", typeof(string));
            dataTable.Columns.Add("ChangeDescriptionSystemGenerated", typeof(string));
            dataTable.Columns.Add("DSMComments", typeof(string));
            dataTable.Columns.Add("RequestCreatedByDSMName", typeof(string));
            dataTable.Columns.Add("RequestCreatedOn", typeof(string));
            dataTable.Columns.Add("DID", typeof(int));
            dataTable.Columns.Add("ApprovedBySM", typeof(int));
            dataTable.Columns.Add("ApprovedDisapprovedOnSM", typeof(string));
            dataTable.Columns.Add("SMComments", typeof(string));
            dataTable.Columns.Add("SMName", typeof(string));

            dataTable.Columns.Add("ApprovedByBUH", typeof(int));
            dataTable.Columns.Add("ApprovedDisapprovedOnBUH", typeof(string));
            dataTable.Columns.Add("BUHComments", typeof(string));
            dataTable.Columns.Add("BUHName", typeof(string));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("EntUserEmpID", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("UserRole", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));
            dataTable.Columns.Add("ApprovalLevel", typeof(int));




            // Add rows to the DataTable
            foreach (var TeamDistrictTerritory in filteredList)
            {

                DataRow row = dataTable.NewRow();
                row["Compcode"] = TeamDistrictTerritory.Compcode;
                row["Teamid"] = TeamDistrictTerritory.Teamid;
                row["Empid"] = TeamDistrictTerritory.Empid;
                row["TerritoryID"] = TeamDistrictTerritory.TerritoryID;
                row["TerritoryName"] = TeamDistrictTerritory.TerritoryName;
                row["BrickId"] = TeamDistrictTerritory.BrickId;
                row["Brick"] = TeamDistrictTerritory.Brick;
                row["BrickAssignedto"] = TeamDistrictTerritory.BrickAssignedto;
                row["ChangeDescriptionSystemGenerated"] = TeamDistrictTerritory.ChangeDescriptionSystemGenerated;
                row["DSMComments"] = TeamDistrictTerritory.DSMComments;
                row["RequestCreatedByDSMName"] = TeamDistrictTerritory.RequestCreatedByDSMName;
                row["RequestCreatedOn"] = TeamDistrictTerritory.RequestCreatedOn;
                row["DID"] = TeamDistrictTerritory.DID;
                row["ApprovedBySM"] = TeamDistrictTerritory.ApprovedBySM;
                row["ApprovedDisapprovedOnSM"] = TeamDistrictTerritory.ApprovedDisapprovedOnSM;
                row["SMComments"] = TeamDistrictTerritory.SMComments;
                row["SMName"] = TeamDistrictTerritory.SMName;
                row["ApprovedByBUH"] = TeamDistrictTerritory.ApprovedByBUH;
                row["ApprovedDisapprovedOnBUH"] = TeamDistrictTerritory.ApprovedDisapprovedOnBUH;
                row["BUHComments"] = TeamDistrictTerritory.BUHComments;
                row["BUHName"] = TeamDistrictTerritory.BUHName;


                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["EntUserEmpID"] = EntUserEmpID;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["UserRole"] = UserRole;
                row["EntUserEmpName"] = EntUserEmpName + " (" + UserRole + ")";
                row["Approvallevel"] = Convert.ToInt16(TeamDistrictTerritory.Approvallevel);
                dataTable.Rows.Add(row);

            }
            if (TerritoryManagementComponent.UpdateApprovalStatusTerritoryBrickReplica(dataTable, Text, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))

            {
                response.IsValid = true;
                response.Message = Message;
                return Ok(response);
            }
            else
            {
                response.IsValid = false;
                return Ok("Failed");
            }


        }

        [HttpGet("GetTeamBricksWithoutSharing/{companyId}/{teamId}/{TerritoryID}")]
        public IActionResult GetTeamBricksWithoutSharing(string companyId, int teamId, string TerritoryID)

        {
            DataTable TeamBricksWithoutSharing = TerritoryManagementComponent.GetTeamBricksWithoutSharing(companyId, teamId, TerritoryID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TeamBricksWithoutSharingModel> TeamBricksWithoutSharingList = new List<TeamBricksWithoutSharingModel>();

            if (TeamBricksWithoutSharing.Rows.Count > 0) // Ensure there are at least two tables
            {
                for (int i = 0; i < TeamBricksWithoutSharing.Rows.Count; i++)
                {
                    TeamBricksWithoutSharingModel TeamBricksWithoutSharingModelObj = new TeamBricksWithoutSharingModel();
                    TeamBricksWithoutSharingModelObj.BrickID = Convert.ToString(TeamBricksWithoutSharing.Rows[i]["BrickID"]);
                    TeamBricksWithoutSharingModelObj.Territories = Convert.ToString(TeamBricksWithoutSharing.Rows[i]["Territories"]);
                    TeamBricksWithoutSharingModelObj.CountBrickID = Convert.ToInt32(TeamBricksWithoutSharing.Rows[i]["CountBrickID"]);
                    TeamBricksWithoutSharingList.Add(TeamBricksWithoutSharingModelObj);

                }
                if (TeamBricksWithoutSharingList.Count >= 0)
                {
                    return Ok(TeamBricksWithoutSharingList);
                }
                else
                {
                    return NotFound(new APIResponse { StatusCode = 100, Message = "No data found" });
                }
            }
            else
                return Ok(TeamBricksWithoutSharingList);
        }

        [HttpGet("GetTeamTerritoryDSMReplica/{companyId}/{LoginEmpid}/{LoginUserid}/{LoginUserRole}")]
        public IActionResult GetTeamTerritoryDSMReplica(string companyId, int LoginEmpid, string LoginUserid, string LoginUserRole)

        {
            DataTable TeamTerritoryDSM = TerritoryManagementComponent.GetTeamTerritoryDSMReplica(companyId, LoginEmpid, LoginUserid, LoginUserRole, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TeamDSMModel> TeamDSMModelList = new List<TeamDSMModel>();

            if (TeamTerritoryDSM.Rows.Count > 0) // Ensure there are at least two tables
            {
                for (int i = 0; i < TeamTerritoryDSM.Rows.Count; i++)
                {
                    TeamDSMModel TeamDSMModelObj = new TeamDSMModel();
                    TeamDSMModelObj.CompCode = Convert.ToString(TeamTerritoryDSM.Rows[i]["Compcode"]);
                    TeamDSMModelObj.EmpCode = Convert.ToString(TeamTerritoryDSM.Rows[i]["EmpCode"]);
                    TeamDSMModelObj.EmpName = Convert.ToString(TeamTerritoryDSM.Rows[i]["EmpName"]);
                    TeamDSMModelObj.EmpRole = Convert.ToString(TeamTerritoryDSM.Rows[i]["EmpRole"]);
                    TeamDSMModelList.Add(TeamDSMModelObj);

                }
                if (TeamDSMModelList.Count > 0)
                {
                    return Ok(TeamDSMModelList);
                }
                else
                {
                    return NotFound(new APIResponse { StatusCode = 100, Message = "No data found" });
                }
            }
            else
                return Ok(TeamDSMModelList);
        }



        //[CheckSecurityRights(Constants.DistrictManagementSetup, Rights.View)]
        [HttpGet("GetTeamTerritoryDSM/{companyId}/{LoginEmpid}/{LoginUserid}/{LoginUserRole}")]
        public IActionResult GetTeamTerritoryDSM(string companyId, int LoginEmpid, string LoginUserid, string LoginUserRole)

        {
            DataTable TeamTerritoryDSM = TerritoryManagementComponent.GetTeamTerritoryDSM(companyId, LoginEmpid, LoginUserid, LoginUserRole, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TeamDSMModel> TeamDSMModelList = new List<TeamDSMModel>();

            if (TeamTerritoryDSM.Rows.Count > 0) // Ensure there are at least two tables
            {
                for (int i = 0; i < TeamTerritoryDSM.Rows.Count; i++)
                {
                    TeamDSMModel TeamDSMModelObj = new TeamDSMModel();
                    TeamDSMModelObj.CompCode = Convert.ToString(TeamTerritoryDSM.Rows[i]["Compcode"]);
                    TeamDSMModelObj.EmpCode = Convert.ToString(TeamTerritoryDSM.Rows[i]["EmpCode"]);
                    TeamDSMModelObj.EmpName = Convert.ToString(TeamTerritoryDSM.Rows[i]["EmpName"]);
                    TeamDSMModelObj.EmpRole = Convert.ToString(TeamTerritoryDSM.Rows[i]["EmpRole"]);
                    TeamDSMModelList.Add(TeamDSMModelObj);

                }
                if (TeamDSMModelList.Count > 0)
                {
                    return Ok(TeamDSMModelList);
                }
                else
                {
                    return NotFound(new APIResponse { StatusCode = 100, Message = "No data found" });
                }
            }
            else
                return Ok(TeamDSMModelList);
        }

        [HttpPost("GetTerritoryManagementStatus")]
        public IActionResult GetTerritoryManagementStatus([FromBody] JsonObject Json)
        {
                try
            {

                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

                string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty,
                companyName = string.Empty;
                Utilities Utilities = new Utilities(_configuration);
                Compcode = Utilities.GetCompanyId(clientIP);
                companyName = Utilities.GetCompanyName(clientIP);
                string Prefix = Utilities.GetPrefix(clientIP);
                EntUser = Utilities.GetUserid(Prefix);
                EntTerm = Utilities.GetTerminalId(HttpContext);
                EntTermIP = Utilities.GetTerminalIP(HttpContext);

                DataTable TerritoryManagementStatus = TerritoryManagementComponent.GetTerritoryManagementStatus(Compcode, "", _configuration.GetConnectionString("ConnectionString").ToString());


                byte[] fileBytes = null;
                if (TerritoryManagementStatus != null && TerritoryManagementStatus.Rows.Count > 0)
                {
                    fileBytes = ExcelReportServices.GenerateExcelReports(TerritoryManagementStatus, companyName, EntUser, EntTerm);
                }

                if (fileBytes == null)
                {
                    return BadRequest("Error generating report.");
                }

                var content = new ByteArrayContent(fileBytes);
                content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = "TerritoryManagementStatus.xlsx"
                };

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "incentiveProcessReport.xlsx");
            }
            catch (Exception ex)
            {

                return StatusCode((int)HttpStatusCode.ExpectationFailed, "Error Occurred.");
            }
        }




        



        [HttpGet("GetDistributors/{companyId}/{teamId}/{TerritoryID}/{DistributorID}/{SelectedEmpID}/{DistributorTypeID}")]
        public IActionResult GetDistributors(string companyId, string teamId, string TerritoryID, string DistributorID, int SelectedEmpID,string DistributorTypeID)
        {

            DataTable Distributors = TerritoryManagementComponent.GetDistributor(companyId, teamId, TerritoryID, DistributorID, SelectedEmpID, DistributorTypeID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<DistributorModel> DistributorList = new List<DistributorModel>();
            if (Distributors.Rows.Count > 0)
            {
                for (int i = 0; i < Distributors.Rows.Count; i++)
                {
                    DistributorModel Distributor = new DistributorModel();
                    Distributor.DistributorID = Convert.ToString(Distributors.Rows[i]["DistributorID"]);
                    Distributor.Distributor = Convert.ToString(Distributors.Rows[i]["Distributor"]);
                    DistributorList.Add(Distributor);

                }
                if (DistributorList.Count > 0)

                    return Ok(DistributorList);


                else
                {
                    return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


                }

            }
            else
                return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


        }


        [HttpGet("GetDistributorBricks/{companyId}/{TeamId}/{TerritoryID}/{DistributorID}/{BrickID}/{SelectedEmpID}")]
        public IActionResult GetDistributorBricks(string companyId, string TeamId, string TerritoryID, string DistributorID, string BrickID, int SelectedEmpID)
        {

            DataTable DistributorBricks = TerritoryManagementComponent.GetDistributorBricks(companyId, TeamId, TerritoryID, DistributorID, BrickID, SelectedEmpID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<DistributorBricksModel> DistributorBricksList = new List<DistributorBricksModel>();
            if (DistributorBricks.Rows.Count > 0)
            {
                for (int i = 0; i < DistributorBricks.Rows.Count; i++)
                {
                    DistributorBricksModel DistributorBrick = new DistributorBricksModel();
                    DistributorBrick.BrickID = Convert.ToString(DistributorBricks.Rows[i]["BrickID"]);
                    DistributorBrick.Brick = Convert.ToString(DistributorBricks.Rows[i]["Brick"]);
                    DistributorBricksList.Add(DistributorBrick);

                }
                if (DistributorBricksList.Count > 0)

                    return Ok(DistributorBricksList);


                else
                {
                    return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


                }

            }
            else
                return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


        }


        [HttpGet("GetTerritoryByEmployeeId")]
        [Service.Authorize]
        public IActionResult GetTerritoryByEmployeeId(string EmpId , string TerritoryId = "")
        {
            try
            {
                APIResponse response = new APIResponse();
                TerritoryManagementComponent tmc = new TerritoryManagementComponent();
                var data = _tokenService.GetUserData();

                if (data == null)
                    return Unauthorized();

                var territoryData = tmc.GetTerritoryByUsingEmployeeId(EmpId, _configuration.GetConnectionString("ConnectionString").ToString() , TerritoryId);

                if (territoryData != null)
                {
                    return Ok(territoryData);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                }
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }

        }

        [HttpGet("GetSPOByTerritoryId/{TerritoryId}")]
        [Service.Authorize]
        public IActionResult GetSPOByTerritoryId(string TerritoryId)
        {
            try
            {
                APIResponse response = new APIResponse();
                TerritoryManagementComponent tmc = new TerritoryManagementComponent();
                var data = _tokenService.GetUserData();
                if (data == null)
                    return Unauthorized();

                var SPOData = tmc.GetSPODetailsByTerritoryId(TerritoryId, _configuration.GetConnectionString("ConnectionString").ToString());

                if (SPOData != null)
                {
                    return Ok(SPOData);
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                }
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }

        }

        [HttpPost("GetTeamBricksBrickWithoutTerritoryCity")]
        public IActionResult GetTeamBricksBrickWithoutTerritoryCity([FromBody] JsonObject Json)
        {
            try
            {

                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

                string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
                 EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty, companyName = string.Empty; ;
                Utilities Utilities = new Utilities(_configuration);
                Compcode = Utilities.GetCompanyId(clientIP);
                string Prefix = Utilities.GetPrefix(clientIP);
                EntUser = Utilities.GetUserid(Prefix);
                EntUserCode = Utilities.UserIdCode(Prefix);
                EntTerm = Utilities.GetTerminalId(HttpContext);
                EntTermIP = Utilities.GetTerminalIP(HttpContext);
                EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
                UserRole = Utilities.GetUserRole(Prefix);
                EntUserEmpName = Utilities.GetUserEmpName(Prefix);
                companyName = Utilities.GetCompanyName(clientIP);

                string companyId = Compcode;
                string teamId = "1";
                string LoginEmpid = "0";
                int Approvallevel = 0;
                string SelectedEmployee = "0";
                string UserID = "0";

                DataTable TerritoryManagementStatus = TerritoryManagementComponent.GetTeamBricksBrickWithoutTerritoryCity(companyId, teamId, LoginEmpid, Approvallevel, UserID, UserRole, SelectedEmployee, _configuration.GetConnectionString("ConnectionString").ToString());


                byte[] fileBytes = null;
                if (TerritoryManagementStatus != null && TerritoryManagementStatus.Rows.Count > 0)
                {
                    fileBytes = ExcelReportServicesUnallocatedBrick.GenerateExcelBrickReports(TerritoryManagementStatus, companyName, EntUser, EntTerm);
                }

                if (fileBytes == null)
                {
                    return BadRequest("Error generating report.");
                }

                var content = new ByteArrayContent(fileBytes);
                content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = "TerritoryManagementStatus.xlsx"
                };

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "incentiveProcessReport.xlsx");
            }
            catch (Exception ex)
            {

                return StatusCode((int)HttpStatusCode.ExpectationFailed, "Error Occurred.");
            }
        }


        [HttpPost("GetTeamBricksBrickWithoutSharingAllocation")]
        public IActionResult GetTeamBricksBrickWithoutSharingAllocation([FromBody] JsonObject Json)
        {
            try
            {

                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

                string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
                 EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty, companyName = string.Empty; ;
                Utilities Utilities = new Utilities(_configuration);
                Compcode = Utilities.GetCompanyId(clientIP);
                string Prefix = Utilities.GetPrefix(clientIP);
                EntUser = Utilities.GetUserid(Prefix);
                EntUserCode = Utilities.UserIdCode(Prefix);
                EntTerm = Utilities.GetTerminalId(HttpContext);
                EntTermIP = Utilities.GetTerminalIP(HttpContext);
                EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
                UserRole = Utilities.GetUserRole(Prefix);
                EntUserEmpName = Utilities.GetUserEmpName(Prefix);
                companyName = Utilities.GetCompanyName(clientIP);
                int Approvallevel = 0;

                string teamId = "1";
                string SelectedEmployee = "";
                

                DataTable TerritoryManagementStatus = TerritoryManagementComponent.GetTeamBricksBrickWithoutShareingAllocation(Compcode, teamId, EntUserEmpID, Approvallevel, EntUser, UserRole, SelectedEmployee, _configuration.GetConnectionString("ConnectionString").ToString());


                byte[] fileBytes = null;
                if (TerritoryManagementStatus != null && TerritoryManagementStatus.Rows.Count > 0)
                {
                    fileBytes = ExcelReportServicesWithoutShareingAllocation.GenerateExcelWithoutSharingAllocation(TerritoryManagementStatus, companyName, EntUser, EntTerm);
                }

                if (fileBytes == null)
                {
                    return BadRequest("Error generating report.");
                }

                var content = new ByteArrayContent(fileBytes);
                content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = "TerritoryManagementStatus.xlsx"
                };

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "incentiveProcessReport.xlsx");
            }
            catch (Exception ex)
            {

                return StatusCode((int)HttpStatusCode.ExpectationFailed, "Error Occurred.");
            }
        }


        [HttpPost("GetDistributorReport")]
        public IActionResult GetDistributorReport([FromBody] JsonObject Json)
        {
            try
            {

                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

                DistributorSaleModel DistributorData = JsonConvert.DeserializeObject<DistributorSaleModel>(Json.ToString());


                string SelectedFiscalYear = DistributorData.SelectedFiscalYear;
                string MonthIDs = DistributorData.MonthIDs;
                string TeamIDs = DistributorData.TeamIDs;

                string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
                 EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty, companyName = string.Empty; ;
                Utilities Utilities = new Utilities(_configuration);
                Compcode = Utilities.GetCompanyId(clientIP);
                string Prefix = Utilities.GetPrefix(clientIP);
                EntUser = Utilities.GetUserid(Prefix);
                EntUserCode = Utilities.UserIdCode(Prefix);
                EntTerm = Utilities.GetTerminalId(HttpContext);
                EntTermIP = Utilities.GetTerminalIP(HttpContext);
                EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
                UserRole = Utilities.GetUserRole(Prefix);
                EntUserEmpName = Utilities.GetUserEmpName(Prefix);
                companyName = Utilities.GetCompanyName(clientIP);

              

                DataSet ds = TerritoryManagementComponent.GetDistributorSaleReport(Compcode, SelectedFiscalYear, MonthIDs, TeamIDs, _configuration.GetConnectionString("ConnectionString").ToString());


                byte[] fileBytes = null;
                if (ds != null && ds.Tables.Count > 0)
                {
                    //DataTable DistributorDt = ds.Tables[0];
                    //DataTable distrubtortab1 = ds.Tables[1];
                    DataTable distrubtortab2 = ds.Tables[0];

                    fileBytes = ExcelReportServicesDistributorSale.GenerateDistributorSale(distrubtortab2, companyName, EntUser, EntTerm);
                }

                if (fileBytes == null)
                {
                    return BadRequest("Error generating report.");
                }

                var content = new ByteArrayContent(fileBytes);
                content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = "TerritoryManagementStatus.xlsx"
                };

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "incentiveProcessReport.xlsx");
            }
            catch (Exception ex)
            {

                return StatusCode((int)HttpStatusCode.ExpectationFailed, "Error Occurred.");
            }
        }

    }
}