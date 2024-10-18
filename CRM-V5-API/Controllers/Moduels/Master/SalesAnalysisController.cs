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

namespace CRM_V5_API.Controllers.Moduels.Master
{

    [Produces("application/json")]
    [Route("api/SalesAnalysis")]
    public class SalesAnalysisController : Controller
    {
        public readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;

        public SalesAnalysisController(IConfiguration configuration, ITokenService tokenService)
        {
            _configuration = configuration;
            _tokenService = tokenService;
        }

        [HttpGet("GetFiscalYear")]
        public IActionResult GetFiscalYear(string compCode)
        {
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            Utilities Utilities = new Utilities(_configuration);
            string Compcode = string.Empty;
            Compcode = Utilities.GetCompanyId(clientIP);


            DataTable YearData = CustomerSalesComponent.GetFiscalYearReport(Compcode, _configuration.GetConnectionString("ConnectionString").ToString());
            List<FiscalYearMMModel> YearList = new List<FiscalYearMMModel>();
            if (YearData.Rows.Count > 0)
            {
                for (int i = 0; i < YearData.Rows.Count; i++)
                {
                    FiscalYearMMModel ObjDistributorData = new FiscalYearMMModel();
                    ObjDistributorData.FiscalYearId = Convert.ToString(YearData.Rows[i]["FiscalYearId"]);
                    ObjDistributorData.FiscalYear = Convert.ToString(YearData.Rows[i]["FiscalYear"]);
                    YearList.Add(ObjDistributorData);

                }
                if (YearList.Count > 0)
                    return Ok(YearList);
                else
                {
                    return NotFound(new Response { StatusCode = 101, ErrorMessage = "No data found" });
                }
            }
            else
                return NotFound(new Response { StatusCode = 102, ErrorMessage = "Other Issue" });
        }

        [HttpGet("GetTeam")]

        public IActionResult GetTeam(string compCode)
        {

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

            DataTable TeamData = CustomerSalesComponent.GetTeamReport(Compcode, UserRole, EntUserEmpID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TeamMMModel> TeamList = new List<TeamMMModel>();
            if (TeamData.Rows.Count > 0)
            {
                for (int i = 0; i < TeamData.Rows.Count; i++)
                {
                    TeamMMModel ObjCustomerData = new TeamMMModel();
                    ObjCustomerData.id = Convert.ToString(TeamData.Rows[i]["TeamId"]);
                    ObjCustomerData.itemName = Convert.ToString(TeamData.Rows[i]["TeamName"]);
                    TeamList.Add(ObjCustomerData);

                }
                if (TeamList.Count > 0)

                    return Ok(TeamList);

                else
                {
                    return NotFound(new Response { StatusCode = 101, ErrorMessage = "No data found" });

                }
            }
            else
                return NotFound(new Response { StatusCode = 102, ErrorMessage = "No data found" });

        }//GetTeam End
    }
}
