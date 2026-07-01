using Golabgiri.Api.Dto;
using Golabgiri.Api.Dto.UserDto;

namespace Golabgiri.Api.IServices;

public interface IAuthService
{
    bool Register(RegisterDto dto);
    LoginResultDto? Login(LoginDto dto);
    bool IsValidGuid(string token);
}