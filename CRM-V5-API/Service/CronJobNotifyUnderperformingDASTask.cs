using Coravel.Invocable;

namespace CRM_V5_API.Service
{
    public class CronJobNotifyUnderperformingDASTask : IInvocable
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<CronJobNotifyUnderperformingDASTask> _logger;

        public CronJobNotifyUnderperformingDASTask(HttpClient httpClient, IConfiguration configuration, ILogger<CronJobNotifyUnderperformingDASTask> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }
        public async Task Invoke()
        {
            var apiUrl = _configuration["ApiSettings:BaseUrl"] + "api/DASManagement/CronJob_NotifyUnderperformingDAS";

            try
            {
                var response = await _httpClient.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("CronJobNotifyUnderperformingDASTask job executed successfully.");
                }
                else
                {
                    _logger.LogError($"CronJobNotifyUnderperformingDASTask job failed with status code: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CronJobNotifyUnderperformingDASTask job execution failed.");
            }
        }
    }
}
