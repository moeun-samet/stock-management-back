using StockManagement.Api.Common;

namespace StockManagement.Api.Notifications.Entity;

public enum NotificationType
{
    Info = 1,
    LowStock = 2,
    PurchaseOrder = 3,
    System = 4
}

public class Notification : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; } = NotificationType.Info;
    public bool IsRead { get; set; }
    public Guid? BranchId { get; set; }
    public Guid? ProductId { get; set; }
    public DateTime? ReadAt { get; set; }
}
