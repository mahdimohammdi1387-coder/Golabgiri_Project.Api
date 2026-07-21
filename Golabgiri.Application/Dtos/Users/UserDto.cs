using System.ComponentModel.DataAnnotations;

namespace Golabgiri.Application.Dtos;

public record UserDto(
    long Id,
    string UserName,
    string Password);