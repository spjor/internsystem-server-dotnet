namespace KronbarAPI.Models.DTO;

public class EventDTO
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public int EventType { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public string Creator { get; set; }
    public DateTime CreatedDate { get; set; }
    public EventTypeDTO EventTypeDetails { get; set; }

    public int? EventTemplateId { get; set; }
    public EventTemplateDTO? EventTemplateDetails { get; set; }
    public List<EventAttendanceDTO> EventAttendances { get; set; }
}