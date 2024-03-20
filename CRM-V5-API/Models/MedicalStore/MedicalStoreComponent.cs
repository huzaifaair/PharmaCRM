using CRM_V5_API.Models.Security;
using SoftronicServices;
using System.Data;
using System.Data.SqlClient;
using static CRM_V5_API.Controllers.Security.SecurityController;

namespace CRM_V5_API.Models.MedicalStore
{
    public class MedicalStoreComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);
        public MedicalStoreComponent(IConfiguration configuration)
        {
            //_configuration = configuration;
            string connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
        }

        public List<MedicalStoreList> GetMedicalStoreList()
        {
            List<MedicalStoreList> medicalStores = new List<MedicalStoreList>();
            try
            {
                string connectionString = _configuration.GetConnectionString("ConnectionString");

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string getMedicalStoresQuery = @"SELECT top(5) R.RetailerID, R.Retailer, R.Address, R.BrickID, B.Brick FROM SS_Retailer R INNER JOIN SS_Brick B ON R.BrickID = B.BrickID";

                    SqlCommand cmd = new SqlCommand(getMedicalStoresQuery, con);
                    con.Open();

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        MedicalStoreList medicalStore = new MedicalStoreList();
                        medicalStore.RetailerId = reader["RetailerID"].ToString();
                        medicalStore.RetailerName = reader["Retailer"].ToString();
                        medicalStore.City = reader["Address"].ToString();
                        medicalStore.BrickId = reader["BrickID"].ToString();
                        medicalStore.BrickName = reader["Brick"].ToString();
                        
                        medicalStores.Add(medicalStore);
                    }

                    reader.Close();

                    return medicalStores;
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions appropriately
                return null;
            }
        }
        public CustomerDetails GetCustomerDetails()
        {
            
            CustomerDetails customerDetails = new CustomerDetails
            {
                CustomerName = "Dr. Shariq",
                CustomerCode = "123456798",
                Speciality = "Orthopedic",
                City = "Karachi"
            };

            return customerDetails;
        }



    }

    public class MedicalStoreList
    {
        public string RetailerId { get; set; }
        public string RetailerName { get; set; }
        public string City { get; set; }
        public string BrickId { get; set; }
        public string BrickName { get; set; }
    }

    public class CustomerDetails
    {
        public string CustomerName { get; set; } = "Dr. Shariq";
        public string CustomerCode { get; set; } = "123456798";
        public string Speciality { get; set; } = "Orthopedic";
        public string City { get; set; } = "Karachi";
    }

}
