using StockManagement.Api.Notifications.Dto;
using StockManagement.Api.Notifications.Entity;

namespace StockManagement.Api.Notifications.Mapper;

public static class NotificationMapper
{
    public static NotificationDto ToDto(this Notification entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        Message = entity.Message,
        Type = entity.Type,
        IsRead = entity.IsRead,
        BranchId = entity.BranchId,
        ProductId = entity.ProductId,
        ReadAt = entity.ReadAt,
        CreatedAt = entity.CreatedAt
    };
}
