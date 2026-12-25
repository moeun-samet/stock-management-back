using StockManagement.Api.Catalog.Dto;
using StockManagement.Api.Catalog.Entity;

namespace StockManagement.Api.Catalog.Mapper;

public static class CatalogMapper
{
    public static CategoryDto ToDto(this Category c) => new(c.Id, c.Name, c.Description, c.IsActive, c.CreatedAt);
    public static BrandDto ToDto(this Brand b) => new(b.Id, b.Name, b.Description, b.IsActive, b.CreatedAt);
    public static UnitDto ToDto(this UnitOfMeasure u) => new(u.Id, u.Name, u.Abbreviation);

    public static ProductDto ToDto(this Product p) => new(
        p.Id,
        p.Sku,
        p.Barcode,
        p.Name,
        p.Description,
        p.CostPrice,
        p.SellingPrice,
        p.ReorderLevel,
        p.ImageUrl,
        p.IsActive,
        p.CategoryId,
        p.Category?.Name ?? string.Empty,
        p.BrandId,
        p.Brand?.Name,
        p.UnitId,
        p.Unit?.Name ?? string.Empty,
        p.Unit?.Abbreviation ?? string.Empty,
        p.CreatedAt,
        p.UpdatedAt);
}
