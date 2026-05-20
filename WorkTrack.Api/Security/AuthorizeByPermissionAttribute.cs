// WorkTrack.Api/Security/AuthorizeByPermissionAttribute.cs

using Microsoft.AspNetCore.Authorization;

namespace WorkTrack.Api.Security;

public class AuthorizeByPermissionAttribute : AuthorizeAttribute
{
    public AuthorizeByPermissionAttribute(string permission)
    {
        Policy = permission;
    }
}