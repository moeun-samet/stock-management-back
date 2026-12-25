using StockManagement.Api.Branch.Dto;
using StockManagement.Api.Common;
using StockManagement.Api.Common.Pagination;

namespace StockManagement.Api.Branch.Service;

public interface IBranchService
{
    Task<PagedResult<BranchDto>> GetPagedAsync(PaginationQuery query, bool? isActive, CancellationToken ct = default);
    Task<IReadOnlyList<BranchDto>> GetActiveAsync(CancellationToken ct = default);
    Task<BranchDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<BranchDto> CreateAsync(CreateBranchRequest request, CancellationToken ct = default);
    Task<BranchDto> UpdateAsync(Guid id, UpdateBranchRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
