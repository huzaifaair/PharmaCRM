using CRM_V5_API.NewDB.Seeder_Functions.ISeeder;

public class FieldSeeder : ISeeder
{
    public static List<Field> fields { get; set; } = new List<Field>
            {
                new Field { FieldName = "Name" },
                new Field { FieldName = "Email" },
                new Field { FieldName = "Message" }
            }; 
    public async Task SeedAsync(AppDbContext dbContext)
    {
        if (!dbContext.Fields.Any())
        {
            var fields = new List<Field>
            {
                new Field { FieldName = "Name" },
                new Field { FieldName = "Email" },
                new Field { FieldName = "Message" }
            };

            dbContext.Fields.AddRange(fields);
            await dbContext.SaveChangesAsync();
        }
    }
}
