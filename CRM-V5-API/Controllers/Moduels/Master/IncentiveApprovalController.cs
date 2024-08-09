using CRM_V5_API.App_Start;
using CRM_V5_API.Models.Modules.Master;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using CRM_V5_API.Models.Modules.Setup;
using static CRM_V5_API.Models.Modules.Master.IncentiveProcessManagement;
using Softronic.ERP.Common;
using static StackExchange.Redis.Role;
using System.Diagnostics;
using static CRM_V5_API.Models.Modules.Master.RegionManagement;
using System.Collections.Generic;
using static CRM_V5_API.Models.Modules.Master.TerritoryManagementComponent;
using System;
using System.Net;
using CRM_V5_API.Models.Modules.Personal;
using CRM_V5_API.Controllers.Lookup;
using Newtonsoft.Json;
using static CRM_V5_API.Models.General.GeneralComponent;
using CRM_V5_API.Models.General;
using System.Reflection.Emit;
using System.Net.Http.Headers;
using System.Text.Json.Nodes;
using static CRM_V5_API.Models.Modules.Master.DistrictManagement;
using System.Reflection;
using FirebaseAdmin.Messaging;
using Pipelines.Sockets.Unofficial.Arenas;
using static CRM_V5_API.Models.Modules.Master.IncentivePolicyManagement;

namespace CRM_V5_API.Controllers.Modules.Master
{

    [Produces("application/json")]
    [Route("api/IncentiveApprovalManagement")]
    ////
    public class IncentiveApprovalController : Controller
    {
        public readonly IConfiguration _configuration;

