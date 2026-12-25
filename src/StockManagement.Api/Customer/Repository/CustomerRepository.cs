using Microsoft.EntityFrameworkCore;
using StockManagement.Api.Common;
using StockManagement.Api.Common.Pagination;
using StockManagement.Api.Config;
using CustomerEntity = StockManagement.Api.Customer.Entity.Customer;

namespace StockManagement.Api.Customer.Repository;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _db;

    public CustomerRepository(AppDbContext db) => _db = db;

    public async Task<PagedResult<CustomerEntity>> GetPagedAsync(
        PaginationQuery query,
        bool? isActive,
        CancellationToken ct = default)
    {
        var q = _db.Customers.AsNoTracking().AsQueryable();

        if (isActive.HasValue)
        {
            q = q.Where(c => c.IsActive == isActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            q = q.Where(c =>
                c.Code.ToLower().Contains(term) ||
                c.Name.ToLower().Contains(term) ||
                (c.Phone != null && c.Phone.ToLower().Contains(term)));
        }

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderBy(c => c.Name)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return PagedResult<CustomerEntity>.Create(items, query.Page, query.PageSize, total);
    }

    public Task<CustomerEntity?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.Customers.FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<CustomerEntity?> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        var norm = code.Trim().ToUpperInvariant();
        return _db.Customers.FirstOrDefaultAsync(c => c.Code == norm, ct);
    }

    public async Task AddAsync(CustomerEntity customer, CancellationToken ct = default)
        => await _db.Customers.AddAsync(customer, ct);

    public Task SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}
