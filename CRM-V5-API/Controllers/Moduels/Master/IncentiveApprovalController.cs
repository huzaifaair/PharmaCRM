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
using System.Security.Cryptography;
using System.Collections;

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

        [HttpPost("UpdateIncentiveApprovalProduct")]
        public IActionResult UpdateIncentiveApprovalProduct([FromBody] List<IncentiveApprovalProductModel> IncentiveApprovalProductList,
        [FromQuery] string TeamID, [FromQuery] string FiscalYear, [FromQuery] string IncentiveMonthValue, 
        [FromQuery] int IncentiveMonthValueID, [FromQuery] int MasterID, [FromQuery] int LoginEmpID, [FromQuery] string LoginUserRole,
        [FromQuery] string TerritoryID, [FromQuery] int ParentID, [FromQuery] string Status,
        [FromQuery] int CurrentWorkFlowCode, [FromQuery] int PreviousWorkFlowCode, [FromQuery] string EmpCode, [FromQuery] int EmpID)

        {
            APIResponse response = new APIResponse();
            string Message = "";
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            if (IncentiveApprovalProductList == null || IncentiveApprovalProductList.Count == 0)
            {
                return BadRequest("No data received.");
            }
            List<IncentiveApprovalProductModel> filteredList = null;
            filteredList = IncentiveApprovalProductList.Where(item => item.RevisedTargetMonthQty >0 || item.IncentiveAmount > 0).ToList();
            
            
            
            //filteredList = IncentiveApprovalProductList;

            //if (Text == "SUBMIT CHANGES FOR APPROVAL" || Text == "SUBMIT CHANGES AND APPROVED")
            //{
            //    filteredList = TeamDistrictTerritories.Where(item => item.Status == "" && item.Territory != "" && item.ApprovedByBUH == 0).ToList();
            //}
            //else if (Text == "APPROVE")
            //{
            //    filteredList = TeamDistrictTerritories.Where(item => item.Status == "P" && item.Territory != "" && (item.ApprovedByBUH == 2 || item.ApprovedByBUH == 3)).ToList();
            //}
            //else
            //{
            //    response.Message = "Invalid User";
            //    response.IsValid = false;
            //    return Ok("Failed");
            //}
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
            //  UserRole = "BUH";
            EntUserEmpName = Utilities.GetUserEmpName(Prefix);
            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("FiscalYearFrom", typeof(string));
            dataTable.Columns.Add("FiscalYearTo", typeof(string));
            dataTable.Columns.Add("IncentiveStartDate", typeof(string));
            dataTable.Columns.Add("IncentiveEndDate", typeof(string));
            dataTable.Columns.Add("TeamID", typeof(string));
            dataTable.Columns.Add("EmpCode", typeof(string));
            dataTable.Columns.Add("EmpID", typeof(string));
            dataTable.Columns.Add("Territoryid", typeof(string));
            dataTable.Columns.Add("ProductID", typeof(string));
            dataTable.Columns.Add("SalesType", typeof(string));
            dataTable.Columns.Add("TargetMonthQty", typeof(decimal));
            dataTable.Columns.Add("MonthQty", typeof(decimal));
            dataTable.Columns.Add("AchPer", typeof(decimal));
            dataTable.Columns.Add("RevisedTargetMonthQty", typeof(decimal));
            dataTable.Columns.Add("RevisedAchPer", typeof(decimal));
            
            
            
            
            dataTable.Columns.Add("InitialIncentiveAmount", typeof(decimal));
            dataTable.Columns.Add("IncentiveAmount", typeof(decimal));


            
            dataTable.Columns.Add("MasterID", typeof(int));
            dataTable.Columns.Add("ParentID", typeof(int));
            dataTable.Columns.Add("CurrentWorkFlowCode", typeof(string));
            dataTable.Columns.Add("PreviousWorkFlowCode", typeof(string));
            dataTable.Columns.Add("LoginEmpID", typeof(int));
            dataTable.Columns.Add("LoginUserRole", typeof(string));
            dataTable.Columns.Add("RevisedBy", typeof(string));
            dataTable.Columns.Add("RevisedOn", typeof(string));
            




            // Add rows to the DataTable
            foreach (var Flist in filteredList)
            {

                DataRow row = dataTable.NewRow();
                row["Compcode"] = Compcode;
                row["FiscalYearFrom"] = Flist.FiscalYearFrom;
                row["FiscalYearTo"] = Flist.FiscalYearTo;
                row["IncentiveStartDate"] = Flist.IncentiveStartDate;
                row["IncentiveEndDate"] = Flist.IncentiveEndDate;
                row["TeamID"] = Flist.TeamID;
                row["EmpCode"] = EmpCode;
                row["EmpID"] = EmpID;
                row["Territoryid"] =TerritoryID;
                row["ProductID"] = Flist.ProductID;
                row["SalesType"] = Flist.SalesType;
                row["TargetMonthQty"] = Flist.TargetMonthQty;
                row["MonthQty"] = Flist.MonthQty;
                row["AchPer"] = Flist.AchPer;
                row["RevisedTargetMonthQty"] = Flist.RevisedTargetMonthQty;
                row["InitialIncentiveAmount"] = Flist.InitialIncentiveAmount;
                row["IncentiveAmount"] = Flist.IncentiveAmount;

                row["RevisedAchPer"] = Flist.RevisedAchPer;
                row["CurrentWorkFlowCode"] = Flist.CurrentWorkFlowCode;
                row["PreviousWorkFlowCode"] = Flist.PreviousWorkFlowCode;
                row["MasterID"] = Flist.MasterID;
                row["ParentID"] = Flist.ParentID;
                row["LoginEmpID"] = EntUserEmpID;
                row["LoginUserRole"] = LoginUserRole;
                row["RevisedBy"] = EntUserEmpName;
                row["RevisedOn"] = "" ;


                //row["EntUser"] = EntUser;
                //row["EntTerm"] = EntTerm;
                //row["EntUserEmpID"] = EntUserEmpID;
                //row["EntTermIP"] = EntTermIP;
                //row["EntUserCode"] = EntUserCode;
                //row["UserRole"] = UserRole;
                //row["EntUserEmpName"] = EntUserEmpName + " (" + UserRole + ")";
                //row["Approvallevel"] = Convert.ToInt16(Flist.ApprovalLevel);
                dataTable.Rows.Add(row);

            }
            DataSet IncentiveDataSet = IncentiveApprovalManagement.UpdateIncentiveApprovalProduct(dataTable,Compcode,TeamID, FiscalYear, IncentiveMonthValue, IncentiveMonthValueID,
                MasterID, LoginEmpID, LoginUserRole, TerritoryID, ParentID, Status, CurrentWorkFlowCode, PreviousWorkFlowCode, EmpCode, EmpID,
                EntTerm, EntTermIP, EntUserEmpName,_configuration.GetConnectionString("ConnectionString").ToString(), out Message);

            IncentiveApprovalProductList = new List<IncentiveApprovalProductModel>();
            List<IncentiveApprovalParentModel> IncentiveApprovalParentList = new List<IncentiveApprovalParentModel>();
            if (IncentiveDataSet.Tables.Count >= 2)
            {
                DataTable IncentiveApprovalProduct = IncentiveDataSet.Tables[0];
                for (int i = 0; i < IncentiveApprovalProduct.Rows.Count; i++)
                {
                    IncentiveApprovalProductModel ObjIncentiveApprovalProduct = new IncentiveApprovalProductModel();
                    ObjIncentiveApprovalProduct.Compcode = Convert.ToString(IncentiveApprovalProduct.Rows[i]["Compcode"]);
                    ObjIncentiveApprovalProduct.FiscalYearFrom = Convert.ToString(IncentiveApprovalProduct.Rows[i]["FiscalYearFrom"]);
                    ObjIncentiveApprovalProduct.FiscalYearTo = Convert.ToString(IncentiveApprovalProduct.Rows[i]["FiscalYearTo"]);

                    ObjIncentiveApprovalProduct.IncentiveStartDate = Convert.ToString(IncentiveApprovalProduct.Rows[i]["IncentiveStartDate"]);
                    ObjIncentiveApprovalProduct.IncentiveEndDate = Convert.ToString(IncentiveApprovalProduct.Rows[i]["IncentiveEndDate"]);
                    ObjIncentiveApprovalProduct.TeamID = Convert.ToString(IncentiveApprovalProduct.Rows[i]["TeamID"]);
                    ObjIncentiveApprovalProduct.ProductID = Convert.ToString(IncentiveApprovalProduct.Rows[i]["ProductID"]);
                    ObjIncentiveApprovalProduct.ProductName = Convert.ToString(IncentiveApprovalProduct.Rows[i]["ProductName"]);
                    ObjIncentiveApprovalProduct.TargetMonthQty = Convert.ToDecimal(IncentiveApprovalProduct.Rows[i]["TargetMonthQty"]);
                    ObjIncentiveApprovalProduct.MonthQty = Convert.ToDecimal(IncentiveApprovalProduct.Rows[i]["MonthQty"]);
                    ObjIncentiveApprovalProduct.AchPer = Convert.ToDecimal(IncentiveApprovalProduct.Rows[i]["AchPer"]);
                    ObjIncentiveApprovalProduct.RevisedTargetMonthQty = Convert.ToDecimal(IncentiveApprovalProduct.Rows[i]["RevisedTargetMonthQty"]);
                    ObjIncentiveApprovalProduct.RevisedAchPer = Convert.ToDecimal(IncentiveApprovalProduct.Rows[i]["RevisedAchPer"]);
                    ObjIncentiveApprovalProduct.PreviousTargetMonthQty = Convert.ToDecimal(IncentiveApprovalProduct.Rows[i]["PreviousTargetMonthQty"]);
                    ObjIncentiveApprovalProduct.ParentID = Convert.ToInt32(IncentiveApprovalProduct.Rows[i]["ParentID"]);

                    
                    ObjIncentiveApprovalProduct.MasterID = Convert.ToInt32(IncentiveApprovalProduct.Rows[i]["MasterID"]);
                    ObjIncentiveApprovalProduct.CurrentWorkFlowCode = Convert.ToString(IncentiveApprovalProduct.Rows[i]["CurrentWorkFlowCode"]);
                    ObjIncentiveApprovalProduct.PreviousWorkFlowCode = Convert.ToString(IncentiveApprovalProduct.Rows[i]["PreviousWorkFlowCode"]);
                    ObjIncentiveApprovalProduct.RevisedBy = Convert.ToString(IncentiveApprovalProduct.Rows[i]["RevisedBy"]);
                    ObjIncentiveApprovalProduct.RevisedOn = Convert.ToString(IncentiveApprovalProduct.Rows[i]["RevisedOn"]);
                    ObjIncentiveApprovalProduct.InitialIncentiveAmount = Convert.ToDecimal(IncentiveApprovalProduct.Rows[i]["InitialIncentiveAmount"]);
                    ObjIncentiveApprovalProduct.IncentiveAmount = Convert.ToDecimal(IncentiveApprovalProduct.Rows[i]["IncentiveAmount"]);

                    IncentiveApprovalProductList.Add(ObjIncentiveApprovalProduct);
                }
                DataTable IncentiveApprovalParent = IncentiveDataSet.Tables[1];
                for (int i = 0; i < IncentiveApprovalParent.Rows.Count; i++)
                {
                    IncentiveApprovalParentModel ObjIncentiveApprovalParent = new IncentiveApprovalParentModel();
                    ObjIncentiveApprovalParent.Compcode = Convert.ToString(IncentiveApprovalParent.Rows[i]["Compcode"]);
                    ObjIncentiveApprovalParent.FiscalYearFrom = Convert.ToString(IncentiveApprovalParent.Rows[i]["FiscalYearFrom"]);
                    ObjIncentiveApprovalParent.FiscalYearTo = Convert.ToString(IncentiveApprovalParent.Rows[i]["FiscalYearTo"]);

                    ObjIncentiveApprovalParent.IncentiveStartDate = Convert.ToString(IncentiveApprovalParent.Rows[i]["IncentiveStartDate"]);
                    ObjIncentiveApprovalParent.IncentiveEndDate = Convert.ToString(IncentiveApprovalParent.Rows[i]["IncentiveEndDate"]);
                    ObjIncentiveApprovalParent.TeamID = Convert.ToString(IncentiveApprovalParent.Rows[i]["TeamID"]);
                    ObjIncentiveApprovalParent.EmpCode = Convert.ToString(IncentiveApprovalParent.Rows[i]["EmpCode"]);
                    ObjIncentiveApprovalParent.EmpName = Convert.ToString(IncentiveApprovalParent.Rows[i]["EmpName"]);
                    ObjIncentiveApprovalParent.EmpID = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["EmpID"]);
                    ObjIncentiveApprovalParent.Territoryid = Convert.ToString(IncentiveApprovalParent.Rows[i]["Territoryid"]);
                    ObjIncentiveApprovalParent.TerritoryName = Convert.ToString(IncentiveApprovalParent.Rows[i]["TerritoryName"]);
                    ObjIncentiveApprovalParent.TargetMonthQty = Convert.ToDecimal(IncentiveApprovalParent.Rows[i]["TargetMonthQty"]);

                    ObjIncentiveApprovalParent.InitialIncentiveAmount = Convert.ToDecimal(IncentiveApprovalParent.Rows[i]["InitialIncentiveAmount"]);

                    ObjIncentiveApprovalParent.IncentiveAmount = Convert.ToDecimal(IncentiveApprovalParent.Rows[i]["IncentiveAmount"]);

                    ObjIncentiveApprovalParent.MonthQty = Convert.ToDecimal(IncentiveApprovalParent.Rows[i]["MonthQty"]);
                    ObjIncentiveApprovalParent.AchPer = Convert.ToDecimal(IncentiveApprovalParent.Rows[i]["AchPer"]);
                    ObjIncentiveApprovalParent.CurrentWorkFlowCode = Convert.ToString(IncentiveApprovalParent.Rows[i]["CurrentWorkFlowCode"]);
                    ObjIncentiveApprovalParent.PreviousWorkFlowCode = Convert.ToString(IncentiveApprovalParent.Rows[i]["PreviousWorkFlowCode"]);
                    ObjIncentiveApprovalParent.Closed = Convert.ToBoolean(IncentiveApprovalParent.Rows[i]["Closed"]);
                    ObjIncentiveApprovalParent.Disabled = Convert.ToBoolean(IncentiveApprovalParent.Rows[i]["Disabled"]);
                    ObjIncentiveApprovalParent.MasterID = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["MasterID"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority1Empid = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["ApprovalAuthority1Empid"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority2Empid = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["ApprovalAuthority2Empid"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority3Empid = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["ApprovalAuthority3Empid"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority4Empid = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["ApprovalAuthority4Empid"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority1Name = Convert.ToString(IncentiveApprovalParent.Rows[i]["ApprovalAuthority1Name"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority2Name = Convert.ToString(IncentiveApprovalParent.Rows[i]["ApprovalAuthority2Name"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority3Name = Convert.ToString(IncentiveApprovalParent.Rows[i]["ApprovalAuthority3Name"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority4Name = Convert.ToString(IncentiveApprovalParent.Rows[i]["ApprovalAuthority4Name"]);
                    ObjIncentiveApprovalParent.Status = Convert.ToString(IncentiveApprovalParent.Rows[i]["Status"]);

                    ObjIncentiveApprovalParent.OverAllStatus = Convert.ToString(IncentiveApprovalParent.Rows[i]["OverAllStatus"]);

                    ObjIncentiveApprovalParent.DID = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["DID"]);
                    ObjIncentiveApprovalParent.ApprovalDID = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["ApprovalDID"]);
                    ObjIncentiveApprovalParent.ApprovalLevel = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["ApprovalLevel"]);
                    ObjIncentiveApprovalParent.TotalPending = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["TotalPending"]);
                    ObjIncentiveApprovalParent.TotalHold = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["TotalHold"]);
                    ObjIncentiveApprovalParent.FlowChanged = Convert.ToBoolean(IncentiveApprovalParent.Rows[i]["FlowChanged"]);

                    IncentiveApprovalParentList.Add(ObjIncentiveApprovalParent);
                }
                response.IsValid = true;
                response.Message = "Successful";
                return Ok(new
                {
                    Response = response,
                    IncentiveApprovalProductList = IncentiveApprovalProductList,
                    IncentiveApprovalParentList = IncentiveApprovalParentList
                });

            }
            else
            {
                response.IsValid = false;
                response.Message = "Failed";
                return Ok(new
                {
                    Response = response,
                    IncentiveApprovalProductList = IncentiveApprovalProductList,
                    IncentiveApprovalParentList = IncentiveApprovalParentList
                });
                //return Ok("Failed to insert/update District");
            }


        }

        [HttpPost("UpdateApprovalStatusPendingApproval")]
        public IActionResult UpdateApprovalStatusPendingApproval([FromBody] List<IncentiveApprovalParentModel> IncentiveApprovalParentList,int Operation)

        {
            APIResponse response = new APIResponse();
            string Message = "";
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            if (IncentiveApprovalParentList == null || IncentiveApprovalParentList.Count == 0)
            {
                return BadRequest("No data received.");
            }
            List<IncentiveApprovalParentModel> filteredList = null;
            filteredList = IncentiveApprovalParentList;
            
            //if (Text == "SUBMIT CHANGES FOR APPROVAL" || Text == "SUBMIT CHANGES AND APPROVED")
            //{
            //    filteredList = TeamDistrictTerritories.Where(item => item.Status == "" && item.Territory != "" && item.ApprovedByBUH == 0).ToList();
            //}
            //else if (Text == "APPROVE")
            //{
            //    filteredList = TeamDistrictTerritories.Where(item => item.Status == "P" && item.Territory != "" && (item.ApprovedByBUH == 2 || item.ApprovedByBUH == 3)).ToList();
            //}
            //else
            //{
            //    response.Message = "Invalid User";
            //    response.IsValid = false;
            //    return Ok("Failed");
            //}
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
            //  UserRole = "BUH";
            EntUserEmpName = Utilities.GetUserEmpName(Prefix);
            // Create a DataTable
            DataTable dataTable = new DataTable();

            // Add columns to DataTable
            dataTable.Columns.Add("Compcode", typeof(string));
            dataTable.Columns.Add("FiscalYearFrom", typeof(string));
            dataTable.Columns.Add("FiscalYearTo", typeof(string));

            dataTable.Columns.Add("IncentiveStartDate", typeof(string));
            dataTable.Columns.Add("IncentiveEndDate", typeof(string));
            dataTable.Columns.Add("TeamID", typeof(string));
            dataTable.Columns.Add("EmpCode", typeof(string));
            dataTable.Columns.Add("EmpID", typeof(string));
            dataTable.Columns.Add("Territoryid", typeof(string));
            dataTable.Columns.Add("TargetMonthQty", typeof(decimal));
            dataTable.Columns.Add("MonthQty", typeof(decimal));
            dataTable.Columns.Add("AchPer", typeof(decimal));
            dataTable.Columns.Add("CurrentWorkFlowCode", typeof(string));
            dataTable.Columns.Add("PreviousWorkFlowCode", typeof(string));
            dataTable.Columns.Add("Closed", typeof(bool));
            dataTable.Columns.Add("Disabled", typeof(bool));
            dataTable.Columns.Add("MasterID", typeof(string));
            dataTable.Columns.Add("ApprovalLevel", typeof(string));
            dataTable.Columns.Add("ApprovalAuthority1Empid", typeof(int));
            dataTable.Columns.Add("ApprovalAuthority2Empid", typeof(int));
            dataTable.Columns.Add("ApprovalAuthority3Empid", typeof(int));
            dataTable.Columns.Add("ApprovalAuthority4Empid", typeof(int));
            
            dataTable.Columns.Add("ApprovalAuthority1Name", typeof(string));
            dataTable.Columns.Add("ApprovalAuthority2Name", typeof(string));
            dataTable.Columns.Add("ApprovalAuthority3Name", typeof(string));
            dataTable.Columns.Add("ApprovalAuthority4Name", typeof(string));
            dataTable.Columns.Add("Status", typeof(string));
            dataTable.Columns.Add("DID", typeof(int));
            dataTable.Columns.Add("ApprovalDID", typeof(int));
            
            dataTable.Columns.Add("LoginEmpID", typeof(int));
            dataTable.Columns.Add("LoginUserRole", typeof(string));
            dataTable.Columns.Add("EntTerm", typeof(string));
            dataTable.Columns.Add("EntTermIP", typeof(string));
            dataTable.Columns.Add("EntUser", typeof(string));
            dataTable.Columns.Add("EntUserCode", typeof(string));
            dataTable.Columns.Add("EntUserEmpName", typeof(string));
            dataTable.Columns.Add("FlowChanged", typeof(bool));

            

            //dataTable.Columns.Add("ApprovalLevel", typeof(int));




            // Add rows to the DataTable
            foreach (var Flist in filteredList)
            {

                DataRow row = dataTable.NewRow();
                row["Compcode"] = Flist.Compcode;
                row["FiscalYearFrom"] = Flist.FiscalYearFrom;
                row["FiscalYearTo"] = Flist.FiscalYearTo;
                row["IncentiveStartDate"] = Flist.IncentiveStartDate;
                row["IncentiveEndDate"] = Flist.IncentiveEndDate;
                row["TeamID"] = Flist.TeamID;
                row["EmpCode"] = Flist.EmpCode;
                row["EmpID"] = Flist.EmpID;
                row["Territoryid"] = Flist.Territoryid;
                row["TargetMonthQty"] = Flist.TargetMonthQty;
                row["MonthQty"] = Flist.MonthQty;
                row["AchPer"] = Flist.AchPer;
                row["CurrentWorkFlowCode"] = Flist.CurrentWorkFlowCode;
                row["PreviousWorkFlowCode"] = Flist.PreviousWorkFlowCode;
                row["Closed"] = Flist.Closed;
                row["MasterID"] = Flist.MasterID;
                row["ApprovalLevel"] = Flist.ApprovalLevel;

                row["ApprovalAuthority1Empid"] = Flist.ApprovalAuthority1Empid;
                row["ApprovalAuthority1Name"] = Flist.ApprovalAuthority1Name;
                row["ApprovalAuthority2Empid"] = Flist.ApprovalAuthority2Empid;
                row["ApprovalAuthority2Name"] = Flist.ApprovalAuthority2Name;

                row["ApprovalAuthority3Empid"] = Flist.ApprovalAuthority3Empid;
                row["ApprovalAuthority3Name"] = Flist.ApprovalAuthority3Name;
                row["ApprovalAuthority4Empid"] = Flist.ApprovalAuthority4Empid;
                row["ApprovalAuthority4Name"] = Flist.ApprovalAuthority4Name;
                row["FlowChanged"] = Flist.FlowChanged;
                row["Status"] = Flist.Status;
                row["DID"] = Flist.DID;
                row["ApprovalDID"] = Flist.ApprovalDID;
                
                row["Disabled"] = Flist.Disabled;
                row["LoginEmpID"] = EntUserEmpID;
                row["LoginUserRole"] = UserRole;
                row["EntTerm"] = EntTerm;
                row["EntTermIP"] = EntTermIP;
                row["EntUser"] = EntUser;
                row["EntUserCode"] = EntUserCode;
                row["EntUserEmpName"] = EntUserEmpName + " (" + UserRole + ")";

                dataTable.Rows.Add(row);

            }
            if (IncentiveApprovalManagement.UpdateApprovalStatusPendingApproval(dataTable,Operation,_configuration.GetConnectionString("ConnectionString").ToString(), out Message))

            {
                response.IsValid = true;
                response.Message = "Successful";
                return Ok(response);
            }
            else
            {
                response.IsValid = false;
                return Ok("Failed");
            }


        }

        [HttpGet("GetIncentiveApprovalProductGridData/{compCode}/{TeamID}/{FiscalYearCode}/{IncentiveMonthValue}/{MasterID}/{LoginEmpID}/{LoginUserRole}/{TerritoryID}/{ParentID}/{Status}/{CurrentWorkFlowCode}/{PreviousWorkFlowCode}")]

        public IActionResult GetIncentiveApprovalProductGridData(string compCode, string TeamID, string FiscalYearCode, string IncentiveMonthValue, int MasterID, int LoginEmpID, string LoginUserRole,string TerritoryID,int ParentID, string Status, int CurrentWorkFlowCode, int PreviousWorkFlowCode)
        {
            DataSet IncentiveDataSet = IncentiveApprovalManagement.GetIncentiveApprovalProductGridData(compCode, TeamID, FiscalYearCode, IncentiveMonthValue, MasterID, LoginEmpID, LoginUserRole, TerritoryID,Status, ParentID, CurrentWorkFlowCode, PreviousWorkFlowCode, _configuration.GetConnectionString("ConnectionString").ToString());
            List<IncentiveApprovalProductModel> IncentiveApprovalProductList = new List<IncentiveApprovalProductModel>();
            List<IncentiveApprovalParentModel> IncentiveApprovalParentList = new List<IncentiveApprovalParentModel>();
            if (IncentiveDataSet.Tables.Count >= 2)
            {
                DataTable IncentiveApprovalProduct = IncentiveDataSet.Tables[0];
                for (int i = 0; i < IncentiveApprovalProduct.Rows.Count; i++)
                {
                    IncentiveApprovalProductModel ObjIncentiveApprovalProduct = new IncentiveApprovalProductModel();
                    ObjIncentiveApprovalProduct.Compcode = Convert.ToString(IncentiveApprovalProduct.Rows[i]["Compcode"]);
                    ObjIncentiveApprovalProduct.FiscalYearFrom = Convert.ToString(IncentiveApprovalProduct.Rows[i]["FiscalYearFrom"]);
                    ObjIncentiveApprovalProduct.FiscalYearTo = Convert.ToString(IncentiveApprovalProduct.Rows[i]["FiscalYearTo"]);

                    ObjIncentiveApprovalProduct.IncentiveStartDate = Convert.ToString(IncentiveApprovalProduct.Rows[i]["IncentiveStartDate"]);
                    ObjIncentiveApprovalProduct.IncentiveEndDate = Convert.ToString(IncentiveApprovalProduct.Rows[i]["IncentiveEndDate"]);
                    ObjIncentiveApprovalProduct.TeamID = Convert.ToString(IncentiveApprovalProduct.Rows[i]["TeamID"]);
                    ObjIncentiveApprovalProduct.ProductID = Convert.ToString(IncentiveApprovalProduct.Rows[i]["ProductID"]);
                    ObjIncentiveApprovalProduct.ProductName = Convert.ToString(IncentiveApprovalProduct.Rows[i]["ProductName"]);
                    ObjIncentiveApprovalProduct.SalesType = Convert.ToString(IncentiveApprovalProduct.Rows[i]["SalesType"]);
                    ObjIncentiveApprovalProduct.TargetMonthQty = Convert.ToDecimal(IncentiveApprovalProduct.Rows[i]["TargetMonthQty"]);
                    
                    ObjIncentiveApprovalProduct.MonthQty = Convert.ToDecimal(IncentiveApprovalProduct.Rows[i]["MonthQty"]);
                    ObjIncentiveApprovalProduct.AchPer = Convert.ToDecimal(IncentiveApprovalProduct.Rows[i]["AchPer"]);
                    ObjIncentiveApprovalProduct.RevisedTargetMonthQty = Convert.ToDecimal(IncentiveApprovalProduct.Rows[i]["RevisedTargetMonthQty"]);
                    ObjIncentiveApprovalProduct.RevisedAchPer = Convert.ToDecimal(IncentiveApprovalProduct.Rows[i]["RevisedAchPer"]);
                    ObjIncentiveApprovalProduct.PreviousTargetMonthQty = Convert.ToDecimal(IncentiveApprovalProduct.Rows[i]["PreviousTargetMonthQty"]);
                    ObjIncentiveApprovalProduct.ParentID = Convert.ToInt32(IncentiveApprovalProduct.Rows[i]["ParentID"]);
                    ObjIncentiveApprovalProduct.MasterID = Convert.ToInt32(IncentiveApprovalProduct.Rows[i]["MasterID"]);
                    ObjIncentiveApprovalProduct.CurrentWorkFlowCode = Convert.ToString(IncentiveApprovalProduct.Rows[i]["CurrentWorkFlowCode"]);
                    ObjIncentiveApprovalProduct.PreviousWorkFlowCode = Convert.ToString(IncentiveApprovalProduct.Rows[i]["PreviousWorkFlowCode"]);
                    ObjIncentiveApprovalProduct.RevisedBy = Convert.ToString(IncentiveApprovalProduct.Rows[i]["RevisedBy"]);
                    ObjIncentiveApprovalProduct.RevisedOn = Convert.ToString(IncentiveApprovalProduct.Rows[i]["RevisedOn"]);
                    ObjIncentiveApprovalProduct.InitialIncentiveAmount = Convert.ToDecimal(IncentiveApprovalProduct.Rows[i]["InitialIncentiveAmount"]);
                    ObjIncentiveApprovalProduct.IncentiveAmount = Convert.ToDecimal(IncentiveApprovalProduct.Rows[i]["IncentiveAmount"]);

                    IncentiveApprovalProductList.Add(ObjIncentiveApprovalProduct);
                }
                DataTable IncentiveApprovalParent = IncentiveDataSet.Tables[1];
                for (int i = 0; i < IncentiveApprovalParent.Rows.Count; i++)
                {
                    IncentiveApprovalParentModel ObjIncentiveApprovalParent = new IncentiveApprovalParentModel();
                    ObjIncentiveApprovalParent.Compcode = Convert.ToString(IncentiveApprovalParent.Rows[i]["Compcode"]);
                    ObjIncentiveApprovalParent.FiscalYearFrom = Convert.ToString(IncentiveApprovalParent.Rows[i]["FiscalYearFrom"]);
                    ObjIncentiveApprovalParent.FiscalYearTo = Convert.ToString(IncentiveApprovalParent.Rows[i]["FiscalYearTo"]);

                    ObjIncentiveApprovalParent.IncentiveStartDate = Convert.ToString(IncentiveApprovalParent.Rows[i]["IncentiveStartDate"]);
                    ObjIncentiveApprovalParent.IncentiveEndDate = Convert.ToString(IncentiveApprovalParent.Rows[i]["IncentiveEndDate"]);
                    ObjIncentiveApprovalParent.TeamID = Convert.ToString(IncentiveApprovalParent.Rows[i]["TeamID"]);
                    ObjIncentiveApprovalParent.EmpCode = Convert.ToString(IncentiveApprovalParent.Rows[i]["EmpCode"]);
                    ObjIncentiveApprovalParent.EmpName = Convert.ToString(IncentiveApprovalParent.Rows[i]["EmpName"]);
                    ObjIncentiveApprovalParent.EmpID = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["EmpID"]);
                    ObjIncentiveApprovalParent.Territoryid = Convert.ToString(IncentiveApprovalParent.Rows[i]["Territoryid"]);
                    ObjIncentiveApprovalParent.TerritoryName = Convert.ToString(IncentiveApprovalParent.Rows[i]["TerritoryName"]);
                    ObjIncentiveApprovalParent.TargetMonthQty = Convert.ToDecimal(IncentiveApprovalParent.Rows[i]["TargetMonthQty"]);

                    ObjIncentiveApprovalParent.IncentiveAmount = Convert.ToDecimal(IncentiveApprovalParent.Rows[i]["IncentiveAmount"]);

                    ObjIncentiveApprovalParent.InitialIncentiveAmount = Convert.ToDecimal(IncentiveApprovalParent.Rows[i]["InitialIncentiveAmount"]);


                    ObjIncentiveApprovalParent.TotalPending = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["TotalPending"]);
                    ObjIncentiveApprovalParent.TotalHold = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["TotalHold"]);



                    ObjIncentiveApprovalParent.MonthQty = Convert.ToDecimal(IncentiveApprovalParent.Rows[i]["MonthQty"]);
                    ObjIncentiveApprovalParent.AchPer = Convert.ToDecimal(IncentiveApprovalParent.Rows[i]["AchPer"]);
                    ObjIncentiveApprovalParent.CurrentWorkFlowCode = Convert.ToString(IncentiveApprovalParent.Rows[i]["CurrentWorkFlowCode"]);
                    ObjIncentiveApprovalParent.PreviousWorkFlowCode = Convert.ToString(IncentiveApprovalParent.Rows[i]["PreviousWorkFlowCode"]);
                    ObjIncentiveApprovalParent.Closed = Convert.ToBoolean(IncentiveApprovalParent.Rows[i]["Closed"]);
                    ObjIncentiveApprovalParent.Disabled = Convert.ToBoolean(IncentiveApprovalParent.Rows[i]["Disabled"]);
                    ObjIncentiveApprovalParent.MasterID = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["MasterID"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority1Empid = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["ApprovalAuthority1Empid"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority2Empid = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["ApprovalAuthority2Empid"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority3Empid = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["ApprovalAuthority3Empid"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority4Empid = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["ApprovalAuthority4Empid"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority1Name = Convert.ToString(IncentiveApprovalParent.Rows[i]["ApprovalAuthority1Name"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority2Name = Convert.ToString(IncentiveApprovalParent.Rows[i]["ApprovalAuthority2Name"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority3Name = Convert.ToString(IncentiveApprovalParent.Rows[i]["ApprovalAuthority3Name"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority4Name = Convert.ToString(IncentiveApprovalParent.Rows[i]["ApprovalAuthority4Name"]);
                    ObjIncentiveApprovalParent.Status = Convert.ToString(IncentiveApprovalParent.Rows[i]["Status"]);

                    ObjIncentiveApprovalParent.OverAllStatus = Convert.ToString(IncentiveApprovalParent.Rows[i]["OverAllStatus"]);

                    ObjIncentiveApprovalParent.DID = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["DID"]);
                    ObjIncentiveApprovalParent.ApprovalDID = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["ApprovalDID"]);
                    ObjIncentiveApprovalParent.ApprovalLevel = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["ApprovalLevel"]);

                    ObjIncentiveApprovalParent.FlowChanged = Convert.ToBoolean(IncentiveApprovalParent.Rows[i]["FlowChanged"]);


                    IncentiveApprovalParentList.Add(ObjIncentiveApprovalParent);
                }
                if (IncentiveApprovalProductList.Count >= 0 || IncentiveApprovalParentList.Count >= 0)
                {

                    return Ok(new { IncentiveApprovalProductList, IncentiveApprovalParentList });
                }
                else
                {
                    return Ok(new { IncentiveApprovalProductList, IncentiveApprovalParentList });
                }
                

            }
            else
            {
                return Ok(new { IncentiveApprovalProductList, IncentiveApprovalParentList });
            }
        }
        [HttpGet("GetIncentiveApprovalParentGridData/{compCode}/{TeamID}/{FiscalYearCode}/{IncentiveMonthValue}/{MasterID}/{LoginEmpID}/{LoginUserRole}")]

        public IActionResult GetIncentiveApprovalParentGridData(string compCode,string TeamID, string FiscalYearCode,string IncentiveMonthValue,int MasterID,int LoginEmpID,string LoginUserRole)
        {
            DataTable IncentiveApprovalParent = IncentiveApprovalManagement.GetIncentiveApprovalParentGridData(compCode, TeamID, FiscalYearCode, IncentiveMonthValue, MasterID, LoginEmpID, LoginUserRole, _configuration.GetConnectionString("ConnectionString").ToString());
            List<IncentiveApprovalParentModel> IncentiveApprovalParentList = new List<IncentiveApprovalParentModel>();
            if (IncentiveApprovalParent.Rows.Count > 0)
            {
                for (int i = 0; i < IncentiveApprovalParent.Rows.Count; i++)
                {
                    IncentiveApprovalParentModel ObjIncentiveApprovalParent = new IncentiveApprovalParentModel();
                    ObjIncentiveApprovalParent.Compcode = Convert.ToString(IncentiveApprovalParent.Rows[i]["Compcode"]);
                    ObjIncentiveApprovalParent.FiscalYearFrom = Convert.ToString(IncentiveApprovalParent.Rows[i]["FiscalYearFrom"]);
                    ObjIncentiveApprovalParent.FiscalYearTo = Convert.ToString(IncentiveApprovalParent.Rows[i]["FiscalYearTo"]);

                    ObjIncentiveApprovalParent.IncentiveStartDate = Convert.ToString(IncentiveApprovalParent.Rows[i]["IncentiveStartDate"]);
                    ObjIncentiveApprovalParent.IncentiveEndDate = Convert.ToString(IncentiveApprovalParent.Rows[i]["IncentiveEndDate"]);
                    ObjIncentiveApprovalParent.TeamID = Convert.ToString(IncentiveApprovalParent.Rows[i]["TeamID"]);
                    ObjIncentiveApprovalParent.EmpCode = Convert.ToString(IncentiveApprovalParent.Rows[i]["EmpCode"]);
                    ObjIncentiveApprovalParent.EmpName = Convert.ToString(IncentiveApprovalParent.Rows[i]["EmpName"]);
                    ObjIncentiveApprovalParent.EmpID = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["EmpID"]);
                    ObjIncentiveApprovalParent.Territoryid = Convert.ToString(IncentiveApprovalParent.Rows[i]["Territoryid"]);
                    ObjIncentiveApprovalParent.TerritoryName = Convert.ToString(IncentiveApprovalParent.Rows[i]["TerritoryName"]);
                    ObjIncentiveApprovalParent.TargetMonthQty = Convert.ToDecimal(IncentiveApprovalParent.Rows[i]["TargetMonthQty"]);

                    ObjIncentiveApprovalParent.IncentiveAmount = Convert.ToDecimal(IncentiveApprovalParent.Rows[i]["IncentiveAmount"]);

                    ObjIncentiveApprovalParent.InitialIncentiveAmount = Convert.ToDecimal(IncentiveApprovalParent.Rows[i]["InitialIncentiveAmount"]);

                    ObjIncentiveApprovalParent.TotalPending = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["TotalPending"]);
                    
                    ObjIncentiveApprovalParent.TotalHold = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["TotalHold"]);


                    ObjIncentiveApprovalParent.MonthQty = Convert.ToDecimal(IncentiveApprovalParent.Rows[i]["MonthQty"]);

                    ObjIncentiveApprovalParent.AchPer = Convert.ToDecimal(IncentiveApprovalParent.Rows[i]["AchPer"]);

                    ObjIncentiveApprovalParent.CurrentWorkFlowCode = Convert.ToString(IncentiveApprovalParent.Rows[i]["CurrentWorkFlowCode"]);
                    ObjIncentiveApprovalParent.PreviousWorkFlowCode = Convert.ToString(IncentiveApprovalParent.Rows[i]["PreviousWorkFlowCode"]);
                    ObjIncentiveApprovalParent.Closed = Convert.ToBoolean(IncentiveApprovalParent.Rows[i]["Closed"]);
                    ObjIncentiveApprovalParent.Disabled = Convert.ToBoolean(IncentiveApprovalParent.Rows[i]["Disabled"]);
                    ObjIncentiveApprovalParent.MasterID = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["MasterID"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority1Empid = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["ApprovalAuthority1Empid"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority2Empid = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["ApprovalAuthority2Empid"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority3Empid = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["ApprovalAuthority3Empid"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority4Empid = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["ApprovalAuthority4Empid"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority1Name = Convert.ToString(IncentiveApprovalParent.Rows[i]["ApprovalAuthority1Name"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority2Name = Convert.ToString(IncentiveApprovalParent.Rows[i]["ApprovalAuthority2Name"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority3Name = Convert.ToString(IncentiveApprovalParent.Rows[i]["ApprovalAuthority3Name"]);
                    ObjIncentiveApprovalParent.ApprovalAuthority4Name = Convert.ToString(IncentiveApprovalParent.Rows[i]["ApprovalAuthority4Name"]);
                    ObjIncentiveApprovalParent.Status = Convert.ToString(IncentiveApprovalParent.Rows[i]["Status"]);
                    ObjIncentiveApprovalParent.OverAllStatus = Convert.ToString(IncentiveApprovalParent.Rows[i]["OverAllStatus"]);


                    
                    ObjIncentiveApprovalParent.DID = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["DID"]);
                    ObjIncentiveApprovalParent.ApprovalDID = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["ApprovalDID"]);
                    ObjIncentiveApprovalParent.ApprovalLevel = Convert.ToInt32(IncentiveApprovalParent.Rows[i]["ApprovalLevel"]);

                    ObjIncentiveApprovalParent.FlowChanged = Convert.ToBoolean(IncentiveApprovalParent.Rows[i]["FlowChanged"]);


                    IncentiveApprovalParentList.Add(ObjIncentiveApprovalParent);
                }
                if (IncentiveApprovalParentList.Count > 0)

                    return Ok(IncentiveApprovalParentList);

                else
                {
                    return Ok(IncentiveApprovalParentList);


                }

            }
            else
                return Ok(IncentiveApprovalParentList);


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