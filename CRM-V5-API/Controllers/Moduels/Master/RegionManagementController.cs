using CRM_V5_API.App_Start;
using CRM_V5_API.Models.Modules.Master;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using CRM_V5_API.Models.Modules.Setup;
using static CRM_V5_API.Models.Modules.Master.RegionManagement;
using Softronic.ERP.Common;
using static StackExchange.Redis.Role;
using System.Diagnostics;
namespace CRM_V5_API.Controllers.Modules.Master
{

    [Produces("application/json")]
    [Route("api/RegionManagement")]

    public class RegionManagementController : Controller
    {
        public readonly IConfiguration _configuration;

        public RegionManagementController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        [HttpGet("GetTeamRegionTotalDistricts")]

        public async Task<int> GetTeamRegionTotalDistricts([FromBody] DistrictGridParams gridParams)
        {
            int Total = 0;
            Total = RegionManagement.GetTeamRegionDistrictCount(gridParams.selectedCompanyID, gridParams.selectedTeam, gridParams.ApprovalLevel, gridParams.UserID, gridParams.LoginUserRole, _configuration.GetConnectionString("ConnectionString").ToString());
            return Total;
        }

        [HttpPost("UpdateApprovalStatusRegionSM")]
        //[CheckSecurityRightsAttribute(Constants.RegionManagementSetup, Rights.Insert)]
        public IActionResult UpdateApprovalStatusRegionSM([FromBody] List<TeamRegionSMModel> TeamRegionSMModel)
        {


            APIResponse response = new APIResponse();
            string Message = "";
            //bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
            //if (!res)
            //{
            //    return Unauthorized("Unauthorized access.");
            //}



            if (TeamRegionSMModel == null || TeamRegionSMModel.Count == 0)
            {
                return BadRequest("No data received.");
            }

            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("Teamid", typeof(string));
            dataTable.Columns.Add("RegionID", typeof(string));
            dataTable.Columns.Add("SM", typeof(string));
            dataTable.Columns.Add("DID", typeof(int));
            dataTable.Columns.Add("BUHComments", typeof(string));
            dataTable.Columns.Add("RequestCreatedBy", typeof(string));
            dataTable.Columns.Add("RequestCreatedOn", typeof(string));


            // Add rows to the DataTable
            foreach (var TeamRegionSM in TeamRegionSMModel)
            {
                DataRow row = dataTable.NewRow();
                row["Compcode"] = TeamRegionSM.Compcode;
                row["Teamid"] = TeamRegionSM.Teamid;
                row["RegionID"] = TeamRegionSM.RegionID;
                row["SM"] = TeamRegionSM.SM;
                row["DID"] = TeamRegionSM.DID;
                row["BUHComments"] = TeamRegionSM.BUHComments;
                row["RequestCreatedBy"] = TeamRegionSM.RequestCreatedBy;
                row["RequestCreatedOn"] = TeamRegionSM.RequestCreatedOn;
                dataTable.Rows.Add(row);
            }



            if (RegionManagement.UpdateApprovalStatusRegionSM(dataTable, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))

            {
                response.IsValid = true;
                response.Message = "Record Approved successfully";
                return Ok(response);
            }
            else
            {
                response.IsValid = false;
                return Ok("Failed to Approved");
            }


        }

        [HttpPost("UpdateApprovalStatusRegionDistricts")]
        public IActionResult UpdateApprovalStatusRegionDistricts([FromBody] List<TeamRegionDistrictModel> TeamRegionDistrictModel)
        {


            APIResponse response = new APIResponse();
            string Message = "";
            //bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
            //if (!res)
            //{
            //    return Unauthorized("Unauthorized access.");
            //}



            if (TeamRegionDistrictModel == null || TeamRegionDistrictModel.Count == 0)
            {
                return BadRequest("No data received.");
            }

            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("Teamid", typeof(string));
            dataTable.Columns.Add("RegionID", typeof(string));
            dataTable.Columns.Add("District", typeof(string));
            dataTable.Columns.Add("DID", typeof(int));
            dataTable.Columns.Add("ChangeDescriptionSystemGenerated", typeof(string));
            dataTable.Columns.Add("BUHComments", typeof(string));
            dataTable.Columns.Add("RequestCreatedBy", typeof(string));
            dataTable.Columns.Add("RequestCreatedOn", typeof(string));


            // Add rows to the DataTable
            foreach (var TeamRegionDistrict in TeamRegionDistrictModel)
            {
                DataRow row = dataTable.NewRow();
                row["Compcode"] = TeamRegionDistrict.Compcode;
                row["Teamid"] = TeamRegionDistrict.Teamid;
                row["RegionID"] = TeamRegionDistrict.RegionID;
                row["District"] = TeamRegionDistrict.District;

                row["DID"] = TeamRegionDistrict.DID;
                row["ChangeDescriptionSystemGenerated"] = TeamRegionDistrict.ChangeDescriptionSystemGenerated;
                row["BUHComments"] = TeamRegionDistrict.BUHComments;
                row["RequestCreatedBy"] = TeamRegionDistrict.RequestCreatedBy;
                row["RequestCreatedOn"] = TeamRegionDistrict.RequestCreatedOn;


                dataTable.Rows.Add(row);
            }



            if (RegionManagement.UpdateApprovalStatusRegionDistricts(dataTable, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))

            {
                response.IsValid = true;
                response.Message = "Record Approved successfully";
                return Ok(response);
            }
            else
            {
                response.IsValid = false;
                return Ok("Failed to Approved");
            }


        }

