using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagement.Api.Common;
using StockManagement.Api.Common.Security;
using StockManagement.Api.Iam.Entity;
using StockManagement.Api.Inventory.Dto;
using StockManagement.Api.Inventory.Service;

namespace StockManagement.Api.Inventory.Controller;

[ApiController]
[Route("api/v1/inventory")]
[Authorize]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _service;

    public InventoryController(IInventoryService service) => _service = service;

    [HttpGet("balances")]
    public async Task<ActionResult<ApiResponse<PagedResult<StockBalanceDto>>>> GetBalances(
        [FromQuery] StockBalanceQuery query,
        CancellationToken ct)
    {
        var result = await _service.GetBalancesPagedAsync(query, ct);
        return Ok(ApiResponse<PagedResult<StockBalanceDto>>.Ok(result));
    }

    [HttpGet("balances/{branchId:guid}/{productId:guid}")]
    public async Task<ActionResult<ApiResponse<StockBalanceDto>>> GetBalance(
        Guid branchId,
        Guid productId,
        CancellationToken ct)
    {
        var result = await _service.GetBalanceAsync(branchId, productId, ct);
        return Ok(ApiResponse<StockBalanceDto>.Ok(result));
    }

    [HttpPut("balances/{id:guid}/reorder-level")]
    [RequirePermission(AppPermissions.InventoryManage)]
    public async Task<ActionResult<ApiResponse<StockBalanceDto>>> UpdateReorderLevel(
        Guid id,
        [FromBody] UpdateReorderLevelRequest request,
        CancellationToken ct)
    {
        var result = await _service.UpdateReorderLevelAsync(id, request, ct);
        return Ok(ApiResponse<StockBalanceDto>.Ok(result, "Reorder level updated successfully"));
    }

    [HttpGet("movements")]
    public async Task<ActionResult<ApiResponse<PagedResult<StockMovementDto>>>> GetMovements(
        [FromQuery] StockMovementQuery query,
        CancellationToken ct)
    {
        var result = await _service.GetMovementsPagedAsync(query, ct);
        return Ok(ApiResponse<PagedResult<StockMovementDto>>.Ok(result));
    }

    [HttpPost("movements")]
    [RequirePermission(AppPermissions.InventoryManage)]
    public async Task<ActionResult<ApiResponse<StockMovementDto>>> RecordMovement(
        [FromBody] RecordStockMovementRequest request,
        CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var result = await _service.RecordMovementAsync(request, userId, ct);
        return Ok(ApiResponse<StockMovementDto>.Ok(result, "Stock movement recorded successfully"));
    }

    [HttpPost("transfers")]
    [RequirePermission(AppPermissions.InventoryManage)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<StockMovementDto>>>> TransferStock(
        [FromBody] TransferStockRequest request,
        CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var result = await _service.TransferStockAsync(request, userId, ct);
        return Ok(ApiResponse<IReadOnlyList<StockMovementDto>>.Ok(result, "Stock transferred successfully"));
    }

    private Guid? GetCurrentUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(claim, out var id) ? id : null;
    }
}
