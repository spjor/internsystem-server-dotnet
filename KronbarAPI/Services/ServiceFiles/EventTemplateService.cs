using KronbarAPI.Data;
using KronbarAPI.Models.Entities;
using KronbarAPI.Models.DTO;
using KronbarAPI.Models.UpdateModels;
using KronbarAPI.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace KronbarAPI.Services
{
    public class EventTemplateService : IEventTemplateService
    {
        private readonly KronbarContext _context;

        public EventTemplateService(KronbarContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EventTemplateDTO>> GetAllEventTemplatesAsync()
        {
            var eventTemplates = await _context.EventTemplates
                .Include(et => et.RequiredRoles)
                    .ThenInclude(etr => etr.Role)
                .ToListAsync();

            return eventTemplates.Select(et => new EventTemplateDTO
            {
                Id = et.Id,
                Name = et.Name,
                Description = et.Description,
                DefaultDurationHours = et.DefaultDurationHours,
                RequiredRoles = et.RequiredRoles.Select(etr => new EventTemplateRoleDTO
                {
                    RoleId = etr.RoleId,
                    RoleName = etr.Role.Description,
                    RequiredQuantity = etr.RequiredQuantity
                }).ToList(),
                CreatedDate = et.CreatedDate
            });
        }

        public async Task<EventTemplateDTO?> GetEventTemplateByIdAsync(int id)
        {
            var eventTemplate = await _context.EventTemplates
                .Include(et => et.RequiredRoles)
                    .ThenInclude(etr => etr.Role)
                .FirstOrDefaultAsync(et => et.Id == id);

            if (eventTemplate == null)
                return null;

            return new EventTemplateDTO
            {
                Id = eventTemplate.Id,
                Name = eventTemplate.Name,
                Description = eventTemplate.Description,
                DefaultDurationHours = eventTemplate.DefaultDurationHours,
                RequiredRoles = eventTemplate.RequiredRoles.Select(etr => new EventTemplateRoleDTO
                {
                    RoleId = etr.RoleId,
                    RoleName = etr.Role.Description,
                    RequiredQuantity = etr.RequiredQuantity
                }).ToList(),
                CreatedDate = eventTemplate.CreatedDate
            };
        }

        public async Task<EventTemplateDTO> CreateEventTemplateAsync(CreateEventTemplateDTO createDTO)
        {
            var eventTemplate = new EventTemplate
            {
                Name = createDTO.Name,
                Description = createDTO.Description,
                DefaultDurationHours = createDTO.DefaultDurationHours,
                CreatedDate = DateTime.UtcNow,
                RequiredRoles = createDTO.RequiredRoles.Select(r => new EventTemplateRole
                {
                    RoleId = r.RoleId,
                    RequiredQuantity = r.RequiredQuantity
                }).ToList()
            };

            _context.EventTemplates.Add(eventTemplate);
            await _context.SaveChangesAsync();

            return await GetEventTemplateByIdAsync(eventTemplate.Id);
        }

        public async Task<EventTemplateDTO?> UpdateEventTemplateAsync(int id, UpdateEventTemplateDTO updateDto)
        {
            var eventTemplate = await _context.EventTemplates
                .Include(et => et.RequiredRoles)
                .FirstOrDefaultAsync(et => et.Id == id);

            if (eventTemplate == null)
                return null;

            eventTemplate.Name = updateDto.Name;
            eventTemplate.Description = updateDto.Description;
            eventTemplate.DefaultDurationHours = updateDto.DefaultDurationHours;

            _context.EventTemplateRoles.RemoveRange(eventTemplate.RequiredRoles);
            
            eventTemplate.RequiredRoles = updateDto.RequiredRoles.Select(r => new EventTemplateRole
            {
                EventTemplateId = id,
                RoleId = r.RoleId,
                RequiredQuantity = r.RequiredQuantity
            }).ToList();

            await _context.SaveChangesAsync();

            return await GetEventTemplateByIdAsync(id);
        }

        public async Task<bool> DeleteEventTemplateAsync(int id)
        {
            var eventTemplate = await _context.EventTemplates
                .Include(et => et.RequiredRoles)
                .FirstOrDefaultAsync(et => et.Id == id);

            if (eventTemplate == null)
                return false;

            _context.EventTemplates.Remove(eventTemplate);
            await _context.SaveChangesAsync();
            
            return true;
        }

        public async Task<IEnumerable<Role>> GetAllRolesAsync()
        {
            return await _context.Role.ToListAsync();
        }
    }
}