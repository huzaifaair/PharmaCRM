using CRM_V5_API.Models.Modules;
using CRM_V5_API.Models.Modules.Master;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using CRM_V5_API.Service;
using static CRM_V5_API.Models.Modules.Master.CustomerSalesComponent;
using System.Reflection.Emit;
using Newtonsoft.Json;
using static CRM_V5_API.Models.Modules.Master.SalesTargetComponent;
using System.Net;
using System.Text.Json.Nodes;
using System.Net.Http.Headers;
using static CRM_V5_API.Models.Modules.Master.MileagePolicyComponent;
using CRM_V5_API.Models.Modules.Setup;


namespace CRM_V5_API.Controllers.Moduels.Master
{

    [Produces("application/json")]
    [Route("api/MileagePolicy")]
    public class MileagePolicyController : Controller
    {

        public readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;

        public MileagePolicyController(IConfiguration configuration, ITokenService tokenService)
        {
            _configuration = configuration;
            _tokenService = tokenService;
        }

        [HttpGet("GetCity")]
        public IActionResult GetCity(string compCode)
        {
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            Utilities Utilities = new Utilities(_configuration);
            string Compcode = string.Empty;
            Compcode = Utilities.GetCompanyId(clientIP);


            DataTable CityData = MileagePolicyComponent.GetCityReport(Compcode, _configuration.GetConnectionString("ConnectionString").ToString());
            List<CityDataModel> CityList = new List<CityDataModel>();
            if (CityData.Rows.Count > 0)
            {
                for (int i = 0; i < CityData.Rows.Count; i++)
                {
                    CityDataModel ObjCityData = new CityDataModel();
                    ObjCityData.CityID = Convert.ToString(CityData.Rows[i]["CityID"]);
                    ObjCityData.CityName = Convert.ToString(CityData.Rows[i]["CityName"]);
                    CityList.Add(ObjCityData);

                }
                if (CityList.Count > 0)
                    return Ok(CityList);
                else
                {
                    return NotFound(new Response { StatusCode = 101, ErrorMessage = "No data found" });
                }
            }
            else
                return NotFound(new Response { StatusCode = 102, ErrorMessage = "Other Issue" });
        }


        [HttpPost("SaveMileagePolicy")]

        public IActionResult SaveMileagePolicy([FromBody] MileagePolicyData data)
        {

            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            var masterEFI = data.MasterEFI;

            if (masterEFI == null)
            {
                return BadRequest("No data received.");
            }

            Utilities Utilities = new Utilities(_configuration);
            string Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            string EntUser = Utilities.GetUserid(Prefix);
            string EntUserCode = Utilities.UserIdCode(Prefix);
            string EntTerm = Utilities.GetTerminalId(HttpContext);
            string EntTermIP = Utilities.GetTerminalIP(HttpContext);
            string EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
            string EntUserEmpName = Utilities.GetUserEmpName(Prefix);
            string EntDateTime = DateTime.Now.ToString("yyyy-MM-dd"); // Format as date only

            // Prepare main data table
            DataTable mainDataTable = new DataTable();
            mainDataTable.Columns.AddRange(new DataColumn[]
            {
                new DataColumn("Compcode", typeof(string)),
                new DataColumn("FromCityID", typeof(int)),
                new DataColumn("ToCityID", typeof(int)),
                new DataColumn("Distance", typeof(string)),
                new DataColumn("StatusCode", typeof(bool)),
                new DataColumn("LastSavedon", typeof(DateTime)),
                new DataColumn("LastSavedby", typeof(string)),
                new DataColumn("EntUser", typeof(string)),
                new DataColumn("EntTerm", typeof(string)),
                new DataColumn("EntUserCode", typeof(string)),
                new DataColumn("EntTermIP", typeof(string)),
                new DataColumn("EntUserEmpID", typeof(string)),
                new DataColumn("EntUserEmpName", typeof(string))
            });

            var mainRow = mainDataTable.NewRow();
                mainRow["Compcode"] = Compcode;
                mainRow["FromCityID"] = masterEFI.FromCityID;
                mainRow["ToCityID"] = masterEFI.ToCityID;
                mainRow["Distance"] = masterEFI.Distance;
                mainRow["StatusCode"] = masterEFI.StatusCode;
                mainRow["LastSavedon"] = masterEFI.LastSavedon;
                mainRow["LastSavedby"] = masterEFI.LastSavedby;
                mainRow["EntUser"] = EntUser;
                mainRow["EntUserCode"] = EntUserCode;
                mainRow["EntTerm"] = EntTerm;
                mainRow["EntTermIP"] = EntTermIP;
                mainRow["EntUserEmpID"] = EntUserEmpID;
                mainRow["EntUserEmpName"] = EntUserEmpName;

            mainDataTable.Rows.Add(mainRow);

            // Save to database
            string message;
            if (MileagePolicyComponent.SaveMileagePolicyData(mainDataTable, _configuration.GetConnectionString("ConnectionString"), out message))
            {
                response.IsValid = true;
                response.Message = message;
                return Ok(response);
            }
            else
            {
                response.IsValid = false;
                response.Message = "Failed";
                return Ok(response);
            }
        }

    }
}
