using CRM_V5_API.Helper;
using Microsoft.AspNetCore.Mvc.Rendering;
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
			string insertQuery = @"IF NOT EXISTS(Select * From DAS_DD_AcademicService Where Code = @Code)
                                    BEGIN
			                                    INSERT INTO DAS_DD_AcademicService
		                                    (Code, Description, ApprovedBy, ApprovedOn)

		                                    VALUES(@Code, @Description, @ApprovedBy, @ApprovedOn);
			                                    SELECT SCOPE_IDENTITY()
                                    END";
            int id = 0;
            DateTime approvedOn = DateTime.Now.ToLocalTime();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(insertQuery, con);
                cmd.Parameters.AddWithValue("@Code", request.Code);
                cmd.Parameters.AddWithValue("@Description", request.Description);
                cmd.Parameters.AddWithValue("@ApprovedBy", request.UserId);
                cmd.Parameters.AddWithValue("@ApprovedOn", approvedOn);

                id = Convert.ToInt32(cmd.ExecuteScalar());
            }
            if(id > 0) { 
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

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _sp = "SELECT ac.Id, ac.Code, ac.Description, emp.Name, ac.ApprovedOn from DAS_DD_AcademicService ac JOIN vEmployeeAll emp ON ac.ApprovedBy = emp.EmpId";

                using (SqlCommand cmd = new SqlCommand(_sp, con))
                {
                    con.Open();
                    cmd.ExecuteNonQuery();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            GET_DAS_DD_ACADEMICSERVICE academicService = new GET_DAS_DD_ACADEMICSERVICE();
                            academicService.Id = reader.TryGetValue<int>("Id");
                            academicService.Code = reader.TryGetValue<string>("Code");
                            academicService.Description = reader.TryGetValue<string>("Description");
                            academicService.ApprovedBy = reader.TryGetValue<string>("Name");
                            academicService.ApprovedOn = reader.TryGetValue<DateTime>("ApprovedOn");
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

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _sp = "select Description from DAS_DD_AcademicService";

                using (SqlCommand cmd = new SqlCommand(_sp, con))
                {
                    con.Open();
                    cmd.ExecuteNonQuery();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            SelectListItem academicService = new SelectListItem();                            
                            academicService.Text = reader.TryGetValue<string>("Description");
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
                cmd.Parameters.AddWithValue("@Id", request.Id);
                cmd.Parameters.AddWithValue("@ApprovedBy", request.UserId);
                cmd.Parameters.AddWithValue("@ApprovedOn", DateTime.Now.ToLocalTime());

                cmd.ExecuteNonQuery();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {

                    while (reader.Read())
                    {
                        academicService.Code = reader.TryGetValue<string>("Code");
                        academicService.Description  = reader.TryGetValue<string>("Description");
                        academicService.ApprovedBy = reader.TryGetValue<string>("ApprovedBy");
                        academicService.ApprovedOn = reader.TryGetValue<DateTime>("ApprovedOn");
                        academicService.FormattedApprovedOn = DateHelper.FormatDate(academicService.ApprovedOn);
                    }
                }
            }
            return academicService;
        }
        public int DeleteAcademicService(int? Id)
        {
            int IsDeleted = 0;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _sp = "DD_SP_Delete_AcademicService";
                SqlCommand cmd = new SqlCommand(_sp, con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                cmd.Parameters.AddWithValue("@Id", Id);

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
