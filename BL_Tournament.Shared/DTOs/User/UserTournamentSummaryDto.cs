using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Tournament.Shared.DTOs.User
{
    public class UserTournamentSummaryDto
    {
        public int TournamentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Discipline { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public bool IsFinished { get; set; }
    }
}
