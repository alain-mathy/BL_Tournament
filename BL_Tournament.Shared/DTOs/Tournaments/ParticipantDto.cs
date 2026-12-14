using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Tournament.Shared.DTOs.Tournaments
{
    public class ParticipantDto
    {
        public int Id { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string? ShortTag { get; set; }
        public DateTime RegisteredAt { get; set; }
        public int? UserId { get; set; }
        public string? UserFullName { get; set; }
    }
}
