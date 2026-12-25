using StockManagement.Api.Common;
using StockManagement.Api.Common.Pagination;
using StockManagement.Api.Purchasing.Dto;
using StockManagement.Api.Purchasing.Entity;

namespace StockManagement.Api.Purchasing.Repository;

public interface IPurchasingRepository
{
    Task<PagedResult<Supplier>> GetSuppliersPagedAsync(PaginationQuery query, bool? isActive, CancellationToken ct = default);
    Task<Supplier?> GetSupplierByIdAsync(Guid id, CancellationToken ct = default);
    Task<Supplier?> GetSupplierByCodeAsync(string code, CancellationToken ct = default);
    Task AddSupplierAsync(Supplier supplier, CancellationToken ct = default);

    Task<PagedResult<PurchaseOrder>> GetOrdersPagedAsync(PurchaseOrderQuery query, CancellationToken ct = default);
    Task<PurchaseOrder?> GetOrderByIdAsync(Guid id, CancellationToken ct = default);
    Task AddOrderAsync(PurchaseOrder order, CancellationToken ct = default);
    Task<bool> BranchExistsAsync(Guid branchId, CancellationToken ct = default);
    Task<bool> ProductExistsAsync(Guid productId, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
