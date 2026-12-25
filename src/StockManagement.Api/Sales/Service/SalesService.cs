using Microsoft.EntityFrameworkCore;
using StockManagement.Api.Closing.Service;
using StockManagement.Api.Common;
using StockManagement.Api.Common.Exceptions;
using StockManagement.Api.Config;
using StockManagement.Api.Inventory.Dto;
using StockManagement.Api.Inventory.Entity;
using StockManagement.Api.Inventory.Service;
using StockManagement.Api.Sales.Dto;
using StockManagement.Api.Sales.Entity;
using StockManagement.Api.Sales.Mapper;
using StockManagement.Api.Sales.Repository;

namespace StockManagement.Api.Sales.Service;

public class SalesService : ISalesService
{
    private readonly ISalesRepository _repository;
    private readonly IInventoryService _inventoryService;
    private readonly IClosingService _closingService;
    private readonly AppDbContext _db;

    public SalesService(
        ISalesRepository repository,
        IInventoryService inventoryService,
        IClosingService closingService,
        AppDbContext db)
    {
        _repository = repository;
        _inventoryService = inventoryService;
        _closingService = closingService;
        _db = db;
    }

    public async Task<PagedResult<StockIssueOrderDto>> GetIssuesPagedAsync(StockIssueQuery query, CancellationToken ct = default)
    {
        var result = await _repository.GetIssuesPagedAsync(query, ct);
        return PagedResult<StockIssueOrderDto>.Create(
            result.Items.Select(o => o.ToDto()).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);
    }

    public async Task<StockIssueOrderDto> GetIssueByIdAsync(Guid id, CancellationToken ct = default)
    {
        var order = await _repository.GetIssueByIdAsync(id, ct)
            ?? throw new NotFoundException($"Stock issue order '{id}' not found.");
        return order.ToDto();
    }

    public async Task<StockIssueOrderDto> CreateIssueAsync(CreateStockIssueRequest request, Guid? userId, CancellationToken ct = default)
    {
        if (!await _db.Branches.AnyAsync(b => b.Id == request.BranchId, ct))
            throw new NotFoundException($"Branch '{request.BranchId}' not found.");

        if (request.CustomerId.HasValue && !await _db.Customers.AnyAsync(c => c.Id == request.CustomerId.Value, ct))
            throw new NotFoundException($"Customer '{request.CustomerId.Value}' not found.");

        await _closingService.EnsurePeriodIsOpenAsync(request.BranchId, DateTime.UtcNow, ct);

        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            var order = new StockIssueOrder
            {
                IssueNumber = $"ISS-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
                CustomerId = request.CustomerId,
                BranchId = request.BranchId,
                Status = StockIssueStatus.Draft,
                IssueDate = DateTime.UtcNow,
                Notes = request.Notes?.Trim(),
                CreatedByUserId = userId
            };

            decimal totalAmount = 0;
            decimal totalCost = 0;
            foreach (var itemReq in request.Items)
            {
                var product = await _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == itemReq.ProductId, ct)
                    ?? throw new NotFoundException($"Product '{itemReq.ProductId}' not found.");

                var unitPrice = itemReq.UnitPrice > 0 ? itemReq.UnitPrice : product.SellingPrice;
                var lineTotal = itemReq.Quantity * unitPrice;
                var lineCost = itemReq.Quantity * product.CostPrice;
                totalAmount += lineTotal;
                totalCost += lineCost;

                order.Items.Add(new StockIssueItem
                {
                    ProductId = product.Id,
                    Quantity = itemReq.Quantity,
                    UnitCost = product.CostPrice,
                    UnitPrice = unitPrice,
                    LineTotal = lineTotal,
                    LineProfit = lineTotal - lineCost
                });
            }

            order.TotalAmount = totalAmount;
            order.TotalCost = totalCost;
            order.GrossProfit = totalAmount - totalCost;

            await _repository.AddIssueAsync(order, ct);
            await _repository.SaveChangesAsync(ct);

            if (request.CompleteImmediately)
            {
                foreach (var item in order.Items)
                {
                    await _inventoryService.RecordMovementAsync(new RecordStockMovementRequest
                    {
                        BranchId = order.BranchId,
                        ProductId = item.ProductId,
                        MovementType = StockMovementType.Out,
                        Quantity = item.Quantity,
                        UnitCost = item.UnitCost,
                        ReferenceNo = order.IssueNumber,
                        Notes = string.IsNullOrWhiteSpace(order.Notes)
                            ? $"Stock issue {order.IssueNumber}"
                            : $"{order.IssueNumber}: {order.Notes}"
                    }, userId, ct);
                }

                order.Status = StockIssueStatus.Completed;
                order.CompletedAt = DateTime.UtcNow;
                order.UpdatedAt = DateTime.UtcNow;
                await _repository.SaveChangesAsync(ct);
            }

            await tx.CommitAsync(ct);

            var saved = await _repository.GetIssueByIdAsync(order.Id, ct);
            return saved!.ToDto();
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }

    public async Task<StockIssueOrderDto> CompleteIssueAsync(Guid id, Guid? userId, CancellationToken ct = default)
    {
        var order = await _repository.GetIssueByIdAsync(id, ct)
            ?? throw new NotFoundException($"Stock issue order '{id}' not found.");

        if (order.Status != StockIssueStatus.Draft)
            throw new BadRequestException("Only draft stock issue orders can be completed.");

        await _closingService.EnsurePeriodIsOpenAsync(order.BranchId, DateTime.UtcNow, ct);

        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            foreach (var item in order.Items)
            {
                await _inventoryService.RecordMovementAsync(new RecordStockMovementRequest
                {
                    BranchId = order.BranchId,
                    ProductId = item.ProductId,
                    MovementType = StockMovementType.Out,
                    Quantity = item.Quantity,
                    UnitCost = item.UnitCost,
                    ReferenceNo = order.IssueNumber,
                    Notes = string.IsNullOrWhiteSpace(order.Notes)
                        ? $"Stock issue {order.IssueNumber}"
                        : $"{order.IssueNumber}: {order.Notes}"
                }, userId, ct);
            }

            order.Status = StockIssueStatus.Completed;
            order.CompletedAt = DateTime.UtcNow;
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

    public async Task<StockIssueOrderDto> VoidIssueAsync(Guid id, Guid? userId, CancellationToken ct = default)
    {
        var order = await _repository.GetIssueByIdAsync(id, ct)
            ?? throw new NotFoundException($"Stock issue order '{id}' not found.");

        if (order.Status == StockIssueStatus.Voided)
            throw new BadRequestException("Stock issue order is already voided.");

        await _closingService.EnsurePeriodIsOpenAsync(order.BranchId, DateTime.UtcNow, ct);

        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            if (order.Status == StockIssueStatus.Completed)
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
                        ReferenceNo = $"VOID-{order.IssueNumber}",
                        Notes = $"Reversal for voided issue {order.IssueNumber}"
                    }, userId, ct);
                }
            }

            order.Status = StockIssueStatus.Voided;
            order.VoidedAt = DateTime.UtcNow;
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
}
