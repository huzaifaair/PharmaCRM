using Microsoft.AspNetCore.Http;
using Azure.Storage.Blobs;
using Microsoft.WindowsAzure.Storage.Blob;
using Microsoft.WindowsAzure.Storage;
using Newtonsoft.Json;
using StackExchange.Redis;
using SoftronicServices;
using System.Threading;
using StackExchange.Redis.Extensions.Core.Implementations;
using StackExchange.Redis.Extensions.Core.Abstractions;
using System.Configuration;
using System.Data;
using Azure.Core;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json.Linq;
using System.Data.SqlClient;
using System.Net;
using CRM_V5_API.Models.Security;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System.Net.Mail;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;



public class RedisService
{
    private readonly IConfiguration _configuration;
    private readonly string _redisConnectionString;
    private readonly IConnectionMultiplexer _connection;



    public IDatabase RedisDatabase { get; private set; }

    public IConnectionMultiplexer Connection => _connection; // A


    private readonly Lazy<IConnectionMultiplexer> _connectionMultiplexer;





    public RedisService(IConfiguration configuration)
    {
        _configuration = configuration;
        _redisConnectionString = _configuration.GetConnectionString("RedisConnectionString");


        _connectionMultiplexer = new Lazy<IConnectionMultiplexer>(() => ConnectionMultiplexer.Connect(_redisConnectionString));

        _connection = ConnectionMultiplexer.Connect(_redisConnectionString);

        RedisDatabase = _connection.GetDatabase();
        // InitializeConnection();
    }

    public async Task<string> GetUserRightsInRedis(string key)
    {
        string value = "";
        try
        {
            var redisDatabase = _connectionMultiplexer.Value;
            value = await redisDatabase.GetDatabase().StringGetAsync(key);
        }
        catch (Exception ex)
        {
            string exceptionMessage = ex.Message;
            // Handle the exception as needed
        }
        return value;
    }

    //private void InitializeConnection()
    //{
    //    _connection = ConnectionMultiplexer.Connect(_redisConnectionString);
    //    RedisDatabase = _connection.GetDatabase();
    //}
}




public class Utilities
{

    private readonly IConfiguration _configuration;
    public static DataServices dataService = null;
    private IDatabase _redisDatabase;
    private IHttpContextAccessor _httpContextAccessor;



    //public Utilities(IConfiguration configuration, IDatabase redisDatabase)
    //{
    //    _configuration = configuration;
    //    _redisDatabase = redisDatabase;
    //    dataService = new DataServices(_configuration);

