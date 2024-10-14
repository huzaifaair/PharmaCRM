using Coravel.Invocable;

namespace CRM_V5_API.Service
{
    public class CronJobSendPORInstallmentTask : IInvocable
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<CronJobSendPORInstallmentTask> _logger;

        public CronJobSendPORInstallmentTask(HttpClient httpClient, IConfiguration configuration, ILogger<CronJobSendPORInstallmentTask> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task Invoke()
        {
            var apiUrl = _configuration["ApiSettings:BaseUrl"] + "api/POR/CronJob_SendPORInstallment";

            try
            {
                var response = await _httpClient.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("CronJob_SendPORInstallment: Cron job executed successfully.");
                }
                else
                {
                    _logger.LogError($"CronJob_SendPORInstallment: Cron job failed with status code: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CronJob_SendPORInstallment: Cron job execution failed.");
            }
        }
    }
}
