using KronbarAPI.Data;
using KronbarAPI.Models;
using KronbarAPI.Models.DTO;
using KronbarAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace KronbarAPI.Services;

public interface IUserService
{
    Task<IEnumerable<UserDTO>> GetAllUsersAsync();
    Task<IEnumerable<User>> GetInactiveUsersAsync();
    Task<UserDTO> GetUserByPhoneAsync(string phone);
    Task<User> CreateUserAsync(User user, List<int> roleIds);
    Task<bool> UpdatePhoneAsync(string currentPhone, string newPhone);
    Task<bool> UpdateEmailAsync(string phone, string email);
    Task<bool> UpdateBirthdayAsync(string phone, string ssn);
    Task<bool> UpdatePasswordAsync(string phone, string newPassword);
    Task<bool> VerifyPasswordAsync(string phone, string password);
    Task<bool> AddRoleToUserAsync(string phone, int roleId);
    Task<bool> DeleteUserAsync(string phone);
    Task RequestPasswordResetAsync(string userPhone);
    Task ResetPasswordAsync(string token, string newPassword);

    Task UpdateUserShiftRequirement(string phone);
    Task<bool> UpdateUserInfoAsync(string phone, string name, string email, string ssn, int priviledge,
        int shiftRequirement);
    Task<bool> UpdateUserRolesAsync(string phone, List<int> roleIds);
    Task<bool> MarkUserTempleaveAsync(string phone, TempleaveDTO templeaveData, string templeaveByPhone);

    Task<bool> SuspendUserAsync(string phone, SuspendUserDTO suspendData, string suspendedByPhone);

    Task<bool> UpdateUserStatusAsync(string phone, bool? suspended = null, bool? temporaryLeave = null);

    Task UpdateUserPointsAsync(string phone, decimal newPoints, string pointsChangeText, string UpdatedPointsBy);

}
public class UserService : IUserService
{
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly KronbarContext _context;
    private readonly IHashingService _hashingService;
    private readonly ILogger<User> _logger;

    public UserService(ITokenService tokenService, IEmailService emailService, KronbarContext context, IHashingService hashingService)
    {
        _tokenService = tokenService;
        _emailService = emailService;
        _context = context;
        _hashingService = hashingService;
    }

    public async Task<IEnumerable<UserDTO>> GetAllUsersAsync()
    {
        var users = await _context.Users
            .Include(u => u.UserRole)
            .ThenInclude(ur => ur.TheRole)
            .Include(u => u.EventAttendances) 
            .ToListAsync();
        
        var userDTOs = users.Select(user => new UserDTO
        {
            Phone = user.Phone,
            Name = user.Name,
            Email = user.Email,
            SSN = user.SSN,
            Suspended = user.Suspended,
            Priveledge = user.Priveledge,
            LastLogin = user.LastLogin,
            Roles = user.UserRole.Select(ur => new RoleDTO
            {
                RoleId = ur.TheRole.RoleId,
                Description = ur.TheRole.Description,
                shiftRequirement = ur.TheRole.shiftRequirement
            }).ToList(),
            Points = user.Points, 
            TotalShifts = user.EventAttendances.Count(), 
            ShiftsThisSemester = user.EventAttendances.Count(ea => user.IsCurrentSemester(ea.FromDate)),
            ShiftRequirement = user.ShiftRequirement,
            Temporaryleave = user.Templeave,
            SuspendedText = user.SuspendedText,
            TempleaveText = user.TempleaveText,
            PointsChangeText = user.PointsChangeText
        }).ToList();

        return userDTOs;
    }

