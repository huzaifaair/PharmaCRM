using CRM_V5_API.NewDB.Seeder_Functions.ISeeder;

public class DatabaseSeeder
{
    private readonly IEnumerable<ISeeder> _seeders;

    public DatabaseSeeder(IEnumerable<ISeeder> seeders)
    {
        _seeders = seeders;
    }

    public async Task SeedAllAsync(AppDbContext dbContext)
    {
        foreach (var seeder in _seeders)
        {
            await seeder.SeedAsync(dbContext);
        }
    }
}
