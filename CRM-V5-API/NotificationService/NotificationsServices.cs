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

            var message = new MulticastMessage
            {
                Tokens = notificationServiceRequest.FcmDeviceToken,
                Notification = new Notification
                {
                    Title = notificationServiceRequest.Title,
                    Body = notificationServiceRequest.Body
                },
                Data = new Dictionary<string, string> { { "RedirectionalDetails", data } } 
            };
            try
            {
                var response = await messaging.SendMulticastAsync(message);
                if (response.FailureCount > 0)
                {
                    var errors = response.Responses
                        .Where(r => !r.IsSuccess)
                        .Select(r => r.Exception.ToString());
                    Console.WriteLine($"Error sending push notification: {string.Join(", ", errors)}");
                    throw new Exception($"Failed to send notifications to {response.FailureCount} tokens.");
                }
                return "Success";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending push notification: {ex.Message}");
                throw new Exception($"Unexpected error sending push notification: {ex.Message}");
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


        public async Task<NotificationServiceRequest> SendNotificationToMultiple(List<string> FcmDeviceToken, enNotificationLabel templateKey, object? messageDetails, object? redirectionalDetails)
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
            NotificationTemplate template = getTemplateByKey(templateKey);
            return template;
        }
        public NotificationTemplate getTemplateByKey(enNotificationLabel templateKey)
        {

            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string storedProcedureName = "SELECT * FROM DAS_DD_PushNotificationContent WHERE NotificationLabel = @NotificationLabel";
            NotificationTemplate policy = new NotificationTemplate();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(storedProcedureName, con);
                cmd.Parameters.AddWithValue("@NotificationLabel", (int)templateKey);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    var NotificationLabel = reader.TryGetValue<int>("NotificationLabel");
                    policy.TemplateKey = (enNotificationLabel)NotificationLabel;
                    policy.Subject = reader.TryGetValue<string>("NotificationSubject");
                    policy.Message = reader.TryGetValue<string>("NotificationContent");
                }
                reader.Close();
            }
            return policy;
        }
        public List<GetFcmTokenByDesignation> getFcmTokenByDesignation(string designation)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string storedProcedureName = "DD_SP_GetFcmToken";
            List<GetFcmTokenByDesignation> policy = new List<GetFcmTokenByDesignation>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(storedProcedureName, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Designation", designation);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    GetFcmTokenByDesignation empTokenList = new GetFcmTokenByDesignation();
                    empTokenList.UserId = reader.TryGetValue<string>("UserId");
                    empTokenList.FcmToken = reader.TryGetValue<string>("FCM_Token");
                    empTokenList.UDID = reader.TryGetValue<string>("UDID");
                    empTokenList.EmpId = reader.TryGetValue<int>("EmpId");

                    policy.Add(empTokenList);
                }
                reader.Close();
            }
            return policy;
        }

        public List<GetFcmTokenByDesignation> getFcmTokenByEmpId(int EmpId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString").ToString();
            string query = "DD_SP_GetFcmByEmpId";
            List<GetFcmTokenByDesignation> policy = new List<GetFcmTokenByDesignation>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpId", EmpId);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    GetFcmTokenByDesignation empTokenList = new GetFcmTokenByDesignation();
                    empTokenList.UserId = reader.TryGetValue<string>("UserId");
                    empTokenList.FcmToken = reader.TryGetValue<string>("FCM_Token");
                    empTokenList.UDID = reader.TryGetValue<string>("UDID");
                    empTokenList.EmpId = reader.TryGetValue<int>("EmpId");

                    policy.Add(empTokenList);
                }
                reader.Close();
            }
            return policy;
        }

        public string getNameByEmpId(int EmpId)
        {
            string Name = string.Empty;
            string connectionString = _configuration.GetConnectionString("connectionString");
            
            string query = "select Name from vEmployeeAll where EmpId = @EmpId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, connection);
                connection.Open();
                cmd.Parameters.AddWithValue("@EmpId", EmpId);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Name = reader.TryGetValue<string>("Name");
                    }
                }
            }
            return Name;
        }
        public string getUserRole(int EmpId)
        {
            string desingation = string.Empty;
            string connectionString = _configuration.GetConnectionString("connectionString");

            string query = "select Designation from vEmployeeAll where EmpId = @EmpId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, connection);
                connection.Open();
                cmd.Parameters.AddWithValue("@EmpId", EmpId);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        desingation = reader.TryGetValue<string>("Designation");
                    }
                }
            }
            return desingation;
        }



        public GetTeamNames getNameAndTeamByEmpId(int EmpId)
        {
            string connectionString = _configuration.GetConnectionString("connectionString");
            GetTeamNames getTeam = new GetTeamNames();
            string query = "DD_SP_GetTeamNameAgiaintEmpId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, connection);
                connection.Open();
                cmd.Parameters.AddWithValue("@EmpId", EmpId);
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        getTeam.Name = reader.TryGetValue<string>("Name");
                        getTeam.TeamName.Add(reader.TryGetValue<string>("TeamName"));
                    }
                }
            }
            return getTeam;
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
        public List<string> FcmDeviceToken { get; set; }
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
