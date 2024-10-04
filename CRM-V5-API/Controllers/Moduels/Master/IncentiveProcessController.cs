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
using Google.Apis.Util;
using System.Drawing;
using OfficeOpenXml;

namespace CRM_V5_API.Controllers.Modules.Master
{

    [Produces("application/json")]
    [Route("api/IncentiveProcessManagement")]
    ////
    public class IncentiveProcessController : Controller
    {
        public readonly IConfiguration _configuration;

        public IncentiveProcessController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("GetIncentiveDisbursementData/{compCode}")]

        public IActionResult GetIncentiveDisbursementData(string compCode)
        {
            DataSet IncentiveDisbursement = IncentiveProcessManagement.GetIncentiveDisbursementData(compCode, _configuration.GetConnectionString("ConnectionString").ToString());
            List<IncentiveDisbursementMonthModel> IncentiveDisbursementMonthList = new List<IncentiveDisbursementMonthModel>();
            List<IncentivePayrollMonthModel> IncentivePayrollMonthLIst = new List<IncentivePayrollMonthModel>();

            if (IncentiveDisbursement.Tables.Count > 0)
            {
                DataTable IncentiveDisbursementMonths = IncentiveDisbursement.Tables[0];
                for (int i = 0; i < IncentiveDisbursementMonths.Rows.Count; i++)
                {
                    IncentiveDisbursementMonthModel ObjIncentiveDisbursementMonth = new IncentiveDisbursementMonthModel();
                    ObjIncentiveDisbursementMonth.ID = Convert.ToInt32(IncentiveDisbursementMonths.Rows[i]["ID"]);
                    ObjIncentiveDisbursementMonth.IncentiveMonth = Convert.ToString(IncentiveDisbursementMonths.Rows[i]["IncentiveMonth"]);
                    ObjIncentiveDisbursementMonth.PayrollMonth = Convert.ToString(IncentiveDisbursementMonths.Rows[i]["PayrollMonth"]);
                    ObjIncentiveDisbursementMonth.EntUser = Convert.ToString(IncentiveDisbursementMonths.Rows[i]["EntUser"]);
                    ObjIncentiveDisbursementMonth.EntUserCode = Convert.ToString(IncentiveDisbursementMonths.Rows[i]["EntUserCode"]);
                    ObjIncentiveDisbursementMonth.EntUserEmpID = Convert.ToString(IncentiveDisbursementMonths.Rows[i]["EntUserEmpID"]);
                    ObjIncentiveDisbursementMonth.EntUserEmpName = Convert.ToString(IncentiveDisbursementMonths.Rows[i]["EntUserEmpName"]);
                    ObjIncentiveDisbursementMonth.EntTerm = Convert.ToString(IncentiveDisbursementMonths.Rows[i]["EntTerm"]);
                    ObjIncentiveDisbursementMonth.EntTermIP = Convert.ToString(IncentiveDisbursementMonths.Rows[i]["EntTermIP"]);
                    ObjIncentiveDisbursementMonth.UpdUser = Convert.ToString(IncentiveDisbursementMonths.Rows[i]["UpdUser"]);
                    ObjIncentiveDisbursementMonth.UpdUserCode = Convert.ToString(IncentiveDisbursementMonths.Rows[i]["UpdUserCode"]);
                    ObjIncentiveDisbursementMonth.UpdUserEmpID = Convert.ToString(IncentiveDisbursementMonths.Rows[i]["UpdUserEmpID"]);
                    ObjIncentiveDisbursementMonth.UpdUserEmpName = Convert.ToString(IncentiveDisbursementMonths.Rows[i]["UpdUserEmpName"]);
                    ObjIncentiveDisbursementMonth.UpdTerm = Convert.ToString(IncentiveDisbursementMonths.Rows[i]["UpdTerm"]);
                    ObjIncentiveDisbursementMonth.UpdTermIP = Convert.ToString(IncentiveDisbursementMonths.Rows[i]["UpdTermIP"]);
                    IncentiveDisbursementMonthList.Add(ObjIncentiveDisbursementMonth);

                }
                DataTable IncentivePayrollMonth = IncentiveDisbursement.Tables[1];
                for (int i = 0; i < IncentivePayrollMonth.Rows.Count; i++)
                {
                    IncentivePayrollMonthModel ObjIncentivePayrollMonth = new IncentivePayrollMonthModel();
                    ObjIncentivePayrollMonth.ID = Convert.ToString(IncentivePayrollMonth.Rows[i]["ID"]);
                    ObjIncentivePayrollMonth.PayrollMonth = Convert.ToString(IncentivePayrollMonth.Rows[i]["PayrollMonth"]);
                    IncentivePayrollMonthLIst.Add(ObjIncentivePayrollMonth);

                }


            }
            return Ok(new { IncentiveDisbursementMonthList, IncentivePayrollMonthLIst });


        }
        [HttpGet("GetIncentiveApprovalAuthorityData/{loginCompanyID}")]

