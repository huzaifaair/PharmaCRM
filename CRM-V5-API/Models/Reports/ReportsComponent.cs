using CRM_V5_API.Controllers.Reports;
using SoftronicServices;
using static CRM_V5_API.Controllers.Security.SecurityController;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using Pipelines.Sockets.Unofficial.Arenas;
using CRM_V5_API.Helper;
using CRM_V5_API.Models.Product;
using static CRM_V5_API.Models.Reports.ReportsComponent;
using static CRM_V5_API.Models.AcknowledgementDoctorRefusal.AcknowledgementDoctorRefusalComponent;
using Microsoft.IdentityModel.Tokens;
using Prometheus;
using CRM_V5_API.Models.Policies;
using System.Text.Json;
using System.Collections.Generic;
using System.Numerics;
using System.Data.Common;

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

        public List<IndividualDASReportResponse> GetDASReports(IndividualDASReportRequest reportRequest)
        {
            try
            {
                var successfullDAS = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.CriteriaForDASSuccessful);
                var deviationThreshold = getDeviationThreshold(successfullDAS.Settings);

                List<IndividualDASReportResponse> individualDAS = new List<IndividualDASReportResponse>();
                string _sp = "DD_SP_GetDASReports";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(_sp, con))
                    {
                        cmd.CommandTimeout = 0;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DeviationThreshold", deviationThreshold);
                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                IndividualDASReportResponse model = new IndividualDASReportResponse();
                                model.DASId = reader["DASId"] != DBNull.Value ? (int)reader["DASId"] : 0;
                                model.DASCode = reader["DASCode"].ToString();
                                model.ProjectId = reader["ProjectId"] != DBNull.Value ? (int)reader["ProjectId"] : 0;
                                model.TeamId = reader["TeamId"].ToString();
                                model.Team = reader["Team"].ToString();
                                model.CustomerCode = reader["CustomerCode"].ToString();
                                model.CustomerName = reader["CustomerName"].ToString();
                                model.CreatedBy = reader["CreatedBy"].ToString();
                                model.TerritoryId = reader[name: "TerritoryId"].ToString();
                                model.Territory = reader[name: "Territory"].ToString();
                                model.CityId = reader["CityId"].ToString();
                                model.City = reader["City"].ToString();
                                model.RegionId = reader["RegionId"].ToString();
                                model.Region = reader["Region"].ToString();
                                model.DistrictId = reader["DistrictId"].ToString();
                                model.District = reader["District"].ToString();
                                model.DasApprovedDate = reader["DasApprovedDate"] != DBNull.Value ? (DateTime?)reader["DasApprovedDate"] : null;
                                model.DasDuration = reader["DasDuration"] != DBNull.Value ? (decimal)reader["DasDuration"] : 0;
                                model.Honorarium = reader["Honorarium"] != DBNull.Value ? (decimal)reader["Honorarium"] : 0;
                                model.IsSingleTeam = reader["IsSingleTeam"] != DBNull.Value ? (bool)reader["IsSingleTeam"] : false;
                                model.TrackingRequestDate = reader["TrackingStartedFrom"] != DBNull.Value ? (DateTime?)reader["TrackingStartedFrom"] : null;
                                model.DASStatus = reader["DASCompletionStatus"].ToString();
                                model.SharedTeams = reader["SharedTeams"].ToString();
                                model.BusinessReceivedToDate = getBusinessReceivedToDate(model.ProjectId);
                                var currentDate = DateTime.Now;

                                int monthsDifference = Math.Abs((currentDate.Year - model.TrackingRequestDate.GetValueOrDefault().Year) * 12 + currentDate.Month - model.TrackingRequestDate.GetValueOrDefault().Month);
                                string dasProgress = Math.Abs(model.BusinessReceivedToDate - monthsDifference) <= deviationThreshold ? enDASProgress_Reports.OnTrack.ToString() : enDASProgress_Reports.OffTrack.ToString();
                                string dasOutcome = Math.Abs(model.BusinessReceivedToDate - monthsDifference) <= deviationThreshold ? enDASOutcome_Reports.Successfull.ToString() : enDASOutcome_Reports.Failed.ToString();
                                model.DASProgress = dasProgress;
                                model.DASOutcome = dasOutcome;
                                individualDAS.Add(model);
                            }
                        }
                    }
                }
                var response = FilteredResponseList(individualDAS, reportRequest);
                return response.OrderByDescending(x => x.DasApprovedDate.Value.Date).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError("Something went wrong at IndividualDASReports in Reports Component" + ex.Message);
                return null;
            }
        }
        private List<IndividualDASReportResponse> FilteredResponseList(List<IndividualDASReportResponse> responses, IndividualDASReportRequest filter)
        {
            var query = responses.AsQueryable();
            if (!String.IsNullOrEmpty(filter.DASID))
            {
                query = query.Where(r => r.DASId == Convert.ToInt16(filter.DASID));
            }
            if (!string.IsNullOrEmpty(filter.TeamId))
            {
                query = query.Where(r => r.Team == filter.TeamId);
            }
            if (!string.IsNullOrEmpty(filter.TerritoryId))
            {
                query = query.Where(r => r.Territory == filter.TerritoryId);
            }
            if (!string.IsNullOrEmpty(filter.Doctor))
            {
                query = query.Where(r => r.CustomerName == filter.Doctor);
            }
            if (!string.IsNullOrEmpty(filter.Region))
            {
                query = query.Where(r => r.Region == filter.Region);
            }
            if (!string.IsNullOrEmpty(filter.District))
            {
                query = query.Where(r => r.District == filter.District);
            }
            if (!string.IsNullOrEmpty(filter.DASType))
            {
                query = query.Where(r => r.DASType == filter.DASType);
            }
            if (!string.IsNullOrEmpty(filter.DASDuration))
            {
                query = query.Where(r => r.DASDuration == filter.DASDuration);
            }
            if (!string.IsNullOrEmpty(filter.DASProgress))
            {
                query = query.Where(r => r.DASProgress == filter.DASProgress);
            }
            if (!string.IsNullOrEmpty(filter.DASStatus))
            {
                query = query.Where(r => r.DASStatus == filter.DASStatus);
            }
            if (!string.IsNullOrEmpty(filter.DASOutcome))
            {
                query = query.Where(r => r.DASOutcome == filter.DASOutcome);
            }
            if (!String.IsNullOrEmpty(filter.Amount))
            {
                if (filter.HonorariumAmount == ((int)HonorariumAmount.Greater_than).ToString())
                {
                    query = query.Where(r => r.Honorarium >= Convert.ToInt16(filter.Amount));
                }
                else if (filter.HonorariumAmount == ((int)HonorariumAmount.Less_than).ToString())
                {
                    query = query.Where(r => r.Honorarium <= Convert.ToInt16(filter.Amount));
                }
            }
            if (filter.TrackingStartDate.HasValue && filter.TrackingEndDate.HasValue)
            {
                query = query.Where(r => r.TrackingRequestDate.HasValue && (r.TrackingRequestDate.Value >= filter.TrackingStartDate.Value && r.TrackingRequestDate.Value <= filter.TrackingEndDate.Value));
            }

            return query.ToList();
        }
        public List<IndividualDASReportResponse> IndividualDASReports(int DASId)
        {
            try
            {
                var successfullDAS = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.CriteriaForDASSuccessful);
                var deviationThreshold = getDeviationThreshold(successfullDAS.Settings);

                List<IndividualDASReportResponse> individualDAS = new List<IndividualDASReportResponse>();
                string _sp = "DD_SP_GetIndividualDASReports";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(_sp, con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        con.Open();
                        cmd.Parameters.AddWithValue("@DASId", DASId);
                        cmd.ExecuteNonQuery();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                IndividualDASReportResponse model = new IndividualDASReportResponse();
                                model.DASId = reader["DASId"] != DBNull.Value ? (int)reader["DASId"] : 0;
                                model.DASCode = reader["DASCode"] != DBNull.Value ? reader["DASCode"].ToString() : string.Empty;
                                model.ProjectId = reader["ProjectId"] != DBNull.Value ? (int)reader["ProjectId"] : 0;
                                model.IsDasClosed = reader["IsDasClosed"] != DBNull.Value ? (bool)reader["IsDasClosed"] : false;
                                model.Team = reader["Team"].ToString();
                                model.TeamId = reader["TeamId"].ToString();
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
                                model.DurationPassedPercentage = reader["DurationPassedPercentage"] != DBNull.Value ? (decimal?)reader["DurationPassedPercentage"] : 0;
                                model.TargetAchievement = reader["targetAchievementPercentage"] != DBNull.Value ? (decimal?)reader["targetAchievementPercentage"] : 0;
                                model.BusinessReceivedToDate = getBusinessReceivedToDate(model.ProjectId);
                                var currentDate = DateTime.Now;

                                int monthsDifference = Math.Abs((currentDate.Year - model.TrackingRequestDate.GetValueOrDefault().Year) * 12 + currentDate.Month - model.TrackingRequestDate.GetValueOrDefault().Month);
                                string dasProgress = Math.Abs(model.BusinessReceivedToDate - monthsDifference) <= deviationThreshold ? enDASProgress_Reports.OnTrack.ToString() : enDASProgress_Reports.OffTrack.ToString();
                                string dasOutcome = Math.Abs(model.BusinessReceivedToDate - monthsDifference) <= deviationThreshold ? enDASOutcome_Reports.Successfull.ToString() : enDASOutcome_Reports.Failed.ToString();
                                model.DASProgress = dasProgress;
                                model.DASOutcome = dasOutcome;
                                individualDAS.Add(model);
                            }
                        }
                    }
                }

                foreach (var model in individualDAS) {
                    model.BusinessReceivedToDate = getBusinessReceivedToDate(model.ProjectId);
                    model.ChemistDetails = getMedical(model.ProjectId);
                    model.ProductDetailsCombined = getMatricsValue(model.ProjectId);
                    model.ProductDetailsIndividual = ProductDataIndividual(model.ProjectId);
                    model.PastSales = GetPastSales(Convert.ToInt16(model.TeamId));
                    model.monthSummary = new Monthsummany
                    {
                        Month1 = model.PastSales.SalesTotal.Sum(p => p.Month1),
                        Month2 = model.PastSales.SalesTotal.Sum(p => p.Month2),
                        Month3 = model.PastSales.SalesTotal.Sum(p => p.Month3),
                        Month4 = model.PastSales.SalesTotal.Sum(p => p.Month4),
                        Month5 = model.PastSales.SalesTotal.Sum(p => p.Month5),
                        Month6 = model.PastSales.SalesTotal.Sum(p => p.Month6),
                        Total = model.PastSales.SalesTotal.Sum(p => p.Total),
                    };
                }
                return individualDAS.OrderByDescending(x => x.DasApprovedDate.Value.Date).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError("Something went wrong at IndividualDASReports in Reports Component" + ex.Message);
                return null;
            }
        }
        public List<CombinedDASReportResponse> CombinedDASReports(int DASId)
        {
            try
            {
                var successfullDAS = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.CriteriaForDASSuccessful);
                var deviationThreshold = getDeviationThreshold(successfullDAS.Settings);

                List<CombinedDASReportResponse> individualDAS = new List<CombinedDASReportResponse>();
                string _sp = "DD_SP_GetIndividualDASReports";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(_sp, con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        con.Open();
                        cmd.Parameters.AddWithValue("@DASId", DASId);
                        cmd.ExecuteNonQuery();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                CombinedDASReportResponse model = new CombinedDASReportResponse();
                                model.DASId = reader["DASId"] != DBNull.Value ? (int)reader["DASId"] : 0;
                                model.DASCode = reader["DASCode"] != DBNull.Value ? reader["DASCode"].ToString() : string.Empty;
                                model.ProjectId = reader["ProjectId"] != DBNull.Value ? (int)reader["ProjectId"] : 0;
                                model.IsDasClosed = reader["IsDasClosed"] != DBNull.Value ? (bool)reader["IsDasClosed"] : false;
                                model.Team = reader["Team"].ToString();
                                model.TeamId = reader["TeamId"].ToString();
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
                                model.DurationPassedPercentage = reader["DurationPassedPercentage"] != DBNull.Value ? (decimal?)reader["DurationPassedPercentage"] : 0;
                                model.BusinessReceivedToDate = getBusinessReceivedToDate(model.ProjectId);
                                var currentDate = DateTime.Now;

                                int monthsDifference = Math.Abs((currentDate.Year - model.TrackingRequestDate.GetValueOrDefault().Year) * 12 + currentDate.Month - model.TrackingRequestDate.GetValueOrDefault().Month);
                                string dasProgress = Math.Abs(model.BusinessReceivedToDate - monthsDifference) <= deviationThreshold ? enDASProgress_Reports.OnTrack.ToString() : enDASProgress_Reports.OffTrack.ToString();
                                string dasOutcome = Math.Abs(model.BusinessReceivedToDate - monthsDifference) <= deviationThreshold ? enDASOutcome_Reports.Successfull.ToString() : enDASOutcome_Reports.Failed.ToString();
                                model.DASProgress = dasProgress;
                                model.DASOutcome = dasOutcome;
                                individualDAS.Add(model);
                            }
                        }
                    }
                }

                foreach (var model in individualDAS)
                {
                    model.BusinessReceivedToDate = getBusinessReceivedToDate(model.ProjectId);
                    model.TeamDetails = getTeams(model.ProjectId);
                    model.ChemistDetails = getMedical(model.ProjectId);
                    model.ProductDetailsCombined = getMatricsValue(model.ProjectId);
                    model.Details = new List<CombinedTeamDetails>();
                    var allProductDetails = new List<ProductsList>();
                    foreach (var team in model.TeamDetails)
                    {
                        var pastSales = GetPastSales(team.TeamId);
                        var monthSummary = new Monthsummany
                        {
                            Month1 = pastSales.SalesTotal.Sum(p => p.Month1),
                            Month2 = pastSales.SalesTotal.Sum(p => p.Month2),
                            Month3 = pastSales.SalesTotal.Sum(p => p.Month3),
                            Month4 = pastSales.SalesTotal.Sum(p => p.Month4),
                            Month5 = pastSales.SalesTotal.Sum(p => p.Month5),
                            Month6 = pastSales.SalesTotal.Sum(p => p.Month6),
                            Total = pastSales.SalesTotal.Sum(p => p.Total)
                        };
                        var productDetails = ProductDataIndividual(model.ProjectId);
                        allProductDetails.AddRange(productDetails);


                        var teamDetails = new CombinedTeamDetails
                        {
                            TeamName = team.Team,
                            ProductDetailsAggregated = AggregateProductDetails(productDetails),
                            ProductDetailsIndividual = productDetails,
                            PastSales = new List<ProductsMonthsSummary> { pastSales },
                            MonthSummary = monthSummary
                        };

                        model.Details.Add(teamDetails);
                    }
                }
                return individualDAS.ToList();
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
                                model.TeamId = (int)reader["TeamId"];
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
        public List<ProductsList> GetProjectProducts(int projectId) 
        {

            try
            {
                List<ProductsList> productList = new List<ProductsList>();

                string _sp = "DAS_DD_ProductsDetailsForReport";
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
                                ProductsList model = new ProductsList();
                                model.ProductId = reader["ProductID"].ToString();
                                model.ProductName = reader["Product"].ToString();
                                productList.Add(model);
                            }
                        }
                    }
                }
                return productList;

            }
            catch (Exception ex)
            {
                _logger.LogError("Something went wrong at IndividualDASReports: GetProjectProducts in Reports Component" + ex.Message);
                return null;
            }
        }

        public ProductsList AggregateProductDetails(List<ProductsList> allProductDetails)
        {
            var aggregated = new ProductsList
            {
                ProductId = "Aggregated",
                ProductName = "Aggregated Products",
                Actual = new List<decimal>(),
                Planned = new List<decimal>(),
                MonthYear = new List<string>()
            };

            var monthYearGroups = allProductDetails
                .SelectMany(p => p.MonthYear)
                .Distinct()
                .OrderBy(m => m)
                .ToList();

            foreach (var monthYear in monthYearGroups)
            {
                var actualSum = allProductDetails
                    .SelectMany(p => p.MonthYear.Select((m, index) => new { m, index }))
                    .Where(x => x.m == monthYear)
                    .Sum(x => allProductDetails[x.index].Actual.ElementAtOrDefault(x.index));

                var plannedSum = allProductDetails
                    .SelectMany(p => p.MonthYear.Select((m, index) => new { m, index }))
                    .Where(x => x.m == monthYear)
                    .Sum(x => allProductDetails[x.index].Planned.ElementAtOrDefault(x.index));

                aggregated.Actual.Add(actualSum);
                aggregated.Planned.Add(plannedSum);
                aggregated.MonthYear.Add(monthYear);
            }

            return aggregated;
        }
        public List<ProductsList> ProductDataIndividual(int projectId)
        {
            try
            {
                var products = GetProjectProducts(projectId);
                List<ProductsList> matrics = new List<ProductsList>();
                foreach (var item in products)
                {
                    string _sp = "DD_SP_GetProductIndividualValues";
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(_sp, con))
                        {
                            cmd.CommandTimeout = 0;
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@ProductId", item.ProductId);

                            con.Open();

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                ProductsList model = new ProductsList
                                {
                                    ProductId = item.ProductId,
                                    ProductName = item.ProductName,
                                    Actual = new List<decimal>(),
                                    Planned = new List<decimal>(),
                                    MonthYear = new List<string>()
                                };

                                while (reader.Read())
                                {
                                    decimal actual = (decimal)reader["ActualUnits"];
                                    decimal planned = (decimal)reader["PlannedUnits"];
                                    string monthYear = reader["InvoiceMonth"].ToString() + "-" + reader["InvoiceYear"].ToString();

                                    model.Actual.Add(actual);
                                    model.Planned.Add(planned);
                                    model.MonthYear.Add(monthYear);
                                }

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
        public ProductsMonthsSummary GetPastSales(int teamId) 
        {

            try
            {
                ProductsMonthsSummary response = new ProductsMonthsSummary();
                List<ProductData> data = new List<ProductData>();
                string _sp = "DD_SP_GetTeamProductSales";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(_sp, con))
                    {
                        cmd.CommandTimeout = 0;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@TeamID", teamId);
                        con.Open();
                        cmd.ExecuteNonQuery();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ProductData model = new ProductData();
                                model.ProductID = reader["ProductID"].ToString();
                                model.ProductName = reader["ProductName"].ToString();
                                model.MonthYear = reader["month_year"].ToString();
                                model.TotalUnits = (decimal)reader["total_units"];
                                model.TotalRate = (decimal)reader["total_rate"];
                                data.Add(model);
                            }
                        }
                    }
                }
                var last6Months = Enumerable.Range(0, 6)
                                    .Select(i => DateTime.Now.AddMonths(-i).ToString("MMM yy"))
                                    .Reverse()
                                    .ToList();
                // Group by ProductName
                var groupedData = data.GroupBy(d => d.ProductName)
                               .Select(group => new ProductPastSales
                               {
                                   Product = group.Key,
                                   Month1 = group.FirstOrDefault(d => d.MonthYear == last6Months[0])?.TotalUnits ?? 0,
                                   Month2 = group.FirstOrDefault(d => d.MonthYear == last6Months[1])?.TotalUnits ?? 0,
                                   Month3 = group.FirstOrDefault(d => d.MonthYear == last6Months[2])?.TotalUnits ?? 0,
                                   Month4 = group.FirstOrDefault(d => d.MonthYear == last6Months[3])?.TotalUnits ?? 0,
                                   Month5 = group.FirstOrDefault(d => d.MonthYear == last6Months[4])?.TotalUnits ?? 0,
                                   Month6 = group.FirstOrDefault(d => d.MonthYear == last6Months[5])?.TotalUnits ?? 0,
                                   Total = group.Sum(g => g.TotalUnits)
                               })
                               .ToList();

                var groupedRateData = data.GroupBy(d => d.ProductName)
                               .Select(group => new ProductPastSales
                               {
                                   Product = group.Key,
                                   Month1 = group.FirstOrDefault(d => d.MonthYear == last6Months[0])?.TotalRate ?? 0,
                                   Month2 = group.FirstOrDefault(d => d.MonthYear == last6Months[1])?.TotalRate ?? 0,
                                   Month3 = group.FirstOrDefault(d => d.MonthYear == last6Months[2])?.TotalRate ?? 0,
                                   Month4 = group.FirstOrDefault(d => d.MonthYear == last6Months[3])?.TotalRate ?? 0,
                                   Month5 = group.FirstOrDefault(d => d.MonthYear == last6Months[4])?.TotalRate ?? 0,
                                   Month6 = group.FirstOrDefault(d => d.MonthYear == last6Months[5])?.TotalRate ?? 0,
                                   Total = group.Sum(g => g.TotalRate)
                               })
                               .ToList(); 
                response.Months = last6Months;
                response.Sales = groupedData;
                response.SalesTotal = groupedRateData;
                return response;

            }
            catch (Exception ex)
            {
                _logger.LogError("Something went wrong at IndividualDASReports: getMedical in Reports Component" + ex.Message);
                return null;
            }
        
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
        public decimal getBusinessReceivedToDate(int projectId)
        {
            try
            {
                decimal rate = 0;
                string _sp = "DAS_DD_GetTotalRateByProjectId";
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
                                rate = (decimal)reader["TotalRate"];
                            }
                        }
                    }
                }
                return rate;

            }
            catch (Exception ex)
            {
                _logger.LogError("Something went wrong at IndividualDASReports: getMedical in Reports Component" + ex.Message);
                return 0;
            }
        }


        public async Task<ConsolidatedDASResponse> ConsolidatedDasAsanalysisReport(ConsolidatedDASRequest reportRequest)
        {
            ConsolidatedDASResponse DAS = new ConsolidatedDASResponse();
            List<DASDrilldownSummary> Summary = new List<DASDrilldownSummary>();
            try
            {
                var successfullDAS = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.CriteriaForDASSuccessful);
                var deviationThreshold = getDeviationThreshold(successfullDAS.Settings);

                string _sp = "DD_SP_GetConsolidatedDASReports";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(_sp, con))
                    {
                        cmd.CommandTimeout = 0;
                        cmd.CommandType = CommandType.StoredProcedure;
                        // Add parameters
                        cmd.Parameters.AddWithValue("@DeviationThreshold", deviationThreshold);
                        if (reportRequest != null) { 
                        cmd.Parameters.AddWithValue("@TrackingStartDate", reportRequest.TrackingStartDate ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@TrackingEndDate", reportRequest.TrackingEndDate ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@TeamId", reportRequest.TeamId ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Region", reportRequest.Region ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@District", reportRequest.District ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@TerritoryId", reportRequest.TerritoryId ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@ProductIds", reportRequest.ProductIds != null ? string.Join(",", reportRequest.ProductIds) : (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@DASType", reportRequest.DASType ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@DASDuration", reportRequest.DASDuration ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Doctor", reportRequest.Doctor ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@HonorariumAmount", reportRequest.HonorariumAmount ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Amount", reportRequest.Amount ?? (object)DBNull.Value);
                        }

                        con.Open();

                        using (SqlDataReader reader =await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                DASDrilldownSummary model = new DASDrilldownSummary();
                                model.DASId = reader["DASId"] != DBNull.Value ? (int)reader["DASId"] : 0;
                                model.DASCode = reader["DASCode"].ToString();
                                model.ProjectId = reader["ProjectId"] != DBNull.Value ? (int)reader["ProjectId"] : 0;
                                model.CreatedBy = reader["CreatedBy"].ToString();
                                model.CreatedByRole = reader["CreatedByRole"].ToString();
                                model.CreatedOnMonth = reader["CreatedOnMonth"].ToString();
                                model.CreatedOnMonthShortName = reader["CreatedOnMonthShortName"].ToString();
                                model.CreatedOnYear = reader["CreatedOnYear"].ToString();
                                model.Team = reader["Team"].ToString();
                                model.Region = reader["Region"].ToString();
                                model.District = reader["District"].ToString();
                                model.Territory = reader[name: "Territory"].ToString();
                                model.Doctor = reader["Doctor"].ToString();
                                model.Speciality = reader["Speciality"].ToString();
                                model.Honorarium = reader["Honorarium"] != DBNull.Value ? (decimal)reader["Honorarium"] : 0;
                                model.HonorariumRatio = reader["HonorariumRatio"] != DBNull.Value ? Convert.ToDecimal(reader["HonorariumRatio"]) : 0;
                                model.DasDurationStart = reader["DasDurationStart"].ToString();
                                model.DasDurationEnd = reader["DasDurationEnd"].ToString();
                                model.SalesTarget = reader["SalesTarget"] != DBNull.Value ? (decimal)reader["SalesTarget"] : 0;
                                model.ActualSales = reader["SalesAchieved"] != DBNull.Value ? (decimal)reader["SalesAchieved"] : null;
                                model.DurationPassed = reader["DurationPassedMonths"] != DBNull.Value ? (int?)reader["DurationPassedMonths"] : null;
                                model.DurationPassedPercentage = reader["DurationPassedPercentage"] != DBNull.Value ? (int)reader["DurationPassedPercentage"] : 0;
                                model.TimeLeft = reader["TimeLeftMonths"] != DBNull.Value ? (int)reader["TimeLeftMonths"] : 0;
                                model.TimeLeftPercentage = reader["TimeLeftPercentage"] != DBNull.Value ? (int)reader["TimeLeftPercentage"] : 0;
                                model.DASProgress = reader["DASProgress"].ToString();
                                model.DASOutcome = reader["DASOutcome"].ToString();
                                model.DASStatus = reader["DASCompletionStatus"].ToString();
                                model.IsSingleTeam = reader["IsSingleTeam"] != DBNull.Value ? (bool)reader["IsSingleTeam"] : false;

                                Summary.Add(model);
                            }
                        }
                    }
                }
                DAS.Summary = Summary;
                var validStartDates = Summary
                    .Select(x => x.DasDurationStart)
                    .Where(start => DateTime.TryParse(start, out _))
                    .Select(start => DateTime.Parse(start));

                var validEndDates = Summary
                    .Select(x => x.DasDurationEnd)
                    .Where(end => DateTime.TryParse(end, out _))
                    .Select(end => DateTime.Parse(end));

                DateTime minDasDurationStart = validStartDates.DefaultIfEmpty(DateTime.MaxValue).Min();
                DateTime maxDasDurationEnd = validEndDates.DefaultIfEmpty(DateTime.MinValue).Max();
                DAS.DeviationThreshold = deviationThreshold;

                DAS.ReturnPerRupeeReport = await getCYvsLY();
                DAS.TotalSaleReport = await getTotalVsDasSales(minDasDurationStart, maxDasDurationEnd);
                DAS.TopTenProducts = await getTop10Products(deviationThreshold);
                DAS.LeastPerformingCompletedDAS = await getDASSummary(deviationThreshold, enDASStatus_Reports.Completed, reportRequest);
                DAS.TopPerformingRunningDAS = await getDASSummary(deviationThreshold, enDASStatus_Reports.Running,reportRequest);
                DAS.CompletedDASReport = await getDASStatus(deviationThreshold, reportRequest); //for pie chart completed
                DAS.RunningDASReport = await getDASProgress(deviationThreshold, reportRequest);  //for pie chart running
                DAS.CompletedDasCount = DAS.CompletedDASReport != null ? DAS.CompletedDASReport.TotalCompletedDAS: 0;
                DAS.RunningDasCount = DAS.RunningDASReport != null ? DAS.RunningDASReport.TotalRunningDAS: 0;
                DAS.TotalDas = DAS.CompletedDasCount + DAS.RunningDasCount;
                DAS.CompletedDasDate = DateTime.Now.Date;
                DAS.TotalProductsCount = DAS.TopTenProducts != null? DAS.TopTenProducts.ProductId.Count(): 0;
                DAS.TotalHonorariumValue = DAS.Summary.Sum(x => x.Honorarium);
                DAS.SalesViaDAS = (int)DAS.Summary.Sum(x => x.ActualSales ?? 0);
                DAS.HonorariumSales = DAS.HonorariumSales > 0 ? (DAS.SalesViaDAS / DAS.TotalHonorariumValue) * 100 : 0;
                DAS.DASSalesOrTotalSales = DAS.SalesViaDAS > 0 ? (DAS.SalesViaDAS / DAS.Summary.Sum(x => x.SalesTarget)) * 100 : 0;

                return DAS;
            }
            catch (Exception)
            {

                throw;
            }
            return DAS;
        }
        public async Task<TotalSale> getTotalVsDasSales(DateTime minDasDurationStart, DateTime maxDasDurationEnd)
        {
            try
            {
                TotalSale summary = new TotalSale
                {
                    TotalSales = new List<int>(),
                    DASSales = new List<int>(),
                    Month = new List<string>()
                };

                List<TotalSaleIndividual> consolidatedSales = new List<TotalSaleIndividual>();
                string _sp = "DD_SP_ConsolidatedTotalVSdasSales";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(_sp, con))
                    {
                        cmd.CommandTimeout = 0;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@TrackingStarted", minDasDurationStart);
                        cmd.Parameters.AddWithValue("@TrackingEnd", maxDasDurationEnd);
                       
                        con.Open();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                TotalSaleIndividual model = new TotalSaleIndividual();
                                model.TotalSales = (int)reader["TeamTotalSales"];
                                model.DASSales = (int)reader["DASTotalSales"];
                                model.Month = (string)reader["SalesMonth"];

                                consolidatedSales.Add(model);
                            }
                        }
                    }
                }

                // Populate summary with aggregated data
                summary.TotalSales = consolidatedSales.Select(s => s.TotalSales).ToList();
                summary.DASSales = consolidatedSales.Select(s => s.DASSales).ToList();
                summary.Month = consolidatedSales.Select(s => s.Month).ToList();

                return summary;

            }
            catch (Exception ex)
            {
                _logger.LogError("Something went wrong at IndividualDASReports: getMedical in Reports Component" + ex.Message);
                return null;
            }
        }

        public async Task<ReturnPerRupee> getCYvsLY()
        {
            try
            {
                ReturnPerRupee summary = new ReturnPerRupee
                {
                    CY = new List<int>(),
                    LY = new List<int>(),
                    Month = new List<string>()
                };
                List<ReturnPerRupeeIndividual> consolidatedResponse = new List<ReturnPerRupeeIndividual>();
                string _sp = "DD_SP_ConsolidatedCYvsLY";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(_sp, con))
                    {
                        cmd.CommandTimeout = 0;
                        cmd.CommandType = CommandType.StoredProcedure;

                        con.Open();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                ReturnPerRupeeIndividual model = new ReturnPerRupeeIndividual();
                                model.CY = (int)reader["CY"];
                                model.LY = (int)reader["LY"];
                                model.Month = (string)reader["Month"];

                                consolidatedResponse.Add(model);
                            }
                        }
                    }
                }
                // Populate summary with aggregated data
                summary.CY = consolidatedResponse.Select(r => r.CY).ToList();
                summary.LY = consolidatedResponse.Select(r => r.LY).ToList();
                summary.Month = consolidatedResponse.Select(r => r.Month).ToList();

                return summary;

            }
            catch (Exception ex)
            {
                _logger.LogError("Something went wrong at IndividualDASReports: getCYvsLY in Reports Component" + ex.Message);
                return null;
            }
        }


        public async Task<ProductSummaryResponse> getTop10Products(int daviationThreshould)
        {
            try
            {
                List<ProductSummary> summary = new List<ProductSummary>();
                string _sp = "DD_SP_GetConsolidatedDAS_Top10Products";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(_sp, con))
                    {
                        cmd.CommandTimeout = 0;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DeviationThreshold", daviationThreshould);
                        con.Open();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                ProductSummary model = new ProductSummary();
                                model.ProductId = (int)reader["ProductId"];
                                model.Product = reader["ProductName"].ToString();
                                model.ProductUsaegeCount = (int)reader["UsageCount"];
                                model.Success = (int)reader["SuccessfulDASCount"];
                                model.Failed = (int)reader["UnsuccessfulDASCount"];
                                
                                summary.Add(model);
                            }
                        }
                    }
                }
                ProductSummaryResponse response = new ProductSummaryResponse();
                foreach (var item in summary)
                {
                    response.ProductId.Add(item.ProductId);
                    response.Product.Add(item.Product);
                    response.ProductUsaegeCount.Add(item.ProductUsaegeCount);
                    response.Success.Add(item.Success);
                    response.Failed.Add(item.Failed);
                }
                return response;

            }
            catch (Exception ex)
            {
                _logger.LogError("Something went wrong at IndividualDASReports: getMedical in Reports Component" + ex.Message);
                return null;
            }
        }
        public async Task<List<DASPerformanceSummary>> getDASSummary(int daviationThreshould, enDASStatus_Reports summaryType, ConsolidatedDASRequest reportRequest) {

            List<DASPerformanceSummary> summary = new List<DASPerformanceSummary>();
            string _sp = string.Empty;
            if (summaryType == enDASStatus_Reports.Running)
            {
                _sp = "DD_SP_GetConsolidatedDAS_Top5RunningDAS";
            }
            else if(summaryType == enDASStatus_Reports.Completed)
            {
                _sp = "DD_SP_GetConsolidatedDAS_Least5CompletedDAS";
            }
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(_sp, con))
                {
                    cmd.CommandTimeout = 0;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DeviationThreshold", daviationThreshould);

                    if (reportRequest != null)
                    {
                        cmd.Parameters.AddWithValue("@TrackingStartDate", reportRequest.TrackingStartDate ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@TrackingEndDate", reportRequest.TrackingEndDate ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@TeamId", reportRequest.TeamId ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Region", reportRequest.Region ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@District", reportRequest.District ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@TerritoryId", reportRequest.TerritoryId ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@ProductIds", reportRequest.ProductIds != null ? string.Join(",", reportRequest.ProductIds) : (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@DASType", reportRequest.DASType ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@DASDuration", reportRequest.DASDuration ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Doctor", reportRequest.Doctor ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@HonorariumAmount", reportRequest.HonorariumAmount ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Amount", reportRequest.Amount ?? (object)DBNull.Value);
                    }
                    con.Open();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            DASPerformanceSummary model = new DASPerformanceSummary();
                            model.DASId = reader["DASId"] != DBNull.Value ? (int)reader["DASId"] : 0;
                            model.DASCode = reader["DASCode"].ToString();
                            model.Team = reader["Team"].ToString();
                            model.Region = reader["Region"].ToString();
                            model.Doctor = reader["Doctor"].ToString();
                            model.Speciality = reader["Speciality"].ToString();
                            model.SalesTarget = reader["SalesTarget"] != DBNull.Value ? (decimal)reader["SalesTarget"] : 0;
                            model.ActualSales = reader["SalesAchieved"] != DBNull.Value ? (decimal)reader["SalesAchieved"] : 0;
                            model.TargetAchieved = (model.ActualSales / model.SalesTarget) * 100;
                            model.DurationPassed = reader["DurationPassedMonths"] != DBNull.Value ? (int)reader["DurationPassedMonths"] : 0;
                            model.DurationPassedPercentage = reader["DurationPassedPercentage"] != DBNull.Value ? (int)reader["DurationPassedPercentage"] : 0;
                            model.DurationRemaining = reader["TimeLeftMonths"] != DBNull.Value ? (int)reader["TimeLeftMonths"] : 0;
                            model.DurationRemainingPercentage = reader["TimeLeftPercentage"] != DBNull.Value ? (int)reader["TimeLeftPercentage"] : 0;
                            model.DASProgress = reader["DASProgress"].ToString();
                            model.DASOutcome = reader["DASOutcome"].ToString();
                            model.DASCompletionStatus = reader["DASCompletionStatus"].ToString();

                            summary.Add(model);
                        }
                    }
                }
            }

            return summary;
        }
        public async Task<DAS_StatusSummary> getDASProgress(int daviationThreshould, ConsolidatedDASRequest reportRequest)
        {
            try
            {
                DAS_StatusSummary summary = new DAS_StatusSummary();
                string _sp = "DD_SP_GetConsolidatedDAS_DASProgress";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(_sp, con))
                    {
                        cmd.CommandTimeout = 0;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DeviationThreshold", daviationThreshould);
                        if (reportRequest != null)
                        {
                            cmd.Parameters.AddWithValue("@TrackingStartDate", reportRequest.TrackingStartDate ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@TrackingEndDate", reportRequest.TrackingEndDate ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@TeamId", reportRequest.TeamId ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@Region", reportRequest.Region ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@District", reportRequest.District ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@TerritoryId", reportRequest.TerritoryId ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@ProductIds", reportRequest.ProductIds != null ? string.Join(",", reportRequest.ProductIds) : (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@DASType", reportRequest.DASType ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@DASDuration", reportRequest.DASDuration ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@Doctor", reportRequest.Doctor ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@HonorariumAmount", reportRequest.HonorariumAmount ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@Amount", reportRequest.Amount ?? (object)DBNull.Value);
                        }
                        con.Open();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                DAS_StatusSummary model = new DAS_StatusSummary();
                                model.TotalRunningDAS = (int)reader["TotalRunningDAS"];
                                model.OnTrackCount = (int)reader["OnTrackDASCount"];
                                model.OffTrackCount = (int)reader["OffTrackDASCount"];
                                model.OnTrackCountPercentage = (decimal)reader["OnTrackDASPercentage"];
                                model.OffTrackCountPercentage = (decimal)reader["OffTrackDASPercentage"];

                                summary = model;
                            }
                        }
                    }
                }
                return summary;

            }
            catch (Exception ex)
            {
                _logger.LogError("Something went wrong at IndividualDASReports: getMedical in Reports Component" + ex.Message);
                return null;
            }
        }
        public async Task<DAS_OutcomeSummary> getDASStatus(int daviationThreshould, ConsolidatedDASRequest reportRequest)
        {
            try
            {
                DAS_OutcomeSummary summary = new DAS_OutcomeSummary();
                string _sp = "DD_SP_GetConsolidatedDAS_DASOutcome";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(_sp, con))
                    {
                        cmd.CommandTimeout = 0;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DeviationThreshold", daviationThreshould);
                        if (reportRequest != null)
                        {
                            cmd.Parameters.AddWithValue("@TrackingStartDate", reportRequest.TrackingStartDate ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@TrackingEndDate", reportRequest.TrackingEndDate ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@TeamId", reportRequest.TeamId ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@Region", reportRequest.Region ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@District", reportRequest.District ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@TerritoryId", reportRequest.TerritoryId ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@ProductIds", reportRequest.ProductIds != null ? string.Join(",", reportRequest.ProductIds) : (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@DASType", reportRequest.DASType ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@DASDuration", reportRequest.DASDuration ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@Doctor", reportRequest.Doctor ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@HonorariumAmount", reportRequest.HonorariumAmount ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@Amount", reportRequest.Amount ?? (object)DBNull.Value);
                        }
                        con.Open();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                DAS_OutcomeSummary model = new DAS_OutcomeSummary();
                                model.TotalCompletedDAS = (int)reader["TotalCompletedDAS"];
                                model.SuccessfulDASCount = (int)reader["SuccessfulDASCount"];
                                model.UnsuccessfulDASCount = (int)reader["UnsuccessfulDASCount"];
                                model.SuccessfulDASPercentage = (decimal)reader["SuccessfulDASPercentage"];
                                model.UnsuccessfulDASPercentage = (decimal)reader["UnsuccessfulDASPercentage"];

                                summary = model;
                            }
                        }
                    }
                }
                return summary;

            }
            catch (Exception ex)
            {
                _logger.LogError("Something went wrong at IndividualDASReports: getMedical in Reports Component" + ex.Message);
                return null;
            }
        }

        public int getDeviationThreshold(string deviationThreshold)
        {
            try
            {
                var data = JsonSerializer.Deserialize<DasSuccessfullCriteria>(deviationThreshold);
                return (int)data.DeviationPercentage;
            }
            catch (JsonException)
            {
                return 0;
            }
        }


        public async Task<DoctorwiseDASResponse> DoctorwiseDASReport(DoctorwiseDASRequest reportRequest)
        {
            DoctorwiseDASResponse DAS = new DoctorwiseDASResponse();
            try
            {
                int doctorCode = reportRequest.Doctor;
                var successfullDAS = new PoliciesComponent(_configuration).GetPoliciesbyId((int)enDAS_DD_PoliciesMasterTAB.CriteriaForDASSuccessful);
                var deviationThreshold = getDeviationThreshold(successfullDAS.Settings);

                string _sp = "DD_SP_DoctorwiseAnalysisReportGetDoctorDASResults";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(_sp, con))
                    {
                        cmd.CommandTimeout = 0;

                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DoctorCode", doctorCode);
                        cmd.Parameters.AddWithValue("@DeviationThreshold", deviationThreshold);
                        cmd.Parameters.AddWithValue("@TrackingStartDate", reportRequest.TrackingStartDate ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@TrackingEndDate", reportRequest.TrackingEndDate ?? (object)DBNull.Value);

                        con.Open();
                        cmd.ExecuteNonQuery();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                DoctorwiseDASResponse model = new DoctorwiseDASResponse();
                                model.DASID = (int)reader["DASId"];
                                model.TeamId = reader["TeamId"].ToString();
                                model.Team = reader["TeamName"].ToString();
                                model.DoctorID = reader["CustomerCode"].ToString();
                                model.DoctorName = reader["CustomerName"].ToString();
                                model.Speciality = reader["CustomerSpeciality"].ToString();
                                model.LastDASCompletion = reader["DasDurationEndDate"].ToString();
                                model.LastDASType = (bool)reader["IsSingleTeam"] == true? "Single Team": "Multiple Team";
                                model.LastDASTeam = reader["TeamName"].ToString();
                                model.LastDAS = reader["DASOutcome"].ToString();
                                model.DateStart = reader["DasDurationStartDate"] != DBNull.Value ? ((DateTimeOffset)reader["DasDurationStartDate"]).DateTime : (DateTime?)null;
                                model.DateEnd = reader["DasDurationEndDate"] != DBNull.Value ? ((DateTimeOffset)reader["DasDurationEndDate"]).DateTime : (DateTime?)null; ;
                                DAS = model;
                            }
                        }
                    }
                }
                DAS.Completed = await businessMatricsCompleted(deviationThreshold, doctorCode);
                DAS.Running = await businessMatricsRunning(deviationThreshold, doctorCode);
                DAS.DrilldownSummary = await DoctorwiseDrilldown(deviationThreshold, doctorCode);
                
                return DAS;
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        public async Task<List<DASDrilldownSummary>> DoctorwiseDrilldown(int deviationThreshold, int doctorCode)
        {

            List<DASDrilldownSummary> Summary = new List<DASDrilldownSummary>();
            string _sp = "DD_SP_DoctorwiseAnalysisReport_DrilldownSummary";
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(_sp, con))
                {
                    cmd.CommandTimeout = 0;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DoctorCode", doctorCode);
                    cmd.Parameters.AddWithValue("@DeviationThreshold", deviationThreshold);
                    con.Open();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            DASDrilldownSummary model = new DASDrilldownSummary();
                            model.DASId = reader["DASId"] != DBNull.Value ? (int)reader["DASId"] : 0;
                            model.DASCode = reader["DASCode"].ToString();
                            model.ProjectId = reader["ProjectId"] != DBNull.Value ? (int)reader["ProjectId"] : 0;
                            model.CreatedBy = reader["CreatedBy"].ToString();
                            model.CreatedByRole = reader["CreatedByRole"].ToString();
                            model.Team = reader["Team"].ToString();
                            model.Region = reader["Region"].ToString();
                            model.District = reader["District"].ToString();
                            model.Territory = reader[name: "Territory"].ToString();
                            model.Doctor = reader["Doctor"].ToString();
                            model.Speciality = reader["Speciality"].ToString();
                            model.Honorarium = reader["Honorarium"] != DBNull.Value ? (decimal)reader["Honorarium"] : 0;
                            model.HonorariumRatio = reader["HonorariumRatio"] != DBNull.Value ? Convert.ToDecimal(reader["HonorariumRatio"]) : 0;
                            model.DasDurationStart = reader["DasDurationStart"].ToString();
                            model.DasDurationEnd = reader["DasDurationEnd"].ToString();
                            model.SalesTarget = reader["SalesTarget"] != DBNull.Value ? (decimal)reader["SalesTarget"] : 0;
                            model.ActualSales = reader["SalesAchieved"] != DBNull.Value ? (decimal)reader["SalesAchieved"] : null;
                            model.DurationPassed = reader["DurationPassedMonths"] != DBNull.Value ? (int?)reader["DurationPassedMonths"] : null;
                            model.DurationPassedPercentage = reader["DurationPassedPercentage"] != DBNull.Value ? (int)reader["DurationPassedPercentage"] : 0;
                            model.TimeLeft = reader["TimeLeftMonths"] != DBNull.Value ? (int)reader["TimeLeftMonths"] : 0;
                            model.TimeLeftPercentage = reader["TimeLeftPercentage"] != DBNull.Value ? (int)reader["TimeLeftPercentage"] : 0;
                            model.DASProgress = reader["DASProgress"].ToString();
                            model.DASOutcome = reader["DASOutcome"].ToString();
                            model.DASStatus = reader["DASCompletionStatus"].ToString();
                            model.IsSingleTeam = reader["IsSingleTeam"] != DBNull.Value ? (bool)reader["IsSingleTeam"] : false;

                            Summary.Add(model);
                        }
                    }
                }
                return Summary;
            }
        }

        public async Task<BusinessMatrics> businessMatricsCompleted(int deviationThreshold, int doctorCode) {

            BusinessMatrics response = new BusinessMatrics();
            List<DoctorwiseDASResponse> reportData = new List<DoctorwiseDASResponse>();
            string _sp = "DD_SP_DoctorwiseAnalysisReport";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(_sp, con))
                {
                    cmd.CommandTimeout = 120;

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DoctorCode", doctorCode);
                    cmd.Parameters.AddWithValue("@DASCompletionStatus", (int)enDASStatus_Reports.Completed);
                    cmd.Parameters.AddWithValue("@DeviationThreshold", deviationThreshold);

                    await con.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                     {
                        while (await reader.ReadAsync())
                        {
                            DoctorwiseDASResponse model = new DoctorwiseDASResponse();
                            model.DASID = (int)reader["DASId"];
                            model.DoctorID = reader["CustomerCode"].ToString();
                            model.DoctorName = reader["CustomerName"].ToString();
                            model.Speciality = reader["CustomerSpeciality"].ToString();
                            model.Class = reader["CustomerClass"].ToString();
                            model.EnlistedDate = reader["CustomerEnlistedDate"] != DBNull.Value ? ((DateTimeOffset)reader["CustomerEnlistedDate"]).DateTime : (DateTime?)null;
                            model.LastDASCompletion = reader["DasDurationEndDate"].ToString();
                            model.LastDASType = (bool)reader["IsSingleTeam"] == true ? "Single Team" : "Multiple Team";
                            model.LastDASTeam = reader["TeamName"].ToString();
                            model.LastDAS = reader["DASOutcome"].ToString();
                            model.PlannedBusiness = reader["PlannedBusiness"] != DBNull.Value ? (decimal)reader["PlannedBusiness"] : 0;
                            model.BusinessReceived = reader.IsDBNull(reader.GetOrdinal("Sales")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Sales"));
                            model.TotalHonorarium = reader["Honorarium"] != DBNull.Value ? (decimal)reader["Honorarium"] : 0;
                            model.HonorariumRatio = reader["HonorariumRatio"] != DBNull.Value ? (decimal)reader["HonorariumRatio"] : 0;
                            model.TargetAchievent = reader.IsDBNull(reader.GetOrdinal("targetAchievementPercentage")) ? 0 : reader.GetDecimal(reader.GetOrdinal("targetAchievementPercentage"));
                            reportData.Add(model);
                        }
                    }
                }
            }
            response.TotalDAS = reportData.Select(x => x.DASID).Count();
            response.PlannedBusiness = reportData.Select(x => x.PlannedBusiness.Value).Sum();
            response.BusinessReceived = reportData.Select(x => x.BusinessReceived).Sum();
            response.TotalHonorarium = reportData.Select(x => x.TotalHonorarium).Sum();
            response.HonorariumRatio = reportData.Select(x => x.HonorariumRatio).Sum();
            response.TargetAchievent = reportData.Select(x => x.TargetAchievent).Sum().GetValueOrDefault();
            response.TeamwiseBusiness = await TeawiseBusiness(doctorCode, enDASStatus_Reports.Completed);
            response.TeamwiseHonorarium = await TeawiseHonorarium(doctorCode, enDASStatus_Reports.Completed);
            response.plannedVsActualBusiness = await Sales(doctorCode, enDASStatus_Reports.Completed);
            var result = response;
            return result;
        }
        public async Task<BusinessMatrics> businessMatricsRunning(int deviationThreshold, int doctorCode) {
            BusinessMatrics response = new BusinessMatrics();
            List<DoctorwiseDASResponse> reportData = new List<DoctorwiseDASResponse>();
            string _sp = "DD_SP_DoctorwiseAnalysisReport";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(_sp, con))
                {
                    cmd.CommandTimeout = 120;

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DoctorCode", doctorCode);
                    cmd.Parameters.AddWithValue("@DASCompletionStatus", (int)enDASStatus_Reports.Running);
                    cmd.Parameters.AddWithValue("@DeviationThreshold", deviationThreshold);

                    await con.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            DoctorwiseDASResponse model = new DoctorwiseDASResponse();
                            model.DASID = (int)reader["DASId"];
                            model.DoctorID = reader["CustomerCode"].ToString();
                            model.DoctorName = reader["CustomerName"].ToString();
                            model.Speciality = reader["CustomerSpeciality"].ToString();
                            model.Class = reader["CustomerClass"].ToString();
                            model.EnlistedDate = reader["CustomerEnlistedDate"] != DBNull.Value ? ((DateTimeOffset)reader["CustomerEnlistedDate"]).DateTime : (DateTime?)null;
                            model.LastDASCompletion = reader["DasDurationEndDate"].ToString();
                            model.LastDASType = (bool)reader["IsSingleTeam"] == true ? "Single Team" : "Multiple Team";
                            model.LastDASTeam = reader["TeamName"].ToString();
                            model.LastDAS = reader["DASOutcome"].ToString();
                            model.PlannedBusiness = reader["PlannedBusiness"] != DBNull.Value ? (decimal)reader["PlannedBusiness"] : 0 ;
                            model.BusinessReceived = reader.IsDBNull(reader.GetOrdinal("Sales")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Sales"));
                            model.TotalHonorarium = reader["Honorarium"] != DBNull.Value ? (decimal)reader["Honorarium"] : 0;
                            model.HonorariumRatio = reader["HonorariumRatio"] != DBNull.Value ? (decimal)reader["HonorariumRatio"] : 0;
                            model.TargetAchievent = reader.IsDBNull(reader.GetOrdinal("targetAchievementPercentage")) ? 0 : reader.GetDecimal(reader.GetOrdinal("targetAchievementPercentage"));
                            reportData.Add(model);
                        }
                    }
                }
            }
            response.TotalDAS = reportData.Select(x => x.DASID).Count();
            response.PlannedBusiness = reportData.Select(x => x.PlannedBusiness.Value).Sum();
            response.BusinessReceived = reportData.Select(x => x.BusinessReceived).Sum();
            response.TotalHonorarium = reportData.Select(x => x.TotalHonorarium).Sum();
            response.HonorariumRatio = reportData.Select(x => x.HonorariumRatio).Sum();
            response.TargetAchievent = reportData.Select(x => x.TargetAchievent).Sum().GetValueOrDefault();
            response.TeamwiseBusiness = await TeawiseBusiness(doctorCode,enDASStatus_Reports.Running);
            response.TeamwiseHonorarium = await TeawiseHonorarium(doctorCode,enDASStatus_Reports.Running);
            response.plannedVsActualBusiness = await Sales(doctorCode, enDASStatus_Reports.Running);
            return response;
        }

        public async Task<List<PlannedVsActual>> Sales(int doctorCode, enDASStatus_Reports status_Reports) {
            try
            {
                List<PlannedVsActual> team = new List<PlannedVsActual>();
                string _sp = "DD_SP_DoctorwiseAnalysisReport_GetDoctorDASSales";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(_sp, con))
                    {
                        cmd.CommandTimeout = 120;

                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DoctorCode", doctorCode);
                        cmd.Parameters.AddWithValue("@DASCompletionStatus", (int)status_Reports);

                        await con.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                PlannedVsActual model = new PlannedVsActual();
                                model.Month = reader["Month"].ToString();
                                model.Year = reader["Year"].ToString();
                                model.Actual = reader.IsDBNull(reader.GetOrdinal("Actual")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Actual"));
                                model.Planned = reader.IsDBNull(reader.GetOrdinal("Planned")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Planned"));
                                team.Add(model);
                            }
                        }
                    }
                }
                return team;
            }
            catch (Exception)
            {

                throw;
            }
         
        }
        public async  Task<List<TeamwiseHonorarium>> TeawiseHonorarium(int doctorCode, enDASStatus_Reports status_Reports)
        {
            try
            {
                List<TeamwiseHonorarium> team = new List<TeamwiseHonorarium>();
                string _sp = "DD_SP_DoctorwiseAnalysisReport_DoctorDASTeamHonorarium";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(_sp, con))
                    {
                        cmd.CommandTimeout = 120;

                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DoctorCode", doctorCode);
                        cmd.Parameters.AddWithValue("@DASCompletionStatus", (int)status_Reports);

                        await con.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                TeamwiseHonorarium model = new TeamwiseHonorarium();
                                model.Team = reader["TeamName"].ToString();
                                model.Amount = reader.IsDBNull(reader.GetOrdinal("TotalHonorarium")) ? 0 : reader.GetDecimal(reader.GetOrdinal("TotalHonorarium"));
                                model.PlannedPercentage = reader.IsDBNull(reader.GetOrdinal("HonorariumPercentage")) ? 0 : reader.GetDecimal(reader.GetOrdinal("HonorariumPercentage"));
                                team.Add(model);
                            }
                        }
                    }
                }
                return team;
            }
            catch (Exception ex)
            {

                throw;
            }
          
        }
        public async Task<List<TeamwiseBusiness>> TeawiseBusiness(int doctorCode, enDASStatus_Reports status_Reports)
        {
            try
            {
                List<TeamwiseBusiness> team = new List<TeamwiseBusiness>();
                string _sp = "DD_SP_DoctorwiseAnalysisReport_GetDoctorDASTeamBusiness";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(_sp, con))
                    {
                        cmd.CommandTimeout = 0;

                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DoctorCode", doctorCode);
                        cmd.Parameters.AddWithValue("@DASCompletionStatus", (int)status_Reports);

                        await con.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                TeamwiseBusiness model = new TeamwiseBusiness();
                                model.Team = reader["TeamName"].ToString();
                                model.Amount = reader.IsDBNull(reader.GetOrdinal("TeamTotalBusiness")) ? 0 : reader.GetDecimal(reader.GetOrdinal("TeamTotalBusiness"));
                                model.PlannedPercentage = reader.IsDBNull(reader.GetOrdinal("BusinessPercentage")) ? 0 : reader.GetDecimal(reader.GetOrdinal("BusinessPercentage"));
                                team.Add(model);
                            }
                        }
                    }
                }
                return team;
            }
            catch (Exception ex)
            {
                return null;
            }
           
        }



        #region Models report 1 (a-b)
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

            public int TeamId { get; set; }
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

        public class ProductsList
        {
            public string ProductId { get; set; }
            public string ProductName { get; set; }
            public List<decimal> Actual { get; set; }
            public List<decimal> Planned { get; set; }
            public List<string> MonthYear { get; set; }


        }
        public class ProductDetails
        {
            public string DurationInMonths { get; set; }
            public string InvoiceMonth { get; set; }
            public string InvoiceYear { get; set; }
            public string ActualValue { get; set; }
            public string PlannedValue { get; set; }

        }
        public class ProductsMonthsSummary { 
        
            public List<string> Months { get; set; }
            public List<ProductPastSales> Sales { get; set; }
            public List<ProductPastSales> SalesTotal { get; set; }

        }
        public class ProductPastSales
        {
            public string Product { get; set; }
            public decimal Month1 { get; set; }
            public decimal Month2 { get; set; }
            public decimal Month3 { get; set; }
            public decimal Month4 { get; set; }
            public decimal Month5 { get; set; }
            public decimal Month6 { get; set; }
            public decimal Total { get; set; }

        }
        public class Monthsummany {
            public decimal Month1 { get; set; }
            public decimal Month2 { get; set; }
            public decimal Month3 { get; set; }
            public decimal Month4 { get; set; }
            public decimal Month5 { get; set; }
            public decimal Month6 { get; set; }
            public decimal Total { get; set; }
        }
        public class IndividualDASReportResponse
        {
            public int DASId { get; set; }
            public string DASCode { get; set; }
            public int ProjectId { get; set; }
            public bool IsDasClosed { get; set; }
            public string TeamId { get; set; }
            public string Team { get; set; }
            public string CustomerCode { get; set; }
            public string CustomerName { get; set; }
            public string CreatedBy { get; set; }
            public string SPO { get; set; }
            public string TerritoryId { get; set; }
            public string Territory { get; set; }
            public string CityId { get; set; }
            public string City { get; set; }
            public string RegionId { get; set; }
            public string Region { get; set; }
            public string DistrictId { get; set; }
            public string District { get; set; }
            public DateTime? DasApprovedDate { get; set; }
            public string TrackingStartedFrom { get; set; }
            public decimal DasDuration { get; set; }
            public decimal Honorarium { get; set; }
            public bool IsSingleTeam { get; set; }
            public decimal PlannedBusiness { get; set; }
            public decimal BusinessReceivedToDate { get; set; }
            public decimal HonorariumRatio { get; set; }
            public DateTime? TrackingRequestDate { get; set; }
            public int MonthsPassed { get; set; }
            public decimal? DurationPassedPercentage { get; set; }
            public string DASType { get; set; } = null;
            public string DASDuration { get; set; } = null;
            public string DASStatus { get; set; } = null;
            public string DASProgress { get; set; } = null;
            public string DASOutcome { get; set; } = null;
            public decimal? TargetAchievement { get; set; } = 0;
            public string SharedTeams { get; set; } = string.Empty;
            public List<ChemistDetails> ChemistDetails { get; set; }
            public List<Matrics> ProductDetailsCombined { get; set; }
            public List<ProductsList> ProductDetailsIndividual { get; set; }
            public ProductsMonthsSummary PastSales { get; set; }
            public Monthsummany monthSummary { get; set; }

        }

        public class CombinedDASReportResponse
        {
            public int DASId { get; set; }
            public string DASCode { get; set; }
            public int ProjectId { get; set; }
            public bool IsDasClosed { get; set; }
            public string TeamId { get; set; }
            public string Team { get; set; }
            public string CustomerName { get; set; }
            public string CreatedBy { get; set; }
            public string SPO { get; set; }
            public string TerritoryId { get; set; }
            public string Territory { get; set; }
            public string CityId { get; set; }
            public string City { get; set; }
            public string RegionId { get; set; }
            public string Region { get; set; }
            public string DistrictId { get; set; }
            public string District { get; set; }
            public DateTime? DasApprovedDate { get; set; }
            public string TrackingStartedFrom { get; set; }
            public decimal DasDuration { get; set; }
            public decimal Honorarium { get; set; }
            public bool IsSingleTeam { get; set; }
            public decimal PlannedBusiness { get; set; }
            public decimal BusinessReceivedToDate { get; set; }
            public decimal HonorariumRatio { get; set; }
            public DateTime? TrackingRequestDate { get; set; }
            public int MonthsPassed { get; set; }
            public decimal? DurationPassedPercentage { get; set; }
            public string DASType { get; set; } = null;
            public string DASDuration { get; set; } = null;
            public string DASStatus { get; set; } = null;
            public string DASProgress { get; set; } = null;
            public string DASOutcome { get; set; } = null;
            public List<TeamDetails> TeamDetails { get; set; }
            public List<ChemistDetails> ChemistDetails { get; set; }
            public List<Matrics> ProductDetailsCombined { get; set; }
            public List<CombinedTeamDetails> Details { get; set; }

        }

        public class CombinedTeamDetails {
            public string TeamName { get; set; }
            public ProductsList ProductDetailsAggregated { get; set; }
            public List<ProductsList> ProductDetailsIndividual { get; set; }
            public List<ProductsMonthsSummary> PastSales { get; set; }
            public Monthsummany MonthSummary { get; set; }
        }
        public class ProductData
        {
            public string ProductID { get; set; }
            public string ProductName { get; set; }
            public string MonthYear { get; set; }
            public decimal TotalUnits { get; set; }
            public decimal TotalRate { get; set; }
        }
        #endregion

        #region Models report 2
        public class ConsolidatedDASRequest {
            public DateTime? TrackingStartDate { get; set; } = null;
            public DateTime? TrackingEndDate { get; set; } = null;
            public int? TeamId { get; set; } = null;
            public string Region { get; set; } = null;
            public string District { get; set; } = null;
            public string TerritoryId { get; set; } = null;
            public List<int> ProductIds { get; set; } = null;
            public string DASType { get; set; } = null;
            public string DASDuration { get; set; } = null;
            public string Doctor { get; set; } = null;
            public string HonorariumAmount { get; set; } = null;
            public int? Amount { get; set; } = null;
        }

        public class ConsolidatedDASResponse {

            public int DeviationThreshold { get; set; } = 0;
            public int TotalDas { get; set; } = 0;
            public int CompletedDasCount { get; set; } = 0;
            public DateTime CompletedDasDate { get; set; }
            public int RunningDasCount { get; set; } = 0;
            public DAS_OutcomeSummary CompletedDASReport { get; set; }
            public DAS_StatusSummary RunningDASReport { get; set; }
            public ReturnPerRupee ReturnPerRupeeReport { get; set; }
            public TotalSale TotalSaleReport { get; set; }
            public int TotalSales { get; set; }
            public int SalesViaDAS { get; set; }
            public decimal TotalHonorariumValue { get; set; }
            public decimal HonorariumSales { get; set; } //in percentage
            public decimal DASSalesOrTotalSales { get; set; } //in percentage
            public decimal TotalProductsCount { get; set; }
            public ProductSummaryResponse TopTenProducts { get; set; }
            public List<DASPerformanceSummary> TopPerformingRunningDAS { get; set; } 
            public List<DASPerformanceSummary> LeastPerformingCompletedDAS { get; set; }
            public List<DASDrilldownSummary> Summary { get; set; }

        }

        public class DAS_StatusSummary
        {
            public int TotalRunningDAS { get; set; }
            public int OnTrackCount { get; set; }
            public decimal OnTrackCountPercentage { get; set; }
            public int OffTrackCount { get; set; }
            public decimal OffTrackCountPercentage { get; set; }
        }

        public class DAS_OutcomeSummary
        {
            public int TotalCompletedDAS { get; set; }
            public int SuccessfulDASCount { get; set; }
            public int UnsuccessfulDASCount { get; set; }
            public decimal SuccessfulDASPercentage { get; set; }
            public decimal UnsuccessfulDASPercentage { get; set; }
        }
        public class ReturnPerRupee
        {
            public List<int> CY { get; set; } 
            public List<int> LY { get; set; } 
            public List<string> Month { get; set; } 
        }

        public class ReturnPerRupeeIndividual
        {
            public int CY { get; set; }
            public int LY { get; set; }
            public string Month { get; set; }
        }
        public class TotalSale
        {
            public List<int> TotalSales { get; set; }
            public List<int> DASSales { get; set; }
            public List<string> Month { get; set; } 
        }

        public class TotalSaleIndividual
        {
            public int TotalSales { get; set; }
            public int DASSales { get; set; }
            public string Month { get; set; }
        }
        public class DASPerformanceSummary 
        {
            public int DASId { get; set; }
            public string DASCode { get; set; }
            public string Team { get; set; }
            public string Region { get; set; }
            public string Doctor { get; set; }
            public string Speciality { get; set; }
            public decimal SalesTarget { get; set; }
            public decimal ActualSales { get; set; }
            public decimal TargetAchieved { get; set; }
            public int DurationPassed { get; set; }
            public int DurationPassedPercentage { get; set; }
            public int DurationRemaining { get; set; }
            public int DurationRemainingPercentage { get; set; }
            public string DASProgress { get; set; }
            public string DASOutcome { get; set; }
            public string DASCompletionStatus { get; set; }

        }
        public class DASDrilldownSummary 
        {
            public int DASId { get; set; }
            public string DASCode { get; set; }
            public int ProjectId { get; set; }
            public string CreatedBy { get; set; }
            public string CreatedByRole { get; set; }
            public string CreatedOnMonth { get; set; }
            public string CreatedOnMonthShortName { get; set; }
            public string CreatedOnYear { get; set; }
            public string Team { get; set; }
            public string Region { get; set; }
            public string District { get; set; }
            public string Territory { get; set; }
            public string Doctor { get; set; }
            public string Speciality { get; set; }
            public decimal Honorarium { get; set; }
            public decimal HonorariumRatio { get; set; }
            public string DasDurationStart { get; set; }
            public string DasDurationEnd { get; set; }
            public decimal SalesTarget { get; set; }
            public decimal? ActualSales { get; set; }
            public int TargetAchievedPercentage { get; set; }
            public int? DurationPassed { get; set; }
            public decimal? DurationPassedPercentage { get; set; }
            public int TimeLeft { get; set; }
            public int TimeLeftPercentage { get; set; }
            public string DASStatus { get; set; }
            public string DASProgress { get; set; }
            public string DASOutcome { get; set; }
            public Boolean IsSingleTeam { get; set; }
        }
        public class ProductSummary
        {
            public int ProductId { get; set; }
            public string Product {  get; set; }
            public int ProductUsaegeCount {  get; set; }
            public int Success {  get; set; }
            public int Failed {  get; set; }
        
        }
        public class ProductSummaryResponse
        {
            public List<int> ProductId { get; set; }
            public List<string> Product { get; set; }
            public List<int> ProductUsaegeCount { get; set; }
            public List<int> Success { get; set; }
            public List<int> Failed { get; set; }
            public ProductSummaryResponse()
            {
                ProductId = new List<int>();
                Product = new List<string>();
                ProductUsaegeCount = new List<int>();
                Success = new List<int>();
                Failed = new List<int>();
            }
        }
        #endregion

        #region Models report 3
        public class DoctorwiseDASRequest {
            public int Doctor { get; set; }
            public string DASStatus { get; set; } = string.Empty;
            public string DASProgress { get; set; } = string.Empty;
            public string DASOutcome { get; set; } = string.Empty;
            public string HonorariumAmount { get; set; } = string.Empty;
            public int? Amount { get; set; } = null;
            public DateTime? TrackingStartDate { get; set; } = null;
            public DateTime? TrackingEndDate { get; set; } = null;
            public int? TeamId { get; set; } = null;
            public string Region { get; set; } = string.Empty;
            public string District { get; set; } = string.Empty;
            public string TerritoryId { get; set; } = string.Empty;
            public List<int> ProductIds { get; set; } = null;
        }

        public class DoctorwiseDASResponse
        {
            public int DASID { get; set; } 
            public string DoctorID { get; set; } = string.Empty;
            public string DoctorName { get; set; } = string.Empty;
            public string TeamId { get; set; }
            public string Team { get; set; }
            public string TerritoryId { get; set; }
            public string Territory { get; set; }
            public string CityId { get; set; }
            public string City { get; set; }
            public string RegionId { get; set; }
            public string Region { get; set; }
            public string DistrictId { get; set; }
            public string District { get; set; }
            public string Speciality { get; set; } = string.Empty;
            public string Class { get; set; } = string.Empty;
            public DateTime? DateStart { get; set; }//date range
            public DateTime? DateEnd { get; set; } //date range
            public DateTime? EnlistedDate { get; set; }
            public string LastDAS { get; set; } = string.Empty;
            public string LastDASCompletion { get; set; } = string.Empty;
            public string LastDASType { get; set; } = string.Empty;
            public string LastDASTeam { get; set; } = string.Empty;
            public decimal? PlannedBusiness { get; set; }
            public decimal? BusinessReceived { get; set; }
            public DateTime BusinessReceivedToDate { get; set; }
            public decimal TotalHonorarium { get; set; }
            public decimal HonorariumRatio { get; set; }
            public decimal? TargetAchievent { get; set; }
            public string IsSuccessfull { get; set; }
            public DASDrilldownSummary summary { get; set; }
            public BusinessMatrics Running { get; set; }
            public BusinessMatrics Completed { get; set; }
            public List<DASDrilldownSummary> DrilldownSummary { get; set; }

        }

        public class BusinessMatrics 
        {
         public int TotalDAS { get; set; }
         public decimal PlannedBusiness { get; set; }
         public decimal? BusinessReceived { get; set; }
         public DateTime BusinessReceivedToDate { get; set; }
         public decimal TotalHonorarium { get; set; }
         public decimal HonorariumRatio { get; set; }
         public decimal TargetAchievent { get; set; }
         public int IsSuccessfull { get; set; }
         public List<PlannedVsActual> plannedVsActualBusiness { get; set; }
         public List<TeamwiseHonorarium> TeamwiseHonorarium { get; set; }
         public List<TeamwiseBusiness> TeamwiseBusiness { get; set; }
        }

        public class PlannedVsActual
        {
            public string Month { get; set; }
            public string Year { get; set; }
            public decimal Planned { get; set; }
            public decimal Actual { get; set; }
        }

        public class TeamwiseHonorarium
        {
            public string Team { get; set; }
            public decimal Amount { get; set; }
            public decimal PlannedPercentage { get; set; }
        }
        public class TeamwiseBusiness
        {
            public string Team { get; set; }
            public decimal Amount { get; set; }
            public decimal PlannedPercentage { get; set; }
        }
        #endregion

    }
}
