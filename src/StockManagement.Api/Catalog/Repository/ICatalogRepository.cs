using StockManagement.Api.Catalog.Dto;
using StockManagement.Api.Catalog.Entity;
using StockManagement.Api.Common;

namespace StockManagement.Api.Catalog.Repository;

public interface ICatalogRepository
{
    // Categories
    Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken ct = default);
    Task<Category?> GetCategoryByIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> CategoryNameExistsAsync(string name, Guid? excludeId = null, CancellationToken ct = default);
    Task AddCategoryAsync(Category category, CancellationToken ct = default);

    // Brands
    Task<IReadOnlyList<Brand>> GetBrandsAsync(CancellationToken ct = default);
    Task<Brand?> GetBrandByIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> BrandNameExistsAsync(string name, Guid? excludeId = null, CancellationToken ct = default);
    Task AddBrandAsync(Brand brand, CancellationToken ct = default);

    // Units
    Task<IReadOnlyList<UnitOfMeasure>> GetUnitsAsync(CancellationToken ct = default);
    Task<UnitOfMeasure?> GetUnitByIdAsync(Guid id, CancellationToken ct = default);
    Task AddUnitAsync(UnitOfMeasure unit, CancellationToken ct = default);

    // Products
    Task<PagedResult<Product>> GetProductsPagedAsync(ProductQuery query, CancellationToken ct = default);
    Task<Product?> GetProductByIdAsync(Guid id, CancellationToken ct = default);
    Task<Product?> GetProductBySkuAsync(string sku, CancellationToken ct = default);
    Task<Product?> GetProductByBarcodeAsync(string barcode, CancellationToken ct = default);
    Task AddProductAsync(Product product, CancellationToken ct = default);

    Task SaveChangesAsync(CancellationToken ct = default);
}
