using CRM_V5_API.Controllers.DAS;
using CRM_V5_API.Models.ConsentForm;
using CRM_V5_API.Models.DAS;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Ocsp;
using SoftronicServices;
using System.Data;
using System.Data.SqlClient;

namespace CRM_V5_API.Models.POR
{
    public class PORComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);

        private readonly ILogger<PORComponent> _logger;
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

                            pendingData.DasId = Convert.ToInt32(reader["DASId"]);
                            pendingData.TeamId = Convert.ToInt32(reader["TeamId"]);
                            pendingData.TeamName = reader.IsDBNull(reader.GetOrdinal("TeamName")) ? null : reader.GetString(reader.GetOrdinal("TeamName"));
                            pendingData.TerritoryId = reader.IsDBNull(reader.GetOrdinal("TerritoryId")) ? null : reader.GetInt32(reader.GetOrdinal("TerritoryId")).ToString();
                            pendingData.TerritoryName = reader.IsDBNull(reader.GetOrdinal("TerritoryName")) ? null : reader.GetString(reader.GetOrdinal("TerritoryName"));
                            pendingData.SPO = reader.IsDBNull(reader.GetOrdinal("SPO_Name")) ? "" : reader.GetString(reader.GetOrdinal("SPO_Name"));
                            pendingData.CustomerName = reader.IsDBNull(reader.GetOrdinal("CustomerName")) ? null : reader.GetString(reader.GetOrdinal("CustomerName"));
                            pendingData.City = reader.IsDBNull(reader.GetOrdinal("CustomerCity")) ? null : reader.GetString(reader.GetOrdinal("CustomerCity"));
                            pendingData.Brick = reader.IsDBNull(reader.GetOrdinal("Brick")) ? null : reader.GetString(reader.GetOrdinal("Brick"));
                            pendingData.HonorariumAmount = reader.IsDBNull(reader.GetOrdinal("Honorarium")) ? 0 : (decimal)reader["Honorarium"];
                            pendingData.DASApprovedOn = reader.IsDBNull(reader.GetOrdinal("DataEntryDateTime")) ? DateTime.MinValue : Convert.ToDateTime(reader["DataEntryDateTime"]);
                            pendingData.ProofRequiredSince = DateTime.MinValue;

                            pendingSinglePORs.Add(pendingData);
                        }
                    }
                }
            }
            return pendingSinglePORs;
        }

        public DAS_SINGLE_POR_INSERT InsertSinglePOR(DAS_SINGLE_POR_INSERT request, int type, int empId, string empRole, int status)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            DASComponent dc = new DASComponent(_configuration) ;
            DAS_SINGLE_POR_INSERT _savePorData = new DAS_SINGLE_POR_INSERT();
            string insertQuery = string.Empty;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                if (type == (int)enConsentForm.uploadConsent)
                {
                    insertQuery = "DD_SP_InsertProofofReceipt";
                    SqlCommand cmd = new SqlCommand(insertQuery, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    var file = dc.SaveImage(request.UploadProof);

                    cmd.Parameters.AddWithValue("@Upload", file);
                    cmd.Parameters.AddWithValue("@DasId", request.Das_ID);
                    cmd.Parameters.AddWithValue("@StatusId", status);
                    cmd.Parameters.AddWithValue("@EmpId", empId);
                    cmd.Parameters.AddWithValue("@EmpRole", status);
                    
                    cmd.ExecuteNonQuery();
                }
                else if (type == (int)enConsentForm.RefusualComments)
                {
                    insertQuery = @"INSERT INTO DAS_DD_InsertProofOfReceipt (Refusal,DAS_ID) VALUES (@Refusal, @DAS_ID)";
                    SqlCommand cmd = new SqlCommand(insertQuery, con);
                    cmd.Parameters.AddWithValue("@Refusal", request.Refusal);
                    cmd.Parameters.AddWithValue("@DAS_ID", request.Das_ID);
                    cmd.ExecuteNonQuery();
                }
                else if (type == (int)enConsentForm.DelegateThisTask)
                {
                    if (request.delegateTaks.Count > 0)
                    {
                        SaveDelegateTaskPOR(request.delegateTaks, request.Das_ID);
                    }
                }
            }
            return _savePorData;
        }

        public void SaveDelegateTaskPOR(List<ConsentDelegateTask> delegateTasks, int dasId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            foreach (ConsentDelegateTask task in delegateTasks)
            {

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string insertQuery = @"INSERT INTO DAS_DD_InsertProofOfReceipt (EmpId, PersonName, Designation, DAS_ID) VALUES (@EmpId, @PersonName, @Designation, @DAS_ID)";
                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@EmpId", task.EmpId);
                        cmd.Parameters.AddWithValue("@PersonName", task.Name);
                        cmd.Parameters.AddWithValue("@Designation", task.Designation);
                        cmd.Parameters.AddWithValue("@DasId", dasId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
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
    }

    public class DAS_SINGLE_POR_INSERT
    {
        public int Das_ID { get; set; }
        public string UploadProof { get; set; }
        public string Refusal { get; set; }
        public List<ConsentDelegateTask> delegateTaks { get; set; }
    }


}
