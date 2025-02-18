using CRM_V5_API.NewDB.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Transactions;

namespace CRM_V5_API.NewDB.Repositories
{
    public class DoctorLocationRepository : IDoctorLocationRepository
    {
        private readonly AppDbContext _context;

        public DoctorLocationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DoctorLocation>> GetAllAsync()
        {
            return await _context.Set<DoctorLocation>().ToListAsync();
        }

        public async Task<DoctorLocation?> GetByIdAsync(int id)
        {
            return await _context.Set<DoctorLocation>().FindAsync(id);
        }

        public async Task AddAsync(DoctorLocation doctorLocation)
        {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            await _context.Set<DoctorLocation>().AddAsync(doctorLocation);
            await _context.SaveChangesAsync();
            transaction.Complete();
        }

        public async Task UpdateAsync(DoctorLocation doctorLocation)
        {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            _context.Set<DoctorLocation>().Update(doctorLocation);
            await _context.SaveChangesAsync();
            transaction.Complete();
        }

        public async Task DeleteAsync(int id)
        {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            var doctorLocation = await GetByIdAsync(id);
            if (doctorLocation != null)
            {
                _context.Set<DoctorLocation>().Remove(doctorLocation);
                await _context.SaveChangesAsync();
            }
            transaction.Complete();
        }
    }
}
