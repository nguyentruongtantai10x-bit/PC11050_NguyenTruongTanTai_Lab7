using GameApi.Data;
using GameApi.DTOs;
using GameApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GameApi.Services;

public class AccountService
{
    readonly AppDbContext db;
    readonly PasswordHasher<Account> hasher = new();

    public AccountService(AppDbContext db)
    {
        this.db = db;
    }

    public async Task<AccountDto?> GetMeAsync(int accountId)
    {
        var account = await db.Accounts.Include(x => x.Role).FirstOrDefaultAsync(x => x.Id == accountId);
        if (account == null) return null;
        return new AccountDto
        {
            Id = account.Id,
            Username = account.Username,
            Role = account.Role?.Name ?? "Player",
            AccountCode = account.AccountCode,
            Balance = account.Balance,
            CharacterCount = await db.Characters.CountAsync(x => x.AccountId == account.Id),
            CreatedAt = DateTime.SpecifyKind(account.CreatedAt, DateTimeKind.Utc)
        };
    }

    public async Task<bool> ChangePasswordAsync(int accountId, ChangePasswordRequest request)
    {
        var account = await db.Accounts.FirstOrDefaultAsync(x => x.Id == accountId);
        if (account == null) return false;
        if (hasher.VerifyHashedPassword(account, account.PasswordHash, request.CurrentPassword)
            == PasswordVerificationResult.Failed) return false;

        account.PasswordHash = hasher.HashPassword(account, request.NewPassword);
        await db.SaveChangesAsync();
        return true;
    }
}
