using StockManagement.Api.Customer.Dto;
using CustomerEntity = StockManagement.Api.Customer.Entity.Customer;

namespace StockManagement.Api.Customer.Mapper;

public static class CustomerMapper
{
    public static CustomerDto ToDto(this CustomerEntity c) => new(
        c.Id,
        c.Code,
        c.Name,
        c.Phone,
        c.Email,
        c.Address,
        c.TaxCode,
        c.IsActive,
        c.CreatedAt,
        c.UpdatedAt);

    public static CustomerEntity ToEntity(this CreateCustomerRequest request) => new()
    {
        Code = request.Code.Trim().ToUpperInvariant(),
        Name = request.Name.Trim(),
        Phone = request.Phone?.Trim(),
        Email = request.Email?.Trim().ToLowerInvariant(),
        Address = request.Address?.Trim(),
        TaxCode = request.TaxCode?.Trim(),
        IsActive = request.IsActive
    };

    public static void ApplyUpdate(this CustomerEntity customer, UpdateCustomerRequest request)
    {
        if (!string.IsNullOrWhiteSpace(request.Code))
        {
            customer.Code = request.Code.Trim().ToUpperInvariant();
        }
        customer.Name = request.Name.Trim();
        customer.Phone = request.Phone?.Trim();
        customer.Email = request.Email?.Trim().ToLowerInvariant();
        customer.Address = request.Address?.Trim();
        customer.TaxCode = request.TaxCode?.Trim();
        customer.IsActive = request.IsActive;
        customer.UpdatedAt = DateTime.UtcNow;
    }
}
