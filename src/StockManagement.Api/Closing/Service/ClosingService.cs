using Microsoft.EntityFrameworkCore;
using StockManagement.Api.Closing.Dto;
using StockManagement.Api.Closing.Entity;
using StockManagement.Api.Closing.Mapper;
using StockManagement.Api.Closing.Repository;
using StockManagement.Api.Common;
using StockManagement.Api.Common.Exceptions;
using StockManagement.Api.Config;
using StockManagement.Api.Inventory.Entity;

namespace StockManagement.Api.Closing.Service;

public class ClosingService : IClosingService
{
    private readonly IClosingRepository _repository;
    private readonly AppDbContext _db;

    public ClosingService(IClosingRepository repository, AppDbContext db)
    {
        _repository = repository;
        _db = db;
    }

    public async Task<PagedResult<InventoryPeriodDto>> GetPeriodsPagedAsync(InventoryPeriodQuery query, CancellationToken ct = default)
    {
        var result = await _repository.GetPeriodsPagedAsync(query, ct);
        return PagedResult<InventoryPeriodDto>.Create(
            result.Items.Select(p => p.ToDto()).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);
    }

    public async Task<InventoryPeriodDto> GetPeriodByIdAsync(Guid id, CancellationToken ct = default)
    {
        var period = await _repository.GetPeriodByIdAsync(id, ct)
            ?? throw new NotFoundException($"Inventory period '{id}' not found.");
        return period.ToDto();
    }

    public async Task<IReadOnlyList<MonthlyStockSnapshotDto>> GetSnapshotsAsync(Guid periodId, CancellationToken ct = default)
    {
        _ = await _repository.GetPeriodByIdAsync(periodId, ct)
            ?? throw new NotFoundException($"Inventory period '{periodId}' not found.");

        var snapshots = await _repository.GetSnapshotsByPeriodIdAsync(periodId, ct);
        return snapshots.Select(s => s.ToDto()).ToList();
    }

