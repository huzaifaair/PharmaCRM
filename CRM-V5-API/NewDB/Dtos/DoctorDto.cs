using System.Text.Json.Serialization;

namespace CRM_V5_API.NewDB.Dtos
{
    public class DoctorDto
    {
        [JsonPropertyName("doctor_id")]
        public int DoctorId { get; set; }

        [JsonPropertyName("comp_code")]
        public string? CompCode { get; set; }

        [JsonPropertyName("code")]
        public string? Code { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("qid")]
        public int? Qid { get; set; }

        [JsonPropertyName("pmdc_no")]
        public string? PmdcNo { get; set; }

        [JsonPropertyName("did")]
        public int? Did { get; set; }

        [JsonPropertyName("sid")]
        public int? Sid { get; set; }

        [JsonPropertyName("classification")]
        public string? Classification { get; set; }

        [JsonPropertyName("cell1")]
        public string? Cell1 { get; set; }

        [JsonPropertyName("cell2")]
        public string? Cell2 { get; set; }

        [JsonPropertyName("cell3")]
        public string? Cell3 { get; set; }

        [JsonPropertyName("cnic")]
        public string? Cnic { get; set; }

        [JsonPropertyName("enlisted_date")]
        public DateTime? EnlistedDate { get; set; }

        [JsonPropertyName("frequency")]
        public int? Frequency { get; set; }

        [JsonPropertyName("cid")]
        public int? Cid { get; set; }

        [JsonPropertyName("user_id")]
        public string? UserId { get; set; }

        [JsonPropertyName("application_id")]
        public string? ApplicationId { get; set; }

        [JsonPropertyName("form_id")]
        public string? FormId { get; set; }

        [JsonPropertyName("user_emp_id")]
        public int? UserEmpId { get; set; }

        [JsonPropertyName("user_emp_name")]
        public string? UserEmpName { get; set; }

        [JsonPropertyName("user_emp_code")]
        public string? UserEmpCode { get; set; }

        [JsonPropertyName("ent_terminal")]
        public string? EntTerminal { get; set; }

        [JsonPropertyName("ent_terminal_ip")]
        public string? EntTerminalIp { get; set; }

        [JsonPropertyName("ent_operation")]
        public string? EntOperation { get; set; }

        [JsonPropertyName("ent_date")]
        public DateTime? EntDate { get; set; }

        // Separate lists for attachments
        [JsonPropertyName("business_cards")]
        public List<DoctorAttachmentDto> BusinessCards { get; set; } = new();
        [JsonPropertyName("clinic_cards")]
        public List<DoctorAttachmentDto> ClinicCards { get; set; } = new();
    }
}
