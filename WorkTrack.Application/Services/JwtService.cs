// WorkTrack.Application/Services/JwtService.cs

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using WorkTrack.Application.DTOs.Auth;
using WorkTrack.Application.Interfaces;
using WorkTrack.Domain.Entities;

namespace WorkTrack.Application.Services;

public class JwtService : IJwtService
{
    private readonly IConfiguration _configuration;

    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public LoginResponseDto GenerateToken(User user, string role)
    {
        var jwtSettings = _configuration.GetSection("Jwt");

        var secretKey = jwtSettings["Key"]!;
        var issuer = jwtSettings["Issuer"]!;
        var audience = jwtSettings["Audience"]!;
        var expirationMinutes = int.Parse(jwtSettings["ExpirationMinutes"]!);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, role)
        };

        var permissions = new List<string>();

        foreach (var userRole in user.UserRoles)
        {
            if (userRole.Role == null)
            {
                continue;
            }

            foreach (var rolePermission in userRole.Role.RolePermissions)
            {
                if (rolePermission.Permission == null)
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(rolePermission.Permission.Code))
                {
                    permissions.Add(rolePermission.Permission.Code);
                }
            }
        }

        foreach (var permission in permissions.Distinct())
        {
            claims.Add(new Claim("Permission", permission));
        }

        var expires = DateTime.UtcNow.AddMinutes(expirationMinutes);

        var token = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            expires: expires,
            signingCredentials: credentials
        );

        return new LoginResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Username = user.Username,
            Role = role,
            Expiration = expires
        };
    }
}