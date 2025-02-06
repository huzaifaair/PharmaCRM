using CRM_V5_API.NewDB.Repositories.IRepos;
using Microsoft.EntityFrameworkCore;

public class FormSubmissionRepository : IFormSubmissionRepository
{
    private readonly AppDbContext _context;

    public FormSubmissionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedResponse<FormSubmission>> GetPaginatedFormSubmissionsAsync(int page, int pageSize)
    {
        var totalCount = await _context.FormSubmissions.CountAsync();

        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        var data = await _context.FormSubmissions
            .Include(fs => fs.Form)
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

}
