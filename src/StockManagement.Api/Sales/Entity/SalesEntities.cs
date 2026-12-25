using StockManagement.Api.Common;
using BranchEntity = StockManagement.Api.Branch.Entity.Branch;
using CustomerEntity = StockManagement.Api.Customer.Entity.Customer;
using ProductEntity = StockManagement.Api.Catalog.Entity.Product;

namespace StockManagement.Api.Sales.Entity;

public enum StockIssueStatus
{
    Draft = 1,
    Completed = 2,
    Voided = 3
}

public class StockIssueOrder : BaseEntity
{
    public string IssueNumber { get; set; } = string.Empty;

    public Guid? CustomerId { get; set; }
    public CustomerEntity? Customer { get; set; }

    public Guid BranchId { get; set; }
    public BranchEntity Branch { get; set; } = null!;

    public StockIssueStatus Status { get; set; } = StockIssueStatus.Draft;
    public DateTime IssueDate { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public DateTime? VoidedAt { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal TotalCost { get; set; }
    public decimal GrossProfit { get; set; }
    public string? Notes { get; set; }
    public Guid? CreatedByUserId { get; set; }

    public ICollection<StockIssueItem> Items { get; set; } = new List<StockIssueItem>();
}

public class StockIssueItem : BaseEntity
{
    public Guid StockIssueOrderId { get; set; }
    public StockIssueOrder StockIssueOrder { get; set; } = null!;

    public Guid ProductId { get; set; }
    public ProductEntity Product { get; set; } = null!;

    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
    public decimal LineProfit { get; set; }
}
