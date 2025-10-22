using KronbarAPI.Data;
using KronbarAPI.Models;
using KronbarAPI.Models.DTO;
using KronbarAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace KronbarAPI.Services;

public interface IEventService
{
    Task<List<EventDTO>> GetAllEventsAsync();
    Task<List<EventDTO>> GetEventsByDateRangeAsync(DateTime fromDate, DateTime toDate);
    Task<EventDTO> GetEventByIdAsync(int eventId);
    Task<Event> CreateEventAsync(EventRegisterModel model);
    Task SignUpUserForEventAsync(EventAttendanceDTO request);
    Task<Event> UpdateEventAsync(int id, UpdateEventModel model);
    Task DeleteEventAsync(int id);
    Task<Event> CloneEventAsync(int sourceEventId, CloneEventModal model);
    IQueryable<EventAttendance> GetEventShifts(int eventId);

}
public class EventService : IEventService
{
    private readonly KronbarContext _context;

    public EventService(KronbarContext context)
    {
        _context = context;
    }

    public async Task<List<EventDTO>> GetAllEventsAsync()
    {
        var events = await _context.Events
            .Include(e => e.EventTypeNavigation)
            .Include(e => e.EventTemplate)
            .Include(e => e.EventAttendances)
            .ThenInclude(ea => ea.User)
            .Include(e => e.EventAttendances)
            .ThenInclude(ea => ea.RoleNavigation)
            .Select(e => new EventDTO
            {
                Id = e.Id,
                CreatedDate = e.CreatedDate.ToUniversalTime(),
                Creator = e.Creator,
                Description = e.Description,
                EventType = e.EventType,
                EventTypeDetails = new EventTypeDTO
                {
                    Id = e.EventTypeNavigation.Id,
                    ApproveFirst = e.EventTypeNavigation.ApproveFirst,
                    HiddenPublic = e.EventTypeNavigation.HiddenPublic,
                    HiddenShift = e.EventTypeNavigation.HiddenShift,
                    Intern = e.EventTypeNavigation.Intern,
                    Name = e.EventTypeNavigation.Name
                },
                FromDate = e.FromDate.ToUniversalTime(),
                Name = e.Name,
                ToDate = e.ToDate.ToUniversalTime(),
                EventTemplateId = e.EventTemplateId,
                EventTemplateDetails = e.EventTemplate != null ? new EventTemplateDTO
                {
                    Id = e.EventTemplate.Id,
                    Name = e.EventTemplate.Name,
                    Description = e.EventTemplate.Description,
                    DefaultDurationHours = e.EventTemplate.DefaultDurationHours,
                    CreatedDate = e.EventTemplate.CreatedDate.ToUniversalTime()
                } : null,
                EventAttendances = e.EventAttendances.Select(a => new EventAttendanceDTO
                {
                    EventId = a.EventId,
                    UserPhone = a.UserPhone,
                    UserName = a.User.Name,
                    RoleDescription = a.RoleNavigation.Description
                }).ToList()
            })
            .ToListAsync();

        return events;
    }

    public async Task<List<EventDTO>> GetEventsByDateRangeAsync(DateTime fromDate, DateTime toDate)
    {
        if (fromDate > toDate)
        {
            throw new ArgumentException("From date should be less than or equal to to date.");
        }

        var events = await _context.Events
            .Include(e => e.EventTypeNavigation)
            .Include(e => e.EventTemplate)
            .Include(e => e.EventAttendances)
            .ThenInclude(ea => ea.User)
            .Include(e => e.EventAttendances)
            .ThenInclude(ea => ea.RoleNavigation)
            .Where(e => e.FromDate >= fromDate && e.ToDate <= toDate)
            .Select(e => new EventDTO
            {
                Id = e.Id,
                CreatedDate = e.CreatedDate.ToUniversalTime(),
                Creator = e.Creator,
                Description = e.Description,
                EventType = e.EventType,
                EventTypeDetails = new EventTypeDTO
                {
                    Id = e.EventTypeNavigation.Id,
                    ApproveFirst = e.EventTypeNavigation.ApproveFirst,
                    HiddenPublic = e.EventTypeNavigation.HiddenPublic,
                    HiddenShift = e.EventTypeNavigation.HiddenShift,
                    Intern = e.EventTypeNavigation.Intern,
                    Name = e.EventTypeNavigation.Name
                },
                FromDate = e.FromDate.ToUniversalTime(),
                Name = e.Name,
                ToDate = e.ToDate.ToUniversalTime(),
                EventTemplateDetails = e.EventTemplate != null ? new EventTemplateDTO
                {
                    Id = e.EventTemplate.Id,
                    Name = e.EventTemplate.Name,
                    Description = e.EventTemplate.Description,
                    DefaultDurationHours = e.EventTemplate.DefaultDurationHours,
                    CreatedDate = e.EventTemplate.CreatedDate.ToUniversalTime()
                } : null,
                EventAttendances = e.EventAttendances.Select(a => new EventAttendanceDTO
                {
                    EventId = a.EventId,
                    UserPhone = a.UserPhone,
                    UserName = a.User.Name,
                    RoleDescription = a.RoleNavigation.Description
                }).ToList()
            })
            .ToListAsync();

        return events;
    }


