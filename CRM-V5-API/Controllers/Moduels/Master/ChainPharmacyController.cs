using CRM_V5_API.Models.Modules;
using CRM_V5_API.Models.Modules.Master;
using Microsoft.AspNetCore.Mvc;
using static CRM_V5_API.Models.Modules.Master.TerritoryManagementComponent;
using System.Data;
using static CRM_V5_API.Models.Modules.Setup.TeamComponent;
using System.Reflection;
using CRM_V5_API.Models.Modules.Setup;
using System.ComponentModel.Design;
using System.Data.SqlClient;
using System.Reflection.PortableExecutable;
using Azure.Core.Serialization;
using Newtonsoft.Json;

namespace CRM_V5_API.Controllers.Moduels.Master
{
    [Produces("application/json")]
    [Route("api/ChainPharmacy")]

    public class ChainPharmacyController : Controller
    {
        public readonly IConfiguration _configuration;

        public ChainPharmacyController(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        [HttpPost("SaveChainPharmacies")]
        public IActionResult SaveChainPharmacies([FromBody] List<ChainPharmacyModel> TerritoryBricks)

        {
            string apiKey = HttpContext.Request.Headers["ApiKey"];
            string Message = "";
            bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
            if (!res)
            {
                return Unauthorized("Unauthorized access.");
            }



            if (TerritoryBricks == null || TerritoryBricks.Count == 0)
            {
                return BadRequest("No data received.");
            }

            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("DistributorID", typeof(string));
            dataTable.Columns.Add("RetailerID", typeof(string));
            dataTable.Columns.Add("Userid", typeof(string));

            
            dataTable.Columns.Add("ApplicationId", typeof(string));
            dataTable.Columns.Add("FormId", typeof(string));
            dataTable.Columns.Add("UserEmpId", typeof(int));
            dataTable.Columns.Add("UserEmpName", typeof(string));
            dataTable.Columns.Add("UserEmpCode", typeof(string));
            dataTable.Columns.Add("EntTerminal", typeof(string));
            dataTable.Columns.Add("EntTerminalIP", typeof(string));
            dataTable.Columns.Add("EntOperation", typeof(string));
            dataTable.Columns.Add("EntDate", typeof(string));
            dataTable.Columns.Add("SRetailerID", typeof(string));
            dataTable.Columns.Add("SRetailerName", typeof(string));
            dataTable.Columns.Add("CityID", typeof(string));
            dataTable.Columns.Add("BrickID", typeof(string));



            // Add rows to the DataTable
            foreach (var territoryBrick in TerritoryBricks)
            {
                DataRow row = dataTable.NewRow();
                row["Compcode"] = territoryBrick.Compcode;
                row["DistributorID"] = territoryBrick.DistributorID ;
                row["RetailerID"] = territoryBrick.RetailerID;
                row["Userid"] = territoryBrick.Userid;
                row["ApplicationId"] = territoryBrick.ApplicationId;
                row["FormId"] = territoryBrick.FormId;
                row["UserEmpId"] = territoryBrick.UserEmpId;
                row["UserEmpName"] = territoryBrick.UserEmpName;
                row["UserEmpCode"] = territoryBrick.UserEmpCode;
                row["EntTerminal"] = territoryBrick.EntTerminal;
                row["EntTerminalIP"] = territoryBrick.EntTerminalIP;
                row["EntOperation"] = territoryBrick.EntOperation;
                row["EntDate"] = territoryBrick.EntDate;
                row["SRetailerID"] = territoryBrick.SRetailerID ;
                row["SRetailerName"] = territoryBrick.SRetailerName;
                row["CityID"] = territoryBrick.CityID ;
                row["BrickID"] = territoryBrick.BrickID;

                dataTable.Rows.Add(row);
            }



            if (ChainPharmacyComponent.InsertChainPharmacy (dataTable, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))

            {
                return Ok("Record inserted/updated successfully");
            }
            else
            {
                return Ok("Failed to insert/update employee");
            }

        }



        [HttpPost("DeleteChainPharmacy/{CPDetailID}")]
        public IActionResult DeleteChainPharmacy(int CPDetailID)

        {
            string apiKey = HttpContext.Request.Headers["ApiKey"];
            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

            string Message = "";
            bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
            if (!res)
            {
                return Unauthorized("Unauthorized access.");
            }


            if (ChainPharmacyComponent.DeleteChainPharmacy(CPDetailID, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))

            {
                response.IsValid = true;
                response.Message = Message;
                return Ok(response);
            }
            else
            {
                response.IsValid = false;
                return Ok("Failed to Delete Chain Pharmacy");
            }
        }



        [HttpGet("GetChainPharmacies/{companyId}/{DistributorId}/{RetailerId}")]
        public IActionResult GetChainPharmacies(string companyId, string DistributorId, string RetailerId)
        {
            string apiKey = HttpContext.Request.Headers["ApiKey"];
            string Message = "";
            bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
            if (!res)
            {
                return Unauthorized("Unauthorized access.");
            }
            DataSet TerritoriesBricks = ChainPharmacyComponent .GetChainPharmacies (companyId, DistributorId ,RetailerId , _configuration.GetConnectionString("ConnectionString").ToString());
            List<ChainPharmacyGetModel > TeamTerritoriesList = new List<ChainPharmacyGetModel >();

            if (TerritoriesBricks.Tables.Count >= 0) // Ensure there are at least two tables
            {
                DataTable Territories = TerritoriesBricks.Tables[0];

                if (Territories.Rows.Count > 0)
                {
                    for (int i = 0; i < Territories.Rows.Count; i++)
                    {
                        ChainPharmacyGetModel TeamTerritories = new ChainPharmacyGetModel();
                        TeamTerritories.CPDetailID  = Convert.ToString(Territories.Rows[i]["CPDetailID"]);
                        TeamTerritories.Compcode  = Convert.ToString(Territories.Rows[i]["Compcode"]);

                        TeamTerritories.RetailerID = Convert.ToString(Territories.Rows[i]["RetailerID"]);
                        TeamTerritories.RetailerName = Convert.ToString(Territories.Rows[i]["RetailerName"]);
                        TeamTerritories.CityID = Convert.ToString(Territories.Rows[i]["CityID"]);
                        TeamTerritories.City = Convert.ToString(Territories.Rows[i]["City"]);
                        TeamTerritories.BrickID = Convert.ToString(Territories.Rows[i]["BrickID"]);
                        TeamTerritories.Brick = Convert.ToString(Territories.Rows[i]["Brick"]);
                        TeamTerritories.UserEmpName = Convert.ToString(Territories.Rows[i]["UserEmpName"]);
                        TeamTerritories.EntDate = Convert.ToString(Territories.Rows[i]["EntDate"]);

                        TeamTerritoriesList.Add(TeamTerritories);

                    }
                    if (TeamTerritoriesList.Count > 0 )
                    {

                        return Ok(TeamTerritoriesList);
                    }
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
                return NotFound(new Response { StatusCode = 100, ErrorMessage = "Insufficient data tables found" });
            }
        }


        [HttpGet("GetDynamicData/{companyId}/{DistributorId}/{RetailerId}")]
        public IActionResult GetDynamicData(string companyId, string DistributorId, string RetailerId)
        {
            try
            {
                // Validate API key
                string apiKey = HttpContext.Request.Headers["ApiKey"];
                string Message = "";
                bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
                if (!res)
                {
                    return Unauthorized("Invalid API key");
                }

                // Retrieve data
                DataSet TerritoriesBricks = ChainPharmacyComponent.GetChainPharmaciesProducts(companyId, DistributorId, RetailerId, _configuration.GetConnectionString("ConnectionString").ToString());

                // Check if data is null
                if (TerritoriesBricks == null)
                {
                    return NotFound("Data not found");
                }

                // Convert DataSet to JSON
                var json = JsonConvert.SerializeObject(TerritoriesBricks, Formatting.Indented);

                // Return JSON response
                return Content(json, "application/json");
            }
            catch (Exception ex)
            {
                // Log the exception using a logging framework
                //  _logger.LogError(ex, "An error occurred while processing the request.");
                return StatusCode(500, "Internal server error. Please try again later.");
            }
        }





        [HttpGet("GetChainPharmaciesProducts/{companyId}/{DistributorId}/{RetailerId}")]
        public IActionResult GetChainPharmaciesProducts(string companyId, string DistributorId, string RetailerId)
        {
            string apiKey = HttpContext.Request.Headers["ApiKey"];
            string Message = "";
            bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
            if (!res)
            {
                return Unauthorized("Unauthorized access.");
            }
            DataSet TerritoriesBricks = ChainPharmacyComponent.GetChainPharmaciesProducts(companyId, DistributorId, RetailerId, _configuration.GetConnectionString("ConnectionString").ToString());
            List<ChainPharmacyProductsGetModel > TeamTerritoriesList = new List<ChainPharmacyProductsGetModel>();

            if (TerritoriesBricks.Tables.Count >= 0) // Ensure there are at least two tables
            {
                DataTable Territories = TerritoriesBricks.Tables[0];

                if (Territories.Rows.Count > 0)
                {
                    for (int i = 0; i < Territories.Rows.Count; i++)
                    {
                        ChainPharmacyProductsGetModel TeamTerritories = new ChainPharmacyProductsGetModel();
                        TeamTerritories.CPID = Convert.ToString(Territories.Rows[i]["CPID"]);
                        TeamTerritories.DistributorID = Convert.ToString(Territories.Rows[i]["DistributorID"]);

                        TeamTerritories.RetailerID = Convert.ToString(Territories.Rows[i]["RetailerID"]);
                        TeamTerritories.ProductID = Convert.ToString(Territories.Rows[i]["ProductID"]);
                        TeamTerritories.Product = Convert.ToString(Territories.Rows[i]["Product"]);

                        TeamTerritoriesList.Add(TeamTerritories);

                    }
                    if (TeamTerritoriesList.Count > 0)
                    {

                        return Ok(TeamTerritoriesList);
                    }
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
                return NotFound(new Response { StatusCode = 100, ErrorMessage = "Insufficient data tables found" });
            }
        }

        [HttpGet("GetChainPharmaciesDealers/{companyId}/{DistributorId}/{RetailerId}")]
        public IActionResult GetChainPharmaciesDealers(string companyId, string DistributorId, string RetailerId)
        {
            string apiKey = HttpContext.Request.Headers["ApiKey"];
            string Message = "";
            bool res = TeamComponent.ValidateKey(apiKey, _configuration.GetConnectionString("SecurityConnectionString").ToString(), out Message);
            if (!res)
            {
                return Unauthorized("Unauthorized access.");
            }
            DataSet TerritoriesBricks = ChainPharmacyComponent.GetChainPharmaciesDealerss(companyId, DistributorId, RetailerId, _configuration.GetConnectionString("ConnectionString").ToString());
            List<ChainPharmacyDealersGetModel> TeamTerritoriesList = new List<ChainPharmacyDealersGetModel>();

            if (TerritoriesBricks.Tables.Count >= 0) // Ensure there are at least two tables
            {
                DataTable Territories = TerritoriesBricks.Tables[0];

                if (Territories.Rows.Count > 0)
                {
                    for (int i = 0; i < Territories.Rows.Count; i++)
                    {
                        ChainPharmacyDealersGetModel TeamTerritories = new ChainPharmacyDealersGetModel();
                        TeamTerritories.CPDetailID  = Convert.ToString(Territories.Rows[i]["CPDetailID"]);
                        TeamTerritories.RetailerID  = Convert.ToString(Territories.Rows[i]["RetailerID"]);

                        TeamTerritories.RetailerName  = Convert.ToString(Territories.Rows[i]["RetailerName"]);

                        TeamTerritoriesList.Add(TeamTerritories);

                    }
                    if (TeamTerritoriesList.Count > 0)
                    {

                        return Ok(TeamTerritoriesList);
                    }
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
                return NotFound(new Response { StatusCode = 100, ErrorMessage = "Insufficient data tables found" });
            }
        }


    }

    internal class DynamicRow
    {
        public Dictionary<string, object> DynamicColumns { get; internal set; }
    }
}
