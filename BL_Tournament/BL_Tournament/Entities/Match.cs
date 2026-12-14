namespace BL_Tournament.Entities
{
    public class Match
    {
        public int Id { get; set; }
        public int RoundNumber { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public int? HomeScore { get; set; }
        public int? AwayScore { get; set; }
        public bool IsPlayed { get; set; }

        public int TournamentId { get; set; }
        public Tournament Tournament { get; set; } = null!;

        public int HomeParticipantId { get; set; }
        public Participant HomeParticipant { get; set; } = null!;

        public int AwayParticipantId { get; set; }
        public Participant AwayParticipant { get; set; } = null!;
    }
}
