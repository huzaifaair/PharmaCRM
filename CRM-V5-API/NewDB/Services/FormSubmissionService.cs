    using CRM_V5_API.NewDB.Repositories.IRepos;

    public class FormSubmissionService
    {
        private readonly IFormSubmissionRepository _repository;

        public FormSubmissionService(IFormSubmissionRepository repository)
        {
            _repository = repository;
        }

    //public async Task<PaginatedResponse<FormSubmission>> GetPaginatedFormSubmissionsAsync(int page, int pageSize)
    //{
    //    return await _repository.GetPaginatedFormSubmissionsAsync(page, pageSize);
    //}
    public async Task<PaginatedResponse<FormSubmission>> GetPaginatedFormSubmissionsAsync(int page, int pageSize, int? formId = null)
    {
        return await _repository.GetPaginatedFormSubmissionsAsync(page, pageSize, formId);
    }

    public async Task<FormSubmission?> GetFormSubmissionByIdAsync(int id)
        {
            return await _repository.GetFormSubmissionByIdAsync(id);
        }

    }
