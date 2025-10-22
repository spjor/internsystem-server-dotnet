namespace KronbarAPI.Models.DTO;

public class SuspendUserDTO
{
    public DateTime SuspendedDate { get; set; }
    public string SuspensionReason { get; set; }
    public string SuspendedByPhone { get; set; }
}
