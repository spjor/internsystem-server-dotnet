using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KronbarAPI.Models.Entities;



[Table("Event", Schema = "dbo")]
public class Event
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    [MaxLength(20)]
    [Column(TypeName = "varchar(20)")]
    public string Name { get; set; } 
    
    [MaxLength(255)]
    [Column(TypeName = "varchar(255)")]
    public string? Description { get; set; } 
    
    public int EventType { get; set; } 
    
    public DateTime FromDate { get; set; }
    
    public DateTime ToDate { get; set; }
    
    [MaxLength(8)]
    [Column(TypeName = "char(8)")]
    public string Creator { get; set; } 
    
    public DateTime CreatedDate { get; set; }
    
    public int? EventTemplateId { get; set; } 
    
    
    // Navigation properties
    [ForeignKey("EventType")]
    public virtual EventType EventTypeNavigation { get; set; }
    
    [ForeignKey("EventTemplateId")]
    public virtual EventTemplate? EventTemplate { get; set; }
    
    public virtual ICollection<EventAttendance> EventAttendances { get; set; }
}