        [HttpGet("GetTeamRegionDistricts")]
        public IActionResult GetTeamRegionDistricts([FromBody] DistrictGridParams gridParams)
        {

            if (gridParams.Expression == null || gridParams.Expression.Trim().Length <= 0)
                gridParams.Expression = "RegionID";

            if (gridParams.Direction == null || gridParams.Direction.Trim().Length <= 0)
                gridParams.Direction = "DESC";

            //in selected as "Un-Processed" so load order by EmpLoanID-Desc by default as LWID is 0 in this case and paging wouldn't work
            if (gridParams.ProcessStatus == 1 && gridParams.Expression == "DID")
            {
                gridParams.Expression = "RegionID";
                gridParams.Direction = "DESC";
            }

            //in selected as "Processed" so load order by LWID-Desc by default
            if (gridParams.ProcessStatus == 2 && gridParams.Expression == "RegionID")
            {
                gridParams.Expression = "DID";
                gridParams.Direction = "DESC";
            }


            DataTable TeamRegionDistricts = RegionManagement.GetTeamRegionDistricts(gridParams.selectedCompanyID, gridParams.selectedTeam, gridParams.ApprovalLevel, gridParams.UserID, gridParams.LoginUserRole, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TeamRegionDistrictModel> TeamRegionDistrictList = new List<TeamRegionDistrictModel>();

            if (TeamRegionDistricts.Rows.Count > 0) // Ensure there are at least two tables
            {
                DataTable District = TeamRegionDistricts;
                //DataTable SM = TeamRegionDistrictSM.Tables[1];

                if (District.Rows.Count > 0)
                {
                    for (int i = 0; i < District.Rows.Count; i++)
                    {
                        TeamRegionDistrictModel TeamRegionDistrict = new TeamRegionDistrictModel();
                        TeamRegionDistrict.Compcode = Convert.ToString(District.Rows[i]["Compcode"]);
                        TeamRegionDistrict.Teamid = Convert.ToString(District.Rows[i]["Teamid"]);
                        TeamRegionDistrict.RegionID = Convert.ToString(District.Rows[i]["RegionID"]);
                        TeamRegionDistrict.RegionName = Convert.ToString(District.Rows[i]["RegionName"]);

                        TeamRegionDistrict.District = Convert.ToString(District.Rows[i]["District"]);
                        TeamRegionDistrict.RegionAssignedto = Convert.ToString(District.Rows[i]["RegionAssignedto"]);
                        TeamRegionDistrict.ChangeDescriptionSystemGenerated = Convert.ToString(District.Rows[i]["ChangeDescriptionSystemGenerated"]);
                        TeamRegionDistrict.BUHComments = Convert.ToString(District.Rows[i]["BUHComments"]);
                        TeamRegionDistrict.RequestCreatedBy = Convert.ToString(District.Rows[i]["RequestCreatedBy"]);
                        TeamRegionDistrict.RequestCreatedOn = Convert.ToString(District.Rows[i]["RequestCreatedOn"]);
                        TeamRegionDistrict.DID = Convert.ToInt32(District.Rows[i]["DID"]);

                        TeamRegionDistrictList.Add(TeamRegionDistrict);

                    }

                    if (TeamRegionDistrictList.Count > 0)
                    {

                        return Ok(TeamRegionDistrictList);

                    }
                    else
                    {
                        return NotFound(new APIResponse { StatusCode = 100, Message = "No data found" });
                    }

                }
                else
                    return NotFound(new APIResponse { StatusCode = 100, Message = "No data found" });


            }
            else
            {
                return NotFound(new APIResponse { StatusCode = 100, Message = "Insufficient data tables found" });
            }
        }
        [CheckSecurityRights(Constants.RegionManagementSetup, Rights.View)]
        [HttpGet("GetTeamRegionBUH/{companyId}/{LoginEmpid}/{LoginUserid}/{LoginUserRole}")]

        public IActionResult GetTeamRegionBUH(string companyId, int LoginEmpid, string LoginUserid, string LoginUserRole)

        {
            DataTable TeamRegionBUH = RegionManagement.GetTeamRegionBUH(companyId, LoginEmpid, LoginUserid, LoginUserRole, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TeamBUHModel> TeamBUHModelList = new List<TeamBUHModel>();

            if (TeamRegionBUH.Rows.Count > 0) // Ensure there are at least two tables
            {
                for (int i = 0; i < TeamRegionBUH.Rows.Count; i++)
                {
                    TeamBUHModel TeamBUHModelObj = new TeamBUHModel();
                    TeamBUHModelObj.CompCode = Convert.ToString(TeamRegionBUH.Rows[i]["Compcode"]);
                    TeamBUHModelObj.EmpCode = Convert.ToString(TeamRegionBUH.Rows[i]["EmpCode"]);
                    TeamBUHModelObj.EmpName = Convert.ToString(TeamRegionBUH.Rows[i]["EmpName"]);
                    TeamBUHModelObj.EmpRole = Convert.ToString(TeamRegionBUH.Rows[i]["EmpRole"]);
                    TeamBUHModelList.Add(TeamBUHModelObj);

                }
                if (TeamBUHModelList.Count > 0)
                {
                    return Ok(TeamBUHModelList);
                }
                else
                {
                    return NotFound(new APIResponse { StatusCode = 100, Message = "No data found" });
                }
            }
            else
                return Ok(TeamBUHModelList);
        }

        [HttpGet("GetTeamRegionDistrictsSM/{companyId}/{teamId}/{LoginEmpid}/{LoginUserid}/{LoginUserRole}/{SelectedEmpID}")]
        public IActionResult GetTeamRegionDistrictsSM(string companyId, string teamId, int LoginEmpid, string LoginUserid, string LoginUserRole,int SelectedEmpID)

        {
            DataSet TeamRegionDistrictSM = RegionManagement.GetTeamRegionDistrictsSM(companyId, teamId, LoginEmpid, LoginUserid, LoginUserRole, SelectedEmpID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TeamRegionDistrictModel> TeamRegionDistrictSMList = new List<TeamRegionDistrictModel>();
            List<TeamRegionSMModel> TeamRegionSMList = new List<TeamRegionSMModel>();

            if (TeamRegionDistrictSM.Tables.Count >= 2) // Ensure there are at least two tables
            {
                DataTable District = TeamRegionDistrictSM.Tables[0];
                DataTable SM = TeamRegionDistrictSM.Tables[1];


                if (District.Rows.Count > 0)
                {
                    for (int i = 0; i < District.Rows.Count; i++)
                    {
                        TeamRegionDistrictModel TeamRegionDistrict = new TeamRegionDistrictModel();
                        TeamRegionDistrict.Compcode = Convert.ToString(District.Rows[i]["Compcode"]);
                        TeamRegionDistrict.Teamid = Convert.ToString(District.Rows[i]["Teamid"]);
                        TeamRegionDistrict.EmpID = Convert.ToInt32(District.Rows[i]["EmpID"]);
                        TeamRegionDistrict.RegionID = Convert.ToString(District.Rows[i]["RegionID"]);
                        TeamRegionDistrict.RegionName = Convert.ToString(District.Rows[i]["RegionName"]);
                        TeamRegionDistrict.DistrictId = Convert.ToString(District.Rows[i]["DistrictId"]);
                        TeamRegionDistrict.District = Convert.ToString(District.Rows[i]["District"]);
                        TeamRegionDistrict.RegionAssignedto = Convert.ToString(District.Rows[i]["RegionAssignedto"]);
                        TeamRegionDistrict.ChangeDescriptionSystemGenerated = Convert.ToString(District.Rows[i]["ChangeDescriptionSystemGenerated"]);
                        TeamRegionDistrict.BUHComments = Convert.ToString(District.Rows[i]["BUHComments"]);
                        TeamRegionDistrict.RequestCreatedBy = Convert.ToString(District.Rows[i]["RequestCreatedBy"]);
                        TeamRegionDistrict.RequestCreatedOn = Convert.ToString(District.Rows[i]["RequestCreatedOn"]);
                        TeamRegionDistrict.DID = Convert.ToInt32(District.Rows[i]["DID"]);
                        TeamRegionDistrict.Active = Convert.ToString(District.Rows[i]["Active"]);

                        TeamRegionDistrictSMList.Add(TeamRegionDistrict);

                    }
                    if (SM.Rows.Count > 0)
                    {
                        for (int i = 0; i < SM.Rows.Count; i++)
                        {
                            TeamRegionSMModel TeamRegionSM = new TeamRegionSMModel();
                            TeamRegionSM.Compcode = Convert.ToString(SM.Rows[i]["Compcode"]);
                            TeamRegionSM.Teamid = Convert.ToString(SM.Rows[i]["Teamid"]);
                            TeamRegionSM.EmpID = Convert.ToInt32(District.Rows[i]["EmpID"]);
                            TeamRegionSM.RegionID = Convert.ToString(SM.Rows[i]["RegionID"]);
                            TeamRegionSM.RegionName = Convert.ToString(SM.Rows[i]["RegionName"]);
                            TeamRegionSM.SMId = Convert.ToString(SM.Rows[i]["SMId"]);
                            TeamRegionSM.SM = Convert.ToString(SM.Rows[i]["SM"]);
                            TeamRegionSM.Allocatedwef = Convert.ToString(SM.Rows[i]["Allocatedwef"]);
                            TeamRegionSM.Deallocatedwef = Convert.ToString(SM.Rows[i]["Deallocatedwef"]);
                            TeamRegionSM.BUHComments = Convert.ToString(SM.Rows[i]["BUHComments"]);
                            TeamRegionSM.RequestCreatedBy = Convert.ToString(SM.Rows[i]["RequestCreatedBy"]);
                            TeamRegionSM.RequestCreatedOn = Convert.ToString(SM.Rows[i]["RequestCreatedOn"]);
                            TeamRegionSM.DID = Convert.ToInt32(SM.Rows[i]["DID"]);
                            TeamRegionSM.Active = Convert.ToString(SM.Rows[i]["Active"]);

                            TeamRegionSMList.Add(TeamRegionSM);



                        }

                    }
                    if (TeamRegionDistrictSMList.Count > 0 && TeamRegionSMList.Count > 0)
                    {

                        return Ok(new { TeamRegionDistrictSMList, TeamRegionSMList });
                    }
                    else
                    {
                        return NotFound(new APIResponse { StatusCode = 100, Message = "No data found" });
                    }

                }
                else
                    return Ok(new { TeamRegionDistrictSMList, TeamRegionSMList });


            }
            else
            {
                return NotFound(new APIResponse { StatusCode = 100, Message = "Insufficient data tables found" });
            }
        }

        [HttpGet("GetTeamRegionDistricts/{companyId}/{teamId}/{RegionID}/{Operation}/{SelectedEmpID}")]
        public IActionResult GetTeamRegionDistricts(string companyId, string teamId, string RegionID, string Operation,int SelectedEmpID)
        {


            DataTable TeamRegionDistrict = RegionManagement.GetTeamRegionDistricts(companyId, teamId, RegionID, Operation, SelectedEmpID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<RegionDistrictsModel> TeamRegionDistrictsList = new List<RegionDistrictsModel>();
            if (TeamRegionDistrict.Rows.Count > 0)
            {
                for (int i = 0; i < TeamRegionDistrict.Rows.Count; i++)
                {
                    RegionDistrictsModel ObjTeamRegionDistricts = new RegionDistrictsModel();
                    ObjTeamRegionDistricts.Compcode = Convert.ToString(TeamRegionDistrict.Rows[i]["Compcode"]);
                    ObjTeamRegionDistricts.Teamid = Convert.ToString(TeamRegionDistrict.Rows[i]["Teamid"]);
                    ObjTeamRegionDistricts.EmpID = Convert.ToInt32(TeamRegionDistrict.Rows[i]["Empid"]);
                    ObjTeamRegionDistricts.RegionID = Convert.ToString(TeamRegionDistrict.Rows[i]["RegionID"]);
                    ObjTeamRegionDistricts.DistrictId = Convert.ToString(TeamRegionDistrict.Rows[i]["DistrictId"]);
                    ObjTeamRegionDistricts.BUHComments = Convert.ToString(TeamRegionDistrict.Rows[i]["BUHComments"]);
                    ObjTeamRegionDistricts.District = Convert.ToString(TeamRegionDistrict.Rows[i]["District"]);
                    ObjTeamRegionDistricts.Allocatedwef = Convert.ToString(TeamRegionDistrict.Rows[i]["Allocatedwef"]);
                    ObjTeamRegionDistricts.Deallocatedwef = Convert.ToString(TeamRegionDistrict.Rows[i]["Deallocatedwef"]);
                    ObjTeamRegionDistricts.DID = Convert.ToInt32(TeamRegionDistrict.Rows[i]["DID"]);
                    ObjTeamRegionDistricts.LastSavedDate = Convert.ToString(TeamRegionDistrict.Rows[i]["LastSavedDate"]);
                    ObjTeamRegionDistricts.EntUser = Convert.ToString(TeamRegionDistrict.Rows[i]["EntUser"]);
                    ObjTeamRegionDistricts.EntTerm = Convert.ToString(TeamRegionDistrict.Rows[i]["EntTerm"]);
                    ObjTeamRegionDistricts.Active = Convert.ToBoolean(TeamRegionDistrict.Rows[i]["Active"]);
                    ObjTeamRegionDistricts.Operation = Convert.ToString(TeamRegionDistrict.Rows[i]["Operation"]);
                    ObjTeamRegionDistricts.AllDistrictDID = Convert.ToString(TeamRegionDistrict.Rows[i]["AllDistrictDID"]);
                    ObjTeamRegionDistricts.AllDistrict = Convert.ToString(TeamRegionDistrict.Rows[i]["AllDistrict"]);
                    ObjTeamRegionDistricts.LastSavedby = Convert.ToString(TeamRegionDistrict.Rows[i]["LastSavedby"]);
                    ObjTeamRegionDistricts.LastSavedon = Convert.ToString(TeamRegionDistrict.Rows[i]["LastSavedon"]);
                    TeamRegionDistrictsList.Add(ObjTeamRegionDistricts);

                }
                if (TeamRegionDistrictsList.Count > 0)

                    return Ok(TeamRegionDistrictsList);

                else
                {
                    return NotFound(new APIResponse { StatusCode = 100, Message = "No data found" });
                }

            }
            else
                //return NotFound(new APIResponse { StatusCode = 100, Message = "No data found" });
                return Ok(TeamRegionDistrictsList);


        }


        [HttpGet("GetTeamRegionSM/{companyId}/{teamId}/{RegionID}/{Operation}/{SelectedEmpID}")]
        public IActionResult GetTeamRegionSM(string companyId, string teamId, string RegionID, string Operation,int SelectedEmpID)
        {
            //string apiKey = HttpContext.Request.Headers["ApiKey"];
            // string Message = "";
            //bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
            //if (!res)
            //{
            //    return Unauthorized("Unauthorized access.");
            //}
            DataTable TeamRegionSM = RegionManagement.GetTeamRegionSM(companyId, teamId, RegionID, Operation, SelectedEmpID,_configuration.GetConnectionString("ConnectionString").ToString());
            List<RegionSMsModel> TeamRegionSMsList = new List<RegionSMsModel>();
            if (TeamRegionSM.Rows.Count > 0)
            {
                for (int i = 0; i < TeamRegionSM.Rows.Count; i++)
                {
                    RegionSMsModel ObjTeamRegionSMs = new RegionSMsModel();

                    ObjTeamRegionSMs.Compcode = Convert.ToString(TeamRegionSM.Rows[i]["Compcode"]);
                    ObjTeamRegionSMs.SMEmpCode = Convert.ToString(TeamRegionSM.Rows[i]["SMEmpCode"]);
                    ObjTeamRegionSMs.SMEmpName = Convert.ToString(TeamRegionSM.Rows[i]["SMEmpName"]);

                    ObjTeamRegionSMs.Teamid = Convert.ToString(TeamRegionSM.Rows[i]["Teamid"]);
                    ObjTeamRegionSMs.RegionID = Convert.ToString(TeamRegionSM.Rows[i]["RegionID"]);
                    ObjTeamRegionSMs.EmpID = Convert.ToInt32(TeamRegionSM.Rows[i]["Empid"]);
                    ObjTeamRegionSMs.Allocatedwef = Convert.ToString(TeamRegionSM.Rows[i]["Allocatedwef"]);
                    ObjTeamRegionSMs.Deallocatedwef = Convert.ToString(TeamRegionSM.Rows[i]["Deallocatedwef"]);
                    ObjTeamRegionSMs.EntUser = Convert.ToString(TeamRegionSM.Rows[i]["EntUser"]);
                    ObjTeamRegionSMs.EntdateTime = Convert.ToString(TeamRegionSM.Rows[i]["EntdateTime"]);
                    ObjTeamRegionSMs.BUHComments = Convert.ToString(TeamRegionSM.Rows[i]["BUHComments"]);
                    ObjTeamRegionSMs.LastSavedDate = Convert.ToString(TeamRegionSM.Rows[i]["LastSavedDate"]);
                    ObjTeamRegionSMs.DID = Convert.ToInt32(TeamRegionSM.Rows[i]["DID"]);
                    ObjTeamRegionSMs.Active = Convert.ToBoolean(TeamRegionSM.Rows[i]["Active"]);
                    ObjTeamRegionSMs.Operation = Convert.ToString(TeamRegionSM.Rows[i]["Operation"]);
                    ObjTeamRegionSMs.AllSM = Convert.ToString(TeamRegionSM.Rows[i]["AllSM"]);
                    ObjTeamRegionSMs.AllSMDID = Convert.ToString(TeamRegionSM.Rows[i]["AllSMDID"]);
                    ObjTeamRegionSMs.Allallocatedwef = Convert.ToString(TeamRegionSM.Rows[i]["Allallocatedwef"]);
                    ObjTeamRegionSMs.Alldeallocatedwef = Convert.ToString(TeamRegionSM.Rows[i]["Alldeallocatedwef"]);
                    ObjTeamRegionSMs.LastSavedby = Convert.ToString(TeamRegionSM.Rows[i]["LastSavedby"]);
                    ObjTeamRegionSMs.LastSavedon = Convert.ToString(TeamRegionSM.Rows[i]["LastSavedon"]);

                    TeamRegionSMsList.Add(ObjTeamRegionSMs);

                }
                if (TeamRegionSMsList.Count > 0)

                    return Ok(TeamRegionSMsList);

                else
                {
                    return NotFound(new APIResponse { StatusCode = 100, Message = "No data found" });
                }

            }
            else
                return Ok(TeamRegionSMsList);


        }

        [HttpPost("DeleteRegionSMs")]
        public IActionResult DeleteRegionSMs([FromBody] int DID)

        {
            //string apiKey = HttpContext.Request.Headers["ApiKey"];
            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

            string Message = "";
            //bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
            //if (!res)
            //{
            //    return Unauthorized("Unauthorized access.");
            //}



            string Compcode = "", EntUser = "", EntTerm = "";
            Utilities Utilities = new Utilities(_configuration);
            Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            EntUser = Utilities.GetUserid(Prefix);
            EntTerm = Utilities.GetTerminalId(HttpContext);




            if (RegionManagement.DeleteRegionSMs(DID, EntUser, EntTerm, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))

            {
                response.IsValid = true;
                response.Message = Message;
                return Ok(response);
            }
            else
            {
                response.IsValid = false;
                return Ok("Failed to Delete District");
            }


        }


        [HttpPost("DeleteRegionDistricts")]
        public IActionResult DeleteRegionDistricts([FromBody] int DID)

        {
            //string apiKey = HttpContext.Request.Headers["ApiKey"];
            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

            string Message = "";
            //bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
            //if (!res)
            //{
            //    return Unauthorized("Unauthorized access.");
            //}



            string Compcode = "", EntUser = "", EntTerm = "";
            Utilities Utilities = new Utilities(_configuration);
            Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            EntUser = Utilities.GetUserid(Prefix);
            EntTerm = Utilities.GetTerminalId(HttpContext);




            if (RegionManagement.DeleteRegionDistricts(DID, EntUser, EntTerm, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))

            {
                response.IsValid = true;
                response.Message = Message;
                return Ok(response);
            }
            else
            {
                response.IsValid = false;
                return Ok("Failed to Delete District");
            }
        }

        [CheckSecurityRights(Constants.RegionManagementSetup, Rights.Insert)]
        [HttpPost("SaveRegionDistricts")]
        public IActionResult SaveRegionDistricts([FromBody] List<RegionDistrictsModel> listRegionDistricts, string Operation)

        {

            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

            string Message = "";




            if (listRegionDistricts == null || listRegionDistricts.Count == 0)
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
            dataTable.Columns.Add("EmpID", typeof(int));
            dataTable.Columns.Add("RegionID", typeof(string));
            dataTable.Columns.Add("DistrictId", typeof(string));
            dataTable.Columns.Add("DID", typeof(int));
            dataTable.Columns.Add("Allocatedwef", typeof(string));
            dataTable.Columns.Add("Deallocatedwef", typeof(string));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("EntUserEmpID", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("Active", typeof(bool));
            dataTable.Columns.Add("Operation", typeof(string));
            dataTable.Columns.Add("BUHComments", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("UserRole", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));
            dataTable.Columns.Add("LastSavedDate", typeof(string));






            // Add rows to the DataTable
            foreach (var regionDistricts in listRegionDistricts)
            {
                DataRow row = dataTable.NewRow();
                row["Compcode"] = Compcode;
                row["Teamid"] = regionDistricts.Teamid;
                row["EmpID"] = regionDistricts.EmpID;
                row["RegionID"] = regionDistricts.RegionID;
                row["DistrictId"] = regionDistricts.DistrictId;
                row["DID"] = regionDistricts.DID;
                row["Allocatedwef"] = regionDistricts.Allocatedwef;
                row["Deallocatedwef"] = regionDistricts.Deallocatedwef;
                row["BUHComments"] = regionDistricts.BUHComments;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["Active"] = regionDistricts.Active;
                row["LastSavedDate"] = regionDistricts.LastSavedDate;
                row["Operation"] = regionDistricts.Operation;
                row["EntUserEmpID"] = EntUserEmpID;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["UserRole"] = "(" + UserRole + ")";
                row["EntUserEmpName"] = EntUserEmpName + " (" + UserRole + ")";

                dataTable.Rows.Add(row);
            }

            DataTable TeamRegionDistrict = RegionManagement.SaveRegionDistricts(dataTable, Operation, _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            List<RegionDistrictsModel> TeamRegionDistrictsList = new List<RegionDistrictsModel>();
            //if (RegionManagement.SaveRegionDistricts(dataTable, Operation, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))
            if (TeamRegionDistrict.Rows.Count >= 0)
            {

                for (int i = 0; i < TeamRegionDistrict.Rows.Count; i++)
                {
                    RegionDistrictsModel ObjTeamRegionDistricts = new RegionDistrictsModel();
                    ObjTeamRegionDistricts.Compcode = Convert.ToString(TeamRegionDistrict.Rows[i]["Compcode"]);
                    ObjTeamRegionDistricts.Teamid = Convert.ToString(TeamRegionDistrict.Rows[i]["Teamid"]);
                    ObjTeamRegionDistricts.EmpID = Convert.ToInt16(TeamRegionDistrict.Rows[i]["EmpID"]);
                    ObjTeamRegionDistricts.RegionID = Convert.ToString(TeamRegionDistrict.Rows[i]["RegionID"]);
                    ObjTeamRegionDistricts.DistrictId = Convert.ToString(TeamRegionDistrict.Rows[i]["DistrictId"]);
                    ObjTeamRegionDistricts.BUHComments = Convert.ToString(TeamRegionDistrict.Rows[i]["BUHComments"]);
                    ObjTeamRegionDistricts.District = Convert.ToString(TeamRegionDistrict.Rows[i]["District"]);
                    ObjTeamRegionDistricts.Allocatedwef = Convert.ToString(TeamRegionDistrict.Rows[i]["Allocatedwef"]);
                    ObjTeamRegionDistricts.Deallocatedwef = Convert.ToString(TeamRegionDistrict.Rows[i]["Deallocatedwef"]);
                    ObjTeamRegionDistricts.DID = Convert.ToInt32(TeamRegionDistrict.Rows[i]["DID"]);
                    ObjTeamRegionDistricts.LastSavedDate = Convert.ToString(TeamRegionDistrict.Rows[i]["LastSavedDate"]);
                    ObjTeamRegionDistricts.EntUser = Convert.ToString(TeamRegionDistrict.Rows[i]["EntUser"]);
                    ObjTeamRegionDistricts.EntTerm = Convert.ToString(TeamRegionDistrict.Rows[i]["EntTerm"]);
                    ObjTeamRegionDistricts.Active = Convert.ToBoolean(TeamRegionDistrict.Rows[i]["Active"]);
                    ObjTeamRegionDistricts.Operation = Convert.ToString(TeamRegionDistrict.Rows[i]["Operation"]);
                    ObjTeamRegionDistricts.AllDistrict = Convert.ToString(TeamRegionDistrict.Rows[i]["AllDistrict"]);
                    ObjTeamRegionDistricts.LastSavedby = Convert.ToString(TeamRegionDistrict.Rows[i]["LastSavedby"]);
                    ObjTeamRegionDistricts.LastSavedon = Convert.ToString(TeamRegionDistrict.Rows[i]["LastSavedon"]);
                    TeamRegionDistrictsList.Add(ObjTeamRegionDistricts);

                }

                response.IsValid = true;
                response.Message = "Successful";
                return Ok(new SaveRegionDistrictsResponse { Response = response, TeamRegionDistrictsList = TeamRegionDistrictsList });
                // return Ok(response, TeamRegionDistrictsList);
            }
            else
            {
                response.IsValid = false;
                response.Message = "Failed";
                return Ok(new SaveRegionDistrictsResponse { Response = response, TeamRegionDistrictsList = TeamRegionDistrictsList });
                //return Ok("Failed to insert/update District");
            }


        }
        [HttpPost]
        [Route("SaveRegionSMs")]
        public IActionResult SaveRegionSMs([FromBody] List<RegionSMsModel> listRegionSM, string Operation)

        {
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            APIResponse response = new APIResponse();
            string Message = "";


            string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
            EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty;
            Utilities Utilities = new Utilities(_configuration);
            //Compcode = Utilities.GetCompanyName(clientIP);
            Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            EntUser = Utilities.GetUserid(Prefix);
            EntTerm = Utilities.GetTerminalId(HttpContext);
            EntTermIP = Utilities.GetTerminalIP(HttpContext);
            EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
            UserRole = Utilities.GetUserRole(Prefix);
            EntUserEmpName = Utilities.GetUserEmpName(Prefix);
            EntUserCode = Utilities.UserIdCode(Prefix);

            if (listRegionSM == null || listRegionSM.Count == 0)
            {
                return BadRequest("No data received.");
            }

            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("Teamid", typeof(string));
            dataTable.Columns.Add("EmpID", typeof(int));
            dataTable.Columns.Add("RegionID", typeof(string));
            dataTable.Columns.Add("SMEmpCode", typeof(string));
            dataTable.Columns.Add("SMEmpName", typeof(string));
            dataTable.Columns.Add("DID", typeof(int));
            dataTable.Columns.Add("Allocatedwef", typeof(string));
            dataTable.Columns.Add("Deallocatedwef", typeof(string));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("BUHComments", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntdateTime", typeof(string));
            dataTable.Columns.Add("Active", typeof(bool));
            dataTable.Columns.Add("Operation", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("EntUserEmpID", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("UserRole", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));
            dataTable.Columns.Add("LastSavedby", typeof(string));
            dataTable.Columns.Add("LastSavedon", typeof(string));
            dataTable.Columns.Add("LastSavedDate", typeof(string));




            // Add rows to the DataTable
            foreach (var regionSMs in listRegionSM)
            {
                DataRow row = dataTable.NewRow();
                row["Compcode"] = Compcode;
                row["Teamid"] = regionSMs.Teamid;
                row["EmpID"] = regionSMs.EmpID;
                row["RegionID"] = regionSMs.RegionID;
                row["SMEmpCode"] = regionSMs.SMEmpCode;
                row["SMEmpName"] = regionSMs.SMEmpName;
                row["DID"] = regionSMs.DID;
                row["Allocatedwef"] = regionSMs.Allocatedwef;
                row["Deallocatedwef"] = regionSMs.Deallocatedwef;
                row["EntUser"] = EntUser;
                row["EntTerm"] = EntTerm;
                row["EntdateTime"] = regionSMs.EntdateTime;
                row["BUHComments"] = regionSMs.BUHComments;
                row["LastSavedDate"] = regionSMs.LastSavedDate;
                row["Active"] = regionSMs.Active;
                row["Operation"] = regionSMs.Operation;
                row["EntUserEmpID"] = EntUserEmpID;
                row["EntTermIP"] = EntTermIP;
                row["EntUserCode"] = EntUserCode;
                row["UserRole"] = UserRole;
                row["LastSavedby"] = regionSMs.LastSavedby;
                row["LastSavedon"] = regionSMs.LastSavedon;
                row["EntUserEmpName"] = EntUserEmpName + " (" + UserRole + ")";
                dataTable.Rows.Add(row);

            }
            //

            DataTable TeamRegionSM = RegionManagement.SaveRegionSMs(dataTable, Operation, _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            List<RegionSMsModel> TeamRegionSMsList = new List<RegionSMsModel>();

            //if (RegionManagement.SaveRegionDistricts(dataTable, Operation, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))
            if (TeamRegionSM.Rows.Count >= 0)
            {

                for (int i = 0; i < TeamRegionSM.Rows.Count; i++)
                {
                    RegionSMsModel ObjTeamRegionSMs = new RegionSMsModel();
                    ObjTeamRegionSMs.Compcode = Convert.ToString(TeamRegionSM.Rows[i]["Compcode"]);
                    ObjTeamRegionSMs.SMEmpCode = Convert.ToString(TeamRegionSM.Rows[i]["SMEmpCode"]);
                    ObjTeamRegionSMs.SMEmpName = Convert.ToString(TeamRegionSM.Rows[i]["SMEmpName"]);
                    ObjTeamRegionSMs.EmpID = Convert.ToInt16(TeamRegionSM.Rows[i]["EmpID"]);

                    ObjTeamRegionSMs.Teamid = Convert.ToString(TeamRegionSM.Rows[i]["Teamid"]);
                    ObjTeamRegionSMs.RegionID = Convert.ToString(TeamRegionSM.Rows[i]["RegionID"]);

                    ObjTeamRegionSMs.Allocatedwef = Convert.ToString(TeamRegionSM.Rows[i]["Allocatedwef"]);
                    ObjTeamRegionSMs.Deallocatedwef = Convert.ToString(TeamRegionSM.Rows[i]["Deallocatedwef"]);
                    ObjTeamRegionSMs.EntUser = Convert.ToString(TeamRegionSM.Rows[i]["EntUser"]);
                    ObjTeamRegionSMs.EntdateTime = Convert.ToString(TeamRegionSM.Rows[i]["EntdateTime"]);
                    ObjTeamRegionSMs.BUHComments = Convert.ToString(TeamRegionSM.Rows[i]["BUHComments"]);
                    ObjTeamRegionSMs.LastSavedDate = Convert.ToString(TeamRegionSM.Rows[i]["LastSavedDate"]);
                    ObjTeamRegionSMs.DID = Convert.ToInt32(TeamRegionSM.Rows[i]["DID"]);
                    ObjTeamRegionSMs.Active = Convert.ToBoolean(TeamRegionSM.Rows[i]["Active"]);
                    ObjTeamRegionSMs.Operation = Convert.ToString(TeamRegionSM.Rows[i]["Operation"]);
                    ObjTeamRegionSMs.AllSM = Convert.ToString(TeamRegionSM.Rows[i]["AllSM"]);
                    ObjTeamRegionSMs.Allallocatedwef = Convert.ToString(TeamRegionSM.Rows[i]["Allallocatedwef"]);
                    ObjTeamRegionSMs.Alldeallocatedwef = Convert.ToString(TeamRegionSM.Rows[i]["Alldeallocatedwef"]);
                    ObjTeamRegionSMs.LastSavedby = Convert.ToString(TeamRegionSM.Rows[i]["LastSavedby"]);
                    ObjTeamRegionSMs.LastSavedon = Convert.ToString(TeamRegionSM.Rows[i]["LastSavedon"]);

                    TeamRegionSMsList.Add(ObjTeamRegionSMs);

                }

                response.IsValid = true;
                response.Message = "Successful";
                return Ok(new SaveRegionSMResponse { Response = response, TeamRegionSMsList = TeamRegionSMsList });
                // return Ok(response, TeamRegionDistrictsList);
            }
            else
            {
                response.IsValid = false;
                response.Message = "Successful";
                return Ok(new SaveRegionSMResponse { Response = response, TeamRegionSMsList = TeamRegionSMsList });
                //return Ok("Failed to insert/update District");
            }


        }
        [HttpGet("GetDistricts/{companyId}/{teamId}/{RegionID}/{DistrictID}/{SelectedEmpID}")]

        public IActionResult GetDistricts(string companyId, string teamId, string RegionID, string DistrictID,int SelectedEmpID)
        {
            //string apiKey = HttpContext.Request.Headers["ApiKey"];
            //string Message = "";
            //bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
            //if (!res)
            //{
            //    return Unauthorized("Unauthorized access.");
            //}
            DataTable Districts = RegionManagement.GetDistricts(companyId, teamId, RegionID, DistrictID, SelectedEmpID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<DistrictModel> DistrictsList = new List<DistrictModel>();
            if (Districts.Rows.Count > 0)
            {
                for (int i = 0; i < Districts.Rows.Count; i++)
                {
                    DistrictModel objDistrict = new DistrictModel();
                    objDistrict.DistrictId = Convert.ToString(Districts.Rows[i]["DistrictId"]);
                    objDistrict.DistrictName = Convert.ToString(Districts.Rows[i]["DistrictName"]);
                    //objDistrict.TeamId = Convert.ToString(Districts.Rows[i]["TeamId"]);
                    // objDistrict.RegionId = Convert.ToString(Districts.Rows[i]["RegionId"]);
                    DistrictsList.Add(objDistrict);

                }
                if (DistrictsList.Count > 0)

                    return Ok(DistrictsList);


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