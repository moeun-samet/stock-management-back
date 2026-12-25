using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagement.Api.Closing.Dto;
using StockManagement.Api.Closing.Service;
using StockManagement.Api.Common;
using StockManagement.Api.Common.Security;
using StockManagement.Api.Iam.Entity;

namespace StockManagement.Api.Closing.Controller;

[ApiController]
[Route("api/v1/closing/periods")]
[Authorize]
[RequirePermission(AppPermissions.ClosingManage)]
public class ClosingController : ControllerBase
{
    private readonly IClosingService _service;

    public ClosingController(IClosingService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<InventoryPeriodDto>>>> GetPeriods(
        [FromQuery] InventoryPeriodQuery query,
        CancellationToken ct)
    {
        var result = await _service.GetPeriodsPagedAsync(query, ct);
        return Ok(ApiResponse<PagedResult<InventoryPeriodDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<InventoryPeriodDto>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _service.GetPeriodByIdAsync(id, ct);
        return Ok(ApiResponse<InventoryPeriodDto>.Ok(result));
    }

    [HttpGet("{id:guid}/snapshots")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<MonthlyStockSnapshotDto>>>> GetSnapshots(Guid id, CancellationToken ct)
    {
        var result = await _service.GetSnapshotsAsync(id, ct);
        return Ok(ApiResponse<IReadOnlyList<MonthlyStockSnapshotDto>>.Ok(result));
    }

    [HttpPost("close")]
    public async Task<ActionResult<ApiResponse<InventoryPeriodDto>>> ClosePeriod(
        [FromBody] ClosePeriodRequest request,
        CancellationToken ct)
    {
        var (userId, userName) = GetCurrentUser();
        var result = await _service.ClosePeriodAsync(request, userId, userName, ct);
        return Ok(ApiResponse<InventoryPeriodDto>.Ok(result, $"Period {result.PeriodLabel} closed successfully"));
    }

    [HttpPost("{id:guid}/reopen")]
    public async Task<ActionResult<ApiResponse<InventoryPeriodDto>>> ReopenPeriod(
        Guid id,
        [FromBody] ReopenPeriodRequest request,
        CancellationToken ct)
    {
        var (userId, userName) = GetCurrentUser();
        var result = await _service.ReopenPeriodAsync(id, request, userId, userName, ct);
        return Ok(ApiResponse<InventoryPeriodDto>.Ok(result, $"Period {result.PeriodLabel} reopened"));
    }

    private (Guid? UserId, string UserName) GetCurrentUser()
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        Guid? userId = Guid.TryParse(idClaim, out var parsed) ? parsed : null;
        var name = User.FindFirstValue(ClaimTypes.Name)
            ?? User.FindFirstValue("unique_name")
            ?? User.FindFirstValue(ClaimTypes.Email)
            ?? "System User";
        return (userId, name);
    }
}
