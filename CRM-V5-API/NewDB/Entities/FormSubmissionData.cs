public class FormSubmissionData
{
    public int Id { get; set; } // Unique identifier for the data record
    public int FieldId { get; set; } // Identifier for the field
    public string FieldValue { get; set; } = string.Empty; // Value for the field
    public int SubmissionId { get; set; } // Foreign key linking to 'FormSubmission'
    public string? UserId { get; set; } // User ID associated with this data record

    // Navigation properties
    public FormSubmission FormSubmission { get; set; } = null!;
    public Field Field { get; set; } = null!;
}
