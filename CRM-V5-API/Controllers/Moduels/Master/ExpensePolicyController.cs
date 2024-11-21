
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
            //if (data == null)
            //{
            //    return BadRequest("Expense policy data is missing.");
            //}

            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            var masterEFI = data.MasterEFI;
            var expensePolicyDetailList = data.ExpensePolicyDetailList;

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
        new DataColumn("ID", typeof(int)),
        new DataColumn("DID", typeof(int)),
        new DataColumn("designationId", typeof(int)),
        new DataColumn("provinceId", typeof(int)),
        new DataColumn("Cities", typeof(string)),
        new DataColumn("Allocatedwef", typeof(string)),
        new DataColumn("EntUser", typeof(string)),
        new DataColumn("EntTerm", typeof(string)),
        new DataColumn("EntUserCode", typeof(string)),
        new DataColumn("EntTermIP", typeof(string)),
        new DataColumn("EntUserEmpID", typeof(string)),
        new DataColumn("EntUserEmpName", typeof(string))
            });

            var mainRow = mainDataTable.NewRow();
            mainRow["Compcode"] = Compcode;
            mainRow["ID"] = masterEFI.ID;
            mainRow["DID"] = masterEFI.DID;
            mainRow["designationId"] = masterEFI.designationId;
            mainRow["provinceId"] = masterEFI.provinceId;
            mainRow["Cities"] = masterEFI.Cities;
            mainRow["Allocatedwef"] = masterEFI.Allocatedwef.ToString("yyyy-MM-dd");
            mainRow["EntUser"] = EntUser;
            mainRow["EntUserCode"] = EntUserCode;
            mainRow["EntTerm"] = EntTerm;
            mainRow["EntTermIP"] = EntTermIP;
            mainRow["EntUserEmpID"] = EntUserEmpID;
            mainRow["EntUserEmpName"] = EntUserEmpName;

            mainDataTable.Rows.Add(mainRow);

            // Prepare details data table
            DataTable detailsDataTable = new DataTable();
            detailsDataTable.Columns.AddRange(new DataColumn[]
            {
                new DataColumn("DID", typeof(int)),
                new DataColumn("ID", typeof(int)),
                new DataColumn("Compcode", typeof(string)),
                new DataColumn("Allowance", typeof(string)),
                new DataColumn("Capped", typeof(Boolean)),
                new DataColumn("Amount", typeof(int)),
                new DataColumn("Amountcarriedf", typeof(string)),
                new DataColumn("LSB", typeof(string)),
                new DataColumn("LSO", typeof(string)),
                new DataColumn("EntUser", typeof(string)),
                new DataColumn("EntDateTime", typeof(string)),
                new DataColumn("EntTerm", typeof(string)),
                    });

            foreach (var expenseDetail in expensePolicyDetailList)
            {
                var detailRow = detailsDataTable.NewRow();
                detailRow["ID"] = expenseDetail.DID;
                detailRow["DID"] = expenseDetail.DID;
                detailRow["Compcode"] = Compcode;
                detailRow["Allowance"] = expenseDetail.Allowance;
                detailRow["Capped"] = expenseDetail.Capped;
                detailRow["Amount"] = expenseDetail.Amount ?? 0;
                detailRow["Amountcarriedf"] = expenseDetail.AWBCF;
                detailRow["LSB"] = expenseDetail.LSB;
                detailRow["LSO"] = expenseDetail.LSO;
                detailRow["EntUser"] = EntUser;
                detailRow["EntDateTime"] = EntDateTime;
                detailRow["EntTerm"] = EntTerm;

                detailsDataTable.Rows.Add(detailRow);
            }

            // Save to database
            string message;
            if (ExpensePolicyManagement.SaveExpencePolicyData(mainDataTable, detailsDataTable, _configuration.GetConnectionString("ConnectionString"), out message))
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

        public IActionResult GetExpensePolicyData(string compCode,  int designationId, int provinceId, string Cities , DateTime Allocatedwef)
        {

            Console.WriteLine("compCode: " + compCode);
            Console.WriteLine("designationId: " + designationId);
            Console.WriteLine("provinceId: " + provinceId);
            Console.WriteLine("Cities: " + Cities);
            Console.WriteLine("Allocatedwef: " + Allocatedwef);

            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
            EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty;
            Utilities Utilities = new Utilities(_configuration);
            Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            EntUser = Utilities.GetUserid(Prefix);


            DataTable ExpensePolicyData = ExpensePolicyManagement.GetExpensePolicyData(compCode, designationId, provinceId, Cities, Allocatedwef, _configuration.GetConnectionString("ConnectionString"));


            if (ExpensePolicyData.Rows.Count > 0)
            {

                List<SaveExpensePolicyDetailModel> ObjEmailPolicyList = new List<SaveExpensePolicyDetailModel>();
                for (int i = 0; i < ExpensePolicyData.Rows.Count; i++)
                {
                    SaveExpensePolicyDetailModel ObjEmailPolicy = new SaveExpensePolicyDetailModel();
                    ObjEmailPolicy.Allowance = Convert.ToString(ExpensePolicyData.Rows[i]["Allowance"]);
                    ObjEmailPolicy. Capped = Convert.ToBoolean(ExpensePolicyData.Rows[i]["Capped"]);
                    ObjEmailPolicy.Amount = Convert.ToInt32(ExpensePolicyData.Rows[i]["Amount"]);
                    ObjEmailPolicy.AWBCF = Convert.ToInt32(ExpensePolicyData.Rows[i]["Amountcarriedf"]);
                    ObjEmailPolicy.LSB = Convert.ToString(ExpensePolicyData.Rows[i]["LastSavedby"]);
                    ObjEmailPolicy.LSO = Convert.ToDateTime(ExpensePolicyData.Rows[i]["LastSavedon"]);

                    ObjEmailPolicyList.Add(ObjEmailPolicy);
                }
                return Ok(ObjEmailPolicyList);
            }
            else
            {
                Console.WriteLine("No data found in the database for the given compCode and selectedTeamListRole.");
                return Ok(new List<SaveApprovalAuthorityModel>());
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
                    LSO = DateTime.Parse(EntDateTime)
                }
            };

            // Return the result
            return Ok(ObjEmailPolicyList);
        }

        //[HttpGet("GetExpensePolicyDataCopy/{compCode}")]
        //public IActionResult GetExpensePolicyDataCopy(string compCode)
        //{
        //    if (string.IsNullOrEmpty(compCode))
        //    {
        //        return BadRequest("Company code is required.");
        //    }

        //    Console.WriteLine($"Received compCode: {compCode}");

        //    // Simulate utilities functionality
        //    var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
        //    string connectionString = _configuration.GetConnectionString("ConnectionString");

        //    Utilities Utilities = new Utilities(_configuration);
        //    string Compcode = Utilities.GetCompanyId(clientIP);
        //    string Prefix = Utilities.GetPrefix(clientIP);
        //    string EntUser = Utilities.GetUserid(Prefix);
        //    string EntUserCode = Utilities.UserIdCode(Prefix);
        //    string EntTerm = Utilities.GetTerminalId(HttpContext);
        //    string EntTermIP = Utilities.GetTerminalIP(HttpContext);
        //    string EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
        //    string EntUserEmpName = Utilities.GetUserEmpName(Prefix);
        //    string EntDateTime = DateTime.Now.ToString("yyyy-MM-dd");

        //    // Example dataset to simulate rows (replace with actual data source)
        //    var exampleRows = new List<string> { "Allowance 1", "Allowance 2", "Allowance 3" }; // Mock data

        //    var ObjEmailPolicyList = new List<SaveExpensePolicyDetailModel>();

        //    // Apply loop to generate multiple rows
        //    for (int i = 0; i < exampleRows.Count; i++)
        //    {
        //        ObjEmailPolicyList.Add(new SaveExpensePolicyDetailModel
        //        {
        //            LSB = $"{EntUserEmpName} - Row {i + 1}", // Example value with row-specific text
        //            LSO = DateTime.Parse(EntDateTime).AddDays(i) // Example with incremented dates
        //        });
        //    }

        //    // Return the result
        //    return Ok(ObjEmailPolicyList);
        //}



    }
}