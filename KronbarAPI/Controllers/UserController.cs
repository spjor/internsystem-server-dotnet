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
public class UserController : Controller
{
    private readonly IUserService _userService;
    private readonly IHashingService _hashingService;

    public UserController(IUserService userService,IHashingService hashingService)
    {
        _userService = userService;
        _hashingService = hashingService;
    }

    [HttpGet]
    public async Task<IActionResult> AllUsers()
    {
        var users = await _userService.GetAllUsersAsync();
        return Ok(users);
    }

    [HttpGet("inactive")]
    public async Task<IActionResult> InactiveUsers()
    {
        var users = await _userService.GetInactiveUsersAsync();
        return Ok(users);
    }

    [HttpGet("{phone}")]
    public async Task<IActionResult> SpecificUser(string phone)
    {
        var user = await _userService.GetUserByPhoneAsync(phone);
        if (user == null)
        {
            return NotFound("User not found.");
        }
        return Ok(user);
    }

    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RegisterModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var salt = _hashingService.GenerateSalt();
        var hash = _hashingService.HashPassword(model.Password, salt);

        var user = new User
        {
            Name = model.Name,
            Phone = model.Phone,
            Hash = hash,
            Salt = salt,
            SSN = model.SSN,
            Email = model.Email,
            Priveledge = model.Priveledge
        };

        await _userService.CreateUserAsync(user, model.Roles);

