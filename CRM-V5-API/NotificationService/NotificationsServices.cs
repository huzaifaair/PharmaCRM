using CRM_V5_API.Helper;
using CRM_V5_API.Models;
using CRM_V5_API.Models.Policies;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using SoftronicServices;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Text.Json.Serialization;
using System.Text.Json;
using Newtonsoft.Json;
using System.Collections.Generic;
using Serilog;
using Npgsql;

namespace CRM_V5_API.NotificationService
{
    public class NotificationsServices
    {

        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);
        //static readonly DataServices dataService = new DataServices(_configuration);

        public NotificationsServices(IConfiguration configuration)
        {
            //_configuration = configuration;
            string connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
        }


        public async Task<string> SendPushNotification(NotificationServiceRequestForSingle notificationModel)
        {

            var data = JsonConvert.SerializeObject(notificationModel.RedirectionalDetails) ?? "";

            var message = new Message()
            {
                Token = notificationModel.FcmDeviceToken,
                Notification = new Notification()
                {
                    Title = notificationModel.Title,
                    Body = notificationModel.Body,
                },
                Data = new Dictionary<string, string> { { "RedirectionalDetails", data } }
            };
            try
            {
                var messaging = FirebaseMessaging.DefaultInstance;
                var result = await messaging.SendAsync(message);
                return result;
            }
            catch (FirebaseMessagingException ex)
            {
                if (ex.ErrorCode == ErrorCode.NotFound)
                {
                    Console.WriteLine("The FCM token is unregistered: " + notificationModel.FcmDeviceToken);
                    throw new Exception($"The FCM token is unregistered: {notificationModel.FcmDeviceToken}");
                }
                var errorDetails = ex.HttpResponse != null ? await ex.HttpResponse.Content.ReadAsStringAsync() : "No response details";
                throw new Exception($"Error sending push notification: {ex.Message}, Reason: {ex.ErrorCode}, Details: {errorDetails}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Unexpected error sending push notification: {ex.Message}");
            }
        }

        public async Task<string> SendPushNotificationToAll(NotificationServiceRequest notificationServiceRequest)
        {
            var messaging = FirebaseMessaging.DefaultInstance;
            var data = JsonConvert.SerializeObject(notificationServiceRequest.RedirectionalDetails) ?? "";

            var message = new Message
            {
                Token = notificationServiceRequest.FcmDeviceToken,
                Notification = new Notification
                {
                    Title = notificationServiceRequest.Title,
                    Body = notificationServiceRequest.Body
                },
                Data = new Dictionary<string, string> { { "RedirectionalDetails", data } } 
            };
            try
            {
                var response = await messaging.SendAsync(message);
                return "Success";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending push notification: {ex.Message}");
                Log.Error($"Error sending push notification: {ex.Message}");
                return "Error";
            }
        }


        public async Task<NotificationServiceRequestForSingle> SendNotification(string FcmDeviceToken, enNotificationLabel templateKey, object? messageDetails, object? redirectionalDetails)
        {
            var template = GetTemplateByTemplateKey(templateKey);
            var notificationModel = new NotificationServiceRequestForSingle()
            {
                FcmDeviceToken = FcmDeviceToken,
                Title = template.Subject,
                Body = messageDetails == null ? template.Message : messageDetails.ToPropertyDictionary().ReplaceProps(template.Message),
                RedirectionalDetails = redirectionalDetails,
            };
            var result = await SendPushNotification(notificationModel);
            return notificationModel;
        }


        public async Task<NotificationServiceRequest> SendNotificationToMultiple(string FcmDeviceToken, enNotificationLabel templateKey, object? messageDetails, object? redirectionalDetails)
        {
            var template = GetTemplateByTemplateKey(templateKey);

            var notificationModel = new NotificationServiceRequest
            {
                FcmDeviceToken = FcmDeviceToken,
                Title = template.Subject,
                Body = messageDetails == null ? template.Message : messageDetails.ToPropertyDictionary().ReplaceProps(template.Message),
                RedirectionalDetails = redirectionalDetails,
            };

            var result = await SendPushNotificationToAll(notificationModel);
                     
            return notificationModel;
        }

