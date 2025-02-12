using CRM_V5_API.NewDB.Dtos;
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
    public async Task<PaginatedResponse<FormSubmission>> GetPaginatedFormSubmissionsAsync(int page,int pageSize,int? formId = null,string? fieldValueFilter = null )
    {
        return await _repository.GetPaginatedFormSubmissionsAsync(page, pageSize, formId, fieldValueFilter);
    }



    public async Task<FormSubmission?> GetFormSubmissionByIdAsync(int id)
        {
             return await _repository.GetFormSubmissionByIdAsync(id);
        }
    //public async Task<FormSubmissionDto> CreateAsync(FormSubmissionDto dto)
    //{
    //var entity = new FormSubmission
    //{
    //    FormId = dto.FormId,
    //    CreatedBy = dto.CreatedBy,
    //    CreatedAt = dto.CreatedAt ?? DateTime.UtcNow,
    //    DeletedAt = dto.DeletedAt,
    //    EntityId = dto.EntityId,
    //    SubmittedBy = dto.SubmittedBy
    //};

    //var created = await _repository.CreateAsync(entity);
    //return new FormSubmissionDto
    //{
    //    Id = created.Id,
    //    FormId = created.FormId,
    //    CreatedBy = created.CreatedBy,
    //    CreatedAt = created.CreatedAt,
    //    DeletedAt = created.DeletedAt,
    //    EntityId = created.EntityId,
    //    SubmittedBy = created.SubmittedBy
    //};
    //}
    public async Task<FormSubmissionDto> CreateAsync(FormSubmissionDto dto)
    {
        var formSubmission = new FormSubmission
        {
            FormId = dto.FormId,
            CreatedBy = dto.CreatedBy,
            CreatedAt = dto.CreatedAt ?? DateTime.UtcNow,
            DeletedAt = dto.DeletedAt,
            EntityId = dto.EntityId,
            SubmittedBy = dto.SubmittedBy,
            FormSubmissionData = dto.FormSubmissionData.Select(data => new FormSubmissionData
            {
                FieldId = data.FieldId,
                FieldValue = data.FieldValue,
                UserId = data.UserId
            }).ToList()
        };

        var created = await _repository.CreateAsync(formSubmission);

        return new FormSubmissionDto
        {
            Id = created.Id,
            FormId = created.FormId,
            CreatedBy = created.CreatedBy,
            CreatedAt = created.CreatedAt,
            DeletedAt = created.DeletedAt,
            EntityId = created.EntityId,
            SubmittedBy = created.SubmittedBy,
            FormSubmissionData = created.FormSubmissionData.Select(data => new FormSubmissionDataDto
            {
                FieldId = data.FieldId,
                FieldValue = data.FieldValue,
                UserId = data.UserId
            }).ToList()
        };
    }


    public async Task<FormSubmission?> UpdateAsync(FormSubmissionDto dto)
    {
        var existingSubmission = await _repository.UpdateAsync(new FormSubmission
        {
            Id = dto.Id,
            FormId = dto.FormId,
            CreatedBy = dto.CreatedBy,
            CreatedAt = dto.CreatedAt,
            DeletedAt = dto.DeletedAt,
            EntityId = dto.EntityId,
            SubmittedBy = dto.SubmittedBy
        });

        return existingSubmission;
    }


    public async Task<bool> DeleteAsync(int id)
       {
        return await _repository.DeleteAsync(id);
       }


    }

