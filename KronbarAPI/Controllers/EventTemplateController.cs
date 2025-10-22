using KronbarAPI.Models.DTO;
using KronbarAPI.Models.Entities;
using KronbarAPI.Models.UpdateModels;
using KronbarAPI.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace KronbarAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EventTemplateController : ControllerBase
    {
        private readonly IEventTemplateService _eventTemplateService;

        public EventTemplateController(IEventTemplateService eventTemplateService)
        {
            _eventTemplateService = eventTemplateService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventTemplateDTO>>> GetAllEventTemplates()
        {
            try
            {
                var eventTemplates = await _eventTemplateService.GetAllEventTemplatesAsync();
                return Ok(eventTemplates);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EventTemplateDTO>> GetEventTemplate(int id)
        {
            try
            {
                var eventTemplate = await _eventTemplateService.GetEventTemplateByIdAsync(id);
                
                if (eventTemplate == null)
                {
                    return NotFound($"Event template with ID {id} not found.");
                }

                return Ok(eventTemplate);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<EventTemplateDTO>> CreateEventTemplate([FromBody] CreateEventTemplateDTO createDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var createdEventTemplate = await _eventTemplateService.CreateEventTemplateAsync(createDTO);
                return CreatedAtAction(nameof(GetEventTemplate), new { id = createdEventTemplate.Id }, createdEventTemplate);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<EventTemplateDTO>> UpdateEventTemplate(int id, [FromBody] UpdateEventTemplateDTO updateDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var updatedEventTemplate = await _eventTemplateService.UpdateEventTemplateAsync(id, updateDTO);
                
                if (updatedEventTemplate == null)
                {
                    return NotFound($"Event template with ID {id} not found.");
                }

                return Ok(updatedEventTemplate);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteEventTemplate(int id)
        {
            try
            {
                var result = await _eventTemplateService.DeleteEventTemplateAsync(id);
                
                if (!result)
                {
                    return NotFound($"Event template with ID {id} not found.");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("roles")]
        public async Task<ActionResult<IEnumerable<Role>>> GetAllRoles()
        {
            try
            {
                var roles = await _eventTemplateService.GetAllRolesAsync();
                return Ok(roles);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}