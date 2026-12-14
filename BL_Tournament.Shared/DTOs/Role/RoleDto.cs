using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Tournament.Shared.DTOs.Role
{
    public class RoleDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int UserCount { get; set; }
    }
}
