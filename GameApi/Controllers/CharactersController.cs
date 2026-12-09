using System.Security.Claims;
using GameApi.DTOs;
using GameApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameApi.Controllers;

[ApiController]
[Route("api/characters")]
[Authorize]
public class CharactersController : ControllerBase
{
    readonly CharacterService service;

    public CharactersController(CharacterService service)
    {
        this.service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetMine() => Ok(await service.GetMineAsync(CurrentAccountId));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCharacterRequest request)
    {
        var result = await service.CreateAsync(CurrentAccountId, request);
        if (!result.Success) return StatusCode(result.Status, new { message = result.Error });
        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCharacterRequest request)
    {
        var result = await service.UpdateAsync(CurrentAccountId, id, request);
        if (result == null) return NotFound(new { message = "Không tìm thấy nhân vật của bạn" });
        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await service.DeleteAsync(CurrentAccountId, id))
            return NotFound(new { message = "Không tìm thấy nhân vật của bạn" });
        return NoContent();
    }

    [HttpPost("{id:int}/level-up")]
    public async Task<IActionResult> LevelUp(int id)
    {
        var result = await service.LevelUpAsync(CurrentAccountId, id);
        if (!result.Success) return StatusCode(result.Status, new { message = result.Error });
        return Ok(result.Value);
    }

    int CurrentAccountId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
