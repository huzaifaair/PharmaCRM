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


        public async Task<string> SendPushNotification(string token, string title, string body, string messageBody)
        {
            var message = new Message()
            {
                Token = token,
                Notification = new Notification()
                {
                    Title = title,
                    Body = body,
                },
                Data = new Dictionary<string, string>()
                {
                    { "messageBody", messageBody }
                }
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
                    Console.WriteLine("The FCM token is unregistered: " + token);
                    throw new Exception($"The FCM token is unregistered: {token}");
                }
                var errorDetails = ex.HttpResponse != null ? await ex.HttpResponse.Content.ReadAsStringAsync() : "No response details";
                throw new Exception($"Error sending push notification: {ex.Message}, Reason: {ex.ErrorCode}, Details: {errorDetails}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Unexpected error sending push notification: {ex.Message}");
            }
        }

        public async Task<NotificationServiceRequest> SendNotification(enNotificationLabel templateKey, object messageDetails)
        {
            var template = GetTemplateByTemplateKey(templateKey);
            var notificationModel = new NotificationServiceRequest()
            {
                Title = template.Subject,
                Body = messageDetails == null ? template.Message : template.Message.ReplaceProps(messageDetails.ToPropertyDictionary()),
            };
            var result = await SendPushNotification(notificationModel.FcmDeviceToken, notificationModel.Title, notificationModel.Body, notificationModel.Body);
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
            string storedProcedureName = "DD_SP_GetPoliciesMasterOrDetail";
            NotificationTemplate policy = new NotificationTemplate();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(storedProcedureName, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PolicyId", templateKey);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {

                    policy.TemplateKey = reader.TryGetValue<enNotificationLabel>("TemplateKey");
                    policy.Subject = reader.TryGetValue<string>("Subject");
                    policy.Message = reader.TryGetValue<string>("Message");

                }
                reader.Close();
            }
            return policy;

        }

    }
    public class NotificationServiceRequest
    {
        public string FcmDeviceToken { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public string Message { get; set; }
    }

    public class NotificationTemplate
    {
        public enNotificationLabel TemplateKey { get; set; }
        public string? Subject { get; set; }
        public string? Message { get; set; }
    }

}
