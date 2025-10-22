namespace KronbarAPI.Models.DTO;

public class EventTemplateRoleDTO
{
    public int RoleId { get; set; }
    public string RoleName { get; set; }  
    public string? RoleDescription { get; set; }
    
    public int? RequiredQuantity { get; set; }
}
