using System.Security.Claims;
using KronbarAPI.Models;
using KronbarAPI.Models.DTO;
using KronbarAPI.Models.Entities;
using KronbarAPI.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class ShiftController: ControllerBase
{ 
    private readonly IEventAttendanceService _attendanceService;
    private readonly IEventService _eventService;
    private readonly IShiftRequestService _requestService;
    private readonly ILogger<ShiftController> _logger;

    public ShiftController(IEventAttendanceService service, IEventService eventService, IShiftRequestService requestService, ILogger<ShiftController> logger)
    {
        _attendanceService = service;
        _eventService = eventService;
        _requestService = requestService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllShifts()
    {
        try
        {
            var attendances = await _attendanceService.GetAllAttendancesAsync();

            var attendanceDtos = attendances.Select(ea => new
            {
                ea.Id,
                ea.EventId,
                EventName = ea.Event.Name,
                ea.Role,
                RoleName = ea.RoleNavigation.Description,
                ea.UserPhone,
                UserName = ea.User?.Name,
                ea.FromDate,
                ea.ToDate
            }).ToList();

            return Ok(attendanceDtos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateShift(EventAttendance ea)
    {
         try
        {
            var shift = await _attendanceService.CreateEventAttendanceAsync(ea);

            return Ok("Shift create success");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message + ex.StackTrace?.ToString()}");
        }
    }
    
    [HttpGet("{id}/check-availability")]
    public async Task<IActionResult> CheckAvailability(
        int id, 
        [FromQuery] string userPhone, 
        [FromQuery] int eventId)
    {
        try
        {
            var canAssign = await _attendanceService.CanAssignUserToShiftAsync(id, userPhone, eventId);
            return Ok(new {
                canAssign,
                message = canAssign
                    ? "Bruker kan legges til skiftet."
                    : "Bruker finnes allerede i arrangementet."
            });
        }
        catch
        {
            return Ok(new { canAssign = false, message = "Server error, vennligst prøv igjen." });
        }
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateShift(int id, [FromBody] UpdateShiftModel updateShiftModel)
    {
        if (updateShiftModel == null)
        {
            return BadRequest("Invalid shift details.");
        }
        
        try
        {
            var shift = await _attendanceService.UpdateEventAttendanceAsync(id, updateShiftModel);

            return Ok("Shift update success");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message + ex.StackTrace?.ToString()}");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteShift(int id)
    {
        if (id <= 0)
        {
            return BadRequest("Invalid shift id.");
        }

        try
        {
            await _attendanceService.DeleteEventAttendanceAsync(id);

            return Ok("Shift deleted succesfully.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpPost("{id}/join")]
    public async Task<IActionResult> JoinShift(int id) {
        string? userPhone = this.User.FindFirst(ClaimTypes.Name)?.Value;

        if(userPhone == null)
        {
            return Unauthorized("Current user not found. Are you logged in?");
        }

        EventAttendance? requestedShift = await _attendanceService.GetEventAttendanceByIdAsync(id);

        if(requestedShift == null)
        {
            return NotFound("Shift not found.");
        }

        ShiftRequestModel request = new ShiftRequestModel()
        {
            ShiftId = requestedShift.Id,
            UserPhone = userPhone,
            Action = ShiftRequest.RequestAction.Join,
            Status = ShiftRequest.RequestState.Pending,
        };

        await _requestService.CreateShiftRequestAsync(request);

        return Ok(new { Status = "pending" });
    }
}