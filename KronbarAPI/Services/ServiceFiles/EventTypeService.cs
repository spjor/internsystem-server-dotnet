using KronbarAPI.Data;
using KronbarAPI.Models.DTO;
using KronbarAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace KronbarAPI.Services;

public interface IEventTypeService
{
    Task<List<EventTypeDTO>> GetAllEventTypesAsync();
    Task<EventTypeDTO> GetEventTypeByIdAsync(int id);
}

public class EventTypeService : IEventTypeService
{
    private readonly KronbarContext _context;

    public EventTypeService(KronbarContext context)
    {
        _context = context;
    }

    public async Task<List<EventTypeDTO>> GetAllEventTypesAsync()
    {
        var eventTypes = await _context.EventTypes
            .Select(et => new EventTypeDTO
            {
                Id = et.Id,
                Name = et.Name,
                ApproveFirst = et.ApproveFirst,
                HiddenPublic = et.HiddenPublic,
                HiddenShift = et.HiddenShift,
                Intern = et.Intern
            })
            .ToListAsync();

        return eventTypes;
    }

    public async Task<EventTypeDTO> GetEventTypeByIdAsync(int id)
    {
        var eventType = await _context.EventTypes
            .Where(et => et.Id == id)
            .Select(et => new EventTypeDTO
            {
                Id = et.Id,
                Name = et.Name,
                ApproveFirst = et.ApproveFirst,
                HiddenPublic = et.HiddenPublic,
                HiddenShift = et.HiddenShift,
                Intern = et.Intern
            })
            .FirstOrDefaultAsync();

        if (eventType == null)
        {
            throw new KeyNotFoundException("Event type not found.");
        }

        return eventType;
    }
}