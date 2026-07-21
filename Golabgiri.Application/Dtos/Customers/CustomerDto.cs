using Golabgiri.Domain.Enums;

namespace Golabgiri.Application.Dtos;

public record CustomerDto(long Id,string Name,string Family, CustomerType CustomerType, string PhoneNumber, string? Address
,decimal Debit,decimal Credit);