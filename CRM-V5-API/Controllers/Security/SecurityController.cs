//using CRM_V5_API.Models.Security;
using CRM_V5_API.Models.Security;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Net.Http.Headers;
using Newtonsoft.Json;
using Prometheus;
using SoftronicServices;
using StackExchange.Redis;
using System;
using System.Data;
using System.Dynamic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using static CRM_V5_API.Controllers.Security.SecurityController;
using System.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using CRM_V5_API.Service;
using CRM_V5_API.Models;
using System.Security.Claims;
using CRM_V5_API.Claims;
using CRM_V5_API.ExceptionHandler;
using CRM_V5_API.Models.ConsentForm;
using CRM_V5_API.Models.Policies;
using CRM_V5_API.Models.Project;


namespace CRM_V5_API.Controllers.Security
{
    [Produces("application/json")]
    [Route("api/Security")]

    public class SecurityController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly ValidateAntiForgeryTokenFilter _validateAntiForgeryTokenFilter;

        private readonly IAntiforgery _antiforgery;

        //private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenService _tokenService;
        public SecurityController(IConfiguration configuration, ValidateAntiForgeryTokenFilter validateAntiForgeryTokenFilter,
            IAntiforgery antiforgery, ITokenService tokenService)
        {
            _configuration = configuration;
            _validateAntiForgeryTokenFilter = validateAntiForgeryTokenFilter;
            _antiforgery = antiforgery;
            _tokenService = tokenService;
         


        }
        [HttpGet("ValidateBaseUrl")]
        public IActionResult ValidateBaseUrl()
        {
            return Ok(new { result = "Base Url Match SuccessFully" });
        }

        [HttpGet("CheckPasswordChange")]
        public bool CheckPasswordChange(string userId, Utilities utilities)
        {
            bool passwordChange = false;

            try
            {
                utilities.SetKeyInRedis(userId + "ChangePassword", "Y");
                passwordChange = true;
            }
            catch (Exception ex)
            {
                // Handle the exception as needed
                passwordChange = false;
            }

            return passwordChange;
        }




        [HttpGet("RemoveKeyInRedis")]
        public bool RemoveKeyInRedis([FromServices] Utilities utilities)
        {
            bool removeKey = false;

            try
            {
                var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                LoginComponent logcomp = new LoginComponent(_configuration);
                if (logcomp.GetLogOut(clientIP) == "Successful")
                {
                    removeKey = true;
                }
                else
                {
                    removeKey = false;
                }
            }
            catch (Exception ex)
            {
                // Handle the exception as needed
                removeKey = false;
            }

            return removeKey;
        }

