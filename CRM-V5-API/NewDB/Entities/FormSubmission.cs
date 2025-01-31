public class FormSubmission
{
    public int Id { get; set; }



    public int FormId { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public int EntityId { get; set; }
    public string SubmittedBy { get; set; } = null!;

    // Navigation Properties
    public Form Form { get; set; } = null!;
    public ICollection<FormSubmissionData> FormSubmissionData { get; set; } = new List<FormSubmissionData>();
}