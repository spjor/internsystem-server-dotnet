
using KronbarAPI.Data;
using KronbarAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace KronbarAPI.Services;

public interface IShiftRequestService
{
    Task<IEnumerable<ShiftRequestModel>> GetAllShiftRequestsAsync();
    Task<ShiftRequestModel?> GetShiftRequestAsync(int id);
    Task<int> CreateShiftRequestAsync(ShiftRequestModel request);
    Task<ShiftRequestModel> UpdateShiftRequestAsync(ShiftRequestModel update);
    Task DeleteShiftRequestAsync(int id);
    Task<EventAttendance> AcceptShiftRequestAsync(int requestId);
}

public class ShiftRequestService : IShiftRequestService
{
    private readonly KronbarContext _context;

    public ShiftRequestService(KronbarContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ShiftRequestModel>> GetAllShiftRequestsAsync()
    {
        var result = await _context.ShiftRequests
            .Join(_context.Users,
                sr => sr.UserPhone,           
                u => u.Phone,                
                (sr, u) => new ShiftRequestModel
                {
                    Id = sr.Id,
                    ShiftId = sr.ShiftId,
                    UserPhone = sr.UserPhone,
                    UserName = u.Name,        
                    Action = sr.Action,
                    Status = sr.Status
                })
            .ToListAsync();
    
        return result;
    }

    public async Task<ShiftRequestModel?> GetShiftRequestAsync(int id)
    {
        ShiftRequestModel? result = await _context.ShiftRequests
            .Where(entity => entity.Id == id)
            .Select(entity => new ShiftRequestModel() 
            {
                Id = entity.Id,
                ShiftId = entity.ShiftId,
                UserPhone = entity.UserPhone,
                Action = entity.Action,
                Status = entity.Status,
            })
            .FirstOrDefaultAsync();

        return result;
    }

    public async Task<int> CreateShiftRequestAsync(ShiftRequestModel request)
    {
        ShiftRequest entity = new ShiftRequest() {
            ShiftId = request.ShiftId,
            UserPhone = request.UserPhone,
            Action = request.Action,
            Status = request.Status
        };
        
        await _context.AddAsync(entity);
        await _context.SaveChangesAsync();

        return entity.Id;
    }   

    public async Task<ShiftRequestModel> UpdateShiftRequestAsync(ShiftRequestModel update)
    {
        ShiftRequest? entity = await _context.ShiftRequests.FindAsync(update.Id);

        if(entity == null) 
        {
            throw new Exception("No existing request found.");
        }

        entity.ShiftId = update.ShiftId;
        entity.UserPhone = update.UserPhone;
        entity.Action = update.Action;
        entity.Status = update.Status;

        _context.ShiftRequests.Update(entity);

        await _context.SaveChangesAsync();

        ShiftRequestModel result = new ShiftRequestModel() 
        {
            Id = entity.Id,
            ShiftId = entity.ShiftId,
            UserPhone = entity.UserPhone,
            Action = entity.Action,
            Status = entity.Status,
        };

        return result;
    }
    
    public async Task DeleteShiftRequestAsync(int id)
    {
        ShiftRequest? entity = await _context.ShiftRequests.FindAsync(id);

        if(entity == null) 
        {
            throw new Exception("No existing request found.");
        }

        _context.ShiftRequests.Remove(entity);

        await _context.SaveChangesAsync();
    }

    public async Task<EventAttendance> AcceptShiftRequestAsync(int requestId)
    {
        var request = await GetShiftRequestAsync(requestId);
        if (request == null)
            throw new KeyNotFoundException("ShiftRequest with given id not found.");

        var requestedShift = await _context.EventAttendances.FindAsync(request.ShiftId);
        if (requestedShift == null)
            throw new KeyNotFoundException("Unable to find shift specified in request.");

        var role = await _context.Role.FindAsync(requestedShift.Role);
        if (role == null)
            throw new KeyNotFoundException("Role not found.");

        var user = await _context.Users.FindAsync(request.UserPhone);
        if (user == null)
            throw new KeyNotFoundException("User not found.");

        user.Points += role.shiftWeight;
        _context.Users.Update(user);

        requestedShift.UserPhone = request.UserPhone;
        _context.EventAttendances.Update(requestedShift);

        var shiftRequestEntity = await _context.ShiftRequests.FindAsync(request.Id);
        if (shiftRequestEntity != null)
        {
            shiftRequestEntity.Status = ShiftRequest.RequestState.Accepted;
        }

        await _context.SaveChangesAsync();

        return requestedShift;
    }
}
