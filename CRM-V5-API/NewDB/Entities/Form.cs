public class Form
{
    public int Id { get; set; } // Unique identifier for the form
    public string FormName { get; set; } = string.Empty; // Name of the form
    public string? Description { get; set; } // Optional description field

    // Navigation property for the many-to-many relationship
    public ICollection<FormField> FormFields { get; set; } = new List<FormField>();

    // Navigation property for submissions
    public ICollection<FormSubmission> FormSubmissions { get; set; } = new List<FormSubmission>();
}
