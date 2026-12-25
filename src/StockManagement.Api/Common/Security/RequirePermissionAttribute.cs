using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using StockManagement.Api.Common;
using StockManagement.Api.Config;
using StockManagement.Api.Iam.Mapper;

namespace StockManagement.Api.Common.Security;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class RequirePermissionAttribute : Attribute, IAsyncAuthorizationFilter
{
    public string Permission { get; }

    public RequirePermissionAttribute(string permission)
    {
        Permission = permission;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;
        if (user.Identity?.IsAuthenticated != true)
        {
            context.Result = new UnauthorizedObjectResult(ApiResponse.Fail("Unauthorized."));
            return;
        }

        if (user.IsInRole("Admin"))
        {
            return;
        }

        var idClaim = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
        if (!Guid.TryParse(idClaim, out var userId))
        {
            context.Result = new ForbidResult();
            return;
        }

        var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
        var dbUser = await db.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .Include(u => u.UserPermissions)
            .FirstOrDefaultAsync(u => u.Id == userId, context.HttpContext.RequestAborted);

        if (dbUser is null || !dbUser.IsActive)
        {
            context.Result = new ForbidResult();
            return;
        }

        var effective = dbUser.ResolveEffectivePermissions();
        if (!effective.Contains(Permission, StringComparer.OrdinalIgnoreCase))
        {
            context.Result = new ObjectResult(ApiResponse.Fail($"Missing required permission: '{Permission}'."))
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
        }
    }
}
