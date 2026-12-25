using StockManagement.Api.Inventory.Dto;
using StockManagement.Api.Inventory.Entity;

namespace StockManagement.Api.Inventory.Mapper;

public static class InventoryMapper
{
    public static StockBalanceDto ToDto(this StockBalance entity) => new()
    {
        Id = entity.Id,
        BranchId = entity.BranchId,
        BranchName = entity.Branch?.Name ?? string.Empty,
        ProductId = entity.ProductId,
        ProductSku = entity.Product?.Sku ?? string.Empty,
        ProductName = entity.Product?.Name ?? string.Empty,
        QuantityOnHand = entity.QuantityOnHand,
        ReorderLevel = entity.ReorderLevel,
        IsLowStock = entity.QuantityOnHand <= entity.ReorderLevel,
        UpdatedAt = entity.UpdatedAt
    };

    public static StockMovementDto ToDto(this StockMovement entity) => new()
    {
        Id = entity.Id,
        BranchId = entity.BranchId,
        BranchName = entity.Branch?.Name ?? string.Empty,
        ProductId = entity.ProductId,
        ProductSku = entity.Product?.Sku ?? string.Empty,
        ProductName = entity.Product?.Name ?? string.Empty,
        MovementType = entity.MovementType,
        Quantity = entity.Quantity,
        QuantityBefore = entity.QuantityBefore,
        QuantityAfter = entity.QuantityAfter,
        UnitCost = entity.UnitCost,
        ReferenceNo = entity.ReferenceNo,
        Notes = entity.Notes,
        CreatedByUserId = entity.CreatedByUserId,
        CreatedAt = entity.CreatedAt
    };
}
