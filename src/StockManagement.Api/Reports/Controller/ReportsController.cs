using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagement.Api.Common;
using StockManagement.Api.Common.Security;
using StockManagement.Api.Iam.Entity;
using StockManagement.Api.Reports.Dto;
using StockManagement.Api.Reports.Service;

namespace StockManagement.Api.Reports.Controller;

[ApiController]
[Route("api/v1/reports")]
[Authorize]
[RequirePermission(AppPermissions.ReportsView)]
public class ReportsController : ControllerBase
{
    private readonly IReportService _service;

    public ReportsController(IReportService service) => _service = service;

    [HttpGet("stock-valuation")]
    public async Task<ActionResult<ApiResponse<StockValuationReportDto>>> GetStockValuation(
        [FromQuery] Guid? branchId,
        CancellationToken ct)
    {
        var result = await _service.GetStockValuationAsync(branchId, ct);
        return Ok(ApiResponse<StockValuationReportDto>.Ok(result));
    }

    [HttpGet("low-stock")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<LowStockReportItemDto>>>> GetLowStock(
        [FromQuery] Guid? branchId,
        CancellationToken ct)
    {
        var result = await _service.GetLowStockReportAsync(branchId, ct);
        return Ok(ApiResponse<IReadOnlyList<LowStockReportItemDto>>.Ok(result));
    }
}