        public IncentiveApprovalController(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        [HttpGet("GetIncentiveApprovalMonth/{compCode}/{FiscalYearCode}")]

        public IActionResult GetIncentiveApprovalMonth(string compCode, string FiscalYearCode)
        {
            DataTable IncentiveApprovalMonths = IncentiveApprovalManagement.GetIncentiveApprovalMonth(compCode,FiscalYearCode, _configuration.GetConnectionString("ConnectionString").ToString());
            List<IncentiveApprovalMonthModel> IncentiveApprovalMonthList = new List<IncentiveApprovalMonthModel>();
            if (IncentiveApprovalMonths.Rows.Count > 0)
            {
                for (int i = 0; i < IncentiveApprovalMonths.Rows.Count; i++)
                {
                    IncentiveApprovalMonthModel ObjIncentiveApprovalMonth = new IncentiveApprovalMonthModel();
                    ObjIncentiveApprovalMonth.IncentiveMonth = Convert.ToString(IncentiveApprovalMonths.Rows[i]["IncentiveMonth"]);
                    ObjIncentiveApprovalMonth.IncentiveMonthValue = Convert.ToString(IncentiveApprovalMonths.Rows[i]["IncentiveMonthValue"]);
                    ObjIncentiveApprovalMonth.ID = Convert.ToInt32(IncentiveApprovalMonths.Rows[i]["ID"]);
                    IncentiveApprovalMonthList.Add(ObjIncentiveApprovalMonth);
                }
                if (IncentiveApprovalMonthList.Count > 0)

                    return Ok(IncentiveApprovalMonthList);

                else
                {
                    return Ok(IncentiveApprovalMonthList);


                }

            }
            else
                return Ok(IncentiveApprovalMonthList);


        }
        [HttpPost("SaveIncentiveApprovalAuthority")]
        public IActionResult SaveIncentiveApprovalAuthority([FromBody] IncentiveApprovalAuthorityModel IncentiveApprovalAuthorityList)

        {
            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string Message = "";

            if (IncentiveApprovalAuthorityList == null)
            {
                return BadRequest("No data received.");
            }

            string Compcode = "", EntUser = "", EntTerm = "", EntTermIP = "", EntUserCode = "",
            EntUserEmpName = "", UserRole = "", EntUserEmpID = "";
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

            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("ApprovalAuthority1", typeof(string));
            dataTable.Columns.Add("ApprovalAuthority2", typeof(string));
            dataTable.Columns.Add("ApprovalAuthority3", typeof(string));
            dataTable.Columns.Add("ApprovalAuthority4", typeof(string));
            dataTable.Columns.Add("ApprovalAuthority1Changed", typeof(string));
            dataTable.Columns.Add("ApprovalAuthority2Changed", typeof(string));
            dataTable.Columns.Add("ApprovalAuthority3Changed", typeof(string));
            dataTable.Columns.Add("ApprovalAuthority4Changed", typeof(string));
            dataTable.Columns.Add("ID", typeof(int));
            dataTable.Columns.Add("ApprovedbyDays", typeof(int));
            dataTable.Columns.Add("SuperviseDays", typeof(int));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("EntUserEmpID", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));


            IncentiveApprovalAuthorityModel IncentiveApprovalAuthority = IncentiveApprovalAuthorityList; // Assuming IncentiveApprovalAuthorityList is now a single object

            DataRow row = dataTable.NewRow();

            row["Compcode"] = Compcode;
            row["ID"] = IncentiveApprovalAuthority.ID;

            row["ApprovedbyDays"] = IncentiveApprovalAuthority.ApprovedbyDays;
            row["SuperviseDays"] = IncentiveApprovalAuthority.SuperviseDays;

            row["ApprovalAuthority1"] = IncentiveApprovalAuthority.ApprovalAuthority1;
            row["ApprovalAuthority2"] = IncentiveApprovalAuthority.ApprovalAuthority2;
            row["ApprovalAuthority3"] = IncentiveApprovalAuthority.ApprovalAuthority3;
            row["ApprovalAuthority4"] = IncentiveApprovalAuthority.ApprovalAuthority4;

            row["ApprovalAuthority1Changed"] = IncentiveApprovalAuthority.ApprovalAuthority1Changed;
            row["ApprovalAuthority2Changed"] = IncentiveApprovalAuthority.ApprovalAuthority2Changed;
            row["ApprovalAuthority3Changed"] = IncentiveApprovalAuthority.ApprovalAuthority3Changed;
            row["ApprovalAuthority4Changed"] = IncentiveApprovalAuthority.ApprovalAuthority4Changed;
            
            row["EntUser"] = EntUser;
            row["EntTerm"] = EntTerm;
            row["EntUserEmpID"] = EntUserEmpID;
            row["EntTermIP"] = EntTermIP;
            row["EntUserCode"] = EntUserCode;
            row["EntUserEmpName"] = EntUserEmpName;

            dataTable.Rows.Add(row);

            if (IncentiveProcessManagement.SaveIncentiveApprovalAuthorityData(dataTable, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))
            {
                response.IsValid = true;
                response.Message = Message;
                return Ok(response);
            }
            else
            {
                response.IsValid = false;
                return Ok("Failed");
            }

        }
        [HttpPost("TransactionNoLookupSearch")]
        public async Task<ActionResult<List<object>>> TransactionNoLookupSearch([FromBody] object value, string FiscalYearCode)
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
                    list = obj.GetSearchQuery(serializeObject.search, serializeObject.fieldName, WhereClause, "PharmaCRM_fn_GetTransactionNoLookupIncentiveProcess(" + LoginCompanyId + ",'" + FiscalYearCode + "')"
                             , ColumnsToHide
                             , "ID", "IncentiveMonth", "LastSavedon", "LastSavedBy", "Finalized,FinalizedUserEmpName,FinalizeddateTime"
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
        [HttpPost("TransactionNoLookup")]
        public async Task<ActionResult<List<object>>> TransactionNoLookup([FromBody] object value, string FiscalYearCode)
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
                    list = obj.GetLookupQuery("1=1", "PharmaCRM_fn_GetTransactionNoLookupIncentiveProcess(" + LoginCompanyId + ",'" + FiscalYearCode + "')"
                          , "ID", "IncentiveMonth", "LastSavedon", "LastSavedBy", "Finalized,FinalizedUserEmpName,FinalizeddateTime"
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




        [HttpPost("SaveIncentiveDisbursementData")]
        public IActionResult SaveIncentiveDisbursementData(int SelectedID, string selectedPayrollMonthID,string selectedPayrollMonth)

        {
            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string Message = "";

            if (SelectedID == 0)
            {
                return BadRequest("No data received.");
            }

            string Compcode = "", EntUser = "", EntTerm = "", EntTermIP = "", EntUserCode = "",
            EntUserEmpName = "", UserRole = "", EntUserEmpID = "";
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

            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("PayrollMonth", typeof(string));
            dataTable.Columns.Add("ID", typeof(int));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("EntUserEmpID", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));
            
            DataRow row = dataTable.NewRow();
            row["Compcode"] = Compcode;
            row["ID"] = SelectedID;
            row["PayrollMonth"] = selectedPayrollMonthID;
            row["EntUser"] = EntUser;
            row["EntTerm"] = EntTerm;
            row["EntUserEmpID"] = EntUserEmpID;
            row["EntTermIP"] = EntTermIP;
            row["EntUserCode"] = EntUserCode;
            row["EntUserEmpName"] = EntUserEmpName;
            dataTable.Rows.Add(row);
            if (IncentiveProcessManagement.SaveIncentiveDisbursementData(dataTable,_configuration.GetConnectionString("ConnectionString").ToString(), out Message))
            {
                response.IsValid = true;
                response.Message = "SuccessFul";
                return Ok(response);
            }
            else
            {
                response.IsValid = false;
                return Ok("Failed");
            }

        }

        [HttpGet("GetIncentiveProcessData/{compCode}/{MonthYear}/{FiscalYearCode}/{Quarter}")]
        public IActionResult GetIncentiveProcessData(string compCode, string MonthYear, string FiscalYearCode, int Quarter)
        {

            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            string Compcode = "", EntUser = "", EntTerm = "", EntTermIP = "", EntUserCode = "",
            EntUserEmpName = "", UserRole = "", EntUserEmpID = "";
            Utilities Utilities = new Utilities(_configuration);
            string Prefix = Utilities.GetPrefix(clientIP);
            EntUser = Utilities.GetUserid(Prefix);
            EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
            EntUserEmpName = Utilities.GetUserEmpName(Prefix);
            EntTerm = Utilities.GetTerminalId(HttpContext);
            EntTermIP = Utilities.GetTerminalIP(HttpContext);

            DataSet incentiveProcessData = IncentiveProcessManagement.GetIncentiveProcessData(compCode, MonthYear, FiscalYearCode, Quarter, EntUser, EntUserEmpID, EntUserEmpName, EntTerm, EntTermIP, connectionString);
            
            List<IncentiveProcessMonthDataForGraph> incentiveProcessMonthList = new List<IncentiveProcessMonthDataForGraph>();

            List<IncentiveProcessMonthTeamCountModel> IncentiveProcessMonthTeamCountList = new List<IncentiveProcessMonthTeamCountModel>();

            List<IncentiveProcessMonthTeamWiseEmployeeModel> IncentiveProcessMonthTeamWiseEmployeeList = new List<IncentiveProcessMonthTeamWiseEmployeeModel>();

            if (incentiveProcessData != null && incentiveProcessData.Tables.Count > 0)
            {
                DataTable tableGraph = incentiveProcessData.Tables[0];
                DataTable tableCount = incentiveProcessData.Tables[1];
                DataTable tableEmployee = incentiveProcessData.Tables[2];

                foreach (DataRow row in tableGraph.Rows)
                {
                    var item = new IncentiveProcessMonthDataForGraph
                    {
                        ID = 0,
                        TeamID = row["TeamID"].ToString(),
                        TeamName = row["TeamName"].ToString(),
                        EmployeeCode = row["EmployeeCode"].ToString(),
                        EmployeeName = row["EmployeeName"].ToString(),
                        Role = row["Role"].ToString(),
                        Area = row["Area"].ToString(),
                    };

                    // Populate dynamic columns
                    foreach (DataColumn column in tableGraph.Columns)
                    {
                        if (column.ColumnName != "ID" && column.ColumnName != "TeamID" && column.ColumnName != "TeamName" && column.ColumnName != "EmployeeCode" && column.ColumnName != "EmployeeName" && column.ColumnName != "Role" && column.ColumnName != "Area")
                        {
                            item.DynamicColumns[column.ColumnName] = row[column.ColumnName];
                        }
                    }

                    incentiveProcessMonthList.Add(item);
                }

                if (tableCount.Rows.Count > 0)
                {
                    for (int i = 0; i < tableCount.Rows.Count; i++)
                    {
                        IncentiveProcessMonthTeamCountModel ObjIncentiveProcessMonthTeamCount = new IncentiveProcessMonthTeamCountModel();
                        ObjIncentiveProcessMonthTeamCount.ID = Convert.ToInt32(tableCount.Rows[i]["ID"]);
                        ObjIncentiveProcessMonthTeamCount.TeamID = Convert.ToString(tableCount.Rows[i]["TeamID"]);
                        ObjIncentiveProcessMonthTeamCount.TeamName = Convert.ToString(tableCount.Rows[i]["TeamName"]);
                        ObjIncentiveProcessMonthTeamCount.EmployeeCount = Convert.ToInt32(tableCount.Rows[i]["EmployeeCount"]);
                        ObjIncentiveProcessMonthTeamCount.IncentiveAmount = Convert.ToDecimal(tableCount.Rows[i]["IncentiveAmount"]);
                        IncentiveProcessMonthTeamCountList.Add(ObjIncentiveProcessMonthTeamCount);

                    }
                }
                if (tableEmployee.Rows.Count > 0)
                {
                    for (int i = 0; i < tableEmployee.Rows.Count; i++)
                    {
                        IncentiveProcessMonthTeamWiseEmployeeModel ObjIncentiveProcessMonthTeamWiseEmployee = new IncentiveProcessMonthTeamWiseEmployeeModel();
                        ObjIncentiveProcessMonthTeamWiseEmployee.ID = Convert.ToInt32(tableEmployee.Rows[i]["ID"]);
                        ObjIncentiveProcessMonthTeamWiseEmployee.TeamID = Convert.ToString(tableEmployee.Rows[i]["TeamID"]);
                        ObjIncentiveProcessMonthTeamWiseEmployee.TeamName = Convert.ToString(tableEmployee.Rows[i]["TeamName"]);
                        ObjIncentiveProcessMonthTeamWiseEmployee.EmployeeCode = Convert.ToString(tableEmployee.Rows[i]["EmployeeCode"]);
                        ObjIncentiveProcessMonthTeamWiseEmployee.EmployeeName = Convert.ToString(tableEmployee.Rows[i]["EmployeeName"]);
                        ObjIncentiveProcessMonthTeamWiseEmployee.DateofJoining = Convert.ToString(tableEmployee.Rows[i]["DateofJoining"]);
                        ObjIncentiveProcessMonthTeamWiseEmployee.TargetRs = Convert.ToDecimal(tableEmployee.Rows[i]["TargetRs"]);
                        ObjIncentiveProcessMonthTeamWiseEmployee.SalesRs = Convert.ToDecimal(tableEmployee.Rows[i]["SalesRs"]);
                        ObjIncentiveProcessMonthTeamWiseEmployee.AchievementPer = Convert.ToDecimal(tableEmployee.Rows[i]["AchievementPer"]);
                        ObjIncentiveProcessMonthTeamWiseEmployee.IncentiveAmount = Convert.ToDecimal(tableEmployee.Rows[i]["IncentiveAmount"]);
                        IncentiveProcessMonthTeamWiseEmployeeList.Add(ObjIncentiveProcessMonthTeamWiseEmployee);

                    }
                }

                // Excel Report Generation
                

                return Ok(new { incentiveProcessMonthList, IncentiveProcessMonthTeamCountList, IncentiveProcessMonthTeamWiseEmployeeList});
            }
            else
            {
                return NotFound("No data found for the specified parameters.");
            }
        }



        [HttpPost("FinalizedIncentiveProcess")]
        public IActionResult FinalizedIncentiveProcess(string compCode, string IncentiveMonthValue, bool Processed, int ID, IncentiveApprovalAuthorityModel IncentiveApprovalAuthorityList)
        {
            APIResponse response = new APIResponse();
            string Message = "";
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            string Compcode = "", EntUser = "", EntTerm = "", EntTermIP = "", EntUserCode = "",
            EntUserEmpName = "", UserRole = "", EntUserEmpID = "";
            Utilities Utilities = new Utilities(_configuration);
            string Prefix = Utilities.GetPrefix(clientIP);
            EntUser = Utilities.GetUserid(Prefix);
            EntUserEmpID = Utilities.GetEmployeeId(HttpContext, EntUser);
            EntUserEmpName = Utilities.GetUserEmpName(Prefix);
            EntTerm = Utilities.GetTerminalId(HttpContext);
            EntTermIP = Utilities.GetTerminalIP(HttpContext);

            if (IncentiveProcessManagement.FinalizedIncentiveProcess(compCode, IncentiveMonthValue, Processed, ID, EntUser, EntUserEmpID, EntUserEmpName, EntTerm, EntTermIP, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))

            {
                response.IsValid = true;
                response.Message = Message;
                return Ok(response);
            }
            else
            {
                response.IsValid = false;
                return Ok("Failed");
            }
        }



        [HttpPost("GetIncentiveProcessDataReport")]
        public IActionResult GetIncentiveProcessDataReport([FromBody] List<IncentiveProcessMonthDataForGraph> dataList)
        {
            try
            {
                
                if (dataList == null)
                {
                    return BadRequest("No data received.");
                }

               
                DataTable incentiveProcessDataTable = ConvertToDataTable(dataList);
                DataTable incentiveProcessDataTableGrpupByTeamRole = ConvertToDataTableTeamRole(dataList);
                DataTable incentiveProcessDataTableGrpupByTeam = ConvertToDataTableTeam(dataList);


                byte[] fileBytes = null;

                if (incentiveProcessDataTable != null && incentiveProcessDataTable.Rows.Count > 0)
                {
                    fileBytes = ExcelReportService.GenerateExcelReport(incentiveProcessDataTable, incentiveProcessDataTableGrpupByTeamRole, incentiveProcessDataTableGrpupByTeam);
                }

                if (fileBytes == null)
                {
                    return BadRequest("Error generating report.");
                }

                var content = new ByteArrayContent(fileBytes);
                content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = "incentiveProcessReport.xlsx"
                };

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "incentiveProcessReport.xlsx");
            }
            catch (Exception ex)
            {
                
                return StatusCode((int)HttpStatusCode.ExpectationFailed, "Error Occurred.");
            }
        }


