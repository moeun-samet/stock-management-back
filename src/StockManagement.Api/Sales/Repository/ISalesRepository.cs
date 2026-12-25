using StockManagement.Api.Common;
using StockManagement.Api.Sales.Dto;
using StockManagement.Api.Sales.Entity;

namespace StockManagement.Api.Sales.Repository;

public interface ISalesRepository
{
    Task<PagedResult<StockIssueOrder>> GetIssuesPagedAsync(StockIssueQuery query, CancellationToken ct = default);
    Task<StockIssueOrder?> GetIssueByIdAsync(Guid id, CancellationToken ct = default);
    Task AddIssueAsync(StockIssueOrder order, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
