public class Form
{
    public int Id { get; set; }
    public string? FormName { get; set; } = null!;
    public string? Type { get; set; } = null!;

    // New Fields
    public string? Table { get; set; }  // Assuming it's a string
    public string? SubmitUrl { get; set; } // URL for submitting the form
    public bool SyncData { get; set; } // If SyncData is a flag

    // Navigation Properties
    public ICollection<FormField> FormFields { get; set; } = new List<FormField>();
    public ICollection<FormSubmission> FormSubmissions { get; set; } = new List<FormSubmission>();
}
