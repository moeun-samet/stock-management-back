using StockManagement.Api.Common;

namespace StockManagement.Api.Branch.Entity;

public class Branch : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsMainBranch { get; set; }
    public bool IsActive { get; set; } = true;
}
