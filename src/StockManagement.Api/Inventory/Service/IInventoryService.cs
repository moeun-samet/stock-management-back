using StockManagement.Api.Common;
using StockManagement.Api.Inventory.Dto;

namespace StockManagement.Api.Inventory.Service;

public interface IInventoryService
{
    Task<PagedResult<StockBalanceDto>> GetBalancesPagedAsync(StockBalanceQuery query, CancellationToken ct = default);
    Task<StockBalanceDto> GetBalanceAsync(Guid branchId, Guid productId, CancellationToken ct = default);
    Task<StockBalanceDto> UpdateReorderLevelAsync(Guid id, UpdateReorderLevelRequest request, CancellationToken ct = default);
    Task<PagedResult<StockMovementDto>> GetMovementsPagedAsync(StockMovementQuery query, CancellationToken ct = default);
    Task<StockMovementDto> RecordMovementAsync(RecordStockMovementRequest request, Guid? userId, CancellationToken ct = default);
    Task<IReadOnlyList<StockMovementDto>> TransferStockAsync(TransferStockRequest request, Guid? userId, CancellationToken ct = default);
}
