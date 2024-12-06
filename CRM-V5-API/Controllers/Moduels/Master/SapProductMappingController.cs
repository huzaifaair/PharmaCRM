using CRM_V5_API.Models.Modules;
using CRM_V5_API.Models.Modules.Master;
using Microsoft.AspNetCore.Mvc;
using static CRM_V5_API.Models.Modules.Master.TerritoryManagementComponent;
using System.Data;
using static CRM_V5_API.Models.Modules.Setup.TeamComponent;
using System.Reflection;
using CRM_V5_API.Models.Modules.Setup;
using System.Security.Cryptography;
using static CRM_V5_API.Models.Modules.Master.DistrictManagement;
using CRM_V5_API.Service;
using CRM_V5_API.Models;
using MimeKit.Tnef;
using System.Net;
using System.ComponentModel.Design;
using System.Text.Json.Nodes;
using System.Drawing;
using OfficeOpenXml;
using System.Net.Http.Headers;
using Newtonsoft.Json;

namespace CRM_V5_API.Controllers.Modules.Master
{

    [Produces("application/json")]
    [Route("api/SapProductMappingController")]

    public class SapProductMappingController : Controller
    {
        public readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;
        private readonly ILogger<SapProductMappingController> _logger;


        public SapProductMappingController(IConfiguration configuration, ITokenService tokenService, ILogger<SapProductMappingController> logger)
        {
            _configuration = configuration;
            _tokenService = tokenService;
            _logger = logger;
        }

        [HttpGet("GetSapProduct/{companyid}")]
        public IActionResult GetSapProduct(string companyId)
        {

            DataTable SAPProduct =   SapProductMappingComponent.GetSapProduct(companyId, _configuration.GetConnectionString("ConnectionString").ToString());
            List<SAPProductModel> SAPProductList = new List<SAPProductModel>();
            if (SAPProduct.Rows.Count > 0)
            {
                for (int i = 0; i < SAPProduct.Rows.Count; i++)
                {
                    SAPProductModel ObjSAPProduct = new SAPProductModel();
                    ObjSAPProduct.SAPProductID = Convert.ToInt32(SAPProduct.Rows[i]["SAPProductID"]);
                    ObjSAPProduct.SAPProductName = Convert.ToString(SAPProduct.Rows[i]["SAPProductName"]);
                    SAPProductList.Add(ObjSAPProduct);

                }
                if (SAPProductList.Count > 0)

                    return Ok(SAPProductList);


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