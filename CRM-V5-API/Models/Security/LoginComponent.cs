using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using System.Data;
using Newtonsoft.Json;
//using HR_V5_APICRM_V5_API.DataAccess;
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using SoftronicServices;
using System.Configuration;
using Microsoft.IdentityModel.Tokens;
using static CRM_V5_API.Controllers.Security.SecurityController;
using System.IdentityModel.Tokens.Jwt;
using CRM_V5_API.Models.Product;
using Org.BouncyCastle.Ocsp;
using CRM_V5_API.Helper;
using Newtonsoft.Json.Linq;
using System.Security.Principal;
using System.Drawing;
using CRM_V5_API.Models.UnderPerformingDAS;
using System.Transactions;
using CRM_V5_API.ExceptionHandler;
using CRM_V5_API.Service;
using System.ComponentModel.Design;
using System.Management;
using CRM_V5_API.Models.Policies;
using System.Collections.Generic;
using System.Security.AccessControl;
using CRM_V5_API.App_Start;

namespace CRM_V5_API.Models.Security
{
    public class LoginComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);
        //static readonly DataServices dataService = new DataServices(_configuration);       
        public LoginComponent(IConfiguration configuration)
        {
            //_configuration = configuration;
            string connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);            
        }

        public static void Initialize(IConfiguration configuration)
        {
            var LoginComponent = new LoginComponent(configuration);
            var ConnectionString = LoginComponent._configuration.GetConnectionString("ConnectionString");
            var auditTrailConnectionString = LoginComponent._configuration.GetConnectionString("vCurioAuditTrailConnectionString");

            dataService.BeginProcess(ConnectionString);
            // dataServiceAuditTrail.BeginProcess(auditTrailConnectionString);
        }
        public string GetEncryptionKey()
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            string encryptionKey = "";

            try
            {
                string query = "select [dbo].[FN_GetUserIdEncryptionKey]()";

                // Assuming you have a method to execute scalar queries in your Utilities class
                encryptionKey = Utilities.GetScalarData(query).ToString();
            }
            catch (Exception ex)
            {
                // Handle the exception as needed
            }

            return encryptionKey;
        }
        public string CheckAuthenticationRedirectFormUrl(string _UserId, string _UserIdCode,
        string _UserPwd,
        string _CompanyId,
        string _CompanyName,
        string _AppId,
        string _formLocation,
       string Prefix,
       string ClientiP)
        {
            string _Path = String.Empty;
            string UserId = _UserId;
            string UserPwd = _UserPwd;

            UserId = UserId.Replace("'", "");
            UserPwd = UserPwd.Replace("'", "");
            if (UserId != "" && UserPwd != "")
            {
                _Path = SetValuesRedirectFormUrl(_UserId, _UserIdCode, _CompanyId, _CompanyName, _formLocation, Prefix, ClientiP);
                //if (Secure.ERPSecurity.authenticateSimple(_UserId, _UserPwd, _CompanyId.Trim().PadLeft(3, '0'),_AppId.Trim()))

            }
            return _Path;
        }
        private string SetValuesRedirectFormUrl(string _UserId, string _UserIdCode, string _CompanyId, string _CompanyName, string _formLocation, string Prefix, string ClientiP)
        {
            Utilities Utilities = new Utilities(_configuration);
            string _RedirectPath = String.Empty;
            string strEmpId = String.Empty, strPGId = String.Empty, strEmpName = String.Empty, strEmpIdRole = String.Empty, CCode = _CompanyId;
            DataServices dataservice = new DataServices(_configuration);
            string _Culture = Utilities.GetAppCurrentUICulture(ClientiP);
            string _MappedCompanies = string.Empty;


            DataSet UserDS = new DataSet();
            string strQuery = "SELECT dbo.FN_GetUserIdBYuseridCode('" + _UserIdCode + "') as UserId";
            string strTemp = dataservice.ExecuteSecurityReader(strQuery, ref UserDS);
            if (UserDS != null && UserDS.Tables[0].Rows.Count != 0)
            {
                _UserId = UserDS.Tables[0].Rows[0]["UserId"].ToString();
            }

            if (!LoginComponent.GetUserData("N'" + _UserId.ToUpper() + "'", _CompanyId, out strEmpId, out strPGId, out strEmpName, out strEmpIdRole))
            {
                _RedirectPath = "ErrorPageUnSuccessfulMapping";
                return _RedirectPath;
            }

            try
            {

                string _TotalMenuChunks = Utilities.GetTotalChunksInRedis(_UserId + Utilities.GetApplicationId() + _CompanyId + "GenerateMenuTotalChunks", _configuration);
                if (String.IsNullOrEmpty(_TotalMenuChunks))
                {
                    LoginComponent logComp = new LoginComponent(_configuration);
                    DataTable dtMenu = logComp.GetMenuData(Utilities.GetApplicationId(), _UserId, _CompanyId, _Culture, _configuration);
                    DataTable dtSubMenu = new DataTable();

                    int _totalChunksMenu = 0;
                    if (dtMenu != null && dtMenu.Rows.Count > 0)
                    {
                        if (Utilities.RemoveAllKeyInRedis(_UserId + Utilities.GetApplicationId() + _CompanyId, _configuration))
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
                                string JSONresultGenerateMenu = JsonConvert.SerializeObject((DataTable)_GenerateMenu);
                                Utilities.SetUserRightsInRedis("GenerateMenu", JSONresultGenerateMenu, _UserId + Utilities.GetApplicationId() + _CompanyId + i.ToString());
                                _skip = _skip + 100;

                                if (_reminder != 0 && _skip == totalRows)
                                {
                                    i = i + 1;
                                    _GenerateMenu = dtMenu.AsEnumerable().Skip(_skip).Take(_reminder).CopyToDataTable();
                                    JSONresultGenerateMenu = JsonConvert.SerializeObject((DataTable)_GenerateMenu);
                                    Utilities.SetUserRightsInRedis("GenerateMenu", JSONresultGenerateMenu, _UserId + Utilities.GetApplicationId() + _CompanyId + (i).ToString());
                                }

                                _totalChunksMenu = i;
                            }

                            Utilities.SetUserRightsInRedis("GenerateMenuTotalChunks", _totalChunksMenu.ToString(), _UserId + Utilities.GetApplicationId() + _CompanyId);
                        }
                        else
                        {
                            string JSONresultGenerateMenu = JsonConvert.SerializeObject(dtMenu);
                            Utilities.SetUserRightsInRedis("GenerateMenu", JSONresultGenerateMenu, _UserId + Utilities.GetApplicationId() + _CompanyId + "1");
                            Utilities.SetUserRightsInRedis("GenerateMenuTotalChunks", "1", _UserId + Utilities.GetApplicationId() + _CompanyId);


                            //string JSONresultGenerateMenu = JsonConvert.SerializeObject(dtMenu);
                            //Utilities.SetUserRightsInRedis("GenerateMenu", JSONresultGenerateMenu, _UserId + "1" + Utilities.GetApplicationId() + _CompanyId);
                            //Utilities.SetUserRightsInRedis("GenerateMenuTotalChunks", "1", _UserId + Utilities.GetApplicationId() + _CompanyId);




                        }
                    }
                }
            }
            catch (Exception excp)
            {
                _RedirectPath = "ErrorPage.aspx?qsAccess=PermissionsNotSet&err=" + excp.Message;
                return _RedirectPath;
            }

            DataTable dtOthers = new DataTable();
            dtOthers.Columns.Add("UICulture", typeof(string));
            dtOthers.Columns.Add("Culture", typeof(string));
            dtOthers.Columns.Add("UserIdCode", typeof(string));
            dtOthers.Columns.Add("UserId", typeof(string));
            dtOthers.Columns.Add("userid", typeof(string));
            dtOthers.Columns.Add("FileName", typeof(string));
            dtOthers.Columns.Add("FilePath", typeof(string));
            dtOthers.Columns.Add("CompanyId", typeof(string));
            dtOthers.Columns.Add("CompanyName", typeof(string));
            dtOthers.Columns.Add("CompanyName_UserWise", typeof(string));
            dtOthers.Columns.Add("BaseCompanyId", typeof(string));
            dtOthers.Columns.Add("EmpId", typeof(string));
            dtOthers.Columns.Add("PGid", typeof(string));
            dtOthers.Columns.Add("PGIDS", typeof(string));
            dtOthers.Columns.Add("EmpName", typeof(string));
            dtOthers.Columns.Add("Logo", typeof(string));
            dtOthers.Columns.Add("UserRole", typeof(string));

            string CompanyName = Utilities.GetScalarSecurityData("Select ISNULL(LTRIM(RTRIM(CompanyShortName)), '') from vCompanyManagement WHERE CCode = " + _CompanyId + "").ToString();
            string CompanyName_UserWise = String.Empty;
            if (!String.IsNullOrEmpty(CompanyName))
            {
                string multicompanyuser = " select * from dbo.FN_GetCompanyNameByUserId('" + _UserId + "')";
                DataTable dtmulticomany = new DataTable();
                dtmulticomany = Utilities.GetDataTableSecurity(multicompanyuser);
                if (dtmulticomany != null && dtmulticomany.Rows.Count == 1)
                {
                    CompanyName_UserWise = "";
                }
                else
                {
                    if (!String.IsNullOrEmpty(CompanyName))
                        CompanyName_UserWise = CompanyName.Trim();
                }
            }
            string _GetBaseCompanyId = Utilities.GetScalarSecurityData($"Select BaseCompanyId from EXTERNAL_SECURITY_AssociatedCompanies WHERE AssociatedCompanyId = {_CompanyId}").ToString();

            dtOthers.Rows.Add(_Culture, _Culture, _UserIdCode, _UserId, _UserId,
                _UserId.Trim() + ".xml", "", Convert.ToString(Convert.ToInt32(_CompanyId.Trim())),
                CompanyName, CompanyName_UserWise, _GetBaseCompanyId.Trim(), strEmpId.Trim(), GetPGIdsSecurity(_UserId),
                GetPGIdsSecurity(_UserId), strEmpName.Trim(), Utilities.GetCompanyLogo(_CompanyId), strEmpIdRole.Trim());

            //dtOthers.Rows.Add(_Culture, _Culture, _UserIdCode, _UserId, _UserId,
            //    _UserId.Trim() + ".xml", "", Convert.ToString(Convert.ToInt32(_CompanyId.Trim())),
            //    CompanyName, CompanyName_UserWise, GetBaseCompanyIdData(_CompanyId), strEmpId.Trim(), GetPGIds(_UserId),
            //    GetPGIds(_UserId), strEmpName.Trim(), Utilities.GetCompanyLogo(_CompanyId), strEmpIdRole.Trim());




            string JSONresult;
            JSONresult = JsonConvert.SerializeObject(this.GetReportFormatData(_CompanyId.Trim()));

            Utilities.SetKeyInRedisAsync("ReportFormatData", JSONresult, Prefix);

            JSONresult = JsonConvert.SerializeObject(dtOthers);
            Utilities.SetKeyInRedisAsync("OtherData", JSONresult, Prefix);

            _RedirectPath = _formLocation;
            Utilities.SetKeyInRedisAsync("IsLogin", "true", Prefix);
            return _RedirectPath;
        }
        public DataTable GetReportFormatData(string CompanyId)
        {
            DataTable dsReport = Utilities.GetReportFormat(CompanyId);

            return dsReport;
        }
        public string GetBaseCompanyIdData(string LoginCompanyId)
        {
            DataServices objdataservice = new DataServices(_configuration);
            DataSet objDataSet = new DataSet();
            string query = "SELECT BaseCompanyId " +
                           "FROM EXTERNAL_SECURITY_AssociatedCompanies " +
                           "WHERE AssociatedCompanyId = @LoginCompanyId";
            // Assuming you're using ADO.NET with SQL Server
            using (SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("ConnectionString")))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@LoginCompanyId", LoginCompanyId);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(objDataSet);
                    }
                }
            }

            if (objDataSet.Tables.Count > 0 && objDataSet.Tables[0].Rows.Count > 0)
            {
                string baseCompanyId = objDataSet.Tables[0].Rows[0]["BaseCompanyId"].ToString();
                return string.IsNullOrEmpty(baseCompanyId) ? string.Empty : baseCompanyId;
            }
            else
            {
                return string.Empty;
            }
        }
        public SecurityUserData GetSecurityUserData(string userId)
        {
            string connectionString = _configuration.GetConnectionString("SecurityConnectionString");
            SecurityUserData securityUserData = new SecurityUserData();

            string key = GetEncryptionKey();

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("SP_GetUser", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@key", key);
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    cmd.Parameters.Add("@GetUserId", SqlDbType.NVarChar, 35).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("@GetUserName", SqlDbType.NVarChar, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("@GetEncUserId", SqlDbType.VarBinary, 1000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("@GetDecUserId", SqlDbType.NVarChar, 1000).Direction = ParameterDirection.Output;

                    con.Open();
                    cmd.ExecuteNonQuery();

                    securityUserData.UserIdCode = Convert.ToString(cmd.Parameters["@GetUserId"].Value);
                    securityUserData.UserName = Convert.ToString(cmd.Parameters["@GetUserName"].Value);
                    securityUserData.ENCUserID = cmd.Parameters["@GetEncUserId"].Value as byte[];
                    securityUserData.DECUserId = Convert.ToString(cmd.Parameters["@GetDecUserId"].Value);
                }
            }
            catch (SqlException exception)
            {
                // Handle the exception as needed
            }

            return securityUserData;
        }
        public DataTable GetFormMenuItemsWithOutRights(string companyId)
        {
            if (string.IsNullOrEmpty(companyId))
            {
                companyId = "-1";
            }

            using (SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("ConnectionString")))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand("SELECT * FROM FormMenuItemsWithOutRights WHERE ParentItem = 'CustomizedForms' AND companyId = @CompanyId AND canview = 1", connection))
                {
                    command.Parameters.AddWithValue("@CompanyId", companyId);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }
        public string GetPrefix(string _TerminalId)
        {
            string _Prefix = String.Empty;
            Object obj = new object();
            obj = Utilities.GetScalarDataForSecurity("SELECT top 1 UniqueKey FROM tblUniqueKeyForRedis Where EntTerminal='" + _TerminalId + "' order by  Id desc");
            if (obj != null)
            {
                _Prefix = obj.ToString();
            }
            return _Prefix;
        }
        public DataSet GetAllCompanies()
        {

            DataServices objdataservice = new DataServices(_configuration);
            DataSet ds = new DataSet();
            string str = objdataservice.ExecuteSecurityReader("select ccode as [Id],CompanyName as [Name] from EXTERNAL_SECURITY_COMPANYMANAGEMENT where delflag = 'N' order by CompanyName", ref ds);
            return ds;
        }
        public void InsertUniqueId(string userId, string IP)
        {
            try
            {
                string _Query = "";

                _Query = "Insert Into tblUniqueKeyForRedis (UniqueKey,EntTerminal,EntTerminalIP)"
                    + "values ('" + GenerateUniqueKey(userId) + "','" + IP + "','" + IP + "')";

                //Hammad Query for v5 Start
                try
                {
                    object obj = new object();
                    dataService.ExecuteStatementForSecurity(_Query, ref obj, 2);

                }
                catch (SqlException exception)
                {

                }
            }
            catch (Exception ex)
            {
                // Handle the exception
            }
        }
        public string CheckAuthentication(string _UserId, string _UserIdCode, string _UserPwd, string _CompanyId,
                                   string _CompanyName, string _AppId, string _Culture, string _prefix)
        {
            string _redirectLink = string.Empty;
            string UserId = _UserId;
            string UserPwd = _UserPwd;

            UserId = UserId.Replace("'", "");
            UserPwd = UserPwd.Replace("'", "");

            if (!string.IsNullOrEmpty(UserId) && !string.IsNullOrEmpty(UserPwd))
            {
                // Assuming you have a method named AuthenticateUser in the Security class
                // that performs user authentication.
                _redirectLink = SetValues(_UserId, _UserIdCode, _CompanyId, _CompanyName, _Culture, _AppId, _prefix);
            }
            else
            {
                _redirectLink = "ErrorPageUnSuccessfulMapping";
                return _redirectLink;
            }

            return _redirectLink;
        }
        public DataTable GetMenuData(string applicationCode, string paramLoginUserId, string cCode, string loginCulture, IConfiguration configuration)
        {
            DataSet ds = new DataSet();
            try
            {
                DataServices dataservice = new DataServices(configuration);
                StringBuilder sb = new StringBuilder();
                string result = string.Empty;

                sb.Append("EXEC sp_Security_GetFormRightsForUser @ApplicationCode  = '" + applicationCode + "',  @Param_LoginUserId  = '" + paramLoginUserId + "',  @CCode = '" + cCode + "',@separatorRequired  = 0, @LoginCulture  = '" + loginCulture + "'");
                result = dataservice.ExecuteSecurityReader(sb.ToString(), ref ds);
            }
            catch (Exception ex)
            {
                // Handle the exception as needed
            }
            return ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();
        }

        public static bool GetUserData(string _UserId, string _CompanyId, out string _strEmpId, out string _strPGid, out string _strEmpName, out string _strEmpIdRole)
        {

            DataSet userMapping = new DataSet();

            string DBName = _configuration.GetSection("CorsSettings:DBName").Value;
            string HCMSDBName = _configuration.GetSection("CorsSettings:HCMSDBName").Value;

            // string _AppendUserId = "N" + _UserId;
            //string strQuery = $"SELECT * FROM EXTERNAL_SECURITY_USERMAPPING WHERE UserId = {_UserId}";
            string strQuery = $"Exec SP_EXTERNAL_SECURITY_USERMAPPING '{HCMSDBName}', {_UserId}";




            string strTemp = dataService.ExecuteSecurityReader(strQuery, ref userMapping);
            _strEmpId = string.Empty;
            _strPGid = string.Empty;
            _strEmpName = string.Empty;
            _strEmpIdRole = string.Empty;

            if (userMapping != null && userMapping.Tables.Count > 0 && userMapping.Tables[0].Rows.Count != 0)
            {
                DataSet loginResult = new DataSet();
                DataSet RollResult = new DataSet();

                string expression = $"Convert(Ccode,'System.Int32') = {_CompanyId}";
                DataRow[] newRows = userMapping.Tables[0].Select(expression);

                if (newRows.Length > 0)
                {
                    DataRow dr = newRows[0];

                    string strResult = dataService.GetDataWithClauseApplicationDB("*", "tblEmployee",
                                                                     $" EmpCode = '{dr["EmployeeId"]}' And CompanyId = {Convert.ToInt32(dr["Ccode"].ToString())}",
                                                                     ref loginResult); ;

                }
                else
                {
                    string strResult = dataService.GetDataWithClauseApplicationDB("*", "tblEmployee",
                                                                    $" EmpCode = '{userMapping.Tables[0].Rows[0]["EmployeeId"]}' And RefCompanyId = {Convert.ToInt32(userMapping.Tables[0].Rows[0]["CCode"])}",
                                                                    ref loginResult);
                }

                if (loginResult.Tables.Count > 0 && loginResult.Tables[0].Rows.Count > 0)
                {
                    _strEmpId = loginResult.Tables[0].Rows[0]["EmpId"].ToString();

                    strQuery = $"Exec SP_GetRole " +
                    //$"'{Convert.ToInt32(userMapping.Tables[0].Rows[0]["CCode"])}'," +
                    $"'{_CompanyId}'," +
                    $"{_UserId},{_strEmpId}," +
                    $"{Convert.ToInt32(loginResult.Tables[0].Rows[0]["dsgId"].ToString())}";

                    string Roll = dataService.ExecuteReader(strQuery, ref RollResult);

                    if (RollResult.Tables.Count > 0 && RollResult.Tables[0].Rows.Count > 0)
                    {
                        if (RollResult.Tables[0].Rows.Count > 0)
                            _strEmpIdRole = RollResult.Tables[0].Rows[0]["Role"].ToString();

                    }
                    else
                    {
                        Roll = dataService.GetDataWithClauseApplicationDB("CompanyId", "DataAccessControl",
                                                                    $" CompanyId = {Convert.ToInt32(userMapping.Tables[0].Rows[0]["CCode"])}" +
                                                                    $" AND EmpId = {Convert.ToInt32(loginResult.Tables[0].Rows[0]["Empid"])}" +
                                                                    $" AND TeamId = 0",
                                                                    ref RollResult);
                        if (RollResult.Tables.Count > 0 && RollResult.Tables[0].Rows.Count > 0)
                        {
                            _strEmpIdRole = "Admin";
                        }
                        else
                        {
                            _strEmpIdRole = "NA";
                        }
                    }
                    StringBuilder sbAllPGids = new StringBuilder();

                    foreach (DataRow dtRow in loginResult.Tables[0].Rows)
                    {
                        if (sbAllPGids.Length != 0 && dtRow["PGIds"].ToString().Trim().Length != 0)
                        {
                            sbAllPGids.Append(",");
                        }
                        sbAllPGids.Append(dtRow["PGIds"].ToString());
                    }

                    _strPGid = sbAllPGids.ToString().Trim(',');
                    _strEmpName = $"{loginResult.Tables[0].Rows[0]["FirstName"]} {loginResult.Tables[0].Rows[0]["MidName"]} {loginResult.Tables[0].Rows[0]["LastName"]}";
                    _strEmpIdRole = _strEmpIdRole.ToString();


                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
            //return true;
        }
        public string GetPGIDsMultiCompany(string userId)
        {
            string strPGid = "0";

            try
            {
                object objPGIDs = null;

                StringBuilder queryBuilder = new StringBuilder();
                queryBuilder.Append("DECLARE @PGIds NVARCHAR(MAX) = ''");
                queryBuilder.Append("Select");
                queryBuilder.Append(" @PGIds = @PGIds + y.PGIds + ',' From EXTERNAL_SECURITY_USERMAPPING x");
                queryBuilder.Append(" INNER JOIN tblEmployee y ON CAST(y.EmpCode AS INT) = CAST(x.EmployeeId AS INT) AND x.CCode = y.CompanyId AND y.Active = 1");
                queryBuilder.Append(" Where x.UserId = N'" + userId + "'");
                queryBuilder.Append(" SELECT LTRIM(RTRIM(LEFT(@PGIds, LEN(@PGIds) -1))) PGIds");

                string result = dataService.ExecuteStatement(queryBuilder.ToString(), ref objPGIDs, 1);

                if (objPGIDs != null && Convert.ToString(objPGIDs).Length > 0)
                    strPGid = Convert.ToString(objPGIDs);

                return strPGid;
            }
            catch (Exception)
            {
                return strPGid;
            }
        }
        public string GetPGIDsMultiCompanySecurity(string userId)
        {
            string strPGid = "0";
            string DBName = _configuration.GetSection("CorsSettings:HCMSDBName").Value;

            try
            {
                object objPGIDs = null;


                StringBuilder queryBuilder = new StringBuilder();
                //$"Exec SP_EXTERNAL_SECURITY_USERMAPPING '{HCMSDBName}', {_UserId}";
                //object objPGIDs = null;
                queryBuilder.Append($"Exec SP_GetPGIDs '{DBName}', '{userId}'");


                //queryBuilder.Append("DECLARE @PGIds NVARCHAR(MAX) = ''");
                //queryBuilder.Append("Select");
                //queryBuilder.Append(" @PGIds = @PGIds + y.PGIds + ',' From EXTERNAL_SECURITY_USERMAPPING x");
                //queryBuilder.Append(" INNER JOIN " + DBName + ".dbo.tblEmployee y ON CAST(y.EmpCode AS INT) = CAST(x.EmployeeId AS INT) AND x.CCode = y.CompanyId AND y.Active = 1");
                //queryBuilder.Append(" Where x.UserId = N'" + userId + "'");
                //queryBuilder.Append(" SELECT LTRIM(RTRIM(LEFT(@PGIds, LEN(@PGIds) -1))) PGIds");





                //StringBuilder queryBuilder = new StringBuilder();
                //queryBuilder.Append("DECLARE @PGIds NVARCHAR(MAX) = ''");
                //queryBuilder.Append("Select");
                //queryBuilder.Append(" @PGIds = @PGIds + y.PGIds + ',' From EXTERNAL_SECURITY_USERMAPPING x");
                //queryBuilder.Append(" INNER JOIN tblEmployee y ON CAST(y.EmpCode AS INT) = CAST(x.EmployeeId AS INT) AND x.CCode = y.CompanyId AND y.Active = 1");
                //queryBuilder.Append(" Where x.UserId = N'" + userId + "'");
                //queryBuilder.Append(" SELECT LTRIM(RTRIM(LEFT(@PGIds, LEN(@PGIds) -1))) PGIds");

                string result = dataService.ExecuteSecurityStatement(queryBuilder.ToString(), ref objPGIDs, 1);

                if (objPGIDs != null && Convert.ToString(objPGIDs).Length > 0)
                    strPGid = Convert.ToString(objPGIDs);

                return strPGid;
            }
            catch (Exception)
            {
                return strPGid;
            }
        }
        public String GetPGIds(string UserId)
        {

            String _PGIds = String.Empty;

            if (!String.IsNullOrEmpty(UserId))
            {
                _PGIds = GetPGIDsMultiCompany(UserId);

            }



            if (_PGIds.Length == 0)
                _PGIds = "0";
            return _PGIds;


        }
        public String GetPGIdsSecurity(string UserId)
        {

            String _PGIds = String.Empty;

            if (!String.IsNullOrEmpty(UserId))
            {
                _PGIds = GetPGIDsMultiCompanySecurity(UserId);

            }



            if (_PGIds.Length == 0)
                _PGIds = "0";
            return _PGIds;


        }

        public string GetUserId(string prefix)
        {
            string userId = string.Empty;
            Utilities Utilities = new Utilities(_configuration);
            string loginDetails = Utilities.GetKeyInRedis(prefix + "LoginDetail", _configuration);

            if (!string.IsNullOrEmpty(loginDetails))
            {
                DataTable dt = JsonConvert.DeserializeObject<DataTable>(loginDetails);

                var results = from myRow in dt.AsEnumerable()
                              select myRow["UserId"].ToString();

                if (results.Any())
                {
                    userId = SoftronicCrypto.Decrypt(results.First(), Constant.passPhrase, Constant.saltValue);
                }
            }

            return userId;
        }

        public bool CheckPermission(string formId, string permission, string prefix)
        {
            if (string.IsNullOrEmpty(formId))
            {
                return false;
            }
            Utilities Utilities = new Utilities(_configuration);
            string userId = GetUserId(prefix);
            bool hasPermission = false;
            string companyId = Utilities.GetCompanyId(prefix);
            string applicationId = _configuration.GetSection("CorsSettings:ApplicationId").Value;

            string totalPermissionChunks = Utilities.GetUserRightsInRedisWithoutAsync($"{userId}{applicationId}{companyId}GenerateMenuTotalChunks");
            //string totalPermissionChunks = Utilities.GetUserRightsInRedisWithoutAsync(userId + "PharmaCRMv2" + companyId + "GenerateMenuTotalChunks");

            if (!string.IsNullOrEmpty(totalPermissionChunks))
            {
                for (int i = 1; i <= Convert.ToInt32(totalPermissionChunks); i++)
                {
                    string getPermissionChunks = Utilities.GetUserRightsInRedisWithoutAsync($"{userId}{applicationId}{companyId}{i}GenerateMenu");

                    //string getPermissionChunks = Utilities.GetUserRightsInRedisWithoutAsync(userId + "PharmaCRMv2" + companyId + i + "GenerateMenu");

                    if (!string.IsNullOrEmpty(getPermissionChunks))
                    {
                        DataTable dt = JsonConvert.DeserializeObject<DataTable>(getPermissionChunks);

                        switch (permission)
                        {
                            case "CanInsert":
                                var insertResults = from myRow in dt.AsEnumerable()
                                                    where myRow.Field<string>("FORMID").ToUpper() == formId.ToUpper()
                                                    select myRow["CanInsert"].ToString();

                                if (insertResults.Any() && insertResults.First() == "1")
                                {
                                    hasPermission = true;
                                }
                                break;

                            case "CanView":
                                var viewResults = from myRow in dt.AsEnumerable()
                                                  where myRow.Field<string>("FORMID").ToUpper() == formId.ToUpper()
                                                  select myRow["CANVIEW"].ToString();

                                if (viewResults.Any() && viewResults.First() == "1")
                                {
                                    hasPermission = true;
                                }
                                break;

                            case "CanEdit":
                                var editResults = from myRow in dt.AsEnumerable()
                                                  where myRow.Field<string>("FORMID").ToUpper() == formId.ToUpper()
                                                  select myRow["CanEdit"].ToString();

                                if (editResults.Any() && editResults.First() == "1")
                                {
                                    hasPermission = true;
                                }
                                break;

                            case "CanDelete":
                                var deleteResults = from myRow in dt.AsEnumerable()
                                                    where myRow.Field<string>("FORMID").ToUpper() == formId.ToUpper()
                                                    select myRow["CanDelete"].ToString();

                                if (deleteResults.Any() && deleteResults.First() == "1")
                                {
                                    hasPermission = true;
                                }
                                break;

                            case "CanProcessed":
                                var processedResults = from myRow in dt.AsEnumerable()
                                                       where myRow.Field<string>("FORMID").ToUpper() == formId.ToUpper()
                                                       select myRow["CanProcessed"].ToString();

                                if (processedResults.Any() && processedResults.First() == "1")
                                {
                                    hasPermission = true;
                                }
                                break;

                            case "CanViewReport":
                                var viewReportResults = from myRow in dt.AsEnumerable()
                                                        where myRow.Field<string>("FORMID").ToUpper() == formId.ToUpper()
                                                        select myRow["CanViewReport"].ToString();

                                if (viewReportResults.Any() && viewReportResults.First() == "1")
                                {
                                    hasPermission = true;
                                }
                                break;
                        }

                        if (hasPermission)
                        {
                            break;
                        }
                    }
                }
            }

            return hasPermission;
        }
        public bool CheckPermission(string formId, string permission, string prefix, String clientIP)
        {
            if (string.IsNullOrEmpty(formId))
            {
                return false;
            }
            Utilities Utilities = new Utilities(_configuration);
            string userId = GetUserId(prefix);
            bool hasPermission = false;
            string companyId = Utilities.GetCompanyId(clientIP);
            string applicationId = _configuration.GetSection("CorsSettings:ApplicationId").Value;

            string totalPermissionChunks = Utilities.GetUserRightsInRedisWithoutAsync($"{userId}{applicationId}{companyId}GenerateMenuTotalChunks");

            //string totalPermissionChunks = Utilities.GetUserRightsInRedisWithoutAsync(userId + "PharmaCRMv2" + companyId + "GenerateMenuTotalChunks");

            if (!string.IsNullOrEmpty(totalPermissionChunks))
            {
                for (int i = 1; i <= Convert.ToInt32(totalPermissionChunks); i++)
                {
                    string getPermissionChunks = Utilities.GetUserRightsInRedisWithoutAsync($"{userId}{applicationId}{companyId}{i}GenerateMenu");

                    //string getPermissionChunks = Utilities.GetUserRightsInRedisWithoutAsync(userId + "PharmaCRMv2" + companyId + i + "GenerateMenu");

                    if (!string.IsNullOrEmpty(getPermissionChunks))
                    {
                        DataTable dt = JsonConvert.DeserializeObject<DataTable>(getPermissionChunks);

                        switch (permission)
                        {
                            case "CanInsert":
                                var insertResults = from myRow in dt.AsEnumerable()
                                                    where myRow.Field<string>("FORMID").ToUpper() == formId.ToUpper()
                                                    select myRow["CanInsert"].ToString();

                                if (insertResults.Any() && insertResults.First() == "1")
                                {
                                    hasPermission = true;
                                }
                                break;

                            case "CanView":
                                var viewResults = from myRow in dt.AsEnumerable()
                                                  where myRow.Field<string>("FORMID").ToUpper() == formId.ToUpper()
                                                  select myRow["CANVIEW"].ToString();

                                if (viewResults.Any() && viewResults.First() == "1")
                                {
                                    hasPermission = true;
                                }
                                break;

                            case "CanEdit":
                                var editResults = from myRow in dt.AsEnumerable()
                                                  where myRow.Field<string>("FORMID").ToUpper() == formId.ToUpper()
                                                  select myRow["CanEdit"].ToString();

                                if (editResults.Any() && editResults.First() == "1")
                                {
                                    hasPermission = true;
                                }
                                break;

                            case "CanDelete":
                                var deleteResults = from myRow in dt.AsEnumerable()
                                                    where myRow.Field<string>("FORMID").ToUpper() == formId.ToUpper()
                                                    select myRow["CanDelete"].ToString();

                                if (deleteResults.Any() && deleteResults.First() == "1")
                                {
                                    hasPermission = true;
                                }
                                break;

                            case "CanProcessed":
                                var processedResults = from myRow in dt.AsEnumerable()
                                                       where myRow.Field<string>("FORMID").ToUpper() == formId.ToUpper()
                                                       select myRow["CanProcessed"].ToString();

                                if (processedResults.Any() && processedResults.First() == "1")
                                {
                                    hasPermission = true;
                                }
                                break;

                            case "CanViewReport":
                                var viewReportResults = from myRow in dt.AsEnumerable()
                                                        where myRow.Field<string>("FORMID").ToUpper() == formId.ToUpper()
                                                        select myRow["CanViewReport"].ToString();

                                if (viewReportResults.Any() && viewReportResults.First() == "1")
                                {
                                    hasPermission = true;
                                }
                                break;
                        }

                        if (hasPermission)
                        {
                            break;
                        }
                    }
                }
            }

            return hasPermission;
        }


        //public bool CheckPermission(string formId, string permission, string prefix)
        //{
        //    if (string.IsNullOrEmpty(formId))
        //    {
        //        return false;
        //    }

        //    string userId = GetUserId(prefix); // Assuming you have a method to get the user ID
        //    bool hasPermission = false;
        //    string companyId = Utilities.GetCompanyId();
        //    string totalPermissionChunks = Utilities.GetUserRightsInRedisWithoutAsync(userId + "PharmaCRMv2" + companyId + "GenerateMenuTotalChunks");

        //    if (!string.IsNullOrEmpty(totalPermissionChunks))
        //    {
        //        for (int i = 1; i <= Convert.ToInt32(totalPermissionChunks); i++)
        //        {
        //            string getPermissionChunks = Utilities.GetUserRightsInRedisWithoutAsync(userId + "PharmaCRMv2" + companyId + i + "GenerateMenu");

        //            if (!string.IsNullOrEmpty(getPermissionChunks))
        //            {
        //                DataTable dt = JsonConvert.DeserializeObject<DataTable>(getPermissionChunks);

        //                switch (permission)
        //                {
        //                    case "CanInsert":
        //                        hasPermission = CheckPermission(dt, formId, "CanInsert");
        //                        break;
        //                    case "CanView":
        //                        hasPermission = CheckPermission(dt, formId, "CANVIEW");
        //                        break;
        //                    case "CanEdit":
        //                        hasPermission = CheckPermission(dt, formId, "CanEdit");
        //                        break;
        //                    case "CanDelete":
        //                        hasPermission = CheckPermission(dt, formId, "CanDelete");
        //                        break;
        //                    case "CanProcessed":
        //                        hasPermission = CheckPermission(dt, formId, "CanProcessed");
        //                        break;
        //                    case "CanViewReport":
        //                        hasPermission = CheckPermission(dt, formId, "CanViewReport");
        //                        break;
        //                    default:
        //                        // Handle other permissions as needed
        //                        break;
        //                }

        //                if (hasPermission)
        //                {
        //                    break;
        //                }
        //            }
        //        }
        //    }

        //    return hasPermission;
        //}

        //private bool CheckPermission(DataTable dt, string formId, string permissionColumn)
        //{
        //    var results = from myRow in dt.AsEnumerable()
        //                  where myRow.Field<string>("FORMID").ToUpper() == formId.ToUpper()
        //                  select myRow[permissionColumn].ToString();

        //    return results.Any(result => result == "1");
        //}



        private string SetValues(string _UserId, string _UserIdCode, string _CompanyId, string _CompanyName, string _Culture, string Application, string _prefix)
        {
            string Code = _CompanyId;
            Utilities utilities = new Utilities(_configuration);
            string _RedirectLink = string.Empty;
            string strEmpId = string.Empty, strPGId = string.Empty, strEmpName = string.Empty,
            strEmpIdRole = string.Empty, strPrefix = string.Empty;
            string CCode = _CompanyId;

            strPrefix = _prefix;
            string applicationId = _configuration.GetSection("CorsSettings:ApplicationId").Value;

            if (!LoginComponent.GetUserData($"N'{_UserId.ToUpper()}'", _CompanyId, out strEmpId, out strPGId, out strEmpName, out strEmpIdRole))
            {
                _RedirectLink = "ErrorPageUnSuccessfulMapping";
                return _RedirectLink;
            }

            try
            {
                string _TotalMenuChunks = utilities.GetTotalChunksInRedis($"{_UserId}{applicationId}{_CompanyId}GenerateMenuTotalChunks", _configuration);

                //string _TotalMenuChunks = utilities.GetTotalChunksInRedis($"{_UserId}PharmaCRMv2{_CompanyId}GenerateMenuTotalChunks",_configuration);

                if (string.IsNullOrEmpty(_TotalMenuChunks))
                //if (1==1)
                {
                    LoginComponent logComp = new LoginComponent(_configuration);

                    DataTable dtMenu = logComp.GetMenuData(applicationId, _UserId, _CompanyId, _Culture, _configuration);

                    //DataTable dtMenu = logComp.GetMenuData("PharmaCRMv2", _UserId, _CompanyId, _Culture,_configuration);

                    DataTable dtSubMenu = new DataTable();

                    int _totalChunksMenu = 0;

                    if (dtMenu != null && dtMenu.Rows.Count > 0)
                    {
                        if (utilities.RemoveAllKeyInRedis($"{_UserId}{applicationId}{_CompanyId}", _configuration))

                        //if (utilities.RemoveAllKeyInRedis($"{_UserId}PharmaCRMv2{_CompanyId}",_configuration))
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
                                utilities.SetUserRightsInRedis("GenerateMenu", JSONresultGenerateMenu, $"{_UserId}{applicationId}{_CompanyId}{i}");

                                //utilities.SetUserRightsInRedis("GenerateMenu", JSONresultGenerateMenu, $"{_UserId}PharmaCRMv2{_CompanyId}{i}");
                                _skip = _skip + 100;

                                if (_reminder != 0)
                                {
                                    if (_skip == totalRows)
                                    {
                                        i = i + 1;
                                        _GenerateMenu = dtMenu.AsEnumerable().Skip(_skip).Take(_reminder).CopyToDataTable();
                                        JSONresultGenerateMenu = JsonConvert.SerializeObject((DataTable)_GenerateMenu);
                                        utilities.SetUserRightsInRedis("GenerateMenu", JSONresultGenerateMenu, $"{_UserId}{applicationId}{_CompanyId}{i}");


                                        //utilities.SetUserRightsInRedis("GenerateMenu", JSONresultGenerateMenu, $"{_UserId}PharmaCRMv2{_CompanyId}{i}");
                                    }
                                }

                                _totalChunksMenu = i;
                            }
                            utilities.SetUserRightsInRedis("GenerateMenuTotalChunks", _totalChunksMenu.ToString(), $"{_UserId}{applicationId}{_CompanyId}");

                            //utilities.SetUserRightsInRedis("GenerateMenuTotalChunks", _totalChunksMenu.ToString(), $"{_UserId}PharmaCRMv2{_CompanyId}");
                        }
                        else
                        {
                            string JSONresultGenerateMenu = JsonConvert.SerializeObject(dtMenu);
                            utilities.SetUserRightsInRedis("GenerateMenu", JSONresultGenerateMenu, $"{_UserId}{applicationId}{_CompanyId}1");
                            utilities.SetUserRightsInRedis("GenerateMenuTotalChunks", "1", $"{_UserId}{applicationId}{_CompanyId}");


                            // utilities.SetUserRightsInRedis("GenerateMenu", JSONresultGenerateMenu, $"{_UserId}PharmaCRMv2{_CompanyId}1");
                            // utilities.SetUserRightsInRedis("GenerateMenuTotalChunks", "1", $"{_UserId}PharmaCRMv2{_CompanyId}");
                        }
                    }
                }
            }
            catch (Exception excp)
            {
                _RedirectLink = $"ErrorPage.aspx?qsAccess=PermissionsNotSet&err={excp.Message}";
                return _RedirectLink;
            }

            DataTable dtOthers = new DataTable();
            dtOthers.Columns.Add("UICulture", typeof(string));
            dtOthers.Columns.Add("Culture", typeof(string));
            dtOthers.Columns.Add("UserIdCode", typeof(string));
            dtOthers.Columns.Add("UserId", typeof(string));
            dtOthers.Columns.Add("userid", typeof(string));
            dtOthers.Columns.Add("FileName", typeof(string));
            dtOthers.Columns.Add("FilePath", typeof(string));
            dtOthers.Columns.Add("CompanyId", typeof(string));
            dtOthers.Columns.Add("CompanyName", typeof(string));
            dtOthers.Columns.Add("CompanyName_UserWise", typeof(string));
            dtOthers.Columns.Add("BaseCompanyId", typeof(string));
            dtOthers.Columns.Add("EmpId", typeof(string));
            dtOthers.Columns.Add("PGid", typeof(string));
            dtOthers.Columns.Add("PGIDS", typeof(string));
            dtOthers.Columns.Add("EmpName", typeof(string));
            dtOthers.Columns.Add("Logo", typeof(string));
            dtOthers.Columns.Add("UserRole", typeof(string));

            string CompanyName = Utilities.GetScalarSecurityData($"Select ISNULL(LTRIM(RTRIM(CompanyShortName)), '') from vCompanyManagement WHERE CCode = {_CompanyId}").ToString();
            string CompanyName_UserWise = string.Empty;
            string _GetBaseCompanyId = Utilities.GetScalarSecurityData($"Select BaseCompanyId from EXTERNAL_SECURITY_AssociatedCompanies WHERE AssociatedCompanyId = {_CompanyId}").ToString();

            if (!string.IsNullOrEmpty(CompanyName))
            {
                // Additional logic related to CompanyName if needed
            }
            dtOthers.Rows.Add(_Culture, _Culture, _UserIdCode, _UserId, _UserId,
                              $"{_UserId.Trim()}.xml", "", Convert.ToString(Convert.ToInt32(_CompanyId.Trim())),
                              CompanyName, CompanyName_UserWise, _GetBaseCompanyId, strEmpId.Trim(), "",
                              GetPGIdsSecurity(_UserId), strEmpName.Trim(), "", strEmpIdRole);

            string JSONresult;
            JSONresult = JsonConvert.SerializeObject(dtOthers);
            utilities.SetKeyInRedisAsyncs("OtherData", JSONresult, strPrefix);

            _RedirectLink = "MainPage.aspx";
            utilities.SetKeyInRedisAsyncs("IsLogin", "true", _prefix);

            return _RedirectLink;
        }

        //public async Task<DataTable> GetMenuDataAsync(string _ApplicationCode, string _Param_LoginUserId, string _CCode, string _LoginCulture)
        //{
        //    DataSet ds = new DataSet();
        //    try
        //    {
        //        DataServices dataservice = new DataServices(_configuration);
        //        StringBuilder sbr = new StringBuilder();
        //        string result = string.Empty;

        //        sbr.Append("EXEC sp_Security_GetFormRightsForUser @ApplicationCode  = '" + _ApplicationCode + "',  @Param_LoginUserId  = '" + _Param_LoginUserId + "',  @CCode = '" + _CCode + "',@separatorRequired  = 0, @LoginCulture  = '" + _LoginCulture + "'");
        //        result = await dataservice.ExecuteReaderAsync(Convert.ToString(sbr), ref ds);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle the exception appropriately
        //    }
        //    return ds.Tables[0];
        //}



        public string[] GetFormName(string _FormPath, string _Prefix)
        {
            Utilities Utilities = new Utilities(_configuration);
            _FormPath = _FormPath.Substring(1);
            string Prefix = _Prefix;// Utilities.GetPrefix(_Prefix);
            string _UserId = GetUserId(Prefix); //"moiz.ismaili"; //
            string[] _FormName = new string[2];
            string _CompanyId = Utilities.GetCompanyId(_Prefix);

            string applicationId = _configuration.GetSection("CorsSettings:ApplicationId").Value;
            string _TotalPermissionChunks = Utilities.GetUserRightsInRedisWithoutAsync($"{_UserId}{applicationId}{_CompanyId}GenerateMenuTotalChunks");
            // string _TotalPermissionChunks = Utilities.GetUserRightsInRedisWithoutAsync(_UserId + "PharmaCRMv2" + _CompanyId + "GenerateMenuTotalChunks");

            if (!String.IsNullOrEmpty(_TotalPermissionChunks))
            {
                for (int i = 1; i <= Convert.ToInt32(_TotalPermissionChunks); i++)
                {
                    string _GetPermissionChunks = Utilities.GetUserRightsInRedisWithoutAsync($"{_UserId}{applicationId}{_CompanyId}{i}GenerateMenu");

                    //                    string _GetPermissionChunks = Utilities.GetUserRightsInRedisWithoutAsync(_UserId + "PharmaCRMv2" + _CompanyId + i + "GenerateMenu");

                    if (!String.IsNullOrEmpty(_GetPermissionChunks))
                    {
                        DataTable dt = (DataTable)JsonConvert.DeserializeObject(_GetPermissionChunks, (typeof(DataTable)));

                        if (!string.IsNullOrEmpty(_FormPath) && _FormPath == "Favourites/favourite")
                        {
                            string[] FormId = _FormPath.Split('/');

                            var results = from myRow in dt.AsEnumerable()
                                          where myRow.Field<string>("FormId").ToLower() == FormId[0].ToLower().ToString()
                                          select myRow["Description"].ToString();

                            if (Convert.ToInt32(results.Count()) != 0)
                            {
                                foreach (string Name in results)
                                {
                                    _FormName[0] = Name;
                                    _FormName[1] = "Favourites";
                                }
                                break;
                            }
                        }
                        else
                        {
                            var results = from myRow in dt.AsEnumerable()
                                          where myRow.Field<string>("FORMPATH").ToLower() == _FormPath.ToLower()
                                          select myRow["Description"].ToString();

                            if (Convert.ToInt32(results.Count()) != 0)
                            {
                                foreach (string Name in results)
                                {
                                    _FormName[0] = Name;
                                }
                                //break;
                            }

                            var results2 = from myRow in dt.AsEnumerable()
                                           where myRow.Field<string>("FORMPATH").ToLower() == _FormPath.ToLower()
                                           select myRow["FormId"].ToString();

                            if (Convert.ToInt32(results2.Count()) != 0)
                            {
                                foreach (string Name in results2)
                                {
                                    _FormName[1] = Name;
                                }
                                break;
                            }
                        }
                    }
                }
            }
            return _FormName;
        }


        public string GetLogOut(string clientIP)
        {
            Utilities Utilities = new Utilities(_configuration);
            try
            {
                string msg = "Prefix not found";
                string prefix = Utilities.GetPrefix(clientIP);
                string userId = Utilities.GetUserid(clientIP);

                if (!string.IsNullOrEmpty(prefix) && !string.IsNullOrEmpty(userId))
                {
                    Utilities.RemoveAllKeyInRedis(prefix, _configuration);

                    // Remove specific keys
                    Utilities.RemoveKeyInRedis(prefix + "LoginDetail");
                    Utilities.RemoveKeyInRedis(prefix + "DecryptLoginDetail");
                    Utilities.RemoveKeyInRedis(prefix + "KeepMeSignin");
                    Utilities.RemoveKeyInRedis(userId + "ReportFormatData");

                    Utilities.RemoveAllKeyInRedis(prefix, _configuration);

                    DataServices ds = new DataServices(_configuration);
                    object obj = new object();
                    ds.ExecuteStatement($"Delete FROM tblUniqueKeyForRedis Where UniqueKey='{prefix}'", ref obj, 2);

                    msg = "Successful";
                }

                return msg;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        private static string GenerateToken(DASMobileLogin user)
        {
            var jwtKey = _configuration["Jwt:Key"];

            if (jwtKey.Length < 32)
            {
                var keyBytes = new byte[32];
                using (var rng = new RNGCryptoServiceProvider())
                {
                    rng.GetBytes(keyBytes);
                }
                jwtKey = Convert.ToBase64String(keyBytes);
                _configuration["Jwt:Key"] = jwtKey;
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(_configuration["Jwt:Issuer"], _configuration["Jwt:Issuer"], null, expires: DateTime.Now.AddMinutes(30), signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


        private string GenerateUniqueKey(string _UserId)
        {
            Guid g = Guid.NewGuid();
            string GuidString = Convert.ToBase64String(g.ToByteArray());
            GuidString = GuidString.Replace("=", "");
            GuidString = GuidString.Replace("+", "");
            GuidString = Sha256(GuidString);

            return GuidString;
        }
        public string Sha256(string randomString)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] crypto = sha256.ComputeHash(Encoding.UTF8.GetBytes(randomString));
                StringBuilder hash = new StringBuilder();

                foreach (byte theByte in crypto)
                {
                    hash.Append(theByte.ToString("x2"));
                }

                return hash.ToString();
            }
        }

        public DASMobileLogin AuthenticateUserForMobileLogin(string username, string password)
        {
            LogHelper.Info("In AuthenticateUserForMobileLogin Method");
            string SecurityconnectionString = _configuration.GetConnectionString("SecurityConnectionString");
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            LogHelper.Info("security connectionString : " + SecurityconnectionString);
            LogHelper.Info("pharmaCRM ConnectionString : " + connectionString);
            
            DASMobileLogin securityUserData = new DASMobileLogin();
            securityUserData.formAttributes = new List<FormAttributes>();
            password = SoftronicCrypto.Encrypt(password, password, username.ToLower());

            using (SqlConnection con = new SqlConnection(SecurityconnectionString))
            {
                string GetUserSP = "SP_EXTERNAL_SECURITY_USERMAPPING";
                string Db = "HCMS";
                SqlCommand cmd = new SqlCommand(GetUserSP, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DBName", Db);
                cmd.Parameters.AddWithValue("@UserId", username);

                con.Open();
                SqlDataReader GetUserReader = cmd.ExecuteReader();

                if (GetUserReader.Read())
                {
                    securityUserData.UserId = GetUserReader.TryGetValue<string>("UserID");
                    securityUserData.UserName = GetUserReader.TryGetValue<string>("Username");
                    securityUserData.Password = GetUserReader.TryGetValue<string>("Password");
                    securityUserData.EmployeeId = GetUserReader.TryGetValue<int>("EmpId");
                    securityUserData.Name = GetUserReader.TryGetValue<string>("FullName");
                    securityUserData.DelFlag = GetUserReader.TryGetValue<string>("DelFlag");

                }
                GetUserReader.Close();
                if (securityUserData.DelFlag == "Y") {
                    securityUserData.ErrorMessage = ConstantMessages.LOCK_ACCOUNT;
                    return securityUserData;
                }

                if (string.Equals(securityUserData.UserId, username, StringComparison.OrdinalIgnoreCase) && securityUserData.Password == password)
                {
                    using (SqlConnection con1 = new SqlConnection(connectionString))
                    {
                        string GetEmployeeData = "DD_SP_GetEmployeeData";

                        SqlCommand cmd1 = new SqlCommand(GetEmployeeData, con1);
                        cmd1.CommandType = CommandType.StoredProcedure;
                        cmd1.Parameters.AddWithValue("@EmployeeId", securityUserData.EmployeeId);

                        con1.Open();
                        SqlDataReader GetEmployeeReader = cmd1.ExecuteReader();

                        if (GetEmployeeReader.Read())
                        {
                            securityUserData.Name = GetEmployeeReader.TryGetValue<string>("Name");
                            securityUserData.Email = GetEmployeeReader.TryGetValue<string>("Email");
                            securityUserData.Mobile = GetEmployeeReader.TryGetValue<string>("Mobile");
                            securityUserData.Designation = GetEmployeeReader.TryGetValue<string>("Designation");
                            securityUserData.City = GetEmployeeReader.TryGetValue<string>("city");
                            securityUserData.DepartmentId = GetEmployeeReader.TryGetValue<int>("TeamId");
                            securityUserData.DepartmentName = GetEmployeeReader.TryGetValue<string>("TeamName");
                        }
                        GetEmployeeReader.Close();

                        string GetClosingLastMonth = "SELECT TOP 1 * FROM ss_DataImport_Log ORDER BY FinalizationDate DESC";
                        SqlCommand cmd2 = new SqlCommand(GetClosingLastMonth, con1);
                        SqlDataReader closingMonthReader = cmd2.ExecuteReader();
                        if (closingMonthReader.Read())
                        {
                            securityUserData.LastCLosingMonth = closingMonthReader.TryGetValue<DateTime>("FinalizationDate");
                        }
                        closingMonthReader.Close();

                        //Get UserId Or Company Code
                        string UserId = string.Empty;
                        string CompCode = string.Empty;

                        string _loginDetailSP = $"Select top 1 * From UserMapping Where EmployeeId = '{securityUserData.EmployeeId}'";
                        SqlCommand _loginDetailcmd = new SqlCommand(_loginDetailSP, con);
                        SqlDataReader _loginDetailReader = _loginDetailcmd.ExecuteReader();
                        if (_loginDetailReader.Read())
                        {
                            UserId = _loginDetailReader.TryGetValue<string>("UserId");
                            CompCode = _loginDetailReader.TryGetValue<string>("CCode");
                        }
                        _loginDetailReader.Close();
                        string ApplicationCode = _configuration.GetSection("CorsSettings:ApplicationIdMobile").Value;
                        //For User form Rights Bind
                        string FormIdClause = "Fm.FormId in ('Projects', 'DAS', 'DASConsent', 'ProofofReceipt', 'UnderperformingDASReviews')";
                        string _SPName = "SP_DD_GetFormMenuAndRights";
                        SqlCommand rightsCmd = new SqlCommand(_SPName , con);
                        rightsCmd.CommandType = CommandType.StoredProcedure;
                        DataTable dt = new DataTable();
                        rightsCmd.Parameters.AddWithValue("@FormIdClause", FormIdClause);
                        rightsCmd.Parameters.AddWithValue("@UserId", UserId);
                        rightsCmd.Parameters.AddWithValue("@CCode", CompCode);
                        rightsCmd.Parameters.AddWithValue("@ApplicationCode", ApplicationCode);
                        SqlDataReader sda = rightsCmd.ExecuteReader();
                        dt.Load(sda);
                        if (dt != null && dt.Rows.Count > 0)
                        {
                            securityUserData.formAttributes = dt.AsEnumerable().Select(row => new FormAttributes
                            {
                                FormId = row.Field<string>("FormId"),
                                Ccode = row.Field<string>("Ccode"),
                                UserId = row.Field<string>("UserId"),
                                Module = row.Field<string>("Module"),
                                Description = row.Field<string>("Description"),
                                AddMode = row.Field<string>("AddMode") == "0" ? false : true,
                                EditMode = row.Field<string>("EditMode") == "0" ? false : true,
                                DeleteMode = row.Field<string>("DeleteMode") == "0" ? false : true,
                                ViewMode = row.Field<string>("ViewMode") == "0" ? false : true
                            }).ToList();
                        }
                    }
                    ProductComponent pc = new ProductComponent(_configuration);
                    var designationId = pc.GetDsgIdAgainstEmpIdAsync(securityUserData.EmployeeId).Result;
                    securityUserData.DesignationId = designationId ?? string.Empty;
                }
                else if (string.IsNullOrEmpty(securityUserData.UserName) && string.IsNullOrEmpty(securityUserData.Password))
                {
                    securityUserData.ErrorMessage = ConstantMessages.INVALID_USERNAME;
                }
                else if (string.IsNullOrEmpty(securityUserData.UserName))
                {
                    securityUserData.ErrorMessage = ConstantMessages.INVALID_USERNAME;
                }
                else if (!string.IsNullOrEmpty(securityUserData.Password) && !securityUserData.Password.Equals(password))
                {
                    securityUserData.ErrorMessage = ConstantMessages.INVALID_PASSWORD;
                }
            }

            return securityUserData;
        }

        public SaveFCMToken SaveLoginSession(RefreshTokenRequest updatedToken, string userId, int empId, string newJwtToken, int deviceType)
        {
            string connectionString = _configuration.GetConnectionString("connectionString");
            SaveFCMToken response = new SaveFCMToken();
            DeleteLogoutSession(updatedToken.UDID);

            using (TransactionScope scope = new TransactionScope())
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string query = "DD_SP_SaveFcmTokenAndUserDetails";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@userId", userId);
                            cmd.Parameters.AddWithValue("@FcmToken", updatedToken.UpdatedFcmToken);
                            cmd.Parameters.AddWithValue("@Udid", updatedToken.UDID);
                            cmd.Parameters.AddWithValue("@EmpId", empId);
                            cmd.Parameters.AddWithValue("@Token", newJwtToken);
                            cmd.Parameters.AddWithValue("@DeviceType", deviceType);
                            cmd.ExecuteNonQuery();
                        }

                        string selectQuery = @"SELECT TOP 1 * FROM DAS_DD_SaveFCMToken ORDER BY Id DESC";
                        using (SqlCommand selectCmd = new SqlCommand(selectQuery, con))
                        {
                            using (SqlDataReader reader = selectCmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    response = new SaveFCMToken
                                    {
                                        UserId = reader.TryGetValue<string>("UserId"),
                                        FcmToken = reader.TryGetValue<string>("FCM_Token"),
                                        Udid = reader.TryGetValue<string>("UDID"),
                                        EmpId = reader.TryGetValue<int>("EmpId"),
                                        JwtToken = reader.TryGetValue<string>("Token"),
                                        LoginTime = reader.TryGetValue<DateTime>("LoginTime"),
                                        DeviceType = reader.TryGetValue<int>("DeviceType")
                                    };
                                }
                            }
                        }
                    }


                    UserLoggedIn("Das_MobileLogin", "Y", userId , updatedToken.UDID);
                    scope.Complete();

                }
                catch (Exception ex)
                {
                    throw new Exception("An error occurred while saving FCM token.", ex);
                }
            }

            return response;
        }

        public bool UserLoggedIn(string appId , string loggedIn , string loginUser , string udId)
        {
            bool isvalid = false;
            try
            {
                if (Convert.ToInt32(CheckifLoggedOut(udId, appId, Convert.ToString(loggedIn), loginUser)) < 1)
                {

                    string Query = "Insert Into DAS_DDSecurityLogs (LoginDateTime , LoginUserId ,AppId , IsLogin , UdId) Values (GetDate() , @LoginUser , @AppId , @LoggedIn , @UdId)";
                    using (var connection = new SqlConnection(_configuration.GetConnectionString("ConnectionString")))
                    {
                        // Create the command with the SQL query
                        using (var command = new SqlCommand(Query, connection))
                        {
                            // Add parameters to the command
                            command.Parameters.AddWithValue("@LoginUser", loginUser ?? (object)DBNull.Value);
                            command.Parameters.AddWithValue("@UdId", udId);
                            command.Parameters.AddWithValue("@AppId", appId ?? (object)DBNull.Value);
                            command.Parameters.AddWithValue("@LoggedIn", loggedIn);

                            // Open the connection
                            connection.Open();

                            // Execute the command
                            command.ExecuteNonQuery();
                        }
                    }
                    isvalid = true;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(String.Format("{0} {1}", "User LoggedIn Error :", ex.Message), ex);
            }
            return isvalid;
        }

        public int CheckifLoggedOut(string udId, string appId, string loggedIn, string loginUser)
        {
            int ATCOunt = 0;
            try
            {
                string Query = $"Select Count(*) From DAS_DDSecurityLogs Where UdId = '{udId}' AND LoggedIn = '{loggedIn}' AND AppId = '{appId}' AND LoginUserId = '{loginUser}'";
                using (var con = new SqlConnection(_configuration.GetConnectionString("ConnectionString")))
                {
                    SqlCommand cmd = new SqlCommand(Query, con);

                    con.Open();
                    ATCOunt = (int)cmd.ExecuteScalar();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(String.Format("{0} {1}", "Check if LoggedOut Error :", ex.Message), ex);
            }
            return ATCOunt;
        }

        public int DeleteLogoutSession(string udid)
        {
            string connectionString = _configuration.GetConnectionString("connectionString");
            int rowsAffected = 0;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _sp = "DD_SP_DeleteLogoutSession";
                SqlCommand cmd = new SqlCommand(_sp, con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                cmd.Parameters.AddWithValue("@UDID", udid);

                rowsAffected = cmd.ExecuteNonQuery();
            }

            UserLoggedOut(udid, "Das_MobileLogin");
            return rowsAffected;
        }
        public bool UserLoggedOut( string UdId , string appId)
        {
            bool isvalid = false;
            DataTable dt = new DataTable();
            try
            {
                if (Convert.ToInt32(CheckifLoggedIn(appId, UdId)) > 0)
                {
                    string Query = $"Select top(1) * From DAS_DDSecurityLogs Where LogoutdateTime IS NULL AND AppId = '{appId}' AND UdId = '{UdId}' AND IsLogin = 'Y' Order by LoginDateTime desc";

                    using (var connection = new SqlConnection(_configuration.GetConnectionString("ConnectionString")))
                    {
                        connection.Open();
                        // Create the command with the SQL query
                        using (var command = new SqlCommand(Query, connection))
                        {
                            using (SqlDataAdapter da = new SqlDataAdapter(command))
                            {
                                da.Fill(dt);
                            }
                            if (dt != null && dt.Rows.Count > 0)
                            {
                                int? id = dt.Rows[0]["Id"] != DBNull.Value ? Convert.ToInt32(dt.Rows[0]["Id"]) : (int?)null;
                                string UpdateQuery = $"Update DAS_DDSecurityLogs Set LogoutdateTime = GetDate() , IsLogin = 'N' Where Id = '{id}'";
                                command.CommandText = UpdateQuery;
                                int res = command.ExecuteNonQuery();
                                if (res > 0)
                                    isvalid = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error(String.Format("{0} {1}", "User LoggedOut Error :", ex.Message), ex);
            }
            return isvalid;
        }

        public int CheckifLoggedIn(string appId, string UdId)
        {
            int AtCount = 0;
            try
            {
                string Query = $"Select Count(*) From DAS_DDSecurityLogs Where AppId = '{appId}'  AND  UdId = '{UdId}'";
                using (var con = new SqlConnection(_configuration.GetConnectionString("ConnectionString")))
                {
                    SqlCommand cmd = new SqlCommand(Query, con);

                    con.Open();
                    AtCount = (int)cmd.ExecuteScalar();
                    con.Close();
                }

            }
            catch (Exception ex)
            {
                LogHelper.Error(String.Format("{0} {1}", "Check if LoggedIn Error :", ex.Message), ex);
            }

            return AtCount;
        }

        public string GetRole(string designation)
        {
            string[] names = designation.Split(' ');

            StringBuilder initials = new StringBuilder();

            foreach (string name in names)
                if (!string.IsNullOrEmpty(name))
                    initials.Append(name[0]);

            return initials.ToString().ToLower();
        }
        public List<EmployeeDataResponse> GetRole()
        {
            List <EmployeeDataResponse> emp = new List<EmployeeDataResponse>();
            string connectionString = _configuration.GetConnectionString("connectionString");
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _sp = "DD_SP_GetUserDetails";
                SqlCommand cmd = new SqlCommand(_sp, con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                using (SqlCommand selectCmd = new SqlCommand(_sp, con))
                {
                    using (SqlDataReader reader = selectCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            EmployeeDataResponse model = new EmployeeDataResponse();
                            model.EmployeeId = reader.TryGetValue<int>("EmpId").ToString();
                            model.EmployeeName = reader.TryGetValue<string>("Name");
                            model.EmployeeRole = reader.TryGetValue<string>("Role").ToLower();

                            emp.Add(model);
                        }
                    }
                }
            }

            return emp;
        }

        public bool LogPageAccessActivity(LogUserActivityRequest request) {

            try
            {
                string connectionString = _configuration.GetConnectionString("SecurityConnectionString");

                string storedProcedureName = "SP_SaveApplicationAccessLog";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(storedProcedureName, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Param_UserId", request.UserId);
                    cmd.Parameters.AddWithValue("@Param_UserEmpId", request.UserEmpId);
                    cmd.Parameters.AddWithValue("@Param_appRelativeVirtualPath", request.AppRelativeVirtualPath);
                    cmd.Parameters.AddWithValue("@Param_LoginCompanyId", request.LoginCompanyId);
                    cmd.Parameters.AddWithValue("@Param_AppCode", request.AppCode);
                    cmd.Parameters.AddWithValue("@Param_EntTerminal", request.EntTerminal);
                    cmd.Parameters.AddWithValue("@Param_EntTerminalIP", request.EntTerminalIP);
                    cmd.Parameters.AddWithValue("@Param_EntDevice", request.EntDevice);
                    cmd.Parameters.AddWithValue("@Param_MachineId", request.MachineId);
                    cmd.Parameters.AddWithValue("@Param_GeoLocation", request.GeoLocation);
                    cmd.Parameters.AddWithValue("@Param_DevicePlatform", request.DevicePlatform);
                    cmd.Parameters.AddWithValue("@Param_Model", request.Model);
                    cmd.Parameters.AddWithValue("@Param_Manufacturer", request.Manufacturer);
                    cmd.Parameters.AddWithValue("@Param_Version", request.Version);
                    con.Open();

                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                LogHelper.Error(String.Format("{0} {1}", "Unable to TRACK ACTIVITY Error :", ex.Message), ex);
                return false;
            }
        }
        public PasswordPoliciesData FetchPasswordRetries()
        {
            string connectionString = _configuration.GetConnectionString("connectionString");
            string _sp = "DD_SP_GetPasswordPolicies";
            PasswordPoliciesData data = new PasswordPoliciesData();
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(_sp, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            data.PolicyLoginTimer = reader.TryGetValue<int>("PolicyLoginTimer");
                            data.InvalidLoginTries = reader.TryGetValue<int>("InvalidLoginTries");
                        }
                    }
                }
                return data;
            }
            catch (Exception ex)
            {
                LogHelper.Error(String.Format("{0} {1}", "Unable to TRACK ACTIVITY Error :", ex.Message), ex);
                return null;
            }
        }

        public bool LockUserAccount(string userId)
        {

            try
            {
                string connectionString = _configuration.GetConnectionString("ConnectionString");

                DASMobileLogin securityUserData = new DASMobileLogin();
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string GetUserSP = "DD_SP_GetUserAccountDetails";
                    SqlCommand cmd = new SqlCommand(GetUserSP, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    con.Open();
                    SqlDataReader GetUserReader = cmd.ExecuteReader();

                    if (GetUserReader.Read())
                    {
                        securityUserData.UserId = GetUserReader.TryGetValue<string>("UserID");
                    }
                    GetUserReader.Close();
                }
                if (!string.IsNullOrEmpty(securityUserData.UserId))
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string query = "DD_SP_LockUserAccount";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@UserID", securityUserData.UserId.ToString());
                        cmd.Parameters.AddWithValue("@Delflag", "Y");
                        cmd.Parameters.AddWithValue("@DisabledFrom", "Invalid Tries");
                        cmd.Parameters.AddWithValue("@ENTUser", userId.ToString());
                        cmd.Parameters.AddWithValue("@ENTDateTime", DateTime.Now.ToLocalTime());
                        cmd.Parameters.AddWithValue("@ENTTerminal", System.Net.Dns.GetHostName());
                        cmd.Parameters.AddWithValue("@EntTerminalIP", "");

                        cmd.ExecuteNonQuery();

                    }
                }
                return true;

            }
            catch (Exception)
            {

                return false;
            }
        }

        public bool PasswordExpiryPolicy(string userId, string password)
        {
            bool allow = true;
            bool notallowed = false;
            string diffquery = "Select PwdExpiryDays, AlertDays, RestrictLogin," +
                                "(select DATEDIFF (day,(select PwdUPDDateTime from Users where UserID ='" + userId + "')," +
                                "[dbo].[fn_General_GetLocalDateTime]())) as DateDifference, (SELECT DATEADD(DAY, (select CONVERT(int, '-'+convert(varchar(10)," +
                                "(select AlertDays from PasswordPolicies )))), (DATEADD(day,(select PwdExpiryDays from PasswordPolicies)," +
                                "(select PwdUPDDateTime from Users where UserID ='" + userId + "'))))) AS PromptDate," +
                                "(select DATEADD(day,(select PwdExpiryDays from PasswordPolicies), " +
                                "(select PwdUPDDateTime from Users where UserID ='" + userId + "'))) as ExpiryDate, " +
                                "(select DATEDIFF (day, [dbo].[fn_General_GetLocalDateTime](), (select DATEADD(day,(select PwdExpiryDays from PasswordPolicies)," +
                                "(select PwdUPDDateTime from Users where UserID ='" + userId + "'))))) as DaysLeft from PasswordPolicies";
            string connectionString = _configuration.GetConnectionString("SecurityConnectionString");
            SqlConnection connectionpolicy = new SqlConnection(connectionString);
            connectionpolicy.Open();
            try
            {
                DataTable dt = new DataTable();
                SqlCommand command = new SqlCommand(diffquery, connectionpolicy);
                SqlDataAdapter adp = new SqlDataAdapter(diffquery, connectionpolicy);
                command.ExecuteNonQuery();
                adp.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0]["PwdExpiryDays"].ToString() == "")
                    {
                        return allow;
                    }
                    else if (dt.Rows[0]["PwdExpiryDays"].ToString() != "")
                    {
                        if (dt.Rows[0]["ExpiryDate"].ToString() == "")
                        {
                            return allow;
                        }
                        else if (DateTime.Now.Date > Convert.ToDateTime(dt.Rows[0]["ExpiryDate"]))// Convert.ToInt32(dt.Rows[0]["DateDifference"]) > Convert.ToInt32(dt.Rows[0]["PwdExpiryDays"]))
                        {
                            if (dt.Rows[0]["RestrictLogin"].ToString() == "True")
                            {
                                return notallowed;
                            }
                            else if (dt.Rows[0]["RestrictLogin"].ToString() == "False")
                            {
                                return allow;
                            }
                        }
                        else if (DateTime.Now.Date < Convert.ToDateTime(dt.Rows[0]["ExpiryDate"])) //Convert.ToInt32(dt.Rows[0]["DateDifference"]) < Convert.ToInt32(dt.Rows[0]["PwdExpiryDays"]))
                        {
                            return allow;
                        }

                    }
                }
                else
                    return allow;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                connectionpolicy.Close();
            }
            return true;
            ///end of Password Expiry Policy check.
        }

        public bool CheckIPConfigExists(string ip, string userId, string cCode, bool isValidationCheck)
        {
            bool isExist = false;

            try
            {
                // If the user is an admin and validation check is not required
                if (userId.Equals("Admin", StringComparison.OrdinalIgnoreCase) && !isValidationCheck)
                {
                    return true;
                }

                string connectionString = _configuration.GetConnectionString("SecurityConnectionString");

                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    if (isValidationCheck)
                    {
                        // SQL query to check if IP and CCode exist
                        string query = @" SELECT COUNT(1) FROM tblIPConfiguration WHERE IPAddress = @IPAddress AND CCode = @CCode";

                        using (var command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@IPAddress", ip);
                            command.Parameters.AddWithValue("@CCode", cCode);

                            isExist = (int)command.ExecuteScalar() > 0;
                        }
                    }
                    else
                    {
                        // SQL query to check if any record exists for the given CCode
                        string query = @" SELECT COUNT(1) FROM tblIPConfiguration WHERE CCode = @CCode";

                        using (var command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@CCode", cCode);

                            int compCount = (int)command.ExecuteScalar();

                            if (compCount > 0)
                            {
                                // Further query to check if specific IP exists for the given CCode
                                string ipQuery = @"SELECT COUNT(1) FROM tblIPConfiguration WHERE IPAddress = @IPAddress AND CCode = @CCode";

                                using (var ipCommand = new SqlCommand(ipQuery, connection))
                                {
                                    ipCommand.Parameters.AddWithValue("@IPAddress", ip);
                                    ipCommand.Parameters.AddWithValue("@CCode", cCode);

                                    isExist = (int)ipCommand.ExecuteScalar() > 0;
                                }
                            }
                            else
                            {
                                isExist = true; // If no configuration exists for the CCode, consider it valid
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                isExist = false; 
            }

            return isExist;
        }
        public int UpdateUserLoginForAuditTrail(string auditUser, string appId, string terminal)
        {
            int generatedAuditId = 0;
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("DD_SP_UserLogin_AuditTrailUpdate", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Add parameters
                    command.Parameters.AddWithValue("@AuditDate", DateTime.Now);
                    command.Parameters.AddWithValue("@AuditUser", auditUser);
                    command.Parameters.AddWithValue("@AppId", appId);
                    command.Parameters.AddWithValue("@LoggedIn", 'Y');
                    command.Parameters.AddWithValue("@LoggedFrom", 'D');
                    command.Parameters.AddWithValue("@Terminal", terminal);
                    command.Parameters.AddWithValue("@AuditFlag", 'L');

                    // Add output parameter
                    SqlParameter outputParam = new SqlParameter("@AuditId", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(outputParam);

                    // Open connection, execute command, and retrieve the AuditId
                    connection.Open();
                    command.ExecuteNonQuery();
                    generatedAuditId = Convert.ToInt32(outputParam.Value);
                }
            }

            return generatedAuditId;
        }

        public void UpdateUserLogoutForAuditTrail(int auditId, string appId, string auditUser)
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("DD_SP_UserLogout_AuditTrailUpdate", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Add parameters
                    command.Parameters.AddWithValue("@LogoutDate", DateTime.Now);
                    command.Parameters.AddWithValue("@AuditId", auditId);
                    command.Parameters.AddWithValue("@AppId", appId);
                    command.Parameters.AddWithValue("@AuditUser", auditUser);
                    command.Parameters.AddWithValue("@AuditFlag", "L");

                    // Open connection and execute command
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }




        public void YourMethod()
        {
            // Example: Reading a connection string
            string connectionString = _configuration.GetConnectionString("YourConnectionString");

            // Example: Using SqlConnection
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Your data access logic here...
            }

            // Example: Using Newtonsoft.Json
            string jsonResult = JsonConvert.SerializeObject(new { Key = "Value" });

            // Other code...
        }
    }
    public class YourDbContext : DbContext
    {
        public YourDbContext(DbContextOptions<YourDbContext> options)
            : base(options)
        {
        }

        public DbSet<UniqueKeyEntity> UniqueKeys { get; set; }
    }

    public class LogUserActivityRequest
    {
        public string UserId { get; set; }
        public int UserEmpId { get; set; }
        public string AppRelativeVirtualPath { get; set; }
        public int LoginCompanyId { get; set; }
        public string AppCode { get; set; }
        public string EntTerminal { get; set; }
        public string EntTerminalIP { get; set; }
        public string? EntDevice { get; set; } = string.Empty;
        public string? MachineId { get; set; } = string.Empty;
        public string? GeoLocation { get; set; } = string.Empty;
        public string? DevicePlatform { get; set; } = string.Empty;
        public string? Model { get; set; } = string.Empty;
        public string? Manufacturer { get; set; } = string.Empty;
        public string? Version { get; set; } = string.Empty;
    }
    public class UniqueKeyEntity
    {
        public int Id { get; set; }
        public string? UniqueKey { get; set; }
        public string? EntTerminal { get; set; }
        public string? EntTerminalIP { get; set; }
    }
    public class SecurityUserData
    {
        public string? UserIdCode;
        public string? UserName;
        public string? DECUserId;
        public byte[] ENCUserID;
    }

    public class SecuritySetup
    {

        //  [JsonProperty("Id")]
        public string? Id { get; set; }
        //    [JsonProperty("Name")]
        public string? Name { get; set; }
    }


    //

    public class SaveFCMToken
    {
        public string UserId { get; set; }
        public string FcmToken { get; set; }
        public string Udid { get; set; }
        public int EmpId { get; set; }
        public string JwtToken { get; set; }
        public DateTime LoginTime { get; set; }
        public int DeviceType { get; set; }
    }
    public class PasswordPoliciesData
    {
        public int PolicyLoginTimer { get; set; }
        public int InvalidLoginTries { get; set; }
    }

}




