using BL_Tournament.Shared.DTOs.Tournaments;
using BL_Tournament.Shared.Enums;
using BL_Tournament.Shared.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BL_Tournament.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TournamentsController(ITournamentService tournamentService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<TournamentListDto>>> GetTournaments(
            [FromQuery] string? discipline,
            [FromQuery] string? search)
        {
            return Ok(await tournamentService.GetTournamentsAsync(discipline, search));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TournamentDetailDto>> GetTournamentById(int id)
        {
            var detail = await tournamentService.GetTournamentByIdAsync(id);
            if (detail == null) return NotFound($"Tournament #{id} not found.");
            return Ok(detail);
        }

        [HttpPost]
        [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.TournamentManager))]
        public async Task<ActionResult<int>> CreateTournament([FromBody] CreateTournamentDto dto)
        {
            var result = await tournamentService.CreateTournamentAsync(dto);
            if (!result.Success) return BadRequest(result.ErrorMessage);
            return Ok(result.CreatedId);
        }

        [HttpPost("{id:int}/participants")]
        [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.TournamentManager))]
        public async Task<IActionResult> AddParticipant(int id, [FromBody] AddParticipantDto dto)
        {
            var result = await tournamentService.AddParticipantAsync(id, dto);
            if (!result.Success) return BadRequest(result.ErrorMessage);
            return Ok();
        }

        [HttpDelete("{id:int}/participants/{participantId:int}")]
        [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.TournamentManager))]
        public async Task<IActionResult> RemoveParticipant(int id, int participantId)
        {
            var result = await tournamentService.RemoveParticipantAsync(id, participantId);
            if (!result.Success) return BadRequest(result.ErrorMessage);
            return NoContent();
        }

        [HttpPost("{id:int}/generate-schedule")]
        [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.TournamentManager))]
        public async Task<IActionResult> GenerateSchedule(int id, [FromQuery] bool doubleRoundRobin = false)
        {
            var result = await tournamentService.GenerateScheduleAsync(id, doubleRoundRobin);
            if (!result.Success) return BadRequest(result.ErrorMessage);
            return Ok();
        }

        [HttpPut("matches/{matchId:int}/score")]
        [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.TournamentManager))]
        public async Task<IActionResult> UpdateMatchScore(int matchId, [FromBody] UpdateMatchScoreDto dto)
        {
            var result = await tournamentService.UpdateMatchScoreAsync(matchId, dto);
            if (!result.Success) return BadRequest(result.ErrorMessage);
            return NoContent();
        }

        [HttpPost("{id:int}/toggle-finished")]
        [Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.TournamentManager))]
        public async Task<IActionResult> ToggleTournamentFinished(int id)
        {
            var result = await tournamentService.ToggleTournamentFinishedAsync(id);
            if (!result.Success) return BadRequest(result.ErrorMessage);
            return NoContent();
        }
    }
}
