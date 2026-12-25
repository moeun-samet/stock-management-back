using StockManagement.Api.Common;
using StockManagement.Api.Sales.Dto;

namespace StockManagement.Api.Sales.Service;

public interface ISalesService
{
    Task<PagedResult<StockIssueOrderDto>> GetIssuesPagedAsync(StockIssueQuery query, CancellationToken ct = default);
    Task<StockIssueOrderDto> GetIssueByIdAsync(Guid id, CancellationToken ct = default);
    Task<StockIssueOrderDto> CreateIssueAsync(CreateStockIssueRequest request, Guid? userId, CancellationToken ct = default);
    Task<StockIssueOrderDto> CompleteIssueAsync(Guid id, Guid? userId, CancellationToken ct = default);
    Task<StockIssueOrderDto> VoidIssueAsync(Guid id, Guid? userId, CancellationToken ct = default);
}
