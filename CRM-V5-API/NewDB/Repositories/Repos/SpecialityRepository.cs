using CRM_V5_API.NewDB.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Transactions;

namespace CRM_V5_API.NewDB.Repositories
{
    public class SpecialityRepository : ISpecialityRepository
    {
        private readonly AppDbContext _context;

        public SpecialityRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Speciality>> GetAllAsync()
        {
            return await _context.Set<Speciality>().ToListAsync();
        }

        public async Task<Speciality?> GetByIdAsync(int id)
        {
            return await _context.Set<Speciality>().FindAsync(id);
        }

        public async Task AddAsync(Speciality speciality)
        {
            try
            {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            await _context.Set<Speciality>().AddAsync(speciality);
            await _context.SaveChangesAsync();
            transaction.Complete();

            }catch(Exception ex )
            {
                throw ex;
            }
        }

        public async Task UpdateAsync(Speciality speciality)
        {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            _context.Set<Speciality>().Update(speciality);
            await _context.SaveChangesAsync();
            transaction.Complete();
        }

        public async Task DeleteAsync(int id)
        {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            var speciality = await GetByIdAsync(id);
            if (speciality != null)
            {
                _context.Set<Speciality>().Remove(speciality);
                await _context.SaveChangesAsync();
            }
            transaction.Complete();
        }
    }
}
