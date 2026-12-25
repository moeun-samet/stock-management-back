using StockManagement.Api.Common.Exceptions;
using StockManagement.Api.Iam.Dto;
using StockManagement.Api.Iam.Entity;
using StockManagement.Api.Iam.Mapper;
using StockManagement.Api.Iam.Repository;

namespace StockManagement.Api.Iam.Service;

public interface IAuthService
{
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken ct = default);
    Task LogoutAsync(RefreshTokenRequest request, CancellationToken ct = default);
    Task<UserDto> GetCurrentUserAsync(Guid userId, CancellationToken ct = default);
    Task ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken ct = default);
}

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(IUserRepository userRepository, IJwtTokenService jwtTokenService)
    {
        _userRepository = userRepository;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByUsernameOrEmailAsync(request.UsernameOrEmail, ct)
            ?? throw new UnauthorizedException("Invalid username/email or password.");

        if (!user.IsActive)
        {
            throw new ForbiddenException("Your account is deactivated. Please contact an administrator.");
        }

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid username/email or password.");
        }

        return await IssueTokensAsync(user, ct);
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        if (await _userRepository.ExistsByUsernameOrEmailAsync(request.Username, request.Email, ct))
        {
            throw new ConflictException("A user with this username or email already exists.");
        }

        var staffRole = await _userRepository.GetRoleByNameAsync("Staff", ct)
            ?? throw new AppException("Default role 'Staff' is not configured.");

        var user = new AppUser
        {
            Username = request.Username.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FullName = request.FullName.Trim(),
            Phone = request.Phone?.Trim(),
            RoleId = staffRole.Id,
            Role = staffRole,
            BranchId = request.BranchId,
            IsActive = true
        };

        await _userRepository.AddUserAsync(user, ct);
        await _userRepository.SaveChangesAsync(ct);

        var loaded = await _userRepository.GetByIdAsync(user.Id, ct) ?? user;
        return await IssueTokensAsync(loaded, ct);
    }

    public async Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken ct = default)
    {
        var stored = await _userRepository.GetRefreshTokenAsync(request.RefreshToken, ct)
            ?? throw new UnauthorizedException("Invalid refresh token.");

        if (!stored.IsActive || !stored.User.IsActive)
        {
            throw new UnauthorizedException("Refresh token is expired or revoked.");
        }

        stored.RevokedAt = DateTime.UtcNow;
        stored.UpdatedAt = DateTime.UtcNow;

        return await IssueTokensAsync(stored.User, ct);
    }

    public async Task LogoutAsync(RefreshTokenRequest request, CancellationToken ct = default)
    {
        var stored = await _userRepository.GetRefreshTokenAsync(request.RefreshToken, ct);
        if (stored is null || stored.IsRevoked)
        {
            return;
        }

        stored.RevokedAt = DateTime.UtcNow;
        stored.UpdatedAt = DateTime.UtcNow;
        await _userRepository.SaveChangesAsync(ct);
    }

    public async Task<UserDto> GetCurrentUserAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, ct)
            ?? throw new NotFoundException("User not found.");
        return user.ToDto();
    }

    public async Task ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, ct)
            ?? throw new NotFoundException("User not found.");

        if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
        {
            throw new BadRequestException("Current password is incorrect.");
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;
        await _userRepository.SaveChangesAsync(ct);
    }

    private async Task<AuthResponse> IssueTokensAsync(AppUser user, CancellationToken ct)
    {
        var (accessToken, expiresAt) = _jwtTokenService.GenerateAccessToken(user);
        var refreshToken = _jwtTokenService.GenerateRefreshToken(user.Id);

        await _userRepository.AddRefreshTokenAsync(refreshToken, ct);
        await _userRepository.SaveChangesAsync(ct);

        return new AuthResponse(accessToken, refreshToken.Token, expiresAt, user.ToDto());
    }
}
