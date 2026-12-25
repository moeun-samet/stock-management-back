using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagement.Api.Common;
using StockManagement.Api.Dashboard.Dto;
using StockManagement.Api.Dashboard.Service;

namespace StockManagement.Api.Dashboard.Controller;

[ApiController]
[Route("api/v1/dashboard")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _service;

    public DashboardController(IDashboardService service) => _service = service;

    [HttpGet("summary")]
    public async Task<ActionResult<ApiResponse<DashboardSummaryDto>>> GetSummary(
        [FromQuery] Guid? branchId,
        CancellationToken ct)
    {
        var result = await _service.GetSummaryAsync(branchId, ct);
        return Ok(ApiResponse<DashboardSummaryDto>.Ok(result));
    }
}
