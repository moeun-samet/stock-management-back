using System.ComponentModel.DataAnnotations;
using StockManagement.Api.Common.Pagination;
using StockManagement.Api.Inventory.Entity;

namespace StockManagement.Api.Inventory.Dto;

public class StockBalanceDto
{
    public Guid Id { get; set; }
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public string ProductSku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal QuantityOnHand { get; set; }
    public decimal ReorderLevel { get; set; }
    public bool IsLowStock { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class StockMovementDto
{
    public Guid Id { get; set; }
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public string ProductSku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public StockMovementType MovementType { get; set; }
    public decimal Quantity { get; set; }
    public decimal QuantityBefore { get; set; }
    public decimal QuantityAfter { get; set; }
    public decimal UnitCost { get; set; }
    public string? ReferenceNo { get; set; }
    public string? Notes { get; set; }
    public Guid? CreatedByUserId { get; set; }
    public string? CreatedByName { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class StockBalanceQuery : PaginationQuery
{
    public Guid? BranchId { get; set; }
    public Guid? ProductId { get; set; }
    public bool? LowStockOnly { get; set; }
}

public class StockMovementQuery : PaginationQuery
{
    public Guid? BranchId { get; set; }
    public Guid? ProductId { get; set; }
    public StockMovementType? MovementType { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

public class RecordStockMovementRequest
{
    [Required]
    public Guid BranchId { get; set; }

    [Required]
    public Guid ProductId { get; set; }

    [Required]
    public StockMovementType MovementType { get; set; }

    [Range(0.0001, double.MaxValue)]
    public decimal Quantity { get; set; }

    [Range(0, double.MaxValue)]
    public decimal UnitCost { get; set; }

    [MaxLength(100)]
    public string? ReferenceNo { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}

public class TransferStockRequest
{
    [Required]
    public Guid FromBranchId { get; set; }

    [Required]
    public Guid ToBranchId { get; set; }

    [Required]
    public Guid ProductId { get; set; }

    [Range(0.0001, double.MaxValue)]
    public decimal Quantity { get; set; }

    [MaxLength(100)]
    public string? ReferenceNo { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}

public class UpdateReorderLevelRequest
{
    [Range(0, double.MaxValue)]
    public decimal ReorderLevel { get; set; }
}
