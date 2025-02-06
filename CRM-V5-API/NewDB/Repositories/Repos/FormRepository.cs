using CRM_V5_API.NewDB.Entities;
using Microsoft.EntityFrameworkCore;

public class FormRepository : IFormRepository
{
    private readonly AppDbContext _context;

    public FormRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedResponse<Form>> GetPaginatedFormsAsync(int page, int pageSize)
    {
        var totalCount = await _context.Forms.CountAsync();

        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        var data = await _context.Forms
            .Include(f => f.FormFields)
            .OrderBy(f => f.Id) // You can adjust the sorting logic as needed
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

    // Get a form by its ID
    public async Task<Form?> GetFormByIdAsync(int id)
    {
        return await _context.Forms
            .Include(f => f.FormFields)
            .Include(f => f.FormSubmissions)
            .FirstOrDefaultAsync(f => f.Id == id);
    }


    public async Task AddFormAsync(Form form)
    {
        await _context.Forms.AddAsync(form);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateFormAsync(Form form)
    {
        _context.Forms.Update(form);
        await _context.SaveChangesAsync();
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
