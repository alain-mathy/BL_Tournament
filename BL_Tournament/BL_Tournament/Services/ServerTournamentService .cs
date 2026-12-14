using BL_Tournament.Data;
using BL_Tournament.Entities;
using BL_Tournament.Shared.DTOs.Tournaments;
using BL_Tournament.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BL_Tournament.Services
{
    public class ServerTournamentService(AppDbContext context) : ITournamentService
    {
        public async Task<List<TournamentListDto>> GetTournamentsAsync(string? discipline = null, string? searchTerm = null)
        {
            var query = context.Tournaments
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(discipline))
            {
                query = query.Where(t => t.Discipline.ToLower() == discipline.Trim().ToLower());
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(t =>
                    t.Name.ToLower().Contains(term) ||
                    t.Discipline.ToLower().Contains(term) ||
                    (t.Description != null && t.Description.ToLower().Contains(term)));
            }

            return await query
                .OrderByDescending(t => t.StartDate)
                .Select(t => new TournamentListDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Discipline = t.Discipline,
                    StartDate = t.StartDate,
                    EndDate = t.EndDate,
                    MaxParticipants = t.MaxParticipants,
                    CurrentParticipantsCount = t.Participants.Count,
                    TotalMatchesCount = t.Matches.Count,
                    PlayedMatchesCount = t.Matches.Count(m => m.IsPlayed),
                    IsFinished = t.IsFinished,
                    ManagerId = t.ManagerId,
                    ManagerName = $"{t.Manager.FirstName} {t.Manager.LastName}".Trim()
                })
                .ToListAsync();
        }

        public async Task<TournamentDetailDto?> GetTournamentByIdAsync(int id)
        {
            var tournament = await context.Tournaments
                .AsNoTracking()
                .Include(t => t.Manager)
                .Include(t => t.Participants)
                    .ThenInclude(p => p.User)
                .Include(t => t.Matches)
                    .ThenInclude(m => m.HomeParticipant)
                .Include(t => t.Matches)
                    .ThenInclude(m => m.AwayParticipant)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tournament == null) return null;

            var participants = tournament.Participants
                .OrderBy(p => p.DisplayName)
                .Select(p => new ParticipantDto
                {
                    Id = p.Id,
                    DisplayName = p.DisplayName,
                    ShortTag = p.ShortTag,
                    RegisteredAt = p.RegisteredAt,
                    UserId = p.UserId,
                    UserFullName = p.User != null ? $"{p.User.FirstName} {p.User.LastName}".Trim() : null
                })
                .ToList();

            var matches = tournament.Matches
                .OrderBy(m => m.RoundNumber)
                .ThenBy(m => m.Id)
                .Select(m => new MatchDto
                {
                    Id = m.Id,
                    RoundNumber = m.RoundNumber,
                    ScheduledDate = m.ScheduledDate,
                    HomeParticipantId = m.HomeParticipantId,
                    HomeParticipantName = m.HomeParticipant.DisplayName,
                    HomeShortTag = m.HomeParticipant.ShortTag,
                    AwayParticipantId = m.AwayParticipantId,
                    AwayParticipantName = m.AwayParticipant.DisplayName,
                    AwayShortTag = m.AwayParticipant.ShortTag,
                    HomeScore = m.HomeScore,
                    AwayScore = m.AwayScore,
                    IsPlayed = m.IsPlayed
                })
                .ToList();

            var standings = CalculateStandings(tournament);

            return new TournamentDetailDto
            {
                Id = tournament.Id,
                Name = tournament.Name,
                Description = tournament.Description,
                Discipline = tournament.Discipline,
                StartDate = tournament.StartDate,
                EndDate = tournament.EndDate,
                MaxParticipants = tournament.MaxParticipants,
                PointsWin = tournament.PointsWin,
                PointsDraw = tournament.PointsDraw,
                PointsLoss = tournament.PointsLoss,
                IsFinished = tournament.IsFinished,
                ManagerId = tournament.ManagerId,
                ManagerName = $"{tournament.Manager.FirstName} {tournament.Manager.LastName}".Trim(),
                Participants = participants,
                Matches = matches,
                Standings = standings
            };
        }

        public async Task<(bool Success, string? ErrorMessage, int? CreatedId)> CreateTournamentAsync(CreateTournamentDto dto)
        {
            if (dto.EndDate.HasValue && dto.EndDate.Value < dto.StartDate)
            {
                return (false, "End date cannot be earlier than start date.", null);
            }

            bool managerExists = await context.Users.AnyAsync(u => u.Id == dto.ManagerId);
            if (!managerExists)
            {
                return (false, "Selected tournament manager does not exist.", null);
            }

            var tournament = new Tournament
            {
                Name = dto.Name.Trim(),
                Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
                Discipline = dto.Discipline.Trim(),
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                MaxParticipants = dto.MaxParticipants,
                PointsWin = dto.PointsWin,
                PointsDraw = dto.PointsDraw,
                PointsLoss = dto.PointsLoss,
                ManagerId = dto.ManagerId,
                CreatedAt = DateTime.UtcNow,
                IsFinished = false
            };

            context.Tournaments.Add(tournament);
            await context.SaveChangesAsync();

            return (true, null, tournament.Id);
        }

        public async Task<(bool Success, string? ErrorMessage)> AddParticipantAsync(int tournamentId, AddParticipantDto dto)
        {
            var tournament = await context.Tournaments
                .Include(t => t.Participants)
                .Include(t => t.Matches)
                .FirstOrDefaultAsync(t => t.Id == tournamentId);

            if (tournament == null) return (false, "Tournament not found.");
            if (tournament.IsFinished) return (false, "Cannot add participants to a finished tournament.");

            // Tournament is considered "opened/started" once at least one match has been played
            if (tournament.Matches.Any(m => m.IsPlayed))
            {
                return (false, "Cannot add participants once the tournament has started (matches already played).");
            }

            if (tournament.Participants.Count >= tournament.MaxParticipants)
            {
                return (false, "Tournament has reached maximum capacity.");
            }

            var cleanName = dto.DisplayName.Trim();
            if (tournament.Participants.Any(p => p.DisplayName.Equals(cleanName, StringComparison.OrdinalIgnoreCase)))
            {
                return (false, $"Participant '{cleanName}' is already registered in this tournament.");
            }

            if (dto.UserId.HasValue && tournament.Participants.Any(p => p.UserId == dto.UserId.Value))
            {
                return (false, "This user is already registered in this tournament.");
            }

            var participant = new Participant
            {
                TournamentId = tournamentId,
                DisplayName = cleanName,
                ShortTag = string.IsNullOrWhiteSpace(dto.ShortTag) ? null : dto.ShortTag.Trim().ToUpperInvariant(),
                UserId = dto.UserId,
                RegisteredAt = DateTime.UtcNow
            };

            context.Participants.Add(participant);
            await context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? ErrorMessage)> RemoveParticipantAsync(int tournamentId, int participantId)
        {
            var tournament = await context.Tournaments
                .Include(t => t.Matches)
                .FirstOrDefaultAsync(t => t.Id == tournamentId);

            if (tournament == null) return (false, "Tournament not found.");
            if (tournament.IsFinished) return (false, "Cannot remove participants from a finished tournament.");

            if (tournament.Matches.Any(m => m.IsPlayed))
            {
                return (false, "Cannot remove participants once the tournament has started.");
            }

            var participant = await context.Participants
                .FirstOrDefaultAsync(p => p.Id == participantId && p.TournamentId == tournamentId);

            if (participant == null) return (false, "Participant not found.");

            // Remove any unplayed matches involving this participant before deleting
            var unplayedMatches = tournament.Matches
                .Where(m => !m.IsPlayed && (m.HomeParticipantId == participantId || m.AwayParticipantId == participantId))
                .ToList();

            if (unplayedMatches.Any())
            {
                context.Matches.RemoveRange(unplayedMatches);
            }

            context.Participants.Remove(participant);
            await context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? ErrorMessage)> GenerateScheduleAsync(int tournamentId, bool doubleRoundRobin = false)
        {
            var tournament = await context.Tournaments
                .Include(t => t.Participants)
                .Include(t => t.Matches)
                .FirstOrDefaultAsync(t => t.Id == tournamentId);

            if (tournament == null) return (false, "Tournament not found.");
            if (tournament.IsFinished) return (false, "Cannot generate matches for a finished tournament.");
            if (tournament.Participants.Count < 2) return (false, "At least 2 participants are required to generate matches.");

            // Start from the next round number so multiple legs/series of matches can be generated
            int startingRoundOffset = tournament.Matches.Any()
                ? tournament.Matches.Max(m => m.RoundNumber)
                : 0;

            var participantIds = tournament.Participants
                .OrderBy(_ => Random.Shared.Next())
                .Select(p => (int?)p.Id)
                .ToList();

            if (participantIds.Count % 2 != 0)
            {
                participantIds.Add(null);
            }

            int numParticipants = participantIds.Count;
            int numRounds = numParticipants - 1;
            int halfSize = numParticipants / 2;

            var generatedMatches = new List<Match>();
            var rotatingList = participantIds.Skip(1).ToList();

            for (int round = 0; round < numRounds; round++)
            {
                int roundNumber = startingRoundOffset + round + 1;
                int teamIdx = round % rotatingList.Count;

                AddPairingIfValid(generatedMatches, tournament.Id, roundNumber,
                    round % 2 == 0 ? participantIds[0] : rotatingList[teamIdx],
                    round % 2 == 0 ? rotatingList[teamIdx] : participantIds[0]);

                for (int idx = 1; idx < halfSize; idx++)
                {
                    int firstTeam = (round + idx) % rotatingList.Count;
                    int secondTeam = (round + rotatingList.Count - idx) % rotatingList.Count;

                    AddPairingIfValid(generatedMatches, tournament.Id, roundNumber,
                        rotatingList[firstTeam], rotatingList[secondTeam]);
                }
            }

            if (doubleRoundRobin)
            {
                var returnLegMatches = generatedMatches.Select(m => new Match
                {
                    TournamentId = tournament.Id,
                    RoundNumber = m.RoundNumber + numRounds,
                    HomeParticipantId = m.AwayParticipantId,
                    AwayParticipantId = m.HomeParticipantId,
                    IsPlayed = false
                }).ToList();

                generatedMatches.AddRange(returnLegMatches);
            }

            context.Matches.AddRange(generatedMatches);
            await context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateMatchScoreAsync(int matchId, UpdateMatchScoreDto dto)
        {
            var match = await context.Matches
                .Include(m => m.Tournament)
                .FirstOrDefaultAsync(m => m.Id == matchId);

            if (match == null) return (false, "Match not found.");
            if (match.Tournament.IsFinished) return (false, "Cannot edit scores of a finished tournament.");

            match.HomeScore = dto.HomeScore;
            match.AwayScore = dto.AwayScore;
            match.IsPlayed = true;

            await context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? ErrorMessage)> ToggleTournamentFinishedAsync(int tournamentId)
        {
            var tournament = await context.Tournaments.FirstOrDefaultAsync(t => t.Id == tournamentId);
            if (tournament == null) return (false, "Tournament not found.");

            tournament.IsFinished = !tournament.IsFinished;
            if (tournament.IsFinished && !tournament.EndDate.HasValue)
            {
                tournament.EndDate = DateTime.UtcNow;
            }

            await context.SaveChangesAsync();
            return (true, null);
        }

        private static void AddPairingIfValid(List<Match> matches, int tournamentId, int roundNumber, int? homeId, int? awayId)
        {
            if (!homeId.HasValue || !awayId.HasValue) return; // Skip "Bye" match

            matches.Add(new Match
            {
                TournamentId = tournamentId,
                RoundNumber = roundNumber,
                HomeParticipantId = homeId.Value,
                AwayParticipantId = awayId.Value,
                IsPlayed = false
            });
        }

        private static List<StandingRowDto> CalculateStandings(Tournament tournament)
        {
            var table = tournament.Participants.ToDictionary(
                p => p.Id,
                p => new StandingRowDto
                {
                    ParticipantId = p.Id,
                    DisplayName = p.DisplayName,
                    ShortTag = p.ShortTag
                });

            foreach (var match in tournament.Matches.Where(m => m.IsPlayed && m.HomeScore.HasValue && m.AwayScore.HasValue))
            {
                if (!table.TryGetValue(match.HomeParticipantId, out var home) ||
                    !table.TryGetValue(match.AwayParticipantId, out var away))
                    continue;

                int hScore = match.HomeScore!.Value;
                int aScore = match.AwayScore!.Value;

                home.Played++;
                away.Played++;

                home.ScoreFor += hScore;
                home.ScoreAgainst += aScore;

                away.ScoreFor += aScore;
                away.ScoreAgainst += hScore;

                if (hScore > aScore)
                {
                    home.Won++;
                    home.Points += tournament.PointsWin;
                    away.Lost++;
                    away.Points += tournament.PointsLoss;
                }
                else if (hScore < aScore)
                {
                    away.Won++;
                    away.Points += tournament.PointsWin;
                    home.Lost++;
                    home.Points += tournament.PointsLoss;
                }
                else
                {
                    home.Drawn++;
                    away.Drawn++;
                    home.Points += tournament.PointsDraw;
                    away.Points += tournament.PointsDraw;
                }
            }

            var sorted = table.Values
                .OrderByDescending(r => r.Points)
                .ThenByDescending(r => r.ScoreDifference)
                .ThenByDescending(r => r.ScoreFor)
                .ThenBy(r => r.DisplayName)
                .ToList();

            for (int i = 0; i < sorted.Count; i++)
            {
                sorted[i].Rank = i + 1;
            }

            return sorted;
        }

    }
}
