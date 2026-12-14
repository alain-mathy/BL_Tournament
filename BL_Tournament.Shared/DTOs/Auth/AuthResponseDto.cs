using BL_Tournament.Shared.DTOs.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Tournament.Shared.DTOs.Auth
{
    public class AuthResponseDto
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public UserListDto? User { get; set; }
    }
}
