using StockManagement.Api.Common;
using StockManagement.Api.Notifications.Dto;

namespace StockManagement.Api.Notifications.Service;

public interface INotificationService
{
    Task<PagedResult<NotificationDto>> GetPagedAsync(NotificationQuery query, CancellationToken ct = default);
    Task<int> GetUnreadCountAsync(CancellationToken ct = default);
    Task<NotificationDto> CreateAsync(CreateNotificationRequest request, CancellationToken ct = default);
    Task<NotificationDto> MarkAsReadAsync(Guid id, CancellationToken ct = default);
    Task MarkAllAsReadAsync(CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task CreateLowStockAlertAsync(Guid branchId, Guid productId, decimal qtyOnHand, decimal reorderLevel, CancellationToken ct = default);
}
