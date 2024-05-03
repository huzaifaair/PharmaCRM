using CRM_V5_API.Controllers.DAS;
using Newtonsoft.Json;
using SoftronicServices;
using System.Text.Json;

namespace CRM_V5_API.Models.Policies
{
    public class PoliciesComponent
    {
        private static readonly IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        static DataServices dataService = new DataServices(_configuration);
        private readonly string connectionString;

        public PoliciesComponent(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConnectionString");
            dataService = new DataServices(_configuration);
            dataService.BeginProcess(connectionString);
        }

        public string DasSuccessfull(DasSuccessfullCriteria  dasSuccessfullCriteria)
        {
            return GenericListCovertToJson<DasSuccessfullCriteria>(dasSuccessfullCriteria);
        }

        private string GenericListCovertToJson<T>(T GenericList)
            {
            string Json = System.Text.Json.JsonSerializer.Serialize(GenericList);
            return Json;
        }
    }
    public class DasSuccessfullCriteria
    {
        public decimal DeviationPercentage { get; set; }
    }
}
