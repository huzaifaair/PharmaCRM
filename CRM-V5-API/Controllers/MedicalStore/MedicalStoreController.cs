using CRM_V5_API.Models.MedicalStore;
using CRM_V5_API.Models.Modules.Setup;
using CRM_V5_API.Models.Product;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CRM_V5_API.Models;
using CRM_V5_API.Models.Security;
using CRM_V5_API.Controllers.DAS;
using CRM_V5_API.Models.AcknowledgementDoctorRefusal;

namespace CRM_V5_API.Controllers.MedicalStore
{
    [Produces("application/json")]
    [Route("api/MedicalStoreManagement")]
    public class MedicalStoreController : ControllerBase
    {
        public readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;
        private readonly ILogger<MedicalStoreController> _logger;
        private readonly PrefixHelper _prefixHelper;



        public MedicalStoreController(IConfiguration configuration, ITokenService tokenService, ILogger<MedicalStoreController> logger)
        {
            _configuration = configuration;
            _tokenService = tokenService;
            _logger = logger;
            _prefixHelper = new PrefixHelper(_configuration);
        }

        #region MobileAPIs    


        [HttpGet("GetMedicalStoreForApp")]
        [Service.Authorize]
        public IActionResult GetMedicalStoreForApp(string brickId, string cityId)
        {
            _logger.LogInformation("In GetMedicalStore For App ");
            MedicalStoreComponent ms = new MedicalStoreComponent(_configuration);

            var medicalStoreList = ms.GetMedicalStoreList(brickId,cityId);
            if (medicalStoreList != null)
                return Ok(medicalStoreList);
            else
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
        }

        [HttpGet("GetCustomerDetailsForApp")]
        [Service.Authorize]
        public IActionResult GetCustomerDetailsForApp(string CustomerCode = "")
        {
            _logger.LogInformation("In GetCustomerDetails For App ");
            MedicalStoreComponent MSC = new MedicalStoreComponent(_configuration);
            var teamlist = MSC.GetCustomerDetailsForApp(CustomerCode);
            if (teamlist != null)
            {
                return Ok(teamlist);
            }
            else
            {
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
            }
        }

        [HttpGet("GetDoctorDetailForApp")]
        [Service.Authorize]
        public IActionResult GetDoctorDetailForApp(string DoctorCode = "", int territoryId = 0)
        {
            _logger.LogInformation("In GetDoctorDetailForApp");
            MedicalStoreComponent MSC = new MedicalStoreComponent(_configuration);
            var teamlist = MSC.GetDoctorDetailForDasApp(DoctorCode, territoryId);
            if (teamlist != null)
            {
                return Ok(teamlist);
            }
            else
            {
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
            }
        }


        [HttpGet("GetCustomers")]
        [Service.Authorize]
        public IActionResult GetCustomers([FromQuery] decimal latitude, [FromQuery] decimal longitude)
        {
            _logger.LogInformation("In GetCustomers For App ");
            MedicalStoreComponent MSC = new MedicalStoreComponent(_configuration);
            var teamlist = MSC.GetCustomersForApp(latitude, longitude);
            if (teamlist != null)
            {
                return Ok(teamlist);
            }
            else
            {
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
            }
        }



        #endregion 

        #region WebAPIs      

        [HttpGet("GetMedicalStore")]
        public IActionResult GetMedicalStore()
        {
            _logger.LogInformation("In GetMedicalStore For WEB ");
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                MedicalStoreComponent ms = new MedicalStoreComponent(_configuration);

                var MedicalStoreData = ms.GetMedicalStoreList();
                if (MedicalStoreData != null)
                    return Ok(MedicalStoreData);
                else
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
            }
        }


        [HttpGet("GetDoctorDetailForWeb")]
        public IActionResult GetDoctorDetailForWeb()
        {

            _logger.LogInformation("In GetDoctorDetailForApp");
            MedicalStoreComponent MSC = new MedicalStoreComponent(_configuration);
            var teamlist = MSC.GetDoctorDetailForDasApp();
            if (teamlist != null)
            {
                return Ok(teamlist);
            }
            else
            {
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
            }
        }


