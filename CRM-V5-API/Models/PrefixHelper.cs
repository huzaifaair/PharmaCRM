using CRM_V5_API.Models.Security;

namespace CRM_V5_API.Models
{
    public class PrefixHelper
    {
        private readonly IConfiguration _configuration;

        public PrefixHelper(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GetPrefixFromRequest(HttpContext httpContext)
        {
            var clientIP = httpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
            string prefix = string.Empty;
            LoginComponent ERPLoginComp = new LoginComponent(_configuration);
            return prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());
        }
    }
}
