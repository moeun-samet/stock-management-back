using StockManagement.Api.Catalog.Dto;
using StockManagement.Api.Catalog.Entity;
using StockManagement.Api.Catalog.Mapper;
using StockManagement.Api.Catalog.Repository;
using StockManagement.Api.Common;
using StockManagement.Api.Common.Exceptions;
using StockManagement.Api.Common.Storage;

namespace StockManagement.Api.Catalog.Service;

public class CatalogService : ICatalogService
{
    private readonly ICatalogRepository _repository;
    private readonly IImageStorageService _imageStorage;

    public CatalogService(ICatalogRepository repository, IImageStorageService imageStorage)
    {
        _repository = repository;
        _imageStorage = imageStorage;
    }

    public async Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken ct = default)
        => (await _repository.GetCategoriesAsync(ct)).Select(c => c.ToDto()).ToList();

    public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken ct = default)
    {
        if (await _repository.CategoryNameExistsAsync(request.Name, null, ct))
        {
            throw new ConflictException($"Category '{request.Name}' already exists.");
        }

        var category = new Category
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            IsActive = request.IsActive
        };

        await _repository.AddCategoryAsync(category, ct);
        await _repository.SaveChangesAsync(ct);
        return category.ToDto();
    }

    public async Task<CategoryDto> UpdateCategoryAsync(Guid id, UpdateCategoryRequest request, CancellationToken ct = default)
    {
        var category = await _repository.GetCategoryByIdAsync(id, ct)
            ?? throw new NotFoundException($"Category '{id}' not found.");

        if (await _repository.CategoryNameExistsAsync(request.Name, id, ct))
        {
            throw new ConflictException($"Category '{request.Name}' already exists.");
        }

        category.Name = request.Name.Trim();
        category.Description = request.Description?.Trim();
        category.IsActive = request.IsActive;
        category.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync(ct);
        return category.ToDto();
    }

    public async Task DeleteCategoryAsync(Guid id, CancellationToken ct = default)
    {
        var category = await _repository.GetCategoryByIdAsync(id, ct)
            ?? throw new NotFoundException($"Category '{id}' not found.");
        category.IsDeleted = true;
        category.IsActive = false;
        category.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<BrandDto>> GetBrandsAsync(CancellationToken ct = default)
        => (await _repository.GetBrandsAsync(ct)).Select(b => b.ToDto()).ToList();

    public async Task<BrandDto> CreateBrandAsync(CreateBrandRequest request, CancellationToken ct = default)
    {
        if (await _repository.BrandNameExistsAsync(request.Name, null, ct))
        {
            throw new ConflictException($"Brand '{request.Name}' already exists.");
        }

        var brand = new Brand
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            IsActive = request.IsActive
        };

        await _repository.AddBrandAsync(brand, ct);
        await _repository.SaveChangesAsync(ct);
        return brand.ToDto();
    }

    public async Task<BrandDto> UpdateBrandAsync(Guid id, UpdateBrandRequest request, CancellationToken ct = default)
    {
        var brand = await _repository.GetBrandByIdAsync(id, ct)
            ?? throw new NotFoundException($"Brand '{id}' not found.");

        if (await _repository.BrandNameExistsAsync(request.Name, id, ct))
        {
            throw new ConflictException($"Brand '{request.Name}' already exists.");
        }

        brand.Name = request.Name.Trim();
        brand.Description = request.Description?.Trim();
        brand.IsActive = request.IsActive;
        brand.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync(ct);
        return brand.ToDto();
    }

    public async Task DeleteBrandAsync(Guid id, CancellationToken ct = default)
    {
        var brand = await _repository.GetBrandByIdAsync(id, ct)
            ?? throw new NotFoundException($"Brand '{id}' not found.");
        brand.IsDeleted = true;
        brand.IsActive = false;
        brand.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<UnitDto>> GetUnitsAsync(CancellationToken ct = default)
        => (await _repository.GetUnitsAsync(ct)).Select(u => u.ToDto()).ToList();

    public async Task<UnitDto> CreateUnitAsync(CreateUnitRequest request, CancellationToken ct = default)
    {
        var unit = new UnitOfMeasure
        {
            Name = request.Name.Trim(),
            Abbreviation = request.Abbreviation.Trim().ToLowerInvariant()
        };

        await _repository.AddUnitAsync(unit, ct);
        await _repository.SaveChangesAsync(ct);
        return unit.ToDto();
    }

    public async Task<UnitDto> UpdateUnitAsync(Guid id, CreateUnitRequest request, CancellationToken ct = default)
    {
        var unit = await _repository.GetUnitByIdAsync(id, ct)
            ?? throw new NotFoundException($"Unit '{id}' not found.");
        unit.Name = request.Name.Trim();
        unit.Abbreviation = request.Abbreviation.Trim().ToLowerInvariant();
        unit.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync(ct);
        return unit.ToDto();
    }

    public async Task DeleteUnitAsync(Guid id, CancellationToken ct = default)
    {
        var unit = await _repository.GetUnitByIdAsync(id, ct)
            ?? throw new NotFoundException($"Unit '{id}' not found.");
        unit.IsDeleted = true;
        unit.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync(ct);
    }

    public async Task<PagedResult<ProductDto>> GetProductsPagedAsync(ProductQuery query, CancellationToken ct = default)
    {
        var result = await _repository.GetProductsPagedAsync(query, ct);
        return PagedResult<ProductDto>.Create(
            result.Items.Select(p => p.ToDto()).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);
    }

    public async Task<ProductDto> GetProductByIdAsync(Guid id, CancellationToken ct = default)
    {
        var product = await _repository.GetProductByIdAsync(id, ct)
            ?? throw new NotFoundException($"Product '{id}' not found.");
        return product.ToDto();
    }

    public async Task<ProductDto> GetProductByBarcodeAsync(string barcode, CancellationToken ct = default)
    {
        var product = await _repository.GetProductByBarcodeAsync(barcode, ct)
            ?? throw new NotFoundException($"Product with barcode '{barcode}' not found.");
        return product.ToDto();
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductRequest request, CancellationToken ct = default)
    {
        var normalizedSku = request.Sku.Trim().ToUpperInvariant();
        if (await _repository.GetProductBySkuAsync(normalizedSku, ct) is not null)
        {
            throw new ConflictException($"Product with SKU '{normalizedSku}' already exists.");
        }

        _ = await _repository.GetCategoryByIdAsync(request.CategoryId, ct)
            ?? throw new BadRequestException($"Category '{request.CategoryId}' does not exist.");

        if (request.BrandId.HasValue)
        {
            _ = await _repository.GetBrandByIdAsync(request.BrandId.Value, ct)
                ?? throw new BadRequestException($"Brand '{request.BrandId}' does not exist.");
        }

        _ = await _repository.GetUnitByIdAsync(request.UnitId, ct)
            ?? throw new BadRequestException($"Unit '{request.UnitId}' does not exist.");

        var product = new Product
        {
            Sku = normalizedSku,
            Barcode = string.IsNullOrWhiteSpace(request.Barcode) ? null : request.Barcode.Trim(),
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            CostPrice = request.CostPrice,
            SellingPrice = request.SellingPrice,
            ReorderLevel = request.ReorderLevel,
            IsActive = request.IsActive,
            CategoryId = request.CategoryId,
            BrandId = request.BrandId,
            UnitId = request.UnitId
        };

        await _repository.AddProductAsync(product, ct);
        await _repository.SaveChangesAsync(ct);

        var loaded = await _repository.GetProductByIdAsync(product.Id, ct) ?? product;
        return loaded.ToDto();
    }

    public async Task<ProductDto> UpdateProductAsync(Guid id, UpdateProductRequest request, CancellationToken ct = default)
    {
        var product = await _repository.GetProductByIdAsync(id, ct)
            ?? throw new NotFoundException($"Product '{id}' not found.");

        if (!string.IsNullOrWhiteSpace(request.Sku))
        {
            var normalizedSku = request.Sku.Trim().ToUpperInvariant();
            var conflict = await _repository.GetProductBySkuAsync(normalizedSku, ct);
            if (conflict is not null && conflict.Id != id)
            {
                throw new ConflictException($"Product with SKU '{normalizedSku}' already exists.");
            }
            product.Sku = normalizedSku;
        }

        _ = await _repository.GetCategoryByIdAsync(request.CategoryId, ct)
            ?? throw new BadRequestException($"Category '{request.CategoryId}' does not exist.");

        if (request.BrandId.HasValue)
        {
            _ = await _repository.GetBrandByIdAsync(request.BrandId.Value, ct)
                ?? throw new BadRequestException($"Brand '{request.BrandId}' does not exist.");
        }

        _ = await _repository.GetUnitByIdAsync(request.UnitId, ct)
            ?? throw new BadRequestException($"Unit '{request.UnitId}' does not exist.");

        product.Barcode = string.IsNullOrWhiteSpace(request.Barcode) ? null : request.Barcode.Trim();
        product.Name = request.Name.Trim();
        product.Description = request.Description?.Trim();
        product.CostPrice = request.CostPrice;
        product.SellingPrice = request.SellingPrice;
        product.ReorderLevel = request.ReorderLevel;
        product.IsActive = request.IsActive;
        product.CategoryId = request.CategoryId;
        product.BrandId = request.BrandId;
        product.UnitId = request.UnitId;
        product.UpdatedAt = DateTime.UtcNow;

        await _repository.SaveChangesAsync(ct);

        var loaded = await _repository.GetProductByIdAsync(id, ct) ?? product;
        return loaded.ToDto();
    }

    public async Task<ProductDto> UploadProductImageAsync(Guid id, IFormFile file, CancellationToken ct = default)
    {
        var product = await _repository.GetProductByIdAsync(id, ct)
            ?? throw new NotFoundException($"Product '{id}' not found.");

        var oldPublicId = product.ImagePublicId;
        var upload = await _imageStorage.UploadImageAsync(file, "products", ct);

        product.ImageUrl = upload.Url;
        product.ImagePublicId = upload.PublicId;
        product.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync(ct);

        if (!string.IsNullOrWhiteSpace(oldPublicId))
        {
            await _imageStorage.DeleteImageAsync(oldPublicId, ct);
        }

        return product.ToDto();
    }

    public async Task<ProductDto> DeleteProductImageAsync(Guid id, CancellationToken ct = default)
    {
        var product = await _repository.GetProductByIdAsync(id, ct)
            ?? throw new NotFoundException($"Product '{id}' not found.");

        var oldPublicId = product.ImagePublicId;
        product.ImageUrl = null;
        product.ImagePublicId = null;
        product.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync(ct);

        if (!string.IsNullOrWhiteSpace(oldPublicId))
        {
            await _imageStorage.DeleteImageAsync(oldPublicId, ct);
        }

        return product.ToDto();
    }

    public async Task DeleteProductAsync(Guid id, CancellationToken ct = default)
    {
        var product = await _repository.GetProductByIdAsync(id, ct)
            ?? throw new NotFoundException($"Product '{id}' not found.");

        product.IsDeleted = true;
        product.IsActive = false;
        product.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync(ct);
    }
}