        [HttpGet("GetCustomerDetails")]
        public IActionResult c(int territoryId = 0)
        {
            _logger.LogInformation("In GetCustomerDetails For Web ");
            MedicalStoreComponent MSC = new MedicalStoreComponent(_configuration);
            var teamlist = MSC.GetDoctorDetailForDasApp("",territoryId);
            if (teamlist != null)
            {
                return Ok(teamlist);
            }
            else
            {
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
            }
        }

        #endregion

        #region Chemist/Medical_Store Change Web

        [HttpPost("GetChemistShareListingDAS")]
        public async Task<IActionResult> GetChemistShareListingDAS([FromBody] DASChemistListRequest request)
        {
            _logger.LogInformation("In GetChemistShareListingDAS For WEB ");
            TeamComponent tc = new TeamComponent(_configuration);
            Utilities utilities = new Utilities(_configuration);
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string Prefix = Utilities.GetPrefix(clientIP);
                string EntUser = utilities.GetUserid(Prefix);
                string EntUserEmpID = utilities.GetEmployeeId(HttpContext, EntUser);
                var teamlist = tc.GetTeamsByEmpId(EntUserEmpID);
                string concatenatedTeamIDs = string.Join(",", teamlist.Select(team => team.TeamId.ToString()));
                var MedicalStoreData = await new MedicalStoreComponent(_configuration, _logger).GetDASChemistList(request, concatenatedTeamIDs);
                if (MedicalStoreData != null) { 
                    _logger.LogInformation("Ended GetChemistShareListingDAS For WEB :" + ConstantMessages.FOUND_RECORD);
                     return Ok(MedicalStoreData);
                }
                else
                    _logger.LogInformation("Ended GetChemistShareListingDAS For WEB :" + ConstantMessages.NO_RECORD);
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD);
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
            }
        }

        [HttpGet("GetChemistShareWithDASId")]
        public async Task<IActionResult> GetChemistShareWithDASId(int DasId)
        {
            _logger.LogInformation("In GetChemistShareWithDASId For WEB ");
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var MedicalStoreData = await new MedicalStoreComponent(_configuration, _logger).GetDASChemistListDetailsWithDasId(DasId);
                if (MedicalStoreData != null)
                {
                    _logger.LogInformation("Ended GetChemistShareWithDASId For WEB :" + ConstantMessages.FOUND_RECORD);
                    return Ok(MedicalStoreData);
                }
                else
                    _logger.LogInformation("Ended GetChemistShareWithDASId For WEB :" + ConstantMessages.NO_RECORD);
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD);
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
            }
        }

        [HttpPost("AddChemistShare")]
        public async Task<IActionResult> AddChemistShare([FromBody] ProjChemistHistoryRequest request)
        {
            _logger.LogInformation("In AddChemistShare For WEB ");
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var MedicalStoreData = await new MedicalStoreComponent(_configuration, _logger).AddChemist(request);
                if (MedicalStoreData != null)
                {
                    _logger.LogInformation("Ended AddChemistShare For WEB :" + ConstantMessages.FOUND_RECORD);
                    return Ok(MedicalStoreData);
                }
                else
                    _logger.LogInformation("Ended AddChemistShare For WEB :" + ConstantMessages.NO_RECORD);
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD);
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
            }
        }

        [HttpPost("UpdateChemistShare")]
        public async Task<IActionResult> UpdateChemistShare([FromBody]DASChemistListWithDASIdRequest request)
        {
            _logger.LogInformation("In UpdateChemistShare For WEB ");
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var MedicalStoreData = await new MedicalStoreComponent(_configuration, _logger).UpdateChemist(request);
                if (MedicalStoreData != null)
                {
                    _logger.LogInformation("Ended UpdateChemistShare For WEB :" + ConstantMessages.FOUND_RECORD);
                    return Ok(MedicalStoreData);
                }
                else
                    _logger.LogInformation("Ended UpdateChemistShare For WEB :" + ConstantMessages.NO_RECORD);
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD);
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
            }
        }
        [HttpPost("DeleteChemistShare")]
        public async Task<IActionResult> DeleteChemistShare([FromBody] DASChemistListDeleteRequest request)
        {
            _logger.LogInformation("In DeleteChemistShare For WEB ");
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var MedicalStoreData = await new MedicalStoreComponent(_configuration, _logger).DeleteChemist(request);
                if (MedicalStoreData != null)
                {
                    _logger.LogInformation("Ended DeleteChemistShare For WEB :" + ConstantMessages.FOUND_RECORD);
                    return Ok(MedicalStoreData);
                }
                else
                    _logger.LogInformation("Ended DeleteChemistShare For WEB :" + ConstantMessages.NO_RECORD);
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD);
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
            }
        }

        [HttpGet("GetCityLookup")]
        public async Task<IActionResult> GetCityLookup()
        {
            _logger.LogInformation("In GetCityLookup For WEB ");
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var Lookup = await new MedicalStoreComponent(_configuration, _logger).GetCityListing();
                if (Lookup != null)
                {
                    _logger.LogInformation("Ended GetCityLookup For WEB :" + ConstantMessages.FOUND_RECORD);
                    return Ok(Lookup);
                }
                else
                    _logger.LogInformation("Ended GetCityLookup For WEB :" + ConstantMessages.NO_RECORD);
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD);
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
            }
        }

        [HttpGet("GetChemistLookup")]
        public async Task<IActionResult> GetChemistLookup(int CityId)
        {
            _logger.LogInformation("In GetCityLookup For WEB ");
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var Lookup = await new MedicalStoreComponent(_configuration, _logger).GetChemistListing(CityId);
                if (Lookup != null)
                {
                    _logger.LogInformation("Ended GetCityLookup For WEB :" + ConstantMessages.FOUND_RECORD);
                    return Ok(Lookup);
                }
                else
                    _logger.LogInformation("Ended GetCityLookup For WEB :" + ConstantMessages.NO_RECORD);
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD);
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
            }
        }

        [HttpGet("CanUpdateChemistDetails")]
        public async Task<IActionResult> CanUpdateChemistDetails()
        {
            string prefix = string.Empty;
            LoginComponent ERPLoginComp = new LoginComponent(_configuration);
            _logger.LogInformation("In CanUpdateChemistDetails For WEB ");
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

                Utilities utilities = new Utilities(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());
                string UserRole = utilities.GetUserRole(prefix);
                var Lookup = new MedicalStoreComponent(_configuration, _logger).IsAllowedModifyChemist(UserRole);
                if (Lookup != null)
                {
                    _logger.LogInformation("Ended CanUpdateChemistDetails For WEB :" + ConstantMessages.FOUND_RECORD);
                    return Ok(Lookup);
                }
                else
                    _logger.LogInformation("Ended CanUpdateChemistDetails For WEB :" + ConstantMessages.NO_RECORD);
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD);
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
            }
        }

        [HttpGet("GetMedicalByTerritoryListing")]
        public async Task<IActionResult> GetMedicalByTerritoryListing(int TerritoryId)
        {
            _logger.LogInformation("In GetMedicalByTerritoryListing For WEB ");
            if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
            {
                var Lookup = await new MedicalStoreComponent(_configuration, _logger).GetMedicalByTerritoryListing(TerritoryId);
                if (Lookup != null)
                {
                    _logger.LogInformation("Ended GetMedicalByTerritoryListing For WEB :" + ConstantMessages.FOUND_RECORD);
                    return Ok(Lookup);
                }
                else
                    _logger.LogInformation("Ended GetMedicalByTerritoryListing For WEB :" + ConstantMessages.NO_RECORD);
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NO_RECORD);
            }
            else
            {
                return StatusCode((int)enStatusCodes.Unauthorized, ConstantMessages.INVALID_TOKEN);
            }
        }

        #endregion


    }
}
