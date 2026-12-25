using StockManagement.Api.Closing.Dto;
using StockManagement.Api.Closing.Entity;
using StockManagement.Api.Common;

namespace StockManagement.Api.Closing.Repository;

public interface IClosingRepository
{
    Task<PagedResult<InventoryPeriod>> GetPeriodsPagedAsync(InventoryPeriodQuery query, CancellationToken ct = default);
    Task<InventoryPeriod?> GetPeriodByIdAsync(Guid id, CancellationToken ct = default);
    Task<InventoryPeriod?> GetPeriodAsync(Guid branchId, int year, int month, CancellationToken ct = default);
    Task<InventoryPeriod?> GetPreviousClosedPeriodAsync(Guid branchId, int year, int month, CancellationToken ct = default);
    Task<IReadOnlyList<MonthlyStockSnapshot>> GetSnapshotsByPeriodIdAsync(Guid periodId, CancellationToken ct = default);
    Task<bool> IsPeriodClosedForDateAsync(Guid branchId, DateTime dateUtc, CancellationToken ct = default);
    Task AddPeriodAsync(InventoryPeriod period, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
