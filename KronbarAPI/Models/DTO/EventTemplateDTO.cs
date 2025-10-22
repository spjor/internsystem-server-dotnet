namespace KronbarAPI.Models.DTO;

public class EventTemplateDTO
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public int? DefaultDurationHours { get; set; }
    public List<EventTemplateRoleDTO> RequiredRoles { get; set; } = new List<EventTemplateRoleDTO>();
    public DateTime CreatedDate { get; set; }
}