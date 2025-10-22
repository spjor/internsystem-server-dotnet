namespace KronbarAPI.Models;

public class UpdateShiftModel
{
    public int EventId { get; set; }
    public int Role { get; set; }
    public string? UserPhone { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
}