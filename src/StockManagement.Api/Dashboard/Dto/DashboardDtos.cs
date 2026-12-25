namespace StockManagement.Api.Dashboard.Dto;

public class DashboardSummaryDto
{
    public int TotalBranches { get; set; }
    public int TotalProducts { get; set; }
    public int TotalCustomers { get; set; }
    public int TotalSuppliers { get; set; }
    public int LowStockCount { get; set; }
    public int PendingPurchaseOrders { get; set; }
    public int UnreadNotifications { get; set; }
    public decimal TotalInventoryValue { get; set; }
    public IReadOnlyList<RecentMovementItemDto> RecentMovements { get; set; } = Array.Empty<RecentMovementItemDto>();
}

public class RecentMovementItemDto
{
    public Guid Id { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string MovementType { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string? ReferenceNo { get; set; }
    public DateTime CreatedAt { get; set; }
}
