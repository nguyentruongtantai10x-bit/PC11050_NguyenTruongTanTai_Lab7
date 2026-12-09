using System.Security.Claims;
using GameApi.DTOs;
using GameApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameApi.Controllers;

[ApiController]
[Route("api/accounts")]
[Authorize]
public class AccountsController : ControllerBase
{
    readonly AccountService service;

    public AccountsController(AccountService service)
    {
        this.service = service;
    }

    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var result = await service.GetMeAsync(CurrentAccountId);
        if (result == null) return NotFound(new { message = "Không tìm thấy tài khoản" });
        return Ok(result);
    }

    [HttpPut("me/password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        if (!await service.ChangePasswordAsync(CurrentAccountId, request))
            return BadRequest(new { message = "Mật khẩu hiện tại không đúng" });
        return NoContent();
    }

    int CurrentAccountId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
