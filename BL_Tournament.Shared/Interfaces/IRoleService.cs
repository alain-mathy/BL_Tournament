using BL_Tournament.Shared.DTOs.Role;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Tournament.Shared.Interfaces
{
    public interface IRoleService
    {
        Task<List<RoleDto>> GetAllRolesAsync();
        Task<RoleDto?> GetRoleByIdAsync(int id);
    }
}
