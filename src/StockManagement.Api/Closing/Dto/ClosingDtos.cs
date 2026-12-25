using System.ComponentModel.DataAnnotations;
using StockManagement.Api.Closing.Entity;
using StockManagement.Api.Common.Pagination;

namespace StockManagement.Api.Closing.Dto;

public class InventoryPeriodDto
{
    public Guid Id { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public string PeriodLabel => $"{Year:D4}-{Month:D2}";
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public PeriodStatus Status { get; set; }
    public int TotalSkuCount { get; set; }
    public decimal TotalOpeningValue { get; set; }
    public decimal TotalClosingValue { get; set; }
    public string? ClosedByName { get; set; }
    public DateTime? ClosedAt { get; set; }
    public string? ReopenedByName { get; set; }
    public DateTime? ReopenedAt { get; set; }
    public string? ReopenReason { get; set; }
    public string? Notes { get; set; }
}

public class MonthlyStockSnapshotDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductSku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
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

public class InventoryPeriodQuery : PaginationQuery
{
    public Guid? BranchId { get; set; }
    public int? Year { get; set; }
    public int? Month { get; set; }
    public PeriodStatus? Status { get; set; }
}

public class ClosePeriodRequest
{
    [Required]
    public Guid BranchId { get; set; }

    [Range(2020, 2100)]
    public int Year { get; set; }

    [Range(1, 12)]
    public int Month { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}

public class ReopenPeriodRequest
{
    [Required, MinLength(5), MaxLength(500)]
    public string Reason { get; set; } = string.Empty;
}
