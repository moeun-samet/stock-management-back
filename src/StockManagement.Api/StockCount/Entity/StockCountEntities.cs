using StockManagement.Api.Common;
using BranchEntity = StockManagement.Api.Branch.Entity.Branch;
using ProductEntity = StockManagement.Api.Catalog.Entity.Product;

namespace StockManagement.Api.StockCount.Entity;

public enum StockCountStatus
{
    Draft = 1,
    Approved = 2,
    Cancelled = 3
}

public class StockCountSession : BaseEntity
{
    public string CountNumber { get; set; } = string.Empty;

    public Guid BranchId { get; set; }
    public BranchEntity Branch { get; set; } = null!;

    public StockCountStatus Status { get; set; } = StockCountStatus.Draft;
    public DateTime CountDate { get; set; } = DateTime.UtcNow;
    public DateTime? ApprovedAt { get; set; }
    public Guid? CreatedByUserId { get; set; }
    public Guid? ApprovedByUserId { get; set; }
    public string? Notes { get; set; }

    public ICollection<StockCountItem> Items { get; set; } = new List<StockCountItem>();
}

public class StockCountItem : BaseEntity
{
    public Guid StockCountSessionId { get; set; }
    public StockCountSession StockCountSession { get; set; } = null!;

    public Guid ProductId { get; set; }
    public ProductEntity Product { get; set; } = null!;

    public decimal SystemQty { get; set; }
    public decimal CountedQty { get; set; }
    public decimal VarianceQty { get; set; }
    public string? Notes { get; set; }
}
