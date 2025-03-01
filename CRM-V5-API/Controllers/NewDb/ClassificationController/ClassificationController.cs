using CRM_V5_API.NewDB.Dtos;
using CRM_V5_API.NewDB.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CRM_V5_API.NewDB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassificationController : ControllerBase
    {
        private readonly ClassificationService _classificationService;

        public ClassificationController(ClassificationService classificationService)
        {
            _classificationService = classificationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllClassifications()
        {
            var classifications = await _classificationService.GetAllClassificationsAsync();
            return Ok(classifications);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetClassificationById(int id)
        {
            var classification = await _classificationService.GetClassificationByIdAsync(id);
            if (classification == null)
            {
                return NotFound();
            }
            return Ok(classification);
        }

        [HttpPost]
        public async Task<IActionResult> AddClassification([FromBody] ClassificationDto classificationDto)
        {
            await _classificationService.AddClassificationAsync(classificationDto);
            return CreatedAtAction(nameof(GetClassificationById), new { id = classificationDto.Cid }, classificationDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateClassification(int id, [FromBody] ClassificationDto classificationDto)
        {
            if (id != classificationDto.Cid)
            {
                return BadRequest();
            }
            await _classificationService.UpdateClassificationAsync(id, classificationDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClassification(int id)
        {
            await _classificationService.DeleteClassificationAsync(id);
            return NoContent();
        }
    }
}
