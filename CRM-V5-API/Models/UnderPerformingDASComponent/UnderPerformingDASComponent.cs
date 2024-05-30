using CRM_V5_API.Helper;
using CRM_V5_API.Models.Product;
using CRM_V5_API.Models.Project;
using Microsoft.Extensions.Azure;
using Org.BouncyCastle.Bcpg.OpenPgp;
using Pipelines.Sockets.Unofficial.Arenas;
using SoftronicServices;
using System.Data;
using System.Data.SqlClient;
using System.Text.Json;
using System.Xml.Linq;

namespace CRM_V5_API.Models.UnderPerformingDASComponent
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
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = " SELECT Settings FROM DAS_DD_PoliciesDetailTAB WHERE PolicyId = @PolicyId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PolicyId", enDAS_DD_PoliciesMasterTAB.UnderperformingDASResponsibility);
                    using (SqlDataReader reader = command.ExecuteReader())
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
        private bool IsRoleMatch(string roleJson, string role)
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



        public List<UNDERPERFORMING_DAS_SINGLE> GetSingleUnderperformingDAS()
        {
            string connectionString = _configuration.GetConnectionString("connectionString");
            List<UNDERPERFORMING_DAS_SINGLE> underperformind_data = new List<UNDERPERFORMING_DAS_SINGLE>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DD_SP_GETSINGLEUNDERPERFORMING";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    cmd.CommandType = CommandType.StoredProcedure;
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
                                    SalesAchieved = 0.0M,
                                    Comments = new List<CommentList>()
                                };
                                underperformind_data.Add(data);
                            }

                            int commentId = reader.TryGetValue<int>("Id");
                            var comment = data.Comments.FirstOrDefault (c => c.Id == commentId);
                            if (comment == null)
                            {
                                comment = new CommentList
                                {
                                    Id = commentId,
                                    Comment = reader.TryGetValue<string>("Comment"),
                                    AddedBy = reader.TryGetValue<string>("Name"),
                                    AddedOn = reader.TryGetValue<DateTime>("AddedOn"),
                                    Replies = new List<ReplyList>()
                                };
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
                                    AddedOn = reader.TryGetValue<DateTime>("ReplyAddedOn")
                                };
                                comment.Replies.Add(reply);
                            }
                        }
                    }
                }
            }
            return underperformind_data;
        }

        public List<UNDERPERFORMING_DAS_SINGLE> GetMultipleUnderperformingDAS()
        {
            string connectionString = _configuration.GetConnectionString("connectionString");
            List<UNDERPERFORMING_DAS_SINGLE> underperformind_data = new List<UNDERPERFORMING_DAS_SINGLE>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DD_SP_GETMULTIUNDERPERFORMING";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int projectId = reader.TryGetValue<int>("ProjectId");
                            var singleTeamdata = underperformind_data.FirstOrDefault(p => p.ProjectID == projectId);

                            if (singleTeamdata == null)
                            {
                                singleTeamdata = new UNDERPERFORMING_DAS_SINGLE
                                {
                                    ProjectID = projectId,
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
                                    TeamShare = string.Empty,
                                    TotalSalesTarget = getTotalSalesTarget(projectId),
                                    DurationPassed = getDurationPassed(reader.TryGetValue<DateTime>("RequestCreatedOn")),
                                    SalesAchieved = 0.0M,
                                    Comments = new List<CommentList>()
                                };
                                underperformind_data.Add(singleTeamdata);
                            }

                            int commentId = reader.TryGetValue<int>("Id");
                            var comment = singleTeamdata.Comments.FirstOrDefault(c => c.Id == commentId);
                            if (comment == null)
                            {
                                comment = new CommentList
                                {
                                    Id = commentId,
                                    Comment = reader.TryGetValue<string>("Comment"),
                                    AddedBy = reader.TryGetValue<string>("Name"),
                                    AddedOn = reader.TryGetValue<DateTime>("AddedOn"),
                                    Replies = new List<ReplyList>()
                                };
                                singleTeamdata.Comments.Add(comment);
                            }

                            int replyCommentId = reader.TryGetValue<int>("ReplyCommentId");
                            if (replyCommentId > 0 && !comment.Replies.Any(r => r.Id == replyCommentId))
                            {
                                var reply = new ReplyList
                                {
                                    Id = replyCommentId,
                                    Comment = reader.TryGetValue<string>("ReplyComment"),
                                    AddedBy = reader.TryGetValue<string>("ReplyAddedBy"),
                                    AddedOn = reader.TryGetValue<DateTime>("ReplyAddedOn")
                                };
                                comment.Replies.Add(reply);
                            }
                        }
                    }
                }
            }

            return underperformind_data;
        }

        public InsertComment InsertComment(InsertComment request, int empId, string userRole)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string insertQuery = "DD_SP_InsertUnderperformingComment";
                using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Comment", request.Comment);
                    cmd.Parameters.AddWithValue("@AddedBy", empId);
                    cmd.Parameters.AddWithValue("@UserRole", userRole);
                    cmd.Parameters.AddWithValue("@ProjectId", request.ProjectId);

                    cmd.ExecuteNonQuery();
                }
            }
            return request;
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
                cmd.Parameters.AddWithValue("@AddedBy", role);
                cmd.Parameters.AddWithValue("@UserRole", empId);
                cmd.Parameters.AddWithValue("@Id", Id);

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
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string _sp = "DELETE FROM DAS_DD_InsertUnderperformingComment WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(_sp, con);
                con.Open();
                cmd.Parameters.AddWithValue("@Id", Id);

                IsDeleted = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return IsDeleted;
        }

        public decimal getTotalSalesTarget(int projectId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string query = "select SUM(Value) from  DAS_DD_ProjProduct where ProjectId = @ProjectId";
            decimal totalSalesTarget = 0;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                cmd.Parameters.AddWithValue("@ProjectId", projectId);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    totalSalesTarget = reader.TryGetValue<decimal>("Value");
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

                    cmd.ExecuteNonQuery();
                }
            }
            return request;
        }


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
        public string AcademicService { get; set; }
        public DateTime CreatedOn { get; set; }
        public decimal TotalSalesTarget { get; set; }
        public string DurationPassed { get; set; }
        public decimal SalesAchieved { get; set; }
        public string TeamShare { get; set; }
        public List<CommentList> Comments { get; set; } = new List<CommentList>();
    }

    public class CommentList
    {
        public int Id { get; set; }
        public string Comment { get; set; }
        public string AddedBy { get; set; }
        public DateTime AddedOn { get; set; }
        public List<ReplyList> Replies { get; set; } = new List<ReplyList>();

    }
    public class ReplyList
    {
        public int Id { get; set; }
        public string Comment { get; set; }
        public string AddedBy { get; set; }
        public DateTime AddedOn { get; set; }
    }

    public class InsertComment
    {
        public int ProjectId { get; set; }
        public string Comment { get; set; }
        public DateTime AddedOn { get; set; }
        public string AddedBy { get; set; }
        public string UserRole { get; set; }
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
