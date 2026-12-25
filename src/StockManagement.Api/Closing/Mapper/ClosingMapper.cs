using StockManagement.Api.Closing.Dto;
using StockManagement.Api.Closing.Entity;

namespace StockManagement.Api.Closing.Mapper;

public static class ClosingMapper
{
    public static InventoryPeriodDto ToDto(this InventoryPeriod entity) => new()
    {
        Id = entity.Id,
        Year = entity.Year,
        Month = entity.Month,
        BranchId = entity.BranchId,
        BranchName = entity.Branch?.Name ?? string.Empty,
        StartDateUtc = entity.StartDateUtc,
        EndDateUtc = entity.EndDateUtc,
        Status = entity.Status,
        TotalSkuCount = entity.TotalSkuCount,
        TotalOpeningValue = entity.TotalOpeningValue,
        TotalClosingValue = entity.TotalClosingValue,
        ClosedByName = entity.ClosedByName,
        ClosedAt = entity.ClosedAt,
        ReopenedByName = entity.ReopenedByName,
        ReopenedAt = entity.ReopenedAt,
        ReopenReason = entity.ReopenReason,
        Notes = entity.Notes
    };

    public static MonthlyStockSnapshotDto ToDto(this MonthlyStockSnapshot entity) => new()
    {
        Id = entity.Id,
        ProductId = entity.ProductId,
        ProductSku = entity.Product?.Sku ?? string.Empty,
        ProductName = entity.Product?.Name ?? string.Empty,
        OpeningQty = entity.OpeningQty,
        TotalInQty = entity.TotalInQty,
        TotalOutQty = entity.TotalOutQty,
        TotalAdjustQty = entity.TotalAdjustQty,
        TotalTransferInQty = entity.TotalTransferInQty,
        TotalTransferOutQty = entity.TotalTransferOutQty,
        ClosingQty = entity.ClosingQty,
        UnitCost = entity.UnitCost,
        OpeningValue = entity.OpeningValue,
        ClosingValue = entity.ClosingValue
    };
}
