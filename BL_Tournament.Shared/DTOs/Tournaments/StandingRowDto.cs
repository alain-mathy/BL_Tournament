using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Tournament.Shared.DTOs.Tournaments
{
    public class StandingRowDto
    {
        public int Rank { get; set; }
        public int ParticipantId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string? ShortTag { get; set; }
        public int Played { get; set; }
        public int Won { get; set; }
        public int Drawn { get; set; }
        public int Lost { get; set; }
        public int ScoreFor { get; set; }
        public int ScoreAgainst { get; set; }
        public int ScoreDifference => ScoreFor - ScoreAgainst;
        public int Points { get; set; }
    }
}
