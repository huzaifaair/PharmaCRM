using CRM_V5_API.Helper;
using SoftronicServices;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;

namespace CRM_V5_API.Models.DashboardAPIs
{
    public class DashboardComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);        
        public DashboardComponent(IConfiguration configuration)
        {
            //_configuration = configuration;
            string connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
        }

        public int GetCountOfDashboardAPIs(int type, int status)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            int count = 0;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string countQuery = "DD_SP_DashboardAPIs";
                using (SqlCommand cmd = new SqlCommand(countQuery, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Type", type);
                    cmd.Parameters.AddWithValue("@Status", status);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            if (type == (int)enDashboard.DAS)
                            {
                                count = reader.TryGetValue<int>("PendingDAS");
                            }
                            else if (type == (int)enDashboard.Projects)
                            {
                                count = reader.TryGetValue<int>("PendingProject");
                            }
                        }
                    }
                }
            }
            return count;
        }

    }
}
