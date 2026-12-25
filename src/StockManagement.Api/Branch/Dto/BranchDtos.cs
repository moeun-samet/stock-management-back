using System.ComponentModel.DataAnnotations;

namespace StockManagement.Api.Branch.Dto;

public record BranchDto(
    Guid Id,
    string Code,
    string Name,
    string? Address,
    string? Phone,
    string? Email,
    bool IsMainBranch,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt);

public class CreateBranchRequest
{
    [Required, MaxLength(30)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Address { get; set; }

    [MaxLength(40)]
    public string? Phone { get; set; }

    [EmailAddress, MaxLength(150)]
    public string? Email { get; set; }

    public bool IsMainBranch { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateBranchRequest
{
    [MaxLength(30)]
    public string? Code { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Address { get; set; }

    [MaxLength(40)]
    public string? Phone { get; set; }

    [EmailAddress, MaxLength(150)]
    public string? Email { get; set; }

    public bool IsMainBranch { get; set; }
    public bool IsActive { get; set; } = true;
}
