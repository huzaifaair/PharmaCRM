using CRM_V5_API.NewDB.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CRM_V5_API.NewDB.Repositories
{
    public class DesignationRepository : IDesignationRepository
    {

        private readonly AppDbContext _context;

        public DesignationRepository(AppDbContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<Designation>> GetAllAsync()
        {
            return await _context.Set<Designation>().ToListAsync();
        }

        public async Task<Designation?> GetByIdAsync(int id)
        {
            return await _context.Set<Designation>().FindAsync(id);
        }

        public async Task AddAsync(Designation designation)
        {
            await _context.Set<Designation>().AddAsync(designation);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Designation designation)
        {
            _context.Set<Designation>().Update(designation);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var designation = await GetByIdAsync(id);
            if (designation != null)
            {
                _context.Set<Designation>().Remove(designation);
                await _context.SaveChangesAsync();
            }
        }
    }
}
