using System.ComponentModel.DataAnnotations;
using KronbarAPI.Models.DTO;

namespace KronbarAPI.Models.UpdateModels;

public class UpdateEventTemplateDTO
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    [Range(1, 24)]
    public int? DefaultDurationHours { get; set; }
    
    [Required]
    public List<EventTemplateRoleDTO> RequiredRoles { get; set; } = new List<EventTemplateRoleDTO>();
}