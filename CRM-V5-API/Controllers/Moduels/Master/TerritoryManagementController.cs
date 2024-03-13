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

namespace CRM_V5_API.Controllers.Modules.Master
{

    [Produces("application/json")]
    [Route("api/TerritoryManagement")]

    public class TerritoryManagementController : Controller
    {
        public readonly IConfiguration _configuration;

        public TerritoryManagementController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("GetTeamTerritoriesBricksParent/{companyId}/{teamId}/{LoginEmpid}/{Approvallevel}/{UserID}/{LoginUserRole}")]
        public IActionResult GetTeamTerritoriesBricksParent(string companyId, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole)
        {
            DataTable Territories = TerritoryManagementComponent.GetTeamTerritoriesBricksParent(companyId, teamId, LoginEmpid, Approvallevel, UserID, LoginUserRole, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TeamTerritoriesModel> TeamTerritoriesList = new List<TeamTerritoriesModel>();
            if (Territories.Rows.Count > 0)
            {  
                for (int i = 0; i < Territories.Rows.Count; i++)
                {
                    TeamTerritoriesModel TeamTerritories = new TeamTerritoriesModel();
                    TeamTerritories.Compcode = Convert.ToString(Territories.Rows[i]["Compcode"]);
                    TeamTerritories.Teamid = Convert.ToString(Territories.Rows[i]["Teamid"]);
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
        [HttpGet("GetTeamTerritoriesSPOsParent/{companyId}/{teamId}/{LoginEmpid}/{Approvallevel}/{UserID}/{LoginUserRole}")]
        public IActionResult GetTeamTerritoriesSPOsParent(string companyId, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole)
        {
            DataTable TerritoriesSPOs = TerritoryManagementComponent.GetTeamTerritoriesSPOsParent(companyId, teamId, LoginEmpid, Approvallevel, UserID, LoginUserRole, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TeamTerritoriesSPOsModel> TeamTerritoriesSPOsList = new List<TeamTerritoriesSPOsModel>();
            if (TerritoriesSPOs.Rows.Count > 0)
            {
                for (int i = 0; i < TerritoriesSPOs.Rows.Count; i++)
                {
                    TeamTerritoriesSPOsModel TeamTerritories = new TeamTerritoriesSPOsModel();
                    TeamTerritories.Compcode = Convert.ToString(TerritoriesSPOs.Rows[i]["Compcode"]);
                    TeamTerritories.Teamid = Convert.ToString(TerritoriesSPOs.Rows[i]["Teamid"]);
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
                return Ok(TeamTerritoriesSPOsList);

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

        [HttpGet("GetTeamTerritoriesBricks/{companyId}/{teamId}/{TerritoryID}/{Operation}")]
        public IActionResult GetTeamTerritoriesBricks(string companyId, string teamId, string TerritoryID,string Operation)
        {
            
            DataTable TerritoriesBricks = TerritoryManagementComponent.GetTeamTerritoriesBricks(companyId, teamId, TerritoryID, Operation,_configuration.GetConnectionString("ConnectionString").ToString());
            List<TerritoryBricksModel> TeamTerritoriesBricksList = new List<TerritoryBricksModel>();
            if (TerritoriesBricks.Rows.Count > 0)
            {
                for (int i = 0; i < TerritoriesBricks.Rows.Count; i++)
                {
                    TerritoryBricksModel TeamTerritories = new TerritoryBricksModel();
                    TeamTerritories.Compcode = Convert.ToString(TerritoriesBricks.Rows[i]["Compcode"]);
                    TeamTerritories.Teamid = Convert.ToString(TerritoriesBricks.Rows[i]["Teamid"]);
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
                    //TeamTerritories.ChangeDescriptionSystemGenerated = Convert.ToString(TerritoriesBricks.Rows[i]["ChangeDescriptionSystemGenerated"]);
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
                    TeamTerritories.ApprovedByEmpName = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedByEmpName"]);
                    TeamTerritories.ApprovalComments = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovalComments"]);
                    TeamTerritories.Approvedon = Convert.ToString(TerritoriesBricks.Rows[i]["Approvedon"]);
                    TeamTerritories.ApprovedByUser = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedByUser"]);
                    TeamTerritories.ApprovedByUserCode = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedByUserCode"]);
                    TeamTerritories.ApprovedByUserCode = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedByUserCode"]);
                    TeamTerritories.ApprovedByTerm = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedByTerm"]);
                    TeamTerritories.ApprovedByTermIP = Convert.ToString(TerritoriesBricks.Rows[i]["ApprovedByTermIP"]);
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
        [HttpGet("GetTeamTerritoriesSPOs/{companyId}/{teamId}/{TerritoryID}/{Operation}")]
        public IActionResult GetTeamTerritoriesSPOs(string companyId, string teamId, string TerritoryID,string Operation)
        {
            DataTable TerritoriesSPOs = TerritoryManagementComponent.GetTeamTerritoriesSPOs(companyId, teamId, TerritoryID, Operation, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TerritorySPOModel> TeamTerritoriesSPOsList = new List<TerritorySPOModel>();
            if (TerritoriesSPOs.Rows.Count > 0)
            {
                for (int i = 0; i < TerritoriesSPOs.Rows.Count; i++)
                {
                    TerritorySPOModel TeamTerritories = new TerritorySPOModel();
                    TeamTerritories.Compcode = Convert.ToString(TerritoriesSPOs.Rows[i]["Compcode"]);
                    TeamTerritories.Teamid = Convert.ToString(TerritoriesSPOs.Rows[i]["Teamid"]);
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
                    TeamTerritories.LastSavedby = Convert.ToString(TerritoriesSPOs.Rows[i]["LastSavedby"]);
                    TeamTerritories.LastSavedon = Convert.ToString(TerritoriesSPOs.Rows[i]["LastSavedon"]);
                    TeamTerritories.LastSavedDate = Convert.ToString(TerritoriesSPOs.Rows[i]["LastSavedDate"]);
                    TeamTerritories.Allallocatedwef = Convert.ToString(TerritoriesSPOs.Rows[i]["Allallocatedwef"]);
                    TeamTerritories.Alldeallocatedwef = Convert.ToString(TerritoriesSPOs.Rows[i]["Alldeallocatedwef"]);
                    TeamTerritories.Status = Convert.ToString(TerritoriesSPOs.Rows[i]["Status"]);
                    TeamTerritories.Comments = Convert.ToString(TerritoriesSPOs.Rows[i]["Comments"]);
                    TeamTerritories.RequestCreatedByEmpName = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedByEmpName"]);
                    TeamTerritories.RequestCreatedOn = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedOn"]);
                    TeamTerritories.RequestCreatedByUser = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedByUser"]);
                    TeamTerritories.RequestCreatedByUserCode = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedByUserCode"]);
                    TeamTerritories.RequestCreatedByUserEmpID = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedByUserEmpID"]);
                    TeamTerritories.RequestCreatedByTerm = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedByTerm"]);
                    TeamTerritories.RequestCreatedByTermIP = Convert.ToString(TerritoriesSPOs.Rows[i]["RequestCreatedByTermIP"]);
                    TeamTerritories.ApprovedByEmpName = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedByEmpName"]);
                    TeamTerritories.ApprovalComments = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovalComments"]);
                    TeamTerritories.Approvedon = Convert.ToString(TerritoriesSPOs.Rows[i]["Approvedon"]);
                    TeamTerritories.ApprovedByUser = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedByUser"]);
                    TeamTerritories.ApprovedByUserCode = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedByUserCode"]);
                    TeamTerritories.ApprovedByUserCode = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedByUserCode"]);
                    TeamTerritories.ApprovedByTerm = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedByTerm"]);
                    TeamTerritories.ApprovedByTermIP = Convert.ToString(TerritoriesSPOs.Rows[i]["ApprovedByTermIP"]);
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
        //[HttpPost]
        //[Route("UpdateApprovalStatusTerritoryBricks")]
        //public IActionResult UpdateApprovalStatusTerritoryBricks([FromBody] List<TeamTerritoriesModel> TeamTerritoriesBricks)

        //{
        //    string apiKey = HttpContext.Request.Headers["ApiKey"];
        //    string Message = "";
        //    bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
        //    if (!res)
        //    {
        //        return Unauthorized("Unauthorized access.");
        //    }



        //    if (TeamTerritoriesBricks == null || TeamTerritoriesBricks.Count == 0)
        //    {
        //        return BadRequest("No data received.");
        //    }

        //    // Create a DataTable
        //    DataTable dataTable = new DataTable();

        //    // Add columns to DataTable
        //    dataTable.Columns.Add("Compcode", typeof(string));
        //    dataTable.Columns.Add("Teamid", typeof(string));
        //    dataTable.Columns.Add("TerritoryId", typeof(string));
        //    dataTable.Columns.Add("DSMComments", typeof(string));
        //    dataTable.Columns.Add("DID", typeof(int));
        //    dataTable.Columns.Add("ApprovalbySM", typeof(int));
        //    dataTable.Columns.Add("SMComments", typeof(string));
        //    dataTable.Columns.Add("ApprovalbyBUH", typeof(int));
        //    dataTable.Columns.Add("BUHComments", typeof(string));
        //    dataTable.Columns.Add("EntUser", typeof(string));
        //    dataTable.Columns.Add("EntTerm", typeof(string));
        //    dataTable.Columns.Add("Approvallevel", typeof(int));

        //    // Add rows to the DataTable
        //    foreach (var TeamTerritoriesBrick in TeamTerritoriesBricks)
        //    {
        //        DataRow row = dataTable.NewRow();
        //        row["Compcode"] = TeamTerritoriesBrick.Compcode;
        //        row["Teamid"] = TeamTerritoriesBrick.Teamid;
        //        row["TerritoryId"] = TeamTerritoriesBrick.TerritoryId;
        //        row["DSMComments"] = TeamTerritoriesBrick.DSMComments;
        //        row["DID"] = TeamTerritoriesBrick.DID;
        //        row["ApprovalbySM"] = TeamTerritoriesBrick.ApprovalbySM;
        //        row["SMComments"] = TeamTerritoriesBrick.SMComments;
        //        row["ApprovalbyBUH"] = TeamTerritoriesBrick.ApprovalbyBUH;
        //        row["BUHComments"] = TeamTerritoriesBrick.BUHComments;
        //        row["EntUser"] = TeamTerritoriesBrick.EntUser;
        //        row["EntTerm"] = TeamTerritoriesBrick.EntTerm;
        //        row["Approvallevel"] = TeamTerritoriesBrick.Approvallevel;

        //        dataTable.Rows.Add(row);
        //    }



        //    if (TerritoryManagementComponent.UpdateApprovalStatusTerritoryBricks(dataTable, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))

        //    {
        //        return Ok("Record inserted/updated successfully");
        //    }
        //    else
        //    {
        //        return Ok("Failed to insert/update employee");
        //    }


        //}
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

            string Compcode = "", EntUser = "", EntTerm = "", EntTermIP = "", EntUserCode = "",
            EntUserEmpName = "", UserRole = "", EntUserEmpID = "";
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
            }

            DataTable TeamDistrictTerritory = TerritoryManagementComponent.SaveTerritoryBricks(dataTable, Operation,Approvallevel,_configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            List<TerritoryBricksModel> TeamTerritoryBrickList = new List<TerritoryBricksModel>();
            if (TeamDistrictTerritory.Rows.Count >= 0)
            {

                for (int i = 0; i < TeamDistrictTerritory.Rows.Count; i++)
                {
                    TerritoryBricksModel ObjTeamTerritoryBrick = new TerritoryBricksModel();
                    ObjTeamTerritoryBrick.Compcode = Convert.ToString(TeamDistrictTerritory.Rows[i]["Compcode"]);
                    ObjTeamTerritoryBrick.Teamid = Convert.ToString(TeamDistrictTerritory.Rows[i]["Teamid"]);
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
                    ObjTeamTerritoryBrick.AllBrickID = Convert.ToString(TeamDistrictTerritory.Rows[i]["AllBrickID"]);
                    ObjTeamTerritoryBrick.AllBrick = Convert.ToString(TeamDistrictTerritory.Rows[i]["AllBrick"]);
                    ObjTeamTerritoryBrick.LastSavedby = Convert.ToString(TeamDistrictTerritory.Rows[i]["LastSavedby"]);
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
                    ObjTeamTerritoryBrick.ApprovedByEmpName = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByEmpName"]);
                    ObjTeamTerritoryBrick.ApprovalComments = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovalComments"]);
                    ObjTeamTerritoryBrick.Approvedon = Convert.ToString(TeamDistrictTerritory.Rows[i]["Approvedon"]);
                    ObjTeamTerritoryBrick.ApprovedByUser = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByUser"]);
                    ObjTeamTerritoryBrick.ApprovedByUserCode = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByUserCode"]);
                    ObjTeamTerritoryBrick.ApprovedByTerm = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByTerm"]);
                    ObjTeamTerritoryBrick.ApprovedByTermIP = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByTermIP"]);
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

            string Compcode = "", EntUser = "", EntTerm = "", EntTermIP = "", EntUserCode = "",
            EntUserEmpName = "", UserRole = "", EntUserEmpID = "";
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
                    ObjTerritoryBricks.ApprovedByEmpName = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedByEmpName"]);
                    ObjTerritoryBricks.ApprovalComments = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovalComments"]);
                    ObjTerritoryBricks.Approvedon = Convert.ToString(TeamTerritorySPO.Rows[i]["Approvedon"]);
                    ObjTerritoryBricks.ApprovedByUser = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedByUser"]);
                    ObjTerritoryBricks.ApprovedByUserCode = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedByUserCode"]);
                    ObjTerritoryBricks.ApprovedByTerm = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedByTerm"]);
                    ObjTerritoryBricks.ApprovedByTermIP = Convert.ToString(TeamTerritorySPO.Rows[i]["ApprovedByTermIP"]);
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

        [HttpGet("GetDistributors/{companyId}/{teamId}/{TerritoryID}/{DistributorID}")]
        public IActionResult GetDistributors(string companyId,string teamId,string TerritoryID,string DistributorID)
        {
            
            DataTable Distributors = TerritoryManagementComponent.GetDistributor(companyId, teamId, TerritoryID, DistributorID, _configuration.GetConnectionString("ConnectionString").ToString());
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


        [HttpGet("GetDistributorBricks/{companyId}/{TeamId}/{TerritoryID}/{DistributorID}/{BrickID}")]
        public IActionResult GetDistributorBricks(string companyId, string TeamId,string TerritoryID,string DistributorID,string BrickID)
        {

            DataTable DistributorBricks = TerritoryManagementComponent.GetDistributorBricks(companyId, TeamId, TerritoryID, DistributorID, BrickID, _configuration.GetConnectionString("ConnectionString").ToString());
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
    }
}