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
    public async Task<IActionResult> GetForms()
    {
        var forms = await _formService.GetAllFormsAsync();
        return Ok(forms);
    }

    // GET: api/forms/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetForm(int id)
    {
        var form = await _formService.GetFormByIdAsync(id);
        if (form == null)
            return NotFound();

        return Ok(form);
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
