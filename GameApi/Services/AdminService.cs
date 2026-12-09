using GameApi.Data;
using GameApi.DTOs;
using GameApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GameApi.Services;

public class AdminService
{
    readonly AppDbContext db;

    public AdminService(AppDbContext db)
    {
        this.db = db;
    }

    public async Task<List<AccountDto>> AccountsAsync()
    {
        var accounts = await db.Accounts.Include(x => x.Role).OrderBy(x => x.Id).ToListAsync();
        var result = new List<AccountDto>();
        foreach (var a in accounts)
        {
            result.Add(new AccountDto
            {
                Id = a.Id,
                Username = a.Username,
                Role = a.Role?.Name ?? "Player",
                AccountCode = a.AccountCode,
                Balance = a.Balance,
                CharacterCount = await db.Characters.CountAsync(x => x.AccountId == a.Id),
                CreatedAt = DateTime.SpecifyKind(a.CreatedAt, DateTimeKind.Utc)
            });
        }
        return result;
    }

    public async Task<List<CharacterResponse>> CharactersAsync()
    {
        var list = await db.Characters.Include(x => x.Class).Include(x => x.Account)
            .OrderBy(x => x.Id).ToListAsync();
        return list.Select(CharacterService.ToResponse).ToList();
    }

    public async Task<bool> DeleteCharacterAsync(int id)
    {
        var character = await db.Characters.FirstOrDefaultAsync(x => x.Id == id);
        if (character == null) return false;
        db.Characters.Remove(character);
        await db.SaveChangesAsync();
        return true;
    }
}
