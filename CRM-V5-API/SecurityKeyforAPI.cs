namespace CRM_V5_API
{
    public class SecurityKeyforAPI
    {
        private const string ApiKeyName = "ApiKey";

        //private const string CompanyIdHeaderName = "CompanyId";

        private readonly RequestDelegate _next;

        public SecurityKeyforAPI(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!context.Request.Headers.TryGetValue(ApiKeyName, out var extractedApiKey))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Api Key was not provided");
                return;
            }

            var appSettings = context.RequestServices.GetRequiredService<IConfiguration>();



            var apiKey = appSettings.GetValue<string>(ApiKeyName);

            

            await _next(context);
        }
    }
}
