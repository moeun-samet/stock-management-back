using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagement.Api.Branch.Dto;
using StockManagement.Api.Branch.Service;
using StockManagement.Api.Common;
using StockManagement.Api.Common.Pagination;
using StockManagement.Api.Common.Security;
using StockManagement.Api.Iam.Entity;

namespace StockManagement.Api.Branch.Controller;

[ApiController]
[Route("api/v1/branches")]
[Authorize]
public class BranchesController : ControllerBase
{
    private readonly IBranchService _service;

    public BranchesController(IBranchService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<BranchDto>>>> GetAll(
        [FromQuery] PaginationQuery query,
        [FromQuery] bool? isActive,
        CancellationToken ct)
    {
        var result = await _service.GetPagedAsync(query, isActive, ct);
        return Ok(ApiResponse<PagedResult<BranchDto>>.Ok(result));
    }

    [HttpGet("active")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<BranchDto>>>> GetActive(CancellationToken ct)
    {
        var result = await _service.GetActiveAsync(ct);
        return Ok(ApiResponse<IReadOnlyList<BranchDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<BranchDto>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        return Ok(ApiResponse<BranchDto>.Ok(result));
    }

    [HttpPost]
    [RequirePermission(AppPermissions.BranchesManage)]
    public async Task<ActionResult<ApiResponse<BranchDto>>> Create([FromBody] CreateBranchRequest request, CancellationToken ct)
    {
        var result = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<BranchDto>.Created(result));
    }

    [HttpPut("{id:guid}")]
    [RequirePermission(AppPermissions.BranchesManage)]
    public async Task<ActionResult<ApiResponse<BranchDto>>> Update(Guid id, [FromBody] UpdateBranchRequest request, CancellationToken ct)
    {
        var result = await _service.UpdateAsync(id, request, ct);
        return Ok(ApiResponse<BranchDto>.Ok(result, "Branch updated successfully"));
    }

    [HttpDelete("{id:guid}")]
    [RequirePermission(AppPermissions.BranchesManage)]
    public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return Ok(ApiResponse.OkMessage("Branch deleted successfully"));
    }
}
