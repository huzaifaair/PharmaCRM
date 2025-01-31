
public class FormSubmissionData
{
    public int Id { get; set; }
    public int FieldId { get; set; } 
    public int SubmissionId { get; set; } 
    public int UserId { get; set; }
    public string FieldValue { get; set; } = null!;

    // Navigation Properties
    public FormSubmission FormSubmission { get; set; } = null!;
    public Field Field { get; set; } = null!;
}