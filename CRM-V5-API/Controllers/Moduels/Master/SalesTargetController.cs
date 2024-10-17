using ExcelDataReader;
using CRM_V5_API.Models.Modules;
using CRM_V5_API.Models.Modules.Master;
using Microsoft.AspNetCore.Mvc;
using static CRM_V5_API.Models.Modules.Master.SalesTargetComponent;
using System.Data;
using System.Reflection;
using CRM_V5_API.Models.Modules.Setup;
using System.Security.Cryptography;
using CRM_V5_API.Service;
using CRM_V5_API.App_Start;
using System.Drawing;
using System.Net;
using static CRM_V5_API.Models.Modules.Master.BrickShareComponent;
using CRM_V5_API.Models.General;
using static CRM_V5_API.Models.General.GeneralComponent;
using Newtonsoft.Json;
using static CRM_V5_API.Models.Modules.Master.IncentiveProcessManagement;
using System.Text.Json.Nodes;
using static CRM_V5_API.Controllers.Security.SecurityController;
using System.ComponentModel.Design;
using System.Net.Http.Headers;
using System.Text.Json.Nodes;


namespace CRM_V5_API.Controllers.Modules.Master
{
    [Produces("application/json")]
    [Microsoft.AspNetCore.Mvc.Route("api/SalesTarget")]
    public class SalesTargetController : Controller
    {

        private readonly IHttpContextAccessor _httpContextAccessor;
        public readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;
        public SalesTargetController(IConfiguration configuration, ITokenService tokenService, IHttpContextAccessor httpContextAccessor)
        {
            _configuration = configuration;
            _tokenService = tokenService;
            _httpContextAccessor = httpContextAccessor;
        }


        [HttpGet("GetTeams/{companyId}/{selectedEmployee}/{Type}/{LoginEmpID?}/{LoginUserRole?}")]
        public IActionResult GetTeams(string companyId, string selectedEmployee, int Type, int LoginEmpID = 0, string LoginUserRole = "")
        {

            DataTable Teams = SalesTargetComponent.GetTeams(companyId, selectedEmployee, Type, LoginEmpID, LoginUserRole, _configuration.GetConnectionString("ConnectionString").ToString());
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


        [Microsoft.AspNetCore.Mvc.HttpGet("GetPM/{companyId}/{LoginEmpid}/{LoginUserid}/{LoginUserRole}")]
        public IActionResult GetPM(string companyId, int LoginEmpid, string LoginUserid, string LoginUserRole)

        {
            DataTable TeamTerritoryDSM = SalesTargetComponent.GetPM(companyId, LoginEmpid, LoginUserid, LoginUserRole, _configuration.GetConnectionString("ConnectionString").ToString());
            List<BTeamPMModel> TeamDSMModelList = new List<BTeamPMModel>();

            if (TeamTerritoryDSM.Rows.Count > 0) // Ensure there are at least two tables
            {
                for (int i = 0; i < TeamTerritoryDSM.Rows.Count; i++)
                {
                    BTeamPMModel TeamDSMModelObj = new BTeamPMModel();
                    TeamDSMModelObj.CompCode = Convert.ToString(TeamTerritoryDSM.Rows[i]["Compcode"]);
                    TeamDSMModelObj.EmpCode = Convert.ToString(TeamTerritoryDSM.Rows[i]["EmpCode"]);
                    TeamDSMModelObj.EmpName = Convert.ToString(TeamTerritoryDSM.Rows[i]["EmpName"]);
                    TeamDSMModelObj.EmpRole = Convert.ToString(TeamTerritoryDSM.Rows[i]["EmpRole"]);
                    TeamDSMModelList.Add(TeamDSMModelObj);

                }
                if (TeamDSMModelList.Count > 0)
                {
                    return Ok(TeamDSMModelList);
                }
                else
                {
                    return NotFound(new APIResponse { StatusCode = 100, Message = "No data found" });
                }
            }
            else
                return Ok(TeamDSMModelList);
        }


        [HttpGet("GetSalesTarget/{companyId}/{teamId}/{LoginEmpid}/{Approvallevel}/{UserID}/{LoginUserRole}/{SelectedFY}")]
        public IActionResult GetSalesTarget(string companyId, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedFY)
        {
            DataTable Territories = SalesTargetComponent.GetSalesTarget(companyId, teamId, LoginEmpid, Approvallevel, UserID, LoginUserRole, "0", SelectedFY, SelectedFY, _configuration.GetConnectionString("ConnectionString").ToString());
            List<SalesTargetModel> TeamTerritoriesList = new List<SalesTargetModel>();
            if (Territories.Rows.Count > 0)
            {
                for (int i = 0; i < Territories.Rows.Count; i++)
                {
                    SalesTargetModel TeamTerritories = new SalesTargetModel();
                    TeamTerritories.Compcode = Convert.ToString(Territories.Rows[i]["Comcode"]);
                    TeamTerritories.TeamId = Convert.ToString(Territories.Rows[i]["Teamid"]);
                    TeamTerritories.Name = Convert.ToString(Territories.Rows[i]["Name"]);
                    TeamTerritories.RegionId = Convert.ToString(Territories.Rows[i]["RegionId"]);
                    TeamTerritories.RegionName = Convert.ToString(Territories.Rows[i]["RegionName"]);
                    TeamTerritories.DistrictId = Convert.ToString(Territories.Rows[i]["DistrictId"]);
                    TeamTerritories.DistrictName = Convert.ToString(Territories.Rows[i]["DistrictName"]);
                    TeamTerritories.TerritoryId = Convert.ToString(Territories.Rows[i]["TerritoryId"]);
                    TeamTerritories.TerritoryName = Convert.ToString(Territories.Rows[i]["TerritoryName"]);
                    TeamTerritories.AlreadyUploaded = Convert.ToString(Territories.Rows[i]["AlreadyUploaded"]);
                    TeamTerritories.UserEmpName = Convert.ToString(Territories.Rows[i]["UserEmpName"]);
                    TeamTerritories.EntDate = Convert.ToString(Territories.Rows[i]["EntDate"]);
                    //TeamTerritories.LastData = Convert.ToString(Territories.Rows[i]["LastData"]);
                    TeamTerritoriesList.Add(TeamTerritories);

                }

                if (TeamTerritoriesList.Count > 0)
                {

                    return Ok(TeamTerritoriesList);
                }
                else
                {
                    return Ok(TeamTerritoriesList);
                }

            }
            else
                return Ok(TeamTerritoriesList);

        }


        [HttpGet("GetSalesTargetSample/{companyId}/{teamId}/{LoginEmpid}/{Approvallevel}/{UserID}/{LoginUserRole}/{SelectedFY}")]
        public IActionResult GetSalesTargetSample(string companyId, string teamId, string LoginEmpid, int Approvallevel, string UserID, string LoginUserRole, string SelectedFY)
        {
            DataTable Territories = SalesTargetComponent.GetSalesTargetSample (companyId, teamId, LoginEmpid, Approvallevel, UserID, LoginUserRole, "0", SelectedFY, SelectedFY, _configuration.GetConnectionString("ConnectionString").ToString());
            List<SalesTargetExcelModel> TeamTerritoriesList = new List<SalesTargetExcelModel>();
            if (Territories.Rows.Count > 0)
            {
                for (int i = 0; i < Territories.Rows.Count; i++)
                {
                    SalesTargetExcelModel TeamTerritories = new SalesTargetExcelModel();
                    TeamTerritories.FiscalYearFromDate = Convert.ToString(Territories.Rows[i]["FiscalYearFromDate"]);
                    TeamTerritories.FiscalYearToDate = Convert.ToString(Territories.Rows[i]["FiscalYearToDate"]);
                    TeamTerritories.Team = Convert.ToString(Territories.Rows[i]["Team"]);
                    TeamTerritories.RegionId = Convert.ToString(Territories.Rows[i]["RegionId"]);
                    TeamTerritories.RegionName = Convert.ToString(Territories.Rows[i]["RegionName"]);
                    TeamTerritories.DistrictId = Convert.ToString(Territories.Rows[i]["DistrictId"]);
                    TeamTerritories.DistrictName = Convert.ToString(Territories.Rows[i]["DistrictName"]);
                    TeamTerritories.TerritoryId = Convert.ToString(Territories.Rows[i]["TerritoryId"]);
                    TeamTerritories.TerritoryName = Convert.ToString(Territories.Rows[i]["TerritoryName"]);
                    TeamTerritories.SalesType = Convert.ToString(Territories.Rows[i]["SalesType"]);
                    TeamTerritories.ProductId = Convert.ToString(Territories.Rows[i]["ProductId"]);
                    TeamTerritories.Product = Convert.ToString(Territories.Rows[i]["Product"]);
                    TeamTerritories.Rate = Convert.ToString(Territories.Rows[i]["Rate"]);
                    TeamTerritories.Jul = Convert.ToString(Territories.Rows[i]["Jul"]);
                    TeamTerritories.Aug = Convert.ToString(Territories.Rows[i]["Aug"]);
                    TeamTerritories.Sep = Convert.ToString(Territories.Rows[i]["Sep"]);
                    TeamTerritories.Oct = Convert.ToString(Territories.Rows[i]["Oct"]);
                    TeamTerritories.Nov = Convert.ToString(Territories.Rows[i]["Nov"]);
                    TeamTerritories.Dec = Convert.ToString(Territories.Rows[i]["Dec"]);
                    TeamTerritories.Jan = Convert.ToString(Territories.Rows[i]["Jan"]);
                    TeamTerritories.Feb = Convert.ToString(Territories.Rows[i]["Feb"]);
                    TeamTerritories.Mar = Convert.ToString(Territories.Rows[i]["Mar"]);
                    TeamTerritories.Apr = Convert.ToString(Territories.Rows[i]["Apr"]);
                    TeamTerritories.May = Convert.ToString(Territories.Rows[i]["May"]);
                    TeamTerritories.Jun = Convert.ToString(Territories.Rows[i]["Jun"]);
                    TeamTerritoriesList.Add(TeamTerritories);

                }

                if (TeamTerritoriesList.Count > 0)
                {

                    return Ok(TeamTerritoriesList);
                }
                else
                {
                    return Ok(TeamTerritoriesList);
                }

            }
            else
                return Ok(TeamTerritoriesList);

        }



        [HttpPost("GetSalesTargetSampleReport")]
        public IActionResult GetSalesTargetSampleReport([FromBody] JsonObject Json)
        {
            try
            {

                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string connectionString = _configuration.GetConnectionString("ConnectionString");
                SalesTargetsReportDataModel incentiveData = JsonConvert.DeserializeObject<SalesTargetsReportDataModel>(Json.ToString());

                // Extract data from the deserialized object
                string companyId = incentiveData.companyId;
                string teamId = incentiveData.teamId;
                string LoginEmpid = incentiveData.LoginEmpid;
                int Approvallevel = Convert.ToInt32(incentiveData.Approvallevel);
                string UserID = incentiveData.UserID;
                string LoginUserRole = incentiveData.LoginUserRole;
                string SelectedFY = incentiveData.SelectedFY;


                string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
                EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty, companyName = string.Empty;
                Utilities Utilities = new Utilities(_configuration);
                companyName = Utilities.GetCompanyName(clientIP);
                string Prefix = Utilities.GetPrefix(clientIP);
                EntUser = Utilities.GetUserid(Prefix);
                EntTerm = Utilities.GetTerminalId(HttpContext);
                EntTermIP = Utilities.GetTerminalIP(HttpContext);

                DataTable incentiveProcessDataTable = SalesTargetComponent.GetCustomerSalesYtd(companyId, teamId, LoginEmpid, Approvallevel, UserID, LoginUserRole, "0", SelectedFY, SelectedFY, _configuration.GetConnectionString("ConnectionString").ToString());
               // DataTable incentiveProcessDataTable = SalesTargetComponent.GetSalesTargetSample(companyId, teamId, LoginEmpid, Approvallevel, UserID, LoginUserRole, "0", SelectedFY, SelectedFY, _configuration.GetConnectionString("ConnectionString").ToString());

                // DataSet incentiveProcessDataSet = IncentiveProcessManagement.GetIncentiveProcessReport(compCode, FiscalYearCode, MonthYear, TeamIDs, RoleIDs, AreaIDs, GroupByIDs, connectionString);

                // DataTable incentiveProcessDataTable = null;


                // incentiveProcessDataTable = incentiveProcessDataSet.Tables[0];

                byte[] fileBytes = null;

                fileBytes = ExcelReportServicesForST.GenerateExcelReports(incentiveProcessDataTable);


                if (fileBytes == null)
                {
                    return BadRequest("Error generating report.");
                }

                var content = new ByteArrayContent(fileBytes);
                content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = "SalesTargetReport.xlsx"
                };

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "samplesalestargets.xlsx");
            }
            catch (Exception ex)
            {

                return StatusCode((int)HttpStatusCode.ExpectationFailed, "Error Occurred.");
            }
        }


