using System.ComponentModel.DataAnnotations;
using StockManagement.Api.Common.Pagination;
using StockManagement.Api.Notifications.Entity;

namespace StockManagement.Api.Notifications.Dto;

public class NotificationDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public bool IsRead { get; set; }
    public Guid? BranchId { get; set; }
    public Guid? ProductId { get; set; }
    public DateTime? ReadAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class NotificationQuery : PaginationQuery
{
    public bool? IsRead { get; set; }
    public NotificationType? Type { get; set; }
    public Guid? BranchId { get; set; }
}

public class CreateNotificationRequest
{
    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string Message { get; set; } = string.Empty;

    public NotificationType Type { get; set; } = NotificationType.Info;
    public Guid? BranchId { get; set; }
    public Guid? ProductId { get; set; }
}
