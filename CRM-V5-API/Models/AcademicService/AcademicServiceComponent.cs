using Microsoft.AspNetCore.Mvc.Rendering;
using SoftronicServices;
using System.Data;
using System.Data.SqlClient;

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

        public GET_DAS_DD_ACADEMICSERVICE CreateAcademicService(DAS_DD_ACADEMICSERVICE request, int userId)
        {
            string insertQuery = @"INSERT INTO DAS_DD_AcademicService 
                (Description, ApprovedBy, ApprovedOn) 
                VALUES (@Description, @ApprovedBy, @ApprovedOn);
                SELECT SCOPE_IDENTITY();";

            int id = 0;
            DateTime approvedOn = DateTime.Now;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(insertQuery, con);
                cmd.Parameters.AddWithValue("@Description", request.Description);
                cmd.Parameters.AddWithValue("@ApprovedBy", userId);
                cmd.Parameters.AddWithValue("@ApprovedOn", approvedOn);

                id = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return new GET_DAS_DD_ACADEMICSERVICE
            {
                Code = id,
                Description = request.Description,
                ApprovedBy = userId.ToString(),
                ApprovedOn = approvedOn
            };
        }

        public List<GET_DAS_DD_ACADEMICSERVICE> GetAcademicService()
        {
            List<GET_DAS_DD_ACADEMICSERVICE> academicServiceList = new List<GET_DAS_DD_ACADEMICSERVICE>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _sp = "DD_SP_ACADEMICSERVICE";

                using (SqlCommand cmd = new SqlCommand(_sp, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    cmd.ExecuteNonQuery();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GET_DAS_DD_ACADEMICSERVICE academicService = new GET_DAS_DD_ACADEMICSERVICE();
                            academicService.Code = (int)reader["Code"];
                            academicService.Description = reader["Description"].ToString()!;
                            academicService.ApprovedBy = reader["ApprovedBy"].ToString()!;
                            academicService.ApprovedOn = (DateTime)reader["ApprovedOn"]!;
                            academicServiceList.Add(academicService);
                        }
                    }
                }
            }
            return academicServiceList;
        }


        public List<SelectListItem> GetAcademicServiceDropdown()
        {
            List<SelectListItem> academicServiceList = new List<SelectListItem>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _sp = "DD_SP_ACADEMICSERVICE";

                using (SqlCommand cmd = new SqlCommand(_sp, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    cmd.ExecuteNonQuery();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            SelectListItem academicService = new SelectListItem();
                            academicService.Value = reader["Code"].ToString()!;
                            academicService.Text = reader["Description"].ToString()!;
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
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _sp = "DD_SP_Update_AcademicService";
                SqlCommand cmd = new SqlCommand(_sp, con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                cmd.Parameters.AddWithValue("@Description", request.Description);
                cmd.Parameters.AddWithValue("@Code", request.Code);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {

                    while (reader.Read())
                    {
                        academicService.Code = Convert.ToInt32(reader["Code"])!;
                        academicService.Description  = reader["Description"].ToString()!;
                        academicService.ApprovedBy = reader["ApprovedBy"].ToString()!;
                        academicService.ApprovedOn = Convert.ToDateTime(reader["ApprovedOn"])!;
                    }
                }
            }
            return academicService;
        }
        public int DeleteAcademicService(int? Code)
        {
            int IsDeleted = 0;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _sp = "DD_SP_Delete_AcademicService";
                SqlCommand cmd = new SqlCommand(_sp, con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                cmd.Parameters.AddWithValue("@Code", Code);

                IsDeleted = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return IsDeleted;
        }
    }

    public class DAS_DD_ACADEMICSERVICE
    {
        public int? Code { get; set; }
        public string Description { get; set; }
    }

    public class GET_DAS_DD_ACADEMICSERVICE
    {
        public int Code { get; set; }
        public string Description { get; set; } = string.Empty;
        public string ApprovedBy { get; set; } = string.Empty;
        public DateTime ApprovedOn { get; set; }
    }
}
