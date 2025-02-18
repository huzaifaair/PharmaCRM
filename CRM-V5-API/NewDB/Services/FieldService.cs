using AutoMapper;
using CRM_V5_API.NewDB.Dtos;
using CRM_V5_API.NewDB.Repositories.IRepos;

namespace CRM_V5_API.NewDB.Services
{
    public class FieldService
    {

        private readonly IFieldRepository _fieldepository;
        private readonly IMapper _mapper;

        public FieldService(IFieldRepository fieldRepository, IMapper mapper)
        {
            _fieldepository = fieldRepository;
            _mapper = mapper;
        }
        public async Task<PaginatedResponse<FieldDto>> GetPaginatedFormsAsync(int page, int pageSize)
        {
            var result = await _fieldepository.GetPaginatedFieldAsync(page, pageSize);

            return new PaginatedResponse<FieldDto>
            {
                CurrentPage = result.CurrentPage,
                TotalPages = result.TotalPages,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount,
                Data = _mapper.Map<IEnumerable<FieldDto>>(result.Data)
            };
        }

        // Fetch a single form by ID
        public async Task<FieldDto?> GetFormByIdAsync(int id)
        {
            var field = await _fieldepository.GetFieldByIdAsync(id);
            return _mapper.Map<FieldDto?>(field);
        }

        public async Task AddFormAsync(FieldDto fieldDto)
        {
            var field = _mapper.Map<Field>(fieldDto);
            await _fieldepository.AddFieldAsync(field);
        }

        public async Task UpdateFormAsync(int id, FieldDto fieldDto)
        {
            var existingField = await _fieldepository.GetFieldByIdAsync(id);
            if (existingField == null)
            {
                throw new KeyNotFoundException("Form not found");
            }

            _mapper.Map(fieldDto, existingField);
            await _fieldepository.UpdateFieldsync(existingField);
        }

        public async Task DeleteFormAsync(int id)
        {
            await _fieldepository.DeleteFieldAsync(id);
        }
    }
}
