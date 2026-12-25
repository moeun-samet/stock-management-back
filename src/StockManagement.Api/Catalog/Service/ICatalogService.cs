using StockManagement.Api.Catalog.Dto;
using StockManagement.Api.Common;

namespace StockManagement.Api.Catalog.Service;

public interface ICatalogService
{
    Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken ct = default);
    Task<CategoryDto> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken ct = default);
    Task<CategoryDto> UpdateCategoryAsync(Guid id, UpdateCategoryRequest request, CancellationToken ct = default);
    Task DeleteCategoryAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<BrandDto>> GetBrandsAsync(CancellationToken ct = default);
    Task<BrandDto> CreateBrandAsync(CreateBrandRequest request, CancellationToken ct = default);
    Task<BrandDto> UpdateBrandAsync(Guid id, UpdateBrandRequest request, CancellationToken ct = default);
    Task DeleteBrandAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<UnitDto>> GetUnitsAsync(CancellationToken ct = default);
    Task<UnitDto> CreateUnitAsync(CreateUnitRequest request, CancellationToken ct = default);
    Task<UnitDto> UpdateUnitAsync(Guid id, CreateUnitRequest request, CancellationToken ct = default);
    Task DeleteUnitAsync(Guid id, CancellationToken ct = default);

    Task<PagedResult<ProductDto>> GetProductsPagedAsync(ProductQuery query, CancellationToken ct = default);
    Task<ProductDto> GetProductByIdAsync(Guid id, CancellationToken ct = default);
    Task<ProductDto> GetProductByBarcodeAsync(string barcode, CancellationToken ct = default);
    Task<ProductDto> CreateProductAsync(CreateProductRequest request, CancellationToken ct = default);
    Task<ProductDto> UpdateProductAsync(Guid id, UpdateProductRequest request, CancellationToken ct = default);
    Task<ProductDto> UploadProductImageAsync(Guid id, IFormFile file, CancellationToken ct = default);
    Task<ProductDto> DeleteProductImageAsync(Guid id, CancellationToken ct = default);
    Task DeleteProductAsync(Guid id, CancellationToken ct = default);
}
