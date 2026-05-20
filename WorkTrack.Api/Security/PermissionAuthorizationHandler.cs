// WorkTrack.Api/Security/PermissionAuthorizationHandler.cs

using Microsoft.AspNetCore.Authorization;

namespace WorkTrack.Api.Security;

public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        if (context.User.Identity is null || !context.User.Identity.IsAuthenticated)
        {
            return Task.CompletedTask;
        }

        bool hasPermission = context.User.Claims.Any(claim =>
            claim.Type == "Permission" &&
            claim.Value == requirement.Permission);

        if (hasPermission)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}