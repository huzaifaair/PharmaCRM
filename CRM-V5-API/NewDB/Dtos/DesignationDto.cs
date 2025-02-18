using System;
using System.Text.Json.Serialization;

namespace CRM_V5_API.NewDB.Dtos
{
    public class DesignationDto
    {
        [JsonPropertyName("did")]
        public int Did { get; set; }

        [JsonPropertyName("compcode")]
        public string? CompCode { get; set; }

        [JsonPropertyName("code")]
        public string? Code { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("userid")]
        public string? UserId { get; set; }

        [JsonPropertyName("applicationid")]
        public string? ApplicationId { get; set; }

        [JsonPropertyName("formid")]
        public string? FormId { get; set; }

        [JsonPropertyName("userempid")]
        public int? UserEmpId { get; set; }

        [JsonPropertyName("userempname")]
        public string? UserEmpName { get; set; }

        [JsonPropertyName("userempcode")]
        public string? UserEmpCode { get; set; }

        [JsonPropertyName("entterminal")]
        public string? EntTerminal { get; set; }

        [JsonPropertyName("entterminalip")]
        public string? EntTerminalIp { get; set; }

        [JsonPropertyName("entoperation")]
        public string? EntOperation { get; set; }

        [JsonPropertyName("entdate")]
        public DateTime? EntDate { get; set; }
    }
}
