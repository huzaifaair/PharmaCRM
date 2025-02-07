using CRM_V5_API.NewDB.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IFormRepository
{
    // Get a paginated list of forms
    Task<PaginatedResponse<Form>> GetPaginatedFormsAsync(int page, int pageSize);

    // Get a form by its ID
    Task<Form?> GetFormByIdAsync(int id);

    // Add a new form
    Task AddFormAsync(Form form);

    // Update an existing form
    Task UpdateFormAsync(Form form);

    // Delete a form by its ID
    Task DeleteFormAsync(int id);
}
