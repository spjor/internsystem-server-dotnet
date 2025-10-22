using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KronbarAPI.Models.Entities;


[Table("EventAttendance", Schema = "dbo")]
public class EventAttendance
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    [ForeignKey("User")]
    public string? UserPhone { get; set; }
    
    [ForeignKey("Event")]
    public int EventId { get; set; }
    
    [ForeignKey("Role")]
    public int Role { get; set; }
    
    public DateTime FromDate { get; set; }
    
    public DateTime ToDate { get; set; }
    

    public virtual Event Event { get; set; }
    public virtual User User { get; set; }
    
    public virtual Role RoleNavigation { get; set; }



    


}