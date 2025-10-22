using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KronbarAPI.Models.Entities;

[Table("EventTemplate", Schema = "dbo")]
public class EventTemplate
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    [Column(TypeName = "varchar(100)")]
    public string Name { get; set; }
    
    [Column(TypeName = "varchar(500)")]
    public string? Description { get; set; }
    
    public int? DefaultDurationHours { get; set; }
    
    [DefaultValue(0)]
    public int Hidden { get; set; } = 0;
    
    public DateTime CreatedDate { get; set; }
    
    // Navigation properties
    public virtual ICollection<EventTemplateRole> RequiredRoles { get; set; }
    public virtual ICollection<Event> Events { get; set; }
}