using Microsoft.EntityFrameworkCore;
using StockManagement.Api.Common;
using StockManagement.Api.Config;
using StockManagement.Api.Notifications.Dto;
using StockManagement.Api.Notifications.Entity;

namespace StockManagement.Api.Notifications.Repository;

public class NotificationRepository : INotificationRepository
{
    private readonly AppDbContext _db;

    public NotificationRepository(AppDbContext db) => _db = db;

    public async Task<PagedResult<Notification>> GetPagedAsync(NotificationQuery query, CancellationToken ct = default)
    {
        var q = _db.Notifications.AsNoTracking().AsQueryable();

        if (query.IsRead.HasValue)
            q = q.Where(n => n.IsRead == query.IsRead.Value);

        if (query.Type.HasValue)
            q = q.Where(n => n.Type == query.Type.Value);

        if (query.BranchId.HasValue)
            q = q.Where(n => n.BranchId == query.BranchId.Value);

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(n => n.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return PagedResult<Notification>.Create(items, query.Page, query.PageSize, total);
    }

    public Task<Notification?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.Notifications.FirstOrDefaultAsync(n => n.Id == id, ct);

    public Task<int> GetUnreadCountAsync(CancellationToken ct = default)
        => _db.Notifications.CountAsync(n => !n.IsRead, ct);

    public async Task AddAsync(Notification notification, CancellationToken ct = default)
        => await _db.Notifications.AddAsync(notification, ct);

    public async Task MarkAllAsReadAsync(CancellationToken ct = default)
    {
        var unread = await _db.Notifications.Where(n => !n.IsRead).ToListAsync(ct);
        var now = DateTime.UtcNow;
        foreach (var n in unread)
        {
            n.IsRead = true;
            n.ReadAt = now;
            n.UpdatedAt = now;
        }
    }

    public Task<string?> GetBranchNameAsync(Guid branchId, CancellationToken ct = default)
        => _db.Branches.Where(b => b.Id == branchId).Select(b => b.Name).FirstOrDefaultAsync(ct);

    public Task<string?> GetProductNameAsync(Guid productId, CancellationToken ct = default)
        => _db.Products.Where(p => p.Id == productId).Select(p => p.Name).FirstOrDefaultAsync(ct);

    public Task SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}
