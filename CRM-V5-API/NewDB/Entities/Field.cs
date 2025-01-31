public class Field
{
    public int Id { get; set; } // Unique identifier for the field
    public string FieldName { get; set; } = string.Empty; // Name of the field

    // Navigation property for the many-to-many relationship
    public ICollection<FormField> FormFields { get; set; } = new List<FormField>();
}
