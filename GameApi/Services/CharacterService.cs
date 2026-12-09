using GameApi.Data;
using GameApi.DTOs;
using GameApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GameApi.Services;

public class CharacterService
{
    readonly AppDbContext db;

    public CharacterService(AppDbContext db)
    {
        this.db = db;
    }

    public async Task<List<CharacterResponse>> GetMineAsync(int accountId)
    {
        var list = await db.Characters
            .Where(x => x.AccountId == accountId)
            .Include(x => x.Class)
            .OrderBy(x => x.Id)
            .ToListAsync();
        return list.Select(ToResponse).ToList();
    }

    public async Task<bool> DeleteAsync(int accountId, int id)
    {
        var character = await db.Characters.FirstOrDefaultAsync(x => x.Id == id && x.AccountId == accountId);
        if (character == null) return false;
        db.Characters.Remove(character);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<ServiceResult<CharacterResponse>> CreateAsync(int accountId, CreateCharacterRequest request)
    {
        var cls = await db.CharacterClasses.FirstOrDefaultAsync(x => x.Id == request.ClassId);
        if (cls == null) return ServiceResult<CharacterResponse>.Fail(400, "Lớp nhân vật không tồn tại");

        var character = new Character
        {
            Name = request.Name,
            ClassId = cls.Id,
            Class = cls,
            AccountId = accountId,
            Level = 1,
            CreatedAt = DateTime.UtcNow
        };
        ApplyStats(character, cls);

        db.Characters.Add(character);
        await db.SaveChangesAsync();
        return ServiceResult<CharacterResponse>.Ok(ToResponse(character));
    }

    public async Task<CharacterResponse?> UpdateAsync(int accountId, int id, UpdateCharacterRequest request)
    {
        var character = await db.Characters.Include(x => x.Class)
            .FirstOrDefaultAsync(x => x.Id == id && x.AccountId == accountId);
        if (character == null) return null;

        character.Name = request.Name;
        await db.SaveChangesAsync();
        return ToResponse(character);
    }

    public async Task<ServiceResult<CharacterResponse>> LevelUpAsync(int accountId, int id)
    {
        var character = await db.Characters.Include(x => x.Class)
            .FirstOrDefaultAsync(x => x.Id == id && x.AccountId == accountId);
        if (character == null) return ServiceResult<CharacterResponse>.Fail(404, "Không tìm thấy nhân vật của bạn");
        if (character.Level >= 100) return ServiceResult<CharacterResponse>.Fail(409, "Nhân vật đã đạt cấp tối đa (100)");
        if (character.Class == null) return ServiceResult<CharacterResponse>.Fail(400, "Lớp nhân vật không tồn tại");

        character.Level++;
        ApplyStats(character, character.Class);
        await db.SaveChangesAsync();
        return ServiceResult<CharacterResponse>.Ok(ToResponse(character));
    }

    public static void ApplyStats(Character c, CharacterClass cls)
    {
        int steps = c.Level - 1;
        c.Hp = cls.BaseHp + steps * cls.HpPerLevel;
        c.Attack = cls.BaseAttack + steps * cls.AttackPerLevel;
        c.Defense = cls.BaseDefense + steps * cls.DefensePerLevel;
    }

    public static CharacterResponse ToResponse(Character c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        ClassId = c.ClassId,
        ClassName = c.Class?.Name ?? string.Empty,
        Level = c.Level,
        Hp = c.Hp,
        Attack = c.Attack,
        Defense = c.Defense,
        AccountId = c.AccountId,
        OwnerUsername = c.Account?.Username ?? string.Empty
    };
}
