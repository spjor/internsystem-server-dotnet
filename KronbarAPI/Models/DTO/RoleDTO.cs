namespace KronbarAPI.Models.DTO;

public class RoleDTO
{
    public int RoleId { get; set; }
    public string Description { get; set; }
    public int shiftRequirement { get; set; }
    
    public decimal shiftWeight { get; set; }
    
    
}