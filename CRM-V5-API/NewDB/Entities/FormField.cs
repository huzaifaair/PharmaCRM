
public class FormField
{
    public int Id { get; set; } // Unique identifier for the form-field relationship
    public int FormId { get; set; } // Foreign key linking to 'Form'
    public int FieldId { get; set; } // Foreign key linking to 'Field'

    // Navigation properties
    public Form Form { get; set; } = null!;
    public Field Field { get; set; } = null!;
}
