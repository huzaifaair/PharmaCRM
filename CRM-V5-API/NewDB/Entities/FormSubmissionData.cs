
using CRM_V5_API.NewDB.Entities;

public class FormSubmissionData
{
    public int Id { get; set; }
    public int? FieldId { get; set; } 
    public int? SubmissionId { get; set; } 
    public int? UserId { get; set; }
    public string? FieldValue { get; set; }


    // Navigation Properties
    public User? User { get; set; } 

    public FormSubmission? FormSubmission { get; set; }
    public Field? Field { get; set; }
    // ✅ Add missing collection of FormSubmissionSelections
    public ICollection<FormSubmissionSelection> FormSubmissionSelections { get; set; } = new List<FormSubmissionSelection>();
}