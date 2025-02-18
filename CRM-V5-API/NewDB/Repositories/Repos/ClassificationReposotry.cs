using CRM_V5_API.NewDB.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CRM_V5_API.NewDB.Repositories
{
    public class ClassificationRepository : IClassificationRepository
    {

        private readonly AppDbContext _context;

        public ClassificationRepository(AppDbContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<Classification>> GetAllAsync()
        {
            return await _context.Set<Classification>().ToListAsync();
        }

        public async Task<Classification?> GetByIdAsync(int id)
        {
            return await _context.Set<Classification>().FindAsync(id);
        }

        public async Task AddAsync(Classification classification)
        {
            await _context.Set<Classification>().AddAsync(classification);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Classification classification)
        {
            _context.Set<Classification>().Update(classification);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var classification = await GetByIdAsync(id);
            if (classification != null)
            {
                _context.Set<Classification>().Remove(classification);
                await _context.SaveChangesAsync();
            }
        }
    }
}
