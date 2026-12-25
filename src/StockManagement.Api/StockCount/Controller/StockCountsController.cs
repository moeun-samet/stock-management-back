using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagement.Api.Common;
using StockManagement.Api.Common.Security;
using StockManagement.Api.Iam.Entity;
using StockManagement.Api.StockCount.Dto;
using StockManagement.Api.StockCount.Service;

namespace StockManagement.Api.StockCount.Controller;

[ApiController]
[Route("api/v1/stock-counts")]
[Authorize]
public class StockCountsController : ControllerBase
{
    private readonly IStockCountService _service;

    public StockCountsController(IStockCountService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<StockCountSessionDto>>>> GetAll(
        [FromQuery] StockCountQuery query,
        CancellationToken ct)
        => Ok(ApiResponse<PagedResult<StockCountSessionDto>>.Ok(await _service.GetPagedAsync(query, ct)));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<StockCountSessionDto>>> GetById(Guid id, CancellationToken ct)
        => Ok(ApiResponse<StockCountSessionDto>.Ok(await _service.GetByIdAsync(id, ct)));

    [HttpPost]
    [RequirePermission(AppPermissions.StockCountManage)]
    public async Task<ActionResult<ApiResponse<StockCountSessionDto>>> Create(
        [FromBody] CreateStockCountRequest request,
        CancellationToken ct)
    {
        var result = await _service.CreateAsync(request, GetCurrentUserId(), ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<StockCountSessionDto>.Created(result));
    }

    [HttpPut("{sessionId:guid}/items/{itemId:guid}")]
    [RequirePermission(AppPermissions.StockCountManage)]
    public async Task<ActionResult<ApiResponse<StockCountSessionDto>>> UpdateItem(
        Guid sessionId,
        Guid itemId,
        [FromBody] UpdateStockCountItemRequest request,
        CancellationToken ct)
        => Ok(ApiResponse<StockCountSessionDto>.Ok(await _service.UpdateItemAsync(sessionId, itemId, request, ct), "Count updated"));

    [HttpPost("{id:guid}/approve")]
    [RequirePermission(AppPermissions.StockCountManage)]
    public async Task<ActionResult<ApiResponse<StockCountSessionDto>>> Approve(Guid id, CancellationToken ct)
        => Ok(ApiResponse<StockCountSessionDto>.Ok(await _service.ApproveAsync(id, GetCurrentUserId(), ct), "Stock count approved and adjustments applied"));

    [HttpPost("{id:guid}/cancel")]
    [RequirePermission(AppPermissions.StockCountManage)]
    public async Task<ActionResult<ApiResponse<StockCountSessionDto>>> Cancel(Guid id, CancellationToken ct)
        => Ok(ApiResponse<StockCountSessionDto>.Ok(await _service.CancelAsync(id, ct), "Stock count cancelled"));

    private Guid? GetCurrentUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(claim, out var id) ? id : null;
    }
}
