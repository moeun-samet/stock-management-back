using Microsoft.EntityFrameworkCore;
using StockManagement.Api.Catalog.Dto;
using StockManagement.Api.Catalog.Entity;
using StockManagement.Api.Common;
using StockManagement.Api.Config;

namespace StockManagement.Api.Catalog.Repository;

public class CatalogRepository : ICatalogRepository
{
    private readonly AppDbContext _db;

    public CatalogRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken ct = default)
        => await _db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync(ct);

    public Task<Category?> GetCategoryByIdAsync(Guid id, CancellationToken ct = default)
        => _db.Categories.FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<bool> CategoryNameExistsAsync(string name, Guid? excludeId = null, CancellationToken ct = default)
    {
        var norm = name.Trim().ToLowerInvariant();
        return _db.Categories.AnyAsync(c => c.Name.ToLower() == norm && (!excludeId.HasValue || c.Id != excludeId.Value), ct);
    }

    public async Task AddCategoryAsync(Category category, CancellationToken ct = default)
        => await _db.Categories.AddAsync(category, ct);

    public async Task<IReadOnlyList<Brand>> GetBrandsAsync(CancellationToken ct = default)
        => await _db.Brands.AsNoTracking().OrderBy(b => b.Name).ToListAsync(ct);

    public Task<Brand?> GetBrandByIdAsync(Guid id, CancellationToken ct = default)
        => _db.Brands.FirstOrDefaultAsync(b => b.Id == id, ct);

    public Task<bool> BrandNameExistsAsync(string name, Guid? excludeId = null, CancellationToken ct = default)
    {
        var norm = name.Trim().ToLowerInvariant();
        return _db.Brands.AnyAsync(b => b.Name.ToLower() == norm && (!excludeId.HasValue || b.Id != excludeId.Value), ct);
    }

    public async Task AddBrandAsync(Brand brand, CancellationToken ct = default)
        => await _db.Brands.AddAsync(brand, ct);

    public async Task<IReadOnlyList<UnitOfMeasure>> GetUnitsAsync(CancellationToken ct = default)
        => await _db.UnitsOfMeasure.AsNoTracking().OrderBy(u => u.Name).ToListAsync(ct);

    public Task<UnitOfMeasure?> GetUnitByIdAsync(Guid id, CancellationToken ct = default)
        => _db.UnitsOfMeasure.FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task AddUnitAsync(UnitOfMeasure unit, CancellationToken ct = default)
        => await _db.UnitsOfMeasure.AddAsync(unit, ct);

    public async Task<PagedResult<Product>> GetProductsPagedAsync(ProductQuery query, CancellationToken ct = default)
    {
        var q = _db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Unit)
            .AsQueryable();

        if (query.CategoryId.HasValue)
        {
            q = q.Where(p => p.CategoryId == query.CategoryId.Value);
        }

        if (query.BrandId.HasValue)
        {
            q = q.Where(p => p.BrandId == query.BrandId.Value);
        }

        if (query.IsActive.HasValue)
        {
            q = q.Where(p => p.IsActive == query.IsActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            q = q.Where(p =>
                p.Name.ToLower().Contains(term) ||
                p.Sku.ToLower().Contains(term) ||
                (p.Barcode != null && p.Barcode.ToLower().Contains(term)));
        }

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderBy(p => p.Name)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return PagedResult<Product>.Create(items, query.Page, query.PageSize, total);
    }

    public Task<Product?> GetProductByIdAsync(Guid id, CancellationToken ct = default)
        => _db.Products
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Unit)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<Product?> GetProductBySkuAsync(string sku, CancellationToken ct = default)
    {
        var norm = sku.Trim().ToUpperInvariant();
        return _db.Products.FirstOrDefaultAsync(p => p.Sku == norm, ct);
    }

    public Task<Product?> GetProductByBarcodeAsync(string barcode, CancellationToken ct = default)
    {
        var norm = barcode.Trim();
        return _db.Products
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Unit)
            .FirstOrDefaultAsync(p => p.Barcode == norm, ct);
    }

    public async Task AddProductAsync(Product product, CancellationToken ct = default)
        => await _db.Products.AddAsync(product, ct);

    public Task SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}
