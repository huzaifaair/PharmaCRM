using CRM_V5_API.NewDB.Dtos;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class FormsController : ControllerBase
{
    private readonly FormService _formService;

    public FormsController(FormService formService)
    {
        _formService = formService;
    }

    // GET: api/forms
    [HttpGet]
    public async Task<IActionResult> GetForms([FromQuery] int? id = null, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (id.HasValue)
        {
            // Fetch a single form by its ID
            var form = await _formService.GetFormByIdAsync(id.Value);
            if (form == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Form not found."
                });
            }

            var singleResponse = new
            {
                success = true,
                data = form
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

        // Fetch paginated forms
        var result = await _formService.GetPaginatedFormsAsync(page, pageSize);

        var paginatedResponse = new
        {
            success = true,
            data = new
            {
                current_page = result.CurrentPage,
                total_pages = result.TotalPages,
                page_size = result.PageSize,
                total_count = result.TotalCount,
                data = result.Data
            }
        };

        return Ok(paginatedResponse);
    }
    // POST: api/forms
    [HttpPost]
    public async Task<IActionResult> CreateForm([FromBody] FormDto formDto)
    {
        if (formDto == null)
            return BadRequest();

        await _formService.AddFormAsync(formDto);
        return Ok(formDto);
    }

    // PUT: api/forms/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateForm(int id, [FromBody] FormDto formDto)
    {
        if (formDto == null)
            return BadRequest();

        try
        {
            await _formService.UpdateFormAsync(id, formDto);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        return NoContent();
    }

    // DELETE: api/forms/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteForm(int id)
    {
        await _formService.DeleteFormAsync(id);
        return NoContent();
    }
}
