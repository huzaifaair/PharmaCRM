using Coravel.Invocable;

namespace CRM_V5_API.Service
{
    public class CronJobDasVerficationSummaryTask : IInvocable
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<CronJobCheckAndSkipRequestTask> _logger;

        public CronJobDasVerficationSummaryTask(HttpClient httpClient, IConfiguration configuration, ILogger<CronJobCheckAndSkipRequestTask> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }
        public async Task Invoke()
        {
            var apiUrl = _configuration["ApiSettings:BaseUrl"] + "api/AcknowledgementDoctorRefusal/CronJob_GetDASVerificationSummary";

            try
            {
                var response = await _httpClient.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Cron job executed successfully.");
                }
                else
                {
                    _logger.LogError($"Cron job failed with status code: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cron job execution failed.");
            }
        }
    }
}
