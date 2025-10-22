using KronbarAPI.Models.Entities;

public class EventShiftDTO
{
    public int? Id { get; set; }
    public int? EventId { get; set; }
    public string? EventName { get; set; }
    public int Role { get; set; }
    public string? RoleName { get; set; }
    public string? UserPhone { get; set; }
    public string? UserName { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate  { get; set; }
    
}