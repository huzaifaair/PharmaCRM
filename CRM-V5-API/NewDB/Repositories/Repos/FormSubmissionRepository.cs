using CRM_V5_API.NewDB.Repositories.IRepos;
using Microsoft.EntityFrameworkCore;

public class FormSubmissionRepository : IFormSubmissionRepository
{
    private readonly AppDbContext _context;

    public FormSubmissionRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<PaginatedResponse<FormSubmission>> GetPaginatedFormSubmissionsAsync(int page, int pageSize, int? formId = null)
    {
        var query = _context.FormSubmissions.Include(fs => fs.Form).AsQueryable();

        if (formId.HasValue)
        {
            query = query.Where(fs => fs.FormId == formId.Value);
        }

        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        var data = await query
            .OrderBy(fs => fs.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginatedResponse<FormSubmission>
        {
            CurrentPage = page,
            TotalPages = totalPages,
            PageSize = pageSize,
            TotalCount = totalCount,
            Data = data
        };
    }

    public async Task<FormSubmission?> GetFormSubmissionByIdAsync(int id)
    {
        return await _context.FormSubmissions
            .Include(fs => fs.Form)
            .FirstOrDefaultAsync(fs => fs.Id == id);
    }

    public async Task<FormSubmission> CreateAsync(FormSubmission formSubmission)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            _context.FormSubmissions.Add(formSubmission);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return formSubmission;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<FormSubmission?> UpdateAsync(FormSubmission formSubmission)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var existingSubmission = await _context.FormSubmissions.FindAsync(formSubmission.Id);
            if (existingSubmission == null) return null;

            // Update fields
            existingSubmission.FormId = formSubmission.FormId;
            existingSubmission.CreatedBy = formSubmission.CreatedBy;
            existingSubmission.CreatedAt = formSubmission.CreatedAt;
            existingSubmission.DeletedAt = formSubmission.DeletedAt;
            existingSubmission.EntityId = formSubmission.EntityId;
            existingSubmission.SubmittedBy = formSubmission.SubmittedBy;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return existingSubmission;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var formSubmission = await _context.FormSubmissions.FindAsync(id);
            if (formSubmission == null) return false;

            _context.FormSubmissions.Remove(formSubmission);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

}
