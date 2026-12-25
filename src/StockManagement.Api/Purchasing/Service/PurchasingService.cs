using StockManagement.Api.Common;
using StockManagement.Api.Common.Exceptions;
using StockManagement.Api.Common.Pagination;
using StockManagement.Api.Config;
using StockManagement.Api.Inventory.Dto;
using StockManagement.Api.Inventory.Entity;
using StockManagement.Api.Inventory.Service;
using StockManagement.Api.Purchasing.Dto;
using StockManagement.Api.Purchasing.Entity;
using StockManagement.Api.Purchasing.Mapper;
using StockManagement.Api.Purchasing.Repository;

namespace StockManagement.Api.Purchasing.Service;

public class PurchasingService : IPurchasingService
{
    private readonly IPurchasingRepository _repository;
    private readonly IInventoryService _inventoryService;
    private readonly AppDbContext _db;

    public PurchasingService(IPurchasingRepository repository, IInventoryService inventoryService, AppDbContext db)
    {
        _repository = repository;
        _inventoryService = inventoryService;
        _db = db;
    }

    public async Task<PagedResult<SupplierDto>> GetSuppliersPagedAsync(PaginationQuery query, bool? isActive, CancellationToken ct = default)
    {
        var result = await _repository.GetSuppliersPagedAsync(query, isActive, ct);
        return PagedResult<SupplierDto>.Create(
            result.Items.Select(s => s.ToDto()).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);
    }

    public async Task<SupplierDto> GetSupplierByIdAsync(Guid id, CancellationToken ct = default)
    {
        var supplier = await _repository.GetSupplierByIdAsync(id, ct)
            ?? throw new NotFoundException($"Supplier '{id}' not found.");
        return supplier.ToDto();
    }

