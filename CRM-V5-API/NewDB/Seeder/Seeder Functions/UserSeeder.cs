using CRM_V5_API.NewDB.Entities;
using CRM_V5_API.NewDB.Seeder_Functions.ISeeder;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CRM_V5_API.NewDB.Seeder.Seeder_Functions
{
    public class UserSeeder : ISeeder
    {
        public static List<User> Users { get; set; } = new List<User>
        {
            new User { Name = "John Doe", Email = "johndoe@example.com" },
            new User { Name = "Jane Smith", Email = "janesmith@example.com" },
            new User { Name = "Alice Johnson", Email = "alicejohnson@example.com" }
        };

        public async Task SeedAsync(AppDbContext dbContext)
        {
            // Check if the Users table already has data
            if (!dbContext.Users.Any())
            {
                dbContext.Users.AddRange(Users);
                await dbContext.SaveChangesAsync();
            }
        }
    }
}
