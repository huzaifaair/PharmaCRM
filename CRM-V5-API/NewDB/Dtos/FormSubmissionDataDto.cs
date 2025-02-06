namespace CRM_V5_API.NewDB.Dtos
{
    public class FormSubmissionDataDto
    {
        public int Id { get; set; }
        public int? FieldId { get; set; }
        public int? SubmissionId { get; set; }
        public int? UserId { get; set; }
        public string? FieldValue { get; set; }
    }
}
