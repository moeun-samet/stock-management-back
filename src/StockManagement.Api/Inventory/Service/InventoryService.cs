using Microsoft.EntityFrameworkCore;
using StockManagement.Api.Closing.Service;
using StockManagement.Api.Common;
using StockManagement.Api.Common.Exceptions;
using StockManagement.Api.Config;
using StockManagement.Api.Inventory.Dto;
using StockManagement.Api.Inventory.Entity;
using StockManagement.Api.Inventory.Mapper;
using StockManagement.Api.Inventory.Repository;
using StockManagement.Api.Notifications.Service;

namespace StockManagement.Api.Inventory.Service;

public class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _repository;
    private readonly INotificationService _notifications;
    private readonly IClosingService _closingService;
    private readonly AppDbContext _db;

    public InventoryService(
        IInventoryRepository repository,
        INotificationService notifications,
        IClosingService closingService,
        AppDbContext db)
    {
        _repository = repository;
        _notifications = notifications;
        _closingService = closingService;
        _db = db;
    }

    public async Task<PagedResult<StockBalanceDto>> GetBalancesPagedAsync(StockBalanceQuery query, CancellationToken ct = default)
    {
        var result = await _repository.GetBalancesPagedAsync(query, ct);
        return PagedResult<StockBalanceDto>.Create(
            result.Items.Select(x => x.ToDto()).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);
    }

    public async Task<StockBalanceDto> GetBalanceAsync(Guid branchId, Guid productId, CancellationToken ct = default)
    {
        var balance = await _repository.GetBalanceAsync(branchId, productId, ct)
            ?? throw new NotFoundException($"Stock balance not found for branch '{branchId}' and product '{productId}'.");
        return balance.ToDto();
    }

    public async Task<StockBalanceDto> UpdateReorderLevelAsync(Guid id, UpdateReorderLevelRequest request, CancellationToken ct = default)
    {
        var balance = await _repository.GetBalanceByIdAsync(id, ct)
            ?? throw new NotFoundException($"Stock balance '{id}' not found.");

        balance.ReorderLevel = request.ReorderLevel;
        balance.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync(ct);
        return balance.ToDto();
    }

    public async Task<PagedResult<StockMovementDto>> GetMovementsPagedAsync(StockMovementQuery query, CancellationToken ct = default)
    {
        var result = await _repository.GetMovementsPagedAsync(query, ct);
        var userIds = result.Items
            .Where(x => x.CreatedByUserId.HasValue)
            .Select(x => x.CreatedByUserId!.Value)
            .Distinct()
            .ToList();

        var userNames = userIds.Count > 0
            ? await _db.Users.AsNoTracking()
                .Where(u => userIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.FullName, ct)
            : new Dictionary<Guid, string>();

        var dtos = result.Items.Select(x =>
        {
            var dto = x.ToDto();
            if (x.CreatedByUserId.HasValue && userNames.TryGetValue(x.CreatedByUserId.Value, out var name))
            {
                dto.CreatedByName = name;
            }
            return dto;
        }).ToList();

        return PagedResult<StockMovementDto>.Create(
            dtos,
            result.Page,
            result.PageSize,
            result.TotalCount);
    }

    public async Task<StockMovementDto> RecordMovementAsync(RecordStockMovementRequest request, Guid? userId, CancellationToken ct = default)
    {
        if (request.MovementType is StockMovementType.TransferIn or StockMovementType.TransferOut)
        {
            throw new BadRequestException("Use the transfer endpoint for branch-to-branch stock transfers.");
        }

        if (!await _repository.BranchExistsAsync(request.BranchId, ct))
            throw new NotFoundException($"Branch '{request.BranchId}' not found.");

        await _closingService.EnsurePeriodIsOpenAsync(request.BranchId, DateTime.UtcNow, ct);

        if (!await _repository.ProductExistsAsync(request.ProductId, ct))
            throw new NotFoundException($"Product '{request.ProductId}' not found.");

        var balance = await _repository.GetBalanceAsync(request.BranchId, request.ProductId, ct);
        if (balance is null)
        {
            balance = new StockBalance
            {
                BranchId = request.BranchId,
                ProductId = request.ProductId,
                QuantityOnHand = 0,
                ReorderLevel = 10
            };
            await _repository.AddBalanceAsync(balance, ct);
        }

        var before = balance.QuantityOnHand;
        var after = request.MovementType switch
        {
            StockMovementType.In => before + request.Quantity,
            StockMovementType.Out => before - request.Quantity,
            StockMovementType.Adjust => request.Quantity,
            _ => throw new BadRequestException("Unsupported movement type.")
        };

        if (after < 0)
            throw new BadRequestException($"Insufficient stock. Available: {before}, requested: {request.Quantity}.");

        balance.QuantityOnHand = after;
        balance.UpdatedAt = DateTime.UtcNow;

        var movement = new StockMovement
        {
            BranchId = request.BranchId,
            ProductId = request.ProductId,
            MovementType = request.MovementType,
            Quantity = request.Quantity,
            QuantityBefore = before,
            QuantityAfter = after,
            UnitCost = request.UnitCost,
            ReferenceNo = request.ReferenceNo?.Trim(),
            Notes = request.Notes?.Trim(),
            CreatedByUserId = userId
        };

        await _repository.AddMovementAsync(movement, ct);
        await _repository.SaveChangesAsync(ct);

        if (balance.QuantityOnHand <= balance.ReorderLevel)
        {
            await _notifications.CreateLowStockAlertAsync(
                balance.BranchId,
                balance.ProductId,
                balance.QuantityOnHand,
                balance.ReorderLevel,
                ct);
        }

        var refreshed = await _repository.GetMovementsPagedAsync(new StockMovementQuery
        {
            BranchId = request.BranchId,
            ProductId = request.ProductId,
            Page = 1,
            PageSize = 1
        }, ct);

        return refreshed.Items.FirstOrDefault()?.ToDto() ?? movement.ToDto();
    }

    public async Task<IReadOnlyList<StockMovementDto>> TransferStockAsync(TransferStockRequest request, Guid? userId, CancellationToken ct = default)
    {
        if (request.FromBranchId == request.ToBranchId)
            throw new BadRequestException("Source and destination branches must be different.");

        if (!await _repository.BranchExistsAsync(request.FromBranchId, ct))
            throw new NotFoundException($"Source branch '{request.FromBranchId}' not found.");

        if (!await _repository.BranchExistsAsync(request.ToBranchId, ct))
            throw new NotFoundException($"Destination branch '{request.ToBranchId}' not found.");

        await _closingService.EnsurePeriodIsOpenAsync(request.FromBranchId, DateTime.UtcNow, ct);
        await _closingService.EnsurePeriodIsOpenAsync(request.ToBranchId, DateTime.UtcNow, ct);

        if (!await _repository.ProductExistsAsync(request.ProductId, ct))
            throw new NotFoundException($"Product '{request.ProductId}' not found.");

        var fromBalance = await _repository.GetBalanceAsync(request.FromBranchId, request.ProductId, ct)
            ?? throw new BadRequestException("No stock available in source branch.");

        if (fromBalance.QuantityOnHand < request.Quantity)
            throw new BadRequestException($"Insufficient stock in source branch. Available: {fromBalance.QuantityOnHand}.");

        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            var toBalance = await _repository.GetBalanceAsync(request.ToBranchId, request.ProductId, ct);
            if (toBalance is null)
            {
                toBalance = new StockBalance
                {
                    BranchId = request.ToBranchId,
                    ProductId = request.ProductId,
                    QuantityOnHand = 0,
                    ReorderLevel = 10
                };
                await _repository.AddBalanceAsync(toBalance, ct);
            }

            var fromBefore = fromBalance.QuantityOnHand;
            var fromAfter = fromBefore - request.Quantity;
            fromBalance.QuantityOnHand = fromAfter;
            fromBalance.UpdatedAt = DateTime.UtcNow;

            var toBefore = toBalance.QuantityOnHand;
            var toAfter = toBefore + request.Quantity;
            toBalance.QuantityOnHand = toAfter;
            toBalance.UpdatedAt = DateTime.UtcNow;

            var refNo = string.IsNullOrWhiteSpace(request.ReferenceNo)
                ? $"TRF-{DateTime.UtcNow:yyyyMMddHHmmss}"
                : request.ReferenceNo.Trim();

            var outMovement = new StockMovement
            {
                BranchId = request.FromBranchId,
                ProductId = request.ProductId,
                MovementType = StockMovementType.TransferOut,
                Quantity = request.Quantity,
                QuantityBefore = fromBefore,
                QuantityAfter = fromAfter,
                ReferenceNo = refNo,
                Notes = request.Notes?.Trim(),
                CreatedByUserId = userId
            };

            var inMovement = new StockMovement
            {
                BranchId = request.ToBranchId,
                ProductId = request.ProductId,
                MovementType = StockMovementType.TransferIn,
                Quantity = request.Quantity,
                QuantityBefore = toBefore,
                QuantityAfter = toAfter,
                ReferenceNo = refNo,
                Notes = request.Notes?.Trim(),
                CreatedByUserId = userId
            };

            await _repository.AddMovementAsync(outMovement, ct);
            await _repository.AddMovementAsync(inMovement, ct);
            await _repository.SaveChangesAsync(ct);

            if (fromBalance.QuantityOnHand <= fromBalance.ReorderLevel)
            {
                await _notifications.CreateLowStockAlertAsync(
                    fromBalance.BranchId,
                    fromBalance.ProductId,
                    fromBalance.QuantityOnHand,
                    fromBalance.ReorderLevel,
                    ct);
            }

            await tx.CommitAsync(ct);
            return new[] { outMovement.ToDto(), inMovement.ToDto() };
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }
}
