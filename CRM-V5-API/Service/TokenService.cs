using CRM_V5_API.Claims;
using CRM_V5_API.Models.Security;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;



namespace CRM_V5_API.Service
{
    public class TokenService :ITokenService
    {
        public Jwt JwtTokenSetting { get;}     
        public TokenService(IOptions<Jwt> jwtTokenSettings)
        {
            JwtTokenSetting = jwtTokenSettings.Value;
        }
        public TokenApiModel CreateToken()
        {
            var key = JwtTokenSetting.Key;
            var issuer = JwtTokenSetting.Issuer;
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);
            DateTime expiresIn = DateTime.UtcNow.AddMinutes(30);
            var tokenDescriptor = new JwtSecurityToken(issuer, issuer, expires: expiresIn, signingCredentials: credentials);
            var token = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

            return new TokenApiModel
            {
                AccessToken = token,
                ExpiresIn = expiresIn
            };
        }

        public TokenApiModel CreateToken(string UserId)
        {
            UserSessionHelper user = new UserSessionHelper();
            user.UserId = UserId;

            var claims = ClaimType.GetClaims(user);

            var key = JwtTokenSetting.Key;
            var issuer = JwtTokenSetting.Issuer;
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);
            DateTime expiresIn = DateTime.Now.AddMinutes(30);

            var tokenDescriptor = new JwtSecurityToken(issuer, issuer, claims: claims, expires: expiresIn, signingCredentials: credentials);
            var token = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

            return new TokenApiModel
            {
                AccessToken = token,
                ExpiresIn = expiresIn
            };
        }

        public JwtSecurityToken ValidateToken(string token)
        {
            var key = JwtTokenSetting.Key;
            var issuer = JwtTokenSetting.Issuer;
            var mySecret = Encoding.UTF8.GetBytes(key);
            var mySecurityKey = new SymmetricSecurityKey(mySecret);

            var tokenHandler = new JwtSecurityTokenHandler();
            try
            {
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidIssuer = issuer,
                    ValidAudience = issuer,
                    IssuerSigningKey = mySecurityKey,
                }, out SecurityToken validatedToken);

                return (JwtSecurityToken)validatedToken;
            }
            catch
            {
                throw new Exception("Invalid Token ");
            }
        }
        public bool IsTokenExpired(string token)
        {
            var jwtSecurityTokenObj = this.ValidateToken(token);
            int comparison = DateTime.Compare(jwtSecurityTokenObj.ValidTo, DateTime.UtcNow);
            bool isTokenExpired = comparison > 0 ? false : true;
            return isTokenExpired;
        }

    }   
}
