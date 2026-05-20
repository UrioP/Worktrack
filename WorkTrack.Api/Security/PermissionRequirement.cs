// WorkTrack.Api/Security/PermissionRequirement.cs

using Microsoft.AspNetCore.Authorization;

namespace WorkTrack.Api.Security;

public class PermissionRequirement : IAuthorizationRequirement
{
    public PermissionRequirement(string permission)
    {
        Permission = permission;
    }

    public string Permission { get; }
}