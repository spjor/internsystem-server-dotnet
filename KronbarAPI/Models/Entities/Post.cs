using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KronbarAPI.Models.Entities;

[Table("Post", Schema = "dbo")]
public class Post
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    [Column(TypeName = "NVARCHAR(MAX)")]
    public string Text { get; set; }
    
    public DateTime Date { get; set; }
    
    
    [ForeignKey("User")]
    [MaxLength(8)]
    [Column(TypeName = "char(8)")]
    public string Poster { get; set; }

    [DefaultValue(0)]
    public int Visibility { get; set; } = 0;
    
    [MaxLength(50)]
    public string Title { get; set; } = string.Empty;
    
    public virtual User ThePoster { get; set; }
    public PostCategory Category { get; set; } 
    
}