using KronbarAPI.Models.DTO;
using KronbarAPI.Models.Entities;
using KronbarAPI.Models.UpdateModels;

namespace KronbarAPI.Services.Interface;

public interface IEventTemplateService
{
    Task<IEnumerable<EventTemplateDTO>> GetAllEventTemplatesAsync();
    Task<EventTemplateDTO?> GetEventTemplateByIdAsync(int id);
    Task<EventTemplateDTO> CreateEventTemplateAsync(CreateEventTemplateDTO createDTO);
    Task<EventTemplateDTO?> UpdateEventTemplateAsync(int id, UpdateEventTemplateDTO updateDTO);
    Task<bool> DeleteEventTemplateAsync(int id);
    Task<IEnumerable<Role>> GetAllRolesAsync();
}