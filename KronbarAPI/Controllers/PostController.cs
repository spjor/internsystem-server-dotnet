using KronbarAPI.Data;
using KronbarAPI.Models;
using KronbarAPI.Models.DTO;
using KronbarAPI.Models.Entities;
using KronbarAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KronbarAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class PostController : Controller
{
    private readonly IPostService _postService;
    private readonly IUserService _userService;

    public PostController(IPostService postService, IUserService userService)
    {
        _postService = postService;
        _userService = userService;
    }

    //[Authorize]
    [HttpGet]
    public async Task<IActionResult> allPosts()
    {
        var priviledgeClaim = User.FindFirst("privilege")?.Value;
        Console.WriteLine($"Privilege claim from JWT: {priviledgeClaim}");
        
        Priviledge userPriviledge = Priviledge.Ordinary;
        if (priviledgeClaim != null && Enum.TryParse<Priviledge>(priviledgeClaim, out var parsedPrivilege))
        {
            userPriviledge = parsedPrivilege;
        }
        
        Console.WriteLine($"Parsed user privilege: {userPriviledge}");
        var posts = await _postService.AllPostsAsync(userPriviledge);
    
        return Ok(posts);
    }

    //[Authorize]
    [HttpGet("category/{category}")]
    public async Task<IActionResult> GetPostsByCategory(PostCategory category)
    {
        var posts = await _postService.GetPostsByCategoryAsync(category);
        return Ok(posts);
    }
    //[Authorize]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> getOnePost(int id)
    {
        if (id == null)
        {
            return BadRequest("Post id is required.");
        }

        var post = await _postService.GetPostAsync(id);

        if (post == null)
        {
            return NotFound("Post not found lol");
        }

        return Ok(post);

    }
    
    //[Authorize]
    [HttpPost]
    public async Task<IActionResult> CreatePost([FromBody] PostRegisterModel postModel)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState); 
        }

        var newPost = await _postService.CreatePostAsync(postModel);
        return Ok(new { message = "Post created successfully", PostId = newPost.Id });
    }

    
    //[Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePost(int id, [FromBody] UpdatePostModel updatedPostModel)
    {
        if (updatedPostModel == null)
        {
            return BadRequest("Invalid post data.");
        }

        try
        {
            var result = await _postService.UpdatePostAsync(id, updatedPostModel);
            return Ok(result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound("Post not found.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    //[Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePost(int id)
    {
        try
        {
            var result = await _postService.DeletePostAsync(id);
            if (!result)
            {
                return NotFound("Post not found.");
            }
            return Ok("Post deleted successfully.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
    
}