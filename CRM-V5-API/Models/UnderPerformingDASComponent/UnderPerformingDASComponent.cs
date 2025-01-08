using CRM_V5_API.Helper;
using CRM_V5_API.Models.MedicalStore;
using CRM_V5_API.Models.Product;
using CRM_V5_API.Models.Project;
using Microsoft.Extensions.Azure;
using Npgsql;
using Org.BouncyCastle.Bcpg.OpenPgp;
using Org.BouncyCastle.Ocsp;
using Pipelines.Sockets.Unofficial.Arenas;
using SoftronicServices;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using static CRM_V5_API.Controllers.Security.SecurityController;

namespace CRM_V5_API.Models.UnderPerformingDAS
{
    public class UnderPerformingDASComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);

        public UnderPerformingDASComponent(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
        }
        public bool IsDasAccessible(string role)
        {
            string connectionString = _configuration.GetConnectionString("connectionString");
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = @PolicyId";

                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PolicyId", enDAS_DD_PoliciesMasterTAB.UnderperformingDASResponsibility);
                    using (NpgsqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string roleJson = reader.TryGetValue<string>("Settings");

                            if (IsRoleMatch(roleJson, role))
                            {
                                return true;
                            }
                        }
                    }
                }
            }
            return false;
        }

        public bool IsRoleMatch(string roleJson, string role)
        {
            try
            {
                var roleData = JsonSerializer.Deserialize<RoleData>(roleJson);
                return roleData.Role == role;
            }
            catch (JsonException)
            {
                return false;
            }
        }


        public List<UNDERPERFORMING_DAS_SINGLE> GetSingleUnderperformingDAS(enRequestForType listType, int teamId = 0, int createdBy = 0)
        {
            string connectionString = _configuration.GetConnectionString("connectionString");
            string baseUrl = _configuration["CorsSettings:BaseUrl"];
            List<UNDERPERFORMING_DAS_SINGLE> underperformind_data = new List<UNDERPERFORMING_DAS_SINGLE>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DD_SP_GETSINGLEUNDERPERFORMING";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (listType == enRequestForType.AtMyEnd) {
                        cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
                    }
                    else if(listType == enRequestForType.ByTeam) { 
                        cmd.Parameters.AddWithValue("@TeamId", teamId);
                    }
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int projectId = reader.TryGetValue<int>("ProjectId");
                            var data = underperformind_data.FirstOrDefault(p => p.ProjectID == projectId);
                            if (data == null)
                            {
                                data = new UNDERPERFORMING_DAS_SINGLE
                                {
                                    ProjectID = projectId,
                                    ProjectName = reader.TryGetValue<string>("ProjectName"),
                                    TeamId = reader.TryGetValue<int>("TeamId"),
                                    TeamName = reader.TryGetValue<string>("TeamName"),
                                    TerritoryId = reader.TryGetValue<int>("TerritoryId"),
                                    TerritoryName = reader.TryGetValue<string>("TerritoryName"),
                                    CurrentSPO = reader.TryGetValue<string>("SPO_Name"),
                                    CustomerCode = reader.TryGetValue<string>("CustomerCode"),
                                    CustomerName = reader.TryGetValue<string>("CustomerName"),
                                    Speciality = reader.TryGetValue<string>("CustomerSpeciality"),
                                    City = reader.TryGetValue<string>("CustomerCity"),
                                    Honorarium = reader.TryGetValue<decimal>("Honorarium"),
                                    AcademicService = reader.TryGetValue<string>("AcademicSpeciality"),
                                    CreatedOn = reader.TryGetValue<DateTime>("RequestCreatedOn"),
                                    TotalSalesTarget = getTotalSalesTarget(projectId),
                                    DurationPassed = getDurationPassed(reader.TryGetValue<DateTime>("RequestCreatedOn")),
                                    SalesAchieved = reader.TryGetValue<decimal>("SalesAchieved"),
                                    Comments = new List<CommentList>()
                                };
                                data.TotalSalesTargetString = data.TotalSalesTarget.ToString("N0");
                                data.SalesAchievedString = data.SalesAchieved.ToString("N0");
                                data.FormattedCreatedOn = DateHelper.FormatDate(data.CreatedOn);
                                data.HonorariumString = data.Honorarium.ToString("N0");
                                underperformind_data.Add(data);
                            }

                            int commentId = reader.TryGetValue<int>("Id");
                            var comment = data.Comments.FirstOrDefault(c => c.Id == commentId);
                            if (comment == null)
                            {
                                var attachment = reader.TryGetValue<string>("Attachment");
                                comment = new CommentList
                                {
                                    Id = commentId,
                                    Comment = reader.TryGetValue<string>("Comment"),
                                    AddedBy = reader.TryGetValue<string>("Name"),
                                    EmployeeId = reader.TryGetValue<int>("AddedBy"),
                                    Attachment = reader.TryGetValue<string>("Attachment"),
                                    //Attachment = FileHelper.ImageToBase64ForApp(attachment),
                                    Replies = new List<ReplyList>()
                                };

                                if (attachment == null)
                                {
                                    comment.ImageUrl = string.Empty;
                                }
                                else
                                {
                                    comment.ImageUrl = comment.Attachment;
                                    if (!string.IsNullOrEmpty(comment.ImageUrl))
                                    {
                                        if (comment.ImageUrl.Contains("wwwroot"))
                                        {
                                            int index = comment.ImageUrl.IndexOf("wwwroot") + "wwwroot".Length;
                                            comment.ImageUrl = comment.ImageUrl.Substring(index);
                                        }
                                        else
                                        {
                                            if (comment.ImageUrl.Length > 2 && comment.ImageUrl[1] == ':')
                                            {
                                                comment.ImageUrl = comment.ImageUrl.Substring(2);
                                            }
                                        }
                                        comment.ImageUrl = comment.ImageUrl.Replace("\\", "/");
                                    }
                                    comment.ImageUrl = baseUrl + comment.ImageUrl;
                                }

                                // Handle nullable AddedOn date
                                if (reader["AddedOn"] != DBNull.Value)
                                {
                                    comment.AddedOn = reader.GetDateTime(reader.GetOrdinal("AddedOn"));
                                    comment.FormattedAddedOn = DateHelper.FormatDate(comment.AddedOn);
                                }

                                data.Comments.Add(comment);
                            }

                            int replyCommentId = reader.TryGetValue<int>("ReplyId");
                            if (replyCommentId > 0 && !comment.Replies.Any(r => r.Id == replyCommentId))
                            {
                                var reply = new ReplyList
                                {
                                    Id = replyCommentId,
                                    Comment = reader.TryGetValue<string>("ReplyComment"),
                                    AddedBy = reader.TryGetValue<string>("ReplyAddedBy"),
                                    EmployeeId = reader.TryGetValue<int>("ReplyAddedby")
                                };

                                // Handle nullable ReplyAddedOn date
                                if (reader["ReplyAddedOn"] != DBNull.Value)
                                {
                                    reply.AddedOn = reader.GetDateTime(reader.GetOrdinal("ReplyAddedOn"));
                                    reply.FormattedAddedOn = DateHelper.FormatDate(reply.AddedOn);
                                }

                                comment.Replies.Add(reply);
                            }
                        }
                    }
                }
            }
            return underperformind_data.OrderByDescending(x => x.ProjectID).ToList();
        }

        public List<UNDERPERFORMING_DAS_Multiple> GetMultipleUnderperformingDAS(enRequestForType listType, int teamId = 0, int createdBy = 0)
        {
            string connectionString = _configuration.GetConnectionString("connectionString");
            List<UNDERPERFORMING_DAS_Multiple> underperformind_data = new List<UNDERPERFORMING_DAS_Multiple>();
            string baseUrl = _configuration["CorsSettings:BaseUrl"];
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DD_SP_GETMULTIUNDERPERFORMING";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (listType == enRequestForType.AtMyEnd)
                    {
                        cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
                    }
                    else if (listType == enRequestForType.ByTeam)
                    {
                        cmd.Parameters.AddWithValue("@TeamId", teamId);
                    }
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int projectId = reader.TryGetValue<int>("ProjectId");
                            var singleTeamdata = underperformind_data.FirstOrDefault(p => p.ProjectID == projectId);

                            if (singleTeamdata == null)
                            {
                                singleTeamdata = new UNDERPERFORMING_DAS_Multiple
                                {
                                    ProjectID = projectId,
                                    ProjectName = reader.TryGetValue<string>("ProjectName"),
                                    TeamId = reader.TryGetValue<string>("TeamIds"),
                                    TeamName = reader.TryGetValue<string>("TeamNames"),
                                    TerritoryId = reader.TryGetValue<int>("TerritoryId"),
                                    TerritoryName = reader.TryGetValue<string>("TerritoryName"),
                                    CurrentSPO = reader.TryGetValue<string>("SPO_Name"),
                                    CustomerCode = reader.TryGetValue<string>("CustomerCode"),
                                    CustomerName = reader.TryGetValue<string>("CustomerName"),
                                    Speciality = reader.TryGetValue<string>("CustomerSpeciality"),
                                    City = reader.TryGetValue<string>("CustomerCity"),
                                    Honorarium = reader.TryGetValue<decimal>("Honorarium"),
                                    AcademicService = reader.TryGetValue<string>("AcademicSpeciality"),
                                    CreatedOn = reader.TryGetValue<DateTime>("RequestCreatedOn"),
                                    //FormattedCreatedOn = DateHelper.FormatDate(reader.GetDateTime(reader.GetOrdinal("RequestCreatedOn"))),
                                    TeamShare = string.Empty,
                                    TotalSalesTarget = getTotalSalesTarget(projectId),
                                    DurationPassed = getDurationPassed(reader.TryGetValue<DateTime>("RequestCreatedOn")),
                                    SalesAchieved = reader.TryGetValue<decimal>("SalesAchieved"),
                                    Comments = new List<CommentList>()
                                };
                                singleTeamdata.SalesAchievedString = singleTeamdata.SalesAchieved.ToString("N0");
                                singleTeamdata.TotalSalesTargetString = singleTeamdata.TotalSalesTarget.ToString("N0");
                                singleTeamdata.FormattedCreatedOn = DateHelper.FormatDate(singleTeamdata.CreatedOn);
                                singleTeamdata.HonorariumString = singleTeamdata.Honorarium.ToString("N0");
                                underperformind_data.Add(singleTeamdata);
                            }

                            int commentId = reader.TryGetValue<int>("Id");
                            var comment = singleTeamdata.Comments.FirstOrDefault(c => c.Id == commentId);
                            if (comment == null)
                            {
                                var attachment = reader.TryGetValue<string>("Attachment");
                                comment = new CommentList
                                {
                                    Id = commentId,
                                    Comment = reader.TryGetValue<string>("Comment"),
                                    AddedBy = reader.TryGetValue<string>("Name"),
                                    AddedOn = reader.TryGetValue<DateTime>("AddedOn"),
                                    EmployeeId = reader.TryGetValue<int>("AddedBy"),
                                    //Attachment = FileHelper.ImageToBase64ForApp(attachment),
                                    Attachment = reader.TryGetValue<string>("Attachment"),
                                    Replies = new List<ReplyList>()
                                };

                                if (comment.Attachment == null)
                                {
                                    comment.ImageUrl = string.Empty;
                                }
                                else
                                {
                                    comment.ImageUrl = comment.Attachment;
                                    if (!string.IsNullOrEmpty(comment.ImageUrl))
                                    {
                                        if (comment.ImageUrl.Contains("wwwroot"))   
                                        {
                                            int index = comment.ImageUrl.IndexOf("wwwroot") + "wwwroot".Length;
                                            comment.ImageUrl = comment.ImageUrl.Substring(index);
                                        }
                                        else if (comment.ImageUrl.Length > 2 && comment.ImageUrl[1] == ':')
                                        {
                                            comment.ImageUrl = comment.ImageUrl.Substring(2);
                                        }
                                        comment.ImageUrl = comment.ImageUrl.Replace("\\", "/");
                                    }
                                    comment.ImageUrl = baseUrl + comment.ImageUrl;
                                }

                                // Handle nullable AddedOn date
                                if (reader["AddedOn"] != DBNull.Value)
                                {
                                    comment.AddedOn = reader.GetDateTime(reader.GetOrdinal("AddedOn"));
                                    comment.FormattedAddedOn = DateHelper.FormatDate(comment.AddedOn);
                                }

                                singleTeamdata.Comments.Add(comment);
                            }

                            int replyCommentId = reader.TryGetValue<int>("ReplyCommentId");
                            if (replyCommentId > 0 && !comment.Replies.Any(r => r.Id == replyCommentId))
                            {
                                var reply = new ReplyList
                                {
                                    Id = replyCommentId,
                                    Comment = reader.TryGetValue<string>("ReplyComment"),
                                    AddedBy = reader.TryGetValue<string>("ReplyAddedByName"),
                                    EmployeeId = reader.TryGetValue<int>("ReplyCommentEmpId")
                                };

                                // Handle nullable ReplyAddedOn date
                                if (reader["ReplyAddedOn"] != DBNull.Value)
                                {
                                    reply.AddedOn = reader.GetDateTime(reader.GetOrdinal("ReplyAddedOn"));
                                    reply.FormattedAddedOn = DateHelper.FormatDate(reply.AddedOn);
                                }

                                comment.Replies.Add(reply);
                            }
                        }
                    }
                }
            }
            foreach (var das in underperformind_data)
            {
                das.TeamwiseHonorarium = TeamSharePercentage(das.CustomerCode);
            }
            return underperformind_data.OrderByDescending(x => x.ProjectID).ToList(); ;
        }

        public List<TeamwiseHonorarium> TeamSharePercentage(string CustomerCode) {

            try
            {
                string connectionString = _configuration.GetConnectionString("ConnectionString");
                List<TeamwiseHonorarium> team = new List<TeamwiseHonorarium>();

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "DD_SP_DoctorwiseAnalysisReport_DoctorDASTeamHonorarium";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@DoctorCode", CustomerCode);
                    cmd.Parameters.AddWithValue("@DASCompletionStatus", (int)enDASStatus_Reports.All);

                    cmd.ExecuteNonQuery();

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        TeamwiseHonorarium model = new TeamwiseHonorarium();
                        model.Team = reader["TeamName"].ToString();
                        model.Amount = reader["TotalHonorarium"] != DBNull.Value ? (decimal)reader["TotalHonorarium"] : 0;
                        model.PlannedPercentage = reader["HonorariumPercentage"] != DBNull.Value ? (decimal)reader["HonorariumPercentage"] : 0;
                        team.Add(model);
                    }

                    reader.Close();

                }
                return team;

            }
            catch (Exception)
            {

                return null;
            }

          
        }
        public Get_insert_Underperforming InsertComment(InsertComment request, int empId, string userRole)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            Get_insert_Underperforming response = new Get_insert_Underperforming();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        string insertQuery = "DD_SP_InsertUnderperformingComment";
                        using (SqlCommand cmd = new SqlCommand(insertQuery, con, transaction))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue("@Comment", request.Comment);
                            cmd.Parameters.AddWithValue("@AddedBy", empId);
                            cmd.Parameters.AddWithValue("@UserRole", userRole);
                            cmd.Parameters.AddWithValue("@ProjectId", request.ProjectId);
                            cmd.Parameters.AddWithValue("@EntryDate", DateTime.Now.ToLocalTime());

                            cmd.ExecuteNonQuery();
                        }
                        string selectQuery = @"
                                            SELECT TOP 1 cm.ProjectId , cm.Comment , cm.UserRole, cm.AddedOn, cm.Attachment, emp.Name
                                            FROM DAS_DD_InsertUnderperformingComment cm 
                                            JOIN vEmployeeAll emp ON cm.AddedBy = emp.EmpId
                                            WHERE cm.AddedBy = @AddedBy AND cm.ProjectId = @ProjectId
                                            ORDER BY cm.AddedOn DESC";

                        using (SqlCommand selectCmd = new SqlCommand(selectQuery, con, transaction))
                        {
                            selectCmd.Parameters.AddWithValue("@AddedBy", empId);
                            selectCmd.Parameters.AddWithValue("@ProjectId", request.ProjectId);

                            using (SqlDataReader reader = selectCmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    response = new Get_insert_Underperforming
                                    {
                                        ProjectId = reader.TryGetValue<int>("ProjectId"),
                                        UserRole = reader.TryGetValue<string>("UserRole"),
                                        AddedBy = reader.TryGetValue<string>("Name"),
                                        AddedOn = reader.TryGetValue<DateTime>("AddedOn"),
                                        Comment = reader.TryGetValue<string>("Comment")
                                    };
                                }
                            }
                            response.EmployeeId = empId;
                        }
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            return response;
        }

        public Get_insert_Underperforming InsertCommentWithAttachment(InsertComment request, int empId, string userRole)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            Get_insert_Underperforming response = new Get_insert_Underperforming();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        string insertQuery = "DD_SP_InsertUnderperformingCommentWithAttachment";
                        using (SqlCommand cmd = new SqlCommand(insertQuery, con, transaction))
                        {
                            // var file = FileHelper.SaveImage(request.Attachment);
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue("@Comment", request.Comment);
                            cmd.Parameters.AddWithValue("@AddedBy", empId);
                            cmd.Parameters.AddWithValue("@UserRole", userRole);
                            cmd.Parameters.AddWithValue("@ProjectId", request.ProjectId);
                            cmd.Parameters.AddWithValue("@attachment", request.Attachment);
                            cmd.Parameters.AddWithValue("@EntryDate", DateTime.Now.ToLocalTime());

                            cmd.ExecuteNonQuery();
                        }
                        string selectQuery = @"
                                            SELECT TOP 1 cm.ProjectId , cm.Comment , cm.UserRole, cm.AddedOn, cm.Attachment, emp.Name
                                            FROM DAS_DD_InsertUnderperformingComment cm 
                                            JOIN vEmployeeAll emp ON cm.AddedBy = emp.EmpId
                                            WHERE cm.AddedBy = @AddedBy AND cm.ProjectId = @ProjectId
                                            ORDER BY cm.AddedOn DESC";

                        using (SqlCommand selectCmd = new SqlCommand(selectQuery, con, transaction))
                        {
                            selectCmd.Parameters.AddWithValue("@AddedBy", empId);
                            selectCmd.Parameters.AddWithValue("@ProjectId", request.ProjectId);

                            using (SqlDataReader reader = selectCmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    response = new Get_insert_Underperforming
                                    {
                                        ProjectId = reader.TryGetValue<int>("ProjectId"),
                                        UserRole = reader.TryGetValue<string>("UserRole"),
                                        AddedBy = reader.TryGetValue<string>("Name"),
                                        AddedOn = reader.TryGetValue<DateTime>("AddedOn"),
                                        Comment = reader.TryGetValue<string>("Comment"),
                                        Attachment = reader.TryGetValue<string>("attachment"),

                                    };
                                }
                            }
                            response.Attachment = FileHelper.ImageToBase64ForApp(response.Attachment);
                            response.EmployeeId = empId;
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            return response;
        }


        public UpdateComment UpdateComment(int Id, string comment, string role, int empId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            UpdateComment request = new UpdateComment();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string insertQuery = "DD_SP_UpdateUnderperformingComment";
                SqlCommand cmd = new SqlCommand(insertQuery, con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Comment", comment);
                cmd.Parameters.AddWithValue("@AddedBy", empId);
                cmd.Parameters.AddWithValue("@UserRole", role);
                cmd.Parameters.AddWithValue("@Id", Id);
                cmd.Parameters.AddWithValue("@EntryDate", DateTime.Now.ToLocalTime());

                cmd.ExecuteNonQuery();
                request.Id = Id;
                request.Comment = comment;
            }
            return request;
        }

        public int DeleteComment(int? Id)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            int IsDeleted = 0;
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string _sp = "DELETE FROM DAS_DD_InsertUnderperformingComment WHERE Id = @Id";
                NpgsqlCommand cmd = new NpgsqlCommand(_sp, con);
                con.Open();
                cmd.Parameters.AddWithValue("@Id", Id);

                IsDeleted = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return IsDeleted;
        }

        public decimal getTotalSalesTarget(int projectId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string query = "DD_SP_GetTotalSalesTarget";
            decimal totalSalesTarget = 0;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                cmd.Parameters.AddWithValue("@ProjectId", projectId);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    totalSalesTarget = reader.TryGetValue<decimal>("TotalSalesTarget");
                }
            }
            return totalSalesTarget;
        }

        public string getDurationPassed(DateTime createdDate)
        {
            DateTime currentDate = DateTime.Now;
            TimeSpan duration = currentDate - createdDate;
            int totalDaysInYear = 365;
            decimal durationPercentage = (decimal)duration.TotalDays / totalDaysInYear * 100;

            string formattedPercentage = $"{durationPercentage:F0} %";

            return formattedPercentage;
        }

        public InsertCommentReply InsertCommentReply(InsertCommentReply request, int empId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string insertQuery = "DD_SP_InsertReplyComment";
                using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Comment", request.Comment);
                    cmd.Parameters.AddWithValue("@AddedBy", empId);
                    cmd.Parameters.AddWithValue("@Id", request.Id);
                    cmd.Parameters.AddWithValue("@EntryDate", DateTime.Now.ToLocalTime());

                    cmd.ExecuteNonQuery();
                }
            }
            return request;
        }
        public List<int> GetEmployeeIdsByTeam(int teamId)
        {
            List<int> empIds = new List<int>();

            try
            {
                string connectionString = _configuration.GetConnectionString("connectionString").ToString();
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("GetEmployeesByPolicy_ForUndrperforming", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@TeamId", teamId);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                if (int.TryParse(reader["EmpId"].ToString(), out int empId))
                                {
                                    empIds.Add(empId);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            return empIds;
        }
    }

    public class Get_insert_Underperforming
    {
        public int ProjectId { get; set; }
        public string Comment { get; set; }
        public DateTime AddedOn { get; set; }
        public string AddedBy { get; set; }
        public string UserRole { get; set; }
        public string Attachment { get; set; }
        public int EmployeeId { get; set; }
    }

    public class RoleData
    {
        public string Role { get; set; }
        public int Date1 { get; set; }
        public int Date2 { get; set; }
    }

    public class UNDERPERFORMING_DAS_SINGLE
    {
        public int ProjectID { get; set; }
        public string ProjectName { get; set; }
        public int TeamId { get; set; }
        public string TeamName { get; set; }
        public int TerritoryId { get; set; }
        public string TerritoryName { get; set; }
        public string CurrentSPO { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string Speciality { get; set; }
        public string City { get; set; }
        public decimal Honorarium { get; set; }
        public string HonorariumString { get; set; }
        public string AcademicService { get; set; }
        public DateTime CreatedOn { get; set; }
        public decimal TotalSalesTarget { get; set; }
        public string TotalSalesTargetString { get; set; }
        public string DurationPassed { get; set; }
        public decimal SalesAchieved { get; set; }
        public string SalesAchievedString { get; set; }
        public string TeamShare { get; set; }
        public List<CommentList> Comments { get; set; } = new List<CommentList>();
        public string FormattedCreatedOn { get; set; }
    }
    public class UNDERPERFORMING_DAS_Multiple
    {
        public int ProjectID { get; set; }
        public string ProjectName { get; set; }
        public string TeamId { get; set; }
        public string TeamName { get; set; }
        public int TerritoryId { get; set; }
        public string TerritoryName { get; set; }
        public string CurrentSPO { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string Speciality { get; set; }
        public string City { get; set; }
        public decimal Honorarium { get; set; }
        public string HonorariumString { get; set; }
        public string AcademicService { get; set; }
        public DateTime CreatedOn { get; set; }
        public decimal TotalSalesTarget { get; set; }
        public string TotalSalesTargetString { get; set; }
        public string DurationPassed { get; set; }
        public decimal SalesAchieved { get; set; }
        public string SalesAchievedString { get; set; }
        public string TeamShare { get; set; }
        public List<CommentList> Comments { get; set; } = new List<CommentList>();
        public string FormattedCreatedOn { get; set; }
        public List<TeamwiseHonorarium>? TeamwiseHonorarium { get; set; } = null;

    }
    public class TeamwiseHonorarium
    {
        public string Team { get; set; }
        public decimal Amount { get; set; }
        public decimal PlannedPercentage { get; set; }
    }
    public class CommentList
    {
        public int Id { get; set; }
        public string Comment { get; set; }
        public string AddedBy { get; set; }
        public DateTime AddedOn { get; set; }
        public int EmployeeId { get; set; }
        public string Attachment { get; set; }
        public string ImageUrl { get; set; }
        public List<ReplyList> Replies { get; set; } = new List<ReplyList>();
        public string FormattedAddedOn { get; set; }

    }
    public class ReplyList
    {
        public int Id { get; set; }
        public string Comment { get; set; }
        public string AddedBy { get; set; }
        public DateTime AddedOn { get; set; }
        public int EmployeeId { get; set; }
        public string FormattedAddedOn { get; set; }
    }

    public class InsertComment
    {
        public int ProjectId { get; set; }
        public string Comment { get; set; }
        public DateTime AddedOn { get; set; }
        public string AddedBy { get; set; }
        public string UserRole { get; set; }
        public string Attachment { get; set; }

    }
    public class UpdateComment
    {
        public int Id { get; set; }
        public string Comment { get; set; }
    }

    public class InsertCommentReply
    {
        public int Id { get; set; }
        public string Comment { get; set; }
        public DateTime AddedOn { get; set; }
        public string AddedBy { get; set; }
        public string UserRole { get; set; }
    }

}
