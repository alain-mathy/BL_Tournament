using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Tournament.Shared.DTOs.Tournaments
{
    public class CreateTournamentDto
    {
        [Required(ErrorMessage = "Tournament name is required.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Discipline is required.")]
        [StringLength(50)]
        public string Discipline { get; set; } = string.Empty;

        [Required]
        public DateTime StartDate { get; set; } = DateTime.Today;

        public DateTime? EndDate { get; set; }

        [Range(2, 128, ErrorMessage = "Max participants must be between 2 and 128.")]
        public int MaxParticipants { get; set; } = 16;

        public int PointsWin { get; set; } = 3;
        public int PointsDraw { get; set; } = 1;
        public int PointsLoss { get; set; } = 0;

        [Required]
        public int ManagerId { get; set; }
    }
}