        public IActionResult GetIncentiveApprovalAuthorityData(int loginCompanyID)
        {
            DataTable IncentiveApprovalAuthority = IncentiveProcessManagement.GetIncentiveApprovalAuthorityData(loginCompanyID, _configuration.GetConnectionString("ConnectionString").ToString());
            List<IncentiveApprovalAuthorityModel> IncentiveApprovalAuthorityList = new List<IncentiveApprovalAuthorityModel>();
            if (IncentiveApprovalAuthority.Rows.Count > 0)
            {
                for (int i = 0; i < IncentiveApprovalAuthority.Rows.Count; i++)
                {
                    IncentiveApprovalAuthorityModel ObjIncentiveApprovalAuthority = new IncentiveApprovalAuthorityModel();

                    ObjIncentiveApprovalAuthority.Compcode = Convert.ToString(IncentiveApprovalAuthority.Rows[i]["Compcode"]);
                    ObjIncentiveApprovalAuthority.ID = Convert.ToInt32(IncentiveApprovalAuthority.Rows[i]["ID"]);

                    ObjIncentiveApprovalAuthority.ApprovedbyDays = Convert.ToInt32(IncentiveApprovalAuthority.Rows[i]["ApprovedbyDays"]);
                    ObjIncentiveApprovalAuthority.SuperviseDays = Convert.ToInt32(IncentiveApprovalAuthority.Rows[i]["SuperviseDays"]);

                    ObjIncentiveApprovalAuthority.ApprovalAuthority1 = Convert.ToInt32(IncentiveApprovalAuthority.Rows[i]["ApprovalAuthority1"]);
                    ObjIncentiveApprovalAuthority.ApprovalAuthority2 = Convert.ToInt32(IncentiveApprovalAuthority.Rows[i]["ApprovalAuthority2"]);
                    ObjIncentiveApprovalAuthority.ApprovalAuthority3 = Convert.ToInt32(IncentiveApprovalAuthority.Rows[i]["ApprovalAuthority3"]);
                    ObjIncentiveApprovalAuthority.ApprovalAuthority4 = Convert.ToInt32(IncentiveApprovalAuthority.Rows[i]["ApprovalAuthority4"]);

                    ObjIncentiveApprovalAuthority.ApprovalAuthority1Changed = Convert.ToInt32(IncentiveApprovalAuthority.Rows[i]["ApprovalAuthority1Changed"]);
                    ObjIncentiveApprovalAuthority.ApprovalAuthority2Changed = Convert.ToInt32(IncentiveApprovalAuthority.Rows[i]["ApprovalAuthority2Changed"]);
                    ObjIncentiveApprovalAuthority.ApprovalAuthority3Changed = Convert.ToInt32(IncentiveApprovalAuthority.Rows[i]["ApprovalAuthority3Changed"]);
                    ObjIncentiveApprovalAuthority.ApprovalAuthority4Changed = Convert.ToInt32(IncentiveApprovalAuthority.Rows[i]["ApprovalAuthority4Changed"]);

                    ObjIncentiveApprovalAuthority.LastSavedBy = Convert.ToString(IncentiveApprovalAuthority.Rows[i]["LastSavedBy"]);
                    ObjIncentiveApprovalAuthority.LastSavedOn = Convert.ToString(IncentiveApprovalAuthority.Rows[i]["LastSavedOn"]);

                    IncentiveApprovalAuthorityList.Add(ObjIncentiveApprovalAuthority);

                }
                if (IncentiveApprovalAuthorityList.Count > 0)

                    return Ok(IncentiveApprovalAuthorityList);


                else
                {
                    return Ok(IncentiveApprovalAuthorityList);


                }

            }
            else
                return Ok(IncentiveApprovalAuthorityList);


        }


        [HttpGet("GetIncentiveProcessMonth/{compCode}")]

        public IActionResult GetIncentiveProcessMonth(string compCode)
        {
            DataTable IncentiveProcessMonths = IncentiveProcessManagement.GetIncentiveProcessMonth(compCode, _configuration.GetConnectionString("ConnectionString").ToString());
            List<IncentiveProcessMonthModel> IncentiveProcessMonthList = new List<IncentiveProcessMonthModel>();
            if (IncentiveProcessMonths.Rows.Count > 0)
            {
                for (int i = 0; i < IncentiveProcessMonths.Rows.Count; i++)
                {
                    IncentiveProcessMonthModel ObjIncentiveProcessMonth = new IncentiveProcessMonthModel();
                    ObjIncentiveProcessMonth.IncentiveMonth = Convert.ToString(IncentiveProcessMonths.Rows[i]["IncentiveMonth"]);
                    ObjIncentiveProcessMonth.IncentiveMonthValue = Convert.ToString(IncentiveProcessMonths.Rows[i]["IncentiveMonthValue"]);
                    ObjIncentiveProcessMonth.LastMonthProcessed = Convert.ToString(IncentiveProcessMonths.Rows[i]["LastMonthProcessed"]);
                    ObjIncentiveProcessMonth.ProcessedBy = Convert.ToString(IncentiveProcessMonths.Rows[i]["ProcessedBy"]);
                    ObjIncentiveProcessMonth.Processed = Convert.ToBoolean(IncentiveProcessMonths.Rows[i]["Processed"]);
                    ObjIncentiveProcessMonth.ID = Convert.ToInt32(IncentiveProcessMonths.Rows[i]["ID"]);

                    IncentiveProcessMonthList.Add(ObjIncentiveProcessMonth);

                }
                if (IncentiveProcessMonthList.Count > 0)

                    return Ok(IncentiveProcessMonthList);


                else
                {
                    return Ok(IncentiveProcessMonthList);


                }

            }
            else
                return Ok(IncentiveProcessMonthList);


        }

        [HttpGet("GetIncentiveReportMonth/{compCode}/{SelectedFiscalYear}")]

