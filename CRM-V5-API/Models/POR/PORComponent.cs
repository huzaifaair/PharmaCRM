using CRM_V5_API.Controllers.DAS;
using CRM_V5_API.Helper;
using CRM_V5_API.Models.ConsentForm;
using CRM_V5_API.Models.DAS;
using CRM_V5_API.Models.Policies;
using CRM_V5_API.Models.UnderPerformingDASComponent;
using CRM_V5_API.Service;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Ocsp;
using SoftronicServices;
using System.Data;
using System.Data.SqlClient;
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
        public List<pendingPORData> GetPendingPORs(int type)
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
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            pendingPORData pendingData = new pendingPORData();

                            pendingData.DasId = reader.TryGetValue<int>("DASId");
                            pendingData.TeamId = reader.TryGetValue<int>("TeamId");
                            pendingData.TeamName = reader.TryGetValue<string>("TeamName");
                            pendingData.TerritoryId = reader.TryGetValue<string>("TerritoryId");
                            pendingData.TerritoryName = reader.TryGetValue<string>("TerritoryName");
                            pendingData.SPO = reader.TryGetValue<string>("SPO_Name");
                            pendingData.CustomerName = reader.TryGetValue<string>("CustomerName");
                            pendingData.City = reader.TryGetValue<string>("CustomerCity");
                            pendingData.Brick = reader.TryGetValue<string>("Brick");
                            pendingData.HonorariumAmount = reader.TryGetValue<decimal>("Honorarium");
                            pendingData.DASApprovedOn = reader.TryGetValue<DateTime>("DataEntryDateTime");

                            pendingData.ProofRequiredSince = DateTime.MinValue;
                            pendingData.noOfMonths = reader.TryGetValue<int>("NoofMonths");
                            pendingData.Count = uploadedProofCount(pendingData.DasId);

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
            string query = "select count(*) UploadConset from DAS_DD_InsertProofOfReceipt where DAS_ID = @DAS_ID AND UploadConsent IS NOT NULL";
            int count = 0;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                cmd.Parameters.AddWithValue("@DAS_ID", dasId);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    count = reader.TryGetValue<int>("UploadConset");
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
                    var file = FileHelper.SaveImage(request.UploadProof);

                    cmd.Parameters.AddWithValue("@Upload", file);
                    cmd.Parameters.AddWithValue("@DasId", request.Das_ID);
                    cmd.Parameters.AddWithValue("@StatusId", status);
                    cmd.Parameters.AddWithValue("@EmpId", empId);
                    cmd.Parameters.AddWithValue("@EmpRole", empRole);
                    cmd.Parameters.AddWithValue("@ntype", ntype);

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

                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
        
        public List<UploadedPORData> GetProofOfReceiptData(int type)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<UploadedPORData> pendingSinglePORs = new List<UploadedPORData>();
            string query = string.Empty;            

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                query = "DD_SP_GetProofOfReceiptData";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProofType", type);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            UploadedPORData pendingData = new UploadedPORData();

                            pendingData.DasId = reader.TryGetValue<int>("DASId");
                            pendingData.TeamId = reader.TryGetValue<int>("TeamId");
                            pendingData.TeamName = reader.TryGetValue<string>("TeamName");
                            pendingData.TerritoryId = reader.TryGetValue<string>("TerritoryId");
                            pendingData.TerritoryName = reader.TryGetValue<string>("TerritoryName");
                            pendingData.SPO = reader.TryGetValue<string>("SPO_Name");
                            pendingData.CustomerName = reader.TryGetValue<string>("CustomerName");
                            pendingData.City = reader.TryGetValue<string>("CustomerCity");
                            pendingData.Brick = reader.TryGetValue<string>("Brick");
                            pendingData.HonorariumAmount = reader.TryGetValue<decimal>("Honorarium");
                            pendingData.DASApprovedOn = reader.TryGetValue<DateTime>("DataEntryDateTime");
                            pendingData.UploadedOn = reader.TryGetValue<DateTime>("uploadedOn");
                            pendingData.ProofUploaded = reader.TryGetValue<DateTime>("uploadedOn");
                            pendingData.Message = "Digital Signature of the doctor";
                            if (type == (int)enPORType.UploadPOR)
                            {
                                pendingData.Image = reader.TryGetValue<string>("Proof");
                                pendingData.Image = FileHelper.ImageToBase64ForApp(pendingData.Image);
                            }
                            else if (type == (int)enPORType.RefusedPOR)
                            {                                
                                pendingData.Refusal = reader.TryGetValue<string>("Proof");
                            }

                            pendingSinglePORs.Add(pendingData);
                        }
                    }
                }
            }
            return pendingSinglePORs;
        }
        public async Task<List<pendingPORData>> GetPORGreaterAmount(decimal policyAmount, int type, int ntype)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<pendingPORData> pendingSinglePORs = new List<pendingPORData>();
            string query = string.Empty;            
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                if (type == (int)enpendingPORTypes.SinglePORType)
                {
                   query = "DD_SP_GetSinglePORGreaterLessThan";

                }
                else if (type == (int)enpendingPORTypes.MultiplePORType)
                {
                    query = "DD_SP_GetMultiplePORGreaterLessThan";
                }

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Amount", policyAmount);
                    cmd.Parameters.AddWithValue("@ntype", ntype);
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            pendingPORData pendingData = new pendingPORData();

                            pendingData.DasId = reader.TryGetValue<int>("DASId");
                            pendingData.TeamId = reader.TryGetValue<int>("TeamId");
                            pendingData.TeamName = reader.TryGetValue<string>("TeamName");
                            pendingData.TerritoryId = reader.TryGetValue<string>("TerritoryId");
                            pendingData.TerritoryName = reader.TryGetValue<string>("TerritoryName");
                            pendingData.SPO = reader.TryGetValue<string>("SPO_Name");
                            pendingData.CustomerName = reader.TryGetValue<string>("CustomerName");
                            pendingData.City = reader.TryGetValue<string>("CustomerCity");
                            pendingData.Brick = reader.TryGetValue<string>("Brick");
                            pendingData.HonorariumAmount = reader.TryGetValue<decimal>("Honorarium");
                            pendingData.DASApprovedOn = reader.TryGetValue<DateTime>("DataEntryDateTime");

                            pendingData.ProofRequiredSince = DateTime.MinValue;
                            pendingData.noOfMonths = reader.TryGetValue<int>("NoofMonths");
                            pendingData.Count = uploadedProofCount(pendingData.DasId);

                            pendingSinglePORs.Add(pendingData);
                        }
                    }
                }
            }
            return pendingSinglePORs;
        }
        public async Task<List<UploadedPORData>> GetPORGreaterAmountForUpload(decimal policyAmount, int type, int ntype)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            List<UploadedPORData> pendingSinglePORs = new List<UploadedPORData>();
            string query = string.Empty;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                if (ntype == (int)enGreaterLessType.GreaterThan)
                {
                    query = "DD_SP_GetProofOfReceiptDataGreaterThan";
                }
                else if (type == (int)enGreaterLessType.LessThan)
                {
                    query = "DD_SP_GetProofOfReceiptDataLessThan";
                }

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ProofType", type);//type = 1 for fetch upload and type = 2 fetch upload refused comment
                    cmd.Parameters.AddWithValue("@Amount", policyAmount);                     

                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            UploadedPORData pendingData = new UploadedPORData();

                            pendingData.DasId = reader.TryGetValue<int>("DASId");
                            pendingData.TeamId = reader.TryGetValue<int>("TeamId");
                            pendingData.TeamName = reader.TryGetValue<string>("TeamName");
                            pendingData.TerritoryId = reader.TryGetValue<string>("TerritoryId");
                            pendingData.TerritoryName = reader.TryGetValue<string>("TerritoryName");
                            pendingData.SPO = reader.TryGetValue<string>("SPO_Name");
                            pendingData.CustomerName = reader.TryGetValue<string>("CustomerName");
                            pendingData.City = reader.TryGetValue<string>("CustomerCity");
                            pendingData.Brick = reader.TryGetValue<string>("Brick");
                            pendingData.HonorariumAmount = reader.TryGetValue<decimal>("Honorarium");
                            pendingData.DASApprovedOn = reader.TryGetValue<DateTime>("DataEntryDateTime");
                            pendingData.Message = "Digital Signature of the doctor";
                            if (type == (int)enPORType.UploadPOR)
                            {
                                pendingData.Image = reader.TryGetValue<string>("Proof");
                                pendingData.Image = FileHelper.ImageToBase64ForApp(pendingData.Image);
                            }
                            else if (type == (int)enPORType.RefusedPOR)
                            {
                                pendingData.Refusal = reader.TryGetValue<string>("Proof");
                            }                            
                            pendingSinglePORs.Add(pendingData);
                        }
                    }
                }
            }
            return pendingSinglePORs;
        }


        public async Task<List<pendingPORData>> IsPORAccessible(string role,int type)
        {
            List<pendingPORData> porData = new List<pendingPORData>();
            string connectionString = _configuration.GetConnectionString("connectionString");            
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = " SELECT Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = @PolicyId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PolicyId", enDAS_DD_PoliciesMasterTAB.ProofOfReceptPolicy);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string roleJson = reader.TryGetValue<string>("Settings");
                            porData = await AmountCheckAndGetData(roleJson, role, type);                           
                        }
                    }
                }
            }
            return porData;
        }

        private async Task<List<pendingPORData>> AmountCheckAndGetData(string roleJson, string role, int type)
        {
            List<pendingPORData> pendingSinglePORs = new List<pendingPORData>();
            var roleData = JsonSerializer.Deserialize<ProofOfReceiptPolicy>(roleJson);
            decimal policyAmount = roleData.Amount;
            var pendingPORs = GetPendingPORs(type);
            var user = _tokenService.GetUserData();
            if (pendingPORs.Count > 0)
            {
                foreach (var item in pendingPORs)
                {
                    if (item.HonorariumAmount > policyAmount)
                    {
                        if (roleData.ResponsiblePerson1 == role)
                        {                            
                            int ntype = (int)enGreaterLessType.GreaterThan;
                            var tmp = await GetPORGreaterAmount(roleData.Amount, type, ntype);
                            pendingSinglePORs.AddRange(tmp);
                        }
                    }
                    else if (item.HonorariumAmount < policyAmount)
                    {
                        if (roleData.ResponsiblePerson2 == role)
                        {
                            int ntype = (int)enGreaterLessType.LessThan;
                            var tmp = await GetPORGreaterAmount(roleData.Amount, type, ntype);
                            pendingSinglePORs.AddRange(tmp);
                        }
                    }
                }
            }            
            return pendingSinglePORs;
        }

        public bool IsPORAccessForInsert(string role)
        {

            string connectionString = _configuration.GetConnectionString("connectionString");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = " SELECT Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = @PolicyId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PolicyId", enDAS_DD_PoliciesMasterTAB.ProofOfReceptPolicy);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string roleJson = reader.TryGetValue<string>("Settings");

                            if (IsRoleMatch(roleJson, role))
                            {
                                return true;
                            }
                        }
                    }
                }
            }
            return false;
        }
        private bool IsRoleMatch(string roleJson, string role)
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


        public async Task<List<UploadedPORData>> IsPORAccessibleForUpload(string role, int type)
        {
            List<UploadedPORData> porData = new List<UploadedPORData>();
            string connectionString = _configuration.GetConnectionString("connectionString");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = " SELECT Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = @PolicyId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PolicyId", enDAS_DD_PoliciesMasterTAB.ProofOfReceptPolicy);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string roleJson = reader.TryGetValue<string>("Settings");
                            porData = await AmountCheckAndGetDataForUpload(roleJson, role, type);
                        }
                    }
                }
            }
            return porData;
        }

        private async Task<List<UploadedPORData>> AmountCheckAndGetDataForUpload(string roleJson, string role, int type)
        {
            List<UploadedPORData> pendingSinglePORs = new List<UploadedPORData>();
            var roleData = JsonSerializer.Deserialize<ProofOfReceiptPolicy>(roleJson);
            decimal policyAmount = roleData.Amount;
            var pendingPORs = GetProofOfReceiptData(type);

            if (pendingPORs.Count > 0)
            {
                foreach (var item in pendingPORs)
                {
                    if (item.HonorariumAmount > policyAmount)
                    {
                        if (roleData.ResponsiblePerson1 == role)
                        {
                            int ntype = (int)enGreaterLessType.GreaterThan;
                            var tmp = await GetPORGreaterAmountForUpload(roleData.Amount, type, ntype);
                            pendingSinglePORs.AddRange(tmp);
                        }
                    }
                    else if (item.HonorariumAmount < policyAmount)
                    {
                        if (roleData.ResponsiblePerson2 == role)
                        {
                            int ntype = (int)enGreaterLessType.LessThan;
                            var tmp = await GetPORGreaterAmountForUpload(roleData.Amount, type, ntype);

                            pendingSinglePORs.AddRange(tmp);
                        }
                    }
                }
            }
            return pendingSinglePORs;
        }

    }


    public class pendingPORData
    {
        public int DasId { get; set; }
        public int TeamId { get; set; }
        public string TeamName { get; set; }
        public string TerritoryId { get; set; }
        public string TerritoryName { get; set; }
        public string SPO { get; set; }
        public string CustomerName { get; set; }
        public string City { get; set; }
        public string Brick { get; set; }
        public decimal HonorariumAmount { get; set; }
        public DateTime DASApprovedOn { get; set; }
        public DateTime ProofRequiredSince { get; set; }
        public int noOfMonths { get; set; }
        public int Count { get; set; }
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
        public string TerritoryId { get; set; }
        public string TerritoryName { get; set; }
        public string SPO { get; set; }
        public string CustomerName { get; set; }
        public string City { get; set; }
        public string Brick { get; set; }
        public decimal HonorariumAmount { get; set; }
        public DateTime DASApprovedOn { get; set; }
        public DateTime UploadedOn { get; set; }
        public DateTime ProofUploaded { get; set; }
        public string Message { get; set; }
        public string Image { get; set; }
        public string Refusal { get; set; }
    }

    public class RoleMatchResult
    {
        public bool IsMatch { get; set; }
        public decimal Amount { get; set; }
        public string ResponsiblePerson1 { get; set; }
        public string ResponsiblePerson2 { get; set; }
    }

}
