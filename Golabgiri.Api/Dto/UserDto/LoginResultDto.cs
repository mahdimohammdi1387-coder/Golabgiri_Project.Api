using System.ComponentModel.DataAnnotations;

namespace Golabgiri.Api.Dto.UserDto;

public class LoginResultDto
{
    public Guid Token { get; set; }
    public DateTime ExpireAt { get; set; }
}