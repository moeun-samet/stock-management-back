using System.ComponentModel.DataAnnotations;
using StockManagement.Api.Common.Pagination;
using StockManagement.Api.Purchasing.Entity;

namespace StockManagement.Api.Purchasing.Dto;

public class SupplierDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? ContactName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateSupplierRequest
{
    [Required, MaxLength(30)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? ContactName { get; set; }

    [MaxLength(30)]
    public string? Phone { get; set; }

    [EmailAddress, MaxLength(120)]
    public string? Email { get; set; }

    [MaxLength(300)]
    public string? Address { get; set; }
}

public class UpdateSupplierRequest
{
    [MaxLength(30)]
    public string? Code { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? ContactName { get; set; }

    [MaxLength(30)]
    public string? Phone { get; set; }

    [EmailAddress, MaxLength(120)]
    public string? Email { get; set; }

    [MaxLength(300)]
    public string? Address { get; set; }

    public bool IsActive { get; set; } = true;
}

public class PurchaseOrderItemDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductSku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal LineTotal { get; set; }
}

public class PurchaseOrderDto
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public Guid SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public PurchaseOrderStatus Status { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime? ReceivedDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public IReadOnlyList<PurchaseOrderItemDto> Items { get; set; } = Array.Empty<PurchaseOrderItemDto>();
    public DateTime CreatedAt { get; set; }
}

public class PurchaseOrderQuery : PaginationQuery
{
    public Guid? SupplierId { get; set; }
    public Guid? BranchId { get; set; }
    public PurchaseOrderStatus? Status { get; set; }
}

public class CreatePurchaseOrderItemRequest
{
    [Required]
    public Guid ProductId { get; set; }

    [Range(0.0001, double.MaxValue)]
    public decimal Quantity { get; set; }

    [Range(0, double.MaxValue)]
    public decimal UnitCost { get; set; }
}

public class CreatePurchaseOrderRequest
{
    [Required]
    public Guid SupplierId { get; set; }

    [Required]
    public Guid BranchId { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    [MinLength(1)]
    public List<CreatePurchaseOrderItemRequest> Items { get; set; } = new();
}
