using CRM_V5_API.NewDB.Repositories.IRepos;
using Microsoft.EntityFrameworkCore;

public class FormSubmissionRepository : IFormSubmissionRepository
{
    private readonly AppDbContext _context;

    public FormSubmissionRepository(AppDbContext context)
    {
        _context = context;
    }
    //public async Task<PaginatedResponse<FormSubmission>> GetPaginatedFormSubmissionsAsync(
    //    int page,
    //    int pageSize,
    //    int? formId = null,
    //    string[]? include = null)
    //{
    //    var query = _context.FormSubmissions.AsQueryable();

    //    // Include related Form data
    //    query = query.Include(fs => fs.Form);

    //    // Conditionally include FormSubmissionData if "data" is in the include parameter
    //    if (include != null && include.Contains("data"))
    //    {
    //        query = query.Include(fs => fs.FormSubmissionData);
    //    }

    //    if (formId.HasValue)
    //    {
    //        query = query.Where(fs => fs.FormId == formId.Value);
    //    }

    //    var totalCount = await query.CountAsync();
    //    var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

    //    var data = await query
    //        .OrderBy(fs => fs.Id)
    //        .Skip((page - 1) * pageSize)
    //        .Take(pageSize)
    //        .ToListAsync();

    //    return new PaginatedResponse<FormSubmission>
    //    {
    //        CurrentPage = page,
    //        TotalPages = totalPages,
    //        PageSize = pageSize,
    //        TotalCount = totalCount,
    //        Data = data
    //    };
    //}


    //public async Task<PaginatedResponse<FormSubmission>> GetPaginatedFormSubmissionsAsync( int page,int pageSize, int? formId = null, string? fieldValueFilter = null) // Only filter by field_value)
    //{
    //    var query = _context.FormSubmissions.AsQueryable();

    //    // Include related Form data
    //    query = query.Include(fs => fs.Form);

    //    // Filter by formId if provided
    //    if (formId.HasValue)
    //    {
    //        query = query.Where(fs => fs.FormId == formId.Value);
    //    }

    //    // Filter by field_value in FormSubmissionData if provided
    //    if (!string.IsNullOrEmpty(fieldValueFilter))
    //    {
    //        query = query.Where(fs => fs.FormSubmissionData.Any(fsd => fsd.FieldValue.Contains(fieldValueFilter)));
    //    }

    //    var totalCount = await query.CountAsync();
    //    var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

    //    var data = await query
    //        .OrderBy(fs => fs.Id)
    //        .Skip((page - 1) * pageSize)
    //        .Take(pageSize)
    //        .ToListAsync();

    //    return new PaginatedResponse<FormSubmission>
    //    {
    //        CurrentPage = page,
    //        TotalPages = totalPages,
    //        PageSize = pageSize,
    //        TotalCount = totalCount,
    //        Data = data
    //    };
    //}


    public async Task<PaginatedResponse<FormSubmission>> GetPaginatedFormSubmissionsAsync(
int page,
int pageSize,
int? formId = null,
string? fieldValueFilter = null // Filter for searching field_value
)
    {
        // Query base for form submissions
        var query = _context.FormSubmissions.AsQueryable();

        // Join with FormSubmissionData to enable filtering by any field value
        if (!string.IsNullOrEmpty(fieldValueFilter))
        {
            //query = query.Where(fs =>
            //    fs.FormSubmissionData.Any(fsd => EF.Functions.Like(fsd.FieldValue, $"%{fieldValueFilter}%")));

            query = query.Include(fs =>
                fs.FormSubmissionData.Where(fsd => EF.Functions.Like(fsd.FieldValue ?? "", $"%{fieldValueFilter}%")));
        }

        // Filter by formId if provided
        if (formId.HasValue)
        {
            query = query.Where(fs => fs.FormId == formId.Value);
        }

        // Get total count for pagination
        var totalCount = await query.CountAsync();

        // Calculate total pages
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        // Fetch the paginated data

        var data = await query
            .Include(fs => fs.Form) // Include the Form for each submission
            .OrderBy(fs => fs.Id)   // Order by Id
            .Skip((page - 1) * pageSize) // Skip records for pagination
            .Take(pageSize) // Take only the required number of records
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

    //public async Task<FormSubmission> CreateAsync(FormSubmission formSubmission)
    //{
    //    using var transaction = await _context.Database.BeginTransactionAsync();
    //    try
    //    {
    //        _context.FormSubmissions.Add(formSubmission);
    //        await _context.SaveChangesAsync();
    //        await transaction.CommitAsync();
    //        return formSubmission;
    //    }
    //    catch
    //    {
    //        await transaction.RollbackAsync();
    //        throw;
    //    }
    //}
    public async Task<FormSubmission> CreateAsync(FormSubmission formSubmission)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            _context.FormSubmissions.Add(formSubmission);

            // Save FormSubmission along with its related FormSubmissionData
            if (formSubmission.FormSubmissionData.Any())
            {
                _context.FormSubmissionData.AddRange(formSubmission.FormSubmissionData);
            }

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
