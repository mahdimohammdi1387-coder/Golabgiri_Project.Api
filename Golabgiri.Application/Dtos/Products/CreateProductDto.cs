using System.ComponentModel.DataAnnotations;
using Golabgiri.Application.Constants;

namespace Golabgiri.Application.Dtos;

public record CreateProductDto(
    [Display(Name = "کالا")]
    [MaxLength(LengthConstants.NameMaxLength)]
    string Name,
    [Display(Name = "واحد")]
    long ProductUnitId,
    [Display(Name = "قیمت واحد")]
    decimal UnitPrice,
    [Display(Name = "توضیحات")]
    string? Description);