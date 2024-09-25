using CRM_V5_API.Models.Modules;
using CRM_V5_API.Models.Modules.Master;
using Microsoft.AspNetCore.Mvc;
using static CRM_V5_API.Models.Modules.Master.BrickShareComponent;
using System.Data;
using static CRM_V5_API.Models.Modules.Setup.TeamComponent;
using System.Reflection;
using CRM_V5_API.Models.Modules.Setup;
using System.Security.Cryptography;
using static CRM_V5_API.Models.Modules.Master.DistrictManagement;
using CRM_V5_API.Service;
using static CRM_V5_API.Models.Modules.Master.TerritoryManagementComponent;

namespace CRM_V5_API.Controllers.Modules.Master
{
    [Produces("application/json")]
    [Route("api/BrickShare")]
    public class BrickShareController : Controller
    {
        public readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;
        public BrickShareController(IConfiguration configuration, ITokenService tokenService)
        {
            _configuration = configuration;
            _tokenService = tokenService;
        }


        [HttpGet("GetTeamTerritoryDSM/{companyId}/{LoginEmpid}/{LoginUserid}/{LoginUserRole}")]
        public IActionResult GetTeamTerritoryDSM(string companyId, int LoginEmpid, string LoginUserid, string LoginUserRole)

        {
            DataTable TeamTerritoryDSM = BrickShareComponent.GetTeamTerritoryDSM(companyId, LoginEmpid, LoginUserid, LoginUserRole, _configuration.GetConnectionString("ConnectionString").ToString());
            List<BTeamDSMModel> TeamDSMModelList = new List<BTeamDSMModel>();

            if (TeamTerritoryDSM.Rows.Count > 0) // Ensure there are at least two tables
            {
                for (int i = 0; i < TeamTerritoryDSM.Rows.Count; i++)
                {
                    BTeamDSMModel TeamDSMModelObj = new BTeamDSMModel();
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


        [HttpGet("GetTeamTerritoryDSMReplica/{companyId}/{LoginEmpid}/{LoginUserid}/{LoginUserRole}")]
        public IActionResult GetTeamTerritoryDSMReplica(string companyId, int LoginEmpid, string LoginUserid, string LoginUserRole)

        {
            DataTable TeamTerritoryDSM = BrickShareComponent.GetTeamTerritoryDSMReplica(companyId, LoginEmpid, LoginUserid, LoginUserRole, _configuration.GetConnectionString("ConnectionString").ToString());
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


        [HttpGet("GetTeamBricks/{companyId}/{TeamId}/{LoginEmpid}")]
        public IActionResult GetTeamBricks(string companyId,string  TeamId, int LoginEmpid)

        {
            DataTable TeamTerritoryDSM = BrickShareComponent.GetTeamBricks (companyId,TeamId, LoginEmpid,  _configuration.GetConnectionString("ConnectionString").ToString());
            List<TeamBrickModel> TeamDSMModelList = new List<TeamBrickModel>();

            if (TeamTerritoryDSM.Rows.Count > 0) // Ensure there are at least two tables
            {
                for (int i = 0; i < TeamTerritoryDSM.Rows.Count; i++)
                {
                    TeamBrickModel TeamDSMModelObj = new TeamBrickModel();
                    TeamDSMModelObj.BrickId = Convert.ToString(TeamTerritoryDSM.Rows[i]["BrickId"]);
                    TeamDSMModelObj.BrickName = Convert.ToString(TeamTerritoryDSM.Rows[i]["Brick"]);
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


        [HttpGet("GetBrickShareParent/{companyId}/{teamId}/{LoginEmpid}/{Approvallevel}/{UserID}/{LoginUserRole}/{SelectedEmployee}")]
        public IActionResult GetBrickShareParent(string companyId, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee)
        {
            DataTable Territories = BrickShareComponent.GetBrickShareParent(companyId, teamId, LoginEmpid, Approvallevel, UserID, LoginUserRole, SelectedEmployee, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TeamTerritoriesBrickModel> TeamTerritoriesList = new List<TeamTerritoriesBrickModel>();
            if (Territories.Rows.Count > 0)
            {
                for (int i = 0; i < Territories.Rows.Count; i++)
                {
                    TeamTerritoriesBrickModel TeamTerritories = new TeamTerritoriesBrickModel();
                    TeamTerritories.Compcode = Convert.ToString(Territories.Rows[i]["Compcode"]);
                    TeamTerritories.Teamid = Convert.ToString(Territories.Rows[i]["Teamid"]);
                    TeamTerritories.DistrictName = Convert.ToString(Territories.Rows[i]["DistrictName"]);
                    TeamTerritories.TerritoryID = Convert.ToString(Territories.Rows[i]["TerritoryID"]);
                    TeamTerritories.TerritoryName = Convert.ToString(Territories.Rows[i]["TerritoryName"]);
                    TeamTerritories.BrickId = Convert.ToString(Territories.Rows[i]["BrickId"]);
                    TeamTerritories.BrickName = Convert.ToString(Territories.Rows[i]["BrickName"]);
                    TeamTerritories.SharePercentage = Convert.ToDecimal(Territories.Rows[i]["SharePercentage"]);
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
                    TeamTerritories.BSID = Convert.ToInt32(Territories.Rows[i]["BSID"]);
                    TeamTerritories.Status = Convert.ToString(Territories.Rows[i]["Status"]);
                    TeamTerritories.TotalShare = Convert.ToString(Territories.Rows[i]["TotalShare"]);
                    TeamTerritories.SelfTerritory = Convert.ToString(Territories.Rows[i]["SelfTerritory"]);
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

        [HttpGet("GetBrickShareParentReplica/{companyId}/{teamId}/{LoginEmpid}/{Approvallevel}/{UserID}/{LoginUserRole}/{SelectedEmployee}")]
        public IActionResult GetBrickShareParentReplica(string companyId, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedEmployee)
        {
            DataTable Territories = BrickShareComponent.GetBrickShareParentReplica(companyId, teamId, LoginEmpid, Approvallevel, UserID, LoginUserRole, SelectedEmployee, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TeamTerritoriesBrickModel> TeamTerritoriesList = new List<TeamTerritoriesBrickModel>();
            if (Territories.Rows.Count > 0)
            {
                for (int i = 0; i < Territories.Rows.Count; i++)
                {
                    TeamTerritoriesBrickModel TeamTerritories = new TeamTerritoriesBrickModel();
                    TeamTerritories.Compcode = Convert.ToString(Territories.Rows[i]["Compcode"]);
                    TeamTerritories.Teamid = Convert.ToString(Territories.Rows[i]["Teamid"]);
                    TeamTerritories.DistrictName = Convert.ToString(Territories.Rows[i]["DistrictName"]);
                    TeamTerritories.TerritoryID = Convert.ToString(Territories.Rows[i]["TerritoryID"]);
                    TeamTerritories.TerritoryName = Convert.ToString(Territories.Rows[i]["TerritoryName"]);
                    TeamTerritories.BrickId = Convert.ToString(Territories.Rows[i]["BrickId"]);
                    TeamTerritories.BrickName = Convert.ToString(Territories.Rows[i]["BrickName"]);
                    TeamTerritories.SharePercentage = Convert.ToDecimal(Territories.Rows[i]["SharePercentage"]);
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
                    TeamTerritories.BSID = Convert.ToInt32(Territories.Rows[i]["BSID"]);
                    TeamTerritories.Status = Convert.ToString(Territories.Rows[i]["Status"]);
                    TeamTerritories.TotalShare = Convert.ToString(Territories.Rows[i]["TotalShare"]);
                    TeamTerritories.SelfTerritory = Convert.ToString(Territories.Rows[i]["SelfTerritory"]);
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

        [HttpPost("UpdateApprovalStatusTerritoryBrick")]
        public IActionResult UpdateApprovalStatusTerritoryBrick([FromBody] List<BTeamTerritoriesModel> TeamRegionTerritoryBrickList, string Text)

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
            List<BTeamTerritoriesModel> filteredList = null;
            if (Text == "SUBMIT CHANGES FOR APPROVAL")
            {
                filteredList = TeamRegionTerritoryBrickList.Where(item => item.Status == "" && item.BrickName != "" && item.ApprovedBySM == 0 && item.ApprovedByBUH == 0).ToList();
            }
            else if (Text == "APPROVE" && UserRole == "SM")
            {
                filteredList = TeamRegionTerritoryBrickList.Where(item => item.Status == "P" && item.BrickName != "" && (item.ApprovedBySM == 2 || item.ApprovedBySM == 3 || item.ApprovedBySM == 4)).ToList();
            }
            else if (Text == "APPROVE" && (UserRole == "BUH" || UserRole == "Admin"))
            {
                filteredList = TeamRegionTerritoryBrickList.Where(item => item.Status == "P" && item.BrickName != "" && (item.ApprovedByBUH == 2 || item.ApprovedByBUH == 3)).ToList();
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
            dataTable.Columns.Add("TerritoryID", typeof(string));
            dataTable.Columns.Add("TerritoryName", typeof(string));
            dataTable.Columns.Add("BrickId", typeof(string));
            dataTable.Columns.Add("BrickName", typeof(string));
            dataTable.Columns.Add("SharePercentage", typeof(string));
            dataTable.Columns.Add("ChangeDescriptionSystemGenerated", typeof(string));
            dataTable.Columns.Add("DSMComments", typeof(string));
            dataTable.Columns.Add("RequestCreatedByDSMName", typeof(string));
            dataTable.Columns.Add("RequestCreatedOn", typeof(string));
            dataTable.Columns.Add("BSID", typeof(int));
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

            dataTable.Columns.Add("SelfTerritory", typeof(string));



            // Add rows to the DataTable
            foreach (var TeamDistrictTerritory in filteredList)
            {

                DataRow row = dataTable.NewRow();
                row["Compcode"] = TeamDistrictTerritory.Compcode;
                row["Teamid"] = TeamDistrictTerritory.Teamid;
                row["TerritoryID"] = TeamDistrictTerritory.TerritoryID;
               // row["TerritoryName"] = TeamDistrictTerritory.TerritoryName;
                row["BrickId"] = TeamDistrictTerritory.BrickId;
               // row["BrickName"] = TeamDistrictTerritory.Brick;
                row["SharePercentage"] = TeamDistrictTerritory.SharePercentage;
                row["ChangeDescriptionSystemGenerated"] = TeamDistrictTerritory.ChangeDescriptionSystemGenerated;
                row["DSMComments"] = TeamDistrictTerritory.DSMComments;
                row["RequestCreatedByDSMName"] = TeamDistrictTerritory.RequestCreatedByDSMName;
                row["RequestCreatedOn"] = TeamDistrictTerritory.RequestCreatedOn;
                row["BSID"] = TeamDistrictTerritory.BSID;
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

                row["SelfTerritory"] = TeamDistrictTerritory.SelfTerritory;

                dataTable.Rows.Add(row);

            }
            if (BrickShareComponent.UpdateApprovalStatusTerritoryBrick(dataTable, Text, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))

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
        public IActionResult UpdateApprovalStatusTerritoryBrickReplica([FromBody] List<BTeamTerritoriesModel> TeamRegionTerritoryBrickList, string Text)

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
            List<BTeamTerritoriesModel> filteredList = null;
            if (Text == "SUBMIT CHANGES FOR APPROVAL" || Text == "SUBMIT CHANGES AND APPROVED")
            {
                filteredList = TeamRegionTerritoryBrickList.Where(item => item.Status == "" && item.BrickName  != "" && item.ApprovedBySM == 0 && item.ApprovedByBUH == 0).ToList();
            }
            else if (Text == "APPROVE" && UserRole == "SM")
            {
                filteredList = TeamRegionTerritoryBrickList.Where(item => item.Status == "P" && item.BrickName != "" && (item.ApprovedBySM == 2 || item.ApprovedBySM == 3 || item.ApprovedBySM == 4)).ToList();
            }
            else if (Text == "APPROVE" && (UserRole == "BUH" || UserRole == "Admin"))
            {
                filteredList = TeamRegionTerritoryBrickList.Where(item => item.Status == "P" && item.BrickName != "" && (item.ApprovedByBUH == 2 || item.ApprovedByBUH == 3)).ToList();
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
            dataTable.Columns.Add("TerritoryID", typeof(string));
            dataTable.Columns.Add("TerritoryName", typeof(string));
            dataTable.Columns.Add("BrickId", typeof(string));
            dataTable.Columns.Add("BrickName", typeof(string));
            dataTable.Columns.Add("SharePercentage", typeof(string));
            dataTable.Columns.Add("ChangeDescriptionSystemGenerated", typeof(string));
            dataTable.Columns.Add("DSMComments", typeof(string));
            dataTable.Columns.Add("RequestCreatedByDSMName", typeof(string));
            dataTable.Columns.Add("RequestCreatedOn", typeof(string));
            dataTable.Columns.Add("BSID", typeof(int));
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

            dataTable.Columns.Add("SelfTerritory", typeof(string));



            // Add rows to the DataTable
            foreach (var TeamDistrictTerritory in filteredList)
            {

                DataRow row = dataTable.NewRow();
                row["Compcode"] = TeamDistrictTerritory.Compcode;
                row["Teamid"] = TeamDistrictTerritory.Teamid;
                row["TerritoryID"] = TeamDistrictTerritory.TerritoryID;
                // row["TerritoryName"] = TeamDistrictTerritory.TerritoryName;
                row["BrickId"] = TeamDistrictTerritory.BrickId;
                // row["BrickName"] = TeamDistrictTerritory.Brick;
                row["SharePercentage"] = TeamDistrictTerritory.SharePercentage;
                row["ChangeDescriptionSystemGenerated"] = TeamDistrictTerritory.ChangeDescriptionSystemGenerated;
                row["DSMComments"] = TeamDistrictTerritory.DSMComments;
                row["RequestCreatedByDSMName"] = TeamDistrictTerritory.RequestCreatedByDSMName;
                row["RequestCreatedOn"] = TeamDistrictTerritory.RequestCreatedOn;
                row["BSID"] = TeamDistrictTerritory.BSID;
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

                row["SelfTerritory"] = TeamDistrictTerritory.SelfTerritory;

                dataTable.Rows.Add(row);

            }
            if (BrickShareComponent.UpdateApprovalStatusTerritoryBrickReplica(dataTable, Text, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))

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


    }
}
