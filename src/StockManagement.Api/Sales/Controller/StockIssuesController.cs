using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagement.Api.Common;
using StockManagement.Api.Common.Security;
using StockManagement.Api.Iam.Entity;
using StockManagement.Api.Sales.Dto;
using StockManagement.Api.Sales.Service;

namespace StockManagement.Api.Sales.Controller;

[ApiController]
[Route("api/v1/stock-issues")]
[Authorize]
public class StockIssuesController : ControllerBase
{
    private readonly ISalesService _service;

    public StockIssuesController(ISalesService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<StockIssueOrderDto>>>> GetAll(
        [FromQuery] StockIssueQuery query,
        CancellationToken ct)
    {
        var result = await _service.GetIssuesPagedAsync(query, ct);
        return Ok(ApiResponse<PagedResult<StockIssueOrderDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<StockIssueOrderDto>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _service.GetIssueByIdAsync(id, ct);
        return Ok(ApiResponse<StockIssueOrderDto>.Ok(result));
    }

    [HttpPost]
    [RequirePermission(AppPermissions.SalesManage)]
    public async Task<ActionResult<ApiResponse<StockIssueOrderDto>>> Create(
        [FromBody] CreateStockIssueRequest request,
        CancellationToken ct)
    {
        var result = await _service.CreateIssueAsync(request, GetCurrentUserId(), ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<StockIssueOrderDto>.Created(result));
    }

    [HttpPost("{id:guid}/complete")]
    [RequirePermission(AppPermissions.SalesManage)]
    public async Task<ActionResult<ApiResponse<StockIssueOrderDto>>> Complete(Guid id, CancellationToken ct)
    {
        var result = await _service.CompleteIssueAsync(id, GetCurrentUserId(), ct);
        return Ok(ApiResponse<StockIssueOrderDto>.Ok(result, "Stock issue completed and stock deducted"));
    }

    [HttpPost("{id:guid}/void")]
    [RequirePermission(AppPermissions.SalesManage)]
    public async Task<ActionResult<ApiResponse<StockIssueOrderDto>>> Void(Guid id, CancellationToken ct)
    {
        var result = await _service.VoidIssueAsync(id, GetCurrentUserId(), ct);
        return Ok(ApiResponse<StockIssueOrderDto>.Ok(result, "Stock issue voided and stock reversed"));
    }

    private Guid? GetCurrentUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(claim, out var id) ? id : null;
    }
}
