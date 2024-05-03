using CRM_V5_API.Controllers.DAS;
using Newtonsoft.Json;
using SoftronicServices;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Reflection;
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
            string storedProcedureName = "DAS_DD_PoliciesMasterOrDetailSP";
            string SettingJson = GenericListCovertToJson<DasSuccessfullCriteria>(dasSuccessfullCriteria);
            SavePolicesInDb(new string[] { "@PoliciesId", "@Settings", "@DataEntryEditUserId" }, new string[] { "8", SettingJson, UserId }, storedProcedureName);
            //using (SqlConnection con = new SqlConnection(connectionString))
            //{
            //    con.Open();
            //    SqlCommand cmd = new SqlCommand(storedProcedureName, con);
            //    cmd.CommandType = CommandType.StoredProcedure;

            //    cmd.Parameters.AddWithValue("@PoliciesId", 8);
            //    cmd.Parameters.AddWithValue("@Settings", SettingJson);
            //    cmd.Parameters.AddWithValue("@DataEntryEditUserId", UserId);

            //    var Id = cmd.ExecuteNonQuery();
            //}
            return "Save SuccessFully";
        }

        private string GenericListCovertToJson<T>(T GenericList)
        {
            string Json = System.Text.Json.JsonSerializer.Serialize(GenericList, new JsonSerializerOptions { WriteIndented = true });
            return Json;
        }
        private void SavePolicesInDb(string[] nParameter, string[] nValues, string nSpName)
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
                        cmd.Parameters.AddWithValue(item, nValues[i]);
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


        public string ProofOfReceiptPolicy(ProofOfReceiptPolicy proofOfReceiptPolicy, string ID)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string storedProcedureName = "DAS_DD_PoliciesMasterOrDetailSP";
            string SettingJson = GenericListCovertToJson<ProofOfReceiptPolicy>(proofOfReceiptPolicy);

            SavePolicesInDb(new string[] { "@PoliciesId", "@Settings", "@DataEntryEditUserId" }, new string[] { ((int)enDAS_DD_PoliciesMasterTAB.ProofOfReceptPolicy).ToString(), SettingJson, ID }, storedProcedureName);

            return "Proof Of Receipt Policy Save SuccessFully";
        }



        public string ConsentFormPolicy(ConsentFormPolicy consentFormPolicy, string ID)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string storedProcedureName = "DAS_DD_PoliciesMasterOrDetailSP";
            string SettingJson = GenericListCovertToJson<ConsentFormPolicy>(consentFormPolicy);

            SavePolicesInDb(new string[] { "@PoliciesId", "@Settings", "@DataEntryEditUserId" }, new string[] { ((int)enDAS_DD_PoliciesMasterTAB.ConsentFormPolicy).ToString(), SettingJson, ID }, storedProcedureName);

            return "Proof Of Receipt Policy Save SuccessFully";
        }


    }
    public class DasSuccessfullCriteria
    {
        public decimal DeviationPercentage { get; set; }
    }

    public class ProofOfReceiptPolicy
    {
        public decimal Amount { get; set; }
        public string ResponsiblePerson1 { get; set; }
        public string ResponsiblePerson2 { get; set; }
        public EmployeType Acknowledgment { get; set; }
    }
    public class EmployeType
    {
        public string EmployeeType1 { get; set; }
        public string EmployeeValue1 { get; set; }
        public string EmployeeType2 { get; set; }
        public string EmployeeValue2 { get; set; }
    }

    public class ConsentFormPolicy
    {
        public string Role { get; set; }
        public EmployeType Acknowledgment { get; set; }
    }
}