        private DataTable ConvertToDataTable(List<IncentiveProcessMonthDataForGraph> list)
        {
            var dataTable = new DataTable();
            //dataTable.Columns.Add("TeamID", typeof(string));
            dataTable.Columns.Add("TeamName", typeof(string));
            dataTable.Columns.Add("EmployeeCode", typeof(string));
            dataTable.Columns.Add("EmployeeName", typeof(string));
            dataTable.Columns.Add("Role", typeof(string));
            dataTable.Columns.Add("Area", typeof(string));

            if (list.Count > 0)
            {
                foreach (var property in list[0].DynamicColumns.Keys)
                {
                    dataTable.Columns.Add(property, typeof(decimal));
                }
            }

            foreach (var item in list)
            {
                var row = dataTable.NewRow();
               // row["TeamID"] = item.TeamID;
                row["TeamName"] = item.TeamName;
                row["EmployeeCode"] = item.EmployeeCode;
                row["EmployeeName"] = item.EmployeeName;
                row["Role"] = item.Role;
                row["Area"] = item.Area;

                foreach (var column in item.DynamicColumns)
                {
                    if (decimal.TryParse(column.Value.ToString(), out var decimalValue))
                    {
                        row[column.Key] = decimalValue;
                    }
                    else
                    {
                        row[column.Key] = DBNull.Value;
                    }
                }

                dataTable.Rows.Add(row);
            }

            return dataTable;
        }


