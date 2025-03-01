using System;
using System.Text.Json.Serialization;

namespace CRM_V5_API.NewDB.Dtos
{
    public class DoctorLocationDto
    {
        [JsonPropertyName("location_id")]
        public int LocationId { get; set; }

        [JsonPropertyName("doctor_id")]
        public int? DoctorId { get; set; }

        [JsonPropertyName("comp_code")]
        public string? CompCode { get; set; }

        [JsonPropertyName("city_id")]
        public string? CityId { get; set; }

        [JsonPropertyName("brick_id")]
        public string? BrickId { get; set; }

        [JsonPropertyName("address")]
        public string? Address { get; set; }

        [JsonPropertyName("longitude")]
        public string? Longitude { get; set; }

        [JsonPropertyName("latitude")]
        public string? Latitude { get; set; }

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
