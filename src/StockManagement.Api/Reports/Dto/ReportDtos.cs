namespace StockManagement.Api.Reports.Dto;

public class StockValuationItemDto
{
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal QuantityOnHand { get; set; }
    public decimal CostPrice { get; set; }
    public decimal SellingPrice { get; set; }
    public decimal TotalCostValue { get; set; }
    public decimal TotalRetailValue { get; set; }
}

public class StockValuationReportDto
{
    public decimal GrandTotalCostValue { get; set; }
    public decimal GrandTotalRetailValue { get; set; }
    public int TotalSkuEntries { get; set; }
    public IReadOnlyList<StockValuationItemDto> Items { get; set; } = Array.Empty<StockValuationItemDto>();
}

public class LowStockReportItemDto
{
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal QuantityOnHand { get; set; }
    public decimal ReorderLevel { get; set; }
    public decimal Deficit { get; set; }
}
