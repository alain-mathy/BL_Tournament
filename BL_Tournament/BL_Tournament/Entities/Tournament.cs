using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace BL_Tournament.Entities
{
    public class Tournament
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
        public DateTime CreatedAt { get; set; }

        public int ManagerId { get; set; }
        public User Manager { get; set; } = null!;

        public ICollection<Participant> Participants { get; set; } = [];
        public ICollection<Match> Matches { get; set; } = [];
    }
}
