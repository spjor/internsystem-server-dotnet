using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KronbarAPI.Models.Entities;


[Table("Role", Schema = "dbo")]
public class Role
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int RoleId { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Description { get; set; }
    
    [Required]
    public int shiftRequirement { get; set; }
    
    [Required]
    public decimal shiftWeight { get; set; }

    public virtual ICollection<UserRole> UserRoles { get; set; }
    public virtual ICollection<EventAttendance> EventAttendances { get; set; }
    
}