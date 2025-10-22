using KronbarAPI.Models.Entities;

namespace KronbarAPI.Models.DTO;

public class PostDTO
{
    public int Id { get; set; }
    
    public DateTime Date { get; set; }
    
    public PostUserDTO Poster { get; set; }
    
    public int Visibility { get; set; }
    
    public string Title { get; set; }

    public string Text { get; set; }
    
    public PostCategory Category { get; set; }
    
}


public class PostUserDTO
{
    public string phone { get; set; }
    public string name { get; set; }
}