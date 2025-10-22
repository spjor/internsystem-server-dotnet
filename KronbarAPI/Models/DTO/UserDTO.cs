using KronbarAPI.Models.Entities;

namespace KronbarAPI.Models.DTO;

public class UserBaseDTO
{
    public string Phone { get; set; }
    public string Name { get; set; }
    public string SSN { get; set; }
    public string Email { get; set; }
    public Priviledge Priveledge { get; set; }
    public DateTime LastLogin { get; set; }
    
    public bool Suspended { get; set; }
    public decimal Points { get; set; } 
    public int TotalShifts { get; set; } 
    public int ShiftsThisSemester { get; set; } 
    
    public int ShiftRequirement { get; set; }
    
    public bool Temporaryleave { get; set; }
    
    public string SuspendedText { get; set; }
    public string TempleaveText { get; set; }
    public string PointsChangeText { get; set; }

    public List<RoleDTO> Roles { get; set; }
}

public class UserDTO : UserBaseDTO { }

public class InactiveUserDTO : UserBaseDTO
{
    public string? SuspenderName { get; set; }
    public string? SuspenderPhone { get; set; }
    public DateTime? SuspendedDate { get; set; }
}