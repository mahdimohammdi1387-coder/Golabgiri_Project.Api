using Golabgiri.Application.Dtos;
using Golabgiri.Application.Repositories;
using Golabgiri.Domain.Entities.Products;
using Golabgiri.Domain.Entities.Units;
using Golabgiri.Domain.Exceptions;

namespace Golabgiri.Application.Services;

public class UnitService(IUnitRepository unitRepository)
{
        public async Task<IReadOnlyList<UnitDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var units = await unitRepository.GetAllAsync(cancellationToken);
        return units.Select(ToDto).ToList();
    }

    public async Task<UnitDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var unit = await unitRepository.GetByIdAsync(id, cancellationToken)
                      ?? throw new EntityNotFoundException(nameof(Unit), id);

        return ToDto(unit);
    }

    public async Task<UnitDto> CreateAsync(CreateUnitDto dto, CancellationToken cancellationToken = default)
    {
        var unit= new Unit(dto.Name);

        await unitRepository.AddAsync(unit, cancellationToken);
        await unitRepository.SaveChangesAsync(cancellationToken);

        return ToDto(unit);
    }

    public async Task<UnitDto> UpdateAsync(long id, UpdateUnitDto dto,
        CancellationToken cancellationToken = default)
    {
        var unit = await unitRepository.GetByIdAsync(id, cancellationToken)
                      ?? throw new EntityNotFoundException(nameof(Unit), id);

        unit.Update(dto.Name);
        unitRepository.Update(unit);
        await unitRepository.SaveChangesAsync(cancellationToken);

        return ToDto(unit);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var unit = await unitRepository.GetByIdAsync(id, cancellationToken)
                      ?? throw new EntityNotFoundException(nameof(Unit), id);

        unitRepository.Update(unit);
        await unitRepository.SaveChangesAsync(cancellationToken);
    }

    private static UnitDto ToDto(Unit unit) => new(
        unit.Id,
        unit.Name);
}