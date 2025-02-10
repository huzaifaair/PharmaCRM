using CRM_V5_API.NewDB.Dtos;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/forms/submissions")]
public class FormSubmissionsController : ControllerBase
{
    private readonly FormSubmissionService _service;

    public FormSubmissionsController(FormSubmissionService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetPaginatedFormSubmissions([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] int? formId = null)
    {
        if (page <= 0 || pageSize <= 0)
        {
            return BadRequest(new
            {
                success = false,
                message = "Page and pageSize must be greater than 0."
            });
        }

        var result = await _service.GetPaginatedFormSubmissionsAsync(page, pageSize, formId);

        var paginatedResponse = new
        {
            success = true,
            data = new
            {
                current_page = result.CurrentPage,
                total_pages = result.TotalPages,
                page_size = result.PageSize,
                total_count = result.TotalCount,
                data = result.Data.Select(fs => new
                {
                    id = fs.Id,
                    form_id = fs.FormId,
                    created_by = fs.CreatedBy,
                    created_at = fs.CreatedAt,
                    deleted_at = fs.DeletedAt,
                    entity_id = fs.EntityId,
                    submitted_by = fs.SubmittedBy,
                    form = formId.HasValue
                        ? new
                        {
                            form_id = fs.Form?.Id,
                            form_name = fs.Form?.FormName,
                            form_type = fs.Form?.Type
                        }
                        : null
                })
            }
        };

        return Ok(paginatedResponse);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetFormSubmissionById(int id)
    {
        var formSubmission = await _service.GetFormSubmissionByIdAsync(id);
        if (formSubmission == null)
        {
            return NotFound(new
            {
                success = false,
                message = "Form submission not found."
            });
        }

        var singleResponse = new
        {
            success = true,
            data = new
            {
                id = formSubmission.Id,
                form_id = formSubmission.FormId,
                created_by = formSubmission.CreatedBy,
                created_at = formSubmission.CreatedAt,
                deleted_at = formSubmission.DeletedAt,
                entity_id = formSubmission.EntityId,
                submitted_by = formSubmission.SubmittedBy,
                form = new
                {
                    form_id = formSubmission.Form?.Id,
                    form_name = formSubmission.Form?.FormName,
                    form_type = formSubmission.Form?.Type
                }
            }
        };

        return Ok(singleResponse);
    }

    [HttpPost]
    public async Task<IActionResult> Create(FormSubmissionDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return Ok(new
        {
            success = true,
            data = created
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, FormSubmissionDto dto)
    {
        if (id != dto.Id) return BadRequest("ID mismatch");

        var updated = await _service.UpdateAsync(dto);
        if (updated == null) return NotFound();

        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound();

        return NoContent();
    }
}
