using System.ComponentModel.DataAnnotations;

namespace StockManagement.Api.Iam.Dto;

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAt,
    UserDto User);

public record RoleDto(Guid Id, string Name, string? Description);

public record UserDto(
    Guid Id,
    string Username,
    string Email,
    string FullName,
    string? Phone,
    string? AvatarUrl,
    bool IsActive,
    bool HasCustomPermissions,
    Guid RoleId,
    string RoleName,
    Guid? BranchId,
    string? BranchName,
    DateTime CreatedAt,
    IReadOnlyList<string> Permissions);

public record UserPermissionsDto(
    Guid UserId,
    string Username,
    string RoleName,
    bool HasCustomPermissions,
    IReadOnlyList<string> Permissions);

public class UpdateUserPermissionsRequest
{
    public bool UseRoleDefaults { get; set; }
    public List<string> Permissions { get; set; } = new();
}

public class LoginRequest
{
    [Required]
    public string UsernameOrEmail { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class RegisterRequest
{
    [Required, MinLength(3), MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6), MaxLength(100)]
    public string Password { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(40)]
    public string? Phone { get; set; }

    public Guid? BranchId { get; set; }
}

public class RefreshTokenRequest
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}

public class CreateUserRequest
{
    [Required, MinLength(3), MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6), MaxLength(100)]
    public string Password { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(40)]
    public string? Phone { get; set; }

    [Required]
    public string RoleName { get; set; } = "Staff";

    public Guid? BranchId { get; set; }
}

public class UpdateUserRequest
{
    [MinLength(3), MaxLength(50)]
    public string? Username { get; set; }

    [EmailAddress, MaxLength(150)]
    public string? Email { get; set; }

    [MinLength(6), MaxLength(100)]
    public string? NewPassword { get; set; }

    [Required, MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(40)]
    public string? Phone { get; set; }

    [Required]
    public string RoleName { get; set; } = "Staff";

    public Guid? BranchId { get; set; }
    public bool IsActive { get; set; } = true;
}

public class ChangePasswordRequest
{
    [Required]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required, MinLength(6), MaxLength(100)]
    public string NewPassword { get; set; } = string.Empty;
}
