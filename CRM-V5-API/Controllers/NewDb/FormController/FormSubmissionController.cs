using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class FormSubmissionsController : ControllerBase
{
    private readonly FormSubmissionService _service;

    public FormSubmissionsController(FormSubmissionService service)
    {
        _service = service;
    }
    //[HttpGet("paginated")]
    //public async Task<IActionResult> GetPaginatedFormSubmissions([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] int? id = null, [FromQuery] int? formId = null)
    //{
    //    if (id.HasValue)
    //    {
    //        // Fetch a single object by its ID
    //        var formSubmission = await _service.GetFormSubmissionByIdAsync(id.Value);
    //        if (formSubmission == null)
    //        {
    //            return NotFound(new
    //            {
    //                success = false,
    //                message = "Form submission not found."
    //            });
    //        }

    //        var singleResponse = new
    //        {
    //            success = true,
    //            data = new
    //            {
    //                id = formSubmission.Id,
    //                form_id = formSubmission.FormId,
    //                created_by = formSubmission.CreatedBy,
    //                created_at = formSubmission.CreatedAt,
    //                deleted_at = formSubmission.DeletedAt,
    //                entity_id = formSubmission.EntityId,
    //                submitted_by = formSubmission.SubmittedBy,
    //                form = formId.HasValue
    //                    ? new
    //                    {
    //                        form_id = formSubmission.Form?.Id,
    //                        form_name = formSubmission.Form?.FormName,
    //                        form_type = formSubmission.Form?.Type
    //                    }
    //                    : null
    //            }
    //        };

    //        return Ok(singleResponse);
    //    }

    //    if (page <= 0 || pageSize <= 0)
    //    {
    //        return BadRequest(new
    //        {
    //            success = false,
    //            message = "Page and pageSize must be greater than 0."
    //        });
    //    }

    //    var result = await _service.GetPaginatedFormSubmissionsAsync(page, pageSize);

    //    var paginatedResponse = new
    //    {
    //        success = true,
    //        data = new
    //        {
    //            current_page = result.CurrentPage,
    //            total_pages = result.TotalPages,
    //            page_size = result.PageSize,
    //            total_count = result.TotalCount,
    //            data = result.Data.Select(fs => new
    //            {
    //                id = fs.Id,
    //                form_id = fs.FormId,
    //                created_by = fs.CreatedBy,
    //                created_at = fs.CreatedAt,
    //                deleted_at = fs.DeletedAt,
    //                entity_id = fs.EntityId,
    //                submitted_by = fs.SubmittedBy,
    //                form = formId.HasValue
    //                    ? new
    //                    {
    //                        form_id = fs.Form?.Id,
    //                        form_name = fs.Form?.FormName,
    //                        form_type = fs.Form?.Type
    //                    }
    //                    : null
    //            })
    //        }
    //    };

    //    return Ok(paginatedResponse);
    //}
    [HttpGet("paginated")]
    public async Task<IActionResult> GetPaginatedFormSubmissions([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] int? id = null, [FromQuery] int? formId = null)
    {
        if (id.HasValue)
        {
            // Fetch a single object by its ID
            var formSubmission = await _service.GetFormSubmissionByIdAsync(id.Value);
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
                    form = formId.HasValue
                        ? new
                        {
                            form_id = formSubmission.Form?.Id,
                            form_name = formSubmission.Form?.FormName,
                            form_type = formSubmission.Form?.Type
                        }
                        : null
                }
            };

            return Ok(singleResponse);
        }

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



    //[HttpGet("paginated")]
    //public async Task<IActionResult> GetPaginatedFormSubmissions([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] int? id = null)
    //{
    //    if (id.HasValue)
    //    {
    //        // Fetch a single object by its ID
    //        var formSubmission = await _service.GetFormSubmissionByIdAsync(id.Value);
    //        if (formSubmission == null)
    //        {
    //            return NotFound(new
    //            {
    //                success = false,
    //                message = "Form submission not found."
    //            });
    //        }

    //        var singleResponse = new
    //        {
    //            success = true,
    //            data = new
    //            {
    //                id = formSubmission.Id,
    //                form_id = formSubmission.FormId,
    //                created_by = formSubmission.CreatedBy,
    //                created_at = formSubmission.CreatedAt,
    //                deleted_at = formSubmission.DeletedAt,
    //                entity_id = formSubmission.EntityId,
    //                submitted_by = formSubmission.SubmittedBy,
    //                form = new
    //                {
    //                    form_id = formSubmission.Form?.Id,
    //                    form_name = formSubmission.Form?.FormName,
    //                    form_type = formSubmission.Form?.Type
    //                }
    //            }
    //        };

    //        return Ok(singleResponse);
    //    }

    //    if (page <= 0 || pageSize <= 0)
    //    {
    //        return BadRequest(new
    //        {
    //            success = false,
    //            message = "Page and pageSize must be greater than 0."
    //        });
    //    }

    //    var result = await _service.GetPaginatedFormSubmissionsAsync(page, pageSize);

    //    var paginatedResponse = new
    //    {
    //        success = true,
    //        data = new
    //        {
    //            current_page = result.CurrentPage,
    //            total_pages = result.TotalPages,
    //            page_size = result.PageSize,
    //            total_count = result.TotalCount,
    //            data = result.Data.Select(fs => new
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
    //                    form_id = fs.Form?.Id,
    //                    form_name = fs.Form?.FormName,
    //                    form_type = fs.Form?.Type
    //                }
    //            })
    //        }
    //    };

    //    return Ok(paginatedResponse);
    //}


}
