using CRM_V5_API.NewDB.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CRM_V5_API.NewDB.Repositories
{
    public class QualificationRepository : IQualificationRepository
    {
        private readonly AppDbContext _context; // Use your actual DbContext class

        public QualificationRepository(AppDbContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<Qualification>> GetAllAsync()
        {
            return await _context.Set<Qualification>().ToListAsync();
        }

        public async Task<Qualification?> GetByIdAsync(int id)
        {
            return await _context.Set<Qualification>().FindAsync(id);
        }

        public async Task AddAsync(Qualification qualification)
        {
            // Begin a transaction
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Add the qualification to the context
                await _context.Set<Qualification>().AddAsync(qualification);

                // Save changes to the database
                await _context.SaveChangesAsync();

                // Commit the transaction
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                // Rollback the transaction if an error occurs
                await transaction.RollbackAsync();
                throw ex; // Rethrow the exception after rollback
            }
        }


        public async Task UpdateAsync(Qualification qualification)
        {
            _context.Set<Qualification>().Update(qualification);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var qualification = await GetByIdAsync(id);
            if (qualification != null)
            {
                _context.Set<Qualification>().Remove(qualification);
                await _context.SaveChangesAsync();
            }
        }
    }
}
