using StockManagement.Api.Common;
using StockManagement.Api.Common.Pagination;
using StockManagement.Api.Purchasing.Dto;

namespace StockManagement.Api.Purchasing.Service;

public interface IPurchasingService
{
    Task<PagedResult<SupplierDto>> GetSuppliersPagedAsync(PaginationQuery query, bool? isActive, CancellationToken ct = default);
    Task<SupplierDto> GetSupplierByIdAsync(Guid id, CancellationToken ct = default);
    Task<SupplierDto> CreateSupplierAsync(CreateSupplierRequest request, CancellationToken ct = default);
    Task<SupplierDto> UpdateSupplierAsync(Guid id, UpdateSupplierRequest request, CancellationToken ct = default);
    Task DeleteSupplierAsync(Guid id, CancellationToken ct = default);

    Task<PagedResult<PurchaseOrderDto>> GetOrdersPagedAsync(PurchaseOrderQuery query, CancellationToken ct = default);
    Task<PurchaseOrderDto> GetOrderByIdAsync(Guid id, CancellationToken ct = default);
    Task<PurchaseOrderDto> CreateOrderAsync(CreatePurchaseOrderRequest request, Guid? userId, CancellationToken ct = default);
    Task<PurchaseOrderDto> MarkOrderedAsync(Guid id, CancellationToken ct = default);
    Task<PurchaseOrderDto> ReceiveOrderAsync(Guid id, Guid? userId, CancellationToken ct = default);
    Task<PurchaseOrderDto> CancelOrderAsync(Guid id, CancellationToken ct = default);
}
