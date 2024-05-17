using CRM_V5_API.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CRM_V5_API.Models.ConsentForm;
using CRM_V5_API.Models;
using Org.BouncyCastle.Asn1.Pkcs;
using CRM_V5_API.Models.Project;
using CRM_V5_API.Models.Security;
using System.Web.Http.Results;
using CRM_V5_API.Models.Product;
using static CRM_V5_API.Controllers.Security.SecurityController;

namespace CRM_V5_API.Controllers.ConsentForm
{
    [Produces("application/json")]
    [Route("api/ConsentForm")]
    public class ConsentFormController : ControllerBase
    {
        public readonly IConfiguration _configuration;
        public readonly ITokenService _tokenService;
        private readonly ILogger<ConsentFormController> _logger;
        private readonly PrefixHelper _prefixHelper;

        public ConsentFormController(IConfiguration configuration, ITokenService tokenService, ILogger<ConsentFormController> logger)
        {
            _configuration = configuration;
            _tokenService = tokenService;
            _logger = logger;
            _prefixHelper = new PrefixHelper(_configuration);
        }
        #region MobileAPIs
        [HttpGet("PendingConsentForm")]
        [Service.Authorize]
        public IActionResult PendingConsentForm()
        {
            ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
            var user = _tokenService.GetUserData();
            int empId = user.EmployeeId;
            var consentData = cfc.GetConsentForm(empId);
            if (consentData != null)
            {
                return Ok(consentData);
            }
            else
            {
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
            }
        }


        [HttpPost("InsertConsentForm")]
        [Service.Authorize]
        public IActionResult InsertConsentForm([FromBody] CRM_V5_API.Models.ConsentForm.ConsentForm consentForm, int consentFormType)
        {
            ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
            ProjectComponent projectComponent = new ProjectComponent(_configuration);
            string message = string.Empty;
            var _user = _tokenService.GetUserData();
            var EmpId = _user.EmployeeId;
            var EmpRole = _user.UserRole;
            var projectStatus = projectComponent.GetProjectStatusIdByRole(EmpRole);

            var ConsentData = cfc.InsertConsentForm(consentForm, consentFormType, EmpId, EmpRole, projectStatus);
            if (ConsentData != null)
            {
                return Ok(new
                {
                    das = ConsentData,
                    successMessage = ConstantMessages.CREATE_DAS_CONSENT_SUCCESS
                });
            }
            else
            {
                return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
            }
        }

        [HttpGet("GetConsentFormPolicy")]
        [Service.Authorize]
        public IActionResult GetConsentFormPolicy(int type)
        {
            ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
            if (type == (int)enConsent.refused)
            {
                var RecConsentData = cfc.GetRefusedConsentPolicy(type);
                return Ok(RecConsentData);
            }
            else if (type == (int)enConsent.recieved)
            {
                var RecConsentData = cfc.GetReceivedConsentPolicy(type);
                return Ok(RecConsentData);
            }
            return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);

        }

        [HttpGet("GetRoleForApp")]
        [Service.Authorize]
        public IActionResult GetRoleForApp()
        {
            ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
            var user = _tokenService.GetUserData();
            var role = user.UserRole;
            var roles = cfc.GetAllRolesForApp(role);
            return Ok(roles);
        }


        [HttpGet("GetRoleWiseEmpName")]
        [Service.Authorize]
        public IActionResult GetRoleWiseEmpName(string role)
        {
            ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
            var fellowData = cfc.GetFelloData(role);
            return Ok(fellowData);

        }

        #endregion


        #region WebAPIs
        [HttpGet("GetRoles")]
        public IActionResult GetRoles()
        {
            try
            {
                ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
                if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
                {
                    var roles = cfc.GetAllRoles();
                    if (roles != null)
                    {
                        return Ok(roles);
                    }
                    else
                    {
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                    }
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.CLIENTIP_FETCH_DETAIL_FAILED);
                }

            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpGet("GetConsentType")]
        public IActionResult GetConsentType()
        {
            try
            {
                ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
                if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
                {
                    var ConsentType = cfc.GetConsentType();
                    if (ConsentType != null)
                    {
                        return Ok(ConsentType);
                    }
                    else
                    {
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                    }
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.CLIENTIP_FETCH_DETAIL_FAILED);
                }
            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        [HttpGet("GetEmployeeData")]
        public IActionResult GetEmployeeData(enRecordconsent consent, enRoles ntype)
        {
            try
            {
                ConsentFormComponent cfc = new ConsentFormComponent(_configuration);
                if (!string.IsNullOrEmpty(_prefixHelper.GetPrefixFromRequest(HttpContext)))
                {
                    var employeeData = cfc.GetData(consent, (int)ntype);
                    if (employeeData != null)
                    {
                        return Ok(employeeData);
                    }
                    else
                    {
                        return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.NOT_FOUND);
                    }
                }
                else
                {
                    return StatusCode((int)enStatusCodes.NotFound, ConstantMessages.CLIENTIP_FETCH_DETAIL_FAILED);
                }

            }
            catch (Exception)
            {
                return StatusCode((int)enStatusCodes.InternalServerError, ConstantMessages.GENERIC_ERROR);
            }
        }

        #endregion
    }
}
