using System.ComponentModel.DataAnnotations;
using Golabgiri.Application.Constants;

namespace Golabgiri.Application.Dtos;

public record CreateUserDto(
    [Display(Name = "نام کاربری")]
    [MaxLength(LengthConstants.NameMaxLength)]
    string UserName,
    [Display(Name = "رمز عبور")]
    [MaxLength(LengthConstants.NameMaxLength)]
    string Password);