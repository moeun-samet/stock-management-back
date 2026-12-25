using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagement.Api.Common;
using StockManagement.Api.Common.Pagination;
using StockManagement.Api.Common.Security;
using StockManagement.Api.Iam.Entity;
using StockManagement.Api.Purchasing.Dto;
using StockManagement.Api.Purchasing.Service;

namespace StockManagement.Api.Purchasing.Controller;

[ApiController]
[Route("api/v1/suppliers")]
[Authorize]
public class SuppliersController : ControllerBase
{
    private readonly IPurchasingService _service;

    public SuppliersController(IPurchasingService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<SupplierDto>>>> GetAll(
        [FromQuery] PaginationQuery query,
        [FromQuery] bool? isActive,
        CancellationToken ct)
    {
        var result = await _service.GetSuppliersPagedAsync(query, isActive, ct);
        return Ok(ApiResponse<PagedResult<SupplierDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<SupplierDto>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _service.GetSupplierByIdAsync(id, ct);
        return Ok(ApiResponse<SupplierDto>.Ok(result));
    }

    [HttpPost]
    [RequirePermission(AppPermissions.PurchasingManage)]
    public async Task<ActionResult<ApiResponse<SupplierDto>>> Create([FromBody] CreateSupplierRequest request, CancellationToken ct)
    {
        var result = await _service.CreateSupplierAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<SupplierDto>.Created(result));
    }

    [HttpPut("{id:guid}")]
    [RequirePermission(AppPermissions.PurchasingManage)]
    public async Task<ActionResult<ApiResponse<SupplierDto>>> Update(Guid id, [FromBody] UpdateSupplierRequest request, CancellationToken ct)
    {
        var result = await _service.UpdateSupplierAsync(id, request, ct);
        return Ok(ApiResponse<SupplierDto>.Ok(result, "Supplier updated successfully"));
    }

    [HttpDelete("{id:guid}")]
    [RequirePermission(AppPermissions.PurchasingManage)]
    public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken ct)
    {
        await _service.DeleteSupplierAsync(id, ct);
        return Ok(ApiResponse.OkMessage("Supplier deleted successfully"));
    }
}

[ApiController]
[Route("api/v1/purchase-orders")]
[Authorize]
public class PurchaseOrdersController : ControllerBase
{
    private readonly IPurchasingService _service;

    public PurchaseOrdersController(IPurchasingService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<PurchaseOrderDto>>>> GetAll(
        [FromQuery] PurchaseOrderQuery query,
        CancellationToken ct)
    {
        var result = await _service.GetOrdersPagedAsync(query, ct);
        return Ok(ApiResponse<PagedResult<PurchaseOrderDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<PurchaseOrderDto>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _service.GetOrderByIdAsync(id, ct);
        return Ok(ApiResponse<PurchaseOrderDto>.Ok(result));
    }

    [HttpPost]
    [RequirePermission(AppPermissions.PurchasingManage)]
    public async Task<ActionResult<ApiResponse<PurchaseOrderDto>>> Create([FromBody] CreatePurchaseOrderRequest request, CancellationToken ct)
    {
        var result = await _service.CreateOrderAsync(request, GetCurrentUserId(), ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<PurchaseOrderDto>.Created(result));
    }

    [HttpPost("{id:guid}/order")]
    [RequirePermission(AppPermissions.PurchasingManage)]
    public async Task<ActionResult<ApiResponse<PurchaseOrderDto>>> MarkOrdered(Guid id, CancellationToken ct)
    {
        var result = await _service.MarkOrderedAsync(id, ct);
        return Ok(ApiResponse<PurchaseOrderDto>.Ok(result, "Purchase order marked as ordered"));
    }

    [HttpPost("{id:guid}/receive")]
    [RequirePermission(AppPermissions.PurchasingManage)]
    public async Task<ActionResult<ApiResponse<PurchaseOrderDto>>> Receive(Guid id, CancellationToken ct)
    {
        var result = await _service.ReceiveOrderAsync(id, GetCurrentUserId(), ct);
        return Ok(ApiResponse<PurchaseOrderDto>.Ok(result, "Purchase order received and stock updated"));
    }

    [HttpPost("{id:guid}/cancel")]
    [RequirePermission(AppPermissions.PurchasingManage)]
    public async Task<ActionResult<ApiResponse<PurchaseOrderDto>>> Cancel(Guid id, CancellationToken ct)
    {
        var result = await _service.CancelOrderAsync(id, ct);
        return Ok(ApiResponse<PurchaseOrderDto>.Ok(result, "Purchase order cancelled"));
    }

    private Guid? GetCurrentUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(claim, out var id) ? id : null;
    }
}
