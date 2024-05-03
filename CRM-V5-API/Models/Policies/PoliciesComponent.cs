using CRM_V5_API.Controllers.DAS;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using SoftronicServices;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.Json;
using static CRM_V5_API.Controllers.Security.SecurityController;

namespace CRM_V5_API.Models.Policies
{
    public class PoliciesComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);
        private readonly string connectionString;

        public PoliciesComponent(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
        }

        public string DasSuccessfull(DasSuccessfullCriteria dasSuccessfullCriteria, string UserId)
        {
            string storedProcedureName = "DD_SP_PoliciesMasterOrDetail";
            string SettingJson = GenericListCovertToJson<DasSuccessfullCriteria>(dasSuccessfullCriteria);
            SavePolicesInDb(new string[] { "@PoliciesId", "@Settings", "@DataEntryEditUserId" }, new string[] {((int)enDAS_DD_PoliciesMasterTAB.CriteriaForDASSuccessful).ToString() , SettingJson  , UserId } , storedProcedureName);
            return "Save SuccessFully";
        }

        public string DasRejected(List<RejectedDas> rejectedDas, string UserId)
        {
            string storedProcedureName = "DD_SP_PoliciesMasterOrDetail";
            string SettingJson = GenericListCovertToJson<List<RejectedDas>>(rejectedDas);
            SavePolicesInDb(new string[] { "@PoliciesId", "@Settings", "@DataEntryEditUserId" }, new string[] { ((int)enDAS_DD_PoliciesMasterTAB.RejectedDAS).ToString(), SettingJson, UserId }, storedProcedureName);
            return "Save SuccessFully";
        }

        public string EscalationPolicy(EscalationPolicy escalationPolicy, string UserId)
        {
            string storedProcedureName = "DD_SP_PoliciesMasterOrDetail";
            string SettingJson = GenericListCovertToJson<EscalationPolicy>(escalationPolicy);
            SavePolicesInDb(new string[] { "@PoliciesId", "@Settings", "@DataEntryEditUserId" }, new string[] { ((int)enDAS_DD_PoliciesMasterTAB.EscalationPolicy).ToString(), SettingJson, UserId }, storedProcedureName);
            return "Save SuccessFully";
        }
        public string ApprovalAuthority(ApprovalAuthority approvalAuthority, string UserId)
        {
            string storedProcedureName = "DD_SP_PoliciesMasterOrDetail";
            string SettingJson = GenericListCovertToJson<ApprovalAuthority>(approvalAuthority);
            SavePolicesInDb(new string[] { "@PoliciesId", "@Settings", "@DataEntryEditUserId" }, new string[] { ((int)enDAS_DD_PoliciesMasterTAB.ApprovalAuthority).ToString(), SettingJson, UserId }, storedProcedureName);
            return "Save SuccessFully";
        }

        public string GetPoliciesbyId(int PolicyId)
        {
            string storedProcedureName = "DD_SP_GetPoliciesMasterOrDetail";
            string Settings = string.Empty;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(storedProcedureName, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PolicyId", PolicyId);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Settings = reader["Settings"].ToString();
                }
                reader.Close();
            }
            return Settings;
        }

        private string GenericListCovertToJson<T>(T GenericList)
        {
            string Json = System.Text.Json.JsonSerializer.Serialize(GenericList , new JsonSerializerOptions { WriteIndented = true });
            return Json;
        }
        private void SavePolicesInDb(string[] nParameter , string[] nValues , string nSpName)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(nSpName, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    int i = 0;
                    foreach (var item in nParameter)
                    {
                        cmd.Parameters.AddWithValue(item , nValues[i]);
                        i++;
                    }
                    var Id = cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            } 
        }
    }
    public class DasSuccessfullCriteria
    {
        public decimal DeviationPercentage { get; set; }
    }
    public class RejectedDas
    {
        public string Role { get; set; }
        public bool IsShow { get; set; }
        public bool IsShowTBD { get; set; }
    }
    public class EscalationPolicy
    {
        public decimal SM { get; set; }
        public decimal DSM { get; set; }
        public decimal PM { get; set; }
        public decimal BUH { get; set; }
    }

    public class ApprovalAuthority
    {
        public bool SM { get; set; }
        public bool DSM { get; set; }
        public bool PM { get; set; }
        public bool BUH { get; set; }
        public bool SPO { get; set; }
        public bool TeamHead { get; set; }
        public bool TeamDirector { get; set; }
    }
}