        // [HttpPost("ImportExcel")]
        [HttpPost("ImportExcel/{teamId}/{SelectedFY}")]
        public async Task<string>  ImportExcel(string teamId, string SelectedFY)
        {
            try
            {
                DataSet ds = new DataSet();
                string CheckSuccess = string.Empty;
                SalesTargetComponent cmpObj = new SalesTargetComponent();
                var httpRequest = HttpContext.Request;
                //                var postedFile = httpRequest.Files["Image"];
                var formCollection = await httpRequest.ReadFormAsync();
                var files = formCollection.Files;
                var postedFile = files.FirstOrDefault();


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



                //var isExcelGeneral = httpRequest["isExcelGeneral"];
                IExcelDataReader excelReader;
               // string IsOnlyCultureEdition = Convert.ToString(Utilities.GetScalarData("select dbo.Fn_CheckIsOnlyCultureEdition(" + Utilities.GetCompanyId() + ")")) == "0" ? "Y" : "N";

                if (postedFile.Length > 0)
                {
                    excelReader = ExcelReaderFactory.CreateOpenXmlReader(postedFile.OpenReadStream() );

                    ds = excelReader.AsDataSet();
                    excelReader.Close();
                }

                //return null ;
                //chnange for testing

                DataTable dtProfileBasic = new DataTable();


                //dtProfileBasic.Columns.Add("CompCode", typeof(string));
                dtProfileBasic.Columns.Add("FiscalYearFromDate", typeof(string));
                dtProfileBasic.Columns.Add("FiscalYearToDate", typeof(string));
                dtProfileBasic.Columns.Add("TeamId", typeof(string));
                dtProfileBasic.Columns.Add("RegionID", typeof(string));
                dtProfileBasic.Columns.Add("RegionName", typeof(string));
                dtProfileBasic.Columns.Add("DistrictID", typeof(string));
                dtProfileBasic.Columns.Add("DistrictName", typeof(string));
                dtProfileBasic.Columns.Add("TerritoryId", typeof(string));
                dtProfileBasic.Columns.Add("TerritoryName", typeof(string));
                dtProfileBasic.Columns.Add("SalesType", typeof(string));
                dtProfileBasic.Columns.Add("ProductID", typeof(string));
                dtProfileBasic.Columns.Add("ProductName", typeof(string));
                dtProfileBasic.Columns.Add("Rate", typeof(string));
                dtProfileBasic.Columns.Add("Jul", typeof(string));
                dtProfileBasic.Columns.Add("Aug", typeof(string));
                dtProfileBasic.Columns.Add("Sep", typeof(string));
                dtProfileBasic.Columns.Add("Oct", typeof(string));
                dtProfileBasic.Columns.Add("Nov", typeof(string));
                dtProfileBasic.Columns.Add("Dec", typeof(string));
                dtProfileBasic.Columns.Add("Jan", typeof(string));
                dtProfileBasic.Columns.Add("Feb", typeof(string));
                dtProfileBasic.Columns.Add("Mar", typeof(string));
                dtProfileBasic.Columns.Add("Apr", typeof(string));
                dtProfileBasic.Columns.Add("May", typeof(string));
                dtProfileBasic.Columns.Add("Jun", typeof(string));
                //dtProfileBasic.Columns.Add("JulValue", typeof(string));
                //dtProfileBasic.Columns.Add("AugValue", typeof(string));
                //dtProfileBasic.Columns.Add("SepValue", typeof(string));

                //dtProfileBasic.Columns.Add("OctValue", typeof(string));
                //dtProfileBasic.Columns.Add("NovValue", typeof(string));
                //dtProfileBasic.Columns.Add("DecValue", typeof(string));
                //dtProfileBasic.Columns.Add("JanValue", typeof(string));
                //dtProfileBasic.Columns.Add("FebValue", typeof(string));
                //dtProfileBasic.Columns.Add("MarValue", typeof(string));
                //dtProfileBasic.Columns.Add("AprValue", typeof(string));
                //dtProfileBasic.Columns.Add("MayValue", typeof(string));
                //dtProfileBasic.Columns.Add("JunValue", typeof(string));


                if (ds != null && ds.Tables.Count != 0)
                {

                    if (ds.Tables[0].Columns.Count == 0)
                    {
                        return "No data found in excel sheet or problem in reading excel file";// Request.CreateResponse(HttpStatusCode.OK, "No data found in excel sheet or problem in reading excel file");
                    }
                    if (ds.Tables[0].Columns.Count != 25)
                    {
                        return "Format of Excel sheet columns is not correct";// Request.CreateResponse(HttpStatusCode.OK, "No data found in excel sheet or problem in reading excel file");
                    }

                    ds.Tables[0].AsEnumerable().CopyToDataTable<DataRow>(dtProfileBasic, LoadOption.OverwriteChanges);
                    dtProfileBasic.Rows.RemoveAt(0);
                }
                else
                {
                    return "No data found in excel sheet or problem in reading excel file";// Request.CreateResponse(HttpStatusCode.OK, "No data found in excel sheet or problem in reading excel file");
                }

                //dtProfileBasic.Columns["CompCode"].SetOrdinal(0);
                dtProfileBasic.Columns["FiscalYearFromDate"].SetOrdinal(0);
                dtProfileBasic.Columns["FiscalYearToDate"].SetOrdinal(1);
                dtProfileBasic.Columns["TeamId"].SetOrdinal(2);
                dtProfileBasic.Columns["RegionID"].SetOrdinal(3);
                dtProfileBasic.Columns["RegionName"].SetOrdinal(4);
                dtProfileBasic.Columns["DistrictID"].SetOrdinal(5);
                dtProfileBasic.Columns["DistrictName"].SetOrdinal(6);
                dtProfileBasic.Columns["TerritoryId"].SetOrdinal(7);
                dtProfileBasic.Columns["TerritoryName"].SetOrdinal(8);
                dtProfileBasic.Columns["SalesType"].SetOrdinal(9);
                dtProfileBasic.Columns["ProductID"].SetOrdinal(10);
                dtProfileBasic.Columns["ProductName"].SetOrdinal(11);
                dtProfileBasic.Columns["Rate"].SetOrdinal(12);
                dtProfileBasic.Columns["Jul"].SetOrdinal(13);
                dtProfileBasic.Columns["Aug"].SetOrdinal(14);
                dtProfileBasic.Columns["Sep"].SetOrdinal(15);
                dtProfileBasic.Columns["Oct"].SetOrdinal(16);
                dtProfileBasic.Columns["Nov"].SetOrdinal(17);
                dtProfileBasic.Columns["Dec"].SetOrdinal(18);
                dtProfileBasic.Columns["Jan"].SetOrdinal(19);
                dtProfileBasic.Columns["Feb"].SetOrdinal(20);
                dtProfileBasic.Columns["Mar"].SetOrdinal(21);
                dtProfileBasic.Columns["Apr"].SetOrdinal(22);
                dtProfileBasic.Columns["May"].SetOrdinal(23);
                dtProfileBasic.Columns["Jun"].SetOrdinal(24);
                //dtProfileBasic.Columns["JulValue"].SetOrdinal(22);
                //dtProfileBasic.Columns["AugValue"].SetOrdinal(23);
                //dtProfileBasic.Columns["SepValue"].SetOrdinal(24);
                //dtProfileBasic.Columns["OctValue"].SetOrdinal(25);
                //dtProfileBasic.Columns["NovValue"].SetOrdinal(26);
                //dtProfileBasic.Columns["DecValue"].SetOrdinal(27);
                //dtProfileBasic.Columns["JanValue"].SetOrdinal(28);
                //dtProfileBasic.Columns["FebValue"].SetOrdinal(29);
                //dtProfileBasic.Columns["MarValue"].SetOrdinal(30);
                //dtProfileBasic.Columns["AprValue"].SetOrdinal(31);
                //dtProfileBasic.Columns["MayValue"].SetOrdinal(32);
                //dtProfileBasic.Columns["JunValue"].SetOrdinal(33);


                if (dtProfileBasic != null && dtProfileBasic.Rows.Count > 0)
                {
                    if (dtProfileBasic.Columns.Count == 25) // Check Excel Sheet Exist in General Setups
                    {
                        DataRow row = dtProfileBasic.Rows[0];
                        string FromFY = row["FiscalYearFromDate"].ToString();
                        string namedColumnValue = row["TeamId"].ToString();

                        if(Convert.ToDateTime(FromFY).Year.ToString() != SelectedFY.Substring(0, 4))
                            return "Cannot proceed! Excel Sheet does not contain data for selected Fiscal Year";

                        if (namedColumnValue!= teamId)
                            return "Cannot proceed! Excel Sheet does not contain data for selected Team";

                        int insertedcount = 0;
                        CheckSuccess = cmpObj.InsertSalesTarget(dtProfileBasic,EntUser, "salestargetsupload", EntUserEmpID ,EntUserEmpName ,EntUserCode,EntTerm,EntTermIP    , _configuration.GetConnectionString("ConnectionString").ToString());
                        if (CheckSuccess.Equals("Success"))
                        {
                            //result result1 = new result();
                            //result1.Id = insertedcount;
                            //result1.Result = "Success";
                            return "Success"; // Request.CreateResponse(HttpStatusCode.OK, "Success");
                        }
                        else
                        {
                            return "Failed";// Request.CreateResponse(HttpStatusCode.OK, CheckSuccess);
                        }

                        //string spResult = string.Empty;
                        //DataTable Result = cmpObj.EmployeeProfileValidation(dtProfileBasic, out spResult);
                        //if (spResult.Equals("Success"))
                        //{
                        //    if (Result != null && Result.Rows.Count > 0)
                        //    {
                        //DataRow[] result = Result.Select("IsError = 1");
                        //if (result.Length > 0)
                        //{
                        //if ((string.IsNullOrEmpty(Convert.ToString(isExcelGeneral)) ? "YES" : isExcelGeneral).ToUpper() == "NO")
                        //{
                        //    return Request.CreateResponse(HttpStatusCode.OK, "NoOK");
                        //}
                        //else
                        //{
                        //using (ExcelPackage pck = new ExcelPackage())
                        //{
                        //    Dictionary<string, string> labelList = LabelsFetching("ImportBasicProfileSetupGeneral", "");
                        //    ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Sheet1");
                        //    ws.Cells[1, 1].Value = labelList["EmployeeCode"] + "*";
                        //    ws.Cells[1, 1].AddComment("Hint:\r\n " + labelList["uploadEmployeeCodeComment"] + ".", "JK");
                        //    ws.Cells[1, 1].Comment.AutoFit = true;
                        //    ws.Cells[1, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        //    ws.Cells[1, 1].Style.Fill.BackgroundColor.SetColor(Color.LightGray);

                        //    ws.Cells[1, 2].Value = labelList["Title"];
                        //    ws.Cells[1, 2].AddComment("Hint:\r\n " + labelList["uploadTitleComment"] + ".", "JK");
                        //    ws.Cells[1, 2].Comment.AutoFit = true;

                        //    ws.Cells[1, 3].Value = labelList["FirstName"] + "*";
                        //    ws.Cells[1, 3].AddComment("Hint:\r\n " + "Mandatory", "JK");
                        //    ws.Cells[1, 3].Comment.AutoFit = true;
                        //    ws.Cells[1, 3].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        //    ws.Cells[1, 3].Style.Fill.BackgroundColor.SetColor(Color.LightGray);

                        //    ws.Cells[1, 4].Value = labelList["MiddleName"];


                        //    ws.Cells[1, 5].Value = labelList["LastName"] + "*";
                        //    ws.Cells[1, 5].AddComment("Hint:\r\n " + "Mandatory" + ".", "JK");
                        //    ws.Cells[1, 5].Comment.AutoFit = true;
                        //    ws.Cells[1, 5].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        //    ws.Cells[1, 5].Style.Fill.BackgroundColor.SetColor(Color.LightGray);

                        //    ws.Cells[1, 6].Value = labelList["Division"];
                        //    ws.Cells[1, 7].Value = labelList["Department"];
                        //    ws.Cells[1, 8].Value = labelList["SubDepartment"];
                        //    ws.Cells[1, 9].Value = labelList["Designation"];
                        //    ws.Cells[1, 10].Value = labelList["Grade"];
                        //    ws.Cells[1, 11].Value = labelList["OfficialEmail"];
                        //    ws.Cells[1, 12].Value = labelList["PayrollGroup"] + "*";
                        //    ws.Cells[1, 12].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        //    ws.Cells[1, 12].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                        //    ws.Cells[1, 12].AddComment("Hint:\r\n " + "Mandatory", "JK");
                        //    ws.Cells[1, 12].Comment.AutoFit = true;

                        //    ws.Cells[1, 13].Value = labelList["Region"];
                        //    ws.Cells[1, 14].Value = labelList["Location"];
                        //    ws.Cells[1, 15].Value = labelList["DateofBirth"] + "*";
                        //    ws.Cells[1, 15].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        //    ws.Cells[1, 15].Style.Fill.BackgroundColor.SetColor(Color.LightGray);

                        //    ws.Cells[1, 16].Value = labelList["IDcardNumber"];

                        //    ws.Cells[1, 17].Value = labelList["PassportNo"];


                        //    ws.Cells[1, 18].Value = labelList["EmployeeCategory"] + "*";
                        //    ws.Cells[1, 18].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        //    ws.Cells[1, 18].Style.Fill.BackgroundColor.SetColor(Color.LightGray);

                        //    ws.Cells[1, 19].Value = labelList["EmployeeType"] + "*";
                        //    ws.Cells[1, 19].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        //    ws.Cells[1, 19].Style.Fill.BackgroundColor.SetColor(Color.LightGray);

                        //    ws.Cells[1, 20].Value = labelList["DefaultShift"] + "*";
                        //    ws.Cells[1, 20].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        //    ws.Cells[1, 20].Style.Fill.BackgroundColor.SetColor(Color.LightGray);

                        //    ws.Cells[1, 21].Value = labelList["DateofJoining"] + "*";
                        //    ws.Cells[1, 21].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        //    ws.Cells[1, 21].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                        //    ws.Cells[1, 22].Value = labelList["DateofConfirmation"];
                        //    ws.Cells[1, 23].Value = labelList["DateofConfirmDue"];
                        //    if (IsOnlyCultureEdition.ToUpper().Equals("Y"))
                        //    {

                        //        ws.Cells[1, 24].Value = labelList["DateofConfirmationDueExtendedtill"];
                        //        ws.Cells[1, 25].Value = labelList["DateofLastProm"];
                        //        ws.Cells[1, 26].Value = labelList["DateofLastIncrement"];
                        //        ws.Cells[1, 27].Value = labelList["DateofNextIncrementDue"];
                        //        ws.Cells[1, 28].Value = labelList["DateofContractExp"];
                        //        ws.Cells[1, 29].Value = labelList["DateofInternshipExp"];
                        //        ws.Cells[1, 30].Value = labelList["BloodGroup"];
                        //        ws.Cells[1, 31].Value = labelList["Religion"];
                        //        ws.Cells[1, 32].Value = labelList["ExpiryDateofIDCard"];
                        //        ws.Cells[1, 33].Value = labelList["MaritalStatus"];
                        //        ws.Cells[1, 34].Value = labelList["Gender"];
                        //        ws.Cells[1, 35].Value = labelList["Nationality"];
                        //        ws.Cells[1, 36].Value = labelList["CountryCurrentAddress"];
                        //        ws.Cells[1, 37].Value = labelList["CityCurrentAddress"];
                        //        ws.Cells[1, 38].Value = labelList["PhoneNoRes"];
                        //        ws.Cells[1, 39].Value = labelList["PhoneNoCell"];
                        //        ws.Cells[1, 40].Value = labelList["PostalAddress"];
                        //    }
                        //    else
                        //    {
                        //        ws.Cells[1, 24].Value = labelList["Gender"];
                        //        ws.Cells[1, 25].Value = labelList["Nationality"];
                        //    }

                        //    //ws.Cells[1, 1].Value = labelList["EmployeeCode"];
                        //    //ws.Cells[1, 2].Value = labelList["Title"];
                        //    //ws.Cells[1, 3].Value = labelList["FirstName"];
                        //    //ws.Cells[1, 4].Value = labelList["MiddleName"];
                        //    //ws.Cells[1, 5].Value = labelList["LastName"];
                        //    //ws.Cells[1, 6].Value = labelList["Division"];
                        //    //ws.Cells[1, 7].Value = labelList["Department"];
                        //    //ws.Cells[1, 8].Value = labelList["SubDepartment"];
                        //    //ws.Cells[1, 9].Value = labelList["Designation"];
                        //    //ws.Cells[1, 10].Value = labelList["Grade"];
                        //    //ws.Cells[1, 11].Value = labelList["OfficialEmail"];
                        //    //ws.Cells[1, 12].Value = labelList["PayrollGroup"];
                        //    //ws.Cells[1, 13].Value = labelList["Region"];
                        //    //ws.Cells[1, 14].Value = labelList["Location"];
                        //    //ws.Cells[1, 15].Value = labelList["DateofBirth"];
                        //    //ws.Cells[1, 16].Value = labelList["IDcardNumber"];
                        //    //ws.Cells[1, 17].Value = labelList["PassportNo"];
                        //    //ws.Cells[1, 18].Value = labelList["EmployeeCategory"];
                        //    //ws.Cells[1, 19].Value = labelList["EmployeeType"];
                        //    //ws.Cells[1, 20].Value = labelList["DefaultShift"];
                        //    //ws.Cells[1, 21].Value = labelList["DateofJoining"];
                        //    //ws.Cells[1, 22].Value = labelList["DateofConfirmation"];
                        //    //ws.Cells[1, 23].Value = labelList["DateofConfirmDue"];
                        //    //ws.Cells[1, 24].Value = labelList["DateofConfirmationDueExtendedtill"];
                        //    //ws.Cells[1, 25].Value = labelList["DateofLastProm"];
                        //    //ws.Cells[1, 26].Value = labelList["DateofLastIncrement"];
                        //    //ws.Cells[1, 27].Value = labelList["DateofNextIncrementDue"];
                        //    //ws.Cells[1, 28].Value = labelList["DateofContractExp"];
                        //    //ws.Cells[1, 29].Value = labelList["DateofInternshipExp"];
                        //    //ws.Cells[1, 30].Value = labelList["BloodGroup"];
                        //    //ws.Cells[1, 31].Value = labelList["Religion"];
                        //    //ws.Cells[1, 32].Value = labelList["ExpiryDateofIDCard"];
                        //    //ws.Cells[1, 33].Value = labelList["MaritalStatus"];
                        //    //ws.Cells[1, 34].Value = labelList["Gender"];
                        //    //ws.Cells[1, 35].Value = labelList["Nationality"];
                        //    //ws.Cells[1, 36].Value = labelList["CountryCurrentAddress"];
                        //    //ws.Cells[1, 37].Value = labelList["CityCurrentAddress"];
                        //    //ws.Cells[1, 38].Value = labelList["PhoneNoRes"];
                        //    //ws.Cells[1, 39].Value = labelList["PhoneNoCell"];
                        //    //ws.Cells[1, 40].Value  = labelList["PostalAddress"];

                        //    int count = 1;
                        //    int toColumn = 0;
                        //    foreach (DataRow dr in Result.Rows)
                        //    {
                        //        ws.Cells[count + 1, 1].Value = dr["EmpCode"];
                        //        ws.Cells[count + 1, 2].Value = dr["TitleID"];
                        //        ws.Cells[count + 1, 3].Value = dr["FirstName"];
                        //        ws.Cells[count + 1, 4].Value = dr["MidName"];
                        //        ws.Cells[count + 1, 5].Value = dr["LastName"];
                        //        ws.Cells[count + 1, 6].Value = dr["Division"];
                        //        ws.Cells[count + 1, 7].Value = dr["Department"];
                        //        ws.Cells[count + 1, 8].Value = dr["Sub_Department"];
                        //        ws.Cells[count + 1, 9].Value = dr["Designation"];
                        //        ws.Cells[count + 1, 10].Value = dr["Grade"];
                        //        ws.Cells[count + 1, 11].Value = dr["Email"];
                        //        ws.Cells[count + 1, 12].Value = dr["PayrollGroup"];
                        //        ws.Cells[count + 1, 13].Value = dr["Region"];
                        //        ws.Cells[count + 1, 14].Value = dr["Location"];
                        //        ws.Cells[count + 1, 15].Value = dr["DateofBirth"];
                        //        ws.Cells[count + 1, 16].Value = dr["CNIC"];
                        //        ws.Cells[count + 1, 17].Value = dr["PassportNo"];
                        //        ws.Cells[count + 1, 18].Value = dr["EmpCategory"];
                        //        ws.Cells[count + 1, 19].Value = dr["EmpType"];
                        //        ws.Cells[count + 1, 20].Value = dr["Shift"];
                        //        ws.Cells[count + 1, 21].Value = dr["DateJoin"];
                        //        ws.Cells[count + 1, 22].Value = dr["DateConfirm"];
                        //        ws.Cells[count + 1, 23].Value = dr["CDueDate"];
                        //        if (IsOnlyCultureEdition.ToUpper().Equals("Y"))
                        //        {

                        //            ws.Cells[count + 1, 24].Value = dr["ExtDate"];
                        //            ws.Cells[count + 1, 25].Value = dr["PermotionDate"];
                        //            ws.Cells[count + 1, 26].Value = dr["LastIncDate"];
                        //            ws.Cells[count + 1, 27].Value = dr["nextincDate"];
                        //            ws.Cells[count + 1, 28].Value = dr["ContractExpireDate"];
                        //            ws.Cells[count + 1, 29].Value = dr["InternExpiryDate"];
                        //            ws.Cells[count + 1, 30].Value = dr["BloodGroup"];
                        //            ws.Cells[count + 1, 31].Value = dr["Religion"];
                        //            ws.Cells[count + 1, 32].Value = dr["ExpiryDateofIDCard"];
                        //            ws.Cells[count + 1, 33].Value = dr["MaritalStatus"];
                        //            ws.Cells[count + 1, 34].Value = dr["Gender"];
                        //            ws.Cells[count + 1, 35].Value = dr["Nationality"];
                        //            ws.Cells[count + 1, 36].Value = dr["Country"];
                        //            ws.Cells[count + 1, 37].Value = dr["City"];
                        //            ws.Cells[count + 1, 38].Value = dr["PhoneNoRes"];
                        //            ws.Cells[count + 1, 39].Value = dr["PhoneNoCell"];
                        //            ws.Cells[count + 1, 40].Value = dr["PostalAddress"];
                        //            toColumn = 40;
                        //        }
                        //        else
                        //        {
                        //            ws.Cells[count + 1, 24].Value = dr["Gender"];
                        //            ws.Cells[count + 1, 25].Value = dr["Nationality"];
                        //            toColumn = 25;
                        //        }
                        //        if (Convert.ToBoolean(dr["IsError"].ToString()))
                        //        {
                        //            ws.Cells[count + 1, 1, count + 1, toColumn].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        //            ws.Cells[count + 1, 1, count + 1, toColumn].Style.Fill.BackgroundColor.SetColor(Color.LightGray);


                        //            string[] columnArry = Convert.ToString(dr["ColumnIndex"]).Split(new string[] { "@" }, StringSplitOptions.None);
                        //            string[] MessageArry = Convert.ToString(dr["ErrorMessage"]).Split(new string[] { "@" }, StringSplitOptions.None);
                        //            for (int i = 0; i < columnArry.Length; i++)
                        //            {
                        //                ws.Cells[count + 1, Convert.ToInt32(columnArry[i].Trim())].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        //                ws.Cells[count + 1, Convert.ToInt32(columnArry[i].Trim())].Style.Fill.BackgroundColor.SetColor(Color.Red);
                        //                ws.Cells[count + 1, Convert.ToInt32(columnArry[i].Trim())].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        //                if (ws.Cells[count + 1, Convert.ToInt32(columnArry[i].Trim())].Comment == null)
                        //                {

                        //                    ws.Cells[count + 1, Convert.ToInt32(columnArry[i].Trim())].AddComment("Error:\r\n " + MessageArry[i].Trim() + ".", "JK");
                        //                    ws.Cells[count + 1, Convert.ToInt32(columnArry[i].Trim())].Comment.AutoFit = true;
                        //                }
                        //                else
                        //                {
                        //                    string a = ws.Cells[count + 1, Convert.ToInt32(columnArry[i].Trim())].Comment.Text + "\r\n " + MessageArry[i].Trim() + ".";

                        //                    ws.Cells[count + 1, Convert.ToInt32(columnArry[i].Trim())].Comment.Text = a;
                        //                    ws.Cells[count + 1, Convert.ToInt32(columnArry[i].Trim())].Comment.AutoFit = true;
                        //                }
                        //            }

                        //        }
                        //        count++;
                        //    }
                        //    ws.Cells[1, 1, 1, toColumn].Style.Font.Bold = true;
                        //    ws.Cells[1, 1, 1000, toColumn].Style.Numberformat.Format = "@";
                        //    ws.Cells.AutoFitColumns(20, 1000);


                        //    HttpResponseMessage httpResponseMessage = new HttpResponseMessage();
                        //    Byte[] fileBytes = pck.GetAsByteArray();
                        //    httpResponseMessage.Content = new ByteArrayContent(fileBytes);
                        //    httpResponseMessage.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                        //    httpResponseMessage.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                        //    httpResponseMessage.Content.Headers.ContentLength = fileBytes.Length;
                        //    httpResponseMessage.StatusCode = HttpStatusCode.OK;
                        //    return httpResponseMessage;
                        //}
                        //}
                        //}
                        //else
                        //{
                        //    int insertedcount = 0;
                        //    CheckSuccess = cmpObj.InsertProfileBasic(dtProfileBasic, postedFile.FileName.ToString(), out insertedcount);
                        //    if (CheckSuccess.Equals("Success"))
                        //    {
                        //        result result1 = new result();
                        //        result1.Id = insertedcount;
                        //        result1.Result = "Success";
                        //        return Request.CreateResponse(HttpStatusCode.OK, result1);
                        //    }
                        //    else
                        //    {
                        //        return Request.CreateResponse(HttpStatusCode.OK, CheckSuccess);
                        //    }
                        //}
                        //    }
                        //    else
                        //    {
                        //        return Request.CreateResponse(HttpStatusCode.OK, "No result found from validation stored Procedure");
                        //    }
                        //}
                        //else
                        //{
                        //    return Request.CreateResponse(HttpStatusCode.OK, spResult);
                        //}
                    }
                    else
                    {
                        return "Excel Sheet Contain More than 25 columns";// Request.CreateResponse(HttpStatusCode.OK, "Excel Sheet Contain More than 33 columns");
                    }
                }
                else
                {
                    return "No data found in excel sheet";//  Request.CreateResponse(HttpStatusCode.OK, "No data found in excel sheet");
                }

            }
            catch (Exception ex)
            {
                return ex.Message; // Request.CreateResponse(HttpStatusCode.OK, ex.Message.ToString());
            }

        }


