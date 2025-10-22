using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using KronbarAPI.Configurations;
using KronbarAPI.Data;
using KronbarAPI.Models;
using KronbarAPI.Models.Entities;
using KronbarAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace KronbarAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class LoginController : Controller
{
    private readonly KronbarContext _context;
    private readonly IConfiguration _configuration;
    private readonly IHashingService _hashingService;

    public LoginController(KronbarContext context, IConfiguration configuration, IHashingService hashingService)
    {
        this._context = context;
        this._configuration = configuration;
        this._hashingService = hashingService;
    }
    
    /// <summary>
    /// Authenticates a user based on provided login information.
    /// </summary>
    /// <param name="login">The login model containing the user's credentials.</param>
    /// <returns>An IActionResult that represents the result of the authentication process.</returns>
    /// <response code="200">Login was successful.</response>
    /// <response code="400">Model validation failed.</response>
    /// <response code="401">Login failed due to incorrect username or password.</response>
    [HttpPost]
    public async Task<IActionResult> Login([FromBody] LoginModel login)
    {
        

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var user = await authenticate(login);
        var token = GenerateJwtToken(login.Username);


        if (user != null)
        {
            var roles = user.UserRole?.Select(ur => new
            {
                description = ur.TheRole.Description
            }).ToList();
            return Ok(new { message = "Login successful", phone = user.Phone, priviledge = user.Priveledge, roles = roles, token });
        }
        else
        {
            return Unauthorized(new { message = "Username or password is incorrect" });
        }
    }



    /// <summary>
    /// Validates the user credentials against the database.
    /// </summary>
    /// <param name="login">The login model with the username and password to authenticate.</param>
    /// <returns>A Task result containing a boolean indicating whether authentication was successful.</returns>
    private async Task<User> authenticate(LoginModel login)
    {
        // Case-insensitive comparison for user identification, 
        // and handle null or whitespace cases.
        if (string.IsNullOrWhiteSpace(login.Username))
        {
            return null;
        }

        // Securely fetch the user based on the provided username (phone)
        var user = await _context.Users
            .Include(u => u.UserRole)
                .ThenInclude(ur => ur.TheRole)
            .FirstOrDefaultAsync(u => u.Phone.Equals(login.Username));
    
        // If user was not found, authentication fails
        if (user == null)
        {
            return null;
        }
        

        var salt = user.Salt;
        var hash = _hashingService.HashPassword(login.Password, salt);
        
        if(!hash.Equals(user.Hash)) {
            return null;
        }

        return user;
    }


    private string GenerateJwtToken(string username)
    {
        var jwtSettings = _configuration.GetSection("Jwt").Get<JwtSettings>();
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, username)
        };
        
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtSettings.Issuer,
            audience: jwtSettings.Audience,
            claims: claims,
            expires: DateTime.Now.AddMinutes(jwtSettings.DurationInMinutes),
            signingCredentials: creds
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}