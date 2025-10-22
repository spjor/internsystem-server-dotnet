using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace KronbarAPI.Models.Entities;



[Table("User", Schema = "dbo")]
public class User
{
    
    [Key]
    [StringLength(8, MinimumLength = 8, ErrorMessage = "The phone number must be 8 digits long")]
    [Column(TypeName = "char(8)")]
    public string Phone { get; set; }
    
    [MaxLength(64)]
    [Column(TypeName = "nvarchar(64)")]
    public string Name { get; set; }
    
    [MaxLength(64)]
    [Column(TypeName = "varchar(64)")]
    public string Hash { get; set; }
    
    [MaxLength(88)]
    [Column(TypeName = "char(88)")]
    public string Salt { get; set; }
    
    [MaxLength(6)]
    [Column(TypeName = "char(6)")]
    public string SSN { get; set; }
    
    [MaxLength(64)]
    [Column(TypeName = "varchar(64)")]
    public string Email { get; set; }

    public Priviledge Priveledge { get; set; }
    
    [DefaultValue(0)]
    public int ShiftRequirement { get; set; }
    
    public DateTime LastLogin { get; set; } = DateTime.Today;

    [DefaultValue(false)]
    public bool Suspended { get; set; } = false;

    public string? SuspendedBy { get; set; } = null;
    
    [ForeignKey("SuspendedBy")]
    public User? SuspendedByFk { get; set; } = null;

    public DateTime? SuspendedDate { get; set; } = null;

    public string? SuspendedText { get; set; } = null;
    
    [DefaultValue(false)]
    public bool Templeave { get; set; } = false;

    public string? TempleaveBy { get; set; } = null;
    
    [ForeignKey("TempleaveBy")]
    public User? TempleaveByFk { get; set; } = null;

    public DateTime? TempleaveDate { get; set; } = null;

    public string? TempleaveText { get; set; } = null;

    public string? PointsChangeText { get; set; } = null;

    public string? UpdatedPointsBy { get; set; } = null;


    
    [DefaultValue(0)]
    public decimal Points { get; set; }
    
    public virtual ICollection<UserRole> UserRole { get; set; }
    
    public virtual ICollection<EventAttendance> EventAttendances { get; set; }
    
    public virtual ICollection<Post> Posts { get; set; } = new HashSet<Post>();

    // helper method
    public bool IsCurrentSemester(DateTime eventDate)
    {
        var currentYear = DateTime.Now.Year;
        var currentMonth = DateTime.Now.Month;

        if (currentMonth >= 1 && currentMonth <= 6) 
        {
            return eventDate.Year == currentYear && eventDate.Month >= 1 && eventDate.Month <= 6;
        }
        else 
        {
            return eventDate.Year == currentYear && eventDate.Month >= 8 && eventDate.Month <= 12;
        }
    }

}