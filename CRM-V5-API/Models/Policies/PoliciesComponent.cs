using CRM_V5_API.Controllers.DAS;
using Newtonsoft.Json;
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
            string storedProcedureName = "DAS_DD_PoliciesMasterOrDetailSP";
            string SettingJson = GenericListCovertToJson<DasSuccessfullCriteria>(dasSuccessfullCriteria);
            SavePolicesInDb(new string[] { "@PoliciesId", "@Settings", "@DataEntryEditUserId" }, new string[] {"8" , SettingJson  , UserId } , storedProcedureName);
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
}
