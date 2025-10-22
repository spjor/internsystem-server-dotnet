using System.ComponentModel.DataAnnotations;

namespace KronbarAPI.Models;

public record EventRegisterModel
{
    public string Name { get; set; }
    public string? Description { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public string Creator { get; set; }
    public int EventTypeId { get; set; }
    
    public int? EventTemplateId { get; set; }
}