using WorkTrack.Application.DTOs.Auth;
using WorkTrack.Domain.Entities;

namespace WorkTrack.Application.Interfaces;

public interface IJwtService
{
    LoginResponseDto GenerateToken(User user, string role);
}