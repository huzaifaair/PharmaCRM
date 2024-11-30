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
    [Route("api/CustomerSales")]
    public class CustomerSalesController : Controller
    {
        public readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;
        public CustomerSalesController(IConfiguration configuration, ITokenService tokenService)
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

        [HttpGet("GetDistributor/{compCode}/{distributorTypeText}")]
        public IActionResult GetDistributor(string compCode, string distributorTypeText)
        {

            DataTable DistributorData = CustomerSalesComponent.GetdistributorReport(compCode, distributorTypeText, _configuration.GetConnectionString("ConnectionString").ToString());
            List<DistributorMMModel> DistributorList = new List<DistributorMMModel>();
            if (DistributorData.Rows.Count > 0)
            {
                for (int i = 0; i < DistributorData.Rows.Count; i++)
                {
                    DistributorMMModel ObjDistributorData = new DistributorMMModel();
                    ObjDistributorData.DistirbutorId = Convert.ToString(DistributorData.Rows[i]["DistirbutorId"]);
                    ObjDistributorData.Distributor = Convert.ToString(DistributorData.Rows[i]["Distributor"]);
                    DistributorList.Add(ObjDistributorData);

                }
                if (DistributorList.Count > 0)

                    return Ok(DistributorList);


                else
                {
                    return NotFound(new Response { StatusCode = 101, ErrorMessage = "No data found" });

                }

            }
            else
                return NotFound(new Response { StatusCode = 102, ErrorMessage = "Other Issue" });


        }


        [HttpGet("GetDistributorCustomer/{companyId}/{selectedDistributorType}/{selectedDistributor}/{value}")]

        public IActionResult GetDistributorCustomer(string companyId, string selectedDistributorType, string selectedDistributor, string value)
        {

            DataTable CustomerData = CustomerSalesComponent.GetdistributorCustomerReport(companyId, selectedDistributorType, selectedDistributor, value, _configuration.GetConnectionString("ConnectionString").ToString());
            List<DistributorCustomerMMModel> CustomerList = new List<DistributorCustomerMMModel>();
            if (CustomerData.Rows.Count > 0)
            {
                for (int i = 0; i < CustomerData.Rows.Count; i++)
                {
                    DistributorCustomerMMModel ObjCustomerData = new DistributorCustomerMMModel();
                    ObjCustomerData.id = Convert.ToString(CustomerData.Rows[i]["CustomerID"]);
                    ObjCustomerData.itemName = Convert.ToString(CustomerData.Rows[i]["Customer"]);
                    CustomerList.Add(ObjCustomerData);

                }
                if (CustomerList.Count > 0)

                    return Ok(CustomerList);


                else
                {
                    return NotFound(new Response { StatusCode = 101, ErrorMessage = "No data found" });


                }

            }
            else
                return NotFound(new Response { StatusCode = 102, ErrorMessage = "No data found" });


        }

        [HttpGet("GetDistributorBrick/{compCode}/{distributorType}/{distributorId}")]
        public IActionResult GetDistributorBrick(string compCode, string distributorType, string distributorId)
        {

            DataTable BrickData = CustomerSalesComponent.GetdistributorBrickReport(compCode, distributorType, distributorId, _configuration.GetConnectionString("ConnectionString").ToString());
            List<DistributorBrickMMModel> BrickList = new List<DistributorBrickMMModel>();
            if (BrickData.Rows.Count > 0)
            {
                for (int i = 0; i < BrickData.Rows.Count; i++)
                {
                    DistributorBrickMMModel ObjBrickData = new DistributorBrickMMModel();
                    ObjBrickData.id = Convert.ToString(BrickData.Rows[i]["BrickID"]);
                    ObjBrickData.itemName = Convert.ToString(BrickData.Rows[i]["Brick"]);
                    BrickList.Add(ObjBrickData);

                }
                if (BrickList.Count > 0)

                    return Ok(BrickList);


                else
                {
                    return NotFound(new Response { StatusCode = 101, ErrorMessage = "No data found" });


                }

            }
            else
                return NotFound(new Response { StatusCode = 102, ErrorMessage = "No data found" });


        }

        [HttpGet("GetTeam/{compCode}")]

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

            DataTable TeamData = CustomerSalesComponent.GetTeamReport(compCode, UserRole,EntUserEmpID, _configuration.GetConnectionString("ConnectionString").ToString());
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


        }


        [HttpGet("GetProduct/{teamids}")]

        public IActionResult GetProduct(string teamids)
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

            DataTable ProductData = CustomerSalesComponent.GetProductReport(Compcode, teamids, UserRole, EntUserEmpID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<ProductMMModel> ProductList = new List<ProductMMModel>();
            if (ProductData.Rows.Count > 0)
            {
                for (int i = 0; i < ProductData.Rows.Count; i++)
                {
                    ProductMMModel ObjCustomerData = new ProductMMModel();
                    ObjCustomerData.id = Convert.ToString(ProductData.Rows[i]["ProductId"]);
                    ObjCustomerData.itemName = Convert.ToString(ProductData.Rows[i]["Product"]);
                    ProductList.Add(ObjCustomerData);

                }
                if (ProductList.Count > 0)

                    return Ok(ProductList);


                else
                {
                    return NotFound(new Response { StatusCode = 101, ErrorMessage = "No data found" });


                }

            }
            else
                return NotFound(new Response { StatusCode = 102, ErrorMessage = "No data found" });


        }



        [HttpPost("GetCustomerSalesYTDReport")]
        public IActionResult GetCustomerSalesYTDReport([FromBody] JsonObject Json)
        {
            try
            {

                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string connectionString = _configuration.GetConnectionString("ConnectionString");
                CustomerSalesYTDReportDataModel incentiveData = JsonConvert.DeserializeObject<CustomerSalesYTDReportDataModel>(Json.ToString());

                // Extract data from the deserialized object
                string companyId = incentiveData.companyId;
                string SelectedFY = incentiveData.SelectedFY;
                string SelectedFM = incentiveData.SelectedFM;
                string SelectedTY = incentiveData.SelectedTY;
                string SelectedTM = incentiveData.SelectedTM;
                string SelectedDType = incentiveData.SelectedDType;
                if (SelectedDType == "---Select---")
                    SelectedDType = "0";
                string SelectedDId = incentiveData.SelectedDId;
                if (SelectedDId == null)
                    SelectedDId = "0";

                string SelectedCustId = incentiveData.SelectedCustId;
                if (SelectedCustId == null)
                    SelectedCustId = "0";
                string SelectedBrickId = incentiveData.SelectedBrickId;
                if (SelectedBrickId == null)
                    SelectedBrickId = "0";

                string SelectedTeamId = incentiveData.SelectedTeamId;
                string SelectedProductId = incentiveData.SelectedProductId;
                if (SelectedProductId == null)
                    SelectedProductId = "0";


                string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
                EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty, companyName = string.Empty;
                Utilities Utilities = new Utilities(_configuration);
                companyName = Utilities.GetCompanyName(clientIP);
                string Prefix = Utilities.GetPrefix(clientIP);
                EntUser = Utilities.GetUserid(Prefix);
                EntTerm = Utilities.GetTerminalId(HttpContext);
                EntTermIP = Utilities.GetTerminalIP(HttpContext);
                EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
                UserRole = Utilities.GetUserRole(Prefix);

                DataTable incentiveProcessDataTable = CustomerSalesComponent.GetCustomerSalesYtd(companyId,  SelectedFY, SelectedFM,SelectedTY,SelectedTM,SelectedDType,SelectedDId, SelectedCustId,SelectedBrickId,SelectedTeamId,SelectedProductId,UserRole,EntUserEmpID , _configuration.GetConnectionString("ConnectionString").ToString());


                byte[] fileBytes = null;

                fileBytes = ExcelReportServicesForCustomerSales.GenerateExcelReports(incentiveProcessDataTable,companyName,EntUser,EntTerm);


                
                if (fileBytes == null)
                {
                    return BadRequest("Error generating report.");
                }

                var content = new ByteArrayContent(fileBytes);
                content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = "CustomerSales.xlsx"
                };

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "CustomerSales.xlsx");
            }
            catch (Exception ex)
            {

                return StatusCode((int)HttpStatusCode.ExpectationFailed, "Error Occurred.");
            }
        }


    }
}
