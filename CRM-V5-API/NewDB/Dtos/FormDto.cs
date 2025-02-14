using System.Text.Json.Serialization;

namespace CRM_V5_API.NewDB.Dtos
{
    public class FormDto
    {
        [JsonPropertyName("form_name")]
        public string? FormName { get; set; }

        [JsonPropertyName("type")]
        public string? Type { get; set; }

        [JsonPropertyName("fields")]
        public List<FieldDto>? Fields { get; set; } // Include Fields in DTO


    }
}
