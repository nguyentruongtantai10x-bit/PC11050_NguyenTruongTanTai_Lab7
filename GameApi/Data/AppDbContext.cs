using GameApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GameApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<CharacterClass> CharacterClasses => Set<CharacterClass>();
    public DbSet<Character> Characters => Set<Character>();
    public DbSet<TopupPackage> TopupPackages => Set<TopupPackage>();
    public DbSet<TopupOrder> TopupOrders => Set<TopupOrder>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Role>(e =>
        {
            e.ToTable("Roles");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(50);
            e.HasIndex(x => x.Name).IsUnique();
            e.HasData(new Role { Id = 1, Name = "Admin" }, new Role { Id = 2, Name = "Player" });
        });

        b.Entity<CharacterClass>(e =>
        {
            e.ToTable("CharacterClasses");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(50);
            e.HasIndex(x => x.Name).IsUnique();
            e.HasData(
                new CharacterClass { Id = 1, Name = "Warrior", BaseHp = 150, BaseAttack = 12, BaseDefense = 10, HpPerLevel = 20, AttackPerLevel = 3, DefensePerLevel = 3 },
                new CharacterClass { Id = 2, Name = "Mage", BaseHp = 90, BaseAttack = 18, BaseDefense = 4, HpPerLevel = 10, AttackPerLevel = 5, DefensePerLevel = 1 },
                new CharacterClass { Id = 3, Name = "Archer", BaseHp = 110, BaseAttack = 15, BaseDefense = 6, HpPerLevel = 14, AttackPerLevel = 4, DefensePerLevel = 2 });
        });

        b.Entity<TopupPackage>(e =>
        {
            e.ToTable("TopupPackages");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(50);
            e.HasIndex(x => x.Name).IsUnique();
            e.HasData(
                new TopupPackage { Id = 1, Name = "Gói Đồng", Price = 20000, Xu = 200, BonusXu = 0, IsActive = true },
                new TopupPackage { Id = 2, Name = "Gói Bạc", Price = 50000, Xu = 500, BonusXu = 25, IsActive = true },
                new TopupPackage { Id = 3, Name = "Gói Vàng", Price = 100000, Xu = 1000, BonusXu = 100, IsActive = true },
                new TopupPackage { Id = 4, Name = "Gói Kim Cương", Price = 200000, Xu = 2000, BonusXu = 300, IsActive = true });
        });

        b.Entity<Account>(e =>
        {
            e.ToTable("Accounts");
            e.HasKey(x => x.Id);
            e.Property(x => x.Username).IsRequired().HasMaxLength(50);
            e.HasIndex(x => x.Username).IsUnique();
            e.Property(x => x.PasswordHash).IsRequired().HasMaxLength(255);
            e.Property(x => x.AccountCode).IsRequired().HasMaxLength(20);
            e.HasIndex(x => x.AccountCode).IsUnique();
            e.HasOne(x => x.Role).WithMany(x => x.Accounts).HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Character>(e =>
        {
            e.ToTable("Characters");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(50);
            e.HasOne(x => x.Account).WithMany(x => x.Characters).HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Class).WithMany(x => x.Characters).HasForeignKey(x => x.ClassId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<TopupOrder>(e =>
        {
            e.ToTable("TopupOrders");
            e.HasKey(x => x.Id);
            e.Property(x => x.TransferContent).IsRequired().HasMaxLength(20);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
            e.Property(x => x.Note).HasMaxLength(255);
            e.HasOne(x => x.Account).WithMany(x => x.TopupOrders).HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Package).WithMany(x => x.Orders).HasForeignKey(x => x.PackageId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.ProcessedBy).WithMany(x => x.ProcessedTopups).HasForeignKey(x => x.ProcessedById).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
