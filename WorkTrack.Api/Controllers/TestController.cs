// WorkTrack.Api/Controllers/TestController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WorkTrack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [HttpGet("public")]
    public IActionResult Public()
    {
        return Ok("Endpoint público funcionando");
    }

    [Authorize]
    [HttpGet("private")]
    public IActionResult Private()
    {
        var username = User.Identity?.Name;

        return Ok($"Endpoint privado funcionando. Usuario: {username}");
    }
}