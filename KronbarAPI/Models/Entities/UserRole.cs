using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KronbarAPI.Models.Entities;


[Table("UserRole", Schema = "dbo")]
public class UserRole
{
    [Key]
    [MaxLength(8)]
    [Column(TypeName = "char(8)", Order = 1)]
    public string Phone { get; set; }

    [Key, Column(Order = 2)]
    public int Role { get; set; }

    // Navigation properties
    [ForeignKey("Phone")]
    public virtual User? User { get; set; }
    
    [ForeignKey("Role")]
    public virtual Role? TheRole { get; set; }
}