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

    }
}