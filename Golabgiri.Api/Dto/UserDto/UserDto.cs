namespace Golabgiri.Api.Dto.UserDto;

public class UserDto
{
    public Guid Id { get; set; } 
    public string UserName { get; set; } = null!;
    public string Password { get; set; } = null!;
}