        public IActionResult GetIncentiveReportMonth(string compCode, string SelectedFiscalYear)
        {
            DataTable IncentiveProcessMonths = IncentiveProcessManagement.GetIncentiveReportMonth(compCode, SelectedFiscalYear, _configuration.GetConnectionString("ConnectionString").ToString());

            List<IncentiveProcessMonthModel> IncentiveProcessMonthList = new List<IncentiveProcessMonthModel>();
            if (IncentiveProcessMonths.Rows.Count > 0)
            {
                for (int i = 0; i < IncentiveProcessMonths.Rows.Count; i++)
                {
                    IncentiveProcessMonthModel ObjIncentiveProcessMonth = new IncentiveProcessMonthModel();
                    ObjIncentiveProcessMonth.IncentiveMonth = Convert.ToString(IncentiveProcessMonths.Rows[i]["IncentiveMonth"]);
                    ObjIncentiveProcessMonth.IncentiveMonthValue = Convert.ToString(IncentiveProcessMonths.Rows[i]["IncentiveMonthValue"]);
                    ObjIncentiveProcessMonth.LastMonthProcessed = Convert.ToString(IncentiveProcessMonths.Rows[i]["LastMonthProcessed"]);
                    ObjIncentiveProcessMonth.ProcessedBy = Convert.ToString(IncentiveProcessMonths.Rows[i]["ProcessedBy"]);
                    ObjIncentiveProcessMonth.Processed = Convert.ToBoolean(IncentiveProcessMonths.Rows[i]["Processed"]);
                    ObjIncentiveProcessMonth.ID = Convert.ToInt32(IncentiveProcessMonths.Rows[i]["ID"]);

                    IncentiveProcessMonthList.Add(ObjIncentiveProcessMonth);

                }
                if (IncentiveProcessMonthList.Count > 0)

                    return Ok(IncentiveProcessMonthList);


                else
                {
                    return Ok(IncentiveProcessMonthList);


                }

            }
            else
                return Ok(IncentiveProcessMonthList);


        }
        [HttpGet("GetIncentiveProcessMonthProductData/{compCode}/{TeamID}/{MonthYear}/{EmpCode}/{MasterID}")]

        public IActionResult GetIncentiveProcessMonthProductData(string compCode,string TeamID,string MonthYear,string EmpCode,int MasterID)
        {
            DataTable IncentiveProcessMonthTeamWiseProduct = IncentiveProcessManagement.GetIncentiveProcessMonthProductData(compCode, TeamID, MonthYear, EmpCode, MasterID, _configuration.GetConnectionString("ConnectionString").ToString());

            List<IncentiveProcessMonthTeamWiseProductModel> IncentiveProcessMonthTeamWiseProductList = new List<IncentiveProcessMonthTeamWiseProductModel>();
            if (IncentiveProcessMonthTeamWiseProduct.Rows.Count > 0)
            {
                for (int i = 0; i < IncentiveProcessMonthTeamWiseProduct.Rows.Count; i++)
                {
                    IncentiveProcessMonthTeamWiseProductModel ObjIncentiveProcessMonth = new IncentiveProcessMonthTeamWiseProductModel();
                    ObjIncentiveProcessMonth.ID = Convert.ToInt32(IncentiveProcessMonthTeamWiseProduct.Rows[i]["ID"]);
                    ObjIncentiveProcessMonth.TeamID = Convert.ToString(IncentiveProcessMonthTeamWiseProduct.Rows[i]["TeamID"]);
                    ObjIncentiveProcessMonth.ProductID = Convert.ToString(IncentiveProcessMonthTeamWiseProduct.Rows[i]["ProductID"]);
                    ObjIncentiveProcessMonth.ProductName = Convert.ToString(IncentiveProcessMonthTeamWiseProduct.Rows[i]["ProductName"]);

                    ObjIncentiveProcessMonth.SalesType = Convert.ToString(IncentiveProcessMonthTeamWiseProduct.Rows[i]["SalesType"]);
                    ObjIncentiveProcessMonth.EmpCode = Convert.ToString(IncentiveProcessMonthTeamWiseProduct.Rows[i]["EmpCode"]);
                    ObjIncentiveProcessMonth.EmpID = Convert.ToInt32(IncentiveProcessMonthTeamWiseProduct.Rows[i]["EmpID"]);
                    ObjIncentiveProcessMonth.BrandID = Convert.ToString(IncentiveProcessMonthTeamWiseProduct.Rows[i]["BrandID"]);
                    ObjIncentiveProcessMonth.BrandName = Convert.ToString(IncentiveProcessMonthTeamWiseProduct.Rows[i]["BrandName"]);
                    ObjIncentiveProcessMonth.BrandGroupID = Convert.ToString(IncentiveProcessMonthTeamWiseProduct.Rows[i]["BrandGroupID"]);
                    ObjIncentiveProcessMonth.BrandGroupName = Convert.ToString(IncentiveProcessMonthTeamWiseProduct.Rows[i]["BrandGroupName"]);

                    ObjIncentiveProcessMonth.MonthTP = Convert.ToDecimal(IncentiveProcessMonthTeamWiseProduct.Rows[i]["MonthTP"]);
                    ObjIncentiveProcessMonth.MonthAP = Convert.ToDecimal(IncentiveProcessMonthTeamWiseProduct.Rows[i]["MonthAP"]);
                    ObjIncentiveProcessMonth.TargetRs = Convert.ToDecimal(IncentiveProcessMonthTeamWiseProduct.Rows[i]["TargetRs"]);
                    ObjIncentiveProcessMonth.SalesRs = Convert.ToDecimal(IncentiveProcessMonthTeamWiseProduct.Rows[i]["SalesRs"]);
                    ObjIncentiveProcessMonth.AchievementPer = Convert.ToDecimal(IncentiveProcessMonthTeamWiseProduct.Rows[i]["AchievementPer"]);
                    IncentiveProcessMonthTeamWiseProductList.Add(ObjIncentiveProcessMonth);

                }
                if (IncentiveProcessMonthTeamWiseProductList.Count > 0)

                    return Ok(IncentiveProcessMonthTeamWiseProductList);


                else
                {
                    return Ok(IncentiveProcessMonthTeamWiseProductList);


                }

            }
            else
                return Ok(IncentiveProcessMonthTeamWiseProductList);


        }


