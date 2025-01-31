using CRM_V5_API.NewDB.Seeder_Functions.ISeeder;

public class FormSeeder : ISeeder
{
    public async Task SeedAsync(AppDbContext dbContext)
    {
        if (!dbContext.Forms.Any())
        {
            var forms = new List<Form>
            {
                new Form { FormName = "Contact Form", Type = "Basic" },
                new Form { FormName = "Feedback Form", Type = "Advanced" }
            };

            dbContext.Forms.AddRange(forms);
            await dbContext.SaveChangesAsync();
        }
    }
}