    public async Task<bool> UpdateUserStatusAsync(string phone, bool? suspended = null, bool? temporaryLeave = null)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Phone == phone);
        if (user == null)
        {
            throw new Exception("User not found");
        }

        if (suspended.HasValue)
        {
            user.Suspended = suspended.Value;
        }

        if (temporaryLeave.HasValue)
        {
            user.Templeave = temporaryLeave.Value;
        }

        _context.Users.Update(user);
        await _context.SaveChangesAsync();

        return true;
    }
    
    public async Task<IEnumerable<User>> GetInactiveUsersAsync()
    {
        return await _context.Users
            .Where(user => user.Suspended)
            .ToListAsync();
    }
    public async Task<UserDTO> GetUserByPhoneAsync(string phone)
    {
        var user = await _context.Users
            .Include(u => u.UserRole)
            .ThenInclude(ur => ur.TheRole)
            .Include(u => u.EventAttendances) 
            .FirstOrDefaultAsync(u => u.Phone == phone);

        if (user == null) return null;

        return new UserDTO
        {
            Phone = user.Phone,
            Name = user.Name,
            Email = user.Email,
            SSN = user.SSN,
            Priveledge = user.Priveledge,
            LastLogin = user.LastLogin,
            Points = user.Points, 
            TotalShifts = user.EventAttendances.Count(), 
            ShiftsThisSemester = user.EventAttendances.Count(ea => user.IsCurrentSemester(ea.FromDate)), 
            Roles = user.UserRole.Select(ur => new RoleDTO
            {
                RoleId = ur.TheRole.RoleId,
                Description = ur.TheRole.Description,
                shiftRequirement = ur.TheRole.shiftRequirement
            }).ToList()
        };
    }


    public async Task<User> CreateUserAsync(User user, List<int> roleIds)
    {
        if (user == null)
        {
            throw new ArgumentNullException(nameof(user), "User cannot be null");
        }

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        if (roleIds != null && roleIds.Any())
        {
            foreach (var roleId in roleIds)
            {
                await AddRoleToUserAsync(user.Phone, roleId); 
            }

            await UpdateUserShiftRequirement(user.Phone);
        }

        return user;
    }


    public async Task UpdateUserShiftRequirement(string phone)
    {
        var user = await _context.Users
            .Include(u => u.UserRole)
            .ThenInclude(ur => ur.TheRole) 
            .FirstOrDefaultAsync(u => u.Phone == phone);

        if (user != null && user.UserRole != null && user.UserRole.Any())
        {
            user.ShiftRequirement = user.UserRole.Max(ur => ur.TheRole?.shiftRequirement ?? 0);

            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
    }



    public async Task<bool> UpdateUserInfoAsync(string phone, string name, string email, string ssn, int priviledge, int shiftRequirement)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Phone == phone);

        if (user == null)
            throw new Exception("User not found.");

        if (!string.IsNullOrWhiteSpace(name)) user.Name = name;
        if (!string.IsNullOrWhiteSpace(email)) user.Email = email;
        if (!string.IsNullOrWhiteSpace(ssn)) user.SSN = ssn;
        if (Enum.IsDefined(typeof(Priviledge), priviledge)) user.Priveledge = (Priviledge)priviledge;
        else throw new ArgumentException("Invalid privilege value");

        user.ShiftRequirement = shiftRequirement; 

        _context.Users.Update(user);
        await _context.SaveChangesAsync();

        return true;
    }


    public async Task UpdateUserPointsAsync(string phone, decimal newPoints, string pointsChangeText, string UpdatedPointsBy)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Phone == phone);

        if (user != null)
        {
            user.Points = newPoints;
     
            user.PointsChangeText = $"Points changed by {UpdatedPointsBy}: {pointsChangeText}";
            user.UpdatedPointsBy = UpdatedPointsBy; 
            await _context.SaveChangesAsync();
        }
    }

    
    
    public async Task<bool> UpdatePhoneAsync(string currentPhone, string newPhone)
    {
        if (string.IsNullOrWhiteSpace(newPhone) || newPhone.Length != 8 || !newPhone.All(char.IsDigit))
        {
            throw new ArgumentException("Phone number must be exactly 8 digits");
        }

        var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Phone == newPhone);
        if (existingUser != null)
        {
            throw new InvalidOperationException("Phone number already exists");
        }

        using var transaction = await _context.Database.BeginTransactionAsync();
    
        try
        {
            var rowsAffected = await _context.Users
                .Where(u => u.Phone == currentPhone)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(u => u.Phone, newPhone));

            if (rowsAffected == 0)
            {
                throw new Exception("User not found.");
            }
            await _context.UserRecoveryTokens
                .Where(token => token.UserPhone == newPhone)
                .ExecuteDeleteAsync();

            await transaction.CommitAsync();
            return true;
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> UpdateEmailAsync(string phone, string email)
    {
        var user = await _context.Users
            .Include(u => u.UserRole)
            .ThenInclude(ur => ur.TheRole)
            .FirstOrDefaultAsync(u => u.Phone == phone);

        if (user == null) throw new Exception("User not found.");

        user.Email = email;
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
        return true; 
    }


    public async Task<bool> UpdateBirthdayAsync(string phone, string ssn)
    {
        var user = await _context.Users
            .Include(u => u.UserRole)
            .ThenInclude(ur => ur.TheRole)
            .FirstOrDefaultAsync(u => u.Phone == phone);

        if (user == null) throw new Exception("User not found.");

        user.SSN = ssn;
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
        return true; 
    }


    public async Task<bool> UpdateUserRolesAsync(string phone, List<int> roleIds)
    {
        var user = await _context.Users
            .Include(u => u.UserRole) 
            .FirstOrDefaultAsync(u => u.Phone == phone);

        if (user == null) throw new Exception("User not found.");

        var existingUserRoles = user.UserRole.ToList();
        foreach (var userRole in existingUserRoles)
        {
            _context.UserRoles.Remove(userRole);  
        }

        foreach (var roleId in roleIds)
        {
            var role = await _context.Role.FindAsync(roleId); 
            if (role != null)
            {
                user.UserRole.Add(new UserRole
                {
                    Phone = user.Phone,  
                    Role = roleId       
                });
            }
        }

        _context.Users.Update(user);  
        await _context.SaveChangesAsync();
        return true;
    }


    
    public async Task<bool> UpdatePasswordAsync(string phone, string newPassword)
    {
        var user = await _context.Users
            .Include(u => u.UserRole)
            .ThenInclude(ur => ur.TheRole)
            .FirstOrDefaultAsync(u => u.Phone == phone);

        if (user == null) throw new Exception("User not found.");

        var salt = _hashingService.GenerateSalt();
        user.Hash = _hashingService.HashPassword(newPassword, salt);
        user.Salt = salt;
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
        return true; 
    }


    public async Task<bool> VerifyPasswordAsync(string phone, string password)
    {
        var user = await _context.Users
            .Include(u => u.UserRole)
            .ThenInclude(ur => ur.TheRole)
            .FirstOrDefaultAsync(u => u.Phone == phone);

        if (user == null) return false;

        return _hashingService.VerifyPassword(user.Hash, user.Salt, password);
    }
    public async Task<bool> SuspendUserAsync(string phone, SuspendUserDTO suspendData, string suspendedByPhone)
    {
        try
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Phone == phone);
            if (user == null)
            {
                return false;  
            }

            user.Suspended = true;
            user.SuspendedBy = suspendedByPhone;  
            user.SuspendedDate = suspendData.SuspendedDate;

            user.SuspendedText = $"Suspended by {suspendedByPhone}: {suspendData.SuspensionReason}";

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return true;  
        }
        catch (Exception ex)
        {
            return false;  
        }
    }


    public async Task<bool> MarkUserTempleaveAsync(string phone, TempleaveDTO templeaveData, string templeaveByPhone)
    {
        try
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Phone == phone);
            if (user == null)
            {
                return false;  
            }

            user.Templeave = true;
            user.TempleaveBy = templeaveByPhone;  
            user.TempleaveDate = templeaveData.TempleaveDate;

            user.TempleaveText = $"Temporary leave accorded by {templeaveByPhone}: {templeaveData.TempleaveText}";

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return true;  
        }
        catch (Exception ex)
        {
            return false;
        }
    }




    public async Task<bool> AddRoleToUserAsync(string phone, int roleId)
    {
        var user = await _context.Users
            .Include(u => u.UserRole)
            .FirstOrDefaultAsync(u => u.Phone == phone);

        if (user == null) throw new Exception("User not found.");

        if (user.UserRole.Any(ur => ur.Role == roleId))
        {
            return true; 
        }

        user.UserRole.Add(new UserRole { Phone = phone, Role = roleId });
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteUserAsync(string phone)
    {
        var user = await _context.Users
            .Include(u => u.UserRole)
            .ThenInclude(ur => ur.TheRole)
            .FirstOrDefaultAsync(u => u.Phone == phone);

        if (user == null) return false;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return true; 
    }
    
    /*
     * Reset and recover password
     */

  public async Task RequestPasswordResetAsync(string email)
{
    var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    if (user == null)
    {
        
        throw new KeyNotFoundException("User with this email does not exist.");
    }

    var token = await _tokenService.GenerateTokenAsync(user.Phone, "PasswordReset");
    
    var resetLink = $"https://dev.kronbar.no/reset-password?token={Uri.EscapeDataString(token)}";
    
    var body = $@"
        <!DOCTYPE html>
        <html>
        <head>
            <style>
                body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                .button {{ 
                    display: inline-block; 
                    padding: 12px 24px; 
                    background-color: #228be6; 
                    color: white; 
                    text-decoration: none; 
                    border-radius: 5px; 
                    margin: 20px 0;
                }}
                .footer {{ margin-top: 30px; font-size: 12px; color: #666; }}
            </style>
        </head>
        <body>
            <div class='container'>
                <h2>Tilbakestill passord</h2>
                <p>Hei,</p>
                <p>Vi mottok en forespørsel om å tilbakestille passordet ditt for Kronbar-kontoen din.</p>
                <p>Klikk på knappen nedenfor for å tilbakestille passordet ditt:</p>
                <a href='{resetLink}' class='button'>Tilbakestill passord</a>
                <p>Denne lenken utløper om 1 time.</p>
                <p>Hvis du ikke ba om å tilbakestille passordet ditt, kan du ignorere denne e-posten.</p>
                <div class='footer'>
                    <p>Med vennlig hilsen,<br>Kronbar</p>
                </div>
            </div>
        </body>
        </html>
    ";

    await _emailService.SendEmailAsync(user.Email, "Tilbakestill Passord - Kronbar", body);
}


public async Task ResetPasswordAsync(string token, string newPassword)
{
    using var transaction = await _context.Database.BeginTransactionAsync();

    try
    {
        var isValidToken = await _tokenService.ValidateTokenAsync(token, "PasswordReset");

        if (!isValidToken)
        {
            throw new UnauthorizedAccessException("Invalid or expired token.");
        }

        var userToken = await _context.UserRecoveryTokens
            .FirstOrDefaultAsync(t => t.Token == token);


        if (userToken == null)
        {
            throw new KeyNotFoundException("Token not found in database.");
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Phone == userToken.UserPhone);


        if (user == null)
        {
            throw new KeyNotFoundException("User not found.");
        }

        var newSalt = _hashingService.GenerateSalt();
        var newHash = _hashingService.HashPassword(newPassword, newSalt);


        user.Salt = newSalt;
        user.Hash = newHash;

        _context.Users.Update(user);

        _context.UserRecoveryTokens.Remove(userToken);

        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

    }
    catch (Exception ex)
    {
        await transaction.RollbackAsync();
        throw;
    }
}

}
