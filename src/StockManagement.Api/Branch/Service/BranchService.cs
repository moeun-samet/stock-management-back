using StockManagement.Api.Branch.Dto;
using StockManagement.Api.Branch.Mapper;
using StockManagement.Api.Branch.Repository;
using StockManagement.Api.Common;
using StockManagement.Api.Common.Exceptions;
using StockManagement.Api.Common.Pagination;

namespace StockManagement.Api.Branch.Service;

public class BranchService : IBranchService
{
    private readonly IBranchRepository _repository;

    public BranchService(IBranchRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<BranchDto>> GetPagedAsync(PaginationQuery query, bool? isActive, CancellationToken ct = default)
    {
        var result = await _repository.GetPagedAsync(query, isActive, ct);
        return PagedResult<BranchDto>.Create(
            result.Items.Select(b => b.ToDto()).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);
    }

    public async Task<IReadOnlyList<BranchDto>> GetActiveAsync(CancellationToken ct = default)
    {
        var items = await _repository.GetAllActiveAsync(ct);
        return items.Select(b => b.ToDto()).ToList();
    }

    public async Task<BranchDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var branch = await _repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Branch '{id}' not found.");
        return branch.ToDto();
    }

    public async Task<BranchDto> CreateAsync(CreateBranchRequest request, CancellationToken ct = default)
    {
        var existing = await _repository.GetByCodeAsync(request.Code, ct);
        if (existing is not null)
        {
            throw new ConflictException($"Branch with code '{request.Code.ToUpperInvariant()}' already exists.");
        }

        var entity = request.ToEntity();
        await _repository.AddAsync(entity, ct);
        await _repository.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task<BranchDto> UpdateAsync(Guid id, UpdateBranchRequest request, CancellationToken ct = default)
    {
        var branch = await _repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Branch '{id}' not found.");

        if (!string.IsNullOrWhiteSpace(request.Code))
        {
            var conflict = await _repository.GetByCodeAsync(request.Code, ct);
            if (conflict is not null && conflict.Id != id)
            {
                throw new ConflictException($"Branch with code '{request.Code.ToUpperInvariant()}' already exists.");
            }
        }

        branch.ApplyUpdate(request);
        await _repository.SaveChangesAsync(ct);
        return branch.ToDto();
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var branch = await _repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Branch '{id}' not found.");

        if (branch.IsMainBranch)
        {
            throw new BadRequestException("Cannot delete the main branch.");
        }

        branch.IsDeleted = true;
        branch.IsActive = false;
        branch.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync(ct);
    }
}
