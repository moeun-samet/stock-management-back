using StockManagement.Api.Closing.Dto;
using StockManagement.Api.Common;

namespace StockManagement.Api.Closing.Service;

public interface IClosingService
{
    Task<PagedResult<InventoryPeriodDto>> GetPeriodsPagedAsync(InventoryPeriodQuery query, CancellationToken ct = default);
    Task<InventoryPeriodDto> GetPeriodByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<MonthlyStockSnapshotDto>> GetSnapshotsAsync(Guid periodId, CancellationToken ct = default);
    Task<InventoryPeriodDto> ClosePeriodAsync(ClosePeriodRequest request, Guid? userId, string userName, CancellationToken ct = default);
    Task<InventoryPeriodDto> ReopenPeriodAsync(Guid id, ReopenPeriodRequest request, Guid? userId, string userName, CancellationToken ct = default);
    Task EnsurePeriodIsOpenAsync(Guid branchId, DateTime dateUtc, CancellationToken ct = default);
}
