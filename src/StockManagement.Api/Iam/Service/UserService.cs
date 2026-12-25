using Microsoft.EntityFrameworkCore;
using StockManagement.Api.Common;
using StockManagement.Api.Common.Exceptions;
using StockManagement.Api.Common.Pagination;
using StockManagement.Api.Common.Storage;
using StockManagement.Api.Config;
using StockManagement.Api.Iam.Dto;
using StockManagement.Api.Iam.Entity;
using StockManagement.Api.Iam.Mapper;
using StockManagement.Api.Iam.Repository;

namespace StockManagement.Api.Iam.Service;

public interface IUserService
{
    Task<PagedResult<UserDto>> GetPagedAsync(PaginationQuery query, Guid? branchId, CancellationToken ct = default);
    Task<UserDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<RoleDto>> GetRolesAsync(CancellationToken ct = default);
    Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken ct = default);
    Task<UserDto> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken ct = default);
    Task<UserDto> UploadAvatarAsync(Guid id, IFormFile file, CancellationToken ct = default);
    Task<UserPermissionsDto> GetUserPermissionsAsync(Guid id, CancellationToken ct = default);
    Task<UserPermissionsDto> UpdateUserPermissionsAsync(Guid id, UpdateUserPermissionsRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public class UserService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly IImageStorageService _imageStorage;
    private readonly AppDbContext _db;

    public UserService(IUserRepository repository, IImageStorageService imageStorage, AppDbContext db)
    {
        _repository = repository;
        _imageStorage = imageStorage;
        _db = db;
    }

    public async Task<PagedResult<UserDto>> GetPagedAsync(PaginationQuery query, Guid? branchId, CancellationToken ct = default)
    {
        var result = await _repository.GetPagedAsync(query, branchId, ct);
        return PagedResult<UserDto>.Create(
            result.Items.Select(u => u.ToDto()).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);
    }

    public async Task<UserDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"User '{id}' not found.");
        return user.ToDto();
    }

    public async Task<IReadOnlyList<RoleDto>> GetRolesAsync(CancellationToken ct = default)
    {
        var roles = await _repository.GetRolesAsync(ct);
        return roles.Select(r => r.ToDto()).ToList();
    }

    public async Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken ct = default)
    {
        if (await _repository.ExistsByUsernameOrEmailAsync(request.Username, request.Email, ct))
        {
            throw new ConflictException("A user with this username or email already exists.");
        }

        var role = await _repository.GetRoleByNameAsync(request.RoleName, ct)
            ?? throw new BadRequestException($"Role '{request.RoleName}' does not exist.");

        var user = new AppUser
        {
            Username = request.Username.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FullName = request.FullName.Trim(),
            Phone = request.Phone?.Trim(),
            RoleId = role.Id,
            BranchId = request.BranchId,
            IsActive = true
        };

        await _repository.AddUserAsync(user, ct);
        await _repository.SaveChangesAsync(ct);

        var loaded = await _repository.GetByIdAsync(user.Id, ct) ?? user;
        return loaded.ToDto();
    }

    public async Task<UserDto> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken ct = default)
    {
        var user = await _repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"User '{id}' not found.");

        var role = await _repository.GetRoleByNameAsync(request.RoleName, ct)
            ?? throw new BadRequestException($"Role '{request.RoleName}' does not exist.");

        if (!string.IsNullOrWhiteSpace(request.Username))
        {
            var newUsername = request.Username.Trim();
            var uNorm = newUsername.ToLowerInvariant();
            if (await _db.Users.IgnoreQueryFilters().AnyAsync(u => u.Id != id && u.Username.ToLower() == uNorm, ct))
            {
                throw new ConflictException($"Username '{newUsername}' is already taken.");
            }
            user.Username = newUsername;
        }

        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            var newEmail = request.Email.Trim().ToLowerInvariant();
            if (await _db.Users.IgnoreQueryFilters().AnyAsync(u => u.Id != id && u.Email.ToLower() == newEmail, ct))
            {
                throw new ConflictException($"Email '{newEmail}' is already taken.");
            }
            user.Email = newEmail;
        }

        if (!string.IsNullOrWhiteSpace(request.NewPassword))
        {
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        }

        user.FullName = request.FullName.Trim();
        user.Phone = request.Phone?.Trim();
        user.RoleId = role.Id;
        user.BranchId = request.BranchId;
        user.IsActive = request.IsActive;
        user.UpdatedAt = DateTime.UtcNow;

        await _repository.SaveChangesAsync(ct);

        var loaded = await _repository.GetByIdAsync(id, ct) ?? user;
        return loaded.ToDto();
    }

    public async Task<UserDto> UploadAvatarAsync(Guid id, IFormFile file, CancellationToken ct = default)
    {
        var user = await _repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"User '{id}' not found.");

        var oldPublicId = user.AvatarPublicId;
        var upload = await _imageStorage.UploadImageAsync(file, "avatars", ct);

        user.AvatarUrl = upload.Url;
        user.AvatarPublicId = upload.PublicId;
        user.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync(ct);

        if (!string.IsNullOrWhiteSpace(oldPublicId))
        {
            await _imageStorage.DeleteImageAsync(oldPublicId, ct);
        }

        return user.ToDto();
    }

    public async Task<UserPermissionsDto> GetUserPermissionsAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"User '{id}' not found.");
        return new UserPermissionsDto(
            user.Id,
            user.Username,
            user.Role?.Name ?? string.Empty,
            user.HasCustomPermissions,
            user.ResolveEffectivePermissions());
    }

    public async Task<UserPermissionsDto> UpdateUserPermissionsAsync(Guid id, UpdateUserPermissionsRequest request, CancellationToken ct = default)
    {
        var user = await _repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"User '{id}' not found.");

        var existing = await _db.UserPermissions.IgnoreQueryFilters()
            .Where(up => up.UserId == id)
            .ToListAsync(ct);

        if (existing.Count > 0)
        {
            _db.UserPermissions.RemoveRange(existing);
        }

        if (request.UseRoleDefaults)
        {
            user.HasCustomPermissions = false;
        }
        else
        {
            var validKeys = AppPermissions.All.Select(p => p.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var distinctKeys = request.Permissions
                .Where(k => validKeys.Contains(k))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            user.HasCustomPermissions = true;
            foreach (var key in distinctKeys)
            {
                await _db.UserPermissions.AddAsync(new UserPermission
                {
                    UserId = id,
                    PermissionKey = key
                }, ct);
            }
        }

        user.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync(ct);

        var loaded = await _repository.GetByIdAsync(id, ct) ?? user;
        return new UserPermissionsDto(
            loaded.Id,
            loaded.Username,
            loaded.Role?.Name ?? string.Empty,
            loaded.HasCustomPermissions,
            loaded.ResolveEffectivePermissions());
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"User '{id}' not found.");

        user.IsDeleted = true;
        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync(ct);
    }
}
