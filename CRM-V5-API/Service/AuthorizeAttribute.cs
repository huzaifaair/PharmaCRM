using CRM_V5_API.Claims;
using Microsoft.AspNetCore.Mvc.Filters;
using StackExchange.Redis;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using Microsoft.AspNetCore.Mvc;

namespace CRM_V5_API.Service
{
    public class AuthorizeAttribute : Attribute, IAsyncActionFilter
    {
        private static readonly string ApiKeyHeaderName = "Authorization";
        private static readonly string Bearer = "bearer ";        
        private ITokenService tokenService;
        private SessionHelper sessionHelper;

        public AuthorizeAttribute()
        {
            
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            tokenService = (ITokenService)context.HttpContext.RequestServices.GetService(typeof(ITokenService));
            sessionHelper = (SessionHelper)context.HttpContext.RequestServices.GetService(typeof(SessionHelper));

            var bearerAuth = context.HttpContext.Request.Headers[ApiKeyHeaderName].FirstOrDefault()?.ToLower().StartsWith(Bearer) ?? false;
            if (bearerAuth)
            {
                string jwtToken = context.HttpContext.Request.Headers[ApiKeyHeaderName].FirstOrDefault().Split(' ')[1];
                JwtSecurityToken tokenObj = null;
                try
                {
                    tokenObj = this.tokenService.ValidateToken(jwtToken);
                }
                catch (Exception)
                {
                    context.Result = new ContentResult
                    { 
                        StatusCode = StatusCodes.Status401Unauthorized, 
                        Content = "Unauthorized Access " 
                    };
                    return;
                }

                if (this.tokenService.IsTokenExpired(jwtToken))
                {
                    //await UnauthorizedRsp("Invalid Access Token "); 
                    context.Result = new ContentResult
                    {
                        StatusCode = StatusCodes.Status401Unauthorized,
                        Content = "Unauthorized Access "
                    };
                    return;
                }

                if (tokenObj.Claims.Any(o => o.Type ==ClaimType.UserId))
                {
                    sessionHelper.UserId = tokenObj.Claims.FirstOrDefault(o => o.Type == ClaimType.UserId).Value;                   
                }
            }
            else
            {                              
                context.Result = new ContentResult
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Content = "Internal Server Error"                  
                };
                return;
            }

            await next();
        }       
        
    }
}
