using System.ComponentModel.DataAnnotations;

namespace KronbarAPI.Models;

public record LoginModel
{
    [Required]
    [StringLength(8, MinimumLength = 8, ErrorMessage = "The phone field must be 8 digits")]
    public string Username { get; init; }
    
    [Required]
    [DataType(DataType.Password)]
    public string Password { get; init; }
}