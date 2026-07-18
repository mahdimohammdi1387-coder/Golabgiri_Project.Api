namespace Golabgiri.Application.Dtos;

public record UpdateProductDto(string Name,long ProductUnitId,decimal UnitPrice,string? Description);