        //[RequestFormLimits(MultipartBodyLengthLimit = long.MaxValue)] // Increase limit if needed
        //public async Task<IActionResult> ImportExcelold([FromForm] IFormFile excelFile)
        //{
        //    if (excelFile != null && excelFile.Length > 0)
        //    {
        //        // Process uploaded Excel file
        //        var data = await ReadExcelDataAsync(excelFile);
        //        // ... do something with the data (e.g., save to database)
        //        return Ok("Excel data imported successfully!");
        //    }
        //    else
        //    {
        //        return BadRequest("No file uploaded or invalid file format!");
        //    }
        //}

        //private async Task<List<TargetModel>> ReadExcelDataAsync(IFormFile excelFile)
        //{
        //    // Code to read data from Excel file using ClosedXML
        //    // ... (similar to explanation in point 3 of MVC section)
        //    List<TargetModel> data = new List<TargetModel>();

        //    //using (var stream = excelFile.OpenReadStream())
        //    //{
        //    //    using (var workbook = new XLWorkbook(stream))
        //    //    {
        //    //        // Assuming you want to read data from the first worksheet:
        //    //        var worksheet = workbook.Worksheets.First();

        //    //        // Iterate through rows (skip header row if present)
        //    //        bool isFirstRow = true;
        //    //        foreach (var row in worksheet.Rows())
        //    //        {
        //    //            if (isFirstRow)
        //    //            {
        //    //                isFirstRow = false;
        //    //                continue; // Skip header row
        //    //            }

