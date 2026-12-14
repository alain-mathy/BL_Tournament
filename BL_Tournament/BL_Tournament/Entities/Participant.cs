namespace BL_Tournament.Entities
{
    public class Participant
    {
        public int Id { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string? ShortTag { get; set; }
        public DateTime RegisteredAt { get; set; }

        public int TournamentId { get; set; }
        public Tournament Tournament { get; set; } = null!;

        // Nullable: allows registering a guest participant or linking an existing User account
        public int? UserId { get; set; }
        public User? User { get; set; }

        public ICollection<Match> HomeMatches { get; set; } = [];
        public ICollection<Match> AwayMatches { get; set; } = [];
    }
}
