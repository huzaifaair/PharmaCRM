using AutoMapper;
using CRM_V5_API.NewDB.Dtos;
using CRM_V5_API.NewDB.Entities;

public class FormService
{
    private readonly IFormRepository _formRepository;
    private readonly IMapper _mapper;

    public FormService(IFormRepository formRepository, IMapper mapper)
    {
        _formRepository = formRepository;
        _mapper = mapper;
    }

    //public async Task<IEnumerable<FormDto>> GetAllFormsAsync()
    //{
    //    var forms = await _formRepository.GetAllFormsAsync();
    //    return _mapper.Map<IEnumerable<FormDto>>(forms);
    //}

    //public async Task<FormDto?> GetFormByIdAsync(int id)
    //{
    //    var form = await _formRepository.GetFormByIdAsync(id);
    //    return _mapper.Map<FormDto?>(form);
    //}
    public async Task<PaginatedResponse<FormDto>> GetPaginatedFormsAsync(int page, int pageSize)
    {
        var result = await _formRepository.GetPaginatedFormsAsync(page, pageSize);

        return new PaginatedResponse<FormDto>
        {
            CurrentPage = result.CurrentPage,
            TotalPages = result.TotalPages,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount,
            Data = _mapper.Map<IEnumerable<FormDto>>(result.Data)
        };
    }

    // Fetch a single form by ID
    public async Task<FormDto?> GetFormByIdAsync(int id)
    {
        var form = await _formRepository.GetFormByIdAsync(id);
        return _mapper.Map<FormDto?>(form);
    }

    public async Task AddFormAsync(FormDto formDto)
    {
        var form = _mapper.Map<Form>(formDto);
        await _formRepository.AddFormAsync(form);
    }

    public async Task UpdateFormAsync(int id, FormDto formDto)
    {
        var existingForm = await _formRepository.GetFormByIdAsync(id);
        if (existingForm == null)
        {
            throw new KeyNotFoundException("Form not found");
        }

        _mapper.Map(formDto, existingForm);
        await _formRepository.UpdateFormAsync(existingForm);
    }

    public async Task DeleteFormAsync(int id)
    {
        await _formRepository.DeleteFormAsync(id);
    }
}
