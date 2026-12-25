using Microsoft.EntityFrameworkCore;
using StockManagement.Api.Config;
using StockManagement.Api.Dashboard.Dto;
using StockManagement.Api.Purchasing.Entity;

namespace StockManagement.Api.Dashboard.Service;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync(Guid? branchId, CancellationToken ct = default);
}

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _db;

    public DashboardService(AppDbContext db) => _db = db;

    public async Task<DashboardSummaryDto> GetSummaryAsync(Guid? branchId, CancellationToken ct = default)
    {
        var balancesQuery = _db.StockBalances.AsNoTracking().Include(sb => sb.Product).AsQueryable();
        var movementsQuery = _db.StockMovements.AsNoTracking()
            .Include(sm => sm.Branch)
            .Include(sm => sm.Product)
            .AsQueryable();
        var poQuery = _db.PurchaseOrders.AsNoTracking().AsQueryable();

        if (branchId.HasValue)
        {
            balancesQuery = balancesQuery.Where(sb => sb.BranchId == branchId.Value);
            movementsQuery = movementsQuery.Where(sm => sm.BranchId == branchId.Value);
            poQuery = poQuery.Where(po => po.BranchId == branchId.Value);
        }

        var balances = await balancesQuery.ToListAsync(ct);

        var recentMovements = await movementsQuery
            .OrderByDescending(sm => sm.CreatedAt)
            .Take(10)
            .Select(sm => new RecentMovementItemDto
            {
                Id = sm.Id,
                BranchName = sm.Branch.Name,
                ProductName = sm.Product.Name,
                MovementType = sm.MovementType.ToString(),
                Quantity = sm.Quantity,
                ReferenceNo = sm.ReferenceNo,
                CreatedAt = sm.CreatedAt
            })
            .ToListAsync(ct);

        return new DashboardSummaryDto
        {
            TotalBranches = await _db.Branches.CountAsync(b => b.IsActive, ct),
            TotalProducts = await _db.Products.CountAsync(p => p.IsActive, ct),
            TotalCustomers = await _db.Customers.CountAsync(c => c.IsActive, ct),
            TotalSuppliers = await _db.Suppliers.CountAsync(s => s.IsActive, ct),
            LowStockCount = balances.Count(b => b.QuantityOnHand <= b.ReorderLevel),
            PendingPurchaseOrders = await poQuery.CountAsync(po =>
                po.Status == PurchaseOrderStatus.Draft || po.Status == PurchaseOrderStatus.Ordered, ct),
            UnreadNotifications = await _db.Notifications.CountAsync(n => !n.IsRead, ct),
            TotalInventoryValue = balances.Sum(b => b.QuantityOnHand * b.Product.CostPrice),
            RecentMovements = recentMovements
        };
    }
}
