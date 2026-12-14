using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Tournament.Shared.DTOs.User
{
    public class UserDetailDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}".Trim();
        public string Email { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? Street { get; set; }
        public string? HouseNumber { get; set; }
        public string? PostalCode { get; set; }
        public string? City { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? LastLogin { get; set; }
        public bool IsDeleted { get; set; }

        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;

        public List<UserTournamentSummaryDto> ManagedTournaments { get; set; } = [];
        public List<UserParticipationSummaryDto> Participations { get; set; } = [];
    }
}
