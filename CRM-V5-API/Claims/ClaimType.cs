using CRM_V5_API.Models.Security;
using CRM_V5_API.Service;
using System.Security.Claims;

namespace CRM_V5_API.Claims
{
    public class ClaimType
    {
        public const string UserId = "UserId"; //ClaimTypes.NameIdentifier;

        public static IList<Claim> GetClaims(UserSessionHelper user)
        {
            return new List<Claim>
            {
                new Claim(UserId, user.UserId != null ? user.UserId: String.Empty),                
            };
        }
    }
}
