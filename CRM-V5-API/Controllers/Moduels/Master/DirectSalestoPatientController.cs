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
using static CRM_V5_API.Models.Modules.Master.DirectSalestoPatientManagement;
using Google.Apis.Util;
using System.Drawing;
using OfficeOpenXml;
using CRM_V5_API.Models.Modules;

namespace CRM_V5_API.Controllers.Moduels.Master
{
    [Produces("application/json")]
    [Route("api/DirectSalestoPatient")]
    public class DirectSalestoPatientController : Controller
    {

        public readonly IConfiguration _configuration;

        public DirectSalestoPatientController(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        [HttpGet("GetTeams/{companyId}/{selectedEmployee}/{Type}/{LoginEmpID?}/{LoginUserRole?}")]
        public IActionResult GetTeams(string companyId, string selectedEmployee, int Type, int LoginEmpID = 0, string LoginUserRole = "")
        {

            DataTable Teams = DirectSalestoPatientManagement.GetTeams(companyId, selectedEmployee, Type, LoginEmpID, LoginUserRole, _configuration.GetConnectionString("ConnectionString").ToString());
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

    }
}
