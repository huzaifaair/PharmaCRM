using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CRM_V5_API.NotificationService;
using FirebaseAdmin.Messaging;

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
                string response = await _notificationService.SendPushNotification(request.FcmDeviceToken, request.Title, request.Body,request.Message);
                return Ok(new { MessageId = response });
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine(ex.Message);
                return StatusCode(500, new { Error = ex.Message });
            }
        }
    }
}
