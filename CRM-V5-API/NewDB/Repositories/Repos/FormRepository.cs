using CRM_V5_API.NewDB.Entities;
using Microsoft.EntityFrameworkCore;

public class FormRepository : IFormRepository
{
    private readonly AppDbContext _context;

    public FormRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Form>> GetAllFormsAsync()
    {
        return await _context.Forms.Include(f => f.FormFields).ToListAsync();
    }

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
