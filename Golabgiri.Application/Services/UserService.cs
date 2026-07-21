using Golabgiri.Application.Dtos;
using Golabgiri.Application.Repositories;
using Golabgiri.Domain.Entities.Products;
using Golabgiri.Domain.Entities.Users;
using Golabgiri.Domain.Exceptions;

namespace Golabgiri.Application.Services;

public class UserService(IUserRepository userRepository)
{
        public async Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var userss = await userRepository.GetAllAsync(cancellationToken);
        return userss.Select(ToDto).ToList();
    }

    public async Task<UserDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(id, cancellationToken)
                      ?? throw new EntityNotFoundException(nameof(User), id);

        return ToDto(user);
    }

    public async Task<UserDto> CreateAsync(CreateUserDto dto, CancellationToken cancellationToken = default)
    {
        var user = new User(dto.UserName, dto.Password);

        await userRepository.AddAsync(user, cancellationToken);
        await userRepository.SaveChangesAsync(cancellationToken);

        return ToDto(user);
    }

    public async Task<UserDto> UpdateAsync(long id, UpdateUserDto dto,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(id, cancellationToken)
                      ?? throw new EntityNotFoundException(nameof(User), id);

        user.Update(dto.UserName, dto.Password);
        userRepository.Update(user);
        await userRepository.SaveChangesAsync(cancellationToken);

        return ToDto(user);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(id, cancellationToken)
                      ?? throw new EntityNotFoundException(nameof(User), id);

        userRepository.Update(user);
        await userRepository.SaveChangesAsync(cancellationToken);
    }

    private static UserDto ToDto(User user) => new(
        user.Id,
        user.UserName,
        user.Password);
}