using CRM_V5_API.NewDB.Dtos;
using CRM_V5_API.NewDB.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CRM_V5_API.NewDB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DesignationController : ControllerBase
    {
        private readonly DesignationService _designationService;

        public DesignationController(DesignationService designationService)
        {
            _designationService = designationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDesignations()
        {
            var designations = await _designationService.GetAllDesignationsAsync();
            return Ok(designations);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDesignationById(int id)
        {
            var designation = await _designationService.GetDesignationByIdAsync(id);
            if (designation == null)
            {
                return NotFound();
            }
            return Ok(designation);
        }

        [HttpPost]
        public async Task<IActionResult> AddDesignation([FromBody] DesignationDto designationDto)
        {
            await _designationService.AddDesignationAsync(designationDto);
            return CreatedAtAction(nameof(GetDesignationById), new { id = designationDto.Did }, designationDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDesignation(int id, [FromBody] DesignationDto designationDto)
        {
            if (id != designationDto.Did)
            {
                return BadRequest();
            }
            await _designationService.UpdateDesignationAsync(id, designationDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDesignation(int id)
        {
            await _designationService.DeleteDesignationAsync(id);
            return NoContent();
        }
    }
}
