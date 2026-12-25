using StockManagement.Api.Common;
using BranchEntity = StockManagement.Api.Branch.Entity.Branch;
using ProductEntity = StockManagement.Api.Catalog.Entity.Product;

namespace StockManagement.Api.Closing.Entity;

public enum PeriodStatus
{
    Open = 1,
    Closed = 2,
    Reopened = 3
}

public class InventoryPeriod : BaseEntity
{
    public int Year { get; set; }
    public int Month { get; set; }

    public Guid BranchId { get; set; }
    public BranchEntity Branch { get; set; } = null!;

    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public PeriodStatus Status { get; set; } = PeriodStatus.Closed;

    public int TotalSkuCount { get; set; }
    public decimal TotalOpeningValue { get; set; }
    public decimal TotalClosingValue { get; set; }

    public Guid? ClosedByUserId { get; set; }
    public string? ClosedByName { get; set; }
    public DateTime? ClosedAt { get; set; }

    public Guid? ReopenedByUserId { get; set; }
    public string? ReopenedByName { get; set; }
    public DateTime? ReopenedAt { get; set; }
    public string? ReopenReason { get; set; }
    public string? Notes { get; set; }

    public ICollection<MonthlyStockSnapshot> Snapshots { get; set; } = new List<MonthlyStockSnapshot>();
}

public class MonthlyStockSnapshot : BaseEntity
{
    public Guid InventoryPeriodId { get; set; }
    public InventoryPeriod InventoryPeriod { get; set; } = null!;

    public Guid BranchId { get; set; }
    public BranchEntity Branch { get; set; } = null!;

    public Guid ProductId { get; set; }
    public ProductEntity Product { get; set; } = null!;

    public decimal OpeningQty { get; set; }
    public decimal TotalInQty { get; set; }
    public decimal TotalOutQty { get; set; }
    public decimal TotalAdjustQty { get; set; }
    public decimal TotalTransferInQty { get; set; }
    public decimal TotalTransferOutQty { get; set; }
    public decimal ClosingQty { get; set; }

    public decimal UnitCost { get; set; }
    public decimal OpeningValue { get; set; }
    public decimal ClosingValue { get; set; }
}
