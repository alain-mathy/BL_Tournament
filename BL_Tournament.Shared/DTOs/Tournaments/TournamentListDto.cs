using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Tournament.Shared.DTOs.Tournaments
{
    public class TournamentListDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Discipline { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int MaxParticipants { get; set; }
        public int CurrentParticipantsCount { get; set; }
        public int TotalMatchesCount { get; set; }
        public int PlayedMatchesCount { get; set; }
        public bool IsFinished { get; set; }
        public int ManagerId { get; set; }
        public string ManagerName { get; set; } = string.Empty;
    }
}
