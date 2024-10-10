using CRM_V5_API.Models.Modules;
using CRM_V5_API.Models.Modules.Master;
using Microsoft.AspNetCore.Mvc;
using static CRM_V5_API.Models.Modules.Master.TerritoryManagementComponent;
using System.Data;
using static CRM_V5_API.Models.Modules.Setup.TeamComponent;
using System.Reflection;
using CRM_V5_API.Models.Modules.Setup;
using static CRM_V5_API.Models.Modules.Master.RegionManagement;
using static CRM_V5_API.Models.Modules.Master.DistrictManagement;
using CRM_V5_API.App_Start;
using Azure;
using System;
using Org.BouncyCastle.Ocsp;

namespace CRM_V5_API.Controllers.Modules.Master
{

    [Produces("application/json")]
    [Route("api/DistrictManagement")]

    public class DistrictManagementController : Controller
    {
        public readonly IConfiguration _configuration;

        public DistrictManagementController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("GetTeamDistrictTerritories/{companyId}/{teamId}/{LoginEmpid}/{Approvallevel}/{UserID}/{LoginUserRole}/{SelectedEmpID}")]
        public IActionResult GetTeamDistrictTerritories(string companyId, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmpID)
        {
            APIResponse response = new APIResponse();

            DataSet TeamDistrictTerritoryDSM = DistrictManagement.GetTeamDistrictTerritories(companyId, teamId, LoginEmpid, Approvallevel, UserID, LoginUserRole, SelectedEmpID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TeamDistrictTerritoriesModel> TeamRegionDistrictTerritoriesList = new List<TeamDistrictTerritoriesModel>();
            List<TeamDistrictDSMModel> TeamDistrictDSMList = new List<TeamDistrictDSMModel>();

            if (TeamDistrictTerritoryDSM.Tables.Count >= 2) // Ensure there are at least two tables
            {
                DataTable Territory = TeamDistrictTerritoryDSM.Tables[0];
                DataTable DSM = TeamDistrictTerritoryDSM.Tables[1];

                if (Territory.Rows.Count > 0)
                {
                    for (int i = 0; i < Territory.Rows.Count; i++)
                    {
                        TeamDistrictTerritoriesModel ObjTeamRegionDistrict = new TeamDistrictTerritoriesModel();
                        ObjTeamRegionDistrict.Compcode = Convert.ToString(Territory.Rows[i]["Compcode"]);
                        ObjTeamRegionDistrict.Teamid = Convert.ToString(Territory.Rows[i]["Teamid"]);
                        ObjTeamRegionDistrict.Empid = Convert.ToInt32(Territory.Rows[i]["Empid"]);
                        ObjTeamRegionDistrict.DistrictId = Convert.ToString(Territory.Rows[i]["DistrictId"]);
                        ObjTeamRegionDistrict.DistrictName = Convert.ToString(Territory.Rows[i]["DistrictName"]);
                        ObjTeamRegionDistrict.Territory = Convert.ToString(Territory.Rows[i]["Territory"]);
                        ObjTeamRegionDistrict.TerritoryID = Convert.ToString(Territory.Rows[i]["TerritoryID"]);
                        ObjTeamRegionDistrict.DistrictAssignedto = Convert.ToString(Territory.Rows[i]["DistrictAssignedto"]);
                        ObjTeamRegionDistrict.ChangeDescriptionSystemGenerated = Convert.ToString(Territory.Rows[i]["ChangeDescriptionSystemGenerated"]);
                        ObjTeamRegionDistrict.SMComments = Convert.ToString(Territory.Rows[i]["SMComments"]);
                        ObjTeamRegionDistrict.BUHComments = Convert.ToString(Territory.Rows[i]["BUHComments"]);
                        ObjTeamRegionDistrict.BUHName = Convert.ToString(Territory.Rows[i]["BUHName"]);
                        ObjTeamRegionDistrict.RequestCreatedBySMName = Convert.ToString(Territory.Rows[i]["RequestCreatedBySMName"]);
                        ObjTeamRegionDistrict.RequestCreatedOn = Convert.ToString(Territory.Rows[i]["RequestCreatedOn"]);
                        ObjTeamRegionDistrict.ApprovedDisapprovedOn = Convert.ToString(Territory.Rows[i]["ApprovedDisapprovedOn"]);
                        ObjTeamRegionDistrict.ApprovedByBUH = Convert.ToInt32(Territory.Rows[i]["ApprovedByBUH"]);
                        ObjTeamRegionDistrict.ApprovalLevel = Convert.ToInt32(Territory.Rows[i]["ApprovalLevel"]);
                        ObjTeamRegionDistrict.Active = Convert.ToString(Territory.Rows[i]["Active"]);
                        ObjTeamRegionDistrict.Status = Convert.ToString(Territory.Rows[i]["Status"]);
                        ObjTeamRegionDistrict.DID = Convert.ToString(Territory.Rows[i]["DID"]);
                        ObjTeamRegionDistrict.Pending = Convert.ToInt32(Territory.Rows[i]["Pending"]);
                        TeamRegionDistrictTerritoriesList.Add(ObjTeamRegionDistrict);

                    }
                }
                if (DSM.Rows.Count > 0)
                {
                    for (int i = 0; i < DSM.Rows.Count; i++)
                    {
                        TeamDistrictDSMModel ObjTeamDistrictDSM = new TeamDistrictDSMModel();
                        ObjTeamDistrictDSM.Compcode = Convert.ToString(DSM.Rows[i]["Compcode"]);
                        ObjTeamDistrictDSM.Teamid = Convert.ToString(DSM.Rows[i]["Teamid"]);
                        ObjTeamDistrictDSM.Empid = Convert.ToInt32(DSM.Rows[i]["Empid"]);
                        ObjTeamDistrictDSM.DistrictId = Convert.ToString(DSM.Rows[i]["DistrictId"]);
                        ObjTeamDistrictDSM.DistrictName = Convert.ToString(DSM.Rows[i]["DistrictName"]);
                        ObjTeamDistrictDSM.DSM = Convert.ToString(DSM.Rows[i]["DSM"]);
                        ObjTeamDistrictDSM.DSMId = Convert.ToString(DSM.Rows[i]["DSMId"]);
                        ObjTeamDistrictDSM.Allocatedwef = Convert.ToString(DSM.Rows[i]["Allocatedwef"]);
                        ObjTeamDistrictDSM.Deallocatedwef = Convert.ToString(DSM.Rows[i]["Deallocatedwef"]);
                        ObjTeamDistrictDSM.SMComments = Convert.ToString(DSM.Rows[i]["SMComments"]);
                        ObjTeamDistrictDSM.BUHComments = Convert.ToString(DSM.Rows[i]["BUHComments"]);
                        ObjTeamDistrictDSM.BUHName = Convert.ToString(DSM.Rows[i]["BUHName"]);
                        ObjTeamDistrictDSM.RequestCreatedBySMName = Convert.ToString(DSM.Rows[i]["RequestCreatedBySMName"]);
                        ObjTeamDistrictDSM.RequestCreatedOn = Convert.ToString(DSM.Rows[i]["RequestCreatedOn"]);
                        ObjTeamDistrictDSM.ApprovedDisapprovedOn = Convert.ToString(DSM.Rows[i]["ApprovedDisapprovedOn"]);
                        ObjTeamDistrictDSM.ApprovedByBUH = Convert.ToInt32(DSM.Rows[i]["ApprovedByBUH"]);
                        ObjTeamDistrictDSM.ApprovalLevel = Convert.ToInt32(DSM.Rows[i]["ApprovalLevel"]);
                        ObjTeamDistrictDSM.DID = Convert.ToString(DSM.Rows[i]["DID"]);
                        ObjTeamDistrictDSM.Active = Convert.ToString(DSM.Rows[i]["Active"]);
                        ObjTeamDistrictDSM.Status = Convert.ToString(DSM.Rows[i]["Status"]);
                        ObjTeamDistrictDSM.Pending = Convert.ToInt32(DSM.Rows[i]["Pending"]);
                        TeamDistrictDSMList.Add(ObjTeamDistrictDSM);



                    }

                }
                if (TeamRegionDistrictTerritoriesList.Count >= 0 || TeamDistrictDSMList.Count >= 0)
                {

                    return Ok(new { TeamRegionDistrictTerritoriesList, TeamDistrictDSMList });
                }
                else
                {
                    return Ok(new { TeamRegionDistrictTerritoriesList, TeamDistrictDSMList });
                }
            }
            else
            {
                return Ok(new { TeamRegionDistrictTerritoriesList, TeamDistrictDSMList });
            }
        }

        [HttpGet("GetTeamDistrictTerritoriesReplica/{companyId}/{teamId}/{LoginEmpid}/{Approvallevel}/{UserID}/{LoginUserRole}/{SelectedEmpID}")]
        public IActionResult GetTeamDistrictTerritoriesReplica(string companyId, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmpID)
        {
            APIResponse response = new APIResponse();

            DataSet TeamDistrictTerritoryDSM = DistrictManagement.GetTeamDistrictTerritoriesReplica(companyId, teamId, LoginEmpid, Approvallevel, UserID, LoginUserRole, SelectedEmpID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TeamDistrictTerritoriesModel> TeamRegionDistrictTerritoriesList = new List<TeamDistrictTerritoriesModel>();
            List<TeamDistrictDSMModel> TeamDistrictDSMList = new List<TeamDistrictDSMModel>();

            if (TeamDistrictTerritoryDSM.Tables.Count >= 2) // Ensure there are at least two tables
            {
                DataTable Territory = TeamDistrictTerritoryDSM.Tables[0];
                DataTable DSM = TeamDistrictTerritoryDSM.Tables[1];

                if (Territory.Rows.Count > 0)
                {
                    for (int i = 0; i < Territory.Rows.Count; i++)
                    {
                        TeamDistrictTerritoriesModel ObjTeamRegionDistrict = new TeamDistrictTerritoriesModel();
                        ObjTeamRegionDistrict.Compcode = Convert.ToString(Territory.Rows[i]["Compcode"]);
                        ObjTeamRegionDistrict.Teamid = Convert.ToString(Territory.Rows[i]["Teamid"]);
                        ObjTeamRegionDistrict.Empid = Convert.ToInt32(Territory.Rows[i]["Empid"]);
                        ObjTeamRegionDistrict.DistrictId = Convert.ToString(Territory.Rows[i]["DistrictId"]);
                        ObjTeamRegionDistrict.DistrictName = Convert.ToString(Territory.Rows[i]["DistrictName"]);
                        ObjTeamRegionDistrict.Territory = Convert.ToString(Territory.Rows[i]["Territory"]);
                        ObjTeamRegionDistrict.TerritoryID = Convert.ToString(Territory.Rows[i]["TerritoryID"]);
                        ObjTeamRegionDistrict.DistrictAssignedto = Convert.ToString(Territory.Rows[i]["DistrictAssignedto"]);
                        ObjTeamRegionDistrict.ChangeDescriptionSystemGenerated = Convert.ToString(Territory.Rows[i]["ChangeDescriptionSystemGenerated"]);
                        ObjTeamRegionDistrict.SMComments = Convert.ToString(Territory.Rows[i]["SMComments"]);
                        ObjTeamRegionDistrict.BUHComments = Convert.ToString(Territory.Rows[i]["BUHComments"]);
                        ObjTeamRegionDistrict.BUHName = Convert.ToString(Territory.Rows[i]["BUHName"]);
                        ObjTeamRegionDistrict.RequestCreatedBySMName = Convert.ToString(Territory.Rows[i]["RequestCreatedBySMName"]);
                        ObjTeamRegionDistrict.RequestCreatedOn = Convert.ToString(Territory.Rows[i]["RequestCreatedOn"]);
                        ObjTeamRegionDistrict.ApprovedDisapprovedOn = Convert.ToString(Territory.Rows[i]["ApprovedDisapprovedOn"]);
                        ObjTeamRegionDistrict.ApprovedByBUH = Convert.ToInt32(Territory.Rows[i]["ApprovedByBUH"]);
                        ObjTeamRegionDistrict.ApprovalLevel = Convert.ToInt32(Territory.Rows[i]["ApprovalLevel"]);
                        ObjTeamRegionDistrict.Active = Convert.ToString(Territory.Rows[i]["Active"]);
                        ObjTeamRegionDistrict.Status = Convert.ToString(Territory.Rows[i]["Status"]);
                        ObjTeamRegionDistrict.DID = Convert.ToString(Territory.Rows[i]["DID"]);
                        ObjTeamRegionDistrict.Pending = Convert.ToInt32(Territory.Rows[i]["Pending"]);
                        TeamRegionDistrictTerritoriesList.Add(ObjTeamRegionDistrict);

                    }
                }
                if (DSM.Rows.Count > 0)
                {
                    for (int i = 0; i < DSM.Rows.Count; i++)
                    {
                        TeamDistrictDSMModel ObjTeamDistrictDSM = new TeamDistrictDSMModel();
                        ObjTeamDistrictDSM.Compcode = Convert.ToString(DSM.Rows[i]["Compcode"]);
                        ObjTeamDistrictDSM.Teamid = Convert.ToString(DSM.Rows[i]["Teamid"]);
                        ObjTeamDistrictDSM.Empid = Convert.ToInt32(DSM.Rows[i]["Empid"]);
                        ObjTeamDistrictDSM.DistrictId = Convert.ToString(DSM.Rows[i]["DistrictId"]);
                        ObjTeamDistrictDSM.DistrictName = Convert.ToString(DSM.Rows[i]["DistrictName"]);
                        ObjTeamDistrictDSM.DSM = Convert.ToString(DSM.Rows[i]["DSM"]);
                        ObjTeamDistrictDSM.DSMId = Convert.ToString(DSM.Rows[i]["DSMId"]);
                        ObjTeamDistrictDSM.Allocatedwef = Convert.ToString(DSM.Rows[i]["Allocatedwef"]);
                        ObjTeamDistrictDSM.Deallocatedwef = Convert.ToString(DSM.Rows[i]["Deallocatedwef"]);
                        ObjTeamDistrictDSM.SMComments = Convert.ToString(DSM.Rows[i]["SMComments"]);
                        ObjTeamDistrictDSM.BUHComments = Convert.ToString(DSM.Rows[i]["BUHComments"]);
                        ObjTeamDistrictDSM.BUHName = Convert.ToString(DSM.Rows[i]["BUHName"]);
                        ObjTeamDistrictDSM.RequestCreatedBySMName = Convert.ToString(DSM.Rows[i]["RequestCreatedBySMName"]);
                        ObjTeamDistrictDSM.RequestCreatedOn = Convert.ToString(DSM.Rows[i]["RequestCreatedOn"]);
                        ObjTeamDistrictDSM.ApprovedDisapprovedOn = Convert.ToString(DSM.Rows[i]["ApprovedDisapprovedOn"]);
                        ObjTeamDistrictDSM.ApprovedByBUH = Convert.ToInt32(DSM.Rows[i]["ApprovedByBUH"]);
                        ObjTeamDistrictDSM.ApprovalLevel = Convert.ToInt32(DSM.Rows[i]["ApprovalLevel"]);
                        ObjTeamDistrictDSM.DID = Convert.ToString(DSM.Rows[i]["DID"]);
                        ObjTeamDistrictDSM.Active = Convert.ToString(DSM.Rows[i]["Active"]);
                        ObjTeamDistrictDSM.Status = Convert.ToString(DSM.Rows[i]["Status"]);
                        ObjTeamDistrictDSM.Pending = Convert.ToInt32(DSM.Rows[i]["Pending"]);
                        TeamDistrictDSMList.Add(ObjTeamDistrictDSM);



                    }

                }
                if (TeamRegionDistrictTerritoriesList.Count >= 0 || TeamDistrictDSMList.Count >= 0)
                {

                    return Ok(new { TeamRegionDistrictTerritoriesList, TeamDistrictDSMList });
                }
                else
                {
                    return Ok(new { TeamRegionDistrictTerritoriesList, TeamDistrictDSMList });
                }
            }
            else
            {
                return Ok(new { TeamRegionDistrictTerritoriesList, TeamDistrictDSMList });
            }
        }
        [CheckSecurityRights(Constants.DistrictManagementSetupReplica, Rights.View)]
        [HttpGet("GetTeamDistrictRequestCreation/{companyId}/{LoginEmpid}/{LoginUserid}/{LoginUserRole}")]
        public IActionResult GetTeamDistrictRequestCreation(string companyId, int LoginEmpid, string LoginUserid, string LoginUserRole)

        {
            DataTable TeamDistrictSM = DistrictManagement.GetTeamDistrictRequestCreation(companyId, LoginEmpid, LoginUserid, LoginUserRole, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TeamSMModel> TeamSMModelList = new List<TeamSMModel>();

            if (TeamDistrictSM.Rows.Count > 0) // Ensure there are at least two tables
            {
                for (int i = 0; i < TeamDistrictSM.Rows.Count; i++)
                {
                    TeamSMModel TeamSMModelObj = new TeamSMModel();
                    TeamSMModelObj.CompCode = Convert.ToString(TeamDistrictSM.Rows[i]["Compcode"]);
                    TeamSMModelObj.EmpCode = Convert.ToString(TeamDistrictSM.Rows[i]["EmpCode"]);
                    TeamSMModelObj.EmpName = Convert.ToString(TeamDistrictSM.Rows[i]["EmpName"]);
                    TeamSMModelObj.EmpRole = Convert.ToString(TeamDistrictSM.Rows[i]["EmpRole"]);
                    TeamSMModelList.Add(TeamSMModelObj);

                }
                if (TeamSMModelList.Count > 0)
                {
                    return Ok(TeamSMModelList);
                }
                else
                {
                    return NotFound(new APIResponse { StatusCode = 100, Message = "No data found" });
                }
            }
            else
                return Ok(TeamSMModelList);
        }



        [CheckSecurityRights(Constants.DistrictManagementSetup, Rights.View)]
        [HttpGet("GetTeamDistrictSM/{companyId}/{LoginEmpid}/{LoginUserid}/{LoginUserRole}")]
        public IActionResult GetTeamDistrictSM(string companyId, int LoginEmpid, string LoginUserid, string LoginUserRole)

        {
            DataTable TeamDistrictSM = DistrictManagement.GetTeamDistrictSM(companyId, LoginEmpid, LoginUserid, LoginUserRole, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TeamSMModel> TeamSMModelList = new List<TeamSMModel>();

            if (TeamDistrictSM.Rows.Count > 0) // Ensure there are at least two tables
            {
                for (int i = 0; i < TeamDistrictSM.Rows.Count; i++)
                {
                    TeamSMModel TeamSMModelObj = new TeamSMModel();
                    TeamSMModelObj.CompCode = Convert.ToString(TeamDistrictSM.Rows[i]["Compcode"]);
                    TeamSMModelObj.EmpCode = Convert.ToString(TeamDistrictSM.Rows[i]["EmpCode"]);
                    TeamSMModelObj.EmpName = Convert.ToString(TeamDistrictSM.Rows[i]["EmpName"]);
                    TeamSMModelObj.EmpRole = Convert.ToString(TeamDistrictSM.Rows[i]["EmpRole"]);
                    TeamSMModelList.Add(TeamSMModelObj);

                }
                if (TeamSMModelList.Count > 0)
                {
                    return Ok(TeamSMModelList);
                }
                else
                {
                    return NotFound(new APIResponse { StatusCode = 100, Message = "No data found" });
                }
            }
            else
                return Ok(TeamSMModelList);
        }
        [HttpGet("GetTeamDistrictTerritoriesReplica/{companyId}/{teamId}/{DistrictID}/{ApprovalLevel}/{Operation}/{SelectedEmpID}")]
        public IActionResult GetTeamDistrictTerritoriesReplica(string companyId, string teamId, string DistrictID, int ApprovalLevel, string Operation,int SelectedEmpID)
        {
            //string apiKey = HttpContext.Request.Headers["ApiKey"];
            //string Message = "";
            //bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
            //if (!res)
            //{
            //    return Unauthorized("Unauthorized access.");
            //}

            DataTable TeamDistrictTerritories = DistrictManagement.GetTeamDistrictTerritoriesReplica(companyId, teamId, DistrictID, Operation, ApprovalLevel, SelectedEmpID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<DistrictTerritoriesModel> TeamDistrictTerritoriesList = new List<DistrictTerritoriesModel>();
            if (TeamDistrictTerritories.Rows.Count > 0)
            {
                for (int i = 0; i < TeamDistrictTerritories.Rows.Count; i++)
                {
                    DistrictTerritoriesModel ObjDistrictTerritoriesModel = new DistrictTerritoriesModel();
                    ObjDistrictTerritoriesModel.Compcode = Convert.ToString(TeamDistrictTerritories.Rows[i]["Compcode"]);
                    ObjDistrictTerritoriesModel.Teamid = Convert.ToString(TeamDistrictTerritories.Rows[i]["Teamid"]);
                    ObjDistrictTerritoriesModel.Empid = Convert.ToInt32(TeamDistrictTerritories.Rows[i]["Empid"]);
                    ObjDistrictTerritoriesModel.DistrictId = Convert.ToString(TeamDistrictTerritories.Rows[i]["DistrictId"]);
                    ObjDistrictTerritoriesModel.TerritoryID = Convert.ToString(TeamDistrictTerritories.Rows[i]["TerritoryID"]);
                    ObjDistrictTerritoriesModel.Territory = Convert.ToString(TeamDistrictTerritories.Rows[i]["Territory"]);
                    ObjDistrictTerritoriesModel.Allocatedwef = Convert.ToString(TeamDistrictTerritories.Rows[i]["Allocatedwef"]);
                    ObjDistrictTerritoriesModel.Deallocatedwef = Convert.ToString(TeamDistrictTerritories.Rows[i]["Deallocatedwef"]);
                    ObjDistrictTerritoriesModel.DID = Convert.ToInt32(TeamDistrictTerritories.Rows[i]["DID"]);
                    ObjDistrictTerritoriesModel.EntUser = Convert.ToString(TeamDistrictTerritories.Rows[i]["EntUser"]);
                    ObjDistrictTerritoriesModel.EntTerm = Convert.ToString(TeamDistrictTerritories.Rows[i]["EntTerm"]);
                    ObjDistrictTerritoriesModel.Active = Convert.ToBoolean(TeamDistrictTerritories.Rows[i]["Active"]);
                    ObjDistrictTerritoriesModel.Operation = Convert.ToString(TeamDistrictTerritories.Rows[i]["Operation"]);
                    ObjDistrictTerritoriesModel.AllStatus = Convert.ToString(TeamDistrictTerritories.Rows[i]["AllStatus"]);
                    ObjDistrictTerritoriesModel.AllTerritoryID = Convert.ToString(TeamDistrictTerritories.Rows[i]["AllTerritoryID"]);
                    ObjDistrictTerritoriesModel.AllDID = Convert.ToString(TeamDistrictTerritories.Rows[i]["AllDID"]);
                    ObjDistrictTerritoriesModel.AllTerritory = Convert.ToString(TeamDistrictTerritories.Rows[i]["AllTerritory"]);
                    ObjDistrictTerritoriesModel.LastSavedby = Convert.ToString(TeamDistrictTerritories.Rows[i]["LastSavedby"]);
                    ObjDistrictTerritoriesModel.LastSavedon = Convert.ToString(TeamDistrictTerritories.Rows[i]["LastSavedon"]);
                    ObjDistrictTerritoriesModel.ChangeDescriptionSystemGenerated = Convert.ToString(TeamDistrictTerritories.Rows[i]["ChangeDescriptionSystemGenerated"]);
                    ObjDistrictTerritoriesModel.Status = Convert.ToString(TeamDistrictTerritories.Rows[i]["Status"]);
                    ObjDistrictTerritoriesModel.Comments = Convert.ToString(TeamDistrictTerritories.Rows[i]["Comments"]);
                    ObjDistrictTerritoriesModel.RequestCreatedByEmpName = Convert.ToString(TeamDistrictTerritories.Rows[i]["RequestCreatedByEmpName"]);
                    ObjDistrictTerritoriesModel.RequestCreatedOn = Convert.ToString(TeamDistrictTerritories.Rows[i]["RequestCreatedOn"]);
                    ObjDistrictTerritoriesModel.RequestCreatedByUser = Convert.ToString(TeamDistrictTerritories.Rows[i]["RequestCreatedByUser"]);
                    ObjDistrictTerritoriesModel.RequestCreatedByUserCode = Convert.ToString(TeamDistrictTerritories.Rows[i]["RequestCreatedByUserCode"]);
                    ObjDistrictTerritoriesModel.RequestCreatedByUserEmpID = Convert.ToString(TeamDistrictTerritories.Rows[i]["RequestCreatedByUserEmpID"]);
                    ObjDistrictTerritoriesModel.RequestCreatedByTerm = Convert.ToString(TeamDistrictTerritories.Rows[i]["RequestCreatedByTerm"]);
                    ObjDistrictTerritoriesModel.RequestCreatedByTermIP = Convert.ToString(TeamDistrictTerritories.Rows[i]["RequestCreatedByTermIP"]);
                    ObjDistrictTerritoriesModel.ApprovedByBUH = Convert.ToInt32(TeamDistrictTerritories.Rows[i]["ApprovedByBUH"]);
                    ObjDistrictTerritoriesModel.ApprovedByEmpName = Convert.ToString(TeamDistrictTerritories.Rows[i]["ApprovedByEmpName"]);
                    ObjDistrictTerritoriesModel.ApprovalComments = Convert.ToString(TeamDistrictTerritories.Rows[i]["ApprovalComments"]);
                    ObjDistrictTerritoriesModel.Approvedon = Convert.ToString(TeamDistrictTerritories.Rows[i]["Approvedon"]);
                    ObjDistrictTerritoriesModel.ApprovedByUser = Convert.ToString(TeamDistrictTerritories.Rows[i]["ApprovedByUser"]);
                    ObjDistrictTerritoriesModel.ApprovedByUserCode = Convert.ToString(TeamDistrictTerritories.Rows[i]["ApprovedByUserCode"]);
                    ObjDistrictTerritoriesModel.ApprovedByTerm = Convert.ToString(TeamDistrictTerritories.Rows[i]["ApprovedByTerm"]);
                    ObjDistrictTerritoriesModel.ApprovedByTermIP = Convert.ToString(TeamDistrictTerritories.Rows[i]["ApprovedByTermIP"]);
                    ObjDistrictTerritoriesModel.LastSavedDate = Convert.ToString(TeamDistrictTerritories.Rows[i]["LastSavedDate"]);


                    TeamDistrictTerritoriesList.Add(ObjDistrictTerritoriesModel);

                }
                if (TeamDistrictTerritoriesList.Count > 0)

                    return Ok(TeamDistrictTerritoriesList);

                else
                {
                    return Ok(TeamDistrictTerritoriesList);
                }

            }
            else
                return Ok(TeamDistrictTerritoriesList);


        }



        [HttpGet("GetTeamDistrictTerritories/{companyId}/{teamId}/{DistrictID}/{ApprovalLevel}/{Operation}/{SelectedEmpID}")]
        public IActionResult GetTeamDistrictTerritories(string companyId, string teamId, string DistrictID, int ApprovalLevel, string Operation,int SelectedEmpID)
        {
            //string apiKey = HttpContext.Request.Headers["ApiKey"];
            //string Message = "";
            //bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
            //if (!res)
            //{
            //    return Unauthorized("Unauthorized access.");
            //}

            DataTable TeamDistrictTerritories = DistrictManagement.GetTeamDistrictTerritories(companyId, teamId, DistrictID, Operation, ApprovalLevel, SelectedEmpID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<DistrictTerritoriesModel> TeamDistrictTerritoriesList = new List<DistrictTerritoriesModel>();
            if (TeamDistrictTerritories.Rows.Count > 0)
            {
                for (int i = 0; i < TeamDistrictTerritories.Rows.Count; i++)
                {
                    DistrictTerritoriesModel ObjDistrictTerritoriesModel = new DistrictTerritoriesModel();
                    ObjDistrictTerritoriesModel.Compcode = Convert.ToString(TeamDistrictTerritories.Rows[i]["Compcode"]);
                    ObjDistrictTerritoriesModel.Teamid = Convert.ToString(TeamDistrictTerritories.Rows[i]["Teamid"]);
                    ObjDistrictTerritoriesModel.Empid = Convert.ToInt32(TeamDistrictTerritories.Rows[i]["Empid"]);
                    ObjDistrictTerritoriesModel.DistrictId = Convert.ToString(TeamDistrictTerritories.Rows[i]["DistrictId"]);
                    ObjDistrictTerritoriesModel.TerritoryID = Convert.ToString(TeamDistrictTerritories.Rows[i]["TerritoryID"]);
                    ObjDistrictTerritoriesModel.Territory = Convert.ToString(TeamDistrictTerritories.Rows[i]["Territory"]);
                    ObjDistrictTerritoriesModel.Allocatedwef = Convert.ToString(TeamDistrictTerritories.Rows[i]["Allocatedwef"]);
                    ObjDistrictTerritoriesModel.Deallocatedwef = Convert.ToString(TeamDistrictTerritories.Rows[i]["Deallocatedwef"]);
                    ObjDistrictTerritoriesModel.DID = Convert.ToInt32(TeamDistrictTerritories.Rows[i]["DID"]);
                    ObjDistrictTerritoriesModel.EntUser = Convert.ToString(TeamDistrictTerritories.Rows[i]["EntUser"]);
                    ObjDistrictTerritoriesModel.EntTerm = Convert.ToString(TeamDistrictTerritories.Rows[i]["EntTerm"]);
                    ObjDistrictTerritoriesModel.Active = Convert.ToBoolean(TeamDistrictTerritories.Rows[i]["Active"]);
                    ObjDistrictTerritoriesModel.Operation = Convert.ToString(TeamDistrictTerritories.Rows[i]["Operation"]);
                    ObjDistrictTerritoriesModel.AllStatus = Convert.ToString(TeamDistrictTerritories.Rows[i]["AllStatus"]);
                    ObjDistrictTerritoriesModel.AllTerritoryID = Convert.ToString(TeamDistrictTerritories.Rows[i]["AllTerritoryID"]);
                    ObjDistrictTerritoriesModel.AllDID = Convert.ToString(TeamDistrictTerritories.Rows[i]["AllDID"]);
                    ObjDistrictTerritoriesModel.AllTerritory = Convert.ToString(TeamDistrictTerritories.Rows[i]["AllTerritory"]);
                    ObjDistrictTerritoriesModel.LastSavedby = Convert.ToString(TeamDistrictTerritories.Rows[i]["LastSavedby"]);
                    ObjDistrictTerritoriesModel.LastSavedon = Convert.ToString(TeamDistrictTerritories.Rows[i]["LastSavedon"]);
                    ObjDistrictTerritoriesModel.ChangeDescriptionSystemGenerated = Convert.ToString(TeamDistrictTerritories.Rows[i]["ChangeDescriptionSystemGenerated"]);
                    ObjDistrictTerritoriesModel.Status = Convert.ToString(TeamDistrictTerritories.Rows[i]["Status"]);
                    ObjDistrictTerritoriesModel.Comments = Convert.ToString(TeamDistrictTerritories.Rows[i]["Comments"]);
                    ObjDistrictTerritoriesModel.RequestCreatedByEmpName = Convert.ToString(TeamDistrictTerritories.Rows[i]["RequestCreatedByEmpName"]);
                    ObjDistrictTerritoriesModel.RequestCreatedOn = Convert.ToString(TeamDistrictTerritories.Rows[i]["RequestCreatedOn"]);
                    ObjDistrictTerritoriesModel.RequestCreatedByUser = Convert.ToString(TeamDistrictTerritories.Rows[i]["RequestCreatedByUser"]);
                    ObjDistrictTerritoriesModel.RequestCreatedByUserCode = Convert.ToString(TeamDistrictTerritories.Rows[i]["RequestCreatedByUserCode"]);
                    ObjDistrictTerritoriesModel.RequestCreatedByUserEmpID = Convert.ToString(TeamDistrictTerritories.Rows[i]["RequestCreatedByUserEmpID"]);
                    ObjDistrictTerritoriesModel.RequestCreatedByTerm = Convert.ToString(TeamDistrictTerritories.Rows[i]["RequestCreatedByTerm"]);
                    ObjDistrictTerritoriesModel.RequestCreatedByTermIP = Convert.ToString(TeamDistrictTerritories.Rows[i]["RequestCreatedByTermIP"]);
                    ObjDistrictTerritoriesModel.ApprovedByBUH = Convert.ToInt32(TeamDistrictTerritories.Rows[i]["ApprovedByBUH"]);
                    ObjDistrictTerritoriesModel.ApprovedByEmpName = Convert.ToString(TeamDistrictTerritories.Rows[i]["ApprovedByEmpName"]);
                    ObjDistrictTerritoriesModel.ApprovalComments = Convert.ToString(TeamDistrictTerritories.Rows[i]["ApprovalComments"]);
                    ObjDistrictTerritoriesModel.Approvedon = Convert.ToString(TeamDistrictTerritories.Rows[i]["Approvedon"]);
                    ObjDistrictTerritoriesModel.ApprovedByUser = Convert.ToString(TeamDistrictTerritories.Rows[i]["ApprovedByUser"]);
                    ObjDistrictTerritoriesModel.ApprovedByUserCode = Convert.ToString(TeamDistrictTerritories.Rows[i]["ApprovedByUserCode"]);
                    ObjDistrictTerritoriesModel.ApprovedByTerm = Convert.ToString(TeamDistrictTerritories.Rows[i]["ApprovedByTerm"]);
                    ObjDistrictTerritoriesModel.ApprovedByTermIP = Convert.ToString(TeamDistrictTerritories.Rows[i]["ApprovedByTermIP"]);
                    ObjDistrictTerritoriesModel.LastSavedDate = Convert.ToString(TeamDistrictTerritories.Rows[i]["LastSavedDate"]);


                    TeamDistrictTerritoriesList.Add(ObjDistrictTerritoriesModel);

                }
                if (TeamDistrictTerritoriesList.Count > 0)

                    return Ok(TeamDistrictTerritoriesList);

                else
                {
                    return Ok(TeamDistrictTerritoriesList);
                }

            }
            else
                return Ok(TeamDistrictTerritoriesList);


        }

        [HttpGet("GetTeamDistrictDSMReplica/{companyId}/{teamId}/{DistrictID}/{ApprovalLevel}/{Operation}/{SelectedEmpID}")]
        public IActionResult GetTeamDistrictDSMReplica(string companyId, string teamId, string DistrictID, int ApprovalLevel, string Operation,int SelectedEmpID)
        {
            DataTable TeamTerritoryDSM = DistrictManagement.GetTeamDistrictDSMReplica(companyId, teamId, DistrictID, Operation, ApprovalLevel, SelectedEmpID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<DistrictTerritoriesDSMModel> TeamTerritoryDSMsList = new List<DistrictTerritoriesDSMModel>();
            if (TeamTerritoryDSM.Rows.Count > 0)
            {
                for (int i = 0; i < TeamTerritoryDSM.Rows.Count; i++)
                {
                    DistrictTerritoriesDSMModel ObjTeamRegionDSMs = new DistrictTerritoriesDSMModel();

                    ObjTeamRegionDSMs.Compcode = Convert.ToString(TeamTerritoryDSM.Rows[i]["Compcode"]);
                    ObjTeamRegionDSMs.Teamid = Convert.ToString(TeamTerritoryDSM.Rows[i]["Teamid"]);
                    ObjTeamRegionDSMs.Empid = Convert.ToInt32(TeamTerritoryDSM.Rows[i]["Empid"]);
                    ObjTeamRegionDSMs.DistrictId = Convert.ToString(TeamTerritoryDSM.Rows[i]["DistrictId"]);
                    ObjTeamRegionDSMs.DSMEmpCode = Convert.ToString(TeamTerritoryDSM.Rows[i]["DSMEmpCode"]);
                    ObjTeamRegionDSMs.DSMEmpName = Convert.ToString(TeamTerritoryDSM.Rows[i]["DSMEmpName"]);
                    ObjTeamRegionDSMs.Allocatedwef = Convert.ToString(TeamTerritoryDSM.Rows[i]["Allocatedwef"]);
                    ObjTeamRegionDSMs.Deallocatedwef = Convert.ToString(TeamTerritoryDSM.Rows[i]["Deallocatedwef"]);
                    ObjTeamRegionDSMs.EntUser = Convert.ToString(TeamTerritoryDSM.Rows[i]["EntUser"]);
                    ObjTeamRegionDSMs.EntdateTime = Convert.ToString(TeamTerritoryDSM.Rows[i]["EntdateTime"]);
                    ObjTeamRegionDSMs.DSMComments = Convert.ToString(TeamTerritoryDSM.Rows[i]["DSMComments"]);
                    ObjTeamRegionDSMs.DID = Convert.ToInt32(TeamTerritoryDSM.Rows[i]["DID"]);

                    ObjTeamRegionDSMs.EntUser = Convert.ToString(TeamTerritoryDSM.Rows[i]["EntUser"]);
                    ObjTeamRegionDSMs.EntTerm = Convert.ToString(TeamTerritoryDSM.Rows[i]["EntTerm"]);
                    ObjTeamRegionDSMs.Active = Convert.ToBoolean(TeamTerritoryDSM.Rows[i]["Active"]);
                    ObjTeamRegionDSMs.Operation = Convert.ToString(TeamTerritoryDSM.Rows[i]["Operation"]);
                    ObjTeamRegionDSMs.AllDSMID = Convert.ToString(TeamTerritoryDSM.Rows[i]["AllDSMID"]);
                    ObjTeamRegionDSMs.AllDID = Convert.ToString(TeamTerritoryDSM.Rows[i]["AllDID"]);
                    ObjTeamRegionDSMs.ApprovedByBUH = Convert.ToInt32(TeamTerritoryDSM.Rows[i]["ApprovedByBUH"]);
                    ObjTeamRegionDSMs.AllDSM = Convert.ToString(TeamTerritoryDSM.Rows[i]["AllDSM"]);
                    ObjTeamRegionDSMs.LastSavedby = Convert.ToString(TeamTerritoryDSM.Rows[i]["LastSavedby"]);
                    ObjTeamRegionDSMs.LastSavedon = Convert.ToString(TeamTerritoryDSM.Rows[i]["LastSavedon"]);
                    ObjTeamRegionDSMs.LastSavedDate = Convert.ToString(TeamTerritoryDSM.Rows[i]["LastSavedDate"]);
                    ObjTeamRegionDSMs.Status = Convert.ToString(TeamTerritoryDSM.Rows[i]["Status"]);
                    ObjTeamRegionDSMs.Allallocatedwef = Convert.ToString(TeamTerritoryDSM.Rows[i]["Allallocatedwef"]);
                    ObjTeamRegionDSMs.Alldeallocatedwef = Convert.ToString(TeamTerritoryDSM.Rows[i]["Alldeallocatedwef"]);
                    ObjTeamRegionDSMs.AllStatus = Convert.ToString(TeamTerritoryDSM.Rows[i]["AllStatus"]);
                    ObjTeamRegionDSMs.Comments = Convert.ToString(TeamTerritoryDSM.Rows[i]["Comments"]);
                    ObjTeamRegionDSMs.RequestCreatedByEmpName = Convert.ToString(TeamTerritoryDSM.Rows[i]["RequestCreatedByEmpName"]);
                    ObjTeamRegionDSMs.RequestCreatedOn = Convert.ToString(TeamTerritoryDSM.Rows[i]["RequestCreatedOn"]);
                    ObjTeamRegionDSMs.RequestCreatedByUser = Convert.ToString(TeamTerritoryDSM.Rows[i]["RequestCreatedByUser"]);
                    ObjTeamRegionDSMs.RequestCreatedByUserCode = Convert.ToString(TeamTerritoryDSM.Rows[i]["RequestCreatedByUserCode"]);
                    ObjTeamRegionDSMs.RequestCreatedByUserEmpID = Convert.ToString(TeamTerritoryDSM.Rows[i]["RequestCreatedByUserEmpID"]);
                    ObjTeamRegionDSMs.RequestCreatedByTerm = Convert.ToString(TeamTerritoryDSM.Rows[i]["RequestCreatedByTerm"]);
                    ObjTeamRegionDSMs.RequestCreatedByTermIP = Convert.ToString(TeamTerritoryDSM.Rows[i]["RequestCreatedByTermIP"]);
                    ObjTeamRegionDSMs.ApprovedByEmpName = Convert.ToString(TeamTerritoryDSM.Rows[i]["ApprovedByEmpName"]);
                    ObjTeamRegionDSMs.ApprovalComments = Convert.ToString(TeamTerritoryDSM.Rows[i]["ApprovalComments"]);
                    ObjTeamRegionDSMs.Approvedon = Convert.ToString(TeamTerritoryDSM.Rows[i]["Approvedon"]);
                    ObjTeamRegionDSMs.ApprovedByUser = Convert.ToString(TeamTerritoryDSM.Rows[i]["ApprovedByUser"]);
                    ObjTeamRegionDSMs.ApprovedByUserCode = Convert.ToString(TeamTerritoryDSM.Rows[i]["ApprovedByUserCode"]);
                    ObjTeamRegionDSMs.ApprovedByUserCode = Convert.ToString(TeamTerritoryDSM.Rows[i]["ApprovedByUserCode"]);
                    ObjTeamRegionDSMs.ApprovedByTerm = Convert.ToString(TeamTerritoryDSM.Rows[i]["ApprovedByTerm"]);
                    ObjTeamRegionDSMs.ApprovedByTermIP = Convert.ToString(TeamTerritoryDSM.Rows[i]["ApprovedByTermIP"]);
                    TeamTerritoryDSMsList.Add(ObjTeamRegionDSMs);

                }
                if (TeamTerritoryDSMsList.Count > 0)

                    return Ok(TeamTerritoryDSMsList);

                else
                {
                    return Ok(TeamTerritoryDSMsList);
                }

            }
            else
                return Ok(TeamTerritoryDSMsList);


        }


        [HttpGet("GetTeamDistrictDSM/{companyId}/{teamId}/{DistrictID}/{ApprovalLevel}/{Operation}/{SelectedEmpID}")]
        public IActionResult GetTeamDistrictDSM(string companyId, string teamId, string DistrictID, int ApprovalLevel, string Operation,int SelectedEmpID)
        {
            DataTable TeamTerritoryDSM = DistrictManagement.GetTeamDistrictDSM(companyId, teamId, DistrictID, Operation, ApprovalLevel, SelectedEmpID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<DistrictTerritoriesDSMModel> TeamTerritoryDSMsList = new List<DistrictTerritoriesDSMModel>();
            if (TeamTerritoryDSM.Rows.Count > 0)
            {
                for (int i = 0; i < TeamTerritoryDSM.Rows.Count; i++)
                {
                    DistrictTerritoriesDSMModel ObjTeamRegionDSMs = new DistrictTerritoriesDSMModel();

                    ObjTeamRegionDSMs.Compcode = Convert.ToString(TeamTerritoryDSM.Rows[i]["Compcode"]);
                    ObjTeamRegionDSMs.Teamid = Convert.ToString(TeamTerritoryDSM.Rows[i]["Teamid"]);
                    ObjTeamRegionDSMs.Empid = Convert.ToInt32(TeamTerritoryDSM.Rows[i]["Empid"]);
                    ObjTeamRegionDSMs.DistrictId = Convert.ToString(TeamTerritoryDSM.Rows[i]["DistrictId"]);
                    ObjTeamRegionDSMs.DSMEmpCode = Convert.ToString(TeamTerritoryDSM.Rows[i]["DSMEmpCode"]);
                    ObjTeamRegionDSMs.DSMEmpName = Convert.ToString(TeamTerritoryDSM.Rows[i]["DSMEmpName"]);
                    ObjTeamRegionDSMs.Allocatedwef = Convert.ToString(TeamTerritoryDSM.Rows[i]["Allocatedwef"]);
                    ObjTeamRegionDSMs.Deallocatedwef = Convert.ToString(TeamTerritoryDSM.Rows[i]["Deallocatedwef"]);
                    ObjTeamRegionDSMs.EntUser = Convert.ToString(TeamTerritoryDSM.Rows[i]["EntUser"]);
                    ObjTeamRegionDSMs.EntdateTime = Convert.ToString(TeamTerritoryDSM.Rows[i]["EntdateTime"]);
                    ObjTeamRegionDSMs.DSMComments = Convert.ToString(TeamTerritoryDSM.Rows[i]["DSMComments"]);
                    ObjTeamRegionDSMs.DID = Convert.ToInt32(TeamTerritoryDSM.Rows[i]["DID"]);

                    ObjTeamRegionDSMs.EntUser = Convert.ToString(TeamTerritoryDSM.Rows[i]["EntUser"]);
                    ObjTeamRegionDSMs.EntTerm = Convert.ToString(TeamTerritoryDSM.Rows[i]["EntTerm"]);
                    ObjTeamRegionDSMs.Active = Convert.ToBoolean(TeamTerritoryDSM.Rows[i]["Active"]);
                    ObjTeamRegionDSMs.Operation = Convert.ToString(TeamTerritoryDSM.Rows[i]["Operation"]);
                    ObjTeamRegionDSMs.AllDSMID = Convert.ToString(TeamTerritoryDSM.Rows[i]["AllDSMID"]);
                    ObjTeamRegionDSMs.AllDID = Convert.ToString(TeamTerritoryDSM.Rows[i]["AllDID"]);
                    ObjTeamRegionDSMs.ApprovedByBUH = Convert.ToInt32(TeamTerritoryDSM.Rows[i]["ApprovedByBUH"]);
                    ObjTeamRegionDSMs.AllDSM = Convert.ToString(TeamTerritoryDSM.Rows[i]["AllDSM"]);
                    ObjTeamRegionDSMs.LastSavedby = Convert.ToString(TeamTerritoryDSM.Rows[i]["LastSavedby"]);
                    ObjTeamRegionDSMs.LastSavedon = Convert.ToString(TeamTerritoryDSM.Rows[i]["LastSavedon"]);
                    ObjTeamRegionDSMs.LastSavedDate = Convert.ToString(TeamTerritoryDSM.Rows[i]["LastSavedDate"]);
                    ObjTeamRegionDSMs.Status = Convert.ToString(TeamTerritoryDSM.Rows[i]["Status"]);
                    ObjTeamRegionDSMs.Allallocatedwef = Convert.ToString(TeamTerritoryDSM.Rows[i]["Allallocatedwef"]);
                    ObjTeamRegionDSMs.Alldeallocatedwef = Convert.ToString(TeamTerritoryDSM.Rows[i]["Alldeallocatedwef"]);
                    ObjTeamRegionDSMs.AllStatus = Convert.ToString(TeamTerritoryDSM.Rows[i]["AllStatus"]);
                    ObjTeamRegionDSMs.Comments = Convert.ToString(TeamTerritoryDSM.Rows[i]["Comments"]);
                    ObjTeamRegionDSMs.RequestCreatedByEmpName = Convert.ToString(TeamTerritoryDSM.Rows[i]["RequestCreatedByEmpName"]);
                    ObjTeamRegionDSMs.RequestCreatedOn = Convert.ToString(TeamTerritoryDSM.Rows[i]["RequestCreatedOn"]);
                    ObjTeamRegionDSMs.RequestCreatedByUser = Convert.ToString(TeamTerritoryDSM.Rows[i]["RequestCreatedByUser"]);
                    ObjTeamRegionDSMs.RequestCreatedByUserCode = Convert.ToString(TeamTerritoryDSM.Rows[i]["RequestCreatedByUserCode"]);
                    ObjTeamRegionDSMs.RequestCreatedByUserEmpID = Convert.ToString(TeamTerritoryDSM.Rows[i]["RequestCreatedByUserEmpID"]);
                    ObjTeamRegionDSMs.RequestCreatedByTerm = Convert.ToString(TeamTerritoryDSM.Rows[i]["RequestCreatedByTerm"]);
                    ObjTeamRegionDSMs.RequestCreatedByTermIP = Convert.ToString(TeamTerritoryDSM.Rows[i]["RequestCreatedByTermIP"]);
                    ObjTeamRegionDSMs.ApprovedByEmpName = Convert.ToString(TeamTerritoryDSM.Rows[i]["ApprovedByEmpName"]);
                    ObjTeamRegionDSMs.ApprovalComments = Convert.ToString(TeamTerritoryDSM.Rows[i]["ApprovalComments"]);
                    ObjTeamRegionDSMs.Approvedon = Convert.ToString(TeamTerritoryDSM.Rows[i]["Approvedon"]);
                    ObjTeamRegionDSMs.ApprovedByUser = Convert.ToString(TeamTerritoryDSM.Rows[i]["ApprovedByUser"]);
                    ObjTeamRegionDSMs.ApprovedByUserCode = Convert.ToString(TeamTerritoryDSM.Rows[i]["ApprovedByUserCode"]);
                    ObjTeamRegionDSMs.ApprovedByUserCode = Convert.ToString(TeamTerritoryDSM.Rows[i]["ApprovedByUserCode"]);
                    ObjTeamRegionDSMs.ApprovedByTerm = Convert.ToString(TeamTerritoryDSM.Rows[i]["ApprovedByTerm"]);
                    ObjTeamRegionDSMs.ApprovedByTermIP = Convert.ToString(TeamTerritoryDSM.Rows[i]["ApprovedByTermIP"]);
                    TeamTerritoryDSMsList.Add(ObjTeamRegionDSMs);

                }
                if (TeamTerritoryDSMsList.Count > 0)

                    return Ok(TeamTerritoryDSMsList);

                else
                {
                    return Ok(TeamTerritoryDSMsList);
                }

            }
            else
                return Ok(TeamTerritoryDSMsList);


        }
        [HttpPost("UpdateApprovalStatusDistrictTerritoryReplica")]
        public IActionResult UpdateApprovalStatusDistrictTerritoryReplica([FromBody] List<TeamDistrictTerritoriesModel> TeamDistrictTerritories, string Text,int Empid)

        {
            APIResponse response = new APIResponse();
            string Message = "";
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            if (TeamDistrictTerritories == null || TeamDistrictTerritories.Count == 0)
            {
                return BadRequest("No data received.");
            }
            List<TeamDistrictTerritoriesModel> filteredList = null;
            if (Text == "SUBMIT CHANGES FOR APPROVAL" || Text == "SUBMIT CHANGES AND APPROVED")
            {
                filteredList = TeamDistrictTerritories.Where(item => item.Status == "" && item.Territory != "" && item.ApprovedByBUH == 0).ToList();
            }
            else if (Text == "APPROVE")
            {
                filteredList = TeamDistrictTerritories.Where(item => item.Status == "P" && item.Territory != "" && (item.ApprovedByBUH == 2 || item.ApprovedByBUH == 3)).ToList();
            }
            else
            {
                response.Message = "Invalid User";
                response.IsValid = false;
                return Ok("Failed");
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
            //  UserRole = "BUH";
            EntUserEmpName = Utilities.GetUserEmpName(Prefix);
            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("Teamid", typeof(string));
            dataTable.Columns.Add("Empid", typeof(string));

            dataTable.Columns.Add("DistrictId", typeof(string));
            dataTable.Columns.Add("DistrictName", typeof(string));
            dataTable.Columns.Add("Territory", typeof(string));
            dataTable.Columns.Add("TerritoryID", typeof(string));
            dataTable.Columns.Add("DistrictAssignedto", typeof(string));
            dataTable.Columns.Add("ChangeDescriptionSystemGenerated", typeof(string));
            dataTable.Columns.Add("SMComments", typeof(string));
            dataTable.Columns.Add("RequestCreatedBySMName", typeof(string));
            dataTable.Columns.Add("RequestCreatedOn", typeof(string));
            dataTable.Columns.Add("DID", typeof(string));
            dataTable.Columns.Add("ApprovedByBUH", typeof(int));
            dataTable.Columns.Add("ApprovedDisapprovedOn", typeof(string));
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
                row["Empid"] = Empid;
                row["DistrictId"] = TeamDistrictTerritory.DistrictId;
                row["Territory"] = TeamDistrictTerritory.Territory;
                row["TerritoryID"] = TeamDistrictTerritory.TerritoryID;
                row["DistrictName"] = TeamDistrictTerritory.DistrictName;
                row["DistrictAssignedto"] = TeamDistrictTerritory.DistrictAssignedto;
                row["ChangeDescriptionSystemGenerated"] = TeamDistrictTerritory.ChangeDescriptionSystemGenerated;
                row["SMComments"] = TeamDistrictTerritory.SMComments;
                row["RequestCreatedBySMName"] = TeamDistrictTerritory.RequestCreatedBySMName;
                row["RequestCreatedOn"] = TeamDistrictTerritory.RequestCreatedOn;
                row["DID"] = TeamDistrictTerritory.DID;
                row["ApprovedByBUH"] = TeamDistrictTerritory.ApprovedByBUH;
                row["ApprovedDisapprovedOn"] = TeamDistrictTerritory.ApprovedDisapprovedOn;
                row["BUHComments"] = TeamDistrictTerritory.BUHComments;
                row["BUHName"] = TeamDistrictTerritory.BUHName;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["EntUserEmpID"] = EntUserEmpID;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["UserRole"] = UserRole;
                row["EntUserEmpName"] = EntUserEmpName + " (" + UserRole + ")";
                row["Approvallevel"] = Convert.ToInt16(TeamDistrictTerritory.ApprovalLevel);
                dataTable.Rows.Add(row);

            }
            if (DistrictManagement.UpdateApprovalStatusDistrictTerritoryReplica(dataTable, Text, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))

            {
                response.IsValid = true;
                response.Message = "SuccessFul";
                return Ok(response);
            }
            else
            {
                response.IsValid = false;
                return Ok("Failed");
            }


        }



        [HttpPost("UpdateApprovalStatusDistrictTerritory")]
        public IActionResult UpdateApprovalStatusDistrictTerritory([FromBody] List<TeamDistrictTerritoriesModel> TeamDistrictTerritories, string Text)

        {
            APIResponse response = new APIResponse();
            string Message = "";
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            if (TeamDistrictTerritories == null || TeamDistrictTerritories.Count == 0)
            {
                return BadRequest("No data received.");
            }
            List<TeamDistrictTerritoriesModel> filteredList = null;
            if (Text == "SUBMIT CHANGES FOR APPROVAL")
            {
                filteredList = TeamDistrictTerritories.Where(item => item.Status == "" && item.Territory != "" && item.ApprovedByBUH == 0).ToList();
            }
            else if (Text == "APPROVE")
            {
                filteredList = TeamDistrictTerritories.Where(item => item.Status == "P" && item.Territory != "" && (item.ApprovedByBUH == 2 || item.ApprovedByBUH == 3)).ToList();
            }
            else
            {
                response.Message = "Invalid User";
                response.IsValid = false;
                return Ok("Failed");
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
            //  UserRole = "BUH";
            EntUserEmpName = Utilities.GetUserEmpName(Prefix);
            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("Teamid", typeof(string));
            dataTable.Columns.Add("Empid", typeof(string));
            
            dataTable.Columns.Add("DistrictId", typeof(string));
            dataTable.Columns.Add("DistrictName", typeof(string));
            dataTable.Columns.Add("Territory", typeof(string));
            dataTable.Columns.Add("TerritoryID", typeof(string));
            dataTable.Columns.Add("DistrictAssignedto", typeof(string));
            dataTable.Columns.Add("ChangeDescriptionSystemGenerated", typeof(string));
            dataTable.Columns.Add("SMComments", typeof(string));
            dataTable.Columns.Add("RequestCreatedBySMName", typeof(string));
            dataTable.Columns.Add("RequestCreatedOn", typeof(string));
            dataTable.Columns.Add("DID", typeof(string));
            dataTable.Columns.Add("ApprovedByBUH", typeof(int));
            dataTable.Columns.Add("ApprovedDisapprovedOn", typeof(string));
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
                row["DistrictId"] = TeamDistrictTerritory.DistrictId;
                row["Territory"] = TeamDistrictTerritory.Territory;
                row["TerritoryID"] = TeamDistrictTerritory.TerritoryID;
                row["DistrictName"] = TeamDistrictTerritory.DistrictName;
                row["DistrictAssignedto"] = TeamDistrictTerritory.DistrictAssignedto;
                row["ChangeDescriptionSystemGenerated"] = TeamDistrictTerritory.ChangeDescriptionSystemGenerated;
                row["SMComments"] = TeamDistrictTerritory.SMComments;
                row["RequestCreatedBySMName"] = TeamDistrictTerritory.RequestCreatedBySMName;
                row["RequestCreatedOn"] = TeamDistrictTerritory.RequestCreatedOn;
                row["DID"] = TeamDistrictTerritory.DID;
                row["ApprovedByBUH"] = TeamDistrictTerritory.ApprovedByBUH;
                row["ApprovedDisapprovedOn"] = TeamDistrictTerritory.ApprovedDisapprovedOn;
                row["BUHComments"] = TeamDistrictTerritory.BUHComments;
                row["BUHName"] = TeamDistrictTerritory.BUHName;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["EntUserEmpID"] = EntUserEmpID;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["UserRole"] = UserRole;
                row["EntUserEmpName"] = EntUserEmpName + " (" + UserRole + ")";
                row["Approvallevel"] = Convert.ToInt16(TeamDistrictTerritory.ApprovalLevel);
                dataTable.Rows.Add(row);

            }
            if (DistrictManagement.UpdateApprovalStatusDistrictTerritory(dataTable, Text, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))

            {
                response.IsValid = true;
                response.Message = "SuccessFul";
                return Ok(response);
            }
            else
            {
                response.IsValid = false;
                return Ok("Failed");
            }


        }
        [HttpPost("UpdateApprovalStatusDistrictDSMReplica")]
        public IActionResult UpdateApprovalStatusDistrictDSMReplica([FromBody] List<TeamDistrictDSMModel> TeamDistrictDSMs, string Text, int Empid)

        {
            APIResponse response = new APIResponse();
            string Message = "";
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            if (TeamDistrictDSMs == null || TeamDistrictDSMs.Count == 0)
            {
                return BadRequest("No data received.");
            }

            List<TeamDistrictDSMModel> filteredDSMList = null;
            if (Text == "SUBMIT CHANGES FOR APPROVAL" || Text == "SUBMIT CHANGES AND APPROVED")
            {
                filteredDSMList = TeamDistrictDSMs.Where(item => item.Status == "" && item.DSM != "" && item.ApprovedByBUH == 0).ToList();
            }
            else if (Text == "APPROVE")
            {
                filteredDSMList = TeamDistrictDSMs.Where(item => item.Status == "P" && item.DSM != "" && (item.ApprovedByBUH == 2 || item.ApprovedByBUH == 3)).ToList();
            }
            else
            {
                response.Message = "Invalid User";
                response.IsValid = false;
                return Ok("Failed");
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
            // UserRole = "SM";


            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("Teamid", typeof(string));
            dataTable.Columns.Add("Empid", typeof(int));
            dataTable.Columns.Add("DistrictId", typeof(string));
            dataTable.Columns.Add("DistrictName", typeof(string));
            dataTable.Columns.Add("DSMId", typeof(string));
            dataTable.Columns.Add("DSM", typeof(string));
            dataTable.Columns.Add("Allocatedwef", typeof(string));
            dataTable.Columns.Add("Deallocatedwef", typeof(string));
            dataTable.Columns.Add("SMComments", typeof(string));
            dataTable.Columns.Add("RequestCreatedBySMName", typeof(string));
            dataTable.Columns.Add("RequestCreatedOn", typeof(string));
            dataTable.Columns.Add("DID", typeof(string));
            dataTable.Columns.Add("ApprovedByBUH", typeof(int));
            dataTable.Columns.Add("ApprovedDisapprovedOn", typeof(string));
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
            foreach (var TeamDistrictDSM in filteredDSMList)
            {
                DataRow row = dataTable.NewRow();
                row["Compcode"] = TeamDistrictDSM.Compcode;
                row["Teamid"] = TeamDistrictDSM.Teamid;
                row["Empid"] = Empid;

                row["DSM"] = TeamDistrictDSM.DSM;
                row["DSMId"] = TeamDistrictDSM.DSMId;
                row["DistrictId"] = TeamDistrictDSM.DistrictId;
                row["DistrictName"] = TeamDistrictDSM.DistrictName;
                row["DSM"] = TeamDistrictDSM.DSM;
                row["Allocatedwef"] = TeamDistrictDSM.Allocatedwef;
                row["Deallocatedwef"] = TeamDistrictDSM.Deallocatedwef;
                row["SMComments"] = TeamDistrictDSM.SMComments;
                row["RequestCreatedBySMName"] = TeamDistrictDSM.RequestCreatedBySMName;
                row["RequestCreatedOn"] = TeamDistrictDSM.RequestCreatedOn;
                row["DID"] = TeamDistrictDSM.DID;
                row["ApprovedByBUH"] = TeamDistrictDSM.ApprovedByBUH;
                row["ApprovedDisapprovedOn"] = TeamDistrictDSM.ApprovedDisapprovedOn;
                row["BUHComments"] = TeamDistrictDSM.BUHComments;
                row["BUHName"] = TeamDistrictDSM.BUHName;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["EntUserEmpID"] = EntUserEmpID;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["UserRole"] = UserRole;
                row["EntUserEmpName"] = EntUserEmpName + " (" + UserRole + ")";
                row["Approvallevel"] = Convert.ToInt16(TeamDistrictDSM.ApprovalLevel);


                dataTable.Rows.Add(row);
            }

            if (DistrictManagement.UpdateApprovalStatusDistrictDSMReplica(dataTable, Text, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))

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




        [HttpPost("UpdateApprovalStatusDistrictDSM")]
        public IActionResult UpdateApprovalStatusDistrictDSM([FromBody] List<TeamDistrictDSMModel> TeamDistrictDSMs, string Text)

        {
            APIResponse response = new APIResponse();
            string Message = "";
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            if (TeamDistrictDSMs == null || TeamDistrictDSMs.Count == 0)
            {
                return BadRequest("No data received.");
            }

            List<TeamDistrictDSMModel> filteredDSMList = null;
            if (Text == "SUBMIT CHANGES FOR APPROVAL")
            {
                filteredDSMList = TeamDistrictDSMs.Where(item => item.Status == "" && item.DSM != "" && item.ApprovedByBUH == 0).ToList();
            }
            else if (Text == "APPROVE")
            {
                filteredDSMList = TeamDistrictDSMs.Where(item => item.Status == "P" && item.DSM != "" && (item.ApprovedByBUH == 2 || item.ApprovedByBUH == 3)).ToList();
            }
            else
            {
                response.Message = "Invalid User";
                response.IsValid = false;
                return Ok("Failed");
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
            // UserRole = "SM";


            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("Teamid", typeof(string));
            dataTable.Columns.Add("Empid", typeof(string));
            dataTable.Columns.Add("DistrictId", typeof(string));
            dataTable.Columns.Add("DistrictName", typeof(string));
            dataTable.Columns.Add("DSMId", typeof(string));
            dataTable.Columns.Add("DSM", typeof(string));
            dataTable.Columns.Add("Allocatedwef", typeof(string));
            dataTable.Columns.Add("Deallocatedwef", typeof(string));
            dataTable.Columns.Add("SMComments", typeof(string));
            dataTable.Columns.Add("RequestCreatedBySMName", typeof(string));
            dataTable.Columns.Add("RequestCreatedOn", typeof(string));
            dataTable.Columns.Add("DID", typeof(string));
            dataTable.Columns.Add("ApprovedByBUH", typeof(int));
            dataTable.Columns.Add("ApprovedDisapprovedOn", typeof(string));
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
            foreach (var TeamDistrictDSM in filteredDSMList)
            {
                DataRow row = dataTable.NewRow();
                row["Compcode"] = TeamDistrictDSM.Compcode;
                row["Teamid"] = TeamDistrictDSM.Teamid;
                row["Empid"] = TeamDistrictDSM.Empid;
                
                row["DSM"] = TeamDistrictDSM.DSM;
                row["DSMId"] = TeamDistrictDSM.DSMId;
                row["DistrictId"] = TeamDistrictDSM.DistrictId;
                row["DistrictName"] = TeamDistrictDSM.DistrictName;
                row["DSM"] = TeamDistrictDSM.DSM;
                row["Allocatedwef"] = TeamDistrictDSM.Allocatedwef;
                row["Deallocatedwef"] = TeamDistrictDSM.Deallocatedwef;
                row["SMComments"] = TeamDistrictDSM.SMComments;
                row["RequestCreatedBySMName"] = TeamDistrictDSM.RequestCreatedBySMName;
                row["RequestCreatedOn"] = TeamDistrictDSM.RequestCreatedOn;
                row["DID"] = TeamDistrictDSM.DID;
                row["ApprovedByBUH"] = TeamDistrictDSM.ApprovedByBUH;
                row["ApprovedDisapprovedOn"] = TeamDistrictDSM.ApprovedDisapprovedOn;
                row["BUHComments"] = TeamDistrictDSM.BUHComments;
                row["BUHName"] = TeamDistrictDSM.BUHName;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["EntUserEmpID"] = EntUserEmpID;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["UserRole"] = UserRole;
                row["EntUserEmpName"] = EntUserEmpName + " (" + UserRole + ")";
                row["Approvallevel"] = Convert.ToInt16(TeamDistrictDSM.ApprovalLevel);


                dataTable.Rows.Add(row);
            }

            if (DistrictManagement.UpdateApprovalStatusDistrictDSM(dataTable, Text, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))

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

        [HttpPost("SaveTeamDistrictTerritoriesReplica")]
        public IActionResult SaveTeamDistrictTerritoriesReplica([FromBody] List<DistrictTerritoriesModel> DistrictTerritories, string Operation, int Approvallevel)

        {
            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string Message = "";




            if (DistrictTerritories == null || DistrictTerritories.Count == 0)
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

            //UserRole = "BUH";


            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("Teamid", typeof(string));
            dataTable.Columns.Add("Empid", typeof(int));
            dataTable.Columns.Add("DistrictId", typeof(string));
            dataTable.Columns.Add("TerritoryID", typeof(string));
            dataTable.Columns.Add("DID", typeof(int));
            dataTable.Columns.Add("Allocatedwef", typeof(string));
            dataTable.Columns.Add("Deallocatedwef", typeof(string));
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
            foreach (var districtterritories in DistrictTerritories)
            {
                DataRow row = dataTable.NewRow();
                row["Compcode"] = districtterritories.Compcode;
                row["Teamid"] = districtterritories.Teamid;
                row["Empid"] = districtterritories.Empid;
                row["DistrictId"] = districtterritories.DistrictId;
                row["TerritoryID"] = districtterritories.TerritoryID;
                row["DID"] = districtterritories.DID;
                row["Allocatedwef"] = districtterritories.Allocatedwef;
                row["Deallocatedwef"] = districtterritories.Deallocatedwef;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["Active"] = districtterritories.Active;
                row["Operation"] = districtterritories.Operation;
                row["Status"] = districtterritories.Status;
                row["LastSavedDate"] = districtterritories.LastSavedDate;
                row["EntUserEmpID"] = EntUserEmpID;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["UserRole"] = UserRole;
                row["EntUserEmpName"] = EntUserEmpName + " (" + UserRole + ")";
                dataTable.Rows.Add(row);
            }

            DataTable TeamDistrictTerritory = DistrictManagement.SaveTeamDistrictTerritoriesReplica(dataTable, Operation, Approvallevel, _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            List<DistrictTerritoriesModel> TeamDistrictTerritoriesList = new List<DistrictTerritoriesModel>();
            if (TeamDistrictTerritory.Rows.Count >= 0)
            {

                for (int i = 0; i < TeamDistrictTerritory.Rows.Count; i++)
                {
                    DistrictTerritoriesModel ObjTeamDistrictTerritorys = new DistrictTerritoriesModel();
                    ObjTeamDistrictTerritorys.Compcode = Convert.ToString(TeamDistrictTerritory.Rows[i]["Compcode"]);
                    ObjTeamDistrictTerritorys.Teamid = Convert.ToString(TeamDistrictTerritory.Rows[i]["Teamid"]);
                    ObjTeamDistrictTerritorys.Empid = Convert.ToInt32(TeamDistrictTerritory.Rows[i]["Empid"]);
                    ObjTeamDistrictTerritorys.DistrictId = Convert.ToString(TeamDistrictTerritory.Rows[i]["DistrictId"]);
                    ObjTeamDistrictTerritorys.TerritoryID = Convert.ToString(TeamDistrictTerritory.Rows[i]["TerritoryID"]);
                    ObjTeamDistrictTerritorys.Territory = Convert.ToString(TeamDistrictTerritory.Rows[i]["Territory"]);
                    ObjTeamDistrictTerritorys.Allocatedwef = Convert.ToString(TeamDistrictTerritory.Rows[i]["Allocatedwef"]);
                    ObjTeamDistrictTerritorys.Deallocatedwef = Convert.ToString(TeamDistrictTerritory.Rows[i]["Deallocatedwef"]);
                    ObjTeamDistrictTerritorys.DID = Convert.ToInt32(TeamDistrictTerritory.Rows[i]["DID"]);
                    ObjTeamDistrictTerritorys.EntUser = Convert.ToString(TeamDistrictTerritory.Rows[i]["EntUser"]);
                    ObjTeamDistrictTerritorys.EntTerm = Convert.ToString(TeamDistrictTerritory.Rows[i]["EntTerm"]);
                    ObjTeamDistrictTerritorys.Active = Convert.ToBoolean(TeamDistrictTerritory.Rows[i]["Active"]);
                    ObjTeamDistrictTerritorys.Operation = Convert.ToString(TeamDistrictTerritory.Rows[i]["Operation"]);
                    ObjTeamDistrictTerritorys.AllStatus = Convert.ToString(TeamDistrictTerritory.Rows[i]["AllStatus"]);
                    ObjTeamDistrictTerritorys.AllTerritoryID = Convert.ToString(TeamDistrictTerritory.Rows[i]["AllTerritoryID"]);
                    ObjTeamDistrictTerritorys.AllDID = Convert.ToString(TeamDistrictTerritory.Rows[i]["AllDID"]);
                    ObjTeamDistrictTerritorys.AllTerritory = Convert.ToString(TeamDistrictTerritory.Rows[i]["AllTerritory"]);
                    ObjTeamDistrictTerritorys.LastSavedby = Convert.ToString(TeamDistrictTerritory.Rows[i]["LastSavedby"]);
                    ObjTeamDistrictTerritorys.LastSavedon = Convert.ToString(TeamDistrictTerritory.Rows[i]["LastSavedon"]);
                    ObjTeamDistrictTerritorys.ChangeDescriptionSystemGenerated = Convert.ToString(TeamDistrictTerritory.Rows[i]["ChangeDescriptionSystemGenerated"]);
                    ObjTeamDistrictTerritorys.Status = Convert.ToString(TeamDistrictTerritory.Rows[i]["Status"]);
                    ObjTeamDistrictTerritorys.Comments = Convert.ToString(TeamDistrictTerritory.Rows[i]["Comments"]);
                    ObjTeamDistrictTerritorys.RequestCreatedByEmpName = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByEmpName"]);
                    ObjTeamDistrictTerritorys.RequestCreatedOn = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedOn"]);
                    ObjTeamDistrictTerritorys.RequestCreatedByUser = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByUser"]);
                    ObjTeamDistrictTerritorys.RequestCreatedByUserCode = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByUserCode"]);
                    ObjTeamDistrictTerritorys.RequestCreatedByUserEmpID = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByUserEmpID"]);
                    ObjTeamDistrictTerritorys.RequestCreatedByTerm = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByTerm"]);
                    ObjTeamDistrictTerritorys.RequestCreatedByTermIP = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByTermIP"]);
                    ObjTeamDistrictTerritorys.ApprovedByBUH = Convert.ToInt32(TeamDistrictTerritory.Rows[i]["ApprovedByBUH"]);
                    ObjTeamDistrictTerritorys.ApprovedByEmpName = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByEmpName"]);
                    ObjTeamDistrictTerritorys.ApprovalComments = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovalComments"]);
                    ObjTeamDistrictTerritorys.Approvedon = Convert.ToString(TeamDistrictTerritory.Rows[i]["Approvedon"]);
                    ObjTeamDistrictTerritorys.ApprovedByUser = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByUser"]);
                    ObjTeamDistrictTerritorys.ApprovedByUserCode = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByUserCode"]);
                    ObjTeamDistrictTerritorys.ApprovedByTerm = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByTerm"]);
                    ObjTeamDistrictTerritorys.ApprovedByTermIP = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByTermIP"]);
                    ObjTeamDistrictTerritorys.LastSavedDate = Convert.ToString(TeamDistrictTerritory.Rows[i]["LastSavedDate"]);
                    TeamDistrictTerritoriesList.Add(ObjTeamDistrictTerritorys);

                }

                response.IsValid = true;
                response.Message = "Successful";
                return Ok(new SaveDistrictTerritorysResponse { Response = response, TeamDistrictTerritorysList = TeamDistrictTerritoriesList });
                // return Ok(response, TeamRegionDistrictsList);
            }
            else
            {
                response.IsValid = false;
                response.Message = "Failed";
                return Ok(new SaveDistrictTerritorysResponse { Response = response, TeamDistrictTerritorysList = TeamDistrictTerritoriesList });
                //return Ok("Failed to insert/update District");
            }


        }



        [HttpPost("SaveTeamDistrictTerritories")]
        public IActionResult SaveTeamDistrictTerritories([FromBody] List<DistrictTerritoriesModel> DistrictTerritories, string Operation, int Approvallevel)

        {
            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string Message = "";




            if (DistrictTerritories == null || DistrictTerritories.Count == 0)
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

            //UserRole = "BUH";


            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("Teamid", typeof(string));
            dataTable.Columns.Add("Empid", typeof(int));
            dataTable.Columns.Add("DistrictId", typeof(string));
            dataTable.Columns.Add("TerritoryID", typeof(string));
            dataTable.Columns.Add("DID", typeof(int));
            dataTable.Columns.Add("Allocatedwef", typeof(string));
            dataTable.Columns.Add("Deallocatedwef", typeof(string));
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
            foreach (var districtterritories in DistrictTerritories)
            {
                DataRow row = dataTable.NewRow();
                row["Compcode"] = districtterritories.Compcode;
                row["Teamid"] = districtterritories.Teamid;
                row["Empid"] = districtterritories.Empid;
                row["DistrictId"] = districtterritories.DistrictId;
                row["TerritoryID"] = districtterritories.TerritoryID;
                row["DID"] = districtterritories.DID;
                row["Allocatedwef"] = districtterritories.Allocatedwef;
                row["Deallocatedwef"] = districtterritories.Deallocatedwef;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["Active"] = districtterritories.Active;
                row["Operation"] = districtterritories.Operation;
                row["Status"] = districtterritories.Status;
                row["LastSavedDate"] = districtterritories.LastSavedDate;
                row["EntUserEmpID"] = EntUserEmpID;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["UserRole"] = UserRole;
                row["EntUserEmpName"] = EntUserEmpName + " (" + UserRole + ")";
                dataTable.Rows.Add(row);
            }

            DataTable TeamDistrictTerritory = DistrictManagement.SaveTeamDistrictTerritories(dataTable, Operation, Approvallevel, _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            List<DistrictTerritoriesModel> TeamDistrictTerritoriesList = new List<DistrictTerritoriesModel>();
            if (TeamDistrictTerritory.Rows.Count >= 0)
            {

                for (int i = 0; i < TeamDistrictTerritory.Rows.Count; i++)
                {
                    DistrictTerritoriesModel ObjTeamDistrictTerritorys = new DistrictTerritoriesModel();
                    ObjTeamDistrictTerritorys.Compcode = Convert.ToString(TeamDistrictTerritory.Rows[i]["Compcode"]);
                    ObjTeamDistrictTerritorys.Teamid = Convert.ToString(TeamDistrictTerritory.Rows[i]["Teamid"]);
                    ObjTeamDistrictTerritorys.Empid = Convert.ToInt32(TeamDistrictTerritory.Rows[i]["Empid"]);
                    ObjTeamDistrictTerritorys.DistrictId = Convert.ToString(TeamDistrictTerritory.Rows[i]["DistrictId"]);
                    ObjTeamDistrictTerritorys.TerritoryID = Convert.ToString(TeamDistrictTerritory.Rows[i]["TerritoryID"]);
                    ObjTeamDistrictTerritorys.Territory = Convert.ToString(TeamDistrictTerritory.Rows[i]["Territory"]);
                    ObjTeamDistrictTerritorys.Allocatedwef = Convert.ToString(TeamDistrictTerritory.Rows[i]["Allocatedwef"]);
                    ObjTeamDistrictTerritorys.Deallocatedwef = Convert.ToString(TeamDistrictTerritory.Rows[i]["Deallocatedwef"]);
                    ObjTeamDistrictTerritorys.DID = Convert.ToInt32(TeamDistrictTerritory.Rows[i]["DID"]);
                    ObjTeamDistrictTerritorys.EntUser = Convert.ToString(TeamDistrictTerritory.Rows[i]["EntUser"]);
                    ObjTeamDistrictTerritorys.EntTerm = Convert.ToString(TeamDistrictTerritory.Rows[i]["EntTerm"]);
                    ObjTeamDistrictTerritorys.Active = Convert.ToBoolean(TeamDistrictTerritory.Rows[i]["Active"]);
                    ObjTeamDistrictTerritorys.Operation = Convert.ToString(TeamDistrictTerritory.Rows[i]["Operation"]);
                    ObjTeamDistrictTerritorys.AllStatus = Convert.ToString(TeamDistrictTerritory.Rows[i]["AllStatus"]);
                    ObjTeamDistrictTerritorys.AllTerritoryID = Convert.ToString(TeamDistrictTerritory.Rows[i]["AllTerritoryID"]);
                    ObjTeamDistrictTerritorys.AllDID = Convert.ToString(TeamDistrictTerritory.Rows[i]["AllDID"]);
                    ObjTeamDistrictTerritorys.AllTerritory = Convert.ToString(TeamDistrictTerritory.Rows[i]["AllTerritory"]);
                    ObjTeamDistrictTerritorys.LastSavedby = Convert.ToString(TeamDistrictTerritory.Rows[i]["LastSavedby"]);
                    ObjTeamDistrictTerritorys.LastSavedon = Convert.ToString(TeamDistrictTerritory.Rows[i]["LastSavedon"]);
                    ObjTeamDistrictTerritorys.ChangeDescriptionSystemGenerated = Convert.ToString(TeamDistrictTerritory.Rows[i]["ChangeDescriptionSystemGenerated"]);
                    ObjTeamDistrictTerritorys.Status = Convert.ToString(TeamDistrictTerritory.Rows[i]["Status"]);
                    ObjTeamDistrictTerritorys.Comments = Convert.ToString(TeamDistrictTerritory.Rows[i]["Comments"]);
                    ObjTeamDistrictTerritorys.RequestCreatedByEmpName = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByEmpName"]);
                    ObjTeamDistrictTerritorys.RequestCreatedOn = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedOn"]);
                    ObjTeamDistrictTerritorys.RequestCreatedByUser = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByUser"]);
                    ObjTeamDistrictTerritorys.RequestCreatedByUserCode = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByUserCode"]);
                    ObjTeamDistrictTerritorys.RequestCreatedByUserEmpID = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByUserEmpID"]);
                    ObjTeamDistrictTerritorys.RequestCreatedByTerm = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByTerm"]);
                    ObjTeamDistrictTerritorys.RequestCreatedByTermIP = Convert.ToString(TeamDistrictTerritory.Rows[i]["RequestCreatedByTermIP"]);
                    ObjTeamDistrictTerritorys.ApprovedByBUH = Convert.ToInt32(TeamDistrictTerritory.Rows[i]["ApprovedByBUH"]);
                    ObjTeamDistrictTerritorys.ApprovedByEmpName = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByEmpName"]);
                    ObjTeamDistrictTerritorys.ApprovalComments = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovalComments"]);
                    ObjTeamDistrictTerritorys.Approvedon = Convert.ToString(TeamDistrictTerritory.Rows[i]["Approvedon"]);
                    ObjTeamDistrictTerritorys.ApprovedByUser = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByUser"]);
                    ObjTeamDistrictTerritorys.ApprovedByUserCode = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByUserCode"]);
                    ObjTeamDistrictTerritorys.ApprovedByTerm = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByTerm"]);
                    ObjTeamDistrictTerritorys.ApprovedByTermIP = Convert.ToString(TeamDistrictTerritory.Rows[i]["ApprovedByTermIP"]);
                    ObjTeamDistrictTerritorys.LastSavedDate = Convert.ToString(TeamDistrictTerritory.Rows[i]["LastSavedDate"]);
                    TeamDistrictTerritoriesList.Add(ObjTeamDistrictTerritorys);

                }

                response.IsValid = true;
                response.Message = "Successful";
                return Ok(new SaveDistrictTerritorysResponse { Response = response, TeamDistrictTerritorysList = TeamDistrictTerritoriesList });
                // return Ok(response, TeamRegionDistrictsList);
            }
            else
            {
                response.IsValid = false;
                response.Message = "Failed";
                return Ok(new SaveDistrictTerritorysResponse { Response = response, TeamDistrictTerritorysList = TeamDistrictTerritoriesList });
                //return Ok("Failed to insert/update District");
            }


        }
        [HttpPost("SaveTeamDistrictDSMsReplica")]
        public IActionResult SaveTeamDistrictDSMsReplica([FromBody] List<DistrictTerritoriesDSMModel> DSMModel, string Operation, int Approvallevel)

        {
            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string Message = "";

            if (DSMModel == null || DSMModel.Count == 0)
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
            dataTable.Columns.Add("DistrictId", typeof(string));
            dataTable.Columns.Add("DSMEmpCode", typeof(string));
            dataTable.Columns.Add("DSMEmpName", typeof(string));
            dataTable.Columns.Add("DID", typeof(int));
            dataTable.Columns.Add("Allocatedwef", typeof(string));
            dataTable.Columns.Add("Deallocatedwef", typeof(string));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("EntdateTime", typeof(string));
            dataTable.Columns.Add("DSMComments", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("Active", typeof(bool));
            dataTable.Columns.Add("Operation", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("UserRole", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));
            dataTable.Columns.Add("EntUserEmpID", typeof(string));
            dataTable.Columns.Add("LastSavedby", typeof(string));
            dataTable.Columns.Add("LastSavedon", typeof(string));
            dataTable.Columns.Add("Status", typeof(string));
            dataTable.Columns.Add("LastSavedDate", typeof(string));



            // Add rows to the DataTable
            foreach (var districtdSM in DSMModel)
            {
                DataRow row = dataTable.NewRow();
                row["Compcode"] = districtdSM.Compcode;
                row["Teamid"] = districtdSM.Teamid;
                row["Empid"] = districtdSM.Empid;
                
                row["DistrictId"] = districtdSM.DistrictId;
                row["DSMEmpCode"] = districtdSM.DSMEmpCode;
                row["DSMEmpName"] = districtdSM.DSMEmpName;
                row["DID"] = districtdSM.DID;
                row["Allocatedwef"] = districtdSM.Allocatedwef;
                row["Deallocatedwef"] = districtdSM.Deallocatedwef;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["DSMComments"] = districtdSM.DSMComments;
                row["Active"] = districtdSM.Active;
                row["Operation"] = districtdSM.Operation;
                row["LastSavedDate"] = districtdSM.LastSavedDate;
                row["Status"] = districtdSM.Status;
                row["EntUserEmpID"] = EntUserEmpID;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["UserRole"] = UserRole;
                row["EntUserEmpName"] = EntUserEmpName + " (" + UserRole + ")";
                row["LastSavedby"] = districtdSM.LastSavedby;
                row["LastSavedon"] = districtdSM.LastSavedon;
                dataTable.Rows.Add(row);
            }


            DataTable TeamDistrictSM = DistrictManagement.SaveTeamDistrictDSMsReplica(dataTable, Operation, Approvallevel, _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            List<DistrictTerritoriesDSMModel> TeamDistrictDSMsList = new List<DistrictTerritoriesDSMModel>();
            if (TeamDistrictSM.Rows.Count >= 0)
            {

                for (int i = 0; i < TeamDistrictSM.Rows.Count; i++)
                {
                    DistrictTerritoriesDSMModel ObjTeamDistrictDSMs = new DistrictTerritoriesDSMModel();
                    ObjTeamDistrictDSMs.Compcode = Convert.ToString(TeamDistrictSM.Rows[i]["Compcode"]);
                    ObjTeamDistrictDSMs.Teamid = Convert.ToString(TeamDistrictSM.Rows[i]["Teamid"]);
                    ObjTeamDistrictDSMs.Empid = Convert.ToInt32(TeamDistrictSM.Rows[i]["Empid"]);
                    ObjTeamDistrictDSMs.DistrictId = Convert.ToString(TeamDistrictSM.Rows[i]["DistrictId"]);
                    ObjTeamDistrictDSMs.DSMEmpCode = Convert.ToString(TeamDistrictSM.Rows[i]["DSMEmpCode"]);
                    ObjTeamDistrictDSMs.DSMEmpName = Convert.ToString(TeamDistrictSM.Rows[i]["DSMEmpName"]);
                    ObjTeamDistrictDSMs.Allocatedwef = Convert.ToString(TeamDistrictSM.Rows[i]["Allocatedwef"]);
                    ObjTeamDistrictDSMs.Deallocatedwef = Convert.ToString(TeamDistrictSM.Rows[i]["Deallocatedwef"]);
                    ObjTeamDistrictDSMs.DSMComments = Convert.ToString(TeamDistrictSM.Rows[i]["DSMComments"]);
                    ObjTeamDistrictDSMs.DID = Convert.ToInt32(TeamDistrictSM.Rows[i]["DID"]);
                    ObjTeamDistrictDSMs.EntUser = Convert.ToString(TeamDistrictSM.Rows[i]["EntUser"]);
                    ObjTeamDistrictDSMs.EntdateTime = Convert.ToString(TeamDistrictSM.Rows[i]["EntdateTime"]);
                    ObjTeamDistrictDSMs.EntTerm = Convert.ToString(TeamDistrictSM.Rows[i]["EntTerm"]);
                    ObjTeamDistrictDSMs.Active = Convert.ToBoolean(TeamDistrictSM.Rows[i]["Active"]);
                    ObjTeamDistrictDSMs.Operation = Convert.ToString(TeamDistrictSM.Rows[i]["Operation"]);
                    ObjTeamDistrictDSMs.AllStatus = Convert.ToString(TeamDistrictSM.Rows[i]["AllStatus"]);
                    ObjTeamDistrictDSMs.AllDID = Convert.ToString(TeamDistrictSM.Rows[i]["AllDID"]);
                    ObjTeamDistrictDSMs.ApprovedByBUH = Convert.ToInt32(TeamDistrictSM.Rows[i]["ApprovedByBUH"]);
                    ObjTeamDistrictDSMs.AllDSMID = Convert.ToString(TeamDistrictSM.Rows[i]["AllDSMID"]);
                    ObjTeamDistrictDSMs.AllDSM = Convert.ToString(TeamDistrictSM.Rows[i]["AllDSM"]);
                    ObjTeamDistrictDSMs.LastSavedby = Convert.ToString(TeamDistrictSM.Rows[i]["LastSavedby"]);
                    ObjTeamDistrictDSMs.LastSavedon = Convert.ToString(TeamDistrictSM.Rows[i]["LastSavedon"]);
                    ObjTeamDistrictDSMs.Allallocatedwef = Convert.ToString(TeamDistrictSM.Rows[i]["Allallocatedwef"]);
                    ObjTeamDistrictDSMs.Alldeallocatedwef = Convert.ToString(TeamDistrictSM.Rows[i]["Alldeallocatedwef"]);

                    ObjTeamDistrictDSMs.Status = Convert.ToString(TeamDistrictSM.Rows[i]["Status"]);
                    ObjTeamDistrictDSMs.Comments = Convert.ToString(TeamDistrictSM.Rows[i]["Comments"]);
                    ObjTeamDistrictDSMs.RequestCreatedByEmpName = Convert.ToString(TeamDistrictSM.Rows[i]["RequestCreatedByEmpName"]);
                    ObjTeamDistrictDSMs.RequestCreatedOn = Convert.ToString(TeamDistrictSM.Rows[i]["RequestCreatedOn"]);
                    ObjTeamDistrictDSMs.RequestCreatedByUser = Convert.ToString(TeamDistrictSM.Rows[i]["RequestCreatedByUser"]);
                    ObjTeamDistrictDSMs.RequestCreatedByUserCode = Convert.ToString(TeamDistrictSM.Rows[i]["RequestCreatedByUserCode"]);
                    ObjTeamDistrictDSMs.RequestCreatedByUserEmpID = Convert.ToString(TeamDistrictSM.Rows[i]["RequestCreatedByUserEmpID"]);
                    ObjTeamDistrictDSMs.RequestCreatedByTerm = Convert.ToString(TeamDistrictSM.Rows[i]["RequestCreatedByTerm"]);
                    ObjTeamDistrictDSMs.RequestCreatedByTermIP = Convert.ToString(TeamDistrictSM.Rows[i]["RequestCreatedByTermIP"]);
                    ObjTeamDistrictDSMs.ApprovedByEmpName = Convert.ToString(TeamDistrictSM.Rows[i]["ApprovedByEmpName"]);
                    ObjTeamDistrictDSMs.ApprovalComments = Convert.ToString(TeamDistrictSM.Rows[i]["ApprovalComments"]);
                    ObjTeamDistrictDSMs.Approvedon = Convert.ToString(TeamDistrictSM.Rows[i]["Approvedon"]);
                    ObjTeamDistrictDSMs.ApprovedByUser = Convert.ToString(TeamDistrictSM.Rows[i]["ApprovedByUser"]);
                    ObjTeamDistrictDSMs.ApprovedByUserCode = Convert.ToString(TeamDistrictSM.Rows[i]["ApprovedByUserCode"]);
                    ObjTeamDistrictDSMs.ApprovedByTerm = Convert.ToString(TeamDistrictSM.Rows[i]["ApprovedByTerm"]);
                    ObjTeamDistrictDSMs.ApprovedByTermIP = Convert.ToString(TeamDistrictSM.Rows[i]["ApprovedByTermIP"]);
                    ObjTeamDistrictDSMs.LastSavedDate = Convert.ToString(TeamDistrictSM.Rows[i]["LastSavedDate"]);
                    TeamDistrictDSMsList.Add(ObjTeamDistrictDSMs);
                }

                response.IsValid = true;
                response.Message = "Successful";
                return Ok(new SaveDistrictDSMResponse { Response = response, TeamDistrictDSMsList = TeamDistrictDSMsList });
                // return Ok(response, TeamRegionDistrictsList);
            }
            else
            {
                response.IsValid = false;
                response.Message = "Failed";
                return Ok(new SaveDistrictDSMResponse { Response = response, TeamDistrictDSMsList = TeamDistrictDSMsList });
                //return Ok("Failed to insert/update District");
            }


        }



        [HttpPost("SaveTeamDistrictDSMs")]
        public IActionResult SaveTeamDistrictDSMs([FromBody] List<DistrictTerritoriesDSMModel> DSMModel, string Operation, int Approvallevel)

        {
            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string Message = "";

            if (DSMModel == null || DSMModel.Count == 0)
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
            dataTable.Columns.Add("DistrictId", typeof(string));
            dataTable.Columns.Add("DSMEmpCode", typeof(string));
            dataTable.Columns.Add("DSMEmpName", typeof(string));
            dataTable.Columns.Add("DID", typeof(int));
            dataTable.Columns.Add("Allocatedwef", typeof(string));
            dataTable.Columns.Add("Deallocatedwef", typeof(string));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("EntdateTime", typeof(string));
            dataTable.Columns.Add("DSMComments", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("Active", typeof(bool));
            dataTable.Columns.Add("Operation", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("UserRole", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));
            dataTable.Columns.Add("EntUserEmpID", typeof(string));
            dataTable.Columns.Add("LastSavedby", typeof(string));
            dataTable.Columns.Add("LastSavedon", typeof(string));
            dataTable.Columns.Add("Status", typeof(string));
            dataTable.Columns.Add("LastSavedDate", typeof(string));



            // Add rows to the DataTable
            foreach (var districtdSM in DSMModel)
            {
                DataRow row = dataTable.NewRow();
                row["Compcode"] = districtdSM.Compcode;
                row["Teamid"] = districtdSM.Teamid;
                row["Empid"] = districtdSM.Empid;
                row["DistrictId"] = districtdSM.DistrictId;
                row["DSMEmpCode"] = districtdSM.DSMEmpCode;
                row["DSMEmpName"] = districtdSM.DSMEmpName;
                row["DID"] = districtdSM.DID;
                row["Allocatedwef"] = districtdSM.Allocatedwef;
                row["Deallocatedwef"] = districtdSM.Deallocatedwef;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["DSMComments"] = districtdSM.DSMComments;
                row["Active"] = districtdSM.Active;
                row["Operation"] = districtdSM.Operation;
                row["LastSavedDate"] = districtdSM.LastSavedDate;
                row["Status"] = districtdSM.Status;
                row["EntUserEmpID"] = EntUserEmpID;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["UserRole"] = UserRole;
                row["EntUserEmpName"] = EntUserEmpName + " (" + UserRole + ")";
                row["LastSavedby"] = districtdSM.LastSavedby;
                row["LastSavedon"] = districtdSM.LastSavedon;
                dataTable.Rows.Add(row);
            }


            DataTable TeamDistrictSM = DistrictManagement.SaveTeamDistrictDSMs(dataTable, Operation, Approvallevel, _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            List<DistrictTerritoriesDSMModel> TeamDistrictDSMsList = new List<DistrictTerritoriesDSMModel>();
            if (TeamDistrictSM.Rows.Count >= 0)
            {

                for (int i = 0; i < TeamDistrictSM.Rows.Count; i++)
                {
                    DistrictTerritoriesDSMModel ObjTeamDistrictDSMs = new DistrictTerritoriesDSMModel();
                    ObjTeamDistrictDSMs.Compcode = Convert.ToString(TeamDistrictSM.Rows[i]["Compcode"]);
                    ObjTeamDistrictDSMs.Teamid = Convert.ToString(TeamDistrictSM.Rows[i]["Teamid"]);
                    ObjTeamDistrictDSMs.Empid = Convert.ToInt32(TeamDistrictSM.Rows[i]["Empid"]);
                    ObjTeamDistrictDSMs.DistrictId = Convert.ToString(TeamDistrictSM.Rows[i]["DistrictId"]);
                    ObjTeamDistrictDSMs.DSMEmpCode = Convert.ToString(TeamDistrictSM.Rows[i]["DSMEmpCode"]);
                    ObjTeamDistrictDSMs.DSMEmpName = Convert.ToString(TeamDistrictSM.Rows[i]["DSMEmpName"]);
                    ObjTeamDistrictDSMs.Allocatedwef = Convert.ToString(TeamDistrictSM.Rows[i]["Allocatedwef"]);
                    ObjTeamDistrictDSMs.Deallocatedwef = Convert.ToString(TeamDistrictSM.Rows[i]["Deallocatedwef"]);
                    ObjTeamDistrictDSMs.DSMComments = Convert.ToString(TeamDistrictSM.Rows[i]["DSMComments"]);
                    ObjTeamDistrictDSMs.DID = Convert.ToInt32(TeamDistrictSM.Rows[i]["DID"]);
                    ObjTeamDistrictDSMs.EntUser = Convert.ToString(TeamDistrictSM.Rows[i]["EntUser"]);
                    ObjTeamDistrictDSMs.EntdateTime = Convert.ToString(TeamDistrictSM.Rows[i]["EntdateTime"]);
                    ObjTeamDistrictDSMs.EntTerm = Convert.ToString(TeamDistrictSM.Rows[i]["EntTerm"]);
                    ObjTeamDistrictDSMs.Active = Convert.ToBoolean(TeamDistrictSM.Rows[i]["Active"]);
                    ObjTeamDistrictDSMs.Operation = Convert.ToString(TeamDistrictSM.Rows[i]["Operation"]);
                    ObjTeamDistrictDSMs.AllStatus = Convert.ToString(TeamDistrictSM.Rows[i]["AllStatus"]);
                    ObjTeamDistrictDSMs.AllDID = Convert.ToString(TeamDistrictSM.Rows[i]["AllDID"]);
                    ObjTeamDistrictDSMs.ApprovedByBUH = Convert.ToInt32(TeamDistrictSM.Rows[i]["ApprovedByBUH"]);
                    ObjTeamDistrictDSMs.AllDSMID = Convert.ToString(TeamDistrictSM.Rows[i]["AllDSMID"]);
                    ObjTeamDistrictDSMs.AllDSM = Convert.ToString(TeamDistrictSM.Rows[i]["AllDSM"]);
                    ObjTeamDistrictDSMs.LastSavedby = Convert.ToString(TeamDistrictSM.Rows[i]["LastSavedby"]);
                    ObjTeamDistrictDSMs.LastSavedon = Convert.ToString(TeamDistrictSM.Rows[i]["LastSavedon"]);
                    ObjTeamDistrictDSMs.Allallocatedwef = Convert.ToString(TeamDistrictSM.Rows[i]["Allallocatedwef"]);
                    ObjTeamDistrictDSMs.Alldeallocatedwef = Convert.ToString(TeamDistrictSM.Rows[i]["Alldeallocatedwef"]);

                    ObjTeamDistrictDSMs.Status = Convert.ToString(TeamDistrictSM.Rows[i]["Status"]);
                    ObjTeamDistrictDSMs.Comments = Convert.ToString(TeamDistrictSM.Rows[i]["Comments"]);
                    ObjTeamDistrictDSMs.RequestCreatedByEmpName = Convert.ToString(TeamDistrictSM.Rows[i]["RequestCreatedByEmpName"]);
                    ObjTeamDistrictDSMs.RequestCreatedOn = Convert.ToString(TeamDistrictSM.Rows[i]["RequestCreatedOn"]);
                    ObjTeamDistrictDSMs.RequestCreatedByUser = Convert.ToString(TeamDistrictSM.Rows[i]["RequestCreatedByUser"]);
                    ObjTeamDistrictDSMs.RequestCreatedByUserCode = Convert.ToString(TeamDistrictSM.Rows[i]["RequestCreatedByUserCode"]);
                    ObjTeamDistrictDSMs.RequestCreatedByUserEmpID = Convert.ToString(TeamDistrictSM.Rows[i]["RequestCreatedByUserEmpID"]);
                    ObjTeamDistrictDSMs.RequestCreatedByTerm = Convert.ToString(TeamDistrictSM.Rows[i]["RequestCreatedByTerm"]);
                    ObjTeamDistrictDSMs.RequestCreatedByTermIP = Convert.ToString(TeamDistrictSM.Rows[i]["RequestCreatedByTermIP"]);
                    ObjTeamDistrictDSMs.ApprovedByEmpName = Convert.ToString(TeamDistrictSM.Rows[i]["ApprovedByEmpName"]);
                    ObjTeamDistrictDSMs.ApprovalComments = Convert.ToString(TeamDistrictSM.Rows[i]["ApprovalComments"]);
                    ObjTeamDistrictDSMs.Approvedon = Convert.ToString(TeamDistrictSM.Rows[i]["Approvedon"]);
                    ObjTeamDistrictDSMs.ApprovedByUser = Convert.ToString(TeamDistrictSM.Rows[i]["ApprovedByUser"]);
                    ObjTeamDistrictDSMs.ApprovedByUserCode = Convert.ToString(TeamDistrictSM.Rows[i]["ApprovedByUserCode"]);
                    ObjTeamDistrictDSMs.ApprovedByTerm = Convert.ToString(TeamDistrictSM.Rows[i]["ApprovedByTerm"]);
                    ObjTeamDistrictDSMs.ApprovedByTermIP = Convert.ToString(TeamDistrictSM.Rows[i]["ApprovedByTermIP"]);
                    ObjTeamDistrictDSMs.LastSavedDate = Convert.ToString(TeamDistrictSM.Rows[i]["LastSavedDate"]);
                    TeamDistrictDSMsList.Add(ObjTeamDistrictDSMs);
                }

                response.IsValid = true;
                response.Message = "Successful";
                return Ok(new SaveDistrictDSMResponse { Response = response, TeamDistrictDSMsList = TeamDistrictDSMsList });
                // return Ok(response, TeamRegionDistrictsList);
            }
            else
            {
                response.IsValid = false;
                response.Message = "Failed";
                return Ok(new SaveDistrictDSMResponse { Response = response, TeamDistrictDSMsList = TeamDistrictDSMsList });
                //return Ok("Failed to insert/update District");
            }


        }
        [HttpGet("GetTerritories/{companyId}/{teamId}/{DistrictID}/{TerritoryID}/{SelectedEmpID}")]

        public IActionResult GetTerritories(string companyId, string teamId, string DistrictID, string TerritoryID,int SelectedEmpID)
        {

            DataTable Territorys = DistrictManagement.GetTerritories(companyId, teamId, DistrictID, TerritoryID, SelectedEmpID,_configuration.GetConnectionString("ConnectionString").ToString());
            List<TerritoryModel> TerritoryList = new List<TerritoryModel>();
            if (Territorys.Rows.Count > 0)
            {
                for (int i = 0; i < Territorys.Rows.Count; i++)
                {
                    TerritoryModel ObjTerritory = new TerritoryModel();
                    ObjTerritory.TerritoryId = Convert.ToString(Territorys.Rows[i]["TerritoryId"]);
                    ObjTerritory.TerritoryName = Convert.ToString(Territorys.Rows[i]["TerritoryName"]);
                    // ObjTerritory.TeamId = Convert.ToString(Territorys.Rows[i]["TeamId"]);
                    // objDistrict.RegionId = Convert.ToString(Districts.Rows[i]["RegionId"]);
                    TerritoryList.Add(ObjTerritory);

                }
                if (TerritoryList.Count > 0)

                    return Ok(TerritoryList);


                else
                {
                    return NotFound(new APIResponse { StatusCode = 100, Message = "No data found" });


                }

            }
            else
                return NotFound(new APIResponse { StatusCode = 100, Message = "No data found" });


        }





    }
}