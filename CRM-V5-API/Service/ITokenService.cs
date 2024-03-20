using System.IdentityModel.Tokens.Jwt;

namespace CRM_V5_API.Service
{
    public interface ITokenService
    {
        TokenApiModel CreateToken();
        TokenApiModel CreateToken(string token);        
        JwtSecurityToken ValidateToken(string token);
        bool IsTokenExpired(string token);

    }
}
