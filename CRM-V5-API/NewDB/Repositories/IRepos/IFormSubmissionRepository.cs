namespace CRM_V5_API.NewDB.Repositories.IRepos
{
    public interface IFormSubmissionRepository
    {
        //Task<PaginatedResponse<FormSubmission>> GetPaginatedFormSubmissionsAsync(int page, int pageSize);
        Task<PaginatedResponse<FormSubmission>> GetPaginatedFormSubmissionsAsync(
                    int page,
                    int pageSize,
                    int? formId = null,
                    string? fieldValueFilter = null);

        Task<FormSubmission?> GetFormSubmissionByIdAsync(int id);

        Task<FormSubmission> CreateAsync(FormSubmission formSubmission);
        Task<FormSubmission?> UpdateAsync(FormSubmission formSubmission);
        Task<bool> DeleteAsync(int id);


    }
}
