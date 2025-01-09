using CRM_V5_API.Helper;
using Microsoft.AspNetCore.Mvc.Rendering;
using Npgsql;
using SoftronicServices;
using StackExchange.Redis;
using System.Data;
using System.Data.SqlClient;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;

namespace CRM_V5_API.Models.AcademicService
{
    public class AcademicServiceComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);
        private readonly string connectionString;

        public AcademicServiceComponent(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
        }

        public GET_DAS_DD_ACADEMICSERVICE CreateAcademicService(DAS_DD_ACADEMICSERVICE request)
        {
            string insertQuery = @"
                INSERT INTO DAS_DD_AcademicService (Code, Description, ApprovedBy, ApprovedOn)
                SELECT @Code, @Description, @ApprovedBy, @ApprovedOn
                WHERE NOT EXISTS (SELECT 1 FROM DAS_DD_AcademicService WHERE Code = @Code)
                RETURNING Id;";

            int id = 0;
            DateTime approvedOn = DateTime.Now.ToLocalTime();

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                con.Open();
                NpgsqlCommand cmd = new NpgsqlCommand(insertQuery, con);
                cmd.Parameters.AddWithValue("@Code", request.Code);
                cmd.Parameters.AddWithValue("@Description", request.Description);
                cmd.Parameters.AddWithValue("@ApprovedBy", request.UserId);
                cmd.Parameters.AddWithValue("@ApprovedOn", approvedOn);

                var result = cmd.ExecuteScalar();
                if (result != null)
                {
                    id = Convert.ToInt32(result);
                }
            }

            if (id > 0)
            {
                return new GET_DAS_DD_ACADEMICSERVICE
                {
                    Id = id,
                    Code = request.Code,
                    Description = request.Description,
                    ApprovedBy = request.UserId.ToString(),
                    ApprovedOn = approvedOn,
                    ExecptionMsg = string.Empty
                };
            }

            return new GET_DAS_DD_ACADEMICSERVICE()
            {
                ExecptionMsg = "Academic Service with this code already exists"
            };
        }

        public List<GET_DAS_DD_ACADEMICSERVICE> GetAcademicService()
        {
            List<GET_DAS_DD_ACADEMICSERVICE> academicServiceList = new List<GET_DAS_DD_ACADEMICSERVICE>();

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string query = "SELECT ac.Id, ac.Code, ac.Description, emp.Name, ac.ApprovedOn " +
                               "FROM DAS_DD_AcademicService ac " +
                               "JOIN vEmployeeAll emp ON ac.ApprovedBy = emp.EmpId";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    con.Open();

                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GET_DAS_DD_ACADEMICSERVICE academicService = new GET_DAS_DD_ACADEMICSERVICE();
                            academicService.Id = reader.IsDBNull(reader.GetOrdinal("Id")) ? 0 : reader.GetInt32(reader.GetOrdinal("Id"));
                            academicService.Code = reader.IsDBNull(reader.GetOrdinal("Code")) ? string.Empty : reader.GetString(reader.GetOrdinal("Code"));
                            academicService.Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? string.Empty : reader.GetString(reader.GetOrdinal("Description"));
                            academicService.ApprovedBy = reader.IsDBNull(reader.GetOrdinal("Name")) ? string.Empty : reader.GetString(reader.GetOrdinal("Name"));
                            academicService.ApprovedOn = reader.IsDBNull(reader.GetOrdinal("ApprovedOn")) ? default(DateTime) : reader.GetDateTime(reader.GetOrdinal("ApprovedOn"));
                            academicService.FormattedApprovedOn = DateHelper.FormatDate(academicService.ApprovedOn);

                            academicServiceList.Add(academicService);
                        }
                    }
                }
            }

            return academicServiceList.OrderBy(x => x.Description).ToList();
        }


        public List<SelectListItem> GetAcademicServiceDropdown()
        {
            List<SelectListItem> academicServiceList = new List<SelectListItem>();

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string query = "SELECT Description FROM DAS_DD_AcademicService";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    con.Open();

                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            SelectListItem academicService = new SelectListItem();
                            academicService.Text = reader.IsDBNull(reader.GetOrdinal("Description")) ? string.Empty : reader.GetString(reader.GetOrdinal("Description"));
                            academicServiceList.Add(academicService);
                        }
                    }
                }
            }
            return academicServiceList;
        }
        public GET_DAS_DD_ACADEMICSERVICE UpdateAcademicService(DAS_DD_ACADEMICSERVICE request)
        {
            GET_DAS_DD_ACADEMICSERVICE academicService = new GET_DAS_DD_ACADEMICSERVICE();
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string _sp = "CALL DD_SP_Update_AcademicService(:Description, :Id, :ApprovedBy, :ApprovedOn)";
                NpgsqlCommand cmd = new NpgsqlCommand(_sp, con);
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("Description", request.Description);
                cmd.Parameters.AddWithValue("Id", request.Id);
                cmd.Parameters.AddWithValue("ApprovedBy", request.UserId);
                cmd.Parameters.AddWithValue("ApprovedOn", DateTime.Now.ToLocalTime());

                con.Open();
                cmd.ExecuteNonQuery();
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        academicService.Code = reader["Code"].ToString();
                        academicService.Description = reader["Description"].ToString();
                        academicService.ApprovedBy = reader["ApprovedBy"].ToString();
                        academicService.ApprovedOn = Convert.ToDateTime(reader["ApprovedOn"]);
                        academicService.FormattedApprovedOn = DateHelper.FormatDate(academicService.ApprovedOn);
                    }
                }
            }
            return academicService;
        }

        public int DeleteAcademicService(int? Id)
        {
            int IsDeleted = 0;
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string _sp = "CALL DD_SP_Delete_AcademicService(:Id)";
                NpgsqlCommand cmd = new NpgsqlCommand(_sp, con);
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("Id", Id);

                con.Open();
                IsDeleted = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return IsDeleted;
        }


    }

    public class DAS_DD_ACADEMICSERVICE
    {
        public int? Id { get; set; }
        public int UserId { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string ApprovedBy { get; set; }   
        public DateTime ApprovedOn { get; set; }   
    }
    public class DAS_DD_ACADEMICSERVICE_REMOVE
    {
        public int? Id { get; set; }
    }

    public class GET_DAS_DD_ACADEMICSERVICE
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Description { get; set; } = string.Empty;
        public string ApprovedBy { get; set; } = string.Empty;
        public DateTime ApprovedOn { get; set; }
        public string FormattedApprovedOn { get; set; }
        public string ExecptionMsg { get; set; }
    }
}
