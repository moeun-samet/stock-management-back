using StockManagement.Api.Common;
using StockManagement.Api.Common.Pagination;
using StockManagement.Api.Customer.Dto;

namespace StockManagement.Api.Customer.Service;

public interface ICustomerService
{
    Task<PagedResult<CustomerDto>> GetPagedAsync(PaginationQuery query, bool? isActive, CancellationToken ct = default);
    Task<CustomerDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<CustomerDto> CreateAsync(CreateCustomerRequest request, CancellationToken ct = default);
    Task<CustomerDto> UpdateAsync(Guid id, UpdateCustomerRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
