using System.ComponentModel.DataAnnotations;
using StockManagement.Api.Common.Pagination;
using StockManagement.Api.Sales.Entity;

namespace StockManagement.Api.Sales.Dto;

public class StockIssueItemDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductSku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
    public decimal LineProfit { get; set; }
}

public class StockIssueOrderDto
{
    public Guid Id { get; set; }
    public string IssueNumber { get; set; } = string.Empty;
    public Guid? CustomerId { get; set; }
    public string CustomerName { get; set; } = "Walk-in Customer";
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public StockIssueStatus Status { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? VoidedAt { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal TotalCost { get; set; }
    public decimal GrossProfit { get; set; }
    public string? Notes { get; set; }
    public IReadOnlyList<StockIssueItemDto> Items { get; set; } = Array.Empty<StockIssueItemDto>();
    public DateTime CreatedAt { get; set; }
}

public class StockIssueQuery : PaginationQuery
{
    public Guid? BranchId { get; set; }
    public Guid? CustomerId { get; set; }
    public StockIssueStatus? Status { get; set; }
}

public class CreateStockIssueItemRequest
{
    [Required]
    public Guid ProductId { get; set; }

    [Range(0.0001, double.MaxValue)]
    public decimal Quantity { get; set; }

    [Range(0, double.MaxValue)]
    public decimal UnitPrice { get; set; }
}

public class CreateStockIssueRequest
{
    public Guid? CustomerId { get; set; }

    [Required]
    public Guid BranchId { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public bool CompleteImmediately { get; set; }

    [MinLength(1)]
    public List<CreateStockIssueItemRequest> Items { get; set; } = new();
}
