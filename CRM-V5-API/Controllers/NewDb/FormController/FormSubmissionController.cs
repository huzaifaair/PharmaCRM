using CRM_V5_API.NewDB.Dtos;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/forms/{formId}/submissions")]
public class FormSubmissionsController : ControllerBase
{
    private readonly FormSubmissionService _service;

    public FormSubmissionsController(FormSubmissionService service)
    {
        _service = service;
    }

    // Get paginated submissions for a specific form
    //[HttpGet]
    //public async Task<IActionResult> GetPaginatedFormSubmissions(
    //  int formId,
    //  [FromQuery] int page = 1,
    //  [FromQuery] int pageSize = 10,
    //  [FromQuery] string[]? include = null)
    //{
    //    if (page <= 0 || pageSize <= 0)
    //    {
    //        return BadRequest(new
    //        {
    //            success = false,
    //            message = "Page and pageSize must be greater than 0."
    //        });
    //    }

    //    var result = await _service.GetPaginatedFormSubmissionsAsync(page, pageSize, formId, include);

    //    if (result == null || !result.Data.Any())
    //    {
    //        return NotFound(new
    //        {
    //            success = false,
    //            message = $"No submissions found for form with ID {formId}."
    //        });
    //    }

    //    return Ok(new
    //    {
    //        success = true,
    //        data = new
    //        {
    //            current_page = result.CurrentPage,
    //            total_pages = result.TotalPages,
    //            page_size = result.PageSize,
    //            total_count = result.TotalCount,
    //            submissions = result.Data.Select(fs => new
    //            {
    //                id = fs.Id,
    //                form_id = fs.FormId,
    //                created_by = fs.CreatedBy,
    //                created_at = fs.CreatedAt,
    //                deleted_at = fs.DeletedAt,
    //                entity_id = fs.EntityId,
    //                submitted_by = fs.SubmittedBy,
    //                form = new
    //                {
    //                    id = fs.Form?.Id,
    //                    name = fs.Form?.FormName,
    //                    type = fs.Form?.Type
    //                },
    //                data = include != null && include.Contains("data")
    //                    ? fs.FormSubmissionData.Select(d => new
    //                    {
    //                        field_id = d.FieldId,
    //                        field_value = d.FieldValue,
    //                        user_id = d.UserId
    //                    })
    //                    : null
    //            })
    //        }
    //    });
    //}

    // Get a specific submission by ID for a specific form

    [HttpGet]
    public async Task<IActionResult> GetPaginatedFormSubmissions(
  int formId,
  [FromQuery] int page = 1,
  [FromQuery] int pageSize = 10,
  [FromQuery] string? fieldValueFilter = null // Add this parameter
)
    {
        if (page <= 0 || pageSize <= 0)
        {
            return BadRequest(new
            {
                success = false,
                message = "Page and pageSize must be greater than 0."
            });
        }

        var result = await _service.GetPaginatedFormSubmissionsAsync(page, pageSize, formId, fieldValueFilter);

        if (result == null || !result.Data.Any())
        {
            return NotFound(new
            {
                success = false,
                message = $"No submissions found for form with ID {formId}."
            });
        }

        return Ok(result);
    }


    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetFormSubmissionById(int formId, int id)
    {
        var formSubmission = await _service.GetFormSubmissionByIdAsync(id);

        if (formSubmission == null || formSubmission.FormId != formId)
        {
            return NotFound(new
            {
                success = false,
                message = $"Form submission with ID {id} not found for form with ID {formId}."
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
                submitted_by = formSubmission.SubmittedBy
            }
        };

        return Ok(singleResponse);
    }

    // Create a new submission for a specific form
    [HttpPost]
    public async Task<IActionResult> Create(int formId, FormSubmissionDto dto)
    {
        if (dto.FormId != formId)
        {
            return BadRequest(new { success = false, message = "Form ID mismatch." });
        }

        var created = await _service.CreateAsync(dto);

        return Ok(new
        {
            success = true,
            data = created
        });
    }

    // Update a specific submission
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int formId, int id, FormSubmissionDto dto)
    {
        if (id != dto.Id || dto.FormId != formId)
        {
            return BadRequest(new { success = false, message = "ID or Form ID mismatch." });
        }

        var updated = await _service.UpdateAsync(dto);
        if (updated == null)
        {
            return NotFound(new { success = false, message = "Form submission not found." });
        }

        return Ok(new { success = true, data = updated });
    }

    // Delete a specific submission
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int formId, int id)
    {
        var formSubmission = await _service.GetFormSubmissionByIdAsync(id);
        if (formSubmission == null || formSubmission.FormId != formId)
        {
            return NotFound(new
            {
                success = false,
                message = $"Form submission with ID {id} not found for form with ID {formId}."
            });
        }

        var deleted = await _service.DeleteAsync(id);
        if (!deleted)
        {
            return StatusCode(500, new { success = false, message = "Failed to delete the form submission." });
        }

        return NoContent();
    }
}