    //}
    public Utilities(IConfiguration configuration)
    {
        _configuration = configuration;

        dataService = new DataServices(_configuration);
        // Initialization logic, use _configuration to access configurations
        // e.g., _configuration.GetConnectionString("ConnectionString")
    }
    public void SetHttpContextAccessor(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string GetReadOnlyConnectionString()
    {
        return _configuration.GetConnectionString("ConnectionString");
    }
    public string GetRedisConnection()
    {
        return _configuration.GetConnectionString("RedisConnectionString");
    }
    public string GetRedisHost()
    {
        return _configuration.GetConnectionString("GlobalRedisHost");
    }
    public string GetRedisGlobalHost()
    {
        return _configuration.GetConnectionString("RedisHost");
    }
    public int GetRedisPort()
    {
        return _configuration.GetValue<int>("RedisPort");
    }
    public string UploadtoDrive(IFormFile htp, string strID, string strModuleID, string strFormIDParam, bool NameAsIs, string Compcode)
    {
        string Result = "0";
        try
        {
            ContentType contentType;
            string chkDotinExt = string.Empty;
            string strIsCloudDeployment = _configuration["CorsSettings:IsCloudDeployment"].ToString().ToLower();
            string strFileName = Path.GetFileNameWithoutExtension(htp.FileName);
            string strFileExt = !string.IsNullOrEmpty(Path.GetExtension(htp.FileName)) ? Path.GetExtension(htp.FileName) : ".jpg";
            if (strFileExt[0].Equals('.'))
                chkDotinExt = strFileExt.Substring(1);

            bool VideoExists = FormatNames.GetAllVideoFormats().Any(a => a.Equals(chkDotinExt));
            bool ImgExists = FormatNames.GetAllImgFormats().Any(a => a.Equals(chkDotinExt));
            bool DocExists = FormatNames.GetAllDocFormats().Any(a => a.Equals(chkDotinExt));

            if (!strFileExt[0].Equals('.'))
                strFileExt = "." + strFileExt;

            contentType = VideoExists ? ContentType.Video : ImgExists ? ContentType.Image : ContentType.Document;
            if (strIsCloudDeployment.Trim().ToUpper().Equals("NO"))
                Result = UploadtoPremisis(htp, strID.ToLower(), strModuleID.ToLower(),
                                                 strFormIDParam.ToLower(), contentType, strFileName.ToLower(),
                                                 strFileExt.ToLower(), NameAsIs, Compcode);
            else if (strIsCloudDeployment.Trim().ToUpper().Equals("YES"))
                Result = UploadToAzure(htp, strID.ToLower(), strModuleID.ToLower(),
                                               strFormIDParam.ToLower(), contentType, strFileName.ToLower(),
                                               strFileExt.ToLower(), NameAsIs, Compcode);
        }
        catch (Exception ex)
        {
            Result = "0";
        }

        return Result;
    }
    public string GetBlobSasUri(string blobName, string policyName = null)
    {
        string strCloudURLSAS = _configuration["blobUrl"].ToLower();
        string sasBlobToken;

        // Get a reference to a blob within the container.
        // Note that the blob may not exist yet, but a SAS can still be created for it.
        CloudBlockBlob blob = getBlockReference().GetBlockBlobReference(blobName);

        if (policyName == null)
        {
            // Create a new access policy and define its constraints.
            // Note that the SharedAccessBlobPolicy class is used both to define the parameters of an ad-hoc SAS, and
            // to construct a shared access policy that is saved to the container's shared access policies.
            SharedAccessBlobPolicy adHocSAS = new SharedAccessBlobPolicy()
            {
                // When the start time for the SAS is omitted, the start time is assumed to be the time when the storage service receives the request.
                // Omitting the start time for a SAS that is effective immediately helps to avoid clock skew.
                SharedAccessExpiryTime = DateTime.UtcNow.AddHours(24),
                Permissions = SharedAccessBlobPermissions.Read | SharedAccessBlobPermissions.Write | SharedAccessBlobPermissions.Create
            };

            // Generate the shared access signature on the blob, setting the constraints directly on the signature.
            sasBlobToken = blob.GetSharedAccessSignature(adHocSAS);
        }
        else
        {
            // Generate the shared access signature on the blob. In this case, all of the constraints for the
            // shared access signature are specified on the container's stored access policy.
            sasBlobToken = blob.GetSharedAccessSignature(null, policyName);
        }

        // Return the URI string for the container, including the SAS token.
        return sasBlobToken;
    }
    /// <summary>
    /// This Method will get the Container which resides in Azure Portal
    /// This method has all the necessary settings which is required to get the reference of the container
    /// </summary>
    public CloudBlobContainer getBlockReference()
    {
        if (MachineId() == true && MachinePwd() == true)
        {
            CloudStorageAccount storageAccount = CloudStorageAccount.Parse(_configuration["CorsSettings:IsCloudDeployment"].ToString().ToLower());
            //CloudStorageAccount storageAccount = CloudStorageAccount.Parse(_configuration["azureKey"]);
            // Create the blob client.
            CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();
            // Retrieve a reference to a container.
            //CloudBlobContainer container = blobClient.GetContainerReference("sft-media");
            string ContainerNameOfBlob = _configuration["CorsSettings:ContainerNameofBlob"].ToString().ToLower(); //_configuration["ContainerNameofBlob"].ToLower();
            CloudBlobContainer container = blobClient.GetContainerReference(ContainerNameOfBlob);
            return container;
        }
        else
        {
            return null;
        }
    }
    public bool MachineId()
    {
        //Asad 15-05-2018
        string Machindid = _configuration["CorsSettings:machineId"].ToString().ToLower(); //Configuration["machineId"];
        return Machindid.ToLower() == "machine.account";
    }

    public bool MachinePwd()
    {
        //Asad 15-05-2018
        string MachindPwd = _configuration["CorsSettings:machinePwd"].ToString().ToLower(); //Configuration["machinePwd"];
        return MachindPwd.ToLower() == "machine123";
    }
    public string UploadToAzure(IFormFile htp, string strID, string strModuleID, string strFormIDParam,
                                ContentType contentType, string strFileName, string strFileExt, bool NameAsIs, string Compcode)
    {
        string Result = "0";
        int FileType = 0;
        string strFilename = string.Empty;
        try
        {
            if (NameAsIs)
                strFilename = strFileName.ToLower() + strFileExt;
            else
                strFilename = strFileName.ToLower() + "_" + "1" + "_" + strID.ToLower() + strFileExt;

            FileType = contentType == ContentType.Video ? 2 : contentType == ContentType.Image ? 1 : 3;
            string strPathRetrieval = GetPath(Compcode.ToString(), strModuleID.ToLower(), strFormIDParam.ToLower(), FileType, false);
            if (contentType == ContentType.Document || contentType == ContentType.Image)
            {
                var connectionString = "<YourAzureStorageConnectionString>";
                var containerName = "<YourContainerName>";
                var blobServiceClient = new BlobServiceClient(connectionString);
                var blobContainerClient = blobServiceClient.GetBlobContainerClient(containerName);
                var blobClient = blobContainerClient.GetBlobClient(strPathRetrieval + strFilename);
                blobClient.Upload(htp.OpenReadStream(), true);
                Result = strFilename;
            }
        }
        catch (Exception ex)
        {
            Result = "0";
        }
        return Result;
    }
    public string GetPath(string companyID, string ModuleName, string FormID, int Type, bool Read)
    {
        string filpath = "";
        string returnPath = "";
        string strCloudURL = _configuration["CorsSettings:blobUrlSAS"].ToString().ToLower();

        if (_configuration["CorsSettings:IsCloudDeployment"].ToString().ToLower() == "yes")
        {
            switch (Type)
            {
                case 1:
                    returnPath = !Read
                        ? $"attachment/{companyID}/{ModuleName}/{FormID}/{_configuration["CorsSettings:ImagesToCloud"].ToLower()}"
                        : $"{strCloudURL}attachment/{companyID}/{ModuleName}/{FormID}/{_configuration["CorsSettings:ImagesToCloud"].ToLower()}";
                    break;
                case 2:
                    returnPath = !Read
                        ? $"attachment/{companyID}/{ModuleName}/{FormID}/{_configuration["CorsSettings:videosToCloud"].ToLower()}"
                        : $"{strCloudURL}attachment/{companyID}/{ModuleName}/{FormID}/{_configuration["CorsSettings:videosToCloud"].ToLower()}";
                    break;
                case 3:
                    returnPath = !Read
                        ? $"attachment/{companyID}/{ModuleName}/{FormID}/{_configuration["CorsSettings:DocumentsToCloud"].ToLower()}"
                        : $"{strCloudURL}attachment/{companyID}/{ModuleName}/{FormID}/{_configuration["CorsSettings:DocumentsToCloud"].ToLower()}";
                    break;
            }
        }
        else
        {
            switch (Type)
            {
                case 1:
                    filpath = _configuration["CorsSettings:ImagesFromServer"]; // backSlash included in this
                    var imagesDirectory = Path.Combine(_configuration["CorsSettings:AttachmentsPath"], companyID, ModuleName, FormID, filpath);
                    if (!Directory.Exists(imagesDirectory))
                        Directory.CreateDirectory(imagesDirectory);
                    returnPath = imagesDirectory;
                    break;
                case 2:
                    filpath = _configuration["CorsSettings:VideosFromServer"]; // backSlash included in this
                    var videosDirectory = Path.Combine(_configuration["CorsSettings:AttachmentsPath"], companyID, ModuleName, FormID, filpath);
                    if (!Directory.Exists(videosDirectory))
                        Directory.CreateDirectory(videosDirectory);
                    returnPath = videosDirectory;
                    break;
                case 3:
                    filpath = _configuration["CorsSettings:DocumentsFomServer"]; // backSlash included in this
                    var documentsDirectory = Path.Combine(_configuration["CorsSettings:AttachmentsPath"], companyID, ModuleName, FormID, filpath);
                    if (!Directory.Exists(documentsDirectory))
                        Directory.CreateDirectory(documentsDirectory);
                    returnPath = documentsDirectory;
                    break;
            }
        }
        return returnPath;
    }
    public string UploadtoPremisis(IFormFile htp, string strID, string strModuleID, string strFormIDParam,
                                    ContentType contentType,
                                    string strFileName, string strFileExt, bool NameAsIs, string Compcode)
    {
        string Result = "0";
        int FileType = 0;
        string strFilename = string.Empty;
        try
        {
            if (NameAsIs)
                strFilename = strFileName.ToLower() + strFileExt;
            else
                strFilename = strFileName.ToLower() + "_" + Guid.NewGuid() + strFileExt;

            FileType = contentType == ContentType.Video ? 2 : contentType == ContentType.Image ? 1 : 3;
            string strPathRetrieval = GetPath(Compcode, strModuleID.ToLower(), strFormIDParam.ToLower(), FileType, false);

            if (contentType == ContentType.Image || contentType == ContentType.Document)
            {
                using (FileStream fs = new FileStream(Path.Combine(strPathRetrieval, strFilename),
                                                        FileMode.OpenOrCreate, FileAccess.Write))
                {
                    htp.CopyTo(fs);
                }
                Result = strFilename;
            }
            else if (contentType == ContentType.Video)
            {
                if (NameAsIs)
                    strFilename = strFileName.ToLower();
                else
                    strFilename = strFileName.ToLower() + "_1_" + strID.ToLower();

                if (!strFileExt.Equals(".mp4"))
                {
                    var convert = new NReco.VideoConverter.FFMpegConverter();
                    var convertSettings = new NReco.VideoConverter.ConvertSettings();
                    convertSettings.SetVideoFrameSize(640, 380);
                    convertSettings.VideoCodec = "libx264";
                    convertSettings.CustomOutputArgs = "-preset ultrafast -crf 50 -x264-params 'nal-hrd=cbr' -b:v 2M -minrate 2M -maxrate 2M -bufsize 4M -b:a 128k -movflags +faststart";

                    using (FileStream fs = new FileStream(Path.Combine(strPathRetrieval, strFilename + ".mp4"),
                                                            FileMode.OpenOrCreate, FileAccess.Write))
                    {
                        convert.ConvertLiveMedia(htp.OpenReadStream(), strFileExt.Substring(1), fs, NReco.VideoConverter.Format.mp4, convertSettings);
                    }
                    Result = strFilename + ".mp4";
                }
                else
                {
                    using (FileStream fs = new FileStream(Path.Combine(strPathRetrieval, strFilename + ".mp4"),
                                                            FileMode.OpenOrCreate, FileAccess.Write))
                    {
                        htp.CopyTo(fs);
                    }
                    Result = strFilename + ".mp4";
                }
            }
        }
        catch (Exception ex)
        {
            Result = "0";
        }
        return Result;
    }

    public static DataTable GetReportFormat(string CompanyId)
    {
        DataTable objDataTable = new DataTable();
        DataSet objDataSet = new DataSet();
        string query = "SELECT ISNULL(HR_Month, 0) AS HRMonth, ISNULL(HR_Day, 0) AS HRDay, ISNULL(HR_Year, 0) AS HRYear, " +
                       "ISNULL(HR_Decimals, 0) AS HRDecimals, ISNULL(HR_Rounding, 0) AS HRRounding, ISNULL(HR_Separator, '/') AS HRSeparator " +
                       $"FROM tblHRPolicy WHERE CompanyId = {CompanyId}";

        string r = dataService.ExecuteReader(query, ref objDataSet);
        if (r.Equals("successfull") && objDataSet.Tables.Count > 0 && objDataSet.Tables[0].Rows.Count > 0)
        {
            return objDataSet.Tables[0];
        }
        else
        {
            objDataTable.Columns.Add("HRMonth", typeof(string));
            objDataTable.Columns.Add("HRDay", typeof(string));
            objDataTable.Columns.Add("HRYear", typeof(string));
            objDataTable.Columns.Add("HRDecimals", typeof(string));
            objDataTable.Columns.Add("HRRounding", typeof(string));
            objDataTable.Columns.Add("HRSeparator", typeof(string));

            objDataTable.Rows.Add("0", "0", "0", "0", "0", "/");
            objDataSet.Tables.Add(objDataTable);
        }

        return objDataSet.Tables[0];
    }

    //[HttpPost("SaveAttachmentListSPO")]
    //public IActionResult SaveAttachmentListSPO([FromBody] string AttachmentFileName)
    //{
    //    APIResponse response = new APIResponse();
    //    try
    //    {
    //        string result = "";
    //        if (IncentivePolicyManagement.Insert(_configuration.GetConnectionString("ConnectionString").ToString(), AttachmentFileName, out result))
    //        {
    //            response.IsValid = true;
    //            response.Message = result;
    //        }
    //        else
    //        {
    //            response.IsValid = false;
    //            response.Message = result;
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(StatusCodes.Status500InternalServerError, "Error");
    //    }

    //    return Json(response);
    //}


    //[HttpGet("ValidateFile")]
    //public IActionResult ValidateFile(string FileName, int FileSize)
    //{
    //    string Response = string.Empty;
    //    if (!string.IsNullOrEmpty(FileName))
    //    {
    //        List<ValidationStatus> ObjLiValidationStatus;
    //        String fileExtension = Path.GetExtension(FileName).ToLower();
    //        String[] allowedExtensions = { ".doc", ".docx", ".pdf", ".xlsx", ".xls", ".txt", ".jpg", ".png", ".ppt", ".pptx", ".jpeg" };
    //        bool IsValidExtension = false;

    //        for (int i = 0; i < allowedExtensions.Length; i++)
    //        {
    //            if (fileExtension == allowedExtensions[i])
    //                IsValidExtension = true;
    //        }

    //        if (IsValidExtension)
    //        {
    //            if (FileSize > 5242880)
    //            {

    //                Response = "File size exceeded the limit of 5MB";
    //                return Ok(Response);
    //            }
    //            else
    //            {
    //                Response = "Success";
    //                return Ok(Response);
    //            }
    //        }
    //        else
    //        {
    //            Response = "Only documents of the following extensions can be attached: .jpg, .docx, .doc, .pdf, .ppt, .pptx, .xlsx, .xls, .png, .txt.";
    //            return Ok(Response);
    //        }
    //    }
    //    else
    //    {
    //        Response = "File Not Found.";
    //        return StatusCode((int)HttpStatusCode.PreconditionFailed, Response);
    //    }
    //}

    //[HttpPost("UploadFile")]
    //public async Task<string> UploadFile()
    //{
    //    try
    //    {
    //        var httpRequest = HttpContext.Request;
    //        var formCollection = await httpRequest.ReadFormAsync();
    //        var files = formCollection.Files;
    //        var postedFile = files.FirstOrDefault();
    //        Utilities Utilities = new Utilities(_configuration);

    //        if (postedFile != null && postedFile.Length > 0)
    //        {
    //            string UniqueFileName = Utilities.UploadtoDrive(postedFile, "PharmaCrm", "PharmaCrm", Constants.IncentivePolicyManagementSetups, false);
    //            return UniqueFileName;
    //        }
    //        else
    //        {
    //            return "No file uploaded";
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        return "Failed";
    //    }
    //}





    public static byte[] GetCompanyLogo(string CompanyId)
    {
        try
        {
            DataSet dataset = new DataSet();
            string strQuery = "Select Logo From EXTERNAL_SECURITY_COMPANYMANAGEMENT Where CCode = '" + CompanyId.Trim().PadLeft(3, '0') + "'";
            string strTemp = dataService.ExecuteReader(strQuery, ref dataset);
            if (dataset != null && dataset.Tables[0] != null && dataset.Tables[0].Rows.Count > 0)
                return (byte[])(dataset.Tables[0].Rows[0][0]);
            else
                return null;
        }
        catch
        {
            return null;

        }

    }
    public static void Initialize(IConfiguration configuration)
    {
        var redisService = new RedisService(configuration);
        // Pass the RedisDatabase instance to Utilities
        var utilities = new Utilities(configuration);
        var ConnectionString = utilities._configuration.GetConnectionString("ConnectionString");
        var auditTrailConnectionString = utilities._configuration.GetConnectionString("vCurioAuditTrailConnectionString");

        dataService.BeginProcess(ConnectionString);
        // dataServiceAuditTrail.BeginProcess(auditTrailConnectionString);
    }

    public static DataTable GetDataTable(string strQuery)
    {
        DataSet dataset = new DataSet();
        string result = dataService.GetDataWithClauseDS(strQuery, ref dataset);
        if (dataset == null || dataset.Tables.Count == 0)
            return null;
        return dataset.Tables[0];
    }
    public static DataTable GetDataTableSecurity(string strQuery)
    {
        DataSet dataset = new DataSet();
        string result = dataService.GetDataWithClauseSecurityDS(strQuery, ref dataset);
        if (dataset == null || dataset.Tables.Count == 0)
            return null;
        return dataset.Tables[0];
    }

    public static string GetTerminalId(HttpContext context)
    {
        string returnVal = string.Empty;

        try
        {
            IPHostEntry obj = Dns.GetHostEntry(context.Connection.RemoteIpAddress);
            returnVal = obj.HostName;
        }
        catch (System.Net.Sockets.SocketException se)
        {
            returnVal = context.Connection.RemoteIpAddress.ToString();
        }

        return returnVal;
    }
    public string GetEmployeeId(HttpContext context, string UserID)
    {
        string _EmpId = string.Empty;

        if (context.Request.Headers.TryGetValue("login", out var loginValues))
        {
            string prefix = GetPrefix(loginValues.FirstOrDefault());
            string loginDetail = GetKeyInRedis(prefix + "OtherData", _configuration);
            DataTable dtloginDetail = new DataTable();

            if (!string.IsNullOrEmpty(loginDetail))
            {
                dtloginDetail = (DataTable)JsonConvert.DeserializeObject(loginDetail, typeof(DataTable));

                if (dtloginDetail != null && dtloginDetail.Rows.Count != 0)
                {
                    DataRow drloginDetail = dtloginDetail.Rows[0];
                    _EmpId = drloginDetail["EmpId"].ToString();
                }
            }
            else
            {
                _EmpId = GetScalarData($"SELECT EmpId FROM EXTERNAL_SECURITY_USERMAPPING WHERE UserId='{UserID}'").ToString();
            }
        }

        return _EmpId;
    }

    public static string GetTerminalIP(HttpContext context)
    {
        try
        {
            return context.Connection.RemoteIpAddress.ToString();
        }
        catch (System.Net.Sockets.SocketException)
        {
            // Handle the exception if needed
            return string.Empty; // or any default value
        }
    }
    public static string GetMasterLabelByCode(string Code, string Culture)
    {
        string result = "";

        try
        {
            string query = $"Select LabelDescription from tblLabelMaster where Code = '{Code}' and Culture = '{Culture}'";
            string data = GetScalarData(query)?.ToString();

            if (!string.IsNullOrEmpty(data))
            {
                result = data;
            }
        }
        catch (Exception ex)
        {
            // Handle the exception if needed
        }

        return result;
    }

    public static string NullHandleObject(object obj)
    {
        string result = string.Empty;

        if (obj != null && obj.ToString().Trim().Length > 0)
        {
            result = obj.ToString().Trim();
        }

        return result;
    }


    public async Task<string> GetUserRightsInRedis(string key)
    {
        RedisService redisService = new RedisService(_configuration);
        string result = await redisService.GetUserRightsInRedis(key);

        // Add a return statement here or modify your logic accordingly
        return result;
    }



    public static string GetPrefix(string _ClientIP)
    {
        string _Prefix = String.Empty;
        Object obj = new object();
        obj = GetScalarDataForSecurity("SELECT top 1 UniqueKey FROM tblUniqueKeyForRedis Where EntTerminal='" + _ClientIP + "' order by  Id desc");
        if (obj != null)
        {
            _Prefix = obj.ToString();
        }
        return _Prefix;
    }


    public static int IsTrainingVideoExists(IConfiguration configuration, string FormId)
    {
        int TotalCount = 0;
        object objCount = null;

        try
        {
            string connectionString = configuration.GetConnectionString("KnowledgebaseConnectionString");


            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT COUNT(*) AS VideoCount FROM TblTrainingVideos WHERE ApplicationCode = 'PharmaCRMV2' AND FormID = @FormId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FormId", FormId);

                    object result = command.ExecuteScalar();

                    if (result != null)
                    {
                        objCount = result;
                        TotalCount = Convert.ToInt32(objCount);
                    }
                }
            }

            //using (SqlConnection connectionHCMS = new SqlConnection(connectionString))
            //{
            //    connectionHCMS.Open();
            //    // If you have additional logic for the HCMS connection, add it here.
            //}
        }
        catch (Exception ex)
        {
            // Handle the exception or log it as needed.
            TotalCount = 0;
        }

