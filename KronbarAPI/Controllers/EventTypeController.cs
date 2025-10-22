using Microsoft.AspNetCore.Mvc;
using KronbarAPI.Services;
using KronbarAPI.Models.DTO;

namespace KronbarAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class EventTypeController : ControllerBase
    {
        private readonly IEventTypeService _eventTypeService;

        public EventTypeController(IEventTypeService eventTypeService)
        {
            _eventTypeService = eventTypeService;
        }

        [HttpGet]
        public async Task<ActionResult<List<EventTypeDTO>>> GetAllEventTypes()
        {
            try
            {
                var eventTypes = await _eventTypeService.GetAllEventTypesAsync();
                return Ok(eventTypes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EventTypeDTO>> GetEventType(int id)
        {
            try
            {
                var eventType = await _eventTypeService.GetEventTypeByIdAsync(id);
                return Ok(eventType);
            }
            catch (KeyNotFoundException)
            {
                return NotFound($"Event type with ID {id} not found.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}