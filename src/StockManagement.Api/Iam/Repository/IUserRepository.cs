using StockManagement.Api.Common;
using StockManagement.Api.Common.Pagination;
using StockManagement.Api.Iam.Entity;

namespace StockManagement.Api.Iam.Repository;

public interface IUserRepository
{
    Task<PagedResult<AppUser>> GetPagedAsync(PaginationQuery query, Guid? branchId, CancellationToken ct = default);
    Task<AppUser?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<AppUser?> GetByUsernameOrEmailAsync(string usernameOrEmail, CancellationToken ct = default);
    Task<bool> ExistsByUsernameOrEmailAsync(string username, string email, CancellationToken ct = default);
    Task<Role?> GetRoleByNameAsync(string name, CancellationToken ct = default);
    Task<IReadOnlyList<Role>> GetRolesAsync(CancellationToken ct = default);
    Task AddUserAsync(AppUser user, CancellationToken ct = default);
    Task AddRefreshTokenAsync(RefreshToken refreshToken, CancellationToken ct = default);
    Task<RefreshToken?> GetRefreshTokenAsync(string token, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
