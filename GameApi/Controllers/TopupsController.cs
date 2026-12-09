using System.Security.Claims;
using GameApi.DTOs;
using GameApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameApi.Controllers;

[ApiController]
[Route("api/topups")]
[Authorize]
public class TopupsController : ControllerBase
{
    readonly TopupService service;

    public TopupsController(TopupService service)
    {
        this.service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Mine() => Ok(await service.MineAsync(CurrentAccountId));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTopupRequest request)
    {
        var result = await service.CreateAsync(CurrentAccountId, request);
        if (!result.Success) return StatusCode(result.Status, new { message = result.Error });
        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpPut("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await service.CancelAsync(CurrentAccountId, id);
        if (!result.Success) return StatusCode(result.Status, new { message = result.Error });
        return Ok(result.Value);
    }

    int CurrentAccountId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