        private DataTable ConvertToDataTableTeamRole(List<IncentiveProcessMonthDataForGraph> list)
        {
            var dataTable = new DataTable();
            //dataTable.Columns.Add("TeamID", typeof(string));
            dataTable.Columns.Add("TeamName", typeof(string));
            //dataTable.Columns.Add("EmployeeCode", typeof(string));
            //dataTable.Columns.Add("EmployeeName", typeof(string));
            dataTable.Columns.Add("Role", typeof(string));
            //dataTable.Columns.Add("Area", typeof(string));

            if (list.Count > 0)
            {
                foreach (var property in list[0].DynamicColumns.Keys)
                {
                    dataTable.Columns.Add(property, typeof(decimal));
                }
            }

            foreach (var item in list)
            {
                var row = dataTable.NewRow();
                //row["TeamID"] = item.TeamID;
                row["TeamName"] = item.TeamName;
                //row["EmployeeCode"] = item.EmployeeCode;
                //row["EmployeeName"] = item.EmployeeName;
                row["Role"] = item.Role;
                //row["Area"] = item.Area;

                foreach (var column in item.DynamicColumns)
                {
                    if (decimal.TryParse(column.Value.ToString(), out var decimalValue))
                    {
                        row[column.Key] = decimalValue;
                    }
                    else
                    {
                        row[column.Key] = DBNull.Value;
                    }
                }

                dataTable.Rows.Add(row);
            }

            return dataTable;
        }

