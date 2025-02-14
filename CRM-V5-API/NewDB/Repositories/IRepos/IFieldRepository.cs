namespace CRM_V5_API.NewDB.Repositories.IRepos
{
    public interface IFieldRepository
    {
        // Get a paginated list of forms
        Task<PaginatedResponse<Field>> GetPaginatedFieldAsync(int page, int pageSize);

        Task<Field?> GetFieldByIdAsync(int id);

        Task AddFieldAsync(Field field);

        Task UpdateFieldsync(Field field);

        // Delete a form by its ID
        Task DeleteFieldAsync(int id);
    }
}
