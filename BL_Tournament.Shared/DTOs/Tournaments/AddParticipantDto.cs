using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Tournament.Shared.DTOs.Tournaments
{
    public class AddParticipantDto
    {
        [Required(ErrorMessage = "Display name is required.")]
        [StringLength(80)]
        public string DisplayName { get; set; } = string.Empty;

        [StringLength(10)]
        public string? ShortTag { get; set; }

        // Optional link to a registered User account
        public int? UserId { get; set; }
    }
}
