using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Tournament.Shared.DTOs.Tournaments
{
    public class UpdateMatchScoreDto
    {
        [Required]
        [Range(0, 999)]
        public int HomeScore { get; set; }

        [Required]
        [Range(0, 999)]
        public int AwayScore { get; set; }
    }
}