    public async Task<SupplierDto> CreateSupplierAsync(CreateSupplierRequest request, CancellationToken ct = default)
    {
        var existing = await _repository.GetSupplierByCodeAsync(request.Code, ct);
        if (existing is not null)
            throw new ConflictException($"Supplier with code '{request.Code.ToUpperInvariant()}' already exists.");

        var entity = request.ToEntity();
        await _repository.AddSupplierAsync(entity, ct);
        await _repository.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task<SupplierDto> UpdateSupplierAsync(Guid id, UpdateSupplierRequest request, CancellationToken ct = default)
    {
        var supplier = await _repository.GetSupplierByIdAsync(id, ct)
            ?? throw new NotFoundException($"Supplier '{id}' not found.");

        if (!string.IsNullOrWhiteSpace(request.Code))
        {
            var conflict = await _repository.GetSupplierByCodeAsync(request.Code, ct);
            if (conflict is not null && conflict.Id != id)
            {
                throw new ConflictException($"Supplier with code '{request.Code.ToUpperInvariant()}' already exists.");
            }
        }

        supplier.ApplyUpdate(request);
        await _repository.SaveChangesAsync(ct);
        return supplier.ToDto();
    }

    public async Task DeleteSupplierAsync(Guid id, CancellationToken ct = default)
    {
        var supplier = await _repository.GetSupplierByIdAsync(id, ct)
            ?? throw new NotFoundException($"Supplier '{id}' not found.");

        supplier.IsDeleted = true;
        supplier.IsActive = false;
        supplier.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync(ct);
    }

    public async Task<PagedResult<PurchaseOrderDto>> GetOrdersPagedAsync(PurchaseOrderQuery query, CancellationToken ct = default)
    {
        var result = await _repository.GetOrdersPagedAsync(query, ct);
        return PagedResult<PurchaseOrderDto>.Create(
            result.Items.Select(o => o.ToDto()).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);
    }

    public async Task<PurchaseOrderDto> GetOrderByIdAsync(Guid id, CancellationToken ct = default)
    {
        var order = await _repository.GetOrderByIdAsync(id, ct)
            ?? throw new NotFoundException($"Purchase order '{id}' not found.");
        return order.ToDto();
    }

    public async Task<PurchaseOrderDto> CreateOrderAsync(CreatePurchaseOrderRequest request, Guid? userId, CancellationToken ct = default)
    {
        var supplier = await _repository.GetSupplierByIdAsync(request.SupplierId, ct)
            ?? throw new NotFoundException($"Supplier '{request.SupplierId}' not found.");

        if (!await _repository.BranchExistsAsync(request.BranchId, ct))
            throw new NotFoundException($"Branch '{request.BranchId}' not found.");

        var order = new PurchaseOrder
        {
            OrderNumber = $"PO-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            SupplierId = supplier.Id,
            BranchId = request.BranchId,
            Status = PurchaseOrderStatus.Draft,
            OrderDate = DateTime.UtcNow,
            Notes = request.Notes?.Trim(),
            CreatedByUserId = userId
        };

        decimal total = 0;
        foreach (var itemReq in request.Items)
        {
            if (!await _repository.ProductExistsAsync(itemReq.ProductId, ct))
                throw new NotFoundException($"Product '{itemReq.ProductId}' not found.");

            var lineTotal = itemReq.Quantity * itemReq.UnitCost;
            total += lineTotal;

            order.Items.Add(new PurchaseOrderItem
            {
                ProductId = itemReq.ProductId,
                Quantity = itemReq.Quantity,
                UnitCost = itemReq.UnitCost,
                LineTotal = lineTotal
            });
        }

        order.TotalAmount = total;
        await _repository.AddOrderAsync(order, ct);
        await _repository.SaveChangesAsync(ct);

        var created = await _repository.GetOrderByIdAsync(order.Id, ct);
        return created!.ToDto();
    }

    public async Task<PurchaseOrderDto> MarkOrderedAsync(Guid id, CancellationToken ct = default)
    {
        var order = await _repository.GetOrderByIdAsync(id, ct)
            ?? throw new NotFoundException($"Purchase order '{id}' not found.");

        if (order.Status != PurchaseOrderStatus.Draft)
            throw new BadRequestException("Only draft purchase orders can be marked as ordered.");

        order.Status = PurchaseOrderStatus.Ordered;
        order.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync(ct);
        return order.ToDto();
    }

    public async Task<PurchaseOrderDto> ReceiveOrderAsync(Guid id, Guid? userId, CancellationToken ct = default)
    {
        var order = await _repository.GetOrderByIdAsync(id, ct)
            ?? throw new NotFoundException($"Purchase order '{id}' not found.");

        if (order.Status == PurchaseOrderStatus.Received)
            throw new BadRequestException("Purchase order has already been received.");

        if (order.Status == PurchaseOrderStatus.Cancelled)
            throw new BadRequestException("Cannot receive a cancelled purchase order.");

        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            foreach (var item in order.Items)
            {
                await _inventoryService.RecordMovementAsync(new RecordStockMovementRequest
                {
                    BranchId = order.BranchId,
                    ProductId = item.ProductId,
                    MovementType = StockMovementType.In,
                    Quantity = item.Quantity,
                    UnitCost = item.UnitCost,
                    ReferenceNo = order.OrderNumber,
                    Notes = $"Received from purchase order {order.OrderNumber}"
                }, userId, ct);
            }

            order.Status = PurchaseOrderStatus.Received;
            order.ReceivedDate = DateTime.UtcNow;
            order.UpdatedAt = DateTime.UtcNow;
            await _repository.SaveChangesAsync(ct);

            await tx.CommitAsync(ct);
            return order.ToDto();
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }

    public async Task<PurchaseOrderDto> CancelOrderAsync(Guid id, CancellationToken ct = default)
    {
        var order = await _repository.GetOrderByIdAsync(id, ct)
            ?? throw new NotFoundException($"Purchase order '{id}' not found.");

        if (order.Status == PurchaseOrderStatus.Received)
            throw new BadRequestException("Cannot cancel a purchase order that has already been received.");

        order.Status = PurchaseOrderStatus.Cancelled;
        order.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync(ct);
        return order.ToDto();
    }
}
