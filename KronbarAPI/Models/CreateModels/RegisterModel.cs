using System.ComponentModel.DataAnnotations;
using KronbarAPI.Models.Entities;

namespace KronbarAPI.Models;

public record RegisterModel
{
    
    [Required]
    [StringLength(8, MinimumLength = 8, ErrorMessage = "The phone number must be 8 digits long")]
    public string Phone { get; set; }
    
    [Required]
    [StringLength(20, MinimumLength = 2, ErrorMessage = "between 2 and 20 characters")]
    public string Name { get; set; }
    
    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Required]
    public string SSN { get; set; }

    [Required]
    public string Email { get; set; }

    [Required]
    public Priviledge Priveledge { get; set; }

    [Required]
    public List<int> Roles { get; set; }
    
}