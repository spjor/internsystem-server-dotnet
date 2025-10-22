using KronbarAPI.Models.Entities;

namespace KronbarAPI.Models;

public class UpdatePostModel
{
    public string Text { get; set; }
    public DateTime Date { get; set; }
    public int Visibility { get; set; }
    public string Title { get; set; }
    public PostCategory Category { get; set; }
}