using System.Text.Json.Serialization;

namespace CRM_V5_API.NewDB.Dtos
{
    public class FormSubmissionDataDto
    {
        [JsonPropertyName("field_id")]
        public int? FieldId { get; set; }

        [JsonPropertyName("submission_id")]
        public int? SubmissionId { get; set; }

        [JsonPropertyName("user_id")]
        public int? UserId { get; set; }

        [JsonPropertyName("field_value")]
        public string? FieldValue { get; set; }
    }
}
