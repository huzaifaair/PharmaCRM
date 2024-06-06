using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CRM_V5_API.NotificationService;
using FirebaseAdmin.Messaging;
using CRM_V5_API.Models;

namespace CRM_V5_API.Controllers.Notification
{
    [Produces("application/json")]
    [Route("api/NotificationsServices")]
    public class NotificationController : ControllerBase
    {
        private readonly NotificationsServices _notificationService;

        public NotificationController(NotificationsServices notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpPost("SendNotification")]
        public async Task<IActionResult> SendNotification([FromBody] NotificationServiceRequest request)
        {
            try
            {
                string response = await _notificationService.SendPushNotification(request.FcmDeviceToken, request.Title, request.Body);
                return Ok(new { MessageId = response });
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex.Message);
                return StatusCode(500, new { Error = ex.Message });
            }
        }

        [HttpPost("SendNotificationTesting")]
        public async Task<IActionResult> SendNotificationTesting(string fcmDeviceToken)
        {
            try
            {
                var templateKey = enNotificationLabel.NewProjectRequest;

                var role = enRoles.SPO.ToString();
                var team = "Hawk";
                var Territory = "SWL";
                var doctor = "Hamza Khattak";
                object responseValue = new { NOTIFICATION_LABEL = templateKey.ToString(), ROLE_NAME = role, TEAM = team, TERRITORY = Territory, DOCTOR = doctor };
                object redirectionDetails = new { templateKey = templateKey};
                
                var response = await _notificationService.SendNotification(fcmDeviceToken, templateKey, responseValue, redirectionDetails);
                return Ok(new { MessageId = response });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return StatusCode(500, new { Error = ex.Message });
            }
        }
    }
}
