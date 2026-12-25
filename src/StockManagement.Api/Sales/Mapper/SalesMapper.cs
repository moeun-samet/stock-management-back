using StockManagement.Api.Sales.Dto;
using StockManagement.Api.Sales.Entity;

namespace StockManagement.Api.Sales.Mapper;

public static class SalesMapper
{
    public static StockIssueOrderDto ToDto(this StockIssueOrder entity) => new()
    {
        Id = entity.Id,
        IssueNumber = entity.IssueNumber,
        CustomerId = entity.CustomerId,
        CustomerName = entity.Customer?.Name ?? "Walk-in Customer",
        BranchId = entity.BranchId,
        BranchName = entity.Branch?.Name ?? string.Empty,
        Status = entity.Status,
        IssueDate = entity.IssueDate,
        CompletedAt = entity.CompletedAt,
        VoidedAt = entity.VoidedAt,
        TotalAmount = entity.TotalAmount,
        TotalCost = entity.TotalCost,
        GrossProfit = entity.GrossProfit,
        Notes = entity.Notes,
        CreatedAt = entity.CreatedAt,
        Items = entity.Items.Select(i => new StockIssueItemDto
        {
            Id = i.Id,
            ProductId = i.ProductId,
            ProductSku = i.Product?.Sku ?? string.Empty,
            ProductName = i.Product?.Name ?? string.Empty,
            Quantity = i.Quantity,
            UnitCost = i.UnitCost,
            UnitPrice = i.UnitPrice,
            LineTotal = i.LineTotal,
            LineProfit = i.LineProfit
        }).ToList()
    };
}
