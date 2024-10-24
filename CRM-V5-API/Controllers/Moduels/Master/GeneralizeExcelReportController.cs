using CRM_V5_API.Models.Modules;
using CRM_V5_API.Models.Modules.Master;
using Microsoft.AspNetCore.Mvc;
using static CRM_V5_API.Models.Modules.Master.TerritoryManagementComponent;
using System.Data;
using static CRM_V5_API.Models.Modules.Setup.TeamComponent;
using System.Reflection;
using CRM_V5_API.Models.Modules.Setup;
using System.Security.Cryptography;
using static CRM_V5_API.Models.Modules.Master.DistrictManagement;
using CRM_V5_API.Service;
using CRM_V5_API.Models;
using MimeKit.Tnef;
using System.Net;
using System.ComponentModel.Design;
using System.Text.Json.Nodes;
using System.Drawing;
using OfficeOpenXml;
using System.Net.Http.Headers;
using CRM_V5_API.Controllers.Modules.Master;

namespace CRM_V5_API.Controllers.Moduels.Master
{
    [Produces("application/json")]
    [Route("api/GeneralizeExcelReportComponent")]

    public class GeneralizeExcelReportController : Controller
    {
        public readonly IConfiguration _configuration;

        public GeneralizeExcelReportController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

    }
}
