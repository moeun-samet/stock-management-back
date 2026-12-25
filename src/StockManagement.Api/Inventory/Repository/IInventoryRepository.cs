using StockManagement.Api.Common;
using StockManagement.Api.Inventory.Dto;
using StockManagement.Api.Inventory.Entity;

namespace StockManagement.Api.Inventory.Repository;

public interface IInventoryRepository
{
    Task<PagedResult<StockBalance>> GetBalancesPagedAsync(StockBalanceQuery query, CancellationToken ct = default);
    Task<StockBalance?> GetBalanceAsync(Guid branchId, Guid productId, CancellationToken ct = default);
    Task<StockBalance?> GetBalanceByIdAsync(Guid id, CancellationToken ct = default);
    Task AddBalanceAsync(StockBalance balance, CancellationToken ct = default);
    Task<PagedResult<StockMovement>> GetMovementsPagedAsync(StockMovementQuery query, CancellationToken ct = default);
    Task AddMovementAsync(StockMovement movement, CancellationToken ct = default);
    Task<bool> BranchExistsAsync(Guid branchId, CancellationToken ct = default);
    Task<bool> ProductExistsAsync(Guid productId, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
