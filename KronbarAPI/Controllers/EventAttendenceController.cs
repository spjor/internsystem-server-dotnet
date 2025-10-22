using Microsoft.AspNetCore.Mvc;
using KronbarAPI.Models;
using KronbarAPI.Models.DTO;
using KronbarAPI.Services;

namespace KronbarAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EventAttendanceController : ControllerBase
    {
        private readonly IEventAttendanceService _service;
        private readonly ILogger<EventAttendanceController> _logger;

        public EventAttendanceController(IEventAttendanceService service, ILogger<EventAttendanceController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetEventAttendanceById(int id)
        {
            try
            {
                var eventAttendance = await _service.GetEventAttendanceByIdAsync(id);
                if (eventAttendance == null)
                {
                    return NotFound("EventAttendance not found.");
                }

                var attendanceDto = new
                {
                    eventAttendance.Id,
                    eventAttendance.EventId,
                    EventName = eventAttendance.Event.Name,
                    eventAttendance.Role,
                    RoleName = eventAttendance.RoleNavigation.Description,
                    eventAttendance.UserPhone,
                    UserName = eventAttendance.User?.Name,
                    FromDate = eventAttendance.FromDate.ToUniversalTime(),
                    ToDate = eventAttendance.ToDate.ToUniversalTime()
                };

                return Ok(attendanceDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAttendances()
        {
            try
            {
                var attendances = await _service.GetAllAttendancesAsync();

                var attendanceDtos = attendances.Select(ea => new
                {
                    ea.Id,
                    ea.EventId,
                    EventName = ea.Event.Name,
                    ea.Role,
                    RoleName = ea.RoleNavigation.Description,
                    ea.UserPhone,
                    UserName = ea.User?.Name,
                    FromDate = ea.FromDate.ToUniversalTime(),
                    ToDate = ea.ToDate.ToUniversalTime()
                }).ToList();

                return Ok(attendanceDtos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("event/{eventId:int}")]
        public async Task<IActionResult> GetEventAttendance(int eventId)
        {
            try
            {
                var attendances = await _service.GetEventAttendancesByEventIdAsync(eventId);
                var attendanceDtos = attendances.Select(ea => new
                {
                    Phone = ea.User?.Phone ?? "N/A",
                    Name = ea.User?.Name ?? "N/A",
                    Email = ea.User?.Email ?? "N/A",
                    Priveledge = ea.User?.Priveledge.ToString() ?? "N/A",
                    RoleId = ea.Role,
                    RoleName = ea.RoleNavigation?.Description ?? "N/A"
                }).ToList();

                return Ok(attendanceDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Internal server error while getting event attendances by event ID.");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("user/{phone}")]
        public async Task<IActionResult> GetEventsForUser(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                return BadRequest("Phone number is required.");
            }

            try
            {


                var events = await _service.GetEventAttendancesForUserAsync(phone);
                var eventDtos = events.Select(ea => new
                {
                    Id = ea.Id,
                    EventId = ea.Event.Id,
                    Name = ea.Event.Name,
                    FromDate = ea.Event.FromDate,
                    ToDate = ea.Event.ToDate,
                    Description = ea.Event.Description,
                    RoleId = ea.Role,
                    RoleName = ea.RoleNavigation.Description
                }).ToList();

                return Ok(eventDtos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateShifts([FromBody] CreateShiftDTO createShiftsDto)
        {
            if (createShiftsDto == null || createShiftsDto.EventId <= 0 || createShiftsDto.Role <= 0 ||
                createShiftsDto.Amount <= 0)
            {
                return BadRequest("Invalid shift details.");
            }

            try
            {
                await _service.CreateMultipleShiftsAsync(createShiftsDto);
                return Ok("Shifts created successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("update/{id:int}")]
        public async Task<IActionResult> UpdateShift(int id, [FromBody] UpdateShiftModel updateShiftModel)
        {
            if (updateShiftModel == null)
            {
                return BadRequest("Invalid shift details.");
            }

            try
            {
                await _service.UpdateEventAttendanceAsync(id, updateShiftModel);
                return Ok("Shift updated successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteShift(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid shift id.");
            }

            try
            {
                await _service.DeleteEventAttendanceAsync(id);
                return Ok("Shift deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateShiftAsync(int id, [FromBody] UpdateShiftModel updateShiftModel)
        {
            if (updateShiftModel == null)
            {
                return BadRequest("Invalid shift details.");
            }

            try
            {
                await _service.UpdateEventAttendanceAsync(id, updateShiftModel);
                return Ok("Shift updated successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteShiftAsync(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid shift id.");
            }

            try
            {
                await _service.DeleteEventAttendanceAsync(id);
                return Ok("Shift deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        
        [HttpPost("{id}/unassign-user")]
        public async Task<IActionResult> UnassignUserFromShift(int id)
        {
            try
            {
                await _service.UnassignUserFromShiftAsync(id);
                return Ok("User unassigned from shift successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error unassigning user from shift");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

    }
}
