using BL_Tournament.Shared.DTOs.User;
using BL_Tournament.Shared.Enums;
using BL_Tournament.Shared.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BL_Tournament.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController(IUserService userService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<UserListDto>>> GetUsers(
                [FromQuery] int? roleId,
                [FromQuery] string? search,
                [FromQuery] bool includeDeleted = false)
        {
            return Ok(await userService.GetUsersAsync(roleId, search, includeDeleted));
        }


        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<ActionResult<UserDetailDto>> GetUserById(int id)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!User.IsInRole(nameof(UserRole.Admin)) && currentUserId != id.ToString())
            {
                return Forbid();
            }

            var user = await userService.GetUserByIdAsync(id);
            if (user == null) return NotFound($"User #{id} not found.");
            return Ok(user);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto dto)
        {
            var result = await userService.UpdateUserAsync(id, dto);
            if (!result.Success) return BadRequest(result.ErrorMessage);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            bool deleted = await userService.DeleteUserAsync(id);
            if (!deleted) return NotFound($"User #{id} not found.");
            return NoContent();
        }

        [HttpPost("{id:int}/restore")]
        public async Task<IActionResult> RestoreUser(int id)
        {
            var result = await userService.RestoreUserAsync(id);
            if (!result.Success) return BadRequest(result.ErrorMessage);
            return NoContent();
        }
    }
}