        return Ok(new { phone = user.Phone });
    }

    
    [HttpPut("{phone}/points")]
    public async Task<IActionResult> UpdateUserPoints(string phone, [FromBody] UpdatePointsDTO dto)
    {
        try
        {
            await _userService.UpdateUserPointsAsync(phone, dto.NewPoints, dto.PointsChangeText, dto.UpdatedPointsBy);
            return Ok(new { message = "Points updated successfully." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error updating points", error = ex.Message });
        }
    }

    

    [HttpPut("{phone}/update-info")]
    public async Task<IActionResult> UpdateUserInfo(string phone, [FromBody] UpdateUserInfoRequest dto)
    {
        try
        {
            await _userService.UpdateUserInfoAsync(phone, dto.Name, dto.Email, dto.SSN, dto.Priviledge, dto.ShiftRequirement); 
            return Ok(new { message = "User info updated successfully." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error updating user info", error = ex.Message });
        }
    }

    
    [HttpPut("{phone}/suspend")]
    public async Task<IActionResult> SuspendUser(string phone, [FromBody] SuspendUserDTO suspendData)
    {
        try
        {
            if (string.IsNullOrEmpty(suspendData.SuspendedByPhone))
            {
                return BadRequest(new { message = "SuspendedByPhone is required." });
            }

            var success = await _userService.SuspendUserAsync(phone, suspendData, suspendData.SuspendedByPhone);
        
            if (success)
            {
                return Ok(new 
                { 
                    message = "User suspended successfully", 
                    suspendedDate = suspendData.SuspendedDate, 
                    suspensionReason = suspendData.SuspensionReason  
                });
            }
            return StatusCode(500, "An error occurred while suspending the user.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, "An error occurred: " + ex.Message);
        }
    }

    

    [HttpPut("{phone}/templeave")]
    public async Task<IActionResult> MarkUserTempleave(string phone, [FromBody] TempleaveDTO templeaveData)
    {
        try
        {
            if (string.IsNullOrEmpty(templeaveData.TempleaveByPhone))
            {
                return BadRequest(new { message = "TempleaveByPhone is required." });
            }

            var success = await _userService.MarkUserTempleaveAsync(phone, templeaveData, templeaveData.TempleaveByPhone);

            if (success)
            {
                return Ok(new 
                { 
                    message = "User marked as on templeave successfully", 
                    templeaveDate = templeaveData.TempleaveDate, 
                    templeaveText = templeaveData.TempleaveText 
                });
            }

            return StatusCode(500, "An error occurred while marking the user for templeave.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, "An error occurred: " + ex.Message);
        }
    }

    [HttpPost("updateStatus")]
    public async Task<IActionResult> UpdateUserStatus([FromQuery] string phone, [FromQuery] bool? suspended = null, [FromQuery] bool? temporaryLeave = null)
    {
        if (string.IsNullOrEmpty(phone))
        {
            return BadRequest("Phone number is required.");
        }

        try
        {
            await _userService.UpdateUserStatusAsync(phone, suspended, temporaryLeave);
            return Ok(new { Message = "User status updated successfully." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    
    [HttpPut("{phone}/update-roles")]
    public async Task<IActionResult> UpdateUserRoles(string phone, [FromBody] List<int> roleIds)
    {
        try
        {
            var success = await _userService.UpdateUserRolesAsync(phone, roleIds);
            if (success)
            {
                return Ok(new { message = "Roles updated successfully" });
            }
            return StatusCode(500, "An error occurred while updating roles.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, "An error occurred: " + ex.Message);
        }
    }

    
    [HttpPut("{phone}/update-phone")]
    public async Task<IActionResult> UpdatePhone(string phone, [FromBody] UpdateUserPhone model)
    {
        if (string.IsNullOrWhiteSpace(model.Phone))
        {
            return BadRequest("New phone number is required.");
        }

        try
        {
            var success = await _userService.UpdatePhoneAsync(phone, model.Phone);
            if (success)
            {
                return Ok(new
                {
                    message = "Phone number updated successfully",
                    requiresLogout = true,
                    newPhone = model.Phone
                });
            }
            return StatusCode(500, "An error occurred while updating the phone number.");
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, "An error occurred: " + ex.Message);
        }
    }

    [HttpPut("{phone}/update-email")]
    public async Task<IActionResult> UpdateEmail(string phone, [FromBody] UpdateUserEmail model)
    {
        if (string.IsNullOrWhiteSpace(model.Email))
        {
            return BadRequest("New email is required.");
        }

        try
        {
            var success = await _userService.UpdateEmailAsync(phone, model.Email);
            if (success)
            {
                return Ok(new { message = "Email updated successfully" });
            }
            return StatusCode(500, "An error occurred while updating the email.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, "An error occurred: " + ex.Message);
        }
    }
    

    [HttpPut("{phone}/update-password")]
    public async Task<IActionResult> UpdatePassword(string phone, [FromBody] UpdateUserPassword model)
    {
        if (string.IsNullOrWhiteSpace(model.Password))
        {
            return BadRequest("New password is required.");
        }

        try
        {
            var success = await _userService.UpdatePasswordAsync(phone, model.Password);
            if (success)
            {
                return Ok(new { message = "Password updated successfully" });
            }
            return StatusCode(500, "An error occurred while updating the password.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, "An error occurred: " + ex.Message);
        }
    }
    [HttpPost("{phone}/verify-password")]
    public async Task<IActionResult> VerifyPassword(string phone, [FromBody] VerifyPasswordModel model)
    {
        if (string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(model.Password))
        {
            return BadRequest("Phone number and password are required.");
        }

        var isVerified = await _userService.VerifyPasswordAsync(phone, model.Password);
        if (isVerified)
        {
            return Ok(new { verified = true });
        }
        else
        {
            return Unauthorized(new { verified = false });
        }
    }
    
    [HttpPost("{phone}/assign-role")]
    public async Task<IActionResult> AssignRoles(string phone, [FromBody] UpdateRoleUser updateRoleUser)
    {
        if (updateRoleUser.RoleId <= 0)
        {
            return BadRequest("Invalid Role ID.");
        }

        try
        {
            var success = await _userService.AddRoleToUserAsync(phone, updateRoleUser.RoleId);
            if (success)
            {
                return Ok(new { message = "Role assigned successfully" });
            }
            return StatusCode(500, "An error occurred while assigning the role.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, "An error occurred: " + ex.Message);
        }

    }

    [HttpDelete("{phone}")]
    public async Task<IActionResult> RemoveUser(string phone)
    {
        try
        {
            var success = await _userService.DeleteUserAsync(phone);
            if (success)
            {
                return Ok(new { message = "User deleted successfully" });
            }
            return NotFound(new { message = "User not found" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, "An error occurred: " + ex.Message);
        }
    }
    
    /*
     * Request and resets
     */
    
    [HttpPost("request-password-reset")]
    public async Task<IActionResult> RequestPasswordReset([FromBody] RequestPasswordModel model)
    {
        try
        {
            await _userService.RequestPasswordResetAsync(model.Email);
            return Ok("Password reset link has been sent.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordModel model)
    {
        try
        {
            await _userService.ResetPasswordAsync(model.Token, model.NewPassword);
            return Ok("Password has been reset successfully.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}

