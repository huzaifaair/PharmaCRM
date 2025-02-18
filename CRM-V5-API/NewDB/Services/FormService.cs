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
    //public async Task<PaginatedResponse<FormDto>> GetPaginatedFormsAsync(int page, int pageSize)
    //{
    //    var result = await _formRepository.GetPaginatedFormsAsync(page, pageSize);

    //    return new PaginatedResponse<FormDto>
    //    {
    //        CurrentPage = result.CurrentPage,
    //        TotalPages = result.TotalPages,
    //        PageSize = result.PageSize,
    //        TotalCount = result.TotalCount,
    //        Data = _mapper.Map<IEnumerable<FormDto>>(result.Data)
    //    };
    //}
    public async Task<PaginatedResponse<FormDto>> GetPaginatedFormsAsync(int page, int pageSize)
    {
        var result = await _formRepository.GetPaginatedFormsAsync(page, pageSize);

        // Map the Form entities to FormDto, including fields
        var formDtos = result.Data.Select(form => new FormDto
        {
            FormName = form.FormName,
            Type = form.Type,
            Fields = form.FormFields.Select(ff => new FieldDto
            {
                Id = ff.Id,
                FieldName = ff.Field.FieldName,
                FieldType = ff.Field.FieldType
            }).ToList()
        });

        return new PaginatedResponse<FormDto>
        {
            CurrentPage = result.CurrentPage,
            TotalPages = result.TotalPages,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount,
            Data = formDtos
        };
    }
    // Fetch a single form by ID
    public async Task<FormDto?> GetFormByIdAsync(int id)
    {
        var form = await _formRepository.GetFormByIdAsync(id);

        if (form == null)
            return null;

        return new FormDto
        {
            FormName = form.FormName,
            Type = form.Type,
            Fields = form.FormFields.Select(ff => new FieldDto
            {
                Id = ff.Id,
                FieldName = ff.Field.FieldName,
                FieldType = ff.Field.FieldType
            }).ToList()
        };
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
