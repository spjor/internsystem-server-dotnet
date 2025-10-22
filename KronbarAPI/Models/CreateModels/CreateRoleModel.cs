using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace KronbarAPI.Models;

public record CreateRoleModel
{
    [Required]
    [MaxLength(100)]
    public string Description { get; set; }
    
    [Required]
    public int shiftRequirement { get; set; }
    
    [Required]
    public decimal shiftWeight { get; set; }

}