using CRM_V5_API.Controllers.DAS;
using CRM_V5_API.Helper;
using CRM_V5_API.Models.ConsentForm;
using CRM_V5_API.Models.DAS;
using CRM_V5_API.Models.Policies;
using CRM_V5_API.Models.UnderPerformingDAS;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Org.BouncyCastle.Ocsp;
using SoftronicServices;
using System.Data;
using System.Data.SqlClient;
using System.Numerics;
using System.Text.Json;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;

namespace CRM_V5_API.Models.POR
{
    public class PORComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);
        public readonly ITokenService _tokenService;
        public PORComponent(IConfiguration configuration, ITokenService tokenService)
        {
            string connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
            _tokenService = tokenService;
        }

        public async Task<List<pendingPORData>> GetPendingPORs(int type, int EmpId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<pendingPORData> pendingSinglePORs = new List<pendingPORData>();
            string query = string.Empty;

            try
            {
                using (var con = new NpgsqlConnection(connectionString))
                {
                    await con.OpenAsync();

                    if (type == (int)enpendingPORTypes.SinglePORType)
                    {
                        query = "CALL DD_SP_GETPENDINGPOR(:EmpId)";
                    }
                    else if (type == (int)enpendingPORTypes.MultiplePORType)
                    {
                        query = "CALL DD_SP_GETPENDINGMULTIPOR(:EmpId)";
                    }

                    using (var cmd = new NpgsqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("EmpId", EmpId);

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                pendingPORData pendingData = new pendingPORData
                                {
                                    DasId = reader.IsDBNull(reader.GetOrdinal("DASId")) ? 0 : reader.GetInt32(reader.GetOrdinal("DASId")),
                                    TeamId = reader.IsDBNull(reader.GetOrdinal("TeamId")) ? 0 : reader.GetInt32(reader.GetOrdinal("TeamId")),
                                    TeamName = reader.IsDBNull(reader.GetOrdinal("TeamName")) ? string.Empty : reader.GetString(reader.GetOrdinal("TeamName")),
                                    DASCode = reader.IsDBNull(reader.GetOrdinal("DASCode")) ? string.Empty : reader.GetString(reader.GetOrdinal("DASCode")),
                                    TerritoryId = reader.IsDBNull(reader.GetOrdinal("TerritoryId")) ? string.Empty : reader.GetString(reader.GetOrdinal("TerritoryId")),
                                    TerritoryName = reader.IsDBNull(reader.GetOrdinal("TerritoryName")) ? string.Empty : reader.GetString(reader.GetOrdinal("TerritoryName")),
                                    SPO = reader.IsDBNull(reader.GetOrdinal("SPO_Name")) ? string.Empty : reader.GetString(reader.GetOrdinal("SPO_Name")),
                                    CustomerName = reader.IsDBNull(reader.GetOrdinal("CustomerName")) ? string.Empty : reader.GetString(reader.GetOrdinal("CustomerName")),
                                    City = reader.IsDBNull(reader.GetOrdinal("CustomerCity")) ? string.Empty : reader.GetString(reader.GetOrdinal("CustomerCity")),
                                    Brick = reader.IsDBNull(reader.GetOrdinal("Brick")) ? string.Empty : reader.GetString(reader.GetOrdinal("Brick")),
                                    HonorariumAmount = reader.IsDBNull(reader.GetOrdinal("Honorarium")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Honorarium")),
                                    DASApprovedOn = reader.IsDBNull(reader.GetOrdinal("DataEntryDateTime")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("DataEntryDateTime")),
                                    FormattedDASApprovedOn = DateHelper.FormatDate(reader.IsDBNull(reader.GetOrdinal("DataEntryDateTime")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("DataEntryDateTime"))),
                                    ProofRequiredSince = DateTime.MinValue,
                                    FormattedProofRequiredSince = DateHelper.FormatDate(DateTime.MinValue),
                                    noOfMonths = reader.IsDBNull(reader.GetOrdinal("NoofMonths")) ? 0 : reader.GetInt32(reader.GetOrdinal("NoofMonths")),
                                    Count = uploadedProofCount(reader.IsDBNull(reader.GetOrdinal("DASId")) ? 0 : reader.GetInt32(reader.GetOrdinal("DASId"))),
                                    HonorariumAmountString = reader.IsDBNull(reader.GetOrdinal("Honorarium")) ? "0" : reader.GetDecimal(reader.GetOrdinal("Honorarium")).ToString("N0")
                                };

                                pendingSinglePORs.Add(pendingData);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }

            return pendingSinglePORs;
        }

        public int uploadedProofCount(int dasId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string query = "SELECT COUNT(*) AS UploadConset FROM DAS_DD_InsertProofOfReceipt WHERE DAS_ID = @DAS_ID AND UploadConsent IS NOT NULL";
            int count = 0;
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                NpgsqlCommand cmd = new NpgsqlCommand(query, con);

                con.Open();
                cmd.Parameters.AddWithValue("@DAS_ID", dasId);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    count = reader.IsDBNull(reader.GetOrdinal("UploadConset")) ? 0 : reader.GetInt32(reader.GetOrdinal("UploadConset"));
                }
            }
            return count;
        }

        public DAS_SINGLE_POR_INSERT InsertSinglePOR(DAS_SINGLE_POR_INSERT request, int type, int empId, string empRole, int status, int ntype)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string insertQuery = string.Empty;

            using (var con = new NpgsqlConnection(connectionString))
            {
                con.Open();

                NpgsqlCommand cmd = null;

                if (type == (int)enConsentForm.uploadConsent)
                {
                    insertQuery = "CALL DD_SP_InsertProofofReceipt(:Upload, :DasId, :StatusId, :EmpId, :EmpRole, :ntype, :EntryDate)";
                    cmd = new NpgsqlCommand(insertQuery, con);
                    cmd.Parameters.AddWithValue("Upload", request.UploadProof);
                    cmd.Parameters.AddWithValue("DasId", request.Das_ID);
                    cmd.Parameters.AddWithValue("StatusId", status);
                    cmd.Parameters.AddWithValue("EmpId", empId);
                    cmd.Parameters.AddWithValue("EmpRole", empRole);
                    cmd.Parameters.AddWithValue("ntype", ntype);
                    cmd.Parameters.AddWithValue("EntryDate", DateTime.Now.ToLocalTime());
                }
                else if (type == (int)enConsentForm.RefusualComments)
                {
                    insertQuery = "CALL DD_SP_InsertRefusalPOR(:refusal, :DasId, :StatusId, :EmpId, :EmpRole, :ntype, :EntryDate)";
                    cmd = new NpgsqlCommand(insertQuery, con);
                    cmd.Parameters.AddWithValue("refusal", request.Refusal);
                    cmd.Parameters.AddWithValue("DasId", request.Das_ID);
                    cmd.Parameters.AddWithValue("StatusId", status);
                    cmd.Parameters.AddWithValue("EmpId", empId);
                    cmd.Parameters.AddWithValue("EmpRole", empRole);
                    cmd.Parameters.AddWithValue("ntype", ntype);
                    cmd.Parameters.AddWithValue("EntryDate", DateTime.Now.ToLocalTime());
                }
                else if (type == (int)enConsentForm.DelegateThisTask && request.delegateTaks.Any())
                {
                    SaveDelegateTaskPOR(request.delegateTaks, request.Das_ID, status, ntype, con);
                }

                if (cmd != null)
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                }
            }
            return request;
        }

        public void SaveDelegateTaskPOR(List<ConsentDelegateTask> delegateTasks, int dasId, int status, int ntype, NpgsqlConnection con)
        {
            string insertQuery = "CALL DD_SP_InsertDelegateTaskPOR(:StatusId, :EmpId, :EmpRole, :PersonName, :DasId, :ntype, :EntryDate)";

            foreach (ConsentDelegateTask task in delegateTasks)
            {
                using (var cmd = new NpgsqlCommand(insertQuery, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("StatusId", status);
                    cmd.Parameters.AddWithValue("EmpId", task.EmpId);
                    cmd.Parameters.AddWithValue("EmpRole", task.Designation);
                    cmd.Parameters.AddWithValue("PersonName", task.Name);
                    cmd.Parameters.AddWithValue("DasId", dasId);
                    cmd.Parameters.AddWithValue("ntype", ntype);
                    cmd.Parameters.AddWithValue("EntryDate", DateTime.Now.ToLocalTime());

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<UploadedPORData> GetProofOfReceiptData(int type)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<UploadedPORData> pendingSinglePORs = new List<UploadedPORData>();

            using (var con = new NpgsqlConnection(connectionString))
            {
                con.Open();
                string query = "CALL DD_SP_GetProofOfReceiptData(:ProofType)";

                using (var cmd = new NpgsqlCommand(query, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("ProofType", type);

                    Dictionary<int, UploadedPORData> dataDictionary = new Dictionary<int, UploadedPORData>();

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int dasId = reader.GetInt32(reader.GetOrdinal("DASId"));
                            if (!dataDictionary.ContainsKey(dasId))
                            {
                                UploadedPORData newData = new UploadedPORData
                                {
                                    DasId = dasId,
                                    TeamId = reader.GetInt32(reader.GetOrdinal("TeamId")),
                                    TeamName = reader.GetString(reader.GetOrdinal("TeamName")),
                                    DASCode = reader.GetString(reader.GetOrdinal("DASCode")),
                                    TerritoryId = reader.GetString(reader.GetOrdinal("TerritoryId")),
                                    TerritoryName = reader.GetString(reader.GetOrdinal("TerritoryName")),
                                    SPO = reader.GetString(reader.GetOrdinal("SPO_Name")),
                                    CustomerName = reader.GetString(reader.GetOrdinal("CustomerName")),
                                    City = reader.GetString(reader.GetOrdinal("CustomerCity")),
                                    Brick = reader.GetString(reader.GetOrdinal("Brick")),
                                    HonorariumAmount = reader.GetDecimal(reader.GetOrdinal("Honorarium")),
                                    DASApprovedOn = reader.GetDateTime(reader.GetOrdinal("DataEntryDateTime")),
                                    ProofUploaded = new List<DateList>()
                                };

                                newData.FormattedDASApprovedOn = DateHelper.FormatDate(newData.DASApprovedOn);
                                newData.HonorariumAmountString = newData.HonorariumAmount.ToString("N0");

                                if (type == 2)
                                {
                                    newData.Refusal = reader.GetString(reader.GetOrdinal("Proof"));
                                }

                                if (type == 1 && reader.IsDBNull(reader.GetOrdinal("UploadedOn")) == false)
                                {
                                    string image = reader.GetString(reader.GetOrdinal("Proof"));
                                    string imageUrl = GetUrlByAttachmentPath(image);

                                    DateList dateList = new DateList
                                    {
                                        UploadedDateFormatted = DateHelper.FormatDate(reader.GetDateTime(reader.GetOrdinal("UploadedOn"))),
                                        UploadedImage = imageUrl
                                    };
                                    newData.ProofUploaded.Add(dateList);
                                }

                                dataDictionary[dasId] = newData;
                            }
                            else
                            {
                                var existingData = dataDictionary[dasId];

                                if (type == 1 && !reader.IsDBNull(reader.GetOrdinal("UploadedOn")))
                                {
                                    string image = reader.GetString(reader.GetOrdinal("Proof"));
                                    string imageUrl = GetUrlByAttachmentPath(image);

                                    DateList dateList = new DateList
                                    {
                                        UploadedDateFormatted = DateHelper.FormatDate(reader.GetDateTime(reader.GetOrdinal("UploadedOn"))),
                                        UploadedImage = imageUrl
                                    };
                                    existingData.ProofUploaded.Add(dateList);
                                }
                            }
                        }
                        pendingSinglePORs.AddRange(dataDictionary.Values);

                        //UploadedPORData pendingData = new UploadedPORData();

                        //pendingData.DasId = reader.TryGetValue<int>("DASId");
                        //pendingData.TeamId = reader.TryGetValue<int>("TeamId");
                        //pendingData.TeamName = reader.TryGetValue<string>("TeamName");
                        //pendingData.TerritoryId = reader.TryGetValue<string>("TerritoryId");
                        //pendingData.TerritoryName = reader.TryGetValue<string>("TerritoryName");
                        //pendingData.SPO = reader.TryGetValue<string>("SPO_Name");
                        //pendingData.CustomerName = reader.TryGetValue<string>("CustomerName");
                        //pendingData.City = reader.TryGetValue<string>("CustomerCity");
                        //pendingData.Brick = reader.TryGetValue<string>("Brick");
                        //pendingData.HonorariumAmount = reader.TryGetValue<decimal>("Honorarium");
                        //pendingData.DASApprovedOn = reader.TryGetValue<DateTime>("DataEntryDateTime");
                        //pendingData.UploadedOn = reader.TryGetValue<DateTime>("uploadedOn");

                        //pendingData.FormattedDASApprovedOn = DateHelper.FormatDate(pendingData.DASApprovedOn);
                        //pendingData.FormattedUploaded = DateHelper.FormatDate(pendingData.UploadedOn);

                        //pendingData.Message = "Digital Signature of the doctor";
                        //if (type == (int)enPORType.UploadPOR)
                        //{
                        //    pendingData.Image = reader.TryGetValue<string>("Proof");

                        //    pendingData.ImageUrl = pendingData.Image;

                        //    if (!string.IsNullOrEmpty(pendingData.ImageUrl))
                        //    {
                        //        if (pendingData.ImageUrl.Length > 2 && pendingData.ImageUrl[1] == ':')
                        //        {
                        //            pendingData.ImageUrl = pendingData.ImageUrl.Substring(2);
                        //        }
                        //        pendingData.ImageUrl = pendingData.ImageUrl.Replace("\\", "/");
                        //    }
                        //    pendingData.ImageUrl = baseUrl + pendingData.ImageUrl;

                        //    //pendingData.Image = FileHelper.ImageToBase64ForApp(pendingData.Image);
                        //}
                        //else if (type == (int)enPORType.RefusedPOR)
                        //{
                        //    pendingData.Refusal = reader.TryGetValue<string>("Proof");
                        //}

                        //pendingSinglePORs.Add(pendingData);
                    }
                }
            }
            return pendingSinglePORs;
        }

        private string GetUrlByAttachmentPath(string ImagePath)
        {

            string baseUrl = _configuration["CorsSettings:BaseUrl"];
            string ImageUrl = ImagePath;

            if (!string.IsNullOrEmpty(ImageUrl))
            {
                if (ImageUrl.Contains("wwwroot"))
                {
                    int index = ImageUrl.IndexOf("wwwroot") + "wwwroot".Length;
                    ImageUrl = ImageUrl.Substring(index);
                }
                else
                {
                    if (ImageUrl.Length > 2 && ImageUrl[1] == ':')
                    {
                        ImageUrl = ImageUrl.Substring(2);
                    }
                }
                ImageUrl = ImageUrl.Replace("\\", "/");
            }
            return  baseUrl + ImageUrl;
        }
        public async Task<List<pendingPORData>> PendingPORInstallments(string roleJson, string role, int type , int EmpId)
        {
            List<pendingPORData> pendingSinglePORs = new List<pendingPORData>();
            var roleData = JsonSerializer.Deserialize<ProofOfReceiptPolicy>(roleJson);
            decimal policyAmount = roleData.Amount;

            var pendingPORs = await GetPendingPORs(type , EmpId);
            if (pendingPORs.Count > 0)
            {
                foreach (var item in pendingPORs)
                {
                    if (item.HonorariumAmount >= policyAmount)
                    {
                        if (roleData.ResponsiblePerson1 == role)
                        {
                            pendingSinglePORs.Add(item);
                        }
                    }
                    else if (item.HonorariumAmount < policyAmount)
                    {
                        if (roleData.ResponsiblePerson2 == role)
                        {
                            pendingSinglePORs.Add(item);
                        }
                    }
                }
            }
            return pendingSinglePORs;
        }
        public List<UploadedPORData> GetUploadPOR(int type)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<UploadedPORData> pendingSinglePORs = new List<UploadedPORData>();
            string query = string.Empty;
            string baseUrl = _configuration["CorsSettings:BaseUrl"];

            using (var con = new NpgsqlConnection(connectionString))
            {
                con.Open();
                query = "CALL DD_SP_GetUploadPOR(:ProofType)";

                using (var cmd = new NpgsqlCommand(query, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("ProofType", type);

                    Dictionary<int, UploadedPORData> dataDictionary = new Dictionary<int, UploadedPORData>();

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int dasId = reader.GetInt32(reader.GetOrdinal("DASId"));

                            if (dataDictionary.ContainsKey(dasId))
                            {
                                var existingData = dataDictionary[dasId];

                                if (!reader.IsDBNull(reader.GetOrdinal("UploadedOn")))
                                {
                                    string image = reader.GetString(reader.GetOrdinal("Proof"));
                                    string imageUrl = GetUrlByAttachmentPath(image);

                                    DateList dateList = new DateList
                                    {
                                        UploadedDateFormatted = DateHelper.FormatDate(reader.GetDateTime(reader.GetOrdinal("UploadedOn"))),
                                        UploadedImage = imageUrl
                                    };
                                    existingData.ProofUploaded.Add(dateList);
                                }
                            }
                            else
                            {
                                UploadedPORData newData = new UploadedPORData
                                {
                                    DasId = dasId,
                                    TeamId = reader.GetInt32(reader.GetOrdinal("TeamId")),
                                    TeamName = reader.GetString(reader.GetOrdinal("TeamName")),
                                    TerritoryId = reader.GetString(reader.GetOrdinal("TerritoryId")),
                                    TerritoryName = reader.GetString(reader.GetOrdinal("TerritoryName")),
                                    SPO = reader.GetString(reader.GetOrdinal("SPO_Name")),
                                    CustomerName = reader.GetString(reader.GetOrdinal("CustomerName")),
                                    City = reader.GetString(reader.GetOrdinal("CustomerCity")),
                                    Brick = reader.GetString(reader.GetOrdinal("Brick")),
                                    HonorariumAmount = reader.GetDecimal(reader.GetOrdinal("Honorarium")),
                                    DASApprovedOn = reader.GetDateTime(reader.GetOrdinal("DataEntryDateTime")),
                                    Message = "Digital Signature of the doctor",
                                    ProofUploaded = new List<DateList>()
                                };

                                newData.FormattedUploaded = DateHelper.FormatDate(newData.DASApprovedOn);

                                if (!reader.IsDBNull(reader.GetOrdinal("UploadedOn")))
                                {
                                    DateList dateList = new DateList
                                    {
                                        UploadedDateFormatted = DateHelper.FormatDate(reader.GetDateTime(reader.GetOrdinal("UploadedOn")))
                                    };
                                    newData.ProofUploaded.Add(dateList);
                                }

                                dataDictionary[dasId] = newData;
                            }
                        }

                        pendingSinglePORs.AddRange(dataDictionary.Values);
                    }
                }
            }

            return pendingSinglePORs;
        }

        public bool IsRoleMatch(string roleJson, string role)
        {
            try
            {
                var roleData = JsonSerializer.Deserialize<ProofOfReceiptPolicy>(roleJson);
                return roleData.ResponsiblePerson1 == role || roleData.ResponsiblePerson2 == role;
            }
            catch (JsonException)
            {
                return false;
            }
        }

        public string getResponsiblePerson(string roleJson)
        {
            try
            {
                var roleData = JsonSerializer.Deserialize<ProofOfReceiptPolicy>(roleJson);
                return roleData.ResponsiblePerson1;
            }
            catch (JsonException)
            {
                return "false";
            }
        }

        public List<UploadedPORData> UploodRefusedPOR(string roleJson, string role, int type)
        {
            List<UploadedPORData> pendingSinglePORs = new List<UploadedPORData>();
            var roleData = JsonSerializer.Deserialize<ProofOfReceiptPolicy>(roleJson);
            decimal policyAmount = roleData.Amount;
            var pendingPORs = GetProofOfReceiptData(type);

            if (pendingPORs.Count > 0)
            {
                foreach (var item in pendingPORs)
                {
                    if (item.HonorariumAmount >= policyAmount)
                    {
                        if (roleData.ResponsiblePerson1 == role)
                        {
                            pendingSinglePORs.Add(item);
                        }
                    }
                    else if (item.HonorariumAmount < policyAmount)
                    {
                        if (roleData.ResponsiblePerson2 == role)
                        {
                            pendingSinglePORs.Add(item);
                        }
                    }
                }
            }
            return pendingSinglePORs;
        }


        public List<UploadedPORData> UploodPOR(string roleJson, string role, int type)
        {
            List<UploadedPORData> pendingSinglePORs = new List<UploadedPORData>();
            var roleData = JsonSerializer.Deserialize<ProofOfReceiptPolicy>(roleJson);
            decimal policyAmount = roleData.Amount;
            var pendingPORs = GetUploadPOR(type);

            if (pendingPORs.Count > 0)
            {
                foreach (var item in pendingPORs)
                {
                    if (item.HonorariumAmount >= policyAmount)
                    {
                        if (roleData.ResponsiblePerson1 == role)
                        {
                            pendingSinglePORs.Add(item);
                        }
                    }
                    else if (item.HonorariumAmount < policyAmount)
                    {
                        if (roleData.ResponsiblePerson2 == role)
                        {
                            pendingSinglePORs.Add(item);
                        }
                    }
                }
            }
            return pendingSinglePORs;
        }
        public bool SendPORInstallmentEmail()
        {
            string connectionString = _configuration.GetConnectionString("connectionString");
            string query = "CALL DD_SP_RemainingPORInstallments()";

            using (var connection = new NpgsqlConnection(connectionString))
            {
                var cmd = new NpgsqlCommand(query, connection);
                cmd.CommandType = CommandType.Text;

                try
                {
                    connection.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (PostgresException ex)
                {
                    Console.WriteLine($"PostgreSQL Error: {ex.Message}");
                    return false;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    return false;
                }
            }
        }
    }


    public class pendingPORData
    {
        public int DasId { get; set; }
        public int TeamId { get; set; }
        public string TeamName { get; set; }
        public string DASCode { get; set; }
        public string TerritoryId { get; set; }
        public string TerritoryName { get; set; }
        public string SPO { get; set; }
        public string CustomerName { get; set; }
        public string City { get; set; }
        public string Brick { get; set; }
        public decimal HonorariumAmount { get; set; }
        public string HonorariumAmountString { get; set; }
        public DateTime DASApprovedOn { get; set; }
        public DateTime ProofRequiredSince { get; set; }
        public int noOfMonths { get; set; }
        public int Count { get; set; }
        public string FormattedDASApprovedOn { get; set; }
        public string FormattedProofRequiredSince { get; set; }
    }

    public class DAS_SINGLE_POR_INSERT
    {
        public int Das_ID { get; set; }
        public string UploadProof { get; set; }
        public string Refusal { get; set; }
        public List<ConsentDelegateTask> delegateTaks { get; set; }
    }

    public class DAS_MULTIPLE_POR_INSERT
    {
        public int Das_ID { get; set; }
        public List<string> UploadProofs { get; set; }
        public string Refusal { get; set; }
        public List<ConsentDelegateTask> delegateTaks { get; set; }
    }

    public class UploadedPORData
    {
        public int DasId { get; set; }
        public int TeamId { get; set; }
        public string TeamName { get; set; }
        public string DASCode { get; set; }
        public string TerritoryId { get; set; }
        public string TerritoryName { get; set; }
        public string SPO { get; set; }
        public string CustomerName { get; set; }
        public string City { get; set; }
        public string Brick { get; set; }
        public decimal HonorariumAmount { get; set; }
        public string HonorariumAmountString { get; set; }
        public DateTime DASApprovedOn { get; set; }
        public DateTime UploadedOn { get; set; }
        public string Message { get; set; }
        //public string Image { get; set; }
        //public string ImageUrl { get; set; }
        public string Refusal { get; set; }
        public List<DateList> ProofUploaded { get; set; }
        public UploadedPORData()
        {
            ProofUploaded = new List<DateList>();
        }
        public string FormattedDASApprovedOn { get; set; }
        public string FormattedUploaded { get; set; }
    }
    public class DateList
    {       
        public string UploadedDateFormatted { get; set; }
        public string UploadedImage { get; set; }

    }

    public class RoleMatchResult
    {
        public bool IsMatch { get; set; }
        public decimal Amount { get; set; }
        public string ResponsiblePerson1 { get; set; }
        public string ResponsiblePerson2 { get; set; }
    }

}
