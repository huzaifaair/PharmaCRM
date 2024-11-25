using CRM_V5_API.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace CRM_V5_API.Service
{
    public interface ITokenService
    {
        TokenApiModel CreateToken(string UserId, string FCMToken, string UserRole, int EmpId, int TeamId, int AuditTrailId);
        TokenApiModel CreateToken(string UserId, string UserRole, int TeamId, int EmpId,int AuditTrailId);        
        JwtSecurityToken ValidateToken(string token);
        bool IsTokenExpired(string token);
        UserData GetUserData();

    }
}
