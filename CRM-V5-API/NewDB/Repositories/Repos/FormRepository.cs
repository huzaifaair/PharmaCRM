using CRM_V5_API.NewDB.Entities;
using Microsoft.EntityFrameworkCore;

public class FormRepository : IFormRepository
{
    private readonly AppDbContext _context;

    public FormRepository(AppDbContext context)
    {
        _context = context;
    }

    //public async Task<PaginatedResponse<Form>> GetPaginatedFormsAsync(int page, int pageSize)
    //{
    //    var totalCount = await _context.Forms.CountAsync();

    //    var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

    //    var data = await _context.Forms
    //        .Include(f => f.FormFields)
    //        .OrderBy(f => f.Id) // You can adjust the sorting logic as needed
    //        .Skip((page - 1) * pageSize) 
    //        .Take(pageSize)
    //        .ToListAsync();

    //    return new PaginatedResponse<Form>
    //    {
    //        CurrentPage = page,
    //        TotalPages = totalPages,
    //        PageSize = pageSize,
    //        TotalCount = totalCount,
    //        Data = data
    //    };
    //}
    public async Task<PaginatedResponse<Form>> GetPaginatedFormsAsync(int page, int pageSize)
    {
        var totalCount = await _context.Forms.CountAsync();

        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        var data = await _context.Forms
            .Include(f => f.FormFields)
                .ThenInclude(ff => ff.Field) // Load related Field data through FormFields pivot table
            .OrderBy(f => f.Id) // Adjust sorting logic as needed
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginatedResponse<Form>
        {
            CurrentPage = page,
            TotalPages = totalPages,
            PageSize = pageSize,
            TotalCount = totalCount,
            Data = data
        };
    }

    //public async Task<Form?> GetFormByIdAsync(int id)
    //{
    //    return await _context.Forms
    //        .Include(f => f.FormFields)
    //            .ThenInclude(ff => ff.Field) // Include related Field data
    //        .Include(f => f.FormSubmissions) // Keeping FormSubmissions if needed
    //        .FirstOrDefaultAsync(f => f.Id == id);
    //}
    public async Task<Form?> GetFormByIdAsync(int id)
    {
        return await _context.Forms
            .Include(f => f.FormFields)
                .ThenInclude(ff => ff.Field) // Include related Field data
            .FirstOrDefaultAsync(f => f.Id == id);
    }



    public async Task AddFormAsync(Form form)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            await _context.Forms.AddAsync(form);
            await _context.SaveChangesAsync(); // Save changes to the database

            await transaction.CommitAsync(); // Commit transaction if successful
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(); // Rollback in case of an error
            throw; // Rethrow the exception to be handled at a higher level
        }
    }


    public async Task UpdateFormAsync(Form form)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            _context.Forms.Update(form);
            await _context.SaveChangesAsync(); // Apply updates to the database

            await transaction.CommitAsync(); // Commit transaction if successful
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(); // Rollback in case of an error
            throw; // Rethrow to propagate the error
        }
    }


    public async Task DeleteFormAsync(int id)
    {
        var form = await _context.Forms.FindAsync(id);
        if (form != null)
        {
            _context.Forms.Remove(form);
            await _context.SaveChangesAsync();
        }
    }
}
