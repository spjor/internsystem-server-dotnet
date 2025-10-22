using KronbarAPI.Data;
using KronbarAPI.Models;
using KronbarAPI.Models.DTO;
using KronbarAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace KronbarAPI.Services;

public interface IEventAttendanceService
{
    Task<IEnumerable<EventAttendance>> GetAllAttendancesAsync();
    Task<EventAttendance?> GetEventAttendanceByIdAsync(int id);
    Task<IEnumerable<EventAttendance>> GetEventAttendancesByEventIdAsync(int eventId);
    Task<IEnumerable<EventAttendance>> GetEventAttendancesForUserAsync(string phone);
    Task<EventAttendance> CreateEventAttendanceAsync(EventAttendance attendance);
    Task<EventAttendance> UpdateEventAttendanceAsync(int id, UpdateShiftModel update);
    Task DeleteEventAttendanceAsync(int id);
    Task CreateMultipleShiftsAsync(CreateShiftDTO createShiftsDto);
    Task<EventAttendance?> FirstAvailableShift(int eventId, int roleId, DateTime fromDate, DateTime toDate);
    Task<bool> CanAssignUserToShiftAsync(int shiftId, string userPhone, int eventId);
    Task UnassignUserFromShiftAsync(int shiftId);
}

public class EventAttendanceService : IEventAttendanceService
{
    private readonly KronbarContext _context;

