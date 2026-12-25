using System.ComponentModel.DataAnnotations;

namespace StockManagement.Api.Customer.Dto;

public record CustomerDto(
    Guid Id,
    string Code,
    string Name,
    string? Phone,
    string? Email,
    string? Address,
    string? TaxCode,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt);

public class CreateCustomerRequest
{
    [Required, MaxLength(30)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(40)]
    public string? Phone { get; set; }

    [EmailAddress, MaxLength(150)]
    public string? Email { get; set; }

    [MaxLength(300)]
    public string? Address { get; set; }

    [MaxLength(60)]
    public string? TaxCode { get; set; }

    public bool IsActive { get; set; } = true;
}

public class UpdateCustomerRequest
{
    [MaxLength(30)]
    public string? Code { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(40)]
    public string? Phone { get; set; }

    [EmailAddress, MaxLength(150)]
    public string? Email { get; set; }

    [MaxLength(300)]
    public string? Address { get; set; }

    [MaxLength(60)]
    public string? TaxCode { get; set; }

    public bool IsActive { get; set; } = true;
}
