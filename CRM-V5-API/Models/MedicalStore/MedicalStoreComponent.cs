using CRM_V5_API.Models.Security;
using SoftronicServices;
using System.Data;
using System.Data.SqlClient;
using static CRM_V5_API.Controllers.Security.SecurityController;
using CRM_V5_API.Models.Project;
using System.Drawing;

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


        public List<CustomerDetailForWeb> GetCustomerDetailForWeb()
        {
            List<CustomerDetailForWeb> customerDetailsList = new List<CustomerDetailForWeb>();

            CustomerDetailForWeb customer1 = new CustomerDetailForWeb
            {
                DoctorId = "0003",
                DoctorCode = 468,
                Name = "Dr. Shariq",
                SpecialityId = 101,
                Speciality = "Orthopedic",
                City = "Karachi",
                Latitude = 24.9141616M,
                Longitude = 67.082216M,
                 Addresses = new List<Address>
                {
                                    new Address
                                    {
                                        Address1 = "Naimal Colony",
                                        Address2 = "Farhat Colony"
                                    }
                                }
            };
            customerDetailsList.Add(customer1);

            CustomerDetailForWeb customer2 = new CustomerDetailForWeb
            {
                DoctorId = "0001",
                DoctorCode = 461,
                Name = "Dr. John",
                SpecialityId = 102,             
                Speciality = "Cardiology",
                City = "Lahore",
                Latitude = 24.9141616M,
                Longitude = 67.082216M,
                Addresses = new List<Address>
                {
                                    new Address
                                    {
                                        Address1 = "Naimal Colony",
                                        Address2 = "Farhat Colony"
                                    }
                                }
            };
            customerDetailsList.Add(customer2);

            //string connectionString = _configuration.GetConnectionString("DoctorConnectionString");
            //List<CustomerDetailForWeb> spoDataList = new List<CustomerDetailForWeb>();

            //using (SqlConnection con = new SqlConnection(connectionString))
            //{
            //    string SP_GetSPODetails = "SELECT top(7) d.*, ds.SpecialityId,  s.SpecialiityName, a.Latitude,  a.Longitude, d.Address1, d.Address2     FROM  Doctors d INNER JOIN  DoctorSpeciality ds ON d.DoctorId = ds.DoctorId INNER JOIN Speciality s ON ds.SpecialityId = s.SpecialityId INNER JOIN  tbl_Doctortaggingwithmultipleaddress a ON d.DoctorId = a.Fk_DoctorID; ";
            //    SqlCommand cmd = new SqlCommand(SP_GetSPODetails, con);

            //    con.Open();
            //    SqlDataReader SPODetailsReader = cmd.ExecuteReader();

            //    while (SPODetailsReader.Read())
            //    {
            //        CustomerDetailForWeb spoData = new CustomerDetailForWeb
            //        {
            //            DoctorId = SPODetailsReader["DoctorId"].ToString(),
            //            DoctorCode = Convert.ToInt32( SPODetailsReader["DoctorCode"]),
            //            Name = SPODetailsReader["FirstName"].ToString(),
            //            City = SPODetailsReader["City"].ToString(),
            //            Latitude = Convert.ToDecimal(SPODetailsReader["Latitude"]),
            //            Longitude = Convert.ToDecimal(SPODetailsReader["Longitude"]),
            //            SpecialityId = Convert.ToInt32(SPODetailsReader["SpecialityId"]),
            //            Speciality = SPODetailsReader["SpecialiityName"].ToString(),
            //            Addresses = new List<Address> 
            //            {
            //                new Address    
            //                {
            //                    Address1 = SPODetailsReader["Address1"] == DBNull.Value ? null : SPODetailsReader["Address1"].ToString(),
            //                    Address2 = SPODetailsReader["Address2"] == DBNull.Value ? null : SPODetailsReader["Address2"].ToString()
            //                }
            //            }
            //        };
            //        spoDataList.Add(spoData);
            //    }

            //    SPODetailsReader.Close();
            //}

            return customerDetailsList;
        }

        public List<CustomerDetailForWeb> GetDoctorDetailForDasApp()
        {
            string connectionString = _configuration.GetConnectionString("DoctorConnectionString");
            List<CustomerDetailForWeb> spoDataList = new List<CustomerDetailForWeb>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string GetDoctorDetails = "SELECT top(10) d.DoctorCode, ds.DoctorId, d.FirstName, d.LastName, d.MiddleName, d.City, ds.SpecialityId, s.SpecialiityName, a.Latitude, a.Longitude, d.Address1, d.Address2 " +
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
                        DoctorCode = Convert.ToInt32(SPODetailsReader["DoctorCode"]),
                        DoctorId = SPODetailsReader["DoctorId"].ToString(),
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
