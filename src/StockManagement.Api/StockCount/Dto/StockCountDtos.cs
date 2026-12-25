using System.ComponentModel.DataAnnotations;
using StockManagement.Api.Common.Pagination;
using StockManagement.Api.StockCount.Entity;

namespace StockManagement.Api.StockCount.Dto;

public class StockCountItemDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductSku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal SystemQty { get; set; }
    public decimal CountedQty { get; set; }
    public decimal VarianceQty { get; set; }
    public string? Notes { get; set; }
}

public class StockCountSessionDto
{
    public Guid Id { get; set; }
    public string CountNumber { get; set; } = string.Empty;
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public StockCountStatus Status { get; set; }
    public DateTime CountDate { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? Notes { get; set; }
    public int ItemCount { get; set; }
    public int VarianceItemCount { get; set; }
    public IReadOnlyList<StockCountItemDto> Items { get; set; } = Array.Empty<StockCountItemDto>();
}

public class StockCountQuery : PaginationQuery
{
    public Guid? BranchId { get; set; }
    public StockCountStatus? Status { get; set; }
}

public class CreateStockCountRequest
{
    [Required]
    public Guid BranchId { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}

public class UpdateStockCountItemRequest
{
    [Range(0, double.MaxValue)]
    public decimal CountedQty { get; set; }

    [MaxLength(300)]
    public string? Notes { get; set; }
}
