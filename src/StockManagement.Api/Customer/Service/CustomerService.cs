using StockManagement.Api.Common;
using StockManagement.Api.Common.Exceptions;
using StockManagement.Api.Common.Pagination;
using StockManagement.Api.Customer.Dto;
using StockManagement.Api.Customer.Mapper;
using StockManagement.Api.Customer.Repository;

namespace StockManagement.Api.Customer.Service;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repository;

    public CustomerService(ICustomerRepository repository) => _repository = repository;

    public async Task<PagedResult<CustomerDto>> GetPagedAsync(PaginationQuery query, bool? isActive, CancellationToken ct = default)
    {
        var result = await _repository.GetPagedAsync(query, isActive, ct);
        return PagedResult<CustomerDto>.Create(
            result.Items.Select(c => c.ToDto()).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);
    }

    public async Task<CustomerDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var customer = await _repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Customer '{id}' not found.");
        return customer.ToDto();
    }

    public async Task<CustomerDto> CreateAsync(CreateCustomerRequest request, CancellationToken ct = default)
    {
        if (await _repository.GetByCodeAsync(request.Code, ct) is not null)
        {
            throw new ConflictException($"Customer with code '{request.Code.ToUpperInvariant()}' already exists.");
        }

        var entity = request.ToEntity();
        await _repository.AddAsync(entity, ct);
        await _repository.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task<CustomerDto> UpdateAsync(Guid id, UpdateCustomerRequest request, CancellationToken ct = default)
    {
        var customer = await _repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Customer '{id}' not found.");

        if (!string.IsNullOrWhiteSpace(request.Code))
        {
            var conflict = await _repository.GetByCodeAsync(request.Code, ct);
            if (conflict is not null && conflict.Id != id)
            {
                throw new ConflictException($"Customer with code '{request.Code.ToUpperInvariant()}' already exists.");
            }
        }

        customer.ApplyUpdate(request);
        await _repository.SaveChangesAsync(ct);
        return customer.ToDto();
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var customer = await _repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Customer '{id}' not found.");

        customer.IsDeleted = true;
        customer.IsActive = false;
        customer.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync(ct);
    }
}
