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
                            string roleJson = reader.IsDBNull(reader.GetOrdinal("Settings")) ? string.Empty : reader.GetString(reader.GetOrdinal("Settings"));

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
            List<UNDERPERFORMING_DAS_SINGLE> underperforming_data = new List<UNDERPERFORMING_DAS_SINGLE>();
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string query = "CALL DD_SP_GETSINGLEUNDERPERFORMING(:listType, :teamId, :createdBy)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    con.Open();
                    cmd.Parameters.AddWithValue("listType", (int)listType);
                    cmd.Parameters.AddWithValue("teamId", teamId == 0 ? DBNull.Value : (object)teamId);
                    cmd.Parameters.AddWithValue("createdBy", createdBy == 0 ? DBNull.Value : (object)createdBy);
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int projectId = reader.IsDBNull(reader.GetOrdinal("ProjectId")) ? 0 : reader.GetInt32(reader.GetOrdinal("ProjectId"));
                            var data = underperforming_data.FirstOrDefault(p => p.ProjectID == projectId);
                            if (data == null)
                            {
                                data = new UNDERPERFORMING_DAS_SINGLE
                                {
                                    ProjectID = projectId,
                                    ProjectName = reader.IsDBNull(reader.GetOrdinal("ProjectName")) ? string.Empty : reader.GetString(reader.GetOrdinal("ProjectName")),
                                    TeamId = reader.IsDBNull(reader.GetOrdinal("TeamId")) ? 0 : reader.GetInt32(reader.GetOrdinal("TeamId")),
                                    TeamName = reader.IsDBNull(reader.GetOrdinal("TeamName")) ? string.Empty : reader.GetString(reader.GetOrdinal("TeamName")),
                                    TerritoryId = reader.IsDBNull(reader.GetOrdinal("TerritoryId")) ? 0 : reader.GetInt32(reader.GetOrdinal("TerritoryId")),
                                    TerritoryName = reader.IsDBNull(reader.GetOrdinal("TerritoryName")) ? string.Empty : reader.GetString(reader.GetOrdinal("TerritoryName")),
                                    CurrentSPO = reader.IsDBNull(reader.GetOrdinal("SPO_Name")) ? string.Empty : reader.GetString(reader.GetOrdinal("SPO_Name")),
                                    CustomerCode = reader.IsDBNull(reader.GetOrdinal("CustomerCode")) ? string.Empty : reader.GetString(reader.GetOrdinal("CustomerCode")),
                                    CustomerName = reader.IsDBNull(reader.GetOrdinal("CustomerName")) ? string.Empty : reader.GetString(reader.GetOrdinal("CustomerName")),
                                    Speciality = reader.IsDBNull(reader.GetOrdinal("CustomerSpeciality")) ? string.Empty : reader.GetString(reader.GetOrdinal("CustomerSpeciality")),
                                    City = reader.IsDBNull(reader.GetOrdinal("CustomerCity")) ? string.Empty : reader.GetString(reader.GetOrdinal("CustomerCity")),
                                    Honorarium = reader.IsDBNull(reader.GetOrdinal("Honorarium")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Honorarium")),
                                    AcademicService = reader.IsDBNull(reader.GetOrdinal("AcademicSpeciality")) ? string.Empty : reader.GetString(reader.GetOrdinal("AcademicSpeciality")),
                                    CreatedOn = reader.IsDBNull(reader.GetOrdinal("RequestCreatedOn")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("RequestCreatedOn")),
                                    TotalSalesTarget = getTotalSalesTarget(projectId),
                                    DurationPassed = getDurationPassed(reader.IsDBNull(reader.GetOrdinal("RequestCreatedOn")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("RequestCreatedOn"))),
                                    SalesAchieved = reader.IsDBNull(reader.GetOrdinal("SalesAchieved")) ? 0 : reader.GetDecimal(reader.GetOrdinal("SalesAchieved")),
                                    Comments = new List<CommentList>()
                                };
                                data.TotalSalesTargetString = data.TotalSalesTarget.ToString("N0");
                                data.SalesAchievedString = data.SalesAchieved.ToString("N0");
                                data.FormattedCreatedOn = DateHelper.FormatDate(data.CreatedOn);
                                data.HonorariumString = data.Honorarium.ToString("N0");
                                underperforming_data.Add(data);
                            }

                            int commentId = reader.IsDBNull(reader.GetOrdinal("Id")) ? 0 : reader.GetInt32(reader.GetOrdinal("Id"));
                            var comment = data.Comments.FirstOrDefault(c => c.Id == commentId);
                            if (comment == null)
                            {
                                var attachment = reader.IsDBNull(reader.GetOrdinal("Attachment")) ? string.Empty : reader.GetString(reader.GetOrdinal("Attachment"));
                                comment = new CommentList
                                {
                                    Id = commentId,
                                    Comment = reader.IsDBNull(reader.GetOrdinal("Comment")) ? string.Empty : reader.GetString(reader.GetOrdinal("Comment")),
                                    AddedBy = reader.IsDBNull(reader.GetOrdinal("Name")) ? string.Empty : reader.GetString(reader.GetOrdinal("Name")),
                                    EmployeeId = reader.IsDBNull(reader.GetOrdinal("AddedBy")) ? 0 : reader.GetInt32(reader.GetOrdinal("AddedBy")),
                                    Attachment = attachment,
                                    Replies = new List<ReplyList>()
                                };

                                if (string.IsNullOrEmpty(attachment))
                                {
                                    comment.ImageUrl = string.Empty;
                                }
                                else
                                {
                                    comment.ImageUrl = attachment;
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

                                if (!reader.IsDBNull(reader.GetOrdinal("AddedOn")))
                                {
                                    comment.AddedOn = reader.GetDateTime(reader.GetOrdinal("AddedOn"));
                                    comment.FormattedAddedOn = DateHelper.FormatDate(comment.AddedOn);
                                }

                                data.Comments.Add(comment);
                            }

                            int replyCommentId = reader.IsDBNull(reader.GetOrdinal("ReplyId")) ? 0 : reader.GetInt32(reader.GetOrdinal("ReplyId"));
                            if (replyCommentId > 0 && !comment.Replies.Any(r => r.Id == replyCommentId))
                            {
                                var reply = new ReplyList
                                {
                                    Id = replyCommentId,
                                    Comment = reader.IsDBNull(reader.GetOrdinal("ReplyComment")) ? string.Empty : reader.GetString(reader.GetOrdinal("ReplyComment")),
                                    AddedBy = reader.IsDBNull(reader.GetOrdinal("ReplyAddedBy")) ? string.Empty : reader.GetString(reader.GetOrdinal("ReplyAddedBy")),
                                    EmployeeId = reader.IsDBNull(reader.GetOrdinal("ReplyAddedby")) ? 0 : reader.GetInt32(reader.GetOrdinal("ReplyAddedby"))
                                };

                                if (!reader.IsDBNull(reader.GetOrdinal("ReplyAddedOn")))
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
            return underperforming_data.OrderByDescending(x => x.ProjectID).ToList();
        }

        public List<UNDERPERFORMING_DAS_Multiple> GetMultipleUnderperformingDAS(enRequestForType listType, int teamId = 0, int createdBy = 0)
        {
            string connectionString = _configuration.GetConnectionString("connectionString");
            List<UNDERPERFORMING_DAS_Multiple> underperforming_data = new List<UNDERPERFORMING_DAS_Multiple>();
            string baseUrl = _configuration["CorsSettings:BaseUrl"];
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                string query = "CALL DD_SP_GETMULTIUNDERPERFORMING(:listType, :teamId, :createdBy)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    con.Open();
                    cmd.Parameters.AddWithValue("listType", (int)listType);
                    cmd.Parameters.AddWithValue("teamId", teamId == 0 ? DBNull.Value : (object)teamId);
                    cmd.Parameters.AddWithValue("createdBy", createdBy == 0 ? DBNull.Value : (object)createdBy);
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int projectId = reader.IsDBNull(reader.GetOrdinal("ProjectId")) ? 0 : reader.GetInt32(reader.GetOrdinal("ProjectId"));
                            var singleTeamdata = underperforming_data.FirstOrDefault(p => p.ProjectID == projectId);

                            if (singleTeamdata == null)
                            {
                                singleTeamdata = new UNDERPERFORMING_DAS_Multiple
                                {
                                    ProjectID = projectId,
                                    ProjectName = reader.IsDBNull(reader.GetOrdinal("ProjectName")) ? string.Empty : reader.GetString(reader.GetOrdinal("ProjectName")),
                                    TeamId = reader.IsDBNull(reader.GetOrdinal("TeamIds")) ? string.Empty : reader.GetString(reader.GetOrdinal("TeamIds")),
                                    TeamName = reader.IsDBNull(reader.GetOrdinal("TeamNames")) ? string.Empty : reader.GetString(reader.GetOrdinal("TeamNames")),
                                    TerritoryId = reader.IsDBNull(reader.GetOrdinal("TerritoryId")) ? 0 : reader.GetInt32(reader.GetOrdinal("TerritoryId")),
                                    TerritoryName = reader.IsDBNull(reader.GetOrdinal("TerritoryName")) ? string.Empty : reader.GetString(reader.GetOrdinal("TerritoryName")),
                                    CurrentSPO = reader.IsDBNull(reader.GetOrdinal("SPO_Name")) ? string.Empty : reader.GetString(reader.GetOrdinal("SPO_Name")),
                                    CustomerCode = reader.IsDBNull(reader.GetOrdinal("CustomerCode")) ? string.Empty : reader.GetString(reader.GetOrdinal("CustomerCode")),
                                    CustomerName = reader.IsDBNull(reader.GetOrdinal("CustomerName")) ? string.Empty : reader.GetString(reader.GetOrdinal("CustomerName")),
                                    Speciality = reader.IsDBNull(reader.GetOrdinal("CustomerSpeciality")) ? string.Empty : reader.GetString(reader.GetOrdinal("CustomerSpeciality")),
                                    City = reader.IsDBNull(reader.GetOrdinal("CustomerCity")) ? string.Empty : reader.GetString(reader.GetOrdinal("CustomerCity")),
                                    Honorarium = reader.IsDBNull(reader.GetOrdinal("Honorarium")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Honorarium")),
                                    AcademicService = reader.IsDBNull(reader.GetOrdinal("AcademicSpeciality")) ? string.Empty : reader.GetString(reader.GetOrdinal("AcademicSpeciality")),
                                    CreatedOn = reader.IsDBNull(reader.GetOrdinal("RequestCreatedOn")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("RequestCreatedOn")),
                                    TeamShare = string.Empty,
                                    TotalSalesTarget = getTotalSalesTarget(projectId),
                                    DurationPassed = getDurationPassed(reader.IsDBNull(reader.GetOrdinal("RequestCreatedOn")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("RequestCreatedOn"))),
                                    SalesAchieved = reader.IsDBNull(reader.GetOrdinal("SalesAchieved")) ? 0 : reader.GetDecimal(reader.GetOrdinal("SalesAchieved")),
                                    Comments = new List<CommentList>()
                                };
                                singleTeamdata.SalesAchievedString = singleTeamdata.SalesAchieved.ToString("N0");
                                singleTeamdata.TotalSalesTargetString = singleTeamdata.TotalSalesTarget.ToString("N0");
                                singleTeamdata.FormattedCreatedOn = DateHelper.FormatDate(singleTeamdata.CreatedOn);
                                singleTeamdata.HonorariumString = singleTeamdata.Honorarium.ToString("N0");
                                underperforming_data.Add(singleTeamdata);
                            }

                            int commentId = reader.IsDBNull(reader.GetOrdinal("Id")) ? 0 : reader.GetInt32(reader.GetOrdinal("Id"));
                            var comment = singleTeamdata.Comments.FirstOrDefault(c => c.Id == commentId);
                            if (comment == null)
                            {
                                var attachment = reader.IsDBNull(reader.GetOrdinal("Attachment")) ? string.Empty : reader.GetString(reader.GetOrdinal("Attachment"));
                                comment = new CommentList
                                {
                                    Id = commentId,
                                    Comment = reader.IsDBNull(reader.GetOrdinal("Comment")) ? string.Empty : reader.GetString(reader.GetOrdinal("Comment")),
                                    AddedBy = reader.IsDBNull(reader.GetOrdinal("Name")) ? string.Empty : reader.GetString(reader.GetOrdinal("Name")),
                                    AddedOn = reader.IsDBNull(reader.GetOrdinal("AddedOn")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("AddedOn")),
                                    EmployeeId = reader.IsDBNull(reader.GetOrdinal("AddedBy")) ? 0 : reader.GetInt32(reader.GetOrdinal("AddedBy")),
                                    Attachment = attachment,
                                    Replies = new List<ReplyList>()
                                };

                                if (string.IsNullOrEmpty(attachment))
                                {
                                    comment.ImageUrl = string.Empty;
                                }
                                else
                                {
                                    comment.ImageUrl = attachment;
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

                                singleTeamdata.Comments.Add(comment);
                            }

                            int replyCommentId = reader.IsDBNull(reader.GetOrdinal("ReplyCommentId")) ? 0 : reader.GetInt32(reader.GetOrdinal("ReplyCommentId"));
                            if (replyCommentId > 0 && !comment.Replies.Any(r => r.Id == replyCommentId))
                            {
                                var reply = new ReplyList
                                {
                                    Id = replyCommentId,
                                    Comment = reader.IsDBNull(reader.GetOrdinal("ReplyComment")) ? string.Empty : reader.GetString(reader.GetOrdinal("ReplyComment")),
                                    AddedBy = reader.IsDBNull(reader.GetOrdinal("ReplyAddedByName")) ? string.Empty : reader.GetString(reader.GetOrdinal("ReplyAddedByName")),
                                    EmployeeId = reader.IsDBNull(reader.GetOrdinal("ReplyCommentEmpId")) ? 0 : reader.GetInt32(reader.GetOrdinal("ReplyCommentEmpId"))
                                };

                                if (!reader.IsDBNull(reader.GetOrdinal("ReplyAddedOn")))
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
            foreach (var das in underperforming_data)
            {
                das.TeamwiseHonorarium = TeamSharePercentage(das.CustomerCode);
            }
            return underperforming_data.OrderByDescending(x => x.ProjectID).ToList(); ;
        }

        public List<TeamwiseHonorarium> TeamSharePercentage(string CustomerCode)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("ConnectionString");
                List<TeamwiseHonorarium> team = new List<TeamwiseHonorarium>();

                using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                {
                    con.Open();
                    string query = "CALL DD_SP_DoctorwiseAnalysisReport_DoctorDASTeamHonorarium(:DoctorCode, :DASCompletionStatus)";
                    NpgsqlCommand cmd = new NpgsqlCommand(query, con);
                    cmd.Parameters.AddWithValue("DoctorCode", CustomerCode);
                    cmd.Parameters.AddWithValue("DASCompletionStatus", (int)enDASStatus_Reports.All);
                    cmd.ExecuteNonQuery();

                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            TeamwiseHonorarium model = new TeamwiseHonorarium();
                            model.Team = reader.IsDBNull(reader.GetOrdinal("TeamName")) ? string.Empty : reader.GetString(reader.GetOrdinal("TeamName"));
                            model.Amount = reader.IsDBNull(reader.GetOrdinal("TotalHonorarium")) ? 0 : reader.GetDecimal(reader.GetOrdinal("TotalHonorarium"));
                            model.PlannedPercentage = reader.IsDBNull(reader.GetOrdinal("HonorariumPercentage")) ? 0 : reader.GetDecimal(reader.GetOrdinal("HonorariumPercentage"));
                            team.Add(model);
                        }
                    }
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
            string connectionString = _configuration.GetConnectionString("connectionString");
            Get_insert_Underperforming response = new Get_insert_Underperforming();

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                con.Open();
                using (NpgsqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        string insertQuery = "CALL DD_SP_InsertUnderperformingComment(:Comment, :AddedBy, :UserRole, :ProjectId, :EntryDate)";
                        using (NpgsqlCommand cmd = new NpgsqlCommand(insertQuery, con, transaction))
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.Parameters.AddWithValue("Comment", request.Comment ?? string.Empty);
                            cmd.Parameters.AddWithValue("AddedBy", empId);
                            cmd.Parameters.AddWithValue("UserRole", userRole);
                            cmd.Parameters.AddWithValue("ProjectId", request.ProjectId);
                            cmd.Parameters.AddWithValue("EntryDate", DateTime.Now.ToLocalTime());

                            cmd.ExecuteNonQuery();
                        }

                        string selectQuery = @"
                    SELECT cm.ProjectId, cm.Comment, cm.UserRole, cm.AddedOn, cm.Attachment, emp.Name
                    FROM DAS_DD_InsertUnderperformingComment cm
                    JOIN vEmployeeAll emp ON cm.AddedBy = emp.EmpId
                    WHERE cm.AddedBy = :AddedBy AND cm.ProjectId = :ProjectId
                    ORDER BY cm.AddedOn DESC
                    LIMIT 1";

                        using (NpgsqlCommand selectCmd = new NpgsqlCommand(selectQuery, con, transaction))
                        {
                            selectCmd.Parameters.AddWithValue("AddedBy", empId);
                            selectCmd.Parameters.AddWithValue("ProjectId", request.ProjectId);

                            using (NpgsqlDataReader reader = selectCmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    response = new Get_insert_Underperforming
                                    {
                                        ProjectId = reader.IsDBNull(reader.GetOrdinal("ProjectId")) ? 0 : reader.GetInt32(reader.GetOrdinal("ProjectId")),
                                        UserRole = reader.IsDBNull(reader.GetOrdinal("UserRole")) ? string.Empty : reader.GetString(reader.GetOrdinal("UserRole")),
                                        AddedBy = reader.IsDBNull(reader.GetOrdinal("Name")) ? string.Empty : reader.GetString(reader.GetOrdinal("Name")),
                                        AddedOn = reader.IsDBNull(reader.GetOrdinal("AddedOn")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("AddedOn")),
                                        Comment = reader.IsDBNull(reader.GetOrdinal("Comment")) ? string.Empty : reader.GetString(reader.GetOrdinal("Comment"))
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
                        throw new Exception("Error while inserting comment", ex);
                    }
                }
            }
            return response;
        }

        public Get_insert_Underperforming InsertCommentWithAttachment(InsertComment request, int empId, string userRole)
        {
            string connectionString = _configuration.GetConnectionString("connectionString");
            Get_insert_Underperforming response = new Get_insert_Underperforming();

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                con.Open();
                using (NpgsqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        string insertQuery = "CALL DD_SP_InsertUnderperformingCommentWithAttachment(:Comment, :AddedBy, :UserRole, :ProjectId, :Attachment, :EntryDate)";
                        using (NpgsqlCommand cmd = new NpgsqlCommand(insertQuery, con, transaction))
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.Parameters.AddWithValue("Comment", request.Comment ?? string.Empty);
                            cmd.Parameters.AddWithValue("AddedBy", empId);
                            cmd.Parameters.AddWithValue("UserRole", userRole);
                            cmd.Parameters.AddWithValue("ProjectId", request.ProjectId);
                            cmd.Parameters.AddWithValue("Attachment", request.Attachment ?? string.Empty);
                            cmd.Parameters.AddWithValue("EntryDate", DateTime.Now.ToLocalTime());

                            cmd.ExecuteNonQuery();
                        }

                        string selectQuery = @"
                    SELECT cm.ProjectId, cm.Comment, cm.UserRole, cm.AddedOn, cm.Attachment, emp.Name
                    FROM DAS_DD_InsertUnderperformingComment cm
                    JOIN vEmployeeAll emp ON cm.AddedBy = emp.EmpId
                    WHERE cm.AddedBy = :AddedBy AND cm.ProjectId = :ProjectId
                    ORDER BY cm.AddedOn DESC
                    LIMIT 1";

                        using (NpgsqlCommand selectCmd = new NpgsqlCommand(selectQuery, con, transaction))
                        {
                            selectCmd.Parameters.AddWithValue("AddedBy", empId);
                            selectCmd.Parameters.AddWithValue("ProjectId", request.ProjectId);

                            using (NpgsqlDataReader reader = selectCmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    response = new Get_insert_Underperforming
                                    {
                                        ProjectId = reader.IsDBNull(reader.GetOrdinal("ProjectId")) ? 0 : reader.GetInt32(reader.GetOrdinal("ProjectId")),
                                        UserRole = reader.IsDBNull(reader.GetOrdinal("UserRole")) ? string.Empty : reader.GetString(reader.GetOrdinal("UserRole")),
                                        AddedBy = reader.IsDBNull(reader.GetOrdinal("Name")) ? string.Empty : reader.GetString(reader.GetOrdinal("Name")),
                                        AddedOn = reader.IsDBNull(reader.GetOrdinal("AddedOn")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("AddedOn")),
                                        Comment = reader.IsDBNull(reader.GetOrdinal("Comment")) ? string.Empty : reader.GetString(reader.GetOrdinal("Comment")),
                                        Attachment = reader.IsDBNull(reader.GetOrdinal("Attachment")) ? string.Empty : reader.GetString(reader.GetOrdinal("Attachment"))
                                    };
                                }
                            }

                            if (!string.IsNullOrEmpty(response.Attachment))
                            {
                                response.Attachment = FileHelper.ImageToBase64ForApp(response.Attachment);
                            }

                            response.EmployeeId = empId;
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("Error while inserting comment with attachment", ex);
                    }
                }
            }
            return response;
        }

        public UpdateComment UpdateComment(int Id, string comment, string role, int empId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString");
            UpdateComment request = new UpdateComment();

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                con.Open();
                string updateQuery = "CALL DD_SP_UpdateUnderperformingComment(:Comment, :AddedBy, :UserRole, :Id, :EntryDate)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(updateQuery, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("Comment", comment ?? string.Empty);
                    cmd.Parameters.AddWithValue("AddedBy", empId);
                    cmd.Parameters.AddWithValue("UserRole", role);
                    cmd.Parameters.AddWithValue("Id", Id);
                    cmd.Parameters.AddWithValue("EntryDate", DateTime.Now.ToLocalTime());

                    cmd.ExecuteNonQuery();
                }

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
            string connectionString = _configuration.GetConnectionString("connectionString");
            string query = "CALL DD_SP_GetTotalSalesTarget(:ProjectId)";
            decimal totalSalesTarget = 0;

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                NpgsqlCommand cmd = new NpgsqlCommand(query, con);
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("ProjectId", projectId);
                con.Open();
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        totalSalesTarget = reader.IsDBNull(reader.GetOrdinal("TotalSalesTarget")) ? 0 : reader.GetDecimal(reader.GetOrdinal("TotalSalesTarget"));
                    }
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
            string connectionString = _configuration.GetConnectionString("connectionString");
            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                con.Open();
                string insertQuery = "CALL DD_SP_InsertReplyComment(:Comment, :AddedBy, :Id, :EntryDate)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(insertQuery, con))
                {
                    cmd.CommandType = CommandType.Text;

                    cmd.Parameters.AddWithValue("Comment", request.Comment);
                    cmd.Parameters.AddWithValue("AddedBy", empId);
                    cmd.Parameters.AddWithValue("Id", request.Id);
                    cmd.Parameters.AddWithValue("EntryDate", DateTime.Now.ToLocalTime());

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
                string connectionString = _configuration.GetConnectionString("connectionString");
                using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();

                    using (NpgsqlCommand command = new NpgsqlCommand("CALL GetEmployeesByPolicy_ForUndrperforming(:TeamId)", connection))
                    {
                        command.CommandType = CommandType.Text;
                        command.Parameters.AddWithValue("TeamId", teamId);
                        using (NpgsqlDataReader reader = command.ExecuteReader())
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
