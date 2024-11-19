using CRM_V5_API.Models.Modules;
using CRM_V5_API.Models.Modules.Master;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using CRM_V5_API.Service;
using System.Reflection.Emit;
using Newtonsoft.Json;
using static CRM_V5_API.Models.Modules.Master.SalesTargetComponent;
using System.Net;
using System.Text.Json.Nodes;
using System.Net.Http.Headers;
using static CRM_V5_API.Models.Modules.Master.SalesAnalysisComponent;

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


            DataTable YearData = SalesAnalysisComponent.GetFiscalYearReport(Compcode, _configuration.GetConnectionString("ConnectionString").ToString());
            List<FiscalYearModel> YearList = new List<FiscalYearModel>();
            if (YearData.Rows.Count > 0)
            {
                for (int i = 0; i < YearData.Rows.Count; i++)
                {
                    FiscalYearModel ObjDistributorData = new FiscalYearModel();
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

            DataTable TeamData = SalesAnalysisComponent.GetTeamReport(Compcode, UserRole, EntUserEmpID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TeamModel> TeamList = new List<TeamModel>();
            if (TeamData.Rows.Count > 0)
            {
                for (int i = 0; i < TeamData.Rows.Count; i++)
                {
                    TeamModel ObjCustomerData = new TeamModel();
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

        [HttpGet("GetRegion/{TeamId}")]
        public IActionResult GetRegion(string TeamId)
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

            DataTable RegionData = SalesAnalysisComponent.GetRegionReport(Compcode,TeamId, UserRole, EntUserEmpID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<RegionModel> RegionList = new List<RegionModel>();
            if (RegionData.Rows.Count > 0)
            {
                for (int i = 0; i < RegionData.Rows.Count; i++)
                {
                    RegionModel ObjCustomerData = new RegionModel();
                    ObjCustomerData.id = Convert.ToString(RegionData.Rows[i]["RegionId"]);
                    ObjCustomerData.itemName = Convert.ToString(RegionData.Rows[i]["RegionName"]);
                    RegionList.Add(ObjCustomerData);

                }
                if (RegionList.Count > 0)

                    return Ok(RegionList);

                else
                {
                    return NotFound(new Response { StatusCode = 101, ErrorMessage = "No data found" });

                }
            }
            else
                return NotFound(new Response { StatusCode = 102, ErrorMessage = "No data found" });

        }//GetRegion End


        [HttpGet("GetDistrict/{TeamId}/{RegionId}")]
        public IActionResult GetDistrict(string TeamId, string RegionId)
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

            DataTable DistrictData = SalesAnalysisComponent.GetDistrictReport(Compcode, TeamId,RegionId, UserRole, EntUserEmpID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<DistrictModel> DistrictList = new List<DistrictModel>();
            if (DistrictData.Rows.Count > 0)
            {
                for (int i = 0; i < DistrictData.Rows.Count; i++)
                {
                    DistrictModel ObjCustomerData = new DistrictModel();
                    ObjCustomerData.id = Convert.ToString(DistrictData.Rows[i]["DistrictId"]);
                    ObjCustomerData.itemName = Convert.ToString(DistrictData.Rows[i]["DistrictName"]);
                    DistrictList.Add(ObjCustomerData);

                }
                if (DistrictList.Count > 0)

                    return Ok(DistrictList);

                else
                {
                    return NotFound(new Response { StatusCode = 101, ErrorMessage = "No data found" });

                }
            }
            else
                return NotFound(new Response { StatusCode = 102, ErrorMessage = "No data found" });

        }//GetDistrict End

        [HttpGet("GetTerritory/{TeamId}/{RegionId}/{DistrictId}")]

        public IActionResult GetTerritory(string TeamId, string RegionId,string DistrictId)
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

            DataTable TerritoryData = SalesAnalysisComponent.GetTerritoryReport(Compcode, TeamId, RegionId, DistrictId, UserRole, EntUserEmpID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<TerritoryModel> TerritoryList = new List<TerritoryModel>();
            if (TerritoryData.Rows.Count > 0)
            {
                for (int i = 0; i < TerritoryData.Rows.Count; i++)
                {
                    TerritoryModel ObjCustomerData = new TerritoryModel();
                    ObjCustomerData.id = Convert.ToString(TerritoryData.Rows[i]["TerritoryId"]);
                    ObjCustomerData.itemName = Convert.ToString(TerritoryData.Rows[i]["TerritoryName"]);
                    TerritoryList.Add(ObjCustomerData);

                }
                if (TerritoryList.Count > 0)

                    return Ok(TerritoryList);

                else
                {
                    return NotFound(new Response { StatusCode = 101, ErrorMessage = "No data found" });

                }
            }
            else
                return NotFound(new Response { StatusCode = 102, ErrorMessage = "No data found" });

        }//GetTerittory End

        [HttpGet("GetCities")]

        public IActionResult GetCities()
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

            DataTable CitiesData = SalesAnalysisComponent.GetCitiesReport(Compcode, _configuration.GetConnectionString("ConnectionString").ToString());
            List<CitiesModel> CitiesList = new List<CitiesModel>();
            if (CitiesData.Rows.Count > 0)
            {
                for (int i = 0; i < CitiesData.Rows.Count; i++)
                {
                    CitiesModel ObjCustomerData = new CitiesModel();
                    ObjCustomerData.id = Convert.ToInt32(CitiesData.Rows[i]["CityId"]);
                    ObjCustomerData.itemName = Convert.ToString(CitiesData.Rows[i]["City"]);
                    CitiesList.Add(ObjCustomerData);

                }
                if (CitiesList.Count > 0)

                    return Ok(CitiesList);

                else
                {
                    return NotFound(new Response { StatusCode = 101, ErrorMessage = "No data found" });

                }
            }
            else
                return NotFound(new Response { StatusCode = 102, ErrorMessage = "No data found" });

        }//GetCities End

        [HttpGet("GetDistributor/{DistributorType}")]
        public IActionResult GetDistributor(string DistributorType)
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

            DataTable DistributorData = SalesAnalysisComponent.GetDistributorReport(Compcode,DistributorType, _configuration.GetConnectionString("ConnectionString").ToString());
            List<DistributorModel> DistributorList = new List<DistributorModel>();
            if (DistributorData.Rows.Count > 0)
            {
                for (int i = 0; i < DistributorData.Rows.Count; i++)
                {
                    DistributorModel ObjCustomerData = new DistributorModel();
                    ObjCustomerData.id = Convert.ToString(DistributorData.Rows[i]["DistirbutorId"]);
                    ObjCustomerData.itemName = Convert.ToString(DistributorData.Rows[i]["Distributor"]);
                    DistributorList.Add(ObjCustomerData);

                }
                if (DistributorList.Count > 0)

                    return Ok(DistributorList);

                else
                {
                    return NotFound(new Response { StatusCode = 101, ErrorMessage = "No data found" });

                }
            }
            else
                return NotFound(new Response { StatusCode = 102, ErrorMessage = "No data found" });

        }//GetDistributor End

        [HttpGet("GetDistributorBrick/{distributorType}/{distributorId}")]
        public IActionResult GetDistributorBrick(string distributorType, string distributorId)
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

            DataTable BrickData = CustomerSalesComponent.GetdistributorBrickReport(Compcode, distributorType, distributorId, _configuration.GetConnectionString("ConnectionString").ToString());
            List<DistributorBrickModel> BrickList = new List<DistributorBrickModel>();
            if (BrickData.Rows.Count > 0)
            {
                for (int i = 0; i < BrickData.Rows.Count; i++)
                {
                    DistributorBrickModel ObjBrickData = new DistributorBrickModel();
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

        [HttpGet("GetDistributorCustomer/{selectedDistributorType}/{selectedDistributor}/{brickIds}")]

        public IActionResult GetDistributorCustomer(string companyId, string selectedDistributorType, string selectedDistributor, string brickIds)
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

            DataTable CustomerData = CustomerSalesComponent.GetdistributorCustomerReport(Compcode, selectedDistributorType, selectedDistributor, brickIds, _configuration.GetConnectionString("ConnectionString").ToString());
            List<DistributorCustomerModel> CustomerList = new List<DistributorCustomerModel>();
            if (CustomerData.Rows.Count > 0)
            {
                for (int i = 0; i < CustomerData.Rows.Count; i++)
                {
                    DistributorCustomerModel ObjCustomerData = new DistributorCustomerModel();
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


        [HttpGet("GetBrandGroup/{selectedCompany}")]

        public IActionResult GetBrandGroup(string selectedCompany)
        {

            DataTable BrandGroupData = SalesAnalysisComponent.GetBrandGroupReport(selectedCompany, _configuration.GetConnectionString("ConnectionString").ToString());
            List<BrandGroupModel> BrandGroupList = new List<BrandGroupModel>();
            if (BrandGroupData.Rows.Count > 0)
            {
                for (int i = 0; i < BrandGroupData.Rows.Count; i++)
                {
                    BrandGroupModel ObjCustomerData = new BrandGroupModel();
                    ObjCustomerData.id = Convert.ToString(BrandGroupData.Rows[i]["BrandGroupId"]);
                    ObjCustomerData.itemName = Convert.ToString(BrandGroupData.Rows[i]["BrandGroupName"]);
                    BrandGroupList.Add(ObjCustomerData);

                }
                if (BrandGroupList.Count > 0)

                    return Ok(BrandGroupList);


                else
                {
                    return NotFound(new Response { StatusCode = 101, ErrorMessage = "No data found" });


                }

            }
            else
                return NotFound(new Response { StatusCode = 102, ErrorMessage = "No data found" });


        }

        [HttpGet("GetBrand/{selectedCompany}")]

        public IActionResult GetBrand(string selectedCompany)
        {

            DataTable BrandData = SalesAnalysisComponent.GetBrandReport(selectedCompany, _configuration.GetConnectionString("ConnectionString").ToString());
            List<BrandModel> BrandList = new List<BrandModel>();
            if (BrandData.Rows.Count > 0)
            {
                for (int i = 0; i < BrandData.Rows.Count; i++)
                {
                    BrandModel ObjCustomerData = new BrandModel();
                    ObjCustomerData.id = Convert.ToString(BrandData.Rows[i]["BrandId"]);
                    ObjCustomerData.itemName = Convert.ToString(BrandData.Rows[i]["BrandName"]);
                    BrandList.Add(ObjCustomerData);

                }
                if (BrandList.Count > 0)

                    return Ok(BrandList);


                else
                {
                    return NotFound(new Response { StatusCode = 101, ErrorMessage = "No data found" });


                }

            }
            else
                return NotFound(new Response { StatusCode = 102, ErrorMessage = "No data found" });


        }

        [HttpGet("GetComapny")]

        public IActionResult GetComapny()
        {

            DataTable CompanyData = SalesAnalysisComponent.GetCompanyReport(_configuration.GetConnectionString("ConnectionString").ToString());
            List<CompanyModel> CompanyList = new List<CompanyModel>();
            if (CompanyData.Rows.Count > 0)
            {
                for (int i = 0; i < CompanyData.Rows.Count; i++)
                {
                    CompanyModel ObjCustomerData = new CompanyModel();
                    ObjCustomerData.CompCode = Convert.ToString(CompanyData.Rows[i]["CompCode"]);
                    ObjCustomerData.CompanyName = Convert.ToString(CompanyData.Rows[i]["CompanyName"]);
                    CompanyList.Add(ObjCustomerData);

                }
                if (CompanyList.Count > 0)

                    return Ok(CompanyList);


                else
                {
                    return NotFound(new Response { StatusCode = 101, ErrorMessage = "No data found" });


                }

            }
            else
                return NotFound(new Response { StatusCode = 102, ErrorMessage = "No data found" });


        }

        [HttpGet("GetProduct/{SelectedCompany}/{SelectedBrandIds}/{SelectedBrandGroupIds}/{SelectedTeamsId}")]

        public IActionResult GetProduct(string SelectedCompany, string SelectedBrandIds, string SelectedBrandGroupIds, string SelectedTeamsId)
        {

            DataTable ProductData = SalesAnalysisComponent.GetProductReport(SelectedCompany, SelectedBrandIds, SelectedBrandGroupIds, SelectedTeamsId, _configuration.GetConnectionString("ConnectionString").ToString());
            List<ProductModel> ProductList = new List<ProductModel>();
            if (ProductData.Rows.Count > 0)
            {
                for (int i = 0; i < ProductData.Rows.Count; i++)
                {
                    ProductModel ObjCustomerData = new ProductModel();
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


        [HttpPost("GetSalesWeeklyReport")]
        public IActionResult GetSalesWeeklyReport([FromBody] JsonObject Json)
        {
            try
            {

                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string connectionString = _configuration.GetConnectionString("ConnectionString");
                WeeklySalesReportDataModel incentiveData = JsonConvert.DeserializeObject<WeeklySalesReportDataModel>(Json.ToString());

                // Extract data from the deserialized object
                string companyId = incentiveData.companyId;
                string SelectedFY = incentiveData.SelectedFY;
                string SelectedFM = incentiveData.SelectedFM;
                string SelectedTY = incentiveData.SelectedTY;
                string SelectedTM = incentiveData.SelectedTM;
                string SelectedTeamId = incentiveData.SelectedTeamId;
                string SelectedRegionId = incentiveData.SelectedRegionId;
                string SelectedDistrictId = incentiveData.SelectedDistrictId;
                string SelectedTerritoryId = incentiveData.SelectedTerritoryId;
                string SelectedCityId = incentiveData.SelectedCityId;
                string SelectedDistributorType = incentiveData.SelectedDistributorType;
                if (SelectedDistributorType == "---Select---")
                    SelectedDistributorType = "0";

                string SelectedDistributorId = incentiveData.SelectedDistributorId;
                string SelectedBrickId = incentiveData.SelectedBrickId;

                if (!(SelectedBrickId != null ))
                    SelectedBrickId = "0";

                string SelectedCustomerId = incentiveData.SelectedCustomerId;
                string SelectedCompanyId = incentiveData.SelectedCompanyId;
                string SelectedBrandGroupId = incentiveData.SelectedBrandGroupId;
                string SelectedBrandId = incentiveData.SelectedBrandId;
                string SelectedProductId = incentiveData.SelectedProductId;
                string SelectedSales = incentiveData.SelectedSales;
                string SelectedGroup1 = incentiveData.SelectedGroup1;
                string SelectedGroup2 = incentiveData.SelectedGroup2;
                string SelectedGroup3 = incentiveData.SelectedGroup3;
                string SelectedGroup4 = incentiveData.SelectedGroup4;


                DateTime dtFromDate = new DateTime(Convert.ToInt32(SelectedFY), Convert.ToInt32(SelectedFM), 01);
                DateTime dtToDate = new DateTime(Convert.ToInt32(SelectedTY), Convert.ToInt32(SelectedTM), DateTime.DaysInMonth(Convert.ToInt32(SelectedTY), Convert.ToInt32(SelectedTM)));


                //string SelectedDType = incentiveData.SelectedDType;
                //if (SelectedDType == "---Select---")
                //    SelectedDType = "0";
                //string SelectedDId = incentiveData.SelectedDId;
                //string SelectedCustId = incentiveData.SelectedCustId;
                //if (SelectedCustId == null)
                //    SelectedCustId = "0";
                //string SelectedBrickId = incentiveData.SelectedBrickId;
                //string SelectedTeamId = incentiveData.SelectedTeamId;
                //string SelectedProductId = incentiveData.SelectedProductId;
                //if (SelectedProductId == null)
                //    SelectedProductId = "0";


                string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
                EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty, companyName = string.Empty;
                Utilities Utilities = new Utilities(_configuration);
                companyName = Utilities.GetCompanyName(clientIP);
                string Prefix = Utilities.GetPrefix(clientIP);
                EntUser = Utilities.GetUserid(Prefix);
                EntTerm = Utilities.GetTerminalId(HttpContext);
                EntTermIP = Utilities.GetTerminalIP(HttpContext);

                DataTable incentiveProcessDataTable = SalesAnalysisComponent.GetWeeklySales(dtFromDate, dtToDate,SelectedTeamId,SelectedRegionId,SelectedDistributorId,SelectedTerritoryId,SelectedCityId,SelectedDistributorType,SelectedDistrictId,SelectedBrickId,SelectedCustomerId,SelectedCompanyId,SelectedBrandGroupId,SelectedBrandId,SelectedProductId,SelectedGroup1,SelectedGroup2,SelectedGroup3,SelectedGroup4,SelectedSales , _configuration.GetConnectionString("ConnectionString").ToString());


                byte[] fileBytes = null;

                fileBytes = ExcelReportServicesForWeeklySales.GenerateExcelReports(incentiveProcessDataTable, companyName, EntUser, EntTerm);



                if (fileBytes == null)
                {
                    return BadRequest("Error generating report.");
                }

                var content = new ByteArrayContent(fileBytes);
                content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = "SalesAnalysisWeekly.xlsx"
                };

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "SalesAnalysisWeekly.xlsx");
            }
            catch (Exception ex)
            {

                return StatusCode((int)HttpStatusCode.ExpectationFailed, "Error Occurred.");
            }
        }



    }
}
