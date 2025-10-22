using KronbarAPI.Models;
using KronbarAPI.Models.DTO;
using KronbarAPI.Models.Entities;
using KronbarAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace KronbarAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ShiftRequestController : ControllerBase
    {
        private readonly IShiftRequestService _requestService;
        private readonly IEventService _eventService;
        private readonly IEventAttendanceService _shiftService;

        public ShiftRequestController(IShiftRequestService requestService, IEventService eventService, IEventAttendanceService shiftService)
        {
            _requestService = requestService;
            _eventService = eventService;
            _shiftService = shiftService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllShiftRequestsAsync()
        {
            var events = await _requestService.GetAllShiftRequestsAsync();

            return Ok(events);
        }

        [HttpPost]
        public async Task<IActionResult> CreateShiftRequestAsync([FromBody] ShiftRequestModel request) 
        {
            int id = await _requestService.CreateShiftRequestAsync(request);

            return Ok(id);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetShiftRequestByIdAsync(int id)
        {
            try
            {
                var request = await _requestService.GetShiftRequestAsync(id);
                return Ok(request);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("{id}/accept")]
        public async Task<IActionResult> AcceptShiftRequestAsync(int id)
        {
            try
            {
                var resultShift = await _requestService.AcceptShiftRequestAsync(id);

                var result = new
                {
                    Id = resultShift.Id,
                    EventId = resultShift.EventId,
                    UserPhone = resultShift.UserPhone,
                    Role = resultShift.Role,
                    FromDate = resultShift.FromDate,
                    ToDate = resultShift.ToDate,
                    Status = "accepted"
                };

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("{id}/decline")]
        public async Task<IActionResult> DeclineShiftRequestAsync(int id)
        {
            ShiftRequestModel? request = await _requestService.GetShiftRequestAsync(id);

            if (request == null)
            {
                return NotFound("ShiftRequest with given id not found.");
            }

            request.Status = ShiftRequest.RequestState.Declined;            

            await _requestService.UpdateShiftRequestAsync(request);

            return Ok();
        }

        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingShiftRequestsAsync()
        {
            try
            {
                var pendingRequests = await _requestService.GetAllShiftRequestsAsync();
        
                var result = new List<object>();
        
                foreach (var request in pendingRequests.Where(r => r.Status == ShiftRequest.RequestState.Pending))
                {
                    var shift = await _shiftService.GetEventAttendanceByIdAsync(request.ShiftId);
                    if (shift == null) continue;
            
                    var eventDetails = await _eventService.GetEventByIdAsync(shift.EventId);
            
                    result.Add(new
                    {
                        Id = request.Id,
                        ShiftId = request.ShiftId,
                        UserPhone = request.UserPhone,
                        UserName = request.UserName,
                        Action = request.Action.ToString(),
                        Status = request.Status.ToString(),
                        EventName = eventDetails.Name,
                        RoleId = shift.Role.ToString(),
                        RoleName = shift.RoleNavigation.Description,
                        FromDate = shift.FromDate,
                        ToDate = shift.ToDate
                    });
                }
        
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error fetching pending requests: {ex.Message}");
            }
        }
    }
    
}
