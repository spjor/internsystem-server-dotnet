namespace KronbarAPI.Models.DTO;

public class EventTypeDTO
{
    public int Id { get; set; }
    public bool ApproveFirst { get; set; }
    public int HiddenPublic { get; set; }
    public int HiddenShift { get; set; }
    public int Intern { get; set; }
    public string Name { get; set; }
}