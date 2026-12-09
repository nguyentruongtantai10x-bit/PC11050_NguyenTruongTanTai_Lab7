using System.Security.Claims;
using GameApi.DTOs;
using GameApi.Models;
using GameApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameApi.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    readonly AdminService admin;
    readonly TopupService topups;

    public AdminController(AdminService admin, TopupService topups)
    {
        this.admin = admin;
        this.topups = topups;
    }

    [HttpGet("topups")]
    public async Task<IActionResult> Topups([FromQuery] string? status)
    {
        TopupStatus? parsed = null;
        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!System.Enum.TryParse(status, true, out TopupStatus value))
                return BadRequest(new { message = "Trạng thái không hợp lệ" });
            parsed = value;
        }
        return Ok(await topups.AdminListAsync(parsed));
    }

    [HttpPut("topups/{id:int}/approve")]
    public async Task<IActionResult> Approve(int id)
    {
        var result = await topups.ApproveAsync(CurrentAccountId, id);
        if (!result.Success) return StatusCode(result.Status, new { message = result.Error });
        return Ok(result.Value);
    }

    [HttpPut("topups/{id:int}/reject")]
    public async Task<IActionResult> Reject(int id, [FromBody] RejectRequest request)
    {
        var result = await topups.RejectAsync(CurrentAccountId, id, request.Note);
        if (!result.Success) return StatusCode(result.Status, new { message = result.Error });
        return Ok(result.Value);
    }

    [HttpGet("accounts")]
    public async Task<IActionResult> Accounts() => Ok(await admin.AccountsAsync());

    [HttpGet("characters")]
    public async Task<IActionResult> Characters() => Ok(await admin.CharactersAsync());

    [HttpDelete("characters/{id:int}")]
    public async Task<IActionResult> DeleteCharacter(int id)
    {
        if (!await admin.DeleteCharacterAsync(id))
            return NotFound(new { message = "Không tìm thấy nhân vật" });
        return NoContent();
    }

    int CurrentAccountId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
