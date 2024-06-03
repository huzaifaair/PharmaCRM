using FirebaseAdmin;
using FirebaseAdmin.Messaging;

namespace CRM_V5_API.NotificationService
{
    public class NotificationsServices
    {
        public async Task<string> SendPushNotification(string token, string title, string body)
        {
            var message = new Message()
            {
                Token = token,
                Notification = new Notification()
                {
                    Title = title,
                    Body = body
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
    }
    public class NotificationServiceRequest
    {
        public string Title { get; set; }
        public string Body { get; set; }
        public string FcmDeviceToken { get; set; }
    }

}
