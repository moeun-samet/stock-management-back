using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagement.Api.Common;
using StockManagement.Api.Common.Pagination;
using StockManagement.Api.Common.Security;
using StockManagement.Api.Iam.Dto;
using StockManagement.Api.Iam.Entity;
using StockManagement.Api.Iam.Service;

namespace StockManagement.Api.Iam.Controller;

[ApiController]
[Route("api/v1/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _service;

    public UsersController(IUserService service)
    {
        _service = service;
    }

    [HttpGet]
    [RequirePermission(AppPermissions.UsersManage)]
    public async Task<ActionResult<ApiResponse<PagedResult<UserDto>>>> GetAll(
        [FromQuery] PaginationQuery query,
        [FromQuery] Guid? branchId,
        CancellationToken ct)
    {
        var result = await _service.GetPagedAsync(query, branchId, ct);
        return Ok(ApiResponse<PagedResult<UserDto>>.Ok(result));
    }

    [HttpGet("roles")]
    [RequirePermission(AppPermissions.UsersManage)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<RoleDto>>>> GetRoles(CancellationToken ct)
    {
        var roles = await _service.GetRolesAsync(ct);
        return Ok(ApiResponse<IReadOnlyList<RoleDto>>.Ok(roles));
    }

    [HttpGet("permissions")]
    public ActionResult<ApiResponse<IReadOnlyList<PermissionDefinitionDto>>> GetAllPermissions()
        => Ok(ApiResponse<IReadOnlyList<PermissionDefinitionDto>>.Ok(AppPermissions.All));

    [HttpGet("{id:guid}/permissions")]
    [RequirePermission(AppPermissions.UsersManage)]
    public async Task<ActionResult<ApiResponse<UserPermissionsDto>>> GetUserPermissions(Guid id, CancellationToken ct)
        => Ok(ApiResponse<UserPermissionsDto>.Ok(await _service.GetUserPermissionsAsync(id, ct)));

    [HttpPut("{id:guid}/permissions")]
    [RequirePermission(AppPermissions.UsersManage)]
    public async Task<ActionResult<ApiResponse<UserPermissionsDto>>> UpdateUserPermissions(
        Guid id,
        [FromBody] UpdateUserPermissionsRequest request,
        CancellationToken ct)
        => Ok(ApiResponse<UserPermissionsDto>.Ok(await _service.UpdateUserPermissionsAsync(id, request, ct), "Permissions updated successfully"));

    [HttpGet("{id:guid}")]
    [RequirePermission(AppPermissions.UsersManage)]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetById(Guid id, CancellationToken ct)
    {
        var user = await _service.GetByIdAsync(id, ct);
        return Ok(ApiResponse<UserDto>.Ok(user));
    }

    [HttpPost]
    [RequirePermission(AppPermissions.UsersManage)]
    public async Task<ActionResult<ApiResponse<UserDto>>> Create([FromBody] CreateUserRequest request, CancellationToken ct)
    {
        var user = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, ApiResponse<UserDto>.Created(user));
    }

    [HttpPut("{id:guid}")]
    [RequirePermission(AppPermissions.UsersManage)]
    public async Task<ActionResult<ApiResponse<UserDto>>> Update(Guid id, [FromBody] UpdateUserRequest request, CancellationToken ct)
    {
        var user = await _service.UpdateAsync(id, request, ct);
        return Ok(ApiResponse<UserDto>.Ok(user, "User updated successfully"));
    }

    [HttpPost("{id:guid}/avatar")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ApiResponse<UserDto>>> UploadAvatar(Guid id, IFormFile file, CancellationToken ct)
    {
        var user = await _service.UploadAvatarAsync(id, file, ct);
        return Ok(ApiResponse<UserDto>.Ok(user, "Avatar uploaded successfully"));
    }

    [HttpDelete("{id:guid}")]
    [RequirePermission(AppPermissions.UsersManage)]
    public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return Ok(ApiResponse.OkMessage("User deleted successfully"));
    }
}
