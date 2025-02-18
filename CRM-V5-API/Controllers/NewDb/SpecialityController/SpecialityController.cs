using CRM_V5_API.NewDB.Dtos;
using CRM_V5_API.NewDB.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CRM_V5_API.NewDB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpecialityController : ControllerBase
    {
        private readonly SpecialityService _specialityService;

        public SpecialityController(SpecialityService specialityService)
        {
            _specialityService = specialityService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllSpecialities()
        {
            var specialities = await _specialityService.GetAllSpecialitiesAsync();
            return Ok(specialities);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSpecialityById(int id)
        {
            var speciality = await _specialityService.GetSpecialityByIdAsync(id);
            if (speciality == null)
            {
                return NotFound();
            }
            return Ok(speciality);
        }

        [HttpPost]
        public async Task<IActionResult> AddSpeciality([FromBody] SpecialityDto specialityDto)
        {
            await _specialityService.AddSpecialityAsync(specialityDto);
            return CreatedAtAction(nameof(GetSpecialityById), new { id = specialityDto.Sid }, specialityDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSpeciality(int id, [FromBody] SpecialityDto specialityDto)
        {
            if (id != specialityDto.Sid)
            {
                return BadRequest();
            }
            await _specialityService.UpdateSpecialityAsync(id, specialityDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSpeciality(int id)
        {
            await _specialityService.DeleteSpecialityAsync(id);
            return NoContent();
        }
    }
}
