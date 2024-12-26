using CRM_V5_API.Models.Modules;
using CRM_V5_API.Models.Modules.Master;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Reflection;
using CRM_V5_API.Models.Modules.Setup;
using System.Security.Cryptography;
using CRM_V5_API.Service;
using static CRM_V5_API.Models.Modules.Master.TerritoryManagementComponent;
using static CRM_V5_API.Models.Modules.Setup.BrandGroupComponent;
using static CRM_V5_API.Models.Modules.Master.IncentivePolicyManagement;

namespace CRM_V5_API.Controllers.Moduels.Setup
{
    [Produces("application/json")]
    [Route("api/BrandGroup")]
    public class BrandGroupController : Controller
    {
        public readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;

        public BrandGroupController(IConfiguration configuration, ITokenService tokenService)
        {
            _configuration = configuration;
            _tokenService = tokenService;
        }

        [HttpGet("GetBrandGroup/{companyId}")]
        public IActionResult GetBrandGroup(string companyId)

        {
            DataTable TeamTerritoryDSM = BrandGroupComponent.GetBrandGroup(companyId, _configuration.GetConnectionString("ConnectionString").ToString());
            List<BrandGroupModel> TeamDSMModelList = new List<BrandGroupModel>();

            if (TeamTerritoryDSM.Rows.Count > 0) // Ensure there are at least two tables
            {
                for (int i = 0; i < TeamTerritoryDSM.Rows.Count; i++)
                {
                    BrandGroupModel TeamDSMModelObj = new BrandGroupModel();
                    TeamDSMModelObj.Compcode  = Convert.ToString(TeamTerritoryDSM.Rows[i]["Compcode"]);
                    TeamDSMModelObj.id = Convert.ToString(TeamTerritoryDSM.Rows[i]["BrandGroupId"]);
                    TeamDSMModelObj.Name = Convert.ToString(TeamTerritoryDSM.Rows[i]["BrandGroupName"]);
                    TeamDSMModelObj.Active = Convert.ToBoolean(TeamTerritoryDSM.Rows[i]["Active"]);
                    TeamDSMModelObj.EntUser  = Convert.ToString(TeamTerritoryDSM.Rows[i]["UserId"]);
                    TeamDSMModelObj.EntUserEmpID  = Convert.ToString(TeamTerritoryDSM.Rows[i]["UserEmpId"]);
                    TeamDSMModelObj.EntUserEmpName  = Convert.ToString(TeamTerritoryDSM.Rows[i]["UserEmpName"]);
                    TeamDSMModelObj.EntUserCode  = Convert.ToString(TeamTerritoryDSM.Rows[i]["UserEmpCode"]);
                    TeamDSMModelObj.EntTerm = Convert.ToString(TeamTerritoryDSM.Rows[i]["EntTerminal"]);
                    TeamDSMModelObj.EntTermIP  = Convert.ToString(TeamTerritoryDSM.Rows[i]["EntTerminalIP"]);
                    TeamDSMModelObj.EntDate  = Convert.ToString(TeamTerritoryDSM.Rows[i]["EntDate"]);
                    TeamDSMModelObj.Maxid = Convert.ToString(TeamTerritoryDSM.Rows[i]["MaxBrandGroupId"]);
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


        [HttpPost("SaveBrandGroup")]
        public IActionResult SaveBrandGroup([FromBody]  string ID, string Name, bool Active  )
        {

            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

            string MaxBrandGroupId = ID;

            string Message = "";

            //if (DSMEmployeeTypeData == null)
            //{
            //    return BadRequest("No data received.");
            //}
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


            bool Status = BrandGroupComponent.InsertBrandGroup(Compcode, ID, Name, Active, EntUser, EntUserEmpID, EntUserEmpName,EntUserCode  , EntTerm, EntTermIP, MaxBrandGroupId,"Insert" , _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            if (Status)
            {

                response.IsValid = true;
                response.Message = Message;
                return Ok(response);

            }
            else
            {
                response.IsValid = false;
                response.Message = "Failed";
                return Ok(response);

            }


        }


        [HttpPost("UpdateBrandGroup")]
        public IActionResult UpdateBrandGroup([FromBody] string ID, string Name, bool Active,string BId)
        {

            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

            string MaxBrandGroupId = ID;

            string Message = "";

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


            bool Status = BrandGroupComponent.UpdateBrandGroup(Compcode, BId, Name, Active, EntUser, EntUserEmpID, EntUserEmpName, EntUserCode, EntTerm, EntTermIP, MaxBrandGroupId, "Update", _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            if (Status)
            {

                response.IsValid = true;
                response.Message = Message;
                return Ok(response);

            }
            else
            {
                response.IsValid = false;
                response.Message = "Failed";
                return Ok(response);

            }


        }


        [HttpPost("DeleteBrandGroup")]
        public IActionResult DeleteBrandGroup([FromBody] string ID)
        {

            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

            string MaxBrandGroupId = ID;

            string Message = "";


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


            bool Status = BrandGroupComponent.DeleteBrandGroup(Compcode, ID, "", false, EntUser, EntUserEmpID, EntUserEmpName, EntUserCode, EntTerm, EntTermIP, "", "Delete", _configuration.GetConnectionString("ConnectionString").ToString(), out Message);
            if (Status)
            {

                response.IsValid = true;
                response.Message = Message;
                return Ok("Success");

            }
            else
            {
                response.IsValid = false;
                response.Message = "Failed";
                return Ok("Failed");

            }


        }


    }
}
