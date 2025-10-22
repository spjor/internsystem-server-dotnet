using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using KronbarAPI.Models.Entities;

namespace KronbarAPI.Models;

public class PostRegisterModel
{
    [Required]
    [StringLength(50, MinimumLength = 0)]
    public string Title { get; set; }
    
    [Required]
    [StringLength(255, MinimumLength = 0)]
    public string Text { get; set; } 

    [Required]
    [StringLength(8, MinimumLength = 0)] 
    public string PosterPhone { get; set; }

    [DefaultValue(0)]
    public int Visibility { get; set; } = 0;
    
    public DateTime DateTime { get; set; }
    public PostCategory Category { get; set; }
    
    
}