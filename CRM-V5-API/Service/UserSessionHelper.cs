namespace CRM_V5_API.Service
{
    public class UserSessionHelper
    {
        public string UserId { get; set; }
        public string UserRole { get; set; }
        public int TeamId { get; set; }
        public string Token { get; set; }
        public int EmployeeId { get; set; }
        public string FCMToken { get; set; }
        public int AuditTrailId { get; set; }
    }
}
