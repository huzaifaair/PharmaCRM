using System;
using System.Text.Json.Serialization;

namespace CRM_V5_API.NewDB.Dtos
{
    public class SpecialityDto
    {
        [JsonPropertyName("sid")]
        public int Sid { get; set; }

        [JsonPropertyName("comp_code")]
        public string? CompCode { get; set; }

        [JsonPropertyName("code")]
        public string? Code { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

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
    }
}
    