        //    //            // Create a new instance of your data type (replace with your actual logic)
        //    //            YourDataType item = new YourDataType();

        //    //            // Access cells and extract data based on your column structure:
        //    //            int columnIndex = 1; // Assuming column indexing starts from 1 (adjust as needed)
        //    //            item.Property1 = row.Cell(columnIndex++).GetValue<string>(); // Example for string property
        //    //            item.Property2 = row.Cell(columnIndex++).GetValue<int>();   // Example for integer property

        //    //            // ... extract data for other properties of YourDataType ...

        //    //            data.Add(item);
        //    //        }
        //    //    }
        //    //}

        //    return data;

        //}4


        //[Microsoft.AspNetCore.Mvc.HttpPost("InsertSalesTargets")]
        //// [CkeckSecurityRights("ImportBasicProfileSetupGeneral", Rights.Insert)]
        //public HttpResponseMessage InsertSalesTargets()
        //{

        //try
        //{
        //    DataSet ds = new DataSet();
        //    string CheckSuccess = string.Empty;
        //    SalesTargetComponent cmpObj = new SalesTargetComponent();
        //    var httpRequest = Request;  //HttpContext.Current.Request;
        //    var form = await Request.ReadFormAsync();
        //    var postedFile = form.Files.FirstOrDefault(f => f.Name == "Image");


