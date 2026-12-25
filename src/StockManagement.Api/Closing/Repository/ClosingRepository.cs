using Microsoft.EntityFrameworkCore;
using StockManagement.Api.Closing.Dto;
using StockManagement.Api.Closing.Entity;
using StockManagement.Api.Common;
using StockManagement.Api.Config;

namespace StockManagement.Api.Closing.Repository;

public class ClosingRepository : IClosingRepository
{
    private readonly AppDbContext _db;

    public ClosingRepository(AppDbContext db) => _db = db;

    public async Task<PagedResult<InventoryPeriod>> GetPeriodsPagedAsync(InventoryPeriodQuery query, CancellationToken ct = default)
    {
        var q = _db.InventoryPeriods
            .AsNoTracking()
            .Include(p => p.Branch)
            .AsQueryable();

        if (query.BranchId.HasValue)
            q = q.Where(p => p.BranchId == query.BranchId.Value);

        if (query.Year.HasValue)
            q = q.Where(p => p.Year == query.Year.Value);

        if (query.Month.HasValue)
            q = q.Where(p => p.Month == query.Month.Value);

        if (query.Status.HasValue)
            q = q.Where(p => p.Status == query.Status.Value);

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(p => p.Year)
            .ThenByDescending(p => p.Month)
            .ThenBy(p => p.Branch.Name)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return PagedResult<InventoryPeriod>.Create(items, query.Page, query.PageSize, total);
    }

    public Task<InventoryPeriod?> GetPeriodByIdAsync(Guid id, CancellationToken ct = default)
        => _db.InventoryPeriods
            .Include(p => p.Branch)
            .Include(p => p.Snapshots)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<InventoryPeriod?> GetPeriodAsync(Guid branchId, int year, int month, CancellationToken ct = default)
        => _db.InventoryPeriods
            .Include(p => p.Branch)
            .Include(p => p.Snapshots)
            .FirstOrDefaultAsync(p => p.BranchId == branchId && p.Year == year && p.Month == month, ct);

    public Task<InventoryPeriod?> GetPreviousClosedPeriodAsync(Guid branchId, int year, int month, CancellationToken ct = default)
        => _db.InventoryPeriods
            .AsNoTracking()
            .Include(p => p.Snapshots)
            .Where(p => p.BranchId == branchId &&
                        p.Status == PeriodStatus.Closed &&
                        (p.Year < year || (p.Year == year && p.Month < month)))
            .OrderByDescending(p => p.Year)
            .ThenByDescending(p => p.Month)
            .FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyList<MonthlyStockSnapshot>> GetSnapshotsByPeriodIdAsync(Guid periodId, CancellationToken ct = default)
        => await _db.MonthlyStockSnapshots
            .AsNoTracking()
            .Include(s => s.Product)
            .Where(s => s.InventoryPeriodId == periodId)
            .OrderBy(s => s.Product.Name)
            .ToListAsync(ct);

    public Task<bool> IsPeriodClosedForDateAsync(Guid branchId, DateTime dateUtc, CancellationToken ct = default)
        => _db.InventoryPeriods.AnyAsync(p =>
            p.BranchId == branchId &&
            p.Status == PeriodStatus.Closed &&
            p.Year == dateUtc.Year &&
            p.Month == dateUtc.Month, ct);

    public async Task AddPeriodAsync(InventoryPeriod period, CancellationToken ct = default)
        => await _db.InventoryPeriods.AddAsync(period, ct);

    public Task SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}
