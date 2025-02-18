using CRM_V5_API.NewDB.Dtos;
using CRM_V5_API.NewDB.Services;
using Microsoft.AspNetCore.Mvc;

namespace CRM_V5_API.NewDB.Controllers
{
    [Route("api/fields")]
    [ApiController]
    public class FieldController : ControllerBase
    {
        private readonly FieldService _fieldService;

        public FieldController(FieldService fieldService)
        {
            _fieldService = fieldService;
        }

        // Get paginated fields
        [HttpGet]
        public async Task<IActionResult> GetFields([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _fieldService.GetPaginatedFormsAsync(page, pageSize);
            return Ok(result);
        }

        // Get field by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFieldById(int id)
        {
            var field = await _fieldService.GetFormByIdAsync(id);
            if (field == null)
            {
                return NotFound(new { message = "Field not found" });
            }
            return Ok(field);
        }

        // Create a new field
        [HttpPost]
        public async Task<IActionResult> CreateField([FromBody] FieldDto fieldDto)
        {
            if (fieldDto == null)
            {
                return BadRequest(new { message = "Invalid field data" });
            }

            await _fieldService.AddFormAsync(fieldDto);
            return CreatedAtAction(nameof(GetFieldById), new { id = fieldDto.FieldName }, fieldDto);
        }

        // Update an existing field
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateField(int id, [FromBody] FieldDto fieldDto)
        {
            if (fieldDto == null)
            {
                return BadRequest(new { message = "Invalid field data" });
            }

            try
            {
                await _fieldService.UpdateFormAsync(id, fieldDto);
                return NoContent(); // 204 No Content
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // Delete a field
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteField(int id)
        {
            try
            {
                await _fieldService.DeleteFormAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "Field not found" });
            }
        }
    }
}