    public EventAttendanceService(KronbarContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<EventAttendance>> GetAllAttendancesAsync()
    {
        return await _context.EventAttendances
            .Include(ea => ea.Event)
            .Include(ea => ea.RoleNavigation)
            .Include(ea => ea.User)
            .ToListAsync();
    }

    public async Task<EventAttendance?> GetEventAttendanceByIdAsync(int id)
    {
        return await _context.EventAttendances
            .Include(ea => ea.Event)
            .Include(ea => ea.RoleNavigation)
            .Include(ea => ea.User)
            .FirstOrDefaultAsync(ea => ea.Id == id);
    }

    public async Task<IEnumerable<EventAttendance>> GetEventAttendancesByEventIdAsync(int eventId)
    {
        var eventEntity = await _context.Events
            .Include(e => e.EventAttendances)
            .ThenInclude(ea => ea.User)
            .ThenInclude(u => u.UserRole)
            .ThenInclude(ur => ur.TheRole)
            .FirstOrDefaultAsync(e => e.Id == eventId);

        return eventEntity?.EventAttendances ?? Enumerable.Empty<EventAttendance>();
    }

    public async Task<IEnumerable<EventAttendance>> GetEventAttendancesForUserAsync(string phone)
    {
        return await _context.EventAttendances
            .Where(ea => ea.UserPhone == phone)
            .Include(ea => ea.Event)
            .Include(ea => ea.RoleNavigation)
            .ToListAsync();
    }

    public async Task<EventAttendance> CreateEventAttendanceAsync(EventAttendance attendance)
    {
        if(!string.IsNullOrEmpty(attendance.UserPhone))
        {
            var user = await _context.Users.FindAsync(attendance.UserPhone);
        
            if (user == null)
            {
                throw new Exception("New user not found.");
            }

            var role = await _context.Role.FindAsync(attendance.Role);
            if (role == null)
            {
                throw new Exception("Role not found.");
            }

            user.Points += role.shiftWeight;
            _context.Users.Update(user);
        }

        await _context.EventAttendances.AddAsync(attendance);
        await _context.SaveChangesAsync();

        return attendance;
    }


    public async Task<EventAttendance> UpdateEventAttendanceAsync(int id, UpdateShiftModel update)
    {
        var attendance = await _context.EventAttendances.FindAsync(id);

        if (attendance == null) 
        {
            throw new Exception("Shift not found.");
        }

        var role = await _context.Role.FindAsync(update.Role);
        if (role == null)
        {
            throw new Exception("Role not found.");
        }

        if(!string.IsNullOrEmpty(attendance.UserPhone))
        {
            var previousUser = await _context.Users.FindAsync(attendance.UserPhone);
        
            if (previousUser == null)
            {
                throw new Exception("Previous user not found.");
            }

            previousUser.Points -= role.shiftWeight;
            if (previousUser.Points < 0) previousUser.Points = 0;
            _context.Users.Update(previousUser);
        }

        if(!string.IsNullOrEmpty(update.UserPhone))
        {
            var newUser = await _context.Users.FindAsync(update.UserPhone);
        
            if (newUser == null)
            {
                throw new Exception($"User with phone {update.UserPhone} not found.");
            }

            newUser.Points += role.shiftWeight;
            _context.Users.Update(newUser);
        }

        attendance.UserPhone = update.UserPhone;
        attendance.EventId = update.EventId;
        attendance.Role = update.Role;
        attendance.FromDate = update.FromDate;
        attendance.ToDate = update.ToDate;

        _context.EventAttendances.Update(attendance);
        await _context.SaveChangesAsync();

        return attendance;
    }

    public async Task DeleteEventAttendanceAsync(int id)
    {
        var eventAttendance = await _context.EventAttendances.FindAsync(id);
        if (eventAttendance == null) throw new Exception("Shift not found.");

        var role = await _context.Role.FindAsync(eventAttendance.Role);
        if (role == null) throw new Exception("Role not found.");

        var user = await _context.Users.FindAsync(eventAttendance.UserPhone);
        if (user != null) 
        {
            user.Points -= role.shiftWeight;
        
            if (user.Points < 0) user.Points = 0;
        
            _context.Users.Update(user);
        }
        
        _context.EventAttendances.Remove(eventAttendance);
        await _context.SaveChangesAsync();
    }

    public async Task CreateMultipleShiftsAsync(CreateShiftDTO createShiftsDto)
    {
        var eventEntity = await _context.Events.FindAsync(createShiftsDto.EventId);
        if (eventEntity == null) throw new Exception("Event not found.");

        for (int i = 0; i < createShiftsDto.Amount; i++)
        {
            var eventAttendance = new EventAttendance
            {
                EventId = createShiftsDto.EventId,
                Role = createShiftsDto.Role,
                FromDate = createShiftsDto.FromDate,
                ToDate = createShiftsDto.ToDate
            };

            _context.EventAttendances.Add(eventAttendance);
        }

        await _context.SaveChangesAsync();
    }

    public async Task<EventAttendance?> FirstAvailableShift(int eventId, int roleId, DateTime fromDate, DateTime toDate)
    {
        EventAttendance? shift = await _context.EventAttendances
            .FirstOrDefaultAsync(ea => ea.EventId == eventId && ea.Role == roleId && ea.FromDate == fromDate && ea.ToDate == toDate);

        return shift;
    }
    
    public async Task<bool> CanAssignUserToShiftAsync(int excludeShiftId, string? userPhone, int eventId)
    {
        if (string.IsNullOrWhiteSpace(userPhone)) return true; 
        return !await _context.EventAttendances.AnyAsync(ea =>
            ea.EventId == eventId &&
            ea.UserPhone == userPhone &&
            ea.Id != excludeShiftId
        );
    }
    
    public async Task UnassignUserFromShiftAsync(int shiftId)
    {
        var attendance = await _context.EventAttendances.FindAsync(shiftId);
        if (attendance == null)
        {
            throw new Exception("Shift not found.");
        }

        if (string.IsNullOrEmpty(attendance.UserPhone))
        {
            throw new Exception("No user assigned to this shift.");
        }

        var role = await _context.Role.FindAsync(attendance.Role);
        if (role == null)
        {
            throw new Exception("Role not found.");
        }

        var user = await _context.Users.FindAsync(attendance.UserPhone);
        if (user != null)
        {
            user.Points -= role.shiftWeight;
            if (user.Points < 0) user.Points = 0;
            _context.Users.Update(user);
        }

        attendance.UserPhone = null;
        _context.EventAttendances.Update(attendance);
    
        await _context.SaveChangesAsync();
    }
    
}
