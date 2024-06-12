using CRM_V5_API.Controllers.Reports;
using SoftronicServices;
using static CRM_V5_API.Controllers.Security.SecurityController;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;

namespace CRM_V5_API.Models.Reports
{
    public class ReportsComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);
        private readonly string connectionString;
        private readonly ILogger<ReportsController> _logger;

        public ReportsComponent(IConfiguration configuration, ILogger<ReportsController> logger)
        {
            connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
            _logger = logger;
        }

        public async Task<List<IndividualDASReportResponse>> IndividualDASReports(IndividualDASReportRequest reportRequest)
        {
            try
            {
                List<IndividualDASReportResponse> individualDAS = new List<IndividualDASReportResponse>();
                string _sp = "DD_SP_GetIndividualDASReports";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(_sp, con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        await con.OpenAsync();
                        await cmd.ExecuteNonQueryAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (reader.Read())
                            {
                                IndividualDASReportResponse model = new IndividualDASReportResponse();
                                model.DASId = reader["DASId"] != DBNull.Value ? (int)reader["DASId"] : 0;
                                model.ProjectId = reader["ProjectId"] != DBNull.Value ? (int)reader["ProjectId"] : 0;
                                model.IsDasClosed = reader["IsDasClosed"] != DBNull.Value ? (bool)reader["IsDasClosed"] : false;
                                model.Team = reader["Team"].ToString();
                                model.CustomerName = reader["CustomerName"].ToString();
                                model.CreatedBy = reader["CreatedBy"].ToString();
                                model.SPO = reader["SPO"].ToString();
                                model.Territory = reader[name: "Territory"].ToString();
                                model.City = reader["City"].ToString();
                                model.Region = reader["Region"].ToString();
                                model.District = reader["District"].ToString();
                                model.DasApprovedDate = reader["DasApprovedDate"] != DBNull.Value ? (DateTime?)reader["DasApprovedDate"] : null;
                                model.TrackingStartedFrom = reader["TrackingStartedFrom"].ToString();
                                model.DasDuration = reader["DasDuration"] != DBNull.Value ? (decimal)reader["DasDuration"] : 0;
                                model.Honorarium = reader["Honorarium"] != DBNull.Value ? (decimal)reader["Honorarium"] : 0;
                                model.IsSingleTeam = reader["IsSingleTeam"] != DBNull.Value ? (bool)reader["IsSingleTeam"] : false;
                                model.PlannedBusiness = reader["PlannedBusiness"] != DBNull.Value ? (decimal)reader["PlannedBusiness"] : 0;
                                model.HonorariumRatio = reader["HonorariumRatio"] != DBNull.Value ? (decimal)reader["HonorariumRatio"] : 0;
                                model.TrackingRequestDate = reader["TrackingRequestDate"] != DBNull.Value ? (DateTime?)reader["TrackingRequestDate"] : null;
                                model.MonthsPassed = reader["MonthsPassed"] != DBNull.Value ? (int)reader["MonthsPassed"] : 0;
                                model.DurationPassedPercentage = reader["DurationPassedPercentage"] != DBNull.Value ? (decimal?)reader["DurationPassedPercentage"] : null;

                                individualDAS.Add(model);
                            }
                        }
                    }
                }
                foreach (var model in individualDAS) {

                    model.TeamDetails = getTeams(model.ProjectId);
                    model.ChemistDetails = getMedical(model.ProjectId);
                    model.ProductDetailsCombined = InitializeDummyData(model.PlannedBusiness.ToString()); //getMatricsValue(model.ProjectId);
                    model.ProductDetailsIndividual = InitializeDummyDataIndividual();
                    model.PastSales = InitializeDummyDataPastSales();
                    model.monthSummary = new Monthsummany
                    {
                        Month1 = model.PastSales.Sum(p => p.Month1),
                        Month2 = model.PastSales.Sum(p => p.Month2),
                        Month3 = model.PastSales.Sum(p => p.Month3),
                        Month4 = model.PastSales.Sum(p => p.Month4),
                        Month5 = model.PastSales.Sum(p => p.Month5),
                        Month6 = model.PastSales.Sum(p => p.Month6),
                        Total = model.PastSales.Sum(p => p.Total),
                    };
                }
                return individualDAS;


            }
            catch (Exception ex)
            {
                _logger.LogError("Something went wrong at IndividualDASReports in Reports Component" + ex.Message);
                return null;
            }
        }

        public List<ChemistDetails> getMedical(int projectId)
        {
            try
            {
                List<ChemistDetails> individualDAS = new List<ChemistDetails>();
                string _sp = "DD_SP_GetMedicalStoreDataReports";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(_sp, con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ProjectId", projectId);

                        con.Open();
                        cmd.ExecuteNonQuery();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ChemistDetails model = new ChemistDetails();
                                model.Brick = reader["Brick"].ToString();
                                model.MedicalStore = reader["Retailer"].ToString();
                                model.SalesShare = reader["SalesShare"].ToString();
                                individualDAS.Add(model);
                            }
                        }
                    }
                }
                return individualDAS;


            }
            catch (Exception ex)
            {
                _logger.LogError("Something went wrong at IndividualDASReports: getMedical in Reports Component" + ex.Message);
                throw;
            }
        }
        public List<TeamDetails> getTeams(int projectId)
        {
            try
            {
                List<TeamDetails> individualDAS = new List<TeamDetails>();
                string _sp = "DD_SP_GetTeamDataReports";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(_sp, con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ProjectId", projectId);

                        con.Open();
                        cmd.ExecuteNonQuery();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                TeamDetails model = new TeamDetails();
                                model.Team = reader["TeamName"].ToString();
                                model.Region = reader["RegionName"].ToString();
                                model.District = reader["DistrictName"].ToString();
                                model.Territory = reader["TerritoryName"].ToString();
                                model.CurrentSPO = reader["Name"].ToString();
                                individualDAS.Add(model);
                            }
                        }
                    }
                }
                return individualDAS;

            }
            catch (Exception ex)
            {
                _logger.LogError("Something went wrong at IndividualDASReports: getMedical in Reports Component" + ex.Message);
                return null;
            }
        }

        public static List<Matrics> InitializeDummyData(string planned)
        {
            var dummyData = new List<Matrics>
        {
            new Matrics { DurationInMonths = "3", InvoiceMonth = "01", InvoiceYear = "2024", ActualValue = "5000", PlannedValue = planned },
            new Matrics { DurationInMonths = "3", InvoiceMonth = "02", InvoiceYear = "2024", ActualValue = "6000", PlannedValue = planned },
            new Matrics { DurationInMonths = "3", InvoiceMonth = "03", InvoiceYear = "2024", ActualValue = "7000", PlannedValue = planned },
            new Matrics { DurationInMonths = "4", InvoiceMonth = "04", InvoiceYear = "2024", ActualValue = "8000", PlannedValue = planned },
            new Matrics { DurationInMonths = "4", InvoiceMonth = "05", InvoiceYear = "2024", ActualValue = "9000", PlannedValue = planned }
        };

            return dummyData;
        }

        public static List<ProductDetails> InitializeDummyDataIndividual()
        {
            var dummyData = new List<ProductDetails>
        {
            new ProductDetails {  Product= "Product A", ActualValue = "50", PlannedValue = "50" },
            new ProductDetails {  Product= "Product A", ActualValue = "60", PlannedValue = "50" },
            new ProductDetails {  Product= "Product B", ActualValue = "47", PlannedValue = "50" },
            new ProductDetails {  Product= "Product B", ActualValue = "58", PlannedValue = "50" },
            new ProductDetails { Product= "Product B", ActualValue = "9", PlannedValue = "50" }
        };

            return dummyData;
        }

        public static List<ProductPastSales> InitializeDummyDataPastSales()
        {
            var dummyData = new List<ProductPastSales>
        {
            new ProductPastSales {  Product= "Product A", Month1 = 2, Month2 = 3,Month3 = 5, Month4 = 15,Month5 = 10,Month6 = 15, Total = 50 },
            new ProductPastSales {  Product= "Product B", Month1 = 2, Month2 = 8,Month3 = 10, Month4 = 15,Month5 = 10,Month6 = 15, Total = 60  }
        };

            return dummyData;
        }
        public List<Matrics> getMatricsValue(int projectId)
        {
            try
            {
                List<Matrics> matrics = new List<Matrics>();
                string _sp = "DD_SP_GetProductMaticsSumValues";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(_sp, con))
                    {
                        cmd.CommandTimeout = 0;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ProjectId", projectId);
                        con.Open();
                        cmd.ExecuteNonQuery();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Matrics model = new Matrics();
                                model.DurationInMonths = reader["DurationInMonths"].ToString();
                                model.InvoiceYear = reader["InvoiceYear"].ToString();
                                model.InvoiceMonth = reader["InvoiceMonth"].ToString();
                                model.ActualValue = reader["ActualRate"].ToString();
                                model.PlannedValue = reader["PlannedRate"].ToString();
                                matrics.Add(model);
                            }
                        }
                    }
                }
                return matrics;

            }
            catch (Exception ex)
            {
                _logger.LogError("Something went wrong at IndividualDASReports: getMedical in Reports Component" + ex.Message);
                return null;
            }
        }

        #region Models
        public class IndividualDASReportRequest
        {
            public DateTime? TrackingStartDate { get; set; } = null;
            public DateTime? TrackingEndDate { get; set; } = null;
            public string TeamId { get; set; } = null;
            public string Region { get; set; } = null;
            public string District { get; set; } = null;
            public string TerritoryId { get; set; } = null;
            public string DASID { get; set; } = null;
            public string DASType { get; set; } = null;
            public string DASDuration { get; set; } = null;
            public string DASStatus { get; set; } = null;
            public string DASProgress { get; set; } = null;
            public string DASOutcome { get; set; } = null;
            public string Doctor { get; set; } = null;
            public string HonorariumAmount { get; set; } = null;
            public string Amount { get; set; } = null;
        }

        public class ChemistDetails {
            public string Brick { get; set; }
            public string MedicalStore { get; set; }
            public string SalesShare { get; set; }
        }
        public class TeamDetails {

            public string Team { get; set; }
            public string District { get; set; }
            public string Region { get; set; }
            public string Territory { get; set; }
            public string CurrentSPO { get; set; }
        }


        public class Matrics {
            public string DurationInMonths { get; set; }
            public string InvoiceMonth { get; set; }
            public string InvoiceYear { get; set; }
            public string ActualValue { get; set; }
            public string PlannedValue { get; set; }

        }
        public class ProductDetails
        {
            public string Product { get; set; }
            public string ActualValue { get; set; }
            public string PlannedValue { get; set; }

        }
        public class ProductPastSales
        {
            public string Product { get; set; }
            public int Month1 { get; set; }
            public int Month2 { get; set; }
            public int Month3 { get; set; }
            public int Month4 { get; set; }
            public int Month5 { get; set; }
            public int Month6 { get; set; }
            public int Total { get; set; }

        }
        public class Monthsummany {
            public int Month1 { get; set; }
            public int Month2 { get; set; }
            public int Month3 { get; set; }
            public int Month4 { get; set; }
            public int Month5 { get; set; }
            public int Month6 { get; set; }
            public int Total { get; set; }
        }
        public class IndividualDASReportResponse
        {
            public int DASId { get; set; }
            public int ProjectId { get; set; }
            public bool IsDasClosed { get; set; }
            public string Team { get; set; }
            public string CustomerName { get; set; }
            public string CreatedBy { get; set; }
            public string SPO { get; set; }
            public string Territory { get; set; }
            public string City { get; set; }
            public string Region { get; set; }
            public string District { get; set; }
            public DateTime? DasApprovedDate { get; set; }
            public string TrackingStartedFrom { get; set; }
            public decimal DasDuration { get; set; }
            public decimal Honorarium { get; set; }
            public bool IsSingleTeam { get; set; }
            public decimal PlannedBusiness { get; set; }
            public decimal HonorariumRatio { get; set; }
            public DateTime? TrackingRequestDate { get; set; }
            public int MonthsPassed { get; set; }
            public decimal? DurationPassedPercentage { get; set; }
            public List<TeamDetails> TeamDetails { get; set; }
            public List<ChemistDetails> ChemistDetails { get; set; }
            public List<Matrics> ProductDetailsCombined { get; set; }
            public List<ProductDetails> ProductDetailsIndividual { get; set; }
            public List<ProductPastSales> PastSales { get; set; }
            public Monthsummany monthSummary { get; set; }

        }
        #endregion
    }
}
