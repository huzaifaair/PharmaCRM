namespace CRM_V5_API.NewDB.Entities
{
    public class FormSubmissionSelection
    {
        public int Id { get; set; }
        public int? FieldId { get; set; }
        public int? SelectedValueId { get; set; }
        public int? SubmissionId { get; set; }

        public FormSubmissionData? SelectedValue { get; set; }
        public FormSubmission? FormSubmission { get; set; } = null!;
        public Field? Field { get; set; }
    }
}
