using System.Text.Json.Serialization;

public class DoctorAttachmentDto
{
    [JsonPropertyName("attachment_id")]
    public int AttachmentId { get; set; }

    [JsonPropertyName("file_name")]
    public string FileName { get; set; }

    [JsonPropertyName("file_path")]
    public string FilePath { get; set; }

    [JsonPropertyName("attachment_type")]
    public string AttachmentType { get; set; } // "BusinessCard" or "ClinicCard"

    [JsonPropertyName("uploaded_date")]
    public DateTime UploadedDate { get; set; }
}

 