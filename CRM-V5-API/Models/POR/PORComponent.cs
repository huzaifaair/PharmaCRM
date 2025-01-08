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

        public List<pendingPORData> GetPendingPORs(int type , int EmpId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<pendingPORData> pendingSinglePORs = new List<pendingPORData>();
            string query = string.Empty;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                if (type == (int)enpendingPORTypes.SinglePORType)
                {
                    query = "DD_SP_GETPENDINGPOR";
                }
                else if (type == (int)enpendingPORTypes.MultiplePORType)
                {
                    query = "DD_SP_GETPENDINGMULTIPOR";
                }

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@EmpId" , EmpId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            pendingPORData pendingData = new pendingPORData();

                            pendingData.DasId = reader.TryGetValue<int>("DASId");
                            pendingData.TeamId = reader.TryGetValue<int>("TeamId");
                            pendingData.TeamName = reader.TryGetValue<string>("TeamName");
                            pendingData.DASCode = reader.TryGetValue<string>("DASCode");
                            pendingData.TerritoryId = reader.TryGetValue<string>("TerritoryId");
                            pendingData.TerritoryName = reader.TryGetValue<string>("TerritoryName");
                            pendingData.SPO = reader.TryGetValue<string>("SPO_Name");
                            pendingData.CustomerName = reader.TryGetValue<string>("CustomerName");
                            pendingData.City = reader.TryGetValue<string>("CustomerCity");
                            pendingData.Brick = reader.TryGetValue<string>("Brick");
                            pendingData.HonorariumAmount = reader.TryGetValue<decimal>("Honorarium");
                            pendingData.DASApprovedOn = reader.TryGetValue<DateTime>("DataEntryDateTime");
                            pendingData.FormattedDASApprovedOn = DateHelper.FormatDate(pendingData.DASApprovedOn);

                            pendingData.ProofRequiredSince = DateTime.MinValue;
                            pendingData.FormattedProofRequiredSince = DateHelper.FormatDate(pendingData.ProofRequiredSince);

                            pendingData.noOfMonths = reader.TryGetValue<int>("NoofMonths");
                            pendingData.Count = uploadedProofCount(pendingData.DasId);
                            pendingData.HonorariumAmountString = pendingData.HonorariumAmount.ToString("N0");
                            pendingSinglePORs.Add(pendingData);
                        }
                    }
                }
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

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                if (type == (int)enConsentForm.uploadConsent)
                {
                    con.Open();
                    insertQuery = "DD_SP_InsertProofofReceipt";
                    SqlCommand cmd = new SqlCommand(insertQuery, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    //var file = FileHelper.SaveImage(request.UploadProof);

                    cmd.Parameters.AddWithValue("@Upload", request.UploadProof);
                    cmd.Parameters.AddWithValue("@DasId", request.Das_ID);
                    cmd.Parameters.AddWithValue("@StatusId", status);
                    cmd.Parameters.AddWithValue("@EmpId", empId);
                    cmd.Parameters.AddWithValue("@EmpRole", empRole);
                    cmd.Parameters.AddWithValue("@ntype", ntype);
                    cmd.Parameters.AddWithValue("@EntryDate", DateTime.Now.ToLocalTime());

                    cmd.ExecuteNonQuery();
                }
                else if (type == (int)enConsentForm.RefusualComments)
                {
                    con.Open();
                    insertQuery = "DD_SP_InsertRefusalPOR";
                    SqlCommand cmd = new SqlCommand(insertQuery, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@refusal", request.Refusal);
                    cmd.Parameters.AddWithValue("@DasId", request.Das_ID);
                    cmd.Parameters.AddWithValue("@StatusId", status);
                    cmd.Parameters.AddWithValue("@EmpId", empId);
                    cmd.Parameters.AddWithValue("@EmpRole", empRole);
                    cmd.Parameters.AddWithValue("@ntype", ntype);
                    cmd.Parameters.AddWithValue("@EntryDate", DateTime.Now.ToLocalTime());

                    cmd.ExecuteNonQuery();
                }
                else if (type == (int)enConsentForm.DelegateThisTask)
                {
                    if (request.delegateTaks.Count > 0)
                    {
                        SaveDelegateTaskPOR(request.delegateTaks, request.Das_ID, status, ntype);
                    }
                }
            }
            return request;
        }

        public void SaveDelegateTaskPOR(List<ConsentDelegateTask> delegateTasks, int dasId, int status, int ntype)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            foreach (ConsentDelegateTask task in delegateTasks)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string insertQuery = "DD_SP_InsertDelegateTaskPOR";
                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@StatusId", status);
                        cmd.Parameters.AddWithValue("@EmpId", task.EmpId);
                        cmd.Parameters.AddWithValue("@EmpRole", task.Designation);
                        cmd.Parameters.AddWithValue("@PersonName", task.Name);
                        cmd.Parameters.AddWithValue("@DasId", dasId);
                        cmd.Parameters.AddWithValue("@ntype", ntype);
                        cmd.Parameters.AddWithValue("@EntryDate", DateTime.Now.ToLocalTime());

                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        public List<UploadedPORData> GetProofOfReceiptData(int type)
        {
            DataTable dt = new DataTable();
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<UploadedPORData> pendingSinglePORs = new List<UploadedPORData>();
            string query = string.Empty;
            string baseUrl = _configuration["CorsSettings:BaseUrl"];
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                query = "DD_SP_GetProofOfReceiptData";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProofType", type);

                    Dictionary<int, UploadedPORData> dataDictionary = new Dictionary<int, UploadedPORData>();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        //dt.Load(reader);
                        while (reader.Read())
                        {
                            int dasId = reader.TryGetValue<int>("DASId");
                            if (dataDictionary.ContainsKey(dasId))
                            {
                                var existingData = dataDictionary[dasId];

                                if (reader["UploadedOn"] != DBNull.Value && type == 1)
                                {
                                    string Image = reader.TryGetValue<string>("Proof");

                                    string ImageUrl = GetUrlByAttachmentPath(Image);

                                    
                                    DateList dateList = new DateList
                                    {
                                        UploadedDateFormatted = DateHelper.FormatDate(reader.GetDateTime(reader.GetOrdinal("UploadedOn"))),
                                        UploadedImage = ImageUrl
                                    };
                                    existingData.ProofUploaded.Add(dateList);
                                }
                            }
                            else
                            {
                                UploadedPORData newData = new UploadedPORData
                                {
                                    DasId = dasId,
                                    TeamId = reader.TryGetValue<int>("TeamId"),
                                    TeamName = reader.TryGetValue<string>("TeamName"),
                                    DASCode = reader.TryGetValue<string>("DASCode"),
                                    TerritoryId = reader.TryGetValue<string>("TerritoryId"),
                                    TerritoryName = reader.TryGetValue<string>("TerritoryName"),
                                    SPO = reader.TryGetValue<string>("SPO_Name"),
                                    CustomerName = reader.TryGetValue<string>("CustomerName"),
                                    City = reader.TryGetValue<string>("CustomerCity"),
                                    Brick = reader.TryGetValue<string>("Brick"),
                                    HonorariumAmount = reader.TryGetValue<decimal>("Honorarium"),
                                    DASApprovedOn = reader.TryGetValue<DateTime>("DataEntryDateTime"),
                                    UploadedOn = reader.TryGetValue<DateTime>("UploadedOn"),
                                    Message = "Digital Signature of the doctor",
                                    ProofUploaded = new List<DateList>()
                                };
                                newData.FormattedDASApprovedOn = DateHelper.FormatDate(newData.DASApprovedOn);
                                newData.FormattedUploaded = DateHelper.FormatDate(newData.UploadedOn);
                                newData.HonorariumAmountString = newData.HonorariumAmount.ToString("N0");
                                if (type == 2)
                                {
                                    newData.Refusal = reader.TryGetValue<string>("Proof");
                                }
                                if (reader.TryGetValue<DateTime?>("UploadedOn") != null && type == 1)
                                {

                                    string Image = reader.TryGetValue<string>("Proof");

                                    string ImageUrl = GetUrlByAttachmentPath(Image);

                                    DateList dateList = new DateList
                                    {
                                        UploadedDateFormatted = DateHelper.FormatDate(reader.GetDateTime(reader.GetOrdinal("UploadedOn"))),
                                        UploadedImage = ImageUrl
                                    };
                                    newData.ProofUploaded.Add(dateList);
                                }
                                dataDictionary[dasId] = newData;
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
        public List<pendingPORData> PendingPORInstallments(string roleJson, string role, int type , int EmpId)
        {
            List<pendingPORData> pendingSinglePORs = new List<pendingPORData>();
            var roleData = JsonSerializer.Deserialize<ProofOfReceiptPolicy>(roleJson);
            decimal policyAmount = roleData.Amount;

            var pendingPORs = GetPendingPORs(type , EmpId);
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
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                query = "DD_SP_GetUploadPOR";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        Dictionary<int, UploadedPORData> dataDictionary = new Dictionary<int, UploadedPORData>();

                        while (reader.Read())
                        {
                            int dasId = reader.TryGetValue<int>("DASId");
                            if (dataDictionary.ContainsKey(dasId))
                            {
                                var existingData = dataDictionary[dasId];

                                if (reader["UploadedOn"] != DBNull.Value)
                                {
                                    string Image = reader.TryGetValue<string>("Proof");

                                    string ImageUrl = GetUrlByAttachmentPath(Image);

                                    DateList dateList = new DateList
                                    {
                                        UploadedDateFormatted = DateHelper.FormatDate(reader.GetDateTime(reader.GetOrdinal("UploadedOn"))),
                                        UploadedImage = ImageUrl
                                    };
                                    existingData.ProofUploaded.Add(dateList);
                                }
                            }
                            else
                            {
                                UploadedPORData newData = new UploadedPORData
                                {
                                    DasId = dasId,
                                    TeamId = reader.TryGetValue<int>("TeamId"),
                                    TeamName = reader.TryGetValue<string>("TeamName"),
                                    TerritoryId = reader.TryGetValue<string>("TerritoryId"),
                                    TerritoryName = reader.TryGetValue<string>("TerritoryName"),
                                    SPO = reader.TryGetValue<string>("SPO_Name"),
                                    CustomerName = reader.TryGetValue<string>("CustomerName"),
                                    City = reader.TryGetValue<string>("CustomerCity"),
                                    Brick = reader.TryGetValue<string>("Brick"),
                                    HonorariumAmount = reader.TryGetValue<decimal>("Honorarium"),
                                    DASApprovedOn = reader.TryGetValue<DateTime>("DataEntryDateTime"),                                    
                                    Message = "Digital Signature of the doctor",
                                    ProofUploaded = new List<DateList>()
                                };
                                newData.FormattedUploaded = DateHelper.FormatDate(newData.DASApprovedOn);

                                if (reader["UploadedOn"] != DBNull.Value)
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
        public bool SendPORInstallmentEmail() {
            string connectionString = _configuration.GetConnectionString("connectionString");
            string query = "DD_SP_RemainingPORInstallments";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.CommandType = CommandType.StoredProcedure;
                try
                {
                    connection.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"SQL Error: {ex.Message}");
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
