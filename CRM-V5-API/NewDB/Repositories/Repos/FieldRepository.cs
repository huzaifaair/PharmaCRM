using CRM_V5_API.NewDB.Repositories.IRepos;
using Microsoft.EntityFrameworkCore;

namespace CRM_V5_API.NewDB.Repositories.Repos
{
    public class FieldRepository : IFieldRepository
    {
        private readonly AppDbContext _context;

        public FieldRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<PaginatedResponse<Field>> GetPaginatedFieldAsync(int page, int pageSize)
        
        {
            var totalCount = await _context.Fields.CountAsync();

            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var data = await _context.Fields
                .Include(f => f.FormFields)
                .OrderBy(f => f.Id) // You can adjust the sorting logic as needed
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedResponse<Field>
            {
                CurrentPage = page,
                TotalPages = totalPages,
                PageSize = pageSize,
                TotalCount = totalCount,
                Data = data
            };
        }
        
        public async Task<Field?> GetFieldByIdAsync(int id)
        {
            return await _context.Fields
           .Include(f => f.FormFields)
           .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task AddFieldAsync(Field field)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.Fields.AddAsync(field);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

            }
            catch (Exception)
            {

                await transaction.RollbackAsync(); // Rollback in case of an error
                throw; // Rethrow the exception to be handled at a higher level

            }
        }
        public async Task UpdateFieldsync(Field field)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Fields.Update(field);
                await _context.SaveChangesAsync(); // Apply updates to the database

                await transaction.CommitAsync(); // Commit transaction if successful

            }
            catch (Exception)
            {


                await transaction.RollbackAsync(); // Rollback in case of an error
                throw; // Rethrow to propagate the error
            }

        }

        public async Task DeleteFieldAsync(int id)
        {
            var fields = await _context.Fields.FindAsync(id);
            if (fields != null)
            {
                _context.Fields.Remove(fields);
                await _context.SaveChangesAsync();
            }
        }

    

    }
}