    public async Task<EventDTO> GetEventByIdAsync(int eventId)
    {
        var eventMatch = await _context.Events
            .Include(e => e.EventAttendances)
            .ThenInclude(ea => ea.User)
            .Include(e => e.EventTemplate)
            .Include(e => e.EventAttendances)
            .ThenInclude(ea => ea.RoleNavigation)
            .Where(e => e.Id == eventId)
            .Select(e => new EventDTO
            {
                Id = e.Id,
                CreatedDate = e.CreatedDate.ToUniversalTime(),
                Creator = e.Creator,
                Description = e.Description,
                EventType = e.EventType,
                EventTypeDetails = new EventTypeDTO
                {
                    Id = e.EventTypeNavigation.Id,
                    ApproveFirst = e.EventTypeNavigation.ApproveFirst,
                    HiddenPublic = e.EventTypeNavigation.HiddenPublic,
                    HiddenShift = e.EventTypeNavigation.HiddenShift,
                    Intern = e.EventTypeNavigation.Intern,
                    Name = e.EventTypeNavigation.Name
                },
                FromDate = e.FromDate.ToUniversalTime(),
                Name = e.Name,
                ToDate = e.ToDate.ToUniversalTime(),
                EventTemplateId = e.EventTemplateId,
                EventTemplateDetails = e.EventTemplate != null ? new EventTemplateDTO
                {
                    Id = e.EventTemplate.Id,
                    Name = e.EventTemplate.Name,
                    Description = e.EventTemplate.Description,
                    DefaultDurationHours = e.EventTemplate.DefaultDurationHours,
                    CreatedDate = e.EventTemplate.CreatedDate.ToUniversalTime()
                } : null,
                EventAttendances = e.EventAttendances.Select(a => new EventAttendanceDTO
                {
                    Id = a.Id,
                    EventId = a.EventId,
                    UserPhone = a.UserPhone,
                    UserName = a.User.Name,
                    RoleDescription = a.RoleNavigation.Description,
                    Role = a.RoleNavigation.RoleId
               
                    
                }).ToList()
            })
            .FirstOrDefaultAsync();

        if (eventMatch == null)
        {
            throw new KeyNotFoundException("Event not found.");
        }

        return eventMatch;
    }

    public async Task<Event> CreateEventAsync(EventRegisterModel model)
{
    if (model == null)
    {
        throw new ArgumentNullException(nameof(model));
    }

    if (model.EventTemplateId.HasValue && model.EventTemplateId.Value > 0)
    {
        var eventTemplate = await _context.EventTemplates.FindAsync(model.EventTemplateId.Value);
        if (eventTemplate == null)
        {
            throw new KeyNotFoundException($"Event template with ID {model.EventTemplateId} not found.");
        }
    }
    
    var eventType = await _context.EventTypes.FindAsync(model.EventTypeId);
    if (eventType == null)
    {
        throw new KeyNotFoundException($"Event type with ID {model.EventTypeId} not found.");
    }

    var newEvent = new Event
    {
        Name = model.Name,
        Description = model.Description,
        FromDate = model.FromDate,
        ToDate = model.ToDate,
        Creator = model.Creator,
        EventType = model.EventTypeId,
        EventTemplateId = model.EventTemplateId,
        CreatedDate = DateTime.Now,
    };

    _context.Events.Add(newEvent);
    await _context.SaveChangesAsync();

    if (model.EventTemplateId.HasValue && model.EventTemplateId.Value > 0)
    {
        var templateRoles = await _context.EventTemplateRoles
            .Where(tr => tr.EventTemplateId == model.EventTemplateId.Value)
            .ToListAsync();

        foreach (var templateRole in templateRoles)
        {
            for (int i = 0; i < templateRole.RequiredQuantity; i++)
            {
                var eventAttendance = new EventAttendance
                {
                    EventId = newEvent.Id,
                    Role = templateRole.RoleId,
                    FromDate = newEvent.FromDate,
                    ToDate = newEvent.ToDate
                };
                _context.EventAttendances.Add(eventAttendance);
            }
        }
        
        if (templateRoles.Any())
        {
            await _context.SaveChangesAsync();
        }
    }

    return newEvent;
}

