namespace KronbarAPI.Models.DTO;

public class EventAttendanceDTO
{
    
    public int Id { get; set; }
    public int EventId { get; set; }
    public string? UserPhone { get; set; }
    public string? UserName { get; set; }
    public string? RoleDescription { get; set; }
    public int Role { get; set; }
    public DateTime From { get; set; }
    public DateTime To { get; set; }
}