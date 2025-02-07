using CRM_V5_API.Models.Security;
using SoftronicServices;
using System.Data;
using System.Data.SqlClient;
using static CRM_V5_API.Controllers.Security.SecurityController;
using CRM_V5_API.Models.Project;
using System.Drawing;
using CRM_V5_API.Helper;
using CRM_V5_API.Controllers.MedicalStore;
using static CRM_V5_API.Models.AcknowledgementDoctorRefusal.AcknowledgementDoctorRefusalComponent;
using Org.BouncyCastle.Ocsp;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;
using System.Security.Cryptography;
using CRM_V5_API.Models.ConsentForm;
using CRM_V5_API.Models.Policies;
using Npgsql;

namespace CRM_V5_API.Models.MedicalStore
{
    public class MedicalStoreComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);
        private readonly ILogger<MedicalStoreController> _logger;
        private readonly string connectionString;
        public MedicalStoreComponent(IConfiguration configuration)
        {
            //_configuration = configuration;
            connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
        }
        public MedicalStoreComponent(IConfiguration configuration, ILogger<MedicalStoreController> logger)
        {
            connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
            _logger = logger;
        }
        public List<MedicalStoreList> GetMedicalStoreList(string brickId = "", string cityId = "")
        {
            List<MedicalStoreList> medicalStores = new List<MedicalStoreList>();
            try
            {
                string connectionString = _configuration.GetConnectionString("ConnectionString");

                using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                {
                    string getMedicalStoresQuery = @"SELECT R.RetailerID, R.Retailer, R.Address, R.BrickID, B.Brick, C.CityId, C.City 
                                              FROM SS_Retailer R 
                                              INNER JOIN SS_Brick B ON R.BrickID = B.BrickID 
                                              INNER JOIN SS_City C ON C.RegionID = B.RegionID";
                    // Add WHERE conditions if parameters are not empty
                    List<string> conditions = new List<string>();
                    if (!string.IsNullOrEmpty(brickId))
                    {
                        conditions.Add("B.BrickID = @brickId");
                    }
                    if (!string.IsNullOrEmpty(cityId))
                    {
                        conditions.Add("C.CityID = @cityId");
                    }

                    if (conditions.Count > 0)
                    {
                        getMedicalStoresQuery += " WHERE " + string.Join(" AND ", conditions);
                    }
                    NpgsqlCommand cmd = new NpgsqlCommand(getMedicalStoresQuery, con);
                    cmd.CommandTimeout = 0;

                    // Add parameters to the command
                    if (!string.IsNullOrEmpty(brickId))
                    {
                        cmd.Parameters.AddWithValue("@brickId", brickId);
                    }
                    if (!string.IsNullOrEmpty(cityId))
                    {
                        cmd.Parameters.AddWithValue("@cityId", cityId);
                    }
                    con.Open();

                    NpgsqlDataReader reader = cmd.ExecuteReader();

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

                    return medicalStores.OrderBy(x => x.RetailerName).ToList();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<CustomerDetail> GetCustomerDetailsForApp(string CustomerCode)
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            List<CustomerDetail> doctorDetailsList = new List<CustomerDetail>();
            string GetDoctorDetails = @"SELECT doc.Code as DoctorCode, doc.DoctorId, doc.Name as FirstName, spec.SId as SpecialityId, 
                                       spec.Name as SpecialityName, Loc.Latitute as Latitude, Loc.Longitude, city.CityId, 
                                       city.City, Loc.BrickId, Loc.Address
                                FROM DAS_Doctor doc
                                INNER JOIN Speciality spec ON doc.SId = spec.SId
                                INNER JOIN DAS_DoctorLocation Loc ON doc.DoctorId = Loc.DoctorId
                                INNER JOIN SS_City city ON Loc.CityId = city.CityID";

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                NpgsqlCommand cmd = new NpgsqlCommand(GetDoctorDetails, con);

                con.Open();
                NpgsqlDataReader SPODetailsReader = cmd.ExecuteReader();
                while (SPODetailsReader.Read())
                {
                    CustomerDetail doctorData = new CustomerDetail
                    {
                        CustomerCode = SPODetailsReader.GetString(SPODetailsReader.GetOrdinal("DoctorCode")),
                        CustomerId = SPODetailsReader.GetString(SPODetailsReader.GetOrdinal("DoctorId")),
                        CustomerName = SPODetailsReader.GetString(SPODetailsReader.GetOrdinal("FirstName")),
                        City = SPODetailsReader.GetString(SPODetailsReader.GetOrdinal("City")),
                        Speciality = SPODetailsReader.GetString(SPODetailsReader.GetOrdinal("SpecialityName")),
                        Latitude = SPODetailsReader.GetDecimal(SPODetailsReader.GetOrdinal("Latitude")),
                        Longitude = SPODetailsReader.GetDecimal(SPODetailsReader.GetOrdinal("Longitude")),
                        Address1 = SPODetailsReader.GetString(SPODetailsReader.GetOrdinal("Address")),
                        CityId = SPODetailsReader.GetString(SPODetailsReader.GetOrdinal("CityId")),
                        BrickId = SPODetailsReader.GetString(SPODetailsReader.GetOrdinal("BrickId"))
                    };
                    doctorDetailsList.Add(doctorData);
                }
            }

            if (!string.IsNullOrEmpty(CustomerCode))
            {
                MoveCustomerToFirst(doctorDetailsList, CustomerCode);
            }

            return doctorDetailsList.OrderBy(x => x.CustomerName).ToList();
        }

        private void MoveCustomerToFirst(List<CustomerDetail> doctorDetailsList, string id)
        {
            // Find the territory with the specified ID
            var customer = doctorDetailsList.FirstOrDefault(t => t.CustomerCode == id);

            // Check if the territory with the specified ID exists
            if (customer != null)
            {
                // Remove the territory from its current position
                doctorDetailsList.Remove(customer);

                // Insert the territory at the beginning of the list
                doctorDetailsList.Insert(0, customer);
            }
        }

        public List<CustomerDetail> GetCustomersForApp(decimal latitude, decimal longitude)
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            decimal radius = Convert.ToDecimal(_configuration.GetSection("CorsSettings:DistanceRadius").Value);
            List<CustomerDetail> doctorDetailsList = new List<CustomerDetail>();

            string GetDoctorDetails = @"SELECT doc.Code as DoctorCode, doc.DoctorId, doc.Name as FirstName, spec.SId as SpecialityId, 
                                       spec.Name as SpecialityName, Loc.Latitute as Latitude, Loc.Longitude, city.City, Loc.Address
                                FROM DAS_Doctor doc
                                INNER JOIN Speciality spec ON doc.SId = spec.SId
                                INNER JOIN DAS_DoctorLocation Loc ON doc.DoctorId = Loc.DoctorId
                                INNER JOIN SS_City city ON Loc.CityId = city.CityID";

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                NpgsqlCommand cmd = new NpgsqlCommand(GetDoctorDetails, con);

                con.Open();
                NpgsqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    CustomerDetail doctorData = new CustomerDetail
                    {
                        CustomerId = reader.GetString(reader.GetOrdinal("DoctorId")),
                        CustomerCode = reader.GetString(reader.GetOrdinal("DoctorCode")),
                        CustomerName = reader.GetString(reader.GetOrdinal("FirstName")),
                        City = reader.GetString(reader.GetOrdinal("City")),
                        Speciality = reader.GetString(reader.GetOrdinal("SpecialityName")),
                        Latitude = reader.GetDecimal(reader.GetOrdinal("Latitude")),
                        Address1 = reader.GetString(reader.GetOrdinal("Address")),
                        Longitude = reader.GetDecimal(reader.GetOrdinal("Longitude"))
                    };

                    doctorData.Distance = GetDistance(latitude, longitude, doctorData.Latitude, doctorData.Longitude);

                    if (doctorData.Distance <= radius)
                    {
                        doctorDetailsList.Add(doctorData);
                    }
                }
            }

            var nearestDoctors = doctorDetailsList.OrderBy(d => d.Distance).Take(5).ToList();
            return nearestDoctors.OrderBy(d => d.CustomerName).ToList();
        }

        public decimal GetDistance(decimal lat1, decimal lon1, decimal lat2, decimal lon2)
        {
            var radlat1 = Math.PI * (double)lat1 / 180;
            var radlat2 = Math.PI * (double)lat2 / 180;
            var radlon1 = Math.PI * (double)lon1 / 180;
            var radlon2 = Math.PI * (double)lon2 / 180;
            var theta = lon1 - lon2;
            var radtheta = Math.PI * (double)theta / 180;
            var dist = Math.Sin(radlat1) * Math.Sin(radlat2) + Math.Cos(radlat1) * Math.Cos(radlat2) * Math.Cos(radtheta);
            dist = Math.Acos(dist);
            dist = dist * 180 / Math.PI;
            dist = dist * 60 * 1.1515;
            var distance = Convert.ToDecimal(dist);
            return distance;
        }

        private double CalculateDistance(double lat1, double lon1, double lat2, double lon2, double radius)
        {
            const double R = 6371; // Radius of the Earth in km
            double lat = ToRadians(lat2 - lat1);
            double lon = ToRadians(lon2 - lon1);
            double a = Math.Sin(lat / 2) * Math.Sin(lat / 2) +
                       Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                       Math.Sin(lon / 2) * Math.Sin(lon / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c; // Distance in km
        }

        private double ToRadians(double angle)
        {
            return angle * (Math.PI / 180);
        }

        public List<CustomerDetailForWeb> GetDoctorDetailForDasApp(string DoctorCode = "", int territoryId = 0)
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            List<CustomerDetailForWeb> spoDataList = new List<CustomerDetailForWeb>();

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string GetDoctorDetails = string.Empty;
                if (territoryId == 0)
                {
                    GetDoctorDetails = @"SELECT doc.Code as DoctorCode , doc.DoctorId, doc.Name as FirstName , spec.SId as SpecialityId , spec.Name as SpecialityName, 
                                         Loc.Latitute as Latitude, Loc.Longitude, city.CityId, city.City, Loc.BrickId , Loc.Address
                                  FROM DAS_Doctor doc
                                  INNER JOIN Speciality spec ON doc.SId = spec.SId
                                  INNER JOIN DAS_DoctorLocation Loc ON doc.DoctorId = Loc.DoctorId
                                  INNER JOIN SS_City city ON Loc.CityId = city.CityID";
                }
                else
                {
                    GetDoctorDetails = @"SELECT doc.Code as DoctorCode , doc.DoctorId, doc.Name as FirstName , spec.SId as SpecialityId , spec.Name as SpecialityName, 
                                         Loc.Latitute as Latitude, Loc.Longitude, city.CityId, city.City, Loc.BrickId , Loc.Address
                                  FROM DAS_Doctor doc
                                  INNER JOIN Speciality spec ON doc.SId = spec.SId
                                  INNER JOIN DAS_DoctorLocation Loc ON doc.DoctorId = Loc.DoctorId
                                  INNER JOIN SS_City city ON Loc.CityId = city.CityID
                                  JOIN tblTerritoryBricksDetailNew brick ON brick.BrickId = Loc.BrickId 
                                  WHERE brick.TerritoryID = @territoryId";
                }

                NpgsqlCommand cmd = new NpgsqlCommand(GetDoctorDetails, con);
                if (territoryId != 0)
                {
                    cmd.Parameters.AddWithValue("@territoryId", territoryId);
                }

                con.Open();
                NpgsqlDataReader SPODetailsReader = cmd.ExecuteReader();

                while (SPODetailsReader.Read())
                {
                    CustomerDetailForWeb spoData = new CustomerDetailForWeb
                    {
                        DoctorCode = SPODetailsReader.GetInt32(SPODetailsReader.GetOrdinal("DoctorCode")),
                        DoctorId = SPODetailsReader.GetString(SPODetailsReader.GetOrdinal("DoctorId")),
                        Name = SPODetailsReader.GetString(SPODetailsReader.GetOrdinal("FirstName")),
                        City = SPODetailsReader.GetString(SPODetailsReader.GetOrdinal("City")),
                        Latitude = SPODetailsReader.GetDecimal(SPODetailsReader.GetOrdinal("Latitude")),
                        Longitude = SPODetailsReader.GetDecimal(SPODetailsReader.GetOrdinal("Longitude")),
                        SpecialityId = SPODetailsReader.GetInt32(SPODetailsReader.GetOrdinal("SpecialityId")),
                        Speciality = SPODetailsReader.GetString(SPODetailsReader.GetOrdinal("SpecialityName")),
                        Addresses = new List<Address>
                {
                    new Address
                    {
                        Address1 = SPODetailsReader.GetString(SPODetailsReader.GetOrdinal("Address")),
                        Address2 = SPODetailsReader.IsDBNull(SPODetailsReader.GetOrdinal("Address2")) ? null : SPODetailsReader.GetString(SPODetailsReader.GetOrdinal("Address2"))
                    }
                },
                        CityId = SPODetailsReader.GetString(SPODetailsReader.GetOrdinal("CityId")),
                        BrickId = SPODetailsReader.GetString(SPODetailsReader.GetOrdinal("BrickId"))
                    };

                    spoData.PendingRequestCount = GetPendingRequestCount(spoData.DoctorCode);
                    spoData.PendingRequestCountDetails = GetRequestCountDetails(spoData.DoctorCode, (int)enDAS_DD_DoctorRefusalStatus.PendingAtMyEnd);
                    spoData.ApprovedRequestCount = GetApprovedRequestCount(spoData.DoctorCode);
                    spoData.ApprovedRequestCountDetails = GetRequestCountDetails(spoData.DoctorCode, (int)enDAS_DD_DoctorRefusalStatus.Approved);

                    spoDataList.Add(spoData);
                }
                SPODetailsReader.Close();
            }

            if (!string.IsNullOrEmpty(DoctorCode))
            {
                MoveDoctorToFirst(spoDataList, DoctorCode);
            }

            return spoDataList;
        }

        private void MoveDoctorToFirst(List<CustomerDetailForWeb> doctors, string id)
        {
            // Find the territory with the specified ID
            var doctor = doctors.FirstOrDefault(t => t.DoctorCode.ToString() == id);

            // Check if the territory with the specified ID exists
            if (doctor != null)
            {
                // Remove the territory from its current position
                doctors.Remove(doctor);

                // Insert the territory at the beginning of the list
                doctors.Insert(0, doctor);
            }
        }
        public int GetApprovedRequestCount(int code)
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            int count = 0;

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string countQuery = "SELECT COUNT(*) AS TotalCount FROM DAS_DD_DASProject WHERE CustomerCode = @CustomerCode AND ProjectStatusId = 3";
                NpgsqlCommand cmd = new NpgsqlCommand(countQuery, con);

                cmd.Parameters.AddWithValue("@CustomerCode", code);

                con.Open();
                NpgsqlDataReader reader = cmd.ExecuteReader();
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

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string countQuery = "SELECT COUNT(*) AS TotalCount FROM DAS_DD_DASProject WHERE CustomerCode = @CustomerCode AND ProjectStatusId IN (1, 2, 4, 5, 6, 7)";
                NpgsqlCommand cmd = new NpgsqlCommand(countQuery, con);

                cmd.Parameters.AddWithValue("@CustomerCode", code);

                con.Open();
                NpgsqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    count = reader["TotalCount"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TotalCount"]);
                }
            }

            return count;
        }

        public List<DASDoctorCountResponse> GetRequestCountDetails(int code, int reqType)
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            List<DASDoctorCountResponse> list = new List<DASDoctorCountResponse>();
            using (var con = new NpgsqlConnection(connectionString))
            {
                con.Open();
                using (var cmd = new NpgsqlCommand("CALL DD_SP_GetCustomerRequestCountDetails(:CustomerCode, :ReqType)", con))
                {
                    cmd.Parameters.AddWithValue("CustomerCode", code);
                    cmd.Parameters.AddWithValue("ReqType", reqType);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DASDoctorCountResponse response = new DASDoctorCountResponse
                            {
                                DASId = reader["DASId"] != DBNull.Value ? (int)reader["DASId"] : 0,
                                DASCode = reader["DASCode"] != DBNull.Value ? reader["DASCode"].ToString()! : string.Empty,
                                CreatedOn = reader["CreatedOn"] != DBNull.Value ? DateTime.Parse(reader["CreatedOn"].ToString()!) : (DateTime?)null,
                                CreatedOnFormatted = reader["CreatedOn"] != DBNull.Value
                                    ? DateTime.Parse(reader["CreatedOn"].ToString()!).ToString("dd-MMM-yyyy")
                                    : string.Empty
                            };
                            list.Add(response);
                        }
                    }
                }
            }
            return list;
        }

        public async Task<List<DASChemistListResponse>> GetDASChemistList(DASChemistListRequest request, string TeamId = "")
        {
            _logger.LogInformation("GetDASChemistList Method Start");

            List<DASChemistListResponse> medicalStores = new List<DASChemistListResponse>();
            try
            {
                using (var con = new NpgsqlConnection(connectionString))
                {
                    string _sp = "CALL DAS_DD_GetDASChemistList(:TeamId)";

                    using (var cmd = new NpgsqlCommand(_sp, con))
                    {
                        con.Open();
                        cmd.CommandTimeout = 0;
                        if (!string.IsNullOrEmpty(TeamId))
                        {
                            cmd.Parameters.AddWithValue("TeamId", TeamId);
                        }
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                DASChemistListResponse response = new DASChemistListResponse
                                {
                                    DASId = (int)reader["DASId"],
                                    DASCode = reader["DASCode"].ToString()!,
                                    CreatedBy = reader["CreatedBy"].ToString()!,
                                    CreatedOn = reader["RequestCreatedOn"] != DBNull.Value ? (DateTime)reader["RequestCreatedOn"] : null,
                                    CreatorsEmployeeStatus = reader["Active"].ToString()!,
                                    CreatorsRole = reader["UserRole"].ToString()!,
                                    TeamId = (int)reader["EffectiveTeamId"],
                                    Team = reader["Team"].ToString()!,
                                    Doctor = reader["CustomerName"].ToString()!,
                                    City = reader["CustomerCity"].ToString()!,
                                    Brick = reader["Brick"].ToString()!,
                                    ActivityItem = reader["AcademicSpeciality"].ToString()!,
                                    HonorariumAmount = (decimal)reader["Honorarium"],
                                    Products = reader["Products"].ToString()!,
                                    ProductSales = reader["TotalSalesAchieved"] != DBNull.Value ? (decimal)reader["TotalSalesAchieved"] : 0,
                                    Salestarget = reader["Salestarget"] != DBNull.Value ? (decimal)reader["Salestarget"] : 0,
                                    DASDuration = reader["ProjectDuration"].ToString()!,
                                    DurationPassed = reader["DurationPassed"].ToString()!,
                                    TrackingStartedFrom = reader["TrackingRequest"] != DBNull.Value ? reader["TrackingRequest"].ToString()! : string.Empty,
                                    ReasonforClosing = reader["ClosingReason"].ToString()!,
                                    Territory = reader["Territory"].ToString()!,
                                    CustomerCode = reader["CustomerCode"].ToString()!,
                                    ApprovedOn = reader["ApprovedOn"] != DBNull.Value ? (DateTime)reader["ApprovedOn"] : null,
                                    LastChangeDoneOn = reader["AddedOn"] != DBNull.Value ? (DateTime)reader["AddedOn"] : null,
                                    LastChangeDoneBy = reader["AddedBy"].ToString()!
                                };
                                medicalStores.Add(response);
                            }
                        }
                    }

                    medicalStores = FilteredResponseList(medicalStores, request);
                    _logger.LogInformation("GetDASChemistList Method end");
                    return medicalStores.OrderByDescending(x => x.CreatedOn).ToList();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("GetDASChemistList: " + ex.Message);
                return null;
            }
        }

        public async Task<List<DASChemistListWithDASIdResponse>> GetDASChemistListDetailsWithDasId(int DasId)
        {
            _logger.LogInformation("GetDASChemistList Method Start");

            List<DASChemistListWithDASIdResponse> medicalStores = new List<DASChemistListWithDASIdResponse>();
            try
            {
                using (var con = new NpgsqlConnection(connectionString))
                {
                    string _sp = "CALL DAS_DD_GetDASChemistListByDASId(:DasId)";

                    using (var cmd = new NpgsqlCommand(_sp, con))
                    {
                        cmd.Parameters.AddWithValue("DasId", DasId);
                        await con.OpenAsync();
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                DASChemistListWithDASIdResponse response = new DASChemistListWithDASIdResponse
                                {
                                    Id = (int)reader["Id"],
                                    ProjectId = (int)reader["ProjectId"],
                                    Chemist = reader["Chemist"].ToString()!,
                                    RetailerID = reader["RetailerID"].ToString()!,
                                    CityID = reader["CityID"].ToString()!,
                                    City = reader["City"].ToString()!,
                                    SalesShare = (decimal)reader["SalesShare"],
                                    Brick = reader["Brick"].ToString(),
                                    BrickID = reader["BrickID"].ToString()!
                                };
                                medicalStores.Add(response);
                            }
                        }
                    }

                    _logger.LogInformation("GetDASChemistList Method end");
                    return medicalStores;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("GetDASChemistList: " + ex.Message);
                return null;
            }
        }


        public async Task SaveMedicalStores(int projectId, int addedBy, List<ProjectMedicalStore> medicalStores)
        {
            List<Task<bool>> addChemistTasks = new List<Task<bool>>();

            foreach (var medicalStore in medicalStores)
            {
                var request = new ProjChemistHistoryRequest
                {
                    ProjectId = projectId,
                    MedicalStore = medicalStore.MedicalStoreId,
                    SalesShare = medicalStore.SalesShare,
                    City = medicalStore.CityId,
                    Brick = medicalStore.Brick,
                    AddedBy = addedBy.ToString()
                };

                addChemistTasks.Add(AddChemist(request));
            }

            bool[] results = await Task.WhenAll(addChemistTasks);
            bool isCompleted = results.All(result => result);
        }
        public async Task<bool> AddChemist(ProjChemistHistoryRequest request)
        {
            DateTime localDateTime = DateTime.Now.ToLocalTime();
            bool isCompleted = false;
            try
            {
                using (var con = new NpgsqlConnection(connectionString))
                {
                    await con.OpenAsync();
                    string insertQuery = "CALL DAS_DD_CreateProjChemistHistory(:ProjectId, :MedicalStoreId, :Brick, :SalesShare, :CityId, :AddedBy, :AddedOn)";
                    using (var cmd = new NpgsqlCommand(insertQuery, con))
                    {
                        cmd.CommandType = CommandType.Text;

                        cmd.Parameters.AddWithValue("ProjectId", request.ProjectId);
                        cmd.Parameters.AddWithValue("MedicalStoreId", request.MedicalStore);
                        cmd.Parameters.AddWithValue("Brick", request.Brick);
                        cmd.Parameters.AddWithValue("SalesShare", request.SalesShare);
                        cmd.Parameters.AddWithValue("CityId", request.City);
                        cmd.Parameters.AddWithValue("AddedBy", request.AddedBy);
                        cmd.Parameters.AddWithValue("AddedOn", localDateTime);

                        await cmd.ExecuteNonQueryAsync();
                        isCompleted = true;
                    }
                }
                return isCompleted;
            }
            catch (Exception ex)
            {
                isCompleted = false;
                return isCompleted;
            }
        }

        public async Task<bool> UpdateChemist(DASChemistListWithDASIdRequest request)
        {
            _logger.LogInformation("UpdateChemist Method Start");
            bool isCompleted = false;
            try
            {
                using (var con = new NpgsqlConnection(connectionString))
                {
                    await con.OpenAsync();
                    string updateQuery = "CALL DD_SP_UpdateProjMedicalAndHistory(:ProjMedId, :ProjectId, :City, :Chemists, :SalesShare, :Brick, :AddedBy)";
                    using (var cmd = new NpgsqlCommand(updateQuery, con))
                    {
                        cmd.CommandType = CommandType.Text;

                        cmd.Parameters.AddWithValue("ProjMedId", request.ProjMedId);
                        cmd.Parameters.AddWithValue("ProjectId", request.ProjectId);
                        cmd.Parameters.AddWithValue("City", request.City);
                        cmd.Parameters.AddWithValue("Chemists", request.Chemists);
                        cmd.Parameters.AddWithValue("SalesShare", request.SalesShare);
                        cmd.Parameters.AddWithValue("Brick", request.Brick);
                        cmd.Parameters.AddWithValue("AddedBy", request.AddedBy);

                        await cmd.ExecuteNonQueryAsync();
                        isCompleted = true;
                    }
                }
                _logger.LogInformation("UpdateChemist Method end");
                return isCompleted;
            }
            catch (Exception ex)
            {
                isCompleted = false;
                _logger.LogError("UpdateChemist: " + ex.Message);
                return isCompleted;
            }
        }

        public async Task<bool> DeleteChemist(DASChemistListDeleteRequest request)
        {
            _logger.LogInformation("DeleteChemist Method Start");
            bool isCompleted = false;
            try
            {
                using (var con = new NpgsqlConnection(connectionString))
                {
                    await con.OpenAsync();
                    string deleteQuery = "CALL DAS_DD_DeleteProjMedicalAndHistory(:ProjMedId, :ProjectId)";
                    using (var cmd = new NpgsqlCommand(deleteQuery, con))
                    {
                        cmd.CommandType = CommandType.Text;

                        cmd.Parameters.AddWithValue("ProjMedId", request.ProjMedId);
                        cmd.Parameters.AddWithValue("ProjectId", request.ProjectId);

                        await cmd.ExecuteNonQueryAsync();
                        isCompleted = true;
                    }
                }
                _logger.LogInformation("DeleteChemist Method end");
                return isCompleted;
            }
            catch (Exception ex)
            {
                isCompleted = false;
                _logger.LogError("DeleteChemist exception: " + ex.Message);
                return isCompleted;
            }
        }

        private List<DASChemistListResponse> FilteredResponseList(List<DASChemistListResponse> responses, DASChemistListRequest filter)
        {
            var query = responses.AsQueryable();
            if (filter.DASId > 0)
            {
                query = query.Where(r => r.DASId == filter.DASId);
            }
            if (!string.IsNullOrEmpty(filter.Team))
            {
                query = query.Where(r => r.TeamId == Convert.ToInt16(filter.Team));
            }
            if (!string.IsNullOrEmpty(filter.Territory))
            {
                query = query.Where(r => r.Territory == filter.Territory);
            }
            if (!string.IsNullOrEmpty(filter.Doctor))
            {
                query = query.Where(r => r.Doctor == filter.Doctor);
            }
            if (!string.IsNullOrEmpty(filter.CustomerCode))
            {
                query = query.Where(r => r.CustomerCode == filter.CustomerCode);
            }
            if (filter.Amount.HasValue)
            {
                if (filter.HonorariumAmount == ((int)HonorariumAmount.Greater_than).ToString())
                {
                    query = query.Where(r => r.HonorariumAmount >= filter.Amount.Value);
                }
                else if (filter.HonorariumAmount == ((int)HonorariumAmount.Less_than).ToString())
                {
                    query = query.Where(r => r.HonorariumAmount <= filter.Amount.Value);
                }
            }
            if (filter.StartDate.HasValue && filter.EndDate.HasValue)
            {
                DateTime startOfDay = filter.StartDate.Value.Date;
                DateTime endOfDay = filter.EndDate.Value.Date.AddDays(1).AddTicks(-1);

                query = query.Where(r => r.ApprovedOn.HasValue
                                    && r.ApprovedOn.Value >= startOfDay
                                    && r.ApprovedOn.Value <= endOfDay);
                //query = query.Where(r => r.CreatedOn.HasValue && (r.CreatedOn.Value >= filter.StartDate.Value && r.CreatedOn.Value <= filter.EndDate.Value));
            }

            return query.ToList();
        }

        public async Task<List<CityLookyp>> GetCityListing()
        {
            _logger.LogInformation("GetCityListing Method Start");

            List<CityLookyp> cities = new List<CityLookyp>();
            try
            {
                using (var con = new NpgsqlConnection(connectionString))
                {
                    string _sp = "CALL DD_SP_GetCityLookup()";

                    using (var cmd = new NpgsqlCommand(_sp, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        await con.OpenAsync();
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CityLookyp city = new CityLookyp
                                {
                                    CityID = reader["CityID"].ToString()!,
                                    City = reader["City"].ToString()!
                                };
                                cities.Add(city);
                            }
                            await reader.CloseAsync();
                        }
                    }

                    _logger.LogInformation("GetCityListing Method end");
                    return cities;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("GetCityListing: " + ex.Message);
                return null;
            }
        }

        public async Task<List<ChemistLookup>> GetChemistListing(int CityId)
        {
            _logger.LogInformation("GetChemistListing Method Start");

            List<ChemistLookup> chemists = new List<ChemistLookup>();
            try
            {
                using (var con = new NpgsqlConnection(connectionString))
                {
                    string _sp = "CALL DD_SP_GetRetailersByCityId(:CityId)";

                    using (var cmd = new NpgsqlCommand(_sp, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("CityId", CityId);

                        await con.OpenAsync();
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                ChemistLookup chemist = new ChemistLookup
                                {
                                    CityID = reader["CityID"].ToString()!,
                                    Retailer = reader["Retailer"].ToString()!,
                                    RetailerID = reader["RetailerID"].ToString()!,
                                    BrickID = reader["BrickID"].ToString()!,
                                    Brick = reader["Brick"].ToString()!
                                };
                                chemists.Add(chemist);
                            }
                            await reader.CloseAsync();
                        }
                    }

                    _logger.LogInformation("GetChemistListing Method end");
                    return chemists;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("GetChemistListing: " + ex.Message);
                return null;
            }
        }

        public async Task<List<ChemistByTerritoryLookup>> GetMedicalByTerritoryListing(int territoryId)
        {
            _logger.LogInformation("GetMedicalByTerritoryListing Method Start");

            List<ChemistByTerritoryLookup> chemists = new List<ChemistByTerritoryLookup>();
            try
            {
                using (var con = new NpgsqlConnection(connectionString))
                {
                    string _sp = "CALL DD_SP_GETMedicalStoresAgainstTerritories(:TerritoryId)";

                    using (var cmd = new NpgsqlCommand(_sp, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("TerritoryId", territoryId);

                        await con.OpenAsync();
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                ChemistByTerritoryLookup chemist = new ChemistByTerritoryLookup
                                {
                                    CityID = reader["CityId"].ToString()!,
                                    City = reader["City"].ToString()!,
                                    Brick = reader["Brick"].ToString()!,
                                    Retailer = reader["Retailer"].ToString()!,
                                    RetailerID = reader["MedicalStoreId"].ToString()!,
                                    SalesShare = reader["SalesShare"] != DBNull.Value ? (decimal)reader["SalesShare"] : 0
                                };
                                chemists.Add(chemist);
                            }
                            await reader.CloseAsync();
                        }
                    }

                    _logger.LogInformation("GetMedicalByTerritoryListing Method end");
                    return chemists;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("GetMedicalByTerritoryListing: " + ex.Message);
                return null;
            }
        }

        public bool IsAllowedModifyChemist(string userRole)
        {

            var policy = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.ChemistChangePolicy);
            var policyDetails = new ConsentFormComponent(_configuration).Deserialize<DASChemistChangeAuthority>(policy.Settings);
            var userPolicy = policyDetails.Role.Equals(userRole, StringComparison.OrdinalIgnoreCase);

            if (userPolicy == null || !userPolicy)
                return false;
            return true;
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

    public class DASChemistListRequest
    {
        public int? DASId { get; set; } = null; 
        public string? Team { get; set; } = string.Empty;
        public string? Territory { get; set; } = string.Empty;
        public string? Doctor { get; set; } = string.Empty;
        public string? CustomerCode { get; set; } = string.Empty;
        public decimal? Amount { get; set; } = 0;
        public string? HonorariumAmount { get; set; } = string.Empty;
        public DateTime? StartDate { get; set; } = null;
        public DateTime? EndDate { get; set; } = null;
    }
    public class DASChemistListResponse
    {
        public int DASId { get; set; }
        public string DASCode { get; set; } = string.Empty;
        public DateTime? CreatedOn { get; set; }
        public string? CreatedBy { get; set; }
        public string CreatorsEmployeeStatus { get; set; }
        public string CreatorsRole { get; set; }
        public int TeamId { get; set; }
        public string Team { get; set; }
        public string Doctor { get; set; }
        public string City { get; set; }
        public string Brick { get; set; }
        public string Chemists { get; set; }
        public string ActivityItem { get; set; }
        public decimal HonorariumAmount { get; set; }
        public string Products { get; set; }
        public decimal ProductSales { get; set; }
        public decimal Salestarget { get; set; }
        public string DASDuration { get; set; }
        public string DurationPassed { get; set; }
        public string? TrackingStartedFrom { get; set; }
        public string? LastChangeDoneBy { get; set; }
        public DateTime? LastChangeDoneOn { get; set; }
        public string ReasonforClosing { get; set; }
        public DateTime? ApprovedOn { get; set; } = null;
        public string? Territory { get; set; } = string.Empty;
        public string? CustomerCode { get; set; } = string.Empty;
    }
    public class DASChemistListWithDASIdResponse
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string CityID { get; set; }
        public string City { get; set; }
        public string Chemist { get; set; }
        public string RetailerID { get; set; }
        public string Brick { get; set; }
        public string BrickID { get; set; }
        public decimal SalesShare { get; set; }

    }

    public class DASChemistListWithDASIdRequest
    {
        public int ProjMedId { get; set; }
        public int ProjectId { get; set; }
        public string City { get; set; }
        public string Chemists { get; set; }
        public double SalesShare { get; set; }
        public string Brick { get; set; }
        public string AddedBy { get; set; }

    }

    public class ProjChemistHistoryRequest
    {
        public int ProjectId { get; set; }
        public string MedicalStore { get; set; }
        public decimal SalesShare { get; set; }
        public string City { get; set; }
        public string Brick { get; set; }
        public string AddedBy { get; set; }
    }

    public class CityLookyp {
        public string CityID { get; set; }
        public string City { get; set; }
    }

    public class ChemistLookup
    {
        public string CityID { get; set; }
        public string Retailer { get; set; }
        public string RetailerID { get; set; }
        public string BrickID { get; set; }
        public string Brick { get; set; }
    }

    public class ChemistByTerritoryLookup
    {
        public string CityID { get; set; }
        public string City { get; set; }
        public string Retailer { get; set; }
        public string RetailerID { get; set; }
        public decimal SalesShare { get; set; }
        public string Brick { get; set; }
    }

    public class DASChemistListDeleteRequest
    {
        public int ProjMedId { get; set; }
        public int ProjectId { get; set; }
    }

    public class DASDoctorCountResponse
    {
        public int DASId { get; set; }
        public string DASCode { get; set; } = string.Empty;
        public DateTime? CreatedOn { get; set; }
        public string CreatedOnFormatted { get; set; } = string.Empty;
    }
}
