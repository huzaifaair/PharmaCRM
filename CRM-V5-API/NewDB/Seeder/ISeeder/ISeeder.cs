namespace CRM_V5_API.NewDB.Seeder_Functions.ISeeder
{
   
    public interface ISeeder
    {
        Task SeedAsync(AppDbContext dbContext);
    }

}
