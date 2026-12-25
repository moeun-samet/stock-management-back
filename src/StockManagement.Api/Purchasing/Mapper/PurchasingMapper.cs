using StockManagement.Api.Purchasing.Dto;
using StockManagement.Api.Purchasing.Entity;

namespace StockManagement.Api.Purchasing.Mapper;

public static class PurchasingMapper
{
    public static SupplierDto ToDto(this Supplier entity) => new()
    {
        Id = entity.Id,
        Code = entity.Code,
        Name = entity.Name,
        ContactName = entity.ContactName,
        Phone = entity.Phone,
        Email = entity.Email,
        Address = entity.Address,
        IsActive = entity.IsActive,
        CreatedAt = entity.CreatedAt
    };

    public static Supplier ToEntity(this CreateSupplierRequest request) => new()
    {
        Code = request.Code.Trim().ToUpperInvariant(),
        Name = request.Name.Trim(),
        ContactName = request.ContactName?.Trim(),
        Phone = request.Phone?.Trim(),
        Email = request.Email?.Trim(),
        Address = request.Address?.Trim(),
        IsActive = true
    };

    public static void ApplyUpdate(this Supplier entity, UpdateSupplierRequest request)
    {
        if (!string.IsNullOrWhiteSpace(request.Code))
        {
            entity.Code = request.Code.Trim().ToUpperInvariant();
        }
        entity.Name = request.Name.Trim();
        entity.ContactName = request.ContactName?.Trim();
        entity.Phone = request.Phone?.Trim();
        entity.Email = request.Email?.Trim();
        entity.Address = request.Address?.Trim();
        entity.IsActive = request.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;
    }

    public static PurchaseOrderDto ToDto(this PurchaseOrder entity) => new()
    {
        Id = entity.Id,
        OrderNumber = entity.OrderNumber,
        SupplierId = entity.SupplierId,
        SupplierName = entity.Supplier?.Name ?? string.Empty,
        BranchId = entity.BranchId,
        BranchName = entity.Branch?.Name ?? string.Empty,
        Status = entity.Status,
        OrderDate = entity.OrderDate,
        ReceivedDate = entity.ReceivedDate,
        TotalAmount = entity.TotalAmount,
        Notes = entity.Notes,
        CreatedAt = entity.CreatedAt,
        Items = entity.Items.Select(i => new PurchaseOrderItemDto
        {
            Id = i.Id,
            ProductId = i.ProductId,
            ProductSku = i.Product?.Sku ?? string.Empty,
            ProductName = i.Product?.Name ?? string.Empty,
            Quantity = i.Quantity,
            UnitCost = i.UnitCost,
            LineTotal = i.LineTotal
        }).ToList()
    };
}
