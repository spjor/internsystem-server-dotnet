using static ShiftRequest;

public class ShiftRequestModel
{
    public int Id { get; set; }
    public int ShiftId { get; set; }
    public string UserPhone { get; set; }
    public string UserName { get; set; }
    public RequestAction Action { get; set; }
    public RequestState Status { get; set; }
    
}