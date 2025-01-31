
public class FormSubmission
{
    public int Id { get; set; } // Unique identifier for the submission
    public string? SubmittedBy { get; set; } // Who submitted the form
    public string? CreatedBy { get; set; } // Who created the submission
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // When the submission was created
    public int FormId { get; set; } // Foreign key linking to 'Form'
    public DateTime? DeletedAt { get; set; } // Soft-delete timestamp
    public int? EntityId { get; set; } // Entity identifier

    // Navigation properties
    public Form Form { get; set; } = null!;
    public ICollection<FormSubmissionData> FormSubmissionData { get; set; } = new List<FormSubmissionData>();
}
