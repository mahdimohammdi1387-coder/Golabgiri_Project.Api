using System.ComponentModel.DataAnnotations;
using Golabgiri.Application.Constants;

namespace Golabgiri.Application.Dtos;

public record CreateUnitDto(
    [Display(Name = "رمز عبور")]
    [MaxLength(LengthConstants.UnitNameMaxLength)]
    string Name);