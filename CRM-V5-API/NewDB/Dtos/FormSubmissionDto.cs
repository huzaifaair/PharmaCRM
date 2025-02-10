using System.Text.Json.Serialization;

namespace CRM_V5_API.NewDB.Dtos
{
    public class FormSubmissionDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("form_id")]
        public int? FormId { get; set; }

        [JsonPropertyName("created_by")]
        public int CreatedBy { get; set; }

        [JsonPropertyName("created_at")]
        public DateTime? CreatedAt { get; set; }

        [JsonPropertyName("deleted_at")]
        public DateTime? DeletedAt { get; set; }

        [JsonPropertyName("entity_id")]
        public int? EntityId { get; set; }

        [JsonPropertyName("submitted_by")]
        public string? SubmittedBy { get; set; }
    }
}
