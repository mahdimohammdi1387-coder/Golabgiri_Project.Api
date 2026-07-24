using System.ComponentModel.DataAnnotations;
using Golabgiri.Application.Constants;
using Golabgiri.Domain.Enums;

namespace Golabgiri.Application.Dtos;

public record CreateCustomerDto(
    string Name,
    string Family, 
    CustomerType CustomerType,
    string PhoneNumber,
    string Address);