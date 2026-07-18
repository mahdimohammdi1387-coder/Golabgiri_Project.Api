using Golabgiri.Domain.Enums;

namespace Golabgiri.Application.Dtos;

public record UpdateCustomerDto(string Name,string Family, CustomerType CustomerType, string PhoneNumber, string Address);