using CRM_V5_API.Models.Security;
using CRM_V5_API.Service;
using Newtonsoft.Json;
using System.Security.Claims;

namespace CRM_V5_API.Claims
{
    public class ClaimType
    {
        public const string UserId = "UserId"; //ClaimTypes.NameIdentifier;
        public const string UserRole = "RoleId";
        public const string TeamId = "TeamId";

        public static IList<Claim> GetClaims(UserSessionHelper user)
        {
            var UserData = new UserData
            {
                UserId = user.UserId,
                UserRole = user.UserRole,
                TeamId = user.TeamId,     
                EmployeeId = user.EmployeeId,
                FCMToken = user.FCMToken,
                AuditTrailId = user.AuditTrailId
            };
            return new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserId),
                new Claim(ClaimTypes.Role, user.UserRole),
                new Claim(ClaimTypes.Sid, user.EmployeeId.ToString()),                
                
                new Claim(ClaimTypes.UserData, JsonConvert.SerializeObject(UserData)),                           
            };
        }
    }

    public class UserData
    {
        public string UserId { get; set; }
        public string UserRole { get; set; }
        public int TeamId { get; set; }
        public int EmployeeId { get; set; }
        public string FCMToken { get; set; }
        public int AuditTrailId { get; set; }
    }
}
