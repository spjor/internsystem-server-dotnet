namespace KronbarAPI.Models;

public class UpdateRoleModel
{
    public string Description { get; set; }
    public int shiftRequirement { get; set; }
    public decimal shiftWeight { get; set; }
}