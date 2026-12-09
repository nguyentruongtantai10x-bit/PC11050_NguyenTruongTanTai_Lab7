using GameApi.Data;
using GameApi.DTOs;
using GameApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GameApi.Services;

public class TopupService
{
    readonly AppDbContext db;

    public TopupService(AppDbContext db)
    {
        this.db = db;
    }

    public async Task<List<TopupPackageDto>> PackagesAsync()
    {
        return await db.TopupPackages
            .Where(x => x.IsActive)
            .OrderBy(x => x.Price)
            .Select(x => new TopupPackageDto
            {
                Id = x.Id,
                Name = x.Name,
                Price = x.Price,
                Xu = x.Xu,
                BonusXu = x.BonusXu,
                TotalXu = x.Xu + x.BonusXu
            })
            .ToListAsync();
    }

    public async Task<List<TopupOrderDto>> MineAsync(int accountId)
    {
        var orders = await Query().Where(x => x.AccountId == accountId)
            .OrderByDescending(x => x.CreatedAt).ToListAsync();
        return orders.Select(ToDto).ToList();
    }

    public async Task<ServiceResult<TopupOrderDto>> CreateAsync(int accountId, CreateTopupRequest request)
    {
        var package = await db.TopupPackages.FirstOrDefaultAsync(x => x.Id == request.PackageId && x.IsActive);
        if (package == null)
            return ServiceResult<TopupOrderDto>.Fail(400, "Gói nạp không tồn tại hoặc đã ngừng bán");

        if (await db.TopupOrders.AnyAsync(x => x.AccountId == accountId && x.Status == TopupStatus.Pending))
            return ServiceResult<TopupOrderDto>.Fail(409, "Bạn đang có đơn nạp chờ duyệt. Hãy chờ admin xử lý hoặc hủy đơn đó.");

        var account = await db.Accounts.FirstAsync(x => x.Id == accountId);
        var order = new TopupOrder
        {
            AccountId = accountId,
            PackageId = package.Id,
            Package = package,
            Amount = package.Price,
            XuReceived = package.Xu + package.BonusXu,
            TransferContent = account.AccountCode,
            Status = TopupStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
        db.TopupOrders.Add(order);
        await db.SaveChangesAsync();
        return ServiceResult<TopupOrderDto>.Ok(ToDto(await Query().FirstAsync(x => x.Id == order.Id)));
    }

    public async Task<ServiceResult<TopupOrderDto>> CancelAsync(int accountId, int id)
    {
        var order = await db.TopupOrders.FirstOrDefaultAsync(x => x.Id == id && x.AccountId == accountId);
        if (order == null) return ServiceResult<TopupOrderDto>.Fail(404, "Không tìm thấy đơn nạp của bạn");
        if (order.Status != TopupStatus.Pending)
            return ServiceResult<TopupOrderDto>.Fail(409, "Đơn này đã được xử lý, không hủy được");

        order.Status = TopupStatus.Cancelled;
        order.ProcessedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return ServiceResult<TopupOrderDto>.Ok(ToDto(await Query().FirstAsync(x => x.Id == id)));
    }

    public async Task<List<TopupOrderDto>> AdminListAsync(TopupStatus? status)
    {
        var query = Query();
        if (status.HasValue) query = query.Where(x => x.Status == status.Value);
        var orders = status == TopupStatus.Pending
            ? await query.OrderBy(x => x.CreatedAt).ToListAsync()
            : await query.OrderByDescending(x => x.CreatedAt).ToListAsync();
        return orders.Select(ToDto).ToList();
    }

    public async Task<ServiceResult<TopupOrderDto>> ApproveAsync(int adminId, int id)
    {
        using var transaction = await db.Database.BeginTransactionAsync();

        var order = await db.TopupOrders.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (order == null) return ServiceResult<TopupOrderDto>.Fail(404, "Không tìm thấy đơn nạp");

        int changed = await db.TopupOrders
            .Where(x => x.Id == id && x.Status == TopupStatus.Pending)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Status, TopupStatus.Approved)
                .SetProperty(x => x.ProcessedAt, DateTime.UtcNow)
                .SetProperty(x => x.ProcessedById, adminId));

        if (changed == 0) return ServiceResult<TopupOrderDto>.Fail(409, "Đơn đã được xử lý trước đó");

        await db.Accounts.Where(x => x.Id == order.AccountId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Balance, x => x.Balance + order.XuReceived));

        await transaction.CommitAsync();
        return ServiceResult<TopupOrderDto>.Ok(ToDto(await Query().FirstAsync(x => x.Id == id)));
    }

    public async Task<ServiceResult<TopupOrderDto>> RejectAsync(int adminId, int id, string note)
    {
        var order = await db.TopupOrders.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (order == null) return ServiceResult<TopupOrderDto>.Fail(404, "Không tìm thấy đơn nạp");

        int changed = await db.TopupOrders
            .Where(x => x.Id == id && x.Status == TopupStatus.Pending)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Status, TopupStatus.Rejected)
                .SetProperty(x => x.Note, note)
                .SetProperty(x => x.ProcessedAt, DateTime.UtcNow)
                .SetProperty(x => x.ProcessedById, adminId));

        if (changed == 0) return ServiceResult<TopupOrderDto>.Fail(409, "Đơn đã được xử lý trước đó");
        return ServiceResult<TopupOrderDto>.Ok(ToDto(await Query().FirstAsync(x => x.Id == id)));
    }

    IQueryable<TopupOrder> Query() => db.TopupOrders.Include(x => x.Package).Include(x => x.Account);

    static TopupOrderDto ToDto(TopupOrder o) => new()
    {
        Id = o.Id,
        PackageId = o.PackageId,
        PackageName = o.Package?.Name ?? string.Empty,
        Amount = o.Amount,
        XuReceived = o.XuReceived,
        TransferContent = o.TransferContent,
        Status = o.Status.ToString(),
        Note = o.Note,
        CreatedAt = DateTime.SpecifyKind(o.CreatedAt, DateTimeKind.Utc),
        ProcessedAt = o.ProcessedAt.HasValue ? DateTime.SpecifyKind(o.ProcessedAt.Value, DateTimeKind.Utc) : null,
        AccountId = o.AccountId,
        Username = o.Account?.Username ?? string.Empty,
        AccountCode = o.Account?.AccountCode ?? string.Empty
    };
}
