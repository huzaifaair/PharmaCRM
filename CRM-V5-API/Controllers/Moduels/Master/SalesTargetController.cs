using CRM_V5_API.Models.Modules;
using CRM_V5_API.Models.Modules.Master;
using Microsoft.AspNetCore.Mvc;
using static CRM_V5_API.Models.Modules.Master.SalesTargetComponent;
using System.Data;
using System.Reflection;
using CRM_V5_API.Models.Modules.Setup;
using System.Security.Cryptography;
using CRM_V5_API.Service;

namespace CRM_V5_API.Controllers.Modules.Master
{
    [Produces("application/json")]
    [Route("api/SalesTarget")]
    public class SalesTargetController : Controller
    {
        public readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;
        public SalesTargetController(IConfiguration configuration, ITokenService tokenService)
        {
            _configuration = configuration;
            _tokenService = tokenService;
        }




    }
}
