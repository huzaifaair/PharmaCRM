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
            try
            {
                var clientIP = httpContext.Request.Headers.FirstOrDefault(x => x.Key == "login").Value.FirstOrDefault();
                string prefix = string.Empty;
                string message = "Can't Find the Client IP or Prefix";
                LoginComponent ERPLoginComp = new LoginComponent(_configuration);
                prefix = ERPLoginComp.GetPrefix(clientIP?.ToString());
                if (prefix != null && clientIP != null)                
                    return prefix;                
                else                
                    return message;               
            }
            catch (Exception)
            {
                throw ;
            }
        }
    }
}
