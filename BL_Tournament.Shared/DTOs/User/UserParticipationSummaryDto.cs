using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Tournament.Shared.DTOs.User
{
    public class UserParticipationSummaryDto
    {
        public int ParticipantId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public int TournamentId { get; set; }
        public string TournamentName { get; set; } = string.Empty;
        public string Discipline { get; set; } = string.Empty;
        public DateTime RegisteredAt { get; set; }
    }
}