        //   // var postedFile = httpRequest.Files["Image"];
        //    var isExcelGeneral = httpRequest["isExcelGeneral"];
        //    IExcelDataReader excelReader;
        //    string IsOnlyCultureEdition = Convert.ToString(Utilities.GetScalarData("select dbo.Fn_CheckIsOnlyCultureEdition(" + Utilities.GetCompanyId() + ")")) == "0" ? "Y" : "N";

        //    if (postedFile.ContentLength > 0)
        //    {
        //        excelReader = ExcelReaderFactory.CreateOpenXmlReader(postedFile.InputStream);

        //        ds = excelReader.AsDataSet();
        //        excelReader.Close();
        //    }
        //    DataTable dtProfileBasic = new DataTable();

        //    if (IsOnlyCultureEdition.ToUpper().Equals("Y"))
        //    {


        //        dtProfileBasic.Columns.Add("Employee code", typeof(string));
        //        dtProfileBasic.Columns.Add("Title", typeof(string));
        //        dtProfileBasic.Columns.Add("First Name", typeof(string));
        //        dtProfileBasic.Columns.Add("Middle Name", typeof(string));
        //        dtProfileBasic.Columns.Add("Last Name", typeof(string));
        //        dtProfileBasic.Columns.Add("Division", typeof(string));
        //        dtProfileBasic.Columns.Add("Department", typeof(string));
        //        dtProfileBasic.Columns.Add("Sub-Department", typeof(string));
        //        dtProfileBasic.Columns.Add("Designation", typeof(string));
        //        dtProfileBasic.Columns.Add("Grade", typeof(string));
        //        dtProfileBasic.Columns.Add("Official Email", typeof(string));
        //        dtProfileBasic.Columns.Add("Payroll Group", typeof(string));
        //        dtProfileBasic.Columns.Add("Region", typeof(string));
        //        dtProfileBasic.Columns.Add("Location", typeof(string));
        //        dtProfileBasic.Columns.Add("Date of birth", typeof(string));
        //        dtProfileBasic.Columns.Add("ID card Number", typeof(string));
        //        dtProfileBasic.Columns.Add("Passport No", typeof(string));
        //        dtProfileBasic.Columns.Add("Employee category", typeof(string));
        //        dtProfileBasic.Columns.Add("Employee Type", typeof(string));
        //        dtProfileBasic.Columns.Add("Default Shift", typeof(string));
        //        dtProfileBasic.Columns.Add("Date of joining", typeof(string));
        //        dtProfileBasic.Columns.Add("Date of confirmation", typeof(string));
        //        dtProfileBasic.Columns.Add("Date of confirmation Due", typeof(string));
        //        dtProfileBasic.Columns.Add("Date of Confirmation Due Extended till", typeof(string));
        //        dtProfileBasic.Columns.Add("Date of Last Promotion", typeof(string));
        //        dtProfileBasic.Columns.Add("Date of Last Increment", typeof(string));
        //        dtProfileBasic.Columns.Add("Date of Next Increment Due", typeof(string));
        //        dtProfileBasic.Columns.Add("Date of Contract Expiry", typeof(string));
        //        dtProfileBasic.Columns.Add("Date of Internship Expiry", typeof(string));
        //        dtProfileBasic.Columns.Add("Blood Group", typeof(string));
        //        dtProfileBasic.Columns.Add("Religion", typeof(string));
        //        dtProfileBasic.Columns.Add("Expiry Date of ID Card", typeof(string));
        //        dtProfileBasic.Columns.Add("Marital Status", typeof(string));
        //        dtProfileBasic.Columns.Add("Gender", typeof(string));
        //        dtProfileBasic.Columns.Add("Nationality", typeof(string));
        //        dtProfileBasic.Columns.Add("Country (Current Address)", typeof(string));
        //        dtProfileBasic.Columns.Add("City (Current Address)", typeof(string));
        //        dtProfileBasic.Columns.Add("Phone No. (Res)", typeof(string));
        //        dtProfileBasic.Columns.Add("Phone No. (Cell)", typeof(string));
        //        dtProfileBasic.Columns.Add("Postal Address", typeof(string));
        //    }
        //    else
        //    {

