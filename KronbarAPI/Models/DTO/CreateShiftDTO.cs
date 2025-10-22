namespace KronbarAPI.Models.DTO;

public class CreateShiftDTO
{
    public int EventId { get; set; }
    public int Role { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    
    public int Amount { get; set; }

}