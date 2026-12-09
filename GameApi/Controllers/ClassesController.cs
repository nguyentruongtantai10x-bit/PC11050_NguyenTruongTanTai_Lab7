using GameApi.Data;
using GameApi.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameApi.Controllers;

[ApiController]
[Route("api/classes")]
public class ClassesController : ControllerBase
{
    readonly AppDbContext db;

    public ClassesController(AppDbContext db)
    {
        this.db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var items = await db.CharacterClasses.OrderBy(x => x.Id)
            .Select(x => new ClassDto
            {
                Id = x.Id,
                Name = x.Name,
                BaseHp = x.BaseHp,
                BaseAttack = x.BaseAttack,
                BaseDefense = x.BaseDefense,
                HpPerLevel = x.HpPerLevel,
                AttackPerLevel = x.AttackPerLevel,
                DefensePerLevel = x.DefensePerLevel
            }).ToArrayAsync();
        return Ok(items);
    }
}
