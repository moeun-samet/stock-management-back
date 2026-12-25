using System.ComponentModel.DataAnnotations;
using StockManagement.Api.Common.Pagination;

namespace StockManagement.Api.Catalog.Dto;

public record CategoryDto(Guid Id, string Name, string? Description, bool IsActive, DateTime CreatedAt);
public record BrandDto(Guid Id, string Name, string? Description, bool IsActive, DateTime CreatedAt);
public record UnitDto(Guid Id, string Name, string Abbreviation);

public record ProductDto(
    Guid Id,
    string Sku,
    string? Barcode,
    string Name,
    string? Description,
    decimal CostPrice,
    decimal SellingPrice,
    int ReorderLevel,
    string? ImageUrl,
    bool IsActive,
    Guid CategoryId,
    string CategoryName,
    Guid? BrandId,
    string? BrandName,
    Guid UnitId,
    string UnitName,
    string UnitAbbreviation,
    DateTime CreatedAt,
    DateTime UpdatedAt);

public class ProductQuery : PaginationQuery
{
    public Guid? CategoryId { get; set; }
    public Guid? BrandId { get; set; }
    public bool? IsActive { get; set; }
}

public class CreateCategoryRequest
{
    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}

public class UpdateCategoryRequest : CreateCategoryRequest { }

public class CreateBrandRequest
{
    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}

public class UpdateBrandRequest : CreateBrandRequest { }

public class CreateUnitRequest
{
    [Required, MaxLength(60)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(15)]
    public string Abbreviation { get; set; } = string.Empty;
}

public class CreateProductRequest
{
    [Required, MaxLength(50)]
    public string Sku { get; set; } = string.Empty;

    [MaxLength(64)]
    public string? Barcode { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Range(0, double.MaxValue)]
    public decimal CostPrice { get; set; }

    [Range(0, double.MaxValue)]
    public decimal SellingPrice { get; set; }

    [Range(0, int.MaxValue)]
    public int ReorderLevel { get; set; } = 10;

    public bool IsActive { get; set; } = true;

    [Required]
    public Guid CategoryId { get; set; }

    public Guid? BrandId { get; set; }

    [Required]
    public Guid UnitId { get; set; }
}

public class UpdateProductRequest
{
    [MaxLength(50)]
    public string? Sku { get; set; }

    [MaxLength(64)]
    public string? Barcode { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Range(0, double.MaxValue)]
    public decimal CostPrice { get; set; }

    [Range(0, double.MaxValue)]
    public decimal SellingPrice { get; set; }

    [Range(0, int.MaxValue)]
    public int ReorderLevel { get; set; } = 10;

    public bool IsActive { get; set; } = true;

    [Required]
    public Guid CategoryId { get; set; }

    public Guid? BrandId { get; set; }

    [Required]
    public Guid UnitId { get; set; }
}
