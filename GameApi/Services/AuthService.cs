using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using GameApi.Data;
using GameApi.DTOs;
using GameApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace GameApi.Services;

public class AuthService
{
    const string CodeChars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    readonly AppDbContext db;
    readonly IConfiguration config;
    readonly PasswordHasher<Account> hasher = new();

    public AuthService(AppDbContext db, IConfiguration config)
    {
        this.db = db;
        this.config = config;
    }

    public async Task<AccountResponse?> RegisterAsync(RegisterRequest request)
    {
        if (await db.Accounts.AnyAsync(x => x.Username == request.Username)) return null;

        var account = new Account
        {
            Username = request.Username,
            AccountCode = await NewCodeAsync(),
            Balance = 0,
            RoleId = 2,
            CreatedAt = DateTime.UtcNow
        };
        account.PasswordHash = hasher.HashPassword(account, request.Password);
        db.Accounts.Add(account);
        await db.SaveChangesAsync();

        return new AccountResponse { Id = account.Id, Username = account.Username, AccountCode = account.AccountCode };
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var account = await db.Accounts.Include(x => x.Role)
            .SingleOrDefaultAsync(x => x.Username == request.Username);
        if (account == null) return null;

        var result = hasher.VerifyHashedPassword(account, account.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed) return null;

        return new LoginResponse
        {
            Token = CreateToken(account, account.Role?.Name ?? "Player"),
            Username = account.Username,
            Role = account.Role?.Name ?? "Player"
        };
    }

    public async Task EnsureAdminAsync()
    {
        if (await db.Accounts.AnyAsync(x => x.RoleId == 1)) return;

        var username = config["SeedAdmin:Username"] ?? "admin";
        var password = config["SeedAdmin:Password"] ?? "Admin@123";
        var admin = new Account
        {
            Username = username,
            AccountCode = await NewCodeAsync(),
            Balance = 0,
            RoleId = 1,
            CreatedAt = DateTime.UtcNow
        };
        admin.PasswordHash = hasher.HashPassword(admin, password);
        db.Accounts.Add(admin);
        await db.SaveChangesAsync();
    }

    async Task<string> NewCodeAsync()
    {
        while (true)
        {
            var chars = new char[6];
            for (int i = 0; i < chars.Length; i++)
                chars[i] = CodeChars[RandomNumberGenerator.GetInt32(CodeChars.Length)];
            var code = "GA" + new string(chars);
            if (!await db.Accounts.AnyAsync(x => x.AccountCode == code)) return code;
        }
    }

    string CreateToken(Account account, string role)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        Claim[] claims =
        {
            new(ClaimTypes.NameIdentifier, account.Id.ToString()),
            new(ClaimTypes.Name, account.Username),
            new(ClaimTypes.Role, role)
        };

        var token = new JwtSecurityToken(claims: claims, expires: DateTime.UtcNow.AddDays(1), signingCredentials: credentials);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
