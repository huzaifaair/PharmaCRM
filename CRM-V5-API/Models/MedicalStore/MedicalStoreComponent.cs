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


        public List<CustomerDetail> GetCustomerDetailsForApp()
        {
            List<CustomerDetail> customerDetailsList = new List<CustomerDetail>();

            CustomerDetail customer1 = new CustomerDetail
            {
                CustomerName = "Dr. Shariq",
                CustomerCode = "123456798",
                Speciality = "Orthopedic",
                City = "Karachi"
            };
            customerDetailsList.Add(customer1);

            CustomerDetail customer2 = new CustomerDetail
            {
                CustomerName = "Dr. John",
                CustomerCode = "987654321",
                Speciality = "Cardiology",
                City = "Lahore"
            };
            customerDetailsList.Add(customer2);

            return customerDetailsList;
        }


        public List<CustomerDetails> GetCustomerDetailForWeb()
        {
            string connectionString = _configuration.GetConnectionString("DoctorConnectionString");
            List<CustomerDetails> spoDataList = new List<CustomerDetails>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string SP_GetSPODetails = "SELECT top(7) d.*, ds.SpecialityId,  s.SpecialiityName, a.Latitude,  a.Longitude, d.Address1, d.Address2     FROM  Doctors d INNER JOIN  DoctorSpeciality ds ON d.DoctorId = ds.DoctorId INNER JOIN Speciality s ON ds.SpecialityId = s.SpecialityId INNER JOIN  tbl_Doctortaggingwithmultipleaddress a ON d.DoctorId = a.Fk_DoctorID; ";
                SqlCommand cmd = new SqlCommand(SP_GetSPODetails, con);

                con.Open();
                SqlDataReader SPODetailsReader = cmd.ExecuteReader();

                while (SPODetailsReader.Read())
                {
                    CustomerDetails spoData = new CustomerDetails
                    {
                        DoctorId = SPODetailsReader["DoctorId"].ToString(),
                        DoctorCode = SPODetailsReader["DoctorCode"].ToString(),
                        Name = SPODetailsReader["FirstName"].ToString(),
                        City = SPODetailsReader["City"].ToString(),
                        Latitude = Convert.ToDecimal(SPODetailsReader["Latitude"]),
                        Longitude = Convert.ToDecimal(SPODetailsReader["Longitude"]),
                        SpecialityId = Convert.ToInt32(SPODetailsReader["SpecialityId"]),
                        Speciality = SPODetailsReader["SpecialiityName"].ToString(),
                        Addresses = new List<Address> 
                        {
                            new Address    
                            {
                                Address1 = SPODetailsReader["Address1"] == DBNull.Value ? null : SPODetailsReader["Address1"].ToString(),
                                Address2 = SPODetailsReader["Address2"] == DBNull.Value ? null : SPODetailsReader["Address2"].ToString()
                            }
                        }
                    };
                    spoDataList.Add(spoData);
                }

                SPODetailsReader.Close();
            }

            return spoDataList;
        }


    }




    public class CustomerDetails
    {
        public string DoctorId { get; set; }
        public string DoctorCode { get; set; }
        public string Name { get; set; }
        public int SpecialityId { get; set; }
        public string Speciality { get; set; }
        public string City { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string Address { get; set; }
        public List<Address> Addresses { get; set; }


    }
    public class Address
    {
        public string Address1 { get; set; }
        public string Address2 { get; set; }
    }

    public class MedicalStoreList
    {
        public string RetailerId { get; set; }
        public string RetailerName { get; set; }
        public string City { get; set; }
        public string BrickId { get; set; }
        public string BrickName { get; set; }
    }

    public class CustomerDetail
    {
        public string CustomerName { get; set; } = "Dr. Shariq";
        public string CustomerCode { get; set; } = "123456798";
        public string Speciality { get; set; } = "Orthopedic";
        public string City { get; set; } = "Karachi";
    }

}
