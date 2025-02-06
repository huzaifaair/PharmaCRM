using CRM_V5_API.NewDB.Entities;

public class Field
{
    public int Id { get; set; } // Primary key
    public string? FieldName{ get; set; }

    // Navigation Properties
    public ICollection<FormField> FormFields { get; set; } = new List<FormField>();
    public ICollection<FieldOption> FieldOptions { get; set; } = new List<FieldOption>(); // One-to-many relationship
}