        //        dtProfileBasic.Columns.Add("Employee code", typeof(string));
        //        dtProfileBasic.Columns.Add("Title", typeof(string));
        //        dtProfileBasic.Columns.Add("First Name", typeof(string));
        //        dtProfileBasic.Columns.Add("Middle Name", typeof(string));
        //        dtProfileBasic.Columns.Add("Last Name", typeof(string));
        //        dtProfileBasic.Columns.Add("Division", typeof(string));
        //        dtProfileBasic.Columns.Add("Department", typeof(string));
        //        dtProfileBasic.Columns.Add("Sub-Department", typeof(string));
        //        dtProfileBasic.Columns.Add("Designation", typeof(string));
        //        dtProfileBasic.Columns.Add("Grade", typeof(string));
        //        dtProfileBasic.Columns.Add("Official Email", typeof(string));
        //        dtProfileBasic.Columns.Add("Payroll Group", typeof(string));
        //        dtProfileBasic.Columns.Add("Region", typeof(string));
        //        dtProfileBasic.Columns.Add("Location", typeof(string));
        //        dtProfileBasic.Columns.Add("Date of birth", typeof(string));
        //        dtProfileBasic.Columns.Add("ID card Number", typeof(string));
        //        dtProfileBasic.Columns.Add("Passport No", typeof(string));
        //        dtProfileBasic.Columns.Add("Employee category", typeof(string));
        //        dtProfileBasic.Columns.Add("Employee Type", typeof(string));
        //        dtProfileBasic.Columns.Add("Default Shift", typeof(string));
        //        dtProfileBasic.Columns.Add("Date of joining", typeof(string));
        //        dtProfileBasic.Columns.Add("Date of confirmation", typeof(string));
        //        dtProfileBasic.Columns.Add("Date of confirmation Due", typeof(string));
        //        dtProfileBasic.Columns.Add("Gender", typeof(string));
        //        dtProfileBasic.Columns.Add("Nationality", typeof(string));

        //        dtProfileBasic.Columns.Add("Date of Confirmation Due Extended till", typeof(string));
        //        dtProfileBasic.Columns.Add("Date of Last Promotion", typeof(string));
        //        dtProfileBasic.Columns.Add("Date of Last Increment", typeof(string));
        //        dtProfileBasic.Columns.Add("Date of Next Increment Due", typeof(string));
        //        dtProfileBasic.Columns.Add("Date of Contract Expiry", typeof(string));
        //        dtProfileBasic.Columns.Add("Date of Internship Expiry", typeof(string));
        //        dtProfileBasic.Columns.Add("Blood Group", typeof(string));
        //        dtProfileBasic.Columns.Add("Religion", typeof(string));
        //        dtProfileBasic.Columns.Add("Expiry Date of ID Card", typeof(string));
        //        dtProfileBasic.Columns.Add("Marital Status", typeof(string));
        //        dtProfileBasic.Columns.Add("Country (Current Address)", typeof(string));
        //        dtProfileBasic.Columns.Add("City (Current Address)", typeof(string));
        //        dtProfileBasic.Columns.Add("Phone No. (Res)", typeof(string));
        //        dtProfileBasic.Columns.Add("Phone No. (Cell)", typeof(string));
        //        dtProfileBasic.Columns.Add("Postal Address", typeof(string));

        //    }

        //    if (ds != null && ds.Tables.Count != 0)
        //    {
        //        //if (InternationalDeployment.Equals("N"))
        //        //{
        //        //    ds.Tables[0].Columns.Add("Date of confirmation", typeof(string));
        //        //    ds.Tables[0].Columns.Add("Date of confirmation Due", typeof(string));
        //        //    ds.Tables[0].Columns.Add("Date of Confirmation Due Extended till", typeof(string));
        //        //    ds.Tables[0].Columns.Add("Date of Last Promotion", typeof(string));
        //        //    ds.Tables[0].Columns.Add("Date of Last Increment", typeof(string));
        //        //    ds.Tables[0].Columns.Add("Date of Next Increment Due", typeof(string));
        //        //    ds.Tables[0].Columns.Add("Date of Contract Expiry", typeof(string));
        //        //    ds.Tables[0].Columns.Add("Date of Internship Expiry", typeof(string));
        //        //    ds.Tables[0].Columns.Add("Blood Group", typeof(string));
        //        //    ds.Tables[0].Columns.Add("Religion", typeof(string));
        //        //    ds.Tables[0].Columns.Add("Expiry Date of ID Card", typeof(string));
        //        //    ds.Tables[0].Columns.Add("Marital Status", typeof(string));

        //        //    ds.Tables[0].Columns.Add("Country (Current Address)", typeof(string));
        //        //    ds.Tables[0].Columns.Add("City (Current Address)", typeof(string));
        //        //    ds.Tables[0].Columns.Add("Phone No. (Res)", typeof(string));
        //        //    ds.Tables[0].Columns.Add("Phone No. (Cell)", typeof(string));
        //        //    ds.Tables[0].Columns.Add("Postal Address", typeof(string));
        //        //}

        //        ds.Tables[0].AsEnumerable().CopyToDataTable<DataRow>(dtProfileBasic, LoadOption.OverwriteChanges);
        //        dtProfileBasic.Rows.RemoveAt(0);
        //    }
        //    else
        //    {
        //        return Request.CreateResponse(HttpStatusCode.OK, "No data found in excel sheet or problem in reading excel file");
        //    }

        //    dtProfileBasic.Columns["Employee code"].SetOrdinal(0);
        //    dtProfileBasic.Columns["Title"].SetOrdinal(1);
        //    dtProfileBasic.Columns["First Name"].SetOrdinal(2);
        //    dtProfileBasic.Columns["Last Name"].SetOrdinal(3);
        //    dtProfileBasic.Columns["Middle Name"].SetOrdinal(4);
        //    dtProfileBasic.Columns["Division"].SetOrdinal(5);
        //    dtProfileBasic.Columns["Department"].SetOrdinal(6);
        //    dtProfileBasic.Columns["Sub-Department"].SetOrdinal(7);
        //    dtProfileBasic.Columns["Payroll Group"].SetOrdinal(8);
        //    dtProfileBasic.Columns["Date of birth"].SetOrdinal(9);
        //    dtProfileBasic.Columns["Date of joining"].SetOrdinal(10);
        //    dtProfileBasic.Columns["Employee category"].SetOrdinal(11);
        //    dtProfileBasic.Columns["Employee Type"].SetOrdinal(12);
        //    dtProfileBasic.Columns["ID card Number"].SetOrdinal(13);
        //    dtProfileBasic.Columns["Passport No"].SetOrdinal(14);
        //    dtProfileBasic.Columns["Date of confirmation"].SetOrdinal(15);
        //    dtProfileBasic.Columns["Date of confirmation Due"].SetOrdinal(16);
        //    dtProfileBasic.Columns["Date of Confirmation Due Extended till"].SetOrdinal(17);
        //    dtProfileBasic.Columns["Default Shift"].SetOrdinal(18);
        //    dtProfileBasic.Columns["Designation"].SetOrdinal(19);
        //    dtProfileBasic.Columns["Grade"].SetOrdinal(20);
        //    dtProfileBasic.Columns["Official Email"].SetOrdinal(21);
        //    dtProfileBasic.Columns["Region"].SetOrdinal(22);
        //    dtProfileBasic.Columns["Location"].SetOrdinal(23);
        //    dtProfileBasic.Columns["Date of Next Increment Due"].SetOrdinal(24);
        //    dtProfileBasic.Columns["Date of Last Increment"].SetOrdinal(25);
        //    dtProfileBasic.Columns["Date of Last Promotion"].SetOrdinal(26);
        //    dtProfileBasic.Columns["Date of Contract Expiry"].SetOrdinal(27);
        //    dtProfileBasic.Columns["Date of Internship Expiry"].SetOrdinal(28);
        //    dtProfileBasic.Columns["Blood Group"].SetOrdinal(29);
        //    dtProfileBasic.Columns["Religion"].SetOrdinal(30);
        //    dtProfileBasic.Columns["Expiry Date of ID Card"].SetOrdinal(31);
        //    dtProfileBasic.Columns["Marital Status"].SetOrdinal(32);
        //    dtProfileBasic.Columns["Gender"].SetOrdinal(33);
        //    dtProfileBasic.Columns["Nationality"].SetOrdinal(34);
        //    dtProfileBasic.Columns["Country (Current Address)"].SetOrdinal(35);
        //    dtProfileBasic.Columns["City (Current Address)"].SetOrdinal(36);
        //    dtProfileBasic.Columns["Phone No. (Res)"].SetOrdinal(37);
        //    dtProfileBasic.Columns["Phone No. (Cell)"].SetOrdinal(38);
        //    dtProfileBasic.Columns["Postal Address"].SetOrdinal(39);

        //    if (dtProfileBasic != null && dtProfileBasic.Rows.Count > 0)
        //    {
        //        if (dtProfileBasic.Columns.Count == 40) // Check Excel Sheet Exist in General Setups
        //        {
        //            string spResult = string.Empty;
        //            DataTable Result = cmpObj.EmployeeProfileValidation(dtProfileBasic, out spResult);
        //            if (spResult.Equals("Success"))
        //            {
        //                if (Result != null && Result.Rows.Count > 0)
        //                {
        //                    DataRow[] result = Result.Select("IsError = 1");
        //                    if (result.Length > 0)
        //                    {
        //                        if ((string.IsNullOrEmpty(Convert.ToString(isExcelGeneral)) ? "YES" : isExcelGeneral).ToUpper() == "NO")
        //                        {
        //                            return Request.CreateResponse(HttpStatusCode.OK, "NoOK");
        //                        }
        //                        else
        //                        {
        //                            using (ExcelPackage pck = new ExcelPackage())
        //                            {
        //                                Dictionary<string, string> labelList = LabelsFetching("ImportBasicProfileSetupGeneral", "");
        //                                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Sheet1");
        //                                ws.Cells[1, 1].Value = labelList["EmployeeCode"] + "*";
        //                                ws.Cells[1, 1].AddComment("Hint:\r\n " + labelList["uploadEmployeeCodeComment"] + ".", "JK");
        //                                ws.Cells[1, 1].Comment.AutoFit = true;
        //                                ws.Cells[1, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
        //                                ws.Cells[1, 1].Style.Fill.BackgroundColor.SetColor(Color.LightGray);

