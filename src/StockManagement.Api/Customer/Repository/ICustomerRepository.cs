using StockManagement.Api.Common;
using StockManagement.Api.Common.Pagination;
using CustomerEntity = StockManagement.Api.Customer.Entity.Customer;

namespace StockManagement.Api.Customer.Repository;

public interface ICustomerRepository
{
    Task<PagedResult<CustomerEntity>> GetPagedAsync(PaginationQuery query, bool? isActive, CancellationToken ct = default);
    Task<CustomerEntity?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<CustomerEntity?> GetByCodeAsync(string code, CancellationToken ct = default);
    Task AddAsync(CustomerEntity customer, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
