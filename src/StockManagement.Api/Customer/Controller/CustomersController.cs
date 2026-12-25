using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagement.Api.Common;
using StockManagement.Api.Common.Pagination;
using StockManagement.Api.Customer.Dto;
using StockManagement.Api.Customer.Service;

namespace StockManagement.Api.Customer.Controller;

[ApiController]
[Route("api/v1/customers")]
[Authorize]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _service;

    public CustomersController(ICustomerService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<CustomerDto>>>> GetAll(
        [FromQuery] PaginationQuery query,
        [FromQuery] bool? isActive,
        CancellationToken ct)
        => Ok(ApiResponse<PagedResult<CustomerDto>>.Ok(await _service.GetPagedAsync(query, isActive, ct)));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> GetById(Guid id, CancellationToken ct)
        => Ok(ApiResponse<CustomerDto>.Ok(await _service.GetByIdAsync(id, ct)));

    [HttpPost]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> Create([FromBody] CreateCustomerRequest request, CancellationToken ct)
    {
        var result = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<CustomerDto>.Created(result));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> Update(Guid id, [FromBody] UpdateCustomerRequest request, CancellationToken ct)
        => Ok(ApiResponse<CustomerDto>.Ok(await _service.UpdateAsync(id, request, ct), "Customer updated successfully"));

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return Ok(ApiResponse.OkMessage("Customer deleted successfully"));
    }
}