        return TotalCount;
    }

    //public async Task<string> GetUserRightsInRedis(string key)
    //{
    //    string value = "";
    //    try
    //    {
    //        var redisDatabase = _connectionMultiplexer.Value;
    //        value = await redisDatabase.GetDatabase().StringGetAsync(key);
    //    }
    //    catch (Exception ex)
    //    {
    //        string exceptionMessage = ex.Message;
    //        // Handle the exception as needed
    //    }
    //    return value;
    //}



    //public async Task<string> GetUserRightsInRedis(string key)
    //{
    //    string value = "";
    //    try
    //    {
    //        if (_redisDatabase == null)
    //        {
    //            // Initialize the RedisService instance here if not initialized already
    //            var redisService = new RedisService(_configuration);
    //            _redisDatabase = redisService.RedisDatabase;
    //        }

    //        //IDatabase db = _connection.GetDatabase();
    //        //value = await db.StringGetAsync(key);

    //        // Await the result here
    //        var redisValue = await _redisDatabase.StringGetAsync(key);

    //        // Convert RedisValue to string
    //        value = redisValue.ToString();
    //    }
    //    catch (Exception ex)
    //    {
    //        string errorMessage = ex.Message;
    //        // Handle the exception as needed
    //    }
    //    return value;
    //}


    public string GetUserRightsInRedisWithoutAsync(string Key)
    {

        string _value = "";
        try
        {

            if (_redisDatabase == null)
            {
                // Initialize the RedisService instance here if not initialized already
                var redisService = new RedisService(_configuration);
                _redisDatabase = redisService.RedisDatabase;
            }
            _value = _redisDatabase.StringGet(Key);

        }
        catch (Exception ex)
        {
            string exx = ex.Message;
        }
        return _value;

    }
    //public string GetCompanyId()
    //{
    //    string _CompanyId = string.Empty;

    //    try
    //    {
    //        var _clientIP =Request.Headers["login"];
    //        string prefix = Utilities.GetPrefix(_clientIP);

    //        if (prefix != null)
    //        {
    //            string _loginDetail = Utilities.GetKeyInRedis(prefix + "DecryptLoginDetail");
    //            DataTable dtloginDetail = JsonConvert.DeserializeObject<DataTable>(_loginDetail);

    //            if (dtloginDetail != null && dtloginDetail.Rows.Count != 0)
    //            {
    //                DataRow drloginDetail = dtloginDetail.Rows[0];
    //                _CompanyId = drloginDetail["CompanyId"].ToString();
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        // Handle the exception if needed
    //    }

    //    return _CompanyId;
    //}

    public String GetApplicationId()
    {
        return _configuration.GetSection("CorsSettings:ApplicationId").Value;

        //return "PharmaCRMv2";
    }


    public string GetAppCurrentUICulture(string _clientIP)
    {
        try
        {
            string AppUICulture = string.Empty;

            // var _clientIP = HttpContext.Current.Request.Headers["login"];
            string prefix = GetPrefix(_clientIP);

            string _loginDetail = GetKeyInRedis(prefix + "OtherData", _configuration);
            DataTable dtloginDetail = new DataTable();

            if (!String.IsNullOrEmpty(_loginDetail))
            {
                dtloginDetail = JsonConvert.DeserializeObject<DataTable>(_loginDetail);

                if (dtloginDetail != null && dtloginDetail.Rows.Count != 0)
                {
                    DataRow drloginDetail = dtloginDetail.Rows[0];
                    AppUICulture = drloginDetail["Culture"].ToString();
                }
            }

            return string.IsNullOrEmpty(AppUICulture) ? "en-GB" : AppUICulture;
        }
        catch (Exception ex)
        {
            return "en-GB";
        }
    }


    public UserInfo GetCurrentUserMap(String _clientIP)
    {
        UserInfo objuser = new UserInfo();
        //var _clientIP = HttpContext.Request.Headers["login"];
        string prefix = string.Empty;

        try
        {
            prefix = GetPrefix(_clientIP);
        }
        catch
        {
            prefix = "x";
        }

        string _loginDetail = GetKeyInRedis(prefix + "OtherData", _configuration);
        DataTable dtloginDetail = new DataTable();

        if (!String.IsNullOrEmpty(_loginDetail))
        {
            dtloginDetail = JsonConvert.DeserializeObject<DataTable>(_loginDetail);

            if (dtloginDetail != null && dtloginDetail.Rows.Count != 0)
            {
                DataRow drloginDetail = dtloginDetail.Rows[0];
                objuser.UserID = drloginDetail["UserId"].ToString();
                objuser.UserEmpId = Convert.ToInt32(drloginDetail["EmpId"].ToString());

                DataSet dataset = new DataSet();
                dataService.ExecuteReader("select Empcode, rtrim(ltrim(firstName + ' ' + isnull(midName,''))) + ' ' + lastName as Name  from tblEmployee  where EmpId ='" + objuser.UserEmpId + "'", ref dataset);

                if (dataset != null && dataset.Tables.Count > 0 && dataset.Tables[0].Rows.Count > 0)
                {
                    DataRow drEmp = dataset.Tables[0].Rows[0];

                    if (drEmp["Name"] != System.DBNull.Value)
                        objuser.UserEmpName = drEmp["Name"].ToString();

                    if (drEmp["Empcode"] != System.DBNull.Value)
                        objuser.UserEmpCode = drEmp["Empcode"].ToString();
                }
            }
        }

        return objuser;
    }

    public string GetCompanyId(string clientIP)
    {
        string companyId = string.Empty;

        try
        {
            //   var clientIP = _httpContextAccessor.HttpContext.Request.Headers["login"].FirstOrDefault();

            string prefix = GetPrefix(clientIP);

            //string prefix = clientIP;


            if (!string.IsNullOrEmpty(prefix))

            {

                string loginDetail = GetKeyInRedis(prefix + "DecryptLoginDetail", _configuration);
                DataTable dtLoginDetail = JsonConvert.DeserializeObject<DataTable>(loginDetail);

                if (dtLoginDetail != null && dtLoginDetail.Rows.Count != 0)
                {
                    DataRow drLoginDetail = dtLoginDetail.Rows[0];
                    companyId = drLoginDetail["CompanyId"].ToString();
                }
            }
        }
        catch (Exception ex)
        {
            // Handle the exception if needed
        }

        return companyId;
    }

    public string GetCompanyName(string clientIP)
    {
        string companyName = string.Empty;

        try
        {
            //   var clientIP = _httpContextAccessor.HttpContext.Request.Headers["login"].FirstOrDefault();

            string prefix = GetPrefix(clientIP);

            //string prefix = clientIP;


            if (!string.IsNullOrEmpty(prefix))

            {

                string loginDetail = GetKeyInRedis(prefix + "DecryptLoginDetail", _configuration);
                DataTable dtLoginDetail = JsonConvert.DeserializeObject<DataTable>(loginDetail);

                if (dtLoginDetail != null && dtLoginDetail.Rows.Count != 0)
                {
                    DataRow drLoginDetail = dtLoginDetail.Rows[0];
                    companyName = drLoginDetail["CompanyName"].ToString();
                }
            }
        }
        catch (Exception ex)
        {
            // Handle the exception if needed
        }

        return companyName;
    }




    public static object GetScalarData(string colName, string tableName, string whereClause)
    {
        object obj = null;
        string result = dataService.ExecuteStatement("select " + colName + " from  " + tableName + " where " + whereClause, ref obj, 1);
        if (obj == null)
            return "";
        return obj;
    }
    public static object GetScalarSecurityData(string strQuery)
    {
        object obj = null;
        string result = dataService.ExecuteSecurityStatement(strQuery, ref obj, 1);
        if (obj == null)
            return "";
        return obj;
    }
    public static object GetScalarData(string strQuery)
    {
        object obj = null;
        string result = dataService.ExecuteStatement(strQuery, ref obj, 1);
        if (obj == null)
            return "";
        return obj;
    }
    public string GetUserEmpName(string clientIP)
    {
        string EmpName = string.Empty;
        string prefix = clientIP;
        try
        {
            //var clientIP = HttpContext.Request.Headers["login"].FirstOrDefault();
            //string prefix = Utilities.GetPrefix(clientIP);

            string loginDetail = GetKeyInRedis(prefix + "OtherData", _configuration);
            DataTable dtloginDetail = new DataTable();

            if (!string.IsNullOrEmpty(loginDetail))
            {
                dtloginDetail = JsonConvert.DeserializeObject<DataTable>(loginDetail);

                if (dtloginDetail != null && dtloginDetail.Rows.Count != 0)
                {
                    DataRow drloginDetail = dtloginDetail.Rows[0];
                    EmpName = drloginDetail["EmpName"].ToString();
                }
            }
        }
        catch (Exception ex)
        {
            // Handle the exception as needed
        }

        return EmpName;
    }

    public string GetUserRole(string clientIP)
    {
        string UserRole = string.Empty;
        string prefix = clientIP;
        try
        {
            //var clientIP = HttpContext.Request.Headers["login"].FirstOrDefault();
            //string prefix = Utilities.GetPrefix(clientIP);

            string loginDetail = GetKeyInRedis(prefix + "OtherData", _configuration);
            DataTable dtloginDetail = new DataTable();

            if (!string.IsNullOrEmpty(loginDetail))
            {
                dtloginDetail = JsonConvert.DeserializeObject<DataTable>(loginDetail);

                if (dtloginDetail != null && dtloginDetail.Rows.Count != 0)
                {
                    DataRow drloginDetail = dtloginDetail.Rows[0];
                    UserRole = drloginDetail["UserRole"].ToString();
                }
            }
        }
        catch (Exception ex)
        {
            // Handle the exception as needed
        }

        return UserRole;
    }

    public string UserIdCode(string clientIP)
    {
        string UserIdCode = string.Empty;
        string prefix = clientIP;
        try
        {
            //var clientIP = HttpContext.Request.Headers["login"].FirstOrDefault();
            //string prefix = Utilities.GetPrefix(clientIP);

            string loginDetail = GetKeyInRedis(prefix + "DecryptLoginDetail", _configuration);
            DataTable dtloginDetail = new DataTable();

            if (!string.IsNullOrEmpty(loginDetail))
            {
                dtloginDetail = JsonConvert.DeserializeObject<DataTable>(loginDetail);

                if (dtloginDetail != null && dtloginDetail.Rows.Count != 0)
                {
                    DataRow drloginDetail = dtloginDetail.Rows[0];
                    UserIdCode = drloginDetail["UserIdCode"].ToString();
                }
            }
        }
        catch (Exception ex)
        {
            // Handle the exception as needed
        }

        return UserIdCode;
    }
    public string GetUserid(string clientIP)
    {
        string userId = string.Empty;
        string prefix = clientIP;
        try
        {
            //var clientIP = HttpContext.Request.Headers["login"].FirstOrDefault();
            //string prefix = Utilities.GetPrefix(clientIP);

            string loginDetail = GetKeyInRedis(prefix + "DecryptLoginDetail", _configuration);
            DataTable dtloginDetail = new DataTable();

            if (!string.IsNullOrEmpty(loginDetail))
            {
                dtloginDetail = JsonConvert.DeserializeObject<DataTable>(loginDetail);

                if (dtloginDetail != null && dtloginDetail.Rows.Count != 0)
                {
                    DataRow drloginDetail = dtloginDetail.Rows[0];
                    userId = drloginDetail["UserId"].ToString();
                }
            }
        }
        catch (Exception ex)
        {
            // Handle the exception as needed
        }

        return userId;
    }
    public string GetUserRightInRedis(string Key)
    {
        string _value = "";
        try
        {

            if (_redisDatabase == null)
            {
                // Initialize the RedisService instance here if not initialized already
                var redisService = new RedisService(_configuration);
                _redisDatabase = redisService.RedisDatabase;
            }
            _value = _redisDatabase.StringGet(Key);

        }
        catch (Exception ex)
        {
            string exx = ex.Message;
        }
        return _value;
    }



    public void SetKeyInRedis(string key, string value)
    {
        try
        {
            string timeout = "2";
            if (_configuration["SessionTimeOut"] != null)
            {
                timeout = _configuration["SessionTimeOut"];
            }

            TimeSpan timeSpan = TimeSpan.FromDays(Convert.ToDouble(timeout));

            // Use the provided IDatabase instance
            _redisDatabase.StringSet(key, value, timeSpan);
        }
        catch (Exception ex)
        {
            string exceptionMessage = ex.Message;
            // Handle the exception as needed
        }
    }
    public async Task SetKeyInRedisAsync(string key, string value, string prefix, string KeepMeSignIn)
    {

        try
        {
            string timeout = "2";
            string applicationId = _configuration.GetSection("CorsSettings:ApplicationId").Value;
            if (_configuration["SessionTimeOut"] != null)
            {
                timeout = _configuration["SessionTimeOut"];
            }
            if (!String.IsNullOrEmpty(KeepMeSignIn) && KeepMeSignIn.ToLower() == "true")
            {
                timeout = "365";
            }


            TimeSpan timeSpan = TimeSpan.FromDays(1); // Set time 1 day

            if (_redisDatabase == null)
            {
                // Initialize the RedisService instance here if not initialized already
                var redisService = new RedisService(_configuration);
                _redisDatabase = redisService.RedisDatabase;
            }
            if (key == "LoginDetail" || key == "DecryptLoginDetail" || key == "IsLogin")
            {
                await _redisDatabase.StringSetAsync(prefix + key, value, timeSpan, When.Always, CommandFlags.FireAndForget);
            }
            else
            {
                await _redisDatabase.StringSetAsync($"{prefix}{key}{applicationId}", value, timeSpan, When.Always, CommandFlags.FireAndForget);

                // await _redisDatabase.StringSetAsync(prefix + key + "PharmaCRMv2", value, timeSpan, When.Always, CommandFlags.FireAndForget);
            }
        }
        catch (Exception ex)
        {
            string exceptionMessage = ex.Message;
            // Handle the exception as needed
        }
    }

    public string GetTotalChunksInRedis(string Key, IConfiguration configuration)
    {
        string _value = "";
        try
        {
            if (_redisDatabase == null)
            {
                // Initialize the RedisService instance here if not initialized already
                var redisService = new RedisService(_configuration);
                _redisDatabase = redisService.RedisDatabase;
            }
            _value = _redisDatabase.StringGet(Key);


        }
        catch (Exception ex)
        {
            string exx = ex.Message;
            // Handle the exception as needed
        }
        return _value;
    }

    public void RemoveKeyInRedis(string Key)
    {
        try
        {

            //IConnectionMultiplexer redisConn = ConnectionMultiplexer.Connect(Utilities.GetRedisConnection());
            //IDatabase redDb = redisConn.GetDatabase();
            //redDb.KeyDelete(Key, CommandFlags.None);
            _redisDatabase.KeyDelete(Key, CommandFlags.None);

        }
        catch (Exception ex)
        {
            string exx = ex.Message;
        }
    }

    public bool RemoveAllKeyInRedis(string pattern, IConfiguration configuration)
    {
        bool isRecordDeleted = false;
        try
        {
            var redisService = new RedisService(configuration);
            var redisDatabase = redisService.RedisDatabase;
            var connectionMultiplexer = redisService.Connection;

            string host = configuration.GetConnectionString("RedisHost").ToString();
            int port = Convert.ToInt32(configuration.GetConnectionString("RedisPort"));
            var server = connectionMultiplexer.GetServer(host, port);

            foreach (var key in server.Keys(pattern: "*" + pattern + "*").Take(100))
            {
                redisDatabase.KeyDelete(key, CommandFlags.None);
            }

            isRecordDeleted = true;
        }
        catch (Exception ex)
        {
            string exMessage = ex.Message;
            isRecordDeleted = false;
        }
        return isRecordDeleted;
    }
    public string CheckSessionTimeOut(String key)
    {
        Utilities utilities = new Utilities(_configuration);
        string result = "";

        try
        {
            //var key = HttpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();


            key = GetPrefix(key);
            string userId = GetUserid(key);
            string keepMeSignIn = GetKeyInRedis(key + "KeepMeSignin", _configuration);

            if (String.IsNullOrEmpty(keepMeSignIn))
            {
                if (String.IsNullOrEmpty(GetKeyInRedis(key + "SessionTimeOut", _configuration)))
                {
                    result = "SessionTimeOut";
                }
                else
                {
                    SetSessionTimeOut(key);
                }
            }
            else
            {
                SetSessionTimeOut(key);
            }

            string changePwd = GetUserRightInRedis(userId + "ChangePassword").ToString().ToLower();

            if (changePwd == "y")
            {
                SetKeyInRedis(userId + "ChangePassword", "N");
                result = "SessionTimeOut";
            }
        }
        catch (Exception ex)
        {
            // Handle the exception as needed
        }

        return result;
    }






    public string GetKeyInRedis(string Key, IConfiguration configuration)
    {
        string _value = "";
        string applicationId = _configuration.GetSection("CorsSettings:ApplicationId").Value;
        try
        {

            if (_redisDatabase == null)
            {
                // Initialize the RedisService instance here if not initialized already
                var redisService = new RedisService(_configuration);
                _redisDatabase = redisService.RedisDatabase;
            }
            if (Key.Contains("LoginDetail") || Key.Contains("DecryptLoginDetail") || Key.Contains("IsLogin") || Key.Contains("KeepMeSignin"))
            {
                _value = _redisDatabase.StringGet(Key);
            }
            else
            {
                _value = _redisDatabase.StringGet(Key + applicationId);

                //_value = _redisDatabase.StringGet(Key + "PharmaCRMv2");
            }



        }
        catch (Exception ex)
        {
            string exx = ex.Message;
            // Handle the exception as needed
        }
        return _value;
    }
    public async Task SetUserRightsInRedis(string key, string value, string prefix)
    {
        try
        {
            TimeSpan timeSpan = TimeSpan.FromDays(365);

            if (_redisDatabase == null)
            {
                // Initialize the RedisService instance here if not initialized already
                var redisService = new RedisService(_configuration);
                _redisDatabase = redisService.RedisDatabase;
            }

            await _redisDatabase.StringSetAsync(prefix + key, value, timeSpan, When.Always, CommandFlags.FireAndForget);
        }
        catch (Exception ex)
        {
            string exMessage = ex.Message;
            // Handle the exception as needed
        }
    }

    public async Task<string> GetKeyInRedisAsync(string key)
    {
        string _value = "";
        string applicationId = _configuration.GetSection("CorsSettings:ApplicationId").Value;
        try
        {
            if (_redisDatabase == null)
            {
                // Initialize the RedisService instance here if not initialized already
                var redisService = new RedisService(_configuration);
                _redisDatabase = redisService.RedisDatabase;
            }
            if (key == "LoginDetail" || key == "DecryptLoginDetail" || key == "IsLogin")
            {
                _value = await _redisDatabase.StringGetAsync(key);
            }
            else
            {
                _value = await _redisDatabase.StringGetAsync(key + applicationId);

                // _value=await _redisDatabase.StringGetAsync(key + "PharmaCRMv2");
            }
        }
        catch (Exception ex)
        {
            string exceptionMessage = ex.Message;
            // Handle the exception as needed
        }
        return _value;
    }


    public async Task SetKeyInRedisAsyncs(string key, string value, string prefix)
    {
        try
        {
            string timeout = "2";
            string applicationId = _configuration.GetSection("CorsSettings:ApplicationId").Value;
            if (_configuration["SessionTimeOut"] != null)
            {
                timeout = _configuration["SessionTimeOut"];
            }
            if (GetKeyInRedis(prefix + "KeepMeSignin", _configuration) != null && GetKeyInRedis(prefix + "KeepMeSignin", _configuration).ToString().ToLower() == "true")
            {
                timeout = "365";
            }





            TimeSpan timeSpan = TimeSpan.FromDays(1); // Set time 1 day

            if (_redisDatabase == null)
            {
                // Initialize the RedisService instance here if not initialized already
                var redisService = new RedisService(_configuration);
                _redisDatabase = redisService.RedisDatabase;
            }
            if (key == "LoginDetail" || key == "DecryptLoginDetail" || key == "IsLogin")
            {
                await _redisDatabase.StringSetAsync(prefix + key, value, timeSpan, When.Always, CommandFlags.FireAndForget);
            }
            else
            {
                await _redisDatabase.StringSetAsync(prefix + key + applicationId, value, timeSpan, When.Always, CommandFlags.FireAndForget);

                //await _redisDatabase.StringSetAsync(prefix + key + "PharmaCRMv2", value, timeSpan, When.Always, CommandFlags.FireAndForget);
            }
        }
        catch (Exception ex)
        {
            string exceptionMessage = ex.Message;
            // Handle the exception as needed
        }
    }

    public async Task SetKeyInRedisAsync(string key, string value, string prefix)
    {
        try
        {
            string applicationId = _configuration.GetSection("CorsSettings:ApplicationId").Value;
            TimeSpan timeSpan = TimeSpan.FromDays(1); // Set time 1 day

            if (key == "LoginDetail" || key == "DecryptLoginDetail" || key == "IsLogin")
            {
                await _redisDatabase.StringSetAsync(prefix + key, value, timeSpan, When.Always, CommandFlags.FireAndForget);
            }
            else
            {
                await _redisDatabase.StringSetAsync(prefix + key + applicationId, value, timeSpan, When.Always, CommandFlags.FireAndForget);

                // await _redisDatabase.StringSetAsync(prefix + key + "PharmaCRMv2", value, timeSpan, When.Always, CommandFlags.FireAndForget);
            }
        }
        catch (Exception ex)
        {
            string exceptionMessage = ex.Message;
            // Handle the exception as needed
        }
    }
    public void SetSessionTimeOut(string prefix)
    {
        string timeout = "2";
        string applicationId = _configuration.GetSection("CorsSettings:ApplicationId").Value;
        if (_configuration["SessionTimeOut"] != null)
        {
            timeout = _configuration["SessionTimeOut"];
        }


        TimeSpan timeSpan = TimeSpan.FromDays(Convert.ToDouble(timeout));

        try
        {
            _redisDatabase.StringSet(prefix + "SessionTimeOut" + applicationId, "1", timeSpan);

            // _redisDatabase.StringSet(prefix + "SessionTimeOutPharmaCRMv2", "1", timeSpan);
        }
        catch (Exception ex)
        {
            string exceptionMessage = ex.Message;
            // Handle the exception as needed
        }
    }



    public void SetSessionTimeOut(string prefix, string keepMeSignIn)
    {
        string timeout = "2";
        string applicationId = _configuration.GetSection("CorsSettings:ApplicationId").Value;
        if (_configuration["SessionTimeOut"] != null)
        {
            timeout = _configuration["SessionTimeOut"];
        }
        if (!string.IsNullOrEmpty(keepMeSignIn) && keepMeSignIn.ToLower() == "true")
        {
            timeout = "365";
        }

        TimeSpan timeSpan = TimeSpan.FromDays(Convert.ToDouble(timeout));

        try
        {
            _redisDatabase.StringSet(prefix + "SessionTimeOut" + applicationId, "1", timeSpan);

            //_redisDatabase.StringSet(prefix + "SessionTimeOutPharmaCRMv2", "1", timeSpan);
        }
        catch (Exception ex)
        {
            string exceptionMessage = ex.Message;
            // Handle the exception as needed
        }
    }


    public async Task SetSessionTimeOutAsync(string prefix, string keepMeSignIn)
    {
        string timeout = "2";
        string applicationId = _configuration.GetSection("CorsSettings:ApplicationId").Value;
        if (_configuration["SessionTimeOut"] != null)
        {
            timeout = _configuration["SessionTimeOut"];
        }
        if (!string.IsNullOrEmpty(keepMeSignIn) && keepMeSignIn.ToLower() == "true")
        {
            timeout = "365";
        }

        TimeSpan timeSpan = TimeSpan.FromDays(Convert.ToDouble(timeout));

        try
        {
            await _redisDatabase.StringSetAsync(prefix + "SessionTimeOut" + applicationId, "1", timeSpan);

            //await _redisDatabase.StringSetAsync(prefix + "SessionTimeOutPharmaCRMv2", "1", timeSpan);
        }
        catch (Exception ex)
        {
            string exceptionMessage = ex.Message;
            // Handle the exception as needed
        }
    }








    public static object GetScalarDataForSecurity(string strQuery)
    {
        object obj = null;
        string result = dataService.ExecuteStatementForSecurity(strQuery, ref obj, 1);
        if (obj == null)
            return "";
        return obj;
    }


    public async Task SendEmailAsync(string recipient, string subject, string body)
    {
        await SendEmailAsync(new List<string> { recipient }, subject, body);
    }

    public async Task SendEmailAsync(List<string> recipients, string subject, string body)
    {
        var email = new MimeMessage();
        email.Sender = MailboxAddress.Parse(_configuration.GetSection("MailSettings:Email").Value);

        foreach (var recipient in recipients)
            email.To.Add(MailboxAddress.Parse(recipient));

        email.Subject = subject;
        var builder = new BodyBuilder();
        builder.HtmlBody = body;
        email.Body = builder.ToMessageBody();

        using (var smtp = new MailKit.Net.Smtp.SmtpClient())
        {
            int.TryParse(_configuration.GetSection("MailSettings:Port").Value, out int _port);
            await smtp.ConnectAsync(_configuration.GetSection("MailSettings:Host").Value, _port, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_configuration.GetSection("MailSettings:Email").Value, _configuration.GetSection("MailSettings:Password").Value);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
    }

    public enum LockControl
    {
        UnLock,
        Lock
    }

    public enum ReturnType
    {
        String,
        Int,
        Bool,
        DateTime,
        Double,
        Byte
    }

    public enum ConCurrencyConfliction
    {
        Notupdated,
        Updated,
        Deleted
    }

    public enum ValidationMessagePosition
    {
        TopLeft,
        BottomLeft,
        TopRight,
        BottomRight
    }

    public enum ValidationType
    {
        Required,
        Date
    }

    public enum JavascriptEvent
    {
        Blur,
        Click,
        Change,
        NoEvent
    }



    public void ProcessRequest(HttpContext _hCon)
    {
        // Implementation for handling requests in ASP.NET Core
    }

    public bool IsReusable => true;


    public string GetCompletePathForReading(string NameOfTheBlob, int ContentType = 0)
    {
        string DefaultImageName = "DefaultEmpImage.PNG";

        if (ContentType == 1)
        {
            BlobClient blobClient = GetBlobReference().GetBlobClient(NameOfTheBlob);

            if (blobClient.Exists())
                return _configuration["blobUrlSAS"].ToLower() + NameOfTheBlob + GetBlobSasUri(NameOfTheBlob);
            else
                return _configuration["blobUrlSAS"].ToLower() + DefaultImageName + GetBlobSasUri(DefaultImageName);
        }
        else
        {
            return _configuration["blobUrlSAS"].ToLower() + NameOfTheBlob + GetBlobSasUri(NameOfTheBlob);
        }
    }





    private BlobContainerClient GetBlobReference()
    {
        string connectionString = _configuration.GetConnectionString("YourStorageConnectionString");
        string containerName = "your-container-name";
        return new BlobContainerClient(connectionString, containerName);
    }

    private string GetBlobSasUri(string blobName)
    {
        return "";
        // Your implementation for getting Blob SAS URI
    }

    #region Enums

    public enum ContentType
    {
        Image,
        Video,
        Document
    }

    #endregion




    #region FormatNames
    public class FormatNames
    {
        #region Video Formats

        public const string MP4 = "mp4";
        public const string AVI = "avi";
        public const string GP3 = "3gp";
        public const string MKV = "mkv";

        #endregion

        #region Images Formats

        public const string JPG = "jpg";
        public const string JPEG = "jpeg";
        public const string PNG = "png";
        public const string BMP = "bmp";
        public const string GIF = "gif";

        #endregion

        #region Document Formats

        public const string DOC = "doc";
        public const string DOCx = "docx";
        public const string XLS = "xls";
        public const string XlSx = "xlsx";
        public const string PPT = "ppt";
        public const string PPTx = "pptx";
        public const string PDF = "pdf";

        #endregion

        public FormatNames() { }

        public static List<string> GetAllVideoFormats()
        {
            List<string> VideoFormats = new List<string>();
            VideoFormats.AddRange(new List<string>() { MP4, AVI, GP3, MKV });
            return VideoFormats;
        }
        public static List<string> GetAllDocFormats()
        {
            List<string> DocFormats = new List<string>();
            DocFormats.AddRange(new List<string>() { DOC, DOCx, XLS, XlSx, PPT, PPTx, PDF });
            return DocFormats;
        }
        public static List<string> GetAllImgFormats()
        {
            List<string> ImgFormats = new List<string>();
            ImgFormats.AddRange(new List<string>() { JPG, JPEG, PNG, BMP, GIF });
            return ImgFormats;
        }
    }
    #endregion


    public static void GetExcelReportStyle()
    {


        GrandTotal.BackgroundColor = Color.FromArgb(31, 78, 120);
        GrandTotal.FontColor = Color.White;
        GrandTotal.FontSize = 8;
        GrandTotal.FontFamily = GetFontForExcel();
        GrandTotal.IsBold = true;
        GrandTotal.IsWrap = true;
        GrandTotal.ExcelBorderStyleBottom = ExcelBorderStyle.Thin;
        GrandTotal.ExcelBorderStyleTop = ExcelBorderStyle.Thin;
        GrandTotal.ExcelBorderStyleLeft = ExcelBorderStyle.Thin;
        GrandTotal.ExcelBorderStyleRight = ExcelBorderStyle.Thin;
        GrandTotal.VerticalAlignment = ExcelVerticalAlignment.Center;


    }
    public static string GetFontForExcel()
    {
        return "Calibri";
    }

    public static class ExcelReportStylev2
    {

        public static void ReportTitle(ExcelWorksheet ws)
        {

            using (ExcelRange rng = ws.Cells[1, 1, 1, 5])
            {
                rng.Merge = true;
                rng.Style.Font.Bold = true;
                rng.Style.Font.Size = 8;
                rng.Style.Font.Color.SetColor(Color.Black);
                rng.Style.Font.Name = "Calibri";
                rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
            }

        }

        public static void ReportHeaderPanelBackground(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
        {

            using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
            {
                rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(211, 211, 211));
            }
        }

        public static void ReportLabel(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
        {

            using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
            {
                rng.Style.Font.Bold = false;
                rng.Style.Font.Size = 8;
                rng.Style.Font.Name = "Calibri";
                rng.Style.Font.Color.SetColor(Color.Black);
                rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
            }
        }

        public static void ReportValue(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
        {

            using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
            {
                rng.Style.Font.Bold = true;
                rng.Style.Font.Size = 8;
                rng.Style.Font.Name = "Calibri";
                rng.Style.Font.Color.SetColor(Color.Black);
                rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
            }
        }


        public static void ReportDataHeader(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
        {
            using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
            {

                rng.Style.Font.Bold = true;
                rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                rng.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 120));
                rng.Style.Font.Color.SetColor(Color.White);
                rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                rng.Style.Font.Size = (8);
                rng.Style.Font.Name = "Calibri";

                rng.AutoFitColumns(15);
                rng.Style.WrapText = true;
            }
        }

        public static void ReportData(ExcelWorksheet ws, int FromRow, int FromColumn, int ToRow, int ToColumn)
        {
            using (ExcelRange rng = ws.Cells[FromRow, FromColumn, ToRow, ToColumn])
            {
                rng.Style.Font.Bold = false;
                //rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                //rng.Style.Fill.BackgroundColor.SetColor(Color.White);
                rng.Style.Font.Color.SetColor(Color.Black);
                rng.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                rng.Style.Font.Size = 8;
                rng.Style.Font.Name = "Calibri";
            }


        }

    }

    public class GrandTotal
    {
        public static Color BackgroundColor { get; set; }
        public static int FontSize { get; set; }
        public static Color FontColor { get; set; }
        public static string FontFamily { get; set; }
        public static bool IsBold { get; set; }
        public static bool IsWrap { get; set; }
        public static ExcelBorderStyle ExcelBorderStyleBottom { get; set; }
        public static ExcelBorderStyle ExcelBorderStyleTop { get; set; }
        public static ExcelBorderStyle ExcelBorderStyleLeft { get; set; }
        public static ExcelBorderStyle ExcelBorderStyleRight { get; set; }
        public static ExcelVerticalAlignment VerticalAlignment { get; set; }
    }



}