        //[HttpGet("GetReportArea/{CompCode}/{FiscalYearCode}/{SelectedMonth}")]

        //public IActionResult GetReportArea(string CompCode, string FiscalYearCode, string SelectedMonth)
        //{
        //    DataTable IncentiveProcessMonths = IncentiveProcessManagement.GetReportArea(CompCode, FiscalYearCode, SelectedMonth, _configuration.GetConnectionString("ConnectionString").ToString());
        //    List<IncentiveReportAreaModel> IncentiveReportAreaList = new List<IncentiveReportAreaModel>();
        //    if (IncentiveProcessMonths.Rows.Count > 0)
        //    {
        //        for (int i = 0; i < IncentiveProcessMonths.Rows.Count; i++)
        //        {
        //            IncentiveReportAreaModel ObjIncentiveReportAreaMonth = new IncentiveReportAreaModel();
        //            ObjIncentiveReportAreaMonth.CompCode = Convert.ToString(IncentiveProcessMonths.Rows[i]["CompCode"]);
        //            ObjIncentiveReportAreaMonth.TeamID = Convert.ToInt32(IncentiveProcessMonths.Rows[i]["TeamID"]);
        //            ObjIncentiveReportAreaMonth.AreaID = Convert.ToInt32(IncentiveProcessMonths.Rows[i]["AreaID"]);
        //            ObjIncentiveReportAreaMonth.AreaName = Convert.ToString(IncentiveProcessMonths.Rows[i]["AreaName"]);
        //            ObjIncentiveReportAreaMonth.Role = Convert.ToBoolean(IncentiveProcessMonths.Rows[i]["Role"]);

        //            IncentiveReportAreaList.Add(ObjIncentiveReportAreaMonth);

        //        }
        //        if (IncentiveReportAreaList.Count > 0)

        //            return Ok(IncentiveReportAreaList);


        //        else
        //        {
        //            return Ok(IncentiveReportAreaList);


        //        }

        //    }
        //    else
        //        return Ok(IncentiveReportAreaList);


        //}

        [HttpGet("GetReportArea/{CompCode}/{FiscalYearCode}")]
        public IActionResult GetReportArea(string CompCode, string FiscalYearCode)
        {
            DataTable IncentiveReportArea = IncentiveProcessManagement.GetReportArea(CompCode, FiscalYearCode, _configuration.GetConnectionString("ConnectionString").ToString());
            List<IncentiveReportAreaModel> IncentiveReportAreaList = new List<IncentiveReportAreaModel>();
            if (IncentiveReportArea.Rows.Count > 0)
            {
                for (int i = 0; i < IncentiveReportArea.Rows.Count; i++)
                {
                    IncentiveReportAreaModel ObjIncentiveReportAreaMonth = new IncentiveReportAreaModel();
                    ObjIncentiveReportAreaMonth.CompCode = Convert.ToString(IncentiveReportArea.Rows[i]["CompCode"]);
                    ObjIncentiveReportAreaMonth.TeamID = Convert.ToInt32(IncentiveReportArea.Rows[i]["TeamID"]);
                    ObjIncentiveReportAreaMonth.id = Convert.ToInt32(IncentiveReportArea.Rows[i]["ID"]);
                    ObjIncentiveReportAreaMonth.itemName = Convert.ToString(IncentiveReportArea.Rows[i]["Name"]);
                    ObjIncentiveReportAreaMonth.Role = Convert.ToString(IncentiveReportArea.Rows[i]["Role"]);

                    IncentiveReportAreaList.Add(ObjIncentiveReportAreaMonth);

                }
                if (IncentiveReportAreaList.Count > 0)

                    return Ok(IncentiveReportAreaList);


                else
                {
                    return Ok(IncentiveReportAreaList);


                }

            }
            else
                return Ok(IncentiveReportAreaList);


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

        [HttpPost("SaveApprovalAuthority")]
        public IActionResult SaveApprovalAuthority([FromBody] SaveApprovalAuthorityModel SaveApprovalAuthorityModelList)
        {
            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string Message = "";

            if (SaveApprovalAuthorityModelList == null)
            {
                return BadRequest("No data received.");
            }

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

            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("selectedTeamListRole", typeof(string));
            dataTable.Columns.Add("Cc", typeof(string));
            dataTable.Columns.Add("BCc", typeof(string));
            dataTable.Columns.Add("ID", typeof(int));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("EntUserEmpID", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));


            SaveApprovalAuthorityModel EmailApprovalAuthority = SaveApprovalAuthorityModelList; // Assuming SaveApprovalAuthorityModelList is now a single object

            DataRow row = dataTable.NewRow();

            row["Compcode"] = Compcode;
            row["ID"] = EmailApprovalAuthority.ID;
            row["selectedTeamListRole"] = EmailApprovalAuthority.selectedTeamListRole;
            row["Cc"] = EmailApprovalAuthority.Cc;
            row["BCc"] = EmailApprovalAuthority.BCc;


            row["EntUser"] = EntUser;
            row["EntTerm"] = EntTerm;
            row["EntUserEmpID"] = EntUserEmpID;
            row["EntTermIP"] = EntTermIP;
            row["EntUserCode"] = EntUserCode;
            row["EntUserEmpName"] = EntUserEmpName;

            dataTable.Rows.Add(row);

            if (IncentiveProcessManagement.SaveApprovalEmailPolicyData(dataTable, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))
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
        public IActionResult SaveIncentiveDisbursementData(int SelectedID, string selectedPayrollMonthID, string selectedPayrollMonth)

        {
            APIResponse response = new APIResponse();
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string Message = "";

            if (SelectedID == 0)
            {
                return BadRequest("No data received.");
            }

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
            if (IncentiveProcessManagement.SaveIncentiveDisbursementData(dataTable, _configuration.GetConnectionString("ConnectionString").ToString(), out Message))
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

            string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
            EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty;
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

                        ObjIncentiveProcessMonthTeamWiseEmployee.EmployeeType = Convert.ToString(tableEmployee.Rows[i]["EmployeeType"]);
                        ObjIncentiveProcessMonthTeamWiseEmployee.Role = Convert.ToString(tableEmployee.Rows[i]["Role"]);
                        ObjIncentiveProcessMonthTeamWiseEmployee.Designation = Convert.ToString(tableEmployee.Rows[i]["Designation"]);


                        ObjIncentiveProcessMonthTeamWiseEmployee.DateofJoining = Convert.ToString(tableEmployee.Rows[i]["DateofJoining"]);
                        ObjIncentiveProcessMonthTeamWiseEmployee.TargetRs = Convert.ToDecimal(tableEmployee.Rows[i]["TargetRs"]);
                        ObjIncentiveProcessMonthTeamWiseEmployee.SalesRs = Convert.ToDecimal(tableEmployee.Rows[i]["SalesRs"]);
                        ObjIncentiveProcessMonthTeamWiseEmployee.AchievementPer = Convert.ToDecimal(tableEmployee.Rows[i]["AchievementPer"]);
                        ObjIncentiveProcessMonthTeamWiseEmployee.IncentiveAmount = Convert.ToDecimal(tableEmployee.Rows[i]["IncentiveAmount"]);
                        IncentiveProcessMonthTeamWiseEmployeeList.Add(ObjIncentiveProcessMonthTeamWiseEmployee);

                    }
                }

