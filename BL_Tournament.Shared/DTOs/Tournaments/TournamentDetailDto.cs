using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Tournament.Shared.DTOs.Tournaments
{
    public class TournamentDetailDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Discipline { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int MaxParticipants { get; set; }
        public int PointsWin { get; set; }
        public int PointsDraw { get; set; }
        public int PointsLoss { get; set; }
        public bool IsFinished { get; set; }
        public int ManagerId { get; set; }
        public string ManagerName { get; set; } = string.Empty;

        public List<ParticipantDto> Participants { get; set; } = [];
        public List<MatchDto> Matches { get; set; } = [];
        public List<StandingRowDto> Standings { get; set; } = [];
    }
}
