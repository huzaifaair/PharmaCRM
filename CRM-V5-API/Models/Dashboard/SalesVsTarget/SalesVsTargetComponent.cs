using CRM_V5_API.Helper;
using CRM_V5_API.Models.Product;
using Npgsql;
using SoftronicServices;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection.Metadata.Ecma335;
using System.Security.Policy;

namespace CRM_V5_API.Models.Dashboard.SalesVsTarget
{
    public class SalesVsTargetComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);
        string connectionString = string.Empty;
        public SalesVsTargetComponent(IConfiguration configuration)
        {
            //_configuration = configuration;
            connectionString = configuration.GetConnectionString("ConnectionString").ToString();
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
        }

        SalesResponse response = new SalesResponse();
        public SalesResponse GetSalesInfo(SVTRequestBody requestBody)
        {
            DataSet DsSalesVsTarget = new DataSet();
            response = new SalesResponse();
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                con.Open();
                string GetProductDataSP = "CALL Sp_PharmaCRM_SVT(:Param_GroupId, :Param_TeamId, :Param_ProductId, :Param_TerritoryId, :Param_RegionId, :Param_DistrictId, :Param_SalesChannel, :Param_IsActualPrice, :Param_InvoiceDate_From, :Param_InvoiceDate_To)";

                using (NpgsqlCommand cmd = new NpgsqlCommand(GetProductDataSP, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("Param_GroupId", requestBody.BrandId ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("Param_TeamId", requestBody.TeamId ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("Param_ProductId", requestBody.ProductId ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("Param_TerritoryId", requestBody.TerritoryId ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("Param_RegionId", requestBody.RegionId ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("Param_DistrictId", requestBody.DistrictId ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("Param_SalesChannel", requestBody.SaleChannel ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("Param_IsActualPrice", requestBody.IsActualPrice);
                    cmd.Parameters.AddWithValue("Param_InvoiceDate_From", DateTime.ParseExact(requestBody.DateFrom, "dd MMM yyyy", CultureInfo.InvariantCulture));
                    cmd.Parameters.AddWithValue("Param_InvoiceDate_To", DateTime.ParseExact(requestBody.DateTo, "dd MMM yyyy", CultureInfo.InvariantCulture));

                    cmd.CommandTimeout = 0;

                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            response.CurrentYearMonthlySales = new List<MonthWiseInfo>();
                            response.CurrentYearMonthlySales = MapToList<MonthWiseInfo>(reader);
                        }

                        if (reader.NextResult())
                        {
                            if (reader.HasRows)
                            {
                                response.LastYearMonthlySales = new List<MonthWiseInfo>();
                                response.LastYearMonthlySales = MapToList<MonthWiseInfo>(reader);
                            }
                        }

                        if (reader.NextResult())
                        {
                            if (reader.HasRows)
                            {
                                response.CurrentYearMonthlyTarget = new List<MonthWiseInfo>();
                                response.CurrentYearMonthlyTarget = MapToList<MonthWiseInfo>(reader);
                            }
                        }
                    }
                }
            }
            return response;
        }

        public FilterResponse GetFilters(string empId, string dateFrom, string dateTo, string cCode)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("ConnectionString").ToString();
                string GetProductDataSP = "CALL Sp_PharmaCRM_GetFilters(:EmpId, :CompanyId, :FromDate, :ToDate)";
                FilterResponse resp = new FilterResponse();
                using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                {
                    con.Open();
                    using (NpgsqlCommand cmd = new NpgsqlCommand(GetProductDataSP, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("EmpId", empId);
                        cmd.Parameters.AddWithValue("CompanyId", cCode);
                        cmd.Parameters.AddWithValue("FromDate", dateFrom);
                        cmd.Parameters.AddWithValue("ToDate", dateTo);

                        cmd.CommandTimeout = 0;
                        using (NpgsqlDataReader GetUserReader = cmd.ExecuteReader())
                        {
                            if (GetUserReader.HasRows)
                            {
                                resp.FiscalYears = new List<string?>();
                                while (GetUserReader.Read())
                                {
                                    var s = GetUserReader.GetString(0);
                                    resp.FiscalYears.Add(s);
                                }
                            }

                            if (GetUserReader.NextResult())
                            {
                                if (GetUserReader.HasRows)
                                {
                                    resp.Teams = new List<Team>();
                                    resp.Teams = MapToList<Team>(GetUserReader);
                                }
                            }

                            if (GetUserReader.NextResult())
                            {
                                resp.Brands = new List<Brand>();
                                if (GetUserReader.HasRows)
                                {
                                    resp.Brands = MapToList<Brand>(GetUserReader);
                                }
                            }

                            if (GetUserReader.NextResult())
                            {
                                resp.Products = new List<Product>();
                                if (GetUserReader.HasRows)
                                {
                                    resp.Products = MapToList<Product>(GetUserReader);
                                }
                            }

                            if (GetUserReader.NextResult())
                            {
                                resp.Regions = new List<Region>();
                                if (GetUserReader.HasRows)
                                {
                                    resp.Regions = MapToList<Region>(GetUserReader);
                                }
                            }

                            if (GetUserReader.NextResult())
                            {
                                resp.Districts = new List<District>();
                                if (GetUserReader.HasRows)
                                {
                                    resp.Districts = MapToList<District>(GetUserReader);
                                }
                            }

                            if (GetUserReader.NextResult())
                            {
                                resp.Territories = new List<Territory>();
                                if (GetUserReader.HasRows)
                                {
                                    resp.Territories = MapToList<Territory>(GetUserReader);
                                }
                            }

                            GetUserReader.Close();
                        }
                    }
                }
                return resp;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static List<T> MapToList<T>(NpgsqlDataReader reader) where T : new()
        {
            var results = new List<T>();
            var properties = typeof(T).GetProperties();

            while (reader.Read())
            {
                var instance = new T();
                foreach (var property in properties)
                {
                    try
                    {
                        int columnIndex = reader.GetOrdinal(property.Name);
                        if (reader.IsDBNull(columnIndex))
                            continue;

                        var propertyType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                        var safeValue = Convert.ChangeType(reader[property.Name], propertyType);
                        property.SetValue(instance, safeValue);
                    }
                    catch (IndexOutOfRangeException)
                    {
                        continue;
                    }
                }
                results.Add(instance);
            }
            return results;
        }


    }

    public class Team

    {
        public string Id { get; set; }
        public string? Name { get; set; }
    }

    public class Region
    {
        public string? Id { get; set; }
        public string? Name { get; set; }

        public string? TeamId { get; set; }

        public string? TeamName { get; set; }
    }
    public class District

    {
        public string? Id { get; set; }
        public string? Name { get; set; }

        public string? RegionId { get; set; }

        public string? TeamId { get; set; }

        public string? RegionName { get; set; }
    }

    public class Territory

    {
        public string? Id { get; set; }
        public string? Name { get; set; }

        public string? DistrictId { get; set; }

        public string? DistrictName { get; set; }
        public string? RegionId { get; set; }

        public string? TeamId { get; set; }
    }

    public class Brand
    {

        public string? Id { get; set; }
        public string? Name { get; set; }
        public int? TeamId { get; set; }

        public string? TeamName { get; set; }

    }

    public class Product
    {
        public string Id { get; set; }
        public string? Name { get; set; }
        public string? BrandId { get; set; }

        public string? GroupName { get; set; }
        public string? TeamId { get; set; }

    }


    public class FilterRequestBody
    {

        public int EmpId { get; set; }
        public string? DateFrom { get; set; }
        public string? DateTo { get; set; }
        public string? CCode { get; set; }

    }

    public class FilterResponse

    {
        public List<string?> FiscalYears { get; set; }

        public List<Team> Teams { get; set; }

        public List<Brand> Brands { get; set; }

        public List<Product> Products { get; set; }

        public List<Region> Regions { get; set; }

        public List<District> Districts { get; set; }

        public List<Territory> Territories { get; set; }

    }

    public class SVTRequestBody
    {
        public string? DateFrom { get; set; }

        public string? DateTo { get; set; }

        public string? SaleChannel { get; set; }

        public bool IsActualPrice { get; set; }


        public string? TeamId { get; set; }

        public string? BrandId { get; set; }

        public string? ProductId { get; set; }

        public string? RegionId { get; set; }

        public string? DistrictId { get; set; }

        public string? TerritoryId { get; set; }

    }

    public class SalesResponse
    {
        public List<MonthWiseInfo> CurrentYearMonthlySales { get; set; }
        public List<MonthWiseInfo> LastYearMonthlySales { get; set; }

        public List<MonthWiseInfo> CurrentYearMonthlyTarget { get; set; }


    }


    public class MonthWiseInfo
    {
        public string? MonthYear { get; set; }
        public int Units { get; set; }

        public decimal? Amount { get; set; }

    }

    public static class SqlDataReaderExtensions
    {
        public static bool HasColumn(this SqlDataReader reader, string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (reader.GetName(i).Equals(columnName, StringComparison.InvariantCultureIgnoreCase))
                    return true;
            }
            return false;
        }
    }

}



