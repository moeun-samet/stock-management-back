using StockManagement.Api.Branch.Dto;
using BranchEntity = StockManagement.Api.Branch.Entity.Branch;

namespace StockManagement.Api.Branch.Mapper;

public static class BranchMapper
{
    public static BranchDto ToDto(this BranchEntity branch) => new(
        branch.Id,
        branch.Code,
        branch.Name,
        branch.Address,
        branch.Phone,
        branch.Email,
        branch.IsMainBranch,
        branch.IsActive,
        branch.CreatedAt,
        branch.UpdatedAt);

    public static BranchEntity ToEntity(this CreateBranchRequest request) => new()
    {
        Code = request.Code.Trim().ToUpperInvariant(),
        Name = request.Name.Trim(),
        Address = request.Address?.Trim(),
        Phone = request.Phone?.Trim(),
        Email = request.Email?.Trim().ToLowerInvariant(),
        IsMainBranch = request.IsMainBranch,
        IsActive = request.IsActive
    };

    public static void ApplyUpdate(this BranchEntity branch, UpdateBranchRequest request)
    {
        if (!string.IsNullOrWhiteSpace(request.Code))
        {
            branch.Code = request.Code.Trim().ToUpperInvariant();
        }
        branch.Name = request.Name.Trim();
        branch.Address = request.Address?.Trim();
        branch.Phone = request.Phone?.Trim();
        branch.Email = request.Email?.Trim().ToLowerInvariant();
        branch.IsMainBranch = request.IsMainBranch;
        branch.IsActive = request.IsActive;
        branch.UpdatedAt = DateTime.UtcNow;
    }
}
