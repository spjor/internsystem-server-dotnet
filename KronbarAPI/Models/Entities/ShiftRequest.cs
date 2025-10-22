using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShiftRequest", Schema = "dbo")]
public class ShiftRequest
{
    public enum RequestAction
    {
        Join
    }

    public enum RequestState
    {
        Accepted,
        Declined,
        Pending
    }

    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public int ShiftId { get; set; }

    public string UserPhone { get; set; }

    public RequestAction Action { get; set; }
    public RequestState Status { get; set; }
}