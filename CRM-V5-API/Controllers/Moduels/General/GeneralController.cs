using CRM_V5_API.Models.Modules;
using CRM_V5_API.Models.Modules.Master;
using Microsoft.AspNetCore.Mvc;
using static CRM_V5_API.Models.General.GeneralComponent;
using System.Data;
using CRM_V5_API.Models.General;
using CRM_V5_API.Controllers.Lookup;
using Newtonsoft.Json;
using System.Net;
using SoftronicServices;
using CRM_V5_API.Models.Modules.Setup;

namespace CRM_V5_API.Controllers.Moduels.General
{// new change
    [Produces("application/json")]
    [Route("api/General")]
    ///hhhh
    public class GeneralController : Controller
    {
        public readonly IConfiguration _configuration;

        public GeneralController(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        [HttpGet("GetEmployees/{companyId}/{Type}/{TeamId}/{Empid}")]
        public IActionResult GetEmployees(string companyId, int Type, string TeamId, string Empid)
        {

            DataTable Employees = GeneralComponent.GetEmployees(companyId, Type, TeamId, Empid, _configuration.GetConnectionString("ConnectionString").ToString());
            List<GeneralComponent.EmployeeModel> EmployeeList = new List<GeneralComponent.EmployeeModel>();
            if (Employees.Rows.Count > 0)
            {
                for (int i = 0; i < Employees.Rows.Count; i++)
                {
                    EmployeeModel ObjEmployee = new EmployeeModel();
                    ObjEmployee.EmpCode = Convert.ToString(Employees.Rows[i]["EmpCode"]);
                    ObjEmployee.EmpName = Convert.ToString(Employees.Rows[i]["EmpName"]);
                    ObjEmployee.DOJ = Convert.ToString(Employees.Rows[i]["DOJ"]);
                    EmployeeList.Add(ObjEmployee);

                }
                if (EmployeeList.Count > 0)

                    return Ok(EmployeeList);


                else
                {
                    return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


                }

            }
            else
                return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


        }

        [HttpGet("GetDesignation/{companyid}/{EmployeeTypeCode}/{FiscalYearcode}/{TeamId}")]
        public IActionResult GetDesignation(string companyId, string EmployeeTypeCode, string FiscalYearcode, string TeamId)
        {

            DataTable Designations = GeneralComponent.GetDesignation(companyId, EmployeeTypeCode, FiscalYearcode, TeamId, _configuration.GetConnectionString("ConnectionString").ToString());
            List<GeneralComponent.DesignationModel> DesignationsList = new List<GeneralComponent.DesignationModel>();
            if (Designations.Rows.Count > 0)
            {
                for (int i = 0; i < Designations.Rows.Count; i++)
                {
                    DesignationModel ObjDesignations = new DesignationModel();
                    ObjDesignations.dsgid = Convert.ToInt32(Designations.Rows[i]["dsgid"]);
                    ObjDesignations.dsgName = Convert.ToString(Designations.Rows[i]["dsgName"]);
                    DesignationsList.Add(ObjDesignations);

                }
                if (DesignationsList.Count > 0)

                    return Ok(DesignationsList);


                else
                {
                    return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


                }

            }
            else
                return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


        }

        [HttpGet("GetDesignationExpensePolicy/{companyid}")]
        public IActionResult GetDesignationExpensePolicy(string companyId)
        {

            DataTable Designations = GeneralComponent.GetDesignationExpensePolicy(companyId, _configuration.GetConnectionString("ConnectionString").ToString());
            List<GeneralComponent.DesignationModel> DesignationsList = new List<GeneralComponent.DesignationModel>();
            if (Designations.Rows.Count > 0)
            {
                for (int i = 0; i < Designations.Rows.Count; i++)
                {
                    DesignationModel ObjDesignations = new DesignationModel();
                    ObjDesignations.dsgid = Convert.ToInt32(Designations.Rows[i]["dsgid"]);
                    ObjDesignations.dsgName = Convert.ToString(Designations.Rows[i]["dsgName"]);
                    DesignationsList.Add(ObjDesignations);

                }
                if (DesignationsList.Count > 0)

                    return Ok(DesignationsList);


                else
                {
                    return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


                }

            }
            else
                return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


        }

        [HttpGet("GetProvinceExpensePolicy/{companyid}")]
        public IActionResult GetProvinceExpensePolicy(string companyId)
        {

            DataTable Provinces = GeneralComponent.GetProvinceExpensePolicy(companyId, _configuration.GetConnectionString("ConnectionString").ToString());
            List<GeneralComponent.ProvinceModel> ProvincesList = new List<GeneralComponent.ProvinceModel>();
            if (Provinces.Rows.Count > 0)
            {
                for (int i = 0; i < Provinces.Rows.Count; i++)
                {
                    ProvinceModel ObjProvinces = new ProvinceModel();
                    ObjProvinces.ProvinceID = Convert.ToInt32(Provinces.Rows[i]["ProvinceID"]);
                    ObjProvinces.ProvinceName = Convert.ToString(Provinces.Rows[i]["ProvinceName"]);
                    ProvincesList.Add(ObjProvinces);

                }
                if (ProvincesList.Count > 0)

                    return Ok(ProvincesList);


                else
                {
                    return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


                }

            }
            else
                return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


        }




        [HttpGet("GetCityExpensePolicy/{companyid}/{provinceId}")]
        public IActionResult GetCityExpensePolicy(string companyId,int provinceid)
        {

            DataTable Cities = GeneralComponent.GetCityExpensePolicy(companyId, provinceid, _configuration.GetConnectionString("ConnectionString").ToString());
            List<GeneralComponent.CitiesModel> CitiesList = new List<GeneralComponent.CitiesModel>();
            if (Cities.Rows.Count > 0)
            {
                for (int i = 0; i < Cities.Rows.Count; i++)
                {
                    CitiesModel ObjCities = new CitiesModel();
                    ObjCities.id = Convert.ToInt32(Cities.Rows[i]["CityID"]);
                    ObjCities.itemName = Convert.ToString(Cities.Rows[i]["CityName"]);
                    CitiesList.Add(ObjCities);

                }
                if (CitiesList.Count > 0)

                    return Ok(CitiesList);


                else
                {
                    return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


                }

            }
            else
                return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


        }



        [HttpGet("GetAllowanceExpensePolicy/{companyid}")]
        public IActionResult GetAllowanceExpensePolicy(string companyId)
        {

            DataTable Allowances = GeneralComponent.GetAllowanceExpensePolicy(companyId, _configuration.GetConnectionString("ConnectionString").ToString());
            List<GeneralComponent.AllowanceModel> AllowancesList = new List<GeneralComponent.AllowanceModel>();
            if (Allowances.Rows.Count > 0)
            {
                for (int i = 0; i < Allowances.Rows.Count; i++)
                {
                    AllowanceModel ObjAllowances = new AllowanceModel();
                    ObjAllowances.allowanceID = Convert.ToInt32(Allowances.Rows[i]["allowanceID"]);
                    ObjAllowances.AllowanceName = Convert.ToString(Allowances.Rows[i]["AllowanceName"]);
                    AllowancesList.Add(ObjAllowances);

                }
                if (AllowancesList.Count > 0)

                    return Ok(AllowancesList);


                else
                {
                    return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


                }

            }
            else
                return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


        }



        [HttpGet("GetBrandGroups/{companyId}/{FiscalYearCode}/{TeamID}")]
        //[CheckSecurityRightsAttribute(Constants.RegionManagementSetup, Rights.Insert)]
        public IActionResult GetBrandGroups(string companyId, string FiscalYearCode, int TeamID)
        {

            DataTable BrandGroups = GeneralComponent.GetBrandGroups(companyId, FiscalYearCode, TeamID, _configuration.GetConnectionString("ConnectionString").ToString());
            
                List<IDNameDataModelMS> BrandGroupList = new List<IDNameDataModelMS>();
                if (BrandGroups.Rows.Count > 0)
                {
                    for (int i = 0; i < BrandGroups.Rows.Count; i++)
                    {
                        IDNameDataModelMS ObjTeam = new IDNameDataModelMS();
                        ObjTeam.id = Convert.ToString(BrandGroups.Rows[i]["ProductGroupId"]);
                        ObjTeam.itemName = Convert.ToString(BrandGroups.Rows[i]["ProductGroup"]);
                    BrandGroupList.Add(ObjTeam);

                    }
                    if (BrandGroupList.Count >= 0)

                        return Ok(BrandGroupList);


                    else
                    {
                        return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });

                    }

                }
                else
                    return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });
            


        }

        [HttpGet("GetVacantTeams/{companyId}/{selectedEmployee}/{Type}/{LoginEmpID}/{LoginUserRole}")]
        //[CheckSecurityRightsAttribute(Constants.RegionManagementSetup, Rights.Insert)]
        public IActionResult GetVacantTeams(string companyId, string selectedEmployee, int Type,int LoginEmpID,string LoginUserRole)
        {

            DataTable Teams = GeneralComponent.GetVacantTeams(companyId, selectedEmployee, Type, LoginEmpID, LoginUserRole,_configuration.GetConnectionString("ConnectionString").ToString());
            if (Type == 4 || Type == 5 || Type == 6)
            {
                List<IDNameDataModelMS> TeamList = new List<IDNameDataModelMS>();
                if (Teams.Rows.Count > 0)
                {
                    for (int i = 0; i < Teams.Rows.Count; i++)
                    {
                        IDNameDataModelMS ObjTeam = new IDNameDataModelMS();
                        ObjTeam.id = Convert.ToString(Teams.Rows[i]["TeamId"]);
                        ObjTeam.itemName = Convert.ToString(Teams.Rows[i]["Name"]);
                        TeamList.Add(ObjTeam);

                    }
                    if (TeamList.Count > 0)

                        return Ok(TeamList);


                    else
                    {
                        return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });

                    }

                }
                else
                    return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });
            }
            else
            {
                List<TeamModel> TeamList = new List<TeamModel>();
                if (Teams.Rows.Count > 0)
                {
                    for (int i = 0; i < Teams.Rows.Count; i++)
                    {
                        TeamModel Team = new TeamModel();
                        Team.TeamId = Convert.ToString(Teams.Rows[i]["TeamId"]);
                        Team.Name = Convert.ToString(Teams.Rows[i]["Name"]);
                        TeamList.Add(Team);

                    }
                    if (TeamList.Count > 0)

                        return Ok(TeamList);


                    else
                    {
                        return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });

                    }

                }
                else
                    return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });
            }


        }



        [HttpGet("GetTeams/{companyId}/{selectedEmployee}/{Type}/{LoginEmpID?}/{LoginUserRole?}")]
        //[CheckSecurityRightsAttribute(Constants.RegionManagementSetup, Rights.Insert)]
        public IActionResult GetTeams(string companyId,string selectedEmployee, int Type, int LoginEmpID = 0, string LoginUserRole = "")
        {

           DataTable Teams = GeneralComponent.GetTeams(companyId, selectedEmployee, Type, LoginEmpID, LoginUserRole,_configuration.GetConnectionString("ConnectionString").ToString());
            if (Type == 4 || Type == 5 || Type == 6 || Type == 15)
            {
                List<IDNameDataModelMS> TeamList = new List<IDNameDataModelMS>();
                if (Teams.Rows.Count > 0)
                {
                    for (int i = 0; i < Teams.Rows.Count; i++)
                    {
                        IDNameDataModelMS ObjTeam = new IDNameDataModelMS();
                        ObjTeam.id = Convert.ToString(Teams.Rows[i]["TeamId"]);
                        ObjTeam.itemName = Convert.ToString(Teams.Rows[i]["Name"]);
                        TeamList.Add(ObjTeam);

                    }
                    if (TeamList.Count > 0)

                        return Ok(TeamList);


                    else
                    {
                        return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });

                    }

                }
                else
                    return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });
            }
            else
            {
                List<TeamModel> TeamList = new List<TeamModel>();
                if (Teams.Rows.Count > 0)
                {
                    for (int i = 0; i < Teams.Rows.Count; i++)
                    {
                        TeamModel Team = new TeamModel();
                        Team.TeamId = Convert.ToString(Teams.Rows[i]["TeamId"]);
                        Team.Name = Convert.ToString(Teams.Rows[i]["Name"]);
                        TeamList.Add(Team);

                    }
                    if (TeamList.Count > 0)

                        return Ok(TeamList);


                    else
                    {
                        return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });

                    }

                }
                else
                    return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });
            }


        }




        [HttpGet("GetRole/{compCode}/{Teams}")]
        public IActionResult GetRole(string compCode, string Teams)
        {

            DataTable Teamsdb = GeneralComponent.GetRole(compCode, Teams, _configuration.GetConnectionString("ConnectionString").ToString());
            List<FiscalYearModel> FiscalYearList = new List<FiscalYearModel>();
            List<IDNameDataModelRole> TeamList = new List<IDNameDataModelRole>();
            if (Teamsdb.Rows.Count > 0)
            {
                for (int i = 0; i < Teamsdb.Rows.Count; i++)
                {
                    IDNameDataModelRole ObjTeam = new IDNameDataModelRole();
                    ObjTeam.id = Convert.ToString(Teamsdb.Rows[i]["id"]);
                    ObjTeam.teamId = Convert.ToString(Teamsdb.Rows[i]["teamId"]);
                    ObjTeam.itemName = Convert.ToString(Teamsdb.Rows[i]["Name"]);
                    

                    TeamList.Add(ObjTeam);

                }
                if (TeamList.Count > 0)

                    return Ok(TeamList);


                else
                {
                    return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });

                }

            }
            else
            {
                return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });
            }


        }

        [HttpGet("GetApprovalAuthorites/{compCode}")]
        public IActionResult GetApprovalAuthorites(string compCode)
        {
            DataTable teamsDb = GeneralComponent.GetApprovalAuthorites(compCode, _configuration.GetConnectionString("ConnectionString").ToString());
            List<IDNameEmailPolicyModel> teamList = new List<IDNameEmailPolicyModel>();

            foreach (DataRow row in teamsDb.Rows)
            {
                IDNameEmailPolicyModel objTeam = new IDNameEmailPolicyModel();
                objTeam.id = Convert.ToString(row["Id"]);
                objTeam.itemName = Convert.ToString(row["Name"]);
                teamList.Add(objTeam);
            }

            if (teamList.Count > 0)
            {
                return Ok(teamList);
            }
            else
            {
                return NotFound(new { StatusCode = 100, ErrorMessage = "No data found" });
            }
        }



        [HttpGet("GetArea/{compCode}/{Teams}/{Role}")]
        public IActionResult GetArea(string compCode, string Teams, string Role)
        {
           
            DataTable Teamsdb = GeneralComponent.GetArea(compCode, Teams, Role, _configuration.GetConnectionString("ConnectionString").ToString());
            List<FiscalYearModel> FiscalYearList = new List<FiscalYearModel>();
            List<IDNameDataModelMS> TeamList = new List<IDNameDataModelMS>();
            if (Teamsdb.Rows.Count > 0)
            {
                for (int i = 0; i < Teamsdb.Rows.Count; i++)
                {
                    IDNameDataModelMS ObjTeam = new IDNameDataModelMS();
                    ObjTeam.id = Convert.ToString(Teamsdb.Rows[i]["TeamId"]);
                    ObjTeam.itemName = Convert.ToString(Teamsdb.Rows[i]["Name"]);
                    TeamList.Add(ObjTeam);

                }
                if (TeamList.Count > 0)

                    return Ok(TeamList);


                else
                {
                    return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });

                }

            }
            else { 
                return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });
        }


    }

        [HttpGet("GetDistributors/{compCode}")]
        public IActionResult GetDistributors(string compCode)
        {
            string apiKey = HttpContext.Request.Headers["ApiKey"];
            string Message = "";
            bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
            if (!res)
            {
                return Unauthorized("Unauthorized access.");
            }
            DataTable Distributors = GeneralComponent.GetDistributor(compCode, _configuration.GetConnectionString("ConnectionString").ToString());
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

        [HttpGet("GetDistributorRetailers/{compCode}/{DistributorId}")]

        public IActionResult GetDistributorRetailers(string compCode, string DistributorId)
        {
            string apiKey = HttpContext.Request.Headers["ApiKey"];
            string Message = "";
            bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
            if (!res)
            {
                return Unauthorized("Unauthorized access.");
            }
            DataTable Distributors = GeneralComponent.GetDistributorRetailer(compCode, DistributorId, _configuration.GetConnectionString("ConnectionString").ToString());
            List<RetailerModel> RetailerList = new List<RetailerModel>();
            if (Distributors.Rows.Count > 0)
            {
                for (int i = 0; i < Distributors.Rows.Count; i++)
                {
                    RetailerModel Distributor = new RetailerModel();
                    Distributor.RetailerID = Convert.ToString(Distributors.Rows[i]["RetailerID"]);
                    Distributor.Retailer = Convert.ToString(Distributors.Rows[i]["Retailer"]);
                    RetailerList.Add(Distributor);

                }
                if (RetailerList.Count > 0)

                    return Ok(RetailerList);


                else
                {
                    return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


                }

            }
            else
                return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


        }


        [HttpGet("GetCity/{compCode}")]

        public IActionResult GetCity(string compCode)
        {
            string apiKey = HttpContext.Request.Headers["ApiKey"];
            string Message = "";
            bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
            if (!res)
            {
                return Unauthorized("Unauthorized access.");
            }
            DataTable Distributors = GeneralComponent.GetCity(compCode, _configuration.GetConnectionString("ConnectionString").ToString());
            List<CityModel> DistributorList = new List<CityModel>();
            if (Distributors.Rows.Count > 0)
            {
                for (int i = 0; i < Distributors.Rows.Count; i++)
                {
                    CityModel Distributor = new CityModel();
                    Distributor.CityID = Convert.ToString(Distributors.Rows[i]["CityID"]);
                    Distributor.City = Convert.ToString(Distributors.Rows[i]["City"]);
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


        [HttpGet("GetBricks/{compCode}/{CityId}")]

        public IActionResult GetBricks(string compCode, string CityID)
        {
            string apiKey = HttpContext.Request.Headers["ApiKey"];
            string Message = "";
            bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
            if (!res)
            {
                return Unauthorized("Unauthorized access.");
            }
            DataTable Distributors = GeneralComponent.GetBrick(compCode, CityID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<BrickModel> RetailerList = new List<BrickModel>();
            if (Distributors.Rows.Count > 0)
            {
                for (int i = 0; i < Distributors.Rows.Count; i++)
                {
                    BrickModel Distributor = new BrickModel();
                    Distributor.BrickID = Convert.ToString(Distributors.Rows[i]["BrickID"]);
                    Distributor.Brick = Convert.ToString(Distributors.Rows[i]["Brick"]);
                    RetailerList.Add(Distributor);

                }
                if (RetailerList.Count > 0)

                    return Ok(RetailerList);


                else
                {
                    return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


                }

            }
            else
                return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


        }


        
        [HttpGet("GetEmployeeType/{compCode}")]

        public IActionResult GetEmployeeType(string compCode)
        {
            //string apiKey = HttpContext.Request.Headers["ApiKey"];
            //string Message = "";
            //bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
            //if (!res)
            //{
            //    return Unauthorized("Unauthorized access.");
            //}
            DataTable EmployeeTypes = GeneralComponent.GetEmployeeType(compCode, _configuration.GetConnectionString("ConnectionString").ToString());
            List<EmployeeTypeDropDownModel> EmployeeTypeDropDownList = new List<EmployeeTypeDropDownModel>();
            if (EmployeeTypes.Rows.Count > 0)
            {
                for (int i = 0; i < EmployeeTypes.Rows.Count; i++)
                {
                    EmployeeTypeDropDownModel ObjEmployeeType = new EmployeeTypeDropDownModel();
                    ObjEmployeeType.EmployeeTypeCode = Convert.ToString(EmployeeTypes.Rows[i]["EmployeeTypeCode"]);
                    ObjEmployeeType.EmployeeTypeName = Convert.ToString(EmployeeTypes.Rows[i]["EmployeeTypeName"]);
                    EmployeeTypeDropDownList.Add(ObjEmployeeType);

                }
                if (EmployeeTypeDropDownList.Count > 0)

                    return Ok(EmployeeTypeDropDownList);


                else
                {
                    return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


                }

            }
            else
                return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


        }

        [HttpGet("GetFiscalYearApproval/{compCode}")]

        public IActionResult GetFiscalYearApproval(string compCode)
        {
            //string apiKey = HttpContext.Request.Headers["ApiKey"];
            //string Message = "";
            //bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
            //if (!resGetEmployeeType
            //{
            //    return Unauthorized("Unauthorized access.");
            //}
            DataTable FiscalYears = GeneralComponent.GetFiscalYearApproval(compCode, _configuration.GetConnectionString("ConnectionString").ToString());
            List<FiscalYearModel> FiscalYearList = new List<FiscalYearModel>();
            if (FiscalYears.Rows.Count > 0)
            {
                for (int i = 0; i < FiscalYears.Rows.Count; i++)
                {
                    FiscalYearModel ObjFiscalYear = new FiscalYearModel();
                    ObjFiscalYear.FiscalYearCode = Convert.ToString(FiscalYears.Rows[i]["FiscalYearCode"]);
                    ObjFiscalYear.FiscalYear = Convert.ToString(FiscalYears.Rows[i]["FiscalYear"]);
                    ObjFiscalYear.FiscalYearFromDate = Convert.ToString(FiscalYears.Rows[i]["FiscalYearFromDate"]);
                    ObjFiscalYear.FiscalYearToDate = Convert.ToString(FiscalYears.Rows[i]["FiscalYearToDate"]);
                    FiscalYearList.Add(ObjFiscalYear);

                }
                if (FiscalYearList.Count > 0)

                    return Ok(FiscalYearList);


                else
                {
                    return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


                }

            }
            else
                return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


        }

        [HttpGet("GetFiscalYearReport/{compCode}")]

        public IActionResult GetFiscalYearReport(string compCode)
        {
            //string apiKey = HttpContext.Request.Headers["ApiKey"];
            //string Message = "";
            //bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
            //if (!resGetEmployeeType
            //{
            //    return Unauthorized("Unauthorized access.");
            //}
            DataTable FiscalYears = GeneralComponent.GetFiscalYearReport(compCode, _configuration.GetConnectionString("ConnectionString").ToString());
            List<FiscalYearModel> FiscalYearList = new List<FiscalYearModel>();
            if (FiscalYears.Rows.Count > 0)
            {
                for (int i = 0; i < FiscalYears.Rows.Count; i++)
                {
                    FiscalYearModel ObjFiscalYear = new FiscalYearModel();
                    ObjFiscalYear.FiscalYearCode = Convert.ToString(FiscalYears.Rows[i]["FiscalYearCode"]);
                    ObjFiscalYear.FiscalYear = Convert.ToString(FiscalYears.Rows[i]["FiscalYear"]);
                    ObjFiscalYear.FiscalYearFromDate = Convert.ToString(FiscalYears.Rows[i]["FiscalYearFromDate"]);
                    ObjFiscalYear.FiscalYearToDate = Convert.ToString(FiscalYears.Rows[i]["FiscalYearToDate"]);
                    FiscalYearList.Add(ObjFiscalYear);

                }
                if (FiscalYearList.Count > 0)

                    return Ok(FiscalYearList);


                else
                {
                    return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


                }

            }
            else
                return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


        }


        [HttpGet("GetFiscalYear/{compCode}")]

        public IActionResult GetFiscalYear(string compCode)
        {
            //string apiKey = HttpContext.Request.Headers["ApiKey"];
            //string Message = "";
            //bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
            //if (!resGetEmployeeType
            //{
            //    return Unauthorized("Unauthorized access.");
            //}
            DataTable FiscalYears = GeneralComponent.GetFiscalYear(compCode, _configuration.GetConnectionString("ConnectionString").ToString());
            List<FiscalYearModel> FiscalYearList = new List<FiscalYearModel>();
            if (FiscalYears.Rows.Count > 0)
            {
                for (int i = 0; i < FiscalYears.Rows.Count; i++)
                {
                    FiscalYearModel ObjFiscalYear = new FiscalYearModel();
                    ObjFiscalYear.FiscalYearCode = Convert.ToString(FiscalYears.Rows[i]["FiscalYearCode"]);
                    ObjFiscalYear.FiscalYear = Convert.ToString(FiscalYears.Rows[i]["FiscalYear"]);
                    ObjFiscalYear.FiscalYearFromDate = Convert.ToString(FiscalYears.Rows[i]["FiscalYearFromDate"]);
                    ObjFiscalYear.FiscalYearToDate = Convert.ToString(FiscalYears.Rows[i]["FiscalYearToDate"]);
                    FiscalYearList.Add(ObjFiscalYear);

                }
                if (FiscalYearList.Count > 0)

                    return Ok(FiscalYearList);


                else
                {
                    return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


                }

            }
            else
                return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


        }



        

        [HttpPost("EmployeeLookup")]
        public async Task<ActionResult<List<object>>> EmployeeLookup([FromBody] object value, int employeeType, string TeamID, string EmpId="")
        {
            try
            {
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

                dynamic serializeObject = JsonConvert.DeserializeObject<dynamic>(value.ToString());

                Utilities Utilities = new Utilities(_configuration);
                string LoginCompanyId = Utilities.GetCompanyId(clientIP);

                List<object> list = new List<object>();

                await Task.Run(() =>
                {

                    LookupController obj = new LookupController(_configuration);
                    list = obj.GetLookupQuery("1=1 order by EmpCode", "PharmaCRM_fn_GetEmployeeLookup(" + LoginCompanyId + "," + employeeType + ",'"+ TeamID + "','"+ EmpId + "')"
                          , "EmpCode", "EmpName", "DOJ", "BasicStation", "ReportingTO", "Name"
                          , "Compcode"
                          );
                });

                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.ExpectationFailed, ex.Message);
            }
        }
        [HttpPost("EmployeeLookupSearch")]
        public async Task<ActionResult<List<object>>> EmployeeLookupSearch([FromBody] object value,int employeeType,string TeamID, string EmpId = "")
        {
            try
            {
                
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                dynamic serializeObject = JsonConvert.DeserializeObject<LookupSearchModel>(value.ToString());

                //string CompanyID = serializeObject.CompanyID.ToString();
                Utilities Utilities = new Utilities(_configuration);
                string LoginCompanyId = Utilities.GetCompanyId(clientIP);

                string ColumnsToHide = "";

                string WhereClause = " 1=1 ";

                List<object> list = new List<object>();

                await Task.Run(() =>
                {
                    LookupController obj = new LookupController(_configuration);
                    list = obj.GetSearchQuery(serializeObject.search, serializeObject.fieldName, WhereClause, "PharmaCRM_fn_GetEmployeeLookup(" + LoginCompanyId + "," + employeeType + ",'"+ TeamID + "','"+ EmpId + "')"
                             , ColumnsToHide
                             , "EmpCode", "EmpName", "DOJ", "BasicStation", "ReportingTO", "Name"
                             , "Compcode"
                            );
                });

                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.ExpectationFailed, ex.Message);
            }
        }


    }
}
