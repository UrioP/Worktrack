// \WorkTrack.Api\Controllers\AuthController.cs

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkTrack.Application.DTOs.Auth;
using WorkTrack.Application.Interfaces;
using WorkTrack.Infrastructure.Persistence;

namespace WorkTrack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;

    private readonly IJwtService _jwtService;

    public AuthController(AppDbContext context, IJwtService jwtService)
    {
        _context = context;

        _jwtService = jwtService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto request)
    {
        var user = await _context.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Username == request.Username);

        if (user == null)
        {
            return Unauthorized(new
            {
                Message = "Usuario o contraseña incorrectos"
            });
        }

        if (user.PasswordHash != request.Password)
        {
            return Unauthorized(new
            {
                Message = "Usuario o contraseña incorrectos"
            });
        }

        var role = user.UserRoles
            .FirstOrDefault()?.Role?.Name ?? "User";

        var response = _jwtService.GenerateToken(user, role);

        return Ok(response);
    }
}