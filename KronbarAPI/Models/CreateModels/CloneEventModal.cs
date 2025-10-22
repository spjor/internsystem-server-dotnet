namespace KronbarAPI.Models;

public class CloneEventModal
{
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public string Creator { get; set; }
    public int EventTypeId { get; set; }
}
