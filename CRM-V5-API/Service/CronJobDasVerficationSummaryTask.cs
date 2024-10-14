using Coravel.Invocable;

namespace CRM_V5_API.Service
{
    public class CronJobDasVerficationSummaryTask : IInvocable
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<CronJobDasVerficationSummaryTask> _logger;

        public CronJobDasVerficationSummaryTask(HttpClient httpClient, IConfiguration configuration, ILogger<CronJobDasVerficationSummaryTask> logger)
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
                    _logger.LogInformation("CronJobDasVerficationSummaryTask: Cron job executed successfully.");
                }
                else
                {
                    _logger.LogError($"CronJobDasVerficationSummaryTask: Cron job failed with status code: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CronJobDasVerficationSummaryTask: Cron job execution failed.");
            }
        }
    }
}
