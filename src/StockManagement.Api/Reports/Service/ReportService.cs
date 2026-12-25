using Microsoft.EntityFrameworkCore;
using StockManagement.Api.Config;
using StockManagement.Api.Reports.Dto;

namespace StockManagement.Api.Reports.Service;

public interface IReportService
{
    Task<StockValuationReportDto> GetStockValuationAsync(Guid? branchId, CancellationToken ct = default);
    Task<IReadOnlyList<LowStockReportItemDto>> GetLowStockReportAsync(Guid? branchId, CancellationToken ct = default);
}

public class ReportService : IReportService
{
    private readonly AppDbContext _db;

    public ReportService(AppDbContext db) => _db = db;

    public async Task<StockValuationReportDto> GetStockValuationAsync(Guid? branchId, CancellationToken ct = default)
    {
        var q = _db.StockBalances
            .AsNoTracking()
            .Include(sb => sb.Branch)
            .Include(sb => sb.Product)
            .AsQueryable();

        if (branchId.HasValue)
            q = q.Where(sb => sb.BranchId == branchId.Value);

        var items = await q
            .OrderBy(sb => sb.Branch.Name)
            .ThenBy(sb => sb.Product.Name)
            .Select(sb => new StockValuationItemDto
            {
                BranchId = sb.BranchId,
                BranchName = sb.Branch.Name,
                ProductId = sb.ProductId,
                Sku = sb.Product.Sku,
                ProductName = sb.Product.Name,
                QuantityOnHand = sb.QuantityOnHand,
                CostPrice = sb.Product.CostPrice,
                SellingPrice = sb.Product.SellingPrice,
                TotalCostValue = sb.QuantityOnHand * sb.Product.CostPrice,
                TotalRetailValue = sb.QuantityOnHand * sb.Product.SellingPrice
            })
            .ToListAsync(ct);

        return new StockValuationReportDto
        {
            TotalSkuEntries = items.Count,
            GrandTotalCostValue = items.Sum(i => i.TotalCostValue),
            GrandTotalRetailValue = items.Sum(i => i.TotalRetailValue),
            Items = items
        };
    }

    public async Task<IReadOnlyList<LowStockReportItemDto>> GetLowStockReportAsync(Guid? branchId, CancellationToken ct = default)
    {
        var q = _db.StockBalances
            .AsNoTracking()
            .Include(sb => sb.Branch)
            .Include(sb => sb.Product)
            .Where(sb => sb.QuantityOnHand <= sb.ReorderLevel);

        if (branchId.HasValue)
            q = q.Where(sb => sb.BranchId == branchId.Value);

        return await q
            .OrderBy(sb => sb.QuantityOnHand - sb.ReorderLevel)
            .Select(sb => new LowStockReportItemDto
            {
                BranchId = sb.BranchId,
                BranchName = sb.Branch.Name,
                ProductId = sb.ProductId,
                Sku = sb.Product.Sku,
                ProductName = sb.Product.Name,
                QuantityOnHand = sb.QuantityOnHand,
                ReorderLevel = sb.ReorderLevel,
                Deficit = sb.ReorderLevel - sb.QuantityOnHand
            })
            .ToListAsync(ct);
    }
}
