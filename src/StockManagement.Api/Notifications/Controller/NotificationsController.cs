using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagement.Api.Common;
using StockManagement.Api.Notifications.Dto;
using StockManagement.Api.Notifications.Service;

namespace StockManagement.Api.Notifications.Controller;

[ApiController]
[Route("api/v1/notifications")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _service;

    public NotificationsController(INotificationService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<NotificationDto>>>> GetAll(
        [FromQuery] NotificationQuery query,
        CancellationToken ct)
    {
        var result = await _service.GetPagedAsync(query, ct);
        return Ok(ApiResponse<PagedResult<NotificationDto>>.Ok(result));
    }

    [HttpGet("unread-count")]
    public async Task<ActionResult<ApiResponse<object>>> GetUnreadCount(CancellationToken ct)
    {
        var count = await _service.GetUnreadCountAsync(ct);
        return Ok(ApiResponse<object>.Ok(new { unreadCount = count }));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ApiResponse<NotificationDto>>> Create(
        [FromBody] CreateNotificationRequest request,
        CancellationToken ct)
    {
        var result = await _service.CreateAsync(request, ct);
        return Ok(ApiResponse<NotificationDto>.Created(result));
    }

    [HttpPatch("{id:guid}/read")]
    public async Task<ActionResult<ApiResponse<NotificationDto>>> MarkAsRead(Guid id, CancellationToken ct)
    {
        var result = await _service.MarkAsReadAsync(id, ct);
        return Ok(ApiResponse<NotificationDto>.Ok(result, "Notification marked as read"));
    }

    [HttpPatch("read-all")]
    public async Task<ActionResult<ApiResponse>> MarkAllAsRead(CancellationToken ct)
    {
        await _service.MarkAllAsReadAsync(ct);
        return Ok(ApiResponse.OkMessage("All notifications marked as read"));
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return Ok(ApiResponse.OkMessage("Notification deleted"));
    }
}
