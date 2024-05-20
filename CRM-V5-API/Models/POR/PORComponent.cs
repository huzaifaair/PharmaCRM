using CRM_V5_API.Controllers.DAS;
using CRM_V5_API.Helper;
using CRM_V5_API.Models.ConsentForm;
using CRM_V5_API.Models.DAS;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Ocsp;
using SoftronicServices;
using System.Data;
using System.Data.SqlClient;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;

namespace CRM_V5_API.Models.POR
{
    public class PORComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);

        public PORComponent(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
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
                    query = "SELECT das.DASId, das.TeamId, tm.name as TeamName, das.TerritoryId, ter.TerritoryName, das.SPO_Name, das.CustomerName, das.CustomerCity, das.Honorarium, trans.DataEntryDateTime, das.NoofMonths, p.ProjectId, br.Brick FROM DAS_DD_DASProject das " +
                               "INNER JOIN SS_TEAM tm ON das.TeamId = tm.TeamId " +
                               "INNER JOIN tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId " +
                               "INNER JOIN DAS_DD_TransactionLogTAB trans ON das.DASId = trans.Code " +
                               "INNER JOIN DAS_DD_Project p ON das.ProjectId = p.ProjectId " +
                               "INNER JOIN DAS_DD_ProjMedical med ON p.ProjectId = med.ProjectId " +
                               "INNER JOIN SS_Retailer ret ON med.MedicalStoreId = ret.RetailerID " +
                               "INNER JOIN SS_Brick br ON ret.BrickID = br.BrickID WHERE das.ProjectStatusId = 3 AND das.NoofMonths = 1 ORDER BY das.DASId DESC";
                }
                else if (type == (int)enpendingPORTypes.MultiplePORType)
                {
                    query = "SELECT das.DASId, das.TeamId, tm.name as TeamName, das.TerritoryId, ter.TerritoryName, das.SPO_Name, das.CustomerName, das.CustomerCity, das.Honorarium, trans.DataEntryDateTime, das.NoofMonths, p.ProjectId, br.Brick FROM DAS_DD_DASProject das " +
                               "INNER JOIN SS_TEAM tm ON das.TeamId = tm.TeamId " +
                               "INNER JOIN tblTerritoryMasterNew ter ON das.TerritoryId = ter.TerritoryId " +
                               "INNER JOIN DAS_DD_TransactionLogTAB trans ON das.DASId = trans.Code " +
                               "INNER JOIN DAS_DD_Project p ON das.ProjectId = p.ProjectId " +
                               "INNER JOIN DAS_DD_ProjMedical med ON p.ProjectId = med.ProjectId " +
                               "INNER JOIN SS_Retailer ret ON med.MedicalStoreId = ret.RetailerID " +
                               "INNER JOIN SS_Brick br ON ret.BrickID = br.BrickID WHERE das.ProjectStatusId = 3 AND das.NoofMonths > 1 ORDER BY das.DASId DESC";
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


        public DAS_SINGLE_POR_INSERT InsertSinglePOR(DAS_SINGLE_POR_INSERT request, int type, int empId, string empRole, int status)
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
                    cmd.ExecuteNonQuery();
                }
                else if (type == (int)enConsentForm.DelegateThisTask)
                {
                    if (request.delegateTaks.Count > 0)
                    {
                        SaveDelegateTaskPOR(request.delegateTaks, request.Das_ID, status);
                    }
                }
            }
            return request;
        }

        public void SaveDelegateTaskPOR(List<ConsentDelegateTask> delegateTasks, int dasId, int status)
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

                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        public DAS_MULTIPLE_POR_INSERT InsertMultiplePOR(DAS_MULTIPLE_POR_INSERT request, int type, int empId, string empRole, int status)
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
                    if (request.UploadProofs.Count() > 0)
                    {
                        foreach (var item in request.UploadProofs)
                        {
                            var file = FileHelper.SaveImage(item);
                            cmd.Parameters.AddWithValue("@Upload", file);
                            cmd.Parameters.AddWithValue("@DasId", request.Das_ID);
                            cmd.Parameters.AddWithValue("@StatusId", status);
                            cmd.Parameters.AddWithValue("@EmpId", empId);
                            cmd.Parameters.AddWithValue("@EmpRole", empRole);
                            cmd.ExecuteNonQuery();
                        }
                    }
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
                    cmd.ExecuteNonQuery();
                }
                else if (type == (int)enConsentForm.DelegateThisTask)
                {
                    if (request.delegateTaks.Count > 0)
                    {
                        SaveDelegateTaskPOR(request.delegateTaks, request.Das_ID, status);
                    }
                }
            }
            return request;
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
}
