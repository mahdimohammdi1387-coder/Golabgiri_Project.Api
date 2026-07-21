using System.ComponentModel.DataAnnotations;
using Golabgiri.Application.Constants;
using Golabgiri.Domain.Enums;

namespace Golabgiri.Application.Dtos;

public record CreateCustomerDto(
    [Display(Name = "نام")]
    [MaxLength(LengthConstants.NameMaxLength)]
    string Name,
    [Display(Name = "فامیلی")]
    [MaxLength(LengthConstants.NameMaxLength)]
    string Family, 
    [Display(Name = "نوع مشتری")]
    CustomerType CustomerType,
    [Display(Name = "شماره تلفن")]
    [MaxLength(LengthConstants.PhoneNumberMaxLength)]
    string PhoneNumber,
    [Display(Name = "آدرس")]
    [MaxLength(LengthConstants.AddressMaxLength)]
    string Address);