                // Excel Report Generation


                return Ok(new { incentiveProcessMonthList, IncentiveProcessMonthTeamCountList, IncentiveProcessMonthTeamWiseEmployeeList });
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


        [HttpPost("GetIncentiveProcessReport")]
        public IActionResult GetIncentiveProcessReport([FromBody] JsonObject Json)
        {
            try
            {
                

                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string connectionString = _configuration.GetConnectionString("ConnectionString");
                IncentiveReportDataModel incentiveData = JsonConvert.DeserializeObject<IncentiveReportDataModel>(Json.ToString());

                // Extract data from the deserialized object
                string compCode = incentiveData.compCode;
                string FiscalYearCode = incentiveData.FiscalYearCode;
                string MonthYear = incentiveData.MonthYear;
                string TeamIDs = incentiveData.TeamIDs;
                string RoleIDs = incentiveData.RoleIDs;
                string AreaIDs = incentiveData.AreaIDs;
                int GroupByIDs = incentiveData.GroupByIDs;
                string SelectedMonth = incentiveData.SelectedMonth;
                string SelectedFiscalYear = incentiveData.SelectedFiscalYear;
                string SelectedRoleName = incentiveData.SelectedRoleName;
                string selectedAreaName = incentiveData.SelectedAreaName;



                //var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

                string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
                EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty, companyName = string.Empty;
                Utilities Utilities = new Utilities(_configuration);
                companyName = Utilities.GetCompanyName(clientIP);
                string Prefix = Utilities.GetPrefix(clientIP);
                EntUser = Utilities.GetUserid(Prefix);
                EntTerm = Utilities.GetTerminalId(HttpContext);
                EntTermIP = Utilities.GetTerminalIP(HttpContext);




                DataSet incentiveProcessDataSet = IncentiveProcessManagement.GetIncentiveProcessReport(compCode, FiscalYearCode, MonthYear, TeamIDs, RoleIDs, AreaIDs, GroupByIDs, connectionString);

                DataTable incentiveProcessDataTable = null;
                DataTable incentiveProcessDataTableGrpupByTeamRole = null;
                DataTable incentiveProcessDataTableGrpupByTeam = null;

                
                if (GroupByIDs == 1)
                {
                    incentiveProcessDataTableGrpupByTeam = incentiveProcessDataSet.Tables[2];
                }
                else if (GroupByIDs == 2)
                {
                    incentiveProcessDataTableGrpupByTeamRole = incentiveProcessDataSet.Tables[1];
                }
                else if (GroupByIDs == 3)
                {
                    incentiveProcessDataTable = incentiveProcessDataSet.Tables[0];
                }

                byte[] fileBytes = null;

                
                if (GroupByIDs == 1 && incentiveProcessDataTableGrpupByTeam != null && incentiveProcessDataTableGrpupByTeam.Rows.Count > 0)
                {
                    fileBytes = ExcelReportServicesWithGroupbyTeam.GenerateExcelReports(incentiveProcessDataTableGrpupByTeam, companyName, SelectedMonth, SelectedFiscalYear, SelectedRoleName, EntUser, EntTerm);
                }
                else if (GroupByIDs == 2 && incentiveProcessDataTableGrpupByTeamRole != null && incentiveProcessDataTableGrpupByTeamRole.Rows.Count > 0)
                {
                    fileBytes = ExcelReportServicesWithGrpupByTeamRole.GenerateExcelReports(incentiveProcessDataTableGrpupByTeamRole, companyName, SelectedMonth, SelectedFiscalYear, SelectedRoleName, EntUser, EntTerm);
                }
                else if (GroupByIDs == 3 && incentiveProcessDataTable != null && incentiveProcessDataTable.Rows.Count > 0)
                {
                    
                    fileBytes = ExcelReportServicesWithAll.GenerateExcelReports(incentiveProcessDataTable, companyName, SelectedMonth, SelectedFiscalYear, SelectedRoleName, EntUser, EntTerm);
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
            dataTable.Columns.Add("TeamName", typeof(string)); // Keep TeamName column
            dataTable.Columns.Add("Role", typeof(string));     // Keep Role column

            // Add dynamic columns based on the first item
            if (list.Count > 0)
            {
                foreach (var property in list[0].DynamicColumns.Keys)
                {
                    dataTable.Columns.Add(property, typeof(decimal)); // Create columns for dynamic data
                }
            }

            // Create a dictionary to store sums for each TeamName-Role combination
            var teamRoleSums = new Dictionary<(string TeamName, string Role), Dictionary<string, decimal>>();
            var totalSums = new Dictionary<string, decimal>(); // To track totals across all roles

            foreach (var item in list)
            {
                var teamRoleKey = (item.TeamName, item.Role);

                // Initialize the sum dictionary for a new TeamName-Role combination
                if (!teamRoleSums.ContainsKey(teamRoleKey))
                {
                    teamRoleSums[teamRoleKey] = new Dictionary<string, decimal>();

                    foreach (var property in item.DynamicColumns.Keys)
                    {
                        teamRoleSums[teamRoleKey][property] = 0; // Initialize sum for each dynamic column
                        if (!totalSums.ContainsKey(property))
                        {
                            totalSums[property] = 0; // Initialize overall total for each dynamic column
                        }
                    }
                }

                // Accumulate the sum for each dynamic column
                foreach (var column in item.DynamicColumns)
                {
                    if (decimal.TryParse(column.Value.ToString(), out var decimalValue))
                    {
                        teamRoleSums[teamRoleKey][column.Key] += decimalValue;
                        totalSums[column.Key] += decimalValue; // Accumulate totals for all teams
                    }
                }
            }

            // Convert the teamRoleSums dictionary back into a DataTable
            foreach (var teamRole in teamRoleSums)
            {
                var row = dataTable.NewRow();
                row["TeamName"] = teamRole.Key.TeamName;
                row["Role"] = teamRole.Key.Role;

                foreach (var column in teamRole.Value)
                {
                    row[column.Key] = column.Value;
                }

                dataTable.Rows.Add(row);
            }

            // Add a row for the overall totals
            var totalRow = dataTable.NewRow();
            totalRow["TeamName"] = "Total"; // This will indicate it's the total row
            totalRow["Role"] = ""; // Optional, leave empty for total row
            
            foreach (var column in totalSums)
            {
                totalRow[column.Key] = column.Value; // Fill in total values
            }

            // Calculate Achievement %
            foreach (DataColumn col in dataTable.Columns)
            {
                if (col.ColumnName.Contains("Achievement %"))
                {
                    string targetColumnName = col.ColumnName.Replace("Achievement %", "Sales Target (Rs.)");
                    string achievementColumnName = col.ColumnName.Replace("Achievement %", "Sales Achievement (Rs.)");

                    // Check if both Sales Target and Sales Achievement columns exist
                    if (dataTable.Columns.Contains(targetColumnName) && dataTable.Columns.Contains(achievementColumnName))
                    {
                        foreach (DataRow row in dataTable.Rows)
                        {
                            // Skip the "Total" row while calculating Achievement %
                            if (row["TeamName"].ToString() == "Total") continue;

                            decimal totalSalesTarget = row.Field<decimal>(targetColumnName);
                            decimal totalSalesAchievement = row.Field<decimal>(achievementColumnName);

                            // Calculate and set Achievement %
                            row[col.ColumnName] = totalSalesTarget != 0 ? (totalSalesAchievement / totalSalesTarget) * 100 : 0;
                        }

                        // Calculate Achievement % for the total row
                        decimal totalSalesTargetForAllTeams = totalSums[targetColumnName];
                        decimal totalSalesAchievementForAllTeams = totalSums[achievementColumnName];

                        totalRow[col.ColumnName] = totalSalesTargetForAllTeams != 0
                            ? (totalSalesAchievementForAllTeams / totalSalesTargetForAllTeams) * 100
                            : 0;
                    }
                }
            }

            dataTable.Rows.Add(totalRow); // Add total row to the DataTable

            //ExportDataTableToExcel(dataTable);

            return dataTable;
        }



        private DataTable ConvertToDataTableTeam(List<IncentiveProcessMonthDataForGraph> list)
        {
            var dataTable = new DataTable();
            dataTable.Columns.Add("TeamName", typeof(string)); // Keep TeamName column

            // Add dynamic columns based on the first item
            if (list.Count > 0)
            {
                foreach (var property in list[0].DynamicColumns.Keys)
                {
                    dataTable.Columns.Add(property, typeof(decimal)); // Create columns for dynamic data
                }
            }

            // Create a dictionary to store team-wise sums and overall total sums
            var teamSums = new Dictionary<string, Dictionary<string, decimal>>();
            var totalSums = new Dictionary<string, decimal>(); // To track totals across all teams

            foreach (var item in list)
            {
                if (!teamSums.ContainsKey(item.TeamName))
                {
                    // Initialize the sum dictionary for a new team
                    teamSums[item.TeamName] = new Dictionary<string, decimal>();

                    foreach (var property in item.DynamicColumns.Keys)
                    {
                        teamSums[item.TeamName][property] = 0; // Initialize sum for each dynamic column
                        if (!totalSums.ContainsKey(property))
                        {
                            totalSums[property] = 0; // Initialize overall total for each dynamic column
                        }
                    }
                }

                // Accumulate the sum for each dynamic column
                foreach (var column in item.DynamicColumns)
                {
                    if (decimal.TryParse(column.Value.ToString(), out var decimalValue))
                    {
                        teamSums[item.TeamName][column.Key] += decimalValue;
                        totalSums[column.Key] += decimalValue; // Accumulate totals for all teams
                    }
                }
            }

            // Convert the teamSums dictionary back into a DataTable
            foreach (var team in teamSums)
            {
                var row = dataTable.NewRow();
                row["TeamName"] = team.Key;

                foreach (var column in team.Value)
                {
                    row[column.Key] = column.Value;
                }

                dataTable.Rows.Add(row);
            }

            // Add a row for the overall totals
            var totalRow = dataTable.NewRow();
            totalRow["TeamName"] = "Total"; // This will indicate it's the total row

            foreach (var column in totalSums)
            {
                totalRow[column.Key] = totalSums[column.Key]; // Fill in total values
            }

            // Calculate Achievement %
            foreach (DataColumn col in dataTable.Columns)
            {
                if (col.ColumnName.Contains("Achievement %"))
                {
                    string targetColumnName = col.ColumnName.Replace("Achievement %", "Sales Target (Rs.)");
                    string achievementColumnName = col.ColumnName.Replace("Achievement %", "Sales Achievement (Rs.)");

                    // Check if both Sales Target and Sales Achievement columns exist
                    if (dataTable.Columns.Contains(targetColumnName) && dataTable.Columns.Contains(achievementColumnName))
                    {
                        foreach (DataRow row in dataTable.Rows)
                        {
                            // Skip the "Total" row while calculating Achievement %
                            if (row["TeamName"].ToString() == "Total") continue;

                            decimal totalSalesTarget = row.Field<decimal>(targetColumnName);
                            decimal totalSalesAchievement = row.Field<decimal>(achievementColumnName);

                            // Calculate and set Achievement %
                            row[col.ColumnName] = totalSalesTarget != 0 ? (totalSalesAchievement / totalSalesTarget) * 100 : 0;
                        }

                        // Calculate Achievement % for the total row
                        decimal totalSalesAchievementForAllTeams = totalSums[achievementColumnName];
                        decimal totalSalesTargetForAllTeams = totalSums[targetColumnName];


                        totalRow[col.ColumnName] = totalSalesTargetForAllTeams != 0
                            ? (totalSalesAchievementForAllTeams / totalSalesTargetForAllTeams) * 100
                            : 0;
                    }
                }
            }


            dataTable.Rows.Add(totalRow); // Add total row to the DataTable
            //ExportDataTableToExcel(dataTable);
            return dataTable;
        }

        private DataTable ExportDataTableToExcel(DataTable dataTable)
        {
            // Initialize Excel package and worksheet
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Incentive Data");

                // Assuming startRow is the first row with data (1-based index)
                int startRow = 1; // First row for headers

                // Write the headers
                for (int col = 0; col < dataTable.Columns.Count; col++)
                {
                    worksheet.Cells[startRow, col + 1].Value = dataTable.Columns[col].ColumnName;
                }

                // Write the data rows
                for (int row = 0; row < dataTable.Rows.Count; row++)
                {
                    for (int col = 0; col < dataTable.Columns.Count; col++)
                    {
                        worksheet.Cells[row + startRow + 1, col + 1].Value = dataTable.Rows[row][col];
                    }
                }

                // Write the total row
                int totalRowIdx = startRow + dataTable.Rows.Count + 1; // Index for the total row
                var totalRow = dataTable.NewRow();
                totalRow["TeamName"] = "Total";
                foreach (var column in dataTable.Columns.Cast<DataColumn>().Where(c => c.ColumnName != "TeamName" && c.ColumnName != "Role"))
                {
                    totalRow[column.ColumnName] = dataTable.AsEnumerable().Sum(r => r.Field<decimal>(column.ColumnName));
                }
                // Add total row to the DataTable
                dataTable.Rows.Add(totalRow);

                // Write the total row to the Excel worksheet
                for (int col = 0; col < dataTable.Columns.Count; col++)
                {
                    worksheet.Cells[totalRowIdx, col + 1].Value = totalRow[col];
                }

                // Apply styles for the total row
                var totalRowRange = worksheet.Cells[totalRowIdx, 1, totalRowIdx, dataTable.Columns.Count];
                totalRowRange.Style.Font.Bold = true;
                totalRowRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                totalRowRange.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                totalRowRange.Style.Font.Color.SetColor(Color.White);

                // Save the package or return the DataTable if you need to further process it
                // package.SaveAs(new FileInfo("path/to/save/your/excel/file.xlsx"));

                return dataTable;
            }
        }





        //private DataTable ConvertToDataTableTeam(List<IncentiveProcessMonthDataForGraph> list)
        //{
        //    var dataTable = new DataTable();
        //    dataTable.Columns.Add("TeamName", typeof(string)); // Keep TeamName column

        //    // Add dynamic columns based on the first item
        //    if (list.Count > 0)
        //    {
        //        foreach (var property in list[0].DynamicColumns.Keys)
        //        {
        //            dataTable.Columns.Add(property, typeof(decimal)); // Create columns for dynamic data
        //        }
        //    }

        //    // Create a dictionary to store team-wise sums
        //    var teamSums = new Dictionary<string, Dictionary<string, decimal>>();

        //    foreach (var item in list)
        //    {
        //        if (!teamSums.ContainsKey(item.TeamName))
        //        {
        //            // Initialize the sum dictionary for a new team
        //            teamSums[item.TeamName] = new Dictionary<string, decimal>();

        //            foreach (var property in item.DynamicColumns.Keys)
        //            {
        //                teamSums[item.TeamName][property] = 0; // Initialize sum for each dynamic column
        //            }
        //        }

        //        // Accumulate the sum for each dynamic column
        //        foreach (var column in item.DynamicColumns)
        //        {
        //            if (decimal.TryParse(column.Value.ToString(), out var decimalValue))
        //            {
        //                teamSums[item.TeamName][column.Key] += decimalValue;
        //            }
        //        }
        //    }

        //    // Convert the teamSums dictionary back into a DataTable
        //    foreach (var team in teamSums)
        //    {
        //        var row = dataTable.NewRow();
        //        row["TeamName"] = team.Key;

        //        foreach (var column in team.Value)
        //        {
        //            row[column.Key] = column.Value;
        //        }

        //        dataTable.Rows.Add(row);
        //    }

        //    return dataTable;
        //}


        //private DataTable ConvertToDataTableTeam(List<IncentiveProcessMonthDataForGraph> list)
        //{
        //    var dataTable = new DataTable();
        //    //dataTable.Columns.Add("TeamID", typeof(string));
        //    dataTable.Columns.Add("TeamName", typeof(string));
        //    //dataTable.Columns.Add("EmployeeCode", typeof(string));
        //    //dataTable.Columns.Add("EmployeeName", typeof(string));
        //    //dataTable.Columns.Add("Role", typeof(string));
        //    //dataTable.Columns.Add("Area", typeof(string));

        //    if (list.Count > 0)
        //    {
        //        foreach (var property in list[0].DynamicColumns.Keys)
        //        {
        //            dataTable.Columns.Add(property, typeof(decimal));
        //        }
        //    }

        //    foreach (var item in list)
        //    {
        //        var row = dataTable.NewRow();
        //        //row["TeamID"] = item.TeamID;
        //        row["TeamName"] = item.TeamName;
        //        //row["EmployeeCode"] = item.EmployeeCode;
        //        //row["EmployeeName"] = item.EmployeeName;
        //        //row["Role"] = item.Role;
        //        //row["Area"] = item.Area;

        //        foreach (var column in item.DynamicColumns)
        //        {
        //            if (decimal.TryParse(column.Value.ToString(), out var decimalValue))
        //            {
        //                row[column.Key] = decimalValue;
        //            }
        //            else
        //            {
        //                row[column.Key] = DBNull.Value;
        //            }
        //        }

        //        dataTable.Rows.Add(row);
        //    }

        //    return dataTable;
        //}




        [HttpGet("GetEmailPolicyData/{compCode}/{selectedTeamListRole}")]

        public IActionResult GetEmailPolicyData(string compCode, string selectedTeamListRole)
        {
            // Log the incoming values for debugging
            Console.WriteLine("compCode: " + compCode);
            Console.WriteLine("selectedTeamListRole: " + selectedTeamListRole);

            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            string Compcode = string.Empty, EntUser = string.Empty, EntTerm = string.Empty, EntTermIP = string.Empty, EntUserCode = string.Empty,
            EntUserEmpName = string.Empty, UserRole = string.Empty, EntUserEmpID = string.Empty;
            Utilities Utilities = new Utilities(_configuration);
            Compcode = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            EntUser = Utilities.GetUserid(Prefix);

            // Call the data retrieval function
            DataTable EmailPolicyData = IncentiveProcessManagement.GetEmailPolicyData(compCode, selectedTeamListRole, EntUser, connectionString);

            if (EmailPolicyData.Rows.Count > 0)
            {
                // Map the data
                List<SaveApprovalAuthorityModel> ObjEmailPolicyList = new List<SaveApprovalAuthorityModel>();
                for (int i = 0; i < EmailPolicyData.Rows.Count; i++)
                {
                    SaveApprovalAuthorityModel ObjEmailPolicy = new SaveApprovalAuthorityModel();
                    ObjEmailPolicy.Cc = Convert.ToString(EmailPolicyData.Rows[i]["Cc"]);
                    ObjEmailPolicy.BCc = Convert.ToString(EmailPolicyData.Rows[i]["BCc"]);
                    ObjEmailPolicy.selectedTeamListRole = Convert.ToString(EmailPolicyData.Rows[i]["selectedTeamListRole"]);
                    ObjEmailPolicy.ID = Convert.ToInt32(EmailPolicyData.Rows[i]["ID"]);
                    ObjEmailPolicyList.Add(ObjEmailPolicy);
                }
                return Ok(ObjEmailPolicyList);
            }
            else
            {
                Console.WriteLine("No data found in the database for the given compCode and selectedTeamListRole.");
                return Ok(new List<SaveApprovalAuthorityModel>());  // Return an empty list
            }
        }



    }


}