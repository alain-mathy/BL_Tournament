using BL_Tournament.Shared.DTOs.Tournaments;
using BL_Tournament.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Tournament.Client.Services
{
    public class ClientTournamentService(HttpClient http) : ITournamentService
    {
        public async Task<List<TournamentListDto>> GetTournamentsAsync(string? discipline = null, string? searchTerm = null)
        {
            var queryParams = new List<string>();
            if (!string.IsNullOrWhiteSpace(discipline))
                queryParams.Add($"discipline={Uri.EscapeDataString(discipline)}");
            if (!string.IsNullOrWhiteSpace(searchTerm))
                queryParams.Add($"search={Uri.EscapeDataString(searchTerm)}");

            var url = "api/tournaments";
            if (queryParams.Count > 0)
                url += "?" + string.Join("&", queryParams);

            return await http.GetFromJsonAsync<List<TournamentListDto>>(url) ?? [];
        }

        public async Task<TournamentDetailDto?> GetTournamentByIdAsync(int id)
        {
            var response = await http.GetAsync($"api/tournaments/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<TournamentDetailDto>();
        }

        public async Task<(bool Success, string? ErrorMessage, int? CreatedId)> CreateTournamentAsync(CreateTournamentDto dto)
        {
            var response = await http.PostAsJsonAsync("api/tournaments", dto);
            if (!response.IsSuccessStatusCode)
            {
                return (false, await response.Content.ReadAsStringAsync(), null);
            }
            int createdId = await response.Content.ReadFromJsonAsync<int>();
            return (true, null, createdId);
        }

        public async Task<(bool Success, string? ErrorMessage)> AddParticipantAsync(int tournamentId, AddParticipantDto dto)
        {
            var response = await http.PostAsJsonAsync($"api/tournaments/{tournamentId}/participants", dto);
            if (!response.IsSuccessStatusCode)
            {
                return (false, await response.Content.ReadAsStringAsync());
            }
            return (true, null);
        }

        public async Task<(bool Success, string? ErrorMessage)> RemoveParticipantAsync(int tournamentId, int participantId)
        {
            var response = await http.DeleteAsync($"api/tournaments/{tournamentId}/participants/{participantId}");
            if (!response.IsSuccessStatusCode)
            {
                return (false, await response.Content.ReadAsStringAsync());
            }
            return (true, null);
        }

        public async Task<(bool Success, string? ErrorMessage)> GenerateScheduleAsync(int tournamentId, bool doubleRoundRobin = false)
        {
            var response = await http.PostAsync($"api/tournaments/{tournamentId}/generate-schedule?doubleRoundRobin={doubleRoundRobin}", null);
            if (!response.IsSuccessStatusCode)
            {
                return (false, await response.Content.ReadAsStringAsync());
            }
            return (true, null);
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateMatchScoreAsync(int matchId, UpdateMatchScoreDto dto)
        {
            var response = await http.PutAsJsonAsync($"api/tournaments/matches/{matchId}/score", dto);
            if (!response.IsSuccessStatusCode)
            {
                return (false, await response.Content.ReadAsStringAsync());
            }
            return (true, null);
        }

        public async Task<(bool Success, string? ErrorMessage)> ToggleTournamentFinishedAsync(int tournamentId)
        {
            var response = await http.PostAsync($"api/tournaments/{tournamentId}/toggle-finished", null);
            if (!response.IsSuccessStatusCode)
            {
                return (false, await response.Content.ReadAsStringAsync());
            }
            return (true, null);
        }
    }
}
