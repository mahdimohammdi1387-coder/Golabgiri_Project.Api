namespace Golabgiri.Application.Dtos;

public record CreateProductDto(string Name,long ProductUnitId,decimal UnitPrice,string? Description);