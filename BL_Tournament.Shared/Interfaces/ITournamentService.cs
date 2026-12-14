using BL_Tournament.Shared.DTOs.Tournaments;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Tournament.Shared.Interfaces
{
    public interface ITournamentService
    {
        Task<List<TournamentListDto>> GetTournamentsAsync(string? discipline = null, string? searchTerm = null);
        Task<TournamentDetailDto?> GetTournamentByIdAsync(int id);
        Task<(bool Success, string? ErrorMessage, int? CreatedId)> CreateTournamentAsync(CreateTournamentDto dto);
        Task<(bool Success, string? ErrorMessage)> AddParticipantAsync(int tournamentId, AddParticipantDto dto);
        Task<(bool Success, string? ErrorMessage)> RemoveParticipantAsync(int tournamentId, int participantId);
        Task<(bool Success, string? ErrorMessage)> GenerateScheduleAsync(int tournamentId, bool doubleRoundRobin = false);
        Task<(bool Success, string? ErrorMessage)> UpdateMatchScoreAsync(int matchId, UpdateMatchScoreDto dto);
        Task<(bool Success, string? ErrorMessage)> ToggleTournamentFinishedAsync(int tournamentId);
    }
}