    public async Task<InventoryPeriodDto> ClosePeriodAsync(ClosePeriodRequest request, Guid? userId, string userName, CancellationToken ct = default)
    {
        var branch = await _db.Branches.AsNoTracking().FirstOrDefaultAsync(b => b.Id == request.BranchId, ct)
            ?? throw new NotFoundException($"Branch '{request.BranchId}' not found.");

        var existing = await _repository.GetPeriodAsync(request.BranchId, request.Year, request.Month, ct);
        if (existing is not null && existing.Status == PeriodStatus.Closed)
        {
            throw new ConflictException($"Period {request.Year:D4}-{request.Month:D2} for branch '{branch.Name}' is already closed.");
        }

        var startUtc = new DateTime(request.Year, request.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var endUtc = startUtc.AddMonths(1).AddTicks(-1);

        var prevClosed = await _repository.GetPreviousClosedPeriodAsync(request.BranchId, request.Year, request.Month, ct);
        var prevClosingMap = prevClosed?.Snapshots.ToDictionary(s => s.ProductId, s => s.ClosingQty)
            ?? new Dictionary<Guid, decimal>();

        var currentBalances = await _db.StockBalances
            .AsNoTracking()
            .Include(sb => sb.Product)
            .Where(sb => sb.BranchId == request.BranchId)
            .ToListAsync(ct);

        var movements = await _db.StockMovements
            .AsNoTracking()
            .Where(sm => sm.BranchId == request.BranchId && sm.CreatedAt >= startUtc && sm.CreatedAt <= endUtc)
            .ToListAsync(ct);

        var movementsByProduct = movements.GroupBy(m => m.ProductId).ToDictionary(g => g.Key, g => g.ToList());
        var balanceMap = currentBalances.ToDictionary(b => b.ProductId);

        var productIds = prevClosingMap.Keys
            .Union(balanceMap.Keys)
            .Union(movementsByProduct.Keys)
            .Distinct()
            .ToList();

        var products = await _db.Products
            .AsNoTracking()
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, ct);

        if (existing is not null)
        {
            // Remove previous snapshot rows before regenerating on re-close
            _db.MonthlyStockSnapshots.RemoveRange(existing.Snapshots);
            existing.Snapshots.Clear();
        }

        var period = existing ?? new InventoryPeriod
        {
            BranchId = request.BranchId,
            Year = request.Year,
            Month = request.Month,
            StartDateUtc = startUtc,
            EndDateUtc = endUtc
        };

        decimal totalOpeningVal = 0;
        decimal totalClosingVal = 0;

        foreach (var productId in productIds)
        {
            if (!products.TryGetValue(productId, out var product)) continue;

            var prodMoves = movementsByProduct.TryGetValue(productId, out var list) ? list : new List<StockMovement>();
            var totalIn = prodMoves.Where(m => m.MovementType == StockMovementType.In).Sum(m => m.Quantity);
            var totalOut = prodMoves.Where(m => m.MovementType == StockMovementType.Out).Sum(m => m.Quantity);
            var totalTransferIn = prodMoves.Where(m => m.MovementType == StockMovementType.TransferIn).Sum(m => m.Quantity);
            var totalTransferOut = prodMoves.Where(m => m.MovementType == StockMovementType.TransferOut).Sum(m => m.Quantity);
            var totalAdjustDelta = prodMoves.Where(m => m.MovementType == StockMovementType.Adjust).Sum(m => m.QuantityAfter - m.QuantityBefore);

            var netDelta = totalIn - totalOut + totalTransferIn - totalTransferOut + totalAdjustDelta;

            decimal openingQty;
            if (prevClosingMap.TryGetValue(productId, out var prevClosing))
            {
                openingQty = prevClosing;
            }
            else if (balanceMap.TryGetValue(productId, out var bal))
            {
                openingQty = bal.QuantityOnHand - netDelta;
            }
            else
            {
                openingQty = 0;
            }

            var closingQty = openingQty + netDelta;
            var unitCost = product.CostPrice;
            var openingValue = openingQty * unitCost;
            var closingValue = closingQty * unitCost;

            totalOpeningVal += openingValue;
            totalClosingVal += closingValue;

            period.Snapshots.Add(new MonthlyStockSnapshot
            {
                BranchId = request.BranchId,
                ProductId = productId,
                OpeningQty = openingQty,
                TotalInQty = totalIn,
                TotalOutQty = totalOut,
                TotalAdjustQty = totalAdjustDelta,
                TotalTransferInQty = totalTransferIn,
                TotalTransferOutQty = totalTransferOut,
                ClosingQty = closingQty,
                UnitCost = unitCost,
                OpeningValue = openingValue,
                ClosingValue = closingValue
            });
        }

        period.Status = PeriodStatus.Closed;
        period.TotalSkuCount = period.Snapshots.Count;
        period.TotalOpeningValue = totalOpeningVal;
        period.TotalClosingValue = totalClosingVal;
        period.ClosedByUserId = userId;
        period.ClosedByName = userName;
        period.ClosedAt = DateTime.UtcNow;
        period.Notes = request.Notes?.Trim();
        period.UpdatedAt = DateTime.UtcNow;

        if (existing is null)
        {
            await _repository.AddPeriodAsync(period, ct);
        }

        await _repository.SaveChangesAsync(ct);

        var saved = await _repository.GetPeriodByIdAsync(period.Id, ct);
        return saved!.ToDto();
    }

    public async Task<InventoryPeriodDto> ReopenPeriodAsync(Guid id, ReopenPeriodRequest request, Guid? userId, string userName, CancellationToken ct = default)
    {
        var period = await _repository.GetPeriodByIdAsync(id, ct)
            ?? throw new NotFoundException($"Inventory period '{id}' not found.");

        if (period.Status != PeriodStatus.Closed)
        {
            throw new BadRequestException("Only closed periods can be reopened.");
        }

        period.Status = PeriodStatus.Reopened;
        period.ReopenedByUserId = userId;
        period.ReopenedByName = userName;
        period.ReopenedAt = DateTime.UtcNow;
        period.ReopenReason = request.Reason.Trim();
        period.UpdatedAt = DateTime.UtcNow;

        await _repository.SaveChangesAsync(ct);
        return period.ToDto();
    }

    public async Task EnsurePeriodIsOpenAsync(Guid branchId, DateTime dateUtc, CancellationToken ct = default)
    {
        var isClosed = await _repository.IsPeriodClosedForDateAsync(branchId, dateUtc, ct);
        if (isClosed)
        {
            throw new BadRequestException(
                $"Inventory period {dateUtc:yyyy-MM} is CLOSED for this branch. Reopen the period as Admin to record movements.");
        }
    }
}
