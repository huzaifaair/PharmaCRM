using CRM_V5_API.Models.Modules;
using CRM_V5_API.Models.Modules.Master;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using CRM_V5_API.Service;
using static CRM_V5_API.Models.Modules.Master.CustomerSalesComponent;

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


        [HttpGet("GetDistributorCustomer/{compCode}/{DistributorID}")]

        public IActionResult GetDistributorCustomer(string compCode, string DistributorID)
        {

            DataTable CustomerData = CustomerSalesComponent.GetdistributorCustomerReport(compCode, DistributorID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<DistributorCustomerMMModel> CustomerList = new List<DistributorCustomerMMModel>();
            if (CustomerData.Rows.Count > 0)
            {
                for (int i = 0; i < CustomerData.Rows.Count; i++)
                {
                    DistributorCustomerMMModel ObjCustomerData = new DistributorCustomerMMModel();
                    ObjCustomerData.id = Convert.ToString(CustomerData.Rows[i]["CustomerId"]);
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

    }
}
