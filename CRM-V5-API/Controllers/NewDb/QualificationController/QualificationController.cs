using CRM_V5_API.NewDB.Dtos;
using CRM_V5_API.NewDB.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CRM_V5_API.Controllers
{
    [Route("api/qualifications")]
    [ApiController]
    public class QualificationController : ControllerBase
    {
        private readonly QualificationService _service;

        public QualificationController(QualificationService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<QualificationDto>>> GetAll()
        {
            return Ok(await _service.GetAllQualificationsAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<QualificationDto>> GetById(int id)
        {
            var qualification = await _service.GetQualificationByIdAsync(id);
            if (qualification == null) return NotFound();
            return Ok(qualification);
        }

        [HttpPost]
        public async Task<IActionResult> Create(QualificationDto dto)
        {
            await _service.AddQualificationAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = dto.Qid }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, QualificationDto dto)
        {
            if (id != dto.Qid) return BadRequest();
            await _service.UpdateQualificationAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteQualificationAsync(id);
            return NoContent();
        }
    }
}
