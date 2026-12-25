using StockManagement.Api.Common;
using StockManagement.Api.Common.Exceptions;
using StockManagement.Api.Notifications.Dto;
using StockManagement.Api.Notifications.Entity;
using StockManagement.Api.Notifications.Mapper;
using StockManagement.Api.Notifications.Repository;

namespace StockManagement.Api.Notifications.Service;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _repository;

    public NotificationService(INotificationRepository repository) => _repository = repository;

    public async Task<PagedResult<NotificationDto>> GetPagedAsync(NotificationQuery query, CancellationToken ct = default)
    {
        var result = await _repository.GetPagedAsync(query, ct);
        return PagedResult<NotificationDto>.Create(
            result.Items.Select(n => n.ToDto()).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);
    }

    public Task<int> GetUnreadCountAsync(CancellationToken ct = default)
        => _repository.GetUnreadCountAsync(ct);

    public async Task<NotificationDto> CreateAsync(CreateNotificationRequest request, CancellationToken ct = default)
    {
        var entity = new Notification
        {
            Title = request.Title.Trim(),
            Message = request.Message.Trim(),
            Type = request.Type,
            BranchId = request.BranchId,
            ProductId = request.ProductId
        };

        await _repository.AddAsync(entity, ct);
        await _repository.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task<NotificationDto> MarkAsReadAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Notification '{id}' not found.");

        entity.IsRead = true;
        entity.ReadAt = DateTime.UtcNow;
        entity.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task MarkAllAsReadAsync(CancellationToken ct = default)
    {
        await _repository.MarkAllAsReadAsync(ct);
        await _repository.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Notification '{id}' not found.");
        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync(ct);
    }

    public async Task CreateLowStockAlertAsync(Guid branchId, Guid productId, decimal qtyOnHand, decimal reorderLevel, CancellationToken ct = default)
    {
        var branchName = await _repository.GetBranchNameAsync(branchId, ct) ?? branchId.ToString();
        var productName = await _repository.GetProductNameAsync(productId, ct) ?? productId.ToString();

        var entity = new Notification
        {
            Title = $"Low Stock: {productName}",
            Message = $"Product '{productName}' at branch '{branchName}' is low on stock ({qtyOnHand} remaining, reorder level {reorderLevel}).",
            Type = NotificationType.LowStock,
            BranchId = branchId,
            ProductId = productId
        };

        await _repository.AddAsync(entity, ct);
        await _repository.SaveChangesAsync(ct);
    }
}
