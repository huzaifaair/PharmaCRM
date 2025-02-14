using CRM_V5_API.NewDB.Entities;
using Microsoft.EntityFrameworkCore;

namespace CRM_V5_API.NewDB.Repositories
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly AppDbContext _context;

        public DoctorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Doctor>> GetAllAsync()
        {
            return await _context.Doctors.ToListAsync();
        }

        public async Task<Doctor?> GetByIdAsync(int id)
        {
            return await _context.Doctors.FindAsync(id);
        }

        //public async Task AddAsync(Doctor doctor)
        //{
        //    await _context.Doctors.AddAsync(doctor);
        //    await _context.SaveChangesAsync();
        //}
        public async Task AddAsync(Doctor doctor)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    await _context.Doctors.AddAsync(doctor);
                    await _context.SaveChangesAsync();

                    // Commit the transaction if all commands succeed
                    await transaction.CommitAsync();
                }
                catch (Exception ex)
                {
                    // Rollback the transaction if any command fails
                    await transaction.RollbackAsync();
                    // Log the exception (consider using a logging framework)
                    Console.WriteLine($"An error occurred: {ex.Message}");
                    // Optionally, rethrow the exception or handle it as needed
                    throw;
                }
            }
        }

        public async Task UpdateAsync(Doctor doctor)
        {
            _context.Doctors.Update(doctor);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor != null)
            {
                _context.Doctors.Remove(doctor);
                await _context.SaveChangesAsync();
            }
        }
    }
}