        private DataTable ConvertToDataTableTeam(List<IncentiveProcessMonthDataForGraph> list)
        {
            var dataTable = new DataTable();
            //dataTable.Columns.Add("TeamID", typeof(string));
            dataTable.Columns.Add("TeamName", typeof(string));
            //dataTable.Columns.Add("EmployeeCode", typeof(string));
            //dataTable.Columns.Add("EmployeeName", typeof(string));
            //dataTable.Columns.Add("Role", typeof(string));
            //dataTable.Columns.Add("Area", typeof(string));

            if (list.Count > 0)
            {
                foreach (var property in list[0].DynamicColumns.Keys)
                {
                    dataTable.Columns.Add(property, typeof(decimal));
                }
            }

            foreach (var item in list)
            {
                var row = dataTable.NewRow();
                //row["TeamID"] = item.TeamID;
                row["TeamName"] = item.TeamName;
                //row["EmployeeCode"] = item.EmployeeCode;
                //row["EmployeeName"] = item.EmployeeName;
                //row["Role"] = item.Role;
                //row["Area"] = item.Area;

                foreach (var column in item.DynamicColumns)
                {
                    if (decimal.TryParse(column.Value.ToString(), out var decimalValue))
                    {
                        row[column.Key] = decimalValue;
                    }
                    else
                    {
                        row[column.Key] = DBNull.Value;
                    }
                }

                dataTable.Rows.Add(row);
            }

            return dataTable;
        }


    }


}