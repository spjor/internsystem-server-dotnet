using KronbarAPI.Data;
using KronbarAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KronbarAPI.Services
{
    public interface IRoleService
    {
        Task<Role> CreateRoleAsync(Role role);
        Task<Role> GetRoleAsync(int roleId);
        Task<List<Role>> AllRolesAsync();
        Task<Role> UpdateRoleAsync(Role role);
        Task<bool> DeleteRoleAsync(int roleId);
    }

    public class RoleService : IRoleService
    {
        private readonly KronbarContext _context;

        public RoleService(KronbarContext context)
        {
            _context = context;
        }

        public async Task<Role> CreateRoleAsync(Role role)
        {
            _context.Role.Add(role);
            await _context.SaveChangesAsync();
            return role;
        }

        public async Task<Role> GetRoleAsync(int roleId)
        {
            return await _context.Role.FindAsync(roleId);
        }

        public async Task<List<Role>> AllRolesAsync()
        {
            return await _context.Role.ToListAsync();
        }

        public async Task<Role> UpdateRoleAsync(Role role)
        {
            _context.Role.Update(role);
            await _context.SaveChangesAsync();
            return role;
        }

        public async Task<bool> DeleteRoleAsync(int roleId)
        {
            var role = await _context.Role.FindAsync(roleId);
            if (role == null)
            {
                return false;
            }

            _context.Role.Remove(role);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}