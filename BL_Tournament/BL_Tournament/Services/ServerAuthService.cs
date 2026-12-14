using BL_Tournament.Data;
using BL_Tournament.Entities;
using BL_Tournament.Shared.DTOs.Auth;
using BL_Tournament.Shared.DTOs.User;
using BL_Tournament.Shared.Enums;
using BL_Tournament.Shared.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using BL_Tournament.Security;

namespace BL_Tournament.Services
{
    public class ServerAuthService(
            AppDbContext context,
            IPasswordHasher passwordHasher,
            IHttpContextAccessor httpContextAccessor) : IAuthService
    {
        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto)
        {
            var normalizedEmail = dto.Email.Trim().ToLowerInvariant();

            bool emailExists = await context.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail);
            if (emailExists)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    ErrorMessage = "An active account with this email already exists."
                };
            }

            var role = await context.Roles.FirstOrDefaultAsync(r => r.Id == dto.RoleId);
            if (role == null)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    ErrorMessage = "Selected role does not exist."
                };
            }

            var user = new User
            {
                FirstName = dto.FirstName.Trim(),
                LastName = dto.LastName.Trim(),
                Email = normalizedEmail,
                PasswordHash = passwordHasher.HashPassword(dto.Password),
                DateOfBirth = dto.DateOfBirth,
                Street = string.IsNullOrWhiteSpace(dto.Street) ? null : dto.Street.Trim(),
                HouseNumber = string.IsNullOrWhiteSpace(dto.HouseNumber) ? null : dto.HouseNumber.Trim(),
                PostalCode = string.IsNullOrWhiteSpace(dto.PostalCode) ? null : dto.PostalCode.Trim(),
                City = string.IsNullOrWhiteSpace(dto.City) ? null : dto.City.Trim(),
                RoleId = role.Id,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            context.Users.Add(user);
            await context.SaveChangesAsync();

            return new AuthResponseDto
            {
                Success = true,
                User = MapToUserListDto(user, role.Name)
            };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
        {
            var normalizedEmail = dto.Email.Trim().ToLowerInvariant();

            var user = await context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);

            if (user == null || !passwordHasher.VerifyPassword(dto.Password, user.PasswordHash))
            {
                return new AuthResponseDto
                {
                    Success = false,
                    ErrorMessage = "Invalid email or password."
                };
            }

            user.LastLogin = DateTime.UtcNow;
            await context.SaveChangesAsync();

            await SignInUserAsync(user, user.Role.Name);

            return new AuthResponseDto
            {
                Success = true,
                User = MapToUserListDto(user, user.Role.Name)
            };
        }

        public async Task LogoutAsync()
        {
            var httpContext = httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        }

        private async Task SignInUserAsync(User user, string roleName)
        {
            var httpContext = httpContextAccessor.HttpContext;
            if (httpContext == null) return;

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}".Trim()),
                new(ClaimTypes.GivenName, user.FirstName),
                new(ClaimTypes.Surname, user.LastName),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Role, roleName)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await httpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties { IsPersistent = true });
        }

        private static UserListDto MapToUserListDto(User user, string roleName) => new()
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            ImageUrl = user.ImageUrl,
            City = user.City,
            RoleId = user.RoleId,
            RoleName = roleName,
            CreatedAt = user.CreatedAt,
            LastLogin = user.LastLogin
        };
    }
}
