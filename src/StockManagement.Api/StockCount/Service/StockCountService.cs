using Microsoft.EntityFrameworkCore;
using StockManagement.Api.Closing.Service;
using StockManagement.Api.Common;
using StockManagement.Api.Common.Exceptions;
using StockManagement.Api.Config;
using StockManagement.Api.Inventory.Dto;
using StockManagement.Api.Inventory.Entity;
using StockManagement.Api.Inventory.Service;
using StockManagement.Api.StockCount.Dto;
using StockManagement.Api.StockCount.Entity;
using StockManagement.Api.StockCount.Mapper;

namespace StockManagement.Api.StockCount.Service;

public interface IStockCountService
{
    Task<PagedResult<StockCountSessionDto>> GetPagedAsync(StockCountQuery query, CancellationToken ct = default);
    Task<StockCountSessionDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<StockCountSessionDto> CreateAsync(CreateStockCountRequest request, Guid? userId, CancellationToken ct = default);
    Task<StockCountSessionDto> UpdateItemAsync(Guid sessionId, Guid itemId, UpdateStockCountItemRequest request, CancellationToken ct = default);
    Task<StockCountSessionDto> ApproveAsync(Guid sessionId, Guid? userId, CancellationToken ct = default);
    Task<StockCountSessionDto> CancelAsync(Guid sessionId, CancellationToken ct = default);
}

public class StockCountService : IStockCountService
{
    private readonly AppDbContext _db;
    private readonly IInventoryService _inventoryService;
    private readonly IClosingService _closingService;

    public StockCountService(AppDbContext db, IInventoryService inventoryService, IClosingService closingService)
    {
        _db = db;
        _inventoryService = inventoryService;
        _closingService = closingService;
    }

    public async Task<PagedResult<StockCountSessionDto>> GetPagedAsync(StockCountQuery query, CancellationToken ct = default)
    {
        var q = _db.StockCountSessions
            .AsNoTracking()
            .Include(s => s.Branch)
            .Include(s => s.Items)
            .ThenInclude(i => i.Product)
            .AsQueryable();

        if (query.BranchId.HasValue) q = q.Where(s => s.BranchId == query.BranchId.Value);
        if (query.Status.HasValue) q = q.Where(s => s.Status == query.Status.Value);

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(s => s.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return PagedResult<StockCountSessionDto>.Create(
            items.Select(s => s.ToDto()).ToList(),
            query.Page,
            query.PageSize,
            total);
    }

    public async Task<StockCountSessionDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var session = await _db.StockCountSessions
            .Include(s => s.Branch)
            .Include(s => s.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(s => s.Id == id, ct)
            ?? throw new NotFoundException($"Stock count session '{id}' not found.");
        return session.ToDto();
    }

    public async Task<StockCountSessionDto> CreateAsync(CreateStockCountRequest request, Guid? userId, CancellationToken ct = default)
    {
        if (!await _db.Branches.AnyAsync(b => b.Id == request.BranchId, ct))
            throw new NotFoundException($"Branch '{request.BranchId}' not found.");

        await _closingService.EnsurePeriodIsOpenAsync(request.BranchId, DateTime.UtcNow, ct);

        var balances = await _db.StockBalances
            .AsNoTracking()
            .Where(sb => sb.BranchId == request.BranchId)
            .ToListAsync(ct);

        var session = new StockCountSession
        {
            CountNumber = $"CNT-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..5].ToUpperInvariant()}",
            BranchId = request.BranchId,
            Status = StockCountStatus.Draft,
            CountDate = DateTime.UtcNow,
            Notes = request.Notes?.Trim(),
            CreatedByUserId = userId
        };

        foreach (var bal in balances)
        {
            session.Items.Add(new StockCountItem
            {
                ProductId = bal.ProductId,
                SystemQty = bal.QuantityOnHand,
                CountedQty = bal.QuantityOnHand,
                VarianceQty = 0
            });
        }

        await _db.StockCountSessions.AddAsync(session, ct);
        await _db.SaveChangesAsync(ct);
        return await GetByIdAsync(session.Id, ct);
    }

    public async Task<StockCountSessionDto> UpdateItemAsync(Guid sessionId, Guid itemId, UpdateStockCountItemRequest request, CancellationToken ct = default)
    {
        var session = await _db.StockCountSessions
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.Id == sessionId, ct)
            ?? throw new NotFoundException($"Stock count session '{sessionId}' not found.");

        if (session.Status != StockCountStatus.Draft)
            throw new BadRequestException("Only draft stock count sessions can be updated.");

        var item = session.Items.FirstOrDefault(i => i.Id == itemId)
            ?? throw new NotFoundException($"Stock count item '{itemId}' not found.");

        item.CountedQty = request.CountedQty;
        item.VarianceQty = item.CountedQty - item.SystemQty;
        item.Notes = request.Notes?.Trim();
        item.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        return await GetByIdAsync(sessionId, ct);
    }

    public async Task<StockCountSessionDto> ApproveAsync(Guid sessionId, Guid? userId, CancellationToken ct = default)
    {
        var session = await _db.StockCountSessions
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.Id == sessionId, ct)
            ?? throw new NotFoundException($"Stock count session '{sessionId}' not found.");

        if (session.Status != StockCountStatus.Draft)
            throw new BadRequestException("Only draft stock count sessions can be approved.");

        await _closingService.EnsurePeriodIsOpenAsync(session.BranchId, DateTime.UtcNow, ct);

        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            foreach (var item in session.Items.Where(i => i.VarianceQty != 0))
            {
                await _inventoryService.RecordMovementAsync(new RecordStockMovementRequest
                {
                    BranchId = session.BranchId,
                    ProductId = item.ProductId,
                    MovementType = StockMovementType.Adjust,
                    Quantity = item.CountedQty,
                    ReferenceNo = session.CountNumber,
                    Notes = string.IsNullOrWhiteSpace(item.Notes)
                        ? $"Physical stock count adjustment (Variance: {item.VarianceQty:+0.##;-0.##;0})"
                        : item.Notes
                }, userId, ct);
            }

            session.Status = StockCountStatus.Approved;
            session.ApprovedByUserId = userId;
            session.ApprovedAt = DateTime.UtcNow;
            session.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);

            await tx.CommitAsync(ct);
            return await GetByIdAsync(sessionId, ct);
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }

    public async Task<StockCountSessionDto> CancelAsync(Guid sessionId, CancellationToken ct = default)
    {
        var session = await _db.StockCountSessions.FirstOrDefaultAsync(s => s.Id == sessionId, ct)
            ?? throw new NotFoundException($"Stock count session '{sessionId}' not found.");

        if (session.Status != StockCountStatus.Draft)
            throw new BadRequestException("Only draft stock count sessions can be cancelled.");

        session.Status = StockCountStatus.Cancelled;
        session.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return await GetByIdAsync(sessionId, ct);
    }
}
