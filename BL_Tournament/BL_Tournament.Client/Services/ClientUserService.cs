using BL_Tournament.Shared.DTOs.User;
using BL_Tournament.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Tournament.Client.Services
{
    public class ClientUserService(HttpClient http) : IUserService
    {
        public async Task<List<UserListDto>> GetUsersAsync(int? roleId = null, string? searchTerm = null, bool includeDeleted = false)
        {
            var queryParams = new List<string>();
            if (roleId.HasValue && roleId.Value > 0)
                queryParams.Add($"roleId={roleId.Value}");
            if (!string.IsNullOrWhiteSpace(searchTerm))
                queryParams.Add($"search={Uri.EscapeDataString(searchTerm)}");
            if (includeDeleted)
                queryParams.Add("includeDeleted=true");

            var url = "api/users";
            if (queryParams.Count > 0)
                url += "?" + string.Join("&", queryParams);

            return await http.GetFromJsonAsync<List<UserListDto>>(url) ?? [];
        }


        public async Task<UserDetailDto?> GetUserByIdAsync(int id)
        {
            var response = await http.GetAsync($"api/users/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<UserDetailDto>();
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateUserAsync(int id, UpdateUserDto dto)
        {
            var response = await http.PutAsJsonAsync($"api/users/{id}", dto);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return (false, error);
            }
            return (true, null);
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var response = await http.DeleteAsync($"api/users/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<(bool Success, string? ErrorMessage)> RestoreUserAsync(int id)
        {
            var response = await http.PostAsync($"api/users/{id}/restore", null);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return (false, error);
            }
            return (true, null);
        }
    }
}
