using System.Text.Json.Serialization;

namespace CRM_V5_API.NewDB.Dtos
{
    public class FieldDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("field_name")]
        public string? FieldName { get; set; }

        [JsonPropertyName("field_type")]
        public string? FieldType { get; set; }
    }
}