        public NotificationTemplate GetTemplateByTemplateKey(enNotificationLabel templateKey)
        {
            NotificationTemplate template = GetTemplateByKey(templateKey);
            return template;
        }
        public NotificationTemplate GetTemplateByKey(enNotificationLabel templateKey)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string query = "SELECT * FROM DAS_DD_PushNotificationContent WHERE NotificationLabel = @NotificationLabel";
            NotificationTemplate policy = new NotificationTemplate();

            using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
            {
                NpgsqlCommand cmd = new NpgsqlCommand(query, con);
                cmd.Parameters.AddWithValue("@NotificationLabel", (int)templateKey);

                con.Open();
                NpgsqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    // Read and map the values from the database to the NotificationTemplate object
                    var NotificationLabel = reader.IsDBNull(reader.GetOrdinal("NotificationLabel")) ? 0 : reader.GetInt32(reader.GetOrdinal("NotificationLabel"));
                    policy.TemplateKey = (enNotificationLabel)NotificationLabel;
                    policy.Subject = reader.IsDBNull(reader.GetOrdinal("NotificationSubject")) ? string.Empty : reader.GetString(reader.GetOrdinal("NotificationSubject"));
                    policy.Message = reader.IsDBNull(reader.GetOrdinal("NotificationContent")) ? string.Empty : reader.GetString(reader.GetOrdinal("NotificationContent"));
                }
                reader.Close();
            }

            return policy;
        }

        public List<GetFcmTokenByDesignation> GetFcmTokenByDesignation(string designation)
        {
            string connectionString = _configuration.GetConnectionString("connectionString");
            string storedProcedureName = "CALL DD_SP_GetFcmToken(:Designation)";
            List<GetFcmTokenByDesignation> policy = new List<GetFcmTokenByDesignation>();

            try
            {
                using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                {
                    NpgsqlCommand cmd = new NpgsqlCommand(storedProcedureName, con);
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("Designation", designation);

                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var empTokenList = new GetFcmTokenByDesignation
                            {
                                UserId = reader.IsDBNull(reader.GetOrdinal("UserId")) ? null : reader.GetString(reader.GetOrdinal("UserId")),
                                FcmToken = reader.IsDBNull(reader.GetOrdinal("FCM_Token")) ? null : reader.GetString(reader.GetOrdinal("FCM_Token")),
                                UDID = reader.IsDBNull(reader.GetOrdinal("UDID")) ? null : reader.GetString(reader.GetOrdinal("UDID")),
                                EmpId = reader.IsDBNull(reader.GetOrdinal("EmpId")) ? 0 : reader.GetInt32(reader.GetOrdinal("EmpId"))
                            };
                            policy.Add(empTokenList);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error occurred in GetFcmTokenByDesignation: {ex.Message}");
            }

            return policy;
        }

        public List<GetFcmTokenByDesignation> GetFcmTokenByEmpId(int EmpId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString");
            string query = "CALL DD_SP_GetFcmByEmpId(:EmpId)";
            List<GetFcmTokenByDesignation> policy = new List<GetFcmTokenByDesignation>();

            try
            {
                using (NpgsqlConnection con = new NpgsqlConnection(connectionString))
                {
                    NpgsqlCommand cmd = new NpgsqlCommand(query, con);
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("EmpId", EmpId);

                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var empTokenList = new GetFcmTokenByDesignation
                            {
                                UserId = reader.IsDBNull(reader.GetOrdinal("UserId")) ? null : reader.GetString(reader.GetOrdinal("UserId")),
                                FcmToken = reader.IsDBNull(reader.GetOrdinal("FCM_Token")) ? null : reader.GetString(reader.GetOrdinal("FCM_Token")),
                                UDID = reader.IsDBNull(reader.GetOrdinal("UDID")) ? null : reader.GetString(reader.GetOrdinal("UDID")),
                                EmpId = reader.IsDBNull(reader.GetOrdinal("EmpId")) ? 0 : reader.GetInt32(reader.GetOrdinal("EmpId"))
                            };
                            policy.Add(empTokenList);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error occurred in GetFcmTokenByEmpId: {ex.Message}");
            }

            return policy;
        }


        public string GetNameByEmpId(int EmpId)
        {
            string Name = string.Empty;
            string connectionString = _configuration.GetConnectionString("connectionString");

            string query = "SELECT Name FROM vEmployeeAll WHERE EmpId = @EmpId";

            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                NpgsqlCommand cmd = new NpgsqlCommand(query, connection);
                connection.Open();
                cmd.Parameters.AddWithValue("@EmpId", EmpId);
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Name = reader.IsDBNull(reader.GetOrdinal("Name")) ? string.Empty : reader.GetString(reader.GetOrdinal("Name"));
                    }
                }
            }
            return Name;
        }

        public string GetUserRole(int EmpId)
        {
            string designation = string.Empty;
            string connectionString = _configuration.GetConnectionString("connectionString");

            string query = "SELECT Designation FROM vEmployeeAll WHERE EmpId = @EmpId";

            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                NpgsqlCommand cmd = new NpgsqlCommand(query, connection);
                connection.Open();
                cmd.Parameters.AddWithValue("@EmpId", EmpId);
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        designation = reader.IsDBNull(reader.GetOrdinal("Designation")) ? string.Empty : reader.GetString(reader.GetOrdinal("Designation"));
                    }
                }
            }
            return designation;
        }

        public GetTeamNames GetNameAndTeamByEmpId(int EmpId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString");
            GetTeamNames getTeam = new GetTeamNames();
            string query = "CALL DD_SP_GetTeamNameAgiaintEmpId(:EmpId)";

            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                NpgsqlCommand cmd = new NpgsqlCommand(query, connection);
                connection.Open();
                cmd.Parameters.AddWithValue("EmpId", EmpId);
                cmd.CommandType = CommandType.Text;

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        getTeam.Name = reader.IsDBNull(reader.GetOrdinal("Name")) ? null : reader.GetString(reader.GetOrdinal("Name"));
                        getTeam.TeamName.Add(reader.IsDBNull(reader.GetOrdinal("TeamName")) ? null : reader.GetString(reader.GetOrdinal("TeamName")));
                    }
                }
            }
            return getTeam;
        }

        public List<GetFcmTokenByDesignation> returnEmployeeTokenLists(List<int> Employees)
        {
            List<GetFcmTokenByDesignation> tokenList = new List<GetFcmTokenByDesignation>();
            foreach (var employee in Employees)
            {
                var list = GetFcmTokenByEmpId(employee);
                tokenList.AddRange(list);
            }
            return tokenList;
        }
    }

    public class GetTeamNames
    {
        public string Name { get; set; }
        public List<string> TeamName { get; set; }
        public GetTeamNames()
        {
            TeamName = new List<string>();
        }
    }


    public class NotificationServiceRequest
    {
        public string FcmDeviceToken { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public object RedirectionalDetails { get; set; }
    }

    public class NotificationServiceRequestForSingle
    {
        public string FcmDeviceToken { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public object RedirectionalDetails { get; set; }
    }

    public class NotificationTemplate
    {
        public enNotificationLabel TemplateKey { get; set; }
        public string? Subject { get; set; }
        public string? Message { get; set; }
    }

    public class GetFcmTokenByDesignation
    {
        public string UserId { get; set; }
        public string FcmToken { get; set; }
        public string UDID { get; set; }
        public int EmpId { get; set; }

    }

}
