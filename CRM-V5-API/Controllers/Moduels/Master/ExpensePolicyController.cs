
using CRM_V5_API.Models.Modules;
using CRM_V5_API.Models.Modules.Master;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using CRM_V5_API.Service;
using static CRM_V5_API.Models.Modules.Master.ExpensePolicyManagement;
using CRM_V5_API.Models.General;
using static CRM_V5_API.Models.General.GeneralComponent;
using CRM_V5_API.Models.Modules.Setup;
using System.Reflection.Emit;
using FirebaseAdmin.Messaging;
using System.Linq;
using static CRM_V5_API.Models.Modules.Master.IncentivePolicyManagement;
using System.Net;
using CRM_V5_API.Controllers.Lookup;
using Newtonsoft.Json;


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
                    ObjAllowances.allowanceId = Convert.ToInt32(Allowances.Rows[i]["allowanceID"]);
                    ObjAllowances.allowanceName = Convert.ToString(Allowances.Rows[i]["AllowanceName"]);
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


        [HttpGet("GetVehicleExpensePolicy/{companyid}")]
        public IActionResult GetVehicleExpensePolicy(string companyId)
        {

            DataTable Vehicles = ExpensePolicyManagement.GetVehicleExpensePolicy(companyId, _configuration.GetConnectionString("ConnectionString").ToString());
            List<VehicleModel> VehiclesList = new List<VehicleModel>();
            if (Vehicles.Rows.Count > 0)
            {
                for (int i = 0; i < Vehicles.Rows.Count; i++)
                {
                    VehicleModel ObjVehicles = new VehicleModel();
                    ObjVehicles.vehicleID = Convert.ToInt32(Vehicles.Rows[i]["vehicleID"]);
                    ObjVehicles.VehicleName = Convert.ToString(Vehicles.Rows[i]["VehicleName"]);
                    VehiclesList.Add(ObjVehicles);

                }
                if (VehiclesList.Count > 0)

                    return Ok(VehiclesList);


                else
                {
                    return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


                }

            }
            else
                return NotFound(new Response { StatusCode = 100, ErrorMessage = "No data found" });


        }

        //[HttpPost("SaveExpensePolicy")]
        //public IActionResult SaveExpensePolicy([FromBody] SaveExpensePolicyModel SaveExpensePolicyList, List<ExpencePolicyTypeData> ExpencePolicyTypeData)
        //{
        //    APIResponse response = new APIResponse();
        //    var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
        //    string Message = "";

        //    if (SaveExpensePolicyList == null)
        //    {
        //        return BadRequest("No data received.");
        //    }

        //    string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
        //    EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty;
        //    Utilities Utilities = new Utilities(_configuration);
        //    Compcode = Utilities.GetCompanyId(clientIP);
        //    string Prefix = Utilities.GetPrefix(clientIP);
        //    EntUser = Utilities.GetUserid(Prefix);
        //    EntUserCode = Utilities.UserIdCode(Prefix);
        //    EntTerm = Utilities.GetTerminalId(HttpContext);
        //    EntTermIP = Utilities.GetTerminalIP(HttpContext);
        //    EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
        //    UserRole = Utilities.GetUserRole(Prefix);
        //    EntUserEmpName = Utilities.GetUserEmpName(Prefix);


        //    // Create a DataTable
        //    DataTable dataTable = new DataTable();

        //    // Add columns to DataTable
        //    dataTable.Columns.Add("Compcode", typeof(string));
        //    dataTable.Columns.Add("designationId", typeof(int));
        //    dataTable.Columns.Add("provinceId", typeof(int));
        //    dataTable.Columns.Add("Cities", typeof(string));
        //    dataTable.Columns.Add("Allocatedwef", typeof(DateTime));
        //    dataTable.Columns.Add("EntUser", typeof(string));
        //    dataTable.Columns.Add("EntTerm", typeof(string));
        //    dataTable.Columns.Add("EntUserCode", typeof(string));
        //    dataTable.Columns.Add("EntTermIP", typeof(string));
        //    dataTable.Columns.Add("EntUserEmpID", typeof(int));
        //    dataTable.Columns.Add("EntUserEmpName", typeof(string));


        //    SaveExpensePolicyModel ExpensePolicy = SaveExpensePolicyList;

        //    DataRow row = dataTable.NewRow();

        //    row["Compcode"] = Compcode;
        //    row["designationId"] = ExpensePolicy.designationId;
        //    row["provinceId"] = ExpensePolicy.provinceId;
        //    row["Cities"] = ExpensePolicy.Cities;
        //    row["Allocatedwef"] = ExpensePolicy.Allocatedwef;
        //    row["EntUser"] = EntUser;
        //    row["EntUserCode"] = EntUserCode;
        //    row["EntTerm"] = EntTerm;
        //    row["EntTermIP"] = EntTermIP;
        //    row["EntUserEmpID"] = EntUserEmpID;
        //    row["EntUserEmpName"] = EntUserEmpName;


        //    dataTable.Rows.Add(row);
        //    // Create Detail List DataTable
        //    DataTable GenerateDetailtb = new DataTable();

        //    // Add columns to DataTable
        //    GenerateDetailtb.Columns.Add("Compcode", typeof(string));
        //    GenerateDetailtb.Columns.Add("Allowance", typeof(string));
        //    GenerateDetailtb.Columns.Add("Amount", typeof(int));
        //    GenerateDetailtb.Columns.Add("Amountwillbecf", typeof(string));
        //    GenerateDetailtb.Columns.Add("LSB", typeof(string));
        //    GenerateDetailtb.Columns.Add("LSO", typeof(string));

        //    // Iterate through each ExpencePolicyTypeData and its details
        //    foreach (var expensePolicyType in ExpencePolicyTypeData)
        //    {
        //        foreach (var expenseDetail in expensePolicyType.ExpensePolicyDetailList)
        //        {
        //            DataRow detailRow = GenerateDetailtb.NewRow();
        //            detailRow["Compcode"] = Compcode;
        //            detailRow["Allowance"] = expenseDetail.Allowance;
        //            detailRow["Amount"] = expenseDetail.Amount;
        //            detailRow["Amountwillbecf"] = expenseDetail.AWBCF;
        //            detailRow["LSB"] = expenseDetail.LSB;
        //            detailRow["LSO"] = expenseDetail.LSO;

        //            GenerateDetailtb.Rows.Add(detailRow);
        //        }
        //    }

        //    if (ExpensePolicyManagement.SaveExpencePolicyData(dataTable, GenerateDetailtb, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))
        //    {
        //        response.IsValid = true;
        //        response.Message = Message;
        //        return Ok(response);
        //    }
        //    else
        //    {
        //        response.IsValid = false;
        //        return Ok("Failed");
        //    }
        //}

        [HttpPost("SaveExpensePolicy")]

        public IActionResult SaveExpensePolicy([FromBody] ExpensePolicyData data)
        {
            string message;
            APIResponse response = new APIResponse();
            Utilities Utilities = new Utilities(_configuration);
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            string EntUser = Utilities.GetUserid(Prefix);
            string EntUserCode = Utilities.UserIdCode(Prefix);
            string EntUserEmpName = Utilities.GetUserEmpName(Prefix);
            string EntTerm = Utilities.GetTerminalId(HttpContext);
            string EntTermIP = Utilities.GetTerminalIP(HttpContext);
            string EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);

            string EntDateTime = DateTime.Now.ToString("yyyy-MM-dd"); // Format as date only

            var masterEFI = data.MasterEFI;
            var expensePolicyDetailList = data.ExpensePolicyDetailList;

            if (masterEFI == null)
            {
                return BadRequest("No data received.");
            }

            // Prepare main data table
            DataTable mainDataTable = new DataTable();

            mainDataTable.Columns.Add("Compcode", typeof(string));
            mainDataTable.Columns.Add("ID", typeof(int));
            mainDataTable.Columns.Add("designationId", typeof(int));
            mainDataTable.Columns.Add("provinceId", typeof(int));
            mainDataTable.Columns.Add("Cities", typeof(string));
            mainDataTable.Columns.Add("Allocatedwef", typeof(string));
            mainDataTable.Columns.Add("EntUser", typeof(string));
            mainDataTable.Columns.Add("EntUserCode", typeof(string));
            mainDataTable.Columns.Add("EntUserEmpID", typeof(string));
            mainDataTable.Columns.Add("EntUserEmpName", typeof(string));
            mainDataTable.Columns.Add("EntTerm", typeof(string));
            mainDataTable.Columns.Add("EntTermIP", typeof(string));

            var mainDataTableRow = mainDataTable.NewRow();
            mainDataTableRow["Compcode"] = Compcode;
            mainDataTableRow["ID"] = masterEFI.ID;
            mainDataTableRow["designationId"] = masterEFI.designationId;
            mainDataTableRow["provinceId"] = masterEFI.provinceId;
            mainDataTableRow["Cities"] = masterEFI.Cities;
            mainDataTableRow["Allocatedwef"] = masterEFI.Allocatedwef.ToString("yyyy-MM-dd");
            mainDataTableRow["EntUser"] = EntUser;
            mainDataTableRow["EntUserCode"] = EntUserCode;
            mainDataTableRow["EntUserEmpID"] = EntUserEmpID;
            mainDataTableRow["EntUserEmpName"] = EntUserEmpName;
            mainDataTableRow["EntTerm"] = EntTerm;
            mainDataTableRow["EntTermIP"] = EntTermIP;

            mainDataTable.Rows.Add(mainDataTableRow);



            // Prepare details data table
            DataTable detailDataTable = new DataTable();

            detailDataTable.Columns.Add("Compcode", typeof(string));
            detailDataTable.Columns.Add("ID", typeof(int));
            detailDataTable.Columns.Add("DID", typeof(int));
            detailDataTable.Columns.Add("Allowance", typeof(string));
            detailDataTable.Columns.Add("Capped", typeof(Boolean));
            detailDataTable.Columns.Add("Amount", typeof(int));
            detailDataTable.Columns.Add("Amountcarriedf", typeof(string));
            detailDataTable.Columns.Add("LSB", typeof(string));
            detailDataTable.Columns.Add("LSO", typeof(string));
            detailDataTable.Columns.Add("EntUser", typeof(string));
            detailDataTable.Columns.Add("EntTerm", typeof(string));
            detailDataTable.Columns.Add("EntDateTime", typeof(string));

            foreach (var expenseDetail in expensePolicyDetailList)
            {
                var detailRow = detailDataTable.NewRow();
                detailRow["Compcode"] = Compcode;
                detailRow["ID"] = expenseDetail.ID;
                detailRow["DID"] = expenseDetail.DID;
                detailRow["Allowance"] = expenseDetail.allowanceName;
                detailRow["Capped"] = expenseDetail.Capped;
                detailRow["Amount"] = expenseDetail.CappedAmountRs;
                detailRow["Amountcarriedf"] = expenseDetail.AWBCFname;
                detailRow["LSB"] = expenseDetail.LSB;
                detailRow["LSO"] = expenseDetail.LSO;
                detailRow["EntUser"] = EntUser;
                detailRow["EntTerm"] = EntTerm;
                detailRow["EntDateTime"] = EntDateTime;

                detailDataTable.Rows.Add(detailRow);
            }



            if (ExpensePolicyManagement.SaveExpencePolicyData(mainDataTable, detailDataTable, _configuration.GetConnectionString("ConnectionString"), out message))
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


        [HttpGet("GetExpensePolicyData/{compCode}/{designationId}/{provinceId}/{Cities}/{Allocatedwef}")]
        public IActionResult GetExpensePolicyData(string compCode, int designationId, int provinceId, string Cities, DateTime Allocatedwef)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("ConnectionString");
                Utilities Utilities = new Utilities(_configuration);
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string Prefix = Utilities.GetPrefix(clientIP);

                // Get data from the database
                DataSet ExpensePolicyData = ExpensePolicyManagement.GetExpensePolicyData(compCode, designationId, provinceId, Cities, Allocatedwef, connectionString);


                SaveExpensePolicyModel objExpensePolicyMaster = new SaveExpensePolicyModel();
                List<SaveExpensePolicyDetailModel> ObjExpensePolicyDataList = new List<SaveExpensePolicyDetailModel>();

                if (ExpensePolicyData != null && ExpensePolicyData.Tables.Count > 0)
                {
                    DataTable ExpensePlicyMaster = ExpensePolicyData.Tables[0];
                    DataTable ExpensePolicyDetail = ExpensePolicyData.Tables[1];


                    if (ExpensePlicyMaster.Rows.Count > 0)
                    {
                        DataRow masterRow = ExpensePlicyMaster.Rows[0];
                        objExpensePolicyMaster = new SaveExpensePolicyModel
                        {
                            ID = Convert.ToInt32(masterRow["ID"]),
                            designationId = Convert.ToInt32(masterRow["designationId"]),
                            provinceId = Convert.ToInt32(masterRow["provinceId"]),
                            Cities = Convert.ToString(masterRow["Cities"]),
                            Allocatedwef = Convert.ToDateTime(masterRow["Allocatedwef"])
                        };
                    }
                    else
                    {
                        return Ok(null);
                    }

                    if (ExpensePolicyDetail.Rows.Count > 0)
                    {
                        for (int i = 0; i < ExpensePolicyDetail.Rows.Count; i++)
                        {
                            SaveExpensePolicyDetailModel ObjExpensePolicyData = new SaveExpensePolicyDetailModel
                            {
                                ID = Convert.ToInt32(ExpensePolicyDetail.Rows[i]["ID"]),
                                DID = Convert.ToInt32(ExpensePolicyDetail.Rows[i]["DID"]),
                                allowanceName = Convert.ToString(ExpensePolicyDetail.Rows[i]["Allowance"]),
                                Capped = Convert.ToBoolean(ExpensePolicyDetail.Rows[i]["Capped"]),
                                CappedAmountRs = Convert.ToInt32(ExpensePolicyDetail.Rows[i]["Amount"]),
                                AWBCFname = Convert.ToString(ExpensePolicyDetail.Rows[i]["Amountcarriedf"]),
                                LSB = Convert.ToString(ExpensePolicyDetail.Rows[i]["LastSavedby"]),
                                LSO = Convert.ToString(ExpensePolicyDetail.Rows[i]["LastSavedon"])
                            };
                            ObjExpensePolicyDataList.Add(ObjExpensePolicyData);
                        }
                    }

                }
                return Ok(new { objExpensePolicyMaster, ObjExpensePolicyDataList });
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.ExpectationFailed, "Error Description : \"" + ex.Message + "\"");
            }
        }

        //[HttpGet("GetExpensePolicyDataCopy/{compCode}")]

        //public IActionResult GetExpensePolicyDataCopy(string compCode)
        //{

        //    Console.WriteLine("compCode: " + compCode);

        //    var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
        //    string connectionString = _configuration.GetConnectionString("ConnectionString");
        //    //DataTable ExpensePolicyData = ExpensePolicyManagement.GetExpensePolicyDataCopy(compCode, _configuration.GetConnectionString("ConnectionString"));


        //    Utilities Utilities = new Utilities(_configuration);
        //    string Compcode = Utilities.GetCompanyId(clientIP);
        //    string Prefix = Utilities.GetPrefix(clientIP);
        //    string EntUser = Utilities.GetUserid(Prefix);
        //    string EntUserCode = Utilities.UserIdCode(Prefix);
        //    string EntTerm = Utilities.GetTerminalId(HttpContext);
        //    string EntTermIP = Utilities.GetTerminalIP(HttpContext);
        //    string EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
        //    string EntUserEmpName = Utilities.GetUserEmpName(Prefix);
        //    string EntDateTime = DateTime.Now.ToString("yyyy-MM-dd"); // Format as date only




        //    if (ExpensePolicyData.Rows.Count > 0)
        //    {

        //        List<SaveExpensePolicyDetailModel> ObjEmailPolicyList = new List<SaveExpensePolicyDetailModel>();
        //        for (int i = 0; i < ExpensePolicyData.Rows.Count; i++)
        //        {
        //            SaveExpensePolicyDetailModel ObjEmailPolicy = new SaveExpensePolicyDetailModel();
        //            ObjEmailPolicy.LSB = Convert.ToString(ExpensePolicyData.Rows[i]["EntUserEmpName"]);
        //            ObjEmailPolicy.LSO = Convert.ToDateTime(ExpensePolicyData.Rows[i]["EntDateTime"]);

        //            ObjEmailPolicyList.Add(ObjEmailPolicy);
        //        }
        //        return Ok(ObjEmailPolicyList);
        //    }
        //    else
        //    {
        //        Console.WriteLine("No data found in the database for the given compCode and selectedTeamListRole.");
        //        return Ok(new List<SaveApprovalAuthorityModel>());
        //    }
        //}


        [HttpGet("GetExpensePolicyDataCopy/{compCode}")]
        public IActionResult GetExpensePolicyDataCopy(string compCode)
        {
            if (string.IsNullOrEmpty(compCode))
            {
                return BadRequest("Company code is required.");
            }

            Console.WriteLine($"Received compCode: {compCode}");

            // Simulate utilities functionality
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string connectionString = _configuration.GetConnectionString("ConnectionString");


            Utilities Utilities = new Utilities(_configuration);
            string Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            string EntUser = Utilities.GetUserid(Prefix);
            string EntUserCode = Utilities.UserIdCode(Prefix);
            string EntTerm = Utilities.GetTerminalId(HttpContext);
            string EntTermIP = Utilities.GetTerminalIP(HttpContext);
            string EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
            string EntUserEmpName = Utilities.GetUserEmpName(Prefix);
            string EntDateTime = DateTime.Now.ToString("yyyy-MM-dd");


            var ObjEmailPolicyList = new List<SaveExpensePolicyDetailModel>
{
                        new SaveExpensePolicyDetailModel
                        {
                            LSB = EntUserEmpName,
                            LSO = DateTime.Parse(EntDateTime).ToString("yyyy-MM-dd") // Format the date
                        }
                    };


            // Return the result
            return Ok(ObjEmailPolicyList);
        }

        [HttpPost("ExpensePolicyLookupSearch")]
        public async Task<ActionResult<List<object>>> ExpensePolicyLookupSearch([FromBody] object value, string Compcode)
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
                    list = obj.GetSearchQuery(serializeObject.search, serializeObject.fieldName, WhereClause, "PharmaCRM_fn_GetExpensePolicyLookup(" + LoginCompanyId + ")"
                             , ColumnsToHide
                             , "ID", "Compcode", "DesignationName", "ProvinceName", "CityNames", "Allocatedwef"
                            );
                });

                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.ExpectationFailed, ex.Message);
            }
        }



        [HttpPost("ExpensePolicyLookup")]
        public async Task<ActionResult<List<object>>> ExpensePolicyLookup([FromBody] object value, string Compcode)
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
                    list = obj.GetLookupQuery("1=1", "PharmaCRM_fn_GetExpensePolicyLookup(" + LoginCompanyId + ")",
                          "ID", "Compcode", "DesignationName", "ProvinceName", "CityNames", "Allocatedwef"
                          );
                });

                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.ExpectationFailed, ex.Message);
            }
        }

        //    [HttpGet("GetExpensePolicyLookUpData/{ID}")]
        //    public IActionResult GetExpensePolicyLookUpData(int ID)
        //    {
        //        try
        //        {
        //            string connectionString = _configuration.GetConnectionString("ConnectionString");
        //            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
        //            Utilities Utilities = new Utilities(_configuration);
        //            string Prefix = Utilities.GetPrefix(clientIP);
        //            string LoginCompanyId = Utilities.GetCompanyId(clientIP);


        //            // Get data from the database
        //            DataSet ExpensePolicyData = ExpensePolicyManagement.GetExpenseolicyLookUpData(ID, LoginCompanyId, connectionString);


        //            SaveExpensePolicyModel objExpensePolicyMaster = new SaveExpensePolicyModel();
        //            List<SaveExpensePolicyDetailModel> ObjExpensePolicyDataList = new List<SaveExpensePolicyDetailModel>();

        //            if (ExpensePolicyData != null && ExpensePolicyData.Tables.Count > 0)
        //            {
        //                DataTable ExpensePolicyMaster = ExpensePolicyData.Tables[0];
        //                DataTable ExpensePolicyDetail = ExpensePolicyData.Tables[1];


        //                if (ExpensePolicyMaster.Rows.Count > 0)
        //                {
        //                    DataRow masterRow = ExpensePolicyMaster.Rows[0];
        //                    objExpensePolicyMaster = new SaveExpensePolicyModel
        //                    {
        //                        ID = Convert.ToInt32(masterRow["ID"]),
        //                        designationId = Convert.ToInt32(masterRow["designationId"]),
        //                        provinceId = Convert.ToInt32(masterRow["provinceId"]),
        //                        Cities = Convert.ToString(masterRow["Cities"]),
        //                        Allocatedwef = Convert.ToDateTime(masterRow["Allocatedwef"])
        //                    };
        //                }
        //                else
        //                {
        //                    return Ok(null);
        //                }

        //                if (ExpensePolicyDetail.Rows.Count > 0)
        //                {
        //                    for (int i = 0; i < ExpensePolicyDetail.Rows.Count; i++)
        //                    {
        //                        SaveExpensePolicyDetailModel ObjExpensePolicyData = new SaveExpensePolicyDetailModel
        //                        {
        //                            ID = Convert.ToInt32(ExpensePolicyDetail.Rows[i]["ID"]),
        //                            DID = Convert.ToInt32(ExpensePolicyDetail.Rows[i]["DID"]),
        //                            allowanceName = Convert.ToString(ExpensePolicyDetail.Rows[i]["Allowance"]),
        //                            Capped = Convert.ToBoolean(ExpensePolicyDetail.Rows[i]["Capped"]),
        //                            CappedAmountRs = Convert.ToInt32(ExpensePolicyDetail.Rows[i]["Amount"]),
        //                            AWBCFname = Convert.ToString(ExpensePolicyDetail.Rows[i]["Amountcarriedf"]),
        //                            LSB = Convert.ToString(ExpensePolicyDetail.Rows[i]["LastSavedby"]),
        //                            LSO = Convert.ToString(ExpensePolicyDetail.Rows[i]["LastSavedon"])
        //                        };
        //                        ObjExpensePolicyDataList.Add(ObjExpensePolicyData);
        //                    }
        //                }

        //            }
        //            return Ok(new { objExpensePolicyMaster, ObjExpensePolicyDataList });
        //        }
        //        catch (Exception ex)
        //        {
        //            return StatusCode((int)HttpStatusCode.ExpectationFailed, "Error Description : \"" + ex.Message + "\"");
        //        }
        //    }





    }
}