using Microsoft.EntityFrameworkCore;
using StockManagement.Api.Common;
using StockManagement.Api.Common.Pagination;
using StockManagement.Api.Config;
using StockManagement.Api.Iam.Entity;

namespace StockManagement.Api.Iam.Repository;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<AppUser>> GetPagedAsync(
        PaginationQuery query,
        Guid? branchId,
        CancellationToken ct = default)
    {
        var q = _db.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .Include(u => u.Branch)
            .Include(u => u.UserPermissions)
            .AsQueryable();

        if (branchId.HasValue)
        {
            q = q.Where(u => u.BranchId == branchId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            q = q.Where(u =>
                u.Username.ToLower().Contains(term) ||
                u.Email.ToLower().Contains(term) ||
                u.FullName.ToLower().Contains(term));
        }

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderBy(u => u.FullName)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return PagedResult<AppUser>.Create(items, query.Page, query.PageSize, total);
    }

    public Task<AppUser?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.Users
            .Include(u => u.Role)
            .Include(u => u.Branch)
            .Include(u => u.UserPermissions)
            .FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<AppUser?> GetByUsernameOrEmailAsync(string usernameOrEmail, CancellationToken ct = default)
    {
        var normalized = usernameOrEmail.Trim().ToLowerInvariant();
        return _db.Users
            .Include(u => u.Role)
            .Include(u => u.Branch)
            .Include(u => u.UserPermissions)
            .FirstOrDefaultAsync(u => u.Username.ToLower() == normalized || u.Email.ToLower() == normalized, ct);
    }

    public Task<bool> ExistsByUsernameOrEmailAsync(string username, string email, CancellationToken ct = default)
    {
        var uNorm = username.Trim().ToLowerInvariant();
        var eNorm = email.Trim().ToLowerInvariant();
        return _db.Users.IgnoreQueryFilters()
            .AnyAsync(u => u.Username.ToLower() == uNorm || u.Email.ToLower() == eNorm, ct);
    }

    public Task<Role?> GetRoleByNameAsync(string name, CancellationToken ct = default)
    {
        var normalized = name.Trim().ToLowerInvariant();
        return _db.Roles.FirstOrDefaultAsync(r => r.Name.ToLower() == normalized, ct);
    }

    public async Task<IReadOnlyList<Role>> GetRolesAsync(CancellationToken ct = default)
        => await _db.Roles.AsNoTracking().OrderBy(r => r.Name).ToListAsync(ct);

    public async Task AddUserAsync(AppUser user, CancellationToken ct = default)
        => await _db.Users.AddAsync(user, ct);

    public async Task AddRefreshTokenAsync(RefreshToken refreshToken, CancellationToken ct = default)
        => await _db.RefreshTokens.AddAsync(refreshToken, ct);

    public Task<RefreshToken?> GetRefreshTokenAsync(string token, CancellationToken ct = default)
        => _db.RefreshTokens
            .Include(rt => rt.User)
            .ThenInclude(u => u.Role)
            .Include(rt => rt.User)
            .ThenInclude(u => u.Branch)
            .Include(rt => rt.User)
            .ThenInclude(u => u.UserPermissions)
            .FirstOrDefaultAsync(rt => rt.Token == token, ct);

    public Task SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}