        //                                ws.Cells[1, 2].Value = labelList["Title"];
        //                                ws.Cells[1, 2].AddComment("Hint:\r\n " + labelList["uploadTitleComment"] + ".", "JK");
        //                                ws.Cells[1, 2].Comment.AutoFit = true;

        //                                ws.Cells[1, 3].Value = labelList["FirstName"] + "*";
        //                                ws.Cells[1, 3].AddComment("Hint:\r\n " + "Mandatory", "JK");
        //                                ws.Cells[1, 3].Comment.AutoFit = true;
        //                                ws.Cells[1, 3].Style.Fill.PatternType = ExcelFillStyle.Solid;
        //                                ws.Cells[1, 3].Style.Fill.BackgroundColor.SetColor(Color.LightGray);

        //                                ws.Cells[1, 4].Value = labelList["MiddleName"];


        //                                ws.Cells[1, 5].Value = labelList["LastName"] + "*";
        //                                ws.Cells[1, 5].AddComment("Hint:\r\n " + "Mandatory" + ".", "JK");
        //                                ws.Cells[1, 5].Comment.AutoFit = true;
        //                                ws.Cells[1, 5].Style.Fill.PatternType = ExcelFillStyle.Solid;
        //                                ws.Cells[1, 5].Style.Fill.BackgroundColor.SetColor(Color.LightGray);

        //                                ws.Cells[1, 6].Value = labelList["Division"];
        //                                ws.Cells[1, 7].Value = labelList["Department"];
        //                                ws.Cells[1, 8].Value = labelList["SubDepartment"];
        //                                ws.Cells[1, 9].Value = labelList["Designation"];
        //                                ws.Cells[1, 10].Value = labelList["Grade"];
        //                                ws.Cells[1, 11].Value = labelList["OfficialEmail"];
        //                                ws.Cells[1, 12].Value = labelList["PayrollGroup"] + "*";
        //                                ws.Cells[1, 12].Style.Fill.PatternType = ExcelFillStyle.Solid;
        //                                ws.Cells[1, 12].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
        //                                ws.Cells[1, 12].AddComment("Hint:\r\n " + "Mandatory", "JK");
        //                                ws.Cells[1, 12].Comment.AutoFit = true;

        //                                ws.Cells[1, 13].Value = labelList["Region"];
        //                                ws.Cells[1, 14].Value = labelList["Location"];
        //                                ws.Cells[1, 15].Value = labelList["DateofBirth"] + "*";
        //                                ws.Cells[1, 15].Style.Fill.PatternType = ExcelFillStyle.Solid;
        //                                ws.Cells[1, 15].Style.Fill.BackgroundColor.SetColor(Color.LightGray);

        //                                ws.Cells[1, 16].Value = labelList["IDcardNumber"];

        //                                ws.Cells[1, 17].Value = labelList["PassportNo"];


        //                                ws.Cells[1, 18].Value = labelList["EmployeeCategory"] + "*";
        //                                ws.Cells[1, 18].Style.Fill.PatternType = ExcelFillStyle.Solid;
        //                                ws.Cells[1, 18].Style.Fill.BackgroundColor.SetColor(Color.LightGray);

        //                                ws.Cells[1, 19].Value = labelList["EmployeeType"] + "*";
        //                                ws.Cells[1, 19].Style.Fill.PatternType = ExcelFillStyle.Solid;
        //                                ws.Cells[1, 19].Style.Fill.BackgroundColor.SetColor(Color.LightGray);

        //                                ws.Cells[1, 20].Value = labelList["DefaultShift"] + "*";
        //                                ws.Cells[1, 20].Style.Fill.PatternType = ExcelFillStyle.Solid;
        //                                ws.Cells[1, 20].Style.Fill.BackgroundColor.SetColor(Color.LightGray);

        //                                ws.Cells[1, 21].Value = labelList["DateofJoining"] + "*";
        //                                ws.Cells[1, 21].Style.Fill.PatternType = ExcelFillStyle.Solid;
        //                                ws.Cells[1, 21].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
        //                                ws.Cells[1, 22].Value = labelList["DateofConfirmation"];
        //                                ws.Cells[1, 23].Value = labelList["DateofConfirmDue"];
        //                                if (IsOnlyCultureEdition.ToUpper().Equals("Y"))
        //                                {

        //                                    ws.Cells[1, 24].Value = labelList["DateofConfirmationDueExtendedtill"];
        //                                    ws.Cells[1, 25].Value = labelList["DateofLastProm"];
        //                                    ws.Cells[1, 26].Value = labelList["DateofLastIncrement"];
        //                                    ws.Cells[1, 27].Value = labelList["DateofNextIncrementDue"];
        //                                    ws.Cells[1, 28].Value = labelList["DateofContractExp"];
        //                                    ws.Cells[1, 29].Value = labelList["DateofInternshipExp"];
        //                                    ws.Cells[1, 30].Value = labelList["BloodGroup"];
        //                                    ws.Cells[1, 31].Value = labelList["Religion"];
        //                                    ws.Cells[1, 32].Value = labelList["ExpiryDateofIDCard"];
        //                                    ws.Cells[1, 33].Value = labelList["MaritalStatus"];
        //                                    ws.Cells[1, 34].Value = labelList["Gender"];
        //                                    ws.Cells[1, 35].Value = labelList["Nationality"];
        //                                    ws.Cells[1, 36].Value = labelList["CountryCurrentAddress"];
        //                                    ws.Cells[1, 37].Value = labelList["CityCurrentAddress"];
        //                                    ws.Cells[1, 38].Value = labelList["PhoneNoRes"];
        //                                    ws.Cells[1, 39].Value = labelList["PhoneNoCell"];
        //                                    ws.Cells[1, 40].Value = labelList["PostalAddress"];
        //                                }
        //                                else
        //                                {
        //                                    ws.Cells[1, 24].Value = labelList["Gender"];
        //                                    ws.Cells[1, 25].Value = labelList["Nationality"];
        //                                }

        //                                //ws.Cells[1, 1].Value = labelList["EmployeeCode"];
        //                                //ws.Cells[1, 2].Value = labelList["Title"];
        //                                //ws.Cells[1, 3].Value = labelList["FirstName"];
        //                                //ws.Cells[1, 4].Value = labelList["MiddleName"];
        //                                //ws.Cells[1, 5].Value = labelList["LastName"];
        //                                //ws.Cells[1, 6].Value = labelList["Division"];
        //                                //ws.Cells[1, 7].Value = labelList["Department"];
        //                                //ws.Cells[1, 8].Value = labelList["SubDepartment"];
        //                                //ws.Cells[1, 9].Value = labelList["Designation"];
        //                                //ws.Cells[1, 10].Value = labelList["Grade"];
        //                                //ws.Cells[1, 11].Value = labelList["OfficialEmail"];
        //                                //ws.Cells[1, 12].Value = labelList["PayrollGroup"];
        //                                //ws.Cells[1, 13].Value = labelList["Region"];
        //                                //ws.Cells[1, 14].Value = labelList["Location"];
        //                                //ws.Cells[1, 15].Value = labelList["DateofBirth"];
        //                                //ws.Cells[1, 16].Value = labelList["IDcardNumber"];
        //                                //ws.Cells[1, 17].Value = labelList["PassportNo"];
        //                                //ws.Cells[1, 18].Value = labelList["EmployeeCategory"];
        //                                //ws.Cells[1, 19].Value = labelList["EmployeeType"];
        //                                //ws.Cells[1, 20].Value = labelList["DefaultShift"];
        //                                //ws.Cells[1, 21].Value = labelList["DateofJoining"];
        //                                //ws.Cells[1, 22].Value = labelList["DateofConfirmation"];
        //                                //ws.Cells[1, 23].Value = labelList["DateofConfirmDue"];
        //                                //ws.Cells[1, 24].Value = labelList["DateofConfirmationDueExtendedtill"];
        //                                //ws.Cells[1, 25].Value = labelList["DateofLastProm"];
        //                                //ws.Cells[1, 26].Value = labelList["DateofLastIncrement"];
        //                                //ws.Cells[1, 27].Value = labelList["DateofNextIncrementDue"];
        //                                //ws.Cells[1, 28].Value = labelList["DateofContractExp"];
        //                                //ws.Cells[1, 29].Value = labelList["DateofInternshipExp"];
        //                                //ws.Cells[1, 30].Value = labelList["BloodGroup"];
        //                                //ws.Cells[1, 31].Value = labelList["Religion"];
        //                                //ws.Cells[1, 32].Value = labelList["ExpiryDateofIDCard"];
        //                                //ws.Cells[1, 33].Value = labelList["MaritalStatus"];
        //                                //ws.Cells[1, 34].Value = labelList["Gender"];
        //                                //ws.Cells[1, 35].Value = labelList["Nationality"];
        //                                //ws.Cells[1, 36].Value = labelList["CountryCurrentAddress"];
        //                                //ws.Cells[1, 37].Value = labelList["CityCurrentAddress"];
        //                                //ws.Cells[1, 38].Value = labelList["PhoneNoRes"];
        //                                //ws.Cells[1, 39].Value = labelList["PhoneNoCell"];
        //                                //ws.Cells[1, 40].Value  = labelList["PostalAddress"];