        [HttpGet("RemoveFormRightInRedis")]
        public async Task<string> RemoveFormRightInRedis(string _UserId)
        {
            Utilities Utilities = new Utilities(_configuration);
            try
            {
                string[] values = _UserId.Split(',');

                for (int i = 0; i < values.Length; i++)
                {
                    // Trim and convert to lowercase
                    string trimmedUserId = values[i].Trim().ToLower();

                    // Check if removal was successful
                    if (Utilities.RemoveAllKeyInRedis(trimmedUserId, _configuration))
                    {
                        string check = "True";
                    }
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

            return "Successful";
        }

        [HttpGet("SaveFormRightInRedis")]
        async public Task<string> SaveFormRightInRedis(string _ApplicationCode, string _UserId, string _CCode, string _Culture)
        {
            try
            {
                _UserId = _UserId.ToLower();
                if (!String.IsNullOrEmpty(_CCode))
                {
                    _CCode = Convert.ToInt32(_CCode).ToString();
                }
                Utilities utilities = new Utilities(_configuration);
                LoginComponent logComp = new LoginComponent(_configuration);
                DataTable dtMenu = logComp.GetMenuData(_ApplicationCode, _UserId, _CCode, _Culture, _configuration);
                DataTable dtSubMenu = new DataTable();
                _CCode = Convert.ToInt32(_CCode).ToString();
                int _totalChunksMenu = 0;

                if (dtMenu != null && dtMenu.Rows.Count > 0)
                {
                    if (utilities.RemoveAllKeyInRedis(_UserId + _ApplicationCode + _CCode, _configuration))
                    {
                        string _Check = "True";
                    }

                    var totalRows = dtMenu.Rows.Count;
                    int _reminder = totalRows % 100;
                    totalRows = totalRows - (totalRows % 100);

                    if (totalRows > 100)
                    {
                        int halfway = totalRows / 100;
                        int _skip = 0;
                        var _GenerateMenu = dtMenu;

                        for (int i = 1; i <= halfway; i++)
                        {
                            if (i == 1)
                            {
                                _GenerateMenu = dtMenu.AsEnumerable().Take(100).CopyToDataTable();
                            }
                            else
                            {
                                _GenerateMenu = dtMenu.AsEnumerable().Skip(_skip).Take(100).CopyToDataTable();
                            }

                            dtSubMenu = (DataTable)_GenerateMenu;
                            int a = dtSubMenu.Rows.Count;
                            string JSONresultGenerateMenu = JsonConvert.SerializeObject((DataTable)_GenerateMenu);

                            await utilities.SetUserRightsInRedis("GenerateMenu", JSONresultGenerateMenu, _UserId + _ApplicationCode + _CCode + i.ToString());

                            _skip = _skip + 100;

                            if (_reminder != 0)
                            {
                                if (_skip == totalRows)
                                {
                                    i = i + 1;
                                    _GenerateMenu = dtMenu.AsEnumerable().Skip(_skip).Take(_reminder).CopyToDataTable();
                                    JSONresultGenerateMenu = JsonConvert.SerializeObject((DataTable)_GenerateMenu);

                                    await utilities.SetUserRightsInRedis("GenerateMenu", JSONresultGenerateMenu, _UserId + _ApplicationCode + _CCode + (i).ToString());
                                }
                            }

                            _totalChunksMenu = i;
                        }

                        await utilities.SetUserRightsInRedis("GenerateMenuTotalChunks", _totalChunksMenu.ToString(), _UserId + _ApplicationCode + _CCode);
                    }
                    else
                    {
                        string JSONresultGenerateMenu = JsonConvert.SerializeObject(dtMenu);
                        await utilities.SetUserRightsInRedis("GenerateMenu", JSONresultGenerateMenu, _UserId + _ApplicationCode + _CCode + "1");
                        await utilities.SetUserRightsInRedis("GenerateMenuTotalChunks", "1", _UserId + _ApplicationCode + _CCode);
                    }
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return "Successful";
        }

        [HttpGet("SaveFormRightUsingRoleInRedis")]
        public async Task<string> SaveFormRightUsingRoleInRedis(string _UserId)
        {
            try
            {
                string _ApplicationCode = String.Empty;
                string _CCode = String.Empty;
                string _Culture = String.Empty;

                Utilities utilities = new Utilities(_configuration);
                LoginComponent logComp = new LoginComponent(_configuration);
                DataTable dtMenu = logComp.GetMenuData(_ApplicationCode, _UserId, _CCode, _Culture, _configuration);
                DataTable dtSubMenu = new DataTable();
                _CCode = Convert.ToInt32(_CCode).ToString();
                int _totalChunksMenu = 0;

                if (dtMenu != null && dtMenu.Rows.Count > 0)
                {
                    if (utilities.RemoveAllKeyInRedis(_UserId + _ApplicationCode + _CCode, _configuration))
                    {
                        string _Check = "True";
                    }
                    var totalRows = dtMenu.Rows.Count;
                    int _reminder = totalRows % 100;
                    totalRows = totalRows - (totalRows % 100);

                    if (totalRows > 100)
                    {
                        int halfway = totalRows / 100;
                        int _skip = 0;
                        var _GenerateMenu = dtMenu;

                        for (int i = 1; i <= halfway; i++)
                        {
                            if (i == 1)
                            {
                                _GenerateMenu = dtMenu.AsEnumerable().Take(100).CopyToDataTable();
                            }
                            else
                            {
                                _GenerateMenu = dtMenu.AsEnumerable().Skip(_skip).Take(100).CopyToDataTable();
                            }

                            dtSubMenu = (DataTable)_GenerateMenu;
                            int a = dtSubMenu.Rows.Count;
                            string JSONresultGenerateMenu = JsonConvert.SerializeObject((DataTable)_GenerateMenu);
                            await utilities.SetUserRightsInRedis("GenerateMenu", JSONresultGenerateMenu, _UserId + _ApplicationCode + _CCode + i.ToString());

                            _skip = _skip + 100;

                            if (_reminder != 0)
                            {
                                if (_skip == totalRows)
                                {
                                    i = i + 1;
                                    _GenerateMenu = dtMenu.AsEnumerable().Skip(_skip).Take(_reminder).CopyToDataTable();
                                    JSONresultGenerateMenu = JsonConvert.SerializeObject((DataTable)_GenerateMenu);
                                    await utilities.SetUserRightsInRedis("GenerateMenu", JSONresultGenerateMenu, _UserId + _ApplicationCode + _CCode + (i).ToString());
                                }
                            }

                            _totalChunksMenu = i;
                        }
                        await utilities.SetUserRightsInRedis("GenerateMenuTotalChunks", _totalChunksMenu.ToString(), _UserId + _ApplicationCode + _CCode);
                    }
                    else
                    {
                        string JSONresultGenerateMenu = JsonConvert.SerializeObject(dtMenu);
                        await utilities.SetUserRightsInRedis("GenerateMenu", JSONresultGenerateMenu, _UserId + _ApplicationCode + _CCode + "1");
                        await utilities.SetUserRightsInRedis("GenerateMenuTotalChunks", "1", _UserId + _ApplicationCode + _CCode);
                    }
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return "Successful";
        }






        [HttpGet("GetLogin")]
        public async Task<string> GetLogin()
        {
            string redirectLink = string.Empty;
            string prefix = string.Empty;
            Utilities utilities = new Utilities(_configuration);

            try
            {

                // var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                var clientIP = HttpContext.Connection.RemoteIpAddress?.ToString(); //Added this because the above approach in unreliable

                // var clientIP = "10.10.20.30";
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());

                if (!string.IsNullOrEmpty(prefix))
                {
                    others otherProperty = new others();
                    string loginDetail = utilities.GetKeyInRedis(prefix + "DecryptLoginDetail", _configuration);

                    if (!string.IsNullOrEmpty(loginDetail) && loginDetail.Length > 0)
                    {
                        DataTable dtloginDetail = JsonConvert.DeserializeObject<DataTable>(loginDetail);

                        if (dtloginDetail != null && dtloginDetail.Rows.Count != 0)
                        {
                            DataRow drloginDetail = dtloginDetail.Rows[0];

                            if (!string.IsNullOrEmpty(drloginDetail["CompanyId"].ToString()) &&
                                !string.IsNullOrEmpty(drloginDetail["CompanyName"].ToString()) &&
                                !string.IsNullOrEmpty(drloginDetail["Application"].ToString()) &&
                                !string.IsNullOrEmpty(drloginDetail["Password"].ToString()) &&
                                !string.IsNullOrEmpty(drloginDetail["UserId"].ToString()) &&
                                !string.IsNullOrEmpty(drloginDetail["UserIdCode"].ToString()))
                            {
                                if (!string.IsNullOrEmpty(drloginDetail["Culture"].ToString()))
                                {
                                    otherProperty.UserSelectedCulture = drloginDetail["Culture"].ToString();
                                }
                                else
                                {
                                    otherProperty.UserSelectedCulture = "en-GB";
                                }

                                redirectLink = ERPLoginComp.CheckAuthentication(
                                    drloginDetail["UserId"].ToString(),
                                    drloginDetail["UserIdCode"].ToString(),
                                    drloginDetail["Password"].ToString(),
                                    drloginDetail["CompanyId"].ToString(),
                                    drloginDetail["CompanyName"].ToString(),
                                    drloginDetail["Application"].ToString(),
                                    otherProperty.UserSelectedCulture,
                                    prefix
                                );
                            }

                            if (!string.IsNullOrEmpty(await utilities.GetKeyInRedisAsync(prefix + "qsSession")) &&
                                await utilities.GetKeyInRedisAsync(prefix + "qsSession") == "SessionExpiry")
                            {
                                redirectLink = "ErrorPage.aspx?qsSession=SessionExpiry";
                            }
                            else if (!string.IsNullOrEmpty(await utilities.GetKeyInRedisAsync(prefix + "qsAccess")) &&
                                await utilities.GetKeyInRedisAsync(prefix + "qsAccess") == "Denied")
                            {
                                redirectLink = "MainPage.aspx?qsAccess=Denied";
                            }
                            else if (!string.IsNullOrEmpty(await utilities.GetKeyInRedisAsync(prefix + "qsLogout")) &&
                                await utilities.GetKeyInRedisAsync(prefix + "qsLogout") == "true")
                            {
                                redirectLink = "ErrorPage.aspx?qsLogout=true";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string exMsg = ex.Message;
            }
            ///
            utilities.SetSessionTimeOut(prefix);
            return redirectLink;
        }


        //[HttpGet("GetERPLogin")]
        //public async Task<string> GetERPLogin(string _CompanyId, string _CompanyName, string _UserId, string _password, string _culture, string WebERP, string _KeepMeSigin)
        //{
        //    ///_CompanyId = "1";
        //    if (_CompanyId == "0")
        //        return "";
        //    Utilities utilities = new Utilities(_configuration);
        //    ERPLogin erpLogin = new ERPLogin();
        //    _UserId = _UserId.ToLower();

        //    try
        //    {
        //        var _clientIP = 10.10.0.99;



        //        var _clientIP = this.Request.Headers["login"].FirstOrDefault();
        //        string CompetitorAllowed = "Yes";
        //        SecurityUserData SecurityUsrDat = new SecurityUserData();
        //        LoginComponent ERPLoginComp = new LoginComponent(_configuration);
        //        string prefix = String.Empty;

        //        if (WebERP != "No")
        //        {
        //            ERPLoginComp.InsertUniqueId(_UserId, _clientIP.ToString());
        //            prefix = ERPLoginComp.GetPrefix(_clientIP.ToString());
        //        }
        //        else
        //        {
        //            prefix = ERPLoginComp.GetPrefix(_clientIP.ToString());
        //            await utilities.SetKeyInRedisAsync("IsLogin", "true", prefix, _KeepMeSigin);
        //        }

        //        SecurityUsrDat = ERPLoginComp.GetSecurityUserData(_UserId);

        //        erpLogin.CompID = SoftronicCrypto.Encrypt(_CompanyId, Constant.passPhrase, Constant.saltValue);
        //        erpLogin.password = SoftronicCrypto.Encrypt(_password, _password, _UserId.ToLower());
        //        erpLogin.CompName = SoftronicCrypto.Encrypt(_CompanyName, Constant.passPhrase, Constant.saltValue);
        //        erpLogin.USERIDCODE = SoftronicCrypto.Encrypt(SecurityUsrDat.UserIdCode, Constant.passPhrase, Constant.saltValue);
        //        erpLogin.USERID = SoftronicCrypto.Encrypt(SecurityUsrDat.DECUserId.ToLower(), Constant.passPhrase, Constant.saltValue);
        //        erpLogin.CompetitorAllowed = CompetitorAllowed;
        //        erpLogin.UserCulture = SoftronicCrypto.Encrypt(_culture, Constant.passPhrase, Constant.saltValue);
        //        erpLogin.FormUri = "ERPMain.aspx";

        //        erpLogin.App = SoftronicCrypto.Encrypt("true", Constant.passPhrase, Constant.saltValue);

        //        DataTable dtLogin = new DataTable();
        //        dtLogin.Columns.Add("CompanyId", typeof(string));
        //        dtLogin.Columns.Add("CompanyName", typeof(string));
        //        dtLogin.Columns.Add("Password", typeof(string));
        //        dtLogin.Columns.Add("UserIdCode", typeof(string));
        //        dtLogin.Columns.Add("UserId", typeof(string));
        //        dtLogin.Columns.Add("CompetitorAllowed", typeof(string));
        //        dtLogin.Columns.Add("Culture", typeof(string));
        //        dtLogin.Columns.Add("WebErp", typeof(string));
        //        dtLogin.Columns.Add("Application", typeof(string));

        //        dtLogin.Rows.Add(erpLogin.CompID, erpLogin.CompName, erpLogin.password, erpLogin.USERIDCODE, erpLogin.USERID.Trim(), erpLogin.CompetitorAllowed, erpLogin.UserCulture, WebERP, erpLogin.App);

        //        string JSONresult;
        //        JSONresult = JsonConvert.SerializeObject(dtLogin);
        //        await utilities.SetKeyInRedisAsync("LoginDetail", JSONresult, prefix, _KeepMeSigin);

        //        dtLogin.Rows.RemoveAt(0);

        //        dtLogin.Rows.Add(Convert.ToInt32(_CompanyId).ToString(), _CompanyName, _password, SecurityUsrDat.UserIdCode, _UserId.Trim(), CompetitorAllowed, _culture, WebERP, "true");
        //        JSONresult = JsonConvert.SerializeObject(dtLogin);
        //        await utilities.SetKeyInRedisAsync("DecryptLoginDetail", JSONresult, prefix, _KeepMeSigin);

        //        if (!String.IsNullOrEmpty(_KeepMeSigin))
        //        {
        //            if (_KeepMeSigin.ToLower() == "true")
        //            {
        //                await utilities.SetKeyInRedisAsync("KeepMeSignin", "true", prefix, _KeepMeSigin);
        //            }
        //        }

        //        utilities.SetKeyInRedis(_UserId + "ChangePassword", "N");
        //        await utilities.SetSessionTimeOutAsync(prefix, _KeepMeSigin);

        //        // Increment the counter for each request to CheckPasswordChange
        //        //  _LoginCounter.Inc();

        //    }
        //    catch (Exception ex)
        //    {
        //        string msg = ex.Message;
        //    }
        //    return erpLogin.FormUri;
        //}
        [HttpGet("GetERPLogin")]
        public async Task<string> GetERPLogin(string _CompanyId, string _CompanyName, string _UserId, string _password, string _culture, string WebERP, string _KeepMeSigin)
        {
            if (_CompanyId == "0")
                return "";

            Utilities utilities = new Utilities(_configuration);
            ERPLogin erpLogin = new ERPLogin();
            _UserId = _UserId.ToLower();

            try
            {
                // Hardcoded client IP for testing purposes
                var _clientIP = "10.10.0.99";

                // Commented out dynamic IP retrieval for testing
                // var _clientIP = this.Request.Headers["login"].FirstOrDefault();

                string CompetitorAllowed = "Yes";
                SecurityUserData SecurityUsrDat = new SecurityUserData();
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                string prefix = String.Empty;

                if (WebERP != "No")
                {
                    ERPLoginComp.InsertUniqueId(_UserId, _clientIP);
                    prefix = ERPLoginComp.GetPrefix(_clientIP);
                }
                else
                {
                    prefix = ERPLoginComp.GetPrefix(_clientIP);
                    await utilities.SetKeyInRedisAsync("IsLogin", "true", prefix, _KeepMeSigin);
                }

                SecurityUsrDat = ERPLoginComp.GetSecurityUserData(_UserId);

                erpLogin.CompID = SoftronicCrypto.Encrypt(_CompanyId, Constant.passPhrase, Constant.saltValue);
                erpLogin.password = SoftronicCrypto.Encrypt(_password, _password, _UserId.ToLower());
                erpLogin.CompName = SoftronicCrypto.Encrypt(_CompanyName, Constant.passPhrase, Constant.saltValue);
                erpLogin.USERIDCODE = SoftronicCrypto.Encrypt(SecurityUsrDat.UserIdCode, Constant.passPhrase, Constant.saltValue);
                erpLogin.USERID = SoftronicCrypto.Encrypt(SecurityUsrDat.DECUserId.ToLower(), Constant.passPhrase, Constant.saltValue);
                erpLogin.CompetitorAllowed = CompetitorAllowed;
                erpLogin.UserCulture = SoftronicCrypto.Encrypt(_culture, Constant.passPhrase, Constant.saltValue);
                erpLogin.FormUri = "ERPMain.aspx";
                erpLogin.App = SoftronicCrypto.Encrypt("true", Constant.passPhrase, Constant.saltValue);

                DataTable dtLogin = new DataTable();
                dtLogin.Columns.Add("CompanyId", typeof(string));
                dtLogin.Columns.Add("CompanyName", typeof(string));
                dtLogin.Columns.Add("Password", typeof(string));
                dtLogin.Columns.Add("UserIdCode", typeof(string));
                dtLogin.Columns.Add("UserId", typeof(string));
                dtLogin.Columns.Add("CompetitorAllowed", typeof(string));
                dtLogin.Columns.Add("Culture", typeof(string));
                dtLogin.Columns.Add("WebErp", typeof(string));
                dtLogin.Columns.Add("Application", typeof(string));

                dtLogin.Rows.Add(erpLogin.CompID, erpLogin.CompName, erpLogin.password, erpLogin.USERIDCODE, erpLogin.USERID.Trim(), erpLogin.CompetitorAllowed, erpLogin.UserCulture, WebERP, erpLogin.App);

                string JSONresult;
                JSONresult = JsonConvert.SerializeObject(dtLogin);
                await utilities.SetKeyInRedisAsync("LoginDetail", JSONresult, prefix, _KeepMeSigin);

                dtLogin.Rows.RemoveAt(0);
                dtLogin.Rows.Add(Convert.ToInt32(_CompanyId).ToString(), _CompanyName, _password, SecurityUsrDat.UserIdCode, _UserId.Trim(), CompetitorAllowed, _culture, WebERP, "true");
                JSONresult = JsonConvert.SerializeObject(dtLogin);
                await utilities.SetKeyInRedisAsync("DecryptLoginDetail", JSONresult, prefix, _KeepMeSigin);

                if (!String.IsNullOrEmpty(_KeepMeSigin) && _KeepMeSigin.ToLower() == "true")
                {
                    await utilities.SetKeyInRedisAsync("KeepMeSignin", "true", prefix, _KeepMeSigin);
                }

                utilities.SetKeyInRedis(_UserId + "ChangePassword", "N");
                await utilities.SetSessionTimeOutAsync(prefix, _KeepMeSigin);
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
            }
            return erpLogin.FormUri;
        }


        [HttpGet("GetLogout")]
        public string GetLogout()
        {
            string msg = string.Empty;
            try
            {
                var clientIP = Request.Headers["login"].FirstOrDefault();
                LoginComponent logcomp = new LoginComponent(_configuration);
                msg = logcomp.GetLogOut(clientIP);
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return msg;
        }

        [HttpGet("CanInsert")]
        public bool CanInsert(string FormId)
        {
            bool CanInsert = false;
            var clientIP = Request.Headers["login"].FirstOrDefault();
            try
            {
                LoginComponent LComp = new LoginComponent(_configuration);
                CanInsert = LComp.CheckPermission(FormId, "CanInsert", clientIP);
            }
            catch (Exception ex)
            {
                // Handle the exception if needed
            }
            return CanInsert;
        }

        [HttpGet("CanEdit")]
        public bool CanEdit(string FormId)
        {
            bool CanEdit = false;
            var clientIP = Request.Headers["login"].FirstOrDefault();
            try
            {
                LoginComponent LComp = new LoginComponent(_configuration);
                CanEdit = LComp.CheckPermission(FormId, "CanEdit", clientIP);
            }
            catch (Exception ex)
            {
                // Handle the exception if needed
            }
            return CanEdit;
        }

        [HttpGet("CanView")]
        public bool CanView(string FormId)
        {
            bool CanView = false;
            Utilities Utilities = new Utilities(_configuration);
            var clientIP = Request.Headers["login"].FirstOrDefault();
            if (clientIP != null)
            {
                string prefix = Utilities.GetPrefix(clientIP);
                try
                {
                    if (FormId == "IsLogin")
                    {
                        CanView = Convert.ToBoolean(Utilities.GetKeyInRedis(prefix + "IsLogin", _configuration));
                    }
                    else
                    {
                        LoginComponent LComp = new LoginComponent(_configuration);
                        CanView = LComp.CheckPermission(FormId, "CanView", prefix);
                    }
                }
                catch (Exception ex)
                {
                    // Handle the exception if needed
                    CanView = false;
                }
            }
            return CanView;
        }
        //

        [HttpGet("CanDelete")]
        public bool CanDelete(string FormId)
        {
            bool CanDelete = false;
            var clientIP = Request.Headers["login"].FirstOrDefault();
            try
            {
                LoginComponent LComp = new LoginComponent(_configuration);
                CanDelete = LComp.CheckPermission(FormId, "CanDelete", clientIP);
            }
            catch (Exception ex)
            {
                // Handle the exception if needed
            }
            return CanDelete;
        }

        [HttpGet("CanProcessed")]
        public bool CanProcessed(string FormId)
        {
            bool CanProcessed = false;
            var clientIP = Request.Headers["login"].FirstOrDefault();
            try
            {
                LoginComponent LComp = new LoginComponent(_configuration);
                CanProcessed = LComp.CheckPermission(FormId, "CanProcessed", clientIP);
            }
            catch (Exception ex)
            {
                // Handle the exception if needed
            }
            return CanProcessed;
        }

        [HttpGet("CanViewReport")]
        public bool CanViewReport(string FormId)
        {
            bool CanViewReport = false;
            var clientIP = Request.Headers["login"].FirstOrDefault();
            try
            {
                LoginComponent LComp = new LoginComponent(_configuration);
                CanViewReport = LComp.CheckPermission(FormId, "CanViewReport", clientIP);
            }
            catch (Exception ex)
            {
                // Handle the exception if needed
            }
            return CanViewReport;
        }

        [HttpGet("GetAllCompanies")]
        public ActionResult<List<SecuritySetup>> GetAllCompanies()
        {
            try
            {
                List<SecuritySetup> list = new List<SecuritySetup>();
                LoginComponent LComp = new LoginComponent(_configuration);
                DataSet ds = LComp.GetAllCompanies();

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        SecuritySetup obj = new SecuritySetup();

                        if (dr["Id"] != DBNull.Value)
                            obj.Id = Convert.ToString(dr["Id"]);

                        if (dr["Name"] != DBNull.Value)
                            obj.Name = Convert.ToString(dr["Name"]);

                        list.Add(obj);
                    }
                }

                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }









        [HttpGet("GenerateUniqueKey")]
        public string GenerateUniqueKey()
        {
            string GuidString = String.Empty;

            LoginComponent LComp = new LoginComponent(_configuration);
            Guid g = Guid.NewGuid();
            GuidString = Convert.ToBase64String(g.ToByteArray());
            GuidString = GuidString.Replace("=", "");
            GuidString = GuidString.Replace("+", "");
            GuidString = LComp.Sha256(GuidString);

            return GuidString;
        }


        [HttpGet("getTerminalId")]
        public string GetTerminalId()
        {
            string returnVal = string.Empty;

            try
            {
                // System.Net.IPHostEntry obj = new System.Net.IPHostEntry();
                // obj = System.Net.Dns.GetHostByAddress(HttpContext.Current.Request.ServerVariables["REMOTE_HOST"]);
                // returnVal = obj.HostName.ToString();

                // Added 3 lines on 18/02/2016
                IPHostEntry obj = Dns.GetHostEntry(HttpContext.Connection.RemoteIpAddress);
                returnVal = obj.HostName;
            }
            catch (System.Net.Sockets.SocketException se)
            {
                returnVal = HttpContext.Connection.RemoteIpAddress.ToString();
            }

            return returnVal;
        }

        [HttpGet("getTerminalIP")]
        public string GetTerminalIP()
        {
            string returnVal = string.Empty;

            try
            {
                returnVal = HttpContext.Connection.RemoteIpAddress.ToString();
            }
            catch (System.Net.Sockets.SocketException se)
            {
                returnVal = HttpContext.Connection.RemoteIpAddress.ToString();
            }

            return returnVal;
        }









        [HttpGet("CanViewForAuthGuard")]
        public string CanViewForAuthGuard(string formId)
        {
            string canView = String.Empty;
            Utilities Utilities = new Utilities(_configuration);

            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

            if (clientIP != null)
            {
                string prefix = Utilities.GetPrefix(clientIP);

                try
                {
                    if (formId == "IsLogin")
                    {
                        canView = Convert.ToString(Utilities.GetKeyInRedis(prefix + "IsLogin", _configuration));
                    }
                    else
                    {
                        LoginComponent loginComponent = new LoginComponent(_configuration);
                        canView = loginComponent.CheckPermission(formId, "CanView", prefix.ToString(), clientIP).ToString();

                        if (!String.IsNullOrEmpty(Utilities.CheckSessionTimeOut(clientIP)))
                        {
                            canView = "SessionTimeOut";
                        }
                    }

                    if (String.IsNullOrEmpty(canView))
                    {
                        canView = "false";
                    }
                }
                catch (Exception ex)
                {
                    canView = "false";
                }
            }
            else
            {
                canView = "SessionTimeOut";
            }

            return canView;
        }


        //[HttpGet("ValidateToken")]
        //[AutoValidateAntiforgeryToken]
        //public IActionResult ValidateToken()
        //{
        //    return Ok(true);
        //}


        [HttpGet("ValidateToken")]
        public IActionResult ValidateToken()
        {
            //bool check = false;

            //if (_validateAntiForgeryTokenFilter.CheckAntiForgeryToken(HttpContext))
            //{
            //    check = true;
            //}

            // return Ok(check);
            return Ok(true);
        }


        [HttpGet("GetTokken")]
        public IActionResult GetTokken()
        {
            var response = new ObjectResult(new AntiForgeryTokenModel());

            string cookieToken;
            string formToken;

            var tokens = _antiforgery.GetAndStoreTokens(HttpContext);
            cookieToken = tokens.RequestToken;
            formToken = tokens.RequestToken;

            var content = new AntiForgeryTokenModel
            {
                Token = formToken,
                xsrftoken = cookieToken
            };

            response.Value = content;

            if (!string.IsNullOrEmpty(cookieToken))
            {
                Response.Cookies.Append("xsrf-token", cookieToken, new CookieOptions
                {
                    Expires = DateTimeOffset.Now.AddMinutes(10),
                    Path = "/"
                });

                Response.Headers.Add("Token", formToken);
            }

            return response;
        }

        [HttpGet("GetHeaderDetails")]
        public IActionResult GetHeaderDetails(string _URL, string FormId)
        {

            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

            clsHeader obj = new clsHeader();
            Utilities Utilities = new Utilities(_configuration);
            UserInfo objuser = Utilities.GetCurrentUserMap(clientIP);
            string CompanyId = Utilities.GetCompanyId(clientIP);
            string Prefix = Utilities.GetPrefix(clientIP);
            string UserId = Utilities.GetUserid(Prefix);
            string Culture = Utilities.GetAppCurrentUICulture(clientIP);
            int UserEmpId = objuser.UserEmpId;

            DataSet ds = new DataSet();

            try
            {
                string query = " Select formName,ApplicationCode,formdescription,FormLocation, " +
                               " FormPath,FormId,IsFavorite,isPayrollGroupSecurityWillApply," +
                               " IsAuditTrailApplied " +
                               " from fn_General_GetFormHeader('" + Utilities.GetApplicationId() + "','" + Culture + "','" + UserId + "','" + CompanyId + "','" + UserEmpId + "','" + _URL + "','" + FormId + "')";

                DataServices _dataService = new DataServices(_configuration);
                string result = _dataService.ExecuteSecurityReader(query, ref ds);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    obj.formName = ds.Tables[0].Rows[0]["formName"].ToString();
                    obj.formdescription = ds.Tables[0].Rows[0]["formdescription"].ToString();
                    obj.FormLocation = ds.Tables[0].Rows[0]["FormLocation"].ToString();
                    obj.FormId = ds.Tables[0].Rows[0]["FormId"].ToString();
                    obj.IsFavorite = Convert.ToBoolean(ds.Tables[0].Rows[0]["IsFavorite"]);
                    obj.isPayrollGroupSecurityWillApply = Convert.ToBoolean(ds.Tables[0].Rows[0]["isPayrollGroupSecurityWillApply"]);
                    obj.IsAuditTrailApplied = Convert.ToBoolean(ds.Tables[0].Rows[0]["IsAuditTrailApplied"]);
                }

                return Ok(obj);
            }
            catch (Exception ex)
            {
                return StatusCode((int)HttpStatusCode.ExpectationFailed, ex.Message);
            }
        }

        [HttpGet("GetFormName")]
        public string[] GetFormName(string _URL)
        {
            string[] _FormName = new string[2];
            Utilities Utilities = new Utilities(_configuration);
            var _clientIP = Request.Headers["login"].FirstOrDefault();
            string _prefix = Utilities.GetPrefix(_clientIP);

            try
            {
                if (_URL.Contains("/") && _URL.Split('/')[1] == "dashboard")
                {
                    _FormName[0] = Utilities.GetMasterLabelByCode("dashboard", Utilities.GetAppCurrentUICulture(_clientIP));
                    _FormName[1] = "dashboard";
                }
                else
                {
                    LoginComponent LComp = new LoginComponent(_configuration);
                    _FormName = LComp.GetFormName(_URL, _prefix);
                }
            }
            catch (Exception ex)
            {
                // Handle the exception if needed
            }
            return _FormName;
        }

        [HttpGet("GetEmailFormPath")]
        public string GetEmailFormPath(string FormKey)
        {
            try
            {
                string Prefix, _RedirectPath = String.Empty;
                dynamic objResponse = new ExpandoObject();
                var _clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                Prefix = ERPLoginComp.GetPrefix(_clientIP.ToString());
                if (!String.IsNullOrEmpty(Prefix))
                {
                    Utilities Utilities = new Utilities(_configuration);
                    others otherProperty = new others();
                    string _loginDetail = Utilities.GetKeyInRedis(Prefix + "LoginDetail", _configuration);
                    if (!String.IsNullOrEmpty(_loginDetail) && _loginDetail.Length > 0)
                    {
                        DataTable dtloginDetail = JsonConvert.DeserializeObject<DataTable>(_loginDetail);
                        if (dtloginDetail != null && dtloginDetail.Rows.Count != 0)
                        {
                            DataRow drloginDetail = dtloginDetail.Rows[0];
                            if (!String.IsNullOrEmpty(drloginDetail["CompanyId"].ToString()))
                            {
                                if (!String.IsNullOrEmpty(drloginDetail["CompanyName"].ToString()))
                                {
                                    if (!String.IsNullOrEmpty(drloginDetail["Application"].ToString()))
                                    {
                                        if (!String.IsNullOrEmpty(drloginDetail["Password"].ToString()))
                                        {
                                            if (!String.IsNullOrEmpty(drloginDetail["UserId"].ToString()))
                                            {
                                                if (!String.IsNullOrEmpty(drloginDetail["UserIdCode"].ToString()))
                                                {
                                                    if (!String.IsNullOrEmpty(FormKey))
                                                    {
                                                        if (!String.IsNullOrEmpty(drloginDetail["Culture"].ToString()))
                                                        {
                                                            otherProperty.UserSelectedCulture = SoftronicCrypto.Decrypt(drloginDetail["Culture"].ToString().Replace(" ", "+"), Constant.passPhrase, Constant.saltValue);
                                                        }
                                                        else
                                                        {
                                                            otherProperty.UserSelectedCulture = "en-GB";
                                                        }

                                                        if (!String.IsNullOrEmpty(drloginDetail["WebErp"].ToString()) && drloginDetail["WebErp"].ToString() == "Yes")
                                                        {
                                                            _RedirectPath = ERPLoginComp.CheckAuthenticationRedirectFormUrl(SoftronicCrypto.Decrypt(drloginDetail["UserId"].ToString().Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"),
                                                                SoftronicCrypto.Decrypt(drloginDetail["UserIdCode"].ToString().Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"),
                                                                drloginDetail["Password"].ToString(),
                                                                SoftronicCrypto.Decrypt(drloginDetail["CompanyId"].ToString().Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"),
                                                                SoftronicCrypto.Decrypt(drloginDetail["CompanyName"].ToString().Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"),
                                                                SoftronicCrypto.Decrypt(drloginDetail["Application"].ToString().Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"),
                                                                SoftronicCrypto.DecryptPlain(FormKey.Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"), Prefix, _clientIP);
                                                        }
                                                        else
                                                        {
                                                            if (!String.IsNullOrEmpty(drloginDetail["Culture"].ToString()))
                                                            {
                                                                otherProperty.UserSelectedCulture = SoftronicCrypto.Decrypt(drloginDetail["Culture"].ToString().Replace(" ", "+"), Constant.passPhrase, Constant.saltValue);
                                                            }
                                                            else
                                                            {
                                                                otherProperty.UserSelectedCulture = "en-GB";
                                                            }

                                                            _RedirectPath = ERPLoginComp.CheckAuthenticationRedirectFormUrl(SoftronicCrypto.Decrypt(drloginDetail["UserIdCode"].ToString().Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"),
                                                                SoftronicCrypto.Decrypt(drloginDetail["UserIdCode"].ToString().Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"),
                                                                drloginDetail["Password"].ToString(),
                                                                SoftronicCrypto.Decrypt(drloginDetail["CompanyId"].ToString().Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"),
                                                                SoftronicCrypto.Decrypt(drloginDetail["CompanyName"].ToString().Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"),
                                                                SoftronicCrypto.Decrypt(drloginDetail["Application"].ToString().Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"),
                                                                SoftronicCrypto.DecryptPlain(FormKey.Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"), Prefix, _clientIP);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }

                            if (!String.IsNullOrEmpty(Utilities.GetKeyInRedis(Prefix + "qsSession", _configuration)) &&
                                Utilities.GetKeyInRedis(Prefix + "qsSession", _configuration) == "SessionExpiry")
                            {
                                _RedirectPath = "ErrorPage.aspx?qsSession=SessionExpiry";
                            }
                            else if (!String.IsNullOrEmpty(Utilities.GetKeyInRedis(Prefix + "qsAccess", _configuration)) &&
                                Utilities.GetKeyInRedis(Prefix + "qsAccess", _configuration) == "Denied")
                            {
                                _RedirectPath = "MainPage.aspx?qsAccess=Denied";
                            }
                            else if (!String.IsNullOrEmpty(Utilities.GetKeyInRedis(Prefix + "qsLogout", _configuration)) &&
                                Utilities.GetKeyInRedis(Prefix + "qsLogout", _configuration) == "true")
                            {
                                _RedirectPath = "ErrorPage.aspx?qsLogout=true";
                            }
                        }
                    }
                }
                //_RedirectPath = "crm/regionmanagementregionsandsmallocation";
                objResponse.Path = _RedirectPath;
                //return ToJson(objResponse);
                return _RedirectPath;
            }
            catch (Exception ex)
            {
                //return new HttpResponseMessage(HttpStatusCode.InternalServerError)
                //{
                //    Content = new ObjectContent<string>(ex.Message, Configuration.Formatters.JsonFormatter)
                //};
            }
            return "";
        }

        //public string GetEmailFormPath(string FormKey)
        //{
        //    try
        //    {
        //        string Prefix, _RedirectPath = String.Empty;
        //        dynamic objResponse = new ExpandoObject();
        //        var _clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
        //        LoginComponent ERPLoginComp = new LoginComponent(_configuration);
        //        Prefix = ERPLoginComp.GetPrefix(_clientIP);
        //      //  FormKey = "D53E7583-1EF6-4C6B-9382-B55541072F23";
        //        //Prefix = "0473ba57e4c3df060036250d0e06d50b15821b36fb767fcd16e2c709764739c0";

        //        if (!String.IsNullOrEmpty(Prefix))
        //        {
        //            others otherProperty = new others();
        //            Utilities Utilities = new Utilities(_configuration);
        //            string _loginDetail = Utilities.GetKeyInRedis(Prefix + "LoginDetail", _configuration);
        //            if (!String.IsNullOrEmpty(_loginDetail) && _loginDetail.Length > 0)
        //            {
        //                var dtloginDetail = JsonConvert.DeserializeObject<DataTable>(_loginDetail);
        //                if (dtloginDetail != null && dtloginDetail.Rows.Count != 0)
        //                {
        //                    var drloginDetail = dtloginDetail.Rows[0];
        //                    if (!String.IsNullOrEmpty(drloginDetail["CompanyId"].ToString()))
        //                    {
        //                        // Additional checks omitted for brevity

        //                        if (!String.IsNullOrEmpty(drloginDetail["Culture"].ToString()))
        //                        {
        //                            otherProperty.UserSelectedCulture = SoftronicCrypto.Decrypt(drloginDetail["Culture"].ToString().Replace(" ", "+"), Constant.passPhrase, Constant.saltValue);
        //                        }
        //                        else
        //                        {
        //                            otherProperty.UserSelectedCulture = "en-GB";
        //                        }

        //                        if (!String.IsNullOrEmpty(drloginDetail["WebErp"].ToString()) && drloginDetail["WebErp"].ToString() == "Yes")
        //                        {
        //                            _RedirectPath = ERPLoginComp.CheckAuthenticationRedirectFormUrl(SoftronicCrypto.Decrypt(drloginDetail["UserId"].ToString().Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"),
        //                                SoftronicCrypto.Decrypt(drloginDetail["UserId"].ToString().Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"),
        //                                drloginDetail["Password"].ToString(),
        //                                SoftronicCrypto.Decrypt(drloginDetail["CompanyId"].ToString().Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"),
        //                                SoftronicCrypto.Decrypt(drloginDetail["CompanyName"].ToString().Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"),
        //                                SoftronicCrypto.Decrypt(drloginDetail["Application"].ToString().Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"),
        //                                SoftronicCrypto.Decrypt(FormKey.Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"), Prefix, _clientIP);
        //                        }
        //                        else
        //                        {
        //                            _RedirectPath = ERPLoginComp.CheckAuthenticationRedirectFormUrl(SoftronicCrypto.Decrypt(drloginDetail["UserId"].ToString().Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"),
        //                                SoftronicCrypto.Decrypt(drloginDetail["UserIdCode"].ToString().Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"),
        //                                drloginDetail["Password"].ToString(),
        //                                SoftronicCrypto.Decrypt(drloginDetail["CompanyId"].ToString().Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"),
        //                                SoftronicCrypto.Decrypt(drloginDetail["CompanyName"].ToString().Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"),
        //                                SoftronicCrypto.Decrypt(drloginDetail["Application"].ToString().Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"),
        //                                SoftronicCrypto.Decrypt(FormKey.Replace(" ", "+"), "7CAE37CB-ECD1-4D", "A7-A32E-B2BB3E65DDD9"), Prefix, _clientIP);

        //                        }
        //                    }
        //                }
        //            }

        //            // Handle other cases as before
        //        }
        //        //_RedirectPath = "http://localhost:4200/crm/regionmanagementregionsandsmallocation";

        //        objResponse.Path = _RedirectPath;
        //        return _RedirectPath;
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle exception
        //    }
        //    return "";
        //}



        [HttpGet("GetCompanyDetail")]
        public ActionResult<clsCompDetail> GetCompanyDetail(string userId)
        {
            clsCompDetail obj = new clsCompDetail();
            DataSet ds = new DataSet();

            try
            {
                string query = $"exec GetCompDetail @paramUserId='{userId}'";
                DataServices dataservice = new DataServices(_configuration);
                string result = dataservice.ExecuteReader(query, ref ds);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    obj.UserId = ds.Tables[0].Rows[0]["UserId"].ToString();
                    obj.CCode = ds.Tables[0].Rows[0]["CCode"].ToString();
                    obj.CName = ds.Tables[0].Rows[0]["CName"].ToString();

                    return Ok(obj);
                }

                return NotFound();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("DASMobileLogin")]
        public IActionResult DASMobileLogin([FromBody] Users user)
        {
            LogHelper.Info("In DASMobileLogin");
            bool IsAccountLocked = false;
            int AllowedQuotationUpload = 0;
            List<string> allowedRolestoCreateProject = null;
            LoginComponent connectivity = new LoginComponent(_configuration);
            var policiesData = connectivity.FetchPasswordRetries();
            try
            {
                var quotationPolicy = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.VendorQuotationPolicy);
                if (quotationPolicy != null)
                {
                    var quotationPolicyDeserialized = new ConsentFormComponent(_configuration).Deserialize<VendorQuotationPolicy>(quotationPolicy.Settings);
                    AllowedQuotationUpload = quotationPolicyDeserialized != null ? quotationPolicyDeserialized.MinimumNumberOfQuotation : 0;
                }

                var projectCreationPolicy = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ProjectCreationPolicy);
                allowedRolestoCreateProject = ProjectComponent.RoleList(projectCreationPolicy.Settings);
            }
            catch (Exception) {//do nothing
             }
            if (connectivity.CheckIPConfigExists(user.IP, user.Username, user.CCode, user.IsValidationCheck))
            {
                string message = string.Empty;
                IActionResult response = Unauthorized();
                var AuditTrailId = 0;
                // Convert username to lowercase to handle case-insensitivity
                string usernameLower = user.Username.ToLower();
                var empDetails = connectivity.GetRole();

               
                var data = connectivity.PasswordExpiryPolicy(user.Username, user.Password);
                if (!data)
                {
                    return Ok(new { response = data, message = ConstantMessages.PASSWORD_EXPIRED, IsAccountLocked = IsAccountLocked, PolicyInvalidLoginTries = policiesData.InvalidLoginTries, PolicyLoginTimer = policiesData.PolicyLoginTimer, AllowedRolestoCreateProject = allowedRolestoCreateProject });
                }
               
                LogHelper.Info("before going to AuthenticateUserForMobileLogin method");
                var userData_ = connectivity.AuthenticateUserForMobileLogin(usernameLower, user.Password);
                LogHelper.Info("successfully run AuthenticateUserForMobileLogin method");
                if (!string.IsNullOrEmpty(userData_.ErrorMessage) && userData_.ErrorMessage == ConstantMessages.LOCK_ACCOUNT)
                {
                    IsAccountLocked = true;
                    var msgLock = $"Your account is locked please try again after {user.RemainingTime} Minute(s).";
                    response = BadRequest(new { message = msgLock, IsAccountLocked = IsAccountLocked, PolicyInvalidLoginTries = policiesData.InvalidLoginTries, PolicyLoginTimer = policiesData.PolicyLoginTimer, AllowedQuotationUpload = AllowedQuotationUpload, AllowedRolestoCreateProject = allowedRolestoCreateProject });
                    return response;
                }
                if (user.RemainingTries <= 0 && userData_.DelFlag != "Y" && !string.IsNullOrEmpty(userData_.ErrorMessage))
                {
                    var doLockAccount = connectivity.LockUserAccount(user.Username);
                    if (!doLockAccount)
                    {
                        return BadRequest(new { message = ConstantMessages.GENERIC_ERROR, IsAccountLocked = IsAccountLocked, PolicyInvalidLoginTries = policiesData.InvalidLoginTries, PolicyLoginTimer = policiesData.PolicyLoginTimer, AllowedQuotationUpload = AllowedQuotationUpload, AllowedRolestoCreateProject = allowedRolestoCreateProject });
                    }
                    IsAccountLocked = true;
                    return Ok(new { response = doLockAccount, message = ConstantMessages.LOCK_ACCOUNT , IsAccountLocked = IsAccountLocked, PolicyInvalidLoginTries = policiesData.InvalidLoginTries, PolicyLoginTimer = policiesData.PolicyLoginTimer, AllowedQuotationUpload = AllowedQuotationUpload, AllowedRolestoCreateProject = allowedRolestoCreateProject });
                }
                try
                {
                    LogHelper.Info("In try block of DASMobileLogin");
                    LogHelper.Info("UserName : " + userData_.UserName);
                    LogHelper.Info("Password : " + userData_.Password);
                    if (!string.IsNullOrEmpty(userData_.ErrorMessage) && userData_.ErrorMessage == ConstantMessages.INVALID_PASSWORD) {

                        var msg = $"Your login attempt was not successful. Please try again. You have {user.RemainingTries} tries left.";
                        response = BadRequest(new { message = msg, IsAccountLocked = IsAccountLocked, RemainingTries = user.RemainingTries, PolicyInvalidLoginTries = policiesData.InvalidLoginTries, PolicyLoginTimer = policiesData.PolicyLoginTimer, AllowedQuotationUpload = AllowedQuotationUpload, AllowedRolestoCreateProject = allowedRolestoCreateProject });
                        return response;
                    }
                   

                    if (userData_ != null && !string.IsNullOrEmpty(userData_.UserName) && !string.IsNullOrEmpty(userData_.Password) && string.IsNullOrEmpty(userData_.ErrorMessage))
                    {
                        LogHelper.Info("In If condition when userData_ is not null");
                        var employee = empDetails.FirstOrDefault(x => x.EmployeeId == userData_.EmployeeId.ToString());
                        userData_.Designation = employee != null ? employee.EmployeeRole : null;
                        try
                        {
                            LogHelper.Info("AuditTrail: Username : " + user.Username);
                            LogHelper.Info("AuditTrail: Param_LoginApplication : " + Constants.Param_LoginApplication);
                            LogHelper.Info("AuditTrail: IP" + user.IP);
                            AuditTrailId = connectivity.UpdateUserLoginForAuditTrail(user.Username, Constants.Param_LoginApplication, user.IP);
                            userData_.AuditTrailId = AuditTrailId;
                            LogHelper.Info("AuditTrailId : " + AuditTrailId);
                        }
                        catch (Exception ex)
                        {
                            LogHelper.Info("Something went wrong while adding Audit Trails.");
                            LogHelper.Info("Audit Trails: "+ ex.Message);

                        }

                        LogHelper.Info("Designation : " + userData_.Designation);
                        var token = _tokenService.CreateToken(userData_.UserId, userData_.Designation, userData_.DepartmentId, userData_.EmployeeId, AuditTrailId);
                        LogHelper.Info("JWT Token :  " + token);
                        response = Ok(new { token = token, user_ = userData_, message = ConstantMessages.SUCCESS , IsAccountLocked = IsAccountLocked, PolicyInvalidLoginTries = policiesData.InvalidLoginTries, PolicyLoginTimer = policiesData.PolicyLoginTimer, AllowedQuotationUpload = AllowedQuotationUpload, AllowedRolestoCreateProject = allowedRolestoCreateProject });
                        LogHelper.Info("Login Successfully");
                        return response;
                    }
                    else
                    {
                        if (policiesData != null) { 
                            response = BadRequest(new { message = userData_.ErrorMessage, IsAccountLocked = IsAccountLocked, PolicyInvalidLoginTries = policiesData.InvalidLoginTries, PolicyLoginTimer = policiesData.PolicyLoginTimer, AllowedQuotationUpload = AllowedQuotationUpload, AllowedRolestoCreateProject = allowedRolestoCreateProject });
                            return response;
                        }
                        response = BadRequest(new { message = userData_.ErrorMessage });
                        return response;
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Error(String.Format("{0} {1}", "DASMobileLogin Error:", ex.Message), ex);
                    if (policiesData != null)
                    {
                        response = StatusCode(404, new { message = userData_.ErrorMessage, IsAccountLocked = IsAccountLocked, PolicyInvalidLoginTries = policiesData.InvalidLoginTries, PolicyLoginTimer = policiesData.PolicyLoginTimer, AllowedQuotationUpload = AllowedQuotationUpload, AllowedRolestoCreateProject = allowedRolestoCreateProject });
                        return response;
                    }
                    response = StatusCode(404, new { message = ConstantMessages.LOGIN_FAILED, IsAccountLocked = IsAccountLocked, PolicyInvalidLoginTries = policiesData.InvalidLoginTries, PolicyLoginTimer = policiesData.PolicyLoginTimer, AllowedQuotationUpload = AllowedQuotationUpload, AllowedRolestoCreateProject = allowedRolestoCreateProject });
                    return response;
                }
            }
            else {
                return BadRequest(new { message = ConstantMessages.INVALID_REGION_LOGIN , IsAccountLocked = IsAccountLocked, PolicyInvalidLoginTries = policiesData.InvalidLoginTries, PolicyLoginTimer = policiesData.PolicyLoginTimer, AllowedQuotationUpload = AllowedQuotationUpload, AllowedRolestoCreateProject = allowedRolestoCreateProject });
            }
          
        }


        [Service.Authorize]
        [HttpPost("RefreshTokenAPI")]
        public IActionResult RefreshTokenAPI([FromBody] RefreshTokenRequest request)
        {
            LoginComponent connectivity = new LoginComponent(_configuration);
            var userData = _tokenService.GetUserData();
            if (userData != null)
            {
                var newJwtToken = _tokenService.CreateToken(userData.UserId, request.UpdatedFcmToken, userData.UserRole, userData.EmployeeId, userData.TeamId,userData.AuditTrailId);
                var data = connectivity.SaveLoginSession(request, userData.UserId, userData.EmployeeId, newJwtToken.AccessToken, (int)request.DeviceType);
                return Ok(new { Token = newJwtToken, data = data, message = ConstantMessages.SUCCESS });
            }
            else
            {
                return NotFound();
            }
        }

        [Service.Authorize]
        [HttpDelete("LogOut")]
        public IActionResult LogOut(string udid)
        {
            LoginComponent connectivity = new LoginComponent(_configuration);
            var userData = _tokenService.GetUserData();
            if (string.IsNullOrEmpty(udid))
            {
                return BadRequest(new { message = "Invalid UDID" });
            }
            connectivity.DeleteLogoutSession(udid);
            try
            {
                LogHelper.Info("AuditTrailId : " + userData.AuditTrailId);
                connectivity.UpdateUserLogoutForAuditTrail(userData.AuditTrailId, Constants.Param_LoginApplication, userData.UserId);
                LogHelper.Info("Successfully updated Audit Trail against AuditTrailId : " + userData.AuditTrailId);
            }
            catch (Exception)
            {
                LogHelper.Info("Something went wrong while updating Audit Trails.");
            }
            return Ok(new { message = "Logout Successfully" });
        }

        [HttpGet("TrackUserPageAccessWEB")]
        public IActionResult TrackUserPageAccessWEB([FromQuery] string URL)
        {
            LoginComponent logactivity = new LoginComponent(_configuration);
            var clientIP = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();

            if (!string.IsNullOrEmpty(clientIP))
            {
                Utilities Utilities = new Utilities(_configuration);
                UserInfo objuser = Utilities.GetCurrentUserMap(clientIP);
                string CompanyId = Utilities.GetCompanyId(clientIP);
                string Prefix = Utilities.GetPrefix(clientIP);
                string UserId = Utilities.GetUserid(Prefix);
                string EmpId = Utilities.GetEmployeeId(HttpContext, UserId);
                string EntTerminal = Utilities.GetTerminalId(HttpContext);
                string EntTerminalIP = Utilities.GetTerminalIP(HttpContext);
                int UserEmpId = objuser.UserEmpId;

                var user = new LogUserActivityRequest { 
                    UserId = UserId,
                    UserEmpId = UserEmpId,
                    AppRelativeVirtualPath = URL,
                    LoginCompanyId = Convert.ToInt16(CompanyId),
                    AppCode = Constants.Param_LoginApplication,
                    EntTerminal = EntTerminal,
                    EntTerminalIP = EntTerminalIP,
                    DevicePlatform = "WEB"
                };
                logactivity.LogPageAccessActivity(user);
            }
            else { 
                return BadRequest(new { message = ConstantMessages.INVALID_REQUEST });
            }

            return Ok(new { message = ConstantMessages.ACTIVITY_LOGGED_SUCCESS });
        }

        [HttpPost("TrackUserPageAccess")]
        [Service.Authorize]
        public IActionResult TrackUserPageAccess([FromBody] LogUserActivityRequest request)
        {
            if (request == null)
            {
                return BadRequest(new { message = ConstantMessages.INVALID_REQUEST });
            }
            if (string.IsNullOrEmpty(request.UserId) || request.UserEmpId == 0 || string.IsNullOrEmpty(request.AppRelativeVirtualPath) ||
                request.LoginCompanyId == 0 || string.IsNullOrEmpty(request.AppCode))
            {
                return BadRequest(new { message = ConstantMessages.MISSING_NULL_FIELDS });
            }
            LoginComponent logactivity = new LoginComponent(_configuration);
            logactivity.LogPageAccessActivity(request);

            return Ok(new { message = ConstantMessages.ACTIVITY_LOGGED_SUCCESS });
        }

        [HttpGet("GetPasswordRetriesPolicy")]
        public IActionResult GetPasswordRetriesPolicy()
        {

            LoginComponent logactivity = new LoginComponent(_configuration);
            var data = logactivity.FetchPasswordRetries();
            if (data == null)
            {
                return BadRequest(new { message = ConstantMessages.GENERIC_ERROR });
            }
            return Ok(new { response = data, message = ConstantMessages.FETCHED_SUCCESS });

        }
        [HttpPost("LockAccount")]
        public IActionResult LockAccount(string UserId)
        {

            LoginComponent logactivity = new LoginComponent(_configuration);
            var data = logactivity.LockUserAccount(UserId);
            if (!data)
            {
                return BadRequest(new { message = ConstantMessages.GENERIC_ERROR });
            }
            return Ok(new { response = data, message = ConstantMessages.LOCK_ACCOUNT });

        }

        [HttpGet("CheckPasswordExpiryPolicy")]
        public IActionResult CheckPasswordExpiryPolicy(string UserId, string Password)
        {

            LoginComponent logactivity = new LoginComponent(_configuration);
            var data = logactivity.PasswordExpiryPolicy(UserId, Password);
            if (!data)
            {
                return Ok(new { response = data, message = ConstantMessages.PASSWORD_EXPIRY });
            }
            else
            {
                return Ok(new { response = data, message = ConstantMessages.FETCHED_SUCCESS });
            }


        }


        public class RefreshTokenRequest
        {
            public string UpdatedFcmToken { get; set; }
            public string UDID { get; set; }
            public enDeviceType DeviceType { get; set; }
        }

        public class Users
        {
            public string Username { get; set; }
            public string Password { get; set; }
            public string IP { get; set; }
            public string CCode { get; set; }
            public bool IsValidationCheck { get; set; }
            public int RemainingTries { get; set; } = 0;
            public string RemainingTime { get; set; } = string.Empty;
        }

        public class clsHeader
        {
            public string? formName { get; set; }
            public string? formdescription { get; set; }
            public string? FormLocation { get; set; }
            public string? FormId { get; set; }
            public bool IsFavorite { get; set; }
            public bool isPayrollGroupSecurityWillApply { get; set; }
            public bool IsAuditTrailApplied { get; set; }

        }

        public class clsCompDetail
        {
            public string? UserId { get; set; }
            public string? CCode { get; set; }
            public string? CName { get; set; }
        }



    }
}
