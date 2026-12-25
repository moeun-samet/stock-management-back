using Microsoft.EntityFrameworkCore;
using StockManagement.Api.Common;
using StockManagement.Api.Common.Pagination;
using StockManagement.Api.Config;
using StockManagement.Api.Purchasing.Dto;
using StockManagement.Api.Purchasing.Entity;

namespace StockManagement.Api.Purchasing.Repository;

public class PurchasingRepository : IPurchasingRepository
{
    private readonly AppDbContext _db;

    public PurchasingRepository(AppDbContext db) => _db = db;

    public async Task<PagedResult<Supplier>> GetSuppliersPagedAsync(PaginationQuery query, bool? isActive, CancellationToken ct = default)
    {
        var q = _db.Suppliers.AsNoTracking().AsQueryable();

        if (isActive.HasValue)
            q = q.Where(s => s.IsActive == isActive.Value);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            q = q.Where(s =>
                s.Code.ToLower().Contains(term) ||
                s.Name.ToLower().Contains(term) ||
                (s.Phone != null && s.Phone.ToLower().Contains(term)));
        }

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderBy(s => s.Name)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return PagedResult<Supplier>.Create(items, query.Page, query.PageSize, total);
    }

    public Task<Supplier?> GetSupplierByIdAsync(Guid id, CancellationToken ct = default)
        => _db.Suppliers.FirstOrDefaultAsync(s => s.Id == id, ct);

    public Task<Supplier?> GetSupplierByCodeAsync(string code, CancellationToken ct = default)
    {
        var norm = code.Trim().ToUpperInvariant();
        return _db.Suppliers.FirstOrDefaultAsync(s => s.Code == norm, ct);
    }

    public async Task AddSupplierAsync(Supplier supplier, CancellationToken ct = default)
        => await _db.Suppliers.AddAsync(supplier, ct);

    public async Task<PagedResult<PurchaseOrder>> GetOrdersPagedAsync(PurchaseOrderQuery query, CancellationToken ct = default)
    {
        var q = _db.PurchaseOrders
            .AsNoTracking()
            .Include(po => po.Supplier)
            .Include(po => po.Branch)
            .Include(po => po.Items)
            .ThenInclude(i => i.Product)
            .AsQueryable();

        if (query.SupplierId.HasValue)
            q = q.Where(po => po.SupplierId == query.SupplierId.Value);

        if (query.BranchId.HasValue)
            q = q.Where(po => po.BranchId == query.BranchId.Value);

        if (query.Status.HasValue)
            q = q.Where(po => po.Status == query.Status.Value);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            q = q.Where(po =>
                po.OrderNumber.ToLower().Contains(term) ||
                po.Supplier.Name.ToLower().Contains(term));
        }

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(po => po.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return PagedResult<PurchaseOrder>.Create(items, query.Page, query.PageSize, total);
    }

    public Task<PurchaseOrder?> GetOrderByIdAsync(Guid id, CancellationToken ct = default)
        => _db.PurchaseOrders
            .Include(po => po.Supplier)
            .Include(po => po.Branch)
            .Include(po => po.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(po => po.Id == id, ct);

    public async Task AddOrderAsync(PurchaseOrder order, CancellationToken ct = default)
        => await _db.PurchaseOrders.AddAsync(order, ct);

    public Task<bool> BranchExistsAsync(Guid branchId, CancellationToken ct = default)
        => _db.Branches.AnyAsync(b => b.Id == branchId, ct);

    public Task<bool> ProductExistsAsync(Guid productId, CancellationToken ct = default)
        => _db.Products.AnyAsync(p => p.Id == productId, ct);

    public Task SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}
