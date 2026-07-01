namespace Golabgiri.Api.Dto.UserDto;

public class UserSession
{
    public Guid Token { get; set; }
    public DateTime ExpireAt { get; set; }
}