using System.Text.Json.Serialization;

namespace CRM_V5_API.NewDB.Dtos
{
    public class FormDto
    {
        [JsonPropertyName("form_name")]
        public string? FormName { get; set; }

        [JsonPropertyName("type")]
        public string? Type { get; set; }

        // New Fields
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("phone_no")]
        public string? PhoneNo { get; set; }

        [JsonPropertyName("cnic_no")]
        public string? CNICNo { get; set; }

        [JsonPropertyName("gender")]
        public string? Gender { get; set; }

        [JsonPropertyName("pmdc_no")]
        public string? PMDCNo { get; set; }

        [JsonPropertyName("designation")]
        public string? Designation { get; set; }

        [JsonPropertyName("qualification")]
        public string? Qualification { get; set; }

        [JsonPropertyName("specialty")]
        public string? Specialty { get; set; }

        [JsonPropertyName("brick")]
        public string? Brick { get; set; }

        [JsonPropertyName("address")]
        public string? Address { get; set; }

        [JsonPropertyName("setup_location_on_map")]
        public string? SetupLocationOnMap { get; set; }

        [JsonPropertyName("city")]
        public string? City { get; set; }

        [JsonPropertyName("class")]
        public string? Class { get; set; }

        [JsonPropertyName("frequency")]
        public string? Frequency { get; set; }

        // Attachments
        [JsonPropertyName("attachment1")]
        public string? Attachment1 { get; set; }

        [JsonPropertyName("attachment2")]
        public string? Attachment2 { get; set; }
    }
}