    public async Task SignUpUserForEventAsync(EventAttendanceDTO request)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        var eventEntity = await _context.Events.FindAsync(request.EventId);
        if (eventEntity == null)
        {
            throw new KeyNotFoundException($"Event with ID {request.EventId} not found.");
        }

        var existingAttendance = await _context.EventAttendances
            .FirstOrDefaultAsync(ea => ea.EventId == request.EventId && ea.UserPhone == request.UserPhone);
        if (existingAttendance != null)
        {
            throw new InvalidOperationException("User is already signed up for this event.");
        }

        var eventAttendance = new EventAttendance
        {
            EventId = request.EventId,
            UserPhone = request.UserPhone
        };

        _context.EventAttendances.Add(eventAttendance);
        await _context.SaveChangesAsync();
    }

    public async Task<Event> UpdateEventAsync(int id, UpdateEventModel model)
    {
        var eventEntity = await _context.Events.FindAsync(id);

        if (eventEntity == null)
        {
            throw new KeyNotFoundException("Event not found.");
        }

        if (!DateTime.TryParse(model.fromDate, out DateTime fromDate))
        {
            throw new ArgumentException("Invalid FromDate format.");
        }
        if (!DateTime.TryParse(model.toDate, out DateTime toDate))
        {
            throw new ArgumentException("Invalid ToDate format.");
        }

        eventEntity.Name = model.Name;
        eventEntity.Description = model.Description;
        eventEntity.FromDate = fromDate;
        eventEntity.ToDate = toDate;
        eventEntity.EventType = model.EventTypeId;
        

        await _context.SaveChangesAsync();

        return eventEntity;
    }

    public async Task DeleteEventAsync(int id)
    {
        var eventEntity = await _context.Events.FindAsync(id);
        if (eventEntity == null)
        {
            throw new KeyNotFoundException("Event not found.");
        }

        _context.Events.Remove(eventEntity);
        await _context.SaveChangesAsync();
    }

    public IQueryable<EventAttendance> GetEventShifts(int eventId) 
    {
        return _context.EventAttendances.Where(ea => ea.EventId == eventId);
    }
    
    public async Task<Event> CloneEventAsync(int sourceEventId, CloneEventModal model)
    {
        if (model == null)
        {
            throw new ArgumentNullException(nameof(model));
        }

        
        var sourceEvent = await _context.Events
            .Include(e => e.EventAttendances)
            .FirstOrDefaultAsync(e => e.Id == sourceEventId);

        if (sourceEvent == null)
        {
            throw new KeyNotFoundException($"Source event with ID {sourceEventId} not found.");
        }

        
        var eventType = await _context.EventTypes.FindAsync(model.EventTypeId);
        if (eventType == null)
        {
            throw new KeyNotFoundException($"Event type with ID {model.EventTypeId} not found.");
        }

        
        var newEvent = new Event
        {
            Name = model.Name,
            Description = model.Description,    
            FromDate = model.FromDate,
            ToDate = model.ToDate,
            Creator = model.Creator,
            EventType = model.EventTypeId,
            EventTemplateId = sourceEvent.EventTemplateId, 
            CreatedDate = DateTime.Now,
        };

        _context.Events.Add(newEvent);
        await _context.SaveChangesAsync();

        
        if (sourceEvent.EventAttendances.Any())
        {
            foreach (var sourceShift in sourceEvent.EventAttendances)
            {
                var clonedShift = new EventAttendance
                {
                    EventId = newEvent.Id,
                    Role = sourceShift.Role,
                    FromDate = newEvent.FromDate,  
                    ToDate = newEvent.ToDate,      
                    UserPhone = null 
                };
            
                _context.EventAttendances.Add(clonedShift);
            }
        
            await _context.SaveChangesAsync();
        }

        return newEvent;
    }

}