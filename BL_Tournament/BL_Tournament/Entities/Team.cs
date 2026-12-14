using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace BL_Tournament.Entities
{
    public class Team
    {
        public int Id { get; set; }

        [Required, StringLength(80)]
        public string Name { get; set; } = string.Empty;

        [StringLength(10)]
        public string? Tag { get; set; } // Ex: "BEL", "FRA", "PSG"

        [StringLength(100)]
        public string? CaptainName { get; set; }

        public int TournamentId { get; set; }
        public Tournament Tournament { get; set; } = null!;

        public ICollection<Match> HomeMatches { get; set; } = [];
        public ICollection<Match> AwayMatches { get; set; } = [];
    }
}
