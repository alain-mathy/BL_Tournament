using BL_Tournament.Shared.DTOs.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Tournament.Shared.Interfaces
{
    public interface IUserService
    {
        Task<List<UserListDto>> GetUsersAsync(int? roleId = null, string? searchTerm = null, bool includeDeleted = false);
        Task<UserDetailDto?> GetUserByIdAsync(int id);
        Task<(bool Success, string? ErrorMessage)> UpdateUserAsync(int id, UpdateUserDto dto);
        Task<bool> DeleteUserAsync(int id);
        Task<(bool Success, string? ErrorMessage)> RestoreUserAsync(int id);
    }
}
