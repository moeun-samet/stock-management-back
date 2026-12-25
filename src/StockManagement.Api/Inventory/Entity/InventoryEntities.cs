using StockManagement.Api.Common;
using BranchEntity = StockManagement.Api.Branch.Entity.Branch;
using ProductEntity = StockManagement.Api.Catalog.Entity.Product;

namespace StockManagement.Api.Inventory.Entity;

public enum StockMovementType
{
    In = 1,
    Out = 2,
    Adjust = 3,
    TransferIn = 4,
    TransferOut = 5
}

public class StockBalance : BaseEntity
{
    public Guid BranchId { get; set; }
    public BranchEntity Branch { get; set; } = null!;

    public Guid ProductId { get; set; }
    public ProductEntity Product { get; set; } = null!;

    public decimal QuantityOnHand { get; set; }
    public decimal ReorderLevel { get; set; } = 10;
}

public class StockMovement : BaseEntity
{
    public Guid BranchId { get; set; }
    public BranchEntity Branch { get; set; } = null!;

    public Guid ProductId { get; set; }
    public ProductEntity Product { get; set; } = null!;

    public StockMovementType MovementType { get; set; }
    public decimal Quantity { get; set; }
    public decimal QuantityBefore { get; set; }
    public decimal QuantityAfter { get; set; }
    public decimal UnitCost { get; set; }
    public string? ReferenceNo { get; set; }
    public string? Notes { get; set; }
    public Guid? CreatedByUserId { get; set; }
}
