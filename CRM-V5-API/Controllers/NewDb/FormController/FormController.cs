using CRM_V5_API.NewDB.Dtos;
using Microsoft.AspNetCore.Cors.Infrastructure;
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
                return Ok(new { success = true, data = new List<FormDto>() { form } });
            }

            return Ok(new { success = true, data = new List<FormDto> { form } });
            }

            if (page <= 0 || pageSize <= 0)
            {
            return NotFound(new { success = false, data = new List<FormDto>() });
        }

        // Fetch paginated forms
        var result = await _formService.GetPaginatedFormsAsync(page, pageSize);

            return Ok(new { success = true, data = result.Data }); // Ensures `data` is a list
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
