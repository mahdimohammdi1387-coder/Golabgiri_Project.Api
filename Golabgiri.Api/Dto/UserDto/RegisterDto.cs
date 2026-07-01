using System.ComponentModel.DataAnnotations;
namespace Golabgiri.Api.Dto.UserDto;

public class RegisterDto
{
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Username { get; set; } = null!;

    [Required, MinLength(6)] public string Password { get; set; } = null!;
}