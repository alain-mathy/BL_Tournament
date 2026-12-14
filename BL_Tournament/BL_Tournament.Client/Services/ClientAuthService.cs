using BL_Tournament.Shared.DTOs.Auth;
using BL_Tournament.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Tournament.Client.Services
{
    public class ClientAuthService(HttpClient http) : IAuthService
    {
        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto)
        {
            var response = await http.PostAsJsonAsync("api/auth/register", dto);
            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            return result ?? new AuthResponseDto { Success = false, ErrorMessage = "Registration failed." };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
        {
            var response = await http.PostAsJsonAsync("api/auth/login", dto);
            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            return result ?? new AuthResponseDto { Success = false, ErrorMessage = "Login failed." };
        }

        public async Task LogoutAsync()
        {
            await http.PostAsync("api/auth/logout", null);
        }
    }
}
