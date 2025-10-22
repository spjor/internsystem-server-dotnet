using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KronbarAPI.Models.Entities;

[Table("EventTemplateRole", Schema = "dbo")]
public class EventTemplateRole
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    public int EventTemplateId { get; set; }
    public int RoleId { get; set; }
    
    
    public int? RequiredQuantity { get; set; }
    
    // Navigation properties
    [ForeignKey("EventTemplateId")]
    public virtual EventTemplate EventTemplate { get; set; }
    
    [ForeignKey("RoleId")]
    public virtual Role Role { get; set; }
}