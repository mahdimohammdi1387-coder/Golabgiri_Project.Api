using Golabgiri.Api.Dto;
using Golabgiri.Api.Dto.UserDto;
using Golabgiri.Api.IServices;
using Golabgiri.Api.Models;

namespace Golabgiri.Api.Services;

public class AuthService : IAuthService
{
    private static readonly TimeSpan SessionLifetime = TimeSpan.FromHours(1);
    private static List<User> _users = [];
    private static List<UserSession> _userSessions = [];
    public bool Register(RegisterDto dto)
    {
        var exists = _users.Any(u => u.UserName == dto.Username);
        if (exists) return false;
        var user = Mapper.Mapper.RegisterDtoMapToUser(dto);
        _users.Add(user);
        return true;
    }

    public LoginResultDto? Login(LoginDto dto)
    {
        var user = _users.FirstOrDefault(u => u.UserName == dto.Username);
        if(user == null) return null;
        if (user.Password != dto.Password)
            return null;
        var session = new UserSession
        {
            Token = user.Id,
            ExpireAt = DateTime.UtcNow.Add(SessionLifetime)
        };
        _userSessions.Add(session);
        return new LoginResultDto { Token = session.Token, ExpireAt = session.ExpireAt };
    }

    public bool IsValidGuid(string token)
    {
        if (string.IsNullOrWhiteSpace(token)) return false;
        if (!Guid.TryParse(token, out var guid)) return false;

        var session = _userSessions.FirstOrDefault(s => s.Token == guid);

        if (session == null) return false;
        if (session.ExpireAt < DateTime.UtcNow) return false;

        return true;
    }
}