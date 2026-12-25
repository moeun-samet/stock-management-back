using Microsoft.EntityFrameworkCore;
using StockManagement.Api.Common;
using StockManagement.Api.Config;
using StockManagement.Api.Sales.Dto;
using StockManagement.Api.Sales.Entity;

namespace StockManagement.Api.Sales.Repository;

public class SalesRepository : ISalesRepository
{
    private readonly AppDbContext _db;

    public SalesRepository(AppDbContext db) => _db = db;

    public async Task<PagedResult<StockIssueOrder>> GetIssuesPagedAsync(StockIssueQuery query, CancellationToken ct = default)
    {
        var q = _db.StockIssueOrders
            .AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.Branch)
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .AsQueryable();

        if (query.BranchId.HasValue)
            q = q.Where(o => o.BranchId == query.BranchId.Value);

        if (query.CustomerId.HasValue)
            q = q.Where(o => o.CustomerId == query.CustomerId.Value);

        if (query.Status.HasValue)
            q = q.Where(o => o.Status == query.Status.Value);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            q = q.Where(o =>
                o.IssueNumber.ToLower().Contains(term) ||
                (o.Customer != null && o.Customer.Name.ToLower().Contains(term)) ||
                o.Branch.Name.ToLower().Contains(term));
        }

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(o => o.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return PagedResult<StockIssueOrder>.Create(items, query.Page, query.PageSize, total);
    }

    public Task<StockIssueOrder?> GetIssueByIdAsync(Guid id, CancellationToken ct = default)
        => _db.StockIssueOrders
            .Include(o => o.Customer)
            .Include(o => o.Branch)
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task AddIssueAsync(StockIssueOrder order, CancellationToken ct = default)
        => await _db.StockIssueOrders.AddAsync(order, ct);

    public Task SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}