        //                                int count = 1;
        //                                int toColumn = 0;
        //                                foreach (DataRow dr in Result.Rows)
        //                                {
        //                                    ws.Cells[count + 1, 1].Value = dr["EmpCode"];
        //                                    ws.Cells[count + 1, 2].Value = dr["TitleID"];
        //                                    ws.Cells[count + 1, 3].Value = dr["FirstName"];
        //                                    ws.Cells[count + 1, 4].Value = dr["MidName"];
        //                                    ws.Cells[count + 1, 5].Value = dr["LastName"];
        //                                    ws.Cells[count + 1, 6].Value = dr["Division"];
        //                                    ws.Cells[count + 1, 7].Value = dr["Department"];
        //                                    ws.Cells[count + 1, 8].Value = dr["Sub_Department"];
        //                                    ws.Cells[count + 1, 9].Value = dr["Designation"];
        //                                    ws.Cells[count + 1, 10].Value = dr["Grade"];
        //                                    ws.Cells[count + 1, 11].Value = dr["Email"];
        //                                    ws.Cells[count + 1, 12].Value = dr["PayrollGroup"];
        //                                    ws.Cells[count + 1, 13].Value = dr["Region"];
        //                                    ws.Cells[count + 1, 14].Value = dr["Location"];
        //                                    ws.Cells[count + 1, 15].Value = dr["DateofBirth"];
        //                                    ws.Cells[count + 1, 16].Value = dr["CNIC"];
        //                                    ws.Cells[count + 1, 17].Value = dr["PassportNo"];
        //                                    ws.Cells[count + 1, 18].Value = dr["EmpCategory"];
        //                                    ws.Cells[count + 1, 19].Value = dr["EmpType"];
        //                                    ws.Cells[count + 1, 20].Value = dr["Shift"];
        //                                    ws.Cells[count + 1, 21].Value = dr["DateJoin"];
        //                                    ws.Cells[count + 1, 22].Value = dr["DateConfirm"];
        //                                    ws.Cells[count + 1, 23].Value = dr["CDueDate"];
        //                                    if (IsOnlyCultureEdition.ToUpper().Equals("Y"))
        //                                    {

        //                                        ws.Cells[count + 1, 24].Value = dr["ExtDate"];
        //                                        ws.Cells[count + 1, 25].Value = dr["PermotionDate"];
        //                                        ws.Cells[count + 1, 26].Value = dr["LastIncDate"];
        //                                        ws.Cells[count + 1, 27].Value = dr["nextincDate"];
        //                                        ws.Cells[count + 1, 28].Value = dr["ContractExpireDate"];
        //                                        ws.Cells[count + 1, 29].Value = dr["InternExpiryDate"];
        //                                        ws.Cells[count + 1, 30].Value = dr["BloodGroup"];
        //                                        ws.Cells[count + 1, 31].Value = dr["Religion"];
        //                                        ws.Cells[count + 1, 32].Value = dr["ExpiryDateofIDCard"];
        //                                        ws.Cells[count + 1, 33].Value = dr["MaritalStatus"];
        //                                        ws.Cells[count + 1, 34].Value = dr["Gender"];
        //                                        ws.Cells[count + 1, 35].Value = dr["Nationality"];
        //                                        ws.Cells[count + 1, 36].Value = dr["Country"];
        //                                        ws.Cells[count + 1, 37].Value = dr["City"];
        //                                        ws.Cells[count + 1, 38].Value = dr["PhoneNoRes"];
        //                                        ws.Cells[count + 1, 39].Value = dr["PhoneNoCell"];
        //                                        ws.Cells[count + 1, 40].Value = dr["PostalAddress"];
        //                                        toColumn = 40;
        //                                    }
        //                                    else
        //                                    {
        //                                        ws.Cells[count + 1, 24].Value = dr["Gender"];
        //                                        ws.Cells[count + 1, 25].Value = dr["Nationality"];
        //                                        toColumn = 25;
        //                                    }
        //                                    if (Convert.ToBoolean(dr["IsError"].ToString()))
        //                                    {
        //                                        ws.Cells[count + 1, 1, count + 1, toColumn].Style.Fill.PatternType = ExcelFillStyle.Solid;
        //                                        ws.Cells[count + 1, 1, count + 1, toColumn].Style.Fill.BackgroundColor.SetColor(Color.LightGray);


        //                                        string[] columnArry = Convert.ToString(dr["ColumnIndex"]).Split(new string[] { "@" }, StringSplitOptions.None);
        //                                        string[] MessageArry = Convert.ToString(dr["ErrorMessage"]).Split(new string[] { "@" }, StringSplitOptions.None);
        //                                        for (int i = 0; i < columnArry.Length; i++)
        //                                        {
        //                                            ws.Cells[count + 1, Convert.ToInt32(columnArry[i].Trim())].Style.Fill.PatternType = ExcelFillStyle.Solid;
        //                                            ws.Cells[count + 1, Convert.ToInt32(columnArry[i].Trim())].Style.Fill.BackgroundColor.SetColor(Color.Red);
        //                                            ws.Cells[count + 1, Convert.ToInt32(columnArry[i].Trim())].Style.Border.BorderAround(ExcelBorderStyle.Thin);

        //                                            if (ws.Cells[count + 1, Convert.ToInt32(columnArry[i].Trim())].Comment == null)
        //                                            {

        //                                                ws.Cells[count + 1, Convert.ToInt32(columnArry[i].Trim())].AddComment("Error:\r\n " + MessageArry[i].Trim() + ".", "JK");
        //                                                ws.Cells[count + 1, Convert.ToInt32(columnArry[i].Trim())].Comment.AutoFit = true;
        //                                            }
        //                                            else
        //                                            {
        //                                                string a = ws.Cells[count + 1, Convert.ToInt32(columnArry[i].Trim())].Comment.Text + "\r\n " + MessageArry[i].Trim() + ".";

        //                                                ws.Cells[count + 1, Convert.ToInt32(columnArry[i].Trim())].Comment.Text = a;
        //                                                ws.Cells[count + 1, Convert.ToInt32(columnArry[i].Trim())].Comment.AutoFit = true;
        //                                            }
        //                                        }

        //                                    }
        //                                    count++;
        //                                }
        //                                ws.Cells[1, 1, 1, toColumn].Style.Font.Bold = true;
        //                                ws.Cells[1, 1, 1000, toColumn].Style.Numberformat.Format = "@";
        //                                ws.Cells.AutoFitColumns(20, 1000);


        //                                HttpResponseMessage httpResponseMessage = new HttpResponseMessage();
        //                                Byte[] fileBytes = pck.GetAsByteArray();
        //                                httpResponseMessage.Content = new ByteArrayContent(fileBytes);
        //                                httpResponseMessage.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        //                                httpResponseMessage.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
        //                                httpResponseMessage.Content.Headers.ContentLength = fileBytes.Length;
        //                                httpResponseMessage.StatusCode = HttpStatusCode.OK;
        //                                return httpResponseMessage;
        //                            }
        //                        }
        //                    }
        //                    else
        //                    {
        //                        int insertedcount = 0;
        //                        CheckSuccess = cmpObj.InsertProfileBasic(dtProfileBasic, postedFile.FileName.ToString(), out insertedcount);
        //                        if (CheckSuccess.Equals("Success"))
        //                        {
        //                            result result1 = new result();
        //                            result1.Id = insertedcount;
        //                            result1.Result = "Success";
        //                            return Request.CreateResponse(HttpStatusCode.OK, result1);
        //                        }
        //                        else
        //                        {
        //                            return Request.CreateResponse(HttpStatusCode.OK, CheckSuccess);
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    return Request.CreateResponse(HttpStatusCode.OK, "No result found from validation stored Procedure");
        //                }
        //            }
        //            else
        //            {
        //                return Request.CreateResponse(HttpStatusCode.OK, spResult);
        //            }
        //        }
        //        else
        //        {
        //            return Request.CreateResponse(HttpStatusCode.OK, "Excel Sheet Contain More than 40 columns");
        //        }
        //    }
        //    else
        //    {
        //        return Request.CreateResponse(HttpStatusCode.OK, "No data found in excel sheet");
        //    }

        //}
        //catch (Exception ex)
        //{
        //    return Request.CreateResponse(HttpStatusCode.OK, ex.Message.ToString());
        //}
        // }



        public class SalesTargetModel
        {
            public string? Compcode { get; set; }
            public string? TeamId { get; set; }
            public string? Name { get; set; }
            public string? RegionId { get; set; }
            public string? RegionName { get; set; }
            public string? DistrictId { get; set; }
            public string? DistrictName { get; set; }
            public string? TerritoryId { get; set; }
            public string? TerritoryName { get; set; }
            public string? AlreadyUploaded { get; set; }
            public string? UserEmpName { get; set; }
            public string? EntDate { get; set; }
           // public string? LastData { get; set; }
        }

        public class SalesTargetExcelModel
        {
            public string? FiscalYearFromDate { get; set; }
            public string? FiscalYearToDate { get; set; }
            public string? Team { get; set; }
            public string? RegionId { get; set; }
            public string? RegionName { get; set; }
            public string? DistrictId { get; set; }
            public string? DistrictName { get; set; }
            public string? TerritoryId { get; set; }
            public string? TerritoryName { get; set; }
            public string? SalesType { get; set; }
            public string? ProductId { get; set; }
            public string? Product { get; set; }
            public string? Rate { get; set; }
            public string? Jul { get; set; }
            public string? Aug { get; set; }
            public string? Sep { get; set; }
            public string? Oct { get; set; }
            public string? Nov { get; set; }
            public string? Dec { get; set; }
            public string? Jan { get; set; }
            public string? Feb { get; set; }
            public string? Mar { get; set; }
            public string? Apr { get; set; }
            public string? May { get; set; }
            public string? Jun { get; set; }
        }


    }

}
