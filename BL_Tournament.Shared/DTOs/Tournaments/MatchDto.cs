using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Tournament.Shared.DTOs.Tournaments
{
    public class MatchDto
    {
        public int Id { get; set; }
        public int RoundNumber { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public int HomeParticipantId { get; set; }
        public string HomeParticipantName { get; set; } = string.Empty;
        public string? HomeShortTag { get; set; }
        public int AwayParticipantId { get; set; }
        public string AwayParticipantName { get; set; } = string.Empty;
        public string? AwayShortTag { get; set; }
        public int? HomeScore { get; set; }
        public int? AwayScore { get; set; }
        public bool IsPlayed { get; set; }
    }
}
