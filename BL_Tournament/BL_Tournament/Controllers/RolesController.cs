using BL_Tournament.Shared.DTOs.Role;
using BL_Tournament.Shared.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BL_Tournament.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,TournamentManager")]
    public class RolesController(IRoleService roleService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<RoleDto>>> GetAllRoles()
        {
            return Ok(await roleService.GetAllRolesAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<RoleDto>> GetRoleById(int id)
        {
            var role = await roleService.GetRoleByIdAsync(id);
            if (role == null) return NotFound($"Role #{id} not found.");
            return Ok(role);
        }
    }
}
