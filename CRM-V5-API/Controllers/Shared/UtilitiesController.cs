using Azure.Core;
using CRM_V5_API.Models.Policies;
using CRM_V5_API.Models;
using CRM_V5_API.Models.Security;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using System.Data;
using CRM_V5_API.Models.DashboardAPIs;
using System.ComponentModel;

[Produces("application/json")]
[Route("api/Utilities")]
public class UtilitiesController : Controller
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<UtilitiesController> _logger;
    public UtilitiesController(IConfiguration configuration, ILogger<UtilitiesController> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }
    /// <summary>
    /// /
    /// </summary>
    /// <returns></returns>
    [HttpGet("GetLogin")]
    public IActionResult GetLogin()
    {
        var _prefix = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
        Utilities _utilities = new Utilities(_configuration);
        _prefix = Utilities.GetPrefix(_prefix);

        if (!String.IsNullOrEmpty(_prefix))
        {
            var loginDetails = _utilities.GetKeyInRedis(_prefix + "OtherData", _configuration);

            // Log the original loginDetails before deserialization
            _logger.LogInformation($"Original LoginDetails before deserialization: {loginDetails}");

            if (!String.IsNullOrEmpty(loginDetails))
            {
                try
                {
                    // Deserialize directly into a list of loginDetailsModel
                    List<loginDetailsModel> dataList = JsonConvert.DeserializeObject<List<loginDetailsModel>>(loginDetails)
                        ?? new List<loginDetailsModel>();

                    // Initialize null properties with default values
                    foreach (var item in dataList)
                    {
                        item.UICulture ??= "";
                        item.Culture ??= "";
                        // ... (repeat for other nullable properties)
                    }

                    // Log the deserialized data list
                    if (dataList != null)
                    {
                        _logger.LogInformation($"Deserialized DataList: {JsonConvert.SerializeObject(dataList)}");
                        return Ok(dataList);
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception details
                    _logger.LogError($"Error during deserialization: {ex}");
                }
            }
        }

        // Return an empty response if there are issues
        return Ok(new List<loginDetailsModel>());
    }





    [HttpGet("IsTrainingVideoExists/{FormId}")]
    public ActionResult<bool> IsTrainingVideoExists(string FormId)
    {
        try
        {
            bool TrainingVideoExists = false;
            int TotalCount = 0;

            if (!string.IsNullOrEmpty(FormId) && FormId != "null")
            {
                TotalCount = Utilities.IsTrainingVideoExists(_configuration,FormId);
                if (TotalCount > 0)
                    TrainingVideoExists = true;
            }

            return Ok(TrainingVideoExists);
        }
        catch (Exception ex)
        {
            // Log the exception or handle it as needed
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("CanInsertParameters/{FormId}")]
    public IActionResult CanInsert(string FormId)
    {
        string _res = "";
        UserPermission _userPermission = new UserPermission(_configuration);
        Utilities Utilities = new Utilities(_configuration);
        var _headertoken = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
        _res = _userPermission.CanInsert(FormId, _headertoken).ToString();

        if (!String.IsNullOrEmpty(Utilities.CheckSessionTimeOut(_headertoken)))
        {
            _res = "SessionTimeOut";
        }

        return Ok(_res);
    }


    [HttpGet("CanDeleteParameters/{FormId}")]
    public IActionResult CanDelete(string FormId)
    {
        string _res = "";
        UserPermission _userPermission = new UserPermission(_configuration);
        Utilities Utilities = new Utilities(_configuration);
        var _headertoken = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
        _res = _userPermission.CanDelete(FormId, _headertoken).ToString();

        if (!String.IsNullOrEmpty(Utilities.CheckSessionTimeOut(_headertoken)))
        {
            _res = "SessionTimeOut";
        }

        return Ok(_res);
    }

    [HttpGet("CanEditParameters/{FormId}")]
    public IActionResult CanEdit(string FormId)
    {
        string _res = "";
        UserPermission _userPermission = new UserPermission(_configuration);
        Utilities Utilities = new Utilities(_configuration);
        var _headertoken = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
        _res = _userPermission.CanEdit(FormId, _headertoken).ToString();

        if (!String.IsNullOrEmpty(Utilities.CheckSessionTimeOut(_headertoken)))
        {
            _res = "SessionTimeOut";
        }

        return Ok(_res);
    }
    [HttpGet("CanViewParameters/{FormId}")]
    public IActionResult CanView(string FormId)
    {
        string _res = "";
        UserPermission _userPermission = new UserPermission(_configuration);
        Utilities Utilities = new Utilities(_configuration);
        var _headertoken = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
        _res = _userPermission.CanView(FormId, _headertoken).ToString();

        if (!String.IsNullOrEmpty(Utilities.CheckSessionTimeOut(_headertoken)))
        {
            _res = "SessionTimeOut";
        }

        return Ok(_res);
    }

    [HttpGet("GetEmployeesDataLookup")]
    public IActionResult GetEmployeesDataLookup()
    {
        var _headertoken = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
        if (!string.IsNullOrEmpty(_headertoken))
        {
            var result = new DashboardComponent(_configuration).GetEmployeeDataForLookup();
            var response = new
            {
                Result = result,
                Message = result != null ? ConstantMessages.FETCHED_SUCCESS : ConstantMessages.FETCH_DETAIL_FAILED
            };
            return Ok(response);
        }
        else
        {
            return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
        }

    }

    [HttpGet("GetEmployeesRoles")]
    public IActionResult GetEmployeesRoles()
    {
        var _headertoken = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
        if (!string.IsNullOrEmpty(_headertoken))
        {
            var result = new DashboardComponent(_configuration).GetEmployeeRoles();
            var response = new
            {
                Result = result,
                Message = result != null ? ConstantMessages.FETCHED_SUCCESS : ConstantMessages.FETCH_DETAIL_FAILED
            };
            return Ok(response);
        }
        else
        {
            return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
        }
    }
    [HttpGet("GetFieldForceRoles")]
    public IActionResult GetFieldForceRoles()
    {
        var _headertoken = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
        if (!string.IsNullOrEmpty(_headertoken))
        {
            var data = new DashboardComponent(_configuration).GetEmployeeRoles();
            var result = data.Where(x => x.IsFieldForce).ToList();
            var response = new
            {
                Result = result,
                Message = result != null ? ConstantMessages.FETCHED_SUCCESS : ConstantMessages.FETCH_DETAIL_FAILED
            };
            return Ok(response);
        }
        else
        {
            return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
        }

    }
    [HttpGet("GetHeadOfficeRoles")]
    public IActionResult GetHeadOfficeRoles()
    {
        var _headertoken = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
        if (!string.IsNullOrEmpty(_headertoken))
        {
            var data = new DashboardComponent(_configuration).GetEmployeeRoles();
            var result = data.Where(x => x.IsHeadOffice).ToList();
            var response = new
            {
                Result = result,
                Message = result != null ? ConstantMessages.FETCHED_SUCCESS : ConstantMessages.FETCH_DETAIL_FAILED
            };
            return Ok(response);
        }
        else
        {
            return StatusCode((int)enStatusCodes.BadRequest, ConstantMessages.NOT_FOUND);
        }

    }

    private class loginDetailsModel
    {
        public string? UICulture { get; set; }
        public string? Culture { get; set; }
        public string? UserIdCode { get; set; }
        public string? UserId { get; set; }
        public string? userid { get; set; }
        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public string? CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public string? CompanyName_UserWise { get; set; }
        public string? BaseCompanyId { get; set; }
        public string EmpId { get; set; }
        public string? PGid { get; set; }
        public string? PGIDS { get; set; }
        public string? EmpName { get; set; }
        public string? Logo { get; set; }
        public string? UserRole { get; set; }
    }
}
