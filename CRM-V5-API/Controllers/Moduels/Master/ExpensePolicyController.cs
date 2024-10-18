
using CRM_V5_API.Models.Modules;
using CRM_V5_API.Models.Modules.Master;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using CRM_V5_API.Service;
using static CRM_V5_API.Models.Modules.Master.ExpensePolicyManagement;
using CRM_V5_API.Models.General;
using static CRM_V5_API.Models.General.GeneralComponent;


namespace CRM_V5_API.Controllers.Moduels.Master
{
    [Produces("application/json")]
    [Route("api/ExpensePolicy")]
    public class ExpensePolicyController : Controller
    {
        public readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;
        public ExpensePolicyController(IConfiguration configuration, ITokenService tokenService)
        {
            _configuration = configuration;
            _tokenService = tokenService;
        }

        [HttpGet("GetDesignationExpensePolicy/{companyid}")]
        public IActionResult GetDesignationExpensePolicy(string companyId)
        {

            DataTable Designations = ExpensePolicyManagement.GetDesignationExpensePolicy(companyId, _configuration.GetConnectionString("ConnectionString").ToString());
            List<DesignationModel> DesignationsList = new List<DesignationModel>();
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

            DataTable Provinces = ExpensePolicyManagement.GetProvinceExpensePolicy(companyId, _configuration.GetConnectionString("ConnectionString").ToString());
            List<ProvinceModel> ProvincesList = new List<ProvinceModel>();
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
        public IActionResult GetCityExpensePolicy(string companyId, int provinceid)
        {

            DataTable Cities = ExpensePolicyManagement.GetCityExpensePolicy(companyId, provinceid, _configuration.GetConnectionString("ConnectionString").ToString());
            List<CitiesModel> CitiesList = new List<CitiesModel>();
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

            DataTable Allowances = ExpensePolicyManagement.GetAllowanceExpensePolicy(companyId, _configuration.GetConnectionString("ConnectionString").ToString());
            List<AllowanceModel> AllowancesList = new List<AllowanceModel>();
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

    }

}
