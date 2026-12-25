using StockManagement.Api.StockCount.Dto;
using StockManagement.Api.StockCount.Entity;

namespace StockManagement.Api.StockCount.Mapper;

public static class StockCountMapper
{
    public static StockCountSessionDto ToDto(this StockCountSession entity) => new()
    {
        Id = entity.Id,
        CountNumber = entity.CountNumber,
        BranchId = entity.BranchId,
        BranchName = entity.Branch?.Name ?? string.Empty,
        Status = entity.Status,
        CountDate = entity.CountDate,
        ApprovedAt = entity.ApprovedAt,
        Notes = entity.Notes,
        ItemCount = entity.Items.Count,
        VarianceItemCount = entity.Items.Count(i => i.VarianceQty != 0),
        Items = entity.Items.OrderBy(i => i.Product?.Name).Select(i => new StockCountItemDto
        {
            Id = i.Id,
            ProductId = i.ProductId,
            ProductSku = i.Product?.Sku ?? string.Empty,
            ProductName = i.Product?.Name ?? string.Empty,
            SystemQty = i.SystemQty,
            CountedQty = i.CountedQty,
            VarianceQty = i.VarianceQty,
            Notes = i.Notes
        }).ToList()
    };
}
