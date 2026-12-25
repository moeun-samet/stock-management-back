using StockManagement.Api.Common;
using StockManagement.Api.Notifications.Dto;
using StockManagement.Api.Notifications.Entity;

namespace StockManagement.Api.Notifications.Repository;

public interface INotificationRepository
{
    Task<PagedResult<Notification>> GetPagedAsync(NotificationQuery query, CancellationToken ct = default);
    Task<Notification?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<int> GetUnreadCountAsync(CancellationToken ct = default);
    Task AddAsync(Notification notification, CancellationToken ct = default);
    Task MarkAllAsReadAsync(CancellationToken ct = default);
    Task<string?> GetBranchNameAsync(Guid branchId, CancellationToken ct = default);
    Task<string?> GetProductNameAsync(Guid productId, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
