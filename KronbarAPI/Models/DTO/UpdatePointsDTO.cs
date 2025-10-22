namespace KronbarAPI.Models.DTO;

public class UpdatePointsDTO
{
    public decimal NewPoints { get; set; }
    public string PointsChangeText { get; set; }
    public string UpdatedPointsBy { get; set; }
}