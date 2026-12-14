using BL_Tournament.Data;
using BL_Tournament.Security;
using BL_Tournament.Shared.DTOs.User;
using BL_Tournament.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BL_Tournament.Services
{
    public class ServerUserService(AppDbContext context, IPasswordHasher passwordHasher) : IUserService
    {
        public async Task<List<UserListDto>> GetUsersAsync(int? roleId = null, string? searchTerm = null, bool includeDeleted = false)
        {
            var query = context.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .AsQueryable();

            if (includeDeleted)
            {
                query = query.IgnoreQueryFilters();
            }

            if (roleId.HasValue && roleId.Value > 0)
            {
                query = query.Where(u => u.RoleId == roleId.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(u =>
                    u.FirstName.ToLower().Contains(term) ||
                    u.LastName.ToLower().Contains(term) ||
                    u.Email.ToLower().Contains(term) ||
                    (u.City != null && u.City.ToLower().Contains(term)));
            }

            return await query
                .OrderBy(u => u.IsDeleted)
                .ThenBy(u => u.LastName)
                .ThenBy(u => u.FirstName)
                .Select(u => new UserListDto
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    ImageUrl = u.ImageUrl,
                    City = u.City,
                    RoleId = u.RoleId,
                    RoleName = u.Role.Name,
                    CreatedAt = u.CreatedAt,
                    LastLogin = u.LastLogin,
                    IsDeleted = u.IsDeleted
                })
                .ToListAsync();
        }

        public async Task<UserDetailDto?> GetUserByIdAsync(int id)
        {
            return await context.Users
                .AsNoTracking()
                .IgnoreQueryFilters()
                .Where(u => u.Id == id)
                .Select(u => new UserDetailDto
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    ImageUrl = u.ImageUrl,
                    DateOfBirth = u.DateOfBirth,
                    Street = u.Street,
                    HouseNumber = u.HouseNumber,
                    PostalCode = u.PostalCode,
                    City = u.City,
                    CreatedAt = u.CreatedAt,
                    UpdatedAt = u.UpdatedAt,
                    LastLogin = u.LastLogin,
                    IsDeleted = u.IsDeleted,
                    RoleId = u.RoleId,
                    RoleName = u.Role.Name,
                    ManagedTournaments = u.ManagedTournaments
                        .OrderByDescending(t => t.StartDate)
                        .Select(t => new UserTournamentSummaryDto
                        {
                            TournamentId = t.Id,
                            Name = t.Name,
                            Discipline = t.Discipline,
                            StartDate = t.StartDate,
                            IsFinished = t.IsFinished
                        }).ToList(),
                    Participations = u.Participations
                        .OrderByDescending(p => p.RegisteredAt)
                        .Select(p => new UserParticipationSummaryDto
                        {
                            ParticipantId = p.Id,
                            DisplayName = p.DisplayName,
                            TournamentId = p.TournamentId,
                            TournamentName = p.Tournament.Name,
                            Discipline = p.Tournament.Discipline,
                            RegisteredAt = p.RegisteredAt
                        }).ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateUserAsync(int id, UpdateUserDto dto)
        {
            var user = await context.Users
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                return (false, "User not found.");
            }

            var normalizedEmail = dto.Email.Trim().ToLowerInvariant();

            // Check email uniqueness among active accounts (matching UX_Users_Email filtered index)
            if (!dto.IsDeleted)
            {
                bool emailTaken = await context.Users.AnyAsync(u => u.Id != id && u.Email.ToLower() == normalizedEmail);
                if (emailTaken)
                {
                    return (false, "Another active account already uses this email.");
                }
            }

            user.FirstName = dto.FirstName.Trim();
            user.LastName = dto.LastName.Trim();
            user.Email = normalizedEmail;
            user.ImageUrl = string.IsNullOrWhiteSpace(dto.ImageUrl) ? null : dto.ImageUrl.Trim();
            user.DateOfBirth = dto.DateOfBirth;
            user.Street = string.IsNullOrWhiteSpace(dto.Street) ? null : dto.Street.Trim();
            user.HouseNumber = string.IsNullOrWhiteSpace(dto.HouseNumber) ? null : dto.HouseNumber.Trim();
            user.PostalCode = string.IsNullOrWhiteSpace(dto.PostalCode) ? null : dto.PostalCode.Trim();
            user.City = string.IsNullOrWhiteSpace(dto.City) ? null : dto.City.Trim();
            user.RoleId = dto.RoleId;
            user.IsDeleted = dto.IsDeleted;
            user.UpdatedAt = DateTime.UtcNow;

            if (!string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                user.PasswordHash = passwordHasher.HashPassword(dto.NewPassword);
            }

            await context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await context.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user == null)
            {
                return false;
            }

            user.IsDeleted = true;
            user.UpdatedAt = DateTime.UtcNow;

            await context.SaveChangesAsync();
            return true;
        }

        public async Task<(bool Success, string? ErrorMessage)> RestoreUserAsync(int id)
        {
            var user = await context.Users
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                return (false, "User not found.");
            }

            if (!user.IsDeleted)
            {
                return (true, null);
            }

            // Ensure no other active account took this email while this user was deleted
            bool emailConflict = await context.Users.AnyAsync(u => u.Id != id && u.Email.ToLower() == user.Email.ToLower());
            if (emailConflict)
            {
                return (false, "Cannot restore user: another active account already uses this email.");
            }

            user.IsDeleted = false;
            user.UpdatedAt = DateTime.UtcNow;

            await context.SaveChangesAsync();
            return (true, null);
        }
    }
}
