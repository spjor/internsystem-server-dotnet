using KronbarAPI.Models;
using KronbarAPI.Models.DTO;
using KronbarAPI.Models.Entities;
using KronbarAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace KronbarAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EventController : ControllerBase
    {
        private readonly IEventService _eventService;

        public EventController(IEventService eventService)
        {
            _eventService = eventService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEventsAsync()
        {
            var events = await _eventService.GetAllEventsAsync();

            return Ok(events);
        }

        [HttpGet("daterange")]
        public async Task<IActionResult> GetEventsByDateRange(DateTime fromDate, DateTime toDate)
        {
            try
            {
                var events = await _eventService.GetEventsByDateRangeAsync(fromDate, toDate);
                return Ok(events);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEventByIdAsync(int id)
        {
            try
            {
                var eventMatch = await _eventService.GetEventByIdAsync(id);
                return Ok(eventMatch);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateEventAsync([FromBody] EventRegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var newEvent = await _eventService.CreateEventAsync(model);
                return Ok(new { Message = "Event created successfully.", EventId = newEvent.Id });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("signup")]
        public async Task<IActionResult> SignUpUserForEventAsync([FromBody] EventAttendanceDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _eventService.SignUpUserForEventAsync(request);
                return Ok(new { Message = "User signed up for the event successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEvent(int id, [FromBody] UpdateEventModel updatedEventModel)
        {
            if (updatedEventModel == null)
            {
                return BadRequest("Invalid event data.");
            }

            try
            {
                var result = await _eventService.UpdateEventAsync(id, updatedEventModel);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Event not found.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEventAsync(int id)
        {
            try
            {
                await _eventService.DeleteEventAsync(id);
                return Ok(new { Message = "Event deleted successfully." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("{eventId}/shifts")]
        public async Task<IActionResult> GetEventShiftsAsync(int eventId) {
            var shifts = await _eventService.GetEventShifts(eventId)
                .Include(ea => ea.Event)
                .Include(ea => ea.RoleNavigation)
                .Include(ea => ea.User)
                .Select(ea => new EventShiftDTO() 
                {
                    Id = ea.Id,
                    EventId = ea.EventId,
                    EventName = ea.Event.Name,
                    Role = ea.Role,
                    RoleName = ea.RoleNavigation.Description,
                    UserPhone = ea.UserPhone,
                    UserName = ea.User != null ? ea.User.Name : "",
                    FromDate = ea.FromDate,
                    ToDate = ea.ToDate
                })
                .ToListAsync();

            return Ok(shifts);
        }
        
        [HttpPost("clone/{sourceEventId}")]
        public async Task<ActionResult<Event>> CloneEvent(int sourceEventId, [FromBody] CloneEventModal model)
        {
            try
            {
                var clonedEvent = await _eventService.CloneEventAsync(sourceEventId, model);
                return Ok(new { eventId = clonedEvent.Id });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
