using StockManagement.Api.Common;
using StockManagement.Api.Common.Pagination;
using BranchEntity = StockManagement.Api.Branch.Entity.Branch;

namespace StockManagement.Api.Branch.Repository;

public interface IBranchRepository
{
    Task<PagedResult<BranchEntity>> GetPagedAsync(PaginationQuery query, bool? isActive, CancellationToken ct = default);
    Task<IReadOnlyList<BranchEntity>> GetAllActiveAsync(CancellationToken ct = default);
    Task<BranchEntity?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<BranchEntity?> GetByCodeAsync(string code, CancellationToken ct = default);
    Task AddAsync(BranchEntity branch, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
