using StockManagement.Api.Iam.Dto;
using StockManagement.Api.Iam.Entity;

namespace StockManagement.Api.Iam.Mapper;

public static class UserMapper
{
    public static RoleDto ToDto(this Role role)
        => new(role.Id, role.Name, role.Description);

    public static IReadOnlyList<string> ResolveEffectivePermissions(this AppUser user)
    {
        if (user.HasCustomPermissions)
        {
            return user.UserPermissions
                .Where(p => !p.IsDeleted)
                .Select(p => p.PermissionKey)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
        return AppPermissions.GetRoleDefaults(user.Role?.Name ?? "Staff");
    }

    public static UserDto ToDto(this AppUser user) => new(
        user.Id,
        user.Username,
        user.Email,
        user.FullName,
        user.Phone,
        user.AvatarUrl,
        user.IsActive,
        user.HasCustomPermissions,
        user.RoleId,
        user.Role?.Name ?? string.Empty,
        user.BranchId,
        user.Branch?.Name,
        user.CreatedAt,
        user.ResolveEffectivePermissions());
}
