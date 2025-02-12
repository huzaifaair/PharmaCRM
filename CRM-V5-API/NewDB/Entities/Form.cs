public class Form
{
    public int Id { get; set; }  // Changed from string to int
    public string? FormName { get; set; } = null!;
    public string? Type { get; set; } = null!;
    // New Fields
    

    // Navigation Properties
    public ICollection<FormField> FormFields { get; set; } = new List<FormField>();
    public ICollection<FormSubmission> FormSubmissions { get; set; } = new List<FormSubmission>();
}
