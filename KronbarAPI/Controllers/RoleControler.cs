using KronbarAPI.Models;
using KronbarAPI.Models.Entities;
using KronbarAPI.Services;
using Microsoft.AspNetCore.Mvc;


namespace KronbarAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRoles()
        {
            var roles = await _roleService.AllRolesAsync();
            return Ok(roles);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRole(int id)
        {
            var role = await _roleService.GetRoleAsync(id);
            if (role == null)
            {
                return NotFound(new { Message = "Role not found" });
            }

            return Ok(role);
        }
        
        [HttpPost]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleModel newRole)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var role = new Role
            {
                Description = newRole.Description,
                shiftRequirement = newRole.shiftRequirement,
                shiftWeight = newRole.shiftWeight
            };
            
            var createdRole = await _roleService.CreateRoleAsync(role);

            return Ok(new { message = "Role created successfully", RoleID = role.RoleId });
        }
        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] UpdateRoleModel updatedRole)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var role = await _roleService.GetRoleAsync(id);
            if (role == null)
            {
                return NotFound(new { Message = "Role not found" });
            }

            role.Description = updatedRole.Description;
            role.shiftRequirement = updatedRole.shiftRequirement;
            role.shiftWeight = updatedRole.shiftWeight;

            await _roleService.UpdateRoleAsync(role);
            return Ok(new { message = "Role updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            var success = await _roleService.DeleteRoleAsync(id);
            if (!success)
            {
                return NotFound(new { Message = "Role not found" });
            }

            return Ok(new { message = "Role deleted successfully" });
        }
    }
        
    
}

