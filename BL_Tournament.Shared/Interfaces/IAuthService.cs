using BL_Tournament.Shared.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Tournament.Shared.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto);
        Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);
        Task LogoutAsync();
    }
}
