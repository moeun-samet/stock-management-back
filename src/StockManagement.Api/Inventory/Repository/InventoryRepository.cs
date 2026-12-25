using Microsoft.EntityFrameworkCore;
using StockManagement.Api.Common;
using StockManagement.Api.Config;
using StockManagement.Api.Inventory.Dto;
using StockManagement.Api.Inventory.Entity;

namespace StockManagement.Api.Inventory.Repository;

public class InventoryRepository : IInventoryRepository
{
    private readonly AppDbContext _db;

    public InventoryRepository(AppDbContext db) => _db = db;

    public async Task<PagedResult<StockBalance>> GetBalancesPagedAsync(StockBalanceQuery query, CancellationToken ct = default)
    {
        var q = _db.StockBalances
            .AsNoTracking()
            .Include(sb => sb.Branch)
            .Include(sb => sb.Product)
            .AsQueryable();

        if (query.BranchId.HasValue)
            q = q.Where(sb => sb.BranchId == query.BranchId.Value);

        if (query.ProductId.HasValue)
            q = q.Where(sb => sb.ProductId == query.ProductId.Value);

        if (query.LowStockOnly == true)
            q = q.Where(sb => sb.QuantityOnHand <= sb.ReorderLevel);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            q = q.Where(sb =>
                sb.Product.Name.ToLower().Contains(term) ||
                sb.Product.Sku.ToLower().Contains(term) ||
                sb.Branch.Name.ToLower().Contains(term));
        }

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderBy(sb => sb.Branch.Name)
            .ThenBy(sb => sb.Product.Name)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return PagedResult<StockBalance>.Create(items, query.Page, query.PageSize, total);
    }

    public Task<StockBalance?> GetBalanceAsync(Guid branchId, Guid productId, CancellationToken ct = default)
        => _db.StockBalances
            .Include(sb => sb.Branch)
            .Include(sb => sb.Product)
            .FirstOrDefaultAsync(sb => sb.BranchId == branchId && sb.ProductId == productId, ct);

    public Task<StockBalance?> GetBalanceByIdAsync(Guid id, CancellationToken ct = default)
        => _db.StockBalances
            .Include(sb => sb.Branch)
            .Include(sb => sb.Product)
            .FirstOrDefaultAsync(sb => sb.Id == id, ct);

    public async Task AddBalanceAsync(StockBalance balance, CancellationToken ct = default)
        => await _db.StockBalances.AddAsync(balance, ct);

    public async Task<PagedResult<StockMovement>> GetMovementsPagedAsync(StockMovementQuery query, CancellationToken ct = default)
    {
        var q = _db.StockMovements
            .AsNoTracking()
            .Include(sm => sm.Branch)
            .Include(sm => sm.Product)
            .AsQueryable();

        if (query.BranchId.HasValue)
            q = q.Where(sm => sm.BranchId == query.BranchId.Value);

        if (query.ProductId.HasValue)
            q = q.Where(sm => sm.ProductId == query.ProductId.Value);

        if (query.MovementType.HasValue)
            q = q.Where(sm => sm.MovementType == query.MovementType.Value);

        if (query.FromDate.HasValue)
            q = q.Where(sm => sm.CreatedAt >= query.FromDate.Value.ToUniversalTime());

        if (query.ToDate.HasValue)
            q = q.Where(sm => sm.CreatedAt <= query.ToDate.Value.ToUniversalTime());

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            q = q.Where(sm =>
                sm.Product.Name.ToLower().Contains(term) ||
                sm.Product.Sku.ToLower().Contains(term) ||
                (sm.ReferenceNo != null && sm.ReferenceNo.ToLower().Contains(term)));
        }

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(sm => sm.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return PagedResult<StockMovement>.Create(items, query.Page, query.PageSize, total);
    }

    public async Task AddMovementAsync(StockMovement movement, CancellationToken ct = default)
        => await _db.StockMovements.AddAsync(movement, ct);

    public Task<bool> BranchExistsAsync(Guid branchId, CancellationToken ct = default)
        => _db.Branches.AnyAsync(b => b.Id == branchId, ct);

    public Task<bool> ProductExistsAsync(Guid productId, CancellationToken ct = default)
        => _db.Products.AnyAsync(p => p.Id == productId, ct);

    public Task SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}
