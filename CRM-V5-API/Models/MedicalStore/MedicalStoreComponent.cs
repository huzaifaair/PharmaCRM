using CRM_V5_API.Models.Security;
using SoftronicServices;
using System.Data;
using System.Data.SqlClient;
using static CRM_V5_API.Controllers.Security.SecurityController;
using CRM_V5_API.Models.Project;
using System.Drawing;
using CRM_V5_API.Helper;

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
                    string getMedicalStoresQuery = @"SELECT top(20) R.RetailerID, R.Retailer, R.Address, R.BrickID, B.Brick FROM SS_Retailer R INNER JOIN SS_Brick B ON R.BrickID = B.BrickID";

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
            string connectionString = _configuration.GetConnectionString("DoctorConnectionString");
            List<CustomerDetail> doctorDetailsList = new List<CustomerDetail>();
            string GetDoctorDetails = "SELECT top(20) d.DoctorCode, ds.DoctorId, d.FirstName, d.LastName, d.MiddleName, d.City, ds.SpecialityId, s.SpecialiityName, a.Latitude, a.Longitude, d.Address1, d.Address2 " +
                                          "FROM Doctors d INNER JOIN DoctorSpeciality ds ON d.DoctorId = ds.DoctorId " +
                                          "INNER JOIN Speciality s ON ds.SpecialityId = s.SpecialityId " +
                                          "INNER JOIN tbl_Doctortaggingwithmultipleaddress a ON d.DoctorId = a.Fk_DoctorID;";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(GetDoctorDetails, con);

                con.Open();
                SqlDataReader SPODetailsReader = cmd.ExecuteReader();
                while (SPODetailsReader.Read())
                {

                    CustomerDetail doctorData = new CustomerDetail
                    {
                        CustomerCode = SPODetailsReader.TryGetValue<string>("DoctorCode"),                        
                        CustomerName = SPODetailsReader.TryGetValue<string>("FirstName"),
                        City = SPODetailsReader.TryGetValue<string>("City"),                       
                        Speciality = SPODetailsReader.TryGetValue<string>("SpecialiityName")
                    };
                    doctorDetailsList.Add(doctorData);
                }
            }          
            return doctorDetailsList;
        }

        public List<CustomerDetailForWeb> GetDoctorDetailForDasApp()
        {
            string connectionString = _configuration.GetConnectionString("DoctorConnectionString");
            List<CustomerDetailForWeb> spoDataList = new List<CustomerDetailForWeb>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string GetDoctorDetails = "SELECT top(20) d.DoctorCode, ds.DoctorId, d.FirstName, d.LastName, d.MiddleName, d.City, ds.SpecialityId, s.SpecialiityName, a.Latitude, a.Longitude, d.Address1, d.Address2 " +
                                          "FROM Doctors d INNER JOIN DoctorSpeciality ds ON d.DoctorId = ds.DoctorId " +
                                          "INNER JOIN Speciality s ON ds.SpecialityId = s.SpecialityId " +
                                          "INNER JOIN tbl_Doctortaggingwithmultipleaddress a ON d.DoctorId = a.Fk_DoctorID;";

                SqlCommand cmd = new SqlCommand(GetDoctorDetails, con);

                con.Open();
                SqlDataReader SPODetailsReader = cmd.ExecuteReader();

                while (SPODetailsReader.Read())
                {
                    CustomerDetailForWeb spoData = new CustomerDetailForWeb
                    {
                        DoctorCode = SPODetailsReader.TryGetValue<int>("DoctorCode"),
                        DoctorId = SPODetailsReader.TryGetValue<string>("DoctorId"),
                        Name = SPODetailsReader.TryGetValue<string>("FirstName"),
                        City = SPODetailsReader.TryGetValue<string>("City"),
                        Latitude = SPODetailsReader.TryGetValue<decimal>("Latitude"),
                        Longitude = SPODetailsReader.TryGetValue<decimal>("Longitude"),
                        SpecialityId = SPODetailsReader.TryGetValue<int>("SpecialityId"),
                        Speciality = SPODetailsReader.TryGetValue<string>("SpecialiityName"),
                        Addresses = new List<Address>
                        {
                            new Address
                            {
                                Address1 = SPODetailsReader.TryGetValue<string>("Address1"),
                                Address2 = SPODetailsReader.TryGetValue<string>("Address2")
                            }
                        }
                    };
                    spoData.PendingRequestCount = GetPendingRequestCount(spoData.DoctorCode);
                    spoData.ApprovedRequestCount = GetApprovedRequestCount(spoData.DoctorCode);
                    spoDataList.Add(spoData);
                }
                SPODetailsReader.Close();
            }

            return spoDataList;
        }


        public int GetApprovedRequestCount(int code)
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            int count = 0;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                //string countQuery = "select COUNT(*) AS TotalCount FROM DAS_DD_DASProject WHERE CustomerCode = @CustomerCode and ProjectStatusId =3";
                string countQuery = "SELECT COUNT(*) AS TotalCount FROM DAS_DD_DASProject WHERE CustomerCode = @CustomerCode AND ProjectStatusId = 3";
                SqlCommand cmd = new SqlCommand(countQuery, con);

                con.Open();
                cmd.Parameters.AddWithValue("@CustomerCode", code);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    count = reader["TotalCount"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TotalCount"]);
                }
            }
            return count;
        }

        public int GetPendingRequestCount(int code)
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            int count = 0;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string countQuery = "select COUNT(*) AS TotalCount FROM DAS_DD_DASProject WHERE CustomerCode = @CustomerCode and ProjectStatusId IN(1,2,4,5,6,7)";
                SqlCommand cmd = new SqlCommand(countQuery, con);

                con.Open();
                cmd.Parameters.AddWithValue("@CustomerCode", code);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    count = reader["TotalCount"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TotalCount"]);
                }
            }
            return count;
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
}
