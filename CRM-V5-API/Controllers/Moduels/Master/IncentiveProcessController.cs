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


        [HttpGet("GetIncentiveProcessData/{compCode}/{MonthYear}/{FiscalYearCode}/{Quarter}")]
        public IActionResult GetIncentiveProcessData(string compCode, string MonthYear, string FiscalYearCode, int Quarter)
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");





            DataSet incentiveProcessData = IncentiveProcessManagement.GetIncentiveProcessData(compCode, MonthYear, FiscalYearCode, Quarter, connectionString);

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
                        Role = row["Role"].ToString(),
                    };

                    // Populate dynamic columns
                    foreach (DataColumn column in tableGraph.Columns)
                    {
                        if (column.ColumnName != "ID" && column.ColumnName != "TeamID" && column.ColumnName != "TeamName" && column.ColumnName != "Role")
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

                return Ok(new { incentiveProcessMonthList, IncentiveProcessMonthTeamCountList, IncentiveProcessMonthTeamWiseEmployeeList});
            }
            else
            {
                return NotFound("No data found for the specified parameters.");
            }
        }


    }
}