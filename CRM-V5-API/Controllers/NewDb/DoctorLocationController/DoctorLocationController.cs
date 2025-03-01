using CRM_V5_API.NewDB.Dtos;
using CRM_V5_API.NewDB.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CRM_V5_API.NewDB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorLocationController : ControllerBase
    {
        private readonly DoctorLocationService _service;

        public DoctorLocationController(DoctorLocationService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDoctorLocations()
        {
            var locations = await _service.GetAllDoctorLocationsAsync();
            return Ok(locations);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDoctorLocationById(int id)
        {
            var location = await _service.GetDoctorLocationByIdAsync(id);
            if (location == null)
            {
                return NotFound();
            }
            return Ok(location);
        }

        [HttpPost]
        public async Task<IActionResult> AddDoctorLocation([FromBody] DoctorLocationDto doctorLocationDto)
        {
            await _service.AddDoctorLocationAsync(doctorLocationDto);
            return CreatedAtAction(nameof(GetDoctorLocationById), new { id = doctorLocationDto.LocationId }, doctorLocationDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDoctorLocation(int id, [FromBody] DoctorLocationDto doctorLocationDto)
        {
            if (id != doctorLocationDto.LocationId)
            {
                return BadRequest();
            }
            await _service.UpdateDoctorLocationAsync(id, doctorLocationDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDoctorLocation(int id)
        {
            await _service.DeleteDoctorLocationAsync(id);
            return NoContent();
        }
    }
}
