using Microsoft.EntityFrameworkCore;
using StockManagement.Api.Common;
using StockManagement.Api.Common.Pagination;
using StockManagement.Api.Config;
using BranchEntity = StockManagement.Api.Branch.Entity.Branch;

namespace StockManagement.Api.Branch.Repository;

public class BranchRepository : IBranchRepository
{
    private readonly AppDbContext _db;

    public BranchRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<BranchEntity>> GetPagedAsync(
        PaginationQuery query,
        bool? isActive,
        CancellationToken ct = default)
    {
        var q = _db.Branches.AsNoTracking().AsQueryable();

        if (isActive.HasValue)
        {
            q = q.Where(b => b.IsActive == isActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            q = q.Where(b => b.Code.ToLower().Contains(term) || b.Name.ToLower().Contains(term));
        }

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(b => b.IsMainBranch)
            .ThenBy(b => b.Name)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return PagedResult<BranchEntity>.Create(items, query.Page, query.PageSize, total);
    }

    public async Task<IReadOnlyList<BranchEntity>> GetAllActiveAsync(CancellationToken ct = default)
        => await _db.Branches.AsNoTracking()
            .Where(b => b.IsActive)
            .OrderByDescending(b => b.IsMainBranch)
            .ThenBy(b => b.Name)
            .ToListAsync(ct);

    public Task<BranchEntity?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.Branches.FirstOrDefaultAsync(b => b.Id == id, ct);

    public Task<BranchEntity?> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        var normalized = code.Trim().ToUpperInvariant();
        return _db.Branches.FirstOrDefaultAsync(b => b.Code == normalized, ct);
    }

    public async Task AddAsync(BranchEntity branch, CancellationToken ct = default)
        => await _db.Branches.AddAsync(branch, ct);

    public Task SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}
