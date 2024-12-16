using CRM_V5_API.Claims;
using CRM_V5_API.Models.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using static CRM_V5_API.Controllers.Security.SecurityController;
using Microsoft.AspNetCore.Http;
using System.Web.Http;

namespace CRM_V5_API.Service
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;
        public Jwt JwtTokenSetting { get;}

        private IHttpContextAccessor _httpContextAccessor;

        public TokenService(IOptions<Jwt> jwtTokenSettings, IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
        {
            JwtTokenSetting = jwtTokenSettings.Value;
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
        }
        public TokenApiModel CreateToken(string UserId, string FCMToken, string UserRole, int EmpId, int TeamId, int AuditTrailId)
        {
            UserSessionHelper user = new UserSessionHelper();
            user.UserId = UserId;
            user.UserRole = UserRole;
            user.FCMToken = FCMToken;
            user.EmployeeId = EmpId;
            user.TeamId = TeamId;
            user.AuditTrailId = AuditTrailId;


            var claims = ClaimType.GetClaims(user);

            var key = JwtTokenSetting.Key;
            var issuer = JwtTokenSetting.Issuer;
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);
           
            DateTime expiresIn = DateTime.Now.AddMonths(1);

            var tokenDescriptor = new JwtSecurityToken(issuer, issuer, expires: expiresIn, claims: claims, signingCredentials: credentials);
            var token = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

            return new TokenApiModel
            {
                AccessToken = token,
                ExpiresIn = expiresIn
            };
        }

        public TokenApiModel CreateToken(string UserId, string UserRole, int TeamId, int EmpId, int AuditTrailId)
        {
            UserSessionHelper user = new UserSessionHelper
            {
                UserId = UserId,
                UserRole = UserRole,
                TeamId = TeamId,
                EmployeeId = EmpId,
                AuditTrailId = AuditTrailId
            };

            var claims = ClaimType.GetClaims(user);

            var key = _configuration["Jwt:Key"];
            var issuer = _configuration["Jwt:Issuer"];
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            DateTime expiresIn = DateTime.Now.AddMonths(1);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: issuer,
                audience: issuer,
                claims: claims,
                expires: expiresIn,
                signingCredentials: credentials
            );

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
            catch (Exception ex)
            {
                var response = new HttpResponseMessage(HttpStatusCode.Unauthorized)
                {
                    Content = new StringContent("Unauthorized Access")
                };
                throw new HttpResponseException(response);
            }
        }
        public bool IsTokenExpired(string token)
        {
            var jwtSecurityTokenObj = this.ValidateToken(token);
            int comparison = DateTime.Compare(jwtSecurityTokenObj.ValidTo, DateTime.UtcNow);
            bool isTokenExpired = comparison > 0 ? false : true;
            return isTokenExpired;
        }
        public UserData GetUserData()
        {
            try
            {
                var jwtToken = _httpContextAccessor.HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
                JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
                JwtSecurityToken parsedToken = tokenHandler.ReadJwtToken(jwtToken);

                // Extract UserData claim value
                Claim userDataClaim = parsedToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.UserData);
                return JsonConvert.DeserializeObject<UserData>(userDataClaim?.Value);
            }
            catch (Exception ex)
            {
                var response = new HttpResponseMessage(HttpStatusCode.InternalServerError)
                {
                    Content = new StringContent("Intername Server Error")
                };
                throw new HttpResponseException(response);
            }

        }
    }   
}
