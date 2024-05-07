using CRM_V5_API.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace CRM_V5_API.Service
{
    public interface ITokenService
    {
        TokenApiModel CreateToken();
        TokenApiModel CreateToken(string UserId, string UserRole, string TeamId, int EmpId);        
        JwtSecurityToken ValidateToken(string token);
        bool IsTokenExpired(string token);
        UserData GetUserData();

    }
}
