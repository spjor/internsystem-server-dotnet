using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KronbarAPI.Models.Entities;

[Table("EventType", Schema = "dbo")]
public class EventType
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [System.ComponentModel.DataAnnotations.Schema.Column("name", TypeName = "varchar(255) collate SQL_Latin1_General_CP1_CI_AS")]
    public string Name { get; set; }

    public int HiddenShift { get; set; }

    public int HiddenPublic { get; set; }

    public int Intern { get; set; }

    [Column(TypeName = "bit")]
    [DefaultValue(false)]
    public bool ApproveFirst { get; set; } = false; // Default value
}