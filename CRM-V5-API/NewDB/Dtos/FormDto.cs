using System.Text.Json.Serialization;

namespace CRM_V5_API.NewDB.Dtos
{
    public class FormDto
    {
        [JsonPropertyName("form_name")]
        public string? FormName { get; set; }

        [JsonPropertyName("type")]
        public string? Type { get; set; }

        [JsonPropertyName("table")]
        public string? Table { get; set; } // Include Table in DTO

        [JsonPropertyName("submit_url")]
        public string? SubmitUrl { get; set; } // Include SubmitUrl in DTO

        [JsonPropertyName("sync_data")]
        public bool SyncData { get; set; } // Include SyncData in DTO

        [JsonPropertyName("fields")]
        public List<FieldDto>? Fields { get; set; } // Include Fields in DTO
